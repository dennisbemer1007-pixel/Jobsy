using Jobsy.Core.Authorization;
using Jobsy.Core.Features;
using Jobsy.Core.Scholen;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Authorization;

namespace Jobsy.Web.Hosting;

public static class TeacherExportEndpoints
{
    public static IEndpointRouteBuilder MapTeacherExportEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = new AuthorizeAttribute { Roles = $"{JobsyRoles.Teacher},{JobsyRoles.SchoolAdmin}" };

        app.MapGet("/leraar/klas/{classId:guid}/exporteren", (
            Guid classId,
            HttpContext http,
            JobsyApiClient api,
            CultureState culture,
            IFeatureFlags features,
            CancellationToken ct) => RenderExportPageAsync(http, api, culture, features, classId, ct))
            .RequireAuthorization(auth);

        app.MapGet("/leraar/klas/{classId:guid}/klasoverzicht.csv", (
            Guid classId,
            HttpContext http,
            JobsyApiClient api,
            CancellationToken ct) => ProxyExportAsync(http, api, classId, "klasoverzicht.csv", ct))
            .RequireAuthorization(auth);

        app.MapGet("/leraar/klas/{classId:guid}/groepsbeeld.pdf", (
            Guid classId,
            HttpContext http,
            JobsyApiClient api,
            CancellationToken ct) => ProxyExportAsync(http, api, classId, "groepsbeeld.pdf", ct))
            .RequireAuthorization(auth);

        app.MapGet("/leraar/klas/{classId:guid}/alle-paspoorten.pdf", (
            Guid classId,
            HttpContext http,
            JobsyApiClient api,
            CancellationToken ct) => ProxyExportAsync(http, api, classId, "alle-paspoorten.pdf", ct))
            .RequireAuthorization(auth);

        return app;
    }

    private static async Task<IResult> RenderExportPageAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        Guid classId,
        CancellationToken ct)
    {
        var path = $"/leraar/klas/{classId:D}/exporteren";
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);

        if (!await SchoolsFeatureGate.IsEnabledAsync(features, ct))
        {
            var shellOff = await ScholenPortalShell.BuildAsync(http, culture, api, features, path);
            return Results.Content(
                ScholenPortalSsrFrame.RenderDocument(culture["Leraar.Nav.Export"], "", shellOff, culture, http.User, path),
                "text/html; charset=utf-8");
        }

        var overview = await api.GetTeacherOverviewAsync(classId, ct);
        if (overview is null)
        {
            return Results.Redirect("/leraar");
        }

        const int cutoffMonth = 7;
        const int cutoffDay = 31;
        var yearStart = ParseYearStart(overview.SchoolYearLabel)
                        ?? SchoolYear.Current(SchoolDataRetentionText.TodayAmsterdam(), cutoffMonth, cutoffDay);
        var retention = SchoolDataRetentionText.ExportDeletionLine(yearStart, cutoffMonth, cutoffDay);

        var body = TeacherExportSsrHtml.BuildBody(classId, overview, retention, culture);
        var shell = await ScholenPortalShell.BuildAsync(http, culture, api, features, path);
        return Results.Content(
            ScholenPortalSsrFrame.RenderDocument(culture["Leraar.Nav.Export"], body, shell, culture, http.User, path),
            "text/html; charset=utf-8");
    }

    private static int? ParseYearStart(string label)
    {
        var part = label.Split('–', '-')[0].Trim();
        return int.TryParse(part, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var y)
            ? y
            : null;
    }

    private static async Task<IResult> ProxyExportAsync(
        HttpContext http,
        JobsyApiClient api,
        Guid classId,
        string file,
        CancellationToken ct)
    {
        if (!string.Equals(http.Request.Query["confirmed"], "1", StringComparison.Ordinal))
        {
            return Results.BadRequest();
        }

        http.Response.Headers.CacheControl = "no-store";
        using var response = await api.GetTeacherExportFileAsync(classId, file, ct);
        if (!response.IsSuccessStatusCode)
        {
            return Results.StatusCode((int)response.StatusCode);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                       ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? file;
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
        return Results.File(bytes, contentType, fileName);
    }
}
