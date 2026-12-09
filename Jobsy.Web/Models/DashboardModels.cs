namespace Jobsy.Web.Models;

public class CompanySummary
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string KvkNumber { get; set; } = string.Empty;
    public string? KvkEstablishmentId { get; set; }
    public string KvkVerificationStatus { get; set; } = "Verified";
    /// <summary>Lobsy company verification (Unverified/Pending/Verified/Rejected).</summary>
    public string VerificationStatus { get; set; } = "Verified";
    public decimal TokenBalance { get; set; }
    public int ActiveVacancies { get; set; }
    public Guid? ParentCompanyId { get; set; }
    public bool TokensManagedByEnterprise { get; set; }
    public bool CsvBatchImportEnabled { get; set; }
    public bool LoopbaanApkEnabled { get; set; }
    public bool DirectContactEnabled { get; set; }
    public bool ContactPreferMail { get; set; }
    public bool ContactPreferPhone { get; set; }
    public bool ContactPreferWhatsApp { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactWhatsApp { get; set; }
    public string? PreferredPaymentMethod { get; set; }
    public bool RequireEmailVerificationForApplications { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

public class CompanyBillingHistoryItem
{
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public Guid CheckoutId { get; set; }
    public string? PaymentMethod { get; set; }
    public string PaymentMethodLabel { get; set; } = string.Empty;
    public int PackSize { get; set; }
    public decimal AmountExVatEuro { get; set; }
    public decimal VatAmountEuro { get; set; }
    public decimal TotalAmountEuro { get; set; }
    public DateTime IssuedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class CompanyApiKeyItem
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string KeyPrefix { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminApiKeyItem
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string KeyPrefix { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GeneratedApiKeyItem
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string KeyPrefix { get; set; } = string.Empty;
    public string PlaintextKey { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Warning { get; set; } = string.Empty;
}

public class EmailApiKeyResultItem
{
    public Guid LinkId { get; set; }
    public string RecipientEmail { get; set; } = string.Empty;
    public bool Sent { get; set; }
}

public class TokenBalance
{
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Guid? ParentCompanyId { get; set; }
    public bool TokensManagedByEnterprise { get; set; }
}

public class ApplicationItem
{
    public Guid Id { get; set; }
    public Guid VacancyId { get; set; }
    public string VacancyTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string CandidateName { get; set; } = string.Empty;
    public string CandidateEmail { get; set; } = string.Empty;
    public string PreferredTransport { get; set; } = string.Empty;
    public int EstimatedTravelMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime? RespondedAt { get; set; }
    public string? LocationLabel { get; set; }
    public string? PictureUrl { get; set; }
    public string? PictureKind { get; set; }
    public List<ApplicationTimelineStepItem>? Timeline { get; set; }
    public string? NextStepKey { get; set; }
    public bool LegacyNoHistory { get; set; }
    public bool VacancyClosed { get; set; }
    public bool IsInitiative { get; set; }
    public bool IsAutoDeclinedInitiative { get; set; }
    public string? TimelineClosingKey { get; set; }
    public ApplicationAfterMatchSummaryItem? AfterMatch { get; set; }
}

public class ApplicationAfterMatchSummaryItem
{
    public string InterviewStatus { get; set; } = string.Empty;
    public int UnreadMessageCount { get; set; }
    public int OpenSlotCount { get; set; }
    public DateTime? ScheduledStartUtc { get; set; }
    public DateTime? ScheduledEndUtc { get; set; }
    public DateTime? AcceptedAtUtc { get; set; }
    public string? LastMessagePreview { get; set; }
    public bool LastMessageFromCandidate { get; set; }
    public DateTime? LastMessageAtUtc { get; set; }
    public string? LastCancelReason { get; set; }
    public bool? LastCancelByEmployer { get; set; }
}

public class ApplicationTimelineStepItem
{
    public string Key { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public DateTime? OccurredAtUtc { get; set; }
    public string LabelKey { get; set; } = string.Empty;
}

public class ApplyResultItem
{
    public ApplicationItem Application { get; set; } = new();
    public bool ConfirmationEmailQueued { get; set; }
    public bool AuthenticatorStubUsed { get; set; }
    public bool RequiresVerification { get; set; }
    public bool VerificationCodeSent { get; set; }
    public EmployerDirectContactItem? DirectContact { get; set; }
    public bool RequiresSafetyNetConfirmation { get; set; }
    public int? MatchPercent { get; set; }
    public string? MatchBreakdownJson { get; set; }
    public string? SafetyNetMessage { get; set; }
    public bool ConfirmationLoggedToStub { get; set; }
}

public class EmployerDirectContactItem
{
    public bool Available { get; set; }
    public bool OfferMail { get; set; }
    public bool OfferPhone { get; set; }
    public bool OfferWhatsApp { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? WhatsAppUrl { get; set; }
    public string? WhatsAppNumber { get; set; }
}

public class VacancyContactPreferenceItem
{
    public Guid VacancyId { get; set; }
    public bool OverrideContactPreference { get; set; }
    public bool DirectContactEnabled { get; set; }
    public bool ContactPreferMail { get; set; }
    public bool ContactPreferPhone { get; set; }
    public bool ContactPreferWhatsApp { get; set; }
}

public class VacancyEmailVerificationItem
{
    public Guid VacancyId { get; set; }
    public bool RequireEmailVerification { get; set; }
}

public class UserNotificationItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? DeepLink { get; set; }
    public string? ActionLabel { get; set; }
    public string? ActionUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ReadAtUtc { get; set; }
    public string? RelatedEntityType { get; set; }
    public Guid? RelatedEntityId { get; set; }
}

public class CandidateActionResultItem
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? WithdrawnCount { get; set; }
}

public class EmployerApplicationItem
{
    public Guid Id { get; set; }
    public Guid VacancyId { get; set; }
    public string VacancyTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string PreferredTransport { get; set; } = string.Empty;
    public int EstimatedTravelMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime? RespondedAt { get; set; }
    public string? CandidateCity { get; set; }
    public double? DistanceKm { get; set; }
    public string? PreferencesSummary { get; set; }
    public string? CandidateName { get; set; }
    public string? CandidateEmail { get; set; }
    public string? CandidateAddress { get; set; }
    public bool PiiRevealed { get; set; }
    public bool WorkPermitConfirmed { get; set; }
    public string? SnapshotAvailabilityJson { get; set; }
    public string? SnapshotDrivingLicenses { get; set; }
    public string? SnapshotEducations { get; set; }
    public string? SnapshotAboutMe { get; set; }
    public int CandidateEmployerCount { get; set; }
    public bool ViaSafetyNet { get; set; }
    public string? Motivation { get; set; }
    public bool LegalEligible { get; set; } = true;
    public string? StudentNumber { get; set; }
    public string? SchoolEmail { get; set; }
    public string? StudyProgram { get; set; }
    public string? StudyYear { get; set; }
    public string? ExclusivityValidationStatus { get; set; }
    public bool CvPdfAvailable { get; set; }
    public string? CandidatePhone { get; set; }
    public bool WhatsAppContactAllowed { get; set; }
    public bool? YouthWageApplies { get; set; }
    public string? AvailabilitySummary { get; set; }
    public bool UploadedCvAvailable { get; set; }
    public int CandidateReferenceCount { get; set; }
    public string? AttachedDocumentKind { get; set; }
}

public class TokenPackItem
{
    public int PackSize { get; set; }
    public decimal PriceEuro { get; set; }
}

public class TokenSpendCostItem
{
    public string Reason { get; set; } = string.Empty;
    public decimal CostTokens { get; set; }
}

public class TokenLogItem
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal OldBalance { get; set; }
    public decimal NewBalance { get; set; }
    public string? Note { get; set; }
    public Guid? VacancyId { get; set; }
    public Guid? BranchCompanyId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ActorName { get; set; }
}

public class CheckoutResult
{
    public string PaymentId { get; set; } = string.Empty;
    public string CheckoutUrl { get; set; } = string.Empty;
    public int PackSize { get; set; }
    public decimal AmountEuro { get; set; }
    public bool IsStub { get; set; }
    public Guid CheckoutId { get; set; }
    public string? PaymentMethod { get; set; }
}

public class CompleteCheckoutResult
{
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Guid CheckoutId { get; set; }
    public PendingActionResult? PendingAction { get; set; }
}

public class PendingActionResult
{
    public Guid VacancyId { get; set; }
    public string Action { get; set; } = string.Empty;
    public bool Succeeded { get; set; }
    public string? Message { get; set; }
    public int PushBomRecipientCount { get; set; }
}

public class TokenTopUpQuote
{
    public Guid CompanyId { get; set; }
    public decimal Balance { get; set; }
    public decimal RequiredTokens { get; set; }
    public decimal Deficit { get; set; }
    public int ExactMatchTokens { get; set; }
    public decimal ExactMatchPriceEuro { get; set; }
    public List<TokenPackItem> BulkPacks { get; set; } = [];
}

public class InsufficientTokensInfo
{
    public string Code { get; set; } = "InsufficientTokens";
    public string Message { get; set; } = string.Empty;
    public Guid CompanyId { get; set; }
    public Guid VacancyId { get; set; }
    public string Action { get; set; } = string.Empty;
    public decimal RequiredTokens { get; set; }
    public decimal Balance { get; set; }
    public decimal Deficit { get; set; }
    public bool Highlight { get; set; }
    public bool PushBom { get; set; }
    public bool Extend { get; set; }
}

public class PendingActionCheckoutRequest
{
    public Guid VacancyId { get; set; }
    public string Action { get; set; } = string.Empty;
    public bool Highlight { get; set; }
    public bool PushBom { get; set; }
    public bool Extend { get; set; }
    public decimal? RequiredTokens { get; set; }
}

public class KvkEstablishmentsLookupResult
{
    public string Status { get; set; } = "Ok";
    public string? Message { get; set; }
    public List<KvkEstablishmentItem> Establishments { get; set; } = [];

    public bool IsUnavailable =>
        Status.Equals("Unavailable", StringComparison.OrdinalIgnoreCase);
}

public class KvkSearchHitItem
{
    public string KvkNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Place { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int? VestigingCount { get; set; }
    public bool IsOnLobsy { get; set; }
}

public class KvkSearchResultItem
{
    public string Status { get; set; } = "NotFound";
    public int Total { get; set; }
    public List<KvkSearchHitItem> Hits { get; set; } = [];
    public string? Message { get; set; }
}

public class KvkAddressLineItem
{
    public string Street { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;
    public string? HouseLetter { get; set; }
    public string Postcode { get; set; } = string.Empty;
    public string Place { get; set; } = string.Empty;
    public string FormattedLine { get; set; } = string.Empty;
}

public class KvkEstablishmentProfileItem
{
    public string KvkNumber { get; set; } = string.Empty;
    public string EstablishmentNumber { get; set; } = string.Empty;
    public string KvkEstablishmentId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsInUse { get; set; }
    public List<string> SbiCodes { get; set; } = [];
    public KvkAddressLineItem? VisitingAddress { get; set; }
    public KvkAddressLineItem? PostalAddress { get; set; }
}

public class KvkCompanyProfileItem
{
    public string Status { get; set; } = "NotFound";
    public string KvkNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? LegalForm { get; set; }
    public List<string> SbiCodes { get; set; } = [];
    public List<string> Websites { get; set; } = [];
    public List<KvkEstablishmentProfileItem> Establishments { get; set; } = [];
    public string? Message { get; set; }
}

public class KvkEstablishmentItem
{
    public string KvkNumber { get; set; } = string.Empty;
    public string EstablishmentNumber { get; set; } = string.Empty;
    public string KvkEstablishmentId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsInUse { get; set; }
    public List<string>? SbiCodes { get; set; }

    public bool IsIntermediarySbi =>
        SbiCodes?.Any(s =>
        {
            var digits = new string((s ?? "").Where(char.IsDigit).ToArray());
            return digits.StartsWith("78", StringComparison.Ordinal);
        }) == true;
}

public class RegistrationSubmitResult
{
    public Guid RegistrationId { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool RequiresTakeover { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ActivationUrl { get; set; }
    public DateTime? VerificationExpiresAt { get; set; }
}

public class RegistrationActivationResult
{
    public Guid RegistrationId { get; set; }
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public Guid? CompanyId { get; set; }
    public List<Guid> CompanyIds { get; set; } = [];
    public Guid? OrganizationCompanyId { get; set; }
    public Guid? BranchCompanyId { get; set; }
    public bool UsedChosenPassword { get; set; }
    public bool EmailVerifiedAwaitingTakeover { get; set; }
    public bool WelcomeTokenGranted { get; set; }
    public DateOnly? FreePublishUntil { get; set; }
    public string? SessionToken { get; set; }
    public bool InstantlyVerified { get; set; }
    public string? PreferredLoginProvider { get; set; }
    public string? PostActivationWebPath { get; set; }
}

public class RegistrationReferralItem
{
    public string? Code { get; set; }
    public string? Source { get; set; }
    public Guid? SalesManagerUserId { get; set; }
    public bool IsPartnerCode { get; set; }
    public bool IsKnown { get; set; }
}

public class TakeoverInboxItem
{
    public Guid TakeoverId { get; set; }
    public Guid RegistrationId { get; set; }
    public Guid TargetCompanyId { get; set; }
    public string TargetCompanyName { get; set; } = string.Empty;
    public string KvkEstablishmentId { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string RequesterEmail { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class TakeoverDecisionResult
{
    public Guid TakeoverId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Guid? OrganizationCompanyId { get; set; }
    public Guid? BranchCompanyId { get; set; }
}

public sealed record AccessRequestSubmitModel(
    string KvkNumber,
    string? KvkEstablishmentId,
    string RequestedRole,
    string RequesterName,
    string? RequesterFunction,
    string RequesterEmail,
    string? RequesterPhone,
    string? Message);

public class AccessRequestSubmitResultModel
{
    public Guid RequestId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime? CodeExpiresAtUtc { get; set; }
}

public class AccessRequestConfirmResultModel
{
    public Guid RequestId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
}

public class AccessRequestInboxItemModel
{
    public Guid RequestId { get; set; }
    public Guid TargetCompanyId { get; set; }
    public string TargetCompanyName { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string? RequesterFunction { get; set; }
    public string RequesterEmail { get; set; } = string.Empty;
    public string RequestedRole { get; set; } = string.Empty;
    public List<Guid> RequestedCompanyIds { get; set; } = [];
    public string? Message { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public int AgeWorkingDays { get; set; }
}

public class AccessRequestAdminItemModel
{
    public Guid RequestId { get; set; }
    public Guid TargetCompanyId { get; set; }
    public string TargetCompanyName { get; set; } = string.Empty;
    public string KvkNumber { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string RequesterEmail { get; set; } = string.Empty;
    public string? RequesterPhone { get; set; }
    public string RequestedRole { get; set; } = string.Empty;
    public string? Message { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? EscalatedAtUtc { get; set; }
    public List<AccessRequestManagerContactModel> ManagerContacts { get; set; } = [];
}

public class AccessRequestManagerContactModel
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Role { get; set; } = string.Empty;
}

public class OwnershipTransferAdminItemModel
{
    public Guid TakeoverId { get; set; }
    public Guid TargetCompanyId { get; set; }
    public string TargetCompanyName { get; set; } = string.Empty;
    public string KvkNumber { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string RequesterEmail { get; set; } = string.Empty;
    public bool LetterVerified { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LetterVerifiedAtUtc { get; set; }
}

public class RegionItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid OrganizationCompanyId { get; set; }
    public string OrganizationCompanyName { get; set; } = string.Empty;
    public List<RegionCompanyItem> Companies { get; set; } = [];
}

public class RegionCompanyItem
{
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
}

public class SalaryTableItem
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsSystemWml { get; set; }
    public int VacancyCount { get; set; }
    public List<Guid> AllowedBranchIds { get; set; } = [];
    public List<string> AllowedBranchNames { get; set; } = [];
    public List<SalaryRateItem> Rates { get; set; } = [];
    public List<SalaryTableChangeLogItem>? ChangeLogs { get; set; }
}

public class SalaryRateItem
{
    public Guid Id { get; set; }
    public int AgeYears { get; set; }
    public decimal HourlyRate { get; set; }
    public string Label { get; set; } = string.Empty;
}

public class SalaryTableChangeLogItem
{
    public Guid Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? ActorEmail { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class SalaryTableVacancyItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public record UpsertSalaryTableForm(
    Guid? Id,
    Guid CompanyId,
    string Name,
    bool IsActive,
    IReadOnlyList<UpsertSalaryRateForm>? Rates = null,
    IReadOnlyList<Guid>? AllowedBranchIds = null);

public record UpsertSalaryRateForm(Guid? Id, int AgeYears, decimal HourlyRate, string Label);

public class CompanyUserItem
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public Guid? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public List<Guid> MembershipCompanyIds { get; set; } = [];
    public bool IsActive { get; set; } = true;
    public string? LoginUrl { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }
}

public record InviteUserForm(
    string Email,
    string FullName,
    string Role,
    Guid? PrimaryCompanyId,
    Guid[]? MembershipCompanyIds = null,
    Guid? RegionId = null);

public record UpdateCompanyUserForm(
    string FullName,
    string Role,
    Guid? PrimaryCompanyId,
    Guid[]? MembershipCompanyIds = null,
    bool IsActive = true);

public class WageRateItem
{
    public Guid Id { get; set; }
    public int AgeYears { get; set; }
    public decimal HourlyRate { get; set; }
    public string Label { get; set; } = string.Empty;
    public DateOnly EffectiveFrom { get; set; }
}

public class AdminCompanyItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string KvkNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string Type { get; set; } = "Employer";
    public Guid? ParentCompanyId { get; set; }
    public int UserCount { get; set; }
    public int ActiveVacancyCount { get; set; }
    public int TotalVacancyCount { get; set; }
    public int ApplicationCount { get; set; }
    public decimal TokenBalance { get; set; }
    public Guid? SalesManagerUserId { get; set; }
    public string? SalesManagerName { get; set; }
    public int BranchCount { get; set; }
    public string? RegionName { get; set; }
    public string? DomainHostname { get; set; }
    public string? EnterpriseManagerName { get; set; }
    public string KvkVerificationStatus { get; set; } = "Verified";
    public string Status { get; set; } = "active";
    public int? InactiveDays { get; set; }
    public DateTime? CustomerSinceUtc { get; set; }
    public decimal GoodwillBalance { get; set; }
    public string? PackageLabel { get; set; }
    public Guid? PendingTakeoverId { get; set; }
    public string? PendingTakeoverApplicant { get; set; }
    public DateTime? PendingTakeoverAtUtc { get; set; }
    public Guid? PendingTakeoverTargetCompanyId { get; set; }
    public int KvkVerificationAttempts { get; set; }
    public DateTime? KvkLastVerificationAttemptAtUtc { get; set; }
    public bool LoopbaanApkEnabled { get; set; }
}

public class AdminCompaniesPage
{
    public List<AdminCompanyItem> Items { get; set; } = [];
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public int TotalCount { get; set; }
}

public class AdminKvkIssueItem
{
    public Guid Id { get; set; }
    public string Source { get; set; } = "company";
    public string Name { get; set; } = string.Empty;
    public string KvkNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "Failed";
    public int Attempts { get; set; }
    public DateTime? LastAttemptAtUtc { get; set; }
}

public class AdminUserItem
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public Guid? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyType { get; set; }
    public bool IsEarlyAdapter { get; set; }
    public bool IsActive { get; set; } = true;
    public List<Guid> MembershipCompanyIds { get; set; } = [];
    /// <summary><c>enrolled</c> | <c>not-enrolled</c> | <c>external-only</c></summary>
    public string MfaStatus { get; set; } = "not-enrolled";
    public string? PhoneNumber { get; set; }
    public DateTime? TermsAcceptedAt { get; set; }
    public DateTime? LastActiveAtUtc { get; set; }
    public DateTime? AuthenticatorEnrolledAtUtc { get; set; }
    public int ActiveSessionCount { get; set; }
    public int TrustedDeviceCount { get; set; }
    public List<string> MembershipCompanyNames { get; set; } = [];
    public bool IsTestAccount { get; set; }
}

public class AdminUserSessionItem
{
    public Guid Id { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public DateTime LastUsedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public bool IsCurrent { get; set; }
}

public class AdminBulkUsersResponse
{
    public int Succeeded { get; set; }
    public int Skipped { get; set; }
    public List<AdminBulkUserResult> Results { get; set; } = [];
}

public class AdminBulkUserResult
{
    public Guid UserId { get; set; }
    public bool Ok { get; set; }
    public string? SkipReason { get; set; }
}

public class AdminUsersPage
{
    public AdminUsersAggregates Aggregates { get; set; } = new();
    public List<AdminUserItem> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public bool Masked { get; set; } = true;
}

public class AdminUsersAggregates
{
    public Dictionary<string, int> ByRole { get; set; } = new();
    public List<AdminUsersCompanyCount> TopCompanies { get; set; } = [];
    public int ActiveCount { get; set; }
    public int InactiveCount { get; set; }
    public List<AdminUsersWeekBucket> ByRegistrationWeek { get; set; } = [];
}

public class AdminUsersCompanyCount
{
    public Guid? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class AdminUsersWeekBucket
{
    public string WeekStartUtc { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class PersonalDataAccessLogItem
{
    public Guid Id { get; set; }
    public DateTime OccurredAt { get; set; }
    public Guid ActorUserId { get; set; }
    public string ActorRole { get; set; } = string.Empty;
    public Guid? SubjectUserId { get; set; }
    public Guid? SubjectCompanyId { get; set; }
    public string Resource { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public Guid? SupportAccessGrantId { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string? ActorName { get; set; }
    public string? ActorEmailMasked { get; set; }
    public string? ActorCompanyName { get; set; }
    public string? SubjectName { get; set; }
    public string? SubjectEmailMasked { get; set; }
    public string? SubjectRole { get; set; }
    public string? SubjectCompanyName { get; set; }
    public Guid? SchoolId { get; set; }
    public Guid? SchoolClassId { get; set; }
}

public class PersonalDataAccessLogPage
{
    public List<PersonalDataAccessLogItem> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
}

public class SupportAccessGrantItem
{
    public Guid Id { get; set; }
    public Guid AdminUserId { get; set; }
    public Guid? SubjectUserId { get; set; }
    public Guid? SubjectCompanyId { get; set; }
    /// <summary>Flags enum serialized as string by the API (JsonStringEnumConverter).</summary>
    public string Scope { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? TicketReference { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public Guid? RevokedByUserId { get; set; }
    public bool IsActive { get; set; }
}

public class AdminVacancyItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string CompanyType { get; set; } = string.Empty;
    public bool IsHighlighted { get; set; }
    public int ExtensionCount { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int ImpressionCount { get; set; }
    public int ClickCount { get; set; }
    public int ShareCount { get; set; }
    public int ApplicationCount { get; set; }
    public int LikeCount { get; set; }
    public bool IsExtended { get; set; }
    public string CreatedVia { get; set; } = "Manual";
    public bool ContentModerationPassed { get; set; } = true;
    public DateTime? ClosedAtUtc { get; set; }
    public string? DescriptionExcerpt { get; set; }
    public string Kind { get; set; } = "Regular";
}

public sealed record AdminVacancyPage(
    IReadOnlyList<AdminVacancyItem> Items,
    int TotalCount,
    int ActiveAts,
    int ActiveRegular);

public class AtsListingItem
{
    public Guid Id { get; set; }
    public Guid SourceId { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public string SourceDomain { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? LocationLabel { get; set; }
    public string? PostalCode { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? SalaryText { get; set; }
    public decimal? HourlyWage { get; set; }
    public string? HoursText { get; set; }
    public decimal? MinHoursPerWeek { get; set; }
    public decimal? MaxHoursPerWeek { get; set; }
    public string? TagsJson { get; set; }
    public int CompletenessScore { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? RejectReason { get; set; }
    public DateTime ScrapedAtUtc { get; set; }
    public DateTime? LastCheckedAtUtc { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public Guid? LinkedVacancyId { get; set; }
}

public record AtsListingUpdateForm(
    string Title,
    string CompanyName,
    string? LocationLabel,
    string Description,
    string? SalaryText,
    decimal? HourlyWage,
    string? HoursText);

public record AtsApproveResult(Guid ListingId, Guid VacancyId, string VacancyStatus);

public class AtsScrapeRunReport
{
    public DateTime StartedAtUtc { get; set; }
    public DateTime FinishedAtUtc { get; set; }
    public int SourceCount { get; set; }
    public int Upserted { get; set; }
    public int Inserted { get; set; }
    public int Updated { get; set; }
    public int SkippedDuplicateHash { get; set; }
    public int SkippedBlacklist { get; set; }
    public int SkippedParse { get; set; }
    public int SkippedInvalid { get; set; }
    public int HttpErrors { get; set; }
    public int FailedSources { get; set; }
    public List<AtsScrapeSourceReport> Sources { get; set; } = [];
    public List<string> Lines { get; set; } = [];
}

public class AtsScrapeSourceReport
{
    public Guid SourceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string ListUrl { get; set; } = string.Empty;
    public string Status { get; set; } = "Ok";
    public int? ListHttpStatus { get; set; }
    public int RawAnchorCount { get; set; }
    public int VacancyLinkCount { get; set; }
    public int PagesScanned { get; set; }
    public int PaginationFollowed { get; set; }
    public int AtsListingsSaved { get; set; }
    public int DetailPagesFetched { get; set; }
    public int Upserted { get; set; }
    public int Inserted { get; set; }
    public int Updated { get; set; }
    public int SkippedDuplicateHash { get; set; }
    public int SkippedBlacklist { get; set; }
    public int SkippedParse { get; set; }
    public int SkippedInvalid { get; set; }
    public int HttpErrors { get; set; }
    public string? Error { get; set; }
    public List<string> Lines { get; set; } = [];
}

public class PlatformLogItem
{
    public Guid Id { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? Detail { get; set; }
}

public sealed class FeedbackClientMeta
{
    public string? UserAgent { get; set; }
    public string? Platform { get; set; }
    public string? Language { get; set; }
    public int ViewportWidth { get; set; }
    public int ViewportHeight { get; set; }
}

public record SubmitFeedbackForm(
    string Type,
    string Description,
    string PageUrl,
    string? BrowserInfo,
    string? DeviceInfo,
    string? ScreenshotDataUrl);

public class FeedbackListItem
{
    public Guid Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? UserRole { get; set; }
    public string? UserDisplayName { get; set; }
    public string PageUrl { get; set; } = string.Empty;
    public string? PullRequestUrl { get; set; }
    public bool HasScreenshot { get; set; }
    public string? AutomationStatus { get; set; }
    public string? BranchName { get; set; }
}

public class FeedbackDetailItem : FeedbackListItem
{
    public string Description { get; set; } = string.Empty;
    public string? BrowserInfo { get; set; }
    public string? DeviceInfo { get; set; }
    public string? GeneratedPrompt { get; set; }
    public string? CursorAgentId { get; set; }
    public string? AutomationError { get; set; }
}

public class FeedbackPromptItem
{
    public Guid Id { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
}

public class FeedbackAutomateItem
{
    public FeedbackDetailItem? Feedback { get; set; }
    public bool Launched { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class UnsubscribeReasonOption
{
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool RequiresOtherText { get; set; }
}

public class TokenPricingSettings
{
    public List<TokenPackSetting> Packs { get; set; } = [];
    public List<TokenCostSetting> Costs { get; set; } = [];
    public List<EarlyAdapterRuleItem> EarlyAdapterRules { get; set; } = [];
    public PushBomSettingsItem? PushBomSettings { get; set; }
    public List<PushBomPricingTierItem> PushBomPricingTiers { get; set; } = [];
    public LobsyCommercialSettingsItem? LobsyCommercial { get; set; }
}

public class LobsyCommercialSettingsItem
{
    public decimal MarginPerHourEuro { get; set; } = 2.00m;
    public string BackofficePartnerName { get; set; } = "Yellowstone";
    public decimal DeepAnalysisPriceEuro { get; set; } = 2.99m;
    public decimal DeepTestPriceCompetenceEuro { get; set; } = 2.99m;
    public decimal DeepTestPriceCareerEuro { get; set; } = 2.99m;
    public decimal DeepTestPriceValuesEuro { get; set; } = 2.99m;
    public decimal DeepTestPriceCultureEuro { get; set; } = 2.99m;
    public decimal AgencyAnnualPriceEuro { get; set; } = 4000m;
    public decimal ContactUnlockCostTokens { get; set; } = 1m;
    public decimal AcceptCandidatePilotCostTokens { get; set; } = 0.5m;
    public DateOnly? AcceptCandidatePilotEndsOn { get; set; }
    public decimal AcceptCandidateStandardCostTokens { get; set; } = 1m;
    public bool FirstEmployerAcceptanceFreeEnabled { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; }
}

public class TokenPackSetting
{
    public Guid Id { get; set; }
    public int PackSize { get; set; }
    public decimal PriceEuro { get; set; }
    public bool IsActive { get; set; }
}

public class TokenCostSetting
{
    public Guid Id { get; set; }
    public string Reason { get; set; } = string.Empty;
    public decimal CostTokens { get; set; }
    public bool IsActive { get; set; }
}

public class PushBomSettingsItem
{
    public Guid Id { get; set; }
    public double RadiusKm { get; set; } = 10;
    public int MaxTravelMinutes { get; set; } = 30;
    public DateTime? UpdatedAtUtc { get; set; }
}

public class PushBomPricingTierItem
{
    public Guid Id { get; set; }
    public int MinCandidates { get; set; }
    public int? MaxCandidates { get; set; }
    public decimal CostTokens { get; set; }
    public bool IsActive { get; set; }
}

public class PushBomPreview
{
    public int CandidateCount { get; set; }
    public decimal CostTokens { get; set; }
    public double RadiusKm { get; set; }
    public int MaxTravelMinutes { get; set; }
    public bool HasPricing { get; set; }
    public decimal TokenBalance { get; set; }
    public bool CanAfford { get; set; }
}

public class EarlyAdapterRuleItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MonthlyGrantTokens { get; set; }
    public decimal PurchaseDiscountPercent { get; set; }
    public bool IsActive { get; set; }
}

public class SemiAnnualWageUpdateResult
{
    public DateOnly EffectiveFrom { get; set; }
    public int RatesUpdated { get; set; }
    public string Message { get; set; } = string.Empty;
}
