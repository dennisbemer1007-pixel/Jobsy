using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Security;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Features;
using Jobsy.Infrastructure.Gemeente;
using Jobsy.Infrastructure.Ops;
using Jobsy.Infrastructure.Services;
using Jobsy.Web.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using static Jobsy.Infrastructure.Ops.AcceptatieGemeenteZeelandDemoEnsurer;

namespace Jobsy.Tests.Gemeente;

/// <summary>Province role: who may see what, the small-number rules across gemeenten, and the Zeeland demo.</summary>
public sealed class ProvincePortalTests : IClassFixture<RoleFunctionalWebAppFactory>
{
    private static readonly Guid OtherProvinceId = Id("test:provincie-b");
    private static readonly Guid OtherGemeenteId = Id("test:gemeente-b");
    private static readonly Guid OtherProvinceUserId = Id("test:user:provincie-b");
    private static readonly Guid Goes = GemeenteId("Goes");

    private readonly RoleFunctionalWebAppFactory _api;

    public ProvincePortalTests(RoleFunctionalWebAppFactory api) => _api = api;

    // ------------------------------------------------------------------ authorization (API)

    [Fact]
    public async Task Province_sees_its_own_dashboard_and_linked_gemeente()
    {
        await SeedApiAsync();
        using var client = ClientFor(ProvinceUserId);

        var whole = await client.GetFromJsonAsync<ProvinceDashboardDto>("api/province/dashboard?tab=gemeenten", TestContext.Current.CancellationToken);
        Assert.NotNull(whole);
        Assert.Equal(ProvinceName, whole.ProvinceName);
        Assert.Null(whole.ScopeId);
        Assert.NotNull(whole.Gemeenten);

        var goes = await client.GetFromJsonAsync<ProvinceDashboardDto>($"api/province/gemeenten/{Goes}/dashboard?tab=samenhang", TestContext.Current.CancellationToken);
        Assert.NotNull(goes);
        Assert.Equal(Goes, goes.ScopeId);
        Assert.Equal("Goes", goes.ScopeName);
    }

    [Fact]
    public async Task Province_a_cannot_look_at_a_gemeente_of_province_b()
    {
        await SeedApiAsync();
        using var zeeland = ClientFor(ProvinceUserId);
        using var other = ClientFor(OtherProvinceUserId);
        var ct = TestContext.Current.CancellationToken;

        Assert.Equal(HttpStatusCode.NotFound, (await zeeland.GetAsync($"api/province/gemeenten/{OtherGemeenteId}/dashboard", ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"api/province/gemeenten/{Goes}/dashboard", ct)).StatusCode);

        var list = await other.GetFromJsonAsync<ProvinceGemeentenPageDto>("api/province/gemeenten", ct);
        Assert.NotNull(list);
        Assert.DoesNotContain(list.Rows, r => r.Id == Goes);
        Assert.Contains(list.Rows, r => r.Id == OtherGemeenteId);
    }

