using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Web.Localization;
using Jobsy.Web.Navigation;
using static Jobsy.Web.Passport.PassportHomeModel;

namespace Jobsy.Web.Passport;

/// <summary>Paspoort home (new and returning candidate) and the side column shared with the sub-pages.</summary>
internal static class PassportPlainHtml
{
    private const string ShieldSvg =
        "<svg width=\"18\" height=\"18\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#0A2044\" stroke-width=\"1.8\" aria-hidden=\"true\"><path d=\"M12 3l8 3v6c0 5-3.5 8-8 9-4.5-1-8-4-8-9V6z\"/></svg>";

    internal static void AppendHome(StringBuilder sb, CultureState culture, PassportSsrData.PageData data)
    {
        var home = data.Home;
        AppendHead(sb, culture, data.FirstName, home);
        sb.Append("<div class=\"pp-grid\"><div class=\"pp-col\">");
        AppendStatusMessage(sb, culture, data);
        if (!home.IsNew)
        {
            AppendProgress(sb, culture, home);
        }

        AppendHero(sb, culture, home);
        AppendSteps(sb, culture, home);
        if (!home.IsNew)
        {
            AppendResults(sb, culture, home.Results);
        }

        sb.Append("</div>");
        AppendAside(sb, culture, data, currentTab: null);
        sb.Append("</div>");
    }

    internal static void AppendStatusMessage(StringBuilder sb, CultureState culture, PassportSsrData.PageData data)
    {
        if (!string.IsNullOrWhiteSpace(data.ErrorMessage))
        {
            sb.Append("<p class=\"pp-alert pp-alert--error state-message error\" role=\"alert\">");
            sb.Append(WebUtility.HtmlEncode(data.ErrorMessage));
            sb.Append("</p>");
        }
        else if (data.Saved)
        {
            sb.Append("<p class=\"pp-alert state-message\" role=\"status\">");
            sb.Append(WebUtility.HtmlEncode(culture["Common.Saved"]));
            sb.Append("</p>");
        }
    }

    private static void AppendHead(StringBuilder sb, CultureState culture, string? firstName, Model home)
    {
        var hasName = !string.IsNullOrWhiteSpace(firstName);
        var title = home.IsNew
            ? hasName ? culture.Format("Pp.Welcome.New", firstName!) : culture["Pp.Welcome.NewNoName"]
            : hasName ? culture.Format("Pp.Welcome.Back", firstName!) : culture["Pp.Welcome.BackNoName"];
        var remaining = home.Total - home.DoneCount;
        var lead = home.IsNew
            ? culture["Pp.Welcome.NewLead"]
            : home.AllDone
                ? culture["Pp.Welcome.DoneLead"]
                : remaining == 1
                    ? culture["Pp.Welcome.BackLeadOne"]
                    : culture.Format("Pp.Welcome.BackLead", remaining);
        sb.Append("<div class=\"pp-head\"><h1 id=\"passport-home-title\" data-testid=\"passport-home-title\">");
        sb.Append(WebUtility.HtmlEncode(title));
        sb.Append("</h1><p>");
        sb.Append(WebUtility.HtmlEncode(lead));
        sb.Append("</p></div>");
    }

    private static void AppendProgress(StringBuilder sb, CultureState culture, Model home)
    {
        var percent = home.Total == 0 ? 0 : (int)Math.Round(100.0 * home.DoneCount / home.Total);
        var bucket = percent switch
        {
            >= 100 => 100,
            >= 75 => 75,
            >= 50 => 50,
            >= 25 => 25,
            _ => 0
        };
        var label = home.AllDone
            ? culture["Pp.Progress.Done"]
            : percent >= 75
                ? culture["Pp.Progress.Almost"]
                : percent >= 50 ? culture["Pp.Progress.Half"] : culture["Pp.Progress.Start"];
        var text = culture.Format("Pp.Progress", home.DoneCount, home.Total);
        sb.Append("<div class=\"pp-progress\" data-testid=\"passport-progress\"><b>");
        sb.Append(WebUtility.HtmlEncode(text));
        sb.Append("</b><div class=\"pp-bar pp-bar--").Append(bucket.ToString(CultureInfo.InvariantCulture));
        sb.Append("\" role=\"progressbar\" aria-valuemin=\"0\" aria-valuemax=\"").Append(home.Total);
        sb.Append("\" aria-valuenow=\"").Append(home.DoneCount).Append("\" aria-label=\"");
        sb.Append(WebUtility.HtmlEncode(text));
        sb.Append("\"><i></i></div><span class=\"pp-muted pp-small\">");
        sb.Append(WebUtility.HtmlEncode(label));
        sb.Append("</span></div>");
    }

