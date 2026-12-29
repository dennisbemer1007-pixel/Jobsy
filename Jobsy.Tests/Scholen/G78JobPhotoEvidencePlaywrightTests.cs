using System.Net;
using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Web.Auth;
using Jobsy.Web.Scholen;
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
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>G78 job-tile evidence: photorealistic local job photos on dream-job picks.</summary>
[Collection("PlaywrightSmoke")]
public sealed class G78JobPhotoEvidencePlaywrightTests : IClassFixture<RoleFunctionalWebAppFactory>, IAsyncLifetime
{
    private const string BrandweerPhotoPath = "/images/beroepen/";

    private static readonly string ArtifactsDir = "/opt/cursor/artifacts/g78-fotos";

    private readonly RoleFunctionalWebAppFactory _api;
    private PupilKestrelFactory? _web;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public G78JobPhotoEvidencePlaywrightTests(RoleFunctionalWebAppFactory api) => _api = api;

    public async ValueTask InitializeAsync()
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
        Directory.CreateDirectory(ArtifactsDir);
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

    [Theory(Timeout = 300_000)]
    [InlineData(390, 844, "brandweer-job-tile-390.png")]
    [InlineData(1280, 900, "brandweer-job-tile-1280.png")]
    public async Task Brandweer_job_pick_shows_young_job_photo(int width, int height, string fileName)
    {
        _ = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync();
        var seed = await SeedCompletedG78Async(PupilDreamJobFit.UndecidedKey);
        var baseUrl = EnsureWeb();

        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(90_000);

        await page.Context.ClearCookiesAsync();
        await LoginAsync(
            page,
            $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}",
            seed.PlainCode,
            seed.ClassId);

