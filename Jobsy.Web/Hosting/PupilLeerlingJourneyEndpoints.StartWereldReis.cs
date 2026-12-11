using System.Globalization;
using System.Net;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.MboHbo;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;

namespace Jobsy.Web.Hosting;

public static partial class PupilLeerlingJourneyEndpoints
{
    private static async Task<IResult> GetVerderAsync(HttpContext http, JobsyApiClient api, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        var progressCache = http.RequestServices.GetRequiredService<PupilWebProgressCache>();
        var progress = await LoadProgressAsync(http, api, progressCache, ct);
        if (progress is null)
        {
            return Results.Redirect("/leerling?error=expired");
        }

        return Results.Redirect(PupilGroep78EntryPaths.AfterLogin(progress, progress.Completed));
    }

    private static async Task<IResult> GetStartAsync(HttpContext http, JobsyApiClient api, CultureState culture, IPupilQuestionSetRegistry registry, IAntiforgery af, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var outcome = await FetchProgressAsync(http, api, http.RequestServices.GetRequiredService<PupilWebProgressCache>(), ct);
        if (outcome.SessionLost)
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }

        if (TryProgressLoadFailure(outcome, http, culture, "/leerling/start", useG78: true, null, af, out var startFail))
        {
            return startFail!;
        }

        var progress = outcome.Value!;

        if (PupilGroep78Navigation.ThemeRedirectPath(progress) is { } themeRedir)
        {
            return Results.Redirect(themeRedir);
        }

        if (PupilLeerlingProgressRouting.RedirectForStart(progress) is { } redir)
        {
            return Results.Redirect(redir);
        }

