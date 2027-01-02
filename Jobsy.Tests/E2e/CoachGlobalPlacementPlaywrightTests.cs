using Microsoft.Playwright;

namespace Jobsy.Tests.E2e;

/// <summary>
/// Product gate: lobster coach inside viewport and clear of clickables (360/390/1024/1280).
/// </summary>
[Collection("PlaywrightSmoke")]
public sealed class CoachGlobalPlacementPlaywrightTests
{
    private static readonly CoachVariantBOverlapAuditSupport.AuditPage[] PlacementPages =
    [
        new("candidate-home", "/home", KbE2e.DefaultCompleteEmail),
        new("candidate-paspoort", "/candidate/paspoort", KbE2e.DefaultCompleteEmail),
        new("candidate-tests", "/candidate/ontdekkingsreis", KbE2e.DefaultCompleteEmail),
        new("candidate-sollicitaties", "/candidate/applications", KbE2e.DefaultCompleteEmail),
        new("candidate-carriere", "/carriere", KbE2e.DefaultCompleteEmail),
        new("candidate-banenkaart-auth", "/banenkaart", KbE2e.DefaultCompleteEmail),
        new("public-banenkaart", "/banenkaart", null),
        new("login", "/login", null),
        new("status-404", "/status/404", null),
        new("werkgever", "/werkgever", VacancyWizardE2e.EmployerEmail),
        new("werkgever-sollicitaties", "/werkgever/sollicitaties?view=lijst", VacancyWizardE2e.EmployerEmail),
        new("school", "/school", "schoolbeheer@jobsy.local"),
        new("leraar", "/leraar", "leraar@jobsy.local"),
        new("admin", "/admin", "admin@jobsy.local"),
        new("startpagina", "/", null),
        new("werkgever-loopbaan-apk", "/werkgever/loopbaan-apk", VacancyWizardE2e.EmployerEmail),
    ];

    [Fact(Timeout = 900_000)]
    public async Task Coach_stays_in_viewport_and_clear_of_controls_on_role_hubs()
    {
        _ = TestContext.Current.CancellationToken;
        var baseUrl = await KbE2e.TryReadyBaseUrlAsync();
        if (baseUrl is null)
        {
            return;
        }

        await CoachVariantBOverlapAuditSupport.EnsureSchoolsEnabledAsync();
        await CoachVariantBOverlapAuditSupport.EnsureEmployersEnabledAsync();
        await CoachVariantBOverlapAuditSupport.EnsureEmployerLoopbaanApkEnabledAsync();

        var outDir = "/opt/cursor/artifacts/coach-placement-gate";
        Directory.CreateDirectory(outDir);

        Microsoft.Playwright.Program.Main(["install", "chromium"]);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });

        var failures = new List<string>();

        foreach (var (width, height) in new[] { (360, 740), (390, 844), (1024, 768), (1280, 800) })
        {
            await using var context = await browser.NewContextAsync(KbE2e.ContextFor(width, height));
            await PlaywrightCookieConsent.AcceptAsync(context);
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(120_000);

            string? activeLogin = "__guest__";
            foreach (var entry in PlacementPages)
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
                await page.WaitForTimeoutAsync(400);

                var viewport = await CoachVariantBOverlapAuditSupport.EvaluateCoachViewportFitAsync(page);
                var overlap = await CoachVariantBOverlapAuditSupport.EvaluateOverlapAsync(page);

                var slug = $"{entry.Name}-{width}";
                await page.ScreenshotAsync(new()
                {
                    Path = Path.Combine(outDir, $"coach-placement-{slug}.png"),
                });

                if (viewport.Skip)
                {
                    failures.Add($"{slug}: missing coach ({viewport.Reason})");
                    continue;
                }

                if (!viewport.Ok)
                {
                    failures.Add($"{slug}: viewport ({viewport.Reason})");
                }

                if (!overlap.Skip && !overlap.Ok)
                {
                    failures.Add($"{slug}: overlap ({overlap.Reason})");
                }
            }
        }

        if (failures.Count > 0)
        {
            Assert.Fail(string.Join(Environment.NewLine, failures));
        }
    }
}
