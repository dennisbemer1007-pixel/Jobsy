using Jobsy.Core.Features;
using Jobsy.Core.Gemeente;
using Jobsy.Web.Gemeente;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Hosting;

internal static class MunicipalityPortalRender
{
    public static async Task<IResult> HtmlAsync(
        HttpContext http,
        CultureState culture,
        IFeatureFlags features,
        string path,
        string pageTitle,
        Func<Task<string>> buildBodyAsync,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);

        if (!await MunicipalityFeatureGate.IsEnabledAsync(features, ct))
        {
            var shellOff = await GemeentePortalShell.BuildAsync(http, culture, features, path);
            return Results.Content(
                GemeentePortalSsrFrame.RenderDocument(pageTitle, "", shellOff, culture, http.User, path),
                "text/html; charset=utf-8");
        }

        var body = await buildBodyAsync();
        var shell = await GemeentePortalShell.BuildAsync(http, culture, features, path);
        return Results.Content(
            GemeentePortalSsrFrame.RenderDocument(pageTitle, body, shell, culture, http.User, path),
            "text/html; charset=utf-8");
    }

    public static string ErrorBody(string message)
        => $"""<p class="state-message error">{System.Net.WebUtility.HtmlEncode(message)}</p>""";
}
