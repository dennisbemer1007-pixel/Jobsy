using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Tests.Uat;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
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
        var dayCssPaths = PassportDayLinkScreenshotHarness.StylesheetPaths(
            root,
            PageAssetCatalog.StylesheetsForPupilSsr("/leerling/beroep/x/dag"));
        var droombaanCssPaths = PassportDayLinkScreenshotHarness.StylesheetPaths(
            root,
            PageAssetCatalog.StylesheetsForPupilSsr("/leerling/droombaan"));

        var dayBrandweer = PassportDayLinkScreenshotHarness.PupilDayPage(culture, "brandweer", "sterrenkust");
        var droombaanBrandweer = BuildDroombaanPickBody(culture, "sterrenkust");

        var scenes = new (string name, string html, IReadOnlyList<string> css)[]
        {
            ("een-dag-als-brandweer-sterrenkust", PassportDayLinkScreenshotHarness.PupilShellDocument(dayBrandweer), dayCssPaths),
            (
                "uniformiteit-brandweer-dag-vs-droombaan",
                PassportDayLinkScreenshotHarness.UniformityCompareDocument(dayBrandweer, droombaanBrandweer, "sterrenkust"),
                dayCssPaths.Union(droombaanCssPaths).Distinct(StringComparer.Ordinal).ToList()),
        };

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });

        foreach (var (name, html, cssPaths) in scenes)
        {
            var compare = name.StartsWith("uniformiteit-", StringComparison.Ordinal);
            foreach (var (panelWidth, suffix) in new[] { (390, "390"), (1280, "1280") })
            {
                var viewportWidth = compare ? panelWidth * 2 : panelWidth;
                var page = await browser.NewPageAsync(new()
                {
                    ViewportSize = new() { Width = viewportWidth, Height = 900 },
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

                if (!compare && suffix == "390")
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

                    await Assertions.Expect(page.Locator(".ll-g78-world-band")).ToHaveCountAsync(0);
                }

                if (compare)
                {
                    await Assertions.Expect(page.Locator(".ll-g78-world-band")).ToHaveCountAsync(0);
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

    private static string BuildDroombaanPickBody(CultureState culture, string journeyThemeKey)
    {
        var story = new PupilStoryViewDto(
            "Titel",
            "Body",
            [],
            ["Brandweerman/-vrouw", "Bioloog"],
            []);
        var model = new PupilDroombaanPageModel(
            new PupilResultPageDto(
                "8B",
                "ABC-DEF",
                "Demo College Lobsy",
                story,
                [],
                [],
                null,
                null,
                QuestionSet: PupilQuestionSet.Groep78,
                JobSuggestions: null),
            null,
            "",
            null);

        return PupilDroombaanSsrHtml.BuildBody(
            model,
            culture,
            """<input type="hidden" name="__RequestVerificationToken" value="t" />""",
            useGroep78Shell: true,
            journeyThemeKey: journeyThemeKey,
            registry: new PupilQuestionSetRegistry(),
            forceJobPick: true);
    }
}
