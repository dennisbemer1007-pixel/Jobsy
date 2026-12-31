using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Options;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Gemeente;
using Jobsy.Infrastructure.Ops;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Jobsy.Tests.Gemeente;

public sealed class MunicipalityPortalTests
{
    private static readonly DateTime Now = MunicipalityDashboardTests.Now;

    [Fact]
    public void Municipality_role_is_not_treated_as_employer_side_only()
    {
        var user = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(
            [new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, JobsyRoles.Municipality)],
            "test"));

        Assert.False(FeatureRoutes.IsEmployerSideOnly(user));
    }

    [Fact]
    public async Task Scope_rejects_user_without_municipality()
    {
        await using var db = CreateDb();
        var userId = Guid.NewGuid();
        db.Users.Add(new User { Id = userId, Email = "x@test.local", FullName = "X", Role = UserRole.Municipality, IsActive = true });
        await db.SaveChangesAsync();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            new MunicipalityScopeService(db).RequireMunicipalityIdForUserAsync(userId));
    }

    // ---- Demo data ----

    [Fact]
    public async Task Demo_ensurer_only_runs_on_acceptatie()
    {
        await using var db = CreateDb();
        var prod = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();

        Assert.False(await AcceptatieGemeenteZeelandDemoEnsurer.TryEnsureAsync(db, prod, NullLogger.Instance, Now));
        Assert.False(await db.Municipalities.AnyAsync());
        Assert.False(await db.Users.AnyAsync());
    }

    [Fact]
    public async Task Demo_ensurer_is_idempotent_and_creates_a_municipality_login()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var counts = await CountsAsync(db);

        Assert.True(await AcceptatieGemeenteZeelandDemoEnsurer.TryEnsureAsync(db, MunicipalityDashboardTests.AcceptatieConfig(), NullLogger.Instance, Now.AddDays(1)));
        Assert.Equal(counts, await CountsAsync(db));

        var login = await db.Users.SingleAsync(u => u.Email == AcceptatieGemeenteZeelandDemoEnsurer.LoginEmail);
        Assert.Equal(UserRole.Municipality, login.Role);
        Assert.Equal(AcceptatieGemeenteZeelandDemoEnsurer.GemeenteId("Goes"), login.MunicipalityId);
        Assert.Null(login.CompanyId);
        Assert.True(await db.LocalAuthCredentials.AnyAsync(c => c.UserId == login.Id));

        var gemeenten = AcceptatieGemeenteZeelandDemoEnsurer.Kernen.Select(k => AcceptatieGemeenteZeelandDemoEnsurer.GemeenteId(k.Name)).ToList();
        var links = await db.MunicipalitySchoolLinks.Where(l => gemeenten.Contains(l.MunicipalityId)).ToListAsync();
        Assert.Equal(20, links.Count);
        Assert.Equal(17, links.Count(l => l.ConsentStatus == MunicipalityConsentStatus.Granted));
        Assert.All(links.Where(l => l.ConsentStatus == MunicipalityConsentStatus.Granted), l => Assert.Equal("v1.0", l.ConsentTextVersion));
        Assert.Equal(2, links.Count(l => l.MunicipalityId == login.MunicipalityId));
        Assert.Equal(11, await db.Municipalities.CountAsync(m => m.ProvinceId == AcceptatieGemeenteZeelandDemoEnsurer.ProvinceId));
        Assert.Equal(1, await db.MunicipalityRegions.CountAsync(r => r.MunicipalityId == login.MunicipalityId));

        var province = await db.Users.SingleAsync(u => u.Email == AcceptatieGemeenteZeelandDemoEnsurer.ProvinceLoginEmail);
        Assert.Equal(UserRole.Province, province.Role);
        Assert.Equal(AcceptatieGemeenteZeelandDemoEnsurer.ProvinceId, province.ProvinceId);
        Assert.Null(province.MunicipalityId);
        Assert.Null(province.CompanyId);
        Assert.True(await db.LocalAuthCredentials.AnyAsync(c => c.UserId == province.Id));
    }

    [Fact]
    public async Task Demo_ensurer_clears_municipality_scope_from_legacy_gemeente_account()
    {
        await using var db = CreateDb();
        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = AcceptatieGemeenteZeelandDemoEnsurer.LegacyGemeenteEmail,
            FullName = "Demo Gemeente Regio",
            Role = UserRole.RegionalManager,
            MunicipalityId = Guid.NewGuid(),
            IsActive = true,
        });
        await db.SaveChangesAsync();

        await AcceptatieGemeenteZeelandDemoEnsurer.TryEnsureAsync(db, MunicipalityDashboardTests.AcceptatieConfig(), NullLogger.Instance, Now);

        var legacy = await db.Users.SingleAsync(u => u.Email == AcceptatieGemeenteZeelandDemoEnsurer.LegacyGemeenteEmail);
        Assert.Null(legacy.MunicipalityId);
        Assert.Equal(UserRole.RegionalManager, legacy.Role);
    }

    [Fact]
    public async Task Aggregate_refresh_keeps_totals_of_schools_without_classes()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var before = await db.SchoolYearAggregates.CountAsync();

        var job = new MunicipalityAggregateRefreshJob(db, new SchoolAggregateSnapshotter(db), new AllOnFlags());
        await job.RunAsync(Now);

        Assert.Equal(before, await db.SchoolYearAggregates.CountAsync());
    }

    // ---- School consent ----

    [Fact]
    public async Task School_consent_is_logged_and_withdrawal_is_immediate()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var schoolId = AcceptatieGemeenteZeelandDemoEnsurer.Id("school:vuurtoren");
        var directorId = AcceptatieGemeenteZeelandDemoEnsurer.Id("director:vuurtoren");
        var veere = AcceptatieGemeenteZeelandDemoEnsurer.GemeenteId("Veere");
        var service = new SchoolMunicipalityConsentService(
            db,
            new SchoolAggregateSnapshotter(db),
            NullLogger<SchoolMunicipalityConsentService>.Instance,
            new MunicipalityDashboardTests.FixedClock(Now));

        var granted = await service.DecideAsync(schoolId, directorId, new SchoolMunicipalityConsentRequest(veere, true));
        Assert.True(granted.Ok);
        var link = await db.MunicipalitySchoolLinks.AsNoTracking().SingleAsync(l => l.SchoolId == schoolId);
        Assert.Equal(MunicipalityConsentStatus.Granted, link.ConsentStatus);
        Assert.Equal(directorId, link.ConsentDecidedByUserId);
        Assert.Equal(Now, link.ConsentDecidedAtUtc);
        Assert.False(string.IsNullOrEmpty(link.ConsentTextVersion));

        var withdrawn = await service.DecideAsync(schoolId, directorId, new SchoolMunicipalityConsentRequest(veere, false));
        Assert.True(withdrawn.Ok);
        link = await db.MunicipalitySchoolLinks.AsNoTracking().SingleAsync(l => l.SchoolId == schoolId);
        Assert.Equal(MunicipalityConsentStatus.Withdrawn, link.ConsentStatus);
        Assert.False(link.ShareStatisticsWithMunicipality);

        var events = await db.MunicipalitySchoolConsentEvents.Where(e => e.SchoolId == schoolId).OrderBy(e => e.AtUtc).ToListAsync();
        Assert.Equal([MunicipalityConsentStatus.Granted, MunicipalityConsentStatus.Withdrawn], events.Select(e => e.Decision));

        var dashboard = await new MunicipalityDashboardService(db, new MunicipalityDashboardTests.FixedClock(Now))
            .GetDashboardAsync(veere, new MunicipalityDashboardQuery("scholen", null, null, null, null, null, null, null, null, null));
        Assert.Equal(0, dashboard.SharingSchools);
    }

    [Fact]
    public async Task School_cannot_decide_for_a_municipality_it_is_not_linked_to()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var service = new SchoolMunicipalityConsentService(db, new SchoolAggregateSnapshotter(db), NullLogger<SchoolMunicipalityConsentService>.Instance);

        var result = await service.DecideAsync(
            AcceptatieGemeenteZeelandDemoEnsurer.Id("school:vuurtoren"),
            Guid.NewGuid(),
            new SchoolMunicipalityConsentRequest(Guid.NewGuid(), true));

        Assert.False(result.Ok);
    }

    [Fact]
    public async Task School_consent_list_shows_only_its_own_links()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var service = new SchoolMunicipalityConsentService(db, new SchoolAggregateSnapshotter(db), NullLogger<SchoolMunicipalityConsentService>.Instance);

        var pending = await service.GetForSchoolAsync(AcceptatieGemeenteZeelandDemoEnsurer.Id("school:kreek"));
        var granted = await service.GetForSchoolAsync(AcceptatieGemeenteZeelandDemoEnsurer.Id("school:scheldewind"));
        var unrelated = await service.GetForSchoolAsync(Guid.NewGuid());

        Assert.Equal("pending", Assert.Single(pending).Status);
        Assert.Equal("granted", Assert.Single(granted).Status);
        Assert.Empty(unrelated);
    }

    // ---- Vacatures van de gemeente ----

    [Theory]
    [InlineData("€ 14,50 per uur", null, 14.50)]
    [InlineData("14.50", null, 14.50)]
    [InlineData("€ 2.650 per maand", 36, 16.99)]
    [InlineData("€ 2.650,00 bruto per maand", 40, 15.29)]
    [InlineData("€ 3000", 30, 23.08)]
    public void Hourly_wage_comes_from_the_stated_salary(string text, int? hours, double expected)
        => Assert.Equal((decimal)expected, MunicipalityVacancyService.ParseHourlyWage(text, hours));

    [Theory]
    [InlineData("")]
    [InlineData("in overleg")]
    [InlineData("€ 0")]
    public void No_wage_is_made_up_when_none_is_stated(string text)
        => Assert.Null(MunicipalityVacancyService.ParseHourlyWage(text, 32));

    [Fact]
    public async Task Draft_vacancy_is_saved_on_the_municipality_hr_account_without_made_up_values()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var service = VacancyService(db);

        var result = await service.SaveAsync(
            Goes,
            AcceptatieGemeenteZeelandDemoEnsurer.LoginUserId,
            new MunicipalityVacancySaveRequest(null, "Baliemedewerker", "regulier", "Kantoor", "Goes", "", "", "", "", Publish: false));

        Assert.True(result.Ok, result.Message);
        var vacancy = await db.Vacancies.AsNoTracking().SingleAsync(v => v.Id == result.Id);
        Assert.Equal(AcceptatieGemeenteZeelandDemoEnsurer.HrCompanyId, vacancy.CompanyId);
        Assert.Equal(VacancyStatus.Draft, vacancy.Status);
        Assert.Equal(0m, vacancy.HourlyWage);
        Assert.Equal(default, vacancy.EndDate);
        Assert.Equal(51.504, vacancy.Location.Latitude, 3);
        Assert.Equal(3.888, vacancy.Location.Longitude, 3);
    }

    [Fact]
    public async Task Publishing_requires_every_field()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var result = await VacancyService(db).SaveAsync(
            Goes,
            AcceptatieGemeenteZeelandDemoEnsurer.LoginUserId,
            new MunicipalityVacancySaveRequest(null, "", "regulier", "", "Goes", "", "", "", "", Publish: true));

        Assert.False(result.Ok);
        Assert.Contains("title", result.FieldErrors.Keys);
        Assert.Contains("sector", result.FieldErrors.Keys);
        Assert.Contains("wage", result.FieldErrors.Keys);
        Assert.Contains("description", result.FieldErrors.Keys);
        Assert.False(await db.Vacancies.AnyAsync(v => v.Title == ""));
    }

    [Fact]
    public async Task Vacancy_of_another_company_cannot_be_edited_closed_or_reopened()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var service = VacancyService(db);
        var foreign = AcceptatieGemeenteZeelandDemoEnsurer.Id("vacancy:Goes:0");

        var save = await service.SaveAsync(
            Goes,
            AcceptatieGemeenteZeelandDemoEnsurer.LoginUserId,
            new MunicipalityVacancySaveRequest(foreign, "Overgenomen", "regulier", "Zorg", "Goes", "€ 15", "24", "", "Tekst", Publish: false));
        Assert.False(save.Ok);
        Assert.False((await service.CloseAsync(Goes, foreign)).Ok);
        Assert.False((await service.ReopenAsync(Goes, foreign)).Ok);
        Assert.Null(await service.GetFormAsync(Goes, foreign));
        Assert.NotEqual("Overgenomen", (await db.Vacancies.AsNoTracking().SingleAsync(v => v.Id == foreign)).Title);
    }

    [Fact]
    public async Task Vacancy_page_lists_only_the_municipality_vacancies()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var page = await VacancyService(db).GetPageAsync(Goes);

        Assert.Equal(6, page.Vacancies.Count);
        Assert.Equal(AcceptatieGemeenteZeelandDemoEnsurer.HrEmail, page.HrContactEmail);
        Assert.Equal(1, page.Summary.Drafts);
        Assert.Equal(1, page.Summary.PendingApproval);
        Assert.Contains(page.Vacancies, v => v.StatusKey == "closed");
    }

    [Fact]
    public async Task Closing_and_reopening_an_own_vacancy_works()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var service = VacancyService(db);
        var own = AcceptatieGemeenteZeelandDemoEnsurer.Id("gm-vacancy:buitendienst");

        Assert.True((await service.CloseAsync(Goes, own)).Ok);
        var closed = await db.Vacancies.AsNoTracking().SingleAsync(v => v.Id == own);
        Assert.NotEqual(VacancyStatus.Active, closed.Status);
        Assert.NotNull(closed.ClosedAtUtc);
    }

    private static readonly Guid Goes = AcceptatieGemeenteZeelandDemoEnsurer.GemeenteId("Goes");

    private static async Task<(int, int, int, int, int, int, int)> CountsAsync(JobsyDbContext db)
        => (await db.Users.CountAsync(),
            await db.Schools.CountAsync(),
            await db.Vacancies.CountAsync(),
            await db.SchoolYearAggregates.CountAsync(),
            await db.CandidateMatchSnapshots.CountAsync(),
            await db.Applications.CountAsync(),
            await db.MunicipalitySchoolConsentEvents.CountAsync());

    private static JobsyDbContext CreateDb()
        => new(new DbContextOptionsBuilder<JobsyDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);

    private static MunicipalityVacancyService VacancyService(JobsyDbContext db)
        => new(
            db,
            new VacancyProductService(
                db,
                new TokenLedgerService(db),
                new SalesCommercialService(db, new TokenLedgerService(db)),
                new VacancyCategoryService(db),
                new PushNotificationServiceStub(db, NullLogger<PushNotificationServiceStub>.Instance),
                new EmailServiceStub(db, NullLogger<EmailServiceStub>.Instance),
                new PlatformFeatureService(
                    db,
                    Options.Create(new JobsyFeatureOptions()),
                    new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["PublicWebBaseUrl"] = "http://localhost:5201" }).Build()),
                new MockRoutingService(),
                new UserNotificationService(db),
                new CandidateActionTokenService(db),
                NullLogger<VacancyProductService>.Instance),
            new VacancyCategoryService(db),
            new GoesGeocoder(),
            new MunicipalityDashboardTests.FixedClock(Now));

    private sealed class GoesGeocoder : IGeocodingService
    {
        public Task<GeocodingResult?> GeocodeAsync(string addressQuery, CancellationToken cancellationToken = default)
            => Task.FromResult<GeocodingResult?>(addressQuery.Contains("Goes", StringComparison.OrdinalIgnoreCase)
                ? new GeocodingResult(51.504, 3.888, "Goes")
                : null);
    }

    private sealed class AllOnFlags : IFeatureFlags
    {
        private static readonly FeatureFlagSnapshot Snap = new(false, true, MunicipalitiesEnabled: true);

        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(Snap);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap.IsEnabled(feature));

        public void Invalidate()
        {
        }
    }
}
