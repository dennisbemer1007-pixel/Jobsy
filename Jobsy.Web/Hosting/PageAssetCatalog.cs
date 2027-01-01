using Jobsy.Core.Privacy;
using Jobsy.Web.Navigation;
using Jobsy.Web.Seo;

namespace Jobsy.Web.Hosting;

/// <summary>
/// Route-scoped stylesheets and optional scripts so login, banenkaart and other hot paths
/// do not download every feature bundle.
/// </summary>
public static partial class PageAssetCatalog
{
    [Flags]
    public enum Area
    {
        None = 0,
        CandidatePublic = 1 << 0,
        CandidateApp = 1 << 1,
        Werkgever = 1 << 2,
        Beheer = 1 << 3,
        Sales = 1 << 4,
        School = 1 << 5,
        Account = 1 << 6,
        GratisDna = 1 << 7,
    }

    /// <summary>Every interactive Blazor page.</summary>
    public static readonly string[] BlazorCoreCss =
    [
        WwwrootAssetCatalog.Url("css/tokens.css"),
        WwwrootAssetCatalog.Url("css/features/candidate-header-strip.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-assistant-panel.css"),
        WwwrootAssetCatalog.Url("css/app.min.css"),
        WwwrootAssetCatalog.Url("css/features/stijl-a.css"),
        WwwrootAssetCatalog.Url("css/features/form-fields.css"),
        WwwrootAssetCatalog.Url("css/features/candidate-illustrated-decorative-layers.css"),
        WwwrootAssetCatalog.Url("css/features/nav-feedback.css"),
        WwwrootAssetCatalog.Url("css/features/candidate-header-tablet.css"),
    ];

    public static readonly string[] CandidatePublicCss =
    [
        WwwrootAssetCatalog.Url("css/features/banenkaart.css"),
        WwwrootAssetCatalog.Url("css/features/banenkaart-illustrated.css"),
        WwwrootAssetCatalog.Url("css/features/bedrijvenkaart.css"),
        WwwrootAssetCatalog.Url("css/features/candidate-illustrated-app.css"),
        WwwrootAssetCatalog.Url("css/features/kandidaat-banen.css"),
        WwwrootAssetCatalog.Url("css/features/match-desktop.css"),
                WwwrootAssetCatalog.Url("css/features/applications.css"),
        WwwrootAssetCatalog.Url("css/features/kb-external-vacancy.css"),
    ];

    private static readonly string[] UwvMockupRouteCss =
    [
        WwwrootAssetCatalog.Url("css/features/uwv-mockups.css"),
        WwwrootAssetCatalog.Url("css/features/banenkaart.css"),
        WwwrootAssetCatalog.Url("css/features/banenkaart-illustrated.css"),
    ];

    public static readonly string[] CandidateAppCss =
    [
        WwwrootAssetCatalog.Url("css/features/notifications.css"),
        WwwrootAssetCatalog.Url("css/features/choice-tiles.css"),
        WwwrootAssetCatalog.Url("css/features/onboarding-wizard.css"),
        WwwrootAssetCatalog.Url("css/features/onboarding-illustrated-step.css"),
        WwwrootAssetCatalog.Url("css/features/onboarding-test-blocks.css"),
        WwwrootAssetCatalog.Url("css/features/onboarding-wizard-mobile-bar.css"),
        WwwrootAssetCatalog.Url("css/features/onboarding-wizard-richting-a.css"),
        WwwrootAssetCatalog.Url("css/features/onboarding-work-history.css"),
        WwwrootAssetCatalog.Url("css/features/questionnaire.css"),
        WwwrootAssetCatalog.Url("css/features/mijn-dna.css"),
        WwwrootAssetCatalog.Url("css/features/gratis-dna.css"),
        WwwrootAssetCatalog.Url("css/features/kandidaatinzichten.css"),
        WwwrootAssetCatalog.Url("css/features/testresultaten.css"),
        WwwrootAssetCatalog.Url("css/features/mijn-paspoort.css"),
        WwwrootAssetCatalog.Url("css/features/kompas-illustrated.css"),
        WwwrootAssetCatalog.Url("css/features/reference-verification-hero.css"),
        WwwrootAssetCatalog.Url("css/features/reference-verification.css"),
        WwwrootAssetCatalog.Url("css/features/skill-confirmation.css"),
        WwwrootAssetCatalog.Url("css/features/ontdekkingsreis.css"),
        WwwrootAssetCatalog.Url("css/features/tests.css"),
        WwwrootAssetCatalog.Url("css/features/carriere.css"),
        WwwrootAssetCatalog.Url("css/features/carriere-illustration-supplement.css"),
        WwwrootAssetCatalog.Url("css/features/opleidingen.css"),
        WwwrootAssetCatalog.Url("css/features/occupation-day.css"),
        WwwrootAssetCatalog.Url("css/features/honest-advice.css"),
        WwwrootAssetCatalog.Url("css/features/future-jobs.css"),
        WwwrootAssetCatalog.Url("css/features/proactive-matching.css"),
        WwwrootAssetCatalog.Url("css/features/candidate-hub.css"),
        WwwrootAssetCatalog.Url("css/features/na-de-match.css"),
    ];

