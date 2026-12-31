using Jobsy.Core.Enums;

namespace Jobsy.Core.Entities;

public class Application
{
    public Guid Id { get; set; }
    public Guid VacancyId { get; set; }
    public Vacancy Vacancy { get; set; } = null!;
    public Guid? CandidateUserId { get; set; }
    public User? CandidateUser { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string CandidateEmail { get; set; } = string.Empty;
    public string? CandidateCity { get; set; }
    public string? CandidateAddress { get; set; }
    public string PreferredTransport { get; set; } = string.Empty;
    public int EstimatedTravelMinutes { get; set; }
    public double? DistanceKm { get; set; }
    public string? PreferencesSummary { get; set; }
    /// <summary>Age at apply (years). Safe to show to employers before Accept.</summary>
    public int? CandidateAgeYears { get; set; }

    /// <summary>Date of birth snapshot at apply (shown on Lobsy-CV after PII reveal).</summary>
    public DateOnly? SnapshotDateOfBirth { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime? ConsentAcceptedAt { get; set; }
    public string? ConsentVersion { get; set; }
    public bool WorkPermitConfirmed { get; set; }
    public string? EmailVerificationCode { get; set; }
    public DateTime? EmailVerificationExpiresAt { get; set; }
    public DateTime? EmailVerifiedAt { get; set; }
    /// <summary>Failed OTP guesses for the current verification code; lockout after max attempts.</summary>
    public int EmailVerificationFailedAttempts { get; set; }
    public string? SnapshotAvailabilityJson { get; set; }
    public string? SnapshotDrivingLicenses { get; set; }
    public string? SnapshotEducations { get; set; }
    public string? SnapshotAboutMe { get; set; }
    public int CandidateEmployerCount { get; set; }

    /// <summary>Complete employer references at apply (vacancies with MinimumReferences).</summary>
    public int CandidateReferenceCount { get; set; }

    /// <summary>True when a candidate-uploaded CV was snapshotted at apply.</summary>
    public bool HasUploadedCv { get; set; }

    public ApplicationUploadedCv? UploadedCv { get; set; }

    /// <summary>Phone snapshot at apply (released with PII after Accept).</summary>
    public string? SnapshotPhoneNumber { get; set; }

    /// <summary>WhatsApp contact consent snapshot at apply.</summary>
    public bool SnapshotWhatsAppAllowed { get; set; }

    /// <summary>Home latitude at apply for Lobsy-CV map card.</summary>
    public double? SnapshotHomeLatitude { get; set; }

    /// <summary>Home longitude at apply for Lobsy-CV map card.</summary>
    public double? SnapshotHomeLongitude { get; set; }

    /// <summary>JSON array of { name, year } certificates/courses at apply.</summary>
    public string? SnapshotCertificatesJson { get; set; }

    /// <summary>
    /// JSON array of foreign-diploma evaluation facts at apply. Document bytes are never snapshotted.
    /// </summary>
    public string? SnapshotDiplomaEvaluationsJson { get; set; }

    /// <summary>Whether the candidate allows address/map on the Lobsy-CV.</summary>
    public bool SnapshotShowAddressOnCv { get; set; } = true;

    /// <summary>Optional free-text motivation on apply (separate from SnapshotAboutMe).</summary>
    public string? Motivation { get; set; }

    /// <summary>Studentnummer (verplicht bij exclusieve stageplek).</summary>
    public string? StudentNumber { get; set; }

    /// <summary>School e-mailadres (verplicht bij exclusieve stageplek).</summary>
    public string? SchoolEmail { get; set; }

    /// <summary>Opleiding (verplicht bij exclusieve stageplek).</summary>
    public string? StudyProgram { get; set; }

    /// <summary>Leerjaar (optioneel bij exclusieve stageplek).</summary>
    public string? StudyYear { get; set; }

    /// <summary>Uitkomst van exclusiviteitsvalidatie: Ok / Failed / NotApplicable.</summary>
    public string? ExclusivityValidationStatus { get; set; }

    /// <summary>True when candidate proceeded despite match score &lt; 50% (Gulden Middenweg).</summary>
    public bool ViaSafetyNet { get; set; }

    /// <summary>Persisted match percentage at apply time (0–100).</summary>
    public int? MatchPercent { get; set; }

    /// <summary>JSON snapshot of match score breakdown for employer/candidate UI.</summary>
    public string? MatchBreakdownJson { get; set; }

    /// <summary>JSON snapshot of the optional "Wie ben ik?" CV bijlage at apply.</summary>
    public string? SnapshotWhoAmIJson { get; set; }

    /// <summary>
    /// PDF attached at apply: <see cref="Rules.ApplicationAttachedDocumentRules.LobsyCv"/> or
    /// <see cref="Rules.ApplicationAttachedDocumentRules.Passport"/>. Null = legacy (paspoort when V2 on).
    /// </summary>
    public string? SnapshotAttachedDocument { get; set; }

    public DateTime CreatedAt { get; set; }

    /// <summary>Acceptatie demo application of one gemeente; a query filter hides it outside that scope. Never set via API/UI.</summary>
    public Guid? DemoMunicipalityId { get; set; }
    public DateTime? RespondedAt { get; set; }

    public ICollection<ApplicationStatusHistory> StatusHistory { get; set; } = new List<ApplicationStatusHistory>();
}
