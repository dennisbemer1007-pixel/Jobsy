using System.Net;
using System.Text;
using Jobsy.Core.Rules;
using Jobsy.Web.Components.Candidate.Discovery;
using Jobsy.Web.Components.Candidate.Onboarding;
using Jobsy.Web.Localization;
using Jobsy.Web.Media;
using Jobsy.Web.Onboarding;
using Jobsy.Web.Passport;
namespace Jobsy.Web.Discovery;

internal static class DiscoverySsrShells
{
    internal sealed record OverviewTestRow(
        int Step,
        string TitleKey,
        int Answered,
        int Total,
        string ReportHref,
        string? StartHref,
        string? ShedHref);

    internal sealed record OverviewModel(
        IReadOnlyList<OverviewTestRow> TestRows,
        string? ErrorMessage);

    internal sealed record ShedModel(
        int ShedStep,
        string TestName,
        IReadOnlyList<string> ImpressionLines,
        IReadOnlyList<JourneyTestFlow.DepthOptionSpec> Options,
        int SelectedLevel,
        bool FullyDone,
        string PrimaryLabel,
        bool ShowDiveDeeper);

    internal sealed record TestModel(
        int Step,
        int TargetLevel,
        int ActiveQuestion1Based,
        OnboardingClientStepSeed Seed,
        bool BandComplete,
        string TitleKey,
        string HintKey);

    public static string BuildPage(
        CultureState culture,
        string antiforgeryToken,
        string screen,
        OverviewModel? overview,
        ShedModel? shed,
        TestModel? test,
        string? errorMessage)
    {
        var sb = new StringBuilder();
        sb.Append(overview is not null
            ? "<div class=\"discovery-plain\" data-discovery-ssr=\"1\">"
            : "<div class=\"journey journey-root--ssr\" data-discovery-ssr=\"1\">");

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            sb.Append("<p class=\"state-message state-message--error\" role=\"alert\">");
            sb.Append(WebUtility.HtmlEncode(errorMessage));
            sb.Append("</p>");
        }

        if (overview is not null)
        {
            AppendOverview(sb, culture, overview);
        }
        else if (shed is not null)
        {
            AppendShed(sb, culture, shed, antiforgeryToken);
        }
        else if (test is not null)
        {
            AppendTest(sb, culture, test, antiforgeryToken);
        }
        else if (string.Equals(screen, "klaar", StringComparison.OrdinalIgnoreCase))
        {
            sb.Append("<section class=\"journey-step\"><h1>");
            sb.Append(WebUtility.HtmlEncode(culture["Discovery.End.Title"]));
            sb.Append("</h1><p class=\"journey-step__lead\">");
            sb.Append(WebUtility.HtmlEncode(culture["Discovery.End.Lead"]));
            sb.Append("</p><p><a class=\"btn btn-primary\" href=\"");
            sb.Append(DiscoverySsrUrls.Overview());
            sb.Append("\">");
            sb.Append(WebUtility.HtmlEncode(culture["Discovery.Overview.Back"]));
            sb.Append("</a></p></section>");
        }
        else
        {
            sb.Append("<section class=\"journey-step\"><p class=\"journey-step__lead\">");
            sb.Append(WebUtility.HtmlEncode(culture["Discovery.Start.Lead"]));
            sb.Append("</p><p><a class=\"btn btn-primary\" href=\"");
            sb.Append(DiscoverySsrUrls.Overview());
            sb.Append("\">");
            sb.Append(WebUtility.HtmlEncode(culture["Discovery.Overview.Title"]));
            sb.Append("</a></p></section>");
        }

