using System.Text.Json;
using Microsoft.Playwright;

namespace Jobsy.Tests.E2e;

/// <summary>
/// Coach must not shrink candidate horizontal layout (390px). Bottom clearance only.
/// </summary>
[Collection("PlaywrightSmoke")]
[Trait("Suite", "FunctionalE2e")]
public sealed class CoachCandidateContentWidthPlaywrightTests
{
    private const int Width = 390;
    private const int Height = 844;
    private const double SideMarginBudget = 16;

    private static readonly CoachVariantBOverlapAuditSupport.AuditPage[] Pages =
    [
        new("banenkaart-guest", "/banenkaart", null),
        new("banenkaart-auth", "/banenkaart", KbE2e.DefaultCompleteEmail),
        new("paspoort", "/candidate/paspoort", KbE2e.DefaultCompleteEmail),
        new("tests", "/candidate/ontdekkingsreis", KbE2e.DefaultCompleteEmail),
        new("sollicitaties", "/candidate/applications", KbE2e.DefaultCompleteEmail),
        new("carriere", "/carriere", KbE2e.DefaultCompleteEmail),
    ];

    [Fact(Timeout = 600_000)]
    public async Task Main_and_banenkaart_lade_span_viewport_at_390()
    {
        _ = TestContext.Current.CancellationToken;
        var baseUrl = await KbE2e.TryReadyBaseUrlAsync();
        if (baseUrl is null)
        {
            return;
        }

        await CoachVariantBOverlapAuditSupport.EnsureEmployersEnabledAsync();

        Microsoft.Playwright.Program.Main(["install", "chromium"]);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(KbE2e.ContextFor(Width, Height));
        await PlaywrightCookieConsent.AcceptAsync(context);
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(120_000);

        var failures = new List<string>();
        string? activeLogin = "__guest__";

        foreach (var entry in Pages)
        {
            if (!string.Equals(activeLogin, entry.LoginEmail ?? "__guest__", StringComparison.Ordinal))
            {
                await context.ClearCookiesAsync();
                await PlaywrightCookieConsent.AcceptAsync(context);
                if (!string.IsNullOrEmpty(entry.LoginEmail))
                {
                    Assert.True(
                        await CoachVariantBOverlapAuditSupport.LoginAsync(page, baseUrl, entry.LoginEmail),
                        $"Login failed for {entry.LoginEmail}");
                }

                activeLogin = entry.LoginEmail ?? "__guest__";
            }

            await page.GotoAsync($"{baseUrl}{entry.Path}", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await CoachVariantBOverlapAuditSupport.WaitForCoachChromeAsync(page, entry.Name);
            if (entry.Path.Equals("/banenkaart", StringComparison.OrdinalIgnoreCase))
            {
                await page.Locator(".jobsy-discovery").First.WaitForAsync(new() { State = WaitForSelectorState.Attached, Timeout = 60_000 });
            }

            await page.WaitForTimeoutAsync(500);

            var layout = await page.EvaluateAsync<JsonElement>(
                @"() => {
                  const vw = window.innerWidth;
                  function rect(sel) {
                    const el = document.querySelector(sel);
                    if (!el) return null;
                    const r = el.getBoundingClientRect();
                    return { left: r.left, right: r.right, width: r.width, sel };
                  }
                  function bestRect(sels) {
                    let best = null;
                    for (const sel of sels) {
                      const r = rect(sel);
                      if (r && r.width > (best?.width || 0)) best = r;
                    }
                    return best;
                  }
                  const banenkaartSels = [
                    '.jobsy-discovery',
                    '.jobsy-discovery .kb-lagen-main',
                    '.jobsy-discovery .main.kb-lagen-main',
                    '.jobsy-discovery .job-map',
                    '.jobsy-discovery .strip',
                    '.jobsy-discovery .discovery-toolbar',
                    '.jobsy-discovery .ph.kb-panel-head'
                  ];
                  return {
                    vw,
                    main: bestRect([
                      '.app-main',
                      '.app-shell > main',
                      'main.app-content',
                      '.pub-main',
                      '.app-shell--banenkaart-shell'
                    ]),
                    banenkaart: bestRect(banenkaartSels)
                  };
                }");

            var vw = layout.GetProperty("vw").GetDouble();
            var minWidth = vw - SideMarginBudget * 2 - 2;
            if (layout.TryGetProperty("main", out var mainEl) && mainEl.ValueKind == JsonValueKind.Object)
            {
                var w = mainEl.GetProperty("width").GetDouble();
                var right = mainEl.GetProperty("right").GetDouble();
                if (w < minWidth || right > vw + 1.5)
                {
                    failures.Add(
                        $"{entry.Name}: main width={w:F0} right={right:F0} vw={vw} (min {minWidth:F0})");
                }
            }

            if (entry.Path.Equals("/banenkaart", StringComparison.OrdinalIgnoreCase))
            {
                if (!layout.TryGetProperty("banenkaart", out var bkEl) || bkEl.ValueKind != JsonValueKind.Object)
                {
                    failures.Add($"{entry.Name}: banenkaart-surface niet gevonden");
                }
                else
                {
                    var w = bkEl.GetProperty("width").GetDouble();
                    var right = bkEl.GetProperty("right").GetDouble();
                    var sel = bkEl.TryGetProperty("sel", out var s) ? s.GetString() : "?";
                    if (w < minWidth || right > vw + 1.5)
                    {
                        failures.Add(
                            $"{entry.Name}: {sel} width={w:F0} right={right:F0} vw={vw} (min {minWidth:F0})");
                    }
                }
            }
        }

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }
}
