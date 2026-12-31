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
/// Acceptatie only: demo "Provincie Zeeland" with eleven linked demo gemeenten (one kern each), their schools,
/// job seekers, vacancies and applications, plus two gemeenten that are not connected yet. Every dashboard
/// figure comes from real records (pupil results, onboarding, tests, applications with status history) that
/// the normal pipeline aggregates. All people and answers are generated; distributions follow
/// docs/demo/zeeland-demodata-bronnen.md. The gemeente login <see cref="LoginEmail"/> is gemeente Goes.
/// Re-seeds when <see cref="SeedVersion"/> or the month changes; otherwise only accounts and links are refreshed.
/// </summary>
public static partial class AcceptatieGemeenteZeelandDemoEnsurer
{
    public const string LoginEmail = "gemeente.zeeland@jobsy.local";
    public const string ProvinceLoginEmail = "provincie.zeeland@jobsy.local";
    public const string HrEmail = "hr.zeeland@jobsy.local";
    public const string LegacyGemeenteEmail = "gemeente@jobsy.local";
    public const string ProvinceName = "Provincie Zeeland";
    public const string LoginMunicipalityName = "Goes";
    public const string ConsentTextVersion = "v1.0";
    public const string SeedVersion = "province-2";

    /// <summary>Same id as the earlier single demo gemeente, so demo records keep their stamp.</summary>
    public static readonly Guid ProvinceId = Id("municipality");
    public static readonly Guid HrCompanyId = Id("company:hr");
    public static readonly Guid LoginUserId = Id("user:gemeente");
    public static readonly Guid ProvinceUserId = Id("user:provincie");
    public static readonly Guid HrUserId = Id("user:hr");

    /// <summary>Gemeenten of Zeeland in the province list that are not connected to Lobsy yet.</summary>
    public static readonly IReadOnlyList<string> NotConnected = ["Noord-Beveland", "Tholen"];

    private static readonly Dictionary<string, string> ContactFunctions = new(StringComparer.Ordinal)
    {
        ["Middelburg"] = "Beleidsadviseur Werk en Onderwijs",
        ["Vlissingen"] = "Beleidsadviseur Werk en Inkomen",
        ["Veere"] = "Beleidsadviseur Onderwijs",
        ["Goes"] = "Beleidsadviseur Werk en Inkomen",
        ["Kapelle"] = "Consulent Werk en Inkomen",
        ["Terneuzen"] = "Beleidsadviseur Werk en Onderwijs",
        ["Hulst"] = "Beleidsadviseur Sociale Zaken",
        ["Borsele"] = "Beleidsadviseur Economie en Werk",
        ["Reimerswaal"] = "Consulent Werk en Inkomen",
        ["Schouwen-Duiveland"] = "Beleidsadviseur Onderwijs en Arbeidsmarkt",
        ["Sluis"] = "Beleidsadviseur Sociaal Domein",
    };

    public static Guid GemeenteId(string name) => Id("municipality:" + name);

    public static Guid GemeenteCompanyId(string name) => name == LoginMunicipalityName ? HrCompanyId : Id("company:gemeente:" + name);

    internal static IReadOnlySet<Guid> GemeenteCompanyIds => Kernen.Select(k => GemeenteCompanyId(k.Name)).ToHashSet();

    /// <summary>The demo province or one of its demo gemeenten.</summary>
    public static bool IsDemoArea(Guid id) => id == ProvinceId || Kernen.Any(k => GemeenteId(k.Name) == id);

    private static readonly JsonSerializerOptions CamelJson = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    /// <summary>
    /// One demo gemeente per kern. Seekers: CBS inwoners 2025; vacancies: CBS banen december 2025 (see the sources doc).
    /// <see cref="Region"/> is the deelgebied (Walcheren, De Bevelanden, Zeeuws-Vlaanderen, Schouwen-Duiveland).
    /// </summary>
    internal sealed record Kern(string Region, string Name, double Lat, double Lon, int Seekers, int Vacancies);

