using System.Text.Json;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Gemeente;

public sealed class MunicipalityDashboardService(JobsyDbContext db) : IMunicipalityDashboardService
{
    public async Task<MunicipalityDashboardDto> GetDashboardAsync(
        Guid municipalityId,
        MunicipalityAudience audience,
        string? regioId,
        string? schoolId,
        string? kern,
        string? group,
        string? period,
        DateOnly? periodFrom,
        DateOnly? periodTo,
        CancellationToken cancellationToken = default)
    {
        var municipality = await db.Municipalities.AsNoTracking()
            .Include(m => m.Company)
            .FirstOrDefaultAsync(m => m.Id == municipalityId && m.IsActive, cancellationToken)
            ?? throw new InvalidOperationException("Gemeente niet gevonden.");

        var regions = await db.MunicipalityRegions.AsNoTracking()
            .Where(r => r.MunicipalityId == municipalityId)
            .Include(r => r.Places)
            .OrderBy(r => r.SortOrder)
            .ToListAsync(cancellationToken);

        var regionPlaces = ResolveRegionPlaces(regions, regioId);

        var links = await db.MunicipalitySchoolLinks.AsNoTracking()
            .Where(l => l.MunicipalityId == municipalityId)
            .Join(db.Schools.AsNoTracking(), l => l.SchoolId, s => s.Id, (l, s) => new SchoolLink(s, l.ShareStatisticsWithMunicipality))
            .ToListAsync(cancellationToken);

        var resolvedPeriod = MunicipalityPeriod.Resolve(period, periodFrom, periodTo, DateTime.UtcNow);
        var schoolYearStart = resolvedPeriod.PrimarySchoolYearStart;
        var schoolYearLabel = SchoolYear.Label(schoolYearStart);
        var center = municipality.CenterLocation ?? municipality.Company.Location;

        var filterSchoolIds = FilterSchoolIds(links, schoolId, kern, regionPlaces);
        var regionScopedSchoolIds = FilterSchoolIds(links, schoolId: null, kern: null, regionPlaces);
        var consentedSchoolIds = links
            .Where(l => l.ShareStatisticsWithMunicipality && filterSchoolIds.Contains(l.School.Id))
            .Select(l => l.School.Id)
            .ToHashSet();
        var consentedForDropdown = links
            .Where(l => l.ShareStatisticsWithMunicipality && regionScopedSchoolIds.Contains(l.School.Id))
            .Select(l => l.School.Id)
            .ToHashSet();

        var aggregates = await db.SchoolClassAggregates.AsNoTracking()
            .Where(a => a.SchoolId != null
                        && filterSchoolIds.Contains(a.SchoolId.Value)
                        && a.SchoolYearStart == schoolYearStart)
            .ToListAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(group))
        {
            aggregates = aggregates
                .Where(a => string.Equals(a.ClassLabel, group, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var consentedAggregates = aggregates.Where(a => consentedSchoolIds.Contains(a.SchoolId!.Value)).ToList();

        var (pupilsCompleted, pupilsTotal) = resolvedPeriod.IsSchoolYearScoped
            ? (consentedAggregates.Sum(a => a.CompletedCount), consentedAggregates.Sum(a => a.PupilCount))
            : await CountPupilsInPeriodAsync(consentedSchoolIds, resolvedPeriod, group, cancellationToken);
        var participatingSchools = links.Count(l =>
            aggregates.Any(a => a.SchoolId == l.School.Id && a.CompletedCount > 0));

        var candidateIds = await LoadMunicipalityCandidateIdsAsync(
            center, municipality.MatchRadiusKm, regionPlaces, cancellationToken);
        var jobSeekersCompleted = audience != MunicipalityAudience.Pupils
            ? await db.CandidateOnboardings.AsNoTracking()
                .CountAsync(
                    o => candidateIds.Contains(o.UserId)
                         && o.CompletedAtUtc != null
                         && o.CompletedAtUtc >= resolvedPeriod.RangeStartUtc
                         && o.CompletedAtUtc < resolvedPeriod.RangeEndUtc,
                    cancellationToken)
            : 0;

        var municipalityVacancyIds = await LoadMunicipalityVacancyIdsAsync(
            center, municipality.MatchRadiusKm, municipality.CompanyId, regionPlaces, cancellationToken);
        var applicationsQuery = db.Applications.AsNoTracking()
            .Where(a => municipalityVacancyIds.Contains(a.VacancyId)
                        && a.CreatedAt >= resolvedPeriod.RangeStartUtc
                        && a.CreatedAt < resolvedPeriod.RangeEndUtc);
        var applicationsTotal = audience != MunicipalityAudience.Pupils
            ? await applicationsQuery.CountAsync(cancellationToken)
            : 0;
        var hiredTotal = audience != MunicipalityAudience.Pupils
            ? await applicationsQuery.CountAsync(a => a.Status == ApplicationStatus.Hired, cancellationToken)
            : 0;

        var showPupils = audience is MunicipalityAudience.Pupils or MunicipalityAudience.Together;
        var showJobSeekers = audience is MunicipalityAudience.JobSeekers or MunicipalityAudience.Together;

        var schoolRows = BuildSchoolRows(links, aggregates, filterSchoolIds, group);
        var reachByKern = showPupils ? BuildReachByKern(links, aggregates) : [];
        var testsPerMonth = showPupils
            ? await BuildTestsPerMonthAsync(consentedSchoolIds, resolvedPeriod, group, cancellationToken)
            : [];

        var dreamCounts = showPupils
            ? MunicipalityJsonCounts.Merge(consentedAggregates.Select(a => MunicipalityJsonCounts.Parse(a.DreamJobCountsJson)))
            : new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var topDreams = showPupils
            ? MunicipalityJsonCounts.Top(dreamCounts, 5).Select(t => Bar(t.Label, t.Count)).ToList()
            : [];
        var rareDreams = showPupils
            ? BuildRareDreamJobs(dreamCounts, municipalityVacancyIds)
            : [];

        var sectorCompare = showPupils
            ? await BuildSectorCompareAsync(dreamCounts, municipalityVacancyIds, cancellationToken)
            : (Rows: Array.Empty<MunicipalitySectorCompareDto>(), Note: (string?)null);

        var pupilCompetencies = showPupils
            ? await BuildPupilCompetenciesAsync(consentedSchoolIds, group, cancellationToken)
            : (Strong: Array.Empty<MunicipalityBarDto>(), Weak: Array.Empty<MunicipalityBarDto>());

        var subjects = showPupils
            ? await BuildSubjectBarsAsync(consentedSchoolIds, group, cancellationToken)
            : (Popular: Array.Empty<MunicipalityBarDto>(), Unpopular: Array.Empty<MunicipalityBarDto>());

        var candidateCompetencies = showJobSeekers
            ? await BuildCandidateCompetenciesAsync(candidateIds, cancellationToken)
            : null;

        var funnel = showJobSeekers
            ? await BuildJobSeekerFunnelAsync(candidateIds, resolvedPeriod, cancellationToken)
            : null;

        var appsBySector = showJobSeekers
            ? await BuildApplicationsBySectorAsync(municipalityVacancyIds, cancellationToken)
            : [];

        var sectorTable = showJobSeekers
            ? await BuildSectorVacancyTableAsync(municipalityVacancyIds, cancellationToken)
            : (Rows: Array.Empty<MunicipalitySectorApplicationsDto>(), Note: (string?)null);

        var abroadRows = showJobSeekers || showPupils
            ? await BuildAbroadTalentAsync(municipality.CompanyId, dreamCounts, candidateIds, audience, cancellationToken)
            : [];

        var linksForFilterOptions = regionPlaces is null
            ? links
            : links.Where(l => regionPlaces.Contains(l.School.City)).ToList();
        var aggregatesForOptions = aggregates.Where(a => linksForFilterOptions.Any(l => l.School.Id == a.SchoolId)).ToList();
        var filters = BuildFilters(linksForFilterOptions, aggregatesForOptions, regions, consentedForDropdown, schoolYearStart);

        string? pupilPeriodNote = !resolvedPeriod.IsSchoolYearScoped && showPupils
            ? $"Leerlingcijfers tellen tests afgerond in {resolvedPeriod.DisplayLabel}."
            : resolvedPeriod.IsSchoolYearScoped && showPupils
                ? $"Leerlingcijfers sluiten aan op schooljaar {schoolYearLabel}."
                : null;

        return new MunicipalityDashboardDto(
            municipality.Name,
            schoolYearLabel,
            resolvedPeriod.DisplayLabel,
            pupilPeriodNote,
            filters,
            new MunicipalityKpiDto(
                participatingSchools,
                links.Count,
                pupilsCompleted,
                pupilsTotal,
                jobSeekersCompleted,
                applicationsTotal,
                hiredTotal),
            schoolRows,
            reachByKern,
            testsPerMonth,
            topDreams,
            rareDreams,
            sectorCompare.Rows,
            sectorCompare.Note,
            pupilCompetencies.Strong,
            pupilCompetencies.Weak,
            candidateCompetencies,
            subjects.Popular,
            subjects.Unpopular,
            funnel,
            appsBySector,
            sectorTable.Rows,
            sectorTable.Note,
            abroadRows,
            "We tonen alleen vacatures waarbij is aangevinkt dat er ook in het buitenland wordt geworven.",
            showPupils,
            showJobSeekers);
    }

    private static HashSet<string>? ResolveRegionPlaces(
        IReadOnlyList<MunicipalityRegion> regions,
        string? regioId)
    {
        if (!Guid.TryParse(regioId, out var rid))
        {
            return null;
        }

        var region = regions.FirstOrDefault(r => r.Id == rid);
        if (region is null || region.Places.Count == 0)
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        return region.Places.Select(p => p.PlaceName).ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static HashSet<Guid> FilterSchoolIds(
        IReadOnlyList<SchoolLink> links,
        string? schoolId,
        string? kern,
        HashSet<string>? regionPlaces)
    {
        IEnumerable<SchoolLink> q = links;
        if (regionPlaces is not null)
        {
            q = q.Where(l => regionPlaces.Contains(l.School.City));
        }

        if (Guid.TryParse(schoolId, out var sid))
        {
            q = q.Where(l => l.School.Id == sid);
        }

        if (!string.IsNullOrWhiteSpace(kern))
        {
            q = q.Where(l => string.Equals(l.School.City, kern, StringComparison.OrdinalIgnoreCase));
        }

        return q.Select(l => l.School.Id).ToHashSet();
    }

    private static MunicipalityFilterOptionsDto BuildFilters(
        IReadOnlyList<SchoolLink> links,
        IReadOnlyList<SchoolClassAggregate> aggregates,
        IReadOnlyList<MunicipalityRegion> regions,
        HashSet<Guid> consentedSchoolIds,
        int schoolYearStart)
    {
        var schools = links
            .Where(l => l.ShareStatisticsWithMunicipality && consentedSchoolIds.Contains(l.School.Id))
            .OrderBy(l => l.School.Name, StringComparer.OrdinalIgnoreCase)
            .Select(l => new MunicipalityOptionDto(l.School.Id.ToString("D"), l.School.Name))
            .ToList();
        schools.Insert(0, new MunicipalityOptionDto("", "Alle scholen"));

        var kernen = links.Select(l => l.School.City).Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
            .Select(c => new MunicipalityOptionDto(c, c))
            .ToList();
        kernen.Insert(0, new MunicipalityOptionDto("", "Alle kernen"));

        var groups = aggregates.Select(a => a.ClassLabel).Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g, StringComparer.OrdinalIgnoreCase)
            .Select(g => new MunicipalityOptionDto(g, g))
            .ToList();
        groups.Insert(0, new MunicipalityOptionDto("", "Alle groepen"));

        var periods = new List<MunicipalityOptionDto>
        {
            new("dit-schooljaar", "Dit schooljaar"),
            new("vorig-schooljaar", "Vorig schooljaar"),
            new("afgelopen-3-maanden", "Afgelopen 3 maanden"),
            new("afgelopen-12-maanden", "Afgelopen 12 maanden"),
            new("aangepast", "Aangepaste periode")
        };

        var regionOptions = regions
            .OrderBy(r => r.SortOrder)
            .Select(r => new MunicipalityOptionDto(r.Id.ToString("D"), r.Name))
            .ToList();
        regionOptions.Insert(0, new MunicipalityOptionDto("", "Alle regio's"));

        _ = schoolYearStart;
        return new MunicipalityFilterOptionsDto(schools, kernen, groups, periods, regionOptions);
    }

    private async Task<(int Completed, int Total)> CountPupilsInPeriodAsync(
        HashSet<Guid> consentedSchoolIds,
        MunicipalityPeriod period,
        string? group,
        CancellationToken cancellationToken)
    {
        if (consentedSchoolIds.Count == 0)
        {
            return (0, 0);
        }

        var classQuery = db.SchoolClasses.AsNoTracking()
            .Where(c => consentedSchoolIds.Contains(c.SchoolId));
        if (!string.IsNullOrWhiteSpace(group))
        {
            classQuery = classQuery.Where(c => c.Name == group);
        }

        var classIds = await classQuery.Select(c => c.Id).ToListAsync(cancellationToken);
        if (classIds.Count == 0)
        {
            return (0, 0);
        }

        var completed = await db.PupilResults.AsNoTracking()
            .CountAsync(
                r => classIds.Contains(r.SchoolClassId)
                     && r.CompletedAtUtc >= period.RangeStartUtc
                     && r.CompletedAtUtc < period.RangeEndUtc,
                cancellationToken);

        var total = await db.PupilCodes.AsNoTracking()
            .CountAsync(c => classIds.Contains(c.SchoolClassId), cancellationToken);

        return (completed, total);
    }

    private static IReadOnlyList<MunicipalitySchoolRowDto> BuildSchoolRows(
        IReadOnlyList<SchoolLink> links,
        IReadOnlyList<SchoolClassAggregate> aggregates,
        HashSet<Guid> filterSchoolIds,
        string? group)
    {
        var rows = new List<MunicipalitySchoolRowDto>();
        foreach (var link in links.Where(l => filterSchoolIds.Contains(l.School.Id)).OrderBy(l => l.School.Name))
        {
            var schoolAggs = aggregates.Where(a => a.SchoolId == link.School.Id).ToList();
            var completed = schoolAggs.Sum(a => a.CompletedCount);
            var total = schoolAggs.Sum(a => a.PupilCount);
            var groupLabel = string.IsNullOrWhiteSpace(group)
                ? (schoolAggs.Select(a => a.ClassLabel).Distinct().Count() <= 1
                    ? schoolAggs.FirstOrDefault()?.ClassLabel ?? "—"
                    : "Meerdere groepen")
                : group;

            MunicipalitySchoolParticipationStatus status;
            int? completedOut = null;
            int? totalOut = null;
            if (!link.ShareStatisticsWithMunicipality)
            {
                status = MunicipalitySchoolParticipationStatus.NoConsent;
            }
            else if (completed < SchoolAnonymity.MinGroupSize)
            {
                status = MunicipalitySchoolParticipationStatus.TooSmall;
            }
            else
            {
                status = MunicipalitySchoolParticipationStatus.Visible;
                completedOut = completed;
                totalOut = total;
            }

            rows.Add(new MunicipalitySchoolRowDto(
                link.School.Name,
                link.School.City,
                groupLabel ?? "—",
                completedOut,
                totalOut,
                status));
        }

        return rows;
    }

    private static IReadOnlyList<MunicipalityBarDto> BuildReachByKern(
        IReadOnlyList<SchoolLink> links,
        IReadOnlyList<SchoolClassAggregate> aggregates)
    {
        return links
            .GroupBy(l => l.School.City, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var schoolIds = g.Select(x => x.School.Id).ToHashSet();
                var consented = g.Where(x => x.ShareStatisticsWithMunicipality).Select(x => x.School.Id).ToHashSet();
                var aggs = aggregates.Where(a => a.SchoolId != null && schoolIds.Contains(a.SchoolId.Value)).ToList();
                var completed = aggs.Where(a => consented.Contains(a.SchoolId!.Value)).Sum(a => a.CompletedCount);
                var total = aggs.Where(a => consented.Contains(a.SchoolId!.Value)).Sum(a => a.PupilCount);
                if (!g.Any(x => x.ShareStatisticsWithMunicipality))
                {
                    return new MunicipalityBarDto(g.Key, 0, null, "geen akkoord");
                }

                if (completed < SchoolAnonymity.MinGroupSize)
                {
                    return new MunicipalityBarDto(g.Key, 0, null, "te weinig gegevens");
                }

                return new MunicipalityBarDto(g.Key, completed, total, null);
            })
            .ToList();
    }

    private async Task<IReadOnlyList<MunicipalityMonthCountDto>> BuildTestsPerMonthAsync(
        HashSet<Guid> consentedSchoolIds,
        MunicipalityPeriod period,
        string? group,
        CancellationToken cancellationToken)
    {
        if (consentedSchoolIds.Count == 0)
        {
            return [];
        }

        var classIdsQuery = db.SchoolClasses.AsNoTracking()
            .Where(c => consentedSchoolIds.Contains(c.SchoolId));
        if (!string.IsNullOrWhiteSpace(group))
        {
            classIdsQuery = classIdsQuery.Where(c => c.Name == group);
        }

        var classIds = await classIdsQuery.Select(c => c.Id).ToListAsync(cancellationToken);
        if (classIds.Count == 0)
        {
            return [];
        }

        var results = await db.PupilResults.AsNoTracking()
            .Where(r => classIds.Contains(r.SchoolClassId)
                        && r.CompletedAtUtc >= period.RangeStartUtc
                        && r.CompletedAtUtc < period.RangeEndUtc)
            .Select(r => r.CompletedAtUtc)
            .ToListAsync(cancellationToken);

        if (results.Count < SchoolAnonymity.MinGroupSize)
        {
            return [];
        }

        var dutchMonths = new[] { "jan", "feb", "mrt", "apr", "mei", "jun", "jul", "aug", "sep", "okt", "nov", "dec" };
        return results
            .GroupBy(d => new { d.Year, d.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MunicipalityMonthCountDto(
                dutchMonths[g.Key.Month - 1],
                g.Count()))
            .ToList();
    }

    private async Task<HashSet<Guid>> LoadMunicipalityCandidateIdsAsync(
        GeoPoint center,
        int radiusKm,
        HashSet<string>? regionPlaces,
        CancellationToken cancellationToken)
    {
        var adultsCutoff = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18);
        var users = await db.Users.AsNoTracking()
            .Where(u => u.Role == UserRole.Candidate
                        && u.IsActive
                        && u.HomeLocation != null
                        && u.DateOfBirth != null
                        && u.DateOfBirth <= adultsCutoff)
            .Select(u => new { u.Id, u.HomeLocation, u.PreferencesJson })
            .ToListAsync(cancellationToken);

        return users
            .Where(u => u.HomeLocation is not null && GeoDistance.IsWithinKm(center, u.HomeLocation, radiusKm))
            .Where(u => regionPlaces is null || PlaceMentionedInPreferences(u.PreferencesJson, regionPlaces))
            .Select(u => u.Id)
            .ToHashSet();
    }

    private static bool PlaceMentionedInPreferences(string? json, HashSet<string> regionPlaces)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return false;
        }