    public static readonly string[] WerkgeverCss =
    [
        WwwrootAssetCatalog.Url("css/features/notifications.css"),
        WwwrootAssetCatalog.Url("css/features/choice-tiles.css"),
        WwwrootAssetCatalog.Url("css/features/werkgever.css"),
        WwwrootAssetCatalog.Url("css/features/vacancy-wizard.css"),
        WwwrootAssetCatalog.Url("css/features/werkgever-aanmelding.css"),
        WwwrootAssetCatalog.Url("css/features/enterprise-ui.css"),
        WwwrootAssetCatalog.Url("css/features/na-de-match.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-variant-b.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-global-placement.css"),
    ];

    public static readonly string[] KandidatenkaartCss =
    [
        WwwrootAssetCatalog.Url("css/features/kandidaatinzichten.css"),
        WwwrootAssetCatalog.Url("css/features/kandidatenkaart.css"),
    ];

    public static readonly string[] BeheerCss =
    [
        WwwrootAssetCatalog.Url("css/features/admin.css"),
        WwwrootAssetCatalog.Url("css/features/enterprise-ui.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-variant-b.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-global-placement.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-assistant-panel.css"),
    ];

    public static readonly string[] SalesCss =
    [
        WwwrootAssetCatalog.Url("css/features/sales.css"),
    ];

    public static readonly string[] SchoolCss =
    [
        WwwrootAssetCatalog.Url("css/features/enterprise-ui.css"),
        WwwrootAssetCatalog.Url("css/features/scholen.css"),
        WwwrootAssetCatalog.Url("css/features/leerling-paspoort-g78.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-variant-b.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-global-placement.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-assistant-panel.css"),
    ];

    /// <summary>Lean bundles for pupil pages rendered outside the Blazor shell.</summary>
    private static readonly string[] PupilSsrCoreCss =
    [
        WwwrootAssetCatalog.UrlLeadingSlash("css/tokens.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/app.min.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/stijl-a.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/form-fields.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/enterprise-ui.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/scholen.css"),
    ];

    /// <summary>Lean bundles for school / teacher portal pages rendered outside the Blazor shell.</summary>
    private static readonly string[] SchoolSsrCoreCss =
    [
        WwwrootAssetCatalog.UrlLeadingSlash("css/tokens.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/app.min.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/stijl-a.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/form-fields.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/enterprise-ui.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/scholen.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/leerling-paspoort-g78.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/lobsy-coach-variant-b.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/lobsy-coach-global-placement.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/lobsy-coach-ssr-chrome.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/lobsy-assistant-panel.css"),
    ];

    public static readonly string[] AccountCss =
    [
        WwwrootAssetCatalog.Url("css/features/account-mfa.css"),
    ];

    public static readonly string[] GratisDnaCss =
    [
        WwwrootAssetCatalog.Url("css/features/gratis-dna.css"),
        WwwrootAssetCatalog.Url("css/features/questionnaire.css"),
    ];

