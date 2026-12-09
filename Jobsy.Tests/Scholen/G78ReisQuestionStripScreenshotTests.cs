using System.Globalization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class G78ReisQuestionStripScreenshotTests
{
    private static readonly string ArtifactDir = "/opt/cursor/artifacts/g78-reis-question-fix";

    [Theory]
    [InlineData(PupilJourneyTheme.ZeeExpeditie, 390, 844)]
    [InlineData(PupilJourneyTheme.ZeeExpeditie, 1280, 900)]
    [InlineData(PupilJourneyTheme.Eilandtuin, 390, 844)]
    [InlineData(PupilJourneyTheme.Eilandtuin, 1280, 900)]
    public async Task Question_screen_journey_strip_matches_theme(string themeKey, int width, int height)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Directory.CreateDirectory(ArtifactDir);
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(PupilG78ScoringVersions.V2);
        var anchor = def.Bank.AllItems.First(i => string.Equals(i.WorldKey, "schatgrot", StringComparison.OrdinalIgnoreCase));
        var state = G78ContrastScreenshotHarness.ReisStateForItem(int.Parse(anchor.Id, CultureInfo.InvariantCulture))
            with
        { JourneyThemeKey = themeKey, CurrentWorldKey = anchor.WorldKey };

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        var page = await browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });

        await G78ContrastScreenshotHarness.PrepareGroep78ReisPageAsync(page, repoRoot, state, def, culture, themeKey: themeKey);
        var tag = width <= 400 ? "390" : "1280";
        var themeSlug = themeKey == PupilJourneyTheme.Eilandtuin ? "tuin" : "zee";
        await page.Locator("[data-testid=\"leerling-g78-journey\"]").ScreenshotAsync(new LocatorScreenshotOptions
        {
            Path = Path.Combine(ArtifactDir, $"route-bar-{themeSlug}-{tag}.png"),
        });
        await page.Locator(".card.ll-question").ScreenshotAsync(new LocatorScreenshotOptions
        {
            Path = Path.Combine(ArtifactDir, $"question-{themeSlug}-{tag}.png"),
        });
    }

    [Theory]
    [InlineData(390, 844)]
    [InlineData(1280, 900)]
    public async Task Review_three_questions_back_renders_prev_target(int width, int height)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Directory.CreateDirectory(ArtifactDir);
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(PupilG78ScoringVersions.V2);
        var anchor = def.Bank.AllItems[10];
        var anchorState = G78ContrastScreenshotHarness.ReisStateForItem(int.Parse(anchor.Id, CultureInfo.InvariantCulture));
        var review = PupilReisReview.WithPrevSteps(anchorState, def, 3);
        Assert.NotNull(review);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        var page = await browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });

        await G78ContrastScreenshotHarness.PrepareGroep78ReisPageAsync(page, repoRoot, review!, def, culture);
        var tag = width <= 400 ? "390" : "1280";
        await page.Locator(".card.ll-question").ScreenshotAsync(new LocatorScreenshotOptions
        {
            Path = Path.Combine(ArtifactDir, $"question-prev3-zee-{tag}.png"),
        });
    }
}
