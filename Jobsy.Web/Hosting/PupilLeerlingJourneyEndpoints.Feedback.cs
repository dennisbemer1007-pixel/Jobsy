using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;

namespace Jobsy.Web.Hosting;

public static partial class PupilLeerlingJourneyEndpoints
{
    public const string FeedbackPath = "/leerling/feedback";
    public const string FeedbackSkipPath = "/leerling/feedback/overslaan";

    private static async Task<IResult> GetFeedbackAsync(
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
        PupilProgressStateDto? progress;
        try
        {
            progress = await LoadProgressAsync(http, api, progressCache, ct);
        }
        catch (HttpRequestException ex) when (PupilLoadRetry.IsSessionLost(ex.StatusCode))
        {
            return await PupilSessionRecovery.RedirectToCodeLoginAsync(http);
        }

        if (progress is null || progress.QuestionSet != PupilQuestionSet.Groep78 || !progress.Completed)
        {
            return Results.Redirect("/leerling/dit-ben-jij");
        }

        if (progress.FeedbackGegeven)
        {
            return Results.Redirect("/leerling/paspoort");
        }

        var fromDbj = string.Equals(http.Request.Query["from"], PupilG78FeedbackGate.FromDitBenJijQuery, StringComparison.OrdinalIgnoreCase);
        if (!fromDbj && !PupilG78FeedbackGate.HasGate(http.Request))
        {
            return Results.Redirect("/leerling/dit-ben-jij");
        }

        PupilG78FeedbackGate.SetGateCookie(http.Response);

        var form = await api.GetPupilG78FeedbackFormAsync(ct);
        if (form is null || !form.ShowForm)
        {
            return Results.Redirect("/leerling/dit-ben-jij");
        }

        var saveError = http.Request.Query["error"].ToString() switch
        {
            "save" => "Dat lukte niet. Probeer het nog een keer of kies Overslaan.",
            "tip" => "Je tip is te lang.",
            _ => null,
        };

        var afHtml = PupilLeerlingSsrParts.AntiforgeryField(af, http);
        var body = PupilG78FeedbackSsrHtml.BuildPage(culture, form, afHtml, registry, saveError);
        return Html(
            http,
            "Wat vind jij van Lobsy?",
            body,
            FeedbackPath,
            true,
            progress.JourneyThemeKey,
            afHtml,
            progress: progress,
            hasLobsterCoach: true);
    }

    private static async Task<IResult> PostFeedbackAsync(HttpContext http, JobsyApiClient api, IAntiforgery af, CancellationToken ct)
    {
        await af.ValidateRequestAsync(http);
        if (!http.Request.HasFormContentType)
        {
            return Results.Redirect(FeedbackPath);
        }

        var form = await http.Request.ReadFormAsync(ct);
        var parts = new List<PupilG78FeedbackPartSubmitDto>();
        foreach (var key in PupilG78FeedbackConstants.PartKeysInOrder)
        {
            var fun = form[$"part-{key}"].ToString();
            var hard = form[$"hard-{key}"].ToString();
            if (string.IsNullOrWhiteSpace(fun) && string.IsNullOrWhiteSpace(hard))
            {
                continue;
            }

            parts.Add(new PupilG78FeedbackPartSubmitDto(
                key,
                string.IsNullOrWhiteSpace(fun) ? null : fun.Trim(),
                !string.IsNullOrWhiteSpace(hard)));
        }

        int? overall = int.TryParse(form["overallFun"], out var o) ? o : null;
        var length = form["length"].ToString();
        var recognition = form["recognition"].ToString();
        var tip = form["tip"].ToString();
        if (tip.Length > PupilG78FeedbackConstants.MaxTipLength)
        {
            return Results.Redirect(FeedbackPath + "?error=tip");
        }

        var req = new PupilG78FeedbackSubmitRequest(
            overall,
            string.IsNullOrWhiteSpace(length) ? null : length,
            string.IsNullOrWhiteSpace(recognition) ? null : recognition,
            parts,
            string.IsNullOrWhiteSpace(tip) ? null : tip);

        var response = await api.SubmitPupilG78FeedbackAsync(req, ct);
        if (response is null)
        {
            return Results.Redirect(FeedbackPath + "?error=save");
        }

        return Results.Redirect("/leerling/paspoort");
    }

    private static async Task<IResult> PostFeedbackSkipAsync(HttpContext http, JobsyApiClient api, IAntiforgery af, CancellationToken ct)
    {
        await af.ValidateRequestAsync(http);
        var response = await api.SkipPupilG78FeedbackAsync(ct);
        if (response is null)
        {
            return Results.Redirect(FeedbackPath + "?error=save");
        }

        return Results.Redirect("/leerling/paspoort");
    }
}
