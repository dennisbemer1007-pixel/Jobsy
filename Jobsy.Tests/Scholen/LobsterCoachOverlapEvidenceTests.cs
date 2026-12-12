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
                culture,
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
                culture,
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
                culture,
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

    private static async Task CaptureAsync(
        IPlaywright playwright,
        string repoRoot,
        CultureState culture,
        string html,
        string path,
        int width,
        int height)
    {
        _ = culture;
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
        });
        var page = await context.NewPageAsync();
        await PupilWelcomeG78Harness.SetupWwwrootRoutingAsync(page, repoRoot);
        await page.SetContentAsync(html, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        foreach (var url in PageAssetCatalog.StylesheetsForPupilSsr("/leerling/reis")
                     .Concat(PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/reis")))
        {
            var disk = Path.Combine(
                repoRoot,
                "Jobsy.Web",
                "wwwroot",
                url.Split('?')[0].TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(disk))
            {
                await page.AddStyleTagAsync(new() { Path = disk });
            }
        }

        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
        foreach (var script in new[]
                 {
                     "js/jobsy-dom-safe.js",
                     "js/read-aloud.js",
                     "js/leerling-journey-ssr.js",
                     "js/leerling-g78-lobster.js",
                 })
        {
            await page.AddScriptTagAsync(new() { Path = Path.Combine(wwwroot, script) });
        }

        await page.WaitForFunctionAsync(
            """
            () => {
              const visible = (el) => el && el.getClientRects().length > 0;
              const lob = document.querySelector("[data-lob-coach]");
              if (visible(lob)) return true;
              const mob = document.querySelector("[data-testid=ll-g78-coach-mobile] .guide");
              if (visible(mob)) return true;
              const desk = document.querySelector("[data-testid=ll-g78-coach]");
              return visible(desk);
            }
            """,
            null,
            new() { Timeout = 60_000 });
        await page.WaitForTimeoutAsync(500);
        await page.ScreenshotAsync(new() { Path = path, FullPage = false });
    }
}