        sb.Append("</div>");
        return sb.ToString();
    }

    private static void AppendOverview(StringBuilder sb, CultureState culture, OverviewModel model)
    {
        sb.Append("<div class=\"pp-plain\" data-testid=\"discovery-overview-route\"><div class=\"pp-head\"><h1 tabindex=\"-1\">");
        sb.Append(WebUtility.HtmlEncode(culture["Tl.Page.Title"]));
        sb.Append("</h1><p>");
        sb.Append(WebUtility.HtmlEncode(culture["Tl.Page.Lead"]));
        sb.Append("</p></div><section class=\"pp-card\">");
        PlainTestListHtml.Append(sb, culture, ToListRows(model.TestRows), "discovery-tests-list");
        sb.Append("</section><p class=\"pp-more-link\"><a class=\"pp-link\" href=\"/candidate/paspoort\" data-enhance-nav=\"false\">");
        sb.Append(WebUtility.HtmlEncode(culture["Tl.Page.Passport"]));
        sb.Append(" ›</a></p></div>");
    }

    internal static IReadOnlyList<PlainTestListHtml.Row> ToListRows(IReadOnlyList<OverviewTestRow> rows)
        => rows.Select(row =>
        {
            var status = row.Answered >= row.Total
                ? PlainTestListHtml.Status.Done
                : row.Answered > 0 ? PlainTestListHtml.Status.Busy : PlainTestListHtml.Status.Todo;
            var links = new List<PlainTestListHtml.Link>();
            if (row.Answered >= OnboardingWizardCatalog.MiniLevelCount)
            {
                links.Add(new PlainTestListHtml.Link("Tl.Action.Result", row.ReportHref, Primary: row.ShedHref is null));
            }

            if (row.ShedHref is not null)
            {
                links.Add(new PlainTestListHtml.Link("Tl.Action.More", row.ShedHref, Primary: true));
            }
            else if (row.StartHref is not null)
            {
                links.Add(new PlainTestListHtml.Link(
                    row.Answered > 0 ? "Tl.Action.Continue" : "Tl.Action.Start",
                    row.StartHref,
                    Primary: true));
            }

            return new PlainTestListHtml.Row(row.TitleKey, null, status, row.Answered, row.Total, links);
        }).ToList();

    private static void AppendShed(StringBuilder sb, CultureState culture, ShedModel model, string token)
    {
        sb.Append("<section class=\"journey-step journey-shed\" data-testid=\"discovery-shed\">");
        sb.Append("<p class=\"journey-step__eyebrow\">");
        sb.Append(WebUtility.HtmlEncode(model.TestName));
        sb.Append("</p><h1 tabindex=\"-1\">");
        sb.Append(WebUtility.HtmlEncode(culture["Tl.Shed.Title"]));
        sb.Append("</h1><p class=\"journey-step__lead\">");
        sb.Append(WebUtility.HtmlEncode(culture.Format("Discovery.Shed.Lead", model.TestName)));
        sb.Append("</p>");
        if (model.ImpressionLines.Count > 0)
        {
            sb.Append("<ul class=\"journey-shed__gained\">");
            foreach (var line in model.ImpressionLines)
            {
                sb.Append("<li><span aria-hidden=\"true\">✓</span> ");
                sb.Append(WebUtility.HtmlEncode(line));
                sb.Append("</li>");
            }

            sb.Append("</ul>");
        }

        if (!model.FullyDone)
        {
            sb.Append("<fieldset class=\"journey-shed__fieldset\"><legend class=\"journey-q\">");
            sb.Append(WebUtility.HtmlEncode(culture["Discovery.Shed.DeeperLegend"]));
            sb.Append("</legend><div class=\"journey-dive\" role=\"radiogroup\">");
            foreach (var opt in model.Options)
            {
                var selected = model.SelectedLevel == opt.Level;
                sb.Append("<form method=\"post\" action=\"");
                sb.Append(DiscoverySsrUrls.DieptePostPath);
                sb.Append("\" class=\"journey-dive__form\"><input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"");
                sb.Append(WebUtility.HtmlEncode(token));
                sb.Append("\" /><input type=\"hidden\" name=\"shedStep\" value=\"");
                sb.Append(model.ShedStep);
                sb.Append("\" /><input type=\"hidden\" name=\"level\" value=\"");
                sb.Append(opt.Level);
                sb.Append("\" /><button type=\"submit\" class=\"journey-dive__opt");
                if (selected)
                {
                    sb.Append(" is-on");
                }

                if (opt.Disabled)
                {
                    sb.Append(" is-done");
                }

                sb.Append("\" aria-pressed=\"");
                sb.Append(selected ? "true" : "false");
                sb.Append('"');
                if (opt.Disabled)
                {
                    sb.Append(" disabled");
                }

                sb.Append("><b><span class=\"journey-dive__rd\" aria-hidden=\"true\"></span>");
                sb.Append(WebUtility.HtmlEncode(culture[opt.TitleKey]));
                sb.Append("</b><small>");
                sb.Append(WebUtility.HtmlEncode(culture.Format(opt.SubKey, opt.Level)));
                sb.Append("</small></button></form>");
            }

            sb.Append("</div></fieldset>");
        }

        sb.Append("<div class=\"journey-step__foot\"><span class=\"journey-step__sp\"></span>");
        sb.Append("<a class=\"journey-later\" href=\"");
        sb.Append(DiscoverySsrUrls.Overview());
        sb.Append("\" data-enhance-nav=\"false\">");
        sb.Append(WebUtility.HtmlEncode(culture["Discovery.Overview.Back"]));
        sb.Append("</a>");
        if (model.ShowDiveDeeper)
        {
            sb.Append("<form method=\"post\" action=\"");
            sb.Append(DiscoverySsrUrls.DuikPostPath);
            sb.Append("\" style=\"display:inline\"><input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"");
            sb.Append(WebUtility.HtmlEncode(token));
            sb.Append("\" /><input type=\"hidden\" name=\"shedStep\" value=\"");
            sb.Append(model.ShedStep);
            sb.Append("\" /><button type=\"submit\" class=\"btn btn-primary\">");
            sb.Append(WebUtility.HtmlEncode(model.PrimaryLabel));
            sb.Append("</button></form>");
        }

        sb.Append("</div></section>");
    }

    private static void AppendTest(StringBuilder sb, CultureState culture, TestModel model, string token)
    {
        sb.Append("<section class=\"journey-step\" data-testid=\"discovery-test-step\">");
        sb.Append("<p class=\"journey-step__eyebrow\"><span class=\"journey-step__eyebrow-line\">");
        sb.Append(WebUtility.HtmlEncode(culture["Discovery.Zone.Deep"]));
        sb.Append("</span><span class=\"journey-step__eyebrow-step\"> · ");
        sb.Append(WebUtility.HtmlEncode(culture.Format("Discovery.StepOf", model.Step)));
        sb.Append("</span></p><h1 tabindex=\"-1\">");
        sb.Append(WebUtility.HtmlEncode(culture[model.TitleKey]));
        sb.Append("</h1>");

        if (model.BandComplete || model.Seed.MiniQuestions.Count == 0)
        {
            sb.Append("<p>");
            sb.Append(WebUtility.HtmlEncode(culture["Onboarding.MiniAllDone"]));
            sb.Append("</p><div class=\"journey-step__foot\"><a class=\"btn btn-ghost\" href=\"");
            sb.Append(DiscoverySsrUrls.Overview());
            sb.Append("\">");
            sb.Append(WebUtility.HtmlEncode(culture["Discovery.Overview.Back"]));
            sb.Append("</a><form method=\"post\" action=\"");
            sb.Append(DiscoverySsrUrls.Path);
            sb.Append("\"><input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"");
            sb.Append(WebUtility.HtmlEncode(token));
            sb.Append("\" /><input type=\"hidden\" name=\"discoveryAction\" value=\"mini-continue\" /><input type=\"hidden\" name=\"step\" value=\"");
            sb.Append(model.Step);
            sb.Append("\" /><button type=\"submit\" class=\"btn btn-primary\">");
            sb.Append(WebUtility.HtmlEncode(culture["Common.Continue"]));
            sb.Append("</button></form></div>");
        }
        else
        {
            sb.Append("<form method=\"post\" action=\"");
            sb.Append(DiscoverySsrUrls.Path);
            sb.Append("\" class=\"journey-test-form\"><input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"");
            sb.Append(WebUtility.HtmlEncode(token));
            sb.Append("\" /><input type=\"hidden\" name=\"discoveryAction\" value=\"mini-pick\" /><input type=\"hidden\" name=\"step\" value=\"");
            sb.Append(model.Step);
            sb.Append("\" /><input type=\"hidden\" name=\"diepte\" value=\"");
            sb.Append(JourneyTestFlow.DepthQueryValue(model.TargetLevel));
            sb.Append("\" />");
            sb.Append(OnboardingClientStepShells.BuildDiscoveryMiniBlock(
                culture,
                model.Step,
                model.Seed,
                model.ActiveQuestion1Based,
                model.TitleKey,
                model.HintKey));
            sb.Append("</form><div class=\"journey-step__foot\"><a class=\"journey-later\" href=\"");
            sb.Append(DiscoverySsrUrls.Overview());
            sb.Append("\">");
            sb.Append(WebUtility.HtmlEncode(culture["Discovery.Overview.Back"]));
            sb.Append("</a></div>");
        }

        sb.Append("</section>");
    }

}
