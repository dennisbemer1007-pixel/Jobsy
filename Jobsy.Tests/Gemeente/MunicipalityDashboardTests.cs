using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Gemeente;
using Jobsy.Infrastructure.Ops;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Jobsy.Tests.Gemeente;

/// <summary>
/// Dashboard rules checked against a test gemeente with three regions laid over the Zeeland demo records
/// (fictional data), so region filters and tiles have something to work with.
/// </summary>
public sealed class MunicipalityDashboardTests
{
    internal static readonly DateTime Now = new(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc);
    internal static readonly Guid RegionGemeenteId = AcceptatieGemeenteZeelandDemoEnsurer.Id("test:regio-zeeland");
    private const string RegionGemeenteName = "Regio Zeeland (test)";

    [Theory]
    [InlineData(MunicipalityCatalog.TabSamenhang)]
    [InlineData(MunicipalityCatalog.TabScholen)]
    [InlineData(MunicipalityCatalog.TabWerkzoekenden)]
    [InlineData(MunicipalityCatalog.TabCompetenties)]
    [InlineData(MunicipalityCatalog.TabVacatures)]
    public async Task Every_tab_has_figures_for_the_demo_area(string tab)
    {
        await using var db = await SeededRegionAsync();
        var dto = await Dashboard(db, tab);

        Assert.Equal(RegionGemeenteName, dto.MunicipalityName);
        Assert.Equal(tab, dto.Tab);
        Assert.Equal(17, dto.SharingSchools);
        Assert.Equal(20, dto.LinkedSchools);
        Assert.False(dto.Badges.JobSeekers.IsHidden);
        Assert.False(dto.Badges.OpenVacancies.IsHidden);
        switch (tab)
        {
            case MunicipalityCatalog.TabSamenhang:
                Assert.NotNull(dto.Samenhang);
                Assert.Equal(4, dto.Samenhang.RegionTiles.Count);
                Assert.NotEmpty(dto.Samenhang.Barriers.Rows);
                break;
            case MunicipalityCatalog.TabScholen:
                Assert.NotNull(dto.Scholen);
                Assert.False(dto.Scholen.Completed.IsHidden);
                Assert.NotEmpty(dto.Scholen.DreamJobs);
                Assert.True(dto.Scholen.OpportunityConfigured);
                break;
            case MunicipalityCatalog.TabWerkzoekenden:
                Assert.NotNull(dto.Werkzoekenden);
                Assert.NotEmpty(dto.Werkzoekenden.Funnel);
                Assert.False(dto.Werkzoekenden.Funnel[0].Count.IsHidden);
                break;
            case MunicipalityCatalog.TabCompetenties:
                Assert.NotNull(dto.Competenties);
                Assert.False(dto.Competenties.PupilsScored.IsHidden);
                Assert.False(dto.Competenties.JobSeekersTested.IsHidden);
                break;
            default:
                Assert.NotNull(dto.Vacatures);
                Assert.Contains(dto.Vacatures.Kinds, k => !k.Open.IsHidden);
                break;
        }
    }

    [Fact]
    public async Task School_without_consent_counts_nowhere()
    {
        await using var db = await SeededRegionAsync();
        var before = await Dashboard(db, MunicipalityCatalog.TabScholen);

        var declined = AcceptatieGemeenteZeelandDemoEnsurer.Id("school:vloedlijn");
        db.SchoolYearAggregates.Add(new SchoolYearAggregate
        {
            Id = Guid.NewGuid(),
            SchoolId = declined,
            SchoolYearStart = 2026,
            QuestionSet = PupilQuestionSet.Groep78,
            PupilCount = 400,
            CompletedCount = 300,
            CompletedPerMonthJson = """{"2026-10":300}""",
            DreamJobCountsJson = """{"astronaut":300}""",
        });
        await db.SaveChangesAsync();

        var after = await Dashboard(db, MunicipalityCatalog.TabScholen);
        Assert.Equal(before.Scholen!.Completed, after.Scholen!.Completed);
        Assert.Equal(before.Scholen.Reach.CodesIssued, after.Scholen.Reach.CodesIssued);
        Assert.DoesNotContain(after.Scholen.DreamJobs, d => d.Label.Contains("Astronaut", StringComparison.OrdinalIgnoreCase));
        var row = Assert.Single(after.Scholen.Schools, s => s.Name == "Het Vlot (Demo)");
        Assert.Null(row.Completed);
    }

