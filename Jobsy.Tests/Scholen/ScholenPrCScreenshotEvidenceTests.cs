using System.Net;
using System.Net.Sockets;
using System.Security.Claims;
using System.Text;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Web.Localization;
using Jobsy.Web.Navigation;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>Renders scholen SSR fixtures to /opt/cursor/artifacts for PR C evidence.</summary>
public class ScholenPrCScreenshotEvidenceTests
{
    private static readonly Guid Class2B = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Class3A = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid Class1V = Guid.Parse("33333333-3333-3333-3333-333333333333");

    [Fact]
    public async Task Capture_pr_c_portal_screenshots_390_and_1280()
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var artifactDir = "/opt/cursor/artifacts";
        Directory.CreateDirectory(artifactDir);
        var culture = new CultureState(null!, null!, null!);
        await culture.SetLanguageAsync("nl");
        var root = FindRepoRoot();
        var wwwroot = Path.Combine(root, "Jobsy.Web/wwwroot");

        var overview = BuildOverview();
        var exportBody = TeacherExportSsrHtml.BuildBody(Class2B, overview, "Demo retentie", culture);
        var overviewBody = TeacherKlasOverviewSsrHtml.BuildBody(Class2B, overview, 0, [], null, culture);
        var privacy = BuildPrivacy();
        var dash = BuildDashboard();
        var teachers = BuildTeachers();
        var classes = BuildClasses();

        var pages = new (string Name, string Html)[]
        {
            ("scholen-pr-c-export", WrapPage("Export", exportBody, TeacherShell($"/leraar/klas/{Class2B:D}/export"), culture)),
            ("scholen-pr-c-leraar-overview", WrapPage("Klas", overviewBody, TeacherShell($"/leraar/klas/{Class2B:D}"), culture)),
            ("scholen-pr-c-school-dashboard", WrapPage("Dashboard", SchoolPortalSsrHtml.Dashboard(dash, culture), SchoolShell("/school"), culture)),
            (
                "scholen-pr-c-school-teachers",
                WrapPage(
                    "Leraren",
                    SchoolPortalSsrHtml.TeachersList(
                        teachers,
                        classes,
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
                        null),
                    SchoolShell("/school/leraren"),
                    culture)),
            (
                "scholen-pr-c-school-privacy-downloads",
                WrapPage("Privacy", SchoolPortalSsrHtml.Privacy(privacy, "", culture, null, null, ""), SchoolShell("/school/privacy"), culture)),
        };

