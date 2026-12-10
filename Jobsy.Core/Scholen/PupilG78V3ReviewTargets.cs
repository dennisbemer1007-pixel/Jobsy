using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Core.Scholen;

/// <summary>Which question indices to offer for g78-3 review after a clear signal.</summary>
public static class PupilG78V3ReviewTargets
{
    public static IReadOnlyList<int> FlaggedGlobalIndices(
        PupilQuestionBankG78V3 bank,
        IReadOnlyDictionary<int, int> answers,
        PupilG78V3ConsistencyDetector.Flags flags,
        IReadOnlyDictionary<string, PupilG78V3AnswerMeta.Entry> meta)
    {
        var items = bank.Questions;
        var ordered = items.Select(q => q.Id).ToList();
        var set = new HashSet<int>();

        if (flags.AttentionWrong)
        {
            AddById(set, bank, PupilG78V3ConsistencyThresholds.AttentionItemId);
        }

        if (flags.Pairs.Contains("pair1"))
        {
            AddById(set, bank, PupilG78V3ConsistencyThresholds.Pair1IdA);
            AddById(set, bank, PupilG78V3ConsistencyThresholds.Pair1IdB);
        }

        if (flags.Pairs.Contains("pair2"))
        {
            AddById(set, bank, PupilG78V3ConsistencyThresholds.Pair2IdA);
            AddById(set, bank, PupilG78V3ConsistencyThresholds.Pair2IdB);
        }

        if (flags.TooFast)
        {
            foreach (var item in items)
            {
                var key = item.Id.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (meta.TryGetValue(key, out var entry)
                    && entry.Ms < (long)(PupilG78V3ConsistencyThresholds.TooFastShortAnswerSeconds * 1000))
                {
                    set.Add(GlobalIndex(bank, item.Id));
                }
            }
        }

        if (flags.Straightline)
        {
            var runValue = FindLongestRunValue(ordered, answers);
            if (runValue is int v)
            {
                var runStart = 0;
                var runLen = 0;
                for (var i = 0; i < ordered.Count; i++)
                {
                    if (answers.TryGetValue(ordered[i], out var a) && a == v)
                    {
                        if (runLen == 0)
                        {
                            runStart = i;
                        }

                        runLen++;
                    }
                    else if (runLen >= PupilG78V3ConsistencyThresholds.StraightlineMinRun)
                    {
                        for (var j = runStart; j < runStart + runLen; j++)
                        {
                            set.Add(j);
                        }

                        runLen = 0;
                    }
                    else
                    {
                        runLen = 0;
                    }
                }

                if (runLen >= PupilG78V3ConsistencyThresholds.StraightlineMinRun)
                {
                    for (var j = runStart; j < runStart + runLen; j++)
                    {
                        set.Add(j);
                    }
                }
            }
        }

        return set.OrderBy(i => i).ToList();
    }

    private static int? FindLongestRunValue(IReadOnlyList<int> ordered, IReadOnlyDictionary<int, int> answers)
    {
        int? bestValue = null;
        var bestLen = 0;
        int? curValue = null;
        var curLen = 0;
        foreach (var id in ordered)
        {
            if (!answers.TryGetValue(id, out var a))
            {
                curValue = null;
                curLen = 0;
                continue;
            }

            if (curValue == a)
            {
                curLen++;
            }
            else
            {
                curValue = a;
                curLen = 1;
            }

            if (curLen > bestLen)
            {
                bestLen = curLen;
                bestValue = a;
            }
        }

        return bestLen >= PupilG78V3ConsistencyThresholds.StraightlineMinRun ? bestValue : null;
    }

    private static void AddById(HashSet<int> set, PupilQuestionBankG78V3 bank, int id)
    {
        set.Add(GlobalIndex(bank, id));
    }

    private static int GlobalIndex(PupilQuestionBankG78V3 bank, int id)
    {
        for (var i = 0; i < bank.Questions.Count; i++)
        {
            if (bank.Questions[i].Id == id)
            {
                return i;
            }
        }

        return 0;
    }
}
