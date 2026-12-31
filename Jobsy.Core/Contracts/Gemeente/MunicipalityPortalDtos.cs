namespace Jobsy.Core.Contracts.Gemeente;

/// <summary>A count after the small-number rule: <see cref="Value"/> is null when it must read "minder dan 5".</summary>
public sealed record MunicipalityStat(int? Value)
{
    public static readonly MunicipalityStat Hidden = new((int?)null);

    public bool IsHidden => Value is null;
}

/// <summary>A percentage after the small-number rule: null when part or whole is below 5.</summary>
public sealed record MunicipalityPct(int? Value)
{
    public static readonly MunicipalityPct Hidden = new((int?)null);

    public bool IsHidden => Value is null;
}

public sealed record MunicipalityOptionDto(string Value, string Label);

public sealed record MunicipalityDashboardQuery(
    string Tab,
    Guid? RegionId,
    string? Period,
    string? FromMonth,
    string? ToMonth,
    string? Compare,
    Guid? SchoolId,
    string? Test,
    string? VacancyKind,
    string? Sector);

public sealed record MunicipalityFiltersDto(
    IReadOnlyList<MunicipalityOptionDto> Regions,
    IReadOnlyList<MunicipalityOptionDto> Periods,
    IReadOnlyList<MunicipalityOptionDto> Compares,
    IReadOnlyList<MunicipalityOptionDto> Schools,
    IReadOnlyList<MunicipalityOptionDto> Tests,
    IReadOnlyList<MunicipalityOptionDto> VacancyKinds,
    IReadOnlyList<MunicipalityOptionDto> Sectors,
    string RegionId,
    string Period,
    string FromMonth,
    string ToMonth,
    string Compare,
    string SchoolId,
    string Test,
    string VacancyKind,
    string Sector,
    IReadOnlyList<string> Chips,
    int ActiveCount);

/// <summary>A sentence with highlighted parts, built from fixed rules (never generated text).</summary>
public sealed record MunicipalityTextPart(string Text, bool Strong);

public sealed record MunicipalityInsightDto(
    string Tone,
    string Tag,
    IReadOnlyList<MunicipalityTextPart> Text,
    string CtaLabel,
    string CtaTab,
    string? CtaAnchor);

public sealed record MunicipalityKpiDto(
    string Key,
    string Label,
    MunicipalityStat Value,
    string? Sub,
    string Foot,
    int? Delta,
    IReadOnlyList<int>? Sparkline,
    string Color);

/// <summary>One bar or table row. <see cref="Fraction"/> is the honest bar width (0–1) against the stated total.</summary>
public sealed record MunicipalityBarRowDto(
    string Label,
    string? Sub,
    MunicipalityStat Count,
    MunicipalityPct Pct,
    double Fraction,
    string Tone,
    string ValueText);

public sealed record MunicipalityPairedRowDto(
    string Label,
    string? Sub,
    IReadOnlyList<MunicipalityBarRowDto> Lines);

public sealed record MunicipalityTabBadgesDto(
    string Schools,
    MunicipalityStat JobSeekers,
    MunicipalityStat OpenVacancies);

public sealed record MunicipalityDashboardDto(
    string MunicipalityName,
    string AreaLabel,
    string Tab,
    MunicipalityFiltersDto Filters,
    int SharingSchools,
    int LinkedSchools,
    DateOnly UpdatedOn,
    string PeriodLabel,
    string? CompareLabel,
    string? PupilPeriodNote,
    MunicipalityTabBadgesDto Badges,
    MunicipalitySamenhangDto? Samenhang,
    MunicipalityScholenTabDto? Scholen,
    MunicipalityWerkzoekendenTabDto? Werkzoekenden,
    MunicipalityCompetentiesTabDto? Competenties,
    MunicipalityVacaturesTabDto? Vacatures);

public sealed record MunicipalitySamenhangDto(
    IReadOnlyList<MunicipalityInsightDto> Insights,
    IReadOnlyList<MunicipalityKpiDto> Kpis,
    MunicipalityHiddenTalentDto HiddenTalent,
    IReadOnlyList<MunicipalityRegionTileDto> RegionTiles,
    MunicipalityBarriersDto Barriers,
    MunicipalityBikeReachDto BikeReach,
    MunicipalityInterestsDto Interests);

public sealed record MunicipalityHiddenTalentDto(
    MunicipalityStat CandidatesWithMatches,
    IReadOnlyList<MunicipalityPairedRowDto> Rows);

public sealed record MunicipalityRegionTileDto(
    string Name,
    string Kernen,
    MunicipalityPct TestReach,
    string TestLabel,
    MunicipalityStat Pupils,
    MunicipalityStat JobSeekers,
    MunicipalityStat OpenVacancies,
    MunicipalityPct BikeShare,
    bool SchoolsHidden);

public sealed record MunicipalityBarriersDto(
    MunicipalityStat GoodMatches,
    string? HeroNumber,
    string? HeroText,
    IReadOnlyList<MunicipalityBarRowDto> Rows);

