using System.Text.Json;
using Jobsy.Core.Contracts;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Gemeente;

internal sealed record AreaSchool(
    Guid SchoolId,
    string Name,
    string? BrinCode,
    Guid? RegionId,
    string? RegionName,
    string? PlaceName,
    MunicipalityConsentStatus Consent,
    bool InviteOpen)
{
    public bool Shares => Consent == MunicipalityConsentStatus.Granted;
}

internal sealed record AreaJobSeeker(
    Guid UserId,
    MunicipalityKern Kern,
    int? Age,
    CandidatePreferencesDto? Prefs,
    bool HasCar,
    DateTime? StartedAtUtc,
    DateTime? ProfileDoneAtUtc,
    DateTime? CompletedAtUtc,
    DateTime? TestDoneAtUtc,
    IReadOnlyDictionary<string, int?> Competencies,
    IReadOnlyList<char> Interests,
    IReadOnlyList<CandidateMatchedVacancyDto> RecentMatches,
    DateTime? FirstAppliedAtUtc,
    DateTime? InvitedAtUtc,
    DateTime? HiredAtUtc)
{
    public bool HasStatus(string code) => Prefs?.WorkStatuses?.Any(s => string.Equals(s, code, StringComparison.OrdinalIgnoreCase)) == true;

    public bool HasContract(string code) => Prefs?.ContractPreferences?.Any(s => string.Equals(s, code, StringComparison.OrdinalIgnoreCase)) == true;

    public bool CompletedBy(DateTime endUtc) => CompletedAtUtc is { } c && c < endUtc;
}

internal sealed record AreaVacancy(
    Guid Id,
    Guid CompanyId,
    MunicipalityKern Kern,
    GeoPoint Location,
    IReadOnlyList<string> Kinds,
    IReadOnlyList<string> Sectors,
    VacancyStatus Status,
    DateTime CreatedAtUtc,
    DateTime? PublishedAtUtc,
    DateTime? ClosedAtUtc,
    bool NeedsCarOrLicense,
    decimal? MinHours,
    decimal? MaxHours,
    bool DaytimeWeekdaysOnly,
    bool EveningWeekendOrOnCall,
    string? ContractType,
    string? EducationLevel,
    string? PhysicalLoad)
{
    /// <summary>Open at the end of a period: published before it and not closed before it.</summary>
    public bool OpenAt(DateTime endUtc)
        => Status is not (VacancyStatus.Draft or VacancyStatus.PendingApproval)
           && PublishedAtUtc is { } p && p < endUtc
           && (ClosedAtUtc is null || ClosedAtUtc >= endUtc)
           && (Status != VacancyStatus.Archived || ClosedAtUtc is not null)
           && (Status != VacancyStatus.Fulfilled || ClosedAtUtc is not null);
}

/// <summary>One application; <see cref="FirstReactionAtUtc"/> is the first employer action (viewed or a status change).</summary>
internal sealed record AreaApplication(
    Guid VacancyId,
    Guid? CandidateUserId,
    DateTime CreatedAtUtc,
    DateTime? InvitedAtUtc,
    DateTime? HiredAtUtc,
    DateTime? FirstReactionAtUtc = null);

/// <summary>A gemeente counted in a province view (one synthetic region per gemeente).</summary>
internal sealed record AreaMunicipality(Guid Id, string Name, Guid CompanyId);

internal sealed class MunicipalityAreaData
{
    /// <summary>The gemeente, or for a province a synthetic record with the province id and name.</summary>
    public required Municipality Municipality { get; init; }

    /// <summary>Linked gemeenten when this is a province view; empty for a gemeente.</summary>
    public IReadOnlyList<AreaMunicipality> ProvinceMunicipalities { get; init; } = [];

    public bool IsProvince { get; init; }

    /// <summary>Company ids whose vacancies are the gemeente's own vacancies.</summary>
    public IReadOnlySet<Guid> MunicipalCompanyIds { get; init; } = new HashSet<Guid>();

