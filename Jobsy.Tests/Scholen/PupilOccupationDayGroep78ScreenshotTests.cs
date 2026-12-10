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

        const string theme = "sterrenkust";
        var dayBrandweer = PassportDayLinkScreenshotHarness.PupilDayPage(culture, "brandweer", theme);
        var droombaanBody = BuildDroombaanPickBody(culture, theme);

        var scenes = new (string name, string html, IReadOnlyList<string> css, int? viewportWidth)[]
        {
            ("een-dag-als-brandweer-sterrenkust", PassportDayLinkScreenshotHarness.PupilShellDocument(dayBrandweer, "t-ster"), dayCssPaths, null),
            ("droombaan-sterrenkust-ongewijzigd", PassportDayLinkScreenshotHarness.PupilShellDocument(droombaanBody, "t-ster"), droombaanCssPaths, null),
        };

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });

        foreach (var (name, html, cssPaths, _) in scenes)
        {
            var widths = name.StartsWith("droombaan-", StringComparison.Ordinal)
                ? new[] { (390, "390") }
                : new[] { (390, "390"), (1280, "1280") };

            foreach (var (panelWidth, suffix) in widths)
            {
                var page = await browser.NewPageAsync(new()
                {
                    ViewportSize = new() { Width = panelWidth, Height = 900 },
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

                if (name.StartsWith("een-dag-als-", StringComparison.Ordinal))
                {
                    var bandBg = await page.Locator(".ll-g78-dream-band--occupation-day").EvaluateAsync<string>(
                        "el => getComputedStyle(el).backgroundImage");
                    Assert.True(
                        string.IsNullOrEmpty(bandBg) || bandBg == "none",
                        $"day band background should be plain, got {bandBg}");
                }

                if (name.StartsWith("droombaan-", StringComparison.Ordinal))
                {
                    var bandBg = await page.Locator(".ll-g78-dream-band").First.EvaluateAsync<string>(
                        "el => getComputedStyle(el).backgroundImage");
                    Assert.False(string.IsNullOrEmpty(bandBg) && bandBg != "none", "droombaan should keep world band image");
                }

                if (suffix == "390" && name.StartsWith("een-dag-als-", StringComparison.Ordinal))
                {
                    await Assertions.Expect(page.Locator("[data-testid=\"ll-g78-coach\"]")).ToBeHiddenAsync();
                    await Assertions.Expect(page.Locator("[data-testid=\"ll-g78-coach-mobile\"]")).ToBeVisibleAsync();
                    await Assertions.Expect(page.Locator("[data-testid=\"leerling-occupation-day-back\"]")).ToBeVisibleAsync();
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
