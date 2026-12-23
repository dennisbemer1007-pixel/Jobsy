using System.Text.Json;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Web.Auth;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>Captures PR evidence from the running Web stack (SSR + static assets), g78-3 session.</summary>
public sealed class PupilWelcomeG78ScreenshotTests : IClassFixture<RoleFunctionalWebAppFactory>, IAsyncLifetime
{
    private readonly RoleFunctionalWebAppFactory _api;
    private PupilWelcomeWebFactory? _web;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public PupilWelcomeG78ScreenshotTests(RoleFunctionalWebAppFactory api) => _api = api;

    public async ValueTask InitializeAsync()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("JOBSY_CAPTURE_G78_WELCOME"), "1", StringComparison.Ordinal))
        {
            return;
        }

        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser is not null)
        {
            await _browser.DisposeAsync();
        }

        _playwright?.Dispose();
        _web?.Dispose();
    }

    [Fact]
    public async Task Capture_g78_3_welcome_screenshots_from_live_web_stack()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("JOBSY_CAPTURE_G78_WELCOME"), "1", StringComparison.Ordinal))
        {
            return;
        }

        await EnableSchoolsAsync();
        var seed = await SeedG78WelcomeClassAsync(PupilG78ScoringVersions.V3);
        var baseUrl = EnsureWeb();
        var artifactDir = Path.Combine("/opt/cursor/artifacts", "g78-welkom");
        Directory.CreateDirectory(artifactDir);

        foreach (var (width, height, tag) in new[] { (390, 844, "390"), (1280, 1100, "1280") })
        {
            await using var context = await _browser!.NewContextAsync(new()
            {
                ViewportSize = new ViewportSize { Width = width, Height = height }
            });
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(60_000);

            await LoginToWereldAsync(
                page,
                $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}",
                seed.PlainCode,
                seed.ClassId);

            await page.Locator("text=Samen zijn dat 80 vragen").WaitForAsync();
            Assert.DoesNotContain("2V3-3RG", seed.PlainCode, StringComparison.OrdinalIgnoreCase);

            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"welkom-leeg-{tag}-v3.png"),
                FullPage = true,
            });

            await page.Locator("#wkNickInput").FillAsync("Sam");
            await page.Locator("[data-wk-nick-save]").ClickAsync();
            await page.WaitForTimeoutAsync(150);
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"welkom-naam-{tag}-v3.png"),
                FullPage = true,
            });

            await page.EvaluateAsync("window.scrollTo(0, document.documentElement.scrollHeight)");
            await page.WaitForTimeoutAsync(200);
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"welkom-scroll-{tag}-v3.png"),
                FullPage = false,
            });

            await page.EvaluateAsync("window.scrollTo(0, 0)");
            await page.Locator("[data-wk-nick-clear]").ClickAsync();
            await page.Locator("#wkNickInput").FillAsync("");
            await page.Locator("[data-wk-nick-save]").ClickAsync();
            await page.Locator("#wkNickError:not([hidden])").WaitForAsync();
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"welkom-fout-{tag}-v3.png"),
                FullPage = true,
            });
        }
    }

    [Fact]
    public async Task Record_new_g78_4_session_answering_all_four_question_types()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("JOBSY_CAPTURE_G78_WELCOME"), "1", StringComparison.Ordinal))
        {
            return;
        }

        await EnableSchoolsAsync(contrastQuestions: true);
        await RecordG78V4SessionAsync(1280, 900);
        await RecordG78V4SessionAsync(390, 844);
    }

    private async Task RecordG78V4SessionAsync(int width, int height)
    {
        var seed = await SeedG78WelcomeClassAsync(scoringVersion: null);
        var baseUrl = EnsureWeb();
        var artifactDir = Directory.CreateDirectory("/opt/cursor/artifacts/g78-4-reis").FullName;
        var scratch = Directory.CreateTempSubdirectory("g78-4-video").FullName;
        await using (var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height },
            RecordVideoDir = scratch,
            RecordVideoSize = new RecordVideoSize { Width = width, Height = height },
        }))
        {
            await context.AddInitScriptAsync(VisibleCursorScript);
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(60_000);
            await LoginToWereldAsync(page, $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}", seed.PlainCode, seed.ClassId);

            foreach (var (firstItem, answeredBefore, scale) in new[] { (9401, 0, "agreement"), (9421, 20, "interest"), (9445, 44, "frequency"), (9469, 68, "preference") })
            {
                await FastForwardAsync(seed.ClassId, answeredBefore);
                await page.GotoAsync($"{baseUrl}/leerling/reis");
                for (var step = 0; step < 3; step++)
                {
                    var answers = page.Locator($".answers--{scale} .ans");
                    await answers.First.WaitForAsync();
                    Assert.Equal(5, await answers.CountAsync());
                    Assert.Contains("Stel je voor", await page.Locator(".bubble:visible").InnerTextAsync(), StringComparison.Ordinal);
                    Assert.True(await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth <= window.innerWidth + 1"));
                    if (step == 0)
                    {
                        await page.EvaluateAsync("() => document.fonts.ready");
                        await page.ScreenshotAsync(new() { Path = Path.Combine(artifactDir, $"live-{scale}-{width}.png"), FullPage = true });
                    }

                    var answer = answers.Nth(4 - step);
                    await answer.ScrollIntoViewIfNeededAsync();
                    var box = (await answer.BoundingBoxAsync())!;
                    await page.Mouse.MoveAsync(box.X + (box.Width / 2), box.Y + (box.Height / 2), new() { Steps = 15 });
                    await page.WaitForTimeoutAsync(500);
                    var saved = page.WaitForResponseAsync(r => r.Request.Method == "POST" && r.Url.Contains("/leerling/reis/", StringComparison.OrdinalIgnoreCase));
                    await page.Mouse.ClickAsync(box.X + (box.Width / 2), box.Y + (box.Height / 2));
                    await saved;
                    await page.WaitForTimeoutAsync(900);
                }

                var stored = await StoredAnswersAsync(seed.ClassId);
                Assert.Equal((5, 4, 3), (stored[firstItem], stored[firstItem + 1], stored[firstItem + 2]));
            }
        }

        File.Copy(Directory.GetFiles(scratch, "*.webm").Single(), Path.Combine(artifactDir, $"g78-4-vier-vraagtypen-{width}.webm"), overwrite: true);
    }

    private const string VisibleCursorScript =
        """
        window.addEventListener('DOMContentLoaded', () => {
          const dot = document.createElement('div');
          dot.style.cssText = 'position:fixed;z-index:99999;width:22px;height:22px;margin:-11px 0 0 -11px;border-radius:50%;background:rgba(200,60,30,.55);border:2px solid #fff;pointer-events:none;left:-50px;top:-50px';
          document.body.appendChild(dot);
          window.addEventListener('mousemove', e => { dot.style.left = e.clientX + 'px'; dot.style.top = e.clientY + 'px'; }, true);
          window.addEventListener('mousedown', () => { dot.style.transform = 'scale(1.6)'; setTimeout(() => dot.style.transform = '', 250); }, true);
        });
        """;

    private async Task FastForwardAsync(Guid classId, int answered)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var progress = await db.PupilProgresses.SingleAsync(p => p.PupilCode!.SchoolClassId == classId);
        progress.JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie;
        progress.JourneyThemeChosenAtUtc = DateTime.UtcNow;
        if (answered > 0)
        {
            Assert.Equal(PupilG78ScoringVersions.V4, progress.QuestionScoringVersion);
            var def = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V4);
            progress.AnswersJson = JsonSerializer.Serialize(def.Bank.AllItems.Take(answered).ToDictionary(i => i.Id, _ => 4));
            progress.CurrentIndex = answered;
            progress.PuzzlesJson = JsonSerializer.Serialize(def.PuzzleSlots.ToDictionary(p => p.PuzzleKey, _ => (int)PupilPuzzleStatus.Done));
            progress.ChipsSavedAtUtc = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
    }

    private async Task<Dictionary<int, int>> StoredAnswersAsync(Guid classId)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var progress = await db.PupilProgresses.AsNoTracking().SingleAsync(p => p.PupilCode!.SchoolClassId == classId);
        return JsonSerializer.Deserialize<Dictionary<int, int>>(progress.AnswersJson)!;
    }

    private string EnsureWeb()
    {
        if (_web is not null)
        {
            return _web.ServerAddress.TrimEnd('/');
        }

        _web = new PupilWelcomeWebFactory(_api.Server.CreateHandler());
        _ = _web.CreateClient();
        return _web.ServerAddress.TrimEnd('/');
    }

    private static async Task LoginToWereldAsync(IPage page, string loginUrl, string code, Guid classId)
    {
        var classValue = classId.ToString("D");
        await page.Context.ClearCookiesAsync();
        await page.GotoAsync(loginUrl, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.EvaluateAsync(
            """
            ([id, code]) => {
              const select = document.querySelector('select[name=classId]');
              const input = document.querySelector('input[name=code]');
              const option = select && [...select.options].find(o => o.value === id);
              if (!select || !input || !option) throw new Error('login form missing');
              option.selected = true;
              select.value = id;
              input.value = code;
              const form = input.closest('form');
              if (typeof form.requestSubmit === 'function') form.requestSubmit();
              else form.submit();
            }
            """,
            new[] { classValue, code });
        await page.WaitForURLAsync(
            url => url.Contains("/leerling/wereld", StringComparison.OrdinalIgnoreCase),
            new() { WaitUntil = WaitUntilState.Commit, Timeout = 60_000 });
    }

    private async Task EnableSchoolsAsync(bool contrastQuestions = false)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (row is null)
        {
            row = new PlatformFeatureSettings
            {
                Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"),
                SchoolsEnabled = true,
                PupilPassportV2Enabled = true
            };
            db.PlatformFeatureSettings.Add(row);
        }
        else
        {
            row.SchoolsEnabled = true;
            row.PupilPassportV2Enabled = true;
        }

        if (contrastQuestions)
        {
            row.G78ContrastQuestionsEnabled = true;
            row.AdminFlagOverridesJson = PlatformFeatureFlagOverrides.AddKey(row.AdminFlagOverridesJson, "G78ContrastQuestionsEnabled");
        }

        await db.SaveChangesAsync();
    }

    private async Task<Seed> SeedG78WelcomeClassAsync(string? scoringVersion)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "G78 welcome " + Guid.NewGuid().ToString("N")[..6],
            City = "Naaldwijk",
            AllowedEmailDomains = "[\"voorbeeldcollege.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _api.AdminId
        };
        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "7A",
            Level = SchoolLevel.Groep78,
            Year = 7,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 1,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _api.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();
        var generated = await codes.GenerateAsync(1, cls);
        var now = DateTime.UtcNow;
        db.PupilProgresses.Add(new PupilProgress
        {
            PupilCodeId = generated[0].Id,
            QuestionScoringVersion = scoringVersion,
            LikesJson = "[]",
            DislikesJson = "[]",
            StartedAtUtc = now,
            UpdatedAtUtc = now
        });
        await db.SaveChangesAsync();
        var plain = codes.Unprotect(generated[0].CodeProtected)!;
        Assert.DoesNotContain("2V3-3RG", plain, StringComparison.OrdinalIgnoreCase);
        return new Seed(school.Id, cls.Id, plain);
    }

    private sealed record Seed(Guid SchoolId, Guid ClassId, string PlainCode);

    private sealed class PupilWelcomeWebFactory : WebWebApplicationFactory
    {
        private readonly HttpMessageHandler _api;
        private IHost? _kestrel;

        public PupilWelcomeWebFactory(HttpMessageHandler api) => _api = api;

        public string ServerAddress { get; private set; } = "";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ApiBaseUrl"] = "http://api.test/",
                    ["CLOUDFLARE_ORIGIN_SECRET"] = "",
                    ["G78ContrastQuestionsEnabled"] = "true",
                    ["JobsyAuth:Jwt:PrivateKeyPem"] = Jobsy.Core.Security.JobsyAccessToken.DevelopmentPrivateKeyPem
                });
            });
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IFeatureFlags>();
                services.AddSingleton<IFeatureFlags>(new SchoolsOnFlags());
                services.RemoveAll<IHttpClientFactory>();
                services.AddSingleton<IHttpClientFactory>(new ForwardFactory(_api));
                services.RemoveAll<JobsyApiClient>();
                services.AddScoped(sp =>
                {
                    var auth = new JobsyApiAuthHandler(
                        sp.GetRequiredService<Microsoft.AspNetCore.Http.IHttpContextAccessor>(),
                        sp.GetRequiredService<Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider>(),
                        sp,
                        sp.GetRequiredService<IConfiguration>(),
                        sp.GetRequiredService<JobsyAccessTokenIssuer>())
                    {
                        InnerHandler = new ForwardHandler(_api)
                    };
                    var http = new HttpClient(auth, disposeHandler: false)
                    {
                        BaseAddress = new Uri("http://api.test/")
                    };
                    return new JobsyApiClient(http);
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
            var addresses = _kestrel.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>();
            ServerAddress = addresses!.Addresses.First(a => a.StartsWith("http://", StringComparison.Ordinal));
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

    private sealed class SchoolsOnFlags : IFeatureFlags
    {
        private static readonly FeatureFlagSnapshot Snap = new(
            false,
            false,
            SchoolsEnabled: true,
            PupilPassportV2Enabled: true);

        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap.IsEnabled(feature));

        public void Invalidate()
        {
        }
    }

    private sealed class ForwardFactory(HttpMessageHandler api) : IHttpClientFactory, IDisposable
    {
        private readonly HttpMessageHandler _handler = new ForwardHandler(api);

        public HttpClient CreateClient(string name)
            => new(_handler, disposeHandler: false)
            {
                BaseAddress = new Uri("http://api.test/")
            };

        public void Dispose() => _handler.Dispose();
    }

    private sealed class ForwardHandler(HttpMessageHandler api) : HttpMessageHandler
    {
        private readonly HttpMessageInvoker _api = new(api, disposeHandler: false);

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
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
                var bytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
                clone.Content = new ByteArrayContent(bytes);
                foreach (var header in request.Content.Headers)
                {
                    clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            return await _api.SendAsync(clone, cancellationToken);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _api.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