    private static void AppendHero(StringBuilder sb, CultureState culture, Model home)
    {
        sb.Append("<section class=\"pp-hero\" data-testid=\"passport-next-step\">");
        if (home.Next is not Step next)
        {
            sb.Append("<span class=\"pp-kicker\">");
            sb.Append(WebUtility.HtmlEncode(culture["Pp.Done.Kicker"]));
            sb.Append("</span><h2>");
            sb.Append(WebUtility.HtmlEncode(culture["Pp.Done.Title"]));
            sb.Append("</h2><p class=\"pp-lead\">");
            sb.Append(WebUtility.HtmlEncode(culture["Pp.Done.Lead"]));
            sb.Append("</p><div class=\"pp-cta\">");
            AppendButton(sb, ApplicationsHref, culture["Pp.Done.Cta"] + " →", "passport-next-step-cta");
            sb.Append("</div></section>");
            return;
        }

        var stepTitle = culture[StepTitleKey(next.Kind, done: false)];
        sb.Append("<span class=\"pp-kicker\">");
        sb.Append(WebUtility.HtmlEncode(culture.Format("Pp.StepOf", next.Number, home.Total)));
        sb.Append("</span><h2>");
        sb.Append(WebUtility.HtmlEncode(stepTitle));
        sb.Append("</h2><p class=\"pp-lead\">");
        sb.Append(WebUtility.HtmlEncode(StepLead(culture, next.Kind)));
        sb.Append("</p><div class=\"pp-cta\">");
        var label = home.IsNew
            ? culture.Format("Pp.Cta.First", next.Number, stepTitle)
            : culture.Format("Pp.Cta.Continue", next.Number);
        AppendButton(sb, next.Href, label + " →", "passport-next-step-cta");
        var note = next.Kind switch
        {
            StepKind.ShortTest => culture["Pp.Step.Test.Note"],
            StepKind.Match when home.ShortTestDone => culture["Pp.Step.Match.Note"],
            _ => null
        };
        if (note is not null)
        {
            sb.Append("<span class=\"pp-note\">").Append(WebUtility.HtmlEncode(note)).Append("</span>");
        }

        sb.Append("</div>");
        if (next.Kind == StepKind.ShortTest)
        {
            sb.Append("<div class=\"pp-checks\"><span>");
            sb.Append(WebUtility.HtmlEncode(culture["Pp.Checks.NoRightWrong"]));
            sb.Append("</span><span>");
            sb.Append(WebUtility.HtmlEncode(culture["Pp.Checks.StopAnytime"]));
            sb.Append("</span><span>");
            sb.Append(WebUtility.HtmlEncode(culture["Pp.Checks.Free"]));
            sb.Append("</span></div>");
        }

        sb.Append("</section>");
    }

