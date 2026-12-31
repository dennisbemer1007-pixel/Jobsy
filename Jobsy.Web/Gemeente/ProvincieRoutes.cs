using Jobsy.Core.Features;
using Jobsy.Core.Gemeente;

namespace Jobsy.Web.Gemeente;

/// <summary>Province portal routes and navigation ("Lobsy voor provincies").</summary>
public static class ProvincieRoutes
{
    public const string RootHref = FeatureRoutes.ProvincePortalPath;
    public const string DashboardHref = RootHref + "/dashboard";
    public const string GemeentenHref = RootHref + "/gemeenten";
    public const string UitlegHref = RootHref + "/hoe-tellen-we-dit";

    public static string TabHref(string tab) => $"{DashboardHref}/{ProvinceCatalog.NormalizeTab(tab)}";

    /// <summary>Meekijken: the dashboard of one linked gemeente. It has no "Gemeenten" tab of its own.</summary>
    public static string GemeenteHref(Guid municipalityId, string? tab = null)
    {
        var normalized = ProvinceCatalog.NormalizeTab(tab, allowGemeenten: false);
        var root = $"{GemeentenHref}/{municipalityId:D}/dashboard";
        return normalized == MunicipalityCatalog.TabSamenhang ? root : $"{root}/{normalized}";
    }

    public static readonly IReadOnlyList<GemeenteRoutes.NavItem> Items =
    [
        new("Dashboard", "Dashboard", TabHref(MunicipalityCatalog.TabSamenhang), "dashboard"),
        new("Gemeenten", "Gemeenten", GemeentenHref, "town"),
        new("Hoe tellen we dit?", "Hoe tellen we dit?", UitlegHref, "help"),
    ];

    /// <summary>Looking at one gemeente still counts as the dashboard, not as the Gemeenten page.</summary>
    public static bool IsActive(string currentPath, GemeenteRoutes.NavItem item)
    {
        var path = currentPath.TrimEnd('/');
        var meekijken = path.StartsWith(GemeentenHref + "/", StringComparison.OrdinalIgnoreCase)
                        && path.Contains("/dashboard", StringComparison.OrdinalIgnoreCase);
        return item.Icon switch
        {
            "dashboard" => path.Equals(RootHref, StringComparison.OrdinalIgnoreCase)
                           || path.StartsWith(DashboardHref, StringComparison.OrdinalIgnoreCase)
                           || meekijken,
            "town" => !meekijken && path.StartsWith(GemeentenHref, StringComparison.OrdinalIgnoreCase),
            _ => path.StartsWith(item.Href, StringComparison.OrdinalIgnoreCase),
        };
    }
}
