using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

public static class OuderParentQuestionnaireSsrHtml
{
    public static string RenderInviteCard(CultureState culture, string childDisplayName)
    {
        var name = string.IsNullOrWhiteSpace(childDisplayName)
            ? culture["Ouder.PQ.ChildPlaceholder"]
            : childDisplayName;
        var title = string.Format(culture["Ouder.PQ.Invite.Title"], name);
        var lead = string.Format(culture["Ouder.PQ.Invite.Lead"], name);
        var pill2 = string.Format(culture["Ouder.PQ.Invite.Pill2"], name);
        var startHref = $"/ouder/vragenlijst?naam={Uri.EscapeDataString(name)}";
        var sb = new StringBuilder();
        sb.Append("<section class=\"ouder-invite\" aria-label=\"Oudervragenlijst\"><div>");
        sb.Append($"<span class=\"ouder-invite__kicker\">{E(culture["Ouder.PQ.Invite.Kicker"])}</span>");
        sb.Append($"<h2>{E(title)}</h2><p>{E(lead)}</p>");
        sb.Append("<div class=\"ouder-invite__pills\">");
        sb.Append($"<span>{E(culture["Ouder.PQ.Invite.Pill1"])}</span>");
        sb.Append($"<span>{E(pill2)}</span>");
        sb.Append($"<span>{E(culture["Ouder.PQ.Invite.Pill3"])}</span></div>");
        sb.Append($"<a class=\"btn-primary\" href=\"{E(startHref)}\">{E(culture["Ouder.PQ.Invite.Cta"])} →</a>");
        sb.Append("</div></section>");
        return sb.ToString();
    }