        await page.GotoAsync($"{baseUrl}/leerling/droombaan?pick=1", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("[data-testid=ll-g78-job-picks]").WaitForAsync();

        Assert.True(await page.Locator(".ll-g78-shell").CountAsync() > 0, "Expected G78 shell wrapper for styled job tiles.");

        var brandweerPick = page.Locator(
            "[data-testid=ll-g78-job-picks] label.jpick:has(img[src*='/images/beroepen/'])")
            .Filter(new() { HasText = "Brandweer" });
        await brandweerPick.WaitForAsync();
        Assert.Equal(1, await brandweerPick.CountAsync());

        var img = brandweerPick.Locator(".jpick-paint img").First;
        await img.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });

        var src = await img.GetAttributeAsync("src");
        Assert.False(string.IsNullOrWhiteSpace(src));
        Assert.Contains(BrandweerPhotoPath, src!, StringComparison.OrdinalIgnoreCase);
        Assert.True(await brandweerPick.Locator(".jpick-paint--esco").CountAsync() > 0);

        await img.EvaluateAsync(
            "el => new Promise((resolve, reject) => {"
            + "if (el.complete && el.naturalWidth > 0) { resolve(true); return; }"
            + "el.addEventListener('load', () => resolve(true), { once: true });"
            + "el.addEventListener('error', () => reject(new Error('image load error')), { once: true });"
            + "})");

        var naturalWidth = await img.EvaluateAsync<int>("el => el.naturalWidth");
        Assert.True(naturalWidth > 0, "Brandweer job photo naturalWidth should be > 0.");

        var expectedPath = PupilGroep78JobPaint.PickCardImagePath("brandweer", out var escoPhoto);
        Assert.True(escoPhoto);
        Assert.Contains(BrandweerPhotoPath, expectedPath, StringComparison.OrdinalIgnoreCase);

        var btnRadius = await page
            .Locator(".ll-dream-pick .btn.btn-main")
            .EvaluateAsync<string>("el => getComputedStyle(el).borderRadius");
        Assert.False(string.Equals(btnRadius, "0px", StringComparison.Ordinal), "Styled primary button expected.");

        await brandweerPick.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactsDir, fileName)
        });

        await page.CloseAsync();
    }

    [Theory(Timeout = 300_000)]
    [InlineData(390, 844, "bioloog-job-tile-390.png")]
    [InlineData(1280, 900, "bioloog-job-tile-1280.png")]
    public async Task Bioloog_job_pick_shows_young_worker_photo(int width, int height, string fileName)
    {
        _ = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync();
        var seed = await SeedCompletedG78Async(PupilDreamJobFit.UndecidedKey);
        var baseUrl = EnsureWeb();

        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(90_000);

        await page.Context.ClearCookiesAsync();
        await LoginAsync(
            page,
            $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}",
            seed.PlainCode,
            seed.ClassId);

        await page.GotoAsync($"{baseUrl}/leerling/droombaan?pick=1", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("[data-testid=ll-g78-job-picks]").WaitForAsync();

        var bioloogPick = page.Locator(
                "[data-testid=ll-g78-job-picks] label.jpick:has(img[src*='/leerling/werelden/img/jobs/'])")
            .Filter(new() { HasText = "Bioloog" });
        await bioloogPick.WaitForAsync();
        Assert.Equal(1, await bioloogPick.CountAsync());

        var img = bioloogPick.Locator(".jpick-paint img").First;
        await img.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });

        var src = await img.GetAttributeAsync("src");
        Assert.False(string.IsNullOrWhiteSpace(src));
        Assert.Contains("/leerling/werelden/img/jobs/bioloog.webp", src!, StringComparison.OrdinalIgnoreCase);

        await img.EvaluateAsync(
            "el => new Promise((resolve, reject) => {"
            + "if (el.complete && el.naturalWidth > 0) { resolve(true); return; }"
            + "el.addEventListener('load', () => resolve(true), { once: true });"
            + "el.addEventListener('error', () => reject(new Error('image load error')), { once: true });"
            + "})");

        var expectedPath = PupilGroep78JobPaint.PickCardImagePath("bioloog", out var escoPhoto);
        Assert.True(escoPhoto);
        Assert.Contains("jobs/bioloog.webp", expectedPath, StringComparison.OrdinalIgnoreCase);
        Assert.False(PupilGroep78JobPaint.UseEscoContainFrame("bioloog"));
        Assert.Equal(0, await bioloogPick.Locator(".jpick-paint--esco").CountAsync());
        var objectFit = await img.EvaluateAsync<string>("el => getComputedStyle(el).objectFit");
        Assert.Equal("cover", objectFit);

        await bioloogPick.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactsDir, fileName)
        });

        await page.CloseAsync();
    }

    [Theory(Timeout = 300_000)]
    [InlineData(1280, 900)]
    public async Task Young_worker_override_tiles_fill_paint_with_cover_not_esco_mat(int width, int height)
    {
        _ = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync();
        var seed = await SeedCompletedG78Async(PupilDreamJobFit.UndecidedKey);
        var baseUrl = EnsureWeb();

        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(90_000);

        await page.Context.ClearCookiesAsync();
        await LoginAsync(
            page,
            $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}",
            seed.PlainCode,
            seed.ClassId);

        await page.GotoAsync($"{baseUrl}/leerling/droombaan?pick=1", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("[data-testid=ll-g78-job-picks]").WaitForAsync();

        foreach (var jobKey in PupilG78JobPhotoCatalog.YoungWorkerOverrideKeys.OrderBy(k => k, StringComparer.Ordinal))
        {
            var pick = page.Locator(
                    $"[data-testid=ll-g78-job-picks] label.jpick:has(img[src*='/leerling/werelden/img/jobs/{jobKey}.webp'])")
                .First;
            if (await pick.CountAsync() == 0)
            {
                continue;
            }

            Assert.Equal(0, await pick.Locator(".jpick-paint--esco").CountAsync());
            var img = pick.Locator(".jpick-paint img").First;
            var objectFit = await img.EvaluateAsync<string>("el => getComputedStyle(el).objectFit");
            Assert.Equal("cover", objectFit);
        }

        await page.CloseAsync();
    }

    [Theory(Timeout = 300_000)]
    [InlineData(390, 844, "droombaan-job-picks-390.png")]
    [InlineData(1280, 900, "droombaan-job-picks-1280.png")]
    public async Task Droombaan_job_picks_show_webp_photos(int width, int height, string fileName)
    {
        _ = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync();
        var seed = await SeedCompletedG78Async(PupilDreamJobFit.UndecidedKey);
        var baseUrl = EnsureWeb();

        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(90_000);

        await page.Context.ClearCookiesAsync();
        await LoginAsync(
            page,
            $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}",
            seed.PlainCode,
            seed.ClassId);

        await page.GotoAsync($"{baseUrl}/leerling/droombaan?pick=1", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("[data-testid=ll-g78-job-picks]").WaitForAsync();

        var imgs = page.Locator("[data-testid=ll-g78-job-picks] .jpick-paint img");
        Assert.True(await imgs.CountAsync() >= 5);
        var pickSrcs = await page.Locator("[data-testid=ll-g78-job-picks]").EvaluateAsync<string[]>(
            "root => [...root.querySelectorAll('.jpick-paint img')].map(e => e.getAttribute('src') || '')");
        Assert.All(pickSrcs, src =>
        {
            Assert.False(string.IsNullOrWhiteSpace(src));
            Assert.EndsWith(".webp", src, StringComparison.OrdinalIgnoreCase);
        });

        await page.Locator("[data-testid=ll-g78-job-picks]").ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactsDir, fileName)
        });

        await page.CloseAsync();
    }

    [Theory(Timeout = 300_000)]
    [InlineData(390, 844, "paspoort-job-photos-390.png")]
    [InlineData(1280, 900, "paspoort-job-photos-1280.png")]
    public async Task Paspoort_shows_embedded_job_photos(int width, int height, string fileName)
    {
        _ = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync();
        await EnablePassportV2Async();
        var seed = await SeedCompletedG78Async("dierenarts", PupilJourneyTheme.ZeeExpeditie);
        var baseUrl = EnsureWeb();

        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(90_000);

        await page.Context.ClearCookiesAsync();
        await LoginAsync(
            page,
            $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}",
            seed.PlainCode,
            seed.ClassId);

        await page.GotoAsync($"{baseUrl}/leerling/paspoort", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.Locator("[data-testid=leerling-paspoort-page]").WaitForAsync();

        await page.Locator(".lp-g78__jobs .lp-g78__job").First.WaitForAsync();
        Assert.True(await page.Locator(".lp-g78__jobs .lp-g78__job").CountAsync() >= 1);

        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactsDir, fileName),
            FullPage = true
        });

        await page.CloseAsync();
    }

    [Theory(Timeout = 300_000)]
    [InlineData(390, 844, "dit-ben-jij-jobs-390.png")]
    [InlineData(1280, 900, "dit-ben-jij-jobs-1280.png")]
    public async Task Dit_ben_jij_result_jobs_use_webp(int width, int height, string fileName)
    {
        _ = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync();
        var seed = await SeedCompletedG78Async(PupilDreamJobFit.UndecidedKey);
        var baseUrl = EnsureWeb();

        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(90_000);

        await page.Context.ClearCookiesAsync();
        await LoginAsync(
            page,
            $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}",
            seed.PlainCode,
            seed.ClassId);

        await page.GotoAsync($"{baseUrl}/leerling/dit-ben-jij", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.Locator("[data-testid=ll-g78-result-jobs]").WaitForAsync();

        var jobImgs = page.Locator("[data-testid=ll-g78-result-jobs] .dbj-job-card__img");
        Assert.Equal(4, await jobImgs.CountAsync());
        var jobSrcs = await page.Locator("[data-testid=ll-g78-result-jobs]").EvaluateAsync<string[]>(
            "root => [...root.querySelectorAll('.dbj-job-card__img')].map(e => e.getAttribute('src') || '')");
        Assert.All(jobSrcs, src =>
        {
            Assert.True(
                src.StartsWith("/leerling/werelden/img/jobs/", StringComparison.Ordinal)
                || src.StartsWith("/images/beroepen/", StringComparison.Ordinal),
                $"Unexpected job image src: {src}");
            Assert.EndsWith(".webp", src, StringComparison.OrdinalIgnoreCase);
        });

        await page.Locator("[data-testid=ll-g78-result-jobs]").ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactsDir, fileName)
        });

        await page.CloseAsync();
    }

    private string EnsureWeb()
    {
        if (_web is not null)
        {
            return _web.ServerAddress.TrimEnd('/');
        }

        _web = new PupilKestrelFactory(_api.Server.CreateHandler());
        _ = _web.CreateClient();
        return _web.ServerAddress.TrimEnd('/');
    }

    private static readonly PageWaitForURLOptions UrlCommitted = new()
    {
        WaitUntil = WaitUntilState.Commit,
        Timeout = 45_000
    };

    private static async Task LoginAsync(IPage page, string loginUrl, string code, Guid classId)
    {
        var classValue = classId.ToString("D");
        await page.Context.ClearCookiesAsync();
        await page.GotoAsync(loginUrl, new() { WaitUntil = WaitUntilState.DOMContentLoaded, Timeout = 90_000 });
        var gate = await page.EvaluateAsync<string>(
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

        if (string.Equals(gate, "already", StringComparison.Ordinal))
        {
            var origin = new Uri(loginUrl).GetLeftPart(UriPartial.Authority);
            await page.GotoAsync(origin + "/leerling/reis", new() { WaitUntil = WaitUntilState.Commit, Timeout = 45_000 });
        }

        await page.WaitForURLAsync(
            url => url.Contains("/leerling/wereld", StringComparison.OrdinalIgnoreCase)
                || url.Contains("/leerling/start", StringComparison.OrdinalIgnoreCase)
                || url.Contains("/leerling/reis", StringComparison.OrdinalIgnoreCase)
                || url.Contains("/leerling/dit-ben-jij", StringComparison.OrdinalIgnoreCase)
                || url.Contains("/leerling/droombaan", StringComparison.OrdinalIgnoreCase),
            UrlCommitted);

        if (page.Url.Contains("/leerling/wereld", StringComparison.OrdinalIgnoreCase))
        {
            await page.Locator("[data-testid=ll-wereld-zee]").ClickAsync();
            await page.WaitForURLAsync(
                url => url.Contains("/leerling/start", StringComparison.OrdinalIgnoreCase)
                    || url.Contains("/leerling/reis", StringComparison.OrdinalIgnoreCase),
                UrlCommitted);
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
                SchoolsEnabled = true
            });
        }
        else
        {
            row.SchoolsEnabled = true;
        }

        await db.SaveChangesAsync();
    }

    private async Task EnablePassportV2Async()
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
                PupilPassportV2Enabled = true
            });
        }
        else
        {
            row.PupilPassportV2Enabled = true;
        }

        await db.SaveChangesAsync();
    }

    private async Task<Seed> SeedCompletedG78Async(string dreamJobKey, string? journeyThemeKey = PupilJourneyTheme.ZeeExpeditie)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "G78 photo " + Guid.NewGuid().ToString("N")[..6],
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
            Name = "8A",
            Level = SchoolLevel.Groep78,
            Year = 8,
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
        var code = generated[0];
        var registry = scope.ServiceProvider.GetRequiredService<IPupilQuestionSetRegistry>();
        var def = registry.Get(PupilQuestionSet.Groep78);
        var bank = def.Bank;
        var answers = bank.AllItems.ToDictionary(i => i.Id, _ => 4);
        var vakMap = PupilVakScores.AllSubjectKeys.ToDictionary(k => k, _ => (3, 3));
        var now = DateTime.UtcNow;
        db.PupilProgresses.Add(new PupilProgress
        {
            PupilCodeId = code.Id,
            AnswersJson = System.Text.Json.JsonSerializer.Serialize(answers),
            PuzzlesJson = BuildPuzzlesJson(def, bank.AllItems.Count, completeActiveGate: true),
            VakScoresJson = PupilVakScores.Serialize(vakMap),
            CurrentIndex = bank.AllItems.Count,
            LikesJson = """["buiten","sport","natuur","dieren"]""",
            DislikesJson = """["lang-stilzitten"]""",
            DreamJobKey = dreamJobKey,
            JourneyThemeKey = journeyThemeKey,
            JourneyThemeChosenAtUtc = string.IsNullOrWhiteSpace(journeyThemeKey) ? null : now,
            ChipsSavedAtUtc = now,
            StartedAtUtc = now.AddMinutes(-30),
            UpdatedAtUtc = now,
            CompletedAtUtc = now
        });
        code.Status = PupilCodeStatus.Completed;
        await db.SaveChangesAsync();
        var builder = scope.ServiceProvider.GetRequiredService<IPupilResultBuilder>();
        await builder.BuildAsync(code.Id);
        var resultEntity = await db.PupilResults.AsNoTracking().SingleAsync(r => r.PupilCodeId == code.Id);
        var progressEntity = await db.PupilProgresses.AsNoTracking().SingleAsync(p => p.PupilCodeId == code.Id);
        var vak = PupilVakScores.Parse(progressEntity.VakScoresJson);
        var topKeys = PupilG78CareerScoring.TopJobKeys(resultEntity, progressEntity, vak);
        Assert.Contains(
            "brandweer",
            topKeys,
            StringComparer.OrdinalIgnoreCase);
        return new Seed(school.Id, cls.Id, codes.Unprotect(code.CodeProtected)!);
    }

    private static string BuildPuzzlesJson(PupilQuestionSetDef def, int answered, bool completeActiveGate)
    {
        var map = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var slot in def.PuzzleSlots)
        {
            if (slot.AfterItem < answered
                || (completeActiveGate && slot.AfterItem <= answered))
            {
                map[slot.PuzzleKey] = (int)PupilPuzzleStatus.Done;
            }
        }

        return System.Text.Json.JsonSerializer.Serialize(map);
    }

    private sealed record Seed(Guid SchoolId, Guid ClassId, string PlainCode);

    private sealed class PupilKestrelFactory : WebWebApplicationFactory
    {
        private readonly HttpMessageHandler _api;
        private IHost? _kestrel;

        public PupilKestrelFactory(HttpMessageHandler api) => _api = api;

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
                services.AddSingleton<IStartupFilter, StaffTestSignInFilter>();
                services.RemoveAll<IFeatureFlags>();
                services.AddSingleton<IFeatureFlags>(new SchoolsOnFlags());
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
                        new(JobsyClaimTypes.MfaVerified, "1")
                    };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await ctx.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(identity));
                    var ret = ctx.Request.Query["return"].ToString();
                    if (string.IsNullOrWhiteSpace(ret) || !ret.StartsWith('/') || ret.StartsWith("//", StringComparison.Ordinal))
                    {
                        ret = "/";
                    }

                    ctx.Response.Redirect(ret);
                });
                next(app);
            };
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
