using System.Globalization;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

public static class PupilWereldSsrHtml
{
    private sealed record WorldCard(string Key, string ImageStem, string BgPos, string TitleKey, string DescKey, string Accent);

    private static readonly WorldCard[] Cards =
    [
        new(PupilJourneyTheme.ZeeExpeditie, "haven", "center 45%", "Leerling.Wereld.Zee.Title", "Leerling.Wereld.Zee.Desc", "#10284a"),
        new(PupilJourneyTheme.Eilandtuin, "tuin-baai", "center 60%", "Leerling.Wereld.Tuin.Title", "Leerling.Wereld.Tuin.Desc", "#3a2230"),
        new(PupilJourneyTheme.Sterrenkust, "sterren-kaart", "center 30%", "Leerling.Wereld.Ster.Title", "Leerling.Wereld.Ster.Desc", "#141c36"),
    ];

    private const string LockSvg =
        """<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="4" y="11" width="16" height="10" rx="2"/><path d="M8 11V7a4 4 0 018 0v4"/></svg>""";

    public static string BuildBody(
        CultureState culture,
        string antiforgeryHtml,
        string? savedTheme,
        string savePath,
        IPupilQuestionSetRegistry registry,
        PupilProgressStateDto progress)
    {
        var (totalQuestions, perPart, durationKey) = PupilG78WelcomeCopy.Metrics(registry, progress);
        var duration = PupilG78WelcomeCopy.WelcomeDurationPhrase(culture, durationKey);
        return BuildBodyCore(culture, antiforgeryHtml, savedTheme, savePath, totalQuestions, perPart, duration);
    }

    public static string BuildBody(
        CultureState culture,
        string antiforgeryHtml,
        string? savedTheme,
        string savePath,
        IPupilQuestionSetRegistry registry,
        string? questionScoringVersion)
    {
        var (totalQuestions, perPart, durationKey) = PupilG78WelcomeCopy.Metrics(registry, questionScoringVersion);
        var duration = PupilG78WelcomeCopy.WelcomeDurationPhrase(culture, durationKey);
        return BuildBodyCore(culture, antiforgeryHtml, savedTheme, savePath, totalQuestions, perPart, duration);
    }

