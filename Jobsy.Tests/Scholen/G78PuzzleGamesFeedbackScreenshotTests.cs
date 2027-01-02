using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.Playwright;
using System.Security.Claims;

namespace Jobsy.Tests.Scholen;

/// <summary>Evidence screenshots for g78 puzzle difficulty/randomization feedback (1280 + 390).</summary>
[Collection("PlaywrightSmoke")]
public sealed class G78PuzzleGamesFeedbackScreenshotTests
{
    private const int DesktopWidth = 1280;
    private const int MobileWidth = 390;
    private static readonly int[] SchelpenrijV2Seeds = [100, 90210, 424_242];

    [Theory]
    [InlineData("schelpenrij", DesktopWidth, 900)]
    [InlineData("schelpenrij", MobileWidth, 844)]
    [InlineData("schatkaart", DesktopWidth, 900)]
    [InlineData("schatkaart", MobileWidth, 844)]
    [InlineData("vuurtorenlampen", DesktopWidth, 900)]
    [InlineData("vuurtorenlampen", MobileWidth, 844)]
    public async Task Puzzle_play_phase_screenshot(string puzzleKey, int width, int height)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        const int seed = 90210;
        var repoRoot = RepoRoot();
        var label = width <= 400 ? "390" : "1280";
        var artifactDir = Path.Combine("/opt/cursor/artifacts", "g78-puzzle-games-feedback", puzzleKey, label);
        Directory.CreateDirectory(artifactDir);

        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var html = PupilPuzzelSsrHtml.BuildBody(
            puzzleKey,
            culture,
            "",
            $"/leerling/puzzel/{puzzleKey}/save",
            groep78: true,
            PupilJourneyTheme.ZeeExpeditie,
            registry,
            error: null,
            puzzlePlaySeed: seed);

