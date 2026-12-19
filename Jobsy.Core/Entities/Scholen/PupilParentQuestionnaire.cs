namespace Jobsy.Core.Entities.Scholen;

/// <summary>Parent observer answers for the 20-item questionnaire. No pupil display name stored.</summary>
public class PupilParentQuestionnaire
{
    public Guid PupilCodeId { get; set; }
    public PupilCode? PupilCode { get; set; }

    /// <summary>JSON map item id → Likert 1..5.</summary>
    public string AnswersJson { get; set; } = "{}";

    public DateTime StartedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public int Attempt { get; set; } = 1;
}
