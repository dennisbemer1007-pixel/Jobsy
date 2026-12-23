using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;

namespace Jobsy.Web.Scholen;

/// <summary>g78-4 blocks that the "Dit ben jij" page and the passport (pupil and parent) share. Each page has its own class prefix.</summary>
internal static class PupilG78ProfileHtml
{
    internal enum SkillKind
    {
        Strength,
        Other,
        Growth,
    }

    /// <summary>
    /// The dot is decoration, so it is hidden for screen readers: the sentence below says the same.
    /// No number reaches the page as text.
    /// </summary>
    public static void AppendScale(StringBuilder sb, string prefix, string heading, PupilG78ScaleDto scale, string answersLabel)
    {
        var position = (Math.Clamp(scale.Position, 4, 96) / 100.0).ToString("0.00", CultureInfo.InvariantCulture);
        sb.Append("<article class=\"").Append(prefix).Append("-scale\" data-scale=\"").Append(E(scale.Key)).Append("\"><").Append(heading).Append(" class=\"")
            .Append(prefix).Append("-scale__title\">").Append(E(scale.Title)).Append("</").Append(heading).Append("><p class=\"").Append(prefix)
            .Append("-scale__explains\">").Append(E(scale.Explains)).Append("</p><div class=\"").Append(prefix)
            .Append("-scale__bar\"><div class=\"").Append(prefix).Append("-scale__track\" aria-hidden=\"true\"><span class=\"").Append(prefix)
            .Append("-scale__dot\" style=\"--pos:").Append(position).Append("\"></span></div><div class=\"").Append(prefix)
            .Append("-scale__ends\"><span>").Append(E(scale.LeftEnd)).Append("</span><span>").Append(E(scale.RightEnd))
            .Append("</span></div></div><p class=\"").Append(prefix).Append("-scale__text\">").Append(E(scale.Text)).Append("</p>");
        if (scale.Evidence.Count > 0)
        {
            sb.Append("<div class=\"").Append(prefix).Append("-scale__answers\"><span>").Append(E(answersLabel)).Append("</span><ul>");
            foreach (var answer in scale.Evidence)
            {
                sb.Append("<li>").Append(E(answer)).Append("</li>");
            }

            sb.Append("</ul></div>");
        }

        sb.Append("</article>");
    }

    public static void AppendSkill(StringBuilder sb, string prefix, string heading, SkillKind kind, string pill, string title, string whatIs, string text, string? tip = null)
    {
        sb.Append("<article class=\"").Append(prefix).Append("-skill ").Append(prefix).Append("-skill--").Append(kind.ToString().ToLowerInvariant())
            .Append("\" data-testid=\"g78-skill\"><span class=\"").Append(prefix).Append("-skill__pill\">").Append(E(pill)).Append("</span><").Append(heading)
            .Append(" class=\"").Append(prefix).Append("-skill__title\">").Append(E(title)).Append("</").Append(heading).Append("><p class=\"").Append(prefix)
            .Append("-skill__what\">").Append(E(whatIs)).Append("</p><p class=\"").Append(prefix).Append("-skill__text\">").Append(E(text)).Append("</p>");
        if (!string.IsNullOrWhiteSpace(tip))
        {
            sb.Append("<p class=\"").Append(prefix).Append("-skill__tip\"><strong>").Append(E(PupilG78CompetencyCopyCatalog.WeeklyTipLabel))
                .Append(":</strong> ").Append(E(tip)).Append("</p>");
        }

        sb.Append("</article>");
    }

    private static string E(string text) => WebUtility.HtmlEncode(text);
}