    private static string BuildBodyCore(
        CultureState culture,
        string antiforgeryHtml,
        string? savedTheme,
        string savePath,
        int totalQuestions,
        int perPart,
        string duration)
    {
        var partsSub = string.Format(CultureInfo.InvariantCulture, culture["Leerling.Welkom.Parts.Sub"], totalQuestions);
        var nickPrivacyBlock = PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Hint"])
            + " "
            + PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Privacy"]);

        var sb = new StringBuilder();
        sb.Append("""<section class="band kz" aria-hidden="true"></section>""");
        sb.Append("""<main class="wrap kz-overlap" data-wk-root><div class="card kz-card">""");
        sb.Append("<h1 class=\"wk-h serif\" data-wk-title data-title-anon=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Title.Anon"]));
        sb.Append("\" data-title-named=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Title.Named"]));
        sb.Append("\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Title.Anon"]));
        sb.Append("</h1><p class=\"wk-lead\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Lead"]));
        sb.Append("</p>");

        AppendNicknameEdit(sb, culture, nickPrivacyBlock);
        AppendNicknameSet(sb, culture);

        AppendWhySection(sb, culture);
        AppendPartsSection(sb, culture, partsSub, perPart, duration);

        sb.Append("<section class=\"wk-sec\" aria-labelledby=\"wkWorld\"><h2 id=\"wkWorld\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Wereld.Title"]));
        sb.Append("</h2><p class=\"wk-sub\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Wereld.Lead"]));
        sb.Append("</p>");
        AppendWorldCards(sb, culture, antiforgeryHtml, savedTheme, savePath);
        sb.Append("</section></div></main>");
        sb.Append(PupilG78LobsterCoachSsr.Render(culture));
        return sb.ToString();
    }

    private static void AppendNicknameEdit(StringBuilder sb, CultureState culture, string nickPrivacyBlock)
    {
        sb.Append("<div class=\"wk-nick\" data-wk-nick-edit hidden data-error-empty=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Error.Empty"]));
        sb.Append("\" data-error-chars=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Error.Chars"]));
        sb.Append("\" data-error-toolong=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Error.TooLong"]));
        sb.Append("\" data-error-storage=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Error.Storage"]));
        sb.Append("\" role=\"group\" aria-labelledby=\"wkNickLabel\">");
        sb.Append("<label class=\"wk-nick__label\" id=\"wkNickLabel\" for=\"wkNickInput\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Label"]));
        sb.Append("</label><span class=\"wk-nick__opt\" id=\"wkNickOpt\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Optional"]));
        sb.Append("</span><div class=\"wk-nick__row\">");
        sb.Append("<input class=\"wk-nick__input\" id=\"wkNickInput\" data-wk-nick-input type=\"text\" maxlength=\"20\" autocomplete=\"off\" autocapitalize=\"words\" spellcheck=\"false\" enterkeyhint=\"done\" placeholder=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Placeholder"]));
        sb.Append("\" aria-describedby=\"wkNickOpt wkNickError wkNickPrivacy\" />");
        sb.Append("<button type=\"button\" class=\"btn btn-main wk-nick__save\" data-wk-nick-save>");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Save"]));
        sb.Append("</button></div>");
        sb.Append("<p class=\"wk-nick__error\" id=\"wkNickError\" data-wk-nick-error role=\"alert\" hidden></p>");
        sb.Append("<p class=\"wk-nick__privacy\" id=\"wkNickPrivacy\">");
        sb.Append(LockSvg);
        sb.Append("<span>");
        sb.Append(nickPrivacyBlock);
        sb.Append("</span></p></div>");
    }

    private static void AppendNicknameSet(StringBuilder sb, CultureState culture)
    {
        sb.Append("<div class=\"wk-nick wk-nick--set\" data-wk-nick-set hidden><p class=\"wk-nick__text\">");
        sb.Append(LockSvg);
        sb.Append("<span>");
        var nickSetParts = culture["Leerling.Welkom.Nick.Set"].Split("{0}", 2);
        sb.Append(PupilLeerlingSsrParts.E(nickSetParts[0]));
        sb.Append("<b data-wk-nick-name></b>");
        if (nickSetParts.Length > 1)
        {
            sb.Append(PupilLeerlingSsrParts.E(nickSetParts[1]));
        }

        sb.Append("</span></p><span class=\"wk-nick__links\"><button type=\"button\" class=\"wk-nick__link\" data-wk-nick-change>");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Change"]));
        sb.Append("</button><button type=\"button\" class=\"wk-nick__link\" data-wk-nick-clear>");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Nick.Clear"]));
        sb.Append("</button></span></div>");
    }

    private static void AppendWhySection(StringBuilder sb, CultureState culture)
    {
        sb.Append("<section class=\"wk-sec\" aria-labelledby=\"wkWhy\"><h2 id=\"wkWhy\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Why.Title"]));
        sb.Append("</h2><p class=\"wk-sub\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Why.Sub"]));
        sb.Append("</p><ul class=\"wk-why\">");
        for (var i = 1; i <= 4; i++)
        {
            sb.Append("<li>");
            sb.Append(WhyIcon(i));
            sb.Append("<span>");
            sb.Append(PupilLeerlingSsrParts.E(culture[$"Leerling.Welkom.Why.{i}"]));
            sb.Append("</span></li>");
        }

        sb.Append("</ul></section>");
    }

    private static void AppendPartsSection(
        StringBuilder sb,
        CultureState culture,
        string partsSub,
        int perPart,
        string duration)
    {
        sb.Append("<section class=\"wk-sec\" aria-labelledby=\"wkParts\"><h2 id=\"wkParts\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Parts.Title"]));
        sb.Append("</h2><p class=\"wk-sub\">");
        sb.Append(PupilLeerlingSsrParts.E(partsSub));
        sb.Append("</p><ol class=\"wk-parts\">");
        for (var i = 1; i <= 4; i++)
        {
            var label = string.Format(CultureInfo.InvariantCulture, culture["Leerling.Welkom.Part.Label"], i);
            sb.Append("<li class=\"wk-part\"><span class=\"wk-part__n\"><i>");
            sb.Append(i.ToString(CultureInfo.InvariantCulture));
            sb.Append("</i>");
            sb.Append(PupilLeerlingSsrParts.E(label));
            sb.Append("</span><h3>");
            sb.Append(PupilLeerlingSsrParts.E(culture[$"Leerling.Welkom.Part.{i}.Title"]));
            sb.Append("</h3><p>");
            sb.Append(PupilLeerlingSsrParts.E(culture[$"Leerling.Welkom.Part.{i}.Body"]));
            sb.Append("</p><small>");
            sb.Append(PupilLeerlingSsrParts.E(
                string.Format(CultureInfo.InvariantCulture, culture["Leerling.Welkom.Part.Count"], perPart)));
            sb.Append("</small></li>");
        }

        sb.Append("</ol><ul class=\"wk-extra\">");
        sb.Append("<li>");
        sb.Append(ExtraStarSvg);
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Extra.Puzzles"]));
        sb.Append("</li><li>");
        sb.Append(ExtraHeartSvg);
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Extra.Island"]));
        sb.Append("</li><li>");
        sb.Append(ExtraClockSvg);
        sb.Append(PupilLeerlingSsrParts.E(
            string.Format(CultureInfo.InvariantCulture, culture["Leerling.Welkom.Extra.Duration"], duration)));
        sb.Append("</li><li>");
        sb.Append(PupilGroep78SsrParts.CheckSvg);
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Welkom.Extra.Stop"]));
        sb.Append("</li></ul></section>");
    }

    private static void AppendWorldCards(
        StringBuilder sb,
        CultureState culture,
        string antiforgeryHtml,
        string? savedTheme,
        string savePath)
    {
        sb.Append("<div class=\"worlds\" role=\"group\" aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Wereld.Heading"]));
        sb.Append("\">");
        foreach (var card in Cards)
        {
            var selected = string.Equals(savedTheme, card.Key, StringComparison.OrdinalIgnoreCase);
            sb.Append("<form method=\"post\" action=\"").Append(PupilLeerlingSsrParts.E(savePath)).Append("\">");
            sb.Append(antiforgeryHtml);
            sb.Append("<input type=\"hidden\" name=\"ThemeKey\" value=\"").Append(PupilLeerlingSsrParts.E(card.Key)).Append("\" />");
            sb.Append("<button type=\"submit\" class=\"wcard");
            if (selected)
            {
                sb.Append(" sel");
            }

            sb.Append("\" data-testid=\"ll-wereld-").Append(PupilLeerlingSsrParts.E(card.Key)).Append("\">");
            sb.Append("<div class=\"wimg\" style=\"background-image:image-set(url('/leerling/werelden/img/").Append(card.ImageStem);
            sb.Append("-390w.jpg') 1x);background-position:").Append(card.BgPos).Append("\">");
            if (selected)
            {
                sb.Append("<span class=\"pick\">Gekozen</span>");
            }

            sb.Append("</div>");
            sb.Append("<div class=\"wbody\"><h3 class=\"serif\">").Append(PupilLeerlingSsrParts.E(culture[card.TitleKey]));
            sb.Append("</h3><p>").Append(PupilLeerlingSsrParts.E(culture[card.DescKey])).Append("</p>");
            sb.Append("""<div class="wgo"><span>""").Append(PupilLeerlingSsrParts.E(culture["Leerling.Wereld.ChooseGo"]));
            sb.Append("</span><i style=\"background:").Append(card.Accent).Append("\">").Append(PupilGroep78SsrParts.NextSvg).Append("</i></div></div></button></form>");
        }

        sb.Append("</div><div class=\"same\">").Append(PupilGroep78SsrParts.CheckSvg);
        sb.Append("<div><b>").Append(PupilLeerlingSsrParts.E(culture["Leerling.Wereld.SameBold"])).Append("</b> ");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Wereld.SameRest"])).Append("</div></div>");
    }

    private static string WhyIcon(int index) => index switch
    {
        1 => """<span class="wk-ic"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="8" r="4"/><path d="M4 21c0-4 4-6 8-6s8 2 8 6"/></svg></span>""",
        2 => """<span class="wk-ic"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linejoin="round"><path d="M12 3l2.6 5.6 6 .7-4.5 4.1 1.2 6L12 16.6 6.7 19.4l1.2-6L3.4 9.3l6-.7z"/></svg></span>""",
        3 => """<span class="wk-ic"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 21c0-6 4-6 4-11a3 3 0 016 0c0 5 4 5 4 11"/><path d="M12 3v2"/></svg></span>""",
        _ => """<span class="wk-ic"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20.8 4.6a5.5 5.5 0 00-7.8 0L12 5.7l-1-1.1a5.5 5.5 0 00-7.8 7.8l1 1.1L12 21l7.8-7.5 1-1.1a5.5 5.5 0 000-7.8z"/></svg></span>""",
    };

    private const string ExtraStarSvg =
        """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linejoin="round"><path d="M12 3l2.6 5.6 6 .7-4.5 4.1 1.2 6L12 16.6 6.7 19.4l1.2-6L3.4 9.3l6-.7z"/></svg>""";

    private const string ExtraHeartSvg =
        """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20.8 4.6a5.5 5.5 0 00-7.8 0L12 5.7l-1-1.1a5.5 5.5 0 00-7.8 7.8l1 1.1L12 21l7.8-7.5 1-1.1a5.5 5.5 0 000-7.8z"/></svg>""";

    private const string ExtraClockSvg =
        """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/></svg>""";
}
