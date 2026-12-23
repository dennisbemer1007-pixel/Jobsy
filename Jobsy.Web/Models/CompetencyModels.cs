using Jobsy.Core.Reports.Career;
using Jobsy.Core.Reports.Competence;
using Jobsy.Core.Reports.Culture;
using Jobsy.Core.Reports.Values;
using Jobsy.Core.Rules;

namespace Jobsy.Web.Models;

public sealed class WhoAmIState
{
    public bool ProfileFilled { get; set; }
    public bool CompetencyCompleted { get; set; }
    public bool CareerCompleted { get; set; }
    public bool CultureCompleted { get; set; }
    public bool IsUnlocked { get; set; }
    public string Encouragement { get; set; } = "";
    public string? Story { get; set; }
    public bool FromOpenAi { get; set; }
    public List<string> Keywords { get; set; } = [];
    public CompetencyScoreSet? CompetencyScores { get; set; }
    public CulturePersonalityScoreSet? CultureScores { get; set; }
    public RiasecScoreSet? CareerScores { get; set; }
    public bool IncludeOnCv { get; set; }
    public DateTime? StoryGeneratedAtUtc { get; set; }
    public List<WhoAmIEmployerItem> Employers { get; set; } = [];
    public List<string> Educations { get; set; } = [];
    public List<string> Certificates { get; set; } = [];
    public string InsightsStatus { get; set; } = "Ready";

    public int CompletedCount =>
        (ProfileFilled ? 1 : 0)
        + (CompetencyCompleted ? 1 : 0)
        + (CareerCompleted ? 1 : 0)
        + (CultureCompleted ? 1 : 0);
}

public sealed class WhoAmIEmployerItem
{
    public string EmployerName { get; set; } = "";
    public string? Role { get; set; }
}

public sealed class CandidatePersonalityState
{
    public string Status { get; set; } = "Draft";
    public Dictionary<string, int> Answers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public AssessmentModuleResult? ModuleResult { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    /// <summary>The result comes from the older combined scan, not from the personality questionnaire itself.</summary>
    public bool FromEarlierScan { get; set; }
    public int QuickScanVersion { get; set; }
    public int QuickScanFullCount { get; set; }

    public int AnsweredCount => Answers.Count;
    public int QuestionCount => QuickScanFullCount > 0 ? QuickScanFullCount : 25;
}

public sealed class CandidateCompetencyState
{
    public string Status { get; set; } = "Draft";
    public Dictionary<string, int> Answers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public int AnsweredCount { get; set; }
    public int QuestionCount { get; set; } = 25;
    public CompetencyScoreSet? Scores { get; set; }
    public CompetencyScoreSet? PreviewScores { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public List<CompetencyQuestionItem> Questions { get; set; } = [];
    public List<string> MatchTags { get; set; } = [];
    public string DeepAnalysisUpsellCopy { get; set; } = "";
    public int QuickScanVersion { get; set; }
    public int QuickScanFullCount { get; set; }
    public bool IsIndicativeDepth { get; set; }
    public AssessmentModuleResult? ModuleResult { get; set; }
}

public sealed class CandidateCareerInterestState
{
    public string Status { get; set; } = "Draft";
    public Dictionary<string, int> Answers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public int AnsweredCount { get; set; }
    public int QuestionCount { get; set; } = 25;
    public RiasecScoreSet? Scores { get; set; }
    public RiasecScoreSet? PreviewScores { get; set; }
    public string HollandCode { get; set; } = "";
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public List<CompetencyQuestionItem> Questions { get; set; } = [];
    public List<string> RiasecTags { get; set; } = [];
    public List<string> MatchTags { get; set; } = [];
    public CareerCompassModel Compass { get; set; } = new();
    public string DeepAnalysisUpsellCopy { get; set; } = "";
    public List<CandidateMatchedVacancy> TopVacancies { get; set; } = [];
    public string InsightsStatus { get; set; } = "Ready";
    public int QuickScanVersion { get; set; }
    public int QuickScanFullCount { get; set; }
    public bool IsIndicativeDepth { get; set; }
    public AssessmentModuleResult? ModuleResult { get; set; }
}

public sealed class CompetencyScoreSet
{
    public int? Samenwerken { get; set; }
    public int? Resultaatgerichtheid { get; set; }
    public int? Stressbestendigheid { get; set; }
    public int? Innovatie { get; set; }
    public int? Extraversie { get; set; }

