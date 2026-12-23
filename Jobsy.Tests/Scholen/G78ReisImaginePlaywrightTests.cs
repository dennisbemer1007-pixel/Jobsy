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

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class G78ReisImaginePlaywrightTests
{
    [Theory]
    [InlineData(1440, 900, "desktop")]
    [InlineData(1280, 900, "desktop-1280")]
    [InlineData(390, 844, "mobile")]
    public async Task Groep78_imagine_text_in_lobster_bubble_without_info_button(int width, int height, string label)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        var repoRoot = RepoRoot();
        var artifactDir = Path.Combine("/opt/cursor/artifacts", "g78-reis-imagine-lobster", label);
        Directory.CreateDirectory(artifactDir);

        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.Get(PupilQuestionSet.Groep78);
        var imagineRaw = culture["LeerlingQ.9001.Voorbeeld"];
        var imagineBody = SpokenText.CapitalizeFirstSentence(
            SpokenText.WithoutRepeatedLead(culture["Leerling.Reis.Imagine"], imagineRaw));
        var state = new PupilProgressStateDto(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "7A",
            "TEST-1",
            PupilCodeStatus.InProgress,
            0,
            60,
            0,
            0,
            false,
            "9001",
            "koraalrif",
            new Dictionary<string, int>(),
            true,
            false,
            false,
            false,
            false,
            [],
            [],
            null,
            null,
            PupilQuestionSet.Groep78,
            JourneyThemeKey: PupilJourneyTheme.ZeeExpeditie);

        var body = PupilReisSsrHtml.BuildBody(
            state,
            def,
            culture,
            registry,
            "",
            "/leerling/reis/answer",
            null,
            true,
            PupilJourneyTheme.ZeeExpeditie);

        var html = $"""
            <!DOCTYPE html>
            <html lang="nl"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><base href="http://127.0.0.1/"></head>
            <body class="ll-g78-shell t-zee">{body}</body></html>
            """;

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        var page = await browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        await InstallWwwrootRoutingAsync(page, repoRoot);
        await page.SetContentAsync(html);
        await AddPupilReisStylesAsync(page, repoRoot);

        Assert.Equal(0, await page.Locator(".ll-question__head .ll-info-btn").CountAsync());
        Assert.Equal(0, await page.Locator("[data-testid=ll-question-imagine]").CountAsync());

        var coachBubble = page.Locator("[data-testid=ll-g78-coach-imagine]:visible, [data-testid=ll-g78-coach-mobile] [data-testid=ll-g78-coach-imagine]");
        await coachBubble.First.WaitForAsync();
        var bubbleText = await coachBubble.First.InnerTextAsync();
        Assert.Contains(imagineBody, bubbleText, StringComparison.Ordinal);
        Assert.Contains(culture["Leerling.Reis.Imagine"].TrimEnd('…', '.'), bubbleText, StringComparison.OrdinalIgnoreCase);

        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(artifactDir, $"g78-reis-lobster-{width}.png"),
            FullPage = true
        });
    }

    private static async Task InstallWwwrootRoutingAsync(IPage page, string repoRoot)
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
            if (string.Equals(relative, "leerling/werelden/img/kreeft-welkom.png", StringComparison.OrdinalIgnoreCase)
                || string.Equals(relative, "leerling/werelden/img/kreeft-portret.png", StringComparison.OrdinalIgnoreCase))
            {
                var placeholder = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "images", "brand", "lobsy-coach-b-avatar.png");
                if (File.Exists(placeholder))
                {
                    await route.FulfillAsync(new RouteFulfillOptions { Path = placeholder });
                    return;
                }
            }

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
    }

    private static async Task AddPupilReisStylesAsync(IPage page, string repoRoot)
    {
        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
        foreach (var url in PageAssetCatalog.StylesheetsForPupilSsr("/leerling/reis")
                     .Concat(PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/reis")))
        {
            var path = Path.Combine(wwwroot, url.Split('?')[0].TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
            {
                await page.AddStyleTagAsync(new PageAddStyleTagOptions { Path = path });
            }
        }
    }

    private static string RepoRoot()
        => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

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
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => default;

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => default;
    }

    private sealed class AnonymousAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
    }
}
