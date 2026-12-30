using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using static Jobsy.Web.Gemeente.GemeenteHtml;

namespace Jobsy.Web.Gemeente;

/// <summary>Dashboard with five tabs (Samenhang, Scholen, Werkzoekenden, Competenties, Vacatures).</summary>
public static class GemeenteDashboardPage
{
    private static readonly string[] FunnelColors = ["#EBD39C", "#E4C782", "#DCBA69", "#C89B3C", "#4AA89E", "#0D9488", "#10B981"];

    public static MunicipalityDashboardQuery ParseQuery(string tab, IQueryCollection q)
    {
        static string? S(IQueryCollection q, string key) => string.IsNullOrWhiteSpace(q[key]) ? null : q[key].ToString().Trim();
        return new MunicipalityDashboardQuery(
            MunicipalityCatalog.NormalizeTab(tab),
            Guid.TryParse(q["regio"], out var r) ? r : null,
            S(q, "periode"),
            S(q, "van"),
            S(q, "tot"),
            S(q, "vergelijk"),
            Guid.TryParse(q["school"], out var s) ? s : null,
            S(q, "test"),
            S(q, "soort"),
            S(q, "sector"));
    }

    /// <summary>Query string with the filters that apply to every tab (regio, periode, vergelijk).</summary>
    public static string SharedQuery(MunicipalityFiltersDto f)
    {
        var parts = new List<string>();
        if (f.RegionId.Length > 0)
        {
            parts.Add("regio=" + Uri.EscapeDataString(f.RegionId));
        }

        parts.Add("periode=" + Uri.EscapeDataString(f.Period));
        if (f.Period == MunicipalityPeriod.Custom)
        {
            parts.Add("van=" + Uri.EscapeDataString(f.FromMonth));
            parts.Add("tot=" + Uri.EscapeDataString(f.ToMonth));
        }

        parts.Add("vergelijk=" + Uri.EscapeDataString(f.Compare));
        return "?" + string.Join('&', parts);
    }

