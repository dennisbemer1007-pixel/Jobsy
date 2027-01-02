using System.Globalization;

namespace Jobsy.Core.Scholen;

/// <summary>
/// Per-pupil puzzle content for groep 7/8 break games. Same difficulty profile for everyone;
/// layout and answers differ by seed so classmates cannot copy each other.
/// </summary>
public static class PupilG78PuzzlePlay
{
    public const int ShellTypeCount = 4;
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

    public enum SchelpenrijPatternKind
    {
        RepeatPeriod,
        Aabb,
        Abb,
        Abcb,
        Growing,
        Mirror,
    }

    public sealed record SchelpenrijPuzzle(
        IReadOnlyList<int> FullSequence,
        int MissingIndex,
        int Answer,
        IReadOnlyList<int> Choices,
        SchelpenrijPatternKind Kind,
        int Period,
        IReadOnlyList<int> PatternSignature);

    /// <summary>Visible shells around one gap (<c>?</c>), with four shuffled answer options.</summary>
    public static SchelpenrijPuzzle SchelpenrijPattern(int seed)
    {
        for (var attempt = 0; attempt < 128; attempt++)
        {
            var puzzle = TryBuildSchelpenrij(seed + attempt);
            if (puzzle is not null)
            {
                return puzzle;
            }
        }

        var fallback = TryBuildSchelpenrij(seed);
        return fallback ?? throw new InvalidOperationException("Could not build schelpenrij pattern.");
    }