    public bool IsComplete =>
        Samenwerken is not null
        && Resultaatgerichtheid is not null
        && Stressbestendigheid is not null
        && Innovatie is not null;
}

public sealed class CulturePersonalityScoreSet
{
    public int? Autonomy { get; set; }
    public int? Informal { get; set; }
    public int? Collaboration { get; set; }
    public int? Flexibility { get; set; }
    public int? Innovation { get; set; }
    public int? PeopleFirst { get; set; }
    public int? Openness { get; set; }
    public int? Conscientiousness { get; set; }
    public int? Extraversion { get; set; }
    public int? Agreeableness { get; set; }
    public int? EmotionalStability { get; set; }

    public bool IsComplete =>
        Autonomy is not null
        && Informal is not null
        && Collaboration is not null
        && Flexibility is not null
        && Innovation is not null
        && PeopleFirst is not null
        && Openness is not null
        && Conscientiousness is not null
        && Extraversion is not null
        && Agreeableness is not null
        && EmotionalStability is not null;
}

public sealed class CandidateCultureState
{
    public string Status { get; set; } = "Draft";
    public Dictionary<string, int> Answers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public CulturePersonalityScoreSet? Scores { get; set; }
    public CulturePersonalityScoreSet? PreviewScores { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public List<string> MatchTags { get; set; } = [];
    public decimal DeepAnalysisPriceEuro { get; set; }

    public int AnsweredCount => Answers.Count;
    public int QuestionCount => QuickScanFullCount > 0 ? QuickScanFullCount : 18;
    public int QuickScanVersion { get; set; }
    public int QuickScanFullCount { get; set; }
    public bool IsIndicativeDepth { get; set; }
    public AssessmentModuleResult? ModuleResult { get; set; }
}

public sealed class CandidateValuesState
{
    public string Status { get; set; } = "Draft";
    public Dictionary<string, int> Answers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public SchwartzValuesScoreSet? Scores { get; set; }
    public SchwartzValuesScoreSet? PreviewScores { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public List<string> MatchTags { get; set; } = [];
    public decimal DeepAnalysisPriceEuro { get; set; }

    public int AnsweredCount => Answers.Count;
    public int QuestionCount => QuickScanFullCount > 0 ? QuickScanFullCount : 25;
    public int QuickScanVersion { get; set; }
    public int QuickScanFullCount { get; set; }
    public bool IsIndicativeDepth { get; set; }
    public AssessmentModuleResult? ModuleResult { get; set; }
}

public sealed class SchwartzValuesScoreSet
{
    public int? Autonomy { get; set; }
    public int? Connection { get; set; }
    public int? Achievement { get; set; }
    public int? Stability { get; set; }
    public int? Impact { get; set; }

    public bool IsComplete =>
        Autonomy is not null
        && Connection is not null
        && Achievement is not null
        && Stability is not null
        && Impact is not null;
}

public sealed class CompanyCultureState
{
    public string Status { get; set; } = "Draft";
    public Dictionary<string, int> Answers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public CulturePersonalityScoreSet? Scores { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string Source { get; set; } = "Full";
}

public sealed class RiasecScoreSet
{
    public int? Realistic { get; set; }
    public int? Investigative { get; set; }
    public int? Artistic { get; set; }
    public int? Social { get; set; }
    public int? Enterprising { get; set; }
    public int? Conventional { get; set; }

