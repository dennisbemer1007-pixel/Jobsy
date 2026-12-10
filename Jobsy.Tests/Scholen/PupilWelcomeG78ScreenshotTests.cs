using Jobsy.Core.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>Captures PR evidence screenshots from the real SSR harness (not the static mockup).</summary>
public sealed class PupilWelcomeG78ScreenshotTests
{
    [Fact]
    public async Task Capture_welcome_screenshots_for_pr()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("JOBSY_CAPTURE_G78_WELCOME"), "1", StringComparison.Ordinal))
        {
            return;
        }

        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var artifactDir = Path.Combine("/opt/cursor/artifacts", "g78-welkom");
        Directory.CreateDirectory(artifactDir);
        var playwright = await Playwright.CreateAsync();
        try
        {
            foreach (var (width, suffix) in new[] { (390, "390"), (1280, "1280") })
            {
                await CaptureSetAsync(playwright, artifactDir, suffix, width, PupilG78ScoringVersions.V3);
            }

            foreach (var (width, suffix) in new[] { (390, "390"), (1280, "1280") })
            {
                await CaptureSetAsync(playwright, artifactDir, $"v2-{suffix}", width, PupilG78ScoringVersions.V2);
            }
        }
        finally
        {
            playwright.Dispose();
        }
    }

    private static async Task CaptureSetAsync(
        IPlaywright playwright,
        string artifactDir,
        string suffix,
        int width,
        string? scoringVersion)
    {
        await using var session = await OpenAsync(playwright, width, width >= 1280 ? 1100 : 844, scoringVersion);
        await session.Page.ScreenshotAsync(new()
        {
            Path = Path.Combine(artifactDir, $"welkom-leeg-{suffix}.png"),
            FullPage = true,
        });
        await SaveNickAsync(session.Page, "Sam");
        await session.Page.Locator(".lob-talk.is-open").WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 5000 })
            .ContinueWith(_ => Task.CompletedTask);
        await session.Page.ScreenshotAsync(new()
        {
            Path = Path.Combine(artifactDir, $"welkom-naam-{suffix}.png"),
            FullPage = true,
        });
        await session.Page.Locator("[data-lob-btn]").ClickAsync();
        await session.Page.Locator("[data-lob-next]").ClickAsync();
        await session.Page.Locator(".lob-talk.is-open").WaitForAsync();
        await session.Page.ScreenshotAsync(new()
        {
            Path = Path.Combine(artifactDir, $"welkom-naam-kreeft2-{suffix}.png"),
            FullPage = true,
        });
        await session.Page.EvaluateAsync("window.scrollTo(0, document.documentElement.scrollHeight)");
        await session.Page.WaitForTimeoutAsync(150);
        await session.Page.ScreenshotAsync(new()
        {
            Path = Path.Combine(artifactDir, $"welkom-scroll-{suffix}.png"),
            FullPage = false,
        });
        await session.Page.EvaluateAsync("window.scrollTo(0, 0)");
        await session.Page.Locator("[data-wk-nick-clear]").ClickAsync();
        await session.Page.Locator("#wkNickInput").FillAsync("");
        await session.Page.Locator("[data-wk-nick-save]").ClickAsync();
        await session.Page.Locator("#wkNickError:not([hidden])").WaitForAsync();
        await session.Page.ScreenshotAsync(new()
        {
            Path = Path.Combine(artifactDir, $"welkom-fout-{suffix}.png"),
            FullPage = true,
        });
    }

    private static async Task SaveNickAsync(IPage page, string value)
    {
        await page.Locator("#wkNickInput").FillAsync(value);
        await page.Locator("[data-wk-nick-save]").ClickAsync();
        await page.WaitForTimeoutAsync(120);
    }

    private static async Task<BrowserSession> OpenAsync(
        IPlaywright playwright,
        int width,
        int height,
        string? scoringVersion)
    {
        var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = width, Height = height } });
        var page = await context.NewPageAsync();
        var repoRoot = PupilWelcomeG78Harness.RepoRoot();
        await PupilWelcomeG78Harness.SetupWwwrootRoutingAsync(page, repoRoot);
        var html = PupilWelcomeG78Harness.RenderHtml(PupilWelcomeG78Harness.CreateCulture(), scoringVersion);
        await page.RouteAsync("http://127.0.0.1/leerling/wereld", route => route.FulfillAsync(new()
        {
            Body = html,
            ContentType = "text/html; charset=utf-8",
        }));
        await page.GotoAsync("http://127.0.0.1/leerling/wereld");
        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
        foreach (var url in Jobsy.Web.Hosting.PageAssetCatalog.StylesheetsForPupilSsr("/leerling/wereld")
                     .Concat(Jobsy.Web.Hosting.PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/wereld")))
        {
            var path = Path.Combine(wwwroot, url.Split('?')[0].TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
            {
                await page.AddStyleTagAsync(new() { Path = path });
            }
        }

        foreach (var script in new[]
                 {
                     "js/jobsy-dom-safe.js", "js/read-aloud.js", "js/leerling-journey-ssr.js",
                     "js/leerling-g78-nickname.js", "js/leerling-g78-welkom.js", "js/leerling-g78-lobster.js",
                 })
        {
            await page.AddScriptTagAsync(new() { Path = Path.Combine(wwwroot, script) });
        }

        await page.WaitForTimeoutAsync(650);
        return new BrowserSession(browser, context, page);
    }

    private sealed class BrowserSession(IBrowser browser, IBrowserContext context, IPage page) : IAsyncDisposable
    {
        public IPage Page { get; } = page;

        public async ValueTask DisposeAsync()
        {
            await context.CloseAsync();
            await browser.CloseAsync();
        }
    }
}
