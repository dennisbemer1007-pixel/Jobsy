using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jobsy.Core.Authorization;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Ops;

/// <summary>
/// Acceptatie only: demo gemeente "Regio Zeeland" with its own login, regions and kernen, nine schools,
/// job seekers, vacancies and applications. Every dashboard figure comes from real records (pupil results,
/// onboarding, tests, applications with status history) that the normal pipeline aggregates.
/// All people and answers are generated; distributions follow docs/demo/zeeland-demodata-bronnen.md.
/// Re-seeds when <see cref="SeedVersion"/> or the month changes; otherwise only accounts and links are refreshed.
/// </summary>
public static partial class AcceptatieGemeenteZeelandDemoEnsurer
{
    public const string LoginEmail = "gemeente.zeeland@jobsy.local";
    public const string HrEmail = "hr.zeeland@jobsy.local";
    public const string LegacyGemeenteEmail = "gemeente@jobsy.local";
    public const string MunicipalityName = "Regio Zeeland";
    public const string ConsentTextVersion = "v1.0";
    public const string SeedVersion = "records-1";

    public static readonly Guid MunicipalityId = Id("municipality");
    public static readonly Guid HrCompanyId = Id("company:hr");
    public static readonly Guid LoginUserId = Id("user:gemeente");
    public static readonly Guid HrUserId = Id("user:hr");

    private static readonly JsonSerializerOptions CamelJson = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    /// <summary>Seekers: CBS inwoners 2025; vacancies: CBS banen december 2025 (see the sources doc).</summary>
    internal sealed record Kern(string Region, string Name, double Lat, double Lon, int Seekers, int Vacancies);

    internal static readonly IReadOnlyList<Kern> Kernen =
    [
        new("Walcheren", "Middelburg", 51.4988, 3.6109, 49, 46),
        new("Walcheren", "Vlissingen", 51.4426, 3.5736, 45, 36),
        new("Walcheren", "Veere", 51.5490, 3.6670, 22, 16),
        new("De Bevelanden", "Goes", 51.5040, 3.8880, 39, 62),
        new("De Bevelanden", "Kapelle", 51.4870, 3.9580, 13, 11),
        new("Zeeuws-Vlaanderen", "Terneuzen", 51.3358, 3.8278, 55, 57),
        new("Zeeuws-Vlaanderen", "Hulst", 51.2800, 4.0530, 27, 16),
    ];

    private static readonly string[] RegionOrder = ["Walcheren", "De Bevelanden", "Zeeuws-Vlaanderen"];

    /// <summary>A class: <paramref name="YearsAgo"/> 0 is this school year, 1 the previous one.</summary>
    internal sealed record DemoClass(string Name, int Year, int YearsAgo, int Size, int Completed, int InProgress, int StartDaysAgo);

    internal sealed record DemoSchool(
        string Key,
        string Name,
        string Brin,
        string Place,
        MunicipalityConsentStatus Consent,
        bool OpenInvite,
        int ConsentMonthsAgo,
        IReadOnlyList<DemoClass> Classes);

