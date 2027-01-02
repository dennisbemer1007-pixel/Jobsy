using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

public sealed class G78FeedbackScreenshotTests
{
    [Fact(Skip = "Requires Playwright browsers on CI agent; run locally for artifacts.")]
    public async Task Capture_feedback_form_and_admin_mock_widths()
    {
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var outDir = Path.Combine(repoRoot, "artifacts", "g78-stap7");
        Directory.CreateDirectory(outDir);

        var culture = new CultureState(null!, null!, null!);
        culture.InitializeFromLanguage("nl");
        var registry = new PupilQuestionSetRegistry();
        var form = new PupilG78FeedbackFormDto(
            true,
            false,
            [
                new("koraalrif", "Leerling.G78.Strip.koraalrif", PupilG78V4ReisSection.KickerKey("koraalrif"), "/leerling/werelden/img/rif-390w.jpg"),
                new("vakken", "Leerling.Vakken.Heading", null, "/leerling/werelden/img/vakken-boek.png"),
            ],
            PupilJourneyTheme.ZeeExpeditie);

        var body = PupilG78FeedbackSsrHtml.BuildPage(culture, form, "", registry, saveError: null);
        var pupil = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(PupilClaimTypes.CodeDisplay, "883-HZV"),
            new Claim(PupilClaimTypes.ClassLabel, "Groep 7A"),
        ], PupilAuthDefaults.Scheme));
        var frame = PupilLeerlingSsrFrame.RenderDocument(new PupilLeerlingSsrDocumentOptions
        {
            PageTitle = "Wat vind jij van Lobsy?",
            BodyHtml = body,
            RoutePath = "/leerling/feedback",
            UseGroep78Shell = true,
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            HasLobsterCoach = true,
            Pupil = pupil,
        });

        var pupilHtml = G78FeedbackScreenshotHarness.FullHtmlDocument(repoRoot, frame, "/leerling/feedback");
        await CaptureAsync(pupilHtml, outDir, "leerling-feedback", [390, 1280], repoRoot);

        var adminCss = await File.ReadAllTextAsync(Path.Combine(repoRoot, "Jobsy.Web/wwwroot/css/features/admin-pupil-feedback.css"));
        var adminHtml = $$"""
            <!DOCTYPE html><html lang="nl"><head><meta charset="utf-8" /><style>{{adminCss}}</style>
            <style>body{margin:0;background:#fffdf9;font-family:"Nunito Sans",sans-serif;padding:24px}</style></head>
            <body><h1 style="color:#0A2044">Feedback van leerlingen</h1>
            <p>Alle antwoorden samen, zonder namen. Alleen zichtbaar voor Lobsy beheer.</p>
            <section class="apf-parts"><div class="apf-part-row apf-part-row--high"><div><strong>Koraalrif</strong><span>Hoe ben jij?</span>
            <span class="apf-tag">Meeste moeilijke vragen</span></div></div></section></body></html>
            """;
        await CaptureAsync(adminHtml, outDir, "beheer-feedback", [390, 1280], repoRoot);
    }

    private static async Task CaptureAsync(string html, string outDir, string stem, int[] widths, string repoRoot)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        foreach (var width in widths)
        {
            var page = await browser.NewPageAsync(new BrowserNewPageOptions { ViewportSize = new ViewportSize { Width = width, Height = 1400 } });
            await page.RouteAsync("**/*", async route =>
            {
                var url = route.Request.Url;
                if (url.StartsWith("http://localhost/", StringComparison.Ordinal) || url.StartsWith("file:", StringComparison.Ordinal))
                {
                    await route.ContinueAsync();
                    return;
                }

                if (url.Contains("/leerling/werelden/", StringComparison.Ordinal))
                {
                    var rel = url.Split("/leerling/werelden/", 2)[1].Split('?')[0];
                    var file = Path.Combine(repoRoot, "Jobsy.Web/wwwroot/leerling/werelden", rel.Replace('/', Path.DirectorySeparatorChar));
                    if (File.Exists(file))
                    {
                        await route.FulfillAsync(new RouteFulfillOptions { Path = file });
                        return;
                    }
                }

                await route.ContinueAsync();
            });
            await page.SetContentAsync(html);
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = Path.Combine(outDir, $"{stem}-{width}.png"),
                FullPage = true,
            });
        }
    }
}

internal static class G78FeedbackScreenshotHarness
{
    public static string FullHtmlDocument(string repoRoot, string bodyHtml, string routePath)
    {
        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web/wwwroot");
        var css = string.Join('\n', PageAssetCatalog.StylesheetsForPupilSsr(routePath)
            .Select(href =>
            {
                var rel = href.TrimStart('/').Split('?')[0];
                var path = Path.Combine(wwwroot, rel.Replace('/', Path.DirectorySeparatorChar));
                return File.Exists(path) ? File.ReadAllText(path) : "";
            }));
        return $$"""
            <!DOCTYPE html><html lang="nl"><head><meta charset="utf-8" /><style>{{css}}</style></head>
            {{bodyHtml}}
            </html>
            """;
    }
}
