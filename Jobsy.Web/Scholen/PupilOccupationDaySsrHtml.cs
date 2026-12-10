using System.Text;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

public static class PupilOccupationDaySsrHtml
{
    public static string BuildGroep78(
        CultureState culture,
        string? jobKey,
        string? jobTitleNl,
        string? journeyThemeKey,
        IPupilQuestionSetRegistry registry)
    {
        var page = PupilG78JobDayB1Catalog.PageTexts;
        var title = string.IsNullOrWhiteSpace(jobTitleNl)
            ? culture["Day.Eyebrow"]
            : culture.Format("Day.Title", jobTitleNl);
        PupilG78JobDayEntry? entry = null;
        var hasStory = !string.IsNullOrWhiteSpace(jobKey)
                       && PupilG78JobDayB1Catalog.TryGet(jobKey, out entry);

        var (bandStem, bandPos) = PupilJourneyTheme.ResultSceneBand(journeyThemeKey);
        var sb = new StringBuilder();
        sb.Append("<section class=\"band jb ll-g78-dream-band\" style=\"");
        PupilWereldPhotoCatalog.AppendCssBackground(sb, bandStem, bandPos);
        sb.Append(";min-height:360px\">");
        sb.Append("""<div class="wrap ll-g78-dream-band__journey">""");
        sb.Append(PupilLeerlingSsrParts.Groep78JourneyStrip(
            culture,
            registry,
            journeyThemeKey,
            "dit-ben-jij",
            culture["Leerling.G78.Dream.JourneyMeta"],
            0,
            0,
            sceneMetaIsHtml: true));
        sb.Append("</div></section>");
        sb.Append("""<div class="wrap ll-g78-overlap ll-g78-overlap--below-journey ll-g78-dream-wrap" data-testid="leerling-occupation-day-page"><div class="q-layout">""");
        sb.Append("""<section class="card ll-dream-ssr card-deco" aria-labelledby="day-title">""");
        sb.Append("""<h1 id="day-title" class="island-lead">""").Append(PupilLeerlingSsrParts.E(title)).Append("</h1>");

        if (hasStory && entry is not null)
        {
            var alt = string.IsNullOrWhiteSpace(jobTitleNl) ? title : jobTitleNl;
            if (PupilGroep78MockHtml.OccupationDayJobPhotoHtml(jobKey, journeyThemeKey, alt) is { } photoHtml)
            {
                sb.Append(photoHtml);
            }

            sb.Append("<p class=\"ll-g78-day-intro\">").Append(PupilLeerlingSsrParts.E(page.Intro)).Append("</p>");
            sb.Append("""<section class="ll-g78-day-section" aria-labelledby="day-tasks-title">""");
            sb.Append("""<h2 id="day-tasks-title" class="jpick-explore-title">""")
                .Append(PupilLeerlingSsrParts.E(page.KopWatJeVaakDoet)).Append("</h2><ul class=\"ll-g78-day-bullets\">");
            foreach (var line in entry.WatJeVaakDoet)
            {
                sb.Append("<li>").Append(PupilLeerlingSsrParts.E(line)).Append("</li>");
            }

            sb.Append("</ul></section>");
            sb.Append("""<section class="ll-g78-day-section" aria-labelledby="day-timeline-title">""");
            sb.Append("""<h2 id="day-timeline-title" class="jpick-explore-title">""")
                .Append(PupilLeerlingSsrParts.E(page.KopDag)).Append("</h2>");
            sb.Append("""<ol class="ll-g78-day-timeline">""");
            foreach (var slot in entry.Dag)
            {
                sb.Append("<li class=\"ll-g78-day-slot\">");
                sb.Append("<time class=\"ll-g78-day-time\" datetime=\"")
                    .Append(PupilLeerlingSsrParts.E(slot.Tijd))
                    .Append("\">")
                    .Append(PupilLeerlingSsrParts.E(slot.Tijd))
                    .Append("</time>");
                sb.Append("<p class=\"ll-g78-day-slot-text\">").Append(PupilLeerlingSsrParts.E(slot.Tekst)).Append("</p>");
                sb.Append("</li>");
            }

            sb.Append("</ol></section>");
        }
        else
        {
            sb.Append("<p class=\"ll-g78-day-missing\">").Append(PupilLeerlingSsrParts.E(page.GeenVerhaal)).Append("</p>");
        }

        sb.Append("""<div class="qfoot"><a class="btn btn-ghost" href="/leerling/droombaan" data-testid="leerling-occupation-day-back">""")
            .Append(PupilGroep78SsrParts.BackSvg).Append(PupilLeerlingSsrParts.E(page.Terug)).Append("</a></div></section>");
        sb.Append(PupilGroep78SsrParts.Groep78CoachAside(
            culture,
            page.Kreeft,
            page.Kreeft,
            "ll-dream-coach",
            lobsterImage: "kreeft-kijker.png"));
        sb.Append("</div></div>");
        return sb.ToString();
    }
}
