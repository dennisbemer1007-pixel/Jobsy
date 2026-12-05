using System.Net;
using System.Text;
using Jobsy.Web.Localization;
using Jobsy.Web.Services;

namespace Jobsy.Web.Passport;

internal static class PassportSsrSkillPartnerPreviewHtml
{
    internal static void Append(
        StringBuilder sb,
        CultureState culture,
        IReadOnlyList<JobsyApiClient.SkillConfirmationPartnerSkillItem> skills)
    {
        if (skills.Count == 0)
        {
            return;
        }

        sb.Append("<section class=\"skill-conf-partner-preview detail-card\" data-testid=\"skill-conf-partner-preview\">");
        sb.Append("<p class=\"skill-conf-partner-preview__eyebrow\">");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Partner.Title"]));
        sb.Append("</p><p class=\"skill-conf-partner-preview__note muted\">");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Partner.Note"]));
        sb.Append("</p><div class=\"skill-conf-passport__card\">");
        foreach (var skill in skills)
        {
            AppendSkill(sb, culture, skill);
        }

        sb.Append("</div><div class=\"skill-conf-legend skill-conf-partner-preview__legend\">");
        sb.Append("<p><b>");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.Legend.Title"]));
        sb.Append("</b></p>");
        AppendLegendRow(sb, culture, "self", "SkillConf.Passport.Legend.Self");
        AppendLegendRow(sb, culture, "test", "SkillConf.Passport.Legend.Test");
        AppendLegendRow(sb, culture, "ok", "SkillConf.Passport.Legend.Confirmed");
        sb.Append("</div></section>");
    }

    private static void AppendSkill(
        StringBuilder sb,
        CultureState culture,
        JobsyApiClient.SkillConfirmationPartnerSkillItem skill)
    {
        sb.Append("<div class=\"skill-conf-skill\"><div class=\"skill-conf-skill__name\">");
        sb.Append(WebUtility.HtmlEncode(skill.Label));
        sb.Append("</div><div class=\"skill-conf-skill__meta\">");
        sb.Append(PillHtml(culture, skill));
        sb.Append("</div>");
        if (skill.Origin == "confirmed" && !string.IsNullOrWhiteSpace(skill.ConfirmerName))
        {
            sb.Append("<p class=\"skill-conf-skill__who\">");
            sb.Append(WebUtility.HtmlEncode(skill.ConfirmerName));
            sb.Append("</p>");
        }

        if (skill.ValidUntilUtc is DateTime until && skill.ConfirmedAtUtc is DateTime at)
        {
            sb.Append("<p class=\"skill-conf-skill__date\">");
            sb.Append(WebUtility.HtmlEncode(culture.Format("SkillConf.Passport.ValidLine", at.ToString("d MMMM yyyy"), until.ToString("d MMMM yyyy"))));
            sb.Append("</p>");
        }

        sb.Append("</div>");
    }

    private static string PillHtml(CultureState culture, JobsyApiClient.SkillConfirmationPartnerSkillItem skill)
        => skill.Origin switch
        {
            "confirmed" =>
                $"<span class=\"skill-conf-pill skill-conf-pill--ok\">{WebUtility.HtmlEncode(culture["SkillConf.Passport.Pill.ok"])}</span>" +
                $"<span class=\"skill-conf-pill skill-conf-pill--role\">{WebUtility.HtmlEncode(skill.ConfirmerRole ?? "")}</span>",
            "test" =>
                $"<span class=\"skill-conf-pill skill-conf-pill--test\">{WebUtility.HtmlEncode(culture.Format("SkillConf.Passport.Pill.TestName", skill.TestName ?? "Lobsy"))}</span>",
            _ => $"<span class=\"skill-conf-pill skill-conf-pill--self\">{WebUtility.HtmlEncode(culture["SkillConf.Passport.Pill.self"])}</span>"
        };

    private static void AppendLegendRow(StringBuilder sb, CultureState culture, string pillClass, string textKey)
    {
        sb.Append("<div class=\"skill-conf-legend__row\"><span class=\"skill-conf-pill skill-conf-pill--");
        sb.Append(pillClass);
        sb.Append("\">");
        sb.Append(WebUtility.HtmlEncode(culture[$"SkillConf.Passport.Pill.{pillClass}"]));
        sb.Append("</span> ");
        sb.Append(WebUtility.HtmlEncode(culture[textKey]));
        sb.Append("</div>");
    }
}
