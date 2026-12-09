using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>G78 job-tile evidence for beroepsfoto fixes (brandweer / ESCO portraits).</summary>
[Collection("PlaywrightSmoke")]
public sealed class G78JobPhotoEvidencePlaywrightTests : IAsyncLifetime
{
    private static readonly string ArtifactsDir = "/opt/cursor/artifacts/g78-fotos";

    private IllustratedPagesWebFactory? _web;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public async ValueTask InitializeAsync()
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
        _web = new IllustratedPagesWebFactory();
        _ = _web.ServerAddress;
        Directory.CreateDirectory(ArtifactsDir);
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser is not null)
        {
            await _browser.DisposeAsync();
        }

        _playwright?.Dispose();
        _web?.Dispose();
    }

    [Theory]
    [InlineData(390, 844, "brandweer-job-tile-390.png")]
    [InlineData(1280, 900, "brandweer-job-tile-1280.png")]
    public async Task Brandweer_job_pick_shows_firefighter_portrait(int width, int height, string fileName)
    {
        var culture = NlCulture();
        await culture.SetLanguageAsync("nl");
        var job = DreamJobCatalog.All.Single(j => j.Key == "brandweer");
        var (domain, blurb) = PupilGroep78JobPaint.PickCardCopy(job.Key, "nl");
        var card = PupilGroep78MockHtml.JobPickCard(
            culture,
            job.Key,
            job.TitleNl,
            domain,
            blurb,
            selected: true,
            journeyThemeKey: PupilJourneyTheme.ZeeExpeditie);

        var baseUrl = _web!.ServerAddress.TrimEnd('/');
        var imgPath = PupilGroep78JobPaint.PickCardImagePath(job.Key, out var escoPhoto);
        Assert.True(escoPhoto);
        Assert.Contains("/images/beroepen/", imgPath, StringComparison.Ordinal);

        var html =
            "<!DOCTYPE html><html lang=\"nl\"><head><meta charset=\"utf-8\" />"
            + "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />"
            + $"<link rel=\"stylesheet\" href=\"{baseUrl}/css/features/scholen.css?v=ci\" />"
            + $"<link rel=\"stylesheet\" href=\"{baseUrl}/css/features/leerling-g78.css?v=ci\" />"
            + "<style>body{margin:0;background:#f7f4f0}main{max-width:720px;margin:0 auto;padding:16px}</style>"
            + "</head><body><main data-testid=\"ll-g78-job-picks\">"
            + "<p class=\"kicker\">Droombaan · voorbeeldtegel</p>"
            + card
            + "</main></body></html>";

        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        await page.SetContentAsync(html, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.WaitForSelectorAsync("[data-testid=ll-g78-job-picks] .jpick-paint img", new() { Timeout = 15000 });

        var img = page.Locator("[data-testid=ll-g78-job-picks] .jpick-paint img").First;
        var src = await img.GetAttributeAsync("src");
        Assert.False(string.IsNullOrWhiteSpace(src));
        Assert.StartsWith("/images/beroepen/", src, StringComparison.Ordinal);
        await page.Locator("[data-testid=ll-g78-job-picks] .jpick").First.ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactsDir, fileName)
        });
    }

    private static CultureState NlCulture()
    {
        var services = new ServiceCollection();
        services.AddSingleton<AuthenticationStateProvider>(new AnonymousAuth());
        services.AddSingleton<IJSRuntime>(new NoJs());
        services.AddSingleton(sp => new CultureState(
            sp.GetRequiredService<IJSRuntime>(),
            sp,
            sp.GetRequiredService<AuthenticationStateProvider>()));
        return services.BuildServiceProvider().GetRequiredService<CultureState>();
    }

    private sealed class AnonymousAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new System.Security.Claims.ClaimsPrincipal()));
    }

    private sealed class NoJs : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => ValueTask.FromResult(default(TValue)!);

        public ValueTask<TValue> InvokeAsync<TValue>(
            string identifier,
            System.Threading.CancellationToken cancellationToken,
            object?[]? args)
            => ValueTask.FromResult(default(TValue)!);
    }
}
