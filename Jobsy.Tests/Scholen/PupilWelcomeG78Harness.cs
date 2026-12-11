using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

internal static class PupilWelcomeG78Harness
{
    public const string DemoCode = "K4M-7XP";

    public static readonly IPupilQuestionSetRegistry QuestionSetRegistry = new PupilQuestionSetRegistry();

    public static CultureState CreateCulture()
    {
        var services = new ServiceCollection();
        services.AddSingleton<AuthenticationStateProvider>(new EmptyAuth());
        services.AddSingleton<IJSRuntime, NoJsRuntime>();
        services.AddSingleton(sp => new CultureState(
            sp.GetRequiredService<IJSRuntime>(),
            sp,
            sp.GetRequiredService<AuthenticationStateProvider>()));
        var culture = services.BuildServiceProvider().GetRequiredService<CultureState>();
        culture.SetLanguageAsync("nl").GetAwaiter().GetResult();
        return culture;
    }

    public static ClaimsPrincipal DemoPupil()
        => new(new ClaimsIdentity(
        [
            new Claim(PupilClaimTypes.ClassLabel, "2A"),
            new Claim(PupilClaimTypes.CodeDisplay, DemoCode),
        ],
        "test"));

    public static string RenderHtml(CultureState culture, string? scoringVersion = PupilG78ScoringVersions.V3)
    {
        var body = PupilWereldSsrHtml.BuildBody(
            culture,
            antiforgeryHtml: "",
            savedTheme: null,
            savePath: "/leerling/wereld/save",
            QuestionSetRegistry,
            scoringVersion);
        return PupilLeerlingSsrFrame.RenderDocument(new PupilLeerlingSsrDocumentOptions
        {
            PageTitle = culture["Leerling.Welkom.DocumentTitle"],
            BodyHtml = body,
            Pupil = DemoPupil(),
            RoutePath = "/leerling/wereld",
            UseGroep78Shell = true,
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            HasLobsterCoach = true,
            ShowPause = false,
            IncludeJourneyScripts = true,
        });
    }

    public static async Task<IPage> OpenPageAsync(
        IPlaywright playwright,
        string repoRoot,
        int width,
        int height,
        string? scoringVersion = PupilG78ScoringVersions.V3,
        bool reducedMotion = false)
    {
        var culture = CreateCulture();
        var html = RenderHtml(culture, scoringVersion);
        var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            ReducedMotion = reducedMotion ? ReducedMotion.Reduce : ReducedMotion.NoPreference,
        });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(30_000);
        await SetupWwwrootRoutingAsync(page, repoRoot);
        await page.SetContentAsync(html, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        foreach (var url in PageAssetCatalog.StylesheetsForPupilSsr("/leerling/wereld")
                     .Concat(PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/wereld")))
        {
            var path = Path.Combine(
                repoRoot,
                "Jobsy.Web",
                "wwwroot",
                url.Split('?')[0].TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
            {
                await page.AddStyleTagAsync(new() { Path = path });
            }
        }

        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
        foreach (var script in new[]
                 {
                     "js/jobsy-dom-safe.js",
                     "js/read-aloud.js",
                     "js/leerling-journey-ssr.js",
                     "js/leerling-g78-nickname.js",
                     "js/leerling-g78-welkom.js",
                     "js/leerling-g78-lobster.js",
                 })
        {
            await page.AddScriptTagAsync(new() { Path = Path.Combine(wwwroot, script) });
        }

        await page.WaitForTimeoutAsync(reducedMotion ? 50 : 650);
        return page;
    }

    public static async Task SetupWwwrootRoutingAsync(IPage page, string repoRoot)
    {
        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
        await page.RouteAsync("**/*", async route =>
        {
            var uri = new Uri(route.Request.Url);
            if (!string.Equals(uri.Host, "127.0.0.1", StringComparison.Ordinal))
            {
                await route.ContinueAsync();
                return;
            }

            var relative = uri.AbsolutePath.TrimStart('/');
            var leerlingWerelden = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
            if (relative.StartsWith("leerling/werelden/", StringComparison.Ordinal))
            {
                var file = Path.Combine(leerlingWerelden, relative.Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(file))
                {
                    await route.FulfillAsync(new() { Path = file });
                    return;
                }
            }

            if (string.IsNullOrEmpty(relative))
            {
                await route.ContinueAsync();
                return;
            }

            var asset = Path.Combine(wwwroot, relative.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(asset))
            {
                await route.FulfillAsync(new() { Path = asset });
                return;
            }

            await route.ContinueAsync();
        });
    }

    public static string RepoRoot()
        => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

    private sealed class EmptyAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
    }

    private sealed class NoJsRuntime : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => default;

        public ValueTask<TValue> InvokeAsync<TValue>(
            string identifier,
            CancellationToken cancellationToken,
            object?[]? args)
            => default;
    }
}
