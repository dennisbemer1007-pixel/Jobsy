using Jobsy.Core.Authorization;
namespace Jobsy.Web.Middleware;

/// <summary>
/// Gemeente-accounts hebben soms een <c>CompanyId</c> voor vacatures, maar mogen geen werkgever-
/// of kandidaatportaalpagina's openen.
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
        if (context.User.Identity?.IsAuthenticated == true
            && RoleClaimMatching.HasRole(context.User, JobsyRoles.Municipality)
            && IsBlockedEmployerOrCandidatePath(context.Request.Path))
        {
            context.Response.Redirect("/access-denied?reason=forbidden-role");
            return;
        }

        await next(context);
    }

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
