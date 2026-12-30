using Jobsy.Core.Rules;

namespace Jobsy.Core.Interfaces;

public interface IPlatformFeatureService
{
    Task<PlatformFeatureSnapshot> GetAsync(CancellationToken cancellationToken = default);

    Task<PlatformFeatureSnapshot> UpdateAsync(
        PlatformFeatureUpdate update,
        CancellationToken cancellationToken = default);
}

public sealed record PlatformFeatureSnapshot(
    bool VacancyContentModerationEnabled,
    bool AuthenticatorEnabled,
    string PublicWebBaseUrl,
    DateTime? UpdatedAtUtc,
    int InactiveCompanyDays = 120,
    int SessionInactivityTimeoutMinutes = 30,
    /// <summary>Inclusive last day publish is free; null = promo off.</summary>
    DateOnly? FreePublishUntil = null,
    int MinimumSessionVersion = 0,
    bool SupportAccessNotifyAdmins = false,
    bool SupportAccessNotifySubject = false,
    bool CandidateInsightsEnabled = true,
    int CandidateInsightsUnlockDays = 90,
    bool CandidateInsightsUnlockPerBranch = false,
    bool SchoolsEnabled = false,
    bool SchoolPerCodeResultsEnabled = true,
    int SchoolRetentionCutoffMonth = 7,
    int SchoolRetentionCutoffDay = 31,
    /// <summary>Default false — Ambassadeur role parked.</summary>
    bool AmbassadorsEnabled = false,
    bool EmployersEnabled = false,
    bool CandidatePassportEnabled = true,
    /// <summary>Maintenance switch (errors 05). Everyone except admins sees the 503 page.</summary>
    bool MaintenanceEnabled = false,
    DateTime? MaintenanceExpectedEndUtc = null,
    /// <summary>Admin-only note. Never returned on a public endpoint.</summary>
    string? MaintenanceNote = null,
    bool PassportPartnersEnabled = false,
    bool PassportPdfV2Enabled = false,
    bool PupilPassportV2Enabled = false,
    bool StudentPassportEnabled = false,
    bool PassportPdfDnaBlocksEnabled = true,
    bool PhoneVerificationEnabled = false,
    bool WhatsAppRemindersEnabled = false,
    bool CompactTestPdfEnabled = false,
    /// <summary>
    /// Product default is on when no settings row exists. This record default stays
    /// false so test stubs that omit the flag keep the paid checkout path.
    /// </summary>
    bool FreeCandidateTestsEnabled = false,
    bool HonestAdviceEnabled = false,
    bool FutureJobsForYouEnabled = false,
    /// <summary>Phase-2 accept, Maqqie placement, agency map radius, uren. Default false.</summary>
    bool EmployerPhase2Enabled = false,
    bool CandidateExternalVacanciesEnabled = false,
    bool ProactiveMatchingEnabled = false,
    bool TestsV2Enabled = true,
    bool TestItemExamplesEnabled = false,
    bool TestProgressInsightEnabled = false,
    bool MatchCalibrationV1Enabled = false,
    bool EmployerFitQuestionnairesEnabled = false,
    bool EmployerLoopbaanApkEnabled = false,
    string? LoopbaanApkBasisPrice = null,
    string? LoopbaanApkUitgebreidPrice = null,
    string? LoopbaanApkPriceUnit = null,
    bool KandidatenkaartEnabled = false,
    bool CompanyMapInitiativeEnabled = true,
    bool AfterMatchEnabled = false,
    bool ReferenceVerificationEnabled = false,
    bool SkillConfirmationEnabled = false,
    bool SensitiveExperienceEnabled = false,
    bool TrainingPartnersEnabled = false,
    bool UwvFeaturesEnabled = true,
    bool ActivityLogEnabled = false,
    bool CandidateCoachTonePreferencesEnabled = false,
    bool TestJourneyIllustrationEnabled = false,
    bool OnboardingFinaleV2Enabled = false,
    bool OccupationDayInLifeEnabled = true,
    bool ResearchConsentEnabled = false,
    bool TestEditModeEnabled = false,
    bool SamplePdfEnabled = false,
    bool TestDepthValueMockupEnabled = true,
    /// <summary>G78 contrast A/B questions (g78-2). Default false.</summary>
    bool G78ContrastQuestionsEnabled = false,
    /// <summary>Parent 20-question observer flow on /ouder. Default false.</summary>
    bool ParentQuestionnaireEnabled = false,
    bool MunicipalitiesEnabled = false,
    IReadOnlyList<string>? AdminOverriddenFlagKeys = null,
    int CandidateApplyPerMinuteLimit = CandidateApplyRateLimitRules.DefaultPerMinute,
    int CandidateApplyPerHourLimit = CandidateApplyRateLimitRules.DefaultPerHour,
    int CandidateApplyPerDayLimit = CandidateApplyRateLimitRules.DefaultPerDay);

