using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Scholen;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Jobsy.Tests.TestSupport;
using Jobsy.Web.Auth;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;
using Jobsy.Infrastructure.Features;
using Jobsy.Infrastructure.Ops;
using Jobsy.Core.Gemeente;
using Microsoft.Extensions.Logging.Abstractions;

namespace Jobsy.Tests.Gemeente;

[Collection("BanenkaartPlaywright")]
public sealed class GemeentePortalPlaywrightTests : IClassFixture<RoleFunctionalWebAppFactory>, IAsyncLifetime
{
    private const string EnvRun = "JOBSY_GEMEENTE_SCREENSHOTS";

    private static bool ShouldRun =>
        string.Equals(Environment.GetEnvironmentVariable(EnvRun), "1", StringComparison.Ordinal);

    private readonly RoleFunctionalWebAppFactory _api;
    private GemeenteWebFactory? _web;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public GemeentePortalPlaywrightTests(RoleFunctionalWebAppFactory api) => _api = api;

    public async ValueTask InitializeAsync()
    {
        if (!ShouldRun)
        {
            return;
        }

        Assert.Equal(0, Microsoft.Playwright.Program.Main(["install", "chromium"]));
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
        _api.Services.GetRequiredService<IConfiguration>()["Lobsy:DeploymentEnvironment"] = "Acceptatie";
        await EnableMunicipalitiesAsync();
        await SeedZeelandAsync();
        _web = new GemeenteWebFactory(_api.Server.CreateHandler());
        _ = _web.ServerAddress;
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser is not null)
        {
            await _browser.DisposeAsync();
        }

