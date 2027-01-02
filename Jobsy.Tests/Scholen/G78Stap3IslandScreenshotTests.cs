using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class G78Stap3IslandScreenshotTests
{
    [Theory]
    [InlineData(1, 390, 844, "leuk-390")]
    [InlineData(1, 1280, 900, "leuk-1280")]
    [InlineData(2, 390, 844, "niet-leuk-390")]
    [InlineData(2, 1280, 900, "niet-leuk-1280")]
    public async Task Island_categorized_steps_screenshot(int step, int width, int height, string fileStem)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        var artifactDir = "/opt/cursor/artifacts/g78-stap3";
        Directory.CreateDirectory(artifactDir);

        var repoRoot = RepoRoot();
        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.Get(PupilQuestionSet.Groep78);
        var progress = new PupilProgressStateDto(
            Guid.NewGuid(),
            "8B",
            "ABC-DEF",
            PupilCodeStatus.InProgress,
            44,
            def.Bank.AllItems.Count,
            44,
            0,
            false,
            def.Bank.AllItems[43].Id,
            "pauze-eiland",
            new Dictionary<string, int>(),
            true,
            false,
            true,
            false,
            false,
            ["dieren", "techniek", "bouwen"],
            ["lang-stilzitten"],
            null,
            null,
            PupilQuestionSet.Groep78,
            "island",
            null,
            PupilJourneyTheme.ZeeExpeditie,
            DateTime.UtcNow,
            QuestionScoringVersion: def.ScoringVersion);

        var body = PupilEilandSsrHtml.BuildBody(
            progress,
            def,
            culture,
            registry,
            antiforgery: "",
            savePath: "/leerling/eiland/save",
            error: null,
            groep78: true,
            themeKey: PupilJourneyTheme.ZeeExpeditie);

        var cssApp = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "css", "app.css");
        var cssScholen = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "css", "features", "scholen.css");
        var cssKies = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "css", "features", "leerling-werelden-kies.css");
        var jsPath = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "js", "leerling-journey-ssr.js");
        var html = $"""<!DOCTYPE html><html lang="nl"><body class="ll-g78-shell t-zee">{body}</body></html>""";

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        var page = await browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });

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
            if (string.IsNullOrEmpty(relative))
            {
                await route.FallbackAsync();
                return;
            }

            var file = Path.Combine(wwwroot, relative.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(file))
            {
                await route.FulfillAsync(new RouteFulfillOptions { Path = file });
                return;
            }

            await route.FallbackAsync();
        });

        await page.SetContentAsync(html);
        if (File.Exists(cssApp))
        {
            await page.AddStyleTagAsync(new PageAddStyleTagOptions { Path = cssApp });
        }

        await page.AddStyleTagAsync(new PageAddStyleTagOptions { Path = cssScholen });
        await page.AddStyleTagAsync(new PageAddStyleTagOptions { Path = cssKies });
        await page.AddScriptTagAsync(new PageAddScriptTagOptions { Path = jsPath });

        if (step == 2)
        {
            await page.Locator("[data-ll-island-next]").ClickAsync();
        }

        await Assertions.Expect(page.Locator(".mk-cats:visible")).ToHaveCountAsync(1);
        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(artifactDir, $"{fileStem}.png"),
            FullPage = true
        });
    }

    private static string RepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir, "Jobsy.sln")))
            {
                return dir;
            }

            dir = Directory.GetParent(dir)?.FullName;
        }

        throw new InvalidOperationException("Repo root not found.");
    }

    private static CultureState NlCulture()
    {
        var services = new ServiceCollection();
        services.AddSingleton<AuthenticationStateProvider>(new AnonymousAuth());
        services.AddSingleton<IJSRuntime, NoJsRuntime>();
        services.AddSingleton(sp => new CultureState(
            sp.GetRequiredService<IJSRuntime>(),
            sp,
            sp.GetRequiredService<AuthenticationStateProvider>()));
        var culture = services.BuildServiceProvider().GetRequiredService<CultureState>();
        culture.SetLanguageAsync("nl").GetAwaiter().GetResult();
        return culture;
    }

    private sealed class AnonymousAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new System.Security.Claims.ClaimsPrincipal()));
    }

    private sealed class NoJsRuntime : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => default;

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => default;
    }
}
