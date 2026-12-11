using System.Net;
using System.Net.Sockets;
using System.Security.Claims;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Web.Help;
using Jobsy.Web.Localization;
using Jobsy.Web.Navigation;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>Screenshots for handleiding PR: materiaal + text corrections @ 390 and 1280.</summary>
public class HandleidingScholenScreenshotTests
{
    private static readonly Guid Class2B = Guid.Parse("11111111-1111-1111-1111-111111111111");

    [Fact]
    public async Task Capture_handleiding_screenshots_390_and_1280()
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var artifactDirs = new[]
        {
            "/opt/cursor/artifacts/handleiding",
            "/cursor/stores/self/artifacts/handleiding",
        };
        foreach (var dir in artifactDirs)
        {
            Directory.CreateDirectory(dir);
        }

        var culture = new CultureState(null!, null!, null!);
        await culture.SetLanguageAsync("nl");
        var root = FindRepoRoot();
        var wwwroot = Path.Combine(root, "Jobsy.Web/wwwroot");

        var nl = new Dictionary<string, string>();
        UiStringsScholen.MergeNl(nl);
        var mboBody = nl["School.Class.SetNote.MboHbo.Body"];
        var help = PageHelpDocs.TryGet("/school/leraren")!;
        var todoItems = new List<SchoolTodoItemDto>
        {
            new(
                "PupilLoginPaused",
                "Veel foute codes bij klas 2B. Inloggen staat een kwartier op pauze.",
                $"/school/klassen/{Class2B:D}",
                Class2B,
                null,
                null)
        };

        var pages = new (string Name, string Html)[]
        {
            ("handleiding-leraar-materiaal",
                WrapTeacher("Materiaal", TeacherPortalReadOnlySsrHtml.BuildMaterialsBody(Class2B, culture),
                    $"/leraar/klas/{Class2B:D}/materiaal", culture)),
            ("handleiding-school-materiaal",
                WrapSchool("Materiaal", SchoolPortalSsrHtml.Materials(culture), "/school/materiaal", culture)),
            ("handleiding-school-te-doen-kwartier",
                WrapSchool("Te doen", SchoolPortalSsrHtml.Todos(todoItems, culture), "/school/te-doen", culture)),
            ("handleiding-school-klas-mbo-duur",
                WrapSchool("Klas", $"<section class=\"sch-card\"><h2>MBO/HBO</h2><p class=\"muted\">{WebUtility.HtmlEncode(mboBody)}</p></section>",
                    "/school/klassen/nieuw", culture)),
            ("handleiding-leraar-code-ouderstrook",
                WrapTeacher("Leerling",
                    "<section class=\"sch-card\"><label class=\"sch-export-confirm\">Ik bewaar dit bestand veilig en verwijder het als ik klaar ben.</label></section>",
                    $"/leraar/klas/{Class2B:D}/code/00000000-0000-0000-0000-000000000001", culture)),
            ("handleiding-school-leraren-help",
                WrapSchool("Leraren",
                    $"<section class=\"sch-card\"><h2>Hulp</h2><p>{WebUtility.HtmlEncode(help.HowItWorks)}</p></section>",
                    "/school/leraren", culture)),
        };

        var lesbriefPath = Path.Combine(wwwroot, "docs/scholen/lesbrief-lobsy.html");
        pages = [.. pages, ("handleiding-lesbrief-ouders", await File.ReadAllTextAsync(lesbriefPath))];

        using var server = new HandleidingStaticServer(wwwroot);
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
                var fileName = $"{name}-{width}.png";
                foreach (var dir in artifactDirs)
                {
                    await page.ScreenshotAsync(new PageScreenshotOptions
                    {
                        Path = Path.Combine(dir, fileName),
                        FullPage = true,
                    });
                }
            }

            await page.CloseAsync();
        }
    }

    private static string WrapTeacher(string title, string body, string path, CultureState culture)
    {
        var shell = new ScholenPortalShell
        {
            ShellKind = ScholenPortalShell.Kind.Teacher,
            HomeHref = "/leraar",
            RoleLabel = "Leraar",
            ScopeLabel = "Klas 2B",
            Groups = ScholenNav.TeacherGroupsForClass(Class2B, [(Class2B, "2B")]),
            BottomNav = ScholenNav.TeacherBottomNavForClass(Class2B),
            CurrentClassId = Class2B,
            CurrentPath = path,
            FeatureDisabled = false,
        };
        return ScholenPortalSsrFrame.RenderDocument(title, body, shell, culture, new ClaimsPrincipal(), path);
    }

    private static string WrapSchool(string title, string body, string path, CultureState culture)
    {
        var shell = new ScholenPortalShell
        {
            ShellKind = ScholenPortalShell.Kind.SchoolAdmin,
            HomeHref = "/school",
            ScopeLabel = "Testschool",
            RoleLabel = "Schoolbeheerder",
            Groups = ScholenNav.SchoolGroups,
            BottomNav = ScholenNav.SchoolBottomNav,
            CurrentPath = path,
            FeatureDisabled = false,
        };
        return ScholenPortalSsrFrame.RenderDocument(title, body, shell, culture, new ClaimsPrincipal(), path);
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

    private sealed class HandleidingStaticServer : IDisposable
    {
        private readonly HttpListener _listener = new();
        private readonly string _wwwroot;
        private readonly Dictionary<string, byte[]> _fixtures = new(StringComparer.OrdinalIgnoreCase);
        private readonly Task _loop;

        public HandleidingStaticServer(string wwwrootRoot)
        {
            _wwwroot = Path.GetFullPath(wwwrootRoot);
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            var port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();
            BaseUrl = $"http://127.0.0.1:{port}/";
            _listener.Prefixes.Add(BaseUrl);
            _listener.Start();
            _loop = Task.Run(HandleLoopAsync);
        }

        public string BaseUrl { get; }

        public void RegisterFixture(string name, string html)
            => _fixtures[name] = Encoding.UTF8.GetBytes(html);

        private async Task HandleLoopAsync()
        {
            while (_listener.IsListening)
            {
                HttpListenerContext ctx;
                try
                {
                    ctx = await _listener.GetContextAsync();
                }
                catch (HttpListenerException)
                {
                    break;
                }

                var path = ctx.Request.Url!.AbsolutePath.Trim('/');
                if (path.StartsWith("fixture/", StringComparison.OrdinalIgnoreCase))
                {
                    var file = path["fixture/".Length..];
                    if (_fixtures.TryGetValue(file, out var bytes))
                    {
                        ctx.Response.ContentType = "text/html; charset=utf-8";
                        ctx.Response.ContentLength64 = bytes.Length;
                        await ctx.Response.OutputStream.WriteAsync(bytes);
                        ctx.Response.Close();
                        continue;
                    }
                }

                var local = Path.Combine(_wwwroot, path.Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(local))
                {
                    var bytes = await File.ReadAllBytesAsync(local);
                    ctx.Response.ContentLength64 = bytes.Length;
                    await ctx.Response.OutputStream.WriteAsync(bytes);
                    ctx.Response.Close();
                    continue;
                }

                ctx.Response.StatusCode = 404;
                ctx.Response.Close();
            }
        }

        public void Dispose()
        {
            _listener.Stop();
            try
            {
                _loop.Wait(TimeSpan.FromSeconds(2));
            }
            catch
            {
                // ignore shutdown race
            }

            _listener.Close();
        }
    }
}