    public static Area ResolveAreas(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        if (string.IsNullOrEmpty(path))
        {
            return Area.None;
        }

        if (path is "/" or "/partner" or "/westland" or "/lancering" or "/werkgevers")
        {
            return Area.None;
        }

        if (path is "/register"
            || path.StartsWith("/register/", StringComparison.OrdinalIgnoreCase))
        {
            return Area.Werkgever;
        }

        if (path is "/login")
        {
            return Area.None;
        }

        if (path is "/account-maken" or "/account-maken/code")
        {
            return Area.None;
        }

        if (path is "/gratis-dna" or "/ontdek" or "/dna")
        {
            return Area.GratisDna;
        }

        if (path is "/banenkaart" or "/banen" or "/bedrijvenkaart"
            || Bedrijvenkaart.BedrijvenkaartSsrPaths.IsHostPath(path))
        {
            return Area.CandidatePublic;
        }

        if (path.Length == 8 && path.All(char.IsDigit))
        {
            return Area.CandidatePublic;
        }

        if (path is "/notifications")
        {
            return Area.CandidatePublic | Area.CandidateApp;
        }

        if (path.StartsWith("/account/", StringComparison.Ordinal))
        {
            return Area.Account;
        }

        if (path.StartsWith("/dev/na-de-match", StringComparison.OrdinalIgnoreCase))
        {
            return Area.CandidatePublic | Area.CandidateApp | Area.Werkgever;
        }

        if (path.StartsWith("/preview/uwv-mockups", StringComparison.OrdinalIgnoreCase))
        {
            return Area.CandidatePublic | Area.CandidateApp;
        }

        if (path.StartsWith("/preview/na-de-match", StringComparison.OrdinalIgnoreCase))
        {
            return Area.CandidatePublic | Area.CandidateApp;
        }

        if (path.StartsWith("/candidate/", StringComparison.Ordinal)
            || path.StartsWith("/vacancies/", StringComparison.Ordinal)
            || path is "/home" or "/ontdek" or "/candidate/match")
        {
            return Area.CandidatePublic | Area.CandidateApp;
        }

        if (path is "/werkgever"
            || path.StartsWith("/werkgever/", StringComparison.Ordinal)
            || path.StartsWith("/register/werkgever", StringComparison.OrdinalIgnoreCase))
        {
            return Area.Werkgever;
        }

        if (path is "/admin" || path.StartsWith("/admin/", StringComparison.Ordinal))
        {
            return Area.Beheer;
        }

        if (path is "/sales" || path.StartsWith("/sales/", StringComparison.Ordinal))
        {
            return Area.Sales;
        }

        if (path.StartsWith("/ouder", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/scholen", StringComparison.Ordinal)
            || path.StartsWith("/leerling", StringComparison.Ordinal)
            || path.StartsWith("/leraar", StringComparison.Ordinal)
            || path.StartsWith("/school", StringComparison.Ordinal))
        {
            return Area.School;
        }

        // Authenticated shell pages (partner, status, …) — lean candidate bundles.
        return Area.CandidatePublic | Area.CandidateApp;
    }

    public static IReadOnlyList<string> StylesheetsForPupilSsr(string? rawPath = null)
    {
        var list = new List<string>(PupilSsrCoreCss.Length + 4);
        list.AddRange(PupilSsrCoreCss);
        foreach (var url in RouteStylesheets(rawPath))
        {
            if (!list.Contains(url, StringComparer.Ordinal))
            {
                list.Add(url);
            }
        }

        return list;
    }

    public static IReadOnlyList<string> StylesheetsForSchoolSsr(string? rawPath = null)
    {
        var list = new List<string>(SchoolSsrCoreCss.Length + 4);
        list.AddRange(SchoolSsrCoreCss);
        foreach (var url in RouteStylesheets(rawPath))
        {
            if (!list.Contains(url, StringComparer.Ordinal))
            {
                list.Add(url);
            }
        }

        return list;
    }

    private static readonly string[] GemeenteSsrCss =
    [
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/gemeente.css"),
    ];

    /// <summary>The gemeente portal ships one self-contained stylesheet (fonts, tokens and components).</summary>
    public static IReadOnlyList<string> StylesheetsForGemeenteSsr() => GemeenteSsrCss;

    private static readonly string[] ProvincieSsrCss =
    [
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/gemeente.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/provincie.css"),
    ];

    /// <summary>The province portal uses the gemeente stylesheet plus its own additions.</summary>
    public static IReadOnlyList<string> StylesheetsForProvincieSsr() => ProvincieSsrCss;

    public static readonly string GemeentePortalScript = WwwrootAssetCatalog.UrlLeadingSlash("js/gemeente-portal.js");

    public static IReadOnlyList<string> StylesheetsFor(Area areas, string? rawPath = null)
    {
        var list = new List<string>(BlazorCoreCss.Length + 24);
        list.AddRange(BlazorCoreCss);
        AppendUnique(list, areas, Area.CandidatePublic, CandidatePublicCss);
        AppendUnique(list, areas, Area.CandidateApp, CandidateAppCss);
        AppendUnique(list, areas, Area.Werkgever, WerkgeverCss);
        AppendUnique(list, areas, Area.Beheer, BeheerCss);
        AppendUnique(list, areas, Area.Sales, SalesCss);
        AppendUnique(list, areas, Area.School, SchoolCss);
        AppendUnique(list, areas, Area.Account, AccountCss);
        AppendUnique(list, areas, Area.GratisDna, GratisDnaCss);
        foreach (var url in RouteStylesheets(rawPath))
        {
            if (!list.Contains(url, StringComparer.Ordinal))
            {
                list.Add(url);
            }
        }

        return list;
    }

    internal static bool RouteUsesCompactHeroCss(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        if (path == OnboardingRoutes.ClassicStartPath
            || path.Equals("/carriere", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/carriere/", StringComparison.OrdinalIgnoreCase)
            || path == PassportRedirects.PassportPath
            || path.StartsWith("/candidate/applications", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/liked", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/settings", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/profile", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/profiel", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/bedrijvenkaart", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/ontdekkingsreis", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/profiel/tests", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/__test/capture-test-block", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/competencies", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/career-interests", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/culture", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/values", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }

    private static string CoachVariantBStylesheet =>
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-variant-b.css");

    private static bool RouteIncludesSsrCoachVariantB(string path)
    {
        if (path.Equals("/banenkaart", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/banen", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (path.Equals(CandidateDateOfBirthPathRules.DobCapturePath, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (path.Equals(PassportRedirects.PassportPath, StringComparison.OrdinalIgnoreCase)
            || path.StartsWith(PassportRedirects.PassportPath + "/", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return path.StartsWith("/candidate/", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/profiel", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/carriere", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/carriere/", StringComparison.OrdinalIgnoreCase);
    }

    public static IReadOnlyList<string> RouteStylesheets(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        if (path.Equals(CandidateDateOfBirthPathRules.DobCapturePath, StringComparison.OrdinalIgnoreCase))
        {
            return [CoachVariantBStylesheet];
        }

        if (path.StartsWith("/admin/scholen", StringComparison.OrdinalIgnoreCase))
        {
            return [WwwrootAssetCatalog.Url("css/features/scholen.css")];
        }

        if (path.Equals("/werkgever/kandidatenkaart", StringComparison.OrdinalIgnoreCase))
        {
            return KandidatenkaartCss;
        }

        if (path.Equals("/werkgever/sollicitaties", StringComparison.OrdinalIgnoreCase))
        {
            return [];
        }

        if (path.StartsWith("/werkgever/", StringComparison.OrdinalIgnoreCase))
        {
            return [WwwrootAssetCatalog.Url("css/features/bedrijvenkaart.css")];
        }

        if (path.StartsWith("/candidate/applications", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                WwwrootAssetCatalog.Url("css/features/candidate-header-strip.css"),
                WwwrootAssetCatalog.Url("css/features/kandidaat-banen.css"),
                WwwrootAssetCatalog.Url("css/features/banenkaart-illustrated.css"),
                WwwrootAssetCatalog.Url("css/features/sollicitaties-page.css"),
            ];
        }

        if (path.Equals("/profiel", StringComparison.OrdinalIgnoreCase)
            || (path.StartsWith("/candidate/profile", StringComparison.OrdinalIgnoreCase)
                && !path.StartsWith("/candidate/profile/bewerken", StringComparison.OrdinalIgnoreCase)
                && !path.StartsWith("/candidate/profile/reset", StringComparison.OrdinalIgnoreCase)))
        {
            return
            [
                WwwrootAssetCatalog.Url("css/features/candidate-header-strip.css"),
                WwwrootAssetCatalog.Url("css/features/profiel-page.css"),
            ];
        }

        if (path.Length is >= 8 and <= 13 && path.Trim('/').All(c => char.IsDigit(c) || c == '/'))
        {
            return [WwwrootAssetCatalog.Url("css/features/bedrijvenkaart.css")];
        }

        if (path.StartsWith("/werk-referentie/", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                WwwrootAssetCatalog.Url("css/features/reference-verification-hero.css"),
                WwwrootAssetCatalog.Url("css/features/reference-verification.css")
            ];
        }

        if (path.StartsWith("/preview/uwv-mockups", StringComparison.OrdinalIgnoreCase))
        {
            return UwvMockupRouteCss;
        }

        if (path.Equals("/banenkaart", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/banen", StringComparison.OrdinalIgnoreCase))
        {
            return RouteUsesCompactHeroCss(path)
                ? [WwwrootAssetCatalog.Url("css/features/candidate-hero-compact-preview.css")]
                : [];
        }

        if (Bedrijvenkaart.BedrijvenkaartSsrPaths.IsHostPath(path))
        {
            return [];
        }

        if (path.Equals("/carriere", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/carriere/leren", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/ondernemerscheck", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/wat-drijft-jou", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/candidate/adviseur-werk", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/deel/uwv-adviseur/", StringComparison.OrdinalIgnoreCase))
        {
            var uwvCss = new List<string>(UwvMockupRouteCss);
            if (RouteUsesCompactHeroCss(path))
            {
                uwvCss.Add(WwwrootAssetCatalog.Url("css/features/candidate-hero-compact-preview.css"));
            }

            return uwvCss;
        }

        if (path.Equals(OnboardingRoutes.KompasHubPath, StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                WwwrootAssetCatalog.Url("css/features/candidate-kompas-hub-layout.css"),
            ];
        }

        if (path == OnboardingRoutes.ClassicStartPath
            || path.Equals(OnboardingRoutes.WizardStartPath, StringComparison.OrdinalIgnoreCase)
            || path.Equals(OnboardingRoutes.KompasReadyPath, StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                WwwrootAssetCatalog.Url("css/features/admin.css"),
                WwwrootAssetCatalog.Url("css/features/onboarding-rustig.css"),
                WwwrootAssetCatalog.Url("css/features/onboarding-wizard-v3.css"),
                WwwrootAssetCatalog.Url("css/features/onboarding-client-nav.css"),
                WwwrootAssetCatalog.Url("css/features/lobsy-coach-ssr-chrome.css"),
                WwwrootAssetCatalog.Url("css/features/lobsy-coach-onboarding-v3.css"),
                WwwrootAssetCatalog.Url("css/features/lobsy-assistant-panel.css"),
            ];
        }

        if (path.Equals("/candidate/start/preview-strand", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                WwwrootAssetCatalog.Url("css/features/onboarding-rustig.css"),
            ];
        }

        if (RouteUsesCompactHeroCss(path))
        {
            var compactHero =
                new List<string> { WwwrootAssetCatalog.Url("css/features/candidate-hero-compact-preview.css") };
            if (RouteIncludesSsrCoachVariantB(path))
            {
                compactHero.Add(CoachVariantBStylesheet);
            }

            return compactHero;
        }

        if (IncludesLeerlingMboHboStyles(path))
        {
            return LeerlingMboHboStylesheets(path);
        }

        if (path.Equals("/ouder", StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                WwwrootAssetCatalog.UrlLeadingSlash("css/features/leerling-paspoort-g78.css"),
                WwwrootAssetCatalog.UrlLeadingSlash("css/features/ouder-questionnaire.css"),
            ];
        }

        if (path.Equals("/leerling/paspoort", StringComparison.OrdinalIgnoreCase)
            || (path.StartsWith("/leerling/beroep/", StringComparison.OrdinalIgnoreCase)
                && path.EndsWith("/dag", StringComparison.OrdinalIgnoreCase)))
        {
            return
            [
                .. LeerlingGroep78ThemeStylesheets(path),
                WwwrootAssetCatalog.UrlLeadingSlash("css/features/leerling-paspoort-g78.css"),
            ];
        }

        return IncludesLeerlingGroep78ThemeStyles(path)
            ? LeerlingGroep78ThemeStylesheets(path)
            : [];
    }

    public static bool IncludeMapPreconnect(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path is "/banenkaart" or "/banen" or "/bedrijvenkaart" or "/bedrijvenkaart/ssr" or "/werkgever/kandidatenkaart"
               || (path.Length == 8 && path.All(char.IsDigit));
    }

    public static bool IncludeLandingScript(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path is "/" or "/partner" or "/westland" or "/lancering" or "/werkgevers";
    }

    public static bool IncludeLeerlingLoginScript(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path.StartsWith("/leerling", StringComparison.Ordinal);
    }

    public static bool IncludeGratisDnaScript(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path is "/gratis-dna" or "/ontdek" or "/dna"
            || path.StartsWith(OnboardingRoutes.ClassicStartPath, StringComparison.Ordinal);
    }

    public static bool IncludeAccountMakenScript(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path is "/account-maken" or "/account-maken/code"
            || path.StartsWith("/account-maken/", StringComparison.Ordinal);
    }

    /// <summary>Versioned in <see cref="SchoolPortalSsrHtml"/> new-class form.</summary>
    public static string SchoolClassFormScriptUrl => WwwrootAssetCatalog.UrlLeadingSlash("js/school-class-form.js");

    /// <summary>Signup shell enhancement (hash #email focus).</summary>
    public static string AccountMakenScriptUrl => WwwrootAssetCatalog.Url("js/account-maken.js");

    /// <summary>Static signup shells skip app.min.css — ship login-form + provider-btn rules locally.</summary>
    public static bool IncludeSignupStaticCss(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path is "/account-maken" or "/account-maken/code"
            || path.StartsWith("/account-maken/", StringComparison.Ordinal);
    }

    public static bool IncludeOnboardingClientScript(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path.StartsWith(OnboardingRoutes.ClassicStartPath, StringComparison.Ordinal);
    }

    public static bool IncludeBanenkaartClientScript(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path is "/banenkaart" or "/banen";
    }

    public static bool IncludeBedrijvenkaartClientScript(string? rawPath)
        => Bedrijvenkaart.BedrijvenkaartSsrPaths.IsHostPath(PageSeoCatalog.Normalize(rawPath));

    public static bool IncludeBedrijvenkaartSsrLayoutScript(string? rawPath)
        => IncludeBedrijvenkaartClientScript(rawPath);

    /// <summary>Lean styles for <c>[NoBlazorRuntime]</c> bedrijvenkaart SSR.</summary>
    public static IReadOnlyList<string> BedrijvenkaartSsrStylesheets() =>
    [
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/candidate-header-strip.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/banenkaart-page.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/kandidaat-banen.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/banenkaart.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/banenkaart-illustrated.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/bedrijvenkaart.css"),
    ];

    /// <summary>Idle prefetch of banenkaart catalog + map assets (candidate paspoort home).</summary>
    public static bool IncludeBanenkaartPrefetch(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path is "/candidate/paspoort";
    }

    /// <summary>Lean styles for <c>[NoBlazorRuntime]</c> banenkaart SSR (skip render-blocking app.min.css).</summary>
    public static IReadOnlyList<string> BanenkaartSsrStylesheets() =>
    [
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/candidate-header-strip.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/banenkaart-page.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/kandidaat-banen.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/banenkaart.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/banenkaart-illustrated.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/banenkaart-lagen.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/lobsy-coach-variant-b.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/lobsy-coach-global-placement.css"),
        WwwrootAssetCatalog.UrlLeadingSlash("css/features/lobsy-coach-ssr-chrome.css"),
    ];

    /// <summary>Candidate header + shell chrome when banenkaart SSR runs without full Blazor app.min.css.</summary>
    public static IReadOnlyList<string> BanenkaartAuthenticatedShellCss() =>
    [
        WwwrootAssetCatalog.Url("css/features/banenkaart-auth-chrome.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-assistant-panel.css"),
        WwwrootAssetCatalog.Url("css/features/form-fields.css"),
        WwwrootAssetCatalog.Url("css/features/nav-feedback.css"),
        WwwrootAssetCatalog.Url("css/features/candidate-header-tablet.css"),
    ];

    /// <summary>WgTopBar auth controls (NL/EN, bell, profile) on plain #878 banenkaart without full app.min.css.</summary>
    public static IReadOnlyList<string> CandidatePlainBanenkaartHeadCss() =>
    [
        WwwrootAssetCatalog.Url("css/features/banenkaart-auth-chrome.css"),
        WwwrootAssetCatalog.Url("css/features/form-fields.css"),
    ];

    /// <summary>Primary nav + bottom bar styles for logged-in candidate NoBlazor SSR pages.</summary>
    public static IReadOnlyList<string> CandidateNoBlazorChromeCss() =>
    [
        WwwrootAssetCatalog.Url("css/features/candidate-no-blazor-chrome.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-pill.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-variant-b.css"),
        WwwrootAssetCatalog.Url("css/features/lobsy-coach-global-placement.css"),
    ];

    public static bool IncludeVacancyWizardScript(string? rawPath)
    {
        var path = PageSeoCatalog.Normalize(rawPath);
        return path.StartsWith("/werkgever/vacatures", StringComparison.Ordinal);
    }

    public static bool IncludeWerkgeverApplicationsListScript(string? rawPath)
        => Werkgever.WerkgeverApplicationsListSsrPaths.IsListHostPath(PageSeoCatalog.Normalize(rawPath));

    private static void AppendUnique(List<string> list, Area areas, Area flag, string[] urls)
    {
        if ((areas & flag) == 0)
        {
            return;
        }

        foreach (var url in urls)
        {
            if (!list.Contains(url, StringComparer.Ordinal))
            {
                list.Add(url);
            }
        }
    }
}
