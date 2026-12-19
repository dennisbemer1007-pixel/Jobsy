using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>SSR blocks for the parent 20-question flow on /ouder.</summary>
public static class OuderParentQuestionnaireSsrHtml
{
    public static string RenderInviteCard(
        CultureState culture,
        PupilG78PassportWebDto passport,
        ParentQuestionnairePortalDto portal)
    {
        if (!portal.FeatureEnabled || !portal.Eligible)
        {
            return "";
        }

        var name = string.IsNullOrWhiteSpace(passport.DisplayName) ? culture["Ouder.Questionnaire.ChildFallback"] : passport.DisplayName;
        var title = culture["Ouder.Questionnaire.Invite.Title"].Replace("{name}", name, StringComparison.Ordinal);
        var href = portal.Completed ? "/ouder/uitkomst" : "/ouder/vragenlijst?v=1";
        var button = portal.Completed ? culture["Ouder.Questionnaire.Invite.ViewResult"] : culture["Ouder.Questionnaire.Invite.Start"];
        return $"""
            <section class="ouder-invite" data-testid="ouder-parent-invite">
              <div>
                <div class="ouder-invite__kicker">{E(culture["Ouder.Questionnaire.Invite.Kicker"])}</div>
                <h2>{E(title)}</h2>
                <p>{E(culture["Ouder.Questionnaire.Invite.Lead"])}</p>
                <div class="ouder-invite__pills">
                  <span>{E(culture["Ouder.Questionnaire.Invite.Pill.Questions"])}</span>
                  <span>{E(culture["Ouder.Questionnaire.Invite.Pill.Passport"])}</span>
                  <span>{E(culture["Ouder.Questionnaire.Invite.Pill.NoWrong"])}</span>
                </div>
                <a class="btn-primary" href="{E(href)}">{E(button)} →</a>
              </div>
              <div class="ouder-invite__side" aria-hidden="true">
                <img class="ouder-invite__lobster" src="/images/leerling-paspoort-g78/g78-coach-koraalrif.png" width="92" height="92" alt="" />
              </div>
            </section>
            """;
    }

    public static string RenderSubBar(CultureState culture, PupilG78PassportWebDto passport, string pageTitle, bool showBackToPassport)
    {
        var name = string.IsNullOrWhiteSpace(passport.DisplayName) ? culture["Ouder.Questionnaire.ChildFallback"] : passport.DisplayName;
        var sb = new StringBuilder();
        sb.Append("<div class=\"ouder-subbar\"><div class=\"ouder-subbar__who\"><strong>");
        sb.Append(E(pageTitle.Replace("{name}", name, StringComparison.Ordinal)));
        sb.Append("</strong> · ");
        sb.Append(E(passport.ClassLabel));
        sb.Append(" · ");
        sb.Append(E(passport.SchoolName));
        sb.Append(" <span class=\"lp-g78__code\">");
        sb.Append(E(passport.DisplayCode));
        sb.Append("</span></div>");
        if (showBackToPassport)
        {
            sb.Append("<a class=\"ouder-subbar__back\" href=\"/ouder\">← ");
            sb.Append(E(culture["Ouder.Questionnaire.BackToPassport"]));
            sb.Append("</a>");
        }

        sb.Append("</div>");
        return sb.ToString();
    }

