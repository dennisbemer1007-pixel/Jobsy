using Jobsy.Web.Hosting;

namespace Jobsy.Tests.Scholen;

public class LeerlingGroep78ThemeCssCatalogTests
{
    public static IEnumerable<object[]> ThemedRoutes =>
    [
        ["/leerling/wereld"],
        ["/leerling/start"],
        ["/leerling/reis"],
        ["/leerling/puzzel/schelpenrij"],
        ["/leerling/eiland"],
        ["/leerling/vakken"],
        ["/leerling/dit-ben-jij"],
        ["/leerling/feedback"],
        ["/leerling/paspoort"],
        ["/leerling/droombaan"],
        ["/leerling/beroep/eee68e13-8248-43bb-a9fb-959832a6c217/dag"],
        ["/leerling/stop"],
        ["/leerling/stop?done=1&g78=1"],
    ];

    [Theory]
    [MemberData(nameof(ThemedRoutes))]
    public void RouteStylesheets_includes_g78_theme_css(string path)
    {
        Assert.True(PageAssetCatalog.IncludesLeerlingGroep78ThemeStyles(path));
        var sheets = PageAssetCatalog.RouteStylesheets(path);
        Assert.Contains(
            sheets,
            s => s.Contains("leerling-werelden-kies.css", StringComparison.Ordinal));
        Assert.Contains(
            sheets,
            s => s.Contains("leerling-g78-lobster.css", StringComparison.Ordinal));
    }

    [Fact]
    public void Pupil_ssr_paspoort_includes_g78_passport_stylesheet_with_leading_slash()
    {
        var sheets = PageAssetCatalog.StylesheetsForPupilSsr("/leerling/paspoort");
        Assert.Contains(
            sheets,
            s => s.Contains("leerling-paspoort-g78.css", StringComparison.Ordinal)
                 && s.StartsWith("/css/", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("/leerling")]
    [InlineData("/leerling/vo-paspoort")]
    public void Login_and_vo_routes_skip_g78_theme_css(string path)
    {
        Assert.False(PageAssetCatalog.IncludesLeerlingGroep78ThemeStyles(path));
        Assert.Empty(PageAssetCatalog.LeerlingGroep78ThemeStylesheets(path));
    }

    [Theory]
    [MemberData(nameof(ThemedRoutes))]
    public void StylesheetsFor_school_area_includes_g78_theme_on_journey_routes(string path)
    {
        var areas = PageAssetCatalog.ResolveAreas(path);
        var sheets = PageAssetCatalog.StylesheetsFor(areas, path);
        Assert.Contains(
            sheets,
            s => s.Contains("leerling-werelden-kies.css", StringComparison.Ordinal));
    }

    [Fact]
    public void Leerling_journey_layouts_publish_page_route_styles_head()
    {
        var root = FindRepoRoot();
        foreach (var file in new[]
                 {
                     "Jobsy.Web/Components/Layout/LeerlingJourneyLayout.razor",
                     "Jobsy.Web/Components/Layout/LeerlingLayout.razor",
                     "Jobsy.Web/Components/Layout/LeerlingGroep78ShellLayout.razor",
                 })
        {
            var src = File.ReadAllText(Path.Combine(root, file));
            Assert.Contains("<PageRouteStylesHead />", src, StringComparison.Ordinal);
            Assert.Contains("data-leerling-g78-theme-css", src, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("/leerling/vakken?page=2")]
    public void RouteStylesheets_includes_g78_theme_css_with_query(string path)
    {
        Assert.True(PageAssetCatalog.IncludesLeerlingGroep78ThemeStyles(path));
        var sheets = PageAssetCatalog.RouteStylesheets(path);
        Assert.Contains(
            sheets,
            s => s.Contains("leerling-werelden-kies.css", StringComparison.Ordinal));
    }

    [Fact]
    public void Feedback_route_includes_g78_feedback_stylesheet()
    {
        var sheets = PageAssetCatalog.StylesheetsForPupilSsr("/leerling/feedback");
        Assert.Contains(
            sheets,
            s => s.Contains("leerling-g78-feedback.css", StringComparison.Ordinal));
        Assert.Contains(
            sheets,
            s => s.Contains("leerling-werelden-kies.css", StringComparison.Ordinal));
    }

    [Fact]
    public void Wereld_route_includes_welcome_and_lobster_stylesheets()
    {
        var sheets = PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/wereld");
        Assert.Contains(sheets, s => s.Contains("leerling-g78-lobster.css", StringComparison.Ordinal));
        Assert.Contains(sheets, s => s.Contains("leerling-g78-welkom.css", StringComparison.Ordinal));
        Assert.DoesNotContain(
            PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/reis"),
            s => s.Contains("leerling-g78-welkom.css", StringComparison.Ordinal));
    }

    [Fact]
    public void Wereld_choice_css_bundle_matches_split_part_files_in_cascade_order()
    {
        var root = Path.Combine(FindRepoRoot(), "Jobsy.Web/wwwroot/css/features");
        var parts = new[]
        {
            "leerling/g78-kies-shell.css",
            "leerling/g78-kies-reis-wereld.css",
            "leerling/g78-kies-vakken.css",
            "leerling/g78-kies-v3-offer.css",
            "leerling/g78-kies-mock-a.css",
            "leerling/g78-kies-mock-b.css",
        };
        var expected = string.Concat(parts.Select(p => File.ReadAllText(Path.Combine(root, p))));
        var bundle = File.ReadAllText(Path.Combine(root, "leerling-werelden-kies.css"));
        Assert.Equal(expected, bundle);
    }

    [Fact]
    public void Wereld_choice_css_sizes_info_box_checkmark_outside_mobile_only()
    {
        var cssPath = Path.Combine(FindRepoRoot(), "Jobsy.Web/wwwroot/css/features/leerling-werelden-kies.css");
        var css = File.ReadAllText(cssPath);
        var firstMobile = css.IndexOf("@media (max-width: 600px)", StringComparison.Ordinal);
        Assert.True(firstMobile > 0);
        var sameSvg = css.IndexOf(".ll-g78-shell .same svg", StringComparison.Ordinal);
        Assert.InRange(sameSvg, 0, firstMobile);
        Assert.Contains("width: 32px", css[sameSvg..firstMobile], StringComparison.Ordinal);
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