    private static void AppendSteps(StringBuilder sb, CultureState culture, Model home)
    {
        sb.Append("<section class=\"pp-card\" aria-labelledby=\"passport-steps-title\"><h2 class=\"pp-sec\" id=\"passport-steps-title\">");
        sb.Append(WebUtility.HtmlEncode(culture[home.IsNew ? "Pp.Steps.NewTitle" : "Pp.Steps.Title"]));
        sb.Append("</h2><p class=\"pp-sub\">");
        sb.Append(WebUtility.HtmlEncode(home.IsNew
            ? culture[home.Total == 4 ? "Pp.Steps.NewSub.4" : "Pp.Steps.NewSub.2"]
            : culture["Pp.Steps.Sub"]));
        sb.Append("</p><ol class=\"pp-steps\" data-testid=\"passport-steps\">");
        foreach (var step in home.Steps)
        {
            var (liClass, tagClass, tagKey) = step.State switch
            {
                StepState.Done => ("is-done", "pp-tag--done", "Pp.Tag.Done"),
                StepState.Now => ("is-now", "pp-tag--now", "Pp.Tag.Now"),
                _ => ("is-later", "pp-tag--later", "Pp.Tag.Later")
            };
            var done = step.State == StepState.Done;
            sb.Append("<li class=\"").Append(liClass).Append("\" data-step=\"").Append(step.Kind.ToString().ToLowerInvariant()).Append("\">");
            sb.Append("<span class=\"pp-num\" aria-hidden=\"true\">");
            sb.Append(done ? "✓" : step.Number.ToString(CultureInfo.InvariantCulture));
            sb.Append("</span><div><h3><a href=\"").Append(WebUtility.HtmlEncode(step.Href)).Append("\" data-enhance-nav=\"false\">");
            sb.Append(WebUtility.HtmlEncode(culture[StepTitleKey(step.Kind, done)]));
            sb.Append("</a></h3><p>");
            sb.Append(WebUtility.HtmlEncode(StepText(culture, step.Kind, done)));
            sb.Append("</p></div><span class=\"pp-tag ").Append(tagClass).Append("\">");
            sb.Append(WebUtility.HtmlEncode(culture[tagKey]));
            sb.Append("</span></li>");
        }

        sb.Append("</ol></section>");
    }

    private static void AppendResults(StringBuilder sb, CultureState culture, IReadOnlyList<ResultTile> results)
    {
        if (results.Count == 0)
        {
            return;
        }

        sb.Append("<section class=\"pp-card\" aria-labelledby=\"passport-results-title\" data-testid=\"passport-results\"><h2 class=\"pp-sec\" id=\"passport-results-title\">");
        sb.Append(WebUtility.HtmlEncode(culture["Pp.Results.Title"]));
        sb.Append("</h2><p class=\"pp-sub\">");
        sb.Append(WebUtility.HtmlEncode(culture["Pp.Results.Sub"]));
        sb.Append("</p><div class=\"pp-results\">");
        foreach (var tile in results)
        {
            sb.Append("<div class=\"pp-res\"><div class=\"pp-lbl\"><i class=\"").Append(tile.DotClass).Append("\"></i>");
            sb.Append(WebUtility.HtmlEncode(culture[tile.LabelKey]));
            sb.Append("</div>");
            if (!string.IsNullOrWhiteSpace(tile.Title))
            {
                sb.Append("<h3>").Append(WebUtility.HtmlEncode(tile.Title)).Append("</h3>");
            }

            if (!string.IsNullOrWhiteSpace(tile.Text))
            {
                sb.Append("<p>").Append(WebUtility.HtmlEncode(tile.Text)).Append("</p>");
            }

            if (tile.Chips.Count > 0)
            {
                sb.Append("<div class=\"pp-chips\">");
                foreach (var chip in tile.Chips)
                {
                    sb.Append("<span class=\"pp-chip\">").Append(WebUtility.HtmlEncode(chip)).Append("</span>");
                }

                sb.Append("</div>");
            }

            sb.Append("</div>");
        }

        sb.Append("</div><p class=\"pp-more-link\"><a class=\"pp-link\" href=\"");
        sb.Append(PassportRedirects.BuildPassportUrl(PassportTabs.Tests));
        sb.Append("\" data-enhance-nav=\"false\">");
        sb.Append(WebUtility.HtmlEncode(culture["Pp.Results.AllTests"]));
        sb.Append(" ›</a></p></section>");
    }

