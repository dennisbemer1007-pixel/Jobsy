namespace Jobsy.Core.Entities.Scholen;

/// <summary>Completed scoring snapshot for a pupil code. Rendered text regenerated from templates.</summary>
public class PupilResult
{
    public Guid PupilCodeId { get; set; }
    public PupilCode? PupilCode { get; set; }
    public Guid SchoolClassId { get; set; }
    public DateTime CompletedAtUtc { get; set; }
    public string CompetenceScoresJson { get; set; } = "{}";
    public string RiasecScoresJson { get; set; } = "{}";
    public string? HollandCode { get; set; }
    public string ValuesScoresJson { get; set; } = "{}";
    public string? TopValue { get; set; }
    public string? CultureScoresJson { get; set; }

    /// <summary>Big Five of groep 7/8 (g78-4). Null for tests that do not measure personality on its own.</summary>
    public string? PersonalityScoresJson { get; set; }

    public string? TopCulture { get; set; }

    /// <summary>g78-3 consistency signals (pairs, straightline, tooFast, etc.).</summary>
    public string? ConsistencyFlagsJson { get; set; }
    public string ScoringVersion { get; set; } = string.Empty;
    public string StoryTemplateVersion { get; set; } = string.Empty;
    /// <summary>Template keys, not rendered text.</summary>
    public string StoryKeysJson { get; set; } = "[]";
    public string? DreamJobKey { get; set; }
    public string? DreamJobDisplayTitle { get; set; }
    public string? FitSnapshotJson { get; set; }
}
