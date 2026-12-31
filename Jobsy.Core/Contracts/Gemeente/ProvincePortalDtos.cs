namespace Jobsy.Core.Contracts.Gemeente;

/// <summary>
/// One bar. <see cref="ValueText"/> is already safe to show: hidden figures read "minder dan 5", "verborgen"
/// or "te weinig scholen", and then <see cref="Fraction"/> is 0.
/// </summary>
public sealed record ProvinceBarDto(string Label, string? Sub, double Fraction, string Tone, string ValueText);

public sealed record ProvincePairedDto(string Label, string? Sub, IReadOnlyList<ProvinceBarDto> Lines);

public sealed record ProvinceKpiDto(string Label, string Value, string? Sub, string Foot, string? Bench);

public sealed record ProvinceInsightDto(string Tone, string Tag, IReadOnlyList<MunicipalityTextPart> Text, string CtaLabel, string CtaTab);

public sealed record ProvinceFiltersDto(
    IReadOnlyList<MunicipalityOptionDto> Gemeenten,
    IReadOnlyList<MunicipalityOptionDto> Periods,
    IReadOnlyList<MunicipalityOptionDto> Compares,
    IReadOnlyList<MunicipalityOptionDto> Schools,
    IReadOnlyList<MunicipalityOptionDto> Tests,
    IReadOnlyList<MunicipalityOptionDto> VacancyKinds,
    IReadOnlyList<MunicipalityOptionDto> Sectors,
    string GemeenteId,
    string Period,
    string FromMonth,
    string ToMonth,
    string Compare,
    string Test,
    string VacancyKind,
    string Sector,
    IReadOnlyList<string> Chips);

public sealed record ProvinceDashboardQuery(
    string Tab,
    string? Period,
    string? FromMonth,
    string? ToMonth,
    string? Compare,
    string? Test,
    string? VacancyKind,
    string? Sector);

public sealed record ProvinceDashboardDto(
    Guid ProvinceId,
    string ProvinceName,
    Guid? ScopeId,
    string? ScopeName,
    string Tab,
    bool IsDemo,
    ProvinceFiltersDto Filters,
    int SharingSchools,
    int LinkedSchools,
    bool PupilsVisible,
    DateOnly UpdatedOn,
    string PeriodLabel,
    string ConnectedBadge,
    string JobSeekersBadge,
    string OpenVacanciesBadge,
    ProvinceSamenhangDto? Samenhang,
    ProvinceGemeentenTabDto? Gemeenten,
    ProvinceScholenTabDto? Scholen,
    ProvinceWerkzoekendenTabDto? Werkzoekenden,
    ProvinceCompetentiesTabDto? Competenties,
    ProvinceVacaturesTabDto? Vacatures);

public sealed record ProvinceRegionTileDto(string Name, string Kernen, string JobSeekers, string Started, string Open, string Applications);

public sealed record ProvinceTransportDto(string NoCar, string? HeroPct, IReadOnlyList<ProvinceBarDto> Rows, bool TooFew);

public sealed record ProvinceSamenhangDto(
    IReadOnlyList<ProvinceInsightDto> Insights,
    IReadOnlyList<ProvinceKpiDto> Kpis,
    IReadOnlyList<ProvincePairedDto> HiddenTalent,
    IReadOnlyList<ProvinceRegionTileDto> RegionTiles,
    IReadOnlyList<IReadOnlyList<string>> ScopeCompare,
    IReadOnlyList<ProvinceBarDto> Barriers,
    string StartedTotal,
    ProvinceTransportDto Transport,
    IReadOnlyList<string> InterestSeries,
    IReadOnlyList<ProvincePairedDto> Interests);

/// <summary>A row of the comparison table. <see cref="Id"/> is null for a gemeente that is not connected.</summary>
public sealed record ProvinceCompareRowDto(Guid? Id, string Name, string Region, IReadOnlyList<string> Cells);

public sealed record ProvinceTileDto(Guid? Id, string Name, int Row, int Column, int Span, string Level, string Open, string JobSeekers);

public sealed record ProvinceMultipleDto(string Title, string ProvincePct, string Tone, IReadOnlyList<ProvinceBarDto> Rows);