        _playwright?.Dispose();
        if (_web is not null)
        {
            await _web.DisposeAsync();
        }
    }

    [Fact(Timeout = 900_000)]
    public async Task Capture_dashboard_beheer_and_school_consent_when_env_set()
    {
        _ = TestContext.Current.CancellationToken;
        if (!ShouldRun || _browser is null || _web is null)
        {
            return;
        }

        var outDir = Environment.GetEnvironmentVariable("JOBSY_WALKTHROUGH_ARTIFACTS") ?? "/opt/cursor/artifacts";
        Directory.CreateDirectory(outDir);
        var baseUrl = _web.ServerAddress.TrimEnd('/');
        var gemeente = AcceptatieGemeenteZeelandDemoEnsurer.LoginUserId;
        var director = AcceptatieGemeenteZeelandDemoEnsurer.Id("director:vuurtoren");
        var scheldewind = AcceptatieGemeenteZeelandDemoEnsurer.Schools.Single(s => s.Key == "scheldewind");
        var resultsClass = AcceptatieGemeenteZeelandDemoEnsurer.ClassId(scheldewind, scheldewind.Classes.First(c => c.YearsAgo == 0));
        var resultsDirector = AcceptatieGemeenteZeelandDemoEnsurer.Id("director:scheldewind");
        var pages = new List<(string Name, Guid User, string Role, string Path, string Ready)>();
        foreach (var (tab, _) in MunicipalityCatalog.Tabs)
        {
            pages.Add(($"gemeente-tab-{tab}", gemeente, JobsyRoles.Municipality, $"/gemeente/dashboard/{tab}", ".v2-tabs"));
        }

        pages.Add(("gemeente-scholen-beheren", gemeente, JobsyRoles.Municipality, "/gemeente/scholen", "h1"));
        pages.Add(("gemeente-vacatures", gemeente, JobsyRoles.Municipality, "/gemeente/vacatures", "h1"));
        pages.Add(("gemeente-hoe-tellen-we-dit", gemeente, JobsyRoles.Municipality, "/gemeente/hoe-tellen-we-dit", "h1"));
        pages.Add(("school-toestemming-gemeente", director, JobsyRoles.SchoolAdmin, "/school/privacy", "#gemeente"));
        pages.Add(("school-klascodes-zeeland-demo", resultsDirector, JobsyRoles.SchoolAdmin, $"/school/klassen/{resultsClass:D}", "h1"));
        pages.Add(("school-klasresultaten-zeeland-demo", resultsDirector, JobsyRoles.SchoolAdmin, $"/school/resultaten?classId={resultsClass:D}", "h1"));
        var provincie = AcceptatieGemeenteZeelandDemoEnsurer.ProvinceUserId;
        foreach (var (tab, _) in ProvinceCatalog.Tabs)
        {
            pages.Add(($"provincie-tab-{tab}", provincie, JobsyRoles.Province, $"/provincie/dashboard/{tab}", ".v2-tabs"));
        }

        pages.Add(("provincie-gemeenten", provincie, JobsyRoles.Province, "/provincie/gemeenten", "#gemeentenlijst"));
        pages.Add(("provincie-meekijken-goes", provincie, JobsyRoles.Province, $"/provincie/gemeenten/{AcceptatieGemeenteZeelandDemoEnsurer.GemeenteId("Goes"):D}/dashboard", ".p-look"));
        pages.Add(("provincie-meekijken-schouwen-duiveland", provincie, JobsyRoles.Province, $"/provincie/gemeenten/{AcceptatieGemeenteZeelandDemoEnsurer.GemeenteId("Schouwen-Duiveland"):D}/dashboard", ".p-look"));
        pages.Add(("provincie-hoe-tellen-we-dit", provincie, JobsyRoles.Province, "/provincie/hoe-tellen-we-dit", "h1"));
        pages.Add(("admin-provincie-sectie", _api.AdminId, JobsyRoles.Admin, "/admin/scholen/gemeenten", "[data-testid=gm-admin-provincies]"));
        pages.Add(("admin-gemeente-demo-opnieuw-vullen", _api.AdminId, JobsyRoles.Admin, $"/admin/scholen/gemeenten?id={AcceptatieGemeenteZeelandDemoEnsurer.GemeenteId("Goes"):D}", "[data-testid=gm-admin-demo]"));

        foreach (var (width, height, suffix) in new[] { (1280, 900, "1280"), (390, 844, "390") })
        {
            foreach (var p in pages)
            {
                await using var context = await _browser.NewContextAsync(new()
                {
                    ViewportSize = new ViewportSize { Width = width, Height = height },
                    IgnoreHTTPSErrors = true
                });
                await context.AddCookiesAsync([
                    new Cookie { Name = "Jobsy.CookieConsent", Value = "necessary", Domain = new Uri(baseUrl).Host, Path = "/" },
                ]);
                var page = await context.NewPageAsync();
                var errors = new List<string>();
                page.Console += (_, msg) =>
                {
                    if (msg.Type == "error")
                    {
                        errors.Add(msg.Text);
                    }
                };
                await page.GotoAsync(
                    $"{baseUrl}/__test/staff?user={p.User:D}&role={p.Role}{(p.Role == JobsyRoles.Admin ? "&email=" + Uri.EscapeDataString(_api.AdminEmail) : "")}&return={Uri.EscapeDataString(p.Path)}",
                    new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 120_000 });
                await page.Locator(p.Ready).First.WaitForAsync(new() { Timeout = 120_000 });
                Assert.DoesNotContain("konden niet worden geladen", await page.ContentAsync(), StringComparison.OrdinalIgnoreCase);
                if (p.Name == "admin-provincie-sectie")
                {
                    var section = page.Locator("[data-testid=gm-admin-provincies]");
                    var open = section.GetByRole(AriaRole.Button, new() { Name = "Beheren" }).First;
                    var detail = page.Locator("[data-testid=gm-admin-provincie-detail]");
                    for (var attempt = 0; attempt < 30 && !await detail.IsVisibleAsync(); attempt++)
                    {
                        await open.ClickAsync();
                        await page.WaitForTimeoutAsync(1000);
                    }

                    await detail.WaitForAsync();
                    Assert.Contains("Goes", await detail.InnerTextAsync());
                    Assert.Contains("Nog niet aangesloten: Noord-Beveland, Tholen", await detail.InnerTextAsync());
                    await page.EvaluateAsync("() => document.querySelectorAll('header, [class*=topbar]').forEach(e => e.style.visibility = 'hidden')");
                    await section.ScreenshotAsync(new() { Path = Path.Combine(outDir, $"{p.Name}-{suffix}.png") });
                }
                else if (p.Name.StartsWith("admin-", StringComparison.Ordinal))
                {
                    var demo = page.Locator("[data-testid=gm-admin-demo]");
                    await demo.ScrollIntoViewIfNeededAsync();
                    await page.ScreenshotAsync(new() { Path = Path.Combine(outDir, $"admin-gemeente-demo-knop-{suffix}.png") });
                    var confirm = demo.GetByRole(AriaRole.Button, new() { Name = "Ja, demo opnieuw vullen" });
                    for (var attempt = 0; attempt < 30 && !await confirm.IsVisibleAsync(); attempt++)
                    {
                        await demo.GetByRole(AriaRole.Button, new() { Name = "Demo opnieuw vullen", Exact = true }).ClickAsync();
                        await page.WaitForTimeoutAsync(1000);
                    }

                    await confirm.WaitForAsync();
                    await demo.ScrollIntoViewIfNeededAsync();
                    await page.ScreenshotAsync(new() { Path = Path.Combine(outDir, $"{p.Name}-{suffix}.png") });
                }
                else if (p.Name.StartsWith("school-toestemming", StringComparison.Ordinal))
                {
                    await page.Locator("#gemeente").ScrollIntoViewIfNeededAsync();
                    await page.Locator("#gemeente").ScreenshotAsync(new() { Path = Path.Combine(outDir, $"{p.Name}-{suffix}.png") });
                }
                else
                {
                    await page.ScreenshotAsync(new() { Path = Path.Combine(outDir, $"{p.Name}-{suffix}.png"), FullPage = true });
                }

                Assert.Empty(errors);
            }
        }
    }

    private async Task EnableMunicipalitiesAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (row is null)
        {
            db.PlatformFeatureSettings.Add(new PlatformFeatureSettings
            {
                Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeef"),
                MunicipalitiesEnabled = true,
                SchoolsEnabled = true,
            });
        }
        else
        {
            row.MunicipalitiesEnabled = true;
            row.SchoolsEnabled = true;
        }

        await db.SaveChangesAsync();
        var cache = scope.ServiceProvider.GetService<IMemoryCache>();
        cache?.Remove(FeatureFlags.CacheKey);
        scope.ServiceProvider.GetService<IFeatureFlags>()?.Invalidate();
    }

    private async Task SeedZeelandAsync()
    {
        await using (var adminScope = _api.Services.CreateAsyncScope())
        {
            var adminDb = adminScope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            var admin = await adminDb.Users.SingleAsync(u => u.Id == _api.AdminId);
            admin.TermsAcceptedAt = DateTime.UtcNow;
            admin.ConsentVersion = Jobsy.Core.Privacy.PrivacyConstants.CurrentConsentVersion;
            await adminDb.SaveChangesAsync();
        }

        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Lobsy:DeploymentEnvironment"] = "Acceptatie" })
            .Build();
        Assert.True(await AcceptatieGemeenteZeelandDemoEnsurer.TryEnsureAsync(
            db, config, NullLogger.Instance, services: scope.ServiceProvider));
    }

    private sealed class GemeenteWebFactory : WebWebApplicationFactory
    {
        private readonly HttpMessageHandler _api;
        private IHost? _kestrel;
        public string ServerAddress { get; private set; } = "";

        public GemeenteWebFactory(HttpMessageHandler api)
        {
            _api = api;
            _ = CreateClient();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ApiBaseUrl"] = "http://api.test/",
                    ["CLOUDFLARE_ORIGIN_SECRET"] = "",
                    ["JobsyAuth:Jwt:PrivateKeyPem"] = Jobsy.Core.Security.JobsyAccessToken.DevelopmentPrivateKeyPem,
                    ["JobsyFeatures:MunicipalitiesEnabled"] = "true",
                    ["JobsyFeatures:SchoolsEnabled"] = "true"
                });
            });
            builder.ConfigureTestServices(services =>
            {
                services.Configure<HostOptions>(o =>
                    o.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);
                services.AddSingleton<IStartupFilter, StaffTestSignInFilter>();
                services.RemoveAll<IFeatureFlags>();
                services.AddSingleton<IFeatureFlags>(new MunicipalitiesOnFlags());
                services.RemoveAll<IHttpClientFactory>();
                services.AddSingleton<IHttpClientFactory>(new ForwardFactory(_api));
                services.RemoveAll<JobsyApiClient>();
                services.AddScoped(sp =>
                {
                    var auth = new JobsyApiAuthHandler(
                        sp.GetRequiredService<IHttpContextAccessor>(),
                        sp.GetRequiredService<AuthenticationStateProvider>(),
                        sp,
                        sp.GetRequiredService<IConfiguration>(),
                        sp.GetRequiredService<JobsyAccessTokenIssuer>())
                    {
                        InnerHandler = new ForwardHandler(_api)
                    };
                    return new JobsyApiClient(new HttpClient(auth, disposeHandler: false)
                    {
                        BaseAddress = new Uri("http://api.test/")
                    });
                });
            });
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            var testHost = builder.Build();
            builder.ConfigureWebHost(webHostBuilder =>
            {
                webHostBuilder.UseKestrel();
                webHostBuilder.UseUrls("http://127.0.0.1:0");
            });
            _kestrel = builder.Build();
            _kestrel.Start();
            ServerAddress = _kestrel.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!
                .Addresses.First(a => a.StartsWith("http://", StringComparison.Ordinal));
            testHost.StartAndWait();
            return testHost;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _kestrel?.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    private sealed class StaffTestSignInFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
            => app =>
            {
                app.Use(async (ctx, nxt) =>
                {
                    if (!ctx.Request.Path.Equals("/__test/staff", StringComparison.OrdinalIgnoreCase))
                    {
                        await nxt();
                        return;
                    }

                    var user = ctx.Request.Query["user"].ToString();
                    var role = ctx.Request.Query["role"].ToString();
                    if (string.IsNullOrWhiteSpace(role))
                    {
                        role = JobsyRoles.Municipality;
                    }

                    var claims = new List<Claim>
                    {
                        new(ClaimTypes.NameIdentifier, user),
                        new(ClaimTypes.Role, role),
                        new(JobsyClaimTypes.SessionVersion, "0"),
                        new(JobsyClaimTypes.MfaVerified, "1")
                    };
                    var email = ctx.Request.Query["email"].ToString();
                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        claims.Add(new Claim(ClaimTypes.Email, email));
                        claims.Add(new Claim(ClaimTypes.Name, "Demo Admin"));
                    }

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await ctx.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(identity));
                    var ret = ctx.Request.Query["return"].ToString();
                    if (string.IsNullOrWhiteSpace(ret) || !ret.StartsWith('/') || ret.StartsWith("//", StringComparison.Ordinal))
                    {
                        ret = FeatureRoutes.MunicipalityPortalPath;
                    }

                    ctx.Response.Redirect(ret);
                });
                next(app);
            };
    }

    private sealed class MunicipalitiesOnFlags : IFeatureFlags
    {
        private static readonly FeatureFlagSnapshot Snap = new(false, true, SchoolsEnabled: true, MunicipalitiesEnabled: true);

        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap.IsEnabled(feature));

        public void Invalidate()
        {
        }
    }

    private sealed class ForwardFactory(HttpMessageHandler handler) : IHttpClientFactory, IDisposable
    {
        private readonly ForwardHandler _inner = new(handler);

        public HttpClient CreateClient(string name) => new(_inner, disposeHandler: false)
        {
            BaseAddress = new Uri("http://api.test/")
        };

        public void Dispose() => _inner.Dispose();
    }

    private sealed class ForwardHandler(HttpMessageHandler api) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri?.PathAndQuery ?? "/";
            if (!path.StartsWith('/'))
            {
                path = "/" + path;
            }

            using var clone = new HttpRequestMessage(request.Method, new Uri("http://localhost" + path));
            foreach (var header in request.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            if (request.Content is not null)
            {
                clone.Content = new ByteArrayContent(await request.Content.ReadAsByteArrayAsync(cancellationToken));
                foreach (var header in request.Content.Headers)
                {
                    clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            return await new HttpMessageInvoker(api, disposeHandler: false).SendAsync(clone, cancellationToken);
        }
    }
}
