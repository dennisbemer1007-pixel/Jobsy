using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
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
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var dto = G78ContrastScreenshotHarness.BuildResultDto(PupilG78ContrastV2Fixtures.MixedToward());
        dto = dto with { TotalItems = def.Bank.AllItems.Count, QuestionSet = PupilQuestionSet.Groep78 };
        var progress = G78ContrastScreenshotHarness.CompletedGroep78Progress(def, PupilG78ScoringVersions.V3);
        var body = PupilDitBenJijSsrHtml.BuildBody(
            dto,
            culture,
            groep78: true,
            PupilJourneyTheme.ZeeExpeditie,
            registry,
            passportV2: true,
            pdfHref: "/leerling/pdf",
            progress: progress);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.PrepareG78EvidenceScreenshotAsync(
            page,
            repoRoot,
            body,
            "/leerling/dit-ben-jij",
            culture,
            PupilJourneyTheme.ZeeExpeditie);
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

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.PrepareG78EvidenceScreenshotAsync(
            page,
            repoRoot,
            body,
            "/leerling/vakken",
            culture,
            PupilJourneyTheme.ZeeExpeditie);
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
        var body = PupilGroep78RouteSsrHtml.BuildBody(def, culture, PupilJourneyTheme.Sterrenkust);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.PrepareG78EvidenceScreenshotAsync(
            page,
            repoRoot,
            body,
            "/leerling/start",
            culture,
            PupilJourneyTheme.Sterrenkust);
        await page.Locator(".rk-grid").WaitForAsync();
        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactDir, $"route-{width}.png"),
            FullPage = true,
        });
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
        var registry = new PupilQuestionSetRegistry();
        var body = PupilWereldSsrHtml.BuildBody(
            culture,
            "",
            null,
            "/leerling/wereld/save",
            registry,
            PupilG78ScoringVersions.V3);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.PrepareG78EvidenceScreenshotAsync(
            page,
            repoRoot,
            body,
            "/leerling/wereld",
            culture,
            PupilJourneyTheme.ZeeExpeditie);
        await page.Locator(".kz-card").WaitForAsync();
        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactDir, $"wereld-{width}.png"),
            FullPage = true,
        });
    }

    [Theory]
    [InlineData(1280, 900)]
    [InlineData(390, 844)]
    public async Task Dit_ben_jij_result_build_error_screenshot(int width, int height)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Directory.CreateDirectory(ArtifactDir);
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var body = PupilDitBenJijSsrHtml.BuildResultLoadError(
            culture,
            groep78: true,
            PupilJourneyTheme.ZeeExpeditie);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.PrepareG78EvidenceScreenshotAsync(
            page,
            repoRoot,
            body,
            "/leerling/dit-ben-jij",
            culture,
            PupilJourneyTheme.ZeeExpeditie);
        await page.Locator("[data-testid=leerling-dit-ben-jij-error]").WaitForAsync();
        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactDir, $"dit-ben-jij-error-{width}.png"),
            FullPage = true,
        });
    }
}