    /// <summary>Real basisschool names from DUO open data with "(Demo)"; codes never match a real BRIN.</summary>
    internal static readonly IReadOnlyList<DemoSchool> Schools =
    [
        new("scheldewind", "De Stroming (Demo)", "DEMO-ZLD-01", "Middelburg", MunicipalityConsentStatus.Granted, false, 5,
        [
            new("Groep 7", 7, 0, 25, 24, 0, 62), new("Groep 8a", 8, 0, 26, 25, 1, 41), new("Groep 8b", 8, 0, 25, 25, 0, 34),
            new("Groep 8", 8, 1, 27, 27, 0, 70),
        ]),
        new("kompas", "De Wissel (Demo)", "DEMO-ZLD-02", "Vlissingen", MunicipalityConsentStatus.Granted, false, 5,
        [
            new("Groep 8", 8, 0, 27, 25, 2, 55), new("Groep 7", 7, 0, 9, 8, 0, 20),
            new("Groep 8", 8, 1, 24, 22, 0, 40),
        ]),
        new("dijkwacht", "De Tweemaster (Demo)", "DEMO-ZLD-03", "Goes", MunicipalityConsentStatus.Granted, false, 4,
        [
            new("Groep 7", 7, 0, 28, 27, 0, 75), new("Groep 8", 8, 0, 29, 28, 1, 48),
            new("Groep 8", 8, 1, 30, 29, 0, 95),
        ]),
        new("zout", "De Linge (Demo)", "DEMO-ZLD-04", "Kapelle", MunicipalityConsentStatus.Granted, false, 2,
        [
            new("Groep 8", 8, 0, 15, 15, 0, 30), new("Groep 7", 7, 0, 6, 3, 1, 9),
        ]),
        new("zeester", "De Twijn (Demo)", "DEMO-ZLD-05", "Terneuzen", MunicipalityConsentStatus.Granted, false, 3,
        [
            new("Groep 7", 7, 0, 26, 25, 0, 58), new("Groep 8a", 8, 0, 26, 25, 1, 44), new("Groep 8b", 8, 0, 25, 14, 6, 6),
            new("Groep 8", 8, 1, 24, 23, 0, 60),
        ]),
        new("polder", "De Wereldboom (Demo)", "DEMO-ZLD-06", "Hulst", MunicipalityConsentStatus.Granted, false, 1,
        [
            new("Groep 7", 7, 0, 17, 16, 0, 27), new("Groep 8", 8, 0, 18, 17, 1, 16),
        ]),
        new("vuurtoren", "De Magdalon (Demo)", "DEMO-ZLD-07", "Veere", MunicipalityConsentStatus.Pending, false, 0,
        [
            new("Groep 7", 7, 0, 15, 14, 0, 37), new("Groep 8", 8, 0, 18, 17, 0, 23),
        ]),
        new("vloedlijn", "Het Vlot (Demo)", "DEMO-ZLD-08", "Vlissingen", MunicipalityConsentStatus.Declined, false, 3,
        [
            new("Groep 8", 8, 0, 25, 24, 0, 51),
        ]),
        new("kreek", "De Parel (Demo)", "DEMO-ZLD-09", "Terneuzen", MunicipalityConsentStatus.Pending, true, 0, []),
    ];

    private static readonly string[] OpportunityKeys =
    [
        "verpleegkundige", "verzorgende-ig", "installateur", "elektricien", "logistiek-medewerker",
        "horecamedewerker", "leraar", "pedagogisch-medewerker",
    ];

    internal sealed record Employer(string Key, string Name, string Place, string Sector);

    private static readonly IReadOnlyList<Employer> Employers =
    [
        new("zorg", "Zorggroep Walcheren (demo)", "Middelburg", WorkTypeLabels.Zorg),
        new("branding", "Strandpaviljoen De Branding (demo)", "Vlissingen", WorkTypeLabels.Horeca),
        new("sloehaven", "Logistiek Sloehaven (demo)", "Goes", WorkTypeLabels.Logistiek),
        new("kassen", "Tuinderij De Bevelanden (demo)", "Kapelle", WorkTypeLabels.Tuinbouw),
        new("kanaal", "Kanaalzone Techniek (demo)", "Terneuzen", WorkTypeLabels.Productie),
        new("winkel", "Supermarkt Zeeuws Land (demo)", "Goes", WorkTypeLabels.Winkel),
        new("bouw", "Bouwbedrijf Oosterschelde (demo)", "Goes", WorkTypeLabels.Bouw),
        new("kantoor", "Administratiekantoor Zeeland (demo)", "Middelburg", WorkTypeLabels.Kantoor),
        new("schoon", "Schoonmaakdienst Delta (demo)", "Terneuzen", WorkTypeLabels.Schoonmaak),
        new("uitzend", "Uitzendbureau Zeeuwse Stroom (demo)", "Vlissingen", WorkTypeLabels.Logistiek),
        new("welzijn", "Stichting Welzijn Zeeland (demo)", "Goes", WorkTypeLabels.Zorg),
    ];

    private static readonly SemaphoreSlim Gate = new(1, 1);

    public static async Task<bool> TryEnsureAsync(
        JobsyDbContext db,
        IConfiguration configuration,
        ILogger logger,
        DateTime? nowUtc = null,
        IServiceProvider? services = null,
        CancellationToken cancellationToken = default)
        => await RunAsync(db, configuration, logger, nowUtc, services, force: false, cancellationToken);

