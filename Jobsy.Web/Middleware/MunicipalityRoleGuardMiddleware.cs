using Jobsy.Core.Authorization;
using Jobsy.Core.Features;

namespace Jobsy.Web.Middleware;

/// <summary>
/// Gemeente-accounts hebben soms een <c>CompanyId</c> voor vacatures, maar mogen geen werkgever-
/// of kandidaatportaalpagina's openen. Provincie-accounts mogen daarnaast niet in het gemeenteportaal,
/// en gemeente-accounts niet in het provincieportaal.
/// </summary>
public sealed class MunicipalityRoleGuardMiddleware(RequestDelegate next, IFeatureFlags? featureFlags = null)
{
    private static readonly string[] BlockedPrefixes =
    [
        "/werkgever",
        "/werkgever-apk",
        "/candidate/",
        "/mijn-paspoort",
        "/onboarding"
    ];

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true && await IsBlockedAsync(context))
        {
            return;
        }

        await next(context);
    }

    private async Task<bool> IsBlockedAsync(HttpContext context)
    {
        var path = context.Request.Path;
        var flags = featureFlags;
        if (flags is null && context.RequestServices is not null)
        {
            flags = context.RequestServices.GetService<IFeatureFlags>();
        }

        var municipalitiesOn = flags is null
            || (await flags.GetAsync(context.RequestAborted)).MunicipalitiesEnabled;

        if (RoleClaimMatching.HasRole(context.User, JobsyRoles.Municipality))
        {
            if (IsBlockedEmployerOrCandidatePath(path)
                || StartsWithSegment(path, FeatureRoutes.ProvincePortalPath))
            {
                RedirectBlocked(context, municipalitiesOn);
                return true;
            }
        }

        if (RoleClaimMatching.HasRole(context.User, JobsyRoles.Province))
        {
            if (IsBlockedEmployerOrCandidatePath(path)
                || StartsWithSegment(path, FeatureRoutes.MunicipalityPortalPath))
            {
                RedirectBlocked(context, municipalitiesOn);
                return true;
            }
        }

        return false;
    }

    private static void RedirectBlocked(HttpContext context, bool municipalitiesOn)
    {
        context.Response.Redirect(municipalitiesOn
            ? "/access-denied?reason=forbidden-role"
            : FeatureRoutes.MunicipalitiesOffAccessDeniedPath);
    }

    private static bool StartsWithSegment(PathString path, string prefix)
        => path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase);

    private static bool IsBlockedEmployerOrCandidatePath(PathString path)
    {
        var value = path.Value ?? "";
        foreach (var prefix in BlockedPrefixes)
        {
            if (value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
