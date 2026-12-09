using Jobsy.Core.Options;
using Jobsy.Core.Security;
using Microsoft.Extensions.Options;

namespace Jobsy.Api.Security;

/// <summary>
/// Blocks school staff API access to pupil outcomes until MFA is satisfied (or acceptatie seed skip).
/// </summary>
public sealed class SchoolStaffMfaMiddleware
{
    private readonly RequestDelegate _next;

    public SchoolStaffMfaMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        if (!RequiresPupilOutcomeMfa(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (context.User.Identity?.IsAuthenticated != true
            || !SchoolStaffMfaGate.TryGetSchoolStaffRole(context.User, out _))
        {
            await _next(context);
            return;
        }

        var authOptions = context.RequestServices.GetRequiredService<IOptions<AuthOptions>>().Value;
        if (SchoolStaffMfaGate.CanAccessPupilOutcomes(context.User, authOptions))
        {
            await _next(context);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Response.Headers.CacheControl = "no-store";
        await context.Response.WriteAsJsonAsync(new { error = "mfa_required" });
    }

    private static bool RequiresPupilOutcomeMfa(PathString path)
    {
        if (path.StartsWithSegments("/api/teacher", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (path.StartsWithSegments("/api/school", StringComparison.OrdinalIgnoreCase))
        {
            return path.Value?.Contains("/results", StringComparison.OrdinalIgnoreCase) == true
                   || path.Value?.Contains("/codes/", StringComparison.OrdinalIgnoreCase) == true;
        }

        return false;
    }
}

public static class SchoolStaffMfaMiddlewareExtensions
{
    public static IApplicationBuilder UseSchoolStaffMfaGate(this IApplicationBuilder app)
        => app.UseMiddleware<SchoolStaffMfaMiddleware>();
}