    /// <summary>Paspoort card, privacy note and the quiet links to the sub-pages.</summary>
    internal static void AppendAside(StringBuilder sb, CultureState culture, PassportSsrData.PageData data, string? currentTab)
    {
        var card = data.Card;
        sb.Append("<aside class=\"pp-col\" aria-label=\"");
        sb.Append(WebUtility.HtmlEncode(culture["Passport.Title"]));
        sb.Append("\"><div class=\"pp-card pp-passport\" data-testid=\"passport-card\"><div class=\"pp-ph\"><b>");
        sb.Append(WebUtility.HtmlEncode(culture["Passport.Banner"]));
        sb.Append("</b><span>");
        sb.Append(WebUtility.HtmlEncode(card.MemberNumber));
        sb.Append("</span></div><div class=\"pp-pb\"><div class=\"pp-who\"><span class=\"pp-avatar\" aria-hidden=\"true\">");
        sb.Append(WebUtility.HtmlEncode(card.Initials));
        sb.Append("</span><div><b id=\"passport-card-name\">");
        sb.Append(WebUtility.HtmlEncode(card.DisplayName));
        sb.Append("</b>");
        if (card.ShowOpenForWork)
        {
            sb.Append("<span class=\"pp-pill\">");
            sb.Append(WebUtility.HtmlEncode(culture["Profile.OpenForWork"]));
            sb.Append("</span>");
        }

        sb.Append("</div></div><dl class=\"pp-dl\">");
        var lookingFor = card.LookingFor.Count == 0 ? null : string.Join(", ", card.LookingFor);
        AppendFact(sb, culture, "Passport.Facts.LivesIn", card.City);
        AppendFact(sb, culture, "Passport.Facts.LookingFor", lookingFor);
        AppendFact(sb, culture, "Passport.Facts.Hours", card.Hours);
        AppendFact(sb, culture, "Passport.Facts.Available", card.AvailableLabel);
        AppendFact(sb, culture, "Passport.Facts.Travel", card.Travel);
        AppendFact(sb, culture, "Passport.Facts.Languages", card.LanguagesLabel);
        AppendFact(sb, culture, "Passport.Facts.License", card.LicenseLabel);
        var detailsDone = data.Home.Steps.Any(
            s => s.Kind == PassportHomeModel.StepKind.Details && s.State == PassportHomeModel.StepState.Done);
        sb.Append("</dl><div class=\"pp-more\"><a class=\"pp-link\" href=\"");
        sb.Append(PassportRedirects.BuildPassportUrl(PassportTabs.Data));
        sb.Append("\" data-enhance-nav=\"false\" data-testid=\"passport-edit-data\">");
        sb.Append(WebUtility.HtmlEncode(culture[detailsDone ? "Pp.Card.Edit" : "Pp.Card.Fill"]));
        sb.Append("</a><a class=\"pp-link pp-small\" href=\"/api/me/paspoort.pdf\" data-testid=\"passport-download-pdf\" data-enhance-nav=\"false\" download>");
        sb.Append(WebUtility.HtmlEncode(culture["Pp.Card.Pdf"]));
        sb.Append("</a></div></div></div><div class=\"pp-privacy\">");
        sb.Append(ShieldSvg);
        sb.Append("<span><b>");
        sb.Append(WebUtility.HtmlEncode(culture["Pp.Privacy.Strong"]));
        sb.Append("</b> ");
        sb.Append(WebUtility.HtmlEncode(culture["Pp.Privacy.Rest"]));
        sb.Append("</span></div><nav class=\"pp-card pp-side-links\" aria-label=\"");
        sb.Append(WebUtility.HtmlEncode(culture["Pp.Links.Aria"]));
        sb.Append("\" data-testid=\"passport-side-links\">");
        foreach (var (tab, href, labelKey) in SideLinks(data, currentTab is not null))
        {
            sb.Append("<a href=\"").Append(WebUtility.HtmlEncode(href)).Append("\" data-enhance-nav=\"false\" data-passport-link=\"").Append(tab).Append('"');
            if (string.Equals(tab, currentTab, StringComparison.OrdinalIgnoreCase))
            {
                sb.Append(" aria-current=\"page\"");
            }

            sb.Append('>');
            sb.Append(WebUtility.HtmlEncode(culture[labelKey]));
            sb.Append(" <span aria-hidden=\"true\">›</span></a>");
        }

        sb.Append("</nav></aside>");
    }