    [Fact]
    public async Task Withdrawn_consent_takes_effect_immediately()
    {
        await using var db = await SeededRegionAsync();
        var before = await Dashboard(db, MunicipalityCatalog.TabScholen);

        var schoolId = AcceptatieGemeenteZeelandDemoEnsurer.Id("school:dijkwacht");
        var link = await db.MunicipalitySchoolLinks.SingleAsync(l => l.SchoolId == schoolId && l.MunicipalityId == RegionGemeenteId);
        link.ConsentStatus = MunicipalityConsentStatus.Withdrawn;
        link.ShareStatisticsWithMunicipality = false;
        await db.SaveChangesAsync();

        var after = await Dashboard(db, MunicipalityCatalog.TabScholen);
        Assert.Equal(16, after.SharingSchools);
        Assert.True(after.Scholen!.Completed.Value < before.Scholen!.Completed.Value);
    }

    [Fact]
    public async Task Tests_are_never_summed_across_sets()
    {
        await using var db = await SeededRegionAsync();
        var before = await Dashboard(db, MunicipalityCatalog.TabScholen);

        db.SchoolYearAggregates.Add(new SchoolYearAggregate
        {
            Id = Guid.NewGuid(),
            SchoolId = AcceptatieGemeenteZeelandDemoEnsurer.Id("school:scheldewind"),
            SchoolYearStart = 2026,
            QuestionSet = PupilQuestionSet.MboHbo,
            PupilCount = 90,
            CompletedCount = 80,
            CompletedPerMonthJson = """{"2026-10":80}""",
        });
        await db.SaveChangesAsync();

        var g78 = await Dashboard(db, MunicipalityCatalog.TabScholen);
        Assert.Equal(before.Scholen!.Completed, g78.Scholen!.Completed);

        var mbo = await Dashboard(db, MunicipalityCatalog.TabScholen, test: MunicipalityCatalog.TestMboHbo);
        Assert.Equal(80, mbo.Scholen!.Completed.Value);
    }

    [Fact]
    public async Task Region_with_one_sharing_school_hides_pupil_figures()
    {
        await using var db = await SeededRegionAsync();
        foreach (var key in new[] { "zeester", "brug", "kustschool" })
        {
            var school = AcceptatieGemeenteZeelandDemoEnsurer.Id("school:" + key);
            var link = await db.MunicipalitySchoolLinks.SingleAsync(l => l.SchoolId == school && l.MunicipalityId == RegionGemeenteId);
            link.ConsentStatus = MunicipalityConsentStatus.Withdrawn;
        }

        await db.SaveChangesAsync();

        var regionId = AcceptatieGemeenteZeelandDemoEnsurer.Id("region:Zeeuws-Vlaanderen");
        var dto = await Dashboard(db, MunicipalityCatalog.TabScholen, region: regionId);

        Assert.True(dto.Scholen!.Completed.IsHidden);
        Assert.Empty(dto.Scholen.DreamJobs);

        var tiles = (await Dashboard(db, MunicipalityCatalog.TabSamenhang)).Samenhang!.RegionTiles;
        var zv = Assert.Single(tiles, t => t.Name == "Zeeuws-Vlaanderen");
        Assert.True(zv.SchoolsHidden);
        Assert.True(zv.Pupils.IsHidden);
    }

