namespace Jobsy.Web.Scholen;

internal static class PupilG78FeedbackGate
{
    public const string CookieName = "lobsy_g78_fb_gate";
    public const string FromDitBenJijQuery = "dbj";

    public static void SetGateCookie(HttpResponse response)
    {
        response.Cookies.Append(
            CookieName,
            "1",
            new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = true,
                MaxAge = TimeSpan.FromDays(1),
                Path = "/leerling",
            });
    }

    public static bool HasGate(HttpRequest request)
        => request.Cookies.TryGetValue(CookieName, out var v) && v == "1";
}
