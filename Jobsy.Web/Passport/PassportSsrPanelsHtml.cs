using System.Net;
using System.Text;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Web.Components.Candidate.Dna;
using Jobsy.Web.Localization;
using Jobsy.Web.Navigation;

namespace Jobsy.Web.Passport;

internal static class PassportSsrPanelsHtml
{
    internal static void AppendDnaPanel(
        StringBuilder sb,
        CultureState culture,
        PassportSsrDisplay.DnaPanelModel dna,
        IReadOnlyList<string> keywords)
    {
        AppendDnaPanelCore(sb, culture, dna, keywords);
    }

    private static void AppendDnaPanelCore(
        StringBuilder sb,
        CultureState culture,
        PassportSsrDisplay.DnaPanelModel dna,
        IReadOnlyList<string> keywords)
    {
        var view = dna.View;
        var highlights = view?.Highlights ?? [];
        var testsComplete = dna.CompletedTests >= 4;
        var emptyStoryKey = testsComplete ? "Dna.StoryFallback" : "Dna.StoryEmpty";

        sb.Append("<div class=\"passport-dna\" data-testid=\"passport-panel-dna-content\"><div class=\"passport-dna__grid\">");

        sb.Append("<section class=\"detail-card passport-dna__card\" aria-labelledby=\"passport-dna-you-title\"><h3 id=\"passport-dna-you-title\" class=\"passport-dna__h\">");
        sb.Append(WebUtility.HtmlEncode(culture["Passport.Dna.YouTitle"]));
        sb.Append("</h3>");
        if (highlights.Count == 0)
        {
            sb.Append("<p class=\"login-lead\">");
            sb.Append(WebUtility.HtmlEncode(culture[emptyStoryKey]));
            sb.Append("</p><a class=\"btn btn-primary\" href=\"");
            sb.Append(PassportRedirects.BuildPassportUrl(PassportTabs.Tests));
            sb.Append("\" data-passport-tab-link=\"tests\" data-enhance-nav=\"false\">");
            sb.Append(WebUtility.HtmlEncode(culture["Dna.StoryEmptyCta"]));
            sb.Append("</a>");
        }
        else
        {
            sb.Append("<ul class=\"passport-dna__highlights\">");
            foreach (var h in highlights.Take(3))
            {
                sb.Append("<li class=\"passport-dna__highlight\"><span class=\"passport-dna__highlight-icon\" aria-hidden=\"true\">");
                sb.Append(HighlightIcon(h.LabelKey));
                sb.Append("</span><div><p class=\"passport-dna__highlight-title\">");
                sb.Append(WebUtility.HtmlEncode(h.Value));
                sb.Append("</p><p class=\"passport-dna__highlight-sub\">");
                sb.Append(WebUtility.HtmlEncode(culture[h.LabelKey]));
                sb.Append("</p></div></li>");
            }

            sb.Append("</ul>");
        }

        sb.Append("</section>");

        sb.Append("<section class=\"detail-card passport-dna__card\" aria-labelledby=\"passport-dna-story-title\"><div class=\"passport-dna__story-head\"><h3 id=\"passport-dna-story-title\" class=\"passport-dna__h\">");
        sb.Append(WebUtility.HtmlEncode(culture["Dna.StoryTitle"]));
        sb.Append("</h3>");
        if (!string.IsNullOrWhiteSpace(dna.Story))
        {
            sb.Append("<button type=\"button\" class=\"read-aloud read-aloud--icon\" data-read-aloud-text=\"");
            sb.Append(WebUtility.HtmlEncode(dna.Story));
            sb.Append("\" aria-label=\"");
            sb.Append(WebUtility.HtmlEncode(culture["ReadAloud.Play"]));
            sb.Append("\"><span class=\"read-aloud__icon\" aria-hidden=\"true\">🔊</span></button>");
        }

        sb.Append("</div>");
        if (string.IsNullOrWhiteSpace(dna.Story))
        {
            sb.Append("<p class=\"login-lead\">");
            sb.Append(WebUtility.HtmlEncode(culture[emptyStoryKey]));
            sb.Append("</p><a class=\"btn btn-primary\" href=\"");
            sb.Append(PassportRedirects.BuildPassportUrl(PassportTabs.Tests));
            sb.Append("\" data-passport-tab-link=\"tests\" data-enhance-nav=\"false\">");
            sb.Append(WebUtility.HtmlEncode(culture["Dna.StoryEmptyCta"]));
            sb.Append("</a>");
        }
        else
        {
            sb.Append("<div class=\"passport-dna__story is-clamped\" data-passport-story>");
            foreach (var para in StoryParagraphs(dna.Story))
            {
                sb.Append("<p>");
                sb.Append(WebUtility.HtmlEncode(para));
                sb.Append("</p>");
            }

            sb.Append("</div><button type=\"button\" class=\"btn btn-ghost\" data-passport-story-toggle data-label-more=\"");
            sb.Append(WebUtility.HtmlEncode(culture["Dna.StoryMore"]));
            sb.Append("\" data-label-less=\"");
            sb.Append(WebUtility.HtmlEncode(culture["Dna.StoryLess"]));
            sb.Append("\">");
            sb.Append(WebUtility.HtmlEncode(culture["Dna.StoryMore"]));
            sb.Append("</button>");
            if (keywords.Count > 0)
            {
                sb.Append("<ul class=\"passport-dna__chips\">");
                foreach (var kw in keywords)
                {
                    sb.Append("<li class=\"kompas-chip\">");
                    sb.Append(WebUtility.HtmlEncode(kw));
                    sb.Append("</li>");
                }

                sb.Append("</ul>");
            }

            if (dna.StoryFromOpenAi)
            {
                sb.Append("<p class=\"ai-generated-label\" role=\"note\">");
                sb.Append(WebUtility.HtmlEncode(culture["Ai.GeneratedLabel"]));
                sb.Append("</p>");
            }

            if (dna.StoryGeneratedAt is DateTime generated)
            {
                sb.Append("<p class=\"passport-dna__meta\">");
                sb.Append(WebUtility.HtmlEncode(culture.Format("Dna.StoryUpdated", NlDate.Day(generated))));
                sb.Append("</p>");
            }
        }

        if (dna.Hobbies.Count > 0)
        {
            sb.Append("<div class=\"passport-dna__joy\"><p class=\"passport-dna__joy-label\">");
            sb.Append(WebUtility.HtmlEncode(culture["Passport.Dna.Joy"]));
            sb.Append("</p><ul class=\"passport-dna__chips\">");
            foreach (var hobby in dna.Hobbies.Take(4))
            {
                sb.Append("<li class=\"kompas-chip\">");
                sb.Append(WebUtility.HtmlEncode(hobby));
                sb.Append("</li>");
            }

            if (dna.Hobbies.Count > 4)
            {
                sb.Append("<li class=\"kompas-chip\">+");
                sb.Append(dna.Hobbies.Count - 4);
                sb.Append("</li>");
            }

            sb.Append("</ul></div>");
        }

        sb.Append("</section>");

        var cultureDetail = view?.CultureDetail;
        sb.Append("<section class=\"detail-card passport-dna__card\" aria-labelledby=\"passport-dna-home-title\"><h3 id=\"passport-dna-home-title\" class=\"passport-dna__h\">");
        sb.Append(WebUtility.HtmlEncode(culture["Passport.Dna.Home"]));
        sb.Append("</h3>");
        if (cultureDetail is null || cultureDetail.IsGhost)
        {
            sb.Append("<p class=\"login-lead\">");
            sb.Append(WebUtility.HtmlEncode(culture["Dna.TeaserCulture"]));
            sb.Append("</p><a class=\"btn btn-secondary\" href=\"");
            sb.Append(PassportRedirects.BuildPassportUrl(PassportTabs.Tests));
            sb.Append("\" data-passport-tab-link=\"tests\" data-enhance-nav=\"false\">");
            sb.Append(WebUtility.HtmlEncode(culture["Dna.StoryEmptyCta"]));
            sb.Append("</a>");
        }
        else
        {
            AppendPoleSliders(sb, cultureDetail.Poles.Take(2).ToList());
            sb.Append("<p class=\"passport-dna__values-head\">");
            sb.Append(WebUtility.HtmlEncode(culture["Passport.Dna.ValuesProvisional"]));
            sb.Append(" <span class=\"muted\">· ");
            sb.Append(WebUtility.HtmlEncode(cultureDetail.Aside));
            sb.Append("</span></p>");
            var valuesDetail = view?.ValuesDetail;
            if (valuesDetail is not null && valuesDetail.Bars.Count > 0)
            {
                sb.Append("<ol class=\"passport-dna__values\">");
                foreach (var bar in valuesDetail.Bars.Where(b => b.Percent is not null).Take(3))
                {
                    sb.Append("<li>");
                    sb.Append(WebUtility.HtmlEncode(bar.Label));
                    sb.Append("</li>");
                }

                sb.Append("</ol>");
            }
        }

        sb.Append("</section></div></div>");
    }

