using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>SSR HTML for the parent questions, and for the card and the comparison on <c>/ouder</c>.</summary>
public static class OuderParentQuestionnaireSsrHtml
{
    public const string PagePath = "/ouder/vragenlijst";
    public const string AnswerPath = "/ouder/vragenlijst/antwoord";
    public const string ErasePath = "/ouder/vragenlijst/wissen";
    public const string ConversationCardPath = "/ouder/gesprekskaart/pdf";
    public const string ComparisonHref = "/ouder#samen";

    public static string QuestionHref(int number) => string.Create(CultureInfo.InvariantCulture, $"{PagePath}?vraag={number}");

    /// <summary>Card above the passport: start, go on, or read what both see. Empty when there is nothing to ask.</summary>
    public static string RenderCard(
        CultureState culture,
        ParentQuestionnaireStatusDto? status,
        ParentQuestionnaireComparisonDto? comparison)
    {
        if (status is not { Available: true })
        {
            return "";
        }

        if (comparison is not null)
        {
            return Card(comparison.Headline, comparison.Lead, "", ComparisonHref, culture["Ouder.PQ.Done.Cta"]);
        }

        if (status.Answered > 0)
        {
            return Card(
                culture["Ouder.PQ.Continue.Title"],
                Format(culture["Ouder.PQ.Continue.Lead"], status.Answered, status.Total),
                Progress(status.Answered, status.Total, Format(culture["Ouder.PQ.Continue.Lead"], status.Answered, status.Total)),
                PagePath,
                culture["Ouder.PQ.Continue.Cta"]);
        }

        var pills = $"""
            <ul class="ouder-pq-pills"><li>{E(Format(culture["Ouder.PQ.Invite.Pill.Count"], status.Total))}</li><li>{E(culture["Ouder.PQ.Invite.Pill.NoWrong"])}</li><li>{E(culture["Ouder.PQ.Invite.Pill.Passport"])}</li></ul>
            """;
        return Card(culture["Ouder.PQ.Invite.Title"], culture["Ouder.PQ.Invite.Lead"], pills, PagePath, culture["Ouder.PQ.Invite.Cta"]);

        string Card(string title, string lead, string extra, string href, string cta) => $"""
            <section class="ouder-pq ouder-pq-invite" aria-labelledby="ouder-pq-invite-title" data-testid="ouder-pq-card">
            <p class="ouder-pq-kicker">{E(culture["Ouder.PQ.Invite.Kicker"])}</p>
            <h2 id="ouder-pq-invite-title">{E(title)}</h2>
            <p>{E(lead)}</p>
            {extra}
            <a class="btn-primary" href="{E(href)}">{E(cta)}</a>
            </section>
            """;
    }

    public static string RenderQuestion(CultureState culture, ParentQuestionnaireQuestionDto q, string antiforgeryHtml)
    {
        var progress = Format(culture["Ouder.PQ.Progress"], q.Number, q.Total);
        var sb = new StringBuilder();
        sb.Append("<div class=\"ouder-pq ouder-pq-page\" data-testid=\"ouder-vragenlijst\">");
        sb.Append($"<a class=\"ouder-pq-back\" href=\"{OuderSsrHtml.PagePath}\"><span aria-hidden=\"true\">←</span> {E(culture["Ouder.PQ.Nav.Passport"])}</a>");
        sb.Append($"<form method=\"post\" action=\"{AnswerPath}\" class=\"ouder-pq-card\">{antiforgeryHtml}");
        sb.Append(CultureInfo.InvariantCulture, $"<input type=\"hidden\" name=\"number\" value=\"{q.Number}\" />");
        sb.Append($"<div class=\"ouder-pq-card__head\"><span>{E(progress)}</span><span class=\"ouder-pq-kicker\">{E(q.Theme)}</span></div>");
        sb.Append(Progress(q.Number, q.Total, progress));
        sb.Append($"<h1 id=\"ouder-pq-question\">{E(q.Question)}</h1>");
        if (q.StatementA.Length > 0)
        {
            sb.Append($"""
                <div class="ouder-pq-sides"><p><b aria-hidden="true">A</b><span><span class="visually-hidden">A: </span>{E(q.StatementA)}</span></p><p><b aria-hidden="true">B</b><span><span class="visually-hidden">B: </span>{E(q.StatementB)}</span></p></div>
                """);
        }

        sb.Append($"<fieldset class=\"ouder-pq-options\" aria-describedby=\"ouder-pq-question\"><legend>{E(q.Lead)}</legend>");
        for (var i = 0; i < q.Options.Count; i++)
        {
            var value = i + 1;
            sb.Append(CultureInfo.InvariantCulture, $"<label><input type=\"radio\" name=\"value\" value=\"{value}\" required{(q.CurrentAnswer == value ? " checked" : "")} /><span>{E(q.Options[i])}</span></label>");
        }

        sb.Append("</fieldset><div class=\"ouder-pq-nav\">");
        if (q.Number > 1)
        {
            sb.Append($"<a class=\"btn-secondary\" href=\"{QuestionHref(q.Number - 1)}\">{E(culture["Ouder.PQ.Nav.Previous"])}</a>");
        }

        sb.Append($"<button type=\"submit\" class=\"btn-primary\">{E(culture[q.Number == q.Total ? "Ouder.PQ.Nav.Finish" : "Ouder.PQ.Nav.Next"])}</button></div>");
        sb.Append($"<p class=\"ouder-pq-note\">{E(culture["Ouder.PQ.Reassurance"])}</p></form></div>");
        return sb.ToString();
    }

