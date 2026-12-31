using Jobsy.Core.Authorization;
using Jobsy.Core.Features;
namespace Jobsy.Web.Middleware;

/// <summary>
/// Gemeente-accounts hebben soms een <c>CompanyId</c> voor vacatures, maar mogen geen werkgever-
/// of kandidaatportaalpagina's openen. Provincie-accounts mogen daarnaast niet in het gemeenteportaal,
/// en gemeente-accounts niet in het provincieportaal.
/// </summary>
public sealed class MunicipalityRoleGuardMiddleware(RequestDelegate next)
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
        if (context.User.Identity?.IsAuthenticated == true && IsBlocked(context))
        {
            context.Response.Redirect("/access-denied?reason=forbidden-role");
            return;
        }

        await next(context);
    }

    private static bool IsBlocked(HttpContext context)
    {
        var path = context.Request.Path;
        if (RoleClaimMatching.HasRole(context.User, JobsyRoles.Municipality))
        {
            return IsBlockedEmployerOrCandidatePath(path) || StartsWithSegment(path, FeatureRoutes.ProvincePortalPath);
        }

        if (RoleClaimMatching.HasRole(context.User, JobsyRoles.Province))
        {
            return IsBlockedEmployerOrCandidatePath(path) || StartsWithSegment(path, FeatureRoutes.MunicipalityPortalPath);
        }

        return false;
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
