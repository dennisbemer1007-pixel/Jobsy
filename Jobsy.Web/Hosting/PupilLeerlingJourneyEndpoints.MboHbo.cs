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
    private static async Task<IResult> GetMboUitlegAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IAntiforgery af,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        PupilMboHboOverviewDto? overview = null;
        IReadOnlyList<PupilMboHboBlockStatusDto> blocks;
        try
        {
            overview = await api.GetMboHboOverviewAsync(ct);
            blocks = overview?.Blocks ?? PupilMboHboSsrHtml.DefaultWelcomeBlocks();
        }
        catch (HttpRequestException)
        {
            blocks = PupilMboHboSsrHtml.DefaultWelcomeBlocks();
        }

        var body = PupilMboHboSsrHtml.Uitleg(
            PupilLeerlingSsrParts.AntiforgeryField(af, http),
            MboIntroPath,
            blocks);

        return MboHtml(http, "Ontdek wat bij je past", body, "/leerling/mbo-hbo/uitleg", overview?.SchoolName, overview?.ClassLabel);
    }

    private static async Task<IResult> PostMboIntroAsync(HttpContext http, JobsyApiClient api, IAntiforgery af, CancellationToken ct)
    {
        if (!await af.IsRequestValidAsync(http))
        {
            return Results.Redirect("/leerling/mbo-hbo/uitleg");
        }

        _ = await api.MarkMboHboIntroSeenAsync(ct);
        return Results.Redirect("/leerling/mbo-hbo/test/vakken");
    }

    private static async Task<IResult> GetMboOverzichtAsync(HttpContext http, JobsyApiClient api, CultureState culture, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var model = await api.GetMboHboOverviewAsync(ct);
        var body = model is null ? "<div class=\"mhbo-wrap\"><p>Kon niet laden.</p></div>" : PupilMboHboSsrHtml.Overzicht(model);
        return MboHtml(http, "Jouw testen", body, "/leerling/mbo-hbo/overzicht", model?.SchoolName, model?.ClassLabel);
    }

    private static async Task<IResult> GetMboTestAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilMboHboWebProgressCache progressCache,
        CultureState culture,
        string blockKey,
        IAntiforgery af,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var route = $"/leerling/mbo-hbo/test/{blockKey}";
        var itemId = http.Request.Query["itemId"].ToString();
        if (string.IsNullOrWhiteSpace(itemId))
        {
            itemId = null;
        }

        var error = http.Request.Query["error"].ToString() switch
        {
            "save" => culture["Leerling.Reis.SaveFailed"],
            "wait" => culture["Leerling.Reis.RateLimited"],
            _ => null,
        };

        PupilMboHboQuestionDto q;
        if (PupilCodeId(http) is { } codeId
            && progressCache.TryConsumeSkipFetch(codeId, blockKey, out var cached)
            && cached is not null
            && (itemId is null || string.Equals(cached.ItemId, itemId, StringComparison.Ordinal)))
        {
            q = cached;
        }
        else
        {
            var outcome = await LoadMboQuestionAsync(http, api, progressCache, blockKey, itemId, ct);
            if (outcome.IsRateLimited)
            {
                return MboLoadFailed(http, culture, culture["Leerling.Reis.RateLimited"], route, rateLimited: true);
            }

            if (outcome.IsOffline || outcome.Value is null)
            {
                return MboLoadFailed(http, culture, culture["Leerling.Reis.Offline"], route);
            }

            q = outcome.Value;
        }

        if (PupilCodeId(http) is { } rememberId)
        {
            progressCache.RememberQuestion(rememberId, blockKey, q);
        }

        if (PupilCodeId(http) is { } pendingId
            && progressCache.TryGetPendingAnswer(pendingId, blockKey, q.ItemId, out var pending))
        {
            q = ApplyPendingAnswer(q, pending);
        }

        PupilMboHboOverviewDto? overview = null;
        try
        {
            overview = await api.GetMboHboOverviewAsync(ct);
        }
        catch (HttpRequestException)
        {
            // Sidebar optional when overview cannot load.
        }

        var blocks = overview?.Blocks ?? Array.Empty<PupilMboHboBlockStatusDto>();
        var body = PupilMboHboSsrHtml.TestQuestion(
            q,
            blockKey,
            blocks,
            culture,
            PupilLeerlingSsrParts.AntiforgeryField(af, http),
            $"/leerling/mbo-hbo/test/{Uri.EscapeDataString(blockKey)}/answer",
            error);
        return MboHtml(http, "Test", body, route, overview?.SchoolName, overview?.ClassLabel);
    }

    private static async Task<IResult> PostMboTestAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilMboHboWebProgressCache progressCache,
        CultureState culture,
        IAntiforgery af,
        string blockKey,
        CancellationToken ct)
    {
        culture.InitializeFromRequest(http);
        var testRoute = $"/leerling/mbo-hbo/test/{Uri.EscapeDataString(blockKey)}";
        if (!http.Request.HasFormContentType || !await af.IsRequestValidAsync(http))
        {
            return Results.Redirect($"{testRoute}?error=save");
        }

        var form = await http.Request.ReadFormAsync(ct);
        var itemId = form["ItemId"].ToString();
        if (string.IsNullOrWhiteSpace(itemId))
        {
            return Results.Redirect($"{testRoute}?error=save");
        }

        (PupilMboHboAnswerResponse? Ok, int StatusCode, string? ErrorBody) result;
        if (form.ContainsKey("Leuk") && form.ContainsKey("Goed"))
        {
            _ = int.TryParse(form["Leuk"].ToString(), out var leuk);
            _ = int.TryParse(form["Goed"].ToString(), out var goed);
            result = await api.SaveMboHboVakAnswerAsync(itemId, leuk, goed, ct);
        }
        else
        {
            _ = int.TryParse(form["Value"].ToString(), out var val);
            result = await api.SaveMboHboAnswerAsync(blockKey, itemId, val, ct);
        }

        if (result.Ok is null)
        {
            if (result.StatusCode == StatusCodes.Status429TooManyRequests
                && PupilCodeId(http) is { } rateCodeId)
            {
                if (form.ContainsKey("Leuk") && form.ContainsKey("Goed"))
                {
                    _ = int.TryParse(form["Leuk"].ToString(), out var leuk);
                    _ = int.TryParse(form["Goed"].ToString(), out var goed);
                    progressCache.StagePendingAnswer(rateCodeId, blockKey, itemId, null, leuk, goed);
                }
                else
                {
                    _ = int.TryParse(form["Value"].ToString(), out var val);
                    progressCache.StagePendingAnswer(rateCodeId, blockKey, itemId, val, null, null);
                }

                return Results.Redirect($"{testRoute}?itemId={Uri.EscapeDataString(itemId)}&error=wait");
            }

            return Results.Redirect($"{testRoute}?itemId={Uri.EscapeDataString(itemId)}&error=save");
        }

        if (PupilCodeId(http) is { } codeId)
        {
            progressCache.ClearPendingAnswer(codeId, blockKey);
        }

        var res = result.Ok;
        if (res.BlockComplete)
        {
            return Results.Redirect(PupilMboHboEntryPaths.Uitkomst(PupilMboHboEntryPaths.TryParseBlockRoute(blockKey, out var b) ? b : PupilMboHboBlock.Interesse));
        }

        var nextItemId = res.NextItemId;
        if (string.IsNullOrEmpty(nextItemId))
        {
            return Results.Redirect(PupilMboHboEntryPaths.Overzicht);
        }

        if (PupilCodeId(http) is { } stageId)
        {
            var nextQuestion = await api.GetMboHboQuestionAsync(blockKey, nextItemId, ct);
            if (nextQuestion is not null)
            {
                progressCache.StageAfterAnswer(stageId, blockKey, nextQuestion);
            }
        }

        return Results.Redirect($"{testRoute}?itemId={Uri.EscapeDataString(nextItemId)}");
    }

    private static async Task<IResult> GetMboPaspoortAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        PupilMboHboPassportDto? model;
        try
        {
            model = await api.GetMboHboPassportAsync(ct);
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsSessionLost(ex.StatusCode))
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }

        var pdfHref = PupilStoryPdfLink.Href(null, PupilStoryPdfLink.NormalizeLanguageCode(culture.Language) ?? culture.Language);
        var pdfNotice = http.Request.Query["pdf"].ToString() switch
        {
            "locked" => "Je paspoort is nog niet klaar. Rond eerst al je testen af.",
            "error" => "De PDF lukt nu even niet. Probeer het zo opnieuw.",
            _ => null,
        };
        if (model is null)
        {
            return MboLoadFailed(
                http,
                culture,
                culture["Leerling.Reis.Offline"],
                "/leerling/mbo-hbo/paspoort");
        }

        var body = PupilMboHboSsrHtml.Paspoort(model, culture, pdfHref, pdfNotice);
        return MboHtml(http, "Jouw Lobsy-paspoort", body, "/leerling/mbo-hbo/paspoort", model.SchoolName, model.ClassLabel);
    }

    private static Task<PupilLoadOutcome<PupilMboHboQuestionDto>> LoadMboQuestionAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilMboHboWebProgressCache progressCache,
        string blockKey,
        string? itemId,
        CancellationToken ct)
        => PupilLoadRetry.RunAsync(
            () => LoadMboQuestionOnceAsync(http, api, progressCache, blockKey, itemId, ct),
            http.RequestServices,
            "mbo-hbo-question",
            ct);

    private static async Task<PupilMboHboQuestionDto?> LoadMboQuestionOnceAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilMboHboWebProgressCache _,
        string blockKey,
        string? itemId,
        CancellationToken ct)
    {
        try
        {
            var (question, status) = await api.GetMboHboQuestionResponseAsync(blockKey, itemId, ct);
            if (question is not null)
            {
                return question;
            }

            if (status is StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden)
            {
                throw new HttpRequestException("session", null, HttpStatusCode.Unauthorized);
            }

            if (status == StatusCodes.Status429TooManyRequests)
            {
                throw new HttpRequestException("rate_limited", null, HttpStatusCode.TooManyRequests);
            }

            return null;
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsSessionLost(ex.StatusCode))
        {
            throw;
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsRateLimited(ex.StatusCode))
        {
            throw;
        }
        catch (Exception ex)
        {
            LeerlingLoadLog.Failed(
                http.RequestServices,
                "mbo-hbo-question",
                ex,
                ex is HttpRequestException httpEx ? httpEx.StatusCode : null,
                giveUp: false);
            return null;
        }
    }

    private static PupilMboHboQuestionDto ApplyPendingAnswer(
        PupilMboHboQuestionDto q,
        PupilMboHboWebProgressCache.PendingAnswer pending)
        => q with
        {
            CurrentValue = pending.Value ?? q.CurrentValue,
            CurrentLeuk = pending.Leuk ?? q.CurrentLeuk,
            CurrentGoed = pending.Goed ?? q.CurrentGoed,
        };

    private static IResult MboLoadFailed(
        HttpContext http,
        CultureState culture,
        string message,
        string route,
        bool rateLimited = false)
    {
        var button = rateLimited
            ? culture["Leerling.Reis.Retry"]
            : culture["Common.Error.TryAgain"];
        var body = $"""
            <div class="mhbo-wrap" data-testid="mhbo-load-retry">
            <p class="mhbo-error" role="alert">{PupilLeerlingSsrParts.E(message)}</p>
            <a class="mhbo-btn" href="{PupilLeerlingSsrParts.E(route)}">{PupilLeerlingSsrParts.E(button)}</a>
            </div>
            """;
        return MboHtml(http, "Test", body, route);
    }

    private static async Task<IResult> GetMboUitkomstAsync(HttpContext http, JobsyApiClient api, string blockKey, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        var model = await api.GetMboHboOutcomeAsync(blockKey, ct);
        PupilMboHboOverviewDto? overview = null;
        try
        {
            overview = await api.GetMboHboOverviewAsync(ct);
        }
        catch (HttpRequestException)
        {
        }

        var body = model is null
            ? "<div class=\"mhbo-wrap\"><p>Laden…</p></div>"
            : PupilMboHboSsrHtml.Uitkomst(model, overview?.Blocks ?? Array.Empty<PupilMboHboBlockStatusDto>());
        var (school, classLabel) = await MboShellLabelsAsync(api, overview, ct);
        return MboHtml(http, "Uitkomst", body, $"/leerling/mbo-hbo/uitkomst/{blockKey}", school, classLabel);
    }

    private static Task<PupilLoadOutcome<PupilProgressStateDto>> FetchProgressAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilWebProgressCache progressCache,
        CancellationToken ct)
        => PupilLoadRetry.RunAsync(
            () => LoadProgressOnceAsync(http, api, progressCache, ct),
            http.RequestServices,
            "progress",
            ct);

    private static async Task<PupilProgressStateDto?> LoadProgressOnceAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilWebProgressCache progressCache,
        CancellationToken ct)
    {
        if (PupilCodeId(http) is { } codeId
            && progressCache.TryConsumeSkipFetch(codeId, out var cached)
            && cached is not null)
        {
            return cached;
        }

        try
        {
            var progress = await api.GetPupilProgressAsync(ct);
            if (progress is not null && PupilCodeId(http) is { } rememberId)
            {
                progressCache.RememberSnapshot(rememberId, progress);
            }

            return progress;
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsSessionLost(ex.StatusCode))
        {
            throw;
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsRateLimited(ex.StatusCode))
        {
            throw;
        }
        catch (Exception ex)
        {
            LeerlingLoadLog.Failed(
                http.RequestServices,
                "progress",
                ex,
                ex is HttpRequestException httpEx ? httpEx.StatusCode : null,
                giveUp: false);
            return null;
        }
    }

    private static Task<PupilProgressStateDto?> LoadProgressAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilWebProgressCache progressCache,
        CancellationToken ct)
        => LoadProgressOnceAsync(http, api, progressCache, ct);

    private static Dictionary<string, (int Leuk, int Goed)> BuildVakScores(PupilProgressStateDto _, int page)
    {
        var dict = new Dictionary<string, (int, int)>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in PupilVakScores.KeysForPage(page))
        {
            dict[key] = (0, 0);
        }

        return dict;
    }

    private static bool Groep78ShellFor(PupilProgressStateDto? progress)
        => progress?.QuestionSet == PupilQuestionSet.Groep78
           && progress is not null
           && PupilGroep78EntryPaths.HasExplicitJourneyThemeChoice(progress);
}
