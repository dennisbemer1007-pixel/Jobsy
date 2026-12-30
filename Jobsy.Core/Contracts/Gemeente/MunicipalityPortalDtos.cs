using Jobsy.Core.Gemeente;

namespace Jobsy.Core.Contracts.Gemeente;

public sealed record MunicipalityFilterOptionsDto(
    IReadOnlyList<MunicipalityOptionDto> Schools,
    IReadOnlyList<MunicipalityOptionDto> Kernen,
    IReadOnlyList<MunicipalityOptionDto> Groups,
    IReadOnlyList<MunicipalityOptionDto> Periods,
    IReadOnlyList<MunicipalityOptionDto> Regions);

public sealed record MunicipalityOptionDto(string Value, string Label);

public sealed record MunicipalityDashboardDto(
    string MunicipalityName,
    string SchoolYearLabel,
    string PeriodLabel,
    string? PupilPeriodScopeNote,
    MunicipalityFilterOptionsDto Filters,
    MunicipalityKpiDto Kpis,
    IReadOnlyList<MunicipalitySchoolRowDto> Schools,
    IReadOnlyList<MunicipalityBarDto> ReachByKern,
    IReadOnlyList<MunicipalityMonthCountDto> TestsPerMonth,
    IReadOnlyList<MunicipalityBarDto> TopDreamJobs,
    IReadOnlyList<MunicipalityBarDto> RareDreamJobs,
    IReadOnlyList<MunicipalitySectorCompareDto> DreamJobsVsVacancies,
    string? SectorCompareNote,
    IReadOnlyList<MunicipalityBarDto> StrongPupilCompetencies,
    IReadOnlyList<MunicipalityBarDto> WeakPupilCompetencies,
    MunicipalityCandidateCompetencyDto? CandidateCompetencies,
    IReadOnlyList<MunicipalityBarDto> PopularSubjects,
    IReadOnlyList<MunicipalityBarDto> UnpopularSubjects,
    MunicipalityJobSeekerFunnelDto? JobSeekerFunnel,
    IReadOnlyList<MunicipalityBarDto> ApplicationsBySector,
    IReadOnlyList<MunicipalitySectorApplicationsDto> SectorVacancyTable,
    string? SectorTableNote,
    IReadOnlyList<MunicipalityAbroadTalentRowDto> AbroadTalentRows,
    string AbroadTalentFootnote,
    bool ShowPupilSections,
    bool ShowJobSeekerSections);

public sealed record MunicipalityKpiDto(
    int ParticipatingSchools,
    int LinkedSchools,
    int PupilsCompleted,
    int PupilsTotal,
    int JobSeekersCompleted,
    int ApplicationsInMunicipality,
    int HiredInMunicipality);

public sealed record MunicipalitySchoolRowDto(
    string SchoolName,
    string Kern,
    string GroupLabel,
    int? Completed,
    int? Total,
    MunicipalitySchoolParticipationStatus Status);

public sealed record MunicipalityBarDto(string Label, int Count, int? Total, string? Note);

public sealed record MunicipalityMonthCountDto(string MonthLabel, int Count);

public sealed record MunicipalitySectorCompareDto(string Sector, int PupilInterest, int Vacancies);

public sealed record MunicipalityCandidateCompetencyDto(
    IReadOnlyList<MunicipalityBarDto> OftenStrong,
    IReadOnlyList<MunicipalityBarDto> LessOftenStrong);

public sealed record MunicipalityJobSeekerFunnelDto(
    int Started,
    int Completed,
    int Applied,
    int Hired);

public sealed record MunicipalitySectorApplicationsDto(
    string Sector,
    int Vacancies,
    int Applications,
    decimal PerVacancy);

public sealed record MunicipalityAbroadTalentRowDto(
    string Occupation,
    int? PupilInterest,
    int? MatchingJobSeekers);

public sealed record MunicipalityVacancyListDto(
    string MunicipalityName,
    MunicipalityVacancySummaryDto Summary,
    IReadOnlyList<MunicipalityVacancyRowDto> Vacancies);

public sealed record MunicipalityVacancySummaryDto(
    int Total,
    int Open,
    int Closed,
    int Impressions,
    int Applications);

public sealed record MunicipalityVacancyRowDto(
    Guid Id,
    string Title,
    string KindLabel,
    string SectorLabel,
    string Place,
    string HoursLabel,
    string StatusLabel,
    int Impressions,
    int Applications,
    bool IsDraft);

public sealed record MunicipalityVacancyDraftRequest(
    Guid? Id,
    string Title,
    string Description,
    string Kind,
    string? Sector,
    string Place,
    decimal? HoursPerWeek,
    DateOnly? StartDate,
    bool SuitableFor65Plus,
    bool RecruitsAbroad,
    bool Publish);

public sealed record AdminMunicipalityDto(
    Guid Id,
    string Name,
    Guid CompanyId,
    string CompanyName,
    int LinkedSchoolCount,
    bool IsActive);

public sealed record AdminCreateMunicipalityRequest(string Name, Guid CompanyId);

public sealed record AdminMunicipalitySchoolLinkDto(
    Guid SchoolId,
    string SchoolName,
    string City,
    bool ShareStatisticsWithMunicipality);

public sealed record AdminSetMunicipalitySchoolLinksRequest(
    IReadOnlyList<AdminMunicipalitySchoolLinkDto> Schools);

public sealed record AdminCreateMunicipalityUserRequest(string Email, string FullName);

public sealed record AdminMunicipalityRegionDto(Guid Id, string Name, IReadOnlyList<string> Places);

public sealed record AdminSetMunicipalityRegionsRequest(IReadOnlyList<AdminMunicipalityRegionDto> Regions);

public sealed record MunicipalitySchoolsPageDto(
    string MunicipalityName,
    string SchoolYearLabel,
    MunicipalitySchoolsSummaryDto Summary,
    IReadOnlyList<MunicipalitySchoolListRowDto> Schools);

public sealed record MunicipalitySchoolsSummaryDto(
    int TotalSchools,
    int ParticipatingSchools,
    int SchoolsSharingStatistics,
    int OpenDirectorInvites);

public sealed record MunicipalitySchoolListRowDto(
    Guid SchoolId,
    string SchoolName,
    string Kern,
    string KindLabel,
    string ParticipationStatus,
    int? TestsCompleted,
    int? TestsTotal,
    string ShareWithMunicipalityStatus,
    string DirectorStatus);

public sealed record MunicipalityCreateSchoolRequest(
    string Name,
    string City,
    string SchoolKind,
    string? BrinCode,
    string DirectorName,
    string DirectorEmail);
