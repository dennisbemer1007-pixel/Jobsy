using Jobsy.Core.Features;
using Jobsy.Core.Gemeente;
using Jobsy.Web.Localization;
using Jobsy.Web.Seo;

namespace Jobsy.Web.Gemeente;

/// <summary>Resolved gemeente portal chrome for SSR pages.</summary>
public sealed class GemeentePortalShell
{
    public string HomeHref { get; init; } = GemeenteNav.DashboardHref;
    public string ScopeLabel { get; init; } = "";
    public string RoleLabel { get; init; } = "";
    public bool FeatureDisabled { get; init; }
    public string CurrentPath { get; init; } = "/";

    public static async Task<GemeentePortalShell> BuildAsync(
        HttpContext http,
        CultureState culture,
        IFeatureFlags features,
        string? routePath = null)
    {
        culture.InitializeFromRequest(http);
        var path = PageSeoCatalog.Normalize(routePath ?? http.Request.Path.Value);
        var featureOff = !await MunicipalityFeatureGate.IsEnabledAsync(features, http.RequestAborted);
        var user = http.User;

        var scope = user.Identity?.Name;
        if (string.IsNullOrWhiteSpace(scope))
        {
            scope = culture["Gemeente.RoleChip"];
        }

        return new GemeentePortalShell
        {
            HomeHref = GemeenteNav.DashboardHref,
            RoleLabel = culture["Gemeente.RoleChip"],
            ScopeLabel = scope,
            CurrentPath = path,
            FeatureDisabled = featureOff,
        };
    }
}
