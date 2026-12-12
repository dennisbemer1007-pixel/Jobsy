using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Tests;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>SSR evidence for lobster dock clearance (390 + 1280). Set JOBSY_CAPTURE_LOBSTER_CLEAR=1.</summary>
public sealed class LobsterCoachOverlapEvidenceTests
{
    [Fact]
    public async Task Vakken_p2_mobile_layout_full_width_and_no_lobster_overlap_at_390()
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var repoRoot = TestRepo.FindRoot();
        var culture = PupilWelcomeG78Harness.CreateCulture();
        var registry = PupilWelcomeG78Harness.QuestionSetRegistry;
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var scores = new Dictionary<string, (int Leuk, int Goed)>(StringComparer.Ordinal);
        foreach (var key in PupilVakScores.KeysForUiPage(2))
        {
            scores[key] = (3, 4);
        }

        var reisState = new PupilProgressStateDto(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "2A",
            "K4M-7XP",
            PupilCodeStatus.InProgress,
            0,
            def.Bank.AllItems.Count,
            0,
            0,
            false,
            def.Bank.AllItems[0].Id,
            def.Bank.AllItems[0].WorldKey,
            new Dictionary<string, int>(),
            true,
            false,
            false,
            false,
            false,
            [],
            [],
            null,
            null,
            PupilQuestionSet.Groep78,
            JourneyThemeKey: PupilJourneyTheme.ZeeExpeditie);
        var html = RenderPage(
            culture,
            PupilVakkenSsrHtml.BuildBody(
                reisState,
                culture,
                2,
                scores,
                "",
                "/leerling/vakken/save",
                null,
                groep78: true,
                PupilJourneyTheme.ZeeExpeditie,
                registry),
            "/leerling/vakken?page=2",
            PupilJourneyTheme.ZeeExpeditie);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 390, Height = 844 },
            ReducedMotion = ReducedMotion.Reduce,
        });
        var page = await context.NewPageAsync();
        await PrepareLoadedPageAsync(page, repoRoot, "/leerling/vakken", html);
        await AssertMobileLobsterLayoutAsync(page);
        var scaleRows = page.Locator(".ll-vt-q");
        var rowCount = await scaleRows.CountAsync();
        Assert.True(rowCount > 0);
        for (var i = 0; i < rowCount; i++)
        {
            var row = scaleRows.Nth(i);
            var btnBox = await row.Locator(".ll-vt-scale-btn").Last.BoundingBoxAsync();
            var highLabel = row.Locator(".ll-vt-ends span").Last;
            var highLabelBox = await highLabel.BoundingBoxAsync();
            Assert.NotNull(btnBox);
            Assert.NotNull(highLabelBox);
            var labelCenter = highLabelBox!.X + highLabelBox.Width / 2;
            var btnCenter = btnBox!.X + btnBox.Width / 2;
            Assert.InRange(Math.Abs(labelCenter - btnCenter), 0, btnBox.Width * 0.6);
        }
    }

    [Fact]
    public async Task Route_start_mobile_layout_full_width_and_no_lobster_overlap_at_390()
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var repoRoot = TestRepo.FindRoot();
        var culture = PupilWelcomeG78Harness.CreateCulture();
        var registry = PupilWelcomeG78Harness.QuestionSetRegistry;
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var html = RenderPage(
            culture,
            PupilGroep78RouteSsrHtml.BuildBody(def, culture, PupilJourneyTheme.ZeeExpeditie),
            "/leerling/start",
            PupilJourneyTheme.ZeeExpeditie);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 390, Height = 844 },
            ReducedMotion = ReducedMotion.Reduce,
        });
        var page = await context.NewPageAsync();
        await PrepareLoadedPageAsync(page, repoRoot, "/leerling/start", html);
        await AssertMobileLobsterLayoutAsync(page);
    }

    [Fact]
    public async Task Vraag_mobile_layout_full_width_and_no_lobster_overlap_at_390()
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var repoRoot = TestRepo.FindRoot();
        var culture = PupilWelcomeG78Harness.CreateCulture();
        var registry = PupilWelcomeG78Harness.QuestionSetRegistry;
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var firstItem = def.Bank.AllItems[0];
        var reisState = new PupilProgressStateDto(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "2A",
            "K4M-7XP",
            PupilCodeStatus.InProgress,
            0,
            def.Bank.AllItems.Count,
            0,
            0,
            false,
            firstItem.Id,
            firstItem.WorldKey,
            new Dictionary<string, int>(),
            true,
            false,
            false,
            false,
            false,
            [],
            [],
            null,
            null,
            PupilQuestionSet.Groep78,
            JourneyThemeKey: PupilJourneyTheme.ZeeExpeditie);
        var html = RenderPage(
            culture,
            PupilReisSsrHtml.BuildBody(
                reisState,
                def,
                culture,
                registry,
                "",
                "/leerling/reis/answer",
                null,
                groep78: true,
                PupilJourneyTheme.ZeeExpeditie),
            "/leerling/reis",
            PupilJourneyTheme.ZeeExpeditie);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 390, Height = 844 },
            ReducedMotion = ReducedMotion.Reduce,
        });
        var page = await context.NewPageAsync();
        await PrepareLoadedPageAsync(page, repoRoot, "/leerling/reis", html);
        await AssertMobileLobsterLayoutAsync(page);
    }

    [Fact]
    public async Task Capture_lobster_coach_overlap_evidence()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("JOBSY_CAPTURE_LOBSTER_CLEAR"), "1", StringComparison.Ordinal))
        {
            return;
        }

        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var repoRoot = TestRepo.FindRoot();
        var culture = PupilWelcomeG78Harness.CreateCulture();
        var registry = PupilWelcomeG78Harness.QuestionSetRegistry;
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var artifactDir = Path.Combine("/opt/cursor/artifacts", "lobster-coach-clear");
        Directory.CreateDirectory(artifactDir);

        using var playwright = await Playwright.CreateAsync();
        var firstItem = def.Bank.AllItems[0];
        var reisState = new PupilProgressStateDto(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "2A",
            "K4M-7XP",
            PupilCodeStatus.InProgress,
            0,
            def.Bank.AllItems.Count,
            0,
            0,
            false,
            firstItem.Id,
            firstItem.WorldKey,
            new Dictionary<string, int>(),
            true,
            false,
            false,
            false,
            false,
            [],
            [],
            null,
            null,
            PupilQuestionSet.Groep78,
            JourneyThemeKey: PupilJourneyTheme.ZeeExpeditie);
        foreach (var (width, height, tag) in new[] { (390, 844, "390"), (1280, 900, "1280") })
        {
            await CaptureAsync(
                playwright,
                repoRoot,
                "/leerling/start",
                RenderPage(
                    culture,
                    PupilGroep78RouteSsrHtml.BuildBody(def, culture, PupilJourneyTheme.ZeeExpeditie),
                    "/leerling/start",
                    PupilJourneyTheme.ZeeExpeditie),
                Path.Combine(artifactDir, $"leerling-route-start-{tag}.png"),
                width,
                height);

            var scores = new Dictionary<string, (int Leuk, int Goed)>(StringComparer.Ordinal);
            foreach (var key in PupilVakScores.KeysForUiPage(2))
            {
                scores[key] = (3, 4);
            }

            await CaptureAsync(
                playwright,
                repoRoot,
                "/leerling/vakken",
                RenderPage(
                    culture,
                    PupilVakkenSsrHtml.BuildBody(
                        reisState,
                        culture,
                        2,
                        scores,
                        "",
                        "/leerling/vakken/save",
                        null,
                        groep78: true,
                        PupilJourneyTheme.ZeeExpeditie,
                        registry),
                    "/leerling/vakken?page=2",
                    PupilJourneyTheme.ZeeExpeditie),
                Path.Combine(artifactDir, $"leerling-vakken-p2-{tag}.png"),
                width,
                height);

            await CaptureAsync(
                playwright,
                repoRoot,
                "/leerling/reis",
                RenderPage(
                    culture,
                    PupilReisSsrHtml.BuildBody(
                        reisState,
                        def,
                        culture,
                        registry,
                        "",
                        "/leerling/reis/answer",
                        null,
                        groep78: true,
                        PupilJourneyTheme.ZeeExpeditie),
                    "/leerling/reis",
                    PupilJourneyTheme.ZeeExpeditie),
                Path.Combine(artifactDir, $"leerling-vraag-{tag}.png"),
                width,
                height);
        }
    }

    private static string RenderPage(CultureState culture, string body, string routePath, string? themeKey)
        => PupilLeerlingSsrFrame.RenderDocument(new PupilLeerlingSsrDocumentOptions
        {
            PageTitle = culture["Leerling.Reis.DocumentTitle"],
            BodyHtml = body,
            Pupil = PupilWelcomeG78Harness.DemoPupil(),
            RoutePath = routePath,
            UseGroep78Shell = true,
            JourneyThemeKey = themeKey,
            HasLobsterCoach = true,
            ShowPause = true,
            IncludeJourneyScripts = true,
        });

    private static string PrepareHtmlForPlaywright(string html, string routePath)
    {
        const string baseTag = "<base href=\"http://127.0.0.1/\" />";
        if (!html.Contains("<base ", StringComparison.OrdinalIgnoreCase))
        {
            html = html.Replace(
                "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />",
                "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />" + baseTag,
                StringComparison.Ordinal);
        }

        var themeLinks = new StringBuilder();
        foreach (var href in PageAssetCatalog.LeerlingGroep78ThemeStylesheets(routePath))
        {
            themeLinks.Append("<link rel=\"stylesheet\" href=\"");
            themeLinks.Append(href);
            themeLinks.Append("\" />");
        }

        return html.Replace("</head>", themeLinks + "</head>", StringComparison.Ordinal);
    }

    private static async Task CaptureAsync(
        IPlaywright playwright,
        string repoRoot,
        string routePath,
        string html,
        string path,
        int width,
        int height)
    {
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            ReducedMotion = ReducedMotion.Reduce,
        });
        var page = await context.NewPageAsync();
        await PrepareLoadedPageAsync(page, repoRoot, routePath, html);
        if (width <= 600)
        {
            await AssertMobileLobsterLayoutAsync(page);
        }

        await page.EvaluateAsync(
            """
            () => {
              try {
                for (const k of Object.keys(sessionStorage)) {
                  if (k.startsWith('ll.lob.')) sessionStorage.removeItem(k);
                }
              } catch (e) { /* ok */ }
              const talk = document.querySelector('[data-lob-talk]');
              if (talk) talk.classList.remove('is-open');
            }
            """);
        await page.WaitForTimeoutAsync(300);
        await page.ScreenshotAsync(new() { Path = path, FullPage = true });
    }

    private static async Task AssertMobileLobsterLayoutAsync(IPage page)
    {
        await page.EvaluateAsync(
            """
            () => {
              try {
                for (const k of Object.keys(sessionStorage)) {
                  if (k.startsWith('ll.lob.')) sessionStorage.removeItem(k);
                }
              } catch (e) { /* ok */ }
              const talk = document.querySelector('[data-lob-talk]');
              if (talk) talk.classList.remove('is-open');
            }
            """);
        await page.WaitForTimeoutAsync(150);
        await page.EvaluateAsync(
            """
            () => {
              const root = document.scrollingElement || document.documentElement;
              root.scrollTop = root.scrollHeight;
            }
            """);
        await page.WaitForTimeoutAsync(200);
        Assert.True(await AssertMainContentWidthAsync(page, 0.9));
        Assert.False(await LobsterOverlapsInteractiveAsync(page));
        Assert.False(await LobsterOverlapsScaleButtonsAsync(page));
    }

    private static Task<bool> AssertMainContentWidthAsync(IPage page, double minFraction)
        => page.EvaluateAsync<bool>(
            """
            (minFraction) => {
              const wrap =
                document.querySelector('[data-testid="leerling-vakken"]') ||
                document.querySelector('.card.rk') ||
                document.querySelector('.card.ll-question') ||
                document.querySelector('.ll-g78-vakken-wrap') ||
                document.querySelector('.ll-g78-shell > .wrap');
              if (!wrap) return false;
              const style = getComputedStyle(wrap);
              const padEnd = parseFloat(style.paddingInlineEnd) || 0;
              if (padEnd > window.innerWidth * 0.06) return false;
              const r = wrap.getBoundingClientRect();
              if (r.width <= 0) return false;
              const rightGutter = Math.max(0, window.innerWidth - r.right);
              if (rightGutter > window.innerWidth * 0.08) return false;
              return r.width >= window.innerWidth * minFraction;
            }
            """,
            minFraction);

    private static Task<bool> LobsterOverlapsInteractiveAsync(IPage page)
        => page.EvaluateAsync<bool>(
            """
            () => {
              const coach = document.querySelector('[data-lob-coach]');
              if (!coach) return false;
              const btn = coach.querySelector('.lob-btn');
              if (!btn) return false;
              const dock = btn.getBoundingClientRect();
              const dockRects = [dock];
              const talk = coach.querySelector('.lob-talk');
              if (talk && talk.classList.contains('is-open')) dockRects.push(talk.getBoundingClientRect());
              const sel = [
                'main a[href], main button, main input, main select, main textarea',
                '.ll-g78-shell a[href], .ll-g78-shell button, .ll-g78-shell input',
                '.ll-vt-scale-btn, .qfoot button, .qfoot a, .ll-vt-next, .ll-vakken-g78-foot button',
                '.rk-go, .rk-stops a, .btn-main, .btn-ghost',
              ].join(', ');
              const els = document.querySelectorAll(sel);
              for (const el of els) {
                if (coach.contains(el)) continue;
                const b = el.getBoundingClientRect();
                if (b.width === 0 || b.height === 0) continue;
                if (b.bottom <= dock.top + 6) continue;
                for (const r of dockRects) {
                  if (r.width === 0 && r.height === 0) continue;
                  if (b.left < r.right && b.right > r.left && b.top < r.bottom && b.bottom > r.top) return true;
                }
              }
              return false;
            }
            """);

    private static async Task PrepareLoadedPageAsync(IPage page, string repoRoot, string routePath, string html)
    {
        html = PrepareHtmlForPlaywright(html, routePath);
        page.SetDefaultTimeout(90_000);
        await G78ContrastScreenshotHarness.InstallWwwrootRoutingAsync(page, repoRoot);
        var documentUrl = new Uri($"http://127.0.0.1{routePath}");
        await page.RouteAsync(documentUrl.ToString(), async route =>
            await route.FulfillAsync(new() { Body = html, ContentType = "text/html; charset=utf-8" }));
        await page.GotoAsync(documentUrl.ToString(), new() { WaitUntil = WaitUntilState.Load });
        await WaitForVisualAssetsAsync(page);
        await page.WaitForFunctionAsync(
            """
            () => {
              const visible = (el) => el && el.getClientRects().length > 0;
              if (visible(document.querySelector("[data-lob-coach] .lob-body"))) return true;
              if (visible(document.querySelector("[data-testid=ll-g78-coach-mobile]"))) return true;
              return visible(document.querySelector("[data-testid=ll-g78-coach]"));
            }
            """,
            null,
            new() { Timeout = 60_000 });
    }

    private static Task<bool> LobsterOverlapsScaleButtonsAsync(IPage page)
        => page.EvaluateAsync<bool>(
            """
            () => {
              const dockBtn = document.querySelector("[data-lob-coach] .lob-btn");
              if (!dockBtn) return false;
              const dr = dockBtn.getBoundingClientRect();
              const btns = document.querySelectorAll(".ll-vt-scale-btn");
              for (const scaleBtn of btns) {
                const br = scaleBtn.getBoundingClientRect();
                if (br.width === 0 || br.height === 0) continue;
                if (br.bottom <= dr.top + 6) continue;
                if (br.left < dr.right && br.right > dr.left && br.top < dr.bottom && br.bottom > dr.top) return true;
              }
              return false;
            }
            """);

    private static async Task WaitForVisualAssetsAsync(IPage page)
    {
        await page.WaitForFunctionAsync(
            """
            async () => {
              const imgs = Array.from(document.images).filter(
                (img) => img.getAttribute('src') && !img.getAttribute('src').startsWith('data:')
              );
              await Promise.all(imgs.map((img) => {
                if (img.complete && img.naturalWidth > 0) return Promise.resolve();
                return new Promise((resolve, reject) => {
                  img.addEventListener('load', () => resolve(), { once: true });
                  img.addEventListener('error', () => reject(new Error('img failed: ' + img.src)), { once: true });
                });
              }));
              return imgs.every((img) => img.complete && img.naturalWidth > 0);
            }
            """,
            null,
            new() { Timeout = 90_000 });
        try
        {
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15_000 });
        }
        catch (TimeoutException)
        {
            // Fonts or long-poll are optional for static SSR evidence.
        }
    }
}
