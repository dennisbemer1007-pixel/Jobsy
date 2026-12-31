using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jobsy.Core.Authorization;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Privacy;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Ops;

/// <summary>
/// Acceptatie only: demo gemeente "Regio Zeeland" with its own login, regions and kernen,
/// nine schools (six sharing), job seekers, vacancies and school totals so every dashboard tab has figures.
/// Idempotent: fixed ids, rows are updated in place on every start. All data is fictional.
/// </summary>
public static class AcceptatieGemeenteZeelandDemoEnsurer
{
    public const string LoginEmail = "gemeente.zeeland@jobsy.local";
    public const string HrEmail = "hr.zeeland@jobsy.local";
    public const string LegacyGemeenteEmail = "gemeente@jobsy.local";
    public const string MunicipalityName = "Regio Zeeland";
    public const string ConsentTextVersion = "v1.0";

    public static readonly Guid MunicipalityId = Id("municipality");
    public static readonly Guid HrCompanyId = Id("company:hr");
    public static readonly Guid LoginUserId = Id("user:gemeente");
    public static readonly Guid HrUserId = Id("user:hr");

    private static readonly JsonSerializerOptions CamelJson = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    internal sealed record Kern(string Region, string Name, double Lat, double Lon, int Seekers, int Vacancies);

    internal static readonly IReadOnlyList<Kern> Kernen =
    [
        new("Walcheren", "Middelburg", 51.4988, 3.6109, 26, 20),
        new("Walcheren", "Vlissingen", 51.4426, 3.5736, 31, 17),
        new("Walcheren", "Veere", 51.5490, 3.6670, 8, 7),
        new("De Bevelanden", "Goes", 51.5040, 3.8880, 27, 23),
        new("De Bevelanden", "Kapelle", 51.4870, 3.9580, 11, 9),
        new("Zeeuws-Vlaanderen", "Terneuzen", 51.3358, 3.8278, 23, 18),
        new("Zeeuws-Vlaanderen", "Hulst", 51.2800, 4.0530, 14, 10),
    ];

    private static readonly string[] RegionOrder = ["Walcheren", "De Bevelanden", "Zeeuws-Vlaanderen"];

    internal sealed record DemoSchool(string Key, string Name, string Brin, string Place, MunicipalityConsentStatus Consent, bool OpenInvite, int Size, int ConsentMonthsAgo);

    internal static readonly IReadOnlyList<DemoSchool> Schools =
    [
        new("scheldewind", "Obs De Scheldewind", "97ZA", "Middelburg", MunicipalityConsentStatus.Granted, false, 64, 5),
        new("kompas", "Cbs Het Kompas", "97ZB", "Vlissingen", MunicipalityConsentStatus.Granted, false, 41, 5),
        new("dijkwacht", "Obs De Dijkwacht", "97ZC", "Goes", MunicipalityConsentStatus.Granted, false, 72, 4),
        new("zout", "Basisschool Het Zout", "97ZD", "Kapelle", MunicipalityConsentStatus.Granted, false, 27, 2),
        new("zeester", "Obs De Zeester", "97ZE", "Terneuzen", MunicipalityConsentStatus.Granted, false, 53, 3),
        new("polder", "Basisschool De Polder", "97ZF", "Hulst", MunicipalityConsentStatus.Granted, false, 34, 1),
        new("vuurtoren", "Obs De Vuurtoren", "97ZG", "Veere", MunicipalityConsentStatus.Pending, false, 29, 0),
        new("vloedlijn", "Cbs De Vloedlijn", "97ZH", "Vlissingen", MunicipalityConsentStatus.Declined, false, 44, 3),
        new("kreek", "Basisschool De Kreek", "97ZJ", "Terneuzen", MunicipalityConsentStatus.Pending, true, 30, 0),
    ];

    private static readonly string[] OpportunityKeys =
    [
        "verpleegkundige", "verzorgende-ig", "installateur", "elektricien", "logistiek-medewerker",
        "horecamedewerker", "leraar", "pedagogisch-medewerker",
    ];

    private static readonly string[] DreamJobs =
    [
        "dierenarts", "politie", "kapper", "profsporter", "verpleegkundige", "leraar", "kok", "automonteur",
        "programmeur", "game-developer", "elektricien", "verzorgende-ig", "installateur", "contentmaker", "bakker",
    ];

    private static readonly string[] Sectors =
    [
        WorkTypeLabels.Zorg, WorkTypeLabels.Horeca, WorkTypeLabels.Logistiek, WorkTypeLabels.Tuinbouw,
        WorkTypeLabels.Winkel, WorkTypeLabels.Bouw, WorkTypeLabels.Productie, WorkTypeLabels.Kantoor, WorkTypeLabels.Schoonmaak,
    ];

    private static readonly int[] SeekerSectorWeights = [30, 22, 16, 9, 19, 8, 12, 14, 5];
    private static readonly int[] VacancySectorWeights = [24, 15, 17, 10, 11, 7, 13, 5, 4];

    private static readonly string[] Riasec = ["R", "I", "A", "S", "E", "C"];

    internal sealed record Employer(string Key, string Name, string Place, string Sector);

    private static readonly IReadOnlyList<Employer> Employers =
    [
        new("zorg", "Zorggroep Walcheren (demo)", "Middelburg", WorkTypeLabels.Zorg),
        new("branding", "Strandpaviljoen De Branding (demo)", "Vlissingen", WorkTypeLabels.Horeca),
        new("sloehaven", "Logistiek Sloehaven (demo)", "Goes", WorkTypeLabels.Logistiek),
        new("kassen", "Tuinderij De Bevelanden (demo)", "Kapelle", WorkTypeLabels.Tuinbouw),
        new("kanaal", "Kanaalzone Techniek (demo)", "Terneuzen", WorkTypeLabels.Productie),
    ];

