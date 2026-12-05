namespace Jobsy.Core.Entities;

/// <summary>Skill label on a candidate passport (self, test, or confirmable).</summary>
public class PassportSkill
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Label { get; set; } = string.Empty;
    public string? TestName { get; set; }
    public bool HiddenFromEmployers { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public static class SkillConfirmationStatus
{
    public const string Pending = "pending";
    public const string Confirmed = "confirmed";
    public const string Declined = "declined";
    public const string Revoked = "revoked";
    public const string Expired = "expired";
}

public static class SkillConfirmationChoice
{
    public const string Yes = "yes";
    public const string Unknown = "unknown";
    public const string No = "no";
}

public class SkillConfirmationRequest
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string ReferentName { get; set; } = string.Empty;
    public string ReferentEmail { get; set; } = string.Empty;
    /// <summary>Free text: how the candidate knows this person (visible role hint).</summary>
    public string SuggestedRole { get; set; } = string.Empty;

    public string Status { get; set; } = SkillConfirmationStatus.Pending;

    public DateTime CandidateSendConsentAtUtc { get; set; }
    public DateTime CandidateProfileConsentAtUtc { get; set; }
    public string ConsentVersion { get; set; } = string.Empty;

    public DateTime? Reminder1SentAtUtc { get; set; }
    public DateTime? Reminder2SentAtUtc { get; set; }
    public DateTime? Reminder3SentAtUtc { get; set; }
    public DateTime? Reminder4SentAtUtc { get; set; }
    public DateTime? TwoWeekNoticeSentAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime ClosesAtUtc { get; set; }
}

public class SkillConfirmationRequestSkill
{
    public Guid Id { get; set; }
    public Guid RequestId { get; set; }
    public SkillConfirmationRequest Request { get; set; } = null!;
    public Guid PassportSkillId { get; set; }
    public PassportSkill PassportSkill { get; set; } = null!;
}

public class SkillConfirmationToken
{
    public Guid Id { get; set; }
    public Guid RequestId { get; set; }
    public SkillConfirmationRequest Request { get; set; } = null!;
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? UsedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class SkillConfirmationAnswer
{
    public Guid Id { get; set; }
    public Guid RequestId { get; set; }
    public SkillConfirmationRequest Request { get; set; } = null!;
    public Guid PassportSkillId { get; set; }
    public PassportSkill PassportSkill { get; set; } = null!;

    public string Choice { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public string RoleText { get; set; } = string.Empty;

    public DateTime ConfirmerTruthConsentAtUtc { get; set; }
    public DateTime ConfirmerProcessingConsentAtUtc { get; set; }

    public DateTime? ValidUntilUtc { get; set; }
    public bool HiddenFromEmployers { get; set; }
}
