using Jobsy.Core.Gemeente;

namespace Jobsy.Web.Gemeente;

/// <summary>Gemeente portal routes and navigation.</summary>
public static class GemeenteRoutes
{
    public sealed record NavItem(string Label, string ShortLabel, string Href, string Icon);

    public const string RootHref = "/gemeente";
    public const string DashboardHref = "/gemeente/dashboard";
    public const string ScholenHref = "/gemeente/scholen";
    public const string VacaturesHref = "/gemeente/vacatures";
    public const string UitlegHref = "/gemeente/hoe-tellen-we-dit";

    public static string TabHref(string tab) => $"{DashboardHref}/{MunicipalityCatalog.NormalizeTab(tab)}";

    public static readonly IReadOnlyList<NavItem> Items =
    [
        new("Dashboard", "Dashboard", TabHref(MunicipalityCatalog.TabSamenhang), "dashboard"),
        new("Scholen beheren", "Scholen", ScholenHref, "school"),
        new("Vacatures van de gemeente", "Vacatures", VacaturesHref, "briefcase"),
        new("Hoe tellen we dit?", "Uitleg", UitlegHref, "help"),
    ];

    public static bool IsActive(string currentPath, NavItem item)
    {
        var path = currentPath.TrimEnd('/');
        if (item.Icon == "dashboard")
        {
            return path.Equals(RootHref, StringComparison.OrdinalIgnoreCase)
                   || path.StartsWith(DashboardHref, StringComparison.OrdinalIgnoreCase);
        }

        return path.StartsWith(item.Href, StringComparison.OrdinalIgnoreCase);
    }
}