    public static async Task<bool> TryEnsureAsync(
        JobsyDbContext db,
        IConfiguration configuration,
        ILogger logger,
        DateTime? nowUtc = null,
        CancellationToken cancellationToken = default)
    {
        if (!AcceptatieConfigurationExtensions.IsAcceptatieDeployment(configuration))
        {
            return false;
        }

        var now = nowUtc ?? DateTime.UtcNow;
        db.DemoMunicipalityScopeId = MunicipalityId;
        await ClearLegacyGemeenteScopeAsync(db, cancellationToken);
        await EnsureAccountsAsync(db, now, cancellationToken);
        var regions = await EnsureMunicipalityAsync(db, now, cancellationToken);
        await EnsureSchoolsAsync(db, regions, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        var vacancies = await EnsureVacanciesAsync(db, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await EnsureJobSeekersAsync(db, vacancies, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Acceptatie gemeente demo: {Name} ensured ({Schools} schools, {Vacancies} vacancies, {Seekers} job seekers).",
            MunicipalityName,
            Schools.Count,
            vacancies.Count,
            Kernen.Sum(k => k.Seekers));
        return true;
    }

    internal static Guid Id(string key)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes("lobsy-zeeland-demo:" + key));
        return new Guid(hash.AsSpan(0, 16));
    }

    private static int Spread(int i, int salt, int mod)
    {
        var h = ((uint)(i + 1) * 2654435761u) ^ ((uint)salt * 40503u);
        h ^= h >> 15;
        h *= 2246822519u;
        h ^= h >> 13;
        return (int)(h % (uint)mod);
    }

    private static string Weighted(string[] items, int[] weights, int i, int salt)
    {
        var roll = Spread(i, salt, weights.Sum());
        for (var k = 0; k < items.Length; k++)
        {
            roll -= weights[k];
            if (roll < 0)
            {
                return items[k];
            }
        }

        return items[^1];
    }

    internal static string DirectorEmail(DemoSchool school) => $"directie.{school.Key}.zeeland@jobsy.local";

    private static Kern KernOf(string place) => Kernen.First(k => k.Name == place);

    private static GeoPoint Near(Kern kern, int i, double step = 0.0011)
        => new(kern.Lat + ((Spread(i, 11, 9) - 4) * step), kern.Lon + ((Spread(i, 17, 9) - 4) * step));

    private static async Task ClearLegacyGemeenteScopeAsync(JobsyDbContext db, CancellationToken ct)
    {
        var legacy = await db.Users.FirstOrDefaultAsync(u => u.Email == LegacyGemeenteEmail, ct);
        if (legacy is not null && legacy.Role != UserRole.Municipality && legacy.MunicipalityId is not null)
        {
            legacy.MunicipalityId = null;
        }
    }

    private static async Task EnsureAccountsAsync(JobsyDbContext db, DateTime now, CancellationToken ct)
    {
        var middelburg = KernOf("Middelburg");
        var hrCompany = await db.Companies.FirstOrDefaultAsync(c => c.Id == HrCompanyId, ct);
        if (hrCompany is null)
        {
            db.Companies.Add(new Company
            {
                Id = HrCompanyId,
                Name = "Gemeente Regio Zeeland (demo)",
                KvkNumber = "99770001",
                KvkEstablishmentId = "99770001_zeeland_demo",
                Address = "Stadhuis, Middelburg",
                Type = CompanyType.Employer,
                Location = new GeoPoint(middelburg.Lat, middelburg.Lon),
                VerificationStatus = CompanyVerificationStatus.Verified,
                VerificationMethod = CompanyVerificationMethod.Manual,
                VerifiedAtUtc = now,
                VerificationUpdatedAtUtc = now,
            });
        }

        foreach (var e in Employers)
        {
            var id = Id("company:" + e.Key);
            if (!await db.Companies.AnyAsync(c => c.Id == id, ct))
            {
                var kern = KernOf(e.Place);
                db.Companies.Add(new Company
                {
                    Id = id,
                    Name = e.Name,
                    KvkNumber = "9977" + (Employers.ToList().IndexOf(e) + 10).ToString("0000", CultureInfo.InvariantCulture),
                    KvkEstablishmentId = "zeeland_demo_" + e.Key,
                    Address = e.Place,
                    Type = CompanyType.Employer,
                    Location = new GeoPoint(kern.Lat, kern.Lon),
                    VerificationStatus = CompanyVerificationStatus.Verified,
                    VerificationMethod = CompanyVerificationMethod.Manual,
                    VerifiedAtUtc = now,
                    VerificationUpdatedAtUtc = now,
                });
            }
        }

        await db.SaveChangesAsync(ct);

        await DemoUsersSeeder.EnsureDemoLoginAsync(db, new User
        {
            Id = HrUserId,
            Email = HrEmail,
            FullName = "HR Regio Zeeland (demo)",
            Role = UserRole.BranchManager,
            CompanyId = HrCompanyId,
            IsActive = true,
        });
        await DemoUsersSeeder.EnsureDemoLoginAsync(db, new User
        {
            Id = LoginUserId,
            Email = LoginEmail,
            FullName = "Demo Gemeente Zeeland",
            Role = UserRole.Municipality,
            IsActive = true,
        });
        await db.SaveChangesAsync(ct);
        await DemoUsersSeeder.EnsureDemoMembershipAsync(db, HrUserId, HrCompanyId);
    }