    public required IReadOnlyList<MunicipalityRegion> Regions { get; init; }
    public required MunicipalityKernResolver Kernen { get; init; }
    public required IReadOnlyList<AreaSchool> Schools { get; init; }
    public required IReadOnlyList<SchoolYearAggregate> YearAggregates { get; init; }
    public required IReadOnlyList<AreaJobSeeker> JobSeekers { get; init; }
    public required IReadOnlyList<AreaVacancy> Vacancies { get; init; }
    public required IReadOnlyList<AreaApplication> Applications { get; init; }
    public required IReadOnlyList<(Guid VacancyId, DateTime AtUtc)> Clicks { get; init; }
    public required DateTime NowUtc { get; init; }
}

/// <summary>
/// Loads everything one municipality may see, already reduced to kern level.
/// Never touches sollicitatielogboek, UWV-shares or private preferences.
/// </summary>
internal static class MunicipalityAreaLoader
{
    private static readonly JsonSerializerOptions PrefsJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public static async Task<MunicipalityAreaData> LoadAsync(
        JobsyDbContext db,
        Guid municipalityId,
        DateTime nowUtc,
        DateTime earliestUtc,
        CancellationToken ct)
    {
        var municipality = await db.Municipalities.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == municipalityId, ct)
            ?? throw new KeyNotFoundException("Gemeente niet gevonden.");
        db.DemoMunicipalityScopeId = MunicipalityDemoScope.Of(municipality);

        var regions = await db.MunicipalityRegions.AsNoTracking()
            .Include(r => r.Places)
            .Where(r => r.MunicipalityId == municipalityId)
            .OrderBy(r => r.SortOrder).ThenBy(r => r.Name)
            .ToListAsync(ct);

        var kernList = regions
            .SelectMany(r => r.Places
                .Where(p => p.Latitude is not null && p.Longitude is not null)
                .Select(p => new MunicipalityKern(p.PlaceName, r.Id, r.Name, new GeoPoint(p.Latitude!.Value, p.Longitude!.Value))))
            .ToList();
        var resolver = new MunicipalityKernResolver(kernList, Math.Max(1, municipality.KernMaxDistanceKm));

