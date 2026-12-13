using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>Links job competency slots to likert answers (items chosen by meaning, not whole category).</summary>
internal static class PupilG78CompetenceFromAnswers
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public static (string? Reflection, int? EvidenceItemId) PupilReflectionForEvidence(
        string slotKey,
        string jobKey,
        IReadOnlyList<int> evidenceItemIds,
        string? answersJson,
        PupilProgress? progress = null,
        ISet<int>? reservedEvidenceItemIds = null)
    {
        _ = slotKey;
        _ = jobKey;
        var contrastV2 = PupilG78ContrastAnswerPhrases.IsContrastSession(progress);
        var byId = ParseAnswers(answersJson, contrastV2);
        if (evidenceItemIds.Count == 0)
        {
            return (null, null);
        }

        var scored = new List<(int Id, int Adjusted)>();
        var answered = new List<(int Id, int Adjusted)>();
        foreach (var id in evidenceItemIds)
        {
            if (!byId.TryGetValue(id, out var raw))
            {
                continue;
            }

            var adjusted = AdjustedScore(id, raw, contrastV2);
            answered.Add((id, adjusted));
            if (adjusted >= 4)
            {
                scored.Add((id, adjusted));
            }
        }

        foreach (var id in evidenceItemIds)
        {
            if (reservedEvidenceItemIds is not null && reservedEvidenceItemIds.Contains(id))
            {
                continue;
            }

            if (!scored.Any(s => s.Id == id))
            {
                continue;
            }

            if (!byId.TryGetValue(id, out var raw))
            {
                continue;
            }

            var clause = ClauseForItem(id, byId, contrastV2);
            if (clause is null)
            {
                continue;
            }

            return (PupilG78CompetenceVerdict.ReflectionPhrase(PupilG78CompetenceVerdictKind.StrongMatch, clause), id);
        }

        var verdict = PupilG78CompetenceVerdict.ClassifyEvidence(answered, scored, contrastV2);
        return verdict is PupilG78CompetenceVerdictKind.AllebeiEven or PupilG78CompetenceVerdictKind.WeakerSide
            ? (PupilG78CompetenceVerdict.ReflectionPhrase(verdict), null)
            : (null, null);
    }

    private static string? ClauseForItem(int itemId, IReadOnlyDictionary<int, int> answers, bool contrastV2)
    {
        if (contrastV2)
        {
            var q = PupilG78QuestionBanks.ContrastQuestions(true).FirstOrDefault(x => x.Id == itemId);
            if (q is null || !answers.TryGetValue(itemId, out var raw))
            {
                return null;
            }

            return PupilG78ContrastAnswerPhrases.TryGetSubordinate(q, raw, out var sub) ? sub : null;
        }

        if (itemId is >= 9001 and <= 9015)
        {
            return PupilG78CompetenceAnswerParaphrases.TryGet(itemId, out var c) ? c : null;
        }

        return PupilG78HighAnswerParaphrases.TryGetSubordinateClause(itemId, out var subordinate) ? subordinate : null;
    }

    private static int AdjustedScore(int itemId, int raw, bool contrastV2)
    {
        if (contrastV2)
        {
            var q = PupilG78QuestionBanks.ContrastQuestions(true).FirstOrDefault(x => x.Id == itemId);
            return q is null ? raw : PupilG78ContrastAnswerPhrases.ContrastEffective(q, raw);
        }

        var item = PupilG78QuestionBanks.ForSession(false).AllItems.FirstOrDefault(i => i.NumericId == itemId);
        if (item is null)
        {
            return raw;
        }

        return item.Reverse ? LikertAnswerJson.LikertMax + LikertAnswerJson.LikertMin - raw : raw;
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
            var bankItems = PupilG78QuestionBanks.ForSession(contrastV2).AllItems;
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