    internal static void AppendPoleSliders(
        StringBuilder sb,
        IReadOnlyList<(string LowLabel, string HighLabel, int? Percent)> poles)
    {
        if (poles.Count == 0)
        {
            return;
        }

        sb.Append("<div class=\"pole-sliders\">");
        foreach (var item in poles)
        {
            sb.Append("<div class=\"pole-sliders__row\"><span class=\"pole-sliders__end pole-sliders__end--low\">");
            sb.Append(WebUtility.HtmlEncode(item.LowLabel));
            sb.Append("</span><div class=\"pole-sliders__track\" aria-hidden=\"true\">");
            if (item.Percent is int pct)
            {
                sb.Append("<span class=\"pole-sliders__dot\" style=\"--p:");
                sb.Append(pct);
                sb.Append("%\"></span>");
            }

            sb.Append("</div><span class=\"pole-sliders__end pole-sliders__end--high\">");
            sb.Append(WebUtility.HtmlEncode(item.HighLabel));
            sb.Append("</span></div>");
        }

        sb.Append("</div>");
    }

    private static string HighlightIcon(string labelKey) => labelKey switch
    {
        "Dna.HighlightStrongest" => NavIcons.Target,
        "Dna.HighlightWork" => NavIcons.Match,
        "Dna.HighlightImportant" => NavIcons.HomeHeart,
        _ => NavIcons.Antenna
    };

    private static IEnumerable<string> StoryParagraphs(string story)
        => story.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
