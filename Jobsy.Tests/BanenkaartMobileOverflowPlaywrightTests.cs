using Microsoft.Playwright;

namespace Jobsy.Tests;

/// <summary>
/// Kandidaat polish 01+02: at 390×844 the banenkaart must not overflow horizontally;
/// the two-row filter bar keeps Filters / travel / Match / Lijst in view without swipe.
/// Soft-skips without <c>JOBSY_E2E_BASE_URL</c>.
/// </summary>
[Collection("PlaywrightSmoke")]
public class BanenkaartMobileOverflowPlaywrightTests
{
    private const string DefaultEmail = "kandidaat@jobsy.local";
    private const string DefaultPassword = "Jobsy123!";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Mobile_390_no_overflow_and_filter_bar_visible(bool loggedIn)
    {
        var baseUrl = BaseUrl();
        if (baseUrl is null || !await IsReachableAsync(baseUrl))
        {
            return;
        }

        await EmployersPlaywrightGuard.SkipIfEmployersOffAsync(baseUrl);

        await using var browser = await LaunchAsync();
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 390, Height = 844 },
            HasTouch = true,
            IsMobile = true,
            IgnoreHTTPSErrors = true
        });
        await PlaywrightCookieConsent.AcceptAsync(context);
        var page = await context.NewPageAsync();

        if (loggedIn && !await TryLoginAsync(page, baseUrl))
        {
            return;
        }

        await page.GotoAsync(baseUrl + "/banenkaart", new()
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = 90_000
        });
        await page.WaitForSelectorAsync(".jobsy-discovery, #job-map, .kb-filter-bar", new() { Timeout = 60_000 });
        await PlaywrightCookieConsent.AcceptOnPageAsync(page);
        await WaitForBlazorInteractiveAsync(page);
        await DismissStartPromptAsync(page);

        await AssertNoHorizontalOverflowAsync(page);
        await AssertFilterBarFitsAsync(page);
        await AssertMapWidthAsync(page);

        await OpenAndCloseFilterSheetIfPresentAsync(page);

        var lijst = page.Locator(".kb-filter-bar [data-testid=kb-view-toggle], .kb-chip--toggle")
            .Filter(new() { HasTextString = "Lijst" });
        if (await lijst.CountAsync() > 0)
        {
            await Assertions.Expect(lijst.First).ToBeVisibleAsync();
        }

        var match = page.Locator(".kb-filter-bar [data-testid=kb-match-button]");
        if (await match.CountAsync() > 0)
        {
            await Assertions.Expect(match.First).ToBeVisibleAsync();
        }

        // Cluster sheet edges while still in map mode (list mode hides .map-pane).
        var opened = await page.EvaluateAsync<bool>("""
            async () => {
              if (!window.jobMap || typeof window.jobMap.debugOpenLargestCluster !== 'function') return false;
              try { return await window.jobMap.debugOpenLargestCluster(); } catch { return false; }
            }
            """);
        if (opened)
        {
            await page.WaitForSelectorAsync(
                ".map-cluster-sheet.map-popup--docked, .map-cluster-sheet",
                new() { State = WaitForSelectorState.Visible, Timeout = 15_000 });
            var sheetOk = await page.EvaluateAsync<bool>("""
                () => {
                  const sheet = document.querySelector('.map-cluster-sheet');
                  if (!sheet) return true;
                  const r = sheet.getBoundingClientRect();
                  return r.right <= 390 - 7.5;
                }
                """);
            Assert.True(sheetOk, "Cluster sheet right edge must stay within the 390 viewport (8px inset).");

            var chipOk = await page.EvaluateAsync<bool>("""
                () => {
                  const chip = document.querySelector('.map-cluster-chip');
                  if (!chip || chip.hasAttribute('hidden')) return true;
                  const r = chip.getBoundingClientRect();
                  return r.left >= 0 && r.right <= 390;
                }
                """);
            Assert.True(chipOk, "Count pill must be fully inside the viewport.");

            await page.Keyboard.PressAsync("Escape");
            await page.WaitForTimeoutAsync(200);
        }

        if (await lijst.CountAsync() > 0)
        {
            await lijst.First.ClickAsync(new() { Force = true });
            await page.WaitForTimeoutAsync(400);
            await AssertNoHorizontalOverflowAsync(page);
        }
    }

    private static Task WaitForBlazorInteractiveAsync(IPage page)
        => PlaywrightBanenkaartWait.WaitForInteractiveAsync(page);

    private static async Task DismissStartPromptAsync(IPage page)
    {
        var later = page.Locator(".kb-start-prompt__later");
        if (await later.CountAsync() == 0)
        {
            return;
        }

        try
        {
            await later.First.ClickAsync(new() { Timeout = 5_000 });
            await page.WaitForTimeoutAsync(400);
        }
        catch (Exception ex) when (ex is PlaywrightException or TimeoutException)
        {
            // Prompt may already have closed itself after the circuit started.
        }
    }

    private static async Task OpenAndCloseFilterSheetIfPresentAsync(IPage page)
    {
        var filters = page.Locator(".kb-filter-bar [data-testid=kb-filters-button]");
        if (await filters.CountAsync() == 0)
        {
            return;
        }

        var button = filters.First;
        await button.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10_000 });
        var sheet = page.Locator("#discovery-filters");
        Exception? lastError = null;
        for (var attempt = 0; attempt < 3; attempt++)
        {
            await button.ClickAsync();
            try
            {
                await sheet.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 8_000 });
                lastError = null;
                break;
            }
            catch (Exception ex) when (ex is PlaywrightException or TimeoutException)
            {
                lastError = ex;
                await page.WaitForTimeoutAsync(400);
            }
        }

        if (lastError is not null)
        {
            throw lastError;
        }

        var close = page.Locator("#discovery-filters button[aria-label], #discovery-filters .filter-sheet__close, #discovery-filters .btn-close");
        if (await close.CountAsync() > 0)
        {
            await close.First.ClickAsync();
        }
        else
        {
            await page.Keyboard.PressAsync("Escape");
        }
    }

    private static async Task AssertNoHorizontalOverflowAsync(IPage page)
    {
        var report = await page.EvaluateAsync<OverflowReport>("""
            () => {
              const scope = document.querySelector('.jobsy-discovery[data-banenkaart-ssr="1"]')
                || document.querySelector('.jobsy-discovery')
                || document.querySelector('.app-main')
                || document.body;
              const docW = scope.scrollWidth;
              const offenders = [];
              for (const el of scope.querySelectorAll('*')) {
                const bar = el.closest('.kb-filter-bar');
                if (bar && el !== bar) continue;
                const chips = el.closest('.kb-filter-chips');
                if (chips && el !== chips) continue;
                const carousel = el.closest('.highlight-carousel');
                if (carousel && el !== carousel) continue;
                const mockupTop = el.closest('.kb-mockup-top');
                if (mockupTop && el !== mockupTop) continue;
                const r = el.getBoundingClientRect();
                if (r.width <= 0 || r.height <= 0) continue;
                if (r.right > 391.5) {
                  offenders.push((el.className || el.tagName || '').toString().slice(0, 80));
                  if (offenders.length >= 8) break;
                }
              }
              const barEl = document.querySelector('.kb-filter-bar');
              const barBox = barEl ? barEl.getBoundingClientRect().width : 0;
              return { docW, offenders, chipBox: barBox };
            }
            """);
        Assert.True(report.DocW <= 390, $"documentElement.scrollWidth was {report.DocW}, expected ≤ 390. Offenders: {string.Join(", ", report.Offenders)}");
        Assert.Empty(report.Offenders);
        if (report.ChipBox > 0)
        {
            Assert.True(report.ChipBox <= 390, $"Filter bar box width {report.ChipBox} exceeds 390.");
        }
    }

    private static async Task AssertFilterBarFitsAsync(IPage page)
    {
        var fit = await page.EvaluateAsync<bool>("""
            () => {
              const bar = document.querySelector('.kb-filter-bar');
              if (!bar) return true;
              const r = bar.getBoundingClientRect();
              if (r.width > 390) return false;
              // No horizontal scrolling on the bar itself.
              if (bar.scrollWidth > bar.clientWidth + 2) return false;
              return true;
            }
            """);
        Assert.True(fit, "Mobile filter bar must fit without horizontal scrolling.");
    }

    private static async Task AssertMapWidthAsync(IPage page)
    {
        var w = await page.EvaluateAsync<double>("""
            () => {
              const map = document.querySelector('#job-map');
              return map ? map.getBoundingClientRect().width : 0;
            }
            """);
        if (w > 0)
        {
            Assert.True(w <= 390, $"#job-map width {w} exceeds 390");
        }
    }

    private sealed class OverflowReport
    {
        public double DocW { get; set; }
        public string[] Offenders { get; set; } = [];
        public double ChipBox { get; set; }
    }

    private static string? BaseUrl()
    {
        var baseUrl = (Environment.GetEnvironmentVariable("JOBSY_E2E_BASE_URL") ?? "").Trim().TrimEnd('/');
        return string.IsNullOrWhiteSpace(baseUrl) ? null : baseUrl;
    }

    private static async Task<IBrowser> LaunchAsync()
    {
        Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var playwright = await Playwright.CreateAsync();
        return await playwright.Chromium.LaunchAsync(new() { Headless = true });
    }

    private static async Task<bool> IsReachableAsync(string baseUrl)
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            using var resp = await http.GetAsync(baseUrl);
            return resp.IsSuccessStatusCode || (int)resp.StatusCode is >= 300 and < 500;
        }
        catch
        {
            return false;
        }
    }

    private static async Task<bool> TryLoginAsync(IPage page, string baseUrl)
    {
        var email = Environment.GetEnvironmentVariable("JOBSY_E2E_CANDIDATE_EMAIL") ?? DefaultEmail;
        var password = Environment.GetEnvironmentVariable("JOBSY_E2E_CANDIDATE_PASSWORD") ?? DefaultPassword;
        try
        {
            await page.GotoAsync(baseUrl + "/login", new() { WaitUntil = WaitUntilState.DOMContentLoaded, Timeout = 60_000 });
            await page.FillAsync("input[name='email']", email);
            await page.FillAsync("input[name='password']", password);
            var submit = page.Locator("button.login-submit, button.au-submit[type=submit]");
            await page.WaitForFunctionAsync(
                "() => { const b = document.querySelector('button.login-submit, button.au-submit[type=submit]'); return b && !b.disabled; }",
                null,
                new() { Timeout = 30_000 });
            await Task.WhenAll(
                page.WaitForURLAsync(
                    url => !url.Contains("/login", StringComparison.OrdinalIgnoreCase),
                    new() { Timeout = 60_000 }),
                submit.ClickAsync());
            return !page.Url.Contains("/login", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}