public sealed record MunicipalityBikeReachDto(
    MunicipalityStat JobSeekersWithoutCar,
    MunicipalityPct WithinBikeShare,
    MunicipalityPct NeedsLicenseShare,
    IReadOnlyList<MunicipalityBarRowDto> PerKern);

public sealed record MunicipalityInterestsDto(
    MunicipalityStat Pupils,
    string PupilTestLabel,
    MunicipalityStat JobSeekers,
    IReadOnlyList<MunicipalityPairedRowDto> Rows);

public sealed record MunicipalityScholenTabDto(
    string TestLabel,
    IReadOnlyList<MunicipalitySchoolRowDto> Schools,
    MunicipalityReachDto Reach,
    MunicipalityMonthlyDto Monthly,
    MunicipalityStat Completed,
    IReadOnlyList<MunicipalityBarRowDto> DreamJobs,
    MunicipalityStat DreamJobsOther,
    MunicipalityStat DreamJobsUndecided,
    bool OpportunityConfigured,
    IReadOnlyList<MunicipalityBarRowDto> OpportunityJobs,
    bool SubjectsAvailable,
    IReadOnlyList<MunicipalityBarRowDto> Subjects);

public sealed record MunicipalitySchoolRowDto(
    string Name,
    string RegionKern,
    string TestLabel,
    MunicipalityStat? Completed,
    int? CodesIssued,
    string StatusLabel,
    string StatusTone);

public sealed record MunicipalityReachDto(
    MunicipalityPct Overall,
    MunicipalityStat Completed,
    int CodesIssued,
    IReadOnlyList<MunicipalityBarRowDto> Regions);

public sealed record MunicipalityMonthPointDto(string Label, MunicipalityStat Current, MunicipalityStat? Compare);

public sealed record MunicipalityMonthlyDto(
    string CurrentLabel,
    string? CompareLabel,
    IReadOnlyList<MunicipalityMonthPointDto> Points);

public sealed record MunicipalityWerkzoekendenTabDto(
    IReadOnlyList<MunicipalityFunnelStepDto> Funnel,
    string? FunnelNote,
    MunicipalityStat CompletedStart,
    IReadOnlyList<MunicipalityBarRowDto> WishSectors,
    IReadOnlyList<MunicipalityBarRowDto> WishHours,
    IReadOnlyList<MunicipalityBarRowDto> WishTimes,
    MunicipalityBarriersDto Barriers,
    MunicipalityBikeReachDto BikeReach);

public sealed record MunicipalityFunnelStepDto(string Label, MunicipalityStat Count, int? DropPct, double Fraction);

public sealed record MunicipalityCompetentiesTabDto(
    string PupilTestLabel,
    bool PupilCompetenciesAvailable,
    MunicipalityStat PupilsScored,
    IReadOnlyList<MunicipalityStackRowDto> PupilCompetencies,
    MunicipalityStat JobSeekersTested,
    MunicipalityStat JobSeekersStarted,
    IReadOnlyList<MunicipalityBarRowDto> JobSeekerCompetencies,
    MunicipalityInterestsDto Interests);

public sealed record MunicipalityStackRowDto(
    string Label,
    MunicipalityStat Strong,
    double StrongFraction,
    double MidFraction,
    double GrowFraction,
    string ValueText);

public sealed record MunicipalityVacaturesTabDto(
    IReadOnlyList<MunicipalityVacancyKindRowDto> Kinds,
    IReadOnlyList<MunicipalitySectorRowDto> Sectors,
    IReadOnlyList<MunicipalityPairedRowDto> HoursSupplyDemand,
    MunicipalityInternshipsDto Internships,
    MunicipalitySeniorsDto Seniors);

public sealed record MunicipalityVacancyKindRowDto(
    string Key,
    string Label,
    string Color,
    MunicipalityStat Open,
    MunicipalityStat New,
    MunicipalityStat Opened,
    MunicipalityStat Applications,
    MunicipalityPct NoReaction,
    MunicipalityStat Filled,
    string CandidateSide,
    bool CandidateSideIsNote);

public sealed record MunicipalitySectorRowDto(
    string Sector,
    MunicipalityStat Open,
    MunicipalityStat Applications,
    MunicipalityPct NoReaction,
    MunicipalityStat? AvgDaysToFill);

public sealed record MunicipalityInternshipsDto(
    MunicipalityStat Open,
    MunicipalityStat Students,
    IReadOnlyList<MunicipalityBarRowDto> PerLevel,
    MunicipalityStat Applications,
    MunicipalityStat Filled);

public sealed record MunicipalitySeniorsDto(
    MunicipalityStat Open,
    MunicipalityStat JobSeekers,
    IReadOnlyList<MunicipalityBarRowDto> Rows,
    MunicipalityStat Filled);

// ---- Scholen beheren ----

public sealed record MunicipalitySchoolsPageDto(
    string MunicipalityName,
    IReadOnlyList<MunicipalityOptionDto> Regions,
    IReadOnlyList<MunicipalityManagedSchoolDto> Schools,
    int Sharing,
    int NoChoice,
    int OpenInvites);

