using System.Globalization;
using System.Text;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>Renders scholen SSR fixtures to /opt/cursor/artifacts for PR C evidence.</summary>
public class ScholenPrCScreenshotEvidenceTests
{
    private static readonly Guid ClassId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    [Fact]
    public async Task Capture_pr_c_portal_screenshots_390_and_1280()
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var artifactDir = "/opt/cursor/artifacts";
        Directory.CreateDirectory(artifactDir);
        var culture = new CultureState(null!, null!, null!);
        await culture.SetLanguageAsync("nl");
        var overview = BuildOverview();
        var exportHtml = WrapScholenPage(TeacherExportSsrHtml.BuildBody(ClassId, overview, "Demo retentie", culture));
        var overviewHtml = WrapScholenPage(
            TeacherKlasOverviewSsrHtml.BuildBody(ClassId, overview, 0, [], null, culture));
        var privacy = BuildPrivacy();
        var dash = BuildDashboard();
        var privacyHtml = WrapScholenPage(SchoolPortalSsrHtml.Privacy(privacy, "", culture, null, null, ""));
        var dashHtml = WrapScholenPage(SchoolPortalSsrHtml.Dashboard(dash, culture));
        var teachersHtml = WrapScholenPage(
            SchoolPortalSsrHtml.TeachersList(
                [
                    new SchoolPortalTeacherListItemDto(
                        Guid.NewGuid(),
                        "Demo Leraar",
                        "leraar@school.nl",
                        [new SchoolPortalTeacherClassChipDto(ClassId, "2B")],
                        true,
                        false,
                        DateTime.UtcNow.AddDays(-2),
                        true,
                        JobsyRoles.Teacher),
                ],
                [],
                null,
                false,
                false,
                null,
                [],
                [],
                "",
                "",
                null,
                "",
                culture,
                null));
        var pages = new (string Name, string Html)[]
        {
            ("scholen-pr-c-export", exportHtml),
            ("scholen-pr-c-leraar-overview", overviewHtml),
            ("scholen-pr-c-school-dashboard", dashHtml),
            ("scholen-pr-c-school-teachers", teachersHtml),
            ("scholen-pr-c-school-privacy-downloads", privacyHtml),
        };
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        foreach (var (name, html) in pages)
        {
            var path = Path.Combine(artifactDir, $"{name}.html");
            await File.WriteAllTextAsync(path, html, Encoding.UTF8);
            var page = await browser.NewPageAsync();
            foreach (var width in new[] { 390, 1280 })
            {
                await page.SetViewportSizeAsync(width, width <= 390 ? 1200 : 900);
                await page.GotoAsync("file://" + path);
                await page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = Path.Combine(artifactDir, $"{name}-{width}.png"),
                    FullPage = true,
                });
            }

            await page.CloseAsync();
        }
    }

    private static TeacherClassOverviewDto BuildOverview()
    {
        var previewLines = TeacherClassOverviewCsv.PreviewLines(
        [
            TeacherClassOverviewCsv.BuildRow(
                new PupilCode
                {
                    Status = PupilCodeStatus.Completed,
                    Result = new PupilResult { HollandCode = "RIS", TopValue = "Connection", DreamJobKey = "dierenarts" },
                    Progress = new PupilProgress { CompletedAtUtc = new DateTime(2026, 3, 2, 12, 0, 0, DateTimeKind.Utc) },
                },
                new SchoolClass { QuestionSet = PupilQuestionSet.Vo },
                "K7Q-M2P"),
        ]);
        return new TeacherClassOverviewDto(
            ClassId, "2B", SchoolLevel.Havo, 2, "2026-2027",
            10, 6, 2, 2, 60, 42, TestWindowState.Open, null, true, null, [],
            previewLines,
            new TeacherGroupInsightsDto(true, 6, [], [], [], [], [], [], PupilQuestionSet.Vo),
            PupilQuestionSet.Vo);
    }

    private static SchoolPrivacyDto BuildPrivacy() => new(
        new DateOnly(2026, 3, 1),
        "v1",
        new DateOnly(2026, 8, 1),
        "2025-2026",
        [],
        [],
        [
            new SchoolDownloadLogItemDto(
                new DateTime(2026, 12, 9, 14, 30, 0, DateTimeKind.Utc),
                "Demo Leraar",
                JobsyRoles.Teacher,
                "school.export.klasoverzicht-csv",
                "download",
                "2B",
                null),
        ]);

    private static SchoolDashboardDto BuildDashboard() => new(
        "Testschool",
        "Den Haag",
        "2025-2026",
        3,
        45,
        28,
        62.2,
        4,
        0,
        [],
        [],
        null);

    private static string WrapScholenPage(string body)
    {
        var root = FindRepoRoot();
        var css = File.ReadAllText(Path.Combine(root, "Jobsy.Web/wwwroot/css/features/scholen.css"));
        return $"""
<!DOCTYPE html><html lang="nl"><head><meta charset="utf-8"/>
<meta name="viewport" content="width=device-width, initial-scale=1"/>
<style>{css}</style></head>
<body class="sch-shell"><main class="sch-main">{body}</main></body></html>
""";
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

        throw new InvalidOperationException("Jobsy.sln not found");
    }
}
