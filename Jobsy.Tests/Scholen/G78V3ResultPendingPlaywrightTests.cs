using Jobsy.Core.Scholen;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.Playwright;
using System.Security.Claims;

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class G78V3ResultPendingPlaywrightTests
{
    [Theory]
    [InlineData(1280, 900, "desktop")]
    [InlineData(390, 844, "mobile")]
    public async Task Result_pending_on_reis_uses_styled_g78_card(int width, int height, string label)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        var culture = NlCulture();
        var html = PupilDitBenJijSsrHtml.BuildPending(culture, true, PupilJourneyTheme.Sterrenkust);
        var pageHtml = $"""
            <!DOCTYPE html><html lang="nl"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><base href="http://127.0.0.1/"></head>
            <body class="ll-g78-shell t-ster">{html}</body></html>
            """;

        var artifactDir = Path.Combine("/opt/cursor/artifacts", "g78-result-pending", label);
        Directory.CreateDirectory(artifactDir);
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = width, Height = height } });
        await RouteWwwrootAsync(page, repoRoot);
        await page.SetContentAsync(pageHtml);
        await page.AddStyleTagAsync(new() { Path = Path.Combine(repoRoot, "Jobsy.Web/wwwroot/css/features/leerling-werelden-kies.css") });
        await page.AddStyleTagAsync(new() { Path = Path.Combine(repoRoot, "Jobsy.Web/wwwroot/css/features/scholen.css") });

        await page.Locator("[data-testid=leerling-dit-ben-jij-pending]").WaitForAsync();
        Assert.Equal(1, await page.Locator(".card.ll-result-story").CountAsync());
        Assert.Equal(1, await page.Locator("[data-testid=leerling-result-retry]").CountAsync());
        Assert.Contains("Naar mijn overzicht", await page.Locator(".ll-result-pending__actions").InnerTextAsync());

        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(artifactDir, $"result-pending-{width}.png"),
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
            var file = string.IsNullOrEmpty(relative) ? null : Path.Combine(wwwroot, relative.Replace('/', Path.DirectorySeparatorChar));
            if (file is not null && File.Exists(file))
            {
                await route.FulfillAsync(new() { Path = file });
                return;
            }

            await route.FallbackAsync();
        });
    }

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
