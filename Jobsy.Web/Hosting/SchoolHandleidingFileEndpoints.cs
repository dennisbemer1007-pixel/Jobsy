using Jobsy.Core.Authorization;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Authorization;

namespace Jobsy.Web.Hosting;

/// <summary>
/// <c>GET /leraar/handleiding.pdf</c> and <c>GET /school/handleiding.pdf</c> — proxy to API with staff session.
/// </summary>
public static class SchoolHandleidingFileEndpoints
{
    public static IEndpointRouteBuilder MapSchoolHandleidingFileEndpoints(this IEndpointRouteBuilder app)
    {
        var teacherAuth = new AuthorizeAttribute { Roles = JobsyRoles.Teacher };
        app.MapGet("/leraar/handleiding.pdf", (HttpContext http, JobsyApiClient api, CancellationToken ct)
            => ProxyAsync(http, api.GetTeacherHandleidingPdfAsync, "lobsy-handleiding-leraar.pdf", ct))
            .RequireAuthorization(teacherAuth);

        var adminAuth = new AuthorizeAttribute { Roles = JobsyRoles.SchoolAdmin };
        app.MapGet("/school/handleiding.pdf", (HttpContext http, JobsyApiClient api, CancellationToken ct)
            => ProxyAsync(http, api.GetSchoolHandleidingPdfAsync, "lobsy-handleiding-schoolbeheerder.pdf", ct))
            .RequireAuthorization(adminAuth);

        return app;
    }

    private static async Task<IResult> ProxyAsync(
        HttpContext http,
        Func<CancellationToken, Task<HttpResponseMessage>> fetch,
        string fallbackName,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        using var response = await fetch(ct);
        if (!response.IsSuccessStatusCode)
        {
            return Results.StatusCode((int)response.StatusCode);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                       ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? fallbackName;
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/pdf";
        return Results.File(bytes, contentType, fileName);
    }
}
