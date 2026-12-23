using Jobsy.Core.Enums;

namespace Jobsy.Core.Entities;

/// <summary>
/// Big Five personality scan of a candidate, kept apart from the competence scan. It is never used for vacancy
/// matching. A <see cref="QuickScanVersion"/> below 4 marks a profile taken over from the older combined scan.
/// </summary>
public class CandidatePersonalityProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string Status { get; set; } = CandidateCompetencyStatuses.Draft;
    public string AnswersJson { get; set; } = "{}";

    /// <summary>Scores per factor of the last finished scan; null until then.</summary>
    public string? ModuleScoresJson { get; set; }

    public int QuickScanVersion { get; set; } = AssessmentTestVersions.V4;

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}
