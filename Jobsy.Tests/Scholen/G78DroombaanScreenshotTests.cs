using Jobsy.Core.Scholen;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class G78DroombaanScreenshotTests
{
    [Theory]
    [InlineData("mixed", 1280, 900, "desktop")]
    [InlineData("mixed", 390, 844, "mobile")]
    [InlineData("allebei", 390, 844, "mobile-check")]
    public async Task Droombaan_pick_and_check_screenshots(string profile, int width, int height, string label)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var fixture = profile == "allebei"
            ? PupilG78ContrastV2Fixtures.AllAllebeiEven()
            : PupilG78ContrastV2Fixtures.MixedToward();
        var dto = G78ContrastScreenshotHarness.BuildResultDto(fixture);
        var suggestions = PupilG78JobSuggestions.Build(fixture.Result, fixture.Progress);
        var model = new PupilDroombaanPageModel(dto with { JobSuggestions = suggestions }, null, "", null);
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var forcePick = !label.Contains("check", StringComparison.Ordinal);
        var body = PupilDroombaanSsrHtml.BuildBody(
            model,
            culture,
            "",
            useGroep78Shell: true,
            journeyThemeKey: fixture.Progress.JourneyThemeKey,
            registry: new Core.Scholen.QuestionSets.PupilQuestionSetRegistry(),
            forceJobPick: forcePick);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        await G78ContrastScreenshotHarness.LoadDroombaanLayoutAsync(page, repoRoot, body);
        var dir = Path.Combine("/opt/cursor/artifacts", "g78-droombaan");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"droombaan-{profile}-{label}.png");
        await page.ScreenshotAsync(new() { Path = path, FullPage = true });
        Assert.True(File.Exists(path));
    }
}
