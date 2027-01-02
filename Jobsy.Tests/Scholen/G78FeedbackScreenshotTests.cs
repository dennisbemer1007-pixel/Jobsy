using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Rules;
using Jobsy.Core.Privacy;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Web.Auth;
using Jobsy.Web.Services;
using Jobsy.Tests.TestSupport;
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
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>
/// PR evidence for G78 stap 7 feedback: real Kestrel Web + test API/DB (no HTML mocks).
/// </summary>
[Collection("PlaywrightSmoke")]
public sealed class G78FeedbackScreenshotTests : IClassFixture<RoleFunctionalWebAppFactory>, IAsyncLifetime
{
    private readonly RoleFunctionalWebAppFactory _api;
    private G78FeedbackWebFactory? _web;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public G78FeedbackScreenshotTests(RoleFunctionalWebAppFactory api) => _api = api;

    public async ValueTask InitializeAsync()
    {
        Assert.Equal(0, Microsoft.Playwright.Program.Main(["install", "chromium"]));
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
        await EnableSchoolsAndPassportV2Async();
        _web = new G78FeedbackWebFactory(_api.Server.CreateHandler());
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
    public async Task Capture_real_feedback_pages_at_390_and_1280()
    {
        _ = TestContext.Current.CancellationToken;
        var outDir = OutDirectory();
        Directory.CreateDirectory(outDir);
        MirrorOutDirectory();
        var baseUrl = _web!.ServerAddress.TrimEnd('/');

        await ClearAnonymousFeedbackAsync();
        var seed = await SeedCompletedPupilsAsync(1);
        var pupilCode = seed.PlainCodes[0];

        await CapturePupilFeedbackAsync(baseUrl, seed, pupilCode, outDir);

        await ClearAnonymousFeedbackAsync();
        var few = await SeedCompletedPupilsAsync(3);
        await SubmitFeedbackForPupilsAsync(few, count: 3);
        await CaptureAdminPageAsync(baseUrl, outDir, "beheer-feedback-weinig", expectNumbers: false);

        await ClearAnonymousFeedbackAsync();
        var many = await SeedCompletedPupilsAsync(6);
        await SubmitFeedbackForPupilsAsync(many, count: 6);
        await CaptureAdminPageAsync(baseUrl, outDir, "beheer-feedback", expectNumbers: true);

        Assert.False(ContainsExampleDataMarker());
        foreach (var name in new[]
                 {
                     "leerling-feedback-leeg-390.png",
                     "leerling-feedback-leeg-1280.png",
                     "leerling-feedback-ingevuld-390.png",
                     "leerling-feedback-ingevuld-1280.png",
                     "beheer-feedback-weinig-390.png",
                     "beheer-feedback-weinig-1280.png",
                     "beheer-feedback-390.png",
                     "beheer-feedback-1280.png",
                 })
        {
            Assert.True(File.Exists(Path.Combine(outDir, name)), "Missing screenshot: " + name);
        }

        CopyScreenshotsToMirror(outDir);
    }

    private static bool ContainsExampleDataMarker()
    {
        var razor = Path.Combine(
            FindRepoRoot(),
            "Jobsy.Web/Components/Pages/Admin/Scholen/ScholenFeedbackLeerlingen.razor");
        var text = File.ReadAllText(razor);
        return text.Contains("Voorbeeldgegevens", StringComparison.Ordinal);
    }

    private async Task CapturePupilFeedbackAsync(string baseUrl, G78FeedbackSeed seed, string pupilCode, string outDir)
    {
        foreach (var (width, height, stem) in new (int W, int H, string Stem)[]
                 {
                     (390, 844, "leerling-feedback-leeg"),
                     (1280, 900, "leerling-feedback-leeg"),
                     (390, 844, "leerling-feedback-ingevuld"),
                     (1280, 900, "leerling-feedback-ingevuld"),
                 })
        {
            await using var context = await _browser!.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = width, Height = height },
            });
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(90_000);