    public static string RenderQuestionnaire(
        CultureState culture,
        ParentQuestionnaireQuestionDto q,
        string childName,
        string? languageQuery,
        string antiforgeryHtml)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"ouder-pq\" data-testid=\"ouder-vragenlijst\">");
        sb.Append(RenderContextBar(culture, childName, languageQuery));
        sb.Append("<article class=\"ouder-pq-card\">");
        sb.Append("<header class=\"ouder-pq-card__head\">");
        sb.Append($"<span>{E(string.Format(culture["Ouder.PQ.Progress"], q.Index, q.Total))}</span>");
        sb.Append($"<span class=\"ouder-pq-tag\">{E(q.ThemeLabel)} · {E(q.WorldLabel)}</span>");
        sb.Append("</header>");
        var pct = (int)Math.Round((double)(q.Index - 1) / q.Total * 100);
        sb.Append($"<div class=\"ouder-pq-progress\" role=\"progressbar\" aria-valuenow=\"{q.Index}\" aria-valuemin=\"1\" aria-valuemax=\"{q.Total}\"><span style=\"width:{pct}%\"></span></div>");
        sb.Append($"<div class=\"ouder-pq-situation\">{E(q.SituationText)}</div>");
        sb.Append($"<h1 class=\"ouder-pq-question\">{E(q.QuestionText)}</h1>");
        sb.Append("<div class=\"ouder-pq-ab\"><div class=\"ouder-pq-ab__item\"><span class=\"ouder-pq-ab__badge\">A</span><p>");
        sb.Append(E(q.StatementA)).Append("</p></div><div class=\"ouder-pq-ab__item\"><span class=\"ouder-pq-ab__badge\">B</span><p>");
        sb.Append(E(q.StatementB)).Append("</p></div></div>");
        sb.Append($"<p class=\"ouder-pq-scale-label\">{E(string.Format(culture["Ouder.PQ.Scale.Lead"], childName))}</p>");
        sb.Append($"<form method=\"post\" action=\"/ouder/vragenlijst/antwoord\" class=\"ouder-pq-scale-form\">{antiforgeryHtml}");
        sb.Append($"<input type=\"hidden\" name=\"itemId\" value=\"{E(q.ItemId)}\" />");
        sb.Append($"<input type=\"hidden\" name=\"naam\" value=\"{E(childName)}\" />");
        for (var v = 1; v <= 5; v++)
        {
            var label = culture[$"Leerling.G78.Contrast.Answer.{v}"];
            var chk = q.CurrentAnswer == v ? " checked" : "";
            sb.Append($"<label class=\"ouder-pq-scale-opt{(q.CurrentAnswer == v ? " is-selected" : "")}\"><input type=\"radio\" name=\"value\" value=\"{v}\" required{chk} /><span>{E(label)}</span></label>");
        }

        sb.Append("<div class=\"ouder-pq-nav\">");
        if (q.Index > 1)
        {
            var prevId = ParentQuestionnaireCatalog.ItemIdsInOrder[q.Index - 2];
            sb.Append($"<a class=\"btn-secondary\" href=\"/ouder/vragenlijst?item={prevId}&naam={Uri.EscapeDataString(childName)}\">← {E(culture["Ouder.PQ.Nav.Prev"])}</a>");
        }

        sb.Append($"<button type=\"submit\" class=\"btn-primary\">{E(culture["Ouder.PQ.Nav.Next"])} →</button></div></form>");
        sb.Append($"<p class=\"ouder-pq-reassure\">{E(q.ReassuranceNote)}</p></article>");
        sb.Append(RenderDownloads(culture, languageQuery));
        sb.Append("</div>");
        return sb.ToString();
    }

    public static string RenderResult(
        CultureState culture,
        ParentQuestionnaireComparisonDto result,
        string childName,
        string? languageQuery)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"ouder-pq ouder-pq-result\" data-testid=\"ouder-vragenlijst-uitkomst\">");
        sb.Append(RenderContextBar(culture, childName, languageQuery));
        sb.Append("<section class=\"ouder-pq-outcome\">");
        sb.Append($"<span class=\"ouder-pq-outcome__badge\">{E(culture["Ouder.PQ.Result.Badge"])}</span>");
        sb.Append($"<h1>{E(result.SummaryHeadline)}</h1><p>{E(result.SummaryLead)}</p>");
        sb.Append("<div class=\"ouder-pq-stats\">");
        sb.Append($"<div class=\"ouder-pq-stats__same\"><strong>{result.AgreementCount} van {result.Total}</strong><span>{E(culture["Ouder.PQ.Result.SameLabel"])}</span></div>");
        sb.Append($"<div class=\"ouder-pq-stats__diff\"><strong>{result.DifferenceCount} van {result.Total}</strong><span>{E(culture["Ouder.PQ.Result.DiffLabel"])}</span></div>");
        sb.Append("</div></section>");

        if (result.Agreements.Count > 0)
        {
            sb.Append("<section class=\"or-section\"><div class=\"or-section__head\">");
            sb.Append("<span class=\"or-section__badge or-section__badge--same\">Overeenkomsten</span>");
            sb.Append($"<h2>{E(culture["Ouder.PQ.Result.AgreementsTitle"])}</h2>");
            sb.Append($"<p class=\"or-section__lead\">{E(culture["Ouder.PQ.Result.AgreementsLead"])}</p></div><div class=\"or-same-grid\">");
            foreach (var item in result.Agreements)
            {
                sb.Append("<article class=\"or-same-item\">");
                sb.Append($"<div class=\"or-same-item__tag\">{E(item.ThemeTag)}</div>");
                sb.Append($"<h3>{E(item.Title)}</h3><p>{E(item.Note)}</p></article>");
            }

            sb.Append("</div></section>");
        }

        if (result.Differences.Count > 0)
        {
            sb.Append("<section class=\"or-section\"><div class=\"or-section__head\">");
            sb.Append("<span class=\"or-section__badge or-section__badge--diff\">Verschil in beleving</span>");
            sb.Append($"<h2>{E(culture["Ouder.PQ.Result.DifferencesTitle"])}</h2>");
            sb.Append($"<p class=\"or-section__lead\">{E(culture["Ouder.PQ.Result.DifferencesLead"])}</p></div><div class=\"or-diff-list\">");
            var n = 1;
            foreach (var item in result.Differences)
            {
                sb.Append("<article class=\"or-diff-item\">");
                sb.Append($"<h3>{n}. {E(item.Title)}</h3><div class=\"or-compare-row\">");
                sb.Append(RenderPick(item.SubjectPick));
                sb.Append(RenderPick(item.ObserverPick));
                sb.Append($"</div><p class=\"or-diff-note\">{E(item.Note)}</p></article>");
                n++;
            }

            sb.Append("</div></section>");
        }

        sb.Append("<section class=\"or-section\"><div class=\"or-section__head\">");
        sb.Append("<span class=\"or-section__badge or-section__badge--talk\">Samen praten</span>");
        sb.Append($"<h2>{E(culture["Ouder.PQ.Result.TalkTitle"])}</h2>");
        sb.Append($"<p class=\"or-section__lead\">{E(culture["Ouder.PQ.Result.TalkLead"])}</p></div><ul class=\"or-talk-list\">");
        foreach (var talk in result.TalkStarters)
        {
            sb.Append($"<li><span>{E(talk.Topic)}</span>{E(talk.Question)}</li>");
        }

        sb.Append("</ul></section>");
        var pdfQuery = PdfQuery(languageQuery, childName);
        sb.Append($"<p class=\"or-keep-note\">{E(result.KeepPasportNote)}</p>");
        sb.Append("<div class=\"or-keep-actions\">");
        sb.Append($"<a class=\"btn-primary\" href=\"/ouder/gesprekskaart/pdf{pdfQuery}\">{E(culture["Ouder.PQ.Result.Pdf"])}</a>");
        sb.Append($"<a class=\"btn-secondary\" href=\"/ouder\">{E(culture["Ouder.PQ.Nav.BackPassport"])}</a></div>");
        sb.Append(RenderDownloads(culture, languageQuery));
        sb.Append("</div>");
        return sb.ToString();
    }

    private static string RenderPick(ParentQuestionnaireComparisonPickDto pick)
        => $"<div class=\"or-pick\"><div class=\"or-pick__who\">{E(pick.WhoLabel)}</div><div class=\"or-pick__choice\">{E(pick.ChoiceLabel)}</div><div class=\"or-pick__quote\">{E(pick.Quote)}</div></div>";

    private static string RenderContextBar(CultureState culture, string childName, string? languageQuery)
        => $"""
            <div class="ouder-pq-context">
            <div><strong>{E(string.Format(culture["Ouder.PQ.List.Title"], childName))}</strong></div>
            <a class="btn-secondary" href="/ouder{BuildLangQuery(languageQuery)}">← {E(culture["Ouder.PQ.Nav.BackPassport"])}</a>
            </div>
            """;

    private static string RenderDownloads(CultureState culture, string? languageQuery)
    {
        var q = BuildLangQuery(languageQuery);
        return $"""
            <nav class="lp-g78-paspoort-actions ouder-downloads" aria-label="{E(culture["Ouder.Downloads.Aria"])}">
            <a class="btn-secondary" href="/ouder/uitloggen">{E(culture["Ouder.Passport.OtherCode"])}</a>
            <a class="btn-secondary" href="/ouder/pdf{q}">{E(culture["Ouder.Passport.Pdf"])}</a>
            <a class="btn-secondary" href="/ouder/antwoorden/pdf{q}">{E(culture["Ouder.Answers.Pdf"])}</a>
            </nav>
            """;
    }

    private static string PdfQuery(string? languageQuery, string childName)
    {
        var parts = new List<string> { $"naam={Uri.EscapeDataString(childName)}" };
        if (!string.IsNullOrWhiteSpace(languageQuery))
        {
            parts.Add($"lang={Uri.EscapeDataString(languageQuery)}");
        }

        return "?" + string.Join("&", parts);
    }

    private static string BuildLangQuery(string? languageQuery)
        => string.IsNullOrWhiteSpace(languageQuery) ? "" : $"?lang={Uri.EscapeDataString(languageQuery)}";

    private static string E(string value) => WebUtility.HtmlEncode(value);
}