    public bool IsComplete =>
        Realistic is not null
        && Investigative is not null
        && Artistic is not null
        && Social is not null
        && Enterprising is not null
        && Conventional is not null;
}

public sealed class CompetencyQuestionItem
{
    public int Id { get; set; }
    public string Category { get; set; } = "";
    public bool Reverse { get; set; }
    public string TextKey { get; set; } = "";
    public bool IsRiasec { get; set; }
}

public sealed class CandidateMatchedVacancy
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string CompanyName { get; set; } = "";
    public string? ImageUrl { get; set; }
    public string? CompanyLogoUrl { get; set; }
    public int MatchPercent { get; set; }
    public string ColorBand { get; set; } = "orange";
    public List<string> Why { get; set; } = [];
    public List<string> Gaps { get; set; } = [];
    public bool IsBroadMatch { get; set; }
    public string? MatchRationale { get; set; }
}

public sealed class CareerOccupationMatchModel
{
    public string Title { get; set; } = "";
    public decimal Percent { get; set; }
    public string Band { get; set; } = "";
    public string Why { get; set; } = "";
    public List<string> Keys { get; set; } = [];
    public List<string> SearchKeys { get; set; } = [];
    public string? EscoId { get; set; }
    public bool NoScore { get; set; }
}

public sealed class CareerCompassModel
{
    public List<string> Strengths { get; set; } = [];
    public List<CareerOccupationMatchModel> SuperMatches { get; set; } = [];
    public List<CareerOccupationMatchModel> StrongChoices { get; set; } = [];
    public List<CareerOccupationMatchModel> Broadening { get; set; } = [];
    public List<string> PracticalNotes { get; set; } = [];
    public bool FromDeepAnalysis { get; set; }
    public bool FromOpenAi { get; set; }

    public bool HasOccupations =>
        SuperMatches.Count > 0 || StrongChoices.Count > 0 || Broadening.Count > 0;
}

public sealed class DeepAnalysisState
{
    public string Kind { get; set; } = "Competence";
    public string Status { get; set; } = "Locked";
    public bool IsUnlocked { get; set; }
    public bool IsCompleted { get; set; }
    public int AnsweredCount { get; set; }
    public int QuestionCount { get; set; } = 150;
    public decimal PriceEuro { get; set; } = 2.99m;
    public List<string> Tags { get; set; } = [];
    public DateTime? UnlockedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime? ReportGeneratedAtUtc { get; set; }
    public Dictionary<string, int> Answers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public List<DeepAnalysisQuestionItem> Questions { get; set; } = [];
    public string UpsellCopy { get; set; } = "";

    /// <summary>Populated only for a completed Competence deep analysis; null otherwise.</summary>
    public CompetenceDeepReport? CompetenceReport { get; set; }

    public CareerDeepReport? CareerReport { get; set; }
    public CultureDeepReport? CultureReport { get; set; }
    public ValuesDeepReport? ValuesReport { get; set; }
}

public sealed class DeepAnalysisQuestionItem
{
    public int Id { get; set; }
    public string Family { get; set; } = "";
    public string Domain { get; set; } = "";
    public bool Reverse { get; set; }
    public string PromptNl { get; set; } = "";
    public string ExampleNl { get; set; } = "";
    public string DomainLabel { get; set; } = "";
}

public sealed class DeepAnalysisCheckout
{
    public Guid CheckoutId { get; set; }
    public string PaymentId { get; set; } = "";
    public string CheckoutUrl { get; set; } = "";
    public decimal AmountEuro { get; set; }
    public bool IsStub { get; set; }
    public string Kind { get; set; } = "Competence";
}

public sealed class DeepTestCheckoutStatus
{
    public string Status { get; set; } = "pending";
    public string Kind { get; set; } = "Competence";
    public string TestSlug { get; set; } = "competence";
    public int TotalCents { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public string? InvoiceNumber { get; set; }
    public Guid? InvoiceId { get; set; }
    public bool IsStub { get; set; }
    public string? PaymentMethod { get; set; }
    public Guid CheckoutId { get; set; }
}

public sealed class DeepPayClientException : Exception
{
    public DeepPayClientException(string code, string message) : base(message)
    {
        Code = code;
    }

    public string Code { get; }
}

/// <summary>Thrown when a candidate test save endpoint returns a structured error code.</summary>
public sealed class TestSaveClientException : Exception
{
    public TestSaveClientException(string code, string message) : base(message)
    {
        Code = code;
    }

