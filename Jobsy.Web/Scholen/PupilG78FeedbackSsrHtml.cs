using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

internal static class PupilG78FeedbackSsrHtml
{
    private const string SkipPath = "/leerling/feedback/overslaan";
    private const string SubmitPath = "/leerling/feedback";

    public static string BuildPage(
        CultureState culture,
        PupilG78FeedbackFormDto form,
        string afField,
        IPupilQuestionSetRegistry registry,
        string? saveError)
    {
        var themeKey = form.JourneyThemeKey;
        var sb = new StringBuilder(32_000);
        sb.Append("""<div class="wrap ll-g78-overlap ll-g78-overlap--below-journey ll-reis-done--g78" data-testid="leerling-g78-feedback">""");
        sb.Append(PupilLeerlingSsrParts.Groep78SceneHeader(
            culture,
            registry,
            themeKey,
            "lagune",
            "dit-ben-jij",
            metaLine: "Klaar · jouw mening over Lobsy",
            showJourney: true,
            sceneMetaIsHtml: true,
            excludePuzzleNodes: true));
        sb.Append("""<div class="q-layout">""");
        sb.Append("""<section class="card ll-reis-done-card fb-card">""");
        if (!string.IsNullOrEmpty(saveError))
        {
            sb.Append("<p class=\"ll-error\" data-testid=\"fb-save-error\">").Append(E(saveError)).Append("</p>");
        }

        sb.Append("<form id=\"fb-form\" method=\"post\" action=\"").Append(E(SubmitPath)).Append("\">").Append(afField);
        sb.Append("<div class=\"fb-top\"><div><div class=\"qmeta\"><span class=\"kicker\">Jouw mening</span></div>");
        sb.Append("<h1 class=\"island-lead qtitle fb-title\">Wat vind jij van Lobsy?</h1></div>");
        sb.Append("<button type=\"submit\" class=\"fb-topskip\" formaction=\"").Append(E(SkipPath)).Append("\">Overslaan</button></div>");
        sb.Append("""<div class="fb-intro-row"><p class="fb-intro">Nog 5 korte vragen. Je hoeft niet alles in te vullen.</p>""");
        sb.Append(PupilGroep78SsrParts.Groep78SpeakRow(BuildSpeakText(form, culture), "ll-reis-done", culture, "Leerling.G78.ReadAloud"));
        sb.Append("</div>");
        AppendQ1(sb);
        AppendQ2(sb, form, culture);
        AppendQ3(sb);
        AppendQ4(sb);
        AppendQ5(sb);
        sb.Append("""<div class="fb-privacy"><svg aria-hidden="true" fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round" stroke-width="2" viewBox="0 0 24 24"><rect height="10" rx="2" width="16" x="4" y="11"></rect><path d="M8 11V7a4 4 0 0 1 8 0v4"></path></svg><div>We bewaren je naam niet bij deze antwoorden. Je leraar ziet niet wat jij hier hebt gekozen.</div></div>""");
        sb.Append("""<div class="fb-actions"><button type="submit" class="btn btn-main">Verstuur en ga verder""");
        sb.Append(PupilGroep78SsrParts.NextSvg).Append("</button>");
        sb.Append("<button type=\"submit\" class=\"fb-skip\" formaction=\"").Append(E(SkipPath)).Append("\">Overslaan</button></div>");
        sb.Append("</form></section>");
        var coachLine = "Help ons Lobsy nog leuker te maken!";
        sb.Append(PupilGroep78SsrParts.Groep78CoachAside(culture, coachLine, coachLine, "ll-reis-done-coach"));
        sb.Append("</div></div>");
        sb.Append("<script src=\"").Append(E(WwwrootAssetCatalog.UrlLeadingSlash("js/leerling-g78-feedback.js"))).Append("\"></script>");
        return sb.ToString();
    }

