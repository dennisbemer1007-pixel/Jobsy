namespace Jobsy.Web.Gemeente;

/// <summary>One-time success/error message carried across a POST-redirect-GET in a short-lived cookie.</summary>
public sealed record GemeenteFlash(bool Ok, string Message)
{
    private const string CookieName = "gm_flash";

    public static void Set(HttpContext http, bool ok, string message)
        => http.Response.Cookies.Append(
            CookieName,
            (ok ? "1:" : "0:") + Uri.EscapeDataString(message.Length > 600 ? message[..600] : message),
            new CookieOptions
            {
                HttpOnly = true,
                Secure = http.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Path = GemeenteRoutes.RootHref,
                MaxAge = TimeSpan.FromMinutes(2),
                IsEssential = true,
            });

    public static GemeenteFlash? Take(HttpContext http)
    {
        if (!http.Request.Cookies.TryGetValue(CookieName, out var raw) || raw is not { Length: > 2 })
        {
            return null;
        }

        http.Response.Cookies.Delete(CookieName, new CookieOptions { Path = GemeenteRoutes.RootHref });
        return new GemeenteFlash(raw[0] == '1', Uri.UnescapeDataString(raw[2..]));
    }

    public string Html()
        => Ok
            ? $"""<div class="v2-success-box" role="status">✓ {GemeenteHtml.E(Message)}</div>"""
            : $"""<div class="v2-error-box" role="alert">{GemeenteHtml.E(Message)}</div>""";
}