        var schools = await LoadSchoolsAsync(db, municipalityId, regions, nowUtc, ct);
        return await LoadCoreAsync(db, municipality, regions, resolver, schools, new HashSet<Guid> { municipality.CompanyId }, nowUtc, earliestUtc, ct);
    }

    /// <summary>
    /// Loads a province: every linked gemeente becomes one region whose kernen are all kernen of that gemeente.
    /// A point is counted once, at the nearest kern of any gemeente.
    /// </summary>
    public static async Task<MunicipalityAreaData> LoadProvinceAsync(
        JobsyDbContext db,
        Province province,
        IReadOnlyList<Municipality> municipalities,
        DateTime nowUtc,
        DateTime earliestUtc,
        CancellationToken ct)
    {
        db.DemoMunicipalityScopeId = province.Id;
        var ids = municipalities.Select(m => m.Id).ToList();
        var allRegions = await db.MunicipalityRegions.AsNoTracking()
            .Include(r => r.Places)
            .Where(r => ids.Contains(r.MunicipalityId))
            .OrderBy(r => r.SortOrder).ThenBy(r => r.Name)
            .ToListAsync(ct);

        var regions = new List<MunicipalityRegion>();
        var kernList = new List<MunicipalityKern>();
        var schools = new List<AreaSchool>();
        var order = 0;
        foreach (var m in municipalities)
        {
            var own = allRegions.Where(r => r.MunicipalityId == m.Id).ToList();
            var places = own.SelectMany(r => r.Places).ToList();
            regions.Add(new MunicipalityRegion { Id = m.Id, MunicipalityId = province.Id, Name = m.Name, SortOrder = order++, Places = places });
            kernList.AddRange(places
                .Where(p => p.Latitude is not null && p.Longitude is not null)
                .Select(p => new MunicipalityKern(p.PlaceName, m.Id, m.Name, new GeoPoint(p.Latitude!.Value, p.Longitude!.Value), Math.Max(1, m.KernMaxDistanceKm))));
            var ownSchools = await LoadSchoolsAsync(db, m.Id, own, nowUtc, ct);
            schools.AddRange(ownSchools.Select(s => s with { RegionId = m.Id, RegionName = m.Name }));
        }

        var maxKm = municipalities.Count == 0 ? 1 : municipalities.Max(m => Math.Max(1, m.KernMaxDistanceKm));
        var resolver = new MunicipalityKernResolver(kernList, maxKm);
        var opportunity = municipalities
            .SelectMany(m => MunicipalityJsonCounts.ParseKeys(m.OpportunityDreamJobKeysJson))
            .Distinct(StringComparer.Ordinal)
            .Take(10)
            .ToList();
        var synthetic = new Municipality
        {
            Id = province.Id,
            Name = province.Name,
            OpportunityDreamJobKeysJson = System.Text.Json.JsonSerializer.Serialize(opportunity),
            KernMaxDistanceKm = maxKm,
        };
        var data = await LoadCoreAsync(
            db,
            synthetic,
            regions,
            resolver,
            schools.OrderBy(s => s.Shares ? 0 : 1).ThenBy(s => s.RegionName).ThenBy(s => s.Name).ToList(),
            municipalities.Select(m => m.CompanyId).ToHashSet(),
            nowUtc,
            earliestUtc,
            ct);
        return new MunicipalityAreaData
        {
            Municipality = data.Municipality,
            IsProvince = true,
            ProvinceMunicipalities = municipalities.Select(m => new AreaMunicipality(m.Id, m.Name, m.CompanyId)).ToList(),
            MunicipalCompanyIds = data.MunicipalCompanyIds,
            Regions = data.Regions,
            Kernen = data.Kernen,
            Schools = data.Schools,
            YearAggregates = data.YearAggregates,
            JobSeekers = data.JobSeekers,
            Vacancies = data.Vacancies,
            Applications = data.Applications,
            Clicks = data.Clicks,
            NowUtc = data.NowUtc,
        };
    }

    private static async Task<MunicipalityAreaData> LoadCoreAsync(
        JobsyDbContext db,
        Municipality municipality,
        IReadOnlyList<MunicipalityRegion> regions,
        MunicipalityKernResolver resolver,
        IReadOnlyList<AreaSchool> schools,
        IReadOnlySet<Guid> municipalCompanyIds,
        DateTime nowUtc,
        DateTime earliestUtc,
        CancellationToken ct)
    {
        var sharingIds = schools.Where(s => s.Shares).Select(s => s.SchoolId).ToList();
        var aggregates = sharingIds.Count == 0
            ? []
            : await db.SchoolYearAggregates.AsNoTracking()
                .Where(a => a.SchoolId != null && sharingIds.Contains(a.SchoolId.Value))
                .ToListAsync(ct);

        var jobSeekers = await LoadJobSeekersAsync(db, resolver, nowUtc, ct);
        var vacancies = await LoadVacanciesAsync(db, resolver, ct);
        var vacancyIds = vacancies.Select(v => v.Id).ToList();
        var applications = await LoadApplicationsAsync(db, vacancyIds, ct);
        var clicks = vacancyIds.Count == 0
            ? []
            : (await db.VacancyClicks.AsNoTracking()
                .Where(c => vacancyIds.Contains(c.VacancyId) && c.CreatedAt >= earliestUtc)
                .Select(c => new { c.VacancyId, c.CreatedAt })
                .ToListAsync(ct))
                .Select(c => (c.VacancyId, c.CreatedAt))
                .ToList();

        return new MunicipalityAreaData
        {
            Municipality = municipality,
            MunicipalCompanyIds = municipalCompanyIds,
            Regions = regions,
            Kernen = resolver,
            Schools = schools,
            YearAggregates = aggregates,
            JobSeekers = jobSeekers,
            Vacancies = vacancies,
            Applications = applications,
            Clicks = clicks,
            NowUtc = nowUtc,
        };
    }

    public static async Task<IReadOnlyList<AreaSchool>> LoadSchoolsAsync(
        JobsyDbContext db,
        Guid municipalityId,
        IReadOnlyList<MunicipalityRegion> regions,
        DateTime nowUtc,
        CancellationToken ct)
    {
        var links = await db.MunicipalitySchoolLinks.AsNoTracking()
            .Where(l => l.MunicipalityId == municipalityId)
            .ToListAsync(ct);
        var schoolIds = links.Select(l => l.SchoolId).ToList();
        var schools = await db.Schools.AsNoTracking()
            .Where(s => schoolIds.Contains(s.Id))
            .Select(s => new { s.Id, s.Name, s.BrinCode })
            .ToDictionaryAsync(s => s.Id, ct);
        var openInvites = await db.SchoolStaffInvites.AsNoTracking()
            .Where(i => schoolIds.Contains(i.SchoolId)
                        && i.AcceptedAtUtc == null
                        && i.RevokedAtUtc == null
                        && i.ExpiresAtUtc > nowUtc)
            .Select(i => i.SchoolId)
            .Distinct()
            .ToListAsync(ct);
        var adminSchools = await db.Users.AsNoTracking()
            .Where(u => u.Role == UserRole.SchoolAdmin && u.SchoolId != null && schoolIds.Contains(u.SchoolId.Value))
            .Select(u => u.SchoolId!.Value)
            .Distinct()
            .ToListAsync(ct);
        var regionNames = regions.ToDictionary(r => r.Id, r => r.Name);

        return links
            .Where(l => schools.ContainsKey(l.SchoolId))
            .Select(l =>
            {
                var s = schools[l.SchoolId];
                var region = l.RegionId is { } rid && regionNames.TryGetValue(rid, out var rn) ? rn : null;
                return new AreaSchool(
                    l.SchoolId,
                    s.Name,
                    s.BrinCode,
                    region is null ? null : l.RegionId,
                    region,
                    l.PlaceName,
                    l.ConsentStatus,
                    openInvites.Contains(l.SchoolId) && !adminSchools.Contains(l.SchoolId));
            })
            .OrderBy(s => s.Shares ? 0 : 1)
            .ThenBy(s => s.RegionName)
            .ThenBy(s => s.Name)
            .ToList();
    }

    private static async Task<List<AreaJobSeeker>> LoadJobSeekersAsync(
        JobsyDbContext db,
        MunicipalityKernResolver resolver,
        DateTime nowUtc,
        CancellationToken ct)
    {
        if (resolver.Kernen.Count == 0)
        {
            return [];
        }

        var ids = await CandidateIdsNearKernenAsync(db, resolver, ct);
        var scope = db.DemoMunicipalityScopeId;
        var otherDemo = await db.Users.AsNoTracking()
            .Where(u => ids.Contains(u.Id) && u.DemoMunicipalityId != null && u.DemoMunicipalityId != scope)
            .Select(u => u.Id)
            .ToListAsync(ct);
        ids.ExceptWith(otherDemo);
        if (ids.Count == 0)
        {
            return [];
        }

        var users = await db.Users.AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .Select(u => new { u.Id, u.DateOfBirth, u.HomeLocation, u.PreferencesJson })
            .ToListAsync(ct);
        var onboardings = await db.CandidateOnboardings.AsNoTracking()
            .Where(o => ids.Contains(o.UserId))
            .Select(o => new { o.UserId, o.StartedAtUtc, o.CompletedAtUtc, o.StepsJson })
            .ToListAsync(ct);
        var onboardingByUser = onboardings.GroupBy(o => o.UserId).ToDictionary(g => g.Key, g => g.OrderByDescending(o => o.CompletedAtUtc).First());
        var competencies = await db.CandidateCompetencies.AsNoTracking()
            .Where(c => ids.Contains(c.UserId) && c.CompletedAtUtc != null)
            .Select(c => new
            {
                c.UserId,
                c.CompletedAtUtc,
                c.SamenwerkenPercent,
                c.ResultaatgerichtheidPercent,
                c.StressbestendigheidPercent,
                c.InnovatiePercent,
            })
            .ToListAsync(ct);
        var competencyByUser = competencies.GroupBy(c => c.UserId).ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.CompletedAtUtc).First());
        var interests = await db.CandidateCareerInterests.AsNoTracking()
            .Where(c => ids.Contains(c.UserId) && c.CompletedAtUtc != null)
            .Select(c => new { c.UserId, c.CompletedAtUtc, c.HollandCode })
            .ToListAsync(ct);
        var interestByUser = interests.GroupBy(c => c.UserId).ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.CompletedAtUtc).First());
        var since = nowUtc.AddDays(-MunicipalityCatalog.MatchWindowDays);
        var snapshots = await db.CandidateMatchSnapshots.AsNoTracking()
            .Where(s => ids.Contains(s.UserId) && s.ComputedAtUtc >= since)
            .Select(s => new { s.UserId, s.MatchesJson, s.ComputedAtUtc })
            .ToListAsync(ct);
        var snapshotByUser = snapshots.GroupBy(s => s.UserId).ToDictionary(g => g.Key, g => g.OrderByDescending(s => s.ComputedAtUtc).First());
        var apps = await db.Applications.AsNoTracking()
            .Where(a => a.CandidateUserId != null && ids.Contains(a.CandidateUserId.Value))
            .Select(a => new { a.Id, UserId = a.CandidateUserId!.Value, a.CreatedAt, a.Status, a.RespondedAt })
            .ToListAsync(ct);
        var appIds = apps.Select(a => a.Id).ToList();
        var history = await StatusMomentsAsync(db, appIds, ct);

        var today = DateOnly.FromDateTime(nowUtc);
        var result = new List<AreaJobSeeker>();
        foreach (var u in users)
        {
            var kern = resolver.Resolve(u.HomeLocation);
            if (kern is null)
            {
                continue;
            }

            int? age = u.DateOfBirth is { } dob ? AgeOn(dob, today) : null;
            if (age is < MunicipalityCatalog.AdultAge)
            {
                continue;
            }

            var prefs = TryPrefs(u.PreferencesJson);
            onboardingByUser.TryGetValue(u.Id, out var ob);
            competencyByUser.TryGetValue(u.Id, out var comp);
            interestByUser.TryGetValue(u.Id, out var interest);
            snapshotByUser.TryGetValue(u.Id, out var snap);
            var userApps = apps.Where(a => a.UserId == u.Id).ToList();
            DateTime? invited = null;
            DateTime? hired = null;
            foreach (var a in userApps)
            {
                var moments = history.GetValueOrDefault(a.Id);
                var inv = moments.Invited ?? (a.Status is ApplicationStatus.EmployerContacting or ApplicationStatus.Hired ? a.RespondedAt ?? a.CreatedAt : null);
                var hir = moments.Hired ?? (a.Status == ApplicationStatus.Hired ? a.RespondedAt ?? a.CreatedAt : null);
                if (hir is not null && inv is null)
                {
                    inv = hir;
                }

                invited = Min(invited, inv);
                hired = Min(hired, hir);
            }

            DateTime? testDone = Min(comp?.CompletedAtUtc, interest?.CompletedAtUtc);
            var competencyScores = comp is null
                ? new Dictionary<string, int?>()
                : new Dictionary<string, int?>
                {
                    ["Samenwerken"] = comp.SamenwerkenPercent,
                    ["Resultaatgerichtheid"] = comp.ResultaatgerichtheidPercent,
                    ["Stressbestendigheid"] = comp.StressbestendigheidPercent,
                    ["Innovatie"] = comp.InnovatiePercent,
                };

            result.Add(new AreaJobSeeker(
                u.Id,
                kern,
                age,
                prefs,
                HasCar(prefs),
                ob?.StartedAtUtc,
                ob is null ? null : ProfileStepDoneAt(ob.StepsJson) ?? ob.CompletedAtUtc,
                ob?.CompletedAtUtc,
                testDone,
                competencyScores,
                MunicipalityCatalog.InterestLetters(interest?.HollandCode),
                snap is null ? [] : CandidateMatchSnapshotJson.Deserialize(snap.MatchesJson),
                userApps.Count == 0 ? null : userApps.Min(a => a.CreatedAt),
                invited,
                hired));
        }

        return result;
    }

    private static async Task<List<AreaVacancy>> LoadVacanciesAsync(
        JobsyDbContext db,
        MunicipalityKernResolver resolver,
        CancellationToken ct)
    {
        if (resolver.Kernen.Count == 0)
        {
            return [];
        }

        var ids = await VacancyIdsNearKernenAsync(db, resolver, ct);
        if (ids.Count == 0)
        {
            return [];
        }

        var rows = await db.Vacancies.AsNoTracking()
            .Where(v => ids.Contains(v.Id))
            .Select(v => new
            {
                v.Id,
                v.CompanyId,
                v.Location,
                v.Kind,
                CategorySlug = v.Category != null ? v.Category.Slug : null,
                v.SuitableFor65Plus,
                v.WorkTypeLabels,
                v.WorkTypes,
                v.Status,
                v.CreatedAtUtc,
                v.PublishedAtUtc,
                v.ClosedAtUtc,
                v.RequiredTransport,
                v.RequiredDrivingLicense,
                v.MinHoursPerWeek,
                v.MaxHoursPerWeek,
                v.ScheduleJson,
                v.FlexibleTimes,
                v.CategoryFieldsJson,
            })
            .ToListAsync(ct);

        var result = new List<AreaVacancy>();
        foreach (var v in rows)
        {
            var kern = resolver.Resolve(v.Location);
            if (kern is null)
            {
                continue;
            }

            var contract = MunicipalityCatalog.CategoryField(v.CategoryFieldsJson, VacancyCategoryExtraFields.ContractType);
            var (dayOnly, eveningEtc) = ClassifySchedule(v.ScheduleJson, v.FlexibleTimes);
            if (string.Equals(contract, "Oproep", StringComparison.OrdinalIgnoreCase))
            {
                eveningEtc = true;
                dayOnly = false;
            }

            result.Add(new AreaVacancy(
                v.Id,
                v.CompanyId,
                kern,
                v.Location,
                MunicipalityCatalog.KindsOf(v.CategorySlug, v.Kind, v.SuitableFor65Plus),
                MunicipalityCatalog.SectorsOf(v.WorkTypeLabels, v.WorkTypes),
                v.Status,
                v.CreatedAtUtc,
                v.PublishedAtUtc,
                v.ClosedAtUtc,
                v.RequiredTransport.HasFlag(TransportMode.Car) || !string.IsNullOrWhiteSpace(v.RequiredDrivingLicense),
                v.MinHoursPerWeek,
                v.MaxHoursPerWeek,
                dayOnly,
                eveningEtc,
                contract,
                MunicipalityCatalog.CategoryField(v.CategoryFieldsJson, VacancyCategoryExtraFields.EducationLevel),
                MunicipalityCatalog.CategoryField(v.CategoryFieldsJson, VacancyCategoryExtraFields.PhysicalLoad)));
        }

        return result;
    }

    private static async Task<List<AreaApplication>> LoadApplicationsAsync(JobsyDbContext db, IReadOnlyList<Guid> vacancyIds, CancellationToken ct)
    {
        if (vacancyIds.Count == 0)
        {
            return [];
        }

        var apps = await db.Applications.AsNoTracking()
            .Where(a => vacancyIds.Contains(a.VacancyId))
            .Select(a => new { a.Id, a.VacancyId, a.CandidateUserId, a.CreatedAt, a.Status, a.RespondedAt })
            .ToListAsync(ct);
        var appIds = apps.Select(a => a.Id).ToList();
        var history = await StatusMomentsAsync(db, appIds, ct);
        var reactions = await FirstEmployerReactionsAsync(db, appIds, ct);
        return apps.Select(a =>
        {
            var moments = history.GetValueOrDefault(a.Id);
            var hired = moments.Hired ?? (a.Status == ApplicationStatus.Hired ? a.RespondedAt ?? a.CreatedAt : null);
            var invited = moments.Invited ?? (a.Status is ApplicationStatus.EmployerContacting or ApplicationStatus.Hired ? a.RespondedAt ?? a.CreatedAt : null);
            var reaction = Min(reactions.TryGetValue(a.Id, out var r) ? r : null, a.RespondedAt);
            return new AreaApplication(a.VacancyId, a.CandidateUserId, a.CreatedAt, invited ?? hired, hired, reaction);
        }).ToList();
    }

    private static async Task<Dictionary<Guid, DateTime?>> FirstEmployerReactionsAsync(JobsyDbContext db, IReadOnlyList<Guid> applicationIds, CancellationToken ct)
    {
        if (applicationIds.Count == 0)
        {
            return [];
        }

        var rows = await db.ApplicationStatusHistories.AsNoTracking()
            .Where(h => applicationIds.Contains(h.ApplicationId) && h.ActorKind == ApplicationStatusActorKind.Employer)
            .Select(h => new { h.ApplicationId, h.OccurredAtUtc })
            .ToListAsync(ct);
        return rows.GroupBy(r => r.ApplicationId).ToDictionary(g => g.Key, g => (DateTime?)g.Min(r => r.OccurredAtUtc));
    }

    private static async Task<Dictionary<Guid, (DateTime? Invited, DateTime? Hired)>> StatusMomentsAsync(
        JobsyDbContext db,
        IReadOnlyList<Guid> applicationIds,
        CancellationToken ct)
    {
        if (applicationIds.Count == 0)
        {
            return [];
        }

        var rows = await db.ApplicationStatusHistories.AsNoTracking()
            .Where(h => applicationIds.Contains(h.ApplicationId)
                        && (h.ToStatus == ApplicationStatus.EmployerContacting || h.ToStatus == ApplicationStatus.Hired))
            .Select(h => new { h.ApplicationId, h.ToStatus, h.OccurredAtUtc })
            .ToListAsync(ct);
        return rows.GroupBy(r => r.ApplicationId).ToDictionary(
            g => g.Key,
            g => (
                (DateTime?)g.Where(r => r.ToStatus == ApplicationStatus.EmployerContacting).Select(r => (DateTime?)r.OccurredAtUtc).Min(),
                (DateTime?)g.Where(r => r.ToStatus == ApplicationStatus.Hired).Select(r => (DateTime?)r.OccurredAtUtc).Min()));
    }

    private static async Task<HashSet<Guid>> CandidateIdsNearKernenAsync(JobsyDbContext db, MunicipalityKernResolver resolver, CancellationToken ct)
    {
        if (db.Database.IsNpgsql())
        {
            var ids = new HashSet<Guid>();
            var role = (int)UserRole.Candidate;
            var degrees = resolver.MaxDistanceKm / 111.32 * 1.7;
            foreach (var kern in resolver.Kernen)
            {
                var found = await db.Database.SqlQueryRaw<Guid>(
                        """
                        SELECT u."Id" AS "Value"
                        FROM "Users" u
                        WHERE u."IsActive" = TRUE
                          AND u."Role" = {0}
                          AND u."HomeLocation" IS NOT NULL
                          AND ST_DWithin(u."HomeLocation", ST_SetSRID(ST_MakePoint({1}, {2}), 4326), {3})
                        """,
                        role,
                        kern.Centre.Longitude,
                        kern.Centre.Latitude,
                        degrees)
                    .ToListAsync(ct);
                ids.UnionWith(found);
            }

            return ids;
        }

        var all = await db.Users.AsNoTracking()
            .Where(u => u.IsActive && u.Role == UserRole.Candidate && u.HomeLocation != null)
            .Select(u => new { u.Id, u.HomeLocation })
            .ToListAsync(ct);
        return all.Where(u => resolver.Resolve(u.HomeLocation) is not null).Select(u => u.Id).ToHashSet();
    }

    private static async Task<HashSet<Guid>> VacancyIdsNearKernenAsync(JobsyDbContext db, MunicipalityKernResolver resolver, CancellationToken ct)
    {
        if (db.Database.IsNpgsql())
        {
            var ids = new HashSet<Guid>();
            var degrees = resolver.MaxDistanceKm / 111.32 * 1.7;
            foreach (var kern in resolver.Kernen)
            {
                var found = await db.Database.SqlQueryRaw<Guid>(
                        """
                        SELECT v."Id" AS "Value"
                        FROM "Vacancies" v
                        WHERE ST_DWithin(v."Location", ST_SetSRID(ST_MakePoint({0}, {1}), 4326), {2})
                        """,
                        kern.Centre.Longitude,
                        kern.Centre.Latitude,
                        degrees)
                    .ToListAsync(ct);
                ids.UnionWith(found);
            }

            return ids;
        }

        var all = await db.Vacancies.AsNoTracking().Select(v => new { v.Id, v.Location }).ToListAsync(ct);
        return all.Where(v => resolver.Resolve(v.Location) is not null).Select(v => v.Id).ToHashSet();
    }

    public static CandidatePreferencesDto? TryPrefs(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<CandidatePreferencesDto>(json, PrefsJson);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static bool HasCar(CandidatePreferencesDto? prefs)
    {
        if (prefs is null)
        {
            return false;
        }

        if (prefs.HasOwnCar is { } own)
        {
            return own;
        }

        var transport = prefs.PreferredTransport ?? string.Empty;
        return transport.Contains("car", StringComparison.OrdinalIgnoreCase)
               || transport.Contains("auto", StringComparison.OrdinalIgnoreCase);
    }

    public static (bool DaytimeWeekdaysOnly, bool EveningWeekendOrOnCall) ClassifySchedule(string? scheduleJson, bool flexible)
    {
        if (flexible)
        {
            return (false, true);
        }

        if (string.IsNullOrWhiteSpace(scheduleJson))
        {
            return (false, false);
        }

        try
        {
            var payload = JsonSerializer.Deserialize<SchedulePayload>(scheduleJson, PrefsJson);
            if (payload is null)
            {
                return (false, false);
            }

            if (payload.FlexibleTimes)
            {
                return (false, true);
            }

            return ClassifySlots(payload.Slots.ToDictionary(kv => kv.Key, kv => (IReadOnlyCollection<string>)kv.Value));
        }
        catch (JsonException)
        {
            return (false, false);
        }
    }

    public static (bool DaytimeWeekdaysOnly, bool EveningWeekendOrOnCall) ClassifySlots(IReadOnlyDictionary<string, IReadOnlyCollection<string>>? slots)
    {
        if (slots is null || slots.Count == 0)
        {
            return (false, false);
        }

        var weekdayDay = false;
        var other = false;
        foreach (var (day, parts) in slots)
        {
            if (parts is null || parts.Count == 0)
            {
                continue;
            }

            var weekend = day.Equals("Za", StringComparison.OrdinalIgnoreCase) || day.Equals("Zo", StringComparison.OrdinalIgnoreCase);
            foreach (var part in parts)
            {
                var isDay = part.Equals("Ochtend", StringComparison.OrdinalIgnoreCase) || part.Equals("Middag", StringComparison.OrdinalIgnoreCase);
                if (!weekend && isDay)
                {
                    weekdayDay = true;
                }
                else
                {
                    other = true;
                }
            }
        }

        return (weekdayDay && !other, other);
    }

    private static DateTime? ProfileStepDoneAt(string? stepsJson)
    {
        if (string.IsNullOrWhiteSpace(stepsJson))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(stepsJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            foreach (var el in doc.RootElement.EnumerateArray())
            {
                if (el.TryGetProperty("step", out var step) && step.TryGetInt32(out var n) && n == 1
                    && el.TryGetProperty("completedAtUtc", out var done) && done.ValueKind == JsonValueKind.String
                    && done.TryGetDateTime(out var at))
                {
                    return DateTime.SpecifyKind(at, DateTimeKind.Utc);
                }
            }
        }
        catch (JsonException)
        {
        }

        return null;
    }

    private static int AgeOn(DateOnly dob, DateOnly today)
    {
        var age = today.Year - dob.Year;
        if (dob > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    private static DateTime? Min(DateTime? a, DateTime? b)
        => a is null ? b : b is null ? a : (a < b ? a : b);
}