    private static async Task<Dictionary<string, MunicipalityRegion>> EnsureMunicipalityAsync(JobsyDbContext db, DateTime now, CancellationToken ct)
    {
        var municipality = await db.Municipalities.FirstOrDefaultAsync(m => m.Id == MunicipalityId, ct);
        if (municipality is null)
        {
            municipality = new Municipality { Id = MunicipalityId, CreatedAtUtc = now };
            db.Municipalities.Add(municipality);
        }

        municipality.Name = MunicipalityName;
        municipality.CompanyId = HrCompanyId;
        municipality.HrContactEmail = HrEmail;
        municipality.CenterLocation = new GeoPoint(51.45, 3.85);
        municipality.KernMaxDistanceKm = 8;
        municipality.IsActive = true;
        municipality.OpportunityDreamJobKeysJson = JsonSerializer.Serialize(OpportunityKeys);

        var user = await db.Users.FirstAsync(u => u.Email == LoginEmail, ct);
        user.MunicipalityId = MunicipalityId;
        user.CompanyId = null;

        var regions = new Dictionary<string, MunicipalityRegion>(StringComparer.Ordinal);
        for (var r = 0; r < RegionOrder.Length; r++)
        {
            var name = RegionOrder[r];
            var id = Id("region:" + name);
            var region = await db.MunicipalityRegions.Include(x => x.Places).FirstOrDefaultAsync(x => x.Id == id, ct);
            if (region is null)
            {
                region = new MunicipalityRegion { Id = id, MunicipalityId = MunicipalityId };
                db.MunicipalityRegions.Add(region);
            }

            region.Name = name;
            region.SortOrder = r;
            foreach (var kern in Kernen.Where(k => k.Region == name))
            {
                var place = region.Places.FirstOrDefault(p => p.PlaceName == kern.Name);
                if (place is null)
                {
                    place = new MunicipalityRegionPlace { RegionId = id, PlaceName = kern.Name };
                    region.Places.Add(place);
                }

                place.Latitude = kern.Lat;
                place.Longitude = kern.Lon;
            }

            regions[name] = region;
        }

        return regions;
    }

    private static async Task EnsureSchoolsAsync(JobsyDbContext db, Dictionary<string, MunicipalityRegion> regions, DateTime now, CancellationToken ct)
    {
        var currentYear = SchoolYear.Current(DateOnly.FromDateTime(now));
        for (var i = 0; i < Schools.Count; i++)
        {
            var s = Schools[i];
            var kern = KernOf(s.Place);
            var schoolId = Id("school:" + s.Key);
            var school = await db.Schools.FirstOrDefaultAsync(x => x.Id == schoolId, ct);
            if (school is null)
            {
                school = new School { Id = schoolId, CreatedAtUtc = now, CreatedByUserId = LoginUserId };
                db.Schools.Add(school);
            }

            school.Name = s.Name;
            school.City = s.Place;
            school.BrinCode = s.Brin;
            school.IsActive = true;
            school.IsTestData = true;
            school.AllowedEmailDomains = """["jobsy.local"]""";
            school.ProcessorAgreementSignedOn ??= DateOnly.FromDateTime(now);
            school.ProcessorAgreementVersion ??= "demo-local";

            var directorId = Id("director:" + s.Key);
            if (!s.OpenInvite)
            {
                await db.SaveChangesAsync(ct);
                await DemoUsersSeeder.EnsureDemoLoginAsync(db, new User
                {
                    Id = directorId,
                    Email = DirectorEmail(s),
                    FullName = "Directie " + s.Name,
                    Role = UserRole.SchoolAdmin,
                    SchoolId = schoolId,
                    IsActive = true,
                });
            }

            if (s.OpenInvite)
            {
                var inviteId = Id("invite:" + s.Key);
                var invite = await db.SchoolStaffInvites.FirstOrDefaultAsync(x => x.Id == inviteId, ct);
                if (invite is null)
                {
                    invite = new SchoolStaffInvite
                    {
                        Id = inviteId,
                        SchoolId = schoolId,
                        Email = DirectorEmail(s),
                        FullName = "Directie " + s.Name,
                        Role = JobsyRoles.SchoolAdmin,
                        TokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("zeeland-demo-invite:" + s.Key))),
                        CreatedByUserId = LoginUserId,
                    };
                    db.SchoolStaffInvites.Add(invite);
                }

                invite.CreatedAtUtc = now.AddDays(-3);
                invite.ExpiresAtUtc = now.AddDays(11);
                invite.AcceptedAtUtc = null;
                invite.RevokedAtUtc = null;
            }

            var link = await db.MunicipalitySchoolLinks.FirstOrDefaultAsync(l => l.MunicipalityId == MunicipalityId && l.SchoolId == schoolId, ct);
            if (link is null)
            {
                link = new MunicipalitySchoolLink
                {
                    MunicipalityId = MunicipalityId,
                    SchoolId = schoolId,
                    LinkedAtUtc = now.AddMonths(-5),
                    InvitedAtUtc = now.AddMonths(-5),
                };
                db.MunicipalitySchoolLinks.Add(link);
            }

            link.RegionId = regions[kern.Region].Id;
            link.PlaceName = kern.Name;
            link.SchoolKindLabel = "Basisschool";
            link.DirectorName = "Directie " + s.Name;
            link.DirectorEmail = DirectorEmail(s);
            link.CreatedByMunicipality = s.OpenInvite;
            link.ConsentStatus = s.Consent;
            link.ShareStatisticsWithMunicipality = s.Consent == MunicipalityConsentStatus.Granted;
            if (s.Consent == MunicipalityConsentStatus.Pending)
            {
                link.ConsentDecidedAtUtc = null;
                link.ConsentDecidedByUserId = null;
                link.ConsentTextVersion = null;
            }
            else
            {
                var decidedAt = now.Date.AddMonths(-s.ConsentMonthsAgo).AddDays(-(3 + i));
                link.ConsentDecidedAtUtc = decidedAt;
                link.ConsentDecidedByUserId = directorId;
                link.ConsentTextVersion = ConsentTextVersion;
                var eventId = Id("consent:" + s.Key);
                var consentEvent = await db.MunicipalitySchoolConsentEvents.FirstOrDefaultAsync(e => e.Id == eventId, ct);
                if (consentEvent is null)
                {
                    consentEvent = new MunicipalitySchoolConsentEvent
                    {
                        Id = eventId,
                        MunicipalityId = MunicipalityId,
                        SchoolId = schoolId,
                        DecidedByUserId = directorId,
                        TextVersion = ConsentTextVersion,
                    };
                    db.MunicipalitySchoolConsentEvents.Add(consentEvent);
                }

                consentEvent.Decision = s.Consent;
                consentEvent.AtUtc = decidedAt;
            }

