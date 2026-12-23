using Jobsy.Core.Authorization;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Web.Hosting;

/// <summary>SSR pages with the questions for the parent. The comparison itself is part of <c>/ouder</c>.</summary>
public static class ParentQuestionnairePortalEndpoints
{
    public static IEndpointRouteBuilder MapParentQuestionnairePortalEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(OuderParentQuestionnaireSsrHtml.PagePath, GetQuestionAsync)
            .RequireAuthorization(JobsyPolicies.ParentPassportSession);
        app.MapPost(OuderParentQuestionnaireSsrHtml.AnswerPath, PostAnswerAsync)
            .RequireAuthorization(JobsyPolicies.ParentPassportSession);
        app.MapPost(OuderParentQuestionnaireSsrHtml.ErasePath, PostEraseAsync)
            .RequireAuthorization(JobsyPolicies.ParentPassportSession);
        return app;
    }

    private static async Task<IResult> GetQuestionAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IAntiforgery antiforgery,
        [FromQuery(Name = "vraag")] string? vraag,
        CancellationToken ct)
    {
        culture.InitializeFromRequest(http);
        http.Response.Headers.CacheControl = "no-store";
        if (await api.GetParentQuestionnaireStatusAsync(ct) is not { Available: true } status)
        {
            return Results.Redirect(OuderSsrHtml.PagePath);
        }

        var number = int.TryParse(vraag, out var asked) ? asked : status.NextNumber ?? 1;
        if (await api.GetParentQuestionnaireQuestionAsync(number, culture.Language, ct) is not { } question)
        {
            return Results.Redirect(OuderSsrHtml.PagePath);
        }

        var body = OuderParentQuestionnaireSsrHtml.RenderQuestion(culture, question, ParentPortalEndpoints.BuildAntiforgeryHtml(antiforgery.GetAndStoreTokens(http)));
        var html = OuderSsrHtml.RenderDocument(culture, culture["Ouder.PQ.Page.Title"], body);
        return Results.Content(html, "text/html; charset=utf-8");
    }

    private static async Task<IResult> PostAnswerAsync(
        JobsyApiClient api,
        [FromForm] int number,
        [FromForm] int? value,
        CancellationToken ct)
    {
        if (value is not { } answer)
        {
            return Results.Redirect(OuderParentQuestionnaireSsrHtml.QuestionHref(number));
        }

        if (await api.SaveParentQuestionnaireAnswerAsync(number, answer, ct) is not { } status)
        {
            return Results.Redirect(OuderSsrHtml.PagePath);
        }

        return Results.Redirect(
            number < status.Total ? OuderParentQuestionnaireSsrHtml.QuestionHref(number + 1)
            : status.NextNumber is { } skipped ? OuderParentQuestionnaireSsrHtml.QuestionHref(skipped)
            : OuderParentQuestionnaireSsrHtml.ComparisonHref);
    }

    /// <param name="confirm">Bound from the form so the framework checks the antiforgery token.</param>
    private static async Task<IResult> PostEraseAsync(JobsyApiClient api, [FromForm] bool confirm, CancellationToken ct)
    {
        if (confirm)
        {
            await api.EraseParentQuestionnaireAsync(ct);
        }

        return Results.Redirect(OuderSsrHtml.PagePath);
    }
}
