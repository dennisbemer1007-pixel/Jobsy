using Jobsy.Core.Enums;
using Jobsy.Core.ValueObjects;

namespace Jobsy.Core.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;

    /// <summary>Optional given name; when set with LastName, FullName is kept in sync.</summary>
    public string? FirstName { get; set; }

    /// <summary>Optional family name; when set with FirstName, FullName is kept in sync.</summary>
    public string? LastName { get; set; }

    /// <summary>Candidate phone (E.164 or NL local). Shared with employers only post-Accept via CV/PII.</summary>
    public string? PhoneNumber { get; set; }

    /// <summary>Set when the candidate proved this e-mail (code or external IdP). Null until then.</summary>
    public DateTime? EmailVerifiedAtUtc { get; set; }

    /// <summary>Set when the candidate confirmed <see cref="PhoneVerifiedE164"/> with an SMS code.</summary>
    public DateTime? PhoneVerifiedAtUtc { get; set; }

    /// <summary>Normalized phone that was verified. Cleared when the number changes.</summary>
    public string? PhoneVerifiedE164 { get; set; }

    /// <summary>Candidate consents that employers may contact via WhatsApp on the phone number.</summary>
    public bool WhatsAppContactAllowed { get; set; }

    public UserRole Role { get; set; }

    /// <summary>
    /// Primary / home company. Required for BranchManager; optional home org for other employer roles.
    /// Null for Admin and Candidate.
    /// </summary>
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }

    /// <summary>
    /// School for SchoolAdmin and Teacher. One school per staff account. Null for all other roles.
    /// </summary>
    public Guid? SchoolId { get; set; }

    /// <summary>Municipality for <see cref="UserRole.Municipality"/>. One municipality per account.</summary>
    public Guid? MunicipalityId { get; set; }

    /// <summary>Province for <see cref="UserRole.Province"/>. One province per account.</summary>
    public Guid? ProvinceId { get; set; }

    /// <summary>
    /// Acceptatie demo job seeker that only counts in this gemeente's dashboard. Never open for work,
    /// and a query filter hides it outside that gemeente's scope (talent pool, kandidatenkaart, admin
    /// statistics); never set via API/UI.
    /// </summary>
    public Guid? DemoMunicipalityId { get; set; }
    public Municipality? Municipality { get; set; }

    public DateOnly? DateOfBirth { get; set; }
    public bool OpenForWork { get; set; }

    /// <summary>Explicit opt-in for anonymous employer talent-pool visibility.</summary>
    public DateTime? TalentPoolConsentAt { get; set; }
    public string? TalentPoolConsentVersion { get; set; }

    /// <summary>Explicit consent for optional profile tests and related AI analysis.</summary>
    public DateTime? TestAiConsentAt { get; set; }
    public string? TestAiConsentVersion { get; set; }

    /// <summary>Optional consent for anonymized use of test answers in scientific research.</summary>
    public DateTime? ResearchConsentAt { get; set; }
    public string? ResearchConsentVersion { get; set; }

    public string? ResearchAgeBand { get; set; }
    public string? ResearchGender { get; set; }
    public string? ResearchEducationLevel { get; set; }
    public string? ResearchNativeLanguage { get; set; }
    public string? ResearchTestLanguage { get; set; }

    /// <summary>Parent/guardian consent required before under-16s can use protected functions.</summary>
    public DateTime? ParentalConsentAt { get; set; }
    public string? ParentalConsentEmail { get; set; }
    public string? ParentalConsentTokenHash { get; set; }
    public DateTime? ParentalConsentTokenExpiresAt { get; set; }

    /// <summary>
    /// Candidate home location for PushBom radius matching (PostGIS). Null until set.
    /// </summary>
    public GeoPoint? HomeLocation { get; set; }

    public string? PreferencesJson { get; set; }
    public bool IsEarlyAdapter { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// True only for acceptatie CLI-seeded test logins. Never set via API/UI.
    /// </summary>
    public bool IsTestAccount { get; set; }

    /// <summary>
    /// Break-glass admin provisioned from <c>SystemAdmin:*</c> env vars on startup only.
    /// Never set via API/UI; hidden from admin user lists.
    /// </summary>
    public bool IsSystemAdminAccount { get; set; }

    /// <summary>When the user accepted terms/privacy (registration or profile).</summary>
    public DateTime? TermsAcceptedAt { get; set; }
    public string? ConsentVersion { get; set; }

    /// <summary>
    /// When the candidate completed (or dismissed) the "Hoe werkt Lobsy" onboarding page.
    /// Also set when the first-login wizard (<c>/candidate/start</c>) is finished.
    /// </summary>
    public DateTime? CandidateHowToCompletedAt { get; set; }

    /// <summary>
    /// Earliest date the candidate is available for work. Null means "Direct" (available now).
    /// </summary>
    public DateOnly? AvailableFromDate { get; set; }

    /// <summary>Last successful login (local or external). Null = never logged in before.</summary>
    public DateTime? LastLoginAtUtc { get; set; }

    /// <summary>
    /// Reminder e-mails (come-back, vacancy tips, employer nudges). On until the user turns them off.
    /// Push and WhatsApp stay separate.
    /// </summary>
    public bool ReminderEmailsEnabled { get; set; } = true;

    /// <summary>
    /// Bumped when the user turns reminder e-mail back on, so older unsubscribe links stop working.
    /// </summary>
    public int MailUnsubscribeEpoch { get; set; }

    /// <summary>Data-protection encrypted TOTP seed. Never expose this value through an API.</summary>
    public string? AuthenticatorSecret { get; set; }

    /// <summary>Whether the encrypted authenticator seed has been verified with a valid TOTP.</summary>
    public bool AuthenticatorEnabled { get; set; }

    /// <summary>JSON array of SHA-256 hashes of single-use recovery codes.</summary>
    public string? RecoveryCodesHash { get; set; }

    public DateTime? AuthenticatorEnrolledAtUtc { get; set; }

    /// <summary>Consecutive wrong TOTP / recovery-code attempts since last success.</summary>
    public int MfaFailedCount { get; set; }

    /// <summary>Until when 2FA verification is temporarily blocked.</summary>
    public DateTime? MfaLockoutUntilUtc { get; set; }

    /// <summary>Last accepted TOTP time-step (replay block).</summary>
    public long? LastTotpTimeStep { get; set; }

    /// <summary>When the most recent MFA lockout mail was sent (UTC). At most one per 24 h.</summary>
    public DateTime? LastMfaLockoutMailAtUtc { get; set; }

    /// <summary>
    /// Incremented to invalidate all cookie principals (password change, logout-all, admin block).
    /// Mirrored as a claim and checked in CookieAuthenticationEvents.OnValidatePrincipal.
    /// </summary>
    public int SessionVersion { get; set; }

    /// <summary>Pending account-unsubscribe email verification code (6 digits).</summary>
    public string? UnsubscribeVerificationCode { get; set; }

    public DateTime? UnsubscribeVerificationExpiresAt { get; set; }

    /// <summary>Failed OTP guesses for the current unsubscribe code; lockout after max attempts.</summary>
    public int UnsubscribeVerificationFailedAttempts { get; set; }

    /// <summary>Pending unsubscribe reason code (see <c>AccountUnsubscribeReasons</c>).</summary>
    public string? UnsubscribeReasonCode { get; set; }

    /// <summary>Free-text explanation when reason is "other".</summary>
    public string? UnsubscribeReasonOther { get; set; }

    /// <summary>
    /// Ambassadeur who referred this candidate (via tracking code at registration / first login).
    /// </summary>
    public Guid? ReferredByAmbassadeurUserId { get; set; }
    public User? ReferredByAmbassadeurUser { get; set; }

    /// <summary>Tracking code used at attribution time (audit / display).</summary>
    public string? ReferredByAmbassadeurTrackingCode { get; set; }

    /// <summary>
    /// Extra company memberships for RegionalManager, EnterpriseManager and Intermediary.
    /// </summary>
    public ICollection<UserCompany> CompanyMemberships { get; set; } = new List<UserCompany>();

    /// <summary>External IdP bindings (Entra OID, Google sub, …).</summary>
    public ICollection<UserExternalLogin> ExternalLogins { get; set; } = new List<UserExternalLogin>();
}
