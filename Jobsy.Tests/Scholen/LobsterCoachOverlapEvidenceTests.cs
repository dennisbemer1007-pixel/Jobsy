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
    public async Task Vakken_p2_scale_buttons_do_not_overlap_lobster_dock_at_390()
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
        Assert.False(await LobsterOverlapsScaleButtonsAsync(page));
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
        if (path.Contains("vakken-p2", StringComparison.Ordinal))
        {
            Assert.False(await LobsterOverlapsScaleButtonsAsync(page));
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
        await page.ScreenshotAsync(new() { Path = path, FullPage = false });
    }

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
              const btn = document.querySelector("[data-lob-coach] .lob-btn");
              if (!btn) return false;
              const dr = btn.getBoundingClientRect();
              const btns = document.querySelectorAll(".ll-vt-scale-btn");
              for (const btn of btns) {
                const br = btn.getBoundingClientRect();
                if (br.width === 0 || br.height === 0) continue;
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