        var pageHtml = $"""
            <!DOCTYPE html><html lang="nl"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><base href="http://127.0.0.1/"></head>
            <body class="ll-g78-shell t-zee">{html}</body></html>
            """;

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = width, Height = height } });
        await RouteWwwrootAsync(page, repoRoot);
        await page.SetContentAsync(pageHtml);
        foreach (var url in PageAssetCatalog.StylesheetsForPupilSsr($"/leerling/puzzel/{puzzleKey}")
                     .Concat(PageAssetCatalog.LeerlingGroep78ThemeStylesheets($"/leerling/puzzel/{puzzleKey}")))
        {
            var path = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", url.Split('?')[0].TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
            {
                await page.AddStyleTagAsync(new() { Path = path });
            }
        }

        await page.AddScriptTagAsync(new() { Path = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "js", "leerling-journey-ssr.js") });
        await page.Locator("[data-ll-puzzle-start]").ClickAsync();
        await page.Locator("[data-ll-puzzle-phase=play]:not([hidden])").WaitForAsync();

        if (puzzleKey == "vuurtorenlampen")
        {
            await page.WaitForFunctionAsync(
                "() => document.querySelector('[data-ll-lamp-pattern]')?.getAttribute('data-ll-lamp-pattern')?.split(',').length === 8",
                null,
                new PageWaitForFunctionOptions { Timeout = 5_000 });
            var lampCount = await page.Locator("[data-testid=ll-puzzle-lamp]").CountAsync();
            Assert.Equal(4, lampCount);
        }

        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(artifactDir, $"play-{width}.png"),
            FullPage = true
        });
    }

    [Theory]
    [InlineData(MobileWidth, 844)]
    [InlineData(360, 740)]
    public async Task Schelpenrij_row_slots_share_top_on_narrow_viewports(int width, int height)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        const int seed = 90210;
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NewSchelpenrijPlayPageAsync(browser, seed, width, height);
        var tops = await page.EvaluateAsync<double[]>(
            """
            () => Array.from(document.querySelectorAll('[data-ll-puzzle-phase=play]:not([hidden]) .prev-row--schelp .slot'))
                .map(e => e.getBoundingClientRect().top)
            """);
        Assert.NotEmpty(tops);
        var firstTop = tops[0];
        Assert.All(tops, top => Assert.Equal(firstTop, top, precision: 1));
    }

    [Theory]
    [InlineData(DesktopWidth, 900)]
    [InlineData(MobileWidth, 844)]
    public async Task Schelpenrij_v4_play_screenshots_per_seed(int width, int height)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });

        foreach (var seed in SchelpenrijV2Seeds)
        {
            var label = width <= 400 ? "390" : "1280";
            var artifactDir = Path.Combine(
                "/opt/cursor/artifacts",
                "g78-puzzle-games-feedback",
                "schelpenrij-v4",
                label,
                $"seed-{seed}");
            Directory.CreateDirectory(artifactDir);

            var page = await NewSchelpenrijPlayPageAsync(browser, seed, width, height);
            var boxes = await page.EvaluateAsync<double[]>(
                """
                () => Array.from(document.querySelectorAll('[data-ll-schelp-choice]'))
                    .map(e => {
                      const r = e.getBoundingClientRect();
                      return r.height / Math.max(r.width, 1);
                    })
                """);
            Assert.All(boxes, ratio => Assert.InRange(ratio, 0.85, 1.15));

            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"play-{width}.png"),
                FullPage = true
            });
        }
    }

    [Theory]
    [InlineData(DesktopWidth, 900)]
    [InlineData(MobileWidth, 844)]
    public async Task Schelpenrij_v3_play_screenshots_per_seed(int width, int height)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });

        foreach (var seed in SchelpenrijV2Seeds)
        {
            var label = width <= 400 ? "390" : "1280";
            var artifactDir = Path.Combine(
                "/opt/cursor/artifacts",
                "g78-puzzle-games-feedback",
                "schelpenrij-v3",
                label,
                $"seed-{seed}");
            Directory.CreateDirectory(artifactDir);

            var page = await NewSchelpenrijPlayPageAsync(browser, seed, width, height);
            var choiceSrcs = await page.EvaluateAsync<string[]>(
                """
                () => Array.from(document.querySelectorAll('[data-ll-schelp-choice] img'))
                    .map(i => i.getAttribute('src') || '')
                """);
            Assert.Equal(4, choiceSrcs.Length);
            Assert.Equal(4, choiceSrcs.Distinct(StringComparer.Ordinal).Count());

            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"play-{width}.png"),
                FullPage = true
            });
        }
    }

    [Theory]
    [InlineData(DesktopWidth, 900)]
    [InlineData(MobileWidth, 844)]
    public async Task Schelpenrij_v2_play_screenshots_per_seed(int width, int height)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });

        foreach (var seed in SchelpenrijV2Seeds)
        {
            var label = width <= 400 ? "390" : "1280";
            var artifactDir = Path.Combine(
                "/opt/cursor/artifacts",
                "g78-puzzle-games-feedback",
                "schelpenrij-v2",
                label,
                $"seed-{seed}");
            Directory.CreateDirectory(artifactDir);

            var page = await NewSchelpenrijPlayPageAsync(browser, seed, width, height);
            var choiceSrcs = await page.EvaluateAsync<string[]>(
                """
                () => Array.from(document.querySelectorAll('[data-ll-schelp-choice] img'))
                    .map(i => i.getAttribute('src') || '')
                """);
            Assert.Equal(4, choiceSrcs.Length);
            Assert.Equal(4, choiceSrcs.Distinct(StringComparer.Ordinal).Count());

            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"play-{width}.png"),
                FullPage = true
            });
        }
    }

    private static async Task<IPage> NewSchelpenrijPlayPageAsync(IBrowser browser, int seed, int width, int height)
    {
        var repoRoot = RepoRoot();
        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var html = PupilPuzzelSsrHtml.BuildBody(
            "schelpenrij",
            culture,
            "",
            "/leerling/puzzel/schelpenrij/save",
            groep78: true,
            PupilJourneyTheme.ZeeExpeditie,
            registry,
            error: null,
            puzzlePlaySeed: seed);

        var pageHtml = $"""
            <!DOCTYPE html><html lang="nl"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><base href="http://127.0.0.1/"></head>
            <body class="ll-g78-shell t-zee">{html}</body></html>
            """;

        var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = width, Height = height } });
        await RouteWwwrootAsync(page, repoRoot);
        await page.SetContentAsync(pageHtml);
        foreach (var url in PageAssetCatalog.StylesheetsForPupilSsr("/leerling/puzzel/schelpenrij")
                     .Concat(PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/puzzel/schelpenrij")))
        {
            var path = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", url.Split('?')[0].TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
            {
                await page.AddStyleTagAsync(new() { Path = path });
            }
        }

        await page.AddScriptTagAsync(new() { Path = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "js", "leerling-journey-ssr.js") });
        await page.Locator("[data-ll-puzzle-start]").ClickAsync();
        await page.Locator("[data-ll-puzzle-phase=play]:not([hidden])").WaitForAsync();
        return page;
    }

    private static async Task RouteWwwrootAsync(IPage page, string repoRoot)
    {
        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
        await page.RouteAsync("**/*", async route =>
        {
            var uri = new Uri(route.Request.Url);
            if (!string.Equals(uri.Host, "127.0.0.1", StringComparison.Ordinal))
            {
                await route.FallbackAsync();
                return;
            }

            var relative = uri.AbsolutePath.TrimStart('/');
            var file = string.IsNullOrEmpty(relative)
                ? null
                : Path.Combine(wwwroot, relative.Replace('/', Path.DirectorySeparatorChar));
            if (file is not null && File.Exists(file))
            {
                await route.FulfillAsync(new() { Path = file });
                return;
            }

            await route.FallbackAsync();
        });
    }

    private static string RepoRoot() => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

    private static CultureState NlCulture()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IJSRuntime, NoJs>();
        services.AddSingleton<AuthenticationStateProvider>(new AnonymousAuth());
        services.AddSingleton(sp => new CultureState(
            sp.GetRequiredService<IJSRuntime>(),
            sp,
            sp.GetRequiredService<AuthenticationStateProvider>()));
        var culture = services.BuildServiceProvider().GetRequiredService<CultureState>();
        culture.SetLanguageAsync("nl").GetAwaiter().GetResult();
        return culture;
    }

    private sealed class NoJs : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => default;
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) => default;
    }

    private sealed class AnonymousAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
    }
}
