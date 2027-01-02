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
    private static async Task<IResult> GetDitBenJijAsync(HttpContext http, JobsyApiClient api, CultureState culture, IPupilQuestionSetRegistry registry, IFeatureFlags features, IAntiforgery af, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        using var response = await api.GetPupilResultResponseAsync(ct);
        if (PupilLoadRetry.IsSessionLost(response.StatusCode))
        {
            return Results.Redirect("/leerling?error=expired");
        }

        var progressCache = http.RequestServices.GetRequiredService<PupilWebProgressCache>();
        PupilProgressStateDto? progress;
        try
        {
            progress = await LoadProgressAsync(http, api, progressCache, ct);
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsSessionLost(ex.StatusCode))
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }

        if (!response.IsSuccessStatusCode)
        {
            var pendingAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            var pendingG78 = Groep78ShellFor(progress);
            var buildFailed = progress?.ResultBuildFailed == true
                              || await IsResultBuildFailedResponseAsync(response, ct);
            var pendingBody = buildFailed
                ? PupilDitBenJijSsrHtml.BuildResultLoadError(
                    culture,
                    pendingG78,
                    progress?.JourneyThemeKey)
                : PupilDitBenJijSsrHtml.BuildPending(
                    culture,
                    pendingG78,
                    progress?.JourneyThemeKey);
            return Html(
                http,
                culture["LeerlingStory.Title"],
                pendingBody,
                "/leerling/dit-ben-jij",
                pendingG78,
                progress?.JourneyThemeKey,
                pendingAf,
                progress: progress,
                hasLobsterCoach: pendingG78);
        }

        var result = await response.Content.ReadFromJsonAsync<PupilResultPageDto>(JobsyApiClient.ApiJson, ct);
        if (result is null)
        {
            var pendingAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            var pendingG78 = Groep78ShellFor(progress);
            var pendingBody = progress?.ResultBuildFailed == true
                ? PupilDitBenJijSsrHtml.BuildResultLoadError(
                    culture,
                    pendingG78,
                    progress?.JourneyThemeKey)
                : PupilDitBenJijSsrHtml.BuildPending(
                    culture,
                    pendingG78,
                    progress?.JourneyThemeKey);
            return Html(
                http,
                culture["LeerlingStory.Title"],
                pendingBody,
                "/leerling/dit-ben-jij",
                pendingG78,
                progress?.JourneyThemeKey,
                pendingAf,
                progress: progress,
                hasLobsterCoach: pendingG78);
        }

        var groep78 = progress?.QuestionSet == PupilQuestionSet.Groep78 && progress is not null && PupilGroep78EntryPaths.HasExplicitJourneyThemeChoice(progress);
        var flag = await features.GetAsync(ct);
        var passportV2 = flag.PupilPassportV2Enabled && result.QuestionSet == PupilQuestionSet.Groep78;
        var pdfHref = PupilStoryPdfLink.Href(null, PupilStoryPdfLink.NormalizeLanguageCode(culture.Language) ?? culture.Language);
        if (groep78 && progress?.Completed == true)
        {
            PupilG78FeedbackGate.SetGateCookie(http.Response);
        }

        var body = PupilDitBenJijSsrHtml.BuildBody(
            result, culture, groep78, progress?.JourneyThemeKey, registry, passportV2, pdfHref, progress);
        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        return Html(http, culture["LeerlingStory.Title"], body, "/leerling/dit-ben-jij", groep78, progress?.JourneyThemeKey, afHtml, progress: progress);
    }

    private static async Task<IResult> GetLeerlingOccupationDayAsync(
        HttpContext http,
        Guid escoId,
        JobsyApiClient api,
        CultureState culture,
        IAntiforgery af,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var id = escoId.ToString("D");
        var jobKey = Jobsy.Core.Careers.OccupationDayEscoResolve.JobKeyFromEscoId(id);
        var progressCache = http.RequestServices.GetRequiredService<PupilWebProgressCache>();
        PupilProgressStateDto? progress;
        try
        {
            progress = await LoadProgressAsync(http, api, progressCache, ct);
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsSessionLost(ex.StatusCode))
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }

        var themeKey = progress?.JourneyThemeKey;
        var jobTitleNl = !string.IsNullOrWhiteSpace(jobKey)
            ? PupilPassportLocalizedCopy.JobTitle(jobKey, "nl")
            : Jobsy.Core.Careers.OccupationCatalog.Shared.Get(id)?.Nl;

        var pageTitle = string.IsNullOrWhiteSpace(jobTitleNl)
            ? culture["Day.Eyebrow"]
            : culture.Format("Day.Title", jobTitleNl);
        var route = $"/leerling/beroep/{id}/dag";
        var registry = http.RequestServices.GetRequiredService<IPupilQuestionSetRegistry>();
        var body = PupilOccupationDaySsrHtml.BuildGroep78(culture, jobKey, jobTitleNl, themeKey, registry);
        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        return Html(http, pageTitle, body, route, useG78: true, themeKey, afHtml, showPause: false, progress);
    }

    private static async Task<IResult> GetPaspoortAsync(HttpContext http, JobsyApiClient api, CultureState culture, IFeatureFlags features, IAntiforgery af, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var progressCache = http.RequestServices.GetRequiredService<PupilWebProgressCache>();
        var progress = await LoadProgressAsync(http, api, progressCache, ct);
        var flag = await features.GetAsync(ct);
        if (flag.PupilPassportV2Enabled
            && progress?.QuestionSet == PupilQuestionSet.Groep78
            && progress.Completed
            && !progress.FeedbackGegeven)
        {
            return Results.Redirect("/leerling/feedback?from=dbj");
        }

        if (!flag.PupilPassportV2Enabled)
        {
            var (disabledShell, disabledTheme) = ResolvePaspoortG78Shell(progress, g78PassportContent: false);
            var disabled = """<div class="ll-reis" data-testid="leerling-paspoort-disabled"><section class="ll-card"><a class="btn-primary" href="/leerling/dit-ben-jij">Terug</a></section></div>""";
            var disabledAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            return Html(http, culture["LeerlingPassport.Page.Title"], disabled, "/leerling/paspoort", disabledShell, disabledTheme, disabledAf);
        }

        var lang = PupilStoryPdfLink.NormalizeLanguageCode(culture.Language) ?? culture.Language;
        var naam = http.Request.Query["naam"].ToString();
        PupilG78PassportWebDto? model;
        try
        {
            model = await api.GetPupilG78PassportAsync(string.IsNullOrWhiteSpace(naam) ? null : naam, lang, ct);
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsSessionLost(ex.StatusCode))
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            var (incompleteShell, incompleteTheme) = ResolvePaspoortG78Shell(progress, g78PassportContent: false);
            var incompleteAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            var incompleteBody =
                """<section class="ll-card" data-testid="leerling-paspoort-incomplete"><p class="ll-muted">"""
                + PupilLeerlingSsrParts.E(culture["LeerlingPassport.NotReady"])
                + """</p><a class="btn-primary" href="/leerling/reis">"""
                + PupilLeerlingSsrParts.E(culture["LeerlingPassport.ContinueJourney"])
                + "</a></section>";
            return Html(http, culture["LeerlingPassport.Page.Title"], incompleteBody, "/leerling/paspoort", incompleteShell, incompleteTheme, incompleteAf);
        }
        catch
        {
            return ProgressLoadFailed(
                http,
                culture,
                culture["Leerling.Reis.Offline"],
                "/leerling/paspoort",
                ResolvePaspoortG78Shell(progress, g78PassportContent: false).UseGroep78Shell,
                ResolvePaspoortG78Shell(progress, g78PassportContent: false).JourneyThemeKey,
                PupilLeerlingSsrParts.AntiforgeryField(af, http));
        }

        if (model is null || !model.Enabled)
        {
            var (emptyShell, emptyTheme) = ResolvePaspoortG78Shell(progress, g78PassportContent: false);
            var emptyAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
            return Html(http, culture["LeerlingPassport.Page.Title"], """<section class="ll-card"><a href="/leerling/dit-ben-jij">Terug</a></section>""", "/leerling/paspoort", emptyShell, emptyTheme, emptyAf);
        }

        var (useG78Shell, themeKey) = ResolvePaspoortG78Shell(progress, g78PassportContent: true);
        var pdfHref = PupilStoryPdfLink.Href(naam, lang);
        var body = PupilPaspoortSsrHtml.BuildPage(culture, model, naam, pdfHref);
        var pasAf = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        return Html(http, culture["LeerlingPassport.Page.Title"], body, "/leerling/paspoort", useG78Shell, themeKey, pasAf);
    }

    /// <summary>G78 passport SSR always uses the journey shell; theme defaults when unset (e.g. legacy progress rows).</summary>
    private static (bool UseGroep78Shell, string? JourneyThemeKey) ResolvePaspoortG78Shell(
        PupilProgressStateDto? progress,
        bool g78PassportContent)
    {
        var groep78Pupil = progress?.QuestionSet == PupilQuestionSet.Groep78;
        if (!groep78Pupil && !g78PassportContent)
        {
            return (false, null);
        }

        return (true, PupilJourneyTheme.NormalizeOrDefault(progress?.JourneyThemeKey));
    }

    private static async Task<IResult> GetVoPaspoortAsync(HttpContext http, JobsyApiClient api, CultureState culture, IAntiforgery af, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        culture.InitializeFromRequest(http);
        var dto = await api.GetPupilVoPassportAsync(ct);
        if (dto?.Enabled != true)
        {
            return Results.Redirect("/leerling/droombaan");
        }

        var model = new PupilVoPaspoortFormModel(
            string.Join(", ", dto.FavoriteSubjects),
            dto.ProfileKey ?? "",
            string.Join(", ", dto.SideJobAvailability),
            dto.TravelModeKey ?? "",
            string.Join("\n", dto.LearningGoals),
            dto.OwnWords ?? "");
        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        var body = PupilVoPaspoortSsrHtml.BuildBody(culture, afHtml, VoPaspoortSavePath, model, null);
        return Html(http, culture["LeerlingPassport.Vo.Form.Title"], body, "/leerling/vo-paspoort", false, null, afHtml);
    }

    private static async Task<IResult> PostVoPaspoortAsync(HttpContext http, JobsyApiClient api, CultureState culture, CancellationToken ct)
    {
        if (!http.Request.HasFormContentType)
        {
            return Results.Redirect("/leerling/vo-paspoort");
        }

        var form = await http.Request.ReadFormAsync(ct);
        var req = new PupilVoPassportSaveRequest(
            SplitCsv(form["Subjects"].ToString()),
            string.IsNullOrWhiteSpace(form["ProfileKey"].ToString()) ? null : form["ProfileKey"].ToString(),
            SplitCsv(form["SideJob"].ToString()),
            string.IsNullOrWhiteSpace(form["TravelKey"].ToString()) ? null : form["TravelKey"].ToString(),
            string.IsNullOrWhiteSpace(form["OwnWords"].ToString()) ? null : form["OwnWords"].ToString(),
            SplitLines(form["LearningGoals"].ToString()));
        var ok = await api.SavePupilVoPassportAsync(req, ct);
        return Results.Redirect(ok is null ? "/leerling/vo-paspoort?error=save" : "/leerling/droombaan");
    }

    private static async Task<bool> IsResultBuildFailedResponseAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.StatusCode is not HttpStatusCode.ServiceUnavailable and not HttpStatusCode.Conflict)
        {
            return false;
        }

        try
        {
            var err = await response.Content.ReadFromJsonAsync<PupilErrorDto>(JobsyApiClient.ApiJson, ct);
            return string.Equals(err?.Error, "result_build_failed", StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    }
}
