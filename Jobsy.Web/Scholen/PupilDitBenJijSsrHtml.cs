using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Web.Passport;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

public static class PupilDitBenJijSsrHtml
{
    public static string BuildResultLoadError(CultureState culture, bool groep78, string? themeKey)
    {
        if (!groep78)
        {
            return "<section class=\"ll-card\"><p class=\"ll-error\" role=\"alert\">"
                + PupilLeerlingSsrParts.E(culture["Leerling.Reis.ResultBuildFailed"])
                + "</p><a class=\"btn-primary\" href=\"/leerling/dit-ben-jij\">"
                + PupilLeerlingSsrParts.E(culture["Leerling.Reis.RetryResult"])
                + "</a></section>";
        }

        var sb = new StringBuilder();
        sb.Append("""<div class="wrap ll-g78-overlap ll-g78-overlap--below-journey ll-result--g78 ll-result-build-error" data-testid="leerling-dit-ben-jij-error" data-ll-theme=""");
        sb.Append(PupilLeerlingSsrParts.E(themeKey ?? ""));
        sb.Append("""><div class="q-layout">""");
        sb.Append("""<div class="card ll-result-story"><header class="ll-result-head">""");
        sb.Append("<h1 class=\"island-lead rs-h serif\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.Result.Title"])).Append("</h1></header>");
        sb.Append("<p class=\"ll-vt-error ll-result-build-error__text\" role=\"alert\">")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.ResultBuildFailed"]))
            .Append("</p>");
        sb.Append("""<div class="qfoot res-foot"><a class="btn btn-ghost" href="/leerling/reis">""")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.Puzzle.BackReis"])).Append("</a>");
        sb.Append("""<a class="btn btn-main" href="/leerling/dit-ben-jij" data-testid="leerling-result-retry">""")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.RetryResult"])).Append("</a></div></div>");
        var coach = culture["Leerling.G78.Result.Coach"];
        PupilGroep78SsrParts.AppendG78LobsterCoach(sb, culture, coach);
        sb.Append("</div></div>");
        return sb.ToString();
    }

    public static string BuildPending(CultureState culture, bool groep78, string? themeKey)
    {
        if (!groep78)
        {
            return "<section class=\"ll-card\"><p class=\"ll-error\" role=\"alert\">"
                + PupilLeerlingSsrParts.E(culture["Leerling.Reis.ResultPending"])
                + "</p><a class=\"btn-primary\" href=\"/leerling/dit-ben-jij\">Opnieuw</a></section>";
        }

        var sb = new StringBuilder();
        sb.Append("""<div class="wrap ll-g78-overlap ll-g78-overlap--below-journey ll-result--g78 ll-result-pending" data-testid="leerling-dit-ben-jij-pending" data-ll-result-pending-poll="/leerling/dit-ben-jij" data-ll-theme=""");
        sb.Append(PupilLeerlingSsrParts.E(themeKey ?? ""));
        sb.Append("""><div class="q-layout">""");
        sb.Append("""<div class="card ll-result-story"><header class="ll-result-head">""");
        sb.Append("<h1 class=\"island-lead rs-h serif\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.Result.Title"])).Append("</h1></header>");
        sb.Append("<p class=\"ll-result-pending__lead\" role=\"status\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.ResultPending"])).Append("</p>");
        sb.Append("<p class=\"ll-result-pending__hint\" aria-live=\"polite\" data-ll-result-pending-status data-ll-pending-timeout-text=\"")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.ResultPending.Timeout"]))
            .Append("\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.ResultPending.Wait"])).Append("</p>");
        sb.Append("""<div class="qfoot res-foot ll-result-pending__actions"><a class="btn btn-ghost" href="/leerling/wereld">""")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.ResultPending.Overview"])).Append("</a>");
        sb.Append("""<a class="btn btn-main" href="/leerling/dit-ben-jij" data-testid="leerling-result-retry">""")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.Retry"])).Append("</a></div></div>");
        var coach = culture["Leerling.G78.Result.Coach"];
        PupilGroep78SsrParts.AppendG78LobsterCoach(sb, culture, coach);
        sb.Append("</div></div>");
        return sb.ToString();
    }

    public static string BuildBody(
        PupilResultPageDto result,
        CultureState culture,
        bool groep78,
        string? themeKey,
        IPupilQuestionSetRegistry registry,
        bool passportV2,
        string pdfHref,
        PupilProgressStateDto? progress = null)
    {
        if (!groep78)
        {
            return BuildLegacy(result, culture, passportV2, pdfHref);
        }

        var scoringVersion = PupilG78SessionCopy.ResolveScoringVersion(
            progress?.QuestionScoringVersion,
            result.QuestionSet,
            registry,
            progress?.TotalItems ?? result.TotalItems);
        return PupilDitBenJijG78Html.Build(result, culture, themeKey, scoringVersion, passportV2, pdfHref, progress);
    }

    private static string BuildLegacy(PupilResultPageDto result, CultureState culture, bool passportV2, string pdfHref)
    {
        var sb = new StringBuilder();
        sb.Append(PupilLeerlingSsrParts.CoachCue(culture["Leerling.Coach.Story"]));
        sb.Append("""<div class="ll-reis ll-result" data-testid="leerling-dit-ben-jij">""");
        sb.Append("""<section class="ll-card"><p class="ll-question__meta"><span class="ll-pill">""");
        sb.Append(PupilLeerlingSsrParts.E(culture["LeerlingStory.DonePill"])).Append("</span></p><h1>");
        sb.Append(PupilLeerlingSsrParts.E(culture["LeerlingStory.Title"])).Append("</h1>");
        sb.Append(PupilLeerlingSsrParts.SpeakButton(result.Story.Body, "ll-story", culture));
        sb.Append("<p class=\"ll-result__story\">").Append(PupilLeerlingSsrParts.E(result.Story.Body)).Append("</p>");
        sb.Append("<div class=\"ll-tile-grid\">");
        foreach (var tile in result.Story.Tiles)
        {
            sb.Append("<div class=\"ll-tile\"><p class=\"ll-tile__label\">").Append(PupilLeerlingSsrParts.E(tile.KidLabel));
            sb.Append("</p><p class=\"ll-tile__value\">").Append(PupilLeerlingSsrParts.E(tile.Explanation)).Append("</p></div>");
        }

        sb.Append("</div></section><div class=\"ll-result__actions\">");
        if (passportV2)
        {
            sb.Append("""<a class="btn-secondary" href="/leerling/paspoort">""");
            sb.Append(PupilLeerlingSsrParts.E(culture["LeerlingPassport.Page.Title"])).Append("</a>");
        }

        sb.Append("<a class=\"btn-secondary\" href=\"").Append(PupilLeerlingSsrParts.E(pdfHref)).Append("\" data-enhance-nav=\"false\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["LeerlingStory.Pdf"])).Append("</a>");
        sb.Append("""<a class="btn-primary" href="/leerling/droombaan">""");
        sb.Append(PupilLeerlingSsrParts.E(culture["LeerlingStory.CheckDream"])).Append("</a></div></div>");
        return sb.ToString();
    }
}
