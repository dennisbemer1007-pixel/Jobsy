using Microsoft.Playwright;

namespace Jobsy.Tests.E2e;

/// <summary>Saves 390 + 1280 screenshots with coach visible for acc evidence (soft-skip without E2E URL).</summary>
[Collection("PlaywrightSmoke")]
public sealed class CoachRoleEvidenceScreenshotTests
{
    private static readonly (string Slug, string Path, string? Email)[] Shots =
    [
        ("kandidaat-home", "/home", KbE2e.DefaultCompleteEmail),
        ("banenkaart-gast", "/banenkaart", null),
        ("banenkaart-cookie", "/banenkaart", null),
        ("login", "/login", null),
        ("status-404", "/status/404", null),
        ("werkgever", "/werkgever", VacancyWizardE2e.EmployerEmail),
        ("school", "/school", "schoolbeheer@jobsy.local"),
        ("leraar", "/leraar", "leraar@jobsy.local"),
        ("admin", "/admin", "admin@jobsy.local"),
        ("gemeente", "/home", "gemeente@jobsy.local"),
        ("loopbaan-apk", "/loopbaan-apk", null),
    ];

    [Fact(Timeout = 600_000)]
    public async Task Capture_coach_evidence_screenshots()
    {
        _ = TestContext.Current.CancellationToken;
        var baseUrl = await KbE2e.TryReadyBaseUrlAsync();
        if (baseUrl is null)
        {
            return;
        }

        var outDir = "/opt/cursor/artifacts/coach-role-evidence";
        Directory.CreateDirectory(outDir);

        Microsoft.Playwright.Program.Main(["install", "chromium"]);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });

        foreach (var (width, height) in new[] { (390, 844), (1280, 800) })
        {
            await using var context = await browser.NewContextAsync(KbE2e.ContextFor(width, height));
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(120_000);

            foreach (var (slug, path, email) in Shots)
            {
                if (slug == "banenkaart-cookie")
                {
                    await context.ClearCookiesAsync();
                    await page.GotoAsync($"{baseUrl}/banenkaart", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                }
                else
                {
                    await PlaywrightCookieConsent.AcceptAsync(context);
                    await context.ClearCookiesAsync();
                    if (!string.IsNullOrEmpty(email))
                    {
                        Assert.True(await CoachVariantBOverlapAuditSupport.LoginAsync(page, baseUrl, email));
                    }

                    await page.GotoAsync($"{baseUrl}{path}", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                }

                await CoachVariantBOverlapAuditSupport.WaitForCoachChromeAsync(page, slug);
                await page.WaitForTimeoutAsync(500);
                await page.ScreenshotAsync(new()
                {
                    Path = Path.Combine(outDir, $"{slug}-{width}.png"),
                });
            }
        }
    }
}
