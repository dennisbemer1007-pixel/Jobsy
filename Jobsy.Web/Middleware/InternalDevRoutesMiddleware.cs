using Jobsy.Core.Authorization;

namespace Jobsy.Web.Middleware;

/// <summary>
/// Mockup and capture routes (<c>/preview/*</c>, <c>/__test/*</c>) are for admins on deployed stacks, or anyone in Development.
/// </summary>
public sealed class InternalDevRoutesMiddleware(RequestDelegate next, IWebHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (!IsInternalPath(context.Request.Path))
        {
            await next(context);
            return;
        }

        if (!environment.IsProduction()
            || RoleClaimMatching.HasRole(context.User, JobsyRoles.Admin))
        {
            await next(context);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status404NotFound;
        context.Response.Headers.CacheControl = "no-store";
    }

    internal static bool IsInternalPath(PathString path)
    {
        var value = path.Value ?? "";
        return value.StartsWith("/preview/", StringComparison.OrdinalIgnoreCase)
               || value.Equals("/preview", StringComparison.OrdinalIgnoreCase)
               || value.StartsWith("/__test/", StringComparison.OrdinalIgnoreCase)
               || value.Equals("/__test", StringComparison.OrdinalIgnoreCase);
    }
}
