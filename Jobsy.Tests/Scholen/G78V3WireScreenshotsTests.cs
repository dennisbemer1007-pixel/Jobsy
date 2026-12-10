using System.Globalization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>Real SSR + Playwright screenshots for g78-3 wiring evidence (not mockup PNGs).</summary>
[Collection("PlaywrightSmoke")]
public sealed class G78V3WireScreenshotsTests
{
    private static readonly int[] Widths = [390, 1280];

    [Fact]
    public async Task Capture_g78v3_wired_scenes()
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        Directory.CreateDirectory("/opt/cursor/artifacts");

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();

        foreach (var width in Widths)
        {
            var height = width <= 400 ? 844 : 900;
            var suffix = width.ToString(CultureInfo.InvariantCulture);

            await ShotAsync(
                browser,
                $"g78v3-question-{suffix}.png",
                width,
                height,
                async page =>
                {
                    var state = ReisStateV3(9201);
                    await G78ContrastScreenshotHarness.PrepareGroep78ReisPageAsync(
                        page,
                        repoRoot,
                        state,
                        def,
                        culture,
                        themeKey: PupilJourneyTheme.ZeeExpeditie);
                });

            await ShotAsync(
                browser,
                $"g78v3-puzzle-20-{suffix}.png",
                width,
                height,
                async page =>
                {
                    var body = PupilPuzzelSsrHtml.BuildBody(
                        "schelpenrij",
                        culture,
                        antiforgery: "",
                        savePath: "/leerling/puzzel/schelpenrij/save",
                        groep78: true,
                        themeKey: PupilJourneyTheme.ZeeExpeditie,
                        registry,
                        error: null,
                        questionScoringVersion: PupilG78ScoringVersions.V3);
                    await LoadPupilBodyAsync(page, repoRoot, body, PupilJourneyTheme.ZeeExpeditie);
                });

            await ShotAsync(
                browser,
                $"g78v3-end-offer-{suffix}.png",
                width,
                height,
                async page =>
                {
                    var body = PupilReisSsrHtml.G78V3ReviewOfferCard(
                        culture,
                        PupilJourneyTheme.ZeeExpeditie,
                        registry,
                        antiforgeryHtml: "");
                    await LoadPupilBodyAsync(page, repoRoot, body, PupilJourneyTheme.ZeeExpeditie);
                });

            var ouderbriefText = OuderbriefTemplate.For(PupilQuestionSet.Groep78, 80);
            await ShotAsync(
                browser,
                $"g78v3-ouderbrief-{suffix}.png",
                width,
                height,
                async page =>
                {
                    var body = $"<article><h1>Ouderbrief (preview)</h1><pre>{System.Net.WebUtility.HtmlEncode(ouderbriefText)}</pre></article>";
                    await page.SetContentAsync(
                        "<!DOCTYPE html><html lang=\"nl\"><body style=\"font-family:system-ui;padding:1rem\">" + body + "</body></html>");
                });

            var lesbrief = await File.ReadAllTextAsync(Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "docs", "scholen", "lesbrief-lobsy.html"));
            await ShotAsync(
                browser,
                $"g78v3-lesbrief-{suffix}.png",
                width,
                height,
                async page =>
                {
                    await page.SetContentAsync(lesbrief);
                });
        }
    }

    private static PupilProgressStateDto ReisStateV3(int itemId)
    {
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var item = def.Bank.GetById(itemId.ToString(CultureInfo.InvariantCulture))
                     ?? throw new InvalidOperationException("Item " + itemId);
        return new PupilProgressStateDto(
            Guid.NewGuid(),
            "7a Demo",
            "G78-TST",
            PupilCodeStatus.InProgress,
            item.GlobalIndex,
            def.Bank.AllItems.Count,
            item.GlobalIndex,
            def.PlatesShed(item.GlobalIndex),
            false,
            itemId.ToString(CultureInfo.InvariantCulture),
            item.WorldKey,
            new Dictionary<string, int>(),
            true,
            false,
            false,
            false,
            false,
            ["sport"],
            [],
            null,
            null,
            PupilQuestionSet.Groep78,
            "question",
            null,
            PupilJourneyTheme.ZeeExpeditie,
            DateTime.UtcNow,
            PupilG78ScoringVersions.V3);
    }

    private static async Task ShotAsync(
        IBrowser browser,
        string fileName,
        int width,
        int height,
        Func<IPage, Task> prepare)
    {
        await using var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = width, Height = height },
        });
        var page = await context.NewPageAsync();
        await prepare(page);
        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine("/opt/cursor/artifacts", fileName),
            FullPage = true,
        });
    }

    private static async Task LoadPupilBodyAsync(IPage page, string repoRoot, string body, string themeKey)
    {
        var shellTheme = PupilJourneyTheme.Groep78ShellClass(themeKey);
        var html = "<!DOCTYPE html><html lang=\"nl\"><head><meta charset=\"utf-8\">"
            + "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">"
            + "<base href=\"http://127.0.0.1/\">"
            + "</head><body class=\"ll-g78-shell " + shellTheme + "\">" + body + "</body></html>";
        await G78ContrastScreenshotHarness.InstallWwwrootRoutingAsync(page, repoRoot);
        await page.SetContentAsync(html);
        await G78ContrastScreenshotHarness.AddPupilReisStylesAsync(page, repoRoot);
    }

}
