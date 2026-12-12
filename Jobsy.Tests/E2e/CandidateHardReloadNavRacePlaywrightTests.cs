using System.Text.Json;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;

namespace Jobsy.Tests.E2e;

/// <summary>
/// Repro: hard reload on Ontdekkingsreis then immediate header nav — URL vs DOM vs CSS on Acceptatie.
/// </summary>
[Collection("FunctionalE2e")]
[Trait("Suite", "FunctionalE2e")]
public sealed class CandidateHardReloadNavRacePlaywrightTests
{
    private const string DefaultAccUrl = "https://acceptatie.lobsy.nl";
    private const string OnboardingEmail = "onboarding.e2e@jobsy.local";
    private const string DiscoveryPath = "/candidate/ontdekkingsreis";
    private const string DiscoveryOverviewUrl = "/candidate/ontdekkingsreis?stap=overview";
    private const int NavTimeoutMs = 30_000;
    private const int OverviewTimeoutMs = 45_000;
    private const int CaseTimeoutMs = 480_000;

    [Theory(Timeout = CaseTimeoutMs)]
    [InlineData(1280, 900, 10)]
    [InlineData(390, 844, 10)]
    public async Task Hard_reload_reis_then_immediate_header_nav(int width, int height, int iterations)
    {
        _ = TestContext.Current.CancellationToken;
        var baseUrl = await ResolveBaseUrlAsync();
        if (baseUrl is null)
        {
            return;
        }

        var outDir = Path.Combine(FindRepoRoot(), "artifacts", "hard-reload-nav-race");
        Directory.CreateDirectory(outDir);
        var tag = width >= 500 ? "1280" : "390";

        Microsoft.Playwright.Program.Main(["install", "chromium"]);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(KbE2e.ContextFor(width, height));

        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(NavTimeoutMs);
        page.SetDefaultNavigationTimeout(60_000);
        var consoleErrors = new List<string>();
        page.Console += (_, msg) =>
        {
            if (msg.Type is "error" or "warning")
            {
                consoleErrors.Add($"{msg.Type}: {msg.Text}");
            }
        };

        await FunctionalE2eAuth.WarmupStackAsync(baseUrl);
        await SignInCandidateAsync(page, baseUrl);
        await EnsureDiscoveryOverviewSeedForCiStackAsync();
        await GotoDiscoveryOverviewAsync(page, baseUrl);

        var results = new List<object>();
        var targets = new[] { ("/carriere", ".career-page, .career-card"), ("/candidate/paspoort", ".passport-page"), ("/banenkaart", ".jobsy-discovery, .bk-page") };

        for (var i = 0; i < iterations; i++)
        {
            await GotoDiscoveryOverviewAsync(page, baseUrl);
            await page.ReloadAsync(new() { WaitUntil = WaitUntilState.Load, Timeout = 90_000 });
            await WaitForDiscoveryOverviewAsync(page, baseUrl, width, $"{tag} iter {i} after reload");

            var (targetHref, targetProbe) = targets[i % targets.Length];

            var circuitAtClick = await page.EvaluateAsync<string>(
                "() => document.documentElement.getAttribute('data-lobsy-circuit') || 'none'");

            var link = ResolveNavLink(page, width, targetHref);
            await WaitForPrimaryNavLinkAsync(page, width, targetHref);
            await Task.WhenAll(
                page.WaitForURLAsync(
                    u => NormalizePath(u).Equals(NormalizePath(targetHref), StringComparison.OrdinalIgnoreCase),
                    new() { Timeout = NavTimeoutMs }),
                link.ClickAsync(new() { Timeout = NavTimeoutMs }));

            await page.WaitForTimeoutAsync(400);

            var snapshot = await page.EvaluateAsync<JsonElement>(
                """
                ({ targetHref, targetProbe }) => {
                  const probes = targetProbe.split(',').map(s => s.trim());
                  const journey = !!document.querySelector('.journey-overview');
                  const targetEl = probes.map(p => document.querySelector(p)).find(Boolean);
                  const sheets = [...document.querySelectorAll('link[rel=stylesheet]')].map(l => l.href || '');
                  const routeCss = sheets.filter(h => /ontdekkingsreis|carriere|paspoort|banenkaart|app\\.min/i.test(h));
                  const sun = document.querySelector('.journey-scene__sun');
                  let sunFill = '';
                  if (sun) sunFill = getComputedStyle(sun).fill || '';
                  return {
                    href: location.pathname,
                    circuit: document.documentElement.getAttribute('data-lobsy-circuit'),
                    journeyVisible: journey,
                    targetVisible: !!targetEl,
                    urlMatchesTarget: location.pathname.replace(/\/$/, '') === targetHref.replace(/\/$/, ''),
                    contentMismatch: location.pathname.replace(/\/$/, '') === targetHref.replace(/\/$/, '') && journey && !targetEl,
                    routeCssCount: routeCss.length,
                    hasOntdekkingsreisCss: sheets.some(h => h.includes('ontdekkingsreis.css')),
                    blackSun: sunFill === 'rgb(0, 0, 0)' || sunFill === 'black',
                    sunFill
                  };
                }
                """,
                new { targetHref, targetProbe });

            results.Add(new
            {
                iteration = i,
                target = targetHref,
                circuitAtClick,
                snapshot = JsonSerializer.Deserialize<object>(snapshot.GetRawText())
            });

            if (snapshot.TryGetProperty("contentMismatch", out var mismatch) && mismatch.GetBoolean())
            {
                await page.ScreenshotAsync(new()
                {
                    Path = Path.Combine(outDir, $"mismatch-{tag}-iter{i}-{targetHref.Trim('/').Replace('/', '-')}.png"),
                    FullPage = false
                });
            }
        }

        var report = new
        {
            width,
            iterations,
            baseUrl,
            consoleErrors = consoleErrors.Take(40).ToList(),
            results
        };
        await File.WriteAllTextAsync(
            Path.Combine(outDir, $"report-{tag}.json"),
            JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));