    internal static readonly IReadOnlyList<Kern> Kernen =
    [
        new("Walcheren", "Middelburg", 51.4988, 3.6109, 67, 66),
        new("Walcheren", "Vlissingen", 51.4426, 3.5736, 61, 52),
        new("Walcheren", "Veere", 51.5490, 3.6670, 29, 23),
        new("De Bevelanden", "Goes", 51.5040, 3.8880, 54, 89),
        new("De Bevelanden", "Kapelle", 51.4870, 3.9580, 18, 16),
        new("De Bevelanden", "Borsele", 51.4497, 3.8120, 31, 27),
        new("De Bevelanden", "Reimerswaal", 51.4475, 4.0350, 31, 31),
        new("Zeeuws-Vlaanderen", "Terneuzen", 51.3358, 3.8278, 75, 83),
        new("Zeeuws-Vlaanderen", "Hulst", 51.2800, 4.0530, 37, 23),
        new("Zeeuws-Vlaanderen", "Sluis", 51.3090, 3.4870, 31, 25),
        new("Schouwen-Duiveland", "Schouwen-Duiveland", 51.6500, 3.9170, 46, 39),
    ];

    /// <summary>
    /// Vacancies per Lobsy sector and gemeente: CBS 83582NED banen december 2025 per gemeente and SBI-sectie,
    /// largest-remainder over <see cref="Kern.Vacancies"/>. Order: <see cref="VacancySectorOrder"/>.
    /// Sections CBS keeps secret count as 0 (see the sources doc).
    /// </summary>
    internal static readonly IReadOnlyDictionary<string, int[]> SectorCountsPerGemeente = new Dictionary<string, int[]>(StringComparer.Ordinal)
    {
        ["Middelburg"] = [17, 12, 19, 5, 5, 3, 2, 2, 1],
        ["Vlissingen"] = [10, 8, 7, 10, 3, 8, 2, 4, 0],
        ["Veere"] = [3, 4, 4, 0, 7, 2, 2, 0, 1],
        ["Goes"] = [35, 16, 16, 6, 5, 5, 3, 3, 0],
        ["Kapelle"] = [4, 4, 2, 3, 0, 0, 2, 0, 1],
        ["Borsele"] = [5, 3, 4, 5, 1, 1, 3, 4, 1],
        ["Reimerswaal"] = [1, 8, 3, 6, 1, 5, 2, 3, 2],
        ["Terneuzen"] = [17, 10, 9, 25, 4, 5, 5, 7, 1],
        ["Hulst"] = [8, 6, 4, 0, 2, 1, 1, 1, 0],
        ["Sluis"] = [4, 7, 3, 0, 7, 1, 1, 1, 1],
        ["Schouwen-Duiveland"] = [6, 8, 6, 4, 7, 2, 3, 1, 2],
    };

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
        new("ankerplaats", "De Aventurijn (Demo)", "DEMO-ZLD-10", "Middelburg", MunicipalityConsentStatus.Granted, false, 4,
        [
            new("Groep 7", 7, 0, 20, 19, 0, 52), new("Groep 8", 8, 0, 20, 19, 1, 38),
        ]),
        new("duindoorn", "De Omnibus (Demo)", "DEMO-ZLD-11", "Vlissingen", MunicipalityConsentStatus.Granted, false, 3,
        [
            new("Groep 7", 7, 0, 22, 20, 1, 47), new("Groep 8", 8, 0, 22, 20, 1, 33),
        ]),
        new("wilgenhof", "De Wingerd (Demo)", "DEMO-ZLD-12", "Goes", MunicipalityConsentStatus.Granted, false, 3,
        [
            new("Groep 7", 7, 0, 23, 22, 0, 57), new("Groep 8", 8, 0, 23, 22, 1, 36),
        ]),
        new("brug", "De Steiger (Demo)", "DEMO-ZLD-13", "Terneuzen", MunicipalityConsentStatus.Granted, false, 2,
        [
            new("Groep 8", 8, 0, 36, 30, 4, 28),
        ]),
        new("leeuwerik", "De Leeuwerik (Demo)", "DEMO-ZLD-14", "Borsele", MunicipalityConsentStatus.Granted, false, 2,
        [
            new("Groep 8", 8, 0, 21, 20, 1, 40),
        ]),
        new("regenboog", "De Regenboog (Demo)", "DEMO-ZLD-15", "Borsele", MunicipalityConsentStatus.Granted, false, 1,
        [
            new("Groep 8", 8, 0, 16, 9, 5, 8),
        ]),
        new("zevensprong", "De Zevensprong (Demo)", "DEMO-ZLD-16", "Reimerswaal", MunicipalityConsentStatus.Granted, false, 3,
        [
            new("Groep 7", 7, 0, 12, 11, 0, 50), new("Groep 8", 8, 0, 13, 12, 1, 33),
            new("Groep 8", 8, 1, 24, 23, 0, 65),
        ]),
        new("parelmoer", "Parelmoer (Demo)", "DEMO-ZLD-17", "Reimerswaal", MunicipalityConsentStatus.Granted, false, 2,
        [
            new("Groep 8", 8, 0, 20, 18, 2, 21),
        ]),
        new("kirreweie", "De Kirreweie (Demo)", "DEMO-ZLD-18", "Schouwen-Duiveland", MunicipalityConsentStatus.Granted, false, 4,
        [
            new("Groep 7", 7, 0, 13, 13, 0, 66), new("Groep 8", 8, 0, 14, 13, 1, 45),
        ]),
        new("morgenster", "De Morgenster (Demo)", "DEMO-ZLD-19", "Schouwen-Duiveland", MunicipalityConsentStatus.Granted, false, 1,
        [
            new("Groep 8", 8, 0, 21, 6, 4, 3),
        ]),
        new("kustschool", "De Kustschool (Demo)", "DEMO-ZLD-20", "Sluis", MunicipalityConsentStatus.Granted, false, 2,
        [
            new("Groep 8", 8, 0, 28, 26, 1, 30),
        ]),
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
        new("sloegebied", "Industrie Sloegebied (demo)", "Borsele", WorkTypeLabels.Productie),
        new("fruit", "Fruitteelt Reimerswaal (demo)", "Reimerswaal", WorkTypeLabels.Tuinbouw),
        new("renesse", "Strandpaviljoen Renesse (demo)", "Schouwen-Duiveland", WorkTypeLabels.Horeca),
        new("cadzand", "Hotel Cadzand-Bad (demo)", "Sluis", WorkTypeLabels.Horeca),
    ];

    /// <summary>Local demo employer that takes a sector's vacancies in one gemeente instead of the Zeeland-wide one.</summary>
    private static readonly IReadOnlyDictionary<(string Gemeente, string Sector), string> LocalEmployer =
        new Dictionary<(string Gemeente, string Sector), string>
        {
            [("Borsele", WorkTypeLabels.Productie)] = "sloegebied",
            [("Reimerswaal", WorkTypeLabels.Tuinbouw)] = "fruit",
            [("Schouwen-Duiveland", WorkTypeLabels.Horeca)] = "renesse",
            [("Sluis", WorkTypeLabels.Horeca)] = "cadzand",
        };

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
        db.DemoMunicipalityScopeId = ProvinceId;
        await ClearLegacyGemeenteScopeAsync(db, cancellationToken);
        await RemoveLegacyRegionMunicipalityAsync(db, cancellationToken);
        await EnsureAccountsAsync(db, now, cancellationToken);
        var province = await EnsureProvinceAsync(db, now, cancellationToken);
        var regions = await EnsureMunicipalitiesAsync(db, now, cancellationToken);
        await EnsureSchoolsAsync(db, regions, now, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        var version = ExpectedSeedVersion(now);
        if (!force && province.DemoSeedVersion == version)
        {
            return true;
        }

        await PurgeDemoRecordsAsync(db, cancellationToken);
        var pupils = await SeedPupilsAsync(db, now, cancellationToken);
        var vacancies = await SeedVacanciesAsync(db, now, cancellationToken);
        var seekers = await SeedSeekersAsync(db, services, now, cancellationToken);
        var applications = await SeedApplicationsAsync(db, vacancies, seekers, now, cancellationToken);
        var snapshots = await SeedMatchSnapshotsAsync(db, services, seekers, logger, cancellationToken);

        province.DemoSeedVersion = version;
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Acceptatie province demo {Name} seeded: {Pupils} pupil codes, {Vacancies} vacancies, {Seekers} job seekers, {Applications} applications, {Snapshots} match snapshots.",
            ProvinceName,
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
        var goes = KernOf(LoginMunicipalityName);
        if (!await db.Companies.AnyAsync(c => c.Id == HrCompanyId, ct))
        {
            db.Companies.Add(new Company
            {
                Id = HrCompanyId,
                Name = "Gemeente Goes (demo)",
                KvkNumber = "99770001",
                KvkEstablishmentId = "99770001_zeeland_demo",
                Address = "Stadhuis, Goes",
                Type = CompanyType.Employer,
                Location = new GeoPoint(goes.Lat, goes.Lon),
                VerificationStatus = CompanyVerificationStatus.Verified,
                VerificationMethod = CompanyVerificationMethod.Manual,
                VerifiedAtUtc = now,
                VerificationUpdatedAtUtc = now,
            });
        }

        var hrCompany = (await db.Companies.FindAsync([HrCompanyId], ct))!;
        hrCompany.Name = "Gemeente Goes (demo)";
        hrCompany.Address = "Stadhuis, Goes";
        hrCompany.Location = new GeoPoint(goes.Lat, goes.Lon);

        for (var i = 0; i < Kernen.Count; i++)
        {
            var kern = Kernen[i];
            var id = GemeenteCompanyId(kern.Name);
            if (id == HrCompanyId || await db.Companies.AnyAsync(c => c.Id == id, ct))
            {
                continue;
            }

            db.Companies.Add(new Company
            {
                Id = id,
                Name = "Gemeente " + kern.Name + " (demo)",
                KvkNumber = "9977" + (i + 100).ToString("0000", CultureInfo.InvariantCulture),
                KvkEstablishmentId = "zeeland_demo_gemeente_" + kern.Name.ToLowerInvariant(),
                Address = "Stadhuis, " + kern.Name,
                Type = CompanyType.Employer,
                Location = new GeoPoint(kern.Lat, kern.Lon),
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
            FullName = "HR Gemeente Goes (demo)",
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
        await DemoUsersSeeder.EnsureDemoLoginAsync(db, new User
        {
            Id = ProvinceUserId,
            Email = ProvinceLoginEmail,
            FullName = "Demo Provincie Zeeland",
            Role = UserRole.Province,
            IsActive = true,
        });
        await db.SaveChangesAsync(ct);
        await DemoUsersSeeder.EnsureDemoMembershipAsync(db, HrUserId, HrCompanyId);
    }

    /// <summary>The earlier single demo gemeente "Regio Zeeland" (same id as the province) is replaced by the province.</summary>
    private static async Task RemoveLegacyRegionMunicipalityAsync(JobsyDbContext db, CancellationToken ct)
    {
        var legacy = await db.Municipalities.FirstOrDefaultAsync(m => m.Id == ProvinceId, ct);
        if (legacy is null)
        {
            return;
        }

        db.MunicipalitySchoolConsentEvents.RemoveRange(
            await db.MunicipalitySchoolConsentEvents.Where(e => e.MunicipalityId == ProvinceId).ToListAsync(ct));
        db.MunicipalitySchoolLinks.RemoveRange(
            await db.MunicipalitySchoolLinks.Where(l => l.MunicipalityId == ProvinceId).ToListAsync(ct));
        var regions = await db.MunicipalityRegions.Include(r => r.Places).Where(r => r.MunicipalityId == ProvinceId).ToListAsync(ct);
        db.MunicipalityRegionPlaces.RemoveRange(regions.SelectMany(r => r.Places));
        db.MunicipalityRegions.RemoveRange(regions);
        foreach (var user in await db.Users.IgnoreQueryFilters().Where(u => u.MunicipalityId == ProvinceId).ToListAsync(ct))
        {
            user.MunicipalityId = null;
        }

        db.Municipalities.Remove(legacy);
        await db.SaveChangesAsync(ct);
    }

    private static async Task<Province> EnsureProvinceAsync(JobsyDbContext db, DateTime now, CancellationToken ct)
    {
        var province = await db.Provinces.FirstOrDefaultAsync(p => p.Id == ProvinceId, ct);
        if (province is null)
        {
            province = new Province { Id = ProvinceId, CreatedAtUtc = now };
            db.Provinces.Add(province);
        }

        province.Name = ProvinceName;
        province.IsActive = true;
        province.MunicipalityNamesJson = JsonSerializer.Serialize(Kernen.Select(k => k.Name).Concat(NotConnected));
        var user = await db.Users.FirstAsync(u => u.Email == ProvinceLoginEmail, ct);
        user.ProvinceId = ProvinceId;
        user.MunicipalityId = null;
        user.CompanyId = null;
        return province;
    }

    /// <summary>One demo gemeente per kern, each with one region and one kern, linked to the province.</summary>
    private static async Task<Dictionary<string, MunicipalityRegion>> EnsureMunicipalitiesAsync(JobsyDbContext db, DateTime now, CancellationToken ct)
    {
        var regions = new Dictionary<string, MunicipalityRegion>(StringComparer.Ordinal);
        foreach (var kern in Kernen)
        {
            var id = GemeenteId(kern.Name);
            var municipality = await db.Municipalities.FirstOrDefaultAsync(m => m.Id == id, ct);
            if (municipality is null)
            {
                municipality = new Municipality { Id = id, CreatedAtUtc = now };
                db.Municipalities.Add(municipality);
            }

            municipality.Name = kern.Name;
            municipality.ProvinceId = ProvinceId;
            municipality.CompanyId = GemeenteCompanyId(kern.Name);
            municipality.HrContactEmail = kern.Name == LoginMunicipalityName ? HrEmail : null;
            municipality.ContactFunction = ContactFunctions[kern.Name];
            municipality.CenterLocation = new GeoPoint(kern.Lat, kern.Lon);
            municipality.KernMaxDistanceKm = 3;
            municipality.IsActive = true;
            municipality.OpportunityDreamJobKeysJson = JsonSerializer.Serialize(OpportunityKeys);

            var regionId = Id("gm-region:" + kern.Name);
            var region = await db.MunicipalityRegions.Include(x => x.Places).FirstOrDefaultAsync(x => x.Id == regionId, ct);
            if (region is null)
            {
                region = new MunicipalityRegion { Id = regionId, MunicipalityId = id };
                db.MunicipalityRegions.Add(region);
            }

            region.Name = kern.Name;
            region.SortOrder = 0;
            var place = region.Places.FirstOrDefault(p => p.PlaceName == kern.Name);
            if (place is null)
            {
                place = new MunicipalityRegionPlace { RegionId = regionId, PlaceName = kern.Name };
                region.Places.Add(place);
            }

            place.Latitude = kern.Lat;
            place.Longitude = kern.Lon;
            regions[kern.Name] = region;
        }

        var user = await db.Users.FirstAsync(u => u.Email == LoginEmail, ct);
        user.MunicipalityId = GemeenteId(LoginMunicipalityName);
        user.CompanyId = null;
        await db.SaveChangesAsync(ct);
        return regions;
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
            school.DemoMunicipalityId = ProvinceId;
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

            var gemeenteId = GemeenteId(kern.Name);
            var link = await db.MunicipalitySchoolLinks.FirstOrDefaultAsync(l => l.MunicipalityId == gemeenteId && l.SchoolId == schoolId, ct);
            if (link is null)
            {
                link = new MunicipalitySchoolLink
                {
                    MunicipalityId = gemeenteId,
                    SchoolId = schoolId,
                    LinkedAtUtc = now.AddMonths(-5),
                    InvitedAtUtc = now.AddMonths(-5),
                };
                db.MunicipalitySchoolLinks.Add(link);
            }

            link.RegionId = regions[kern.Name].Id;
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
                    MunicipalityId = gemeenteId,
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
        var m = ProvinceId;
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
