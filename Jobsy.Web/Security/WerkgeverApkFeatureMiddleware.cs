using Jobsy.Core.Authorization;
using Jobsy.Core.Features;
using Jobsy.Core.WerkgeverApk;

namespace Jobsy.Web.Security;

public sealed class WerkgeverApkFeatureMiddleware
{
    private readonly RequestDelegate _next;

    public WerkgeverApkFeatureMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        if (!IsGated(path))
        {
            await _next(context);
            return;
        }

        var features = context.RequestServices.GetService<IFeatureFlags>();
        if (features is null
            || !await WerkgeverApkFeatureGate.IsGlobalEnabledAsync(features, context.RequestAborted))
        {
            if (path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync("""{"error":"feature_disabled"}""");
                return;
            }

            context.Response.Headers.CacheControl = "no-store";
            context.Response.Redirect("/access-denied?reason=loopbaan-apk-off");
            return;
        }

        if (path.StartsWith("/werkgever/loopbaan-apk", StringComparison.OrdinalIgnoreCase)
            && context.User.Identity?.IsAuthenticated == true
            && IsVestigingsmanagerOnly(context.User))
        {
            context.Response.Headers.CacheControl = "no-store";
            context.Response.Redirect("/access-denied?reason=forbidden-role");
            return;
        }

        await _next(context);
    }

    private static bool IsVestigingsmanagerOnly(System.Security.Claims.ClaimsPrincipal user)
        => RoleClaimMatching.HasRole(user, JobsyRoles.BranchManager)
           && !RoleClaimMatching.HasRole(user, JobsyRoles.EnterpriseManager)
           && !RoleClaimMatching.HasRole(user, JobsyRoles.Admin);

    private static bool IsGated(string path)
        => path.StartsWith("/loopbaan-apk", StringComparison.OrdinalIgnoreCase)
           || path.StartsWith("/werkgever/loopbaan-apk", StringComparison.OrdinalIgnoreCase)
           || path.StartsWith("/api/werkgever-apk", StringComparison.OrdinalIgnoreCase);

}
