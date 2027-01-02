using System.Net;
using System.Text;
using Jobsy.Web.Components.Candidate;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Passport;

/// <summary>Plain list of the candidate's tests with status; shared by the Tests page and the paspoort "Mijn tests" page.</summary>
internal static class PlainTestListHtml
{
    internal enum Status
    {
        Done,
        Busy,
        Todo
    }

    internal sealed record Link(string LabelKey, string Href, bool Primary);

    internal sealed record Row(string TitleKey, string? QuestionKey, Status Status, int Answered, int Total, IReadOnlyList<Link> Links);

    internal static void Append(StringBuilder sb, CultureState culture, IReadOnlyList<Row> rows, string testId)
    {
        sb.Append("<ol class=\"pp-steps pp-tests\" data-testid=\"");
        sb.Append(testId);
        sb.Append("\">");
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var (liClass, tagClass) = row.Status switch
            {
                Status.Done => ("is-done", "pp-tag--done"),
                Status.Busy => ("is-now", "pp-tag--now"),
                _ => ("is-later", "pp-tag--later")
            };
            sb.Append("<li class=\"").Append(liClass).Append("\"><span class=\"pp-num\" aria-hidden=\"true\">");
            sb.Append(row.Status == Status.Done ? "✓" : (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
            sb.Append("</span><div><h3>");
            sb.Append(WebUtility.HtmlEncode(culture[row.TitleKey]));
            sb.Append("</h3>");
            if (!string.IsNullOrWhiteSpace(row.QuestionKey))
            {
                sb.Append("<p>").Append(WebUtility.HtmlEncode(culture[row.QuestionKey])).Append("</p>");
            }

            sb.Append("</div><div class=\"pp-act\"><span class=\"pp-tag ").Append(tagClass).Append("\">");
            sb.Append(WebUtility.HtmlEncode(StatusText(culture, row)));
            sb.Append("</span>");
            foreach (var link in row.Links)
            {
                sb.Append("<a class=\"pp-btn pp-btn--sm");
                if (!link.Primary)
                {
                    sb.Append(" pp-btn--soft");
                }

                sb.Append("\" href=\"").Append(WebUtility.HtmlEncode(link.Href)).Append("\" data-enhance-nav=\"false\">");
                sb.Append(WebUtility.HtmlEncode(culture[link.LabelKey]));
                sb.Append("</a>");
            }

            sb.Append("</div></li>");
        }

        sb.Append("</ol>");
    }

    internal static string StatusText(CultureState culture, Row row) => row.Status switch
    {
        Status.Done => culture["Tl.Status.Done"],
        Status.Busy => culture.Format("Tl.Status.Busy", row.Answered, row.Total),
        _ => culture["Tl.Status.Todo"]
    };

    /// <summary>Rows for the paspoort "Mijn tests" page, from the same tiles the old tests tab used.</summary>
    internal static IReadOnlyList<Row> FromOverview(TestsOverviewBuilder.OverviewModel model)
        => model.Tiles.Select(tile =>
        {
            var status = tile.FreeDone
                ? Status.Done
                : tile.FreeAnswered > 0 ? Status.Busy : Status.Todo;
            var label = tile.Action switch
            {
                TestsOverviewBuilder.RowAction.Report => "Tl.Action.Result",
                TestsOverviewBuilder.RowAction.Extended => "Tl.Action.More",
                TestsOverviewBuilder.RowAction.Continue => "Tl.Action.Continue",
                _ => "Tl.Action.Start"
            };
            var links = new List<Link> { new(label, TestsOverviewBuilder.ActionHref(tile), Primary: tile.Action != TestsOverviewBuilder.RowAction.Report) };
            if (tile.Action == TestsOverviewBuilder.RowAction.Extended && tile.FreeDone)
            {
                links.Insert(0, new Link("Tl.Action.Result", tile.Href, Primary: false));
            }

            return new Row(tile.TitleKey, tile.QuestionKey, status, tile.FreeAnswered, tile.FreeTotal, links);
        }).ToList();
}
