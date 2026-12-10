using Jobsy.Tests.Uat;
using Jobsy.Web.Hosting;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class PupilOccupationDayGroep78ScreenshotTests
{
    [Fact]
    public async Task Capture_g78_day_pages_at_390_without_horizontal_scroll()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("PUPIL_DAY_SCREENSHOTS"), "1", StringComparison.Ordinal))
        {
            return;
        }

        Assert.Equal(0, Microsoft.Playwright.Program.Main(["install", "chromium"]));
        var root = RepoRoot.Find();
        Directory.CreateDirectory("/opt/cursor/artifacts");
        var culture = PassportDayLinkScreenshotHarness.CreateCulture();
        var cssPaths = PassportDayLinkScreenshotHarness.StylesheetPaths(
            root,
            PageAssetCatalog.StylesheetsForPupilSsr("/leerling/beroep/x/dag"));

        var scenes = new (string name, string html)[]
        {
            ("een-dag-als-bioloog-zee", PassportDayLinkScreenshotHarness.PupilShellDocument(
                PassportDayLinkScreenshotHarness.PupilDayPage(culture, "bioloog", "zee"))),
            ("een-dag-als-brandweer-sterrenkust", PassportDayLinkScreenshotHarness.PupilShellDocument(
                PassportDayLinkScreenshotHarness.PupilDayPage(culture, "brandweer", "sterrenkust"))),
        };

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });

        foreach (var (name, html) in scenes)
        {
            foreach (var (width, suffix) in new[] { (390, "390"), (1280, "1280") })
            {
                var page = await browser.NewPageAsync(new()
                {
                    ViewportSize = new() { Width = width, Height = 900 },
                    DeviceScaleFactor = 2
                });
                await PassportDayLinkScreenshotHarness.SetupWwwrootRoutingAsync(page, root);
                await page.SetContentAsync(html, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                foreach (var css in cssPaths)
                {
                    await page.AddStyleTagAsync(new() { Path = css });
                }

                await page.WaitForTimeoutAsync(200);

                var scrollWidth = await page.EvaluateAsync<double>("document.documentElement.scrollWidth");
                var clientWidth = await page.EvaluateAsync<double>("document.documentElement.clientWidth");
                Assert.True(scrollWidth <= clientWidth + 1, $"{name}@{suffix}: horizontal scroll");

                if (width == 390)
                {
                    await Assertions.Expect(page.Locator("[data-testid=\"ll-g78-coach\"]")).ToBeHiddenAsync();
                    await Assertions.Expect(page.Locator("[data-testid=\"ll-g78-coach-mobile\"]")).ToBeVisibleAsync();
                    await Assertions.Expect(page.Locator("[data-testid=\"leerling-occupation-day-back\"]")).ToBeVisibleAsync();
                    await Assertions.Expect(page.Locator(".ll-g78-coach-mobile .bubble").First).ToBeVisibleAsync();
                    var backBox = await page.Locator("[data-testid=\"leerling-occupation-day-back\"]").BoundingBoxAsync();
                    var coachBox = await page.Locator("[data-testid=\"ll-g78-coach-mobile\"]").BoundingBoxAsync();
                    if (backBox is not null && coachBox is not null)
                    {
                        Assert.True(backBox.Y + backBox.Height <= coachBox.Y + 2, "coach overlaps back button");
                    }
                }

                await page.ScreenshotAsync(new()
                {
                    Path = $"/opt/cursor/artifacts/{name}-{suffix}.png",
                    FullPage = true
                });
                await page.CloseAsync();
            }
        }
    }

}
