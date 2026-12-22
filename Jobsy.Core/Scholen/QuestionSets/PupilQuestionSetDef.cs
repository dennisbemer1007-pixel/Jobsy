using Jobsy.Core.Enums;

namespace Jobsy.Core.Scholen.QuestionSets;

public sealed record PupilWorldPlan(string WorldKey, int ItemCount);

public sealed record PupilPuzzleSlot(int AfterItem, string PuzzleKey);

/// <summary>Outcome stored for a puzzle break (filled from 07).</summary>
public enum PupilPuzzleStatus
{
    Done = 1,
    Skipped = 2
}

public enum PupilAnswerScaleKind
{
    /// <summary>The one scale of the whole set (<see cref="PupilQuestionSetDef.AnswerLabels"/>).</summary>
    Default = 0,
    Agreement = 1,
    Interest = 2,
    Frequency = 3,

    /// <summary>Two equal statements, left and right; 3 is in the middle.</summary>
    Preference = 4
}

/// <summary>Question above the answers plus the five answer words of one world.</summary>
public sealed record PupilAnswerScale(
    PupilAnswerScaleKind Kind,
    string? PromptKey,
    IReadOnlyList<(int Value, string Key)> Labels);

/// <summary>
/// Immutable description of one pupil test (groep 7/8 or VO).
/// All numeric shell constants (island, plates, cheer) live here — never hardcoded in the flow.
/// </summary>
public sealed record PupilQuestionSetDef(
    PupilQuestionSet Set,
    string Key,
    string ScoringVersion,
    IPupilQuestionBank Bank,
    IReadOnlyList<PupilWorldPlan> Worlds,
    int IslandAfter,
    IReadOnlyList<PupilPuzzleSlot> PuzzleSlots,
    IReadOnlyList<(int Value, string Key)> AnswerLabels,
    int ItemsPerPlate,
    int PlateCount,
    string CheerKeyPrefix,
    int CheerCount,
    bool PartBreakAfterIsland,
    string StartTimeKey,
    string LabelKey,
    IReadOnlyDictionary<string, PupilAnswerScale>? WorldAnswerScales = null)
{
    /// <summary>Answer scale of a world; sets without scales per world use <see cref="AnswerLabels"/> everywhere.</summary>
    public PupilAnswerScale AnswerScaleFor(string? worldKey)
        => worldKey is not null && WorldAnswerScales?.TryGetValue(worldKey, out var scale) == true
            ? scale
            : new PupilAnswerScale(PupilAnswerScaleKind.Default, null, AnswerLabels);

    public int PlatesShed(int answeredCount)
        => Math.Clamp(answeredCount / ItemsPerPlate, 0, PlateCount);

    public int SceneDepth(int answeredCount)
    {
        if (answeredCount <= 0)
        {
            return 0;
        }

        if (answeredCount >= Bank.AllItems.Count)
        {
            return 11;
        }

        return Math.Clamp(1 + answeredCount / ItemsPerPlate, 1, 10);
    }

    public string CheerKey(int answeredCount)
        => CheerKeyPrefix + (((answeredCount / ItemsPerPlate) % CheerCount) + 1)
            .ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Questions between puzzle breaks (first slot's <c>AfterItem</c>, e.g. 15 for g78-2, 20 for g78-3).</summary>
    public int PuzzleInterval =>
        PuzzleSlots.Count > 0
            ? PuzzleSlots[0].AfterItem
            : Worlds.Count > 0
                ? Worlds[0].ItemCount
                : 15;

    public string? WorldOf(int globalIndex)
        => Bank.GetByGlobalIndex(globalIndex)?.WorldKey;

    public int IndexInWorld(int globalIndex)
        => Bank.GetByGlobalIndex(globalIndex)?.IndexInWorld ?? 0;

    /// <summary>
    /// Journey rail keys: test worlds from this def with the shared Pauze-eiland
    /// inserted after the world that reaches <see cref="IslandAfter"/>.
    /// </summary>
    public IReadOnlyList<string> RailWorldKeys()
    {
        var keys = new List<string>(Worlds.Count + 1);
        var cumulative = 0;
        var islandInserted = false;
        foreach (var world in Worlds)
        {
            keys.Add(world.WorldKey);
            cumulative += world.ItemCount;
            if (!islandInserted && cumulative >= IslandAfter)
            {
                keys.Add("pauze-eiland");
                islandInserted = true;
            }
        }

        if (!islandInserted)
        {
            keys.Add("pauze-eiland");
        }

        return keys;
    }
}
