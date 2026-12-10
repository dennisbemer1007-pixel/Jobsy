using System.Net;
using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Web.Auth;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;
using Jobsy.Tests.TestSupport;

namespace Jobsy.Tests.Scholen;

/// <summary>Real Jobsy.Web teacher portal screenshots (full scholen shell), g78-3 chip + redo dialog.</summary>
[Collection("BanenkaartPlaywright")]
public sealed class G78V3TeacherPortalPlaywrightTests
    : IClassFixture<RoleFunctionalWebAppFactory>, IAsyncLifetime
{
    private readonly RoleFunctionalWebAppFactory _api;
    private G78V3TeacherWebFactory? _web;
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private G78V3TeacherSeed? _seed;

    public G78V3TeacherPortalPlaywrightTests(RoleFunctionalWebAppFactory api) => _api = api;

    public async ValueTask InitializeAsync()
    {
        Assert.Equal(0, Microsoft.Playwright.Program.Main(["install", "chromium"]));
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
        await EnableSchoolsAsync();
        _seed = await SeedG78V3TeacherClassAsync();
        using (var teacherClient = JobsyTestAuth.CreateAuthenticatedClient(_api, _seed.TeacherId, mfaVerified: true))
        {
            var overviewResp = await teacherClient.GetAsync($"api/teacher/classes/{_seed.ClassId}/overview");
            Assert.Equal(HttpStatusCode.OK, overviewResp.StatusCode);
            var detailResp = await teacherClient.GetAsync(
                $"api/teacher/classes/{_seed.ClassId}/codes/{_seed.FlaggedCodeId}");
            Assert.Equal(HttpStatusCode.OK, detailResp.StatusCode);
        }

        _web = new G78V3TeacherWebFactory(_api.Server.CreateHandler());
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

    [Fact]
    public async Task Capture_real_teacher_portal_g78v3_overview_and_detail_dialog()
    {
        var seed = _seed!;
        var baseUrl = _web!.ServerAddress.TrimEnd('/');
        const string artifactDir = "/opt/cursor/artifacts";
        Directory.CreateDirectory(artifactDir);

        foreach (var (width, height) in new[] { (390, 844), (1280, 900) })
        {
            var suffix = width <= 400 ? "390" : "1280";
            await using var context = await _browser!.NewContextAsync(new()
            {
                ViewportSize = new ViewportSize { Width = width, Height = height },
                IgnoreHTTPSErrors = true,
            });
            var page = await context.NewPageAsync();
            var classUrl = $"/leraar/klas/{seed.ClassId:D}";
            await page.GotoAsync(
                $"{baseUrl}/__test/staff?user={seed.TeacherId:D}&school={seed.SchoolId:D}&role=Teacher&return={Uri.EscapeDataString(classUrl)}",
                new() { WaitUntil = WaitUntilState.Load, Timeout = 120_000 });

            await page.Locator("[data-testid='leraar-class-progress']").WaitForAsync(new() { Timeout = 60_000 });
            await page.Locator("[data-testid='leraar-g78v3-chip']").First.WaitForAsync(new() { Timeout = 30_000 });
            await page.Locator(".sch-sidebar, .sch-shell").First.WaitForAsync(new() { Timeout = 30_000 });

            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"g78v3-teacher-overview-chip-{suffix}.png"),
                FullPage = true,
            });

            var detailUrl = $"/leraar/klas/{seed.ClassId:D}/code/{seed.FlaggedCodeId:D}";
            await page.GotoAsync($"{baseUrl}{detailUrl}", new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 120_000 });
            await page.Locator("[data-testid='leraar-g78v3-note']").WaitForAsync(new() { Timeout = 60_000 });
            await page.Locator("[data-sch-g78v3-redo-open]").ClickAsync();
            await page.Locator(".sch-g78v3-dialog[open]").WaitForAsync(new() { Timeout = 10_000 });

            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"g78v3-teacher-detail-{suffix}.png"),
                FullPage = true,
            });
        }
    }

    private async Task EnableSchoolsAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (row is null)
        {
            db.PlatformFeatureSettings.Add(new PlatformFeatureSettings
            {
                Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"),
                SchoolsEnabled = true,
                SchoolPerCodeResultsEnabled = true,
                G78ContrastQuestionsEnabled = true,
            });
        }
        else
        {
            row.SchoolsEnabled = true;
            row.SchoolPerCodeResultsEnabled = true;
            row.G78ContrastQuestionsEnabled = true;
        }

        await db.SaveChangesAsync();
    }

    private async Task<G78V3TeacherSeed> SeedG78V3TeacherClassAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();

        var schoolId = Guid.NewGuid();
        var teacherId = Guid.NewGuid();
        var classId = Guid.NewGuid();
        const string domain = "g78v3-screenshot.test";

        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "G78V3 Screenshotschool",
            City = "Den Haag",
            AllowedEmailDomains = $"[\"{domain}\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _api.AdminId,
        });

        var cls = new SchoolClass
        {
            Id = classId,
            SchoolId = schoolId,
            Name = "7a",
            Level = SchoolLevel.Groep78,
            Year = 7,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 8,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _api.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow,
        };
        db.SchoolClasses.Add(cls);
        db.Users.Add(new User
        {
            Id = teacherId,
            Email = $"leraar@{domain}",
            FullName = "Demo Leraar",
            Role = UserRole.Teacher,
            SchoolId = schoolId,
            IsActive = true,
            AuthenticatorEnabled = true,
            SessionVersion = 0,
        });
        db.TeacherClassAssignments.Add(new TeacherClassAssignment
        {
            TeacherUserId = teacherId,
            SchoolClassId = classId,
            CreatedAtUtc = DateTime.UtcNow,
        });
        await db.SaveChangesAsync();
        await codes.GenerateAsync(3, cls);

        var pupilCodes = await db.PupilCodes.Where(c => c.SchoolClassId == classId).OrderBy(c => c.Number).ToListAsync();
        var flagged = pupilCodes[0];
        var flags = new PupilG78V3ConsistencyDetector.Flags(
            Pairs: [],
            Straightline: false,
            TooFast: true,
            AttentionWrong: false,
            Clear: true,
            ReviewOffered: false,
            ReviewDone: false);
        flagged.Status = PupilCodeStatus.Completed;
        db.PupilResults.Add(new PupilResult
        {
            PupilCodeId = flagged.Id,
            SchoolClassId = classId,
            CompletedAtUtc = DateTime.UtcNow,
            HollandCode = "SAE",
            TopValue = "Connection",
            TopCulture = null,
            CultureScoresJson = null,
            DreamJobKey = "kok",
            CompetenceScoresJson = """{"samenwerken":62,"communiceren":55}""",
            RiasecScoresJson = """{"S":70,"A":48,"E":52}""",
            ValuesScoresJson = """{"Connection":60}""",
            ScoringVersion = PupilG78ScoringVersions.V3,
            StoryTemplateVersion = "g78v3-demo",
            StoryKeysJson = """["LeerlingStory.Intro"]""",
            ConsistencyFlagsJson = PupilG78V3ConsistencyDetector.Serialize(flags),
        });
        db.PupilProgresses.Add(new PupilProgress
        {
            PupilCodeId = flagged.Id,
            QuestionScoringVersion = PupilG78ScoringVersions.V3,
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            JourneyThemeChosenAtUtc = DateTime.UtcNow.AddHours(-1),
            AnswersJson = """{"9001":3,"9002":3}""",
            CurrentIndex = 80,
            LikesJson = """["sport"]""",
            DislikesJson = """["stilzitten"]""",
            StartedAtUtc = DateTime.UtcNow.AddMinutes(-50),
            UpdatedAtUtc = DateTime.UtcNow,
            CompletedAtUtc = DateTime.UtcNow,
            ChipsSavedAtUtc = DateTime.UtcNow.AddMinutes(-25),
        });

        await db.SaveChangesAsync();
        return new G78V3TeacherSeed(schoolId, classId, teacherId, flagged.Id);
    }

    private sealed record G78V3TeacherSeed(Guid SchoolId, Guid ClassId, Guid TeacherId, Guid FlaggedCodeId);

    private sealed class G78V3TeacherWebFactory : WebWebApplicationFactory
    {
        private readonly HttpMessageHandler _api;
        private IHost? _kestrel;

        public string ServerAddress { get; private set; } = "";

        public G78V3TeacherWebFactory(HttpMessageHandler api)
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
                });
            });
            builder.ConfigureTestServices(services =>
            {
                services.Configure<HostOptions>(o =>
                    o.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);
                services.AddSingleton<IStartupFilter, G78V3StaffTestSignInFilter>();
                services.RemoveAll<IFeatureFlags>();
                services.AddSingleton<IFeatureFlags>(new G78V3SchoolsOnFlags());
                services.RemoveAll<IHttpClientFactory>();
                services.AddSingleton<IHttpClientFactory>(new G78V3ForwardFactory(_api));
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
                        InnerHandler = new G78V3ForwardHandler(_api),
                    };
                    return new JobsyApiClient(new HttpClient(auth, disposeHandler: false)
                    {
                        BaseAddress = new Uri("http://api.test/"),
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
            testHost.Start();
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

    private sealed class G78V3StaffTestSignInFilter : IStartupFilter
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
                    var school = ctx.Request.Query["school"].ToString();
                    var role = ctx.Request.Query["role"].ToString();
                    if (string.IsNullOrWhiteSpace(role))
                    {
                        role = "Teacher";
                    }

                    var claims = new List<Claim>
                    {
                        new(ClaimTypes.NameIdentifier, user),
                        new(ClaimTypes.Role, role),
                        new(JobsyClaimTypes.SchoolId, school),
                        new(JobsyClaimTypes.SessionVersion, "0"),
                        new(JobsyClaimTypes.MfaVerified, "1"),
                    };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await ctx.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(identity));
                    var ret = ctx.Request.Query["return"].ToString();
                    if (string.IsNullOrWhiteSpace(ret) || !ret.StartsWith('/') || ret.StartsWith("//", StringComparison.Ordinal))
                    {
                        ret = "/leraar";
                    }

                    ctx.Response.Redirect(ret);
                });
                next(app);
            };
    }

    private sealed class G78V3SchoolsOnFlags : IFeatureFlags
    {
        private static readonly FeatureFlagSnapshot Snap = new(false, false, SchoolsEnabled: true);

        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap.IsEnabled(feature));

        public void Invalidate()
        {
        }
    }

    private sealed class G78V3ForwardFactory(HttpMessageHandler api) : IHttpClientFactory, IDisposable
    {
        private readonly G78V3ForwardHandler _handler = new(api);

        public HttpClient CreateClient(string name) => new(_handler, disposeHandler: false)
        {
            BaseAddress = new Uri("http://api.test/"),
        };

        public void Dispose() => _handler.Dispose();
    }

    private sealed class G78V3ForwardHandler(HttpMessageHandler api) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri?.PathAndQuery ?? "/";
            if (!path.StartsWith('/'))
            {
                path = "/" + path;
            }

            using var clone = new HttpRequestMessage(request.Method, new Uri("http://localhost" + path, UriKind.Absolute));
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