/// <summary>
/// Partial platform-feature update. Null fields keep the current value (nullable = keep).
/// </summary>
public sealed record PlatformFeatureUpdate(
    bool? VacancyContentModerationEnabled = null,
    bool? AuthenticatorEnabled = null,
    string? PublicWebBaseUrl = null,
    int? InactiveCompanyDays = null,
    int? SessionInactivityTimeoutMinutes = null,
    DateOnly? FreePublishUntil = null,
    /// <summary>
    /// When true, clears <see cref="FreePublishUntil"/> (promo off). When false and
    /// <see cref="FreePublishUntil"/> is null, the existing value is preserved so partial
    /// platform-feature updates do not silently disable the launch promo.
    /// </summary>
    bool ClearFreePublishUntil = false,
    int? MinimumSessionVersion = null,
    bool? SupportAccessNotifyAdmins = null,
    bool? SupportAccessNotifySubject = null,
    bool? CandidateInsightsEnabled = null,
    int? CandidateInsightsUnlockDays = null,
    bool? CandidateInsightsUnlockPerBranch = null,
    /// <summary>Null = keep existing.</summary>
    bool? SchoolsEnabled = null,
    /// <summary>Null = keep existing.</summary>
    bool? SchoolPerCodeResultsEnabled = null,
    /// <summary>Null = keep existing.</summary>
    int? SchoolRetentionCutoffMonth = null,
    /// <summary>Null = keep existing.</summary>
    int? SchoolRetentionCutoffDay = null,
    /// <summary>Null = keep existing.</summary>
    bool? AmbassadorsEnabled = null,
    bool? EmployersEnabled = null,
    bool? CandidatePassportEnabled = null,
    /// <summary>Null = keep existing.</summary>
    bool? MaintenanceEnabled = null,
    DateTime? MaintenanceExpectedEndUtc = null,
    /// <summary>When true, clears <see cref="MaintenanceExpectedEndUtc"/> (no expected end).</summary>
    bool ClearMaintenanceExpectedEndUtc = false,
    /// <summary>Null = keep existing. Empty string clears the note.</summary>
    string? MaintenanceNote = null,
    bool? PassportPartnersEnabled = null,
    bool? PassportPdfV2Enabled = null,
    bool? PupilPassportV2Enabled = null,
    bool? StudentPassportEnabled = null,
    bool? PassportPdfDnaBlocksEnabled = null,
    bool? PhoneVerificationEnabled = null,
    bool? WhatsAppRemindersEnabled = null,
    bool? CompactTestPdfEnabled = null,
    /// <summary>Null = keep existing. Product insert default is on.</summary>
    bool? FreeCandidateTestsEnabled = null,
    /// <summary>Null = keep existing. Default false.</summary>
    bool? HonestAdviceEnabled = null,
    /// <summary>Null = keep existing. Default false.</summary>
    bool? FutureJobsForYouEnabled = null,
    /// <summary>Null = keep existing. Default false. Requires employers when ON.</summary>
    bool? EmployerPhase2Enabled = null,
    /// <summary>Null = keep existing. Default false.</summary>
    bool? CandidateExternalVacanciesEnabled = null,
    bool? ProactiveMatchingEnabled = null,
    bool? TestsV2Enabled = null,
    bool? TestItemExamplesEnabled = null,
    bool? TestProgressInsightEnabled = null,
    bool? MatchCalibrationV1Enabled = null,
    bool? EmployerFitQuestionnairesEnabled = null,
    bool? EmployerLoopbaanApkEnabled = null,
    string? LoopbaanApkBasisPrice = null,
    string? LoopbaanApkUitgebreidPrice = null,
    string? LoopbaanApkPriceUnit = null,
    bool? KandidatenkaartEnabled = null,
    bool? CompanyMapInitiativeEnabled = null,
    bool? AfterMatchEnabled = null,
    bool? ReferenceVerificationEnabled = null,
    bool? SkillConfirmationEnabled = null,
    bool? SensitiveExperienceEnabled = null,
    bool? TrainingPartnersEnabled = null,
    bool? UwvFeaturesEnabled = null,
    bool? ActivityLogEnabled = null,
    bool? CandidateCoachTonePreferencesEnabled = null,
    bool? TestJourneyIllustrationEnabled = null,
    bool? OnboardingFinaleV2Enabled = null,
    bool? OccupationDayInLifeEnabled = null,
    bool? ResearchConsentEnabled = null,
    bool? TestEditModeEnabled = null,
    bool? SamplePdfEnabled = null,
    bool? TestDepthValueMockupEnabled = null,
    bool? G78ContrastQuestionsEnabled = null,
    bool? ParentQuestionnaireEnabled = null,
    bool? MunicipalitiesEnabled = null,
    IReadOnlyList<string>? ClearAdminFlagOverrideKeys = null,
    int? CandidateApplyPerMinuteLimit = null,
    int? CandidateApplyPerHourLimit = null,
    int? CandidateApplyPerDayLimit = null);
