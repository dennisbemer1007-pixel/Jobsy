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

        var (bandStem, bandPos) = PupilJourneyTheme.ResultSceneBand(themeKey);
        var sb = new StringBuilder();
        sb.Append("""<section class="ll-g78-scene ll-g78-result-scene" data-testid="leerling-g78-scene">""");
        sb.Append("<section class=\"band ll-g78-world-band ll-g78-result-band\" style=\"");
        PupilWereldPhotoCatalog.AppendCssBackground(sb, bandStem, bandPos);
        sb.Append("\" aria-hidden=\"true\"></section>");
        sb.Append("""<div class="ll-g78-scene__journey ll-g78-result-band__journey">""");
        var scoringVersion = PupilG78SessionCopy.ResolveScoringVersion(
            progress?.QuestionScoringVersion,
            result.QuestionSet,
            registry,
            progress?.TotalItems ?? result.TotalItems);
        var journeyMeta = PupilG78SessionCopy.FormatResultJourneyMeta(
            culture[PupilG78SessionCopy.ResultJourneyMetaKey(scoringVersion)],
            scoringVersion);
        sb.Append(PupilLeerlingSsrParts.Groep78JourneyStrip(
            culture,
            registry,
            themeKey,
            "dit-ben-jij",
            journeyMeta,
            0,
            0,
            sceneMetaIsHtml: true));
        sb.Append("</div></section>");
        sb.Append("""<div class="wrap ll-g78-overlap ll-g78-overlap--below-journey ll-result--g78" data-testid="leerling-dit-ben-jij"><div class="q-layout">""");
        sb.Append("<div class=\"ll-result-main\">");
        sb.Append("""<div class="card ll-result-story"><header class="ll-result-head">""");
        sb.Append("<span class=\"pill-done\">").Append(PupilLeerlingSsrParts.E(culture["LeerlingStory.DonePill"])).Append("</span>");
        sb.Append("<h1 class=\"island-lead rs-h serif\">").Append(PupilLeerlingSsrParts.E(culture["LeerlingStory.Title"])).Append("</h1></header>");
        sb.Append("""<div class="qrow">""");
        sb.Append(PupilGroep78SsrParts.Groep78SpeakRow(
            PupilG78FactStory.ForSpeakAloud(result.Story.Body),
            "ll-story",
            culture,
            "Leerling.G78.Result.ReadStory"));
        sb.Append("</div>");
        AppendG78StoryParagraphs(sb, result.Story.Body);
        AppendG78ResultTiles(sb, result, culture);
        AppendG78GrowthCompetencies(sb, result, culture);
        sb.Append("</div>");
        sb.Append("<div class=\"card ll-result-chips\">");
        if (result.Likes.Count > 0)
        {
            sb.Append("<h2 class=\"rsub\">");
            sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.Result.LikesTitle"])).Append("</h2><div class=\"chips\">");
            foreach (var likeKey in result.Likes)
            {
                var chip = PupilInterestChipCatalog.LikeChips.FirstOrDefault(c => c.Key == likeKey);
                var label = chip is null ? likeKey : culture[chip.LabelKey];
                sb.Append("<span class=\"chip on\">").Append(PupilLeerlingSsrParts.E(label)).Append("</span>");
            }

            sb.Append("</div>");
        }

        sb.Append("<h2 class=\"rsub\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.Result.JobsTitle"])).Append("</h2>");
        sb.Append(PupilGroep78SsrParts.Groep78SpeakRow(string.Join(", ", result.Story.JobIdeas), "ll-jobs", culture, "Leerling.G78.Result.ReadJobs"));
        sb.Append("<div class=\"chips ll-g78-result-jobs\" data-testid=\"ll-g78-result-jobs\">");
        if (result.JobExploreChips is { Count: > 0 } explore)
        {
            foreach (var chip in explore)
            {
                sb.Append("<div class=\"ll-g78-result-job-row\">");
                sb.Append("<span class=\"chip\">").Append(PupilLeerlingSsrParts.E(chip.Label)).Append("</span>");
                if (!string.IsNullOrWhiteSpace(chip.DayEscoId))
                {
                    sb.Append("<span class=\"ll-g78-result-job-day\">");
                    OccupationDayPassportSsr.AppendLeerlingButton(sb, culture, chip.DayEscoId!, chip.Label);
                    sb.Append("</span>");
                }

                sb.Append("</div>");
            }
        }
        else
        {
            foreach (var job in JobChipLabels(result))
            {
                sb.Append("<span class=\"chip\">").Append(PupilLeerlingSsrParts.E(job)).Append("</span>");
            }
        }

        sb.Append("</div><p class=\"note note-teacher\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.Result.TeacherNote"])).Append("</p></div>");
        sb.Append("""<div class="qfoot res-foot">""");
        if (passportV2)
        {
            sb.Append("""<a class="btn btn-ghost" href="/leerling/paspoort">""").Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.Result.Passport"])).Append("</a>");
        }

        sb.Append("<a class=\"btn btn-ghost\" href=\"").Append(PupilLeerlingSsrParts.E(pdfHref)).Append("\" data-enhance-nav=\"false\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["LeerlingStory.Pdf"])).Append("</a>");
        sb.Append("""<a class="btn btn-main" href="/leerling/droombaan">""").Append(PupilLeerlingSsrParts.E(culture["LeerlingStory.CheckDream"]));
        sb.Append(PupilGroep78SsrParts.NextSvg).Append("</a></div></div>");
        var coachAside = culture[PupilG78DitBenJijCoach.CoachCultureKey(result, progress)];
        PupilGroep78SsrParts.AppendG78LobsterCoach(sb, culture, coachAside);
        sb.Append("</div></div>");
        return sb.ToString();
    }

    private static IEnumerable<string> JobChipLabels(PupilResultPageDto result)
    {
        var labels = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var job in result.Story.JobIdeas)
        {
            if (seen.Add(job))
            {
                labels.Add(job);
            }
        }

        foreach (var suggestion in result.JobSuggestions ?? [])
        {
            if (labels.Count >= 5)
            {
                break;
            }

            if (seen.Add(suggestion.Title))
            {
                labels.Add(suggestion.Title);
            }
        }

        foreach (var fallback in PupilGroep78MockHtml.FallbackJobPicks)
        {
            if (labels.Count >= 5)
            {
                break;
            }

            if (seen.Add(fallback.TitleNl))
            {
                labels.Add(fallback.TitleNl);
            }
        }

        return labels.Take(5);
    }

    private static void AppendG78StoryParagraphs(StringBuilder sb, string body)
    {
        foreach (var para in PupilG78FactStory.SplitParagraphs(body))
        {
            sb.Append("<p class=\"story-body\">").Append(PupilLeerlingSsrParts.E(para)).Append("</p>");
        }
    }

    private static void AppendG78GrowthCompetencies(StringBuilder sb, PupilResultPageDto result, CultureState culture)
    {
        var items = result.Story.GrowthCompetencies;
        if (items is null || items.Count == 0)
        {
            return;
        }

        sb.Append("""<section class="ll-g78-grow" data-testid="ll-g78-growth-competencies">""");
        sb.Append("<h2 class=\"ll-g78-grow__title\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.Result.GrowthTitle"])).Append("</h2>");
        sb.Append("<p class=\"ll-g78-grow__foot\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.Result.GrowthFootnote"])).Append("</p>");
        sb.Append("""<ul class="ll-g78-grow-list">""");
        foreach (var item in items)
        {
            var aria = PupilLeerlingSsrParts.E(culture["Leerling.G78.Result.GrowthInfoAria"]);
            sb.Append("""<li class="ll-g78-grow-row">""");
            sb.Append("<span class=\"ll-g78-grow-chip chip\">").Append(PupilLeerlingSsrParts.E(item.Label)).Append("</span>");
            sb.Append("<button type=\"button\" class=\"ll-info-btn ll-g78-grow-info\" data-ll-grow-info=\"1\" aria-label=\"");
            sb.Append(aria).Append("\" aria-expanded=\"false\" aria-controls=\"");
            sb.Append(PupilLeerlingSsrParts.E(item.PanelId)).Append("\">i</button>");
            sb.Append("<div id=\"").Append(PupilLeerlingSsrParts.E(item.PanelId));
            sb.Append("\" class=\"ll-info ll-g78-grow-panel\" role=\"region\" hidden>");
            sb.Append(PupilLeerlingSsrParts.E(item.WhyExplanation));
            sb.Append("</div></li>");
        }

        sb.Append("</ul></section>");
    }

    private static void AppendG78ResultTiles(StringBuilder sb, PupilResultPageDto result, CultureState culture)
    {
        if (result.Story.Tiles.Count == 0)
        {
            return;
        }

        sb.Append("""<div class="rtiles" data-testid="ll-g78-result-tiles">""");
        foreach (var tile in result.Story.Tiles)
        {
            sb.Append(PupilGroep78MockHtml.ResultTile(culture, TileImageStem(tile.ModelKey), tile));
        }

        sb.Append("</div>");
    }

    private static string TileImageStem(string modelKey) => modelKey switch
    {
        "competence" => "koraalrif",
        "riasec" => "schatgrot",
        "values" => "vuurtoren",
        "culture" => "lagune",
        _ => "koraalrif",
    };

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
