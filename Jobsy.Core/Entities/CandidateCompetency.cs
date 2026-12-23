using Jobsy.Core.Enums;

namespace Jobsy.Core.Entities;

/// <summary>
/// Competence Quick-Scan (25 Big Five items) for one candidate.
/// Career interests live in <see cref="CandidateCareerInterest"/>.
/// </summary>
public class CandidateCompetency
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary><c>Draft</c> or <c>Completed</c>.</summary>
    public string Status { get; set; } = CandidateCompetencyStatuses.Draft;

    /// <summary>JSON object of question id → Likert 1–5, e.g. <c>{"1":4,"2":5}</c>.</summary>
    public string AnswersJson { get; set; } = "{}";

    public int? SamenwerkenPercent { get; set; }
    public int? ResultaatgerichtheidPercent { get; set; }
    public int? StressbestendigheidPercent { get; set; }
    public int? InnovatiePercent { get; set; }
    public int? ExtraversiePercent { get; set; }

    /// <summary>Legacy RIASEC tags from the combined Quick-Scan; new data lives on <see cref="CandidateCareerInterest"/>.</summary>
    public string RiasecTagsJson { get; set; } = "[]";

    /// <summary>JSON array of competence match tags for talent-pool search.</summary>
    public string MatchTagsJson { get; set; } = "[]";

    /// <summary>All scales of the separate module (v4). Null for results made with an older version.</summary>
    public string? ModuleScoresJson { get; set; }

    public int QuickScanVersion { get; set; } = AssessmentTestVersions.V1;

    /// <summary>Max answered item count ever saved for this row (per version catalog).</summary>
    public int QuickScanHighestAnswered { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}

public static class CandidateCompetencyStatuses
{
    public const string Draft = "Draft";
    public const string Completed = "Completed";

    public static bool IsCompleted(string? status)
        => string.Equals(status, Completed, StringComparison.OrdinalIgnoreCase);
}
