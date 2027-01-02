namespace Jobsy.Web.Navigation;

public enum AdminMainPillar
{
    Algemeen,
    Scholen,
    Onboarding,
    Vacatures
}

public sealed record AdminMainTabItem(
    AdminMainPillar Pillar,
    string LabelKey,
    string DefaultHref,
    string IconSvg,
    string? TodoCountKey = null);

public sealed record AdminSubTabItem(
    string Key,
    string LabelKey,
    string Href,
    IReadOnlyList<string> PathPrefixes);

public sealed record AdminBeherenChipItem(
    string LabelKey,
    string Href,
    string? CountKey = null);

/// <summary>
/// Top-level admin IA: four main tabs and sub-tabs per pillar (mockups admin-pijlers).
/// <see cref="AdminNav"/> remains the route registry for all legacy hrefs and breadcrumbs.
/// </summary>
public static class AdminPillarNav
{
    public static readonly IReadOnlyList<AdminMainTabItem> MainTabs =
    [
        new(AdminMainPillar.Algemeen, "AdminPillar.Algemeen", "/admin", NavIcons.Home, "todo"),
        new(AdminMainPillar.Scholen, "AdminPillar.Scholen", "/admin/scholen/dashboard", NavIcons.Companies),
        new(AdminMainPillar.Onboarding, "AdminPillar.Onboarding", "/admin/onboarding", NavIcons.Users),
        new(AdminMainPillar.Vacatures, "AdminPillar.Vacatures", "/admin/vacatures/dashboard", NavIcons.Vacancies, "moderation"),
    ];

    private static readonly IReadOnlyList<AdminSubTabItem> ScholenSubTabs =
    [
        new("dashboard", "AdminPillar.Sub.Dashboard", "/admin/scholen/dashboard",
            ["/admin/scholen/dashboard"]),
        new("beheren", "AdminPillar.Sub.Beheren", "/admin/scholen",
            ["/admin/scholen", "/admin/scholen/rapportage"]),
        new("accounts", "AdminPillar.Sub.Accounts", "/admin/scholen/accounts",
            ["/admin/scholen/accounts"]),
        new("instellingen", "AdminPillar.Sub.Instellingen", "/admin/scholen/instellingen",
            ["/admin/scholen/instellingen"]),
    ];

    private static readonly IReadOnlyList<AdminSubTabItem> OnboardingSubTabs =
    [
        new("dashboard", "AdminPillar.Sub.Dashboard", "/admin/onboarding",
            ["/admin/onboarding"]),
        new("beheren", "AdminPillar.Sub.Beheren", "/admin/kandidaten",
            ["/admin/kandidaten", "/admin/research", "/admin/paspoortpartners"]),
        new("accounts", "AdminPillar.Sub.Accounts", "/admin/onboarding/accounts",
            ["/admin/onboarding/accounts"]),
        new("instellingen", "AdminPillar.Sub.Instellingen", "/admin/onboarding/instellingen",
            ["/admin/onboarding/instellingen"]),
    ];

    private static readonly IReadOnlyList<AdminSubTabItem> VacaturesSubTabs =
    [
        new("dashboard", "AdminPillar.Sub.Dashboard", "/admin/vacatures/dashboard",
            ["/admin/vacatures/dashboard"]),
        new("beheren", "AdminPillar.Sub.Beheren", "/admin/vacatures",
            [
                "/admin/vacatures", "/admin/vacatures/ats", "/admin/vacatures/moderatie",
                "/admin/vacatures/categorieen", "/admin/organisaties", "/admin/organisaties/aanvragen",
                "/admin/organisaties/regios", "/admin/werkgeververificatie"
            ]),
        new("accounts", "AdminPillar.Sub.Accounts", "/admin/vacatures/accounts",
            ["/admin/vacatures/accounts"]),
        new("instellingen", "AdminPillar.Sub.Instellingen", "/admin/vacatures/instellingen",
            ["/admin/vacatures/instellingen"]),
    ];