    /// <summary>
    /// Home shows the three links from the design. Sub-pages also link the less used parts, so every
    /// former paspoort tab stays one click away.
    /// </summary>
    internal static IEnumerable<(string Tab, string Href, string LabelKey)> SideLinks(PassportSsrData.PageData data, bool onSubPage)
    {
        var flags = data.Flags;
        yield return (PassportTabs.Tests, PassportRedirects.BuildPassportUrl(PassportTabs.Tests), "Pp.Links.Tests");
        yield return (PassportTabs.Proof, PassportRedirects.BuildPassportUrl(PassportTabs.Proof), "Pp.Links.Proof");
        if (flags.EmployersEnabled || flags.FutureJobsForYouEnabled)
        {
            yield return (PassportTabs.Fit, PassportRedirects.BuildPassportUrl(PassportTabs.Fit), "Pp.Links.Fit");
        }

        if (!onSubPage)
        {
            yield break;
        }

        yield return (PassportTabs.Dna, PassportRedirects.BuildPassportUrl(PassportTabs.Dna), "Pp.Title.Dna");
        if (flags.SkillConfirmationEnabled)
        {
            yield return (PassportTabs.Skills, "/candidate/paspoort/vaardigheden", "Passport.Tab.Skills");
        }

        if (flags.ReferenceVerificationEnabled)
        {
            yield return (PassportTabs.References, PassportRedirects.BuildPassportUrl(PassportTabs.References), "Passport.Tab.References");
        }

        yield return (PassportTabs.Data, PassportRedirects.BuildPassportUrl(PassportTabs.Data), "Pp.Title.Data");
    }

    private static void AppendFact(StringBuilder sb, CultureState culture, string labelKey, string? value)
    {
        var empty = string.IsNullOrWhiteSpace(value);
        sb.Append("<div><dt>").Append(WebUtility.HtmlEncode(culture[labelKey])).Append("</dt><dd");
        if (empty)
        {
            sb.Append(" class=\"is-todo\"");
        }

        sb.Append('>');
        sb.Append(WebUtility.HtmlEncode(empty ? culture["Pp.Card.NotFilled"] : value!.Trim()));
        sb.Append("</dd></div>");
    }

    private static void AppendButton(StringBuilder sb, string href, string label, string testId)
    {
        sb.Append("<a class=\"pp-btn pp-btn--big\" href=\"").Append(WebUtility.HtmlEncode(href));
        sb.Append("\" data-enhance-nav=\"false\" data-testid=\"").Append(testId).Append("\">");
        sb.Append(WebUtility.HtmlEncode(label));
        sb.Append("</a>");
    }

    private static string StepTitleKey(StepKind kind, bool done) => kind switch
    {
        StepKind.ShortTest => done ? "Pp.Step.Test.DoneTitle" : "Pp.Step.Test.Title",
        StepKind.Details => "Pp.Step.Data.Title",
        StepKind.Match => "Pp.Step.Match.Title",
        _ => "Pp.Step.Apply.Title"
    };

    private static string StepText(CultureState culture, StepKind kind, bool done) => kind switch
    {
        StepKind.ShortTest => culture[done ? "Pp.Step.Test.Done" : "Pp.Step.Test.Text"],
        StepKind.Details => culture[done ? "Pp.Step.Data.DoneText" : "Pp.Step.Data.Text"],
        StepKind.Match => culture["Pp.Step.Match.Text"],
        _ => culture["Pp.Step.Apply.Text"]
    };

    private static string StepLead(CultureState culture, StepKind kind) => kind switch
    {
        StepKind.ShortTest => culture.Format("Pp.Step.Test.Lead", ShortTestQuestionCount),
        StepKind.Details => culture["Pp.Step.Data.Lead"],
        StepKind.Match => culture["Pp.Step.Match.Lead"],
        _ => culture["Pp.Step.Apply.Lead"]
    };
}
