using System.Globalization;

namespace Jobsy.Core.Scholen;

/// <summary>
/// Per-pupil puzzle content for groep 7/8 break games. Same difficulty profile for everyone;
/// layout and answers differ by seed so classmates cannot copy each other.
/// </summary>
public static class PupilG78PuzzlePlay
{
    public const int ShellTypeCount = 3;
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

    /// <summary>Schelpenrij: longer repeating pattern; last shell is the missing slot.</summary>
    public static (IReadOnlyList<int> RowBeforeQuestion, int AnswerShell) SchelpenrijPattern(int seed)
    {
        var rng = new Random(seed ^ unchecked((int)0x5C415045));
        var period = 2 + rng.Next(2);
        var baseTypes = Enumerable.Range(0, period)
            .Select(_ => 1 + rng.Next(ShellTypeCount))
            .ToArray();
        var totalLength = 7 + rng.Next(2);
        var full = new List<int>(totalLength);
        for (var i = 0; i < totalLength; i++)
        {
            full.Add(baseTypes[i % period]);
        }

        var answer = full[^1];
        var row = full.Take(full.Count - 1).ToList();
        return (row, answer);
    }

    public static IReadOnlyList<int> SchelpenrijChoiceOrder(int seed)
        => PupilJourneyTheme.SchelpenrijPatternChoicesShuffled(seed ^ unchecked((int)0x834F1CE3));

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
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}