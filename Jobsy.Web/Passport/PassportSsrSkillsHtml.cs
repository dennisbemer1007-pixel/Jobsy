using System.Net;
using System.Text;
using Jobsy.Web.Localization;
using Jobsy.Web.Services;

namespace Jobsy.Web.Passport;

internal static class PassportSsrSkillsHtml
{
    internal sealed record Panel(
        IReadOnlyList<JobsyApiClient.SkillConfirmationSkillItem> Skills,
        IReadOnlyList<JobsyApiClient.SkillConfirmationRequestItem> Requests);

    internal static async Task<Panel> LoadPanelAsync(JobsyApiClient api, CancellationToken cancellationToken = default)
    {
        var skills = await api.GetSkillConfirmationSkillsAsync(cancellationToken);
        var requests = await api.GetSkillConfirmationRequestsAsync(cancellationToken);
        return new Panel(skills, requests);
    }

    internal static void Append(StringBuilder sb, CultureState culture, Panel panel)
    {
        sb.Append("<div class=\"skill-conf-passport\" data-testid=\"passport-skills-tab\">");
        sb.Append("<p><a class=\"btn btn-secondary\" href=\"/candidate/paspoort/vaardigheden\">");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.ManageLink"]));
        sb.Append("</a></p><p class=\"skill-conf-passport__lead\">");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.Lead"]));
        sb.Append("</p>");
        AppendLegend(sb, culture);
        sb.Append("<div class=\"skill-conf-passport__card\">");
        foreach (var skill in panel.Skills)
        {
            AppendSkill(sb, culture, skill);
        }

        sb.Append("</div><p class=\"skill-conf-passport__cta-lead\">");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.CtaLead"]));
        sb.Append("</p><a class=\"btn btn-gold btn-block skill-conf-passport__cta\" href=\"/candidate/paspoort/vaardigheid/vraag\">");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.Cta"]));
        sb.Append("</a>");
        AppendWaiting(sb, culture, panel.Requests);
        sb.Append("<div class=\"skill-conf-passport__badge-row\">");
        sb.Append("<button type=\"button\" class=\"btn btn-secondary\" disabled>");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.ExportBadge"]));
        sb.Append("</button><span class=\"skill-conf-pill skill-conf-pill--soon\">");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.Soon"]));
        sb.Append("</span></div></div>");
    }

    private static void AppendLegend(StringBuilder sb, CultureState culture)
    {
        sb.Append("<div class=\"skill-conf-legend\"><p><b>");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.Legend.Title"]));
        sb.Append("</b></p>");
        AppendLegendRow(sb, culture, "self", "SkillConf.Passport.Legend.Self");
        AppendLegendRow(sb, culture, "test", "SkillConf.Passport.Legend.Test");
        AppendLegendRow(sb, culture, "ok", "SkillConf.Passport.Legend.Confirmed");
        sb.Append("</div>");
    }

    private static void AppendLegendRow(StringBuilder sb, CultureState culture, string pill, string textKey)
    {
        sb.Append("<div class=\"skill-conf-legend__row\"><span class=\"skill-conf-pill skill-conf-pill--");
        sb.Append(pill);
        sb.Append("\">");
        sb.Append(WebUtility.HtmlEncode(culture[$"SkillConf.Passport.Pill.{pill}"]));
        sb.Append("</span> ");
        sb.Append(WebUtility.HtmlEncode(culture[textKey]));
        sb.Append("</div>");
    }

    private static void AppendSkill(StringBuilder sb, CultureState culture, JobsyApiClient.SkillConfirmationSkillItem skill)
    {
        sb.Append("<div class=\"skill-conf-skill\"><div class=\"skill-conf-skill__name\">");
        sb.Append(WebUtility.HtmlEncode(skill.Label));
        sb.Append("</div><div class=\"skill-conf-skill__meta\">");
        if (skill.PendingRequestId is not null)
        {
            sb.Append("<span class=\"skill-conf-pill skill-conf-pill--wait\">");
            sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.Pill.wait"]));
            sb.Append("</span>");
        }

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

        if (!string.IsNullOrWhiteSpace(skill.CandidateOnlyChoice))
        {
            sb.Append("<p class=\"skill-conf-skill__private muted\">");
            sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.OnlyYou"]));
            sb.Append(": ");
            sb.Append(WebUtility.HtmlEncode(skill.CandidateOnlyChoice));
            sb.Append("</p>");
        }

        sb.Append("</div>");
    }

    private static string PillHtml(CultureState culture, JobsyApiClient.SkillConfirmationSkillItem skill)
    {
        return skill.Origin switch
        {
            "confirmed" =>
                $"<span class=\"skill-conf-pill skill-conf-pill--ok\">{WebUtility.HtmlEncode(culture["SkillConf.Passport.Pill.ok"])}</span>" +
                $"<span class=\"skill-conf-pill skill-conf-pill--role\">{WebUtility.HtmlEncode(skill.ConfirmerRole ?? "")}</span>",
            "test" =>
                $"<span class=\"skill-conf-pill skill-conf-pill--test\">{WebUtility.HtmlEncode(culture.Format("SkillConf.Passport.Pill.TestName", skill.TestName ?? "Lobsy"))}</span>",
            _ => $"<span class=\"skill-conf-pill skill-conf-pill--self\">{WebUtility.HtmlEncode(culture["SkillConf.Passport.Pill.self"])}</span>"
        };
    }

    private static void AppendWaiting(StringBuilder sb, CultureState culture, IReadOnlyList<JobsyApiClient.SkillConfirmationRequestItem> requests)
    {
        var pending = requests.FirstOrDefault(r => r.DisplayStatus == "pending");
        if (pending is null)
        {
            return;
        }

        sb.Append("<div class=\"skill-conf-wait\"><h2>");
        sb.Append(WebUtility.HtmlEncode(culture.Format("SkillConf.Wait.Title", pending.ReferentName)));
        sb.Append("</h2><p class=\"muted\">");
        sb.Append(WebUtility.HtmlEncode(culture.Format("SkillConf.Wait.Closes", pending.ClosesAtUtc.ToString("d MMMM yyyy"))));
        sb.Append("</p><a class=\"btn btn-secondary\" href=\"/candidate/paspoort/vaardigheid/status/");
        sb.Append(pending.Id.ToString("D"));
        sb.Append("\">");
        sb.Append(WebUtility.HtmlEncode(culture["SkillConf.Passport.ManageLink"]));
        sb.Append("</a></div>");
    }
}
