using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Core.Scholen;

/// <summary>When a scored dimension counts as a pupil-facing fact (no invented winners).</summary>
public static class PupilG78Signal
{
    public const int MinScore = 60;
    public const int MinMargin = 5;

    public const string NoClearPictureNl = "Nog geen duidelijk beeld";

    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public static bool HasRiasecFact(PupilResult result, PupilProgress? progress)
        => TryWinningHollandLetters(result, progress, out _);

    public static bool HasValueFact(PupilResult result, PupilProgress? progress)
        => TryWinningValueKey(result, progress, out _);

    public static bool HasCultureFact(PupilResult result, PupilProgress? progress)
        => TryWinningCultureKey(result, progress, out _);

    public static string? DisplayHollandCode(PupilResult result, PupilProgress? progress)
        => TryWinningHollandLetters(result, progress, out var letters) ? letters : null;

    public static string? FactualTopValueKey(PupilResult result, PupilProgress? progress)
        => TryWinningValueKey(result, progress, out var key) ? key : null;

    public static string? FactualTopCultureKey(PupilResult result, PupilProgress? progress)
        => TryWinningCultureKey(result, progress, out var key) ? key : null;

    public static bool TryWinningHollandLetters(PupilResult result, PupilProgress? progress, out string letters)
    {
        letters = "";
        if (PupilG78V4Profile.IsV4(result))
        {
            letters = string.Concat(PupilG78V4Selection.From(PupilG78V4Profile.From(result, progress)).Interests
                .Where(i => i.IsClear)
                .Select(i => PupilG78V4Dimensions.LetterOf(i.Code)));
            return letters.Length > 0;
        }

        var riasec = DeserializeRiasec(result.RiasecScoresJson);
        if (riasec is null)
        {
            return false;
        }

        var contrast = PupilG78ContrastAnswerPhrases.IsContrastSession(progress, result);
        var answerSupport = CountRiasecAnswerSupport(progress?.AnswersJson, contrast);
        var ranked = RiasecScoreList(riasec)
            .Where(x => answerSupport.GetValueOrDefault(x.Letter, 0) >= 2)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Letter)
            .ToList();

        if (ranked.Count == 0 || ranked[0].Score < MinScore)
        {
            return false;
        }

        if (ranked.Count > 1 && ranked[0].Score - ranked[1].Score < MinMargin)
        {
            return false;
        }

        letters = ranked[0].Letter.ToString();
        if (ranked.Count > 1 && ranked[0].Score - ranked[1].Score >= MinMargin
            && answerSupport.GetValueOrDefault(ranked[1].Letter, 0) >= 2
            && ranked[1].Score >= MinScore)
        {
            letters += ranked[1].Letter;
        }

