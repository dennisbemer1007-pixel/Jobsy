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
    private const string ArtifactDir = "/opt/cursor/artifacts/g78-stap3";

    [Theory]
    [InlineData(1, 390, 844, "leuk-390")]
    [InlineData(1, 1280, 900, "leuk-1280")]
    [InlineData(2, 390, 844, "niet-leuk-390")]
    [InlineData(2, 1280, 900, "niet-leuk-1280")]
    public async Task Island_categorized_steps_screenshot(int step, int width, int height, string fileStem)
    {
        await EnsureChromiumAsync();
        Directory.CreateDirectory(ArtifactDir);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        var page = await OpenIslandStepAsync(browser, step, width, height);
        await AssertChipLabelsFitInsideButtonsAsync(page);
        await WaitForMobileCoachPortraitAsync(page);
        await Assertions.Expect(page.Locator(".mk-cats:visible")).ToHaveCountAsync(1);
        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(ArtifactDir, $"{fileStem}.png"),
            FullPage = true
        });
    }

    [Theory]
    [InlineData(1, 360)]
    [InlineData(1, 390)]
    [InlineData(2, 360)]
    [InlineData(2, 390)]
    public async Task Island_chip_labels_do_not_overflow_buttons(int step, int width)
    {
        await EnsureChromiumAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        var page = await OpenIslandStepAsync(browser, step, width, height: 844);
        await AssertChipLabelsFitInsideButtonsAsync(page);
    }

    private static async Task AssertChipLabelsFitInsideButtonsAsync(IPage page)
    {
        var offenders = await page.EvaluateAsync<string[]>(
          """
      () => {
        const bad = [];
        document.querySelectorAll('.mk-cat .pchip').forEach(btn => {
          if (!(btn instanceof HTMLElement)) return;
          const style = getComputedStyle(btn);
          if (style.display === 'none' || style.visibility === 'hidden') return;
          const step = btn.closest('[data-ll-island-step]');
          if (step instanceof HTMLElement && step.hidden) return;
          const label = btn.querySelector('.pchip-label');
          const el = label instanceof HTMLElement ? label : btn;
          if (el.scrollWidth > el.clientWidth + 1) {
            bad.push((el.textContent || '').trim());
          }
          if (btn.scrollWidth > btn.clientWidth + 1) {
            bad.push((btn.textContent || '').trim());
          }
        });
        return [...new Set(bad)];
      }
      """);

        Assert.Empty(offenders);
    }

    private static async Task WaitForMobileCoachPortraitAsync(IPage page)
    {
        var ring = page.Locator(".ll-g78-coach-mobile:visible .ring");
        if (await ring.CountAsync() == 0)
        {
            return;
        }

        await ring.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await page.WaitForFunctionAsync(
          """
      async () => {
        const ring = document.querySelector('.ll-g78-coach-mobile:not([hidden]) .ring');
        if (!ring) return false;
        const style = getComputedStyle(ring);
        const bg = style.backgroundImage;
        if (!bg || bg === 'none') return false;
        const match = bg.match(/url\\(["']?([^"')]+)["']?\\)/);
        if (!match) return false;
        let src = match[1];
        if (src.startsWith('/')) {
          src = new URL(src, document.baseURI).href;
        }
        return await new Promise(resolve => {
          const img = new Image();
          img.onload = () => resolve(img.naturalWidth > 0);
          img.onerror = () => resolve(false);
          img.src = src;
        });
      }
      """,
          null,
          new PageWaitForFunctionOptions { Timeout = 15_000 });
    }

    private static async Task<IPage> OpenIslandStepAsync(IBrowser browser, int step, int width, int height)
    {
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
        var cssLobster = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "css", "features", "leerling-g78-lobster.css");
        var jsPath = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "js", "leerling-journey-ssr.js");
        var html = $"""
      <!DOCTYPE html>
      <html lang="nl"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><base href="http://127.0.0.1/"></head>
      <body class="ll-g78-shell t-zee" lang="nl">{body}</body></html>
      """;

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
        if (File.Exists(cssLobster))
        {
            await page.AddStyleTagAsync(new PageAddStyleTagOptions { Path = cssLobster });
        }

        await page.AddScriptTagAsync(new PageAddScriptTagOptions { Path = jsPath });

        if (step == 2)
        {
            await page.Locator("[data-ll-island-next]").ClickAsync();
        }

        await Assertions.Expect(page.Locator(".mk-cats:visible")).ToHaveCountAsync(1);
        return page;
    }

    private static async Task EnsureChromiumAsync()
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);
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
