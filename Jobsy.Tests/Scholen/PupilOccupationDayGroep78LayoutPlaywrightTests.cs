using Jobsy.Core.Rules;
using Jobsy.Tests.Uat;
using Jobsy.Web.Hosting;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class PupilOccupationDayGroep78LayoutPlaywrightTests
{
    public static TheoryData<int> NarrowViewportWidths =>
        new() { 360, 375, 390 };

    [Theory]
    [MemberData(nameof(NarrowViewportWidths))]
    public async Task Occupation_day_brandweer_fits_viewport_without_horizontal_scroll(int viewportWidth)
    {
        await AssertNoHorizontalOverflowAsync(viewportWidth, jobKey: "brandweer");
    }

    [Theory]
    [MemberData(nameof(NarrowViewportWidths))]
    public async Task Occupation_day_longest_slash_hyphen_title_fits_viewport_without_horizontal_scroll(int viewportWidth)
    {
        var job = DreamJobCatalog.All
            .Where(j => j.TitleNl.Contains("/-", StringComparison.Ordinal))
            .MaxBy(j => j.TitleNl.Length);
        Assert.NotNull(job);
        await AssertNoHorizontalOverflowAsync(viewportWidth, job!.Key);
    }

    private static async Task AssertNoHorizontalOverflowAsync(int viewportWidth, string jobKey)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var root = RepoRoot.Find();
        var culture = PassportDayLinkScreenshotHarness.CreateCulture();
        var cssPaths = PassportDayLinkScreenshotHarness.StylesheetPaths(
            root,
            PageAssetCatalog.StylesheetsForPupilSsr("/leerling/beroep/x/dag"));
        var html = PassportDayLinkScreenshotHarness.PupilShellDocument(
            PassportDayLinkScreenshotHarness.PupilDayPage(culture, jobKey, "sterrenkust"),
            "t-ster");

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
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

        var fits = await page.EvaluateAsync<bool>(
            @"() => document.documentElement.scrollWidth <= window.innerWidth + 1");
        Assert.True(
            fits,
            $"horizontal overflow @{viewportWidth}px for job {jobKey}: scroll={await page.EvaluateAsync<double>("document.documentElement.scrollWidth")} inner={await page.EvaluateAsync<double>("window.innerWidth")}");
    }
}
