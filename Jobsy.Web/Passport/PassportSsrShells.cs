using System.Net;
using System.Text;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Web.Auth;
using Jobsy.Web.Components.Candidate;
using Jobsy.Web.Components.Candidate.Dna;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Media;
using Jobsy.Web.Navigation;
using Jobsy.Web.Onboarding;

namespace Jobsy.Web.Passport;

internal static class PassportSsrShells
{
    internal static string BuildBody(
        CultureState culture,
        PassportSsrData.PageData data,
        string antiforgeryToken,
        string? openDataSection = null,
        string? returnUrl = null,
        string? openProofItem = null,
        bool coachForceEdit = false)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"passport-page-wrap\"><div class=\"passport-page passport-page--cv-plain pp-plain\" data-testid=\"passport-page-ssr\" data-passport-ssr=\"1\" data-passport-view=\"");
        sb.Append(data.IsHome ? "home" : WebUtility.HtmlEncode(data.ActiveTab));
        sb.Append("\">");
        if (data.IsHome)
        {
            PassportPlainHtml.AppendHome(sb, culture, data);
        }
        else
        {
            AppendSubPage(sb, culture, data, antiforgeryToken, openDataSection, returnUrl, openProofItem, coachForceEdit);
        }

        sb.Append("</div></div><script src=\"");
        sb.Append(WwwrootAssetCatalog.Url("js/passport-ssr-extras.js"));
        sb.Append("\" defer></script>");
        if (data.Flags.CandidateCoachTonePreferencesEnabled && !data.IsHome && data.ActiveTab == PassportTabs.Data)
        {
            sb.Append("<link rel=\"stylesheet\" href=\"");
            sb.Append(WwwrootAssetCatalog.Url("css/features/passport-coach-tone.css"));
            sb.Append("\" /><script src=\"");
            sb.Append(WwwrootAssetCatalog.Url("js/passport-coach-tone.js"));
            sb.Append("\" defer></script>");
        }

        AppendBanenkaartPrefetchBoot(sb, data);
        return sb.ToString();
    }

    private static void AppendBanenkaartPrefetchBoot(StringBuilder sb, PassportSsrData.PageData data)
    {
        if (data.Profile.HomeLatitude is not double lat || data.Profile.HomeLongitude is not double lng)
        {
            return;
        }

        var transport = string.IsNullOrWhiteSpace(data.Profile.Preferences.PreferredTransport)
            ? "Fiets"
            : data.Profile.Preferences.PreferredTransport.Trim();
        var maxMinutes = data.Profile.Preferences.MaxTravelMinutes is int m and > 0 ? m : 20;
        sb.Append("<script type=\"application/json\" id=\"jobsy-bk-prefetch\">{\"lat\":")
            .Append(lat.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .Append(",\"lng\":")
            .Append(lng.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .Append(",\"transport\":\"")
            .Append(WebUtility.HtmlEncode(transport))
            .Append("\",\"maxMinutes\":")
            .Append(maxMinutes)
            .Append("}</script>");
    }

    private static void AppendSubPage(
        StringBuilder sb,
        CultureState culture,
        PassportSsrData.PageData data,
        string antiforgeryToken,
        string? openDataSection,
        string? returnUrl,
        string? openProofItem,
        bool coachForceEdit)
    {
        var tab = data.ActiveTab;
        var fromTestsPage = data.FromDiscovery && tab == PassportTabs.Tests;
        sb.Append("<div class=\"pp-head\"><a class=\"pp-link pp-back\" href=\"");
        sb.Append(fromTestsPage ? DiscoveryTestsPath : "/candidate/paspoort");
        sb.Append("\" data-enhance-nav=\"false\" data-testid=\"");
        sb.Append(fromTestsPage ? "passport-back-to-discovery" : "passport-back-home");
        sb.Append("\">‹ ");
        sb.Append(WebUtility.HtmlEncode(culture[fromTestsPage ? "Tl.Shed.ToTests" : "Pp.Back"]));
        sb.Append("</a><h1 id=\"passport-sub-title\">");
        sb.Append(WebUtility.HtmlEncode(culture[SubPageTitleKey(tab)]));
        sb.Append("</h1></div><div class=\"pp-grid\"><div class=\"pp-col\">");
        PassportPlainHtml.AppendStatusMessage(sb, culture, data);
        sb.Append("<article id=\"passport-panel-");
        sb.Append(WebUtility.HtmlEncode(tab));
        sb.Append("\" class=\"passport-panel\" aria-labelledby=\"passport-sub-title\" data-passport-panel=\"");
        sb.Append(WebUtility.HtmlEncode(tab));
        sb.Append("\">");
        switch (tab)
        {
            case PassportTabs.Tests:
                AppendTestsPanel(sb, culture, data);
                break;
            case PassportTabs.Fit:
                AppendFitPanel(sb, culture, data);
                break;
            case PassportTabs.Career when data.CareerPanel is not null:
                PassportSsrCareerHtml.Append(sb, culture, data.Flags.EmployersEnabled, data.CareerPanel);
                break;
            case PassportTabs.Proof when data.ProofPanel is not null:
                PassportSsrProofHtml.Append(sb, culture, data.Profile, data.ProofPanel, antiforgeryToken, openProofItem);
                break;
            case PassportTabs.Skills when data.SkillsPanel is not null:
                PassportSsrSkillsHtml.Append(sb, culture, data.SkillsPanel);
                break;
            case PassportTabs.References when data.Flags.ReferenceVerificationEnabled:
                AppendReferencesPanel(sb, culture);
                break;
            case PassportTabs.Data:
                AppendDataPanel(sb, culture, data, antiforgeryToken, openDataSection, returnUrl, coachForceEdit);
                break;
            default:
                PassportSsrPanelsHtml.AppendDnaPanel(sb, culture, data.DnaPanel, data.Card.Keywords);
                break;
        }

        sb.Append("</article></div>");
        PassportPlainHtml.AppendAside(sb, culture, data, tab);
        sb.Append("</div>");
    }

    private const string DiscoveryTestsPath = "/candidate/ontdekkingsreis";

    private static string SubPageTitleKey(string tab) => tab switch
    {
        PassportTabs.Tests => "Pp.Links.Tests",
        PassportTabs.Fit => "Pp.Links.Fit",
        PassportTabs.Career => "Passport.Tab.Career",
        PassportTabs.Proof => "Pp.Links.Proof",
        PassportTabs.References => "Passport.Tab.References",
        PassportTabs.Skills => "Passport.Tab.Skills",
        PassportTabs.Data => "Pp.Title.Data",
        _ => "Pp.Title.Dna"
    };

    private static void AppendTestsPanel(StringBuilder sb, CultureState culture, PassportSsrData.PageData data)
    {
        sb.Append("<section class=\"pp-card\" data-testid=\"passport-panel-tests-content\">");
        if (data.Kompas is null)
        {
            sb.Append("<p class=\"state-message\">");
            sb.Append(WebUtility.HtmlEncode(culture["Panel.ErrorInline"]));
            sb.Append("</p></section>");
            return;
        }

        PlainTestListHtml.Append(sb, culture, PlainTestListHtml.FromOverview(TestsOverviewBuilder.FromKompas(data.Kompas)), "passport-tests-list");
        sb.Append("<p class=\"pp-more-link\"><a class=\"pp-link\" href=\"/profiel/tests/competentie\" data-enhance-nav=\"false\">");
        sb.Append(WebUtility.HtmlEncode(culture["Passport.Tests.WhatCosts"]));
        sb.Append(" ›</a></p></section>");
    }

    private static void AppendFitPanel(StringBuilder sb, CultureState culture, PassportSsrData.PageData data)
    {
        PassportSsrFitHtml.Append(
            sb,
            culture,
            data.Flags,
            data.Profile,
            data.Kompas,
            data.FitPanel,
            data.ProactiveMatchingEnabled);
    }

    private static void AppendReferencesPanel(StringBuilder sb, CultureState culture)
    {
        sb.Append("<p class=\"login-lead\">");
        sb.Append(WebUtility.HtmlEncode(culture["Passport.Bubble.References"]));
        sb.Append("</p>");
    }

    private static void AppendDataPanel(
        StringBuilder sb,
        CultureState culture,
        PassportSsrData.PageData data,
        string antiforgeryToken,
        string? openDataSection,
        string? returnUrl,
        bool coachForceEdit)
    {
        var profile = data.Profile;
        var prefs = profile.Preferences ?? new Jobsy.Web.Models.CandidatePreferences();
        var openAvailability = string.Equals(openDataSection, "availability", StringComparison.OrdinalIgnoreCase);
        var openWorkStatus = string.Equals(openDataSection, "work-status", StringComparison.OrdinalIgnoreCase);
        var openCoach = string.Equals(openDataSection, "coach-voorkeuren", StringComparison.OrdinalIgnoreCase);
        var safeReturn = AuthRedirects.TrySafeLocalUrl(returnUrl);
        sb.Append("<div class=\"passport-data\"><p class=\"passport-data__intro\">");
        sb.Append("<strong>").Append(WebUtility.HtmlEncode(culture["Pp.Privacy.Strong"])).Append("</strong> ");
        sb.Append(WebUtility.HtmlEncode(culture["Pp.Privacy.Rest"]));
        sb.Append("</p><form method=\"post\" action=\"/api/passport-client/save-data\" data-enhance=\"false\" data-enhance-nav=\"false\">");
        sb.Append("<input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"");
        sb.Append(WebUtility.HtmlEncode(antiforgeryToken));
        sb.Append("\" /><input type=\"hidden\" name=\"returnTab\" value=\"data\" />");
        sb.Append("<div class=\"profile-form competency-profile-card\"><div class=\"passport-data__body\">");
        sb.Append("<label><span>");
        sb.Append(WebUtility.HtmlEncode(culture["Profile.FirstName"]));
        sb.Append("</span><input name=\"firstName\" type=\"text\" autocomplete=\"given-name\" value=\"");
        sb.Append(WebUtility.HtmlEncode(profile.FirstName ?? ""));
        sb.Append("\" data-testid=\"passport-data-first-name\" data-passport-static-field=\"1\" autocomplete=\"given-name\" /></label>");
        sb.Append("<label><span>");
        sb.Append(WebUtility.HtmlEncode(culture["Profile.LastName"]));
        sb.Append("</span><input name=\"lastName\" type=\"text\" autocomplete=\"family-name\" value=\"");
        sb.Append(WebUtility.HtmlEncode(profile.LastName ?? ""));
        sb.Append("\" data-testid=\"passport-data-last-name\" data-passport-static-field=\"1\" autocomplete=\"family-name\" /></label>");
        sb.Append("<label><span>");
        sb.Append(WebUtility.HtmlEncode(culture["Profile.Phone"]));
        sb.Append("</span><input name=\"phoneNumber\" type=\"tel\" autocomplete=\"tel\" value=\"");
        sb.Append(WebUtility.HtmlEncode(profile.PhoneNumber ?? ""));
        sb.Append("\" data-testid=\"passport-data-phone\" data-passport-static-field=\"1\" autocomplete=\"tel\" inputmode=\"tel\" /></label>");
        var birthText = profile.DateOfBirth is DateOnly dob ? dob.ToString("d-M-yyyy", System.Globalization.CultureInfo.InvariantCulture) : "";
        sb.Append("<label><span>");
        sb.Append(WebUtility.HtmlEncode(culture["Profile.DateOfBirth"]));
        sb.Append("</span><input name=\"birthDateText\" type=\"text\" inputmode=\"numeric\" autocomplete=\"bday\" class=\"jobsy-date-field__text\" data-testid=\"passport-data-birth\" value=\"");
        sb.Append(WebUtility.HtmlEncode(birthText));
        sb.Append("\" /></label>");
        sb.Append("<label><span>");
        sb.Append(WebUtility.HtmlEncode(culture["Profile.AboutMe"]));
        sb.Append("</span><textarea name=\"aboutMe\" rows=\"4\" data-testid=\"passport-data-about\">");
        sb.Append(WebUtility.HtmlEncode(profile.Preferences?.AboutMe ?? ""));
        sb.Append("</textarea></label></div>");
        sb.Append("<div class=\"profile-save-bar\"><button type=\"submit\" class=\"btn btn-primary login-submit\" data-testid=\"passport-data-save\">");
        sb.Append(WebUtility.HtmlEncode(culture["Common.Save"]));
        sb.Append("</button></div></div></form>");

        sb.Append("<div class=\"detail-card passport-data__item");
        if (openAvailability)
        {
            sb.Append(" is-open");
        }

        sb.Append("\" id=\"passport-data-availability\" data-testid=\"passport-data-availability\"><h3 class=\"passport-data__title\">");
        sb.Append(WebUtility.HtmlEncode(culture["Profile.Section.Availability"]));
        sb.Append("</h3><p class=\"passport-data__sub\">");
        sb.Append(WebUtility.HtmlEncode(culture["Passport.Data.AvailabilitySub"]));
        sb.Append("</p><form method=\"post\" action=\"/api/passport-client/save-availability\" data-enhance=\"false\" data-enhance-nav=\"false\">");
        sb.Append("<input type=\"hidden\" name=\"__RequestVerificationToken\" value=\"");
        sb.Append(WebUtility.HtmlEncode(antiforgeryToken));
        sb.Append("\" /><input type=\"hidden\" name=\"returnTab\" value=\"data\" />");
        if (!string.IsNullOrWhiteSpace(safeReturn))
        {
            sb.Append("<input type=\"hidden\" name=\"returnUrl\" value=\"");
            sb.Append(WebUtility.HtmlEncode(safeReturn));
            sb.Append("\" />");
        }

        sb.Append("<input type=\"hidden\" name=\"openSection\" value=\"availability\" />");
        sb.Append("<fieldset class=\"profile-availability\"><legend class=\"visually-hidden\">");
        sb.Append(WebUtility.HtmlEncode(culture["Profile.Availability"]));
        sb.Append("</legend><label class=\"detail-card passport-data__switch\"><span class=\"passport-data__switch-title\">");
        sb.Append(WebUtility.HtmlEncode(culture["Profile.PresetFlexible"]));
        sb.Append("</span><input type=\"checkbox\" name=\"flexibleTimes\" value=\"true\"");
        if (prefs.FlexibleTimes == true)
        {
            sb.Append(" checked");
        }

        sb.Append(" data-testid=\"passport-data-flexible\" /></label>");
        sb.Append("<div class=\"availability-matrix availability-matrix--touch passport-data__matrix\" data-testid=\"passport-data-availability-matrix\">");
        AvailabilityMatrixSsrHtml.Append(
            sb,
            culture,
            PassportAvailabilityMatrix.ToSelectedKeys(prefs.Availability),
            "passportMatrix",
            AvailabilityMatrixSsrHtml.MatrixInputMode.BatchCheckbox);
        sb.Append("</div></fieldset>");
        sb.Append("<div class=\"profile-save-bar\"><button type=\"submit\" name=\"availabilityPreset\" value=\"immediate\" class=\"btn btn-secondary\">");
        sb.Append(WebUtility.HtmlEncode(culture["Profile.PresetImmediate"]));
        sb.Append("</button><button type=\"submit\" class=\"btn btn-primary\" data-testid=\"passport-data-availability-save\">");
        sb.Append(WebUtility.HtmlEncode(culture["Common.Save"]));
        sb.Append("</button></div></form></div>");

        sb.Append("<div class=\"detail-card passport-data__item");
        if (openWorkStatus)
        {
            sb.Append(" is-open");
        }

        sb.Append("\" id=\"passport-data-work-status\" data-testid=\"passport-data-work-status\"><h3 class=\"passport-data__title\">");
        sb.Append(WebUtility.HtmlEncode(culture["WorkStatus.Legend"]));
        sb.Append("</h3><p class=\"passport-data__sub\">");
        sb.Append(WebUtility.HtmlEncode(culture["WorkStatus.Hint"]));
        sb.Append("</p>");
        if (prefs.WorkStatuses is { Count: > 0 })
        {
            sb.Append("<ul class=\"passport-data__chips\">");
            foreach (var code in prefs.WorkStatuses)
            {
                if (string.IsNullOrWhiteSpace(code))
                {
                    continue;
                }

                var labelKey = "WorkStatus." + code.Trim();
                sb.Append("<li>");
                sb.Append(WebUtility.HtmlEncode(culture[labelKey]));
                sb.Append("</li>");
            }

            sb.Append("</ul>");
        }

        sb.Append("<p><a class=\"btn btn-primary\" href=\"");
        var obReturn = safeReturn ?? "/candidate/applications";
        sb.Append("/candidate/start?step=1&amp;returnUrl=");
        sb.Append(Uri.EscapeDataString(obReturn));
        sb.Append("\" data-enhance-nav=\"false\">");
        sb.Append(WebUtility.HtmlEncode(culture["Common.Continue"]));
        sb.Append("</a></p></div>");

        if (data.Flags.CandidateCoachTonePreferencesEnabled)
        {
            PassportCoachToneSsrHtml.Append(
                sb,
                culture,
                prefs,
                antiforgeryToken,
                openCoach,
                coachForceEdit);
        }

        sb.Append("</div>");
    }
}
