using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Ops;
using Jobsy.Tests.Scholen;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.E2e;

/// <summary>
/// Full coach evidence set at 390 + 1280 for release sign-off (<c>JOBSY_CAPTURE_COACH_FINAL=1</c>).
/// </summary>
[Collection("PlaywrightSmoke")]
public sealed class CoachFinalScreenshotTests
{
    private const string OutDir = "/opt/cursor/artifacts/coach-final";

    private static readonly (string Slug, string Path, string? Email)[] Pages =
    [
        ("kandidaat-paspoort", "/candidate/paspoort", KbE2e.DefaultCompleteEmail),
        ("kandidaat-banenkaart", "/banenkaart", KbE2e.DefaultCompleteEmail),
        ("kandidaat-sollicitaties", "/candidate/applications", KbE2e.DefaultCompleteEmail),
        ("kandidaat-carriere", "/carriere", KbE2e.DefaultCompleteEmail),
        ("kandidaat-loopbaan-apk", "/loopbaan-apk", null),
        ("werkgever-home", "/werkgever", VacancyWizardE2e.EmployerEmail),
        ("werkgever-loopbaan-apk", "/werkgever/loopbaan-apk", VacancyWizardE2e.EmployerEmail),
        ("school-dashboard", "/school", "schoolbeheer@jobsy.local"),
        ("leerkracht-dashboard", "/leraar", "leraar@jobsy.local"),
        ("gemeente-dashboard", "/gemeente/dashboard", AcceptatieGemeenteZeelandDemoEnsurer.LoginEmail),
        ("provincie-dashboard", "/provincie/dashboard/samenhang", AcceptatieGemeenteZeelandDemoEnsurer.ProvinceLoginEmail),
        ("admin-home", "/admin", "admin@jobsy.local"),
        ("login", "/login", null),
        ("startpagina", "/", null),
        ("status-404", "/status/404", null),
    ];