        var def = PupilQuestionSetResolve.ForProgress(registry, progress);
        var groep78 = progress.QuestionSet == PupilQuestionSet.Groep78 && PupilGroep78EntryPaths.HasExplicitJourneyThemeChoice(progress);
        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        var body = PupilStartSsrHtml.BuildBody(def, culture, groep78, progress.JourneyThemeKey, registry);
        var title = groep78 ? culture["Leerling.G78.Route.Title"] : culture["Leerling.Start.Title"];
        return Html(http, title, body, "/leerling/start", groep78, progress.JourneyThemeKey, afHtml, progress: progress, hasLobsterCoach: groep78);
    }

    private static async Task<IResult> GetStopAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IPupilQuestionSetRegistry registry,
        IAntiforgery af,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var done = http.Request.Query["done"].ToString();
        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        var progressCache = http.RequestServices.GetRequiredService<PupilWebProgressCache>();
        PupilProgressStateDto? progress = null;
        try
        {
            progress = await LoadProgressOnceAsync(http, api, progressCache, ct);
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsSessionLost(ex.StatusCode))
        {
            // Normal after POST /leerling/pauze: the pupil cookie is already cleared.
        }
        var themeFromQuery = http.Request.Query["theme"].ToString();
        var g78FromQuery = string.Equals(http.Request.Query["g78"], "1", StringComparison.Ordinal);
        var useG78 = g78FromQuery
                     || (progress?.QuestionSet == PupilQuestionSet.Groep78
                         && PupilGroep78EntryPaths.HasExplicitJourneyThemeChoice(progress));
        var themeKey = PupilJourneyTheme.IsValid(progress?.JourneyThemeKey)
            ? progress!.JourneyThemeKey
            : PupilJourneyTheme.IsValid(themeFromQuery) ? themeFromQuery : null;
        var journey = progress is not null
            ? PupilGroep78JourneySnapshot.FromProgress(progress, culture, registry, themeKey)
            : PupilGroep78JourneySnapshot.FromPauseQuery(http.Request.Query, culture, registry, themeKey);
        var body = PupilStopSsrHtml.BuildBody(culture, done, afHtml, useG78, themeKey, registry, journey);
        var doc = PupilLeerlingSsrFrame.RenderDocument(new PupilLeerlingSsrDocumentOptions
        {
            PageTitle = string.IsNullOrEmpty(done) ? culture["Leerling.Stop.AskTitle"] : culture["Leerling.Stop.Title"],
            BodyHtml = body,
            Pupil = http.User,
            RoutePath = "/leerling/stop",
            UseGroep78Shell = useG78,
            JourneyThemeKey = themeKey,
            ShowPause = false,
        });
        return Results.Content(doc, "text/html; charset=utf-8");
    }

    private static async Task<IResult> GetWereldAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IPupilQuestionSetRegistry registry,
        IAntiforgery af,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var progressCache = http.RequestServices.GetRequiredService<PupilWebProgressCache>();
        var progress = await LoadProgressAsync(http, api, progressCache, ct);
        if (progress is null)
        {
            return Results.Redirect("/leerling?error=expired");
        }

        if (PupilLeerlingProgressRouting.RedirectForWereld(progress) is { } redir)
        {
            return Results.Redirect(redir);
        }

        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        var savedTheme = PupilGroep78EntryPaths.HasExplicitJourneyThemeChoice(progress)
            ? progress.JourneyThemeKey
            : null;
        var body = PupilWereldSsrHtml.BuildBody(culture, afHtml, savedTheme, WereldSavePath, registry, progress);
        return Html(
            http,
            culture["Leerling.Welkom.DocumentTitle"],
            body,
            "/leerling/wereld",
            useG78: true,
            savedTheme,
            afHtml,
            showPause: false,
            hasLobsterCoach: true);
    }

    private static async Task<IResult> PostWereldAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilWebProgressCache progressCache,
        IAntiforgery af,
        CancellationToken ct)
    {
        if (!http.Request.HasFormContentType || !await af.IsRequestValidAsync(http))
        {
            return Results.Redirect("/leerling/wereld?error=retry");
        }

        var form = await http.Request.ReadFormAsync(ct);
        var key = form["ThemeKey"].ToString();
        var saved = await api.SavePupilJourneyThemeAsync(key, ct);
        if (PupilCodeId(http) is { } codeId)
        {
            progressCache.Invalidate(codeId);
        }

        return Results.Redirect(saved?.RedirectPath ?? "/leerling/start");
    }

    private static async Task<IResult> GetReisAsync(HttpContext http, JobsyApiClient api, CultureState culture, IPupilQuestionSetRegistry registry, IAntiforgery af, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var outcome = await FetchProgressAsync(http, api, http.RequestServices.GetRequiredService<PupilWebProgressCache>(), ct);
        if (outcome.SessionLost)
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }

        if (TryProgressLoadFailure(outcome, http, culture, "/leerling/reis", useG78: true, null, af, out var reisFail))
        {
            return reisFail!;
        }

        var progress = outcome.Value!;

        if (PupilGroep78Navigation.ThemeRedirectPath(progress) is { } themeRedir)
        {
            return Results.Redirect(themeRedir);
        }

        if (PupilLeerlingProgressRouting.RedirectForReis(progress) is { } redir)
        {
            return Results.Redirect(redir);
        }

        var def = PupilQuestionSetResolve.ForProgress(registry, progress);
        var groep78 = progress.QuestionSet == PupilQuestionSet.Groep78 && PupilGroep78EntryPaths.HasExplicitJourneyThemeChoice(progress);
        if (!progress.WindowOpen && !progress.Completed)
        {
            var closedAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            var closed = PupilReisSsrHtml.WindowClosed(culture, progress.QuestionSet);
            return Html(http, culture["Leerling.Reis.Title"], closed, "/leerling/reis", groep78, progress.JourneyThemeKey, closedAf, progress: progress);
        }

        if (progress.G78V3PendingOffer)
        {
            var offerAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            var offerBody = PupilReisSsrHtml.G78V3ReviewOfferCard(
                culture,
                progress.JourneyThemeKey,
                registry,
                offerAf);
            return Html(
                http,
                culture["Leerling.Reis.Title"],
                offerBody,
                "/leerling/reis",
                groep78,
                progress.JourneyThemeKey,
                offerAf,
                progress: progress);
        }

        if (progress.G78V3ReviewActive
            && !int.TryParse(http.Request.Query["at"], out _))
        {
            if (progress.G78V3FlaggedGlobalIndices is { Count: > 0 } flaggedIdx)
            {
                var idx = flaggedIdx[0];
                return Results.Redirect($"/leerling/reis?at={idx.ToString(CultureInfo.InvariantCulture)}");
            }
        }

        if (progress.Completed)
        {
            var doneAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            string doneBody;
            try
            {
                doneBody = PupilReisSsrHtml.DoneCard(culture, groep78, progress.JourneyThemeKey, registry);
            }
            catch
            {
                doneBody = PupilReisSsrHtml.DoneCard(culture, groep78: false);
            }

            return Html(
                http,
                culture["Leerling.Reis.Title"],
                doneBody,
                "/leerling/reis",
                groep78,
                progress.JourneyThemeKey,
                doneAf,
                progress: progress);
        }

        var error = http.Request.Query["error"].ToString() switch
        {
            "save" => culture["Leerling.Reis.SaveFailed"],
            "wait" => culture["Leerling.Reis.RateLimited"],
            _ => null,
        };
        var display = progress;
        if (int.TryParse(http.Request.Query["at"], out var atGlobalIndex))
        {
            display = PupilReisReview.WithAtGlobalIndex(progress, def, atGlobalIndex) ?? progress;
        }
        else if (int.TryParse(http.Request.Query["prev"], out var prevSteps) && prevSteps > 0)
        {
            display = PupilReisReview.WithPrevSteps(progress, def, prevSteps) ?? progress;
        }

        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        string body;
        try
        {
            body = PupilReisSsrHtml.BuildBody(display, def, culture, registry, afHtml, ReisAnswerPath, error, groep78, progress.JourneyThemeKey);
        }
        catch
        {
            body = groep78
                ? $"""<section class="ll-card"><p class="ll-error" role="alert">{PupilLeerlingSsrParts.E(culture["Leerling.Reis.SaveFailed"])}</p><a class="btn-primary" href="/leerling/reis">Opnieuw</a></section>"""
                : PupilReisSsrHtml.WindowClosed(culture, progress.QuestionSet);
        }

        return Html(http, culture["Leerling.Reis.Title"], body, "/leerling/reis", groep78, progress.JourneyThemeKey, afHtml, progress: display);
    }

    private static async Task<IResult> PostReisAnswerAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilWebProgressCache progressCache,
        CultureState culture,
        IAntiforgery af,
        CancellationToken ct)
    {
        var wantsJson = PupilLeerlingClientJson.WantsJson(http);
        if (!http.Request.HasFormContentType || !await af.IsRequestValidAsync(http))
        {
            return ReisAnswerSaveFailed(culture, wantsJson, StatusCodes.Status400BadRequest);
        }

        var form = await http.Request.ReadFormAsync(ct);
        var itemId = form["ItemId"].ToString();
        if (!int.TryParse(form["Value"].ToString(), out var value))
        {
            return ReisAnswerSaveFailed(culture, wantsJson, StatusCodes.Status400BadRequest);
        }

        try
        {
            var (result, apiStatus, errorBody) = await api.SavePupilAnswerAsync(itemId, value, ct);
            if (result is null)
            {
                var status = MapReisAnswerApiFailureStatus(apiStatus);
                var recoveryRedirect = ReisAnswerRecoveryRedirect(errorBody);
                return ReisAnswerSaveFailed(culture, wantsJson, status, recoveryRedirect);
            }

            var redirect = PupilLeerlingProgressRouting.RedirectAfterAnswer(result) ?? "/leerling/reis";
            if (PupilCodeId(http) is { } codeId
                && progressCache.TryGetSnapshot(codeId, out var snapshot)
                && snapshot is not null)
            {
                progressCache.StageAfterAnswer(
                    codeId,
                    PupilProgressStatePatch.AfterAnswer(snapshot, itemId, value, result));
            }

            if (wantsJson)
            {
                return ReisAnswerSaveJsonOk(http, af, redirect);
            }

            return Results.Redirect(redirect);
        }
        catch
        {
            return ReisAnswerSaveFailed(culture, wantsJson, StatusCodes.Status502BadGateway);
        }
    }

    private static async Task<IResult> PostG78V3ReviewOfferAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilWebProgressCache progressCache,
        CultureState culture,
        IAntiforgery af,
        CancellationToken ct)
    {
        if (!http.Request.HasFormContentType || !await af.IsRequestValidAsync(http))
        {
            return Results.Redirect("/leerling/reis?error=save");
        }

        var form = await http.Request.ReadFormAsync(ct);
        var accept = string.Equals(form["accept"].ToString(), "1", StringComparison.Ordinal);
        try
        {
            var (progress, apiStatus, _) = await api.RespondG78V3ReviewOfferAsync(accept, ct);
            if (progress is null)
            {
                return Results.Redirect(apiStatus is >= 400 and < 500
                    ? "/leerling/reis?error=save"
                    : "/leerling/reis?error=wait");
            }

            if (PupilCodeId(http) is { } codeId)
            {
                progressCache.RememberSnapshot(codeId, progress);
            }

            if (accept && progress.G78V3FlaggedGlobalIndices is { Count: > 0 } flagged)
            {
                var first = flagged[0];
                return Results.Redirect($"/leerling/reis?at={first.ToString(CultureInfo.InvariantCulture)}");
            }

            var redirect = progress.Completed
                ? PupilGroep78EntryPaths.Result
                : "/leerling/reis";
            return Results.Redirect(redirect);
        }
        catch
        {
            return Results.Redirect("/leerling/reis?error=wait");
        }
    }

    /// <summary>Never surface HTTP 500 on answer save — map API/server faults to 502 or the API's 4xx.</summary>
    private static int MapReisAnswerApiFailureStatus(int apiStatus)
    {
        if (apiStatus is >= 400 and < 500)
        {
            return apiStatus;
        }

        return StatusCodes.Status502BadGateway;
    }

    private static IResult ReisAnswerSaveJsonOk(HttpContext http, IAntiforgery af, string redirectPath)
    {
        var tokens = af.GetAndStoreTokens(http);
        return Results.Json(new PupilReisAnswerSaveJson(
            Ok: true,
            RedirectPath: redirectPath,
            Error: null,
            Status: StatusCodes.Status200OK,
            AntiforgeryField: tokens.FormFieldName,
            AntiforgeryToken: tokens.RequestToken));
    }

    private static IResult ReisAnswerSaveFailed(
        CultureState culture,
        bool wantsJson,
        int status,
        string? recoveryRedirect = null)
    {
        var errorMessage = ReisAnswerErrorMessage(culture, status);
        if (wantsJson)
        {
            return Results.Json(
                new PupilReisAnswerSaveJson(
                    Ok: false,
                    RedirectPath: recoveryRedirect,
                    Error: errorMessage,
                    Status: status),
                statusCode: status);
        }

        if (status == StatusCodes.Status429TooManyRequests)
        {
            return Results.Redirect("/leerling/reis?error=wait");
        }

        return Results.Redirect(string.IsNullOrEmpty(recoveryRedirect)
            ? "/leerling/reis?error=save"
            : recoveryRedirect);
    }

    private static string ReisAnswerErrorMessage(CultureState culture, int status)
        => status == StatusCodes.Status429TooManyRequests
            ? culture["Leerling.Reis.RateLimited"]
            : culture["Leerling.Reis.SaveFailed"];

    private static string? ReisAnswerRecoveryRedirect(string? errorBody)
    {
        if (string.IsNullOrWhiteSpace(errorBody))
        {
            return null;
        }

        try
        {
            var err = System.Text.Json.JsonSerializer.Deserialize<PupilErrorDto>(errorBody, JobsyApiClient.ApiJson);
            if (err is null)
            {
                return null;
            }

            return err.NextStep switch
            {
                "puzzle" when PupilPuzzleRoutes.IsBuilt(err.NextPuzzleKey)
                    => $"/leerling/puzzel/{Uri.EscapeDataString(err.NextPuzzleKey!)}",
                "island" => "/leerling/eiland",
                "vakken" => "/leerling/vakken",
                _ => "/leerling/reis",
            };
        }
        catch
        {
            return null;
        }
    }
}