    private static void AppendQ1(StringBuilder sb)
    {
        sb.Append("""<div class="fb-q" id="q1" role="group"><div class="fb-legend"><span class="fb-num">1</span>Hoe leuk vond je de test?</div><div class="fb-opts fb-smiles">""");
        AppendSmile(sb, "q1", 1, "Helemaal niet leuk", "#E9B9A8", "M12 28c3-6 13-6 16 0");
        AppendSmile(sb, "q1", 2, "Niet zo leuk", "#F0CDA9", "M13 27c4-3 10-3 14 0");
        AppendSmile(sb, "q1", 3, "Oké", "#F3DFB2", "M13 25h14");
        AppendSmile(sb, "q1", 4, "Leuk", "#F1D98F", "M12.5 23.5c3 5 12 5 15 0");
        AppendSmile(sb, "q1", 5, "Superleuk", "#EBCB6C", "M11 22h18c-1 10-17 10-18 0z", mouthFill: true);
        sb.Append("</div></div>");
    }

    private static void AppendSmile(StringBuilder sb, string name, int value, string label, string fill, string mouthPath, bool mouthFill = false)
    {
        sb.Append("<label class=\"fb-opt fb-radio\" for=\"").Append(name).Append('-').Append(value).Append("\">");
        sb.Append("<input id=\"").Append(name).Append('-').Append(value).Append("\" name=\"overallFun\" type=\"radio\" value=\"").Append(value).Append("\"/>");
        sb.Append("<svg aria-hidden=\"true\" viewBox=\"0 0 40 40\"><circle cx=\"20\" cy=\"20\" fill=\"").Append(fill);
        sb.Append("\" r=\"18\" stroke=\"#b99d62\" stroke-width=\"1\"></circle><circle cx=\"14\" cy=\"15.5\" fill=\"#0A2044\" r=\"2\"></circle><circle cx=\"26\" cy=\"15.5\" fill=\"#0A2044\" r=\"2\"></circle>");
        if (mouthFill)
        {
            sb.Append("<path d=\"").Append(mouthPath).Append("\" fill=\"#5b4322\" stroke=\"#0A2044\" stroke-linecap=\"round\" stroke-linejoin=\"round\" stroke-width=\"2\"></path>");
        }
        else
        {
            sb.Append("<path d=\"").Append(mouthPath).Append("\" fill=\"none\" stroke=\"#0A2044\" stroke-linecap=\"round\" stroke-linejoin=\"round\" stroke-width=\"2\"></path>");
        }

        sb.Append("</svg><span class=\"fb-label\">").Append(E(label)).Append("</span></label>");
    }

    private static void AppendQ2(StringBuilder sb, PupilG78FeedbackFormDto form, CultureState culture)
    {
        sb.Append("""<div aria-labelledby="q2-title" class="fb-q" id="q2" role="group"><div class="fb-legend" id="q2-title"><span class="fb-num">2</span><span>Hoe vond je elk deel van de test?</span></div>""");
        sb.Append("""<p class="fb-hint">Kies per deel een gezichtje. Waren de vragen moeilijk te snappen? Zet dan een vinkje.</p><div class="part-list">""");
        foreach (var part in form.Parts)
        {
            var title = culture[part.TitleKey];
            var subtitle = part.SubtitleKey is not null ? culture[part.SubtitleKey] : "";
            sb.Append("<div class=\"part-row\"><div class=\"part-name\">");
            if (part.PartKey == "vakken")
            {
                sb.Append("""<span aria-hidden="true" class="part-icon part-svg"><svg fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round" stroke-width="1.8" viewBox="0 0 24 24"><path d="M12 6c-3-2-6-2-9-1v14c3-1 6-1 9 1 3-2 6-2 9 1V5c-3-1-6-1-9 1z"></path><path d="M12 6v14"></path></svg></span>""");
            }
            else
            {
                sb.Append("<img alt=\"\" class=\"part-icon\" src=\"").Append(E(part.IconUrl)).Append("\"/>");
            }

            sb.Append("<div><strong>").Append(E(title)).Append("</strong>");
            if (!string.IsNullOrEmpty(subtitle))
            {
                sb.Append("<span>").Append(E(subtitle)).Append("</span>");
            }

            sb.Append("</div></div>");
            var aria = "Hoe leuk vond je " + title + "?";
            sb.Append("<div aria-label=\"").Append(E(aria)).Append("\" class=\"part-rates\" role=\"radiogroup\">");
            AppendPartRate(sb, part.PartKey, PupilG78FeedbackConstants.FunLeuk, "Leuk");
            AppendPartRate(sb, part.PartKey, PupilG78FeedbackConstants.FunOke, "Oké");
            AppendPartRate(sb, part.PartKey, PupilG78FeedbackConstants.FunNietLeuk, "Niet leuk");
            sb.Append("</div><label class=\"part-hard\"><input aria-label=\"").Append(E(title + ": vragen waren moeilijk te snappen"));
            sb.Append("\" name=\"hard-").Append(E(part.PartKey)).Append("\" type=\"checkbox\" value=\"1\"/><span aria-hidden=\"true\" class=\"part-box\"></span><span>Moeilijk te snappen</span></label></div>");
        }

        sb.Append("</div></div>");
    }

