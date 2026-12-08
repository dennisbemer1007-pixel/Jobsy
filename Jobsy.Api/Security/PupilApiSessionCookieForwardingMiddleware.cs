using Jobsy.Core.Authorization;

namespace Jobsy.Api.Security;

/// <summary>
/// Lets direct <c>api/pupil/*</c> callers authenticate with <see cref="PupilAuthDefaults.ApiSessionCookieName"/>
/// (integration tests and the Web's stored API ticket). Cookie auth still reads
/// <see cref="PupilAuthDefaults.CookieName"/>.
/// </summary>
public sealed class PupilApiSessionCookieForwardingMiddleware(RequestDelegate next)
{
    public Task Invoke(HttpContext context)
    {
        if (!context.Request.Cookies.ContainsKey(PupilAuthDefaults.CookieName)
            && context.Request.Cookies.TryGetValue(PupilAuthDefaults.ApiSessionCookieName, out var ticket)
            && !string.IsNullOrWhiteSpace(ticket))
        {
            var existing = context.Request.Headers.Cookie.ToString();
            var pair = $"{PupilAuthDefaults.CookieName}={ticket}";
            context.Request.Headers.Cookie = string.IsNullOrEmpty(existing)
                ? pair
                : existing + "; " + pair;
        }

        return next(context);
    }
}
