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
    private GemeenteSeed? _seed;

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
        await EnableMunicipalitiesAsync();
        _seed = await SeedMunicipalityPortalAsync();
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

    [Fact(Timeout = 600_000)]
    public async Task Capture_dashboard_and_vacatures_when_env_set()
    {
        _ = TestContext.Current.CancellationToken;
        if (!ShouldRun || _browser is null || _web is null || _seed is null)
        {
            return;
        }

        var outDir = Environment.GetEnvironmentVariable("JOBSY_WALKTHROUGH_ARTIFACTS") ?? "/opt/cursor/artifacts";
        Directory.CreateDirectory(outDir);
        var baseUrl = _web.ServerAddress.TrimEnd('/');

        foreach (var (width, height, suffix) in new[] { (1280, 900, "1280"), (390, 844, "390") })
        {
            await using var context = await _browser.NewContextAsync(new()
            {
                ViewportSize = new ViewportSize { Width = width, Height = height },
                IgnoreHTTPSErrors = true
            });
            var page = await context.NewPageAsync();
            var dashReturn = Uri.EscapeDataString("/gemeente");
            await page.GotoAsync(
                $"{baseUrl}/__test/staff?user={_seed.UserId:D}&role=Municipality&return={dashReturn}",
                new() { WaitUntil = WaitUntilState.Load, Timeout = 120_000 });
            await page.Locator(".gm-title-row h1, .sch-shell h1").First.WaitForAsync(new() { Timeout = 120_000 });
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(outDir, $"gemeente-dashboard-{suffix}.png"),
                FullPage = true
            });

            if (width >= 1000)
            {
                await page.EvaluateAsync(
                    "y => window.scrollTo(0, y)",
                    await page.EvaluateAsync<int>("() => Math.floor(document.body.scrollHeight / 3)"));
                await page.ScreenshotAsync(new()
                {
                    Path = Path.Combine(outDir, $"gemeente-dashboard-mid-{suffix}.png"),
                    FullPage = false
                });
                await page.EvaluateAsync("() => window.scrollTo(0, document.body.scrollHeight)");
                await page.ScreenshotAsync(new()
                {
                    Path = Path.Combine(outDir, $"gemeente-dashboard-foot-{suffix}.png"),
                    FullPage = false
                });
            }

            var vacReturn = Uri.EscapeDataString("/gemeente/vacatures");
            await page.GotoAsync(
                $"{baseUrl}/__test/staff?user={_seed.UserId:D}&role=Municipality&return={vacReturn}",
                new() { WaitUntil = WaitUntilState.Load, Timeout = 120_000 });
            await page.Locator(".gm-title-row h1, .sch-shell h1").First.WaitForAsync(new() { Timeout = 120_000 });
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(outDir, $"gemeente-vacatures-{suffix}.png"),
                FullPage = true
            });

            var scholenReturn = Uri.EscapeDataString("/gemeente/scholen");
            await page.GotoAsync(
                $"{baseUrl}/__test/staff?user={_seed.UserId:D}&role=Municipality&return={scholenReturn}",
                new() { WaitUntil = WaitUntilState.Load, Timeout = 120_000 });
            await page.Locator(".gm-title-row h1").First.WaitForAsync(new() { Timeout = 120_000 });
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(outDir, $"gemeente-scholen-{suffix}.png"),
                FullPage = true
            });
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
            });
        }
        else
        {
            row.MunicipalitiesEnabled = true;
        }

        await db.SaveChangesAsync();
        var cache = scope.ServiceProvider.GetService<IMemoryCache>();
        cache?.Remove(FeatureFlags.CacheKey);
        scope.ServiceProvider.GetService<IFeatureFlags>()?.Invalidate();
    }

    private async Task<GemeenteSeed> SeedMunicipalityPortalAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var companyId = Guid.NewGuid();
        var municipalityId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var schoolId = Guid.NewGuid();
        db.Companies.Add(new Company
        {
            Id = companyId,
            Name = "Gemeente Screenshotstad",
            KvkNumber = "76543210",
            Type = CompanyType.Employer,
            Location = new GeoPoint(51.99, 4.21),
            VerificationStatus = CompanyVerificationStatus.Verified
        });
        db.Municipalities.Add(new Municipality
        {
            Id = municipalityId,
            Name = "Gemeente Screenshotstad",
            CompanyId = companyId,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        });
        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "Scholen screenshot",
            City = "Naaldwijk",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _api.AdminId
        });
        db.MunicipalitySchoolLinks.Add(new MunicipalitySchoolLink
        {
            MunicipalityId = municipalityId,
            SchoolId = schoolId,
            ShareStatisticsWithMunicipality = true,
            LinkedAtUtc = DateTime.UtcNow
        });
        var year = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow));
        db.SchoolClassAggregates.Add(new SchoolClassAggregate
        {
            Id = Guid.NewGuid(),
            SchoolId = schoolId,
            SchoolYearStart = year,
            ClassLabel = "8A",
            Level = SchoolLevel.Groep78,
            QuestionSet = PupilQuestionSet.Groep78,
            Year = 8,
            PupilCount = 28,
            CompletedCount = 22,
            DreamJobCountsJson = """{"Dierenarts":12,"Leraar":8}""",
            CompetenceBandCountsJson = """{"Samenwerken":{"strong":18},"Doorzetten":{"strong":15}}"""
        });
        db.Users.Add(new User
        {
            Id = userId,
            Email = "gemeente-screenshot@test.local",
            FullName = "Gemeente screenshot",
            Role = UserRole.Municipality,
            MunicipalityId = municipalityId,
            CompanyId = companyId,
            IsActive = true,
            SessionVersion = 0
        });
        await db.SaveChangesAsync();
        return new GemeenteSeed(userId, municipalityId);
    }

    private sealed record GemeenteSeed(Guid UserId, Guid MunicipalityId);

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
                    ["JobsyFeatures:MunicipalitiesEnabled"] = "true"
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
        private static readonly FeatureFlagSnapshot Snap = new(false, true, MunicipalitiesEnabled: true);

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
