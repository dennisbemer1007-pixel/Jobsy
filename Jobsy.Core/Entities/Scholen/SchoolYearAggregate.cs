using Jobsy.Core.Enums;

namespace Jobsy.Core.Entities.Scholen;

/// <summary>
/// School-year aggregate (and optional platform-wide row with SchoolId null),
/// always scoped to a single <see cref="PupilQuestionSet"/>. Survives class deletion.
/// </summary>
public class SchoolYearAggregate
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public int SchoolYearStart { get; set; }
    /// <summary>Which pupil test this year/platform aggregate belongs to (never mixed).</summary>
    public PupilQuestionSet QuestionSet { get; set; }
    public int PupilCount { get; set; }
    public int StartedCount { get; set; }
    public int CompletedCount { get; set; }
    public string RiasecTop3CountsJson { get; set; } = "{}";
    public string TopValueCountsJson { get; set; } = "{}";
    public string TopCultureCountsJson { get; set; } = "{}";
    public string CompetenceBandCountsJson { get; set; } = "{}";
    public string DreamJobCountsJson { get; set; } = "{}";
    /// <summary>g78-4 competency code → pupils scoring strong (mean ≥ 3,75, index ≥ 69).</summary>
    public string CompetencyStrongCountsJson { get; set; } = "{}";
    /// <summary>g78-4 competency code → pupils scoring "om in te groeien" (mean ≤ 3,25).</summary>
    public string CompetencyGrowCountsJson { get; set; } = "{}";
    /// <summary>Pupils with a g78-4 scored result (denominator for the competency counts).</summary>
    public int CompetencyScoredCount { get; set; }
    /// <summary>Subject key → pupils that rate the subject leuk or heel leuk (Leuk ≥ 4).</summary>
    public string SubjectLikeCountsJson { get; set; } = "{}";
    /// <summary>Pupils with filled-in subject scores (denominator for the subject counts).</summary>
    public int SubjectScoredCount { get; set; }
    /// <summary>"yyyy-MM" → tests completed in that month.</summary>
    public string CompletedPerMonthJson { get; set; } = "{}";
    public DateTime SnapshotAtUtc { get; set; }
}