    public static string Render(MunicipalityDashboardDto d, string currentQuery)
    {
        var sb = new StringBuilder(48_000);
        var tabHref = GemeenteRoutes.TabHref(d.Tab);
        var printHref = tabHref + (string.IsNullOrEmpty(currentQuery) ? "?print=1" : currentQuery + "&print=1");

        sb.Append("<header class=\"v2-header\"><div><div class=\"v2-title-row\"><h1>Dashboard</h1></div>")
            .Append("<p class=\"v2-subtitle\">Wat gebeurt er in de gemeente met leren en werk, en waar kun je iets doen?</p></div>")
            .Append("<div class=\"v2-header-actions\"><a class=\"v2-btn-ghost\" href=\"").Append(E(printHref)).Append("\" data-gm-print>")
            .Append(Icon("print", 14)).Append("Printversie</a></div></header>");
        sb.Append("<p class=\"v2-print-meta\">").Append(E(d.MunicipalityName)).Append(" · ").Append(E(TabLabel(d.Tab))).Append(" · ")
            .Append(E(d.PeriodLabel)).Append(" · Bijgewerkt op ").Append(d.UpdatedOn.ToString("dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture)).Append("</p>");

        sb.Append("<div class=\"v2-privacy\">").Append(Icon("lock", 16))
            .Append("<div>Je ziet nooit namen of losse antwoorden. Alleen totalen. Is een groep kleiner dan 5, dan staat er ‘minder dan 5’. Cijfers van een school tellen alleen mee als die school toestemming gaf.</div></div>");

        AppendTabs(sb, d);
        AppendFilters(sb, d, tabHref);

        if (d.PupilPeriodNote is { Length: > 0 } note && d.Tab is MunicipalityCatalog.TabSamenhang or MunicipalityCatalog.TabScholen or MunicipalityCatalog.TabCompetenties)
        {
            sb.Append("<div class=\"v2-info-box\" style=\"margin-bottom:16px;\">").Append(E(note)).Append("</div>");
        }

        var shared = SharedQuery(d.Filters);
        switch (d.Tab)
        {
            case MunicipalityCatalog.TabScholen when d.Scholen is { } s:
                Scholen(sb, s);
                break;
            case MunicipalityCatalog.TabWerkzoekenden when d.Werkzoekenden is { } w:
                Werkzoekenden(sb, w);
                break;
            case MunicipalityCatalog.TabCompetenties when d.Competenties is { } c:
                Competenties(sb, c);
                break;
            case MunicipalityCatalog.TabVacatures when d.Vacatures is { } v:
                Vacatures(sb, v);
                break;
            default:
                if (d.Samenhang is { } sh)
                {
                    Samenhang(sb, sh, d.AreaLabel, shared);
                }

                break;
        }

        return sb.ToString();
    }

    private static string TabLabel(string tab) => MunicipalityCatalog.Tabs.FirstOrDefault(t => t.Key == tab).Label ?? "Samenhang";

    private static void AppendTabs(StringBuilder sb, MunicipalityDashboardDto d)
    {
        var shared = SharedQuery(d.Filters);
        sb.Append("<nav class=\"v2-tabs\" aria-label=\"Dashboard-onderdelen\">");
        foreach (var (key, label) in MunicipalityCatalog.Tabs)
        {
            var active = key == d.Tab;
            sb.Append("<a class=\"v2-tab").Append(active ? " is-active" : string.Empty).Append("\" href=\"").Append(E(GemeenteRoutes.TabHref(key) + shared)).Append('"')
                .Append(active ? " aria-current=\"page\"" : string.Empty).Append('>').Append(E(label));
            var badge = key switch
            {
                MunicipalityCatalog.TabScholen => d.Badges.Schools,
                MunicipalityCatalog.TabWerkzoekenden when !d.Badges.JobSeekers.IsHidden => Fmt(d.Badges.JobSeekers),
                MunicipalityCatalog.TabVacatures when !d.Badges.OpenVacancies.IsHidden => Fmt(d.Badges.OpenVacancies),
                _ => null,
            };
            if (badge is not null)
            {
                sb.Append("<span class=\"v2-tab__badge\">").Append(E(badge)).Append("</span>");
            }

            sb.Append("</a>");
        }

        sb.Append("</nav>");
    }

    private static void Select(StringBuilder sb, string name, string label, IReadOnlyList<MunicipalityOptionDto> options, string selected)
    {
        var id = "gm-f-" + name;
        sb.Append("<div class=\"v2-filter\"><label for=\"").Append(id).Append("\">").Append(E(label)).Append("</label><select class=\"v2-select\" id=\"")
            .Append(id).Append("\" name=\"").Append(name).Append("\">");
        foreach (var o in options)
        {
            sb.Append("<option value=\"").Append(E(o.Value)).Append('"').Append(o.Value == selected ? " selected" : string.Empty).Append('>').Append(E(o.Label)).Append("</option>");
        }

        sb.Append("</select></div>");
    }

    private static void AppendFilters(StringBuilder sb, MunicipalityDashboardDto d, string tabHref)
    {
        var f = d.Filters;
        sb.Append("<section class=\"v2-filters-wrap\" aria-label=\"Filters\"><form class=\"v2-filters-form\" method=\"get\" action=\"").Append(E(tabHref)).Append("\" data-gm-filters>");
        sb.Append("<div class=\"v2-filters-mobile-bar\"><button type=\"button\" class=\"v2-btn-ghost v2-filters-mobile-toggle\" data-gm-filters-toggle aria-expanded=\"false\">")
            .Append(Icon("filter", 14)).Append("Filters (").Append(f.ActiveCount).Append(")</button><span class=\"v2-chip\">").Append(E(d.PeriodLabel)).Append("</span></div>");
        sb.Append("<div class=\"v2-filters-row\">");
        Select(sb, "regio", "Regio", f.Regions, f.RegionId);
        Select(sb, "periode", "Periode", f.Periods, f.Period);
        var custom = f.Period == MunicipalityPeriod.Custom;
        sb.Append("<div class=\"v2-filter v2-filter--months\" data-gm-custom-months").Append(custom ? string.Empty : " hidden")
            .Append("><label for=\"gm-f-van\">Maanden (van en tot en met)</label><div class=\"v2-month-range\"><input class=\"v2-input\" type=\"month\" id=\"gm-f-van\" name=\"van\" value=\"")
            .Append(E(f.FromMonth)).Append('"').Append(custom ? string.Empty : " disabled").Append(" aria-label=\"Van maand\" /><span>t/m</span><input class=\"v2-input\" type=\"month\" name=\"tot\" value=\"")
            .Append(E(f.ToMonth)).Append('"').Append(custom ? string.Empty : " disabled").Append(" aria-label=\"Tot en met maand\" /></div></div>");
        Select(sb, "vergelijk", "Vergelijk met", f.Compares, f.Compare);
        if (d.Tab is MunicipalityCatalog.TabScholen or MunicipalityCatalog.TabCompetenties)
        {
            Select(sb, "school", "School", f.Schools, f.SchoolId);
            Select(sb, "test", "Test", f.Tests, f.Test);
        }

        if (d.Tab == MunicipalityCatalog.TabVacatures)
        {
            Select(sb, "soort", "Soort vacature", f.VacancyKinds, f.VacancyKind);
            Select(sb, "sector", "Sector", f.Sectors, f.Sector);
        }

        sb.Append("<button type=\"submit\" class=\"v2-btn-primary v2-filters-apply\">Toepassen</button></div>");
        sb.Append("<div class=\"v2-filters-meta\"><div class=\"v2-chips\">");
        foreach (var chip in f.Chips)
        {
            sb.Append("<span class=\"v2-chip\">").Append(E(chip)).Append("</span>");
        }

        sb.Append("<a class=\"v2-chip-clear\" href=\"").Append(E(tabHref)).Append("\">Wis filters</a></div><span>Cijfers van <strong>")
            .Append(d.SharingSchools).Append(" van de ").Append(d.LinkedSchools).Append(d.LinkedSchools == 1 ? " school" : " scholen").Append("</strong>. Bijgewerkt op ")
            .Append(d.UpdatedOn.ToString("dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture)).Append(".</span></div></form></section>");
    }

    // ------------------------------------------------------------------ Samenhang

    private static void Samenhang(StringBuilder sb, MunicipalitySamenhangDto s, string areaLabel, string shared)
    {
        if (s.Insights.Count > 0)
        {
            sb.Append("<div class=\"v2-sec-head\" style=\"margin-top:4px;\"><h2>Wat valt op</h2><p>Gekozen op basis van de grootste verschillen in deze periode</p></div>");
            sb.Append("<section class=\"v2-insights-grid\" aria-label=\"Wat valt op\">");
            foreach (var i in s.Insights)
            {
                var tone = i.Tone is "teal" or "coral" ? " v2-insight-card--" + i.Tone : string.Empty;
                var href = GemeenteRoutes.TabHref(i.CtaTab) + shared + (i.CtaAnchor is null ? string.Empty : "#" + i.CtaAnchor);
                sb.Append("<article class=\"v2-insight-card").Append(tone).Append("\"><div><span class=\"v2-insight-tag\">").Append(E(i.Tag)).Append("</span><p class=\"v2-insight-text\">");
                foreach (var part in i.Text)
                {
                    sb.Append(part.Strong ? "<strong>" : string.Empty).Append(E(part.Text)).Append(part.Strong ? "</strong>" : string.Empty);
                }

                sb.Append("</p></div><a class=\"v2-insight-cta\" href=\"").Append(E(href)).Append("\">").Append(E(i.CtaLabel)).Append("</a></article>");
            }

            sb.Append("</section>");
        }

        sb.Append("<section class=\"v2-kpi-grid\" aria-label=\"Kerncijfers\">");
        foreach (var k in s.Kpis)
        {
            sb.Append("<div class=\"v2-kpi\"><div class=\"v2-kpi__top\"><span class=\"v2-kpi__label\">").Append(E(k.Label)).Append("</span>");
            if (k.Delta is { } delta)
            {
                var (cls, sign) = delta > 0 ? ("up", "▲ ") : delta < 0 ? ("down", "▼ ") : ("flat", "= ");
                sb.Append("<span class=\"v2-delta v2-delta--").Append(cls).Append("\" title=\"Verschil met de vergelijkingsperiode\">").Append(sign).Append(Fmt(Math.Abs(delta))).Append("</span>");
            }

            sb.Append("</div><div class=\"v2-kpi__mid\"><div>");
            if (k.Value.Value is { } v)
            {
                sb.Append("<span class=\"v2-kpi__val\" data-gm-count=\"").Append(v).Append("\">").Append(Fmt(v)).Append("</span>");
                if (!string.IsNullOrEmpty(k.Sub))
                {
                    sb.Append("<span class=\"v2-kpi__sub\">").Append(E(k.Sub)).Append("</span>");
                }
            }
            else
            {
                sb.Append("<span class=\"v2-kpi__val\" style=\"font-size:1.05rem;\">minder dan 5</span>");
            }

            sb.Append("</div><span class=\"v2-kpi__spark\">").Append(Sparkline(k.Sparkline, k.Color)).Append("</span></div><div class=\"v2-kpi__foot\">").Append(E(k.Foot)).Append("</div></div>");
        }

        sb.Append("</section>");

        // Verborgen talent
        sb.Append("<section class=\"v2-card\" id=\"verborgen-talent\">");
        CardHead(sb, "Verborgen talent", "Werkzoekenden die goed passen bij werk hier, maar er zelf niet naar zoeken.",
            (s.HiddenTalent.Rows.Count > 0 ? TableToggle() : string.Empty) + MoreLink("Meer details →", GemeenteRoutes.TabHref(MunicipalityCatalog.TabWerkzoekenden) + shared));
        if (s.HiddenTalent.Rows.Count == 0)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">");
            Legend(sb, ("var(--v2-teal)", "Past goed bij vacatures in deze sector"), ("var(--v2-gold)", "Zoekt zelf nog niet in deze sector"));
            Paired(sb, s.HiddenTalent.Rows);
            sb.Append("</div>");
            PairedTable(sb, "Verborgen talent per sector", "Sector", s.HiddenTalent.Rows);
        }

        Note(sb, "Alleen matchberekeningen van de laatste 30 dagen tellen mee. De gemeente ziet nooit wie dit zijn.");
        ActionBar(sb, "Organiseer met werkgevers een kennismaking. Lobsy nodigt alleen mensen uit die dat willen.");
        sb.Append("</section>");

        // Regio-overzicht
        sb.Append("<section class=\"v2-card\">");
        CardHead(sb, $"Regio-overzicht: talent en werk in {areaLabel}", "Totalen per deelgebied. Leerlingcijfers alleen waar minstens 2 scholen cijfers delen.",
            s.RegionTiles.Count > 0 ? TableToggle() : null);
        if (s.RegionTiles.Count == 0)
        {
            Empty(sb, "Er zijn nog geen deelgebieden ingesteld. Lobsy-beheer zet ze voor je klaar.");
        }
        else
        {
            sb.Append("<div class=\"v2-region-grid v2-chart\">");
            foreach (var t in s.RegionTiles)
            {
                var (pillTone, pillText) = t.SchoolsHidden
                    ? ("muted", "Te weinig scholen")
                    : t.TestReach.Value is { } reach ? (reach >= 85 ? "ok" : reach >= 60 ? "warn" : "alert", $"{reach}% testbereik") : ("muted", "Testbereik: minder dan 5");
                sb.Append("<div class=\"v2-region-tile\"><div class=\"v2-region-tile__head\"><span class=\"v2-region-tile__name\">").Append(E(t.Name)).Append("</span>")
                    .Append(Pill(pillText, pillTone)).Append("</div><span class=\"v2-region-tile__kernen\">").Append(E(t.Kernen)).Append("</span><div class=\"v2-region-stats\">");
                RegionStat(sb, t.SchoolsHidden ? "–" : Fmt(t.Pupils), t.TestLabel);
                RegionStat(sb, Fmt(t.JobSeekers), "werkzoekenden");
                RegionStat(sb, Fmt(t.OpenVacancies), "open vacatures");
                RegionStat(sb, MunicipalityPrivacy.Format(t.BikeShare), "binnen 30 min. fietsen");
                sb.Append("</div></div>");
            }

            sb.Append("</div>");
            TableAlt(
                sb,
                "Regio-overzicht",
                ["Deelgebied", "Kernen", "Testbereik", "Leerlingen", "Werkzoekenden", "Open vacatures", "Binnen 30 min. fietsen"],
                s.RegionTiles.Select(t => (IReadOnlyList<string>)[t.Name, t.Kernen, t.SchoolsHidden ? "te weinig scholen" : Fmt(t.TestReach), t.SchoolsHidden ? "–" : Fmt(t.Pupils), Fmt(t.JobSeekers), Fmt(t.OpenVacancies), MunicipalityPrivacy.Format(t.BikeShare)]));
        }

        Note(sb, "Alleen totalen per deelgebied, nooit stippen of adressen van personen.");
        sb.Append("</section>");

        sb.Append("<div class=\"v2-grid-2\">");
        BarriersCard(sb, s.Barriers, compact: true, shared);
        BikeCard(sb, s.BikeReach, shared);
        sb.Append("</div>");

        InterestsCard(sb, s.Interests, samenhang: true, shared);
    }

    private static void RegionStat(StringBuilder sb, string value, string label)
        => sb.Append("<div class=\"v2-region-stat\"><b>").Append(E(value)).Append("</b><span>").Append(E(label)).Append("</span></div>");

    private static void BarriersCard(StringBuilder sb, MunicipalityBarriersDto b, bool compact, string shared)
    {
        var empty = b.GoodMatches.IsHidden || b.Rows.All(r => r.Pct.IsHidden);
        sb.Append("<section class=\"v2-card\"><div>");
        CardHead(
            sb,
            "Wat houdt werkzoekenden tegen?",
            compact ? "Meest voorkomende drempels bij goede matches in de regio." : "Detail per drempel bij goede matches in de regio.",
            compact ? MoreLink("Details →", GemeenteRoutes.TabHref(MunicipalityCatalog.TabWerkzoekenden) + shared) : empty ? null : TableToggle(shortLabel: true));
        if (empty)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">");
            if (compact && b.HeroNumber is not null)
            {
                sb.Append("<div class=\"v2-hero-stat\"><span class=\"v2-hero-stat__num\">").Append(E(b.HeroNumber)).Append("</span><span class=\"v2-hero-stat__txt\">")
                    .Append(E(b.HeroText)).Append("</span></div>");
            }

            Bars(sb, b.Rows);
            sb.Append("</div>");
            if (!compact)
            {
                BarTable(sb, "Drempels bij goede matches", "Drempel", b.Rows, "Aandeel");
            }
        }

        sb.Append("</div>");
        ActionBar(sb, "Kies waar je mee helpt: vervoer, uren, een cursus of een rijbewijs.");
        sb.Append("</section>");
    }

