using System.Globalization;
using System.Text;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>Mockup-aligned HTML fragments for groep 7/8 SSR pages.</summary>
public static class PupilGroep78SsrParts
{
    internal const string SpeakSvg = PupilLeerlingSsrParts.SpeakLineSvg;

    internal const string BackSvg =
        """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M15 18l-6-6 6-6"/></svg>""";

    internal const string NextSvg =
        """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M5 12h14M13 6l6 6-6 6"/></svg>""";

    internal const string CheckSvg =
        """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="10"/><path d="M7 12.5l3.5 3.5L17 9"/></svg>""";

    public static string ThemeHeaderSmall(CultureState culture, string? themeKey)
    {
        themeKey = PupilJourneyTheme.NormalizeOrDefault(themeKey);
        var key = themeKey switch
        {
            PupilJourneyTheme.Eilandtuin => "Leerling.G78.ThemeShort.Tuin",
            PupilJourneyTheme.Sterrenkust => "Leerling.G78.ThemeShort.Ster",
            _ => "Leerling.G78.ThemeShort.Zee",
        };
        return culture[key];
    }

    public static string Groep78SpeakButton(string text, string speechKey, CultureState culture, bool active = false)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return "";
        }

        var cls = active ? "read-aloud speak on" : "read-aloud speak";
        return $"""
            <button type="button" class="{cls}" data-read-aloud-text="{PupilLeerlingSsrParts.E(text)}" data-speech-key="{PupilLeerlingSsrParts.E(speechKey)}" aria-pressed="false" aria-label="{PupilLeerlingSsrParts.E(culture["ReadAloud.PlayAria"])}" title="{PupilLeerlingSsrParts.E(culture["ReadAloud.Play"])}" data-read-aloud-play-aria="{PupilLeerlingSsrParts.E(culture["ReadAloud.PlayAria"])}" data-read-aloud-stop-aria="{PupilLeerlingSsrParts.E(culture["ReadAloud.StopAria"])}" data-read-aloud-unsupported="{PupilLeerlingSsrParts.E(culture["ReadAloud.Unsupported"])}">{SpeakSvg}</button>
            """;
    }

    public static string Groep78SpeakRow(string text, string speechKey, CultureState culture, string labelKey)
        => $"""
            <div class="qrow" data-testid="ll-g78-speak-row">{Groep78SpeakButton(text, speechKey, culture)}<span class="speak-label">{PupilLeerlingSsrParts.E(culture[labelKey])}</span></div>
            """;

    public static void AppendG78LobsterCoach(StringBuilder sb, CultureState culture, string line)
        => sb.Append(PupilG78LobsterCoachSsr.RenderJourney(culture, line));

    public static string Groep78CoachImagineBubble(string imagineLead, string imagineBody)
    {
        var sb = new StringBuilder();
        sb.Append("""<p class="ll-g78-coach-imagine" data-testid="ll-g78-coach-imagine">""");
        sb.Append("<strong class=\"ll-g78-coach-imagine__lead\">").Append(PupilLeerlingSsrParts.E(imagineLead)).Append("</strong> ");
        sb.Append("<span class=\"ll-g78-coach-imagine__body\">").Append(PupilLeerlingSsrParts.E(imagineBody)).Append("</span>");
        sb.Append("</p>");
        return sb.ToString();
    }

    public static string Groep78CoachAside(
        CultureState culture,
        string bubbleText,
        string speakText,
        string speechKey,
        string lobsterImage = "kreeft-welkom.png",
        bool mobileGuideFirst = false,
        int? islandCoachStep = null,
        bool hidden = false,
        bool bubbleIsHtml = false)
    {
        var stepAttr = islandCoachStep is int step
            ? $" data-ll-island-coach-step=\"{step}\""
            : "";
        var hiddenAttr = hidden ? " hidden" : "";
        var sb = new StringBuilder();
        if (mobileGuideFirst)
        {
            sb.Append(MobileCoachGuide(culture, bubbleText, speakText, speechKey, stepAttr, hiddenAttr, bubbleIsHtml));
        }

        sb.Append("<aside class=\"ll-g78-coach d-only\" aria-label=\"Lobsy\" data-testid=\"ll-g78-coach\"");
        sb.Append(stepAttr);
        sb.Append(hiddenAttr);
        sb.Append('>');
        sb.Append(CoachFigureMarkup(bubbleText, speakText, speechKey, culture, bubbleIsHtml, layout: "desktop", lobsterImage));
        sb.Append("</aside>");
        if (!mobileGuideFirst)
        {
            sb.Append(MobileCoachGuide(culture, bubbleText, speakText, speechKey, stepAttr, hiddenAttr, bubbleIsHtml));
        }

        return sb.ToString();
    }

    private static string CoachBubbleInner(string bubbleText, bool bubbleIsHtml)
        => bubbleIsHtml ? bubbleText : PupilLeerlingSsrParts.E(bubbleText);

    private static string CoachFigureMarkup(
        string bubbleText,
        string speakText,
        string speechKey,
        CultureState culture,
        bool bubbleIsHtml,
        string layout,
        string lobsterImage)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"ll-g78-coach-figure\" data-ll-g78-coach-bubble data-ll-g78-coach-layout=\"")
            .Append(PupilLeerlingSsrParts.E(layout)).Append("\">");
        sb.Append("<svg class=\"ll-g78-coach-bubble-svg\" aria-hidden=\"true\"></svg>");
        sb.Append(CoachBubbleContentMarkup(bubbleText, speakText, speechKey, culture, bubbleIsHtml));
        sb.Append("<img class=\"lob lob--variant-a\" src=\"/leerling/werelden/img/")
            .Append(PupilLeerlingSsrParts.E(lobsterImage))
            .Append("\" width=\"320\" height=\"320\" alt=\"\" decoding=\"async\" /></div>");
        return sb.ToString();
    }

    private static string CoachBubbleContentMarkup(
        string bubbleText,
        string speakText,
        string speechKey,
        CultureState culture,
        bool bubbleIsHtml)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"bubble bubble--variant-a\"><span class=\"who\">Lobsy</span>");
        sb.Append(CoachBubbleInner(bubbleText, bubbleIsHtml));
        sb.Append("""<div class="bt">""").Append(Groep78SpeakButton(speakText, speechKey, culture));
        sb.Append("<span class=\"speak-label\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.Wereld.ReadAloud"])).Append("</span></div></div>");
        return sb.ToString();
    }

    private static string MobileCoachGuide(
        CultureState culture,
        string bubbleText,
        string speakText,
        string speechKey,
        string stepAttr,
        string hiddenAttr,
        bool bubbleIsHtml)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"m-only ll-g78-coach-mobile ll-g78-coach-mobile--variant-a\" data-testid=\"ll-g78-coach-mobile\"");
        sb.Append(stepAttr);
        sb.Append(hiddenAttr);
        sb.Append('>');
        sb.Append(CoachFigureMarkup(bubbleText, speakText, speechKey, culture, bubbleIsHtml, layout: "mobile", "kreeft-welkom.png"));
        sb.Append("</div>");
        return sb.ToString();
    }

    /// <summary>g78-4 preference question: two equal statements, left and right, also side by side on a phone.</summary>
    public static string Groep78PreferenceQuestion(CultureState culture, string prompt, string left, string right)
    {
        var sb = new StringBuilder("""<div class="ll-g78-contrast ll-g78-contrast--sides" role="group" aria-labelledby="ll-q-title">""");
        sb.Append("<h1 id=\"ll-q-title\" class=\"qtitle\">").Append(PupilLeerlingSsrParts.E(prompt)).Append("</h1>");
        sb.Append("<div class=\"ll-g78-contrast__options\">");
        Side("left", "Leerling.G78V4.Side.Left", left);
        Side("right", "Leerling.G78V4.Side.Right", right);
        sb.Append("</div></div>");
        return sb.ToString();

        void Side(string side, string labelKey, string statement)
            => sb.Append("<div class=\"ll-g78-contrast__opt\" data-testid=\"ll-g78-side-").Append(side)
                .Append("\"><span class=\"ll-g78-contrast__tag\">").Append(PupilLeerlingSsrParts.E(culture[labelKey]))
                .Append("</span><p>").Append(PupilLeerlingSsrParts.E(statement)).Append("</p></div>");
    }

    public static string Groep78AnswerScaleForm(
        PupilQuestionSetDef def,
        CultureState culture,
        string antiforgeryHtml,
        string saveAction,
        string? itemId,
        int? selected,
        string? error,
        string? questionText = null,
        PupilAnswerScale? scale = null)
    {
        var sb = new StringBuilder();
        sb.Append($"""<form method="post" action="{PupilLeerlingSsrParts.E(saveAction)}" class="ll-answers-form" data-ll-answer-scale="1">""");
        sb.Append(antiforgeryHtml);
        sb.Append("<input type=\"hidden\" name=\"ItemId\" value=\"");
        sb.Append(PupilLeerlingSsrParts.E(itemId));
        sb.Append("\" /><input type=\"hidden\" name=\"Value\" value=\"");
        sb.Append(selected?.ToString(CultureInfo.InvariantCulture) ?? "");
        sb.Append("\" />");
        var contrastScale = string.Equals(def.ScoringVersion, PupilG78ScoringVersions.V2, StringComparison.Ordinal);
        sb.Append("<div class=\"answers");
        if (contrastScale)
        {
            sb.Append(" answers--contrast");
        }

        var scaleKind = scale?.Kind ?? PupilAnswerScaleKind.Default;
        if (scaleKind != PupilAnswerScaleKind.Default)
        {
            sb.Append(" answers--words answers--").Append(scaleKind.ToString().ToLowerInvariant());
        }

        sb.Append("\" role=\"radiogroup\" aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.Answers"]));
        sb.Append("\" data-testid=\"ll-g78-answers\">");
        foreach (var (value, key) in scale?.Labels ?? def.AnswerLabels)
        {
            var label = culture[key];
            var isSel = selected == value;
            sb.Append("<button type=\"button\" data-ll-answer-value=\"");
            sb.Append(value.ToString(CultureInfo.InvariantCulture));
            sb.Append("\" class=\"ans");
            if (isSel)
            {
                sb.Append(" sel");
            }

            sb.Append("\" role=\"radio\" aria-checked=\"");
            sb.Append(isSel ? "true" : "false");
            sb.Append("\" aria-label=\"");
            sb.Append(PupilLeerlingSsrParts.E(string.Format(
                culture["Leerling.G78.AnswerChoice.Aria"],
                string.IsNullOrWhiteSpace(questionText) ? culture["Leerling.Reis.Answers"] : questionText,
                label,
                value)));
            if (scaleKind == PupilAnswerScaleKind.Preference)
            {
                sb.Append("\"><span class=\"side-track side-track--").Append(value.ToString(CultureInfo.InvariantCulture));
                sb.Append("\" aria-hidden=\"true\"><i></i></span>");
            }
            else
            {
                sb.Append("\"><span class=\"lvl\"><i style=\"height:");
                sb.Append(AnswerFillPercent(value).ToString(CultureInfo.InvariantCulture));
                sb.Append("%\"></i></span>");
            }

            sb.Append(PupilLeerlingSsrParts.E(label));
            sb.Append("</button>");
        }

        sb.Append("</div></form>");
        if (!string.IsNullOrEmpty(error))
        {
            sb.Append("<p class=\"ll-error\" role=\"alert\">");
            sb.Append(PupilLeerlingSsrParts.E(error));
            sb.Append("</p>");
        }

        return sb.ToString();
    }

    public static string Groep78PrevFoot(CultureState culture, bool canGoBack, int? reviewAtGlobalIndex = null)
    {
        var label = PupilLeerlingSsrParts.E(culture["Leerling.Reis.Prev"]);
        if (canGoBack && reviewAtGlobalIndex is >= 0)
        {
            return $"""<div class="qfoot ll-question__nav" data-testid="ll-reis-prev"><a class="btn btn-ghost" href="/leerling/reis?at={reviewAtGlobalIndex.Value}" data-ll-reis-prev="1">{BackSvg}{label}</a></div>""";
        }

        if (canGoBack)
        {
            return $"""<div class="qfoot ll-question__nav" data-testid="ll-reis-prev"><a class="btn btn-ghost" href="/leerling/reis?prev=1" data-ll-reis-prev="1">{BackSvg}{label}</a></div>""";
        }

        return $"""<div class="qfoot ll-question__nav" data-testid="ll-reis-prev"><button type="button" class="btn btn-ghost" disabled aria-disabled="true">{BackSvg}{label}</button></div>""";
    }

    /// <summary>Scene band meta matching mockup: bold world · deel · vraag.</summary>
    public static string SceneJourneyMetaLine(
        CultureState culture,
        string worldTitle,
        int partIndex,
        int partTotal,
        int qIndex,
        int qTotal)
        => $"<b>{PupilLeerlingSsrParts.E(worldTitle)}</b> · {PupilLeerlingSsrParts.E(string.Format(culture["Leerling.G78.Journey.PartMeta"], partIndex, partTotal))} · {PupilLeerlingSsrParts.E(string.Format(culture["Leerling.G78.Journey.SceneQuestionMeta"], qIndex, qTotal))}";

    public static int AnswerFillPercent(int answerValue) => answerValue switch
    {
        1 => 0,
        2 => 25,
        3 => 50,
        4 => 75,
        5 => 100,
        _ => 0,
    };

    public static int WorldPartIndex(PupilQuestionSetDef def, string worldKey)
    {
        for (var i = 0; i < def.Worlds.Count; i++)
        {
            if (string.Equals(def.Worlds[i].WorldKey, worldKey, StringComparison.OrdinalIgnoreCase))
            {
                return i + 1;
            }
        }

        return 1;
    }
}