    private static readonly IReadOnlyList<AdminSubTabItem> AlgemeenSubTabs =
    [
        new("overzicht", "AdminPillar.Sub.Overzicht", "/admin",
            ["/admin", "/admin/te-doen", "/admin/takenlijst", "/admin/feedback"]),
        new("instellingen", "AdminPillar.Sub.Instellingen", "/admin/instellingen",
            ["/admin/instellingen", "/admin/instellingen/algemeen", "/admin/instellingen/integraties"]),
        new("gebruikers", "AdminPillar.Sub.Gebruikers", "/admin/gebruikers",
            ["/admin/gebruikers"]),
        new("financien", "AdminPillar.Sub.Financien", "/admin/financien",
            ["/admin/financien"]),
        new("content", "AdminPillar.Sub.Content", "/admin/content/paginas",
            ["/admin/content"]),
        new("beveiliging", "AdminPillar.Sub.Beveiliging", "/admin/beveiliging",
            ["/admin/beveiliging"]),
    ];

    public static AdminMainPillar? ResolvePillar(string relativePath)
    {
        var path = AdminNav.Normalize(relativePath);
        foreach (var tab in MainTabs)
        {
            if (PathBelongsToPillar(path, tab.Pillar))
            {
                return tab.Pillar;
            }
        }

        return null;
    }

    public static IReadOnlyList<AdminSubTabItem> SubTabsFor(AdminMainPillar pillar)
        => pillar switch
        {
            AdminMainPillar.Algemeen => AlgemeenSubTabs,
            AdminMainPillar.Scholen => ScholenSubTabs,
            AdminMainPillar.Onboarding => OnboardingSubTabs,
            AdminMainPillar.Vacatures => VacaturesSubTabs,
            _ => []
        };

    public static AdminSubTabItem? ResolveSubTab(string relativePath)
    {
        var pillar = ResolvePillar(relativePath);
        if (pillar is null)
        {
            return null;
        }

        var path = AdminNav.Normalize(relativePath);
        AdminSubTabItem? best = null;
        var bestScore = -1;
        foreach (var sub in SubTabsFor(pillar.Value))
        {
            foreach (var prefix in sub.PathPrefixes)
            {
                var norm = AdminNav.Normalize(prefix);
                if (string.Equals(path, norm, StringComparison.OrdinalIgnoreCase))
                {
                    return sub;
                }

                if (norm is "/" or "/admin")
                {
                    continue;
                }

                if (path.StartsWith(norm + "/", StringComparison.OrdinalIgnoreCase))
                {
                    var score = norm.Length;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = sub;
                    }
                }
            }
        }

