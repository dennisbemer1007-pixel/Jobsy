using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class G78FixEvidenceScreenshotTests
{
    private const string ArtifactDir = "/opt/cursor/artifacts/g78-fix";

    [Theory]
    [InlineData(1280, 900)]
    [InlineData(390, 844)]
    public async Task Dit_ben_jij_loaded_screenshot(int width, int height)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Directory.CreateDirectory(ArtifactDir);
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var dto = G78ContrastScreenshotHarness.BuildResultDto(PupilG78ContrastV2Fixtures.MixedToward());

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.PrepareDitBenJijPageAsync(page, repoRoot, dto, culture);
        await page.Locator("[data-testid=leerling-dit-ben-jij]").WaitForAsync();
        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactDir, $"dit-ben-jij-{width}.png"),
            FullPage = true,
        });
    }

    [Theory]
    [InlineData(1280, 900)]
    [InlineData(390, 844)]
    public async Task Vakken_page2_screenshot(int width, int height)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Directory.CreateDirectory(ArtifactDir);
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var registry = new PupilQuestionSetRegistry();
        var keys = PupilVakScores.KeysForPage(2);
        var scores = keys.ToDictionary(k => k, _ => (4, 4), StringComparer.OrdinalIgnoreCase);
        var body = PupilVakkenSsrHtml.BuildBody(
            null!,
            culture,
            page: 2,
            scores: scores,
            antiforgery: "",
            savePath: "/leerling/vakken/save",
            error: null,
            groep78: true,
            themeKey: PupilJourneyTheme.ZeeExpeditie,
            registry: registry);
        var html = PassportDayLinkScreenshotHarness.PupilShellDocument(body);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.InstallWwwrootRoutingAsync(page, repoRoot);
        await page.SetContentAsync(html, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        foreach (var css in PassportDayLinkScreenshotHarness.StylesheetPaths(
                     repoRoot,
                     Jobsy.Web.Hosting.PageAssetCatalog.StylesheetsForPupilSsr("/leerling/vakken"),
                     "css/features/leerling-werelden-kies.css"))
        {
            await page.AddStyleTagAsync(new() { Path = css });
        }

        await page.Locator("[data-testid=leerling-vakken]").WaitForAsync();
        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactDir, $"vakken-pagina2-{width}.png"),
            FullPage = true,
        });
    }

    [Theory]
    [InlineData(1280, 900)]
    [InlineData(390, 844)]
    public async Task Route_page_screenshot(int width, int height)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Directory.CreateDirectory(ArtifactDir);
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var body = PupilGroep78RouteSsrHtml.BuildBody(def, culture, PupilJourneyTheme.ZeeExpeditie);
        var html = PassportDayLinkScreenshotHarness.PupilShellDocument(body);
        await ScreenshotShellAsync(html, repoRoot, "/leerling/route", width, height, $"route-{width}.png");
    }

    [Theory]
    [InlineData(1280, 900)]
    [InlineData(390, 844)]
    public async Task Wereld_page_screenshot(int width, int height)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Directory.CreateDirectory(ArtifactDir);
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var body = PupilWereldSsrHtml.BuildBody(culture, "", null, "/leerling/wereld");
        var html = PassportDayLinkScreenshotHarness.PupilShellDocument(body);
        await ScreenshotShellAsync(html, repoRoot, "/leerling/wereld", width, height, $"wereld-{width}.png");
    }

    private static async Task ScreenshotShellAsync(
        string html,
        string repoRoot,
        string route,
        int width,
        int height,
        string fileName)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.InstallWwwrootRoutingAsync(page, repoRoot);
        await page.SetContentAsync(html, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        foreach (var css in PassportDayLinkScreenshotHarness.StylesheetPaths(
                     repoRoot,
                     Jobsy.Web.Hosting.PageAssetCatalog.StylesheetsForPupilSsr(route)))
        {
            await page.AddStyleTagAsync(new() { Path = css });
        }

        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactDir, fileName),
            FullPage = true,
        });
    }
}
