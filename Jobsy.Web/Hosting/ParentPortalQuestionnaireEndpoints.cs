using System.Net;
using Jobsy.Core.Authorization;
using Jobsy.Core.Features;
using Jobsy.Core.Scholen;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Web.Hosting;

public static class ParentPortalQuestionnaireEndpoints
{
    public static IEndpointRouteBuilder MapParentPortalQuestionnaireEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/ouder/vragenlijst", GetQuestionnaireAsync).AllowAnonymous();
        app.MapPost("/ouder/vragenlijst", PostQuestionnaireAsync).AllowAnonymous();
        app.MapPost("/ouder/vragenlijst/opnieuw", PostRestartAsync).AllowAnonymous();
        app.MapGet("/ouder/uitkomst", GetOutcomeAsync).AllowAnonymous();
        return app;
    }

    private static async Task<IResult> GetQuestionnaireAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        [FromQuery] int v,
        CancellationToken cancellationToken)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var gate = await RequireSessionAsync(http, features, culture, cancellationToken);
        if (gate is not null)
        {
            return gate;
        }

        var displayNumber = v <= 0 ? 1 : v;
        var passport = await api.GetParentG78PassportAsync(culture.Language, cancellationToken);
        var question = await api.GetParentQuestionnaireQuestionAsync(displayNumber, culture.Language, cancellationToken);
        if (passport is null || question is null)
        {
            return NotFoundPage(culture);
        }

        var tokens = antiforgery.GetAndStoreTokens(http);
        var af = tokens.RequestToken is { } token
            ? $"""<input type="hidden" name="{WebUtility.HtmlEncode(tokens.FormFieldName)}" value="{WebUtility.HtmlEncode(token)}" />"""
            : "";
        var body = OuderParentQuestionnaireSsrHtml.RenderQuestionnaire(culture, passport, question, af);
        var html = OuderSsrHtml.RenderDocument(culture, culture["Ouder.Seo.Title"], body);
        return Results.Content(html, "text/html; charset=utf-8");
    }

    private static async Task<IResult> PostQuestionnaireAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken cancellationToken)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        await antiforgery.ValidateRequestAsync(http);
        var gate = await RequireSessionAsync(http, features, culture, cancellationToken);
        if (gate is not null)
        {
            return gate;
        }

        var form = await http.Request.ReadFormAsync(cancellationToken);
        if (!int.TryParse(form["v"], out var displayNumber) || !int.TryParse(form["answer"], out var answer))
        {
            return Results.Redirect("/ouder/vragenlijst?v=1");
        }

        var (ok, status) = await api.SaveParentQuestionnaireAnswerAsync(displayNumber, answer, cancellationToken);
        if (!ok)
        {
            return Results.StatusCode(status);
        }

        if (displayNumber >= 20)
        {
            return Results.Redirect("/ouder/uitkomst");
        }

        return Results.Redirect($"/ouder/vragenlijst?v={displayNumber + 1}");
    }

    private static async Task<IResult> PostRestartAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken cancellationToken)
    {
        await antiforgery.ValidateRequestAsync(http);
        var gate = await RequireSessionAsync(http, features, culture, cancellationToken);
        if (gate is not null)
        {
            return gate;
        }

        await api.RestartParentQuestionnaireAsync(cancellationToken);
        return Results.Redirect("/ouder/vragenlijst?v=1");
    }

    private static async Task<IResult> GetOutcomeAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        CancellationToken cancellationToken)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var gate = await RequireSessionAsync(http, features, culture, cancellationToken);
        if (gate is not null)
        {
            return gate;
        }

        var passport = await api.GetParentG78PassportAsync(culture.Language, cancellationToken);
        var comparison = await api.GetParentQuestionnaireComparisonAsync(passport?.DisplayName, culture.Language, cancellationToken);
        if (passport is null || comparison is null || !comparison.Enabled)
        {
            return NotFoundPage(culture);
        }

        var body = OuderParentQuestionnaireSsrHtml.RenderOutcome(culture, passport, comparison, culture.Language);
        var html = OuderSsrHtml.RenderDocument(culture, culture["Ouder.Seo.Title"], body);
        return Results.Content(html, "text/html; charset=utf-8");
    }

    private static async Task<IResult?> RequireSessionAsync(
        HttpContext http,
        IFeatureFlags features,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!await SchoolsFeatureGate.IsEnabledAsync(features, cancellationToken))
        {
            var disabled = OuderSsrHtml.RenderDocument(culture, culture["Ouder.Seo.Title"], OuderSsrHtml.RenderFeatureDisabled(culture));
            return Results.Content(disabled, "text/html; charset=utf-8");
        }

        var auth = await http.AuthenticateAsync(ParentPassportAuthDefaults.Scheme);
        if (!auth.Succeeded)
        {
            return Results.Redirect("/ouder");
        }

        return null;
    }

    private static IResult NotFoundPage(CultureState culture)
    {
        var html = OuderSsrHtml.RenderDocument(culture, culture["Ouder.Seo.Title"], OuderSsrHtml.RenderInvalidSession(culture));
        return Results.Content(html, "text/html; charset=utf-8");
    }
}
