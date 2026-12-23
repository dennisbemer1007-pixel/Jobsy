using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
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
using System.Text.Json;

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class G78SchatkaartMemoryPlaywrightTests
{
    [Theory]
    [InlineData(1280, 900, "desktop")]
    [InlineData(390, 844, "mobile")]
    public async Task Schatkaart_play_grid_shows_sixteen_cards_in_four_by_four(int width, int height, string label)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        var repoRoot = RepoRoot();
        var artifactDir = Path.Combine("/opt/cursor/artifacts", "g78-schatkaart-memory-16", label);
        Directory.CreateDirectory(artifactDir);

        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var html = PupilPuzzelSsrHtml.BuildBody(
            "schatkaart",
            culture,
            "",
            "/leerling/puzzel/schatkaart/save",
            groep78: true,
            PupilJourneyTheme.ZeeExpeditie,
            registry,
            error: null);

        var pageHtml = $"""
            <!DOCTYPE html><html lang="nl"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><base href="http://127.0.0.1/"></head>
            <body class="ll-g78-shell t-zee">{html}</body></html>
            """;

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = width, Height = height } });
        await RouteWwwrootAsync(page, repoRoot);
        await page.SetContentAsync(pageHtml);
        foreach (var url in PageAssetCatalog.StylesheetsForPupilSsr("/leerling/puzzel/schatkaart")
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

        var cards = page.Locator("[data-testid=ll-puzzle-card]");
        await cards.First.WaitForAsync();
        Assert.Equal(16, await cards.CountAsync());

        var layout = await page.EvaluateAsync<JsonElement>(
            """
            () => {
              const cards = [...document.querySelectorAll('[data-testid=ll-puzzle-card]')];
              if (cards.length !== 16) return { ok: false };
              const rects = cards.map(c => c.getBoundingClientRect());
              const tops = [...new Set(rects.map(r => Math.round(r.top)))].sort((a,b) => a-b);
              if (tops.length !== 4) return { ok: false, rows: tops.length };
              const cols = rects.filter(r => Math.abs(r.top - tops[0]) < 2).length;
              if (cols !== 4) return { ok: false, cols };
              const overflow = document.documentElement.scrollWidth > window.innerWidth + 2;
              return { ok: !overflow, rows: tops.length, cols };
            }
            """);
        Assert.True(layout.GetProperty("ok").GetBoolean(), label + " grid layout");

        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(artifactDir, $"schatkaart-16-{width}.png"),
            FullPage = true
        });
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