    [Fact]
    public async Task Gemeente_users_cannot_open_province_endpoints_and_the_other_way_round()
    {
        await SeedApiAsync();
        using var gemeente = ClientFor(LoginUserId);
        using var province = ClientFor(ProvinceUserId);
        var ct = TestContext.Current.CancellationToken;

        Assert.Equal(HttpStatusCode.Forbidden, (await gemeente.GetAsync("api/province/dashboard", ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await gemeente.GetAsync($"api/province/gemeenten/{Goes}/dashboard", ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await gemeente.GetAsync("api/province/gemeenten", ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await province.GetAsync("api/municipality/dashboard", ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await province.GetAsync("api/municipality/scholen", ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await province.GetAsync("api/municipality/vacatures", ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await province.GetAsync("api/admin/provincies", ct)).StatusCode);
    }

    [Fact]
    public async Task Admin_links_and_unlinks_gemeenten_but_never_into_two_provinces()
    {
        await SeedApiAsync();
        using var admin = ClientFor(_api.AdminId, mfa: true);
        var ct = TestContext.Current.CancellationToken;
        var gemeente = Id("test:gemeente-los");
        await using (var scope = _api.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            if (!await db.Municipalities.AnyAsync(m => m.Id == gemeente, ct))
            {
                db.Municipalities.Add(new Municipality { Id = gemeente, Name = "Losse gemeente (test)", IsActive = true });
                await db.SaveChangesAsync(ct);
            }
        }

        var taken = await admin.PostAsJsonAsync($"api/admin/provincies/{OtherProvinceId}/gemeenten", new AdminProvinceLinkRequest(Goes), ct);
        Assert.Equal(HttpStatusCode.BadRequest, taken.StatusCode);

        var link = await admin.PostAsJsonAsync($"api/admin/provincies/{OtherProvinceId}/gemeenten", new AdminProvinceLinkRequest(gemeente), ct);
        Assert.True(link.IsSuccessStatusCode);
        var detail = await admin.GetFromJsonAsync<AdminProvinceDetailDto>($"api/admin/provincies/{OtherProvinceId}", ct);
        Assert.Contains(detail!.Linked, g => g.Id == gemeente);

        Assert.True((await admin.DeleteAsync($"api/admin/provincies/{OtherProvinceId}/gemeenten/{gemeente}", ct)).IsSuccessStatusCode);
        detail = await admin.GetFromJsonAsync<AdminProvinceDetailDto>($"api/admin/provincies/{OtherProvinceId}", ct);
        Assert.DoesNotContain(detail!.Linked, g => g.Id == gemeente);
        Assert.Contains(detail.Available, g => g.Id == gemeente);
    }

    // ------------------------------------------------------------------ authorization (web)

    [Theory]
    [InlineData(JobsyRoles.Province, "/gemeente/dashboard/samenhang")]
    [InlineData(JobsyRoles.Province, "/gemeente/scholen")]
    [InlineData(JobsyRoles.Municipality, "/provincie/dashboard/samenhang")]
    [InlineData(JobsyRoles.Municipality, "/provincie/gemeenten")]
    [InlineData(JobsyRoles.Province, "/werkgever/vacatures")]
    public async Task Role_guard_keeps_gemeente_and_province_portals_apart(string role, string path)
    {
        var context = new DefaultHttpContext();
        context.Request.Path = path;
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, role), new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())],
            authenticationType: "test"));
        var nextCalled = false;
        await new MunicipalityRoleGuardMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        }).InvokeAsync(context);