    public string Code { get; }
}

public sealed class RoleFitCheckState
{
    public bool IsUnlocked { get; set; }
    public bool CompetenceQuickScanCompleted { get; set; }
    public bool CareerQuickScanCompleted { get; set; }
    public bool DeepAnalysisCompleted { get; set; }
    public decimal DeepAnalysisPriceEuro { get; set; }
    public string LockMessage { get; set; } = "";
    public string DeepUpsellCopy { get; set; } = "";
    public RoleFitCheckResult? LastResult { get; set; }
    public string InsightsStatus { get; set; } = "Ready";
    public bool NeedsRecheck { get; set; }
}

public sealed class CandidateDnaSummary
{
    public WhoAmIStorySummary? WhoAmI { get; set; }
    public int ProfileCompletenessPercent { get; set; }
    public CandidateDnaCompetencySummary? Competencies { get; set; }
    public CandidateDnaCareerSummary? CareerInterests { get; set; }
    public CandidateDnaCultureSummary? Culture { get; set; }
    public CandidateDnaValuesSummary? Values { get; set; }
}

public sealed class CandidateDnaCompetencySummary
{
    public string Status { get; set; } = "Draft";
    public int AnsweredCount { get; set; }
    public int QuestionCount { get; set; }
    public CompetencyScoreSet? Scores { get; set; }
    public CompetencyScoreSet? PreviewScores { get; set; }
    public bool DeepCompleted { get; set; }
    public AssessmentModuleResult? ModuleResult { get; set; }
}

public sealed class CandidateDnaCultureSummary
{
    public string Status { get; set; } = "Draft";
    public int AnsweredCount { get; set; }
    public int QuestionCount { get; set; }
    public CulturePersonalityScoreSet? Scores { get; set; }
    public CulturePersonalityScoreSet? PreviewScores { get; set; }
    public bool DeepCompleted { get; set; }
    public AssessmentModuleResult? ModuleResult { get; set; }
}

public sealed class CandidateDnaValuesSummary
{
    public string Status { get; set; } = "Draft";
    public int AnsweredCount { get; set; }
    public int QuestionCount { get; set; }
    public SchwartzValuesScoreSet? Scores { get; set; }
    public SchwartzValuesScoreSet? PreviewScores { get; set; }
    public bool DeepCompleted { get; set; }
    public AssessmentModuleResult? ModuleResult { get; set; }
}

public sealed class CandidateDnaCareerSummary
{
    public string Status { get; set; } = "Draft";
    public int AnsweredCount { get; set; }
    public int QuestionCount { get; set; }
    public RiasecScoreSet? Scores { get; set; }
    public RiasecScoreSet? PreviewScores { get; set; }
    public bool DeepCompleted { get; set; }
    public AssessmentModuleResult? ModuleResult { get; set; }
}

public sealed class CandidateKompasState
{
    public MeProfile? Profile { get; set; }
    public CandidatePersonalityState? Personality { get; set; }
    public CandidateCompetencyState? Competencies { get; set; }
    public CandidateCareerInterestState? CareerInterests { get; set; }
    public CandidateCultureState? Culture { get; set; }
    public CandidateValuesState? Values { get; set; }
    public DeepAnalysisState? CompetenceDeep { get; set; }
    public DeepAnalysisState? CareerDeep { get; set; }
    public DeepAnalysisState? CultureDeep { get; set; }
    public DeepAnalysisState? ValuesDeep { get; set; }
    public List<CandidateMatchedVacancy> TopMatches { get; set; } = [];
    public string InsightsStatus { get; set; } = "Ready";
    public WhoAmIStorySummary? WhoAmI { get; set; }
    public int ProfileCompletenessPercent { get; set; }
}

public sealed class WhoAmIStorySummary
{
    public string? Story { get; set; }
    public List<string> Keywords { get; set; } = [];
    public DateTime? GeneratedAtUtc { get; set; }
    public string Status { get; set; } = "Empty";
    public bool FromOpenAi { get; set; }
}

public sealed class RoleFitCheckResult
{
    public string JobTitle { get; set; } = "";
    public int MatchPercent { get; set; }
    public List<string> Strengths { get; set; } = [];
    public List<string> Gaps { get; set; } = [];
    public List<string> ActionSteps { get; set; } = [];
    public List<string> SearchKeys { get; set; } = [];
    public string MapHref { get; set; } = "/";
    public bool FromDeepAnalysis { get; set; }
    public bool FromOpenAi { get; set; }
    public bool ShowDeepUpsell { get; set; }
    public List<TrainingOfferCard> TrainingOffers { get; set; } = [];
    public Guid? VacancyId { get; set; }
    public string? BarrierKind { get; set; }
    public int? CultureFitPercent { get; set; }
    public string? CultureFitBand { get; set; }
    public string? CultureFitLabel { get; set; }
    public string? CultureFitWhy { get; set; }
    public List<RoleFitFormalItem> FormalItems { get; set; } = [];
    public bool ShowFormalBlock { get; set; }
    public bool ShowUpskill { get; set; }
    public bool AvailabilityOk { get; set; } = true;
    public List<RoleFitSimilarRoleCard> SimilarRoles { get; set; } = [];
    public List<RoleFitDirectVacancyCard> DirectVacancies { get; set; } = [];
    public CareerPathPlanModel? CareerPath { get; set; }
}

public sealed class CareerPathPlanModel
{
    public int TotalMonths { get; set; }
    public string DurationLabel { get; set; } = "";
    public string Summary { get; set; } = "";
    public List<CareerPathStepModel> Steps { get; set; } = [];
}

public sealed class CareerPathStepModel
{
    public int Order { get; set; }
    public string Title { get; set; } = "";
    public int DurationMonths { get; set; }
    public string DurationLabel { get; set; } = "";
    public string Detail { get; set; } = "";
}

public sealed class RoleFitFormalItem
{
    public string Key { get; set; } = "";
    public string Label { get; set; } = "";
    public bool Met { get; set; }
    public string Note { get; set; } = "";
    public bool Dealbreaker { get; set; }
}

public sealed class RoleFitSimilarRoleCard
{
    public string Title { get; set; } = "";
    public string Why { get; set; } = "";
    public int FitPercent { get; set; }
}

public sealed class RoleFitDirectVacancyCard
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string CompanyName { get; set; } = "";
    public int MatchPercent { get; set; }
    public string Href { get; set; } = "";
}

public sealed class TrainingOfferCard
{
    public Guid OfferId { get; set; }
    public string Title { get; set; } = "";
    public string ProviderName { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Network { get; set; } = "";
    public string Region { get; set; } = "";
    public string CtaLabel { get; set; } = "";
    public string Advice { get; set; } = "";
}

public sealed class TrainingTrackedLink
{
    public Guid ClickId { get; set; }
    public string Url { get; set; } = "";
    public string CandidateHash { get; set; } = "";
}

public sealed class TrainingProviderAdmin
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Network { get; set; } = "";
    public string BaseUrl { get; set; } = "";
    public string FieldsCsv { get; set; } = "";
    public string Region { get; set; } = "";
    public decimal? CplEuro { get; set; }
    public decimal? CpaEuro { get; set; }
    public decimal? IntakeFeeEuro { get; set; }
    public decimal? StartFeeEuro { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public List<TrainingOfferAdmin> Offers { get; set; } = [];
}

public sealed class TrainingOfferAdmin
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public string Title { get; set; } = "";
    public string FieldsCsv { get; set; } = "";
    public string KeysCsv { get; set; } = "";
    public string? ExternalPath { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public string Type { get; set; } = "Cursus";
    public int? DurationValue { get; set; }
    public string? DurationUnit { get; set; }
    public string Delivery { get; set; } = "Online";
    public string? Location { get; set; }
    public bool IsFree { get; set; }
    public bool IsPartner { get; set; }
    public string? AffiliateCode { get; set; }
    public bool ShowInPassport { get; set; }
}

public sealed class PassportCourseCard
{
    public Guid OfferId { get; set; }
    public string Title { get; set; } = "";
    public string ProviderName { get; set; } = "";
    public string Type { get; set; } = "Cursus";
    public int? DurationValue { get; set; }
    public string? DurationUnit { get; set; }
    public string Delivery { get; set; } = "Online";
    public string? Location { get; set; }
    public bool IsFree { get; set; }
    public bool IsPartner { get; set; }
    public string Rel { get; set; } = "noopener";
}