    private static void AppendPartRate(StringBuilder sb, string partKey, string value, string label)
    {
        sb.Append("<label class=\"part-rate\"><input name=\"part-").Append(E(partKey)).Append("\" type=\"radio\" value=\"").Append(E(value)).Append("\"/>");
        sb.Append("<span>").Append(E(label)).Append("</span></label>");
    }

    private static void AppendQ3(StringBuilder sb)
    {
        sb.Append("""<div class="fb-q" id="q3" role="group"><div class="fb-legend"><span class="fb-num">3</span>Hoe lang vond je de test?</div><div class="fb-opts fb-three">""");
        foreach (var (val, label) in new[] { ("te-kort", "Te kort"), ("precies-goed", "Precies goed"), ("te-lang", "Te lang") })
        {
            sb.Append("<label class=\"fb-opt fb-radio\"><input name=\"length\" type=\"radio\" value=\"").Append(val).Append("\"/><span aria-hidden=\"true\" class=\"fb-mark\"></span><span class=\"fb-label\">").Append(E(label)).Append("</span></label>");
        }

        sb.Append("</div></div>");
    }

    private static void AppendQ4(StringBuilder sb)
    {
        sb.Append("""<div class="fb-q" id="q4" role="group"><div class="fb-legend"><span class="fb-num">4</span>Herken je jezelf in “Dit ben jij”?</div><div class="fb-opts fb-four">""");
        foreach (var (val, label) in new[]
                 {
                     ("ja", "Ja, dat ben ik"),
                     ("gedeeltelijk", "Een deel klopt"),
                     ("nee", "Nee, dat ben ik niet"),
                     ("weet-ik-niet", "Weet ik niet"),
                 })
        {
            sb.Append("<label class=\"fb-opt fb-radio\"><input name=\"recognition\" type=\"radio\" value=\"").Append(val).Append("\"/><span aria-hidden=\"true\" class=\"fb-mark\"></span><span class=\"fb-label\">").Append(E(label)).Append("</span></label>");
        }

        sb.Append("</div></div>");
    }

    private static void AppendQ5(StringBuilder sb)
    {
        sb.Append("""<div aria-labelledby="q5-title" class="fb-q" id="q5" role="group"><div class="fb-legend" id="q5-title"><span class="fb-num">5</span><span>Heb je nog een tip voor ons? <span class="fb-optional">(niet verplicht)</span></span></div>""");
        sb.Append("""<div class="fb-textwrap"><p class="fb-warning" id="fb-warning"><strong>Schrijf geen namen op.</strong></p>""");
        sb.Append("""<textarea aria-describedby="fb-warning fb-counter" aria-label="Heb je nog een tip voor ons?" id="fb-text" name="tip" maxlength="200" placeholder="Schrijf hier je tip..." rows="3"></textarea>""");
        sb.Append("""<p class="fb-counter" id="fb-counter">0 van 200 tekens</p></div></div>""");
    }

    private static string BuildSpeakText(PupilG78FeedbackFormDto form, CultureState culture)
        => "Hoe leuk vond je de test? Helemaal niet leuk; Niet zo leuk; Oké; Leuk; Superleuk. Hoe vond je elk deel van de test? "
           + string.Join("; ", form.Parts.Select(p => culture[p.TitleKey]))
           + ". Hoe lang vond je de test? Te kort; Precies goed; Te lang. Herken je jezelf in Dit ben jij? Ja, dat ben ik; Een deel klopt; Nee, dat ben ik niet; Weet ik niet. Heb je nog een tip voor ons? Schrijf geen namen op.";

    private static string E(string s) => PupilLeerlingSsrParts.E(s);
}