public sealed record ProvinceGemeentenTabDto(
    IReadOnlyList<ProvinceKpiDto> Kpis,
    IReadOnlyList<ProvinceCompareRowDto> Rows,
    IReadOnlyList<string> Footer,
    IReadOnlyList<ProvinceTileDto> Tiles,
    IReadOnlyList<ProvinceMultipleDto> Multiples,
    string SeekersTotal,
    string VacanciesTotal,
    IReadOnlyList<ProvincePairedDto> SeekersVsVacancies);

public sealed record ProvinceSchoolRowDto(string Name, string Gemeente, string Test, string Status, string StatusTone, string Result);

public sealed record ProvinceScholenTabDto(
    IReadOnlyList<ProvinceSchoolRowDto> Schools,
    string? ReachPct,
    string? ReachText,
    IReadOnlyList<ProvinceBarDto> Reach,
    MunicipalityMonthlyDto Monthly,
    string PupilTotal,
    IReadOnlyList<ProvinceBarDto> Dreams,
    string OtherDreams,
    IReadOnlyList<ProvinceBarDto> Opportunity,
    IReadOnlyList<ProvinceBarDto> Subjects);

public sealed record ProvinceWerkzoekendenTabDto(
    IReadOnlyList<ProvinceBarDto> Funnel,
    string Applications,
    string Started,
    string JobSeekers,
    IReadOnlyList<ProvinceBarDto> Sectors,
    IReadOnlyList<ProvinceBarDto> Hours,
    IReadOnlyList<ProvinceBarDto> Times,
    IReadOnlyList<ProvinceBarDto> Ages,
    IReadOnlyList<ProvinceBarDto> Barriers,
    ProvinceTransportDto Transport);

/// <summary>Strong, middle and to-grow shares; <see cref="Text"/> is "minder dan 5" when any part is too small.</summary>
public sealed record ProvinceStackDto(string Label, double Strong, double Middle, double Grow, string Text, bool Hidden, IReadOnlyList<string> Cells);

public sealed record ProvinceCompetentiesTabDto(
    string PupilTotal,
    IReadOnlyList<ProvinceStackDto> PupilStacks,
    string Tested,
    string Started,
    IReadOnlyList<ProvinceBarDto> JobSeekers,
    IReadOnlyList<string> InterestSeries,
    IReadOnlyList<ProvincePairedDto> Interests);

public sealed record ProvinceKindRowDto(string Label, string Color, string Open, string Applications, string NoReply, string Filled, string Wish);

public sealed record ProvinceVacaturesTabDto(
    IReadOnlyList<ProvinceKpiDto> Kpis,
    IReadOnlyList<ProvinceKindRowDto> Kinds,
    IReadOnlyList<string> KindsFooter,
    IReadOnlyList<IReadOnlyList<string>> Sectors,
    IReadOnlyList<string> SectorsFooter,
    string SectorsPublished,
    bool HasUnpublished,
    string Started,
    string OpenTotal,
    IReadOnlyList<ProvincePairedDto> Hours,
    string StageOpen,
    string StageSeekers,
    string StageApplications,
    string StageFilled,
    IReadOnlyList<ProvinceBarDto> Stages,
    string SeniorOpen,
    string SeniorSeekers,
    string SeniorApplications,
    string SeniorFilled,
    IReadOnlyList<ProvinceBarDto> Seniors);

public sealed record ProvinceGemeenteListRowDto(
    Guid? Id,
    string Name,
    string Region,
    bool Connected,
    string? ContactFunction,
    string SharingSchools);

public sealed record ProvinceGemeentenPageDto(
    string ProvinceName,
    bool IsDemo,
    int Connected,
    int Total,
    int SharingSchools,
    int LinkedSchools,
    IReadOnlyList<ProvinceGemeenteListRowDto> Rows);

public sealed record AdminProvinceDto(Guid Id, string Name, bool IsActive, int Linked, int Total);

public sealed record AdminCreateProvinceRequest(string Name, IReadOnlyList<string>? MunicipalityNames);

public sealed record AdminProvinceGemeenteDto(Guid Id, string Name, bool Linked);

public sealed record AdminProvinceDetailDto(
    Guid Id,
    string Name,
    bool IsActive,
    IReadOnlyList<string> MunicipalityNames,
    IReadOnlyList<AdminProvinceGemeenteDto> Linked,
    IReadOnlyList<AdminProvinceGemeenteDto> Available,
    IReadOnlyList<AdminMunicipalityUserDto> Users);

public sealed record AdminProvinceLinkRequest(Guid MunicipalityId);