        foreach (var place in regionPlaces)
        {
            if (json.Contains(place, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private async Task<HashSet<Guid>> LoadMunicipalityVacancyIdsAsync(
        GeoPoint center,
        int radiusKm,
        Guid municipalityCompanyId,
        HashSet<string>? regionPlaces,
        CancellationToken cancellationToken)
    {
        var vacancies = await db.Vacancies.AsNoTracking()
            .Where(v => v.Status == VacancyStatus.Active || v.Status == VacancyStatus.Archived
                        || v.CompanyId == municipalityCompanyId)
            .Select(v => new { v.Id, v.Location, v.CompanyId, v.Status, v.CategoryFieldsJson })
            .ToListAsync(cancellationToken);

        return vacancies
            .Where(v => v.CompanyId == municipalityCompanyId
                        || (v.Status == VacancyStatus.Active && GeoDistance.IsWithinKm(center, v.Location, radiusKm)))
            .Where(v => regionPlaces is null || VacancyInRegion(v.CategoryFieldsJson, regionPlaces))
            .Select(v => v.Id)
            .ToHashSet();
    }

    private static bool VacancyInRegion(string? categoryFieldsJson, HashSet<string> regionPlaces)
    {
        var place = MunicipalityVacancyService.ReadPlaceForFilter(categoryFieldsJson);
        if (string.IsNullOrWhiteSpace(place))
        {
            return false;
        }

        return regionPlaces.Contains(place);
    }

    private static IReadOnlyList<MunicipalityBarDto> BuildRareDreamJobs(
        Dictionary<string, int> dreamCounts,
        HashSet<Guid> municipalityVacancyIds)
    {
        _ = municipalityVacancyIds;
        var rare = MunicipalityJsonCounts.Top(dreamCounts, 50, ascending: true)
            .Where(t => t.Count >= SchoolAnonymity.MinDreamJobCount && t.Count < 15)
            .Take(5)
            .Select(t => Bar(MunicipalityDreamJobSectorMap.DisplayDreamJob(t.Label), t.Count))
            .ToList();
        return rare;
    }

    private async Task<(IReadOnlyList<MunicipalitySectorCompareDto> Rows, string? Note)> BuildSectorCompareAsync(
        Dictionary<string, int> dreamCounts,
        HashSet<Guid> vacancyIds,
        CancellationToken cancellationToken)
    {
        var sectorInterest = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, count) in dreamCounts)
        {
            var sector = MunicipalityDreamJobSectorMap.SectorForDreamJobKey(key);
            if (sector is null)
            {
                continue;
            }

            sectorInterest[sector] = sectorInterest.GetValueOrDefault(sector) + count;
        }

        var vacancySectors = await db.Vacancies.AsNoTracking()
            .Where(v => vacancyIds.Contains(v.Id) && v.Status == VacancyStatus.Active)
            .Select(v => new { v.WorkTypes, v.WorkTypeLabels })
            .ToListAsync(cancellationToken);

        var sectorVacancies = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var v in vacancySectors)
        {
            foreach (var label in WorkTypeLabels.ResolveLabels(v.WorkTypes, v.WorkTypeLabels))
            {
                sectorVacancies[label] = sectorVacancies.GetValueOrDefault(label) + 1;
            }
        }

        var allSectors = sectorInterest.Keys.Union(sectorVacancies.Keys, StringComparer.OrdinalIgnoreCase).ToList();
        if (allSectors.Count == 0)
        {
            return ([], "Nog geen vergelijkbare gegevens in Lobsy voor deze filters.");
        }

        var rows = allSectors
            .Select(s => new MunicipalitySectorCompareDto(
                s,
                sectorInterest.GetValueOrDefault(s),
                sectorVacancies.GetValueOrDefault(s)))
            .OrderByDescending(r => Math.Max(r.PupilInterest, r.Vacancies))
            .Take(8)
            .ToList();

        string? note = rows.Count > 0
            ? "Alleen vacatures die via Lobsy in de gemeente staan tellen mee."
            : null;
        return (rows, note);
    }