        var mismatches = results.Count(r =>
        {
            var json = JsonSerializer.Serialize(r);
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("snapshot").TryGetProperty("contentMismatch", out var m) && m.GetBoolean();
        });

        Assert.True(mismatches == 0, $"URL/content mismatch in {mismatches}/{iterations} iterations ({tag}). See artifacts/hard-reload-nav-race/report-{tag}.json");
    }

    private static async Task SignInCandidateAsync(IPage page, string baseUrl)
    {
        await PlaywrightCookieConsent.AcceptOnPageAsync(page);
        if (FunctionalE2eGate.IsRequired
            || baseUrl.Contains("127.0.0.1", StringComparison.Ordinal)
            || baseUrl.Contains("localhost", StringComparison.OrdinalIgnoreCase))
        {
            if (!await FunctionalE2eAuth.EnsureGateCandidatePageLoginAsync(page, baseUrl))
            {
                var seeded = KbE2e.ResolveCandidateEmail();
                throw new InvalidOperationException($"Could not log in as {seeded} at {baseUrl}.");
            }

            return;
        }

        if (!await KbE2e.TryLoginAsync(page, baseUrl, OnboardingEmail, KbE2e.DefaultPassword))
        {
            throw new InvalidOperationException($"Could not log in as {OnboardingEmail} at {baseUrl}.");
        }
    }

    private static async Task EnsureDiscoveryOverviewSeedForCiStackAsync()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ConnectionStrings__JobsyDb")))
        {
            return;
        }

        var email = await ResolveOnboardingSeedEmailAsync();
        await CandidateJourneyE2e.SetDiscoveryJourneyStepsForE2eAsync(
            email,
            completedThrough: OnboardingWizardCatalog.V3StepCount,
            currentStep: OnboardingWizardCatalog.V3StepCount);
        await CandidateJourneyE2e.MarkDiscoveryJourneyCompleteForOverviewE2eAsync(email);
    }

    /// <summary>
    /// Demo login is <c>kandidaat@jobsy.local</c>; seed rows may sit on <c>Users.Email</c> (e.g. sanne@jobsy.local).
    /// </summary>
    private static async Task<string> ResolveOnboardingSeedEmailAsync()
    {
        var loginEmail = KbE2e.ResolveCandidateEmail().Trim().ToLowerInvariant();
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__JobsyDb");
        if (string.IsNullOrWhiteSpace(conn))
        {
            return loginEmail;
        }

        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseNpgsql(conn, npgsql => npgsql.UseNetTopologySuite())
            .Options;
        await using var db = new JobsyDbContext(options);
        var credential = await db.LocalAuthCredentials.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Email == loginEmail);
        if (credential is not null)
        {
            var storageEmail = await db.Users.AsNoTracking()
                .Where(u => u.Id == credential.UserId)
                .Select(u => u.Email)
                .FirstOrDefaultAsync();
            if (!string.IsNullOrWhiteSpace(storageEmail))
            {
                return storageEmail.Trim().ToLowerInvariant();
            }
        }

        return loginEmail;
    }

    private static async Task GotoDiscoveryOverviewAsync(IPage page, string baseUrl)
    {
        await page.GotoAsync(
            baseUrl + DiscoveryPath,
            new() { WaitUntil = WaitUntilState.Load, Timeout = 90_000 });
        await WaitForDiscoveryOverviewAsync(page, baseUrl, page.ViewportSize?.Width ?? 1280, "initial discovery load");
    }

    private static async Task WaitForDiscoveryOverviewAsync(IPage page, string baseUrl, int width, string phase)
    {
        var overview = page.Locator("[data-testid=\"discovery-overview-route\"], .journey-overview").First;
        try
        {
            await page.WaitForURLAsync(
                u => u.Contains("/candidate/ontdekkingsreis", StringComparison.OrdinalIgnoreCase),
                new() { Timeout = OverviewTimeoutMs });
            await overview.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = OverviewTimeoutMs });
        }
        catch (TimeoutException)
        {
            await page.GotoAsync(
                baseUrl + DiscoveryOverviewUrl,
                new() { WaitUntil = WaitUntilState.Load, Timeout = 90_000 });
            await overview.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = OverviewTimeoutMs });
        }

        await WaitForDiscoveryShellReadyForNavAsync(page, width, phase, page.Url);

        if (!await overview.IsVisibleAsync())
        {
            throw new TimeoutException(
                $"Discovery overview not visible during {phase} at {page.Url}.");
        }
    }

    /// <summary>
    /// Ontdekkingsreis is static SSR (<c>NoBlazorRuntime</c>) — no Blazor circuit or nav-interactive flag.
    /// </summary>
    private static async Task WaitForDiscoveryShellReadyForNavAsync(IPage page, int width, string phase, string url)
    {
        var isDiscoverySsr = await page.Locator("[data-discovery-ssr=\"1\"]").CountAsync() > 0;
        if (isDiscoverySsr)
        {
            var nav = width >= 500
                ? page.Locator("[data-testid=candidate-header-nav] a[href]").First
                : page.Locator("nav[data-testid=candidate-bottom-nav-ssr] a[href], nav.bottom-nav a[href]").First;
            try
            {
                await nav.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = NavTimeoutMs });
            }
            catch (TimeoutException ex)
            {
                throw new TimeoutException(
                    $"Discovery SSR shell nav not visible during {phase} at {url}.",
                    ex);
            }

            return;
        }

        try
        {
            await page.WaitForFunctionAsync(
                "() => document.documentElement.getAttribute('data-lobsy-circuit') === 'ready'",
                null,
                new() { Timeout = 60_000 });
            await page.WaitForFunctionAsync(
                "() => document.documentElement.getAttribute('data-lobsy-candidate-nav-interactive') === 'true'",
                null,
                new() { Timeout = NavTimeoutMs });
        }
        catch (TimeoutException ex)
        {
            throw new TimeoutException(
                $"Discovery Blazor shell not interactive during {phase} at {url}.",
                ex);
        }
    }

    private static ILocator ResolveNavLink(IPage page, int width, string targetHref)
    {
        if (width >= 500)
        {
            return page.Locator(
                    $"[data-testid=candidate-header-nav] a[href='{targetHref}'], " +
                    $".candidate-header-nav a[href='{targetHref}']")
                .First;
        }

        return page.Locator(
                $"nav[data-testid=candidate-bottom-nav-ssr] a[href='{targetHref}'], " +
                $"nav.bottom-nav a[href='{targetHref}']")
            .First;
    }

    private static async Task WaitForPrimaryNavLinkAsync(IPage page, int width, string targetHref)
    {
        var link = ResolveNavLink(page, width, targetHref);
        await link.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = NavTimeoutMs });
    }

    private static string NormalizePath(string url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return uri.AbsolutePath.TrimEnd('/');
        }

        return url.TrimEnd('/');
    }

    private static async Task<string?> ResolveBaseUrlAsync()
    {
        var baseUrl = FunctionalE2eGate.TryBaseUrl() ?? DefaultAccUrl;
        if (FunctionalE2eGate.IsRequired)
        {
            return await FunctionalE2eGate.RequireReachableBaseUrlAsync();
        }

        if (!await SmokeReachability.IsReachableAsync(baseUrl))
        {
            return null;
        }

        return baseUrl;
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Jobsy.sln")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException("Jobsy.sln not found.");
    }
}
