using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Core.Scholen;

public static class PupilG78DitBenJijCoach
{
    public const string DefaultCoachLabel = "Leerling.G78.Result.Coach";

    public static string CoachCultureKey(PupilResultPageDto result, PupilProgressStateDto? progress)
    {
        var factTiles = result.Story.Tiles.Count(t => PupilG78FactTileComposer.TileHasFact(t.Explanation, "nl"));
        if (factTiles >= 2 || progress is null)
        {
            return DefaultCoachLabel;
        }

        var contrast = string.Equals(
            progress.QuestionScoringVersion,
            PupilG78ScoringVersions.V2,
            StringComparison.Ordinal);
        if (factTiles < 2 && PupilG78Signal.FractionAllebeiEven(SerializeAnswers(progress.Answers), contrast) >= 0.5)
        {
            return PupilG78FactStory.CoachAllebeiEvenKey;
        }

        return DefaultCoachLabel;
    }

    private static string? SerializeAnswers(IReadOnlyDictionary<string, int> answers)
    {
        if (answers.Count == 0)
        {
            return null;
        }

        return System.Text.Json.JsonSerializer.Serialize(answers);
    }
}
