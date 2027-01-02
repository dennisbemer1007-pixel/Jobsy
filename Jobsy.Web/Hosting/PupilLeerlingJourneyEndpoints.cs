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
    /// <summary>Localization key for expired pupil session copy on <c>/leerling?error=expired</c>.</summary>
    public const string SessionLostLocalizationKey = "Leerling.Session.Lost";

    public const string WereldSavePath = "/leerling/wereld/save";
    public const string ReisAnswerPath = "/leerling/reis/answer";
    public const string G78V3ReviewOfferPath = "/leerling/reis/g78v3-review";
    public const string EilandSavePath = "/leerling/eiland/save";
    public const string VakkenSavePath = "/leerling/vakken/save";
    public const string VoPaspoortSavePath = "/leerling/vo-paspoort/save";
    public const string MboIntroPath = "/leerling/mbo-hbo/uitleg/start";

    public static IEndpointRouteBuilder MapPupilLeerlingJourneyEndpoints(this IEndpointRouteBuilder app)
    {
        var pupil = new AuthorizeAttribute { Policy = JobsyPolicies.PupilSession };

        app.MapGet("/leerling/verder", GetVerderAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/start", GetStartAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/stop", GetStopAsync).AllowAnonymous();
        app.MapGet("/leerling/wereld", GetWereldAsync).RequireAuthorization(pupil);
        app.MapPost(WereldSavePath, PostWereldAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/reis", GetReisAsync).RequireAuthorization(pupil);
        app.MapPost(ReisAnswerPath, PostReisAnswerAsync).RequireAuthorization(pupil);
        app.MapPost(G78V3ReviewOfferPath, PostG78V3ReviewOfferAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/eiland", GetEilandAsync).RequireAuthorization(pupil);
        app.MapPost(EilandSavePath, PostEilandAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/vakken", GetVakkenAsync).RequireAuthorization(pupil);
        app.MapPost(VakkenSavePath, PostVakkenAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/puzzel/{key}", GetPuzzelAsync).RequireAuthorization(pupil);
        app.MapPost("/leerling/puzzel/{key}/save", PostPuzzelAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/dit-ben-jij", GetDitBenJijAsync).RequireAuthorization(pupil);
        app.MapGet(FeedbackPath, GetFeedbackAsync).RequireAuthorization(pupil);
        app.MapPost(FeedbackPath, PostFeedbackAsync).RequireAuthorization(pupil);
        app.MapPost(FeedbackSkipPath, PostFeedbackSkipAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/paspoort", GetPaspoortAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/beroep/{escoId:guid}/dag", GetLeerlingOccupationDayAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/vo-paspoort", GetVoPaspoortAsync).RequireAuthorization(pupil);
        app.MapPost(VoPaspoortSavePath, PostVoPaspoortAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/mbo-hbo/uitleg", GetMboUitlegAsync).RequireAuthorization(pupil);
        app.MapPost(MboIntroPath, PostMboIntroAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/mbo-hbo/overzicht", GetMboOverzichtAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/mbo-hbo/test/{blockKey}", GetMboTestAsync).RequireAuthorization(pupil);
        app.MapPost("/leerling/mbo-hbo/test/{blockKey}/answer", PostMboTestAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/mbo-hbo/uitkomst/{blockKey}", GetMboUitkomstAsync).RequireAuthorization(pupil);
        app.MapGet("/leerling/mbo-hbo/paspoort", GetMboPaspoortAsync).RequireAuthorization(pupil);
        return app;
    }

    private static IResult Html(
        HttpContext http,
        string title,
        string body,
        string route,
        bool useG78,
        string? themeKey,
        string pauseAntiforgeryHtml,
        bool showPause = true,
        PupilProgressStateDto? progress = null,
        bool hasLobsterCoach = false)
    {
        string pauseHtml = "";
        if (showPause)
        {
            var pauseFields = PupilGroep78JourneySnapshot.PauseFormFields(progress);
            pauseHtml = PupilLeerlingSsrFrame.PauseForm(
                pauseAntiforgeryHtml,
                "Pauze",
                groep78: useG78,
                journeyThemeKey: themeKey,
                journeyNodeKey: pauseFields?.NodeKey,
                answeredCount: pauseFields?.Answered,
                totalItems: pauseFields?.Total,
                journeyCompleted: pauseFields?.Completed ?? false);
        }

        var doc = PupilLeerlingSsrFrame.RenderDocument(new PupilLeerlingSsrDocumentOptions
        {
            PageTitle = title,
            BodyHtml = body,
            Pupil = http.User,
            RoutePath = route,
            UseGroep78Shell = useG78,
            JourneyThemeKey = themeKey,
            ShowPause = showPause,
            PauseFormHtml = pauseHtml,
            HasLobsterCoach = hasLobsterCoach,
        });
        return Results.Content(doc, "text/html; charset=utf-8");
    }

    private static async Task<(string? School, string? ClassLabel)> MboShellLabelsAsync(
        JobsyApiClient api,
        PupilMboHboOverviewDto? overview,
        CancellationToken ct)
    {
        var school = overview?.SchoolName;
        var classLabel = overview?.ClassLabel;
        if (!string.IsNullOrWhiteSpace(school))
        {
            return (school, classLabel);
        }

        try
        {
            var passport = await api.GetMboHboPassportAsync(ct);
            if (passport is null)
            {
                return (school, classLabel);
            }

            school = string.IsNullOrWhiteSpace(passport.SchoolName) ? school : passport.SchoolName;
            classLabel ??= passport.ClassLabel;
        }
        catch (HttpRequestException)
        {
            // claims fallback in shell
        }

        return (school, classLabel);
    }

    private static IResult MboHtml(
        HttpContext http,
        string title,
        string body,
        string route,
        string? schoolLabel = null,
        string? classLabel = null)
    {
        var culture = http.RequestServices.GetRequiredService<CultureState>();
        var doc = PupilLeerlingSsrFrame.RenderDocument(new PupilLeerlingSsrDocumentOptions
        {
            PageTitle = title,
            BodyHtml = body,
            Pupil = http.User,
            RoutePath = route,
            UseMboHboShell = true,
            ShowPause = false,
            Culture = culture,
            MboSchoolLabel = schoolLabel,
            MboClassLabel = classLabel,
        });
        return Results.Content(doc, "text/html; charset=utf-8");
    }

    private static bool TryProgressLoadFailure(
        PupilLoadOutcome<PupilProgressStateDto> outcome,
        HttpContext http,
        CultureState culture,
        string route,
        bool useG78,
        string? themeKey,
        IAntiforgery af,
        out IResult? failure)
    {
        failure = null;
        if (outcome.IsRateLimited)
        {
            failure = ProgressLoadFailed(
                http,
                culture,
                culture["Leerling.Reis.RateLimited"],
                route,
                useG78,
                themeKey,
                PupilLeerlingSsrParts.AntiforgeryField(af, http),
                rateLimited: true);
            return true;
        }

        if (outcome.IsOffline || outcome.Value is null)
        {
            failure = ProgressLoadFailed(
                http,
                culture,
                culture["Leerling.Reis.Offline"],
                route,
                useG78,
                themeKey,
                PupilLeerlingSsrParts.AntiforgeryField(af, http));
            return true;
        }

        return false;
    }

    private static IResult ProgressLoadFailed(
        HttpContext http,
        CultureState culture,
        string message,
        string route,
        bool useG78,
        string? themeKey,
        string pauseAntiforgeryHtml,
        bool rateLimited = false)
    {
        var button = rateLimited
            ? culture["Leerling.Reis.Retry"]
            : culture["Common.Error.TryAgain"];
        var body = $"""
            <section class="ll-card" data-testid="leerling-load-retry">
            <p class="ll-error" role="alert">{PupilLeerlingSsrParts.E(message)}</p>
            <a class="btn-primary" href="{PupilLeerlingSsrParts.E(route)}">{PupilLeerlingSsrParts.E(button)}</a>
            </section>
            """;
        return Html(http, culture["Leerling.Reis.Title"], body, route, useG78, themeKey, pauseAntiforgeryHtml, progress: null);
    }

    private static Guid? PupilCodeId(HttpContext http)
    {
        var raw = http.User.FindFirst(PupilClaimTypes.PupilCodeId)?.Value;
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    private static IReadOnlyList<string> SplitCsv(string raw)
        => raw.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    private static IReadOnlyList<string> SplitLines(string raw)
        => raw.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
}