    /// <summary>For tests: how many shell types 1–4 are deducible at the gap (not only pattern-consistent).</summary>
    public static int CountValidShellAnswers(SchelpenrijPuzzle puzzle)
    {
        var count = 0;
        for (var shell = 1; shell <= ShellTypeCount; shell++)
        {
            if (IsDeducibleShellAnswer(puzzle, shell))
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>The correct answer is visible on a parallel tile so the pupil can derive it (not only guess “the shell not yet shown”).</summary>
    public static bool SchelpenrijAnswerIsDeducible(SchelpenrijPuzzle puzzle)
        => IsDeducibleShellAnswer(puzzle, puzzle.Answer);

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

    private static SchelpenrijPuzzle? TryBuildSchelpenrij(int seed)
    {
        var rng = new Random(seed ^ unchecked((int)0x5C415045));
        var kind = (SchelpenrijPatternKind)rng.Next(6);
        var period = 2 + rng.Next(3);
        var missingIndex = 1 + rng.Next(5);
        var minLength = MinLengthForDeducibleGap(kind, period, missingIndex);
        var length = Math.Clamp(minLength + rng.Next(Math.Max(1, 9 - minLength)), 6, 8);
        if (length < minLength)
        {
            return null;
        }

        List<int> full;
        int signaturePeriod;
        int[] signature;

        switch (kind)
        {
            case SchelpenrijPatternKind.RepeatPeriod:
                {
                    var phase = rng.Next(period);
                    full = BuildRepeatPeriod(rng, length, period, phase, out signature);
                    signaturePeriod = period;
                    break;
                }
            case SchelpenrijPatternKind.Aabb:
                full = BuildAabb(rng, length);
                signaturePeriod = 2;
                signature = [];
                break;
            case SchelpenrijPatternKind.Abb:
                full = BuildAbb(rng, length, out signature);
                signaturePeriod = 3;
                break;
            case SchelpenrijPatternKind.Abcb:
                full = BuildAbcb(rng, length, out signature);
                signaturePeriod = 4;
                break;
            case SchelpenrijPatternKind.Growing:
                full = BuildGrowing(rng, length, out signature);
                signaturePeriod = ShellTypeCount;
                break;
            default:
                full = BuildMirror(rng, length);
                signaturePeriod = 0;
                signature = [];
                break;
        }

        EnsureRichSequence(full, rng);
        if (full.Count < 6 || full.Distinct().Count() < 2)
        {
            return null;
        }

        missingIndex = Math.Clamp(missingIndex, 1, full.Count - 2);
        if (full.Count < MinLengthForDeducibleGap(kind, signaturePeriod, missingIndex))
        {
            return null;
        }

        var answer = full[missingIndex];
        var puzzle = new SchelpenrijPuzzle(
            full,
            missingIndex,
            answer,
            BuildSchelpenrijChoices(seed),
            kind,
            signaturePeriod,
            signature);

        if (!SchelpenrijAnswerIsDeducible(puzzle) || CountValidShellAnswers(puzzle) != 1)
        {
            return null;
        }

        if (puzzle.Choices.Distinct().Count() != SchelpenrijChoiceCount)
        {
            return null;
        }

        if (!puzzle.Choices.Contains(answer))
        {
            return null;
        }

        var visible = VisibleShells(puzzle);
        if (visible.Distinct().Count() < 3 || visible.All(x => x == visible[0]))
        {
            return null;
        }

        return puzzle;
    }

    private static bool IsDeducibleShellAnswer(SchelpenrijPuzzle puzzle, int shell)
    {
        if (!ConsistentWithVisiblePattern(puzzle, shell))
        {
            return false;
        }

        return HasParallelVisibleShell(puzzle, shell);
    }

    private static bool ConsistentWithVisiblePattern(SchelpenrijPuzzle puzzle, int shell)
    {
        for (var j = 0; j < puzzle.FullSequence.Count; j++)
        {
            if (j == puzzle.MissingIndex)
            {
                continue;
            }

            if (!SharePatternSlot(puzzle, j, puzzle.MissingIndex))
            {
                continue;
            }

            if (puzzle.FullSequence[j] != shell)
            {
                return false;
            }
        }

        var trial = puzzle.FullSequence.ToList();
        trial[puzzle.MissingIndex] = shell;
        return MatchesPattern(puzzle.Kind, puzzle.Period, puzzle.PatternSignature, trial);
    }

    private static bool HasParallelVisibleShell(SchelpenrijPuzzle puzzle, int shell)
    {
        for (var j = 0; j < puzzle.FullSequence.Count; j++)
        {
            if (j == puzzle.MissingIndex)
            {
                continue;
            }

            if (!SharePatternSlot(puzzle, j, puzzle.MissingIndex))
            {
                continue;
            }

            if (puzzle.FullSequence[j] == shell)
            {
                return true;
            }
        }

        return false;
    }

    private static int MinLengthForDeducibleGap(SchelpenrijPatternKind kind, int period, int missingIndex)
    {
        return kind switch
        {
            SchelpenrijPatternKind.RepeatPeriod => period + (missingIndex % period) + 1,
            SchelpenrijPatternKind.Abcb => 4 + (missingIndex % 4) + 1,
            SchelpenrijPatternKind.Abb => 3 + (missingIndex % 3) + 1,
            SchelpenrijPatternKind.Aabb => missingIndex + (missingIndex % 2) + 2,
            SchelpenrijPatternKind.Mirror => missingIndex + 1,
            _ => 6,
        };
    }

    private static bool SharePatternSlot(SchelpenrijPuzzle puzzle, int j, int missingIndex)
    {
        var n = puzzle.FullSequence.Count;
        return puzzle.Kind switch
        {
            SchelpenrijPatternKind.RepeatPeriod => RepeatSlotIndex(puzzle, j) == RepeatSlotIndex(puzzle, missingIndex),
            SchelpenrijPatternKind.Abcb => j % 4 == missingIndex % 4,
            SchelpenrijPatternKind.Abb => j % 3 == missingIndex % 3,
            SchelpenrijPatternKind.Aabb => PairIndex(j) == PairIndex(missingIndex),
            SchelpenrijPatternKind.Mirror => j == n - 1 - missingIndex,
            SchelpenrijPatternKind.Growing => GrowingSlotKey(puzzle, j) == GrowingSlotKey(puzzle, missingIndex),
            _ => false,
        };
    }

    private static int RepeatSlotIndex(SchelpenrijPuzzle puzzle, int index)
    {
        var phase = puzzle.PatternSignature.Count > 0 ? puzzle.PatternSignature[0] : 0;
        return (index + phase) % puzzle.Period;
    }

    private static int PairIndex(int index) => index / 2;

    private static int GrowingSlotKey(SchelpenrijPuzzle puzzle, int index)
    {
        var shells = puzzle.PatternSignature;
        if (shells.Count < 1)
        {
            return index;
        }

        var indexInAbc = 0;
        var blockSize = 1;
        var pos = 0;
        while (pos < puzzle.FullSequence.Count)
        {
            for (var b = 0; b < blockSize && pos < puzzle.FullSequence.Count; b++)
            {
                if (pos == index)
                {
                    return indexInAbc % shells.Count;
                }

                pos++;
                indexInAbc++;
            }

            blockSize = Math.Min(blockSize + 1, ShellTypeCount);
        }

        return index;
    }

    private static bool MatchesPattern(
        SchelpenrijPatternKind kind,
        int period,
        IReadOnlyList<int> signature,
        IReadOnlyList<int> seq)
    {
        return kind switch
        {
            SchelpenrijPatternKind.RepeatPeriod => MatchesRepeatPeriod(seq, period, signature),
            SchelpenrijPatternKind.Aabb => MatchesAabb(seq),
            SchelpenrijPatternKind.Abb => MatchesAbb(seq, signature),
            SchelpenrijPatternKind.Abcb => MatchesAbcb(seq, signature),
            SchelpenrijPatternKind.Growing => MatchesGrowing(seq, signature),
            SchelpenrijPatternKind.Mirror => MatchesMirror(seq),
            _ => false,
        };
    }

    private static bool MatchesRepeatPeriod(IReadOnlyList<int> seq, int period, IReadOnlyList<int> signature)
    {
        if (signature.Count < 1 + period)
        {
            return false;
        }

        var phase = signature[0];
        var bases = signature.Skip(1).Take(period).ToArray();
        for (var i = 0; i < seq.Count; i++)
        {
            var idx = (i + phase) % period;
            if (seq[i] != bases[idx])
            {
                return false;
            }
        }

        return true;
    }

    private static bool MatchesAabb(IReadOnlyList<int> seq)
    {
        if (seq.Count < 2)
        {
            return false;
        }

        for (var i = 0; i < seq.Count - 1; i += 2)
        {
            if (seq[i] != seq[i + 1])
            {
                return false;
            }
        }

        if (seq.Count % 2 == 1)
        {
            return seq[^1] == seq[^2];
        }

        return true;
    }

    private static bool MatchesAbb(IReadOnlyList<int> seq, IReadOnlyList<int> signature)
    {
        if (signature.Count < 2 || seq.Count < 2)
        {
            return false;
        }

        var a = signature[0];
        var b = signature[1];
        for (var i = 0; i < seq.Count; i++)
        {
            var expected = i % 3 == 0 ? a : b;
            if (seq[i] != expected)
            {
                return false;
            }
        }

        return true;
    }

    private static bool MatchesAbcb(IReadOnlyList<int> seq, IReadOnlyList<int> signature)
    {
        if (signature.Count < 3)
        {
            return false;
        }

        var period = new[] { signature[0], signature[1], signature[2], signature[1] };
        for (var i = 0; i < seq.Count; i++)
        {
            if (seq[i] != period[i % period.Length])
            {
                return false;
            }
        }

        return true;
    }

    private static bool MatchesGrowing(IReadOnlyList<int> seq, IReadOnlyList<int> signature)
    {
        if (signature.Count < 1)
        {
            return false;
        }

        var shells = signature.ToArray();
        var indexInAbc = 0;
        var blockSize = 1;
        var pos = 0;
        while (pos < seq.Count)
        {
            for (var b = 0; b < blockSize && pos < seq.Count; b++)
            {
                if (seq[pos] != shells[indexInAbc % shells.Length])
                {
                    return false;
                }

                pos++;
                indexInAbc++;
            }

            blockSize = Math.Min(blockSize + 1, ShellTypeCount);
        }

        return pos == seq.Count;
    }

    private static bool MatchesMirror(IReadOnlyList<int> seq)
    {
        if (seq.Count < 2)
        {
            return false;
        }

        for (var i = 0; i < seq.Count; i++)
        {
            if (seq[i] != seq[seq.Count - 1 - i])
            {
                return false;
            }
        }

        return true;
    }

    private static List<int> BuildRepeatPeriod(Random rng, int length, int period, int phase, out int[] signature)
    {
        period = Math.Clamp(period, 2, 4);
        var bases = PickDistinctShells(rng, period);
        signature = new int[1 + period];
        signature[0] = phase;
        for (var i = 0; i < period; i++)
        {
            signature[i + 1] = bases[i];
        }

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

    private static List<int> BuildAbb(Random rng, int length, out int[] signature)
    {
        var picked = PickDistinctShells(rng, 2);
        signature = [picked[0], picked[1]];
        var first = picked[0];
        var second = picked[1];
        var seq = new List<int>(length);
        for (var i = 0; i < length; i++)
        {
            seq.Add(i % 3 == 0 ? first : second);
        }

        return seq;
    }

    private static List<int> BuildAbcb(Random rng, int length, out int[] signature)
    {
        var shells = PickDistinctShells(rng, 3);
        signature = [shells[0], shells[1], shells[2]];
        var period = new[] { shells[0], shells[1], shells[2], shells[1] };
        var seq = new List<int>(length);
        for (var i = 0; i < length; i++)
        {
            seq.Add(period[i % period.Length]);
        }

        return seq;
    }

    private static List<int> BuildGrowing(Random rng, int length, out int[] signature)
    {
        signature = PickDistinctShells(rng, ShellTypeCount);
        var seq = new List<int>(length);
        var indexInAbc = 0;
        var blockSize = 1;
        while (seq.Count < length)
        {
            for (var b = 0; b < blockSize && seq.Count < length; b++)
            {
                seq.Add(signature[indexInAbc % signature.Length]);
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

    private static IReadOnlyList<int> BuildSchelpenrijChoices(int seed)
    {
        var choices = Enumerable.Range(1, ShellTypeCount).ToList();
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
