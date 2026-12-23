namespace Jobsy.Core.Entities.Scholen;

/// <summary>
/// What a parent answered about the child of this pupil code. No name of the child or the parent. Removed with the
/// code, and as soon as the child starts over or the school hands out a new parent code.
/// </summary>
public class PupilParentObserverAnswers
{
    public Guid PupilCodeId { get; set; }

    public PupilCode? PupilCode { get; set; }

    /// <summary>JSON object: question id → answer 1–5. See ParentQuestionnaireForm for the ids.</summary>
    public string AnswersJson { get; set; } = "{}";

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>The parent code that was valid when the parent answered; answers of an older code are never shown.</summary>
    public int ParentCodeVersion { get; set; }
}