        return letters.Length > 0;
    }

    public static bool TryWinningValueKey(PupilResult result, PupilProgress? progress, out string key)
    {
        key = "";
        if (PupilG78V4Profile.IsV4(result))
        {
            key = PupilG78V4ResultScores.TopValue(PupilG78V4Profile.From(result, progress)) ?? "";
            return key.Length > 0;
        }

        var values = DeserializeValues(result.ValuesScoresJson);
        if (values is null)
        {
            return false;
        }

        var contrast = PupilG78ContrastAnswerPhrases.IsContrastSession(progress, result);
        var support = CountValueAnswerSupport(progress?.AnswersJson, contrast);
        var ranked = ValueScoreList(values)
            .Where(x => support.GetValueOrDefault(x.Key, 0) >= 2)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Key, StringComparer.Ordinal)
            .ToList();

        if (ranked.Count == 0 || ranked[0].Score < MinScore)
        {
            return false;
        }

        if (ranked.Count > 1 && ranked[0].Score - ranked[1].Score < MinMargin)
        {
            return false;
        }

        key = ranked[0].Key;
        return true;
    }

    public static bool TryWinningCultureKey(PupilResult result, PupilProgress? progress, out string key)
    {
        key = "";
        if (PupilG78V4Profile.IsV4(result))
        {
            key = PupilG78V4ResultScores.TopWorkplace(PupilG78V4Profile.From(result, progress));
            return key != PupilG78V4ResultScores.EnvMix;
        }

        var culture = DeserializeCulture(result.CultureScoresJson);
        if (culture is null)
        {
            return false;
        }

        var contrast = PupilG78ContrastAnswerPhrases.IsContrastSession(progress, result);
        var support = CountCultureAnswerSupport(progress?.AnswersJson, contrast);
        var ranked = CultureScoreList(culture)
            .Where(x => support.GetValueOrDefault(x.Key, 0) >= 2)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Key, StringComparer.Ordinal)
            .ToList();

        if (ranked.Count == 0 || ranked[0].Score < MinScore)
        {
            return false;
        }

        if (ranked.Count > 1 && ranked[0].Score - ranked[1].Score < MinMargin)
        {
            return false;
        }

        key = ranked[0].Key;
        return true;
    }

    public static double FractionAllebeiEven(string? answersJson, bool contrastV2)
    {
        var map = ParseAnswers(answersJson, contrastV2);
        if (map.Count == 0)
        {
            return 0;
        }

        var neutral = map.Values.Count(v => contrastV2 ? v == 3 : v == 3);
        return neutral / (double)map.Count;
    }

    private static Dictionary<char, int> CountRiasecAnswerSupport(string? answersJson, bool contrastV2)
    {
        var counts = new Dictionary<char, int>();
        foreach (var (itemId, raw) in ParseAnswers(answersJson, contrastV2))
        {
            if (IsNeutral(raw, contrastV2))
            {
                continue;
            }

            if (!TryCareerLetter(itemId, raw, contrastV2, out var letter))
            {
                continue;
            }

            counts[letter] = counts.GetValueOrDefault(letter) + 1;
        }

        return counts;
    }

    private static Dictionary<string, int> CountValueAnswerSupport(string? answersJson, bool contrastV2)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (itemId, raw) in ParseAnswers(answersJson, contrastV2))
        {
            if (IsNeutral(raw, contrastV2))
            {
                continue;
            }

            var cat = CategoryForItem(itemId, raw, contrastV2);
            if (cat is null || !IsValueCategory(cat))
            {
                continue;
            }

            counts[cat] = counts.GetValueOrDefault(cat) + 1;
        }

        return counts;
    }

    private static Dictionary<string, int> CountCultureAnswerSupport(string? answersJson, bool contrastV2)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (itemId, raw) in ParseAnswers(answersJson, contrastV2))
        {
            if (IsNeutral(raw, contrastV2))
            {
                continue;
            }

            var cat = CategoryForItem(itemId, raw, contrastV2);
            if (cat is null || !IsCultureCategory(cat))
            {
                continue;
            }

            counts[cat] = counts.GetValueOrDefault(cat) + 1;
        }

        return counts;
    }

    private static bool TryCareerLetter(int itemId, int raw, bool contrastV2, out char letter)
    {
        letter = default;
        if (contrastV2)
        {
            var q = new PupilQuestionBankG78V2().Questions.FirstOrDefault(x => x.Id == itemId);
            return q is not null && PupilG78ContrastAnswerPhrases.TryGetCareerLetter(q, raw, out letter);
        }

        var item = new PupilQuestionBank().AllItems.FirstOrDefault(i => i.NumericId == itemId);
        if (item is null || string.IsNullOrEmpty(item.Category))
        {
            return false;
        }

        return CategoryToLetter.TryGetValue(item.Category, out letter);
    }

    private static string? CategoryForItem(int itemId, int raw, bool contrastV2)
    {
        if (contrastV2)
        {
            var q = new PupilQuestionBankG78V2().Questions.FirstOrDefault(x => x.Id == itemId);
            if (q is null)
            {
                return null;
            }

            var fact = PupilQuestionStoryParaphrase.ContrastChosenFact(q, raw);
            return fact?.Category;
        }

        return new PupilQuestionBank().AllItems.FirstOrDefault(i => i.NumericId == itemId)?.Category;
    }

    private static bool IsNeutral(int raw, bool contrastV2) => contrastV2 ? raw == 3 : raw == 3;

    private static List<(char Letter, int Score)> RiasecScoreList(RiasecScores riasec) =>
    [
        ('R', riasec.Realistic ?? 0),
        ('I', riasec.Investigative ?? 0),
        ('A', riasec.Artistic ?? 0),
        ('S', riasec.Social ?? 0),
        ('E', riasec.Enterprising ?? 0),
        ('C', riasec.Conventional ?? 0),
    ];

    private static List<(string Key, int Score)> ValueScoreList(SchwartzValuesScores v) =>
    [
        (SchwartzValuesCatalog.Autonomy, v.Autonomy ?? 0),
        (SchwartzValuesCatalog.Connection, v.Connection ?? 0),
        (SchwartzValuesCatalog.Achievement, v.Achievement ?? 0),
        (SchwartzValuesCatalog.Stability, v.Stability ?? 0),
        (SchwartzValuesCatalog.Impact, v.Impact ?? 0),
    ];

    private static List<(string Key, int Score)> CultureScoreList(CulturePersonalityScores c) =>
    [
        (CulturePersonalityCatalog.Collaboration, c.Collaboration ?? 0),
        (CulturePersonalityCatalog.Informal, c.Informal ?? 0),
        (CulturePersonalityCatalog.Autonomy, c.Autonomy ?? 0),
        (CulturePersonalityCatalog.Flexibility, c.Flexibility ?? 0),
        (CulturePersonalityCatalog.Innovation, c.Innovation ?? 0),
        (CulturePersonalityCatalog.PeopleFirst, c.PeopleFirst ?? 0),
    ];

    private static bool IsValueCategory(string cat) =>
        SchwartzValuesCatalog.CategoryCodes.Contains(cat, StringComparer.OrdinalIgnoreCase);

    private static bool IsCultureCategory(string cat) =>
        CulturePersonalityCatalog.CultureDimensionCodes.Contains(cat, StringComparer.OrdinalIgnoreCase);

    private static readonly Dictionary<string, char> CategoryToLetter = new(StringComparer.OrdinalIgnoreCase)
    {
        [CareerTestCatalog.Realistic] = 'R',
        [CareerTestCatalog.Investigative] = 'I',
        [CareerTestCatalog.Artistic] = 'A',
        [CareerTestCatalog.Social] = 'S',
        [CareerTestCatalog.Enterprising] = 'E',
        [CareerTestCatalog.Conventional] = 'C',
    };

    private static RiasecScores? DeserializeRiasec(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<RiasecScores>(json, JsonOpts);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static SchwartzValuesScores? DeserializeValues(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<SchwartzValuesScores>(json, JsonOpts);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static CulturePersonalityScores? DeserializeCulture(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<CulturePersonalityScores>(json, JsonOpts);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static Dictionary<int, int> ParseAnswers(string? json, bool contrastV2)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            var byString = JsonSerializer.Deserialize<Dictionary<string, int>>(json, JsonOpts) ?? [];
            var map = new Dictionary<int, int>();
            var bankItems = contrastV2
                ? new PupilQuestionBankG78V2().AllItems
                : new PupilQuestionBank().AllItems;
            foreach (var item in bankItems)
            {
                if (byString.TryGetValue(item.Id, out var value) && LikertAnswerJson.IsValidAnswer(value))
                {
                    map[item.NumericId] = value;
                }
            }

            return map;
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