    /// <summary>Deletes the generated demo records of this gemeente and seeds them again (admin reset).</summary>
    public static async Task<bool> ReseedAsync(
        JobsyDbContext db,
        IConfiguration configuration,
        ILogger logger,
        DateTime? nowUtc = null,
        IServiceProvider? services = null,
        CancellationToken cancellationToken = default)
        => await RunAsync(db, configuration, logger, nowUtc, services, force: true, cancellationToken);

    private static async Task<bool> RunAsync(
        JobsyDbContext db,
        IConfiguration configuration,
        ILogger logger,
        DateTime? nowUtc,
        IServiceProvider? services,
        bool force,
        CancellationToken cancellationToken)
    {
        if (!AcceptatieConfigurationExtensions.IsAcceptatieDeployment(configuration))
        {
            return false;
        }

        await Gate.WaitAsync(cancellationToken);
        try
        {
            return await SeedAsync(db, logger, nowUtc ?? DateTime.UtcNow, services, force, cancellationToken);
        }
        finally
        {
            Gate.Release();
        }
    }

    private static async Task<bool> SeedAsync(
        JobsyDbContext db,
        ILogger logger,
        DateTime now,
        IServiceProvider? services,
        bool force,
        CancellationToken cancellationToken)
    {
        db.DemoMunicipalityScopeId = MunicipalityId;
        await ClearLegacyGemeenteScopeAsync(db, cancellationToken);
        await EnsureAccountsAsync(db, now, cancellationToken);
        var (municipality, regions) = await EnsureMunicipalityAsync(db, now, cancellationToken);
        await EnsureSchoolsAsync(db, regions, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        var version = ExpectedSeedVersion(now);
        if (!force && municipality.DemoSeedVersion == version)
        {
            return true;
        }

        await PurgeDemoRecordsAsync(db, cancellationToken);
        var pupils = await SeedPupilsAsync(db, now, cancellationToken);
        var vacancies = await SeedVacanciesAsync(db, now, cancellationToken);
        var seekers = await SeedSeekersAsync(db, services, now, cancellationToken);
        var applications = await SeedApplicationsAsync(db, vacancies, seekers, now, cancellationToken);
        var snapshots = await SeedMatchSnapshotsAsync(db, services, seekers, logger, cancellationToken);

        municipality.DemoSeedVersion = version;
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Acceptatie gemeente demo {Name} seeded: {Pupils} pupil codes, {Vacancies} vacancies, {Seekers} job seekers, {Applications} applications, {Snapshots} match snapshots.",
            MunicipalityName,
            pupils,
            vacancies.Count,
            seekers.Count,
            applications,
            snapshots);
        return true;
    }

    internal static string ExpectedSeedVersion(DateTime now)
        => SeedVersion + ":" + now.ToString("yyyy-MM", CultureInfo.InvariantCulture);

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

    private static T Clamp<T>(T value, T min, T max) where T : IComparable<T>
        => value.CompareTo(min) < 0 ? min : value.CompareTo(max) > 0 ? max : value;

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
        if (!await db.Companies.AnyAsync(c => c.Id == HrCompanyId, ct))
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

        for (var i = 0; i < Employers.Count; i++)
        {
            var e = Employers[i];
            var id = Id("company:" + e.Key);
            if (!await db.Companies.AnyAsync(c => c.Id == id, ct))
            {
                var kern = KernOf(e.Place);
                db.Companies.Add(new Company
                {
                    Id = id,
                    Name = e.Name,
                    KvkNumber = "9977" + (i + 10).ToString("0000", CultureInfo.InvariantCulture),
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

    private static async Task<(Municipality Municipality, Dictionary<string, MunicipalityRegion> Regions)> EnsureMunicipalityAsync(
        JobsyDbContext db, DateTime now, CancellationToken ct)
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

        return (municipality, regions);
    }

    private static async Task EnsureSchoolsAsync(JobsyDbContext db, Dictionary<string, MunicipalityRegion> regions, DateTime now, CancellationToken ct)
    {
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
            school.DemoMunicipalityId = MunicipalityId;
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
            else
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
                        Role = JobsyRoles.SchoolAdmin,
                        TokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("zeeland-demo-invite:" + s.Key))),
                        CreatedByUserId = LoginUserId,
                    };
                    db.SchoolStaffInvites.Add(invite);
                }