    private async Task<(IReadOnlyList<MunicipalityBarDto> Strong, IReadOnlyList<MunicipalityBarDto> Weak)> BuildPupilCompetenciesAsync(
        HashSet<Guid> consentedSchoolIds,
        string? group,
        CancellationToken cancellationToken)
    {
        if (consentedSchoolIds.Count == 0)
        {
            return ([], []);
        }

        var classIdsQuery = db.SchoolClasses.AsNoTracking()
            .Where(c => consentedSchoolIds.Contains(c.SchoolId));
        if (!string.IsNullOrWhiteSpace(group))
        {
            classIdsQuery = classIdsQuery.Where(c => c.Name == group);
        }

        var classIds = await classIdsQuery.Select(c => c.Id).ToListAsync(cancellationToken);
        var results = await db.PupilResults.AsNoTracking()
            .Where(r => classIds.Contains(r.SchoolClassId))
            .Select(r => r.CompetenceScoresJson)
            .ToListAsync(cancellationToken);

        if (results.Count < SchoolAnonymity.MinGroupSize)
        {
            return ([], []);
        }

        var strongCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var json in results)
        {
            foreach (var (code, score) in ParseCompetenceScores(json))
            {
                if (score >= CompetencySkillBands.StrongMin
                    && PupilG78V4CompetencyTexts.All.Any(c => string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase)))
                {
                    var title = PupilG78V4CompetencyTexts.For(code).Title;
                    strongCounts[title] = strongCounts.GetValueOrDefault(title) + 1;
                }
            }
        }

        if (strongCounts.Sum(kv => kv.Value) < SchoolAnonymity.MinGroupSize)
        {
            return ([], []);
        }

        var strong = MunicipalityJsonCounts.Top(strongCounts, 3)
            .Select(t => Bar(t.Label, t.Count))
            .ToList();
        var weak = MunicipalityJsonCounts.Top(strongCounts, 50, ascending: true)
            .Take(3)
            .Select(t => Bar(t.Label, t.Count))
            .ToList();
        return (strong, weak);
    }

    private static IEnumerable<(string Code, int Score)> ParseCompetenceScores(string json)
    {
        using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            yield break;
        }

        foreach (var prop in doc.RootElement.EnumerateObject())
        {
            if (prop.Value.TryGetInt32(out var score))
            {
                yield return (prop.Name, score);
            }
            else if (prop.Value.TryGetDouble(out var d))
            {
                yield return (prop.Name, (int)Math.Round(d));
            }
        }
    }

    private async Task<(IReadOnlyList<MunicipalityBarDto> Popular, IReadOnlyList<MunicipalityBarDto> Unpopular)> BuildSubjectBarsAsync(
        HashSet<Guid> consentedSchoolIds,
        string? group,
        CancellationToken cancellationToken)
    {
        if (consentedSchoolIds.Count == 0)
        {
            return ([], []);
        }

        var classIdsQuery = db.SchoolClasses.AsNoTracking()
            .Where(c => consentedSchoolIds.Contains(c.SchoolId));
        if (!string.IsNullOrWhiteSpace(group))
        {
            classIdsQuery = classIdsQuery.Where(c => c.Name == group);
        }

        var classIds = await classIdsQuery.Select(c => c.Id).ToListAsync(cancellationToken);
        var progress = await db.PupilProgresses.AsNoTracking()
            .Join(db.PupilCodes.AsNoTracking(), p => p.PupilCodeId, c => c.Id, (p, c) => new { p.VakScoresJson, c.SchoolClassId })
            .Where(x => classIds.Contains(x.SchoolClassId) && x.VakScoresJson != null)
            .Select(x => x.VakScoresJson!)
            .ToListAsync(cancellationToken);

        if (progress.Count < SchoolAnonymity.MinGroupSize)
        {
            return ([], []);
        }

        var likes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var json in progress)
        {
            var scores = PupilVakScores.Parse(json);
            foreach (var vak in scores)
            {
                if (PupilVakScores.IsStrong(vak))
                {
                    var label = PupilVakSubjectLabels.Nl(vak.SubjectKey);
                    likes[label] = likes.GetValueOrDefault(label) + 1;
                }
            }
        }

        var popular = MunicipalityJsonCounts.Top(likes, 3).Select(t => Bar(t.Label, t.Count)).ToList();
        var unpopular = MunicipalityJsonCounts.Top(likes, 50, ascending: true).Take(3)
            .Select(t => Bar(t.Label, t.Count)).ToList();
        return (popular, unpopular);
    }

    private async Task<MunicipalityCandidateCompetencyDto?> BuildCandidateCompetenciesAsync(
        HashSet<Guid> candidateIds,
        CancellationToken cancellationToken)
    {
        if (candidateIds.Count < SchoolAnonymity.MinGroupSize)
        {
            return null;
        }

        var rows = await db.CandidateCompetencies.AsNoTracking()
            .Where(c => candidateIds.Contains(c.UserId) && c.CompletedAtUtc != null)
            .ToListAsync(cancellationToken);

        if (rows.Count < SchoolAnonymity.MinGroupSize)
        {
            return null;
        }

        var names = new (string Label, Func<CandidateCompetency, int?> Get)[]
        {
            ("Samenwerken", c => c.SamenwerkenPercent),
            ("Resultaat halen", c => c.ResultaatgerichtheidPercent),
            ("Omgaan met druk", c => c.StressbestendigheidPercent),
            ("Nieuwe ideeën", c => c.InnovatiePercent),
            ("Contact met anderen", c => c.ExtraversiePercent)
        };

        var strong = new List<MunicipalityBarDto>();
        var weak = new List<MunicipalityBarDto>();
        foreach (var (label, get) in names)
        {
            var count = rows.Count(r =>
            {
                var p = get(r);
                return p is >= CompetencySkillBands.StrongMin;
            });
            if (count >= SchoolAnonymity.MinGroupSize && count >= rows.Count / 3)
            {
                strong.Add(Bar(label, count));
            }
            else if (count > 0 && count < rows.Count / 2)
            {
                weak.Add(Bar(label, count));
            }
        }

        return new MunicipalityCandidateCompetencyDto(
            strong.OrderByDescending(b => b.Count).Take(3).ToList(),
            weak.OrderBy(b => b.Count).Take(2).ToList());
    }

    private async Task<MunicipalityJobSeekerFunnelDto?> BuildJobSeekerFunnelAsync(
        HashSet<Guid> candidateIds,
        MunicipalityPeriod period,
        CancellationToken cancellationToken)
    {
        if (candidateIds.Count < SchoolAnonymity.MinGroupSize)
        {
            return null;
        }

        var onboardings = await db.CandidateOnboardings.AsNoTracking()
            .Where(o => candidateIds.Contains(o.UserId))
            .ToListAsync(cancellationToken);
        var started = onboardings.Count(o =>
            o.StartedAtUtc >= period.RangeStartUtc && o.StartedAtUtc < period.RangeEndUtc);
        var completed = onboardings.Count(o =>
            o.CompletedAtUtc is not null
            && o.CompletedAtUtc >= period.RangeStartUtc
            && o.CompletedAtUtc < period.RangeEndUtc);
        var applied = await db.Applications.AsNoTracking()
            .CountAsync(
                a => a.CandidateUserId != null
                     && candidateIds.Contains(a.CandidateUserId.Value)
                     && a.CreatedAt >= period.RangeStartUtc
                     && a.CreatedAt < period.RangeEndUtc,
                cancellationToken);
        var hired = await db.Applications.AsNoTracking()
            .CountAsync(
                a => a.CandidateUserId != null
                     && candidateIds.Contains(a.CandidateUserId.Value)
                     && a.Status == ApplicationStatus.Hired
                     && a.CreatedAt >= period.RangeStartUtc
                     && a.CreatedAt < period.RangeEndUtc,
                cancellationToken);

        if (started < SchoolAnonymity.MinGroupSize)
        {
            return null;
        }

        return new MunicipalityJobSeekerFunnelDto(started, completed, applied, hired);
    }

    private async Task<IReadOnlyList<MunicipalityBarDto>> BuildApplicationsBySectorAsync(
        HashSet<Guid> vacancyIds,
        CancellationToken cancellationToken)
    {
        var data = await db.Applications.AsNoTracking()
            .Where(a => vacancyIds.Contains(a.VacancyId))
            .Join(db.Vacancies.AsNoTracking(), a => a.VacancyId, v => v.Id, (a, v) => v)
            .Select(v => new { v.WorkTypes, v.WorkTypeLabels })
            .ToListAsync(cancellationToken);

        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var v in data)
        {
            foreach (var label in WorkTypeLabels.ResolveLabels(v.WorkTypes, v.WorkTypeLabels))
            {
                counts[label] = counts.GetValueOrDefault(label) + 1;
            }
        }

        return MunicipalityJsonCounts.Top(counts, 5).Select(t => Bar(t.Label, t.Count)).ToList();
    }

    private async Task<(IReadOnlyList<MunicipalitySectorApplicationsDto> Rows, string? Note)> BuildSectorVacancyTableAsync(
        HashSet<Guid> vacancyIds,
        CancellationToken cancellationToken)
    {
        var vacancies = await db.Vacancies.AsNoTracking()
            .Where(v => vacancyIds.Contains(v.Id) && v.Status == VacancyStatus.Active)
            .Select(v => new { v.Id, v.WorkTypes, v.WorkTypeLabels })
            .ToListAsync(cancellationToken);

        var apps = await db.Applications.AsNoTracking()
            .Where(a => vacancyIds.Contains(a.VacancyId))
            .GroupBy(a => a.VacancyId)
            .Select(g => new { VacancyId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var appByVacancy = apps.ToDictionary(x => x.VacancyId, x => x.Count);
        var sectorVacancies = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var sectorApps = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var v in vacancies)
        {
            foreach (var label in WorkTypeLabels.ResolveLabels(v.WorkTypes, v.WorkTypeLabels))
            {
                sectorVacancies[label] = sectorVacancies.GetValueOrDefault(label) + 1;
                sectorApps[label] = sectorApps.GetValueOrDefault(label) + appByVacancy.GetValueOrDefault(v.Id);
            }
        }

        var rows = sectorVacancies
            .Select(kv =>
            {
                var appsCount = sectorApps.GetValueOrDefault(kv.Key);
                var per = kv.Value == 0 ? 0m : Math.Round((decimal)appsCount / kv.Value, 1);
                return new MunicipalitySectorApplicationsDto(kv.Key, kv.Value, appsCount, per);
            })
            .OrderByDescending(r => r.Vacancies)
            .Take(6)
            .ToList();

        string? note = rows.Count == 0
            ? "Nog geen actieve vacatures in Lobsy binnen deze gemeente."
            : "Alleen sollicitaties via Lobsy tellen mee.";
        return (rows, note);
    }

    private async Task<IReadOnlyList<MunicipalityAbroadTalentRowDto>> BuildAbroadTalentAsync(
        Guid municipalityCompanyId,
        Dictionary<string, int> dreamCounts,
        HashSet<Guid> _,
        MunicipalityAudience audience,
        CancellationToken cancellationToken)
    {
        var abroadVacancies = await db.Vacancies.AsNoTracking()
            .Where(v => v.RecruitsAbroad && (v.CompanyId == municipalityCompanyId || v.Status == VacancyStatus.Active))
            .Select(v => v.Title)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (abroadVacancies.Count == 0)
        {
            return [];
        }

        var rows = new List<MunicipalityAbroadTalentRowDto>();
        foreach (var title in abroadVacancies.Take(8))
        {
            int? pupilInterest = null;
            if (audience is MunicipalityAudience.Pupils or MunicipalityAudience.Together)
            {
                var key = DreamJobCatalog.TryResolveKey(title, out var k) ? k : title;
                var sum = dreamCounts.Where(d =>
                        string.Equals(d.Key, key, StringComparison.OrdinalIgnoreCase)
                        || MunicipalityDreamJobSectorMap.DisplayDreamJob(d.Key).Contains(title, StringComparison.OrdinalIgnoreCase))
                    .Sum(d => d.Value);
                pupilInterest = sum >= SchoolAnonymity.MinGroupSize ? sum : null;
            }

            rows.Add(new MunicipalityAbroadTalentRowDto(title, pupilInterest, MatchingJobSeekers: null));
        }

        return rows;
    }

    private static MunicipalityBarDto Bar(string label, int count, int? total = null) =>
        new(label, count, total, null);

    private sealed record SchoolLink(School School, bool ShareStatisticsWithMunicipality);
}