        Assert.False(nextCalled);
        Assert.Equal(StatusCodes.Status302Found, context.Response.StatusCode);
    }

    [Fact]
    public async Task Province_user_may_open_province_portal()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = FeatureRoutes.ProvincePortalPath + "/dashboard/gemeenten";
        context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, JobsyRoles.Province)], authenticationType: "test"));
        var nextCalled = false;
        await new MunicipalityRoleGuardMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        }).InvokeAsync(context);
        Assert.True(nextCalled);
    }

    // ------------------------------------------------------------------ privacy rules

    [Fact]
    public void One_small_cell_also_hides_the_next_smallest_so_the_total_cannot_reveal_it()
    {
        var states = ProvinceDisclosure.Protect([40, 3, 12, 25]);
        Assert.Equal([ProvinceCellState.Shown, ProvinceCellState.Small, ProvinceCellState.Secondary, ProvinceCellState.Shown], states);
    }

    [Fact]
    public void Two_small_cells_that_together_reach_five_need_no_extra_hiding()
    {
        var states = ProvinceDisclosure.Protect([40, 3, 2, 25]);
        Assert.Equal([ProvinceCellState.Shown, ProvinceCellState.Small, ProvinceCellState.Small, ProvinceCellState.Shown], states);
    }

    [Fact]
    public void School_figures_need_two_sharing_schools_among_the_hidden_cells()
    {
        var states = ProvinceDisclosure.Protect(
            [60, 30, 45],
            [ProvinceCellState.Shown, ProvinceCellState.TooFewSchools, ProvinceCellState.Shown],
            [2, 1, 3]);
        Assert.Equal([ProvinceCellState.Shown, ProvinceCellState.TooFewSchools, ProvinceCellState.Secondary], states);
    }

    [Fact]
    public void Nothing_hidden_when_every_cell_is_five_or_more()
        => Assert.All(ProvinceDisclosure.Protect([5, 6, 70]), s => Assert.Equal(ProvinceCellState.Shown, s));

    // ------------------------------------------------------------------ dashboard figures

    [Theory]
    [InlineData(MunicipalityCatalog.TabSamenhang)]
    [InlineData(ProvinceCatalog.TabGemeenten)]
    [InlineData(MunicipalityCatalog.TabScholen)]
    [InlineData(MunicipalityCatalog.TabWerkzoekenden)]
    [InlineData(MunicipalityCatalog.TabCompetenties)]
    [InlineData(MunicipalityCatalog.TabVacatures)]
    public async Task Every_province_tab_has_figures(string tab)
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var dto = await Service(db).GetDashboardAsync(ProvinceId, null, Query(tab));

        Assert.Equal(tab, dto.Tab);
        Assert.True(dto.IsDemo);
        Assert.Equal("11/13", dto.ConnectedBadge);
        Assert.Equal(17, dto.SharingSchools);
        Assert.Equal(20, dto.LinkedSchools);
        Assert.Equal(tab == MunicipalityCatalog.TabSamenhang, dto.Samenhang is not null);
        Assert.Equal(tab == ProvinceCatalog.TabGemeenten, dto.Gemeenten is not null);
        Assert.Equal(tab == MunicipalityCatalog.TabScholen, dto.Scholen is not null);
        Assert.Equal(tab == MunicipalityCatalog.TabWerkzoekenden, dto.Werkzoekenden is not null);
        Assert.Equal(tab == MunicipalityCatalog.TabCompetenties, dto.Competenties is not null);
        Assert.Equal(tab == MunicipalityCatalog.TabVacatures, dto.Vacatures is not null);
        Assert.Equal(["Alle gemeenten", .. Kernen.Select(k => k.Name).Order(StringComparer.Ordinal)], dto.Filters.Gemeenten.Select(g => g.Label).Take(1).Concat(dto.Filters.Gemeenten.Skip(1).Select(g => g.Label).Order(StringComparer.Ordinal)));
    }

    [Fact]
    public async Task Comparison_lists_connected_and_not_connected_gemeenten_without_revealing_small_groups()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var dto = await Service(db).GetDashboardAsync(ProvinceId, null, Query(ProvinceCatalog.TabGemeenten));
        var g = dto.Gemeenten!;

        Assert.Equal(13, g.Rows.Count);
        Assert.Equal(NotConnected, g.Rows.Where(r => r.Id is null).Select(r => r.Name));
        Assert.All(g.Rows.Where(r => r.Id is null), r => Assert.All(r.Cells, c => Assert.Equal("–", c)));
        Assert.Equal(2, g.Tiles.Count(t => t.Id is null));

        for (var column = 1; column < 8; column++)
        {
            if (column == 6)
            {
                continue;
            }

            var cells = g.Rows.Where(r => r.Id is not null).Select(r => r.Cells[column]).ToList();
            var hidden = cells.Count(ProvinceDisclosure.IsHiddenText);
            Assert.True(hidden != 1, $"Column {column} hides exactly one gemeente, so the total would reveal it.");
            Assert.DoesNotContain(cells, c => int.TryParse(c, out var n) && n < MunicipalityPrivacy.MinCount);
        }

        var pupils = g.Rows.Where(r => r.Id is not null).ToDictionary(r => r.Name, r => r.Cells[1]);
        Assert.Equal(ProvinceDisclosure.TooFewSchoolsText, pupils["Veere"]);
        Assert.Equal(ProvinceDisclosure.TooFewSchoolsText, pupils["Kapelle"]);
        Assert.Equal(ProvinceDisclosure.TooFewSchoolsText, pupils["Hulst"]);
        Assert.Equal(ProvinceDisclosure.TooFewSchoolsText, pupils["Sluis"]);
        Assert.False(ProvinceDisclosure.IsHiddenText(pupils["Borsele"]));
        Assert.False(ProvinceDisclosure.IsHiddenText(pupils["Reimerswaal"]));
        Assert.False(ProvinceDisclosure.IsHiddenText(pupils["Schouwen-Duiveland"]));
    }

    [Fact]
    public async Task Looking_at_a_gemeente_with_fewer_than_two_sharing_schools_hides_school_figures()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var service = Service(db);

        var veere = await service.GetDashboardAsync(ProvinceId, GemeenteId("Veere"), Query(MunicipalityCatalog.TabScholen));
        Assert.False(veere.PupilsVisible);
        Assert.Null(veere.Scholen!.ReachPct);
        Assert.Empty(veere.Scholen.Dreams);
        Assert.All(veere.Scholen.Schools, s => Assert.Equal("Veere", s.Gemeente));

        var goes = await service.GetDashboardAsync(ProvinceId, Goes, Query(MunicipalityCatalog.TabSamenhang));
        Assert.True(goes.PupilsVisible);
        Assert.Equal(ProvinceCatalog.CompareProvince, goes.Filters.Compare);
        Assert.Contains(goes.Samenhang!.Kpis, k => k.Bench is { Length: > 0 });
        Assert.Equal(3, goes.Samenhang.ScopeCompare.Count);
        Assert.Empty(goes.Samenhang.RegionTiles);
        Assert.NotEqual(ProvinceCatalog.TabGemeenten, goes.Tab);
    }

    [Fact]
    public async Task Unknown_gemeente_is_not_found()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Service(db).GetDashboardAsync(ProvinceId, Guid.NewGuid(), Query(MunicipalityCatalog.TabSamenhang)));
    }

    [Fact]
    public async Task Withdrawn_consent_also_leaves_the_province_totals()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var before = await Service(db).GetDashboardAsync(ProvinceId, null, Query(ProvinceCatalog.TabGemeenten));

        var link = await db.MunicipalitySchoolLinks.FirstAsync(l => l.ConsentStatus == MunicipalityConsentStatus.Granted && l.MunicipalityId == Goes);
        link.ConsentStatus = MunicipalityConsentStatus.Withdrawn;
        link.ShareStatisticsWithMunicipality = false;
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var after = await Service(db).GetDashboardAsync(ProvinceId, null, Query(ProvinceCatalog.TabGemeenten));
        Assert.Equal(before.SharingSchools - 1, after.SharingSchools);
        Assert.Equal(ProvinceDisclosure.TooFewSchoolsText, after.Gemeenten!.Rows.Single(r => r.Name == "Goes").Cells[1]);
    }

    [Fact]
    public async Task Gemeenten_page_lists_contact_functions_and_not_connected_gemeenten()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var page = await Service(db).GetGemeentenAsync(ProvinceId);

        Assert.Equal(ProvinceName, page.ProvinceName);
        Assert.Equal(11, page.Connected);
        Assert.Equal(13, page.Total);
        Assert.All(page.Rows.Where(r => r.Connected), r => Assert.False(string.IsNullOrWhiteSpace(r.ContactFunction)));
        Assert.Equal(NotConnected.Order(), page.Rows.Where(r => !r.Connected).Select(r => r.Name).Order());
    }

    // ------------------------------------------------------------------ school consent

    [Fact]
    public async Task School_consent_for_a_gemeente_in_a_province_names_the_province_and_logs_text_v1_1()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var link = await db.MunicipalitySchoolLinks.AsNoTracking()
            .FirstAsync(l => l.MunicipalityId == Goes && l.ConsentStatus == MunicipalityConsentStatus.Granted);
        var service = new SchoolMunicipalityConsentService(db, null!, NullLogger<SchoolMunicipalityConsentService>.Instance);

        var row = Assert.Single(await service.GetForSchoolAsync(link.SchoolId), r => r.MunicipalityId == Goes);
        Assert.Equal(ProvinceName, row.ProvinceName);
        Assert.Equal(MunicipalityConsentText.ProvinceVersion, row.CurrentTextVersion);

        var withdrawn = await service.DecideAsync(link.SchoolId, Guid.NewGuid(), new SchoolMunicipalityConsentRequest(Goes, Share: false));
        Assert.True(withdrawn.Ok);
        var logged = await db.MunicipalitySchoolConsentEvents.AsNoTracking()
            .Where(e => e.SchoolId == link.SchoolId && e.MunicipalityId == Goes)
            .OrderByDescending(e => e.AtUtc)
            .FirstAsync();
        Assert.Equal(MunicipalityConsentStatus.Withdrawn, logged.Decision);
        Assert.Equal(MunicipalityConsentText.ProvinceVersion, logged.TextVersion);
    }

    [Fact]
    public async Task School_consent_outside_a_province_keeps_text_v1_0()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var link = await db.MunicipalitySchoolLinks.AsNoTracking().FirstAsync(l => l.MunicipalityId == Goes);
        (await db.Municipalities.SingleAsync(m => m.Id == Goes)).ProvinceId = null;
        await db.SaveChangesAsync();
        var service = new SchoolMunicipalityConsentService(db, null!, NullLogger<SchoolMunicipalityConsentService>.Instance);

        var row = Assert.Single(await service.GetForSchoolAsync(link.SchoolId), r => r.MunicipalityId == Goes);
        Assert.Null(row.ProvinceName);
        Assert.Equal(MunicipalityConsentText.CurrentVersion, row.CurrentTextVersion);
    }

    // ------------------------------------------------------------------ demo

    [Fact]
    public async Task Demo_reset_from_a_gemeente_or_the_province_refills_the_whole_province()
    {
        await using var db = await MunicipalityDashboardTests.SeededAsync();
        var reset = new MunicipalityDemoResetService(
            db,
            MunicipalityDashboardTests.AcceptatieConfig(),
            new MunicipalitiesOn(),
            new ServiceCollection().BuildServiceProvider(),
            NullLogger<MunicipalityDemoResetService>.Instance);
        var before = await Service(db).GetDashboardAsync(ProvinceId, null, Query(ProvinceCatalog.TabGemeenten));

        Assert.True((await reset.ResetAsync(GemeenteId("Hulst"))).Ok);
        db.ChangeTracker.Clear();
        Assert.True((await reset.ResetAsync(ProvinceId)).Ok);
        db.ChangeTracker.Clear();

        var after = await Service(db).GetDashboardAsync(ProvinceId, null, Query(ProvinceCatalog.TabGemeenten));
        Assert.Equal(before.SharingSchools, after.SharingSchools);
        Assert.Equal(before.LinkedSchools, after.LinkedSchools);
        Assert.Equal(before.Gemeenten!.Rows.Select(r => (r.Id, r.Name)), after.Gemeenten!.Rows.Select(r => (r.Id, r.Name)));
        Assert.Equal(11, await db.Municipalities.CountAsync(m => m.ProvinceId == ProvinceId));
        Assert.Single(await db.Users.Where(u => u.Email == ProvinceLoginEmail).ToListAsync());
    }

    // ------------------------------------------------------------------ helpers

    private sealed class MunicipalitiesOn : IFeatureFlags
    {
        private static readonly FeatureFlagSnapshot Snap = new(false, true, SchoolsEnabled: true, MunicipalitiesEnabled: true);

        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(Snap);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap.IsEnabled(feature));

        public void Invalidate()
        {
        }
    }

    private static ProvinceDashboardService Service(JobsyDbContext db)
        => new(db, new MunicipalityDashboardTests.FixedClock(MunicipalityDashboardTests.Now));

    private static ProvinceDashboardQuery Query(string tab) => new(tab, null, null, null, null, null, null, null);

    private HttpClient ClientFor(Guid userId, bool mfa = false)
    {
        var client = _api.CreateClient();
        var jwt = JobsyAccessToken.Create(userId, sessionVersion: 0, JobsyAccessToken.DevelopmentPrivateKeyPem, mfaVerified: mfa, authMethod: mfa ? "password+totp" : null);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
        return client;
    }

    private async Task SeedApiAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var settings = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            db.PlatformFeatureSettings.Add(new PlatformFeatureSettings { Id = Guid.NewGuid(), MunicipalitiesEnabled = true, SchoolsEnabled = true });
        }
        else
        {
            settings.MunicipalitiesEnabled = true;
            settings.SchoolsEnabled = true;
        }

        var admin = await db.Users.SingleAsync(u => u.Id == _api.AdminId);
        admin.TermsAcceptedAt ??= DateTime.UtcNow;
        admin.ConsentVersion = Jobsy.Core.Privacy.PrivacyConstants.CurrentConsentVersion;
        await db.SaveChangesAsync();
        scope.ServiceProvider.GetService<IMemoryCache>()?.Remove(FeatureFlags.CacheKey);
        scope.ServiceProvider.GetService<IFeatureFlags>()?.Invalidate();

        if (!await db.Provinces.AnyAsync(p => p.Id == ProvinceId))
        {
            Assert.True(await TryEnsureAsync(db, MunicipalityDashboardTests.AcceptatieConfig(), NullLogger.Instance, services: scope.ServiceProvider));
        }

        if (!await db.Provinces.AnyAsync(p => p.Id == OtherProvinceId))
        {
            db.Provinces.Add(new Province { Id = OtherProvinceId, Name = "Provincie B (test)", IsActive = true, MunicipalityNamesJson = "[\"Gemeente B (test)\"]" });
            db.Municipalities.Add(new Municipality { Id = OtherGemeenteId, Name = "Gemeente B (test)", ProvinceId = OtherProvinceId, IsActive = true });
            db.Users.Add(new User
            {
                Id = OtherProvinceUserId,
                Email = "provincie-b@test.local",
                FullName = "Provincie B",
                Role = UserRole.Province,
                ProvinceId = OtherProvinceId,
                IsActive = true,
                TermsAcceptedAt = DateTime.UtcNow,
                ConsentVersion = Jobsy.Core.Privacy.PrivacyConstants.CurrentConsentVersion,
            });
            await db.SaveChangesAsync();
        }
    }
}
