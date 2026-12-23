using System.Globalization;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Core.Scholen;

/// <summary>Version-aware groep 7/8 copy (counts, durations, UI keys) for pinned sessions.</summary>
public static class PupilG78SessionCopy
{
    private static readonly IPupilQuestionSetRegistry BankRegistry = new PupilQuestionSetRegistry();
    public static bool IsV4(string? scoringVersion)
        => string.Equals(scoringVersion, PupilG78ScoringVersions.V4, StringComparison.Ordinal);

    /// <summary>Both 80-question sets (g78-3 and g78-4) share duration and label.</summary>
    private static bool Has80Questions(string? scoringVersion) => IsV3(scoringVersion) || IsV4(scoringVersion);

    public static bool IsV3(string? scoringVersion)
        => string.Equals(scoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal);

    public static bool IsV2(string? scoringVersion)
        => string.Equals(scoringVersion, PupilG78ScoringVersions.V2, StringComparison.Ordinal);

    public static int TotalQuestions(string? scoringVersion)
        => TotalQuestions(BankRegistry, scoringVersion);

    public static int TotalQuestions(IPupilQuestionSetRegistry registry, string? scoringVersion)
    {
        var version = string.IsNullOrEmpty(scoringVersion)
            ? PupilG78ScoringVersions.V2
            : PupilG78ScoringVersions.NormalizeOrDefault(scoringVersion, contrastEnabledForNewSessions: true);
        return registry.GetGroep78(version).Bank.AllItems.Count;
    }

    public static int QuestionsPerPart(string? scoringVersion)
        => TotalQuestions(scoringVersion) / 4;

    public static int IslandCheckpointAnswered(string? scoringVersion)
        => IsV4(scoringVersion) ? 44 : IsV3(scoringVersion) ? 40 : 30;

    public static string DurationPhrase(string? scoringVersion)
        => Has80Questions(scoringVersion) ? PupilSessionDuration.Groep78V3 : PupilSessionDuration.Groep78;

    public static string QuestionSetLabelKey(string? scoringVersion)
        => Has80Questions(scoringVersion) ? "School.QuestionSet.Groep78" : "School.QuestionSet.Groep78.V2";

    public static string ClassSetNoteBodyKey(string? scoringVersion)
        => IsV4(scoringVersion) ? "School.Class.SetNote.G78.Body.G78V4"
            : IsV3(scoringVersion) ? "School.Class.SetNote.G78.Body" : "School.Class.SetNote.G78.Body.V2";

    public static string IslandMetaProgressKey(string? scoringVersion)
        => IsV4(scoringVersion) ? "Leerling.G78.Island.MetaProgress.G78V4"
            : IsV3(scoringVersion) ? "Leerling.G78.Island.MetaProgress.G78V3" : "Leerling.G78.Island.MetaProgress";

    public static string IslandJourneyMetaKey(string? scoringVersion)
        => IsV4(scoringVersion) ? "Leerling.G78.Island.JourneyMeta.G78V4"
            : IsV3(scoringVersion) ? "Leerling.G78.Island.JourneyMeta.G78V3" : "Leerling.G78.Island.JourneyMeta";

    public static string ResultJourneyMetaKey(string? scoringVersion)
        => Has80Questions(scoringVersion) ? "Leerling.G78.Result.JourneyMeta.G78V3" : "Leerling.G78.Result.JourneyMeta";

    public static string FormatResultJourneyMeta(string template, string? scoringVersion)
        => string.Format(CultureInfo.InvariantCulture, template, TotalQuestions(scoringVersion));

    public static string ResolveScoringVersion(
        string? progressVersion,
        PupilQuestionSet questionSet,
        IPupilQuestionSetRegistry registry,
        int totalItemsHint = 0)
    {
        if (!string.IsNullOrWhiteSpace(progressVersion))
        {
            return PupilG78ScoringVersions.NormalizeOrDefault(progressVersion, contrastEnabledForNewSessions: true);
        }

        if (questionSet == PupilQuestionSet.Groep78)
        {
            var v2Total = registry.GetGroep78(PupilG78ScoringVersions.V2).Bank.AllItems.Count;
            var v3Total = registry.GetGroep78(PupilG78ScoringVersions.V3).Bank.AllItems.Count;
            if (totalItemsHint > 0 && totalItemsHint == v3Total)
            {
                return PupilG78ScoringVersions.V3;
            }

            if (totalItemsHint > 0 && totalItemsHint == v2Total)
            {
                return PupilG78ScoringVersions.V2;
            }
        }

        return PupilG78ScoringVersions.V2;
    }

    public static string LagoonSubtitleKey(string? scoringVersion)
        => IsV3(scoringVersion) ? "Leerling.World.Lagoon.Sub.G78V3" : "Leerling.World.Lagoon.Sub";

    public static string WorldSubtitleKey(string? themeKey, string worldKey, string? scoringVersion)
    {
        if (string.Equals(worldKey, "lagune", StringComparison.OrdinalIgnoreCase))
        {
            return LagoonSubtitleKey(scoringVersion);
        }

        if (IsV4(scoringVersion)
            && string.Equals(worldKey, "vuurtoren", StringComparison.OrdinalIgnoreCase)
            && PupilJourneyTheme.WorldSubtitleKey(themeKey, worldKey) == "Leerling.World.Lighthouse.Sub")
        {
            return "Leerling.World.Lighthouse.Sub.G78V4";
        }

        return PupilJourneyTheme.WorldSubtitleKey(themeKey, worldKey);
    }

    public static int PuzzleGateQuestion(string puzzleKey, string? scoringVersion)
    {
        var key = puzzleKey.Trim().ToLowerInvariant();
        if (IsV4(scoringVersion))
        {
            return key switch
            {
                "schatkaart" => 44,
                "vuurtorenlampen" => 68,
                _ => 20,
            };
        }

        if (IsV3(scoringVersion))
        {
            return key switch
            {
                "schatkaart" => 40,
                "vuurtorenlampen" => 60,
                _ => 20,
            };
        }

        return key switch
        {
            "schatkaart" => 30,
            "vuurtorenlampen" => 45,
            _ => 15,
        };
    }

    /// <summary>Default groep 7/8 scoring version when a class has no pinned pupils yet.</summary>
    public static string DefaultNewClassVersion(bool contrastEnabledForNewSessions = true)
        => PupilG78ScoringVersions.NormalizeOrDefault(null, contrastEnabledForNewSessions);
}
