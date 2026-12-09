using Jobsy.Core.Authorization;
using Jobsy.Core.Enums;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Authorization;

namespace Jobsy.Web.Hosting;

public static class SchoolResultExportEndpoints
{
    public static IEndpointRouteBuilder MapSchoolResultExportEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = new AuthorizeAttribute { Roles = JobsyRoles.SchoolAdmin };

        app.MapGet("/school/resultaten/klassentotalen.csv", (
            HttpContext http,
            JobsyApiClient api,
            PupilQuestionSet? set,
            CancellationToken ct) => ProxyTotalsAsync(http, api, set, ct))
            .RequireAuthorization(auth);

        app.MapGet("/school/resultaten/{classId:guid}/per-code.csv", (
            Guid classId,
            HttpContext http,
            JobsyApiClient api,
            CancellationToken ct) => ProxyPerCodeAsync(http, api, classId, ct))
            .RequireAuthorization(auth);

        return app;
    }

    private static async Task<IResult> ProxyTotalsAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilQuestionSet? set,
        CancellationToken ct)
    {
        if (!string.Equals(http.Request.Query["confirmed"], "1", StringComparison.Ordinal))
        {
            return Results.BadRequest();
        }

        http.Response.Headers.CacheControl = "no-store";
        using var response = await api.GetSchoolClassTotalsExportAsync(set, ct);
        return await ToFileResultAsync(response, "klassentotalen.csv", "text/csv", ct);
    }

    private static async Task<IResult> ProxyPerCodeAsync(
        HttpContext http,
        JobsyApiClient api,
        Guid classId,
        CancellationToken ct)
    {
        if (!string.Equals(http.Request.Query["confirmed"], "1", StringComparison.Ordinal))
        {
            return Results.BadRequest();
        }

        http.Response.Headers.CacheControl = "no-store";
        using var response = await api.GetSchoolPerCodeExportAsync(classId, ct);
        return await ToFileResultAsync(response, "per-code.csv", "text/csv", ct);
    }

    private static async Task<IResult> ToFileResultAsync(
        HttpResponseMessage response,
        string fallbackName,
        string fallbackType,
        CancellationToken ct)
    {
        if (!response.IsSuccessStatusCode)
        {
            return Results.StatusCode((int)response.StatusCode);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                       ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? fallbackName;
        var contentType = response.Content.Headers.ContentType?.MediaType ?? fallbackType;
        return Results.File(bytes, contentType, fileName);
    }
}
