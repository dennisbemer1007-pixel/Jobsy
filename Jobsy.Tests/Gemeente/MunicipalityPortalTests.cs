using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Scholen;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Jobsy.Core.Features;
using Jobsy.Infrastructure.Gemeente;
using Jobsy.Core.Options;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Jobsy.Tests.Gemeente;

public sealed class MunicipalityPortalTests
{
    [Fact]
    public void Municipality_role_is_not_treated_as_employer_side_only()
    {
        var user = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(
        [
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, JobsyRoles.Municipality)
        ],
        "test"));

        Assert.False(FeatureRoutes.IsEmployerSideOnly(user));
    }
    [Fact]
    public async Task Dashboard_masks_school_without_consent()
    {
        await using var db = CreateDb();
        var (municipalityId, _) = await SeedMunicipalityAsync(db, shareStats: false);
        var service = new MunicipalityDashboardService(db);

        var dto = await service.GetDashboardAsync(
            municipalityId,
            MunicipalityAudience.Pupils,
            regioId: null,
            schoolId: null,
            kern: null,
            group: null,
            period: null,
            periodFrom: null,
            periodTo: null);

        Assert.Single(dto.Schools);
        Assert.Equal(MunicipalitySchoolParticipationStatus.NoConsent, dto.Schools[0].Status);
        Assert.Null(dto.Schools[0].Completed);
    }

    [Fact]
    public async Task Scope_rejects_user_without_municipality()
    {
        await using var db = CreateDb();
        var userId = Guid.NewGuid();
        db.Users.Add(new User
        {
            Id = userId,
            Email = "x@test.local",
            FullName = "X",
            Role = UserRole.Municipality,
            IsActive = true
        });
        await db.SaveChangesAsync();

        var scope = new MunicipalityScopeService(db);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            scope.RequireMunicipalityIdForUserAsync(userId));
    }

    [Fact]
    public async Task Dashboard_masks_school_when_completed_below_anonymity_threshold()
    {
        await using var db = CreateDb();
        var (municipalityId, _) = await SeedMunicipalityAsync(db, shareStats: true, completedCount: 3);
        var service = new MunicipalityDashboardService(db);

        var dto = await service.GetDashboardAsync(
            municipalityId,
            MunicipalityAudience.Pupils,
            regioId: null,
            schoolId: null,
            kern: null,
            group: null,
            period: null,
            periodFrom: null,
            periodTo: null);

        Assert.Equal(MunicipalitySchoolParticipationStatus.TooSmall, dto.Schools[0].Status);
        Assert.Null(dto.Schools[0].Completed);
    }

    [Fact]
    public async Task Save_vacancy_is_scoped_to_municipality_company()
    {
        await using var db = CreateDb();
        var categoryId = Guid.NewGuid();
        db.VacancyCategories.Add(new VacancyCategory
        {
            Id = categoryId,
            Slug = "gemeente-test",
            Name = "Gemeente test",
            ColorHex = "#223344",
            PublishCostTokens = 0,
            HighlightAvailable = false,
            PushBomAvailable = false,
            PlacementKind = VacancyKind.Regular,
            SortOrder = 1,
            IsActive = true
        });
        var (municipalityId, _) = await SeedMunicipalityAsync(db, shareStats: true);
        var municipality = await db.Municipalities.SingleAsync(m => m.Id == municipalityId);
        var actorId = Guid.NewGuid();
        var service = new MunicipalityVacancyService(
            db,
            new VacancyProductService(
                db,
                new TokenLedgerService(db),
                new SalesCommercialService(db, new TokenLedgerService(db)),
                new VacancyCategoryService(db),
                new PushNotificationServiceStub(db, NullLogger<PushNotificationServiceStub>.Instance),
                new EmailServiceStub(db, NullLogger<EmailServiceStub>.Instance),
                CreateFeatures(db),
                new MockRoutingService(),
                new UserNotificationService(db),
                new CandidateActionTokenService(db),
                NullLogger<VacancyProductService>.Instance),
            new VacancyCategoryService(db));

        var id = await service.SaveVacancyAsync(
            municipalityId,
            actorId,
            new MunicipalityVacancyDraftRequest(
                Id: null,
                Title: "Baliemedewerker",
                Description: "Je helpt bezoekers aan de balie.",
                Kind: "regulier",
                Sector: "Gemeentehuis",
                Place: "Naaldwijk",
                HoursPerWeek: 32,
                StartDate: DateOnly.FromDateTime(DateTime.UtcNow),
                SuitableFor65Plus: false,
                RecruitsAbroad: false,
                Publish: false));

        var vacancy = await db.Vacancies.SingleAsync(v => v.Id == id);
        Assert.Equal(municipality.CompanyId, vacancy.CompanyId);
        Assert.Equal(VacancyStatus.Draft, vacancy.Status);

        var otherCompany = Guid.NewGuid();
        db.Companies.Add(new Company
        {
            Id = otherCompany,
            Name = "Anders",
            KvkNumber = "99887766",
            Type = CompanyType.Employer,
            Location = new GeoPoint(52, 4),
            VerificationStatus = CompanyVerificationStatus.Verified
        });
        await db.SaveChangesAsync();
        vacancy.CompanyId = otherCompany;
        await db.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.SaveVacancyAsync(
                municipalityId,
                actorId,
                new MunicipalityVacancyDraftRequest(
                    id,
                    "Titel",
                    "Omschrijving",
                    "regulier",
                    "Sector",
                    "Plaats",
                    20,
                    null,
                    false,
                    false,
                    Publish: false)));
    }

    [Fact]
    public async Task Dashboard_period_note_explains_rolling_leerling_scope()
    {
        await using var db = CreateDb();
        var (municipalityId, _) = await SeedMunicipalityAsync(db, shareStats: true);
        var service = new MunicipalityDashboardService(db);

        var dto = await service.GetDashboardAsync(
            municipalityId,
            MunicipalityAudience.Pupils,
            regioId: null,
            schoolId: null,
            kern: null,
            group: null,
            period: "afgelopen-3-maanden",
            periodFrom: null,
            periodTo: null);

        Assert.Equal("Afgelopen 3 maanden", dto.PeriodLabel);
        Assert.Contains("Leerlingcijfers tellen tests afgerond", dto.PupilPeriodScopeNote ?? string.Empty, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Dashboard_regio_filter_limits_visible_schools()
    {
        await using var db = CreateDb();
        var (municipalityId, _) = await SeedMunicipalityAsync(db, shareStats: true);
        var schoolOostId = Guid.NewGuid();
        db.Schools.Add(new School
        {
            Id = schoolOostId,
            Name = "Oostschool",
            City = "De Lier",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = Guid.NewGuid()
        });
        db.MunicipalitySchoolLinks.Add(new MunicipalitySchoolLink
        {
            MunicipalityId = municipalityId,
            SchoolId = schoolOostId,
            ShareStatisticsWithMunicipality = true
        });
        var regioWestId = Guid.NewGuid();
        db.MunicipalityRegions.Add(new MunicipalityRegion
        {
            Id = regioWestId,
            MunicipalityId = municipalityId,
            Name = "West",
            SortOrder = 1,
            Places = [new MunicipalityRegionPlace { RegionId = regioWestId, PlaceName = "Naaldwijk" }]
        });
        var year = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow));
        db.SchoolClassAggregates.Add(new SchoolClassAggregate
        {
            Id = Guid.NewGuid(),
            SchoolId = schoolOostId,
            SchoolYearStart = year,
            ClassLabel = "8A",
            Level = SchoolLevel.Groep78,
            QuestionSet = PupilQuestionSet.Groep78,
            Year = 8,
            PupilCount = 25,
            CompletedCount = 20,
            DreamJobCountsJson = "{}",
            CompetenceBandCountsJson = "{}"
        });
        await db.SaveChangesAsync();

        var service = new MunicipalityDashboardService(db);
        var filtered = await service.GetDashboardAsync(
            municipalityId,
            MunicipalityAudience.Pupils,
            regioId: regioWestId.ToString(),
            schoolId: null,
            kern: null,
            group: null,
            period: null,
            periodFrom: null,
            periodTo: null);

        Assert.Single(filtered.Schools);
        Assert.Equal("Testschool", filtered.Schools[0].SchoolName);
    }

    [Fact]
    public async Task Two_municipalities_do_not_share_school_links()
    {
        await using var db = CreateDb();
        var (m1, schoolId) = await SeedMunicipalityAsync(db, shareStats: true);
        var company2 = new Company
        {
            Id = Guid.NewGuid(),
            Name = "Gemeente B",
            KvkNumber = "11223344",
            Type = CompanyType.Employer,
            Location = new GeoPoint(52.0, 4.5),
            VerificationStatus = CompanyVerificationStatus.Verified
        };
        var m2 = new Municipality
        {
            Id = Guid.NewGuid(),
            Name = "Gemeente B",
            CompanyId = company2.Id,
            IsActive = true
        };
        db.Companies.Add(company2);
        db.Municipalities.Add(m2);
        db.MunicipalitySchoolLinks.Add(new MunicipalitySchoolLink
        {
            MunicipalityId = m2.Id,
            SchoolId = schoolId,
            ShareStatisticsWithMunicipality = false
        });
        await db.SaveChangesAsync();

        var service = new MunicipalityDashboardService(db);
        var a = await service.GetDashboardAsync(m1, MunicipalityAudience.Pupils, null, null, null, null, null, null, null);
        var b = await service.GetDashboardAsync(m2.Id, MunicipalityAudience.Pupils, null, null, null, null, null, null, null);
        Assert.Equal(MunicipalitySchoolParticipationStatus.Visible, a.Schools[0].Status);
        Assert.Equal(MunicipalitySchoolParticipationStatus.NoConsent, b.Schools[0].Status);
    }

    private static JobsyDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new JobsyDbContext(options);
    }

    private static async Task<(Guid MunicipalityId, Guid SchoolId)> SeedMunicipalityAsync(
        JobsyDbContext db,
        bool shareStats,
        int completedCount = 20)
    {
        var companyId = Guid.NewGuid();
        var schoolId = Guid.NewGuid();
        var municipalityId = Guid.NewGuid();
        db.Companies.Add(new Company
        {
            Id = companyId,
            Name = "Gemeente Test",
            KvkNumber = "12345678",
            Type = CompanyType.Employer,
            Location = new GeoPoint(51.99, 4.21),
            VerificationStatus = CompanyVerificationStatus.Verified
        });
        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "Testschool",
            City = "Naaldwijk",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = Guid.NewGuid()
        });
        db.Municipalities.Add(new Municipality
        {
            Id = municipalityId,
            Name = "Gemeente Test",
            CompanyId = companyId,
            IsActive = true
        });
        db.MunicipalitySchoolLinks.Add(new MunicipalitySchoolLink
        {
            MunicipalityId = municipalityId,
            SchoolId = schoolId,
            ShareStatisticsWithMunicipality = shareStats
        });
        var year = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow));
        db.SchoolClassAggregates.Add(new SchoolClassAggregate
        {
            Id = Guid.NewGuid(),
            SchoolId = schoolId,
            SchoolYearStart = year,
            ClassLabel = "8B",
            Level = SchoolLevel.Groep78,
            QuestionSet = PupilQuestionSet.Groep78,
            Year = 8,
            PupilCount = 30,
            CompletedCount = completedCount,
            DreamJobCountsJson = "{}",
            CompetenceBandCountsJson = "{}"
        });
        await db.SaveChangesAsync();
        return (municipalityId, schoolId);
    }

    private static PlatformFeatureService CreateFeatures(JobsyDbContext db)
        => new(
            db,
            Options.Create(new JobsyFeatureOptions()),
            new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["PublicWebBaseUrl"] = "http://localhost:5201"
                })
                .Build());
}
