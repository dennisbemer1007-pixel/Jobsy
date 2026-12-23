using Jobsy.Core.Entities.Scholen;

namespace Jobsy.Core.Scholen;

/// <summary>Feature flags per G78 scoring generation (passport, story, teacher).</summary>
public static class PupilG78ScoringCapabilities
{
    public static bool MeasuresWorkEnvironment(PupilResult result)
        => !string.Equals(result.ScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal);

    public static bool UsesContrastStoryPipeline(PupilResult result)
        => string.Equals(result.ScoringVersion, PupilG78ScoringVersions.V2, StringComparison.Ordinal)
           || string.Equals(result.ScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal);
}
