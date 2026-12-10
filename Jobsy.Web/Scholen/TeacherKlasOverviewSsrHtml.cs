using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>SSR body HTML for teacher class overview (no Blazor).</summary>
public static class TeacherKlasOverviewSsrHtml
{
    public static string BuildBody(
        Guid classId,
        TeacherClassOverviewDto overview,
        int pendingTotal,
        IReadOnlyList<TeacherCodeRowDto> pendingPreview,
        TeacherMboHboGroupChartsDto? mboCharts,
        CultureState culture)
    {
        var sb = new StringBuilder();
        if (!string.IsNullOrWhiteSpace(overview.RetentionBanner))
        {
            sb.Append("<p class=\"sch-banner-info\">");
            sb.Append(E(overview.RetentionBanner));
            sb.Append("</p>");
        }

        sb.Append("<header class=\"sch-page-header\"><h1>Klas ");
        sb.Append(E(overview.ClassName));
        sb.Append("</h1><p class=\"muted\">");
        if (SchoolLevelRules.IsPrimary(overview.Level))
        {
            sb.Append(E(SchoolLevelRules.YearLabel(overview.Level, overview.Year)));
        }
        else
        {
            sb.Append(E(culture[SchoolLevelRules.LabelKey(overview.Level)]));
            sb.Append(" · ");
            sb.Append(E(SchoolLevelRules.YearLabel(overview.Level, overview.Year)));
            sb.Append(" · <span class=\"sch-pill ");
            sb.Append(overview.QuestionSet == PupilQuestionSet.Groep78 ? "sch-pill--ok" : "sch-pill--muted");
            sb.Append("\">");
            sb.Append(E(SchoolLevelRules.QuestionSetPillLabel(overview.QuestionSet)));
            sb.Append("</span>");
        }

        sb.Append(" · ");
        sb.Append(E(overview.SchoolYearLabel));
        sb.Append(" · ");
        sb.Append(E(DutchCount.Format(overview.CodeCount, "code", "codes")));
        sb.Append("</p>");
        if (overview.TestWindow == TestWindowState.Open && overview.TestWindowClosesOn is DateOnly until)
        {
            sb.Append("<p class=\"sch-pill sch-pill--ok\">");
            sb.Append(E(culture["School.TestWindow.StatusOpen"]));
            sb.Append(" · ");
            sb.Append(E(culture["School.TestWindow.Until"]));
            sb.Append(' ');
            sb.Append(until.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
            sb.Append("</p>");
        }

        sb.Append("<div class=\"sch-admin-toolbar sch-toolbar-wrap\">");
        if (overview.QuestionSet == PupilQuestionSet.MboHbo)
        {
            sb.Append("<a class=\"btn-compact\" href=\"");
            sb.Append($"/leraar/klas/{classId:D}/mbo-hbo");
            sb.Append("\">MBO/HBO voortgang</a>");
        }

        sb.Append("<a class=\"btn-compact\" href=\"");
        sb.Append($"/leraar/klas/{classId:D}/testvenster");
        sb.Append("\">");
        sb.Append(E(culture["School.Col.Window"]));
        sb.Append("</a><a class=\"btn-compact btn-compact--gold\" href=\"");
        sb.Append($"/leraar/klas/{classId:D}/exporteren");
        sb.Append("\">");
        sb.Append(E(culture["Leraar.Nav.Export"]));
        sb.Append("</a></div></header>");

        AppendClassStatusCard(sb, classId, overview, culture);
        AppendKpis(sb, overview, culture);
        AppendCharts(sb, overview, mboCharts, culture);

        if (pendingTotal > 0)
        {
            AppendPendingBanner(sb, classId, pendingTotal, pendingPreview, culture);
        }

        AppendCodesTable(sb, classId, overview, culture);
        if (overview.QuestionSet != PupilQuestionSet.MboHbo)
        {
            TeacherClassGroupOverviewSsrHtml.Append(sb, classId, overview.GroupInsights, culture);
        }
        else
        {
            TeacherGroupInsightsSsrHtml.AppendOverviewInsights(sb, overview.GroupInsights, overview.QuestionSet, culture);
        }

        return sb.ToString();
    }

    private static void AppendClassStatusCard(
        StringBuilder sb,
        Guid classId,
        TeacherClassOverviewDto overview,
        CultureState culture)
    {
        var busyLabel = overview.InProgressCount == 1 ? "is bezig" : "zijn bezig";
        var notStartedLabel = overview.NotStartedCount == 1 ? "moet nog beginnen" : "moeten nog beginnen";
        var summaryKey = overview.CompletedCount == 1
            ? "Leraar.ClassStatus.SummaryOne"
            : "Leraar.ClassStatus.Summary";
        sb.Append("<section class=\"sch-card sch-card--cream sch-class-status\" data-testid=\"leraar-class-status\">");
        sb.Append("<h2>");
        sb.Append(E(culture["Leraar.ClassStatus.Title"]));
        sb.Append("</h2><p class=\"sch-class-status__summary\"><strong>");
        sb.Append(E(string.Format(
            CultureInfo.CurrentCulture,
            culture[summaryKey],
            overview.CompletedCount,
            overview.CodeCount,
            overview.InProgressCount,
            busyLabel,
            overview.NotStartedCount,
            notStartedLabel)));
        sb.Append("</strong></p><div class=\"sch-class-status-tiles\">");
        foreach (var row in overview.CodesPreview)
        {
            var tileClass = row.Status switch
            {
                PupilCodeStatus.Completed => "sch-class-status-tile--done",
                PupilCodeStatus.InProgress => "sch-class-status-tile--busy",
                _ => "sch-class-status-tile--idle"
            };
            var openTag = row.Status == PupilCodeStatus.Completed
                ? $"<a class=\"sch-class-status-tile {tileClass}\" href=\"/leraar/klas/{classId:D}/code/{row.Id:D}\">"
                : $"<div class=\"sch-class-status-tile {tileClass}\">";
            sb.Append(openTag);

            sb.Append("<span class=\"sch-class-status-tile__code\">");
            sb.Append(E(row.DisplayCode));
            sb.Append("</span><span class=\"sch-class-status-tile__state\">");
            sb.Append(E(StatusTileLabel(culture, row.Status)));
            sb.Append("</span>");
            if (row.G78V3MaybeFastFilled)
            {
                sb.Append("<span class=\"sch-g78v3-chip\" data-testid=\"leraar-g78v3-chip\">");
                sb.Append("<i class=\"sch-g78v3-chip__dot\" aria-hidden=\"true\"></i>");
                sb.Append(E(culture["Leraar.G78V3.Chip"]));
                sb.Append("</span>");
            }

            if (row.Status == PupilCodeStatus.Completed)
            {
                sb.Append("</a>");
            }
            else
            {
                sb.Append("</div>");
            }
        }

        sb.Append("</div><div class=\"sch-class-status-legend\">");
        sb.Append("<span><i class=\"sch-class-status-legend__swatch sch-class-status-legend__swatch--done\"></i>");
        sb.Append(E(culture["Leraar.ClassStatus.LegendDone"]));
        sb.Append("</span><span><i class=\"sch-class-status-legend__swatch sch-class-status-legend__swatch--busy\"></i>");
        sb.Append(E(culture["Leraar.ClassStatus.LegendBusy"]));
        sb.Append("</span><span><i class=\"sch-class-status-legend__swatch sch-class-status-legend__swatch--idle\"></i>");
        sb.Append(E(culture["Leraar.ClassStatus.LegendNotStarted"]));
        sb.Append("</span><span><i class=\"sch-g78v3-chip__dot\" aria-hidden=\"true\"></i>");
        sb.Append(E(culture["Leraar.G78V3.Legend"]));
        sb.Append("</span></div></section>");
    }

    private static string StatusTileLabel(CultureState culture, PupilCodeStatus status) => status switch
    {
        PupilCodeStatus.Completed => culture["Leraar.ClassStatus.TileDone"],
        PupilCodeStatus.InProgress => culture["Leraar.Status.Busy"],
        _ => culture["Leraar.Kpi.NotStarted"]
    };

    private static void AppendKpis(StringBuilder sb, TeacherClassOverviewDto overview, CultureState culture)
    {
        sb.Append("<div class=\"sch-kpi-row sch-kpi-row--overview\" data-testid=\"leraar-kpi-row\">");
        AppendKpi(
            sb,
            culture["Leraar.Kpi.Pupils"],
            DutchCount.Format(overview.CodeCount, "leerling", "leerlingen"),
            null);
        var completedSub = culture.Format("Leraar.Kpi.CompletedSub", overview.CompletedCount, overview.CodeCount);
        AppendKpi(
            sb,
            culture["Leraar.Kpi.Completed"],
            $"{overview.CompletedCount}/{overview.CodeCount}",
            $"{overview.CompletedPercent:0}%",
            completedSub,
            "positive");
        AppendKpi(
            sb,
            culture["Leraar.Kpi.InProgress"],
            DutchCount.Format(overview.InProgressCount, "leerling", "leerlingen"),
            null);
        var avg = overview.AverageMinutes is int m ? $"{m} min" : "n.v.t.";
        AppendKpi(sb, culture["Leraar.Kpi.AvgTime"], avg, null);
        sb.Append("</div>");
    }

    private static void AppendKpi(
        StringBuilder sb,
        string label,
        string value,
        string? delta,
        string? subline = null,
        string deltaTone = "neutral")
    {
        sb.Append("<div class=\"ent-kpi-card\"><p class=\"ent-kpi-card__label\">");
        sb.Append(E(label));
        sb.Append("</p><p class=\"ent-kpi-card__value\">");
        sb.Append(E(value));
        sb.Append("</p>");
        if (!string.IsNullOrWhiteSpace(subline))
        {
            sb.Append("<p class=\"ent-kpi-card__subline muted\">");
            sb.Append(E(subline));
            sb.Append("</p>");
        }

        if (!string.IsNullOrWhiteSpace(delta))
        {
            sb.Append("<p class=\"ent-kpi-card__delta ent-kpi-card__delta--");
            sb.Append(E(deltaTone));
            sb.Append("\">");
            sb.Append(E(delta));
            sb.Append("</p>");
        }

        sb.Append("</div>");
    }

    private static void AppendCharts(
        StringBuilder sb,
        TeacherClassOverviewDto overview,
        TeacherMboHboGroupChartsDto? mboCharts,
        CultureState culture)
    {
        var donutSegments = new List<TeacherOverviewChartSvg.Segment>
        {
            new(culture["Leraar.Overview.ProgressLegend.Completed"], overview.CompletedCount, "#33505f"),
            new(culture["Leraar.Overview.ProgressLegend.InProgress"], overview.InProgressCount, "#c4552a"),
            new(culture["Leraar.Overview.ProgressLegend.NotStarted"], overview.NotStartedCount, "#ddd8cf")
        };

        var barTitle = overview.QuestionSet == PupilQuestionSet.MboHbo
            ? culture["Leraar.Overview.Chart.Tests"]
            : culture["Leraar.Overview.Chart.Interests"];
        var barEmpty = overview.QuestionSet == PupilQuestionSet.MboHbo
            ? culture["Leraar.Overview.Chart.Empty"]
            : string.Format(CultureInfo.CurrentCulture, culture["Leraar.Group.Hidden"], overview.GroupInsights.CompletedCount);

        var barItems = BuildBarItems(overview, mboCharts, culture);

        sb.Append("<div class=\"sch-overview-charts\" data-testid=\"leraar-overview-charts\">");
        sb.Append("<section class=\"sch-card sch-chart-card sch-chart-donut\"><h2>");
        sb.Append(E(culture["Leraar.Overview.Chart.Status"]));
        sb.Append("</h2><div class=\"sch-chart-donut__wrap\">");
        sb.Append(TeacherOverviewChartSvg.Donut(donutSegments, culture["Leraar.Overview.Chart.Empty"]));
        sb.Append("<ul class=\"sch-chart-donut__legend\">");
        foreach (var seg in donutSegments)
        {
            sb.Append("<li><span class=\"sch-chart-donut__swatch\" style=\"background:");
            sb.Append(seg.Color);
            sb.Append("\"></span><span>");
            sb.Append(E(seg.Label));
            sb.Append("</span><strong class=\"tabular\">");
            sb.Append(seg.Value.ToString(CultureInfo.InvariantCulture));
            sb.Append("</strong></li>");
        }

        sb.Append("</ul></div></section>");
        sb.Append("<section class=\"sch-card sch-chart-card sch-chart-bars\"><h2>");
        sb.Append(E(barTitle));
        sb.Append("</h2>");
        if (barItems.Count == 0)
        {
            sb.Append("<p class=\"sch-chart-empty\">");
            sb.Append(E(barEmpty));
            sb.Append("</p>");
        }
        else
        {
            sb.Append(TeacherOverviewChartSvg.HorizontalBars(barItems, barEmpty));
        }

        sb.Append("</section></div>");
    }

    private static List<TeacherOverviewChartSvg.BarItem> BuildBarItems(
        TeacherClassOverviewDto overview,
        TeacherMboHboGroupChartsDto? mboCharts,
        CultureState culture)
    {
        if (overview.QuestionSet == PupilQuestionSet.MboHbo)
        {
            return mboCharts?.BlockCompletion
                       .Select(b => new TeacherOverviewChartSvg.BarItem(b.BlockKey, b.CompletedPercent, 100))
                       .ToList()
                   ?? [];
        }

        if (!overview.GroupInsights.Visible || overview.GroupInsights.RiasecBars.Count == 0)
        {
            return [];
        }

        var max = Math.Max(1, overview.GroupInsights.RiasecBars.Max(b => b.Count));
        return overview.GroupInsights.RiasecBars
            .Select(b => new TeacherOverviewChartSvg.BarItem(culture[b.KidLabelKey], b.Count, max))
            .ToList();
    }

    private static void AppendPendingBanner(
        StringBuilder sb,
        Guid classId,
        int pendingTotal,
        IReadOnlyList<TeacherCodeRowDto> pendingPreview,
        CultureState culture)
    {
        sb.Append("<section class=\"sch-card sch-pending-banner\" data-testid=\"leraar-pending-codes\">");
        sb.Append("<div class=\"sch-card__head\"><h2>");
        sb.Append(E(culture["Leraar.Pending.Title"]));
        sb.Append("</h2><a href=\"");
        sb.Append($"/leraar/klas/{classId:D}/codes");
        sb.Append("\">");
        sb.Append(E(culture["Leraar.Codes.All"]));
        sb.Append("</a></div><p class=\"muted\">");
        sb.Append(E(pendingTotal <= pendingPreview.Count
            ? culture.Format("Leraar.Pending.Subtitle", pendingTotal)
            : culture.Format("Leraar.Pending.Partial", pendingPreview.Count, pendingTotal)));
        sb.Append("</p><ul class=\"sch-pending-list\">");
        foreach (var row in pendingPreview)
        {
            sb.Append("<li><a class=\"sch-pending-list__link\" href=\"");
            sb.Append($"/leraar/klas/{classId:D}/code/{row.Id:D}");
            sb.Append("\"><code>");
            sb.Append(E(row.DisplayCode));
            sb.Append("</code><small>");
            sb.Append(E(PendingDetail(culture, row)));
            sb.Append("</small></a>");
            if (row.Status == PupilCodeStatus.NotStarted)
            {
                sb.Append("<span class=\"sch-pill sch-pill--muted\">");
                sb.Append(E(culture["Leraar.Kpi.NotStarted"]));
                sb.Append("</span>");
            }

            sb.Append("</li>");
        }

        sb.Append("</ul></section>");
    }

    private static void AppendCodesTable(
        StringBuilder sb,
        Guid classId,
        TeacherClassOverviewDto overview,
        CultureState culture)
    {
        sb.Append("<section class=\"sch-card sch-codes-table\" data-testid=\"leraar-class-progress\">");
        sb.Append("<div class=\"sch-card__head\"><h2>");
        sb.Append(E(culture["Leraar.Codes.Title"]));
        sb.Append("</h2><a href=\"");
        sb.Append($"/leraar/klas/{classId:D}/codes");
        sb.Append("\">");
        sb.Append(E(culture["Leraar.Codes.All"]));
        sb.Append("</a></div><p class=\"muted\">");
        sb.Append(E(culture["Leraar.Codes.NamesNote"]));
        sb.Append("</p>");
        sb.Append("<div class=\"sch-codes-filter\" data-sch-code-filter>");
        sb.Append("<label class=\"sch-codes-filter__search\"><span class=\"visually-hidden\">");
        sb.Append(E(culture["Leraar.Codes.Filter"]));
        sb.Append("</span><input type=\"search\" class=\"sch-field\" data-sch-code-search placeholder=\"");
        sb.Append(E(culture["Leraar.Codes.Filter"]));
        sb.Append("\" autocomplete=\"off\" /></label><div class=\"sch-codes-filter__chips\" role=\"group\">");
        AppendFilterChip(sb, culture["Leraar.Codes.FilterAll"], "all", isOn: true);
        AppendFilterChip(sb, culture["Leraar.Codes.FilterCompleted"], "completed", isOn: false);
        AppendFilterChip(sb, culture["Leraar.Codes.FilterInProgress"], "inprogress", isOn: false);
        AppendFilterChip(sb, culture["Leraar.Codes.FilterNotStarted"], "notstarted", isOn: false);
        sb.Append("</div></div>");
        sb.Append("<p class=\"sch-codes-table__swipe muted\">");
        sb.Append(E(culture["Leraar.Codes.SwipeHint"]));
        sb.Append("</p><div class=\"ent-data-table-wrap\">");
        if (overview.CodesPreview.Count == 0)
        {
            sb.Append("<p class=\"ent-data-table__state\">");
            sb.Append(E(culture["School.Codes.Empty"]));
            sb.Append("</p>");
        }
        else
        {
            sb.Append("""
                <table class="ent-data-table data-table sch-codes-table__grid"><thead><tr>
                <th scope="col">#</th>
                """);
            sb.Append("<th scope=\"col\">");
            sb.Append(E(culture["School.Col.Code"]));
            sb.Append("</th><th scope=\"col\">");
            sb.Append(E(culture["School.Col.Status"]));
            sb.Append("</th><th scope=\"col\">");
            sb.Append(E(culture["School.Col.Progress"]));
            sb.Append("</th><th scope=\"col\">");
            sb.Append(E(culture["School.Col.LastActive"]));
            sb.Append("</th><th scope=\"col\">");
            sb.Append(E(culture["Leraar.Codes.PassportCol"]));
            sb.Append("</th></tr></thead><tbody>");
            foreach (var row in overview.CodesPreview)
            {
                var filterKey = row.Status switch
                {
                    PupilCodeStatus.Completed => "completed",
                    PupilCodeStatus.InProgress => "inprogress",
                    _ => "notstarted"
                };
                sb.Append("<tr class=\"ent-data-table__row\" data-sch-code-row data-sch-status=\"");
                sb.Append(filterKey);
                sb.Append("\" data-sch-search=\"");
                sb.Append(E($"{row.Number} {row.DisplayCode}".ToLowerInvariant()));
                sb.Append("\"><td class=\"tabular\" data-label=\"#\">");
                sb.Append(row.Number.ToString(CultureInfo.InvariantCulture));
                sb.Append("</td><td data-label=\"");
                sb.Append(E(culture["School.Col.Code"]));
                sb.Append("\"><span class=\"sch-code\">");
                sb.Append(E(row.DisplayCode));
                sb.Append("</span></td><td data-label=\"");
                sb.Append(E(culture["School.Col.Status"]));
                sb.Append("\"><span class=\"sch-pill ");
                sb.Append(StatusPill(row.Status));
                sb.Append("\">");
                sb.Append(E(PupilCodeStatusText.Label(culture, row.Status, row.LastSeenAtUtc)));
                sb.Append("</span></td><td data-label=\"");
                sb.Append(E(culture["School.Col.Progress"]));
                sb.Append("\"><progress class=\"sch-progress-meter\" max=\"");
                sb.Append(row.ProgressTotal.ToString(CultureInfo.InvariantCulture));
                sb.Append("\" value=\"");
                sb.Append(row.ProgressCurrent.ToString(CultureInfo.InvariantCulture));
                sb.Append("\" aria-label=\"");
                sb.Append(E($"{row.ProgressCurrent}/{row.ProgressTotal}"));
                sb.Append("\"></progress><span class=\"tabular muted\">");
                sb.Append(row.ProgressCurrent.ToString(CultureInfo.InvariantCulture));
                sb.Append('/');
                sb.Append(row.ProgressTotal.ToString(CultureInfo.InvariantCulture));
                sb.Append("</span></td><td data-label=\"");
                sb.Append(E(culture["School.Col.LastActive"]));
                sb.Append("\">");
                sb.Append(row.LastSeenAtUtc is DateTime t
                    ? E(SchoolActivityTime.Format(t))
                    : "—");
                sb.Append("</td><td data-label=\"");
                sb.Append(E(culture["Leraar.Codes.PassportCol"]));
                sb.Append("\">");
                if (row.Status == PupilCodeStatus.Completed)
                {
                    sb.Append("<a class=\"btn-compact btn-compact--gold\" href=\"");
                    sb.Append($"/leraar/klas/{classId:D}/code/{row.Id:D}");
                    sb.Append("\">");
                    sb.Append(E(culture["Leraar.Codes.OpenPassport"]));
                    sb.Append("</a>");
                }
                else
                {
                    sb.Append("<span class=\"muted\">");
                    sb.Append(E(culture["Leraar.Codes.PassportLater"]));
                    sb.Append("</span>");
                }

                sb.Append("</td></tr>");
            }

            sb.Append("</tbody></table>");
        }

        sb.Append("</div><p class=\"muted sch-codes-table__foot\">");
        sb.Append(E(culture["Leraar.Codes.NoRanking"]));
        sb.Append("</p></section>");
    }

    private static void AppendFilterChip(StringBuilder sb, string label, string key, bool isOn)
    {
        sb.Append("<button type=\"button\" class=\"sch-filter-chip");
        if (isOn)
        {
            sb.Append(" is-on");
        }

        sb.Append("\" data-sch-code-chip=\"");
        sb.Append(E(key));
        sb.Append("\">");
        sb.Append(E(label));
        sb.Append("</button>");
    }

    private static string PendingDetail(CultureState culture, TeacherCodeRowDto row)
        => row.Status == PupilCodeStatus.NotStarted
            ? culture["Leraar.Pending.NotLoggedIn"]
            : culture.Format("Leraar.Pending.InProgress", row.ProgressCurrent, row.ProgressTotal);

    private static string StatusPill(PupilCodeStatus s) => s switch
    {
        PupilCodeStatus.Completed => "sch-pill--ok",
        PupilCodeStatus.InProgress => "sch-pill--info",
        _ => "sch-pill--muted"
    };

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");
}
