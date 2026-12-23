using System.Text.Json;
using System.Text.RegularExpressions;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Microsoft.Extensions.Logging;

namespace Jobsy.Core.Scholen.PupilPassport;

public sealed record ParentPassportAnswersPdfItem(string Question, string Answer, string? ContrastLineA = null, string? ContrastLineB = null);

public sealed record ParentPassportAnswersPdfSection(
    string Title,
    string Subtitle,
    IReadOnlyList<ParentPassportAnswersPdfItem> Items);

public sealed record ParentPassportAnswersPdfModel(
    bool Enabled,
    string Language,
    string HeaderTitle,
    string Intro,
    string AnswerLabel,
    string Footer,
    string ClassLabel,
    string SchoolName,
    string DisplayCode,
    DateTime Date,
    IReadOnlyList<ParentPassportAnswersPdfSection> Sections);

public static class ParentPassportAnswersPdfModelBuilder
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private static readonly Regex RawKeyPattern = new(@"^[A-Z][A-Za-z0-9]*(\.[A-Za-z0-9]+)+$", RegexOptions.Compiled);

    public static ParentPassportAnswersPdfModel Build(
        PupilQuestionSetDef def,
        string? answersJson,
        string? language,
        string classLabel,
        string schoolName,
        string displayCode,
        DateTime dateUtc,
        ILogger? log = null)
    {
        var lang = string.IsNullOrWhiteSpace(language) ? "nl" : language.Trim();
        var answers = ParseAnswers(answersJson);
        if (answers.Count == 0)
        {
            return Disabled(lang, classLabel, schoolName, displayCode, dateUtc);
        }

        var contrast = ParentPassportAnswersPdfCopy.IsContrastCopy(def);
        var twoSided = PupilG78SessionCopy.IsV4(def.ScoringVersion);
        var sections = new List<ParentPassportAnswersPdfSection>();
        foreach (var world in def.Worlds)
        {
            var meta = PupilWorldCatalog.Find(world.WorldKey);
            if (meta is null)
            {
                continue;
            }

            var items = new List<ParentPassportAnswersPdfItem>();
            foreach (var item in def.Bank.AllItems)
            {
                if (!string.Equals(item.WorldKey, world.WorldKey, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!answers.TryGetValue(item.Id, out var value) || !LikertAnswerJson.IsValidAnswer(value))
                {
                    continue;
                }

                var labelKey = LabelKeyFor(def, world.WorldKey, value);
                if (labelKey is null)
                {
                    log?.LogWarning("Parent answers PDF: skip item {ItemId}, unknown label", item.Id);
                    continue;
                }

                var answerLabel = ResolveAnswerLabel(labelKey, lang, contrast);
                if (LooksLikeRawKey(answerLabel))
                {
                    log?.LogWarning("Parent answers PDF: skip item {ItemId}, raw key in label", item.Id);
                    continue;
                }

                if ((contrast || twoSided) && item.IsContrast)
                {
                    var lineA = LocalizeOrSkip(item.TextKey, lang, log, item.Id, contrast);
                    var lineB = item.TextKeyB is null ? null : LocalizeOrSkip(item.TextKeyB, lang, log, item.Id, contrast);
                    if (lineA is null || lineB is null)
                    {
                        continue;
                    }

                    items.Add(new ParentPassportAnswersPdfItem(
                        "",
                        answerLabel,
                        $"{(twoSided ? PupilLeerlingScholenLocalized.Get("Leerling.G78V4.Side.Left", lang) : "A")}: {lineA}",
                        $"{(twoSided ? PupilLeerlingScholenLocalized.Get("Leerling.G78V4.Side.Right", lang) : "B")}: {lineB}"));
                }
                else
                {
                    var question = LocalizeOrSkip(item.TextKey, lang, log, item.Id, contrast);
                    if (question is null)
                    {
                        continue;
                    }

                    items.Add(new ParentPassportAnswersPdfItem(question, answerLabel));
                }
            }

            if (items.Count > 0)
            {
                var subtitleKey = PupilG78SessionCopy.WorldSubtitleKey(null, world.WorldKey, def.ScoringVersion);
                sections.Add(new ParentPassportAnswersPdfSection(
                    PupilLeerlingScholenLocalized.Get(meta.TitleKey, lang),
                    PupilLeerlingScholenLocalized.Get(subtitleKey, lang),
                    items));
            }
        }

        if (sections.Count == 0)
        {
            return Disabled(lang, classLabel, schoolName, displayCode, dateUtc);
        }

        var intro = ParentPassportAnswersPdfCopy.Get("Ouder.AnswersPdf.Intro", lang, def);
        if (contrast)
        {
            intro = $"{intro}\n\n{ParentPassportAnswersPdfCopy.Get("Ouder.AnswersPdf.Scale", lang, def)}";
        }

        return new ParentPassportAnswersPdfModel(
            true,
            lang,
            ParentPassportAnswersPdfCopy.Get("Ouder.AnswersPdf.Header", lang, def),
            intro,
            ParentPassportAnswersPdfCopy.Get("Ouder.AnswersPdf.AnswerLabel", lang, def),
            ParentPassportAnswersPdfCopy.Get("Ouder.AnswersPdf.Footer", lang, def),
            classLabel,
            schoolName,
            displayCode,
            dateUtc,
            sections);
    }

    public static bool LooksLikeRawKey(string? text)
        => !string.IsNullOrWhiteSpace(text) && RawKeyPattern.IsMatch(text.Trim());

    private static string ResolveAnswerLabel(string labelKey, string lang, bool contrastV2)
    {
        if (contrastV2 && labelKey.StartsWith("Leerling.G78.Contrast.Answer.", StringComparison.Ordinal))
        {
            return PupilVerhaalLocalized.Get(labelKey, lang);
        }

        return PupilLeerlingScholenLocalized.Get(labelKey, lang);
    }

    private static string? LocalizeOrSkip(string textKey, string lang, ILogger? log, string itemId, bool contrastV2 = false)
    {
        string text;
        if (contrastV2 && PupilQuestionBankNlStringsG78V2.TryGet(textKey, out var contrastText))
        {
            text = contrastText;
        }
        else
        {
            text = PupilLeerlingScholenLocalized.Get(textKey, lang);
        }
        if (LooksLikeRawKey(text))
        {
            log?.LogWarning("Parent answers PDF: skip item {ItemId}, raw key {Key}", itemId, textKey);
            return null;
        }

        return text;
    }

    private static string? LabelKeyFor(PupilQuestionSetDef def, string worldKey, int value)
    {
        foreach (var (v, key) in def.AnswerScaleFor(worldKey).Labels)
        {
            if (v == value)
            {
                return key;
            }
        }

        return null;
    }

    private static Dictionary<string, int> ParseAnswers(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json, JsonOpts)
                   ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static ParentPassportAnswersPdfModel Disabled(
        string lang,
        string classLabel,
        string schoolName,
        string displayCode,
        DateTime dateUtc)
        => new(false, lang, "", "", "", "", classLabel, schoolName, displayCode, dateUtc, []);
}