    [Fact]
    public async Task Region_filter_limits_job_seekers_to_its_kernen()
    {
        await using var db = await SeededRegionAsync();
        var all = await Dashboard(db, MunicipalityCatalog.TabWerkzoekenden);
        var walcheren = await Dashboard(db, MunicipalityCatalog.TabWerkzoekenden, region: AcceptatieGemeenteZeelandDemoEnsurer.Id("region:Walcheren"));

        Assert.True(walcheren.Badges.JobSeekers.Value < all.Badges.JobSeekers.Value);
        Assert.Contains(walcheren.Filters.Chips, c => c.Contains("Walcheren", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Another_municipality_sees_nothing_of_regio_zeeland()
    {
        await using var db = await SeededRegionAsync();
        var otherCompany = new Company
        {
            Id = Guid.NewGuid(),
            Name = "Gemeente Elders",
            KvkNumber = "11223344",
            Type = CompanyType.Employer,
            Location = new GeoPoint(53.2, 6.56),
            VerificationStatus = CompanyVerificationStatus.Verified,
        };
        var other = new Municipality { Id = Guid.NewGuid(), Name = "Gemeente Elders", CompanyId = otherCompany.Id, IsActive = true };
        var regionId = Guid.NewGuid();
        db.Companies.Add(otherCompany);
        db.Municipalities.Add(other);
        db.MunicipalityRegions.Add(new MunicipalityRegion
        {
            Id = regionId,
            MunicipalityId = other.Id,
            Name = "Stad",
            Places = [new MunicipalityRegionPlace { RegionId = regionId, PlaceName = "Groningen", Latitude = 53.2194, Longitude = 6.5665 }],
        });
        db.MunicipalitySchoolLinks.Add(new MunicipalitySchoolLink
        {
            MunicipalityId = other.Id,
            SchoolId = AcceptatieGemeenteZeelandDemoEnsurer.Id("school:scheldewind"),
            ConsentStatus = MunicipalityConsentStatus.Pending,
        });
        await db.SaveChangesAsync();

        var dto = await new MunicipalityDashboardService(db, new FixedClock(Now))
            .GetDashboardAsync(other.Id, Query(MunicipalityCatalog.TabScholen));

        Assert.Equal(0, dto.SharingSchools);
        Assert.True(dto.Scholen!.Completed.IsHidden);
        Assert.True(dto.Badges.JobSeekers.IsHidden);
        Assert.True(dto.Badges.OpenVacancies.IsHidden);

        var zeeland = await Dashboard(db, MunicipalityCatalog.TabScholen);
        Assert.Equal(17, zeeland.SharingSchools);
    }

    [Fact]
    public async Task Small_numbers_are_suppressed()
    {
        Assert.True(MunicipalityPrivacy.Count(4).IsHidden);
        Assert.Equal(5, MunicipalityPrivacy.Count(5).Value);
        Assert.True(MunicipalityPrivacy.Percent(4, 100).IsHidden);
        Assert.True(MunicipalityPrivacy.Percent(4, 4).IsHidden);
        Assert.Equal(50, MunicipalityPrivacy.Percent(5, 10).Value);
        Assert.Null(MunicipalityPrivacy.Delta(12, 3));
        Assert.Null(MunicipalityPrivacy.Sparkline([8, 4, 9]));
        Assert.False(MunicipalityPrivacy.RegionVisible(1));
        Assert.True(MunicipalityPrivacy.RegionVisible(2));

        await using var db = await SeededRegionAsync();
        var dto = await Dashboard(db, MunicipalityCatalog.TabSamenhang);
        foreach (var row in dto.Samenhang!.Barriers.Rows)
        {
            Assert.True(row.Count.IsHidden || row.Count.Value >= MunicipalityPrivacy.MinCount);
        }
    }

    [Fact]
    public async Task Dashboard_payload_contains_no_personal_data()
    {
        await using var db = await SeededRegionAsync();
        foreach (var (tab, _) in MunicipalityCatalog.Tabs)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(await Dashboard(db, tab));
            Assert.DoesNotContain("@jobsy.local", json, StringComparison.Ordinal);
            Assert.DoesNotContain("Werkzoekende Zeeland", json, StringComparison.Ordinal);
            Assert.DoesNotContain("Directie ", json, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task Sector_and_kind_filters_narrow_the_vacancy_tab()
    {
        await using var db = await SeededRegionAsync();
        var all = await Dashboard(db, MunicipalityCatalog.TabVacatures);
        var zorg = await Dashboard(db, MunicipalityCatalog.TabVacatures, sector: "Zorg");

        Assert.All(zorg.Vacatures!.Sectors, s => Assert.Equal("Zorg", s.Sector));
        Assert.True(all.Vacatures!.Sectors.Count > 1);
        Assert.Equal("Zorg", zorg.Filters.Sector);
    }

    [Fact]
    public async Task Unknown_tab_falls_back_to_samenhang()
    {
        await using var db = await SeededRegionAsync();
        var dto = await Dashboard(db, "bestaat-niet");
        Assert.Equal(MunicipalityCatalog.TabSamenhang, dto.Tab);
    }

    internal static async Task<JobsyDbContext> SeededAsync()
    {
        var db = new JobsyDbContext(new DbContextOptionsBuilder<JobsyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options);
        Assert.True(await AcceptatieGemeenteZeelandDemoEnsurer.TryEnsureAsync(db, AcceptatieConfig(), NullLogger.Instance, Now));
        db.ChangeTracker.Clear();
        return db;
    }

    /// <summary>The demo plus one test gemeente covering all seven kernen in the three Zeeland regions.</summary>
    internal static async Task<JobsyDbContext> SeededRegionAsync()
    {
        var db = await SeededAsync();
        var goes = await db.Municipalities.AsNoTracking().SingleAsync(m => m.Id == AcceptatieGemeenteZeelandDemoEnsurer.GemeenteId("Goes"));
        db.Municipalities.Add(new Municipality
        {
            Id = RegionGemeenteId,
            Name = RegionGemeenteName,
            CompanyId = goes.CompanyId,
            ProvinceId = goes.ProvinceId,
            HrContactEmail = goes.HrContactEmail,
            OpportunityDreamJobKeysJson = goes.OpportunityDreamJobKeysJson,
            IsActive = true,
        });
        var regions = new Dictionary<string, Guid>(StringComparer.Ordinal);
        var order = 0;
        foreach (var group in AcceptatieGemeenteZeelandDemoEnsurer.Kernen.GroupBy(k => k.Region))
        {
            var regionId = AcceptatieGemeenteZeelandDemoEnsurer.Id("region:" + group.Key);
            db.MunicipalityRegions.Add(new MunicipalityRegion
            {
                Id = regionId,
                MunicipalityId = RegionGemeenteId,
                Name = group.Key,
                SortOrder = order++,
                Places = group.Select(k => new MunicipalityRegionPlace { RegionId = regionId, PlaceName = k.Name, Latitude = k.Lat, Longitude = k.Lon }).ToList(),
            });
            foreach (var kern in group)
            {
                regions[kern.Name] = regionId;
            }
        }

        foreach (var link in await db.MunicipalitySchoolLinks.AsNoTracking().ToListAsync())
        {
            db.MunicipalitySchoolLinks.Add(new MunicipalitySchoolLink
            {
                MunicipalityId = RegionGemeenteId,
                SchoolId = link.SchoolId,
                ShareStatisticsWithMunicipality = link.ShareStatisticsWithMunicipality,
                ConsentStatus = link.ConsentStatus,
                ConsentDecidedAtUtc = link.ConsentDecidedAtUtc,
                ConsentDecidedByUserId = link.ConsentDecidedByUserId,
                ConsentTextVersion = link.ConsentTextVersion,
                SchoolKindLabel = link.SchoolKindLabel,
                RegionId = link.PlaceName is { } place && regions.TryGetValue(place, out var r) ? r : null,
                PlaceName = link.PlaceName,
                LinkedAtUtc = link.LinkedAtUtc,
            });
        }

        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        return db;
    }

    internal static IConfiguration AcceptatieConfig()
        => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Lobsy:DeploymentEnvironment"] = "Acceptatie" })
            .Build();

    private static MunicipalityDashboardQuery Query(string tab, Guid? region = null, string? test = null, string? sector = null)
        => new(tab, region, null, null, null, null, null, test, null, sector);

    private static Task<MunicipalityDashboardDto> Dashboard(JobsyDbContext db, string tab, Guid? region = null, string? test = null, string? sector = null)
        => new MunicipalityDashboardService(db, new FixedClock(Now))
            .GetDashboardAsync(RegionGemeenteId, Query(tab, region, test, sector));

    internal sealed class FixedClock(DateTime utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(utcNow, TimeSpan.Zero);
    }
}
