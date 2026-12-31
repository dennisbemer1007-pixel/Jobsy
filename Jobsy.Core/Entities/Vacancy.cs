using Jobsy.Core.Enums;
using Jobsy.Core.ValueObjects;

namespace Jobsy.Core.Entities;

public class Vacancy
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal HourlyWage { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public VacancyStatus Status { get; set; }
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    /// <summary>
    /// When set, this vacancy was posted by an intermediary for an end-client (<see cref="CompanyId"/>).
    /// End-client KVK/establishment always remain on <see cref="Company"/> for admin / travel / SROI.
    /// </summary>
    public Guid? IntermediaryCompanyId { get; set; }
    public Company? IntermediaryCompany { get; set; }

    /// <summary>
    /// When false (default / afgeschermd): banenkaart shows intermediary name + address.
    /// When true (open kaart): banenkaart shows end-client name + address.
    /// </summary>
    public bool ShowClientAddressOnMap { get; set; }

    /// <summary>
    /// For intermediary vacancies: discovery map circle radius in km (2, 5 or 10). Default 2.
    /// Distance search uses the area centre (postcode/place geocode).
    /// </summary>
    public int PublicMapRadiusKm { get; set; } = 2;

    /// <summary>
    /// Origin channel: Manual / Api / Csv = Regulier; Ats = scrape pipeline.
    /// </summary>
    public VacancySource CreatedVia { get; set; } = VacancySource.Manual;

    /// <summary>UTC creation timestamp (used for never-published draft cleanup).</summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// First successful publish timestamp. Null means the vacancy was never live —
    /// only those drafts are eligible for automatic cleanup.
    /// </summary>
    public DateTime? PublishedAtUtc { get; set; }

    /// <summary>
    /// When the vacancy was closed (Archived) or fulfilled. Used for doorlooptijd KPI.
    /// </summary>
    public DateTime? ClosedAtUtc { get; set; }

    /// <summary>When the 30-day draft cleanup warning e-mail was sent (once).</summary>
    public DateTime? DraftCleanupWarningSentAtUtc { get; set; }

    public GeoPoint Location { get; set; } = null!;
    public TransportMode RequiredTransport { get; set; }

    /// <summary>Up to two branches (sector types) for discovery filtering.</summary>
    public WorkType WorkTypes { get; set; }

    /// <summary>Selected branch labels (comma-separated). Preferred over WorkTypes flags when set.</summary>
    public string? WorkTypeLabels { get; set; }

    /// <summary>Employment category: regular, internship, or volunteer (placement pricing).</summary>
    public VacancyKind Kind { get; set; } = VacancyKind.Regular;

    /// <summary>Admin-managed vacancy category (color, tokens, extra fields). Preferred over <see cref="Kind"/>.</summary>
    public Guid? CategoryId { get; set; }
    public VacancyCategory? Category { get; set; }

    /// <summary>
    /// JSON object of extra field values for the selected category
    /// (keys from <c>VacancyCategoryExtraFields</c>).
    /// </summary>
    public string? CategoryFieldsJson { get; set; }

    /// <summary>
    /// Optional label for regular vacancies that are suitable for 65+ workers.
    /// Not a category — used for discovery filter and display badges only.
    /// </summary>
    public bool SuitableFor65Plus { get; set; }

    /// <summary>Gemeente vacature: also recruiting abroad (dashboard buitenland-tabel).</summary>
    public bool RecruitsAbroad { get; set; }

    /// <summary>
    /// Stage-exclusiviteit (masterdata). Alleen relevant bij <see cref="VacancyKind.Internship"/>.
    /// Null / open-optie = zichtbaar en solliciteerbaar voor iedereen.
    /// </summary>
    public Guid? ExclusivitySettingId { get; set; }
    public ExclusivitySetting? ExclusivitySetting { get; set; }

    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public bool IsHighlighted { get; set; }

    /// <summary>
    /// True only for acceptatie CLI-seeded sample vacancies. Never set via API/UI.
    /// </summary>
    public bool IsTestData { get; set; }

    /// <summary>
    /// Acceptatie demo vacancy that belongs to one gemeente dashboard only. A query filter hides it
    /// everywhere else (banenkaart, search, other employers); never set via API/UI.
    /// </summary>
    public Guid? DemoMunicipalityId { get; set; }

    /// <summary>
    /// UTC expiry of the paid highlight. When in the past, the vacancy is no longer treated as featured
    /// on the banenkaart (carousel / pulse marker), even if <see cref="IsHighlighted"/> is still true.
    /// </summary>
    public DateTime? HighlightedUntil { get; set; }

    public int ExtensionCount { get; set; }

    /// <summary>Options requested while waiting for PendingApproval (applied on approve).</summary>
    public bool RequestedHighlight { get; set; }
    public bool RequestedPushBom { get; set; }
    public bool RequestedExtend { get; set; }
    public string? RequiredDrivingLicense { get; set; }
    public string? RequiredEducation { get; set; }
    public int? MinimumEmployers { get; set; }

    /// <summary>
    /// Hard gate: complete employer references (recensies) required to apply. Null/0 = none.
    /// </summary>
    public int? MinimumReferences { get; set; }
    public Guid? FulfilledByApplicationId { get; set; }

    public int MaxApplications { get; set; } = 5;

    /// <summary>Target hires for kandidatenkaart invite rounds. 0 = not tracked.</summary>
    public int PositionsTarget { get; set; }

    /// <summary>Hires counted toward <see cref="PositionsTarget"/> via kandidatenkaart or hire flow.</summary>
    public int PositionsFilled { get; set; }

    public Guid? SalaryTableId { get; set; }
    public CompanySalaryTable? SalaryTable { get; set; }

    /// <summary>
    /// False when content moderation flagged the draft; publishing remains blocked until the text passes.
    /// </summary>
    public bool ContentModerationPassed { get; set; } = true;

    /// <summary>Minimum hours/week for this role (matching + filters).</summary>
    public decimal? MinHoursPerWeek { get; set; }

    /// <summary>Maximum hours/week for this role (matching + filters).</summary>
    public decimal? MaxHoursPerWeek { get; set; }

    /// <summary>Day-parts matrix JSON (<see cref="Rules.SchedulePayload"/>).</summary>
    public string? ScheduleJson { get; set; }

    public bool FlexibleTimes { get; set; }

    /// <summary>Manual | ImportEmpty | ApiEmpty | AtsEmpty when FlexibleTimes.</summary>
    public string? FlexibleScheduleSource { get; set; }

    public bool? LegalWorksAfter19 { get; set; }
    public bool? LegalNightShift23To06 { get; set; }
    public bool? LegalAdultSupervisorPresent { get; set; }
    public bool? LegalHandlesMoneyOrClosing { get; set; }
    public bool? LegalHeavyOrHazardousWork { get; set; }

    /// <summary>
    /// When true, this vacancy uses its own direct-contact flags instead of the company (or parent) defaults.
    /// Contact values (e-mail/phone/WhatsApp) always come from the company profile.
    /// </summary>
    public bool OverrideContactPreference { get; set; }

    public bool DirectContactEnabled { get; set; }
    public bool ContactPreferMail { get; set; }
    public bool ContactPreferPhone { get; set; }
    public bool ContactPreferWhatsApp { get; set; }

    /// <summary>
    /// When true, candidates must verify their e-mail with an OTP before the application is final.
    /// Defaults to false (no verification UI / flow).
    /// </summary>
    public bool RequireEmailVerification { get; set; }

    /// <summary>
    /// When true on an unverified company, this draft is "klaar" and auto-publishes on verification.
    /// </summary>
    public bool PublishOnVerification { get; set; }

    /// <summary>When <see cref="PublishOnVerification"/> was set.</summary>
    public DateTime? ReadyMarkedAtUtc { get; set; }

    /// <summary>User who marked the vacancy klaar (actor for auto-publish).</summary>
    public Guid? ReadyMarkedByUserId { get; set; }

    /// <summary>When the 14-day engagement reminder e-mail/notification was sent.</summary>
    public DateTime? EngagementReminderSentAtUtc { get; set; }

    /// <summary>AI/heuristic tip included in the engagement reminder (audit / UI).</summary>
    public string? EngagementReminderTip { get; set; }

    /// <summary>When goodwill +7 days EndDate was applied after an edit following the reminder.</summary>
    public DateTime? EngagementGoodwillExtendedAtUtc { get; set; }

    /// <summary>JSON array of 3–5 culture pillar ids (see <c>CulturePillarCatalog</c>).</summary>
    public string? CulturePillarsJson { get; set; }

    /// <summary>Optional werkcontext for matching (module E, V1–V4). Null = infer only.</summary>
    public string? VacancyWorkContextJson { get; set; }

    /// <summary>Optional explicit competency targets (V5–V8). Null when <see cref="VacancyUseInferredCompetencies"/>.</summary>
    public string? VacancyCompetencyTargetsJson { get; set; }

    /// <summary>Team-culture delta vs company profile (V9).</summary>
    public string? VacancyCultureDeltaJson { get; set; }

    /// <summary>When true (default), competency targets come from infer, not sliders.</summary>
    public bool VacancyUseInferredCompetencies { get; set; } = true;

    /// <summary>
    /// Optional formal randvoorwaarden JSON (high/low barrier, diplomas, certifications, experience).
    /// Empty / null = low barrier (batch-hiring).
    /// </summary>
    public string? BarrierRequirementsJson { get; set; }

    public ICollection<VacancyClick> Clicks { get; set; } = new List<VacancyClick>();
    public ICollection<VacancyLike> Likes { get; set; } = new List<VacancyLike>();
    public ICollection<VacancyShare> Shares { get; set; } = new List<VacancyShare>();
    public ICollection<VacancySearchImpression> SearchImpressions { get; set; } = new List<VacancySearchImpression>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}
