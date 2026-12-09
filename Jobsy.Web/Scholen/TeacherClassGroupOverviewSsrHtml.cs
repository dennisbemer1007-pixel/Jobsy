using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>"Groepsbeeld van de klas" card on teacher class overview.</summary>
public static class TeacherClassGroupOverviewSsrHtml
{
    private const int MinGroup = SchoolAnonymity.MinGroupSize;

    public static void Append(StringBuilder sb, Guid classId, TeacherGroupInsightsDto gi, CultureState culture)
    {
        sb.Append("<section class=\"sch-card sch-group-overview-card\" data-testid=\"leraar-class-groepsbeeld\">");
        sb.Append("<div class=\"sch-group-overview-card__head\">");
        sb.Append("<h2>");
        sb.Append(E(culture["Leraar.GroupOverview.Title"]));
        sb.Append("</h2><span class=\"sch-lock-badge\">");
        sb.Append(E(culture["Leraar.GroupOverview.AnonymousBadge"]));
        sb.Append("</span></div>");

        if (!gi.Visible)
        {
            AppendLocked(sb, gi.CompletedCount, culture);
            sb.Append("</section>");
            return;
        }

        sb.Append("<p class=\"muted sch-group-overview-card__lead\">");
        sb.Append(E(string.Format(
            CultureInfo.CurrentCulture,
            culture["Leraar.GroupOverview.VisibleLead"],
            gi.CompletedCount)));
        sb.Append("</p>");
        sb.Append("<div class=\"sch-group-overview-grid\">");
        AppendInterestsColumn(sb, gi, culture);
        AppendDriversColumn(sb, gi, culture);
        AppendDreamJobsColumn(sb, gi, culture);
        sb.Append("</div>");

        if (gi.DiscussionPromptKeys.Count > 0)
        {
            sb.Append("<div class=\"sch-group-overview-discussion\">");
            sb.Append("<strong>");
            sb.Append(E(culture["Leraar.Group.Discussion"]));
            sb.Append("</strong><ul class=\"sch-prompt-list\">");
            foreach (var line in gi.DiscussionPromptKeys)
            {
                sb.Append("<li>");
                sb.Append(E(line));
                sb.Append("</li>");
            }

            sb.Append("</ul></div>");
        }

        sb.Append("<p class=\"sch-group-overview-card__more\"><a class=\"btn-compact btn-compact--gold\" href=\"");
        sb.Append($"/leraar/klas/{classId:D}/groep");
        sb.Append("\">");
        sb.Append(E(culture["Leraar.GroupOverview.AllResults"]));
        sb.Append("</a></p></section>");
    }

    private static void AppendLocked(StringBuilder sb, int completed, CultureState culture)
    {
        var need = Math.Max(0, MinGroup - completed);
        sb.Append("<div class=\"sch-group-overview-locked\">");
        sb.Append("<div class=\"sch-group-overview-locked__dots\" aria-hidden=\"true\">");
        for (var i = 0; i < MinGroup; i++)
        {
            sb.Append("<span class=\"sch-group-dot");
            if (i < completed)
            {
                sb.Append(" is-filled");
            }

            sb.Append("\"></span>");
        }

        sb.Append("</div><div><p class=\"muted\">");
        sb.Append(E(string.Format(CultureInfo.CurrentCulture, culture["Leraar.GroupOverview.ProgressDots"], completed, MinGroup)));
        sb.Append("</p><p><strong>");
        sb.Append(E(string.Format(CultureInfo.CurrentCulture, culture["Leraar.GroupOverview.NeedMore"], need)));
        sb.Append("</strong><br /><span class=\"muted\">");
        sb.Append(E(culture["Leraar.GroupOverview.PrivacyNote"]));
        sb.Append("</span></p></div></div>");
    }

    private static void AppendInterestsColumn(StringBuilder sb, TeacherGroupInsightsDto gi, CultureState culture)
    {
        sb.Append("<div><h3 class=\"sch-group-overview-col__title\">");
        sb.Append(E(culture["Leraar.Group.Interests"]));
        sb.Append("</h3><p class=\"muted sch-group-overview-col__hint\">");
        sb.Append(E(culture["Leraar.GroupOverview.InterestsHint"]));
        sb.Append("</p>");
        var max = gi.CompletedCount;
        foreach (var bar in gi.RiasecBars.Where(b => b.Count > 0).OrderByDescending(b => b.Count))
        {
            sb.Append("<div class=\"sch-group-overview-hb\"><span>");
            sb.Append(E(culture[bar.KidLabelKey]));
            sb.Append("</span>");
            AppendDots(sb, bar.Count, max);
            sb.Append("<span class=\"muted tabular\">");
            sb.Append(bar.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(" van ");
            sb.Append(max.ToString(CultureInfo.InvariantCulture));
            sb.Append("</span></div>");
        }

        sb.Append("</div>");
    }

    private static void AppendDriversColumn(StringBuilder sb, TeacherGroupInsightsDto gi, CultureState culture)
    {
        sb.Append("<div><h3 class=\"sch-group-overview-col__title\">");
        sb.Append(E(culture["Leraar.Group.Drivers"]));
        sb.Append("</h3><p class=\"muted sch-group-overview-col__hint\">");
        sb.Append(E(culture["Leraar.GroupOverview.DriversHint"]));
        sb.Append("</p>");
        foreach (var item in gi.TopValues.Where(v => v.Count > 0))
        {
            sb.Append("<span class=\"sch-result-pill\">");
            sb.Append(E(PupilDimensionText.Value(culture, item.Key)));
            sb.Append(" <strong class=\"tabular\">");
            sb.Append(item.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append("</strong></span>");
        }

        sb.Append("</div>");
    }

    private static void AppendDreamJobsColumn(StringBuilder sb, TeacherGroupInsightsDto gi, CultureState culture)
    {
        sb.Append("<div><h3 class=\"sch-group-overview-col__title\">");
        sb.Append(E(culture["Leraar.Group.DreamJobs"]));
        sb.Append("</h3><p class=\"muted sch-group-overview-col__hint\">");
        sb.Append(E(culture["Leraar.GroupOverview.DreamJobsHint"]));
        sb.Append("</p>");
        foreach (var job in gi.DreamJobs.Where(j => j.Count > 0))
        {
            sb.Append("<span class=\"sch-result-pill\">");
            sb.Append(E(PupilDreamJobText.Label(culture, job.Key)));
            sb.Append(" <strong class=\"tabular\">");
            sb.Append(job.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append("</strong></span>");
        }

        if (gi.UndecidedDreamJobCount > 0)
        {
            sb.Append("<span class=\"sch-result-pill\">");
            sb.Append(E(culture["Leraar.DreamJobs.Undecided"]));
            sb.Append(" <strong class=\"tabular\">");
            sb.Append(gi.UndecidedDreamJobCount.ToString(CultureInfo.InvariantCulture));
            sb.Append("</strong></span>");
        }

        sb.Append("</div>");
    }

    private static void AppendDots(StringBuilder sb, int filled, int total)
    {
        sb.Append("<span class=\"sch-group-overview-dots\" aria-hidden=\"true\">");
        var cap = Math.Max(total, 1);
        for (var i = 0; i < cap; i++)
        {
            sb.Append("<span class=\"sch-group-dot");
            if (i < filled)
            {
                sb.Append(" is-filled");
            }

            sb.Append("\"></span>");
        }

        sb.Append("</span>");
    }

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");
}