        using var server = new ScholenPrCStaticServer(wwwroot);
        foreach (var (name, html) in pages)
        {
            server.RegisterFixture(name + ".html", html);
        }

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        foreach (var (name, _) in pages)
        {
            var page = await browser.NewPageAsync();
            foreach (var width in new[] { 390, 1280 })
            {
                await page.SetViewportSizeAsync(width, width <= 390 ? 1400 : 950);
                await page.GotoAsync(
                    $"{server.BaseUrl}/fixture/{name}.html",
                    new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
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
        var schoolClass = new SchoolClass { QuestionSet = PupilQuestionSet.Vo };
        var rows = TeacherClassOverviewCsv.PreviewLines(
        [
            TeacherClassOverviewCsv.BuildRow(
                new PupilCode
                {
                    Status = PupilCodeStatus.Completed,
                    Result = new PupilResult { HollandCode = "RIS", TopValue = "Connection", DreamJobKey = "dierenarts" },
                    Progress = new PupilProgress { CompletedAtUtc = new DateTime(2026, 3, 2, 12, 0, 0, DateTimeKind.Utc) },
                },
                schoolClass,
                "K7Q-M2P"),
            TeacherClassOverviewCsv.BuildRow(
                new PupilCode
                {
                    Status = PupilCodeStatus.InProgress,
                    Result = new PupilResult { HollandCode = "EAS", TopValue = "Achievement", DreamJobKey = "ingenieur" },
                    Progress = new PupilProgress(),
                },
                schoolClass,
                "H3R-T9K"),
            TeacherClassOverviewCsv.BuildRow(
                new PupilCode
                {
                    Status = PupilCodeStatus.NotStarted,
                },
                schoolClass,
                "P4W-N8J"),
        ]);
        return new TeacherClassOverviewDto(
            Class2B,
            "2B",
            SchoolLevel.Havo,
            2,
            "2026-2027",
            10,
            6,
            2,
            2,
            60,
            42,
            TestWindowState.Open,
            null,
            true,
            null,
            [],
            rows,
            new TeacherGroupInsightsDto(
                true,
                6,
                [new RiasecBarDto("R", "", 4), new RiasecBarDto("I", "", 3), new RiasecBarDto("S", "", 2)],
                [],
                [],
                [],
                [],
                [],
                PupilQuestionSet.Vo),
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
            new SchoolDownloadLogItemDto(
                new DateTime(2026, 12, 8, 9, 15, 0, DateTimeKind.Utc),
                "Jan Schoolbeheerder",
                JobsyRoles.SchoolAdmin,
                "school.export.groepsbeeld-pdf",
                "download",
                "3A",
                null),
            new SchoolDownloadLogItemDto(
                new DateTime(2026, 12, 7, 16, 45, 0, DateTimeKind.Utc),
                "Maria Jansen",
                JobsyRoles.Teacher,
                "school.export.alle-paspoorten-pdf",
                "download",
                "1V",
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
        1,
        [
            new SchoolDashboardClassRowDto(Class2B, "2B", "Demo Leraar", 15, 10, 6, 40.0, TestWindowState.Open, null),
            new SchoolDashboardClassRowDto(Class3A, "3A", "Jan Schoolbeheerder", 14, 9, 5, 35.7, TestWindowState.Open, null),
            new SchoolDashboardClassRowDto(Class1V, "1V", "Maria Jansen", 16, 11, 9, 56.3, TestWindowState.Open, null),
        ],
        [],
        null);

    private static List<SchoolPortalTeacherListItemDto> BuildTeachers() =>
    [
        new SchoolPortalTeacherListItemDto(
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            "Demo Leraar",
            "leraar@school.nl",
            [new SchoolPortalTeacherClassChipDto(Class2B, "2B"), new SchoolPortalTeacherClassChipDto(Class3A, "3A")],
            true,
            false,
            DateTime.UtcNow.AddDays(-2),
            true,
            JobsyRoles.Teacher),
        new SchoolPortalTeacherListItemDto(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            "Jan Schoolbeheerder",
            "beheer@school.nl",
            [new SchoolPortalTeacherClassChipDto(Class3A, "3A")],
            true,
            false,
            DateTime.UtcNow.AddDays(-1),
            true,
            JobsyRoles.SchoolAdmin),
        new SchoolPortalTeacherListItemDto(
            Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
            "Maria Jansen",
            "maria@school.nl",
            [new SchoolPortalTeacherClassChipDto(Class1V, "1V")],
            false,
            false,
            DateTime.UtcNow.AddDays(-5),
            true,
            JobsyRoles.Teacher),
    ];

    private static List<SchoolPortalClassListItemDto> BuildClasses() =>
    [
        new(Class2B, "2B", SchoolLevel.Havo, 2, 2025, "2025-2026", ["Demo Leraar"], 15, 6, true, TestWindowState.Open, null, PupilQuestionSet.Vo),
        new(Class3A, "3A", SchoolLevel.Havo, 3, 2025, "2025-2026", ["Jan Schoolbeheerder", "Demo Leraar"], 14, 5, true, TestWindowState.Open, null, PupilQuestionSet.Vo),
        new(Class1V, "1V", SchoolLevel.VmboB, 1, 2025, "2025-2026", ["Maria Jansen"], 16, 9, true, TestWindowState.Open, null, PupilQuestionSet.Vo),
    ];

    private static ScholenPortalShell SchoolShell(string path) => new()
    {
        ShellKind = ScholenPortalShell.Kind.SchoolAdmin,
        HomeHref = "/school",
        ScopeLabel = "Testschool Den Haag",
        RoleLabel = "Schoolbeheerder",
        Groups = ScholenNav.SchoolGroups,
        BottomNav = ScholenNav.SchoolBottomNav,
        CurrentPath = path,
        FeatureDisabled = false,
    };

    private static ScholenPortalShell TeacherShell(string path)
    {
        var classId = ScholenPortalShell.ExtractClassId(path) ?? Class2B;
        return new ScholenPortalShell
        {
            ShellKind = ScholenPortalShell.Kind.Teacher,
            HomeHref = "/leraar",
            RoleLabel = "Leraar",
            ScopeLabel = "Klas 2B",
            Groups = ScholenNav.TeacherGroupsForClass(
                classId,
                [(Class2B, "2B"), (Class3A, "3A")]),
            BottomNav = ScholenNav.TeacherBottomNavForClass(classId),
            TeacherMoreItems =
            [
                ("Leraar.Nav.DreamJobs", $"/leraar/klas/{classId:D}/droombanen"),
                ("Leraar.Nav.TestWindow", $"/leraar/klas/{classId:D}/testvenster"),
                ("Leraar.Nav.Materials", $"/leraar/klas/{classId:D}/materiaal"),
            ],
            CurrentClassId = classId,
            CurrentPath = path,
            FeatureDisabled = false,
        };
    }

    private static string WrapPage(string title, string body, ScholenPortalShell shell, CultureState culture)
        => ScholenPortalSsrFrame.RenderDocument(title, body, shell, culture, new ClaimsPrincipal(), shell.CurrentPath);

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

    private sealed class ScholenPrCStaticServer : IDisposable
    {
        private readonly HttpListener _listener = new();
        private readonly string _wwwroot;
        private readonly Dictionary<string, byte[]> _fixtures = new(StringComparer.OrdinalIgnoreCase);
        private readonly Task _loop;

        public ScholenPrCStaticServer(string wwwrootRoot)
        {
            _wwwroot = Path.GetFullPath(wwwrootRoot);
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            var port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();
            _listener.Prefixes.Add($"http://127.0.0.1:{port}/");
            _listener.Start();
            BaseUrl = $"http://127.0.0.1:{port}";
            _loop = Task.Run(ServeLoop);
        }

        public string BaseUrl { get; }

        public void RegisterFixture(string fileName, string html)
            => _fixtures[fileName] = Encoding.UTF8.GetBytes(html);

        private async Task ServeLoop()
        {
            while (_listener.IsListening)
            {
                try
                {
                    var ctx = await _listener.GetContextAsync();
                    var rel = WebUtility.UrlDecode(ctx.Request.Url?.AbsolutePath.TrimStart('/') ?? "");
                    if (rel.StartsWith("fixture/", StringComparison.OrdinalIgnoreCase))
                    {
                        var name = rel["fixture/".Length..];
                        if (_fixtures.TryGetValue(name, out var bytes))
                        {
                            await WriteBytes(ctx, bytes, "text/html; charset=utf-8");
                            continue;
                        }

                        ctx.Response.StatusCode = 404;
                        ctx.Response.Close();
                        continue;
                    }

                    var path = Path.Combine(_wwwroot, rel.Replace('/', Path.DirectorySeparatorChar));
                    if (!path.StartsWith(_wwwroot, StringComparison.Ordinal) || !File.Exists(path))
                    {
                        ctx.Response.StatusCode = 404;
                        ctx.Response.Close();
                        continue;
                    }

                    var contentType = path.EndsWith(".css", StringComparison.OrdinalIgnoreCase)
                        ? "text/css"
                        : path.EndsWith(".js", StringComparison.OrdinalIgnoreCase)
                            ? "application/javascript"
                            : "application/octet-stream";
                    await WriteBytes(ctx, await File.ReadAllBytesAsync(path), contentType);
                }
                catch
                {
                    // Shutting down.
                }
            }
        }

        private static async Task WriteBytes(HttpListenerContext ctx, byte[] bytes, string contentType)
        {
            ctx.Response.ContentType = contentType;
            ctx.Response.ContentLength64 = bytes.Length;
            await ctx.Response.OutputStream.WriteAsync(bytes);
            ctx.Response.Close();
        }

        public void Dispose()
        {
            _listener.Stop();
            _listener.Close();
            try
            {
                _loop.Wait(TimeSpan.FromSeconds(2));
            }
            catch
            {
                // ignore
            }
        }
    }
}
