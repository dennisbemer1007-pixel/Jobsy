namespace Jobsy.Core.Entities.Scholen;

/// <summary>
/// Parent (or future observer) answers on a fixed item set for a pupil code session.
/// No pupil name stored; scoped to <see cref="PupilCodeId"/>.
/// </summary>
public class PupilParentObserverAnswers
{
    public Guid PupilCodeId { get; set; }

    public PupilCode? PupilCode { get; set; }

    /// <summary>JSON object: g78-3 item id string → likert 1–5.</summary>
    public string AnswersJson { get; set; } = "{}";

    /// <summary>When all 20 items were last completed; null while in progress.</summary>
    public DateTime? CompletedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Invalidates row when the school issues a new parent code.</summary>
    public int ParentCodeVersion { get; set; }
}
