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
    private static async Task<IResult> GetEilandAsync(HttpContext http, JobsyApiClient api, CultureState culture, IPupilQuestionSetRegistry registry, IAntiforgery af, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        if (string.Equals(http.Request.Query["part"], "1", StringComparison.Ordinal))
        {
            var partAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            return Html(http, culture["Leerling.Vo.PartBreak.DocumentTitle"], PupilEilandSsrHtml.PartBreak(culture, partAf), "/leerling/eiland", false, null, partAf);
        }

        var outcome = await FetchProgressAsync(http, api, http.RequestServices.GetRequiredService<PupilWebProgressCache>(), ct);
        if (outcome.SessionLost)
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }

        if (TryProgressLoadFailure(outcome, http, culture, "/leerling/eiland", useG78: true, null, af, out var eilandFail))
        {
            return eilandFail!;
        }

        var progress = outcome.Value!;

        if (PupilGroep78Navigation.ThemeRedirectPath(progress) is { } themeRedir)
        {
            return Results.Redirect(themeRedir);
        }

        if (PupilLeerlingProgressRouting.RedirectForEiland(progress) is { } redir)
        {
            return Results.Redirect(redir);
        }

        var def = PupilQuestionSetResolve.ForProgress(registry, progress);
        var groep78 = progress.QuestionSet == PupilQuestionSet.Groep78 && PupilGroep78EntryPaths.HasExplicitJourneyThemeChoice(progress);
        var error = http.Request.Query["error"].ToString() == "save" ? culture["Leerling.Reis.SaveFailed"] : null;
        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        var body = PupilEilandSsrHtml.BuildBody(progress, def, culture, registry, afHtml, EilandSavePath, error, groep78, progress.JourneyThemeKey);
        return Html(http, culture["Leerling.Island.Title"], body, "/leerling/eiland", groep78, progress.JourneyThemeKey, afHtml, progress: progress);
    }

    private static async Task<IResult> PostEilandAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilWebProgressCache progressCache,
        CultureState culture,
        IPupilQuestionSetRegistry registry,
        IAntiforgery af,
        CancellationToken ct)
    {
        if (!http.Request.HasFormContentType || !await af.IsRequestValidAsync(http))
        {
            return Results.Redirect("/leerling/eiland?error=save");
        }

        var form = await http.Request.ReadFormAsync(ct);
        var likes = form["Likes"].ToString().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        var dislikes = form["Dislikes"].ToString().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        foreach (var key in likes)
        {
            dislikes.RemoveAll(d => string.Equals(d, key, StringComparison.OrdinalIgnoreCase));
        }
        try
        {
            var result = await api.SavePupilChipsAsync(new PupilChipsRequest(
                likes, dislikes,
                LikeOtherWord: null,
                DislikeOtherWord: null), ct);
            if (result is null)
            {
                return Results.Redirect("/leerling/eiland?error=save");
            }

            if (PupilCodeId(http) is { } codeId)
            {
                progressCache.Invalidate(codeId);
            }

            var progress = await LoadProgressAsync(http, api, progressCache, ct);
            var def = progress is null ? null : PupilQuestionSetResolve.ForProgress(registry, progress);
            if (def?.PartBreakAfterIsland == true)
            {
                return Results.Redirect("/leerling/eiland?part=1");
            }

            return Results.Redirect("/leerling/reis");
        }
        catch
        {
            return Results.Redirect("/leerling/eiland?error=save");
        }
    }

    private static async Task<IResult> GetVakkenAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IAntiforgery af,
        IPupilQuestionSetRegistry registry,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var outcome = await FetchProgressAsync(http, api, http.RequestServices.GetRequiredService<PupilWebProgressCache>(), ct);
        if (outcome.SessionLost)
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }

        if (TryProgressLoadFailure(outcome, http, culture, "/leerling/vakken", useG78: true, null, af, out var vakkenFail))
        {
            return vakkenFail!;
        }

        var progress = outcome.Value!;

        if (PupilGroep78Navigation.ThemeRedirectPath(progress) is { } themeRedir)
        {
            return Results.Redirect(themeRedir);
        }

        if (PupilLeerlingProgressRouting.RedirectForVakken(progress) is { } redir)
        {
            return Results.Redirect(redir);
        }

        var page = http.Request.Query["page"].ToString() == "2" ? 2 : 1;
        var scores = BuildVakScores(progress, page);
        var groep78 = progress.QuestionSet == PupilQuestionSet.Groep78 && PupilGroep78EntryPaths.HasExplicitJourneyThemeChoice(progress);
        var themeKey = groep78 ? PupilJourneyTheme.NormalizeOrDefault(progress.JourneyThemeKey) : null;
        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        var body = PupilVakkenSsrHtml.BuildBody(progress, culture, page, scores, afHtml, VakkenSavePath, null, groep78, themeKey, registry);
        return Html(http, culture["Leerling.Vakken.Title"], body, "/leerling/vakken", groep78, themeKey, afHtml, progress: progress, hasLobsterCoach: groep78);
    }

    private static async Task<IResult> PostVakkenAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilWebProgressCache progressCache,
        CultureState culture,
        CancellationToken ct)
    {
        if (!http.Request.HasFormContentType)
        {
            return Results.Redirect("/leerling/vakken");
        }

        var form = await http.Request.ReadFormAsync(ct);
        var page = form["Page"].ToString() == "2" ? 2 : 1;
        var keys = PupilVakScores.KeysForPage(page);
        var inputs = new List<PupilVakScoreInput>();
        foreach (var key in keys)
        {
            var leukField = form[$"Leuk.{key}"].ToString();
            var goedField = form[$"Goed.{key}"].ToString();
            if (page == 2
                && key.Equals("handvaardigheid", StringComparison.OrdinalIgnoreCase)
                && (string.IsNullOrEmpty(leukField) || string.IsNullOrEmpty(goedField)))
            {
                leukField = form["Leuk.tekenen"].ToString();
                goedField = form["Goed.tekenen"].ToString();
            }

            if (!int.TryParse(leukField, out var leuk) || !int.TryParse(goedField, out var goed))
            {
                return Results.Redirect($"/leerling/vakken?page={page}&error=save");
            }

            inputs.Add(new PupilVakScoreInput(key, leuk, goed));
        }

        var result = await api.PutPupilVakScoresAsync(inputs, ct);
        if (result is null)
        {
            return Results.Redirect($"/leerling/vakken?page={page}&error=save");
        }

        if (PupilCodeId(http) is { } codeId)
        {
            progressCache.Invalidate(codeId);
        }

        if (page == 1)
        {
            return Results.Redirect("/leerling/vakken?page=2");
        }

        if (result.JourneyCompleted || string.Equals(result.NextStep, "done", StringComparison.OrdinalIgnoreCase))
        {
            return Results.Redirect("/leerling/dit-ben-jij");
        }

        return Results.Redirect("/leerling/reis");
    }

    private static async Task<IResult> GetPuzzelAsync(HttpContext http, JobsyApiClient api, CultureState culture, IPupilQuestionSetRegistry registry, IAntiforgery af, string key, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        if (!PupilPuzzleRoutes.IsBuilt(key))
        {
            var missingAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            return Html(http, culture["Leerling.Puzzle.Title"], """<section class="ll-card"><a class="btn-primary" href="/leerling/reis">Terug</a></section>""", $"/leerling/puzzel/{key}", false, null, missingAf);
        }

        var outcome = await FetchProgressAsync(http, api, http.RequestServices.GetRequiredService<PupilWebProgressCache>(), ct);
        if (outcome.SessionLost)
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }

        var puzzleRoute = $"/leerling/puzzel/{key}";
        if (TryProgressLoadFailure(outcome, http, culture, puzzleRoute, useG78: true, null, af, out var puzzelFail))
        {
            return puzzelFail!;
        }

        var progress = outcome.Value!;

        if (PupilGroep78Navigation.ThemeRedirectPath(progress) is { } themeRedir)
        {
            return Results.Redirect(themeRedir);
        }

        if (PupilLeerlingProgressRouting.RedirectForPuzzle(progress, key) is { } redir)
        {
            return Results.Redirect(redir);
        }

        var groep78 = progress.QuestionSet == PupilQuestionSet.Groep78 && PupilGroep78EntryPaths.HasExplicitJourneyThemeChoice(progress);
        var savePath = $"/leerling/puzzel/{Uri.EscapeDataString(key)}/save";
        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        var puzzleAttempt = 0;
        var puzzlePlaySeed = PupilG78PuzzlePlay.Seed(progress.PupilCodeId, key, puzzleAttempt);
        var body = PupilPuzzelSsrHtml.BuildBody(
            key,
            culture,
            afHtml,
            savePath,
            groep78,
            progress.JourneyThemeKey,
            registry,
            null,
            progress.PupilCodeId,
            progress.QuestionScoringVersion,
            puzzlePlaySeed);
        return Html(http, culture["Leerling.Puzzle.Title"], body, $"/leerling/puzzel/{key}", groep78, progress.JourneyThemeKey, afHtml, progress: progress);
    }

    private static async Task<IResult> PostPuzzelAsync(
        HttpContext http,
        JobsyApiClient api,
        PupilWebProgressCache progressCache,
        string key,
        CancellationToken ct)
    {
        if (!http.Request.HasFormContentType)
        {
            return Results.Redirect($"/leerling/puzzel/{Uri.EscapeDataString(key)}");
        }

        var form = await http.Request.ReadFormAsync(ct);
        var outcome = form["Outcome"].ToString();
        if (string.IsNullOrWhiteSpace(outcome))
        {
            outcome = "skipped";
        }

        var result = await api.SavePupilPuzzleAsync(key, new PupilPuzzleRequest(outcome), ct);
        if (result is null)
        {
            return Results.Redirect($"/leerling/puzzel/{Uri.EscapeDataString(key)}?error=save");
        }

        if (PupilCodeId(http) is { } codeId)
        {
            progressCache.Invalidate(codeId);
        }

        return Results.Redirect(PupilLeerlingProgressRouting.RedirectAfterPuzzle(result)!);
    }
}