    private static void BikeCard(StringBuilder sb, MunicipalityBikeReachDto b, string shared)
    {
        sb.Append("<section class=\"v2-card\"><div>");
        CardHead(
            sb,
            "Werkzoekenden zonder auto: hoeveel werk ligt binnen 30 minuten fietsen?",
            b.JobSeekersWithoutCar.IsHidden ? "Alleen fietsafstand." : $"{Fmt(b.JobSeekersWithoutCar)} werkzoekenden zonder eigen auto · alleen fietsafstand.",
            MoreLink("Details →", GemeenteRoutes.TabHref(MunicipalityCatalog.TabWerkzoekenden) + shared));
        if (b.JobSeekersWithoutCar.IsHidden || b.WithinBikeShare.IsHidden)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-donut-wrap\">").Append(Donut(b.WithinBikeShare.Value!.Value, "op fietsafstand")).Append("<div><p style=\"margin:0 0 8px;font-size:0.86rem;line-height:1.45;color:var(--v2-ink);\"><strong>")
                .Append(b.WithinBikeShare.Value).Append("%</strong> van de open vacatures ligt binnen 30 minuten fietsen.");
            if (b.NeedsLicenseShare.Value is { } lic)
            {
                sb.Append(" <strong>").Append(lic).Append("%</strong> vraagt een rijbewijs of auto.");
            }

