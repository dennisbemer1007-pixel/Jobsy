using System.Text.Json;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Core.Scholen.PupilPassport;

/// <summary>
/// Read-only Q&amp;A for the parent portal: question and chosen answer label keys only (no Likert values or scores).
/// </summary>
public static class ParentPassportAnswersBuilder
{
    public static ParentPassportAnswersWebDto Build(PupilQuestionSetDef def, string? answersJson)
    {
        var answers = ParseAnswers(answersJson);
        var sections = new List<ParentPassportAnswerSectionDto>();

        foreach (var world in def.Worlds)
        {
            var meta = PupilWorldCatalog.Find(world.WorldKey);
            if (meta is null)
            {
                continue;
            }

            var items = new List<ParentPassportAnswerItemDto>();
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
                    continue;
                }

                items.Add(new ParentPassportAnswerItemDto(
                    item.TextKey,
                    labelKey,
                    PupilG78SessionCopy.IsV4(def.ScoringVersion) ? item.TextKeyB : null));
            }

            if (items.Count > 0)
            {
                var subtitleKey = PupilG78SessionCopy.WorldSubtitleKey(null, world.WorldKey, def.ScoringVersion);
                sections.Add(new ParentPassportAnswerSectionDto(meta.TitleKey, subtitleKey, items));
            }
        }

        return new ParentPassportAnswersWebDto(sections.Count > 0, sections);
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
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json)
                   ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
    }
}

/// <param name="QuestionTextKeyB">Right-hand sentence of a two-sided question; the answer label says left or right.</param>
public sealed record ParentPassportAnswerItemDto(string QuestionTextKey, string AnswerLabelKey, string? QuestionTextKeyB = null);

public sealed record ParentPassportAnswerSectionDto(
    string TitleKey,
    string SubtitleKey,
    IReadOnlyList<ParentPassportAnswerItemDto> Items);

public sealed record ParentPassportAnswersWebDto(
    bool Enabled,
    IReadOnlyList<ParentPassportAnswerSectionDto> Sections);
