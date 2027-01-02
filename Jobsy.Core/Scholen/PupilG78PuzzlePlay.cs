using System.Globalization;

namespace Jobsy.Core.Scholen;

/// <summary>
/// Per-pupil puzzle content for groep 7/8 break games. Same difficulty profile for everyone;
/// layout and answers differ by seed so classmates cannot copy each other.
/// </summary>
public static class PupilG78PuzzlePlay
{
    public const int ShellTypeCount = 3;
    public const int SchelpenrijChoiceCount = 4;
    public const int VuurtorenLampCount = 4;
    public const int VuurtorenPatternLength = 8;

    /// <summary>Stable seed from pupil identity, puzzle slot, and load attempt (e.g. after skip).</summary>
    public static int Seed(Guid pupilCodeId, string puzzleKey, int attempt = 0)
    {
        var key = puzzleKey.Trim().ToLowerInvariant();
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + pupilCodeId.GetHashCode();
            hash = (hash * 31) + StringComparer.OrdinalIgnoreCase.GetHashCode(key);
            hash = (hash * 31) + attempt;
            return hash;
        }
    }

    public static int AttemptFromSkipped(bool wasSkipped) => wasSkipped ? 1 : 0;

    public sealed record SchelpenrijPuzzle(
        IReadOnlyList<int> FullSequence,
        int MissingIndex,
        int Answer,
        IReadOnlyList<int> Choices);

    /// <summary>Visible shells around one gap (<c>?</c>), with four shuffled answer options.</summary>
    public static SchelpenrijPuzzle SchelpenrijPattern(int seed)
    {
        var rng = new Random(seed ^ unchecked((int)0x5C415045));
        var family = rng.Next(7);
        var length = 7 + rng.Next(2);
        var missingIndex = 1 + rng.Next(length - 2);

        var full = family switch
        {
            0 => BuildRepeatPeriod(rng, length, period: 3, phase: 0),
            1 => BuildRepeatPeriod(rng, length, period: 3, phase: 1),
            2 => BuildAabb(rng, length),
            3 => BuildAbb(rng, length),
            4 => BuildAbcb(rng, length),
            5 => BuildGrowing(rng, length),
            _ => BuildMirror(rng, length),
        };

        EnsureRichSequence(full, rng);
        var answer = full[missingIndex];
        var choices = BuildSchelpenrijChoices(full, missingIndex, answer, seed);
        return new SchelpenrijPuzzle(full, missingIndex, answer, choices);
    }

    public static IReadOnlyList<int> VisibleShells(SchelpenrijPuzzle puzzle)
    {
        var list = new List<int>(puzzle.FullSequence.Count - 1);
        for (var i = 0; i < puzzle.FullSequence.Count; i++)
        {
            if (i != puzzle.MissingIndex)
            {
                list.Add(puzzle.FullSequence[i]);
            }
        }

        return list;
    }

    private static List<int> BuildRepeatPeriod(Random rng, int length, int period, int phase)
    {
        period = Math.Clamp(period, 3, ShellTypeCount);
        var bases = PickDistinctShells(rng, ShellTypeCount);
        var seq = new List<int>(length);
        for (var i = 0; i < length; i++)
        {
            var idx = (i + phase) % period;
            seq.Add(bases[idx]);
        }

        return seq;
    }

    private static List<int> BuildAabb(Random rng, int length)
    {
        var shells = PickDistinctShells(rng, ShellTypeCount);
        var pairOrder = shells.OrderBy(_ => rng.Next()).ToList();
        var seq = new List<int>(length);
        var pairIdx = 0;
        while (seq.Count < length)
        {
            var shell = pairOrder[pairIdx % pairOrder.Count];
            seq.Add(shell);
            if (seq.Count < length)
            {
                seq.Add(shell);
            }

            pairIdx++;
        }

        return seq;
    }

    private static List<int> BuildAbb(Random rng, int length)
    {
        var a = PickDistinctShells(rng, 2);
        var first = a[0];
        var second = a[1];
        var seq = new List<int>(length);
        for (var i = 0; i < length; i++)
        {
            seq.Add(i % 3 == 0 ? first : second);
        }

        return seq;
    }

    private static List<int> BuildAbcb(Random rng, int length)
    {
        var shells = PickDistinctShells(rng, 3);
        var a = shells[0];
        var b = shells[1];
        var c = shells[2];
        var period = new[] { a, b, c, b };
        var seq = new List<int>(length);
        for (var i = 0; i < length; i++)
        {
            seq.Add(period[i % period.Length]);
        }

        return seq;
    }

    private static List<int> BuildGrowing(Random rng, int length)
    {
        var shells = PickDistinctShells(rng, ShellTypeCount);
        var seq = new List<int>(length);
        var indexInAbc = 0;
        var blockSize = 1;
        while (seq.Count < length)
        {
            for (var b = 0; b < blockSize && seq.Count < length; b++)
            {
                seq.Add(shells[indexInAbc % shells.Length]);
                indexInAbc++;
            }

            blockSize = Math.Min(blockSize + 1, ShellTypeCount);
        }

        return seq;
    }

    private static List<int> BuildMirror(Random rng, int length)
    {
        if (length % 2 == 0)
        {
            length--;
        }

        var shells = PickDistinctShells(rng, ShellTypeCount);
        var halfLen = (length + 1) / 2;
        var left = new List<int>(halfLen);
        for (var i = 0; i < halfLen; i++)
        {
            left.Add(shells[Math.Min(i, shells.Length - 1)]);
        }

        var seq = new List<int>(left);
        for (var i = left.Count - 2; i >= 0; i--)
        {
            seq.Add(left[i]);
        }

        return seq;
    }

    private static void EnsureRichSequence(List<int> seq, Random rng)
    {
        if (seq.Distinct().Count() >= 3 && !seq.All(x => x == seq[0]))
        {
            return;
        }

        var distinct = PickDistinctShells(rng, ShellTypeCount);
        for (var i = 0; i < seq.Count; i++)
        {
            seq[i] = distinct[i % distinct.Length];
        }
    }

    private static IReadOnlyList<int> BuildSchelpenrijChoices(
        IReadOnlyList<int> full,
        int missingIndex,
        int answer,
        int seed)
    {
        var fromRow = full
            .Where((shell, idx) => idx != missingIndex && shell != answer)
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .ToList();

        var distractors = new List<int>();
        foreach (var shell in fromRow)
        {
            if (distractors.Count >= SchelpenrijChoiceCount - 1)
            {
                break;
            }

            distractors.Add(shell);
        }

        while (distractors.Count < SchelpenrijChoiceCount - 1)
        {
            var fallback = full[missingIndex == 0 ? 1 : 0];
            if (fallback != answer && !distractors.Contains(fallback))
            {
                distractors.Add(fallback);
                continue;
            }

            for (var s = 1; s <= ShellTypeCount; s++)
            {
                if (s != answer && !distractors.Contains(s))
                {
                    distractors.Add(s);
                    break;
                }
            }

            if (distractors.Count < SchelpenrijChoiceCount - 1)
            {
                var repeat = fromRow.FirstOrDefault(x => x != answer);
                if (repeat == 0)
                {
                    repeat = 1 + ((answer + distractors.Count) % ShellTypeCount);
                }

                distractors.Add(repeat);
            }
        }

        var choices = new List<int>(SchelpenrijChoiceCount) { answer };
        choices.AddRange(distractors.Take(SchelpenrijChoiceCount - 1));
        ShuffleInPlace(choices, seed ^ unchecked((int)0x834F1CE3));
        return choices;
    }

    private static int[] PickDistinctShells(Random rng, int count)
    {
        count = Math.Clamp(count, 1, ShellTypeCount);
        var pool = Enumerable.Range(1, ShellTypeCount).ToList();
        ShuffleInPlace(pool, rng);
        return pool.Take(count).ToArray();
    }

    public static IReadOnlyList<string> SchatkaartDeckFaceIds(string? themeKey, int seed)
    {
        _ = themeKey;
        var faces = PupilJourneyTheme.PuzzleMatchPairIds(themeKey).ToList();
        ShuffleInPlace(faces, seed ^ unchecked((int)0x514A59C2));
        return faces;
    }

    /// <summary>Each of four colours exactly twice, order shuffled per seed.</summary>
    public static IReadOnlyList<int> VuurtorenLampPattern(int seed)
    {
        var list = new List<int>(VuurtorenPatternLength);
        for (var colour = 0; colour < VuurtorenLampCount; colour++)
        {
            list.Add(colour);
            list.Add(colour);
        }

        ShuffleInPlace(list, seed ^ unchecked((int)0x4C414D50));
        return list;
    }

    public static string VuurtorenPatternDataAttribute(IReadOnlyList<int> pattern)
        => string.Join(",", pattern.Select(i => i.ToString(CultureInfo.InvariantCulture)));

    private static void ShuffleInPlace<T>(IList<T> list, int seed)
    {
        var rng = new Random(seed);
        ShuffleInPlace(list, rng);
    }

    private static void ShuffleInPlace<T>(IList<T> list, Random rng)
    {
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
