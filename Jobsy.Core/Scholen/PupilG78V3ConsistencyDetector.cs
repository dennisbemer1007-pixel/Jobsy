using System.Text.Json;

namespace Jobsy.Core.Scholen;

/// <summary>Computes g78-3 soft consistency signals at session end.</summary>
public static class PupilG78V3ConsistencyDetector
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public sealed record Flags(
        IReadOnlyList<string> Pairs,
        bool Straightline,
        bool TooFast,
        bool AttentionWrong,
        bool Clear,
        bool ReviewOffered,
        bool ReviewDone);

    public static Flags Compute(
        IReadOnlyList<PupilQuestion> itemsInOrder,
        IReadOnlyDictionary<int, int> answers,
        string? answerMetaJson)
    {
        var pairs = new List<string>();
        if (Gap(Pair1()) >= PupilG78V3ConsistencyThresholds.InconsistentPairGap)
        {
            pairs.Add("pair1");
        }

        if (Gap(Pair2()) >= PupilG78V3ConsistencyThresholds.InconsistentPairGap)
        {
            pairs.Add("pair2");
        }

        var straightline = IsStraightline(itemsInOrder, answers);
        var tooFast = IsTooFast(answerMetaJson, answers.Count);
        var attentionWrong = AttentionWrong(answers);
        var clear = tooFast || straightline || attentionWrong || pairs.Count >= 2;

        return new Flags(pairs, straightline, tooFast, attentionWrong, clear, ReviewOffered: false, ReviewDone: false);

        int Gap((int a, int b) p)
        {
            if (!answers.TryGetValue(p.a, out var aa) || !answers.TryGetValue(p.b, out var bb))
            {
                return 0;
            }

            return Math.Abs(aa - bb);
        }

        static (int, int) Pair1()
            => (PupilG78V3ConsistencyThresholds.Pair1IdA, PupilG78V3ConsistencyThresholds.Pair1IdB);

        static (int, int) Pair2()
            => (PupilG78V3ConsistencyThresholds.Pair2IdA, PupilG78V3ConsistencyThresholds.Pair2IdB);
    }

    public static string Serialize(Flags flags)
        => JsonSerializer.Serialize(flags, JsonOptions);

    public static bool TryParse(string? json, out Flags flags)
    {
        flags = default!;
        if (string.IsNullOrWhiteSpace(json))
        {
            return false;
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<Flags>(json, JsonOptions);
            if (parsed is null)
            {
                return false;
            }

            flags = parsed;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool AttentionWrong(IReadOnlyDictionary<int, int> answers)
    {
        if (!answers.TryGetValue(PupilG78V3ConsistencyThresholds.AttentionItemId, out var raw))
        {
            return false;
        }

        return raw != PupilG78V3ConsistencyThresholds.AttentionExpectedAnswer;
    }

    private static bool IsStraightline(
        IReadOnlyList<PupilQuestion> itemsInOrder,
        IReadOnlyDictionary<int, int> answers)
    {
        var ordered = new List<int>();
        foreach (var q in itemsInOrder)
        {
            if (answers.TryGetValue(q.Id, out var v))
            {
                ordered.Add(v);
            }
        }

        if (ordered.Count == 0)
        {
            return false;
        }

        var groups = ordered.GroupBy(x => x).ToList();
        if (groups.Any(g => (double)g.Count() / ordered.Count >= PupilG78V3ConsistencyThresholds.StraightlineMajorityFraction))
        {
            return true;
        }

        var run = 1;
        for (var i = 1; i < ordered.Count; i++)
        {
            if (ordered[i] == ordered[i - 1])
            {
                run++;
                if (run >= PupilG78V3ConsistencyThresholds.StraightlineMinRun)
                {
                    return true;
                }
            }
            else
            {
                run = 1;
            }
        }

        return false;
    }

    private static bool IsTooFast(string? answerMetaJson, int answerCount)
    {
        if (string.IsNullOrWhiteSpace(answerMetaJson) || answerCount == 0)
        {
            return false;
        }

        try
        {
            var meta = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(answerMetaJson);
            if (meta is null || meta.Count == 0)
            {
                return false;
            }

            var durations = new List<double>();
            var underOne = 0;
            foreach (var entry in meta.Values)
            {
                if (entry.TryGetProperty("ms", out var msEl) && msEl.TryGetInt64(out var ms))
                {
                    var sec = ms / 1000.0;
                    durations.Add(sec);
                    if (sec < PupilG78V3ConsistencyThresholds.TooFastShortAnswerSeconds)
                    {
                        underOne++;
                    }
                }
            }

            if (durations.Count == 0)
            {
                return false;
            }

            durations.Sort();
            var median = durations[durations.Count / 2];
            if (median < PupilG78V3ConsistencyThresholds.TooFastMedianSeconds)
            {
                return true;
            }

            return (double)underOne / answerCount >= PupilG78V3ConsistencyThresholds.TooFastShortAnswerFraction;
        }
        catch
        {
            return false;
        }
    }
}