                invite.FullName = "Directie " + s.Name;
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
                continue;
            }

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
    }

    /// <summary>
    /// Removes only generated demo records of this gemeente: applications and clicks on its demo vacancies,
    /// onboarding/tests/match snapshots of its demo job seekers, and the seeded classes of its demo schools.
    /// Logins, companies, schools, links and the fixed-id seekers and vacancies stay and are updated in place.
    /// </summary>
    internal static async Task PurgeDemoRecordsAsync(JobsyDbContext db, CancellationToken ct)
    {
        var m = MunicipalityId;
        var vacancyIds = await db.Vacancies.IgnoreQueryFilters().Where(v => v.DemoMunicipalityId == m).Select(v => v.Id).ToListAsync(ct);
        var userIds = await db.Users.IgnoreQueryFilters().Where(u => u.DemoMunicipalityId == m).Select(u => u.Id).ToListAsync(ct);

        var applications = await db.Applications.IgnoreQueryFilters()
            .Where(a => a.DemoMunicipalityId == m
                        || vacancyIds.Contains(a.VacancyId)
                        || (a.CandidateUserId != null && userIds.Contains(a.CandidateUserId.Value)))
            .ToListAsync(ct);
        var applicationIds = applications.Select(a => a.Id).ToList();
        db.ApplicationStatusHistories.RemoveRange(
            await db.ApplicationStatusHistories.Where(h => applicationIds.Contains(h.ApplicationId)).ToListAsync(ct));
        db.Applications.RemoveRange(applications);
        db.VacancyClicks.RemoveRange(await db.VacancyClicks.IgnoreQueryFilters()
            .Where(c => c.DemoMunicipalityId == m || vacancyIds.Contains(c.VacancyId))
            .ToListAsync(ct));

        db.CandidateOnboardings.RemoveRange(await db.CandidateOnboardings.Where(o => userIds.Contains(o.UserId)).ToListAsync(ct));
        db.CandidateCompetencies.RemoveRange(await db.CandidateCompetencies.Where(o => userIds.Contains(o.UserId)).ToListAsync(ct));
        db.CandidateCareerInterests.RemoveRange(await db.CandidateCareerInterests.Where(o => userIds.Contains(o.UserId)).ToListAsync(ct));
        db.CandidateMatchSnapshots.RemoveRange(await db.CandidateMatchSnapshots.Where(o => userIds.Contains(o.UserId)).ToListAsync(ct));

        var schoolIds = Schools.Select(s => Id("school:" + s.Key)).ToList();
        var classIds = SeededClassIds().ToList();
        var codeIds = await db.PupilCodes.Where(c => classIds.Contains(c.SchoolClassId)).Select(c => c.Id).ToListAsync(ct);
        db.PupilResults.RemoveRange(await db.PupilResults.Where(r => codeIds.Contains(r.PupilCodeId)).ToListAsync(ct));
        db.PupilProgresses.RemoveRange(await db.PupilProgresses.Where(p => codeIds.Contains(p.PupilCodeId)).ToListAsync(ct));
        db.PupilCodes.RemoveRange(await db.PupilCodes.Where(c => classIds.Contains(c.SchoolClassId)).ToListAsync(ct));
        db.SchoolClassAggregates.RemoveRange(await db.SchoolClassAggregates
            .Where(a => a.SchoolId != null && schoolIds.Contains(a.SchoolId.Value))
            .ToListAsync(ct));
        db.SchoolClasses.RemoveRange(await db.SchoolClasses.Where(c => classIds.Contains(c.Id)).ToListAsync(ct));
        db.SchoolYearAggregates.RemoveRange(await db.SchoolYearAggregates
            .Where(a => a.SchoolId != null && schoolIds.Contains(a.SchoolId.Value))
            .ToListAsync(ct));
        await db.SaveChangesAsync(ct);
    }
}