            await PupilLoginAsync(
                page,
                $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}",
                pupilCode,
                seed.ClassId);
            await page.GotoAsync($"{baseUrl}/leerling/dit-ben-jij", new() { WaitUntil = WaitUntilState.NetworkIdle });
            await page.Locator("[data-testid=ll-g78-result-next] a[href*='feedback']").ClickAsync();
            await page.Locator("[data-testid=leerling-g78-feedback]").WaitForAsync();

            if (stem.Contains("leeg", StringComparison.Ordinal))
            {
                Assert.Equal(0, await page.Locator("input[name=overallFun]:checked").CountAsync());
                Assert.Equal(0, await page.Locator(".part-list input[type=radio]:checked").CountAsync());
                var feedbackCssLoaded = await page.EvaluateAsync<bool>(
                    """
                    () => [...document.styleSheets].some(s => {
                      try { return s.href && s.href.includes('leerling-g78-feedback.css'); }
                      catch { return false; }
                    })
                    """);
                Assert.True(feedbackCssLoaded, "Expected leerling-g78-feedback.css to load.");
                var smileyWidth = await page.Locator(".fb-smiles svg").First
                    .EvaluateAsync<double>("el => el.getBoundingClientRect().width");
                Assert.InRange(smileyWidth, 1, 64);
                var brokenPartIcons = await page.Locator(".part-list img.part-icon").EvaluateAllAsync<bool>(
                    "imgs => imgs.some(img => img.naturalWidth <= 0)");
                Assert.False(brokenPartIcons, "Expected every part icon image to load (naturalWidth > 0).");
                var bodyText = await page.Locator("[data-testid=leerling-g78-feedback]").InnerTextAsync();
                Assert.Contains("Laat dit voorlezen", bodyText, StringComparison.Ordinal);
                Assert.Contains("Welk beroep past bij jou?", bodyText, StringComparison.Ordinal);
            }
            else
            {
                await page.Locator("input[name=overallFun][value=\"4\"]").CheckAsync(new() { Force = true });
                var firstPart = page.Locator(".part-list .part-row").First;
                await firstPart.Locator("input[type=radio][value=\"leuk\"]").First.CheckAsync(new() { Force = true });
                await page.Locator("input[name=length][value=\"precies-goed\"]").CheckAsync(new() { Force = true });
                await page.Locator("input[name=recognition][value=\"ja\"]").CheckAsync(new() { Force = true });
                await page.Locator("textarea[name=tip]").FillAsync("Meer games zou leuk zijn.");
                Assert.True(await page.Locator("input[name=overallFun]:checked").CountAsync() > 0);
            }

            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(outDir, $"{stem}-{width}.png"),
                FullPage = true,
            });
        }
    }

    private async Task CaptureAdminPageAsync(string baseUrl, string outDir, string stem, bool expectNumbers)
    {
        foreach (var (width, height) in new[] { (390, 844), (1280, 900) })
        {
            await using var context = await _browser!.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = width, Height = height },
                Locale = "nl-NL",
            });
            await PlaywrightCookieConsent.AcceptAsync(context);
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(120_000);
            var route = "/admin/scholen/feedback-leerlingen";
            await page.GotoAsync(
                $"{baseUrl}/__test/staff?user={_api.AdminId:D}&role=Admin&return={Uri.EscapeDataString(route)}",
                new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await page.GotoAsync(baseUrl + route, new() { WaitUntil = WaitUntilState.NetworkIdle });
            await PlaywrightCookieConsent.AcceptOnPageAsync(page);
            await DismissConsentReacceptIfPresentAsync(page);

            if (expectNumbers)
            {
                await page.Locator(".apf-summary").WaitForAsync(new() { Timeout = 60_000 });
                await page.Locator(".apf-parts-panel").WaitForAsync();
                Assert.Equal(
                    7,
                    await page.Locator(".apf-parts-panel .apf-part-row:not(.apf-part-row--labels)").CountAsync());

                var barCount = await page.Locator(".apf-bar").CountAsync();
                Assert.True(barCount > 0);
                for (var i = 0; i < barCount; i++)
                {
                    var style = await page.Locator(".apf-bar").Nth(i).GetAttributeAsync("style");
                    Assert.False(string.IsNullOrEmpty(style));
                    Assert.False(style!.Contains(',', StringComparison.Ordinal));
                    Assert.StartsWith("width:", style, StringComparison.Ordinal);
                }

                var difficultRatio = await page.Locator(".apf-part-row")
                    .Filter(new() { HasText = "Koraalrif" })
                    .Locator(".apf-hard")
                    .EvaluateAsync<double>(
                        """
                        row => {
                          const track = row.querySelector('.apf-track');
                          const bar = row.querySelector('.apf-bar');
                          if (!track || !bar) return -1;
                          const tw = track.getBoundingClientRect().width;
                          const bw = bar.getBoundingClientRect().width;
                          if (tw <= 0) return -1;
                          return bw / tw;
                        }
                        """);
                Assert.InRange(difficultRatio, 0.14, 0.20);

                var partNameHtml = await page.Locator(".apf-part-name")
                    .Filter(new() { HasText = "Pauze-eiland" })
                    .InnerHTMLAsync();
                Assert.DoesNotContain("<em", partNameHtml, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("<a", partNameHtml, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("<mark", partNameHtml, StringComparison.OrdinalIgnoreCase);

                var uniformPartColors = await page.EvaluateAsync<bool>(
                    """
                    () => {
                      const blocks = document.querySelectorAll('.apf-part-name');
                      for (const block of blocks) {
                        const base = getComputedStyle(block).color;
                        for (const child of block.querySelectorAll('*')) {
                          if (getComputedStyle(child).color !== base) return false;
                        }
                      }
                      return blocks.length > 0;
                    }
                    """);
                Assert.True(uniformPartColors, "Expected apf-part-name text to use one color (no highlighted jij/jou).");
            }
            else
            {
                await page.Locator(".apf-empty").WaitForAsync(new() { Timeout = 60_000 });
            }

            var body = await page.Locator("body").InnerTextAsync();
            Assert.DoesNotContain("Voorbeeldgegevens", body, StringComparison.Ordinal);
            Assert.Contains("Feedback", body, StringComparison.Ordinal);
            if (expectNumbers)
            {
                Assert.Contains("Helemaal niet leuk", body, StringComparison.Ordinal);
                Assert.Contains("Precies goed", body, StringComparison.Ordinal);
                Assert.Contains("Ja, dat ben ik", body, StringComparison.Ordinal);
            }

            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(outDir, $"{stem}-{width}.png"),
                FullPage = true,
            });
        }
    }

    private async Task SubmitFeedbackForPupilsAsync(G78FeedbackSeed seed, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var overall = (i % 5) + 1;
            await SubmitFeedbackViaApiAsync(seed.SchoolId, seed.ClassId, seed.PlainCodes[i], overall, i);
        }
    }

    private async Task SubmitFeedbackViaApiAsync(Guid schoolId, Guid classId, string plainCode, int overallFun, int index)
    {
        using var client = _api.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var login = await client.PostAsJsonAsync(
            "api/pupil/login",
            new PupilLoginRequest(schoolId, classId, plainCode));
        login.EnsureSuccessStatusCode();

        var length = (index % 3) switch
        {
            0 => PupilG78FeedbackConstants.LengthTeKort,
            1 => PupilG78FeedbackConstants.LengthPreciesGoed,
            _ => PupilG78FeedbackConstants.LengthTeLang,
        };
        var recognition = (index % 4) switch
        {
            0 => PupilG78FeedbackConstants.RecognitionJa,
            1 => PupilG78FeedbackConstants.RecognitionGedeeltelijk,
            2 => PupilG78FeedbackConstants.RecognitionNee,
            _ => PupilG78FeedbackConstants.RecognitionWeetIkNiet,
        };
        var partKeys = PupilG78FeedbackConstants.PartKeysInOrder;
        var primaryKey = partKeys[index % partKeys.Count];
        var secondaryKey = partKeys[(index + 2) % partKeys.Count];
        var funPrimary = (index % 3) switch
        {
            0 => PupilG78FeedbackConstants.FunLeuk,
            1 => PupilG78FeedbackConstants.FunOke,
            _ => PupilG78FeedbackConstants.FunNietLeuk,
        };
        var parts = new List<PupilG78FeedbackPartSubmitDto>
        {
            new(primaryKey, funPrimary, index % 2 == 0),
            new(secondaryKey, PupilG78FeedbackConstants.FunOke, index % 3 == 0),
        };
        var body = new PupilG78FeedbackSubmitRequest(
            overallFun,
            length,
            recognition,
            parts,
            index % 2 == 0 ? "Tip van testleerling " + index : null);
        var response = await client.PostAsJsonAsync("api/pupil/feedback", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task EnableSchoolsAndPassportV2Async()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (row is null)
        {
            db.PlatformFeatureSettings.Add(new PlatformFeatureSettings
            {
                Id = Guid.NewGuid(),
                SchoolsEnabled = true,
                PupilPassportV2Enabled = true,
            });
        }
        else
        {
            row.SchoolsEnabled = true;
            row.PupilPassportV2Enabled = true;
        }

        var admin = await db.Users.FirstOrDefaultAsync(u => u.Id == _api.AdminId);
        if (admin is not null)
        {
            admin.TermsAcceptedAt = DateTime.UtcNow;
            admin.ConsentVersion = PrivacyConstants.CurrentConsentVersion;
        }

        await db.SaveChangesAsync();
    }

    private async Task ClearAnonymousFeedbackAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        db.AnonymousPupilFeedbackParts.RemoveRange(await db.AnonymousPupilFeedbackParts.ToListAsync());
        db.AnonymousPupilFeedbacks.RemoveRange(await db.AnonymousPupilFeedbacks.ToListAsync());
        db.AnonymousPupilFeedbackTips.RemoveRange(await db.AnonymousPupilFeedbackTips.ToListAsync());
        await db.SaveChangesAsync();
    }

    private async Task<G78FeedbackSeed> SeedCompletedPupilsAsync(int pupilCount)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var registry = scope.ServiceProvider.GetRequiredService<IPupilQuestionSetRegistry>();
        var builder = scope.ServiceProvider.GetRequiredService<IPupilResultBuilder>();
        var def = registry.Get(PupilQuestionSet.Groep78);
        var bank = def.Bank;
        var answers = bank.AllItems.ToDictionary(i => i.Id, _ => 4);
        var vakMap = PupilVakScores.AllSubjectKeys.ToDictionary(k => k, _ => (3, 3));
        var now = DateTime.UtcNow;

        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "G78 feedback screenshots " + Guid.NewGuid().ToString("N")[..8],
            City = "Test",
            AllowedEmailDomains = "[\"fb-screenshot.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(now),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = now,
            CreatedByUserId = _api.AdminId,
        };
        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "8F",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(now)),
            PupilCount = pupilCount,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = now,
            ParentalInfoConfirmedByUserId = _api.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = now,
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();

        var generated = await codes.GenerateAsync(pupilCount, cls);
        var plainCodes = new List<string>(pupilCount);
        foreach (var code in generated)
        {
            db.PupilProgresses.Add(new PupilProgress
            {
                PupilCodeId = code.Id,
                AnswersJson = JsonSerializer.Serialize(answers),
                PuzzlesJson = BuildPuzzlesJson(def, bank.AllItems.Count, completeActiveGate: true),
                VakScoresJson = PupilVakScores.Serialize(vakMap),
                CurrentIndex = bank.AllItems.Count,
                LikesJson = """["buiten","sport"]""",
                DislikesJson = """["lang-stilzitten"]""",
                DreamJobKey = PupilDreamJobFit.UndecidedKey,
                JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
                JourneyThemeChosenAtUtc = now,
                ChipsSavedAtUtc = now,
                StartedAtUtc = now.AddMinutes(-40),
                UpdatedAtUtc = now,
                CompletedAtUtc = now,
            });
            code.Status = PupilCodeStatus.Completed;
            code.FeedbackGegeven = false;
            plainCodes.Add(codes.Unprotect(code.CodeProtected)!);
        }

        await db.SaveChangesAsync();
        foreach (var code in generated)
        {
            await builder.BuildAsync(code.Id);
        }

        return new G78FeedbackSeed(school.Id, cls.Id, plainCodes);
    }

    private static string BuildPuzzlesJson(PupilQuestionSetDef def, int answered, bool completeActiveGate)
    {
        var map = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var slot in def.PuzzleSlots)
        {
            if (slot.AfterItem < answered || (completeActiveGate && slot.AfterItem <= answered))
            {
                map[slot.PuzzleKey] = (int)PupilPuzzleStatus.Done;
            }
        }

        return JsonSerializer.Serialize(map);
    }

    private static readonly PageWaitForURLOptions UrlCommitted = new()
    {
        WaitUntil = WaitUntilState.Commit,
        Timeout = 45_000,
    };

    private static async Task PupilLoginAsync(IPage page, string loginUrl, string code, Guid classId)
    {
        var classValue = classId.ToString("D");
        await page.Context.ClearCookiesAsync();
        await page.GotoAsync(loginUrl, new() { WaitUntil = WaitUntilState.DOMContentLoaded, Timeout = 90_000 });
        await page.EvaluateAsync(
            """
            ([id, code]) => new Promise((resolve, reject) => {
              const deadline = performance.now() + 20000;
              const tick = () => {
                const select = document.querySelector('select[name=classId]');
                const input = document.querySelector('input[name=code]');
                const option = select && [...select.options].find(o => o.value === id);
                if (select && input && option) {
                  option.selected = true;
                  select.value = id;
                  input.value = code;
                  const form = input.closest('form');
                  if (!form) { reject(new Error('login form missing')); return; }
                  if (typeof form.requestSubmit === 'function') form.requestSubmit();
                  else form.submit();
                  resolve('submitted');
                  return;
                }
                if (performance.now() > deadline) {
                  reject(new Error('login form missing'));
                  return;
                }
                setTimeout(tick, 50);
              };
              tick();
            })
            """,
            new[] { classValue, code });
        await page.WaitForURLAsync(
            url => url.Contains("/leerling/", StringComparison.OrdinalIgnoreCase)
                   && !url.Contains("/leerling?", StringComparison.OrdinalIgnoreCase),
            UrlCommitted);
    }

    private static async Task DismissConsentReacceptIfPresentAsync(IPage page)
    {
        var modal = page.Locator(".consent-reaccept-modal");
        if (await modal.CountAsync() == 0)
        {
            return;
        }

        await page.EvaluateAsync(
            """
            () => {
              const root = document.querySelector('.consent-reaccept-modal');
              if (!root) return;
              const input = root.querySelector('.consent-reaccept__check input');
              if (input instanceof HTMLInputElement) {
                input.checked = true;
                input.dispatchEvent(new Event('change', { bubbles: true }));
              }
              const btn = root.querySelector('.btn-compact--primary');
              if (btn instanceof HTMLElement) btn.click();
            }
            """);
        await modal.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 30_000 });
    }

    private static string OutDirectory()
    {
        var dir = Path.Combine(FindRepoRoot(), "artifacts", "g78-stap7-echt-v4");
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static void MirrorOutDirectory()
    {
        var mirror = "/opt/cursor/artifacts/g78-stap7-echt-v4";
        try
        {
            Directory.CreateDirectory(mirror);
        }
        catch
        {
            return;
        }
    }

    private static void CopyScreenshotsToMirror(string repoDir)
    {
        var mirror = "/opt/cursor/artifacts/g78-stap7-echt-v4";
        if (!Directory.Exists(mirror))
        {
            return;
        }

        foreach (var file in Directory.EnumerateFiles(repoDir, "*.png"))
        {
            File.Copy(file, Path.Combine(mirror, Path.GetFileName(file)), overwrite: true);
        }
    }

    private static string FindRepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(dir))
        {
            if (File.Exists(Path.Combine(dir, "Jobsy.sln")))
            {
                return dir;
            }

            dir = Directory.GetParent(dir)?.FullName ?? "";
        }

        return Directory.GetCurrentDirectory();
    }

    private sealed record G78FeedbackSeed(Guid SchoolId, Guid ClassId, IReadOnlyList<string> PlainCodes);

    private sealed class G78FeedbackWebFactory : WebWebApplicationFactory
    {
        private readonly HttpMessageHandler _api;
        private IHost? _kestrel;

        public string ServerAddress { get; private set; } = "";

        public G78FeedbackWebFactory(HttpMessageHandler api)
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
                    ["Lobsy:DeploymentEnvironment"] = "Acceptatie",
                });
            });
            builder.ConfigureTestServices(services =>
            {
                services.Configure<HostOptions>(o =>
                    o.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);
                services.AddSingleton<IStartupFilter>(new G78FeedbackStaffSignInFilter());
                services.RemoveAll<IFeatureFlags>();
                services.AddSingleton<IFeatureFlags>(new G78FeedbackFlags());
                services.RemoveAll<IHttpClientFactory>();
                services.AddSingleton<IHttpClientFactory>(new G78ForwardFactory(_api));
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
                        InnerHandler = new G78ForwardHandler(_api),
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

    private sealed class G78FeedbackFlags : IFeatureFlags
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

    private sealed class G78FeedbackStaffSignInFilter : IStartupFilter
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
                        role = JobsyRoles.Admin;
                    }

                    var claims = new List<Claim>
                    {
                        new(ClaimTypes.NameIdentifier, user),
                        new(ClaimTypes.Role, role),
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
                        ret = "/admin";
                    }

                    ctx.Response.Redirect(ret);
                });
                next(app);
            };
    }

    private sealed class G78ForwardFactory(HttpMessageHandler api) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name)
            => new(new G78ForwardHandler(api), disposeHandler: true) { BaseAddress = new Uri("http://api.test/") };
    }

    private sealed class G78ForwardHandler : DelegatingHandler
    {
        public G78ForwardHandler(HttpMessageHandler api) : base(api)
        {
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri is not null
                && string.Equals(request.RequestUri.Host, "api.test", StringComparison.OrdinalIgnoreCase))
            {
                request.RequestUri = new Uri($"http://localhost{request.RequestUri.PathAndQuery}");
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