            sb.Append("</p><div style=\"display:flex;flex-wrap:wrap;gap:6px;\">");
            foreach (var row in b.PerKern.Take(6))
            {
                var tone = row.Tone switch { "teal" => "ok", "gold" => "warn", "coral" => "alert", _ => "muted" };
                sb.Append(Pill(row.Pct.Value is { } p ? $"{row.Label} {p}%" : $"{row.Label}: minder dan 5", tone));
            }

            sb.Append("</div></div></div>");
        }

        sb.Append("</div>");
        ActionBar(sb, "Zet fietsplannen of vervoer gericht in voor kernen waar minder werk op fietsafstand ligt.");
        sb.Append("</section>");
    }

    private static void InterestsCard(StringBuilder sb, MunicipalityInterestsDto i, bool samenhang, string shared)
    {
        var empty = i.Pupils.IsHidden && i.JobSeekers.IsHidden;
        sb.Append("<section class=\"v2-card\">");
        CardHead(
            sb,
            samenhang ? "Waar krijgen leerlingen en werkzoekenden energie van?" : "Interesses: leerlingen en werkzoekenden naast elkaar",
            samenhang
                ? "De 6 interesses naast het aandeel open vacatures in passende sectoren. Hulp bij voorlichting, geen voorspelling."
                : "Dezelfde 6 interesses uit de test. Iedereen heeft een top 3, dus samen is het meer dan 100%.",
            (empty ? string.Empty : TableToggle()) + (samenhang ? MoreLink("Meer details →", GemeenteRoutes.TabHref(MunicipalityCatalog.TabCompetenties) + shared) : string.Empty));
        if (empty)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">");
            var legend = new List<(string, string)>
            {
                ("var(--v2-gold)", i.Pupils.IsHidden ? $"Leerlingen, {i.PupilTestLabel} (minder dan 5)" : $"Leerlingen, {i.PupilTestLabel} ({Fmt(i.Pupils)})"),
                ("var(--v2-teal)", $"Werkzoekenden ({Fmt(i.JobSeekers)})"),
            };
            if (samenhang)
            {
                legend.Add(("var(--v2-navy)", "Open vacatures in passende sectoren"));
            }

            Legend(sb, [.. legend]);
            Paired(sb, i.Rows);
            sb.Append("</div>");
            PairedTable(sb, "Interesses", "Interesse", i.Rows);
        }

        ActionBar(sb, samenhang
            ? "Kies sectoren voor voorlichting, gastlessen en bedrijfsbezoeken die aansluiten bij wat leeft."
            : "Gebruik de interesses bij het kiezen van beroepenmarkten, meeloopdagen en omscholing.");
        sb.Append("</section>");
    }

    // ------------------------------------------------------------------ Scholen

    private static void Scholen(StringBuilder sb, MunicipalityScholenTabDto s)
    {
        sb.Append("<section class=\"v2-card\">");
        CardHead(sb, "Deelname per school", $"Afgeronde tests tegenover uitgedeelde codes (test: {s.TestLabel}). Scholen zonder toestemming tellen nergens mee.",
            MoreLink("Scholen beheren →", GemeenteRoutes.ScholenHref));
        if (s.Schools.Count == 0)
        {
            Empty(sb, "Er zijn nog geen scholen gekoppeld. Voeg ze toe via Scholen beheren.");
        }
        else
        {
            sb.Append("<div class=\"v2-table-wrap\"><table class=\"v2-table v2-table--mobile-cards\"><thead><tr><th scope=\"col\">School</th><th scope=\"col\">Regio · Kern</th><th scope=\"col\">Test</th><th scope=\"col\" class=\"num\">Tests afgerond</th><th scope=\"col\">Delen met gemeente</th></tr></thead><tbody>");
            foreach (var r in s.Schools)
            {
                sb.Append("<tr><td class=\"m-full\">").Append(E(r.Name)).Append("</td><td class=\"m-sub\">").Append(E(r.RegionKern)).Append("</td><td class=\"m-hide\">")
                    .Append(E(r.TestLabel)).Append("</td><td class=\"num\">");
                if (r.CodesIssued is { } codes)
                {
                    sb.Append("<strong>").Append(E(Fmt(r.Completed))).Append("</strong> van ").Append(Fmt(codes)).Append(" codes");
                }
                else
                {
                    sb.Append("<span class=\"v2-bar-val--na\">telt niet mee</span>");
                }

                sb.Append("</td><td>").Append(Pill(r.StatusLabel, r.StatusTone)).Append("</td></tr>");
            }

            sb.Append("</tbody></table></div>");
        }

        ActionBar(sb, "Spreek scholen aan die nog geen toestemming gaven of waar de uitnodiging nog openstaat.");
        sb.Append("</section>");

        sb.Append("<div class=\"v2-grid-2\">");

        sb.Append("<section class=\"v2-card\"><div>");
        var reachEmpty = s.Reach.Overall.IsHidden && s.Reach.Regions.Count == 0;
        CardHead(sb, "Bereik per regio", "Alleen regio’s met minstens 2 scholen die cijfers delen.", reachEmpty ? null : TableToggle(shortLabel: true));
        if (reachEmpty)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\"><div class=\"v2-hero-stat\"><span class=\"v2-hero-stat__num\">").Append(E(Fmt(s.Reach.Overall))).Append("</span><span class=\"v2-hero-stat__txt\">")
                .Append(E(Fmt(s.Reach.Completed))).Append(" van ").Append(Fmt(s.Reach.CodesIssued)).Append(" uitgedeelde codes afgerond</span></div>");
            Bars(sb, s.Reach.Regions);
            sb.Append("</div>");
            TableAlt(sb, "Bereik per regio", ["Regio", "Scholen", "Afgerond", "Bereik"], s.Reach.Regions.Select(r => (IReadOnlyList<string>)[r.Label, r.Sub ?? string.Empty, r.ValueText, Fmt(r.Pct)]));
        }

        sb.Append("</div>");
        ActionBar(sb, "Zet extra ondersteuning in regio’s waar het bereik lager ligt.");
        sb.Append("</section>");

        sb.Append("<section class=\"v2-card\"><div>");
        var monthEmpty = s.Monthly.Points.Count == 0 || s.Monthly.Points.All(p => p.Current.IsHidden && p.Compare?.Value is null);
        var monthSub = s.Monthly.CompareLabel is { } cl
            ? $"{s.Monthly.CurrentLabel} (goud) vergeleken met {cl.ToLowerInvariant()} (stippellijn)."
            : $"{s.Monthly.CurrentLabel}.";
        CardHead(sb, "Afgeronde tests per maand", monthSub, monthEmpty ? null : TableToggle(shortLabel: true));
        if (monthEmpty)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">").Append(MonthChart(s.Monthly, "Afgeronde tests per maand")).Append("</div>");
            var headers = new List<string> { "Maand", s.Monthly.CurrentLabel };
            if (s.Monthly.CompareLabel is { } c)
            {
                headers.Add(c);
            }

            TableAlt(sb, "Afgeronde tests per maand", headers, s.Monthly.Points.Select(p => (IReadOnlyList<string>)(p.Compare is null ? [p.Label, Fmt(p.Current)] : [p.Label, Fmt(p.Current), Fmt(p.Compare)])));
        }

        sb.Append("</div>");
        ActionBar(sb, "Zie of een actie, zoals een testweek op scholen, echt meer leerlingen laat meedoen.");
        sb.Append("</section></div>");

        sb.Append("<div class=\"v2-grid-2\">");
        sb.Append("<section class=\"v2-card\"><div>");
        CardHead(sb, "Populaire droombanen", s.Completed.IsHidden ? "Top 8 uit de vaste beroepenlijst." : $"Top 8 uit de vaste beroepenlijst (van {Fmt(s.Completed)} leerlingen).",
            s.DreamJobs.Count > 0 ? TableToggle(shortLabel: true) : null);
        if (s.DreamJobs.Count == 0)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">");
            Bars(sb, s.DreamJobs);
            sb.Append("</div>");
            BarTable(sb, "Populaire droombanen", "Beroep", s.DreamJobs);
            Note(sb, $"Beroepen die minder dan 5 leerlingen kozen, staan samen onder “Overig” ({Fmt(s.DreamJobsOther)} leerlingen).");
        }

        sb.Append("</div>");
        ActionBar(sb, s.DreamJobsUndecided.IsHidden
            ? "Sluit met gastlessen aan bij wat leeft."
            : $"Sluit met gastlessen aan bij wat leeft, en help de {Fmt(s.DreamJobsUndecided)} leerlingen die het nog niet weten op weg.");
        sb.Append("</section>");

        sb.Append("<section class=\"v2-card\"><div>");
        CardHead(sb, "Kansberoepen van de gemeente", "Hoeveel leerlingen kiezen een beroep dat de gemeente belangrijk vindt?",
            s.OpportunityConfigured && s.OpportunityJobs.Count > 0 ? TableToggle(shortLabel: true) : null);
        if (!s.OpportunityConfigured)
        {
            Empty(sb, "Er zijn nog geen kansberoepen gekozen. Lobsy-beheer stelt ze samen met je in (maximaal 10).");
        }
        else if (s.OpportunityJobs.Count == 0)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">");
            Bars(sb, s.OpportunityJobs);
            sb.Append("</div>");
            BarTable(sb, "Kansberoepen", "Beroep", s.OpportunityJobs);
            Note(sb, "De gemeente kiest zelf maximaal 10 beroepen uit de lijst. Onder de 5 tonen we “minder dan 5”.");
        }

        sb.Append("</div>");
        ActionBar(sb, "Laat leerlingen via doe-dagen kennismaken met kansberoepen die ze nu nog niet kennen.");
        sb.Append("</section></div>");

        sb.Append("<section class=\"v2-card\">");
        CardHead(sb, "Welke vakken vinden leerlingen leuk?",
            s.Completed.IsHidden ? "Aantal leerlingen dat het vak leuk of heel leuk vindt." : $"Aantal leerlingen (van {Fmt(s.Completed)}) dat het vak leuk of heel leuk vindt. Alle balken zijn op hetzelfde totaal geschaald.",
            s.SubjectsAvailable ? TableToggle() : null);
        if (!s.SubjectsAvailable)
        {
            Empty(sb);
        }
        else
        {
            var half = (s.Subjects.Count + 1) / 2;
            sb.Append("<div class=\"v2-heat-grid v2-chart\">");
            Bars(sb, s.Subjects.Take(half));
            Bars(sb, s.Subjects.Skip(half));
            sb.Append("</div>");
            BarTable(sb, "Vakken die leerlingen leuk vinden", "Vak", s.Subjects);
        }

        ActionBar(sb, "Gebruik populaire vakken als ingang voor lokale beroepenoriëntatie.");
        sb.Append("</section>");
    }

    // ------------------------------------------------------------------ Werkzoekenden

    private static void Werkzoekenden(StringBuilder sb, MunicipalityWerkzoekendenTabDto w)
    {
        sb.Append("<section class=\"v2-card\">");
        var funnelEmpty = w.Funnel.Count == 0 || w.Funnel[0].Count.IsHidden;
        CardHead(sb, "Van start naar werk: waar haken werkzoekenden af?", "Elke stap van de start in Lobsy tot aangenomen (gemeld in Lobsy). Met uitvalpercentage tussen de stappen.",
            funnelEmpty ? null : TableToggle());
        if (funnelEmpty)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-funnel v2-chart\">");
            for (var i = 0; i < w.Funnel.Count; i++)
            {
                var step = w.Funnel[i];
                var color = FunnelColors[Math.Min(i, FunnelColors.Length - 1)];
                var height = Math.Max(6, step.Fraction * 100);
                var light = i >= 3 ? "color:#fff;" : string.Empty;
                sb.Append("<div class=\"v2-funnel-step\"><span class=\"v2-funnel-drop\"").Append(step.DropPct is null ? " style=\"visibility:hidden;\"" : string.Empty).Append('>')
                    .Append(step.DropPct is { } drop ? $"-{drop}%" : "0%").Append("</span><div class=\"v2-funnel-bar-wrap\"><div class=\"v2-funnel-bar\" style=\"height:")
                    .Append(Num(height)).Append("%;background:").Append(color).Append(';').Append(light).Append("\">").Append(step.Count.IsHidden ? "&lt;5" : E(Fmt(step.Count)))
                    .Append("</div></div><span class=\"v2-funnel-lbl\">").Append(E(step.Label)).Append("</span><span class=\"v2-funnel-mobile-num\">").Append(E(Fmt(step.Count))).Append("</span></div>");
            }

            sb.Append("</div>");
            TableAlt(sb, "Van start naar werk", ["Stap", "Aantal", "Uitval"], w.Funnel.Select(f => (IReadOnlyList<string>)[f.Label, Fmt(f.Count), f.DropPct is { } d ? $"-{d}%" : "–"]));
        }

        if (w.FunnelNote is { } note)
        {
            Note(sb, note);
        }

        ActionBar(sb, "Help werkzoekenden bij het afronden van de test en oefen samen met solliciteren.");
        sb.Append("</section>");

        sb.Append("<section class=\"v2-card\">");
        CardHead(sb, "Wat zoeken werkzoekenden?",
            w.CompletedStart.IsHidden ? "Voorkeuren van werkzoekenden met een afgeronde start." : $"Voorkeuren van de {Fmt(w.CompletedStart)} werkzoekenden met een afgeronde start.",
            w.CompletedStart.IsHidden ? null : TableToggle());
        if (w.CompletedStart.IsHidden)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-grid-3 v2-chart\">");
            WishTile(sb, "Gewenste sectoren", w.WishSectors);
            WishTile(sb, "Gewenste uren per week", w.WishHours);
            WishTile(sb, "Tijden en contract", w.WishTimes);
            sb.Append("</div>");
            TableAlt(
                sb,
                "Wat zoeken werkzoekenden",
                ["Voorkeur", "Onderdeel", "Aandeel"],
                w.WishSectors.Select(r => (IReadOnlyList<string>)[r.Label, "Sector", r.ValueText])
                    .Concat(w.WishHours.Select(r => (IReadOnlyList<string>)[r.Label, "Uren", r.ValueText]))
                    .Concat(w.WishTimes.Select(r => (IReadOnlyList<string>)[r.Label, "Tijden en contract", r.ValueText])));
        }

        ActionBar(sb, "Bespreek met werkgevers banen van 16 tot 32 uur overdag, bijvoorbeeld onder schooltijd.");
        sb.Append("</section>");

        sb.Append("<div class=\"v2-grid-2\">");
        BarriersCard(sb, w.Barriers, compact: false, string.Empty);

        sb.Append("<section class=\"v2-card\"><div>");
        var bikeEmpty = w.BikeReach.JobSeekersWithoutCar.IsHidden || w.BikeReach.PerKern.All(r => r.Pct.IsHidden);
        CardHead(sb, "Bereikbaarheid zonder auto, per kern",
            w.BikeReach.JobSeekersWithoutCar.IsHidden
                ? "Deel van de open vacatures binnen 30 minuten fietsen."
                : $"Deel van de open vacatures binnen 30 minuten fietsen ({Fmt(w.BikeReach.JobSeekersWithoutCar)} werkzoekenden zonder auto).",
            bikeEmpty ? null : TableToggle(shortLabel: true));
        if (bikeEmpty)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">");
            Bars(sb, w.BikeReach.PerKern);
            sb.Append("</div>");
            TableAlt(sb, "Bereikbaarheid per kern", ["Kern", "Zonder auto", "Binnen 30 min. fietsen"], w.BikeReach.PerKern.Select(r => (IReadOnlyList<string>)[r.Label, r.Sub ?? string.Empty, r.ValueText]));
        }

        Note(sb, "Alleen totalen per kern, nooit woonadressen of punten op een kaart.");
        sb.Append("</div>");
        ActionBar(sb, "Kijk in kernen met weinig werk op fietsafstand naar een e-bike-regeling of gezamenlijk vervoer naar bedrijventerreinen.");
        sb.Append("</section></div>");
    }

    private static void WishTile(StringBuilder sb, string title, IReadOnlyList<MunicipalityBarRowDto> rows)
    {
        sb.Append("<div class=\"v2-region-tile\"><span class=\"v2-region-tile__name\">").Append(E(title)).Append("</span>");
        Bars(sb, rows, extraClass: "v2-bars--compact");
        sb.Append("</div>");
    }

    // ------------------------------------------------------------------ Competenties

    private static void Competenties(StringBuilder sb, MunicipalityCompetentiesTabDto c)
    {
        sb.Append("<div class=\"v2-info-box\" style=\"margin-bottom:16px;\">Een competentie is iets wat je kunt, zoals samenwerken of plannen. Leerlingen en werkzoekenden maken een andere test. Daarom staan ze apart.</div>");

        sb.Append("<section class=\"v2-card\">");
        var pupilsEmpty = !c.PupilCompetenciesAvailable || c.PupilsScored.IsHidden || c.PupilCompetencies.Count == 0;
        CardHead(
            sb,
            "Competenties van leerlingen (groep 7 en 8)",
            c.PupilsScored.IsHidden
                ? "Hoeveel leerlingen zijn hier sterk in?"
                : $"Hoeveel leerlingen (van {Fmt(c.PupilsScored)}) zijn hier sterk in? Sterk is een hoge score in de test, om in te groeien een lage score.",
            pupilsEmpty ? null : TableToggle());
        if (!c.PupilCompetenciesAvailable)
        {
            Empty(sb, $"Alleen de test voor groep 7 en 8 meet competenties. Je hebt nu de test ‘{c.PupilTestLabel}’ gekozen.");
        }
        else if (pupilsEmpty)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">");
            Legend(sb, ("var(--v2-gold)", "Sterk"), ("var(--v2-sand)", "Midden"), ("var(--v2-coral)", "Om in te groeien"));
            sb.Append("<ul class=\"v2-bars\">");
            foreach (var r in c.PupilCompetencies)
            {
                sb.Append("<li class=\"v2-bar-row v2-bar-row--wide\"><span class=\"v2-bar-label\">").Append(E(r.Label)).Append("</span><div class=\"v2-stack-track\">")
                    .Append("<div class=\"v2-stack-seg v2-stack-seg--strong\" style=\"width:").Append(Num(r.StrongFraction * 100)).Append("%\"></div>")
                    .Append("<div class=\"v2-stack-seg v2-stack-seg--mid\" style=\"width:").Append(Num(r.MidFraction * 100)).Append("%\"></div>")
                    .Append("<div class=\"v2-stack-seg v2-stack-seg--grow\" style=\"width:").Append(Num(r.GrowFraction * 100)).Append("%\"></div></div><span class=\"v2-bar-val")
                    .Append(r.Strong.IsHidden ? " v2-bar-val--lt5" : string.Empty).Append("\">").Append(E(r.ValueText)).Append("</span></li>");
            }

            sb.Append("</ul></div>");
            TableAlt(sb, "Competenties van leerlingen", ["Competentie", "Sterk"], c.PupilCompetencies.Select(r => (IReadOnlyList<string>)[r.Label, r.ValueText]));
        }

        ActionBar(sb, "Bespreek met scholen waar leerlingen nog in kunnen groeien, zoals plannen en organiseren.");
        sb.Append("</section>");

        sb.Append("<section class=\"v2-card\">");
        var seekersEmpty = c.JobSeekersTested.IsHidden;
        CardHead(
            sb,
            "Competenties van werkzoekenden",
            seekersEmpty ? "Werkzoekenden die de test hebben afgerond." : $"Werkzoekenden die de test hebben afgerond ({Fmt(c.JobSeekersTested)} van {Fmt(c.JobSeekersStarted)} werkzoekenden).",
            seekersEmpty ? null : TableToggle());
        if (seekersEmpty)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">");
            Bars(sb, c.JobSeekerCompetencies, wide: true);
            sb.Append("</div>");
            BarTable(sb, "Competenties van werkzoekenden", "Competentie", c.JobSeekerCompetencies, "Sterk");
            Note(sb, $"Sterk betekent een score van {MunicipalityCatalog.JobSeekerStrongMinPercent} of meer op 100.");
        }

        ActionBar(sb, "Koppel trainingen of workshops aan vaardigheden waar werkzoekenden in willen groeien.");
        sb.Append("</section>");

        InterestsCard(sb, c.Interests, samenhang: false, string.Empty);
    }

    // ------------------------------------------------------------------ Vacatures

    private static string NoReactionPill(MunicipalityPct pct)
        => pct.Value is { } v ? Pill($"{v}%", v >= 40 ? "alert" : v >= 20 ? "warn" : "ok") : "<span class=\"v2-bar-val--na\">minder dan 5</span>";

    private static void Vacatures(StringBuilder sb, MunicipalityVacaturesTabDto v)
    {
        sb.Append("<section class=\"v2-card\">");
        CardHead(sb, "Welk werk is er, en voor wie?", "De vacaturesoorten op Lobsy (met de kleuren van de banenkaart), naast de belangstelling bij kandidaten.", null);
        sb.Append("<div class=\"v2-table-wrap\"><table class=\"v2-table v2-table--mobile-detail\"><thead><tr><th scope=\"col\">Soort vacature</th><th scope=\"col\" class=\"num\">Open</th><th scope=\"col\" class=\"num\">Nieuw</th><th scope=\"col\" class=\"num\">Keer geopend</th><th scope=\"col\" class=\"num\">Sollicitaties</th><th scope=\"col\" class=\"num\">Na 14 dagen geen reactie</th><th scope=\"col\" class=\"num\">Vervuld</th><th scope=\"col\">Kandidaatkant (Lobsy)</th></tr></thead><tbody>");
        foreach (var k in v.Kinds)
        {
            sb.Append("<tr><td class=\"m-head\"><span style=\"display:inline-flex;align-items:center;gap:8px;font-weight:700;\"><i class=\"v2-dot\" style=\"background:").Append(E(k.Color)).Append(";\"></i>")
                .Append(E(k.Label)).Append("</span></td>");
            KindCell(sb, "Open", "<strong>" + E(Fmt(k.Open)) + "</strong>");
            KindCell(sb, "Nieuw", E(Fmt(k.New)));
            KindCell(sb, "Keer geopend", E(Fmt(k.Opened)));
            KindCell(sb, "Sollicitaties", E(Fmt(k.Applications)));
            KindCell(sb, "Na 14 dagen geen reactie", NoReactionPill(k.NoReaction));
            KindCell(sb, "Vervuld", E(Fmt(k.Filled)));
            sb.Append("<td class=\"m-note\"").Append(k.CandidateSideIsNote ? " style=\"font-style:italic;color:var(--v2-muted);\"" : string.Empty).Append('>').Append(E(k.CandidateSide)).Append("</td></tr>");
        }

        sb.Append("</tbody></table></div>");
        ActionBar(sb, "Zie welke soorten werk blijven liggen, en voor welke groep er te weinig aanbod is.");
        sb.Append("</section>");

        sb.Append("<div class=\"v2-grid-2\">");
        sb.Append("<section class=\"v2-card\"><div>");
        CardHead(sb, "Vacatures en sollicitaties via Lobsy, per sector", "Alleen per sector, nooit per werkgever bij naam.", null);
        if (v.Sectors.Count == 0)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-table-wrap\"><table class=\"v2-table v2-table--compact v2-table--mobile-detail\"><thead><tr><th scope=\"col\">Sector</th><th scope=\"col\" class=\"num\">Open</th><th scope=\"col\" class=\"num\">Sollicitaties</th><th scope=\"col\" class=\"num\">Na 14 dagen geen reactie</th><th scope=\"col\" class=\"num\" title=\"Gemiddeld aantal dagen tot vervuld\">Gem. vervuld</th></tr></thead><tbody>");
            foreach (var s in v.Sectors)
            {
                var avg = s.AvgDaysToFill is null ? "–" : s.AvgDaysToFill.IsHidden ? "minder dan 5" : $"{s.AvgDaysToFill.Value} dagen";
                sb.Append("<tr><td class=\"m-head\"><strong>").Append(E(s.Sector)).Append("</strong></td>");
                KindCell(sb, "Open", E(Fmt(s.Open)));
                KindCell(sb, "Sollicitaties", E(Fmt(s.Applications)));
                KindCell(sb, "Na 14 dagen geen reactie", NoReactionPill(s.NoReaction));
                KindCell(sb, "Gem. vervuld", E(avg));
                sb.Append("</tr>");
            }

            sb.Append("</tbody></table></div>");
        }

        sb.Append("</div>");
        ActionBar(sb, "Help werkgevers in sectoren met weinig reacties met betere zichtbaarheid, werktijden of een banenmarkt.");
        sb.Append("</section>");

        sb.Append("<section class=\"v2-card\"><div>");
        var hoursEmpty = v.HoursSupplyDemand.All(r => r.Lines.All(l => l.Pct.IsHidden));
        CardHead(sb, "Uren en tijden: vraag en aanbod", "Wat werkzoekenden zoeken tegenover wat open vacatures bieden.", hoursEmpty ? null : TableToggle(shortLabel: true));
        if (hoursEmpty)
        {
            Empty(sb);
        }
        else
        {
            sb.Append("<div class=\"v2-chart\">");
            Legend(sb, ("var(--v2-teal)", "Werkzoekenden (vraag)"), ("var(--v2-coral)", "Open vacatures (aanbod)"));
            Paired(sb, v.HoursSupplyDemand);
            sb.Append("</div>");
            PairedTable(sb, "Uren en tijden: vraag en aanbod", "Uren en tijden", v.HoursSupplyDemand);
        }

        sb.Append("</div>");
        ActionBar(sb, "Ga met werkgevers in gesprek over diensten onder schooltijd en vaste uren.");
        sb.Append("</section></div>");

        sb.Append("<div class=\"v2-grid-2\">");
        var i = v.Internships;
        sb.Append("<section class=\"v2-card\"><div>");
        CardHead(sb, "Stages: vraag en aanbod", $"{Fmt(i.Open)} open stageplekken naast {Fmt(i.Students)} MBO/HBO-leerlingen en studenten.", TableToggle(shortLabel: true));
        sb.Append("<div class=\"v2-chart\">");
        Bars(sb, i.PerLevel);
        sb.Append("</div>");
        BarTable(sb, "Open stageplekken per niveau", "Niveau", i.PerLevel, "Plekken");
        Note(sb, $"{Fmt(i.Applications)} sollicitaties op stages · {Fmt(i.Filled)} vervuld. Lobsy vraagt leerlingen niet of ze nu een stage zoeken.");
        sb.Append("</div>");
        ActionBar(sb, "Werf samen met scholen en ondernemers extra stageplekken op de niveaus waar er weinig zijn.");
        sb.Append("</section>");

        var o = v.Seniors;
        sb.Append("<section class=\"v2-card\"><div>");
        CardHead(sb, "Ouderen die willen werken (65+)", $"{Fmt(o.Open)} vacatures geschikt voor 65+ naast {Fmt(o.JobSeekers)} werkzoekenden van 65 of ouder, of gepensioneerd en werkend.", TableToggle(shortLabel: true));
        sb.Append("<div class=\"v2-chart\">");
        Bars(sb, o.Rows);
        sb.Append("</div>");
        BarTable(sb, "Vacatures voor 65+", "Onderdeel", o.Rows);
        Note(sb, $"Vervuld: {Fmt(o.Filled)}. De grens van 5 geldt hier streng, omdat leeftijd iemand sneller herkenbaar maakt.");
        sb.Append("</div>");
        ActionBar(sb, "Moedig werkgevers aan om licht werk met korte diensten als 65+-vacature aan te bieden.");
        sb.Append("</section></div>");
    }

    private static void KindCell(StringBuilder sb, string label, string html)
        => sb.Append("<td class=\"num\" data-label=\"").Append(E(label)).Append("\">").Append(html).Append("</td>");
}
