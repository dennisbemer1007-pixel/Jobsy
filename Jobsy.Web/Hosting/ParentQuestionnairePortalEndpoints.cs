using Jobsy.Core.Authorization;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Web.Auth;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Web.Hosting;

public static class ParentQuestionnairePortalEndpoints
{
    public static IEndpointRouteBuilder MapParentQuestionnairePortalEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/ouder/vragenlijst", GetQuestionnairePageAsync)
            .RequireAuthorization(JobsyPolicies.ParentPassportSession);
        app.MapGet("/ouder/vragenlijst/uitkomst", GetResultPageAsync)
            .RequireAuthorization(JobsyPolicies.ParentPassportSession);
        app.MapPost("/ouder/vragenlijst/antwoord", PostAnswerAsync)
            .RequireAuthorization(JobsyPolicies.ParentPassportSession);
        app.MapGet("/ouder/gesprekskaart/pdf", DownloadConversationPdfAsync)
            .RequireAuthorization(JobsyPolicies.ParentPassportSession);
        return app;
    }

    private static async Task<IResult> GetQuestionnairePageAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IAntiforgery antiforgery,
        [FromQuery] string? item,
        [FromQuery] string? naam,
        CancellationToken ct)
    {
        culture.InitializeFromRequest(http);
        http.Response.Headers.CacheControl = "no-store";
        var status = await api.GetParentQuestionnaireStatusAsync(ct);
        if (status is not { Enabled: true, ChildEligible: true })
        {
            return Results.Redirect("/ouder");
        }

        if (status.ParentCompleted)
        {
            return Results.Redirect($"/ouder/vragenlijst/uitkomst?naam={Uri.EscapeDataString(ResolveChildName(naam, culture))}");
        }

        var child = ResolveChildName(naam, culture);
        var itemId = string.IsNullOrWhiteSpace(item) ? status.ContinueAtItemId : item;
        var question = await api.GetParentQuestionnaireQuestionAsync(itemId, culture.Language, child, ct);
        if (question is null)
        {
            return Results.Redirect("/ouder");
        }

        var tokens = antiforgery.GetAndStoreTokens(http);
        var af = tokens.RequestToken is { } t
            ? $"""<input type="hidden" name="{tokens.FormFieldName}" value="{t}" />"""
            : "";
        var body = OuderParentQuestionnaireSsrHtml.RenderQuestionnaire(culture, question, child, culture.Language, af);
        var html = OuderSsrHtml.RenderDocument(
            culture,
            culture["Ouder.Seo.Title"],
            body,
            ouderPortalPill: true,
            stylesheetPath: "/ouder/vragenlijst");
        return Results.Content(html, "text/html; charset=utf-8");
    }

    private static async Task<IResult> GetResultPageAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        [FromQuery] string? naam,
        CancellationToken ct)
    {
        culture.InitializeFromRequest(http);
        http.Response.Headers.CacheControl = "no-store";
        var child = ResolveChildName(naam, culture);
        var comparison = await api.GetParentQuestionnaireComparisonAsync(culture.Language, child, ct);
        if (comparison is null)
        {
            return Results.Redirect("/ouder");
        }

        var body = OuderParentQuestionnaireSsrHtml.RenderResult(culture, comparison, child, culture.Language);
        var html = OuderSsrHtml.RenderDocument(
            culture,
            culture["Ouder.Seo.Title"],
            body,
            ouderPortalPill: true,
            stylesheetPath: "/ouder/vragenlijst/uitkomst");
        return Results.Content(html, "text/html; charset=utf-8");
    }

    private static async Task<IResult> PostAnswerAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        [FromForm] string itemId,
        [FromForm] int value,
        [FromForm] string? naam,
        CancellationToken ct)
    {
        culture.InitializeFromRequest(http);
        if (!await api.SaveParentQuestionnaireAnswerAsync(itemId, value, ct))
        {
            return Results.Redirect("/ouder");
        }

        var status = await api.GetParentQuestionnaireStatusAsync(ct);
        var child = ResolveChildName(naam, culture);
        if (status?.ParentCompleted == true)
        {
            return Results.Redirect($"/ouder/vragenlijst/uitkomst?naam={Uri.EscapeDataString(child)}");
        }

        var pos = ParentQuestionnaireCatalog.IndexOf(itemId) - 1;
        string? nextId = pos >= 0 && pos < ParentQuestionnaireCatalog.QuestionCount - 1
            ? ParentQuestionnaireCatalog.ItemIdsInOrder[pos + 1]
            : status?.ContinueAtItemId;

        var qs = $"naam={Uri.EscapeDataString(child)}";
        if (!string.IsNullOrWhiteSpace(nextId))
        {
            qs += $"&item={Uri.EscapeDataString(nextId)}";
        }

        return Results.Redirect($"/ouder/vragenlijst?{qs}");
    }

    private static async Task<IResult> DownloadConversationPdfAsync(HttpContext http, JobsyApiClient api, [FromQuery] string? naam, [FromQuery] string? lang, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        var query = http.Request.QueryString.Value ?? "";
        var (bytes, fileName, status) = await api.GetParentConversationPdfAsync(query, ct);
        if (bytes is { Length: > 0 })
        {
            return Results.File(bytes, "application/pdf", fileName);
        }

        if (status is StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden)
        {
            await http.SignOutAsync(ParentPassportAuthDefaults.Scheme);
            ParentApiSessionCookie.Clear(http);
            return Results.Redirect("/ouder?error=expired");
        }

        return Results.Redirect("/ouder");
    }

    private static string ResolveChildName(string? naam, CultureState culture)
        => string.IsNullOrWhiteSpace(naam) ? culture["Ouder.PQ.ChildPlaceholder"] : naam.Trim();
}