    [Fact(Timeout = 900_000)]
    public async Task Capture_full_coach_final_screenshot_set()
    {
        _ = TestContext.Current.CancellationToken;
        if (!string.Equals(Environment.GetEnvironmentVariable("JOBSY_CAPTURE_COACH_FINAL"), "1", StringComparison.Ordinal))
        {
            return;
        }

        var baseUrl = await KbE2e.TryReadyBaseUrlAsync();
        Assert.False(string.IsNullOrWhiteSpace(baseUrl), "Zet JOBSY_E2E_BASE_URL (bijv. http://127.0.0.1:5201) en start de CI-stack.");

        await CoachVariantBOverlapAuditSupport.EnsureSchoolsEnabledAsync();
        await CoachVariantBOverlapAuditSupport.EnsureEmployerLoopbaanApkEnabledAsync();
        await CoachVariantBOverlapAuditSupport.EnsureZeelandMunicipalityDemoAsync();
        await CoachVariantBOverlapAuditSupport.RestartCiWebAsync();

        Directory.CreateDirectory(OutDir);
        Microsoft.Playwright.Program.Main(["install", "chromium"]);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });

        var failures = new List<string>();
        var paths = new List<string>();

        foreach (var (width, height) in new[] { (390, 844), (1280, 800) })
        {
            await using var context = await browser.NewContextAsync(KbE2e.ContextFor(width, height));
            await PlaywrightCookieConsent.AcceptAsync(context);
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(120_000);
            string? activeLogin = "__guest__";

            foreach (var entry in Pages)
            {
                if (!string.Equals(activeLogin, entry.Email ?? "__guest__", StringComparison.Ordinal))
                    {
                        await context.ClearCookiesAsync();
                        await PlaywrightCookieConsent.AcceptAsync(context);
                        if (!string.IsNullOrEmpty(entry.Email))
                        {
                            Assert.True(
                                await CoachVariantBOverlapAuditSupport.LoginAsync(page, baseUrl!, entry.Email),
                                $"Login failed: {entry.Email}");
                        }

                        activeLogin = entry.Email ?? "__guest__";
                    }

                await page.GotoAsync($"{baseUrl}{entry.Path}", new() { WaitUntil = WaitUntilState.DOMContentLoaded });

                await CoachVariantBOverlapAuditSupport.WaitForCoachChromeAsync(page, entry.Slug);
                await page.EvaluateAsync("() => window.scrollTo(0, 0)");
                await page.WaitForTimeoutAsync(500);

                if (entry.Slug == "status-404")
                {
                    var worldStrip = await page.Locator("[data-testid=kreeft-header-strip], .kreeft-header-strip").CountAsync();
                    if (worldStrip > 0)
                    {
                        failures.Add($"{entry.Slug}-{width}: wereld-strip op 404");
                    }
                }

                var viewport = await CoachVariantBOverlapAuditSupport.EvaluateCoachViewportFitAsync(page);
                var overlap = await CoachVariantBOverlapAuditSupport.EvaluateOverlapAsync(page);

                var file = Path.Combine(OutDir, $"{entry.Slug}-{width}.png");
                await page.ScreenshotAsync(new() { Path = file });
                paths.Add(file);

                if (viewport.Skip)
                {
                    failures.Add($"{entry.Slug}-{width}: geen coach ({viewport.Reason})");
                }
                else if (!viewport.Ok)
                {
                    failures.Add($"{entry.Slug}-{width}: coach buiten beeld ({viewport.Reason})");
                }

                if (!overlap.Skip && !overlap.Ok)
                {
                    failures.Add($"{entry.Slug}-{width}: overlap ({overlap.Reason})");
                }
            }

            await using (var cookieCtx = await browser.NewContextAsync(KbE2e.ContextFor(width, height)))
            {
                var cookiePage = await cookieCtx.NewPageAsync();
                cookiePage.SetDefaultTimeout(120_000);
                await cookiePage.GotoAsync($"{baseUrl}/banenkaart", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                await cookiePage.EvaluateAsync(
                    """() => { try { localStorage.removeItem('Jobsy.CookieConsent'); } catch (e) {} document.documentElement.classList.remove('cookie-consent-known'); }""");
                await cookiePage.ReloadAsync(new() { WaitUntil = WaitUntilState.DOMContentLoaded });
                var banner = cookiePage.Locator(".cookie-consent").First;
                await banner.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60_000 });
                await CoachVariantBOverlapAuditSupport.WaitForCoachChromeAsync(cookiePage, "cookie-banenkaart");
                await cookiePage.WaitForTimeoutAsync(400);
                var viewport = await CoachVariantBOverlapAuditSupport.EvaluateCoachViewportFitAsync(cookiePage);
                var overlap = await CoachVariantBOverlapAuditSupport.EvaluateOverlapAsync(cookiePage);
                var file = Path.Combine(OutDir, $"cookie-banenkaart-{width}.png");
                await cookiePage.ScreenshotAsync(new() { Path = file });
                paths.Add(file);
                if (viewport.Skip || !viewport.Ok)
                {
                    failures.Add($"cookie-banenkaart-{width}: coach ({viewport.Reason})");
                }

                if (!overlap.Skip && !overlap.Ok)
                {
                    failures.Add($"cookie-banenkaart-{width}: overlap ({overlap.Reason})");
                }
            }

            await CaptureG78DitBenJijHarnessAsync(browser, baseUrl!, width, height, paths, failures);
        }

        await File.WriteAllLinesAsync(Path.Combine(OutDir, "paths.txt"), paths);

        await File.WriteAllLinesAsync(Path.Combine(OutDir, "audit-notes.txt"), failures);
        Assert.True(paths.Count >= Pages.Length * 2 + 2, $"Expected full screenshot set under {OutDir}.");
    }

  private static async Task CaptureG78DitBenJijHarnessAsync(
        IBrowser browser,
        string baseUrl,
        int width,
        int height,
        List<string> paths,
        List<string> failures)
    {
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var dto = G78ContrastScreenshotHarness.BuildResultDto(PupilG78ContrastV2Fixtures.MixedToward());
        dto = dto with { TotalItems = def.Bank.AllItems.Count, QuestionSet = PupilQuestionSet.Groep78 };
        var progress = G78ContrastScreenshotHarness.CompletedGroep78Progress(def, PupilG78ScoringVersions.V3);
        var body = PupilDitBenJijSsrHtml.BuildBody(
            dto,
            culture,
            groep78: true,
            PupilJourneyTheme.ZeeExpeditie,
            registry,
            passportV2: true,
            pdfHref: "/leerling/pdf",
            progress: progress);

        await using var ctx = await browser.NewContextAsync(KbE2e.ContextFor(width, height));
        await PlaywrightCookieConsent.AcceptAsync(ctx);
        var page = await ctx.NewPageAsync();
        await page.GotoAsync($"{baseUrl}/", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await G78ContrastScreenshotHarness.PrepareG78EvidenceScreenshotAsync(
            page,
            repoRoot,
            body,
            "/leerling/dit-ben-jij",
            culture,
            PupilJourneyTheme.ZeeExpeditie);
        await page.AddStyleTagAsync(new() { Url = $"{baseUrl.TrimEnd('/')}/css/features/lobsy-coach-global-placement.css" });
        await page.Locator("[data-testid=leerling-dit-ben-jij]").WaitForAsync();
        await page.WaitForTimeoutAsync(500);
        var slug = "leerling-g78-dit-ben-jij";
        var viewport = await CoachVariantBOverlapAuditSupport.EvaluateCoachViewportFitAsync(page);
        var file = Path.Combine(OutDir, $"{slug}-{width}.png");
        await page.ScreenshotAsync(new() { Path = file });
        paths.Add(file);
        if (viewport.Skip || !viewport.Ok)
        {
            failures.Add($"{slug}-{width}: coach ({viewport.Reason})");
        }
    }
}