public sealed record MunicipalityManagedSchoolDto(
    Guid SchoolId,
    string Name,
    string? BrinCode,
    string RegionKern,
    string? DirectorName,
    string? DirectorEmail,
    string StatusLabel,
    string StatusTone,
    bool InviteOpen,
    bool CanManageDirector);

public sealed record MunicipalitySchoolRequest(
    string BrinCode,
    string Name,
    Guid? RegionId,
    string Place,
    string DirectorName,
    string DirectorEmail);

public sealed record MunicipalityBrinCheckDto(
    bool Valid,
    bool ExistsInLobsy,
    bool LinkedToThisMunicipality,
    bool LinkedElsewhere,
    string? SchoolName,
    string Message);

public sealed record MunicipalityDirectorRequest(string DirectorName, string DirectorEmail);

public sealed record MunicipalityActionResultDto(bool Ok, string Message);

// ---- Vacatures van de gemeente ----

public sealed record MunicipalityVacanciesPageDto(
    string MunicipalityName,
    string? HrContactEmail,
    MunicipalityVacancySummaryDto Summary,
    IReadOnlyList<MunicipalityVacancyRowDto> Vacancies,
    IReadOnlyList<MunicipalityOptionDto> Kinds,
    IReadOnlyList<MunicipalityOptionDto> Sectors);

public sealed record MunicipalityVacancySummaryDto(
    int Open,
    int Drafts,
    int PendingApproval,
    int TimesOpened,
    int Applications,
    int FilledThisYear);

public sealed record MunicipalityVacancyRowDto(
    Guid Id,
    string Title,
    string KindColor,
    string StatusKey,
    string StatusLabel,
    string StatusTone,
    string Meta,
    int TimesOpened,
    int Applications);

public sealed record MunicipalityVacancyFormDto(
    Guid? Id,
    string Title,
    string Kind,
    string Sector,
    string Place,
    string Wage,
    string HoursPerWeek,
    string OpenUntil,
    string Description);

public sealed record MunicipalityVacancySaveRequest(
    Guid? Id,
    string Title,
    string Kind,
    string Sector,
    string Place,
    string Wage,
    string HoursPerWeek,
    string OpenUntil,
    string Description,
    bool Publish);

public sealed record MunicipalityVacancySaveResultDto(
    bool Ok,
    Guid? Id,
    string Message,
    IReadOnlyDictionary<string, string> FieldErrors);

// ---- Schoolportaal: delen met de gemeente ----

public sealed record SchoolMunicipalityConsentDto(
    Guid MunicipalityId,
    string MunicipalityName,
    string Status,
    DateTime? DecidedAtUtc,
    string? DecidedByName,
    string? TextVersion,
    string CurrentTextVersion,
    string? ProvinceName = null);

public sealed record SchoolMunicipalityConsentRequest(Guid MunicipalityId, bool Share);

// ---- Beheer (/admin) ----

public sealed record AdminMunicipalityDto(
    Guid Id,
    string Name,
    Guid? CompanyId,
    string? CompanyName,
    string? HrContactEmail,
    int KernMaxDistanceKm,
    int LinkedSchoolCount,
    int UserCount,
    bool IsActive);

public sealed record AdminCreateMunicipalityRequest(string Name, string? HrContactEmail);

public sealed record AdminUpdateMunicipalityRequest(
    string Name,
    string? HrContactEmail,
    int KernMaxDistanceKm,
    IReadOnlyList<string> OpportunityDreamJobKeys);

public sealed record AdminMunicipalityDetailDto(
    AdminMunicipalityDto Municipality,
    IReadOnlyList<AdminMunicipalityRegionDto> Regions,
    IReadOnlyList<AdminMunicipalitySchoolLinkDto> Schools,
    IReadOnlyList<AdminMunicipalityUserDto> Users,
    IReadOnlyList<string> OpportunityDreamJobKeys,
    IReadOnlyList<MunicipalityOptionDto> DreamJobOptions);

/// <summary>Whether the acceptatie demo data of this gemeente can be refilled.</summary>
public sealed record AdminMunicipalityDemoDto(bool CanReset);

public sealed record AdminMunicipalityRegionDto(Guid Id, string Name, IReadOnlyList<string> Places);

public sealed record AdminSetMunicipalityRegionsRequest(IReadOnlyList<AdminMunicipalityRegionDto> Regions);

public sealed record AdminMunicipalitySchoolLinkDto(
    Guid SchoolId,
    string SchoolName,
    string? BrinCode,
    string? RegionName,
    string? PlaceName,
    string ConsentStatus);

public sealed record AdminLinkSchoolRequest(string BrinCode, Guid? RegionId, string? PlaceName);

public sealed record AdminMunicipalityUserDto(Guid Id, string Email, string FullName);

public sealed record AdminCreateMunicipalityUserRequest(string Email, string FullName);