            await EnsureAggregateAsync(db, s, i, schoolId, currentYear, now, ct);
            await EnsureAggregateAsync(db, s, i, schoolId, currentYear - 1, now, ct);
        }
    }

    private static async Task EnsureAggregateAsync(JobsyDbContext db, DemoSchool s, int index, Guid schoolId, int year, DateTime now, CancellationToken ct)
    {
        var id = Id($"aggregate:{s.Key}:{year}");
        var aggregate = await db.SchoolYearAggregates.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (aggregate is null)
        {
            aggregate = new SchoolYearAggregate { Id = id };
            db.SchoolYearAggregates.Add(aggregate);
        }

        var start = new DateTime(year, 9, 1, 0, 0, 0, DateTimeKind.Utc);
        var months = new Dictionary<string, int>(StringComparer.Ordinal);
        var completed = 0;
        var firstMonth = Spread(index, year + 1, 3);
        var testWeek = firstMonth + 1 + Spread(index, year + 2, 3);
        var budget = s.Size * (year == SchoolYear.Current(DateOnly.FromDateTime(now)) ? 85 : 70) / 100;
        for (var m = firstMonth; m < 10 && completed < budget; m++)
        {
            var month = start.AddMonths(m);
            if (month >= now)
            {
                break;
            }

            var n = m == testWeek
                ? s.Size * (30 + Spread(index * 10 + m, year, 20)) / 100
                : 1 + Spread(index * 10 + m, year, 4);
            n = Math.Min(n, budget - completed);
            months[month.ToString("yyyy-MM", CultureInfo.InvariantCulture)] = n;
            completed += n;
        }

        var dreams = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var d = 0; d < DreamJobs.Length; d++)
        {
            var n = Spread(index * 31 + d, year + 7, 7) - 1;
            if (n >= 2)
            {
                dreams[DreamJobs[d]] = n;
            }
        }

        dreams[ClassResultsAggregator.UndecidedDreamJobKey] = 3 + Spread(index, year, 4);
        var riasec = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var letter in Riasec)
        {
            riasec[letter] = (completed / 3) + Spread(index * 7 + letter[0], year, Math.Max(2, completed / 3));
        }

        var strong = new Dictionary<string, int>(StringComparer.Ordinal);
        var grow = new Dictionary<string, int>(StringComparer.Ordinal);
        var codes = PupilG78V4CompetencyTexts.All.Select(c => c.Code).ToList();
        for (var c = 0; c < codes.Count; c++)
        {
            var strongN = (completed * (30 + Spread(index * 13 + c, year, 40)) / 100);
            var growN = (completed * (8 + Spread(index * 17 + c, year + 3, 22)) / 100);
            strong[codes[c]] = strongN;
            grow[codes[c]] = Math.Min(growN, completed - strongN);
        }

        var likes = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var k = 0; k < MunicipalityCatalogSubjects.Length; k++)
        {
            likes[MunicipalityCatalogSubjects[k]] = completed * (25 + Spread(index * 19 + k, year, 60)) / 100;
        }

        aggregate.SchoolId = schoolId;
        aggregate.SchoolYearStart = year;
        aggregate.QuestionSet = PupilQuestionSet.Groep78;
        aggregate.PupilCount = s.Size;
        aggregate.StartedCount = Math.Min(s.Size, completed + 3);
        aggregate.CompletedCount = completed;
        aggregate.RiasecTop3CountsJson = JsonSerializer.Serialize(ClassResultsAggregator.Top3Riasec(riasec));
        aggregate.DreamJobCountsJson = JsonSerializer.Serialize(dreams);
        aggregate.CompetencyStrongCountsJson = JsonSerializer.Serialize(strong);
        aggregate.CompetencyGrowCountsJson = JsonSerializer.Serialize(grow);
        aggregate.CompetencyScoredCount = completed;
        aggregate.SubjectLikeCountsJson = JsonSerializer.Serialize(likes);
        aggregate.SubjectScoredCount = completed;
        aggregate.CompletedPerMonthJson = JsonSerializer.Serialize(months);
        aggregate.SnapshotAtUtc = now.Date;
    }

    private static readonly string[] MunicipalityCatalogSubjects = [.. Jobsy.Core.Gemeente.MunicipalityCatalog.SubjectKeys];

    internal sealed record SeedVacancy(Guid Id, Kern Kern, string Sector, VacancyStatus Status, bool Special = false);

    private static async Task<List<SeedVacancy>> EnsureVacanciesAsync(JobsyDbContext db, DateTime now, CancellationToken ct)
    {
        var categories = await db.VacancyCategories.AsNoTracking()
            .Where(c => c.Slug == "uitzendbureau" || c.Slug == "inclusief" || c.Slug == "stageplekken" || c.Slug == "vrijwilligerswerk" || c.Slug == "flex")
            .ToDictionaryAsync(c => c.Slug, c => c.Id, ct);
        var result = new List<SeedVacancy>();
        var index = 0;
        var stageCount = 0;
        foreach (var kern in Kernen)
        {
            for (var n = 0; n < kern.Vacancies; n++, index++)
            {
                var employer = Employers[Spread(index, 5, Employers.Count)];
                var sector = n == 0 ? employer.Sector : Weighted(Sectors, VacancySectorWeights, index, 23);
                var kind = KindSlot(index);
                var closed = Spread(index, 97, 100) < 22;
                var status = closed ? VacancyStatus.Fulfilled : VacancyStatus.Active;
                var published = now.AddDays(-(20 + Spread(index, 29, 300)));
                DateTime? closedAt = closed ? published.AddDays(9 + Spread(index, 31, 40)) : null;
                if (closedAt > now)
                {
                    closedAt = now.AddDays(-2);
                }

                var title = TitleFor(sector, kind);
                var v = await UpsertVacancyAsync(db, Id($"vacancy:{kern.Name}:{n}"), Id("company:" + employer.Key), kern, index, ct);
                v.Title = title;
                v.Description = $"{title} in {kern.Name}. Demovacature voor de gemeente-acceptatie.";
                v.HourlyWage = 13.68m + Spread(index, 37, 600) / 100m;
                v.WorkTypeLabels = sector;
                v.WorkTypes = WorkTypeLabels.Parse(sector);
                v.Status = status;
                v.CreatedAtUtc = published.AddDays(-2);
                v.PublishedAtUtc = published;
                v.ClosedAtUtc = closedAt;
                v.StartDate = DateOnly.FromDateTime(published);
                v.EndDate = DateOnly.FromDateTime(now.AddMonths(2 + Spread(index, 41, 6)));
                v.DemoMunicipalityId = MunicipalityId;
                v.Kind = kind switch { DemoKind.Flex => VacancyKind.Flex, DemoKind.Stage => VacancyKind.Internship, DemoKind.Volunteer => VacancyKind.Volunteer, _ => VacancyKind.Regular };
                v.CategoryId = kind switch
                {
                    DemoKind.Uitzend => categories.GetValueOrDefault("uitzendbureau") is var u && u != Guid.Empty ? u : null,
                    DemoKind.Inclusief => categories.GetValueOrDefault("inclusief") is var c && c != Guid.Empty ? c : null,
                    _ => null,
                };
                v.SuitableFor65Plus = kind is not DemoKind.Stage and not DemoKind.Volunteer && Spread(index, 101, 100) < 38;
                v.RequiredTransport = index % 5 == 1 ? TransportMode.Car : TransportMode.None;
                v.RequiredDrivingLicense = index % 6 == 2 ? "B" : null;
                v.MinHoursPerWeek = 8 + Spread(index, 43, 4) * 4;
                v.MaxHoursPerWeek = v.MinHoursPerWeek + 8 + Spread(index, 47, 3) * 4;
                v.ScheduleJson = ScheduleFor(index);
                v.FlexibleTimes = false;
                var fields = new Dictionary<string, string>
                {
                    [VacancyCategoryExtraFields.ContractType] = (index % 5) switch { 0 => "Vast", 1 => "Tijdelijk", 2 => "Oproep", 3 => "Tijdelijk", _ => "Vast" },
                };
                if (kind == DemoKind.Stage)
                {
                    fields[VacancyCategoryExtraFields.EducationLevel] = (stageCount++ % 3) switch { 0 => "MBO", 1 => "VMBO", _ => "HBO" };
                }

                if (v.SuitableFor65Plus && Spread(index, 103, 10) < 9)
                {
                    fields[VacancyCategoryExtraFields.PhysicalLoad] = Spread(index, 107, 10) < 6 ? "Licht" : "Middel";
                }

                v.CategoryFieldsJson = JsonSerializer.Serialize(fields);
                result.Add(new SeedVacancy(v.Id, kern, sector, status, kind != DemoKind.Regular || v.SuitableFor65Plus));
                await EnsureClicksAsync(db, v.Id, index, published, closedAt ?? now, ct);
            }
        }

        await EnsureMunicipalityVacanciesAsync(db, result, now, ct);
        return result;
    }

    private static async Task EnsureMunicipalityVacanciesAsync(JobsyDbContext db, List<SeedVacancy> result, DateTime now, CancellationToken ct)
    {
        (string Key, string Title, string Sector, string Place, VacancyStatus Status, int PublishedDaysAgo, int? ClosedDaysAgo, string Contract)[] rows =
        [
            ("buitendienst", "Medewerker buitendienst groen", WorkTypeLabels.Tuinbouw, "Middelburg", VacancyStatus.Active, 18, null, "Tijdelijk"),
            ("klantcontact", "Medewerker klantcontactcentrum", WorkTypeLabels.Kantoor, "Goes", VacancyStatus.Active, 9, null, "Vast"),
            ("schoonmaak", "Schoonmaker stadskantoor", WorkTypeLabels.Schoonmaak, "Terneuzen", VacancyStatus.PendingApproval, 0, null, "Tijdelijk"),
            ("zwembad", "Toezichthouder zwembad", WorkTypeLabels.Horeca, "Vlissingen", VacancyStatus.Draft, 0, null, "Oproep"),
            ("milieustraat", "Medewerker milieustraat", WorkTypeLabels.Logistiek, "Hulst", VacancyStatus.Fulfilled, 95, 61, "Vast"),
            ("bibliotheek", "Assistent bibliotheek", WorkTypeLabels.Kantoor, "Kapelle", VacancyStatus.Archived, 140, 100, "Tijdelijk"),
        ];

        for (var i = 0; i < rows.Length; i++)
        {
            var r = rows[i];
            var kern = KernOf(r.Place);
            var v = await UpsertVacancyAsync(db, Id("gm-vacancy:" + r.Key), HrCompanyId, kern, 500 + i, ct);
            v.DemoMunicipalityId = MunicipalityId;
            var published = r.Status is VacancyStatus.Draft or VacancyStatus.PendingApproval ? (DateTime?)null : now.AddDays(-r.PublishedDaysAgo);
            v.Title = r.Title;
            v.Description = $"{r.Title} bij de gemeente in {r.Place}. Demovacature voor de gemeente-acceptatie.";
            v.HourlyWage = 15.20m + i;
            v.WorkTypeLabels = r.Sector;
            v.WorkTypes = WorkTypeLabels.Parse(r.Sector);
            v.Status = r.Status;
            v.CreatedAtUtc = (published ?? now).AddDays(-3);
            v.PublishedAtUtc = published;
            v.ClosedAtUtc = r.ClosedDaysAgo is { } c ? now.AddDays(-c) : null;
            v.StartDate = DateOnly.FromDateTime(published ?? now);
            v.EndDate = DateOnly.FromDateTime(now.AddMonths(3));
            v.Kind = VacancyKind.Regular;
            v.MinHoursPerWeek = 24;
            v.MaxHoursPerWeek = 32;
            v.ScheduleJson = ScheduleFor(i * 2);
            v.CategoryFieldsJson = JsonSerializer.Serialize(new Dictionary<string, string>
            {
                [VacancyCategoryExtraFields.ContractType] = r.Contract,
                [Gemeente.MunicipalityVacancyService.PlaceFieldKey] = r.Place,
                [Gemeente.MunicipalityVacancyService.SalaryFieldKey] = "€ " + v.HourlyWage.ToString("0.00", CultureInfo.GetCultureInfo("nl-NL")) + " per uur",
            });
            result.Add(new SeedVacancy(v.Id, kern, r.Sector, r.Status));
            if (published is { } p)
            {
                await EnsureClicksAsync(db, v.Id, 500 + i, p, v.ClosedAtUtc ?? now, ct);
            }
        }
    }

    private static async Task<Vacancy> UpsertVacancyAsync(JobsyDbContext db, Guid id, Guid companyId, Kern kern, int index, CancellationToken ct)
    {
        var v = await db.Vacancies.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (v is null)
        {
            v = new Vacancy { Id = id, CreatedVia = VacancySource.Manual, ContentModerationPassed = true };
            db.Vacancies.Add(v);
        }

        v.CompanyId = companyId;
        v.Location = Near(kern, index, 0.0018);
        v.IsTestData = true;
        v.MaxApplications = 5;
        return v;
    }

    private enum DemoKind
    {
        Regular,
        Uitzend,
        Flex,
        Stage,
        Volunteer,
        Inclusief,
    }

    private static DemoKind KindSlot(int index) => (index % 25) switch
    {
        10 or 11 => DemoKind.Uitzend,
        12 or 13 => DemoKind.Flex,
        >= 14 and <= 19 => DemoKind.Stage,
        20 or 21 => DemoKind.Volunteer,
        >= 22 and <= 24 => DemoKind.Inclusief,
        _ => DemoKind.Regular,
    };

    private static string TitleFor(string sector, DemoKind kind)
    {
        var baseTitle = sector switch
        {
            WorkTypeLabels.Zorg => "Helpende in de thuiszorg",
            WorkTypeLabels.Horeca => "Medewerker bediening",
            WorkTypeLabels.Logistiek => "Orderpicker",
            WorkTypeLabels.Tuinbouw => "Medewerker kas",
            WorkTypeLabels.Winkel => "Winkelmedewerker",
            WorkTypeLabels.Bouw => "Bouwplaatsmedewerker",
            WorkTypeLabels.Productie => "Productiemedewerker",
            WorkTypeLabels.Kantoor => "Administratief medewerker",
            _ => "Schoonmaker",
        };
        return kind switch
        {
            DemoKind.Stage => "Stage: " + baseTitle.ToLowerInvariant(),
            DemoKind.Volunteer => "Vrijwilliger: " + baseTitle.ToLowerInvariant(),
            _ => baseTitle,
        };
    }

    private static string ScheduleFor(int index)
    {
        var payload = new SchedulePayload();
        var evening = index % 3 == 0;
        foreach (var day in new[] { "Ma", "Di", "Wo", "Do", "Vr" })
        {
            payload.Slots[day] = evening ? ["Avond"] : ["Ochtend", "Middag"];
        }

        if (index % 4 == 1)
        {
            payload.Slots["Za"] = ["Middag"];
        }

        return JsonSerializer.Serialize(payload, CamelJson);
    }

    private static async Task EnsureClicksAsync(JobsyDbContext db, Guid vacancyId, int index, DateTime from, DateTime to, CancellationToken ct)
    {
        var count = 4 + Spread(index, 53, 14);
        var span = Math.Max(1, (to - from).TotalHours);
        for (var c = 0; c < count; c++)
        {
            var id = Id($"click:{vacancyId}:{c}");
            if (await db.VacancyClicks.AnyAsync(x => x.Id == id, ct))
            {
                continue;
            }

            db.VacancyClicks.Add(new VacancyClick
            {
                Id = id,
                VacancyId = vacancyId,
                AnonymousKey = "zeeland-demo",
                CreatedAt = from.AddHours(span * (c + 1) / (count + 1)),
            });
        }
    }

    private static async Task EnsureJobSeekersAsync(JobsyDbContext db, List<SeedVacancy> vacancies, DateTime now, CancellationToken ct)
    {
        var open = vacancies.Where(v => v.Status == VacancyStatus.Active).ToList();
        var i = 0;
        foreach (var kern in Kernen)
        {
            var near = open.Where(v => v.Kern.Region == kern.Region).ToList();
            for (var n = 0; n < kern.Seekers; n++, i++)
            {
                await EnsureSeekerAsync(db, kern, i, near.Count > 0 ? near : open, now, ct);
            }
        }
    }

    private static async Task EnsureSeekerAsync(JobsyDbContext db, Kern kern, int i, List<SeedVacancy> near, DateTime now, CancellationToken ct)
    {
        var userId = Id("seeker:" + i.ToString(CultureInfo.InvariantCulture));
        var age = 19 + Spread(i, 3, 52);
        var hasCar = i % 3 == 0;
        var role1 = Weighted(Sectors, SeekerSectorWeights, i, 59);
        var role2 = i % 3 == 0 ? role1 : Weighted(Sectors, SeekerSectorWeights, i, 61);
        var statuses = new List<string> { WorkStatusCatalog.Zoekend };
        if (age >= 65)
        {
            statuses.Add(WorkStatusCatalog.GepensioneerdWerkt);
        }
        else if (i % 7 == 2)
        {
            statuses.Add(WorkStatusCatalog.Student);
        }
        else if (i % 5 == 4)
        {
            statuses.Add(WorkStatusCatalog.Flex);
        }
        else if (i % 9 == 5)
        {
            statuses.Add(WorkStatusCatalog.Herintreder);
        }

        var contracts = (i % 4) switch
        {
            0 => new[] { "vast" },
            1 => ["tijdelijk", "uitzend"],
            2 => ["oproep"],
            _ => ["vast", "tijdelijk"],
        };
        var eveningOnly = i % 6 == 1;
        var availability = new Dictionary<string, string[]>();
        foreach (var day in new[] { "Ma", "Di", "Wo", "Do", "Vr" })
        {
            availability[day] = eveningOnly ? ["Avond"] : ["Ochtend", "Middag"];
        }

        if (i % 4 == 3)
        {
            availability["Za"] = ["Ochtend", "Middag"];
        }

        var prefs = new Dictionary<string, object?>
        {
            ["roles"] = role1 == role2 ? new[] { role1 } : new[] { role1, role2 },
            ["maxTravelMinutes"] = 20 + Spread(i, 67, 4) * 5,
            ["preferredTransport"] = hasCar ? "Auto" : (i % 3 == 1 ? "Fiets" : "OV"),
            ["hasOwnCar"] = hasCar,
            ["availability"] = availability,
            ["minHoursPerWeek"] = 8 + Spread(i, 71, 4) * 4,
            ["maxHoursPerWeek"] = 24 + Spread(i, 73, 4) * 4,
            ["workStatuses"] = statuses,
            ["contractPreferences"] = contracts,
            ["hobbies"] = i % 8 == 3 ? new[] { "volunteering" } : Array.Empty<string>(),
        };

        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null)
        {
            user = new User
            {
                Id = userId,
                Email = $"werkzoekende.zld{i:00}@jobsy.local",
                FullName = $"Werkzoekende Zeeland {i:00}",
                Role = UserRole.Candidate,
            };
            db.Users.Add(user);
        }

        user.IsActive = true;
        user.OpenForWork = false;
        user.IsTestAccount = true;
        user.DemoMunicipalityId = MunicipalityId;
        user.HomeLocation = Near(kern, i);
        user.DateOfBirth = DateOnly.FromDateTime(now).AddYears(-age).AddDays(-Spread(i, 79, 300));
        user.PreferencesJson = JsonSerializer.Serialize(prefs, CamelJson);

        var started = now.AddDays(-(25 + Spread(i, 83, 380)));
        var profileDone = i % 10 != 9;
        var completed = i % 10 < 8;
        var tested = i % 10 < 6;
        var completedAt = completed ? started.AddDays(2 + Spread(i, 89, 8)) : (DateTime?)null;

        var onboardingId = Id("onboarding:" + i.ToString(CultureInfo.InvariantCulture));
        var onboarding = await db.CandidateOnboardings.FirstOrDefaultAsync(o => o.Id == onboardingId, ct);
        if (onboarding is null)
        {
            onboarding = new CandidateOnboarding { Id = onboardingId, UserId = userId, WizardVersion = 2 };
            db.CandidateOnboardings.Add(onboarding);
        }

        onboarding.StartedAtUtc = started;
        onboarding.CompletedAtUtc = completedAt;
        onboarding.FinishReached = completed;
        onboarding.CurrentStep = completed ? 10 : profileDone ? 4 : 1;
        onboarding.UpdatedAtUtc = completedAt ?? started;
        onboarding.Source = "zeeland-demo";
        onboarding.StepsJson = profileDone
            ? JsonSerializer.Serialize(new[] { new { step = 1, completedAtUtc = started.AddHours(2) } })
            : "[]";

        if (tested && completedAt is { } doneAt)
        {
            await EnsureTestsAsync(db, userId, i, doneAt.AddDays(1), ct);
        }

        await EnsureSnapshotAsync(db, userId, i, completed, hasCar, near, now, ct);
        if (completed && i % 3 != 2)
        {
            await EnsureApplicationAsync(db, user, i, near, completedAt!.Value, now, ct);
        }
    }

    private static async Task EnsureTestsAsync(JobsyDbContext db, Guid userId, int i, DateTime at, CancellationToken ct)
    {
        var compId = Id("competency:" + i.ToString(CultureInfo.InvariantCulture));
        var comp = await db.CandidateCompetencies.FirstOrDefaultAsync(c => c.Id == compId, ct);
        if (comp is null)
        {
            comp = new CandidateCompetency { Id = compId, UserId = userId, CreatedAtUtc = at };
            db.CandidateCompetencies.Add(comp);
        }

        comp.Status = CandidateCompetencyStatuses.Completed;
        comp.SamenwerkenPercent = 45 + Spread(i, 97, 50);
        comp.ResultaatgerichtheidPercent = 40 + Spread(i, 101, 55);
        comp.StressbestendigheidPercent = 35 + Spread(i, 103, 55);
        comp.InnovatiePercent = 40 + Spread(i, 107, 50);
        comp.CompletedAtUtc = at;
        comp.UpdatedAtUtc = at;

        var interestId = Id("interest:" + i.ToString(CultureInfo.InvariantCulture));
        var interest = await db.CandidateCareerInterests.FirstOrDefaultAsync(c => c.Id == interestId, ct);
        if (interest is null)
        {
            interest = new CandidateCareerInterest { Id = interestId, UserId = userId, CreatedAtUtc = at };
            db.CandidateCareerInterests.Add(interest);
        }

        var a = Riasec[Spread(i, 109, 6)];
        var b = Riasec[(Array.IndexOf(Riasec, a) + 1 + Spread(i, 113, 4)) % 6];
        var c2 = Riasec[(Array.IndexOf(Riasec, b) + 1 + Spread(i, 127, 3)) % 6];
        interest.Status = CandidateCompetencyStatuses.Completed;
        interest.HollandCode = string.Concat(new[] { a, b, c2 }.Distinct());
        interest.CompletedAtUtc = at;
        interest.UpdatedAtUtc = at;
    }

    private static readonly string[][] GapSets =
    [
        ["travel:bike"],
        ["hours:evening"],
        ["experience:license-b"],
        ["experience:certificate-vca"],
        ["experience:years"],
        ["competency:samenwerken"],
        ["travel:bike", "dayparts:weekend"],
        [],
    ];

    private static async Task EnsureSnapshotAsync(JobsyDbContext db, Guid userId, int i, bool completed, bool hasCar, List<SeedVacancy> near, DateTime now, CancellationToken ct)
    {
        var id = Id("snapshot:" + i.ToString(CultureInfo.InvariantCulture));
        var snapshot = await db.CandidateMatchSnapshots.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (!completed || near.Count == 0)
        {
            if (snapshot is not null)
            {
                db.CandidateMatchSnapshots.Remove(snapshot);
            }

            return;
        }

        if (snapshot is null)
        {
            snapshot = new CandidateMatchSnapshot { Id = id, UserId = userId };
            db.CandidateMatchSnapshots.Add(snapshot);
        }

        var matches = new List<CandidateMatchedVacancyDto>();
        var take = 2 + Spread(i, 131, 3);
        for (var m = 0; m < take; m++)
        {
            var v = near[Spread(i * 5 + m, 137, near.Count)];
            if (matches.Any(x => x.Id == v.Id))
            {
                continue;
            }

            var gaps = GapSets[Spread(i * 3 + m, 139, GapSets.Length)];
            if (hasCar)
            {
                gaps = gaps.Where(g => !g.StartsWith("travel:", StringComparison.Ordinal)).ToArray();
            }

            var percent = 58 + Spread(i * 7 + m, 149, 38);
            matches.Add(new CandidateMatchedVacancyDto(
                v.Id,
                v.Sector,
                "Demo",
                null,
                null,
                percent,
                percent >= 75 ? "green" : percent >= 62 ? "orange" : "red",
                [],
                [],
                GapCodes: gaps));
        }

        snapshot.MatchesJson = CandidateMatchSnapshotJson.Serialize(matches);
        snapshot.InputFingerprint = "zeeland-demo";
        snapshot.Status = "Ready";
        snapshot.ComputedAtUtc = now.AddDays(-(1 + Spread(i, 151, 10)));
    }

    private static async Task EnsureApplicationAsync(JobsyDbContext db, User user, int i, List<SeedVacancy> near, DateTime completedAt, DateTime now, CancellationToken ct)
    {
        if (near.Count == 0)
        {
            return;
        }

        var id = Id("application:" + i.ToString(CultureInfo.InvariantCulture));
        var special = near.Where(v => v.Special).ToList();
        var pool = i % 2 == 0 && special.Count > 0 ? special : near;
        var vacancy = pool[Spread(i, 157, pool.Count)];
        var createdAt = completedAt.AddDays(1 + Spread(i, 163, 6));
        if (createdAt > now)
        {
            createdAt = now.AddDays(-1);
        }

        var status = (i % 6) switch
        {
            0 => ApplicationStatus.Hired,
            3 => ApplicationStatus.EmployerContacting,
            _ => ApplicationStatus.Pending,
        };
        var app = await db.Applications.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (app is null)
        {
            app = new Application
            {
                Id = id,
                VacancyId = vacancy.Id,
                CandidateUserId = user.Id,
                CandidateName = user.FullName,
                CandidateEmail = user.Email,
                CandidateCity = vacancy.Kern.Name,
                PreferredTransport = "Fiets",
                EstimatedTravelMinutes = 15,
                ConsentAcceptedAt = createdAt,
                ConsentVersion = PrivacyConstants.CurrentConsentVersion,
                WorkPermitConfirmed = true,
            };
            db.Applications.Add(app);
        }

        app.Status = status;
        app.CreatedAt = createdAt;
        app.RespondedAt = status == ApplicationStatus.Pending ? null : createdAt.AddDays(3);
        if (status != ApplicationStatus.Pending)
        {
            var historyId = Id("application-history:" + i.ToString(CultureInfo.InvariantCulture));
            if (!await db.ApplicationStatusHistories.AnyAsync(h => h.Id == historyId, ct))
            {
                db.ApplicationStatusHistories.Add(new ApplicationStatusHistory
                {
                    Id = historyId,
                    ApplicationId = id,
                    Kind = ApplicationStatusEventKind.StatusChanged,
                    FromStatus = ApplicationStatus.Pending,
                    ToStatus = status,
                    OccurredAtUtc = createdAt.AddDays(3),
                    ActorKind = ApplicationStatusActorKind.Employer,
                });
            }
        }
    }
}
