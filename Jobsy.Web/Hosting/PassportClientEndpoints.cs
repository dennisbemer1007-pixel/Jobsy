using Jobsy.Web.Localization;
using Jobsy.Web.Navigation;
using Jobsy.Web.Passport;
using Jobsy.Web.Security;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Jobsy.Web.Hosting;

public static class PassportClientEndpoints
{
    public static IEndpointRouteBuilder MapPassportClientEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/passport-client/save-data", SaveDataAsync)
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Candidate" })
            .RequireBffMutatingSecurity();

        app.MapPost("/api/passport-client/save-availability", SaveAvailabilityAsync)
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Candidate" })
            .RequireBffMutatingSecurity();

        app.MapPost("/api/passport-client/save-proof", SaveProofAsync)
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Candidate" })
            .RequireBffMutatingSecurity();

        app.MapPost("/api/passport-client/save-coach-tone", SaveCoachToneAsync)
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Candidate" })
            .RequireBffMutatingSecurity();

        app.MapPost("/api/passport-client/confirm-cv", ConfirmCvAsync)
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Candidate" });

        return app;
    }

    private static async Task<IResult> ConfirmCvAsync(
        HttpContext http,
        IAntiforgery antiforgery,
        JobsyApiClient api,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!http.Request.HasFormContentType)
        {
            return Results.BadRequest();
        }

        if (!await antiforgery.IsRequestValidAsync(http))
        {
            return PassportClientDataSaver.RedirectWithError(
                PassportTabs.Proof,
                culture["Common.Error.TryAgain"]);
        }

        var form = await http.Request.ReadFormAsync(cancellationToken);
        return await PassportClientCvConfirmSaver.ConfirmAsync(form, api, culture, cancellationToken);
    }

    private static async Task<IResult> SaveProofAsync(
        HttpContext http,
        IAntiforgery antiforgery,
        JobsyApiClient api,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!http.Request.HasFormContentType)
        {
            return Results.BadRequest();
        }

        if (!await antiforgery.IsRequestValidAsync(http))
        {
            return PassportClientDataSaver.RedirectWithError(
                PassportTabs.Proof,
                culture["Common.Error.TryAgain"]);
        }

        return await PassportClientProofSaver.SaveAsync(http, api, culture, cancellationToken);
    }

    private static async Task<IResult> SaveDataAsync(
        HttpContext http,
        IAntiforgery antiforgery,
        JobsyApiClient api,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!http.Request.HasFormContentType)
        {
            return Results.BadRequest();
        }

        var form = await http.Request.ReadFormAsync(cancellationToken);
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            var tab = PassportTabs.Normalize(form["returnTab"].ToString());
            return PassportClientDataSaver.RedirectWithError(tab, culture["Common.Error.TryAgain"]);
        }

        return await PassportClientDataSaver.SaveAsync(form, api, culture, cancellationToken);
    }

    private static async Task<IResult> SaveCoachToneAsync(
        HttpContext http,
        IAntiforgery antiforgery,
        JobsyApiClient api,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!http.Request.HasFormContentType)
        {
            return Results.BadRequest();
        }

        var form = await http.Request.ReadFormAsync(cancellationToken);
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            var tab = PassportTabs.Normalize(form["returnTab"].ToString());
            return PassportClientDataSaver.RedirectWithError(tab, culture["Common.Error.TryAgain"], "coach-voorkeuren");
        }

        return await PassportClientCoachToneSaver.SaveAsync(form, api, culture, cancellationToken);
    }

    private static async Task<IResult> SaveAvailabilityAsync(
        HttpContext http,
        IAntiforgery antiforgery,
        JobsyApiClient api,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!http.Request.HasFormContentType)
        {
            return Results.BadRequest();
        }

        var form = await http.Request.ReadFormAsync(cancellationToken);
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            var tab = PassportTabs.Normalize(form["returnTab"].ToString());
            return PassportClientDataSaver.RedirectWithError(tab, culture["Common.Error.TryAgain"], "availability");
        }

        return await PassportClientDataSaver.SaveAvailabilityAsync(form, api, culture, cancellationToken);
    }
}