        return best;
    }

    public static bool SubTabIsActive(string relativePath, AdminSubTabItem sub)
    {
        var resolved = ResolveSubTab(relativePath);
        return resolved is not null
               && string.Equals(resolved.Key, sub.Key, StringComparison.Ordinal);
    }

    public static bool MainTabIsActive(string relativePath, AdminMainTabItem tab)
    {
        var pillar = ResolvePillar(relativePath);
        return pillar == tab.Pillar;
    }

    public static IReadOnlyList<AdminBeherenChipItem> BeherenChips(AdminMainPillar pillar)
        => pillar switch
        {
            AdminMainPillar.Scholen =>
            [
                new("AdminScholen.ListTitle", "/admin/scholen"),
                new("AdminScholen.Nav.Report", "/admin/scholen/rapportage"),
                new("AdminScholen.Nav.FeedbackLeerlingen", "/admin/scholen/feedback-leerlingen"),
                new("AdminScholen.Nav.Downloads", "/admin/scholen/downloads"),
                new("AdminScholen.Nav.Gemeenten", "/admin/scholen/gemeenten"),
            ],
            AdminMainPillar.Onboarding =>
            [
                new("AdminNav.Candidates", "/admin/kandidaten"),
                new("AdminNav.Research", "/admin/research"),
                new("AdminNav.PassportPartners", "/admin/paspoortpartners"),
            ],
            AdminMainPillar.Vacatures =>
            [
                new("AdminNav.Vacancies", "/admin/vacatures"),
                new("AdminNav.Ats", "/admin/vacatures/ats"),
                new("AdminNav.Moderation", "/admin/vacatures/moderatie", "moderation"),
                new("AdminNav.CategoriesWages", "/admin/vacatures/categorieen"),
                new("AdminNav.Companies", "/admin/organisaties"),
                new("AdminNav.Requests", "/admin/organisaties/aanvragen", "org-requests"),
                new("Nav.WerkgeverVerificatie", "/admin/werkgeververificatie"),
            ],
            _ => []
        };

    public static string? PrimaryActionLabelKey(AdminMainPillar pillar)
        => pillar switch
        {
            AdminMainPillar.Scholen => "AdminPillar.Action.School",
            AdminMainPillar.Onboarding => "AdminPillar.Action.Candidate",
            AdminMainPillar.Vacatures => "AdminPillar.Action.Vacancy",
            _ => null
        };

    public static string? PillarPageTitleKey(AdminMainPillar pillar)
        => pillar switch
        {
            AdminMainPillar.Scholen => "AdminPillar.Scholen",
            AdminMainPillar.Onboarding => "AdminPillar.Onboarding",
            AdminMainPillar.Vacatures => "AdminPillar.Vacatures",
            AdminMainPillar.Algemeen => "AdminPillar.Algemeen",
            _ => null
        };

    public static AdminBeherenChipItem? ResolveBeherenChip(AdminMainPillar pillar, string normalizedPath)
    {
        foreach (var chip in BeherenChips(pillar))
        {
            if (string.Equals(AdminNav.Normalize(chip.Href), normalizedPath, StringComparison.OrdinalIgnoreCase))
            {
                return chip;
            }
        }

        return null;
    }

    public static IReadOnlyList<(string LabelKey, string? Href, bool IsCurrent)> PillarCrumbs(
        string relativePath,
        string? detail = null)
    {
        var crumbs = new List<(string LabelKey, string? Href, bool IsCurrent)>
        {
            ("AdminShell.Beheer", "/admin", false)
        };

        var pillar = ResolvePillar(relativePath);
        if (pillar is null)
        {
            if (!string.IsNullOrWhiteSpace(detail))
            {
                crumbs.Add((detail, null, true));
            }

            return crumbs;
        }

        var path = AdminNav.Normalize(relativePath);
        var pillarKey = PillarPageTitleKey(pillar.Value)!;
        var beherenChip = ResolveBeherenChip(pillar.Value, path);
        if (beherenChip is not null && string.IsNullOrWhiteSpace(detail))
        {
            crumbs.Add((pillarKey, MainTabs.First(t => t.Pillar == pillar).DefaultHref, false));
            var chipLabel = string.Equals(path, "/admin/scholen/feedback-leerlingen", StringComparison.OrdinalIgnoreCase)
                ? "AdminScholen.Breadcrumb.Feedback"
                : beherenChip.LabelKey;
            crumbs.Add((chipLabel, null, true));
            return crumbs;
        }

        var sub = ResolveSubTab(relativePath);
        crumbs.Add((pillarKey, MainTabs.First(t => t.Pillar == pillar).DefaultHref, false));
        if (sub is not null)
        {
            var current = string.IsNullOrWhiteSpace(detail);
            crumbs.Add((sub.LabelKey, current ? null : sub.Href, current));
        }

        if (!string.IsNullOrWhiteSpace(detail))
        {
            crumbs.Add((detail, null, true));
        }

        return crumbs;
    }

    private static bool PathBelongsToPillar(string path, AdminMainPillar pillar)
    {
        foreach (var sub in SubTabsFor(pillar))
        {
            foreach (var prefix in sub.PathPrefixes)
            {
                var norm = AdminNav.Normalize(prefix);
                if (string.Equals(path, norm, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (norm is "/" or "/admin")
                {
                    continue;
                }

                if (path.StartsWith(norm + "/", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        if (pillar == AdminMainPillar.Scholen
            && path.StartsWith("/admin/scholen/", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (pillar == AdminMainPillar.Vacatures
            && (path.StartsWith("/admin/vacatures/", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith("/admin/organisaties", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith("/admin/werkgeververificatie", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        return false;
    }
}
