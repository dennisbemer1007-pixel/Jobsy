namespace Jobsy.Web.Gemeente;

/// <summary>Gemeente portal navigation (dashboard, scholen, vacatures).</summary>
public static class GemeenteNav
{
    public sealed record NavItem(string LabelKey, string Href);

    public const string DashboardHref = "/gemeente";
    public const string ScholenHref = "/gemeente/scholen";
    public const string VacaturesHref = "/gemeente/vacatures";

    public static readonly IReadOnlyList<NavItem> Sidebar =
    [
        new("Gemeente.Nav.Dashboard", DashboardHref),
        new("Gemeente.Nav.Scholen", ScholenHref),
        new("Gemeente.Nav.Vacatures", VacaturesHref),
    ];

    public static readonly IReadOnlyList<NavItem> BottomNav =
    [
        new("Gemeente.Nav.Dashboard", DashboardHref),
        new("Gemeente.Nav.Scholen", ScholenHref),
        new("Gemeente.Nav.Vacatures", VacaturesHref),
    ];

    public static bool IsActive(string currentPath, string href)
    {
        var path = currentPath.TrimEnd('/');
        if (path.Length == 0)
        {
            path = "/";
        }

        var target = href.TrimEnd('/');
        if (target.Length == 0)
        {
            target = "/";
        }

        if (string.Equals(target, DashboardHref, StringComparison.OrdinalIgnoreCase))
        {
            return string.Equals(path, DashboardHref, StringComparison.OrdinalIgnoreCase);
        }

        return path.StartsWith(target, StringComparison.OrdinalIgnoreCase);
    }
}