    /// <summary>What parent and child each see, below the passport. Biggest differences first.</summary>
    public static string RenderComparison(CultureState culture, ParentQuestionnaireComparisonDto comparison, string antiforgeryHtml)
    {
        var sb = new StringBuilder();
        sb.Append("<section class=\"ouder-pq ouder-pq-together\" id=\"samen\" aria-labelledby=\"samen-titel\" data-testid=\"ouder-vergelijking\">");
        sb.Append($"<p class=\"ouder-pq-kicker\">{E(culture["Ouder.PQ.Result.Title"])}</p>");
        sb.Append($"<h2 id=\"samen-titel\">{E(comparison.Headline)}</h2><p class=\"ouder-pq-lead\">{E(comparison.Lead)}</p>");
        AppendDifferences(ParentComparisonKind.Far, "Ouder.PQ.Result.Far", "far");
        AppendDifferences(ParentComparisonKind.Near, "Ouder.PQ.Result.Near", "near");

        var same = comparison.Items.Where(i => i.Kind == ParentComparisonKind.Same).ToList();
        if (same.Count > 0)
        {
            sb.Append($"<h3>{E(culture["Ouder.PQ.Result.Same"])}</h3><ul class=\"ouder-pq-same\">");
            foreach (var item in same)
            {
                sb.Append($"<li data-dimension=\"{E(item.Id)}\"><b>{E(item.Title)}</b><span>{E(culture["Ouder.PQ.Result.Both"])}: {E(item.Child)}</span></li>");
            }

            sb.Append("</ul>");
        }

        sb.Append($"""
            <div class="ouder-pq-talk"><h3>{E(culture["Ouder.PQ.Talk.Title"])}</h3><p>{E(culture["Ouder.PQ.Talk.Lead"])}</p><p class="ouder-pq-talk__question">{E(comparison.ClosingQuestion)}</p></div>
            <div class="ouder-pq-nav"><a class="btn-primary" href="{ConversationCardPath}?lang={Uri.EscapeDataString(culture.Language)}">{E(culture["Ouder.PQ.Result.Card"])}</a><a class="btn-secondary" href="{QuestionHref(1)}">{E(culture["Ouder.PQ.Result.Edit"])}</a></div>
            <p class="ouder-pq-note">{E(culture["Ouder.PQ.Result.Private"])}</p>
            <details class="ouder-pq-erase"><summary>{E(culture["Ouder.PQ.Erase.Open"])}</summary><form method="post" action="{ErasePath}">{antiforgeryHtml}<input type="hidden" name="confirm" value="true" /><p>{E(culture["Ouder.PQ.Erase.Lead"])}</p><button type="submit" class="btn-secondary">{E(culture["Ouder.PQ.Erase.Confirm"])}</button></form></details>
            </section>
            """);
        return sb.ToString();

        void AppendDifferences(ParentComparisonKind kind, string titleKey, string modifier)
        {
            var items = comparison.Items.Where(i => i.Kind == kind).ToList();
            if (items.Count == 0)
            {
                return;
            }

            sb.Append($"<h3>{E(culture[titleKey])}</h3><div class=\"ouder-pq-differences\">");
            foreach (var item in items)
            {
                sb.Append($"""
                    <article class="ouder-pq-difference ouder-pq-difference--{modifier}" data-dimension="{E(item.Id)}"><h4>{E(item.Title)}</h4><dl>
                    """);
                AppendSide("child", culture["Ouder.PQ.Result.Child"], item.Child, item.ChildPosition);
                AppendSide("parent", culture["Ouder.PQ.Result.Parent"], item.Parent, item.ParentPosition);
                sb.Append($"</dl><p class=\"ouder-pq-table\"><b>{E(culture["Ouder.PQ.Talk.Label"])}</b>{E(item.TalkQuestion)}</p></article>");
            }

            sb.Append("</div>");
        }

        void AppendSide(string who, string label, string words, int position)
            => sb.Append(CultureInfo.InvariantCulture, $"<div class=\"ouder-pq-side ouder-pq-side--{who}\"><dt>{E(label)}</dt><dd>{E(words)}</dd><dd class=\"ouder-pq-track\" aria-hidden=\"true\"><i style=\"--pos:{position / 100d:0.##}\"></i></dd></div>");
    }

    private static string Progress(int value, int max, string label)
        => string.Create(CultureInfo.InvariantCulture, $"<progress class=\"ouder-pq-progress\" value=\"{value}\" max=\"{max}\" aria-label=\"{E(label)}\"></progress>");

    private static string Format(string text, params object[] args) => string.Format(CultureInfo.InvariantCulture, text, args);

    private static string E(string value) => WebUtility.HtmlEncode(value);
}