    public static string RenderQuestionnaire(
        CultureState culture,
        PupilG78PassportWebDto passport,
        ParentQuestionnaireQuestionDto q,
        string antiforgeryHtml)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"ll-reis\" data-testid=\"ouder-parent-questionnaire\">");
        sb.Append(RenderSubBar(culture, passport, culture["Ouder.Questionnaire.Flow.Title"], showBackToPassport: true));
        sb.Append("<form method=\"post\" action=\"/ouder/vragenlijst\" class=\"oq-card\">");
        sb.Append(antiforgeryHtml);
        sb.Append("<input type=\"hidden\" name=\"v\" value=\"");
        sb.Append(q.DisplayNumber);
        sb.Append("\" />");
        sb.Append("<div class=\"oq-progress-top\"><span class=\"oq-step-label\">");
        sb.Append(E(culture["Ouder.Questionnaire.Progress"].Replace("{current}", q.DisplayNumber.ToString(), StringComparison.Ordinal).Replace("{total}", q.TotalQuestions.ToString(), StringComparison.Ordinal)));
        sb.Append("</span><span class=\"oq-theme-badge\">");
        sb.Append(E(q.ThemeBadge));
        sb.Append("</span></div><div class=\"oq-bar-track\" role=\"presentation\"><div class=\"oq-bar-fill\" style=\"--oq-fill:");
        sb.Append(q.DisplayNumber);
        sb.Append(";--oq-total:");
        sb.Append(q.TotalQuestions);
        sb.Append("\"></div></div><div class=\"oq-situation\"><strong>");
        sb.Append(E(culture["Ouder.Questionnaire.SituationPrefix"]));
        sb.Append("</strong> ");
        sb.Append(E(q.SituationPrompt.StartsWith("Stel je voor:", StringComparison.Ordinal) ? q.SituationPrompt["Stel je voor:".Length..].Trim() : q.SituationPrompt));
        sb.Append("</div><h2 class=\"oq-prompt\">");
        sb.Append(E(q.PromptHeading));
        sb.Append("</h2><div class=\"oq-ab-grid\"><div class=\"oq-ab-box\"><span class=\"oq-ab-letter\">A</span><p>");
        sb.Append(E(q.ParentOptionA));
        sb.Append("</p></div><div class=\"oq-ab-box oq-ab-box--active\"><span class=\"oq-ab-letter\">B</span><p>");
        sb.Append(E(q.ParentOptionB));
        sb.Append("</p></div></div><p class=\"oq-scale-label\">");
        sb.Append(E(culture["Ouder.Questionnaire.Scale.Lead"]));
        sb.Append("</p><div class=\"oq-scale-list\" role=\"radiogroup\">");
        foreach (var opt in q.ScaleOptions)
        {
            var id = $"scale-{opt.Value}";
            var active = q.CurrentAnswer == opt.Value ? " oq-scale-option--active" : "";
            sb.Append("<label class=\"oq-scale-option");
            sb.Append(active);
            sb.Append("\" for=\"");
            sb.Append(id);
            sb.Append("\"><input id=\"");
            sb.Append(id);
            sb.Append("\" type=\"radio\" name=\"answer\" value=\"");
            sb.Append(opt.Value);
            sb.Append('"');
            if (q.CurrentAnswer == opt.Value)
            {
                sb.Append(" checked");
            }

            sb.Append(" required /><span>");
            sb.Append(E(opt.Label));
            sb.Append("</span></label>");
        }

        sb.Append("</div><p class=\"oq-reassure\">");
        sb.Append(E(culture["Ouder.Questionnaire.Reassure"]));
        sb.Append("</p><div class=\"oq-nav\">");
        if (q.HasPrevious)
        {
            sb.Append("<a class=\"btn-secondary\" href=\"/ouder/vragenlijst?v=");
            sb.Append(q.DisplayNumber - 1);
            sb.Append("\">← ");
            sb.Append(E(culture["Ouder.Questionnaire.Prev"]));
            sb.Append("</a>");
        }

        sb.Append("<button type=\"submit\" class=\"btn-primary\">");
        sb.Append(E(q.HasNext ? culture["Ouder.Questionnaire.Next"] : culture["Ouder.Questionnaire.Finish"]));
        sb.Append(" →</button></div></form></div>");
        return sb.ToString();
    }

    public static string RenderOutcome(CultureState culture, PupilG78PassportWebDto passport, ParentQuestionnaireComparisonPortalDto model, string? languageQuery)
    {
        var pdf = string.IsNullOrWhiteSpace(languageQuery) ? "/ouder/gesprekskaart/pdf" : $"/ouder/gesprekskaart/pdf?lang={Uri.EscapeDataString(languageQuery)}";
        var sb = new StringBuilder();
        sb.Append("<div class=\"ll-reis\" data-testid=\"ouder-parent-outcome\">");
        sb.Append(RenderSubBar(culture, passport, culture["Ouder.Questionnaire.Result.Title"], showBackToPassport: true));
        sb.Append("<section class=\"or-hero\"><div class=\"or-hero__kicker\">");
        sb.Append(E(culture["Ouder.Questionnaire.Result.Kicker"]));
        sb.Append("</div><h1>");
        sb.Append(E(model.SummaryHeadline));
        sb.Append("</h1><p>");
        sb.Append(E(model.SummaryLead));
        sb.Append("</p><div class=\"or-stats\"><div class=\"or-stat or-stat--ok\"><strong>");
        sb.Append(model.AgreementCount);
        sb.Append(' ');
        sb.Append(E(culture["Ouder.Questionnaire.Result.Of"]));
        sb.Append(' ');
        sb.Append(model.TotalQuestions);
        sb.Append("</strong><span>");
        sb.Append(E(culture["Ouder.Questionnaire.Result.Same"]));
        sb.Append("</span></div><div class=\"or-stat or-stat--diff\"><strong>");
        sb.Append(model.DifferenceCount);
        sb.Append(' ');
        sb.Append(E(culture["Ouder.Questionnaire.Result.Of"]));
        sb.Append(' ');
        sb.Append(model.TotalQuestions);
        sb.Append("</strong><span>");
        sb.Append(E(culture["Ouder.Questionnaire.Result.Different"]));
        sb.Append("</span></div></div></section>");

        if (model.Agreements.Count > 0)
        {
            sb.Append("<section class=\"or-section\"><div class=\"or-section__head\"><span class=\"or-section__badge or-section__badge--same\">");
            sb.Append(E(culture["Ouder.Questionnaire.Result.Agreements.Badge"]));
            sb.Append("</span><h2>");
            sb.Append(E(culture["Ouder.Questionnaire.Result.Agreements.Title"]));
            sb.Append("</h2><p class=\"or-section__lead\">");
            sb.Append(E(culture["Ouder.Questionnaire.Result.Agreements.Lead"]));
            sb.Append("</p></div><div class=\"or-same-grid\">");
            foreach (var a in model.Agreements.Take(6))
            {
                sb.Append("<article class=\"or-same-item\"><div class=\"or-same-item__tag\">");
                sb.Append(E(a.SectionTag));
                sb.Append("</div><h3>");
                sb.Append(E(a.Title));
                sb.Append("</h3><p>");
                sb.Append(E(a.Body));
                sb.Append("</p></article>");
            }

            sb.Append("</div></section>");
        }

        if (model.Differences.Count > 0)
        {
            sb.Append("<section class=\"or-section\"><div class=\"or-section__head\"><span class=\"or-section__badge or-section__badge--diff\">");
            sb.Append(E(culture["Ouder.Questionnaire.Result.Differences.Badge"]));
            sb.Append("</span><h2>");
            sb.Append(E(culture["Ouder.Questionnaire.Result.Differences.Title"]));
            sb.Append("</h2><p class=\"or-section__lead\">");
            sb.Append(E(culture["Ouder.Questionnaire.Result.Differences.Lead"]));
            sb.Append("</p></div><div class=\"or-diff-list\">");
            foreach (var d in model.Differences)
            {
                sb.Append("<article class=\"or-diff-item\"><h3>");
                sb.Append(E(d.Title));
                sb.Append("</h3><div class=\"or-compare-row\"><div class=\"or-pick\"><div class=\"or-pick__who\">");
                sb.Append(E(culture["Ouder.Questionnaire.Result.ChildChoice"]));
                sb.Append("</div><div class=\"or-pick__choice\">");
                sb.Append(E(d.ChildChoiceLabel));
                sb.Append("</div><div class=\"or-pick__quote\">");
                sb.Append(E(d.ChildQuote));
                sb.Append("</div></div><div class=\"or-pick\"><div class=\"or-pick__who\">");
                sb.Append(E(culture["Ouder.Questionnaire.Result.ParentChoice"]));
                sb.Append("</div><div class=\"or-pick__choice\">");
                sb.Append(E(d.ParentChoiceLabel));
                sb.Append("</div><div class=\"or-pick__quote\">");
                sb.Append(E(d.ParentQuote));
                sb.Append("</div></div></div><p class=\"or-diff-note\">");
                sb.Append(E(d.Note));
                sb.Append("</p></article>");
            }

            sb.Append("</div></section>");
        }

        if (model.ConversationStarters.Count > 0)
        {
            sb.Append("<section class=\"or-section\"><div class=\"or-section__head\"><span class=\"or-section__badge or-section__badge--talk\">");
            sb.Append(E(culture["Ouder.Questionnaire.Result.Talk.Badge"]));
            sb.Append("</span><h2>");
            sb.Append(E(culture["Ouder.Questionnaire.Result.Talk.Title"]));
            sb.Append("</h2><p class=\"or-section__lead\">");
            sb.Append(E(culture["Ouder.Questionnaire.Result.Talk.Lead"]));
            sb.Append("</p></div><ul class=\"or-talk-list\">");
            foreach (var t in model.ConversationStarters)
            {
                sb.Append("<li><span>");
                sb.Append(E(t.Category));
                sb.Append("</span> ");
                sb.Append(E(t.Question));
                sb.Append("</li>");
            }

            sb.Append("</ul></section>");
        }

        sb.Append("<div class=\"or-keep-note\"><p><strong>");
        sb.Append(E(culture["Ouder.Questionnaire.Result.KeepBold"]));
        sb.Append("</strong> ");
        sb.Append(E(culture["Ouder.Questionnaire.Result.Keep"]));
        sb.Append("</p><div class=\"or-keep-actions\"><a class=\"btn-primary\" href=\"");
        sb.Append(E(pdf));
        sb.Append("\">");
        sb.Append(E(culture["Ouder.Questionnaire.Result.Pdf"]));
        sb.Append("</a><a class=\"btn-secondary\" href=\"/ouder\">");
        sb.Append(E(culture["Ouder.Questionnaire.BackToPassport"]));
        sb.Append("</a><form method=\"post\" action=\"/ouder/vragenlijst/opnieuw\" style=\"display:inline\">");
        sb.Append("<button type=\"submit\" class=\"btn-secondary\">");
        sb.Append(E(culture["Ouder.Questionnaire.Restart"]));
        sb.Append("</button></form></div></div>");
        sb.Append(OuderPassportDownloads(culture, languageQuery));
        sb.Append("</div>");
        return sb.ToString();
    }

    public static string OuderPassportDownloads(CultureState culture, string? languageQuery)
    {
        var passportPdf = PdfHref("/ouder/pdf", languageQuery);
        var answersPdf = PdfHref("/ouder/antwoorden/pdf", languageQuery);
        return $"""
            <nav class="lp-g78-paspoort-actions ouder-downloads" aria-label="{E(culture["Ouder.Downloads.Aria"])}">
            <a class="btn-secondary" href="/ouder/uitloggen">{E(culture["Ouder.Passport.OtherCode"])}</a>
            <a class="btn-secondary" href="{E(passportPdf)}">{E(culture["Ouder.Passport.Pdf"])}</a>
            <a class="btn-secondary" href="{E(answersPdf)}">{E(culture["Ouder.Answers.Pdf"])}</a>
            </nav>
            """;
    }

    private static string PdfHref(string path, string? languageQuery)
        => string.IsNullOrWhiteSpace(languageQuery) ? path : $"{path}?lang={Uri.EscapeDataString(languageQuery)}";

    private static string E(string value) => WebUtility.HtmlEncode(value);
}
