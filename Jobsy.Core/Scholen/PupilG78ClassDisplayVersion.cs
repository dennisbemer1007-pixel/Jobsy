using Jobsy.Core.Entities.Scholen;

namespace Jobsy.Core.Scholen;

/// <summary>Which groep 7/8 bank label to show for a class (create/edit set-note, ouderbrief routing).</summary>
public static class PupilG78ClassDisplayVersion
{
    public static string ResolveForClass(IEnumerable<PupilCode> codes, bool contrastEnabledForNewSessions)
    {
        foreach (var code in codes)
        {
            var pinned = code.Progress?.QuestionScoringVersion ?? code.Result?.ScoringVersion;
            if (!string.IsNullOrEmpty(pinned))
            {
                return PupilG78ScoringVersions.NormalizeOrDefault(pinned, contrastEnabledForNewSessions);
            }
        }

        return PupilG78ScoringVersions.NormalizeOrDefault(null, contrastEnabledForNewSessions);
    }
}
