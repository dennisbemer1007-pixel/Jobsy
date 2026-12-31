using System.Globalization;
using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using static Jobsy.Web.Gemeente.GemeenteHtml;
using static Jobsy.Web.Gemeente.ProvincieHtml;

namespace Jobsy.Web.Gemeente;

/// <summary>Province dashboard with six tabs, and "meekijken" with one linked gemeente (approved province mockup).</summary>
public static class ProvincieDashboardPage
{
    private static readonly (string Label, string Tone)[] TalentSeries =
    [
        ("Past goed bij vacatures in deze sector", "teal"),
        ("Zoekt zelf nog niet in deze sector", "gold"),
    ];

    private static readonly (string Label, string Tone)[] CompetencySeries = [("Sterk", "teal"), ("Midden", "gold"), ("Om in te groeien", "coral")];

    public static ProvinceDashboardQuery ParseQuery(string tab, IQueryCollection q, bool scoped)
    {
        static string? S(IQueryCollection q, string key) => string.IsNullOrWhiteSpace(q[key]) ? null : q[key].ToString().Trim();
        return new ProvinceDashboardQuery(
            ProvinceCatalog.NormalizeTab(tab, allowGemeenten: !scoped),
            S(q, "periode"),
            S(q, "van"),
            S(q, "tot"),
            S(q, "vergelijk"),
            S(q, "test"),
            S(q, "soort"),
            S(q, "sector"));
    }

    /// <summary>Filters that apply to every tab (periode, vergelijk). "Hele provincie" only exists while looking at one gemeente.</summary>
    public static string SharedQuery(ProvinceFiltersDto f, bool withCompare = true)
    {
        var parts = new List<string> { "periode=" + Uri.EscapeDataString(f.Period) };
        if (f.Period == MunicipalityPeriod.Custom)
        {
            parts.Add("van=" + Uri.EscapeDataString(f.FromMonth));
            parts.Add("tot=" + Uri.EscapeDataString(f.ToMonth));
        }

        if (withCompare)
        {
            parts.Add("vergelijk=" + Uri.EscapeDataString(f.Compare));
        }

        return "?" + string.Join('&', parts);
    }

    private static string TabHref(ProvinceDashboardDto d, string tab)
        => d.ScopeId is { } id ? ProvincieRoutes.GemeenteHref(id, tab) : ProvincieRoutes.TabHref(tab);

    public static string Render(ProvinceDashboardDto d, string currentQuery)
    {
        var sb = new StringBuilder(64_000);
        var tabHref = TabHref(d, d.Tab);
        var printHref = tabHref + (string.IsNullOrEmpty(currentQuery) ? "?print=1" : currentQuery + "&print=1");
        var shortName = Short(d.ProvinceName);
        if (d.ScopeName is { } scope)
        {
            sb.Append("<nav class=\"p-breadcrumb\" aria-label=\"Kruimelpad\"><a href=\"").Append(E(ProvincieRoutes.TabHref(MunicipalityCatalog.TabSamenhang)))
                .Append("\">").Append(E(d.ProvinceName)).Append("</a><span aria-hidden=\"true\">›</span><span aria-current=\"page\">").Append(E(scope)).Append("</span></nav>");
            sb.Append(Header($"Dashboard {scope}", $"Zo ziet de provincie wat er in {scope} gebeurt met leren en werk.", printHref, d.IsDemo));
            sb.Append("<div class=\"p-look\">").Append(Icon("lock", 16)).Append("<div><b>Je kijkt mee als provincie. Alleen totalen.</b><span>Je kunt hier niets wijzigen.</span></div><a class=\"v2-more-link\" href=\"")
                .Append(E(ProvincieRoutes.TabHref(ProvinceCatalog.TabGemeenten))).Append("\">← Terug naar alle gemeenten</a></div>");
        }
        else
        {
            sb.Append(Header("Dashboard", $"Wat gebeurt er in de gemeenten van {shortName} met leren en werk, en waar is hulp nodig?", printHref, d.IsDemo));
        }

        sb.Append("<p class=\"v2-print-meta\">").Append(E(d.ProvinceName)).Append(d.ScopeName is null ? string.Empty : " › " + E(d.ScopeName)).Append(" · ")
            .Append(E(ProvinceCatalog.Tabs.First(t => t.Key == d.Tab).Label)).Append(" · ").Append(E(d.PeriodLabel)).Append(" · Bijgewerkt op ").Append(Date(d.UpdatedOn)).Append("</p>");
        sb.Append(DemoLine(d.IsDemo, ConnectedCount(d))).Append(Privacy());
        AppendTabs(sb, d);
        AppendFilters(sb, d, tabHref);
        if (d.ScopeName is { } s && !d.PupilsVisible)
        {
            sb.Append("<div class=\"v2-info-box p-space\">In ").Append(E(s)).Append(" delen minder dan 2 scholen hun cijfers. Daarom staan schoolcijfers op <b>te weinig scholen</b>.</div>");
        }

        var ctx = new Ctx(d, shortName, SharedQuery(d.Filters));
        switch (d.Tab)
        {
            case ProvinceCatalog.TabGemeenten when d.Gemeenten is { } g:
                Gemeenten(sb, ctx, g);
                break;
            case MunicipalityCatalog.TabScholen when d.Scholen is { } sc:
                Scholen(sb, ctx, sc);
                break;
            case MunicipalityCatalog.TabWerkzoekenden when d.Werkzoekenden is { } w:
                Werkzoekenden(sb, ctx, w);
                break;
            case MunicipalityCatalog.TabCompetenties when d.Competenties is { } c:
                Competenties(sb, ctx, c);
                break;
            case MunicipalityCatalog.TabVacatures when d.Vacatures is { } v:
                Vacatures(sb, ctx, v);
                break;
            default:
                if (d.Samenhang is { } sh)
                {
                    Samenhang(sb, ctx, sh);
                }

                break;
        }

        return sb.ToString();
    }

    private sealed record Ctx(ProvinceDashboardDto D, string Short, string Shared)
    {
        public string? Scope => D.ScopeName;

        public string Href(string tab) => TabHref(D, tab) + Shared;

        public string Act(string province, Func<string, string> scope) => Scope is { } s ? scope(s) : province;
    }

    private static int ConnectedCount(ProvinceDashboardDto d)
        => int.TryParse(d.ConnectedBadge.Split('/')[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : 0;

    private static void AppendTabs(StringBuilder sb, ProvinceDashboardDto d)
    {
        var shared = SharedQuery(d.Filters, withCompare: d.ScopeId is null);
        sb.Append("<nav class=\"v2-tabs\" aria-label=\"Dashboard\">");
        foreach (var (key, label) in ProvinceCatalog.Tabs)
        {
            if (d.ScopeId is not null && key == ProvinceCatalog.TabGemeenten)
            {
                sb.Append("<a class=\"v2-tab\" href=\"").Append(E(ProvincieRoutes.TabHref(key) + SharedQuery(d.Filters, withCompare: false))).Append("\">").Append(E(label)).Append("</a>");
                continue;
            }

            var active = key == d.Tab;
            sb.Append("<a class=\"v2-tab").Append(active ? " is-active" : string.Empty).Append("\" href=\"").Append(E(TabHref(d, key) + (d.ScopeId is null ? shared : SharedQuery(d.Filters)))).Append('"')
                .Append(active ? " aria-current=\"page\"" : string.Empty).Append('>').Append(E(label));
            var badge = key switch
            {
                ProvinceCatalog.TabGemeenten => d.ConnectedBadge,
                MunicipalityCatalog.TabScholen => $"{d.SharingSchools}/{d.LinkedSchools}",
                MunicipalityCatalog.TabWerkzoekenden => d.JobSeekersBadge,
                MunicipalityCatalog.TabVacatures => d.OpenVacanciesBadge,
                _ => null,
            };
            if (badge is not null && !ProvinceDisclosure.IsHiddenText(badge))
            {
                sb.Append("<span class=\"v2-tab__badge\">").Append(E(badge)).Append("</span>");
            }

            sb.Append("</a>");
        }

        sb.Append("</nav>");
    }

    private static void Select(StringBuilder sb, string name, string label, IReadOnlyList<MunicipalityOptionDto> options, string selected)
    {
        var id = "pv-f-" + name;
        sb.Append("<div class=\"v2-filter\"><label for=\"").Append(id).Append("\">").Append(E(label)).Append("</label><select class=\"v2-select\" id=\"")
            .Append(id).Append("\" name=\"").Append(name).Append("\">");
        foreach (var o in options)
        {
            sb.Append("<option value=\"").Append(E(o.Value)).Append('"').Append(o.Value == selected ? " selected" : string.Empty).Append('>').Append(E(o.Label)).Append("</option>");
        }

        sb.Append("</select></div>");
    }

    private static void AppendFilters(StringBuilder sb, ProvinceDashboardDto d, string tabHref)
    {
        var f = d.Filters;
        sb.Append("<section class=\"v2-filters-wrap\" aria-label=\"Filters\"><form class=\"v2-filters-form\" method=\"get\" action=\"").Append(E(tabHref)).Append("\" data-gm-filters>");
        sb.Append("<div class=\"v2-filters-row\">");
        Select(sb, "gemeente", "Gemeente", f.Gemeenten, f.GemeenteId);
        Select(sb, "periode", "Periode", f.Periods, f.Period);
        var custom = f.Period == MunicipalityPeriod.Custom;
        sb.Append("<div class=\"v2-filter v2-filter--months\" data-gm-custom-months").Append(custom ? string.Empty : " hidden")
            .Append("><label for=\"pv-f-van\">Maanden (van en tot en met)</label><div class=\"v2-month-range\"><input class=\"v2-input\" type=\"month\" id=\"pv-f-van\" name=\"van\" value=\"")
            .Append(E(f.FromMonth)).Append('"').Append(custom ? string.Empty : " disabled").Append(" aria-label=\"Van maand\" /><span>t/m</span><input class=\"v2-input\" type=\"month\" name=\"tot\" value=\"")
            .Append(E(f.ToMonth)).Append('"').Append(custom ? string.Empty : " disabled").Append(" aria-label=\"Tot en met maand\" /></div></div>");
        Select(sb, "vergelijk", "Vergelijk met", f.Compares, f.Compare);
        if (d.Tab is MunicipalityCatalog.TabScholen or MunicipalityCatalog.TabCompetenties)
        {
            Select(sb, "school", "School", f.Schools, string.Empty);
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
            .Append(Date(d.UpdatedOn)).Append(".</span></div></form></section>");
    }

    // ------------------------------------------------------------------ helpers

    private static (string Count, string Pct) SplitCount(string valueText)
    {
        if (ProvinceDisclosure.IsHiddenText(valueText))
        {
            return (V(valueText), V(valueText));
        }

        var parts = valueText.Split(" · ");
        return parts.Length == 2 ? (V(parts[0]), V(parts[1])) : (V(valueText), V("–"));
    }

    private static string CountTable(IEnumerable<ProvinceBarDto> bars, string first = "Onderdeel")
        => Table([first, "Aantal", "Deel"], bars.Select(b => { var (c, p) = SplitCount(b.ValueText); return (IReadOnlyList<string>)[b.Label, c, p]; }).ToList(), rawFirst: false);

    private static List<string> LowestShown(IEnumerable<ProvinceBarDto> rows, int take, bool highest = false)
    {
        var shown = rows.Where(r => r.ValueText.EndsWith('%'));
        return (highest ? shown.OrderByDescending(r => r.Fraction) : shown.OrderBy(r => r.Fraction)).Take(take).Select(r => r.Label).ToList();
    }

    private static string Insight(ProvinceInsightDto i, string href)
    {
        var tone = i.Tone switch { "teal" => " v2-insight-card--teal", "coral" => " v2-insight-card--coral", _ => string.Empty };
        var text = string.Concat(i.Text.Select(p => p.Strong ? "<b>" + E(p.Text) + "</b>" : E(p.Text)));
        return $"""<div class="v2-insight-card{tone}"><div><span class="v2-insight-tag">{E(i.Tag)}</span><p class="v2-insight-text">{text}</p></div><a class="v2-insight-cta" href="{E(href)}">{E(i.CtaLabel)} →</a></div>""";
    }

    private static string MultiCard(string title, string sub, IReadOnlyList<ProvincePairedDto> rows, IReadOnlyList<(string Label, string Tone)> series, string action, string extra = "", (string, string)? more = null)
        => Card(title, sub, Paired(rows, series) + extra, action, PairedTable(rows, series.Select(s => s.Label).ToList()), more);

    private static string BarrierCard(Ctx c, IReadOnlyList<ProvinceBarDto> barriers, string started, bool detail)
        => Card(
            "Wat houdt werkzoekenden tegen?",
            "Wat past nog niet tussen werkzoekenden en het werk in dit gebied?",
            Bars(barriers) + NoteHtml($"Bij de {started} werkzoekenden die klaar zijn met de start. Iemand kan meer dan één keer meetellen."),
            c.Act("Zet provinciaal geld in voor oefenplekken en korte cursussen in gemeenten waar werkzoekenden vaak ervaring missen.", s => $"Bied {s} hulp met oefenplekken voor werkzoekenden die nog ervaring missen."),
            more: detail ? null : ("Details", c.Href(MunicipalityCatalog.TabWerkzoekenden)));

    private static string TransportCard(Ctx c, ProvinceTransportDto t, bool detailed)
    {
        string body;
        if (t.TooFew)
        {
            body = $"""<div class="p-empty"><span class="p-hidden">{E(MunicipalityPrivacy.SuppressedText)}</span><p>Er zijn te weinig werkzoekenden zonder auto om dit te laten zien.</p></div>""";
        }
        else
        {
            body = (t.HeroPct is { } hero
                       ? $"""<div class="v2-hero-stat"><span class="v2-hero-stat__num">{E(hero)}</span><span class="v2-hero-stat__txt">van de open vacatures ligt gemiddeld binnen 30 minuten fietsen.</span></div>"""
                       : string.Empty)
                   + Bars(t.Rows);
        }

        body += NoteHtml("Alleen totalen per gemeente, nooit adressen. Openbaar vervoer is hier nog niet meegerekend.");
        var lowest = LowestShown(t.Rows, 2);
        var provinceAction = lowest.Count == 2
            ? $"Investeer in gedeeld vervoer en deelfietsen in {lowest[1]} en {lowest[0]}, samen met de gemeenten en werkgevers."
            : "Investeer in gedeeld vervoer en deelfietsen waar weinig werk binnen fietsafstand ligt, samen met de gemeenten en werkgevers.";
        return Card(
            "Werkzoekenden zonder auto: hoeveel werk ligt binnen 30 minuten fietsen?",
            $"{t.NoCar} werkzoekenden zonder eigen auto. Alleen de afstand op de fiets.",
            body,
            c.Act(provinceAction, s => $"Bespreek met vervoerders en werkgevers hoe mensen in {s} zonder auto naar hun werk komen."),
            more: detailed ? null : ("Details", c.Href(MunicipalityCatalog.TabWerkzoekenden)));
    }

    private static string InterestCard(Ctx c, IReadOnlyList<string> seriesLabels, IReadOnlyList<ProvincePairedDto> rows, bool vacancies)
    {
        string[] tones = ["gold", "teal", "sky"];
        var series = seriesLabels.Select((l, i) => (l, tones[i])).ToList();
        return MultiCard(
            vacancies ? "Waar krijgen leerlingen en werkzoekenden energie van?" : "Interesses: leerlingen en werkzoekenden naast elkaar",
            "De 3 belangrijkste interesses per persoon. De balken tonen aantallen. Een vacature of persoon kan bij meer dan één interesse meetellen.",
            rows,
            series,
            c.Act("Kies voor de hele provincie welke sectoren voorrang krijgen bij gastlessen, stages en omscholing.", s => $"Sluit gastlessen en omscholing in {s} aan op wat leerlingen en werkzoekenden hier leuk vinden."),
            more: vacancies ? ("Meer details", c.Href(MunicipalityCatalog.TabCompetenties)) : null);
    }

    // ------------------------------------------------------------------ Samenhang

    private static void Samenhang(StringBuilder sb, Ctx c, ProvinceSamenhangDto s)
    {
        sb.Append("<div class=\"v2-sec-head\"><h2>Wat valt op</h2><p>").Append(c.D.IsDemo ? "Op basis van de democijfers in deze periode" : "Op basis van de cijfers in deze periode")
            .Append("</p></div><div class=\"v2-insights-grid\">");
        foreach (var i in s.Insights)
        {
            sb.Append(Insight(i, i.CtaTab == ProvinceCatalog.TabGemeenten ? ProvincieRoutes.TabHref(i.CtaTab) + c.Shared : c.Href(i.CtaTab)));
        }

        sb.Append("</div>").Append(KpiGrid(s.Kpis));
        sb.Append("<div class=\"v2-action-bar p-space\"><b>Wat kun je hiermee?</b> ")
            .Append(E(c.Act("Kies welke gemeenten hulp nodig hebben en waar de provincie geld en tijd in steekt.", x => $"Gebruik deze cijfers om met {x} af te spreken welke hulp de provincie geeft.")))
            .Append("</div>");
        sb.Append(MultiCard(
            "Verborgen talent",
            "Werkzoekenden die goed passen bij werk hier, maar er zelf niet naar zoeken. Alleen van de laatste 30 dagen.",
            s.HiddenTalent,
            TalentSeries,
            c.Act("Organiseer kennismakingen tussen gemeenten en werkgevers in sectoren met verborgen talent.", x => $"Help {x} een kennismaking met werkgevers te organiseren. Lobsy nodigt alleen mensen uit die dat willen."),
            NoteHtml("De provincie ziet nooit wie deze mensen zijn. Iemand kan bij meer sectoren passen."),
            ("Meer details", c.Href(MunicipalityCatalog.TabWerkzoekenden))));

        if (c.Scope is { } scope)
        {
            sb.Append(Card(
                $"{scope} vergeleken met de provincie",
                "Alle percentages gaan over de eigen groep van elke rij.",
                Table(["Onderdeel", E(scope), E(c.D.ProvinceName)], s.ScopeCompare.Select(r => (IReadOnlyList<string>)[r[0], V(r[1]), V(r[2])]).ToList(), rawFirst: false),
                $"Zie waar {scope} afwijkt van de rest van {c.Short} en bespreek daar extra hulp met de gemeente."));
        }
        else if (s.RegionTiles.Count > 0)
        {
            var tiles = new StringBuilder("<div class=\"v2-grid-3\">");
            foreach (var t in s.RegionTiles)
            {
                tiles.Append("<div class=\"v2-region-tile\"><div class=\"v2-region-tile__head\"><span class=\"v2-region-tile__name\">").Append(E(t.Name))
                    .Append("</span></div><span class=\"v2-region-tile__kernen\">").Append(E(t.Kernen)).Append("</span><div class=\"v2-region-stats\">");
                foreach (var (value, label) in new[] { (t.JobSeekers, "werkzoekenden"), (t.Started, "start afgerond"), (t.Open, "open vacatures"), (t.Applications, "sollicitaties") })
                {
                    tiles.Append("<div class=\"v2-region-stat\"><b>").Append(V(value)).Append("</b><span>").Append(label).Append("</span></div>");
                }

                tiles.Append("</div></div>");
            }

            tiles.Append("</div>").Append(NoteHtml("Alleen totalen per gebied, nooit adressen of plaatsen van personen."));
            sb.Append(Card(
                $"Overzicht: talent en werk in {c.Short}",
                "Totalen per deelgebied van de aangesloten gemeenten.",
                tiles.ToString(),
                $"Verdeel regionale projecten over {JoinNames(s.RegionTiles.Select(t => t.Name).ToList())} op basis van waar mensen en werk zitten.",
                Table(
                    ["Deelgebied", "Werkzoekenden", "Start afgerond", "Open vacatures", "Sollicitaties"],
                    s.RegionTiles.Select(t => (IReadOnlyList<string>)[t.Name, V(t.JobSeekers), V(t.Started), V(t.Open), V(t.Applications)]).ToList(),
                    rawFirst: false),
                ("Vergelijk gemeenten", ProvincieRoutes.TabHref(ProvinceCatalog.TabGemeenten) + c.Shared)));
        }

        sb.Append(Grid(BarrierCard(c, s.Barriers, s.StartedTotal, false), TransportCard(c, s.Transport, false)));
        sb.Append(InterestCard(c, s.InterestSeries, s.Interests, true));
    }

    // ------------------------------------------------------------------ Gemeenten

    private static void Gemeenten(StringBuilder sb, Ctx c, ProvinceGemeentenTabDto g)
    {
        sb.Append(KpiGrid(g.Kpis, four: true));
        string[] heads =
        [
            "Gemeente", "Scholen meedoend", "Afgeronde tests", "Werkzoekenden", "Start afgerond<br><small>(onboarding)</small>", "Open vacatures", "Sollicitaties",
            "% na 14 dagen geen reactie", "Vervuld",
        ];
        var rows = g.Rows.Select(r => (IReadOnlyList<string>)
        [
            r.Id is { } id
                ? $"""<a class="p-link" href="{E(ProvincieRoutes.GemeenteHref(id) + c.Shared)}">{E(r.Name)} <span aria-hidden="true">›</span></a>"""
                : $"""<span>{E(r.Name)}</span><small class="p-block">nog niet aangesloten</small>""",
            .. r.Cells.Select(x => x == "–" ? "<span class=\"p-na\" aria-label=\"geen cijfers\">–</span>" : V(x)),
        ]).ToList();
        var body = Table(heads, rows, "p-compare", ["<b>" + E(c.D.ProvinceName) + "</b>", .. g.Footer.Select(V)], offRow: i => g.Rows[i].Id is null)
                   + NoteHtml("Afgeronde tests zijn van leerlingen. Start afgerond = onboarding afgerond: de werkzoekende is klaar met de eerste stappen in Lobsy. Het aantal scholen is geen uitslag van leerlingen.")
                   + NoteHtml("Het totaal van de provincie telt ook de schoolcijfers mee die per gemeente verborgen blijven.");
        sb.Append(Card(
            "Gemeenten vergelijken",
            "Klik op een gemeente om het dashboard van die gemeente te bekijken.",
            body,
            "Bied hulp aan gemeenten waar weinig scholen meedoen of waar sollicitanten vaak geen reactie krijgen.",
            id: "vergelijking"));

        if (g.Tiles.Count > 0 && ProvinceCatalog.LayoutFor(c.D.ProvinceName) is { } layout)
        {
            var map = new StringBuilder($"""<div class="p-map" style="--p-map-cols:{layout.Columns}" aria-label="Overzicht van gemeenten in {E(c.Short)}">""");
            foreach (var t in g.Tiles)
            {
                var style = $"grid-row:{t.Row};grid-column:{t.Column} / span {t.Span};";
                if (t.Id is { } id)
                {
                    map.Append("<a class=\"p-tile ").Append(t.Level).Append("\" style=\"").Append(style).Append("\" href=\"").Append(E(ProvincieRoutes.GemeenteHref(id) + c.Shared)).Append("\"><b>")
                        .Append(E(t.Name)).Append("</b><span>").Append(E(t.Open)).Append(" open vacatures</span><small>").Append(E(t.JobSeekers)).Append(" werkzoekenden</small></a>");
                }
                else
                {
                    map.Append("<div class=\"p-tile p-tile--off\" style=\"").Append(style).Append("\"><b>").Append(E(t.Name)).Append("</b><span>nog niet aangesloten</span></div>");
                }
            }

            foreach (var w in layout.Water)
            {
                map.Append("<div class=\"p-water\" style=\"grid-row:").Append(w.Row).Append(";grid-column:").Append(w.Column).Append(" / span ").Append(w.Span).Append("\"><span>")
                    .Append(E(w.Label)).Append("</span></div>");
            }

            map.Append("</div><div class=\"p-map-legend\"><span><i class=\"p-l1\"></i>minder dan 10 open vacatures</span><span><i class=\"p-l2\"></i>10 tot 19</span><span><i class=\"p-l3\"></i>20 of meer</span><span><i class=\"p-tile--off\"></i>nog niet aangesloten</span></div>");
            sb.Append(Card(
                $"{c.Short} in tegels",
                "De tegels liggen ongeveer op dezelfde plek als de echte gemeenten. Klik op een tegel om mee te kijken.",
                map.ToString(),
                $"Zie in welk deel van {c.Short} weinig vacatures staan en waar gemeenten nog niet meedoen."));
        }

        var panels = new StringBuilder("<div class=\"p-multiples\">");
        foreach (var m in g.Multiples)
        {
            panels.Append("<div class=\"p-multiple\"><h3>").Append(E(m.Title)).Append("</h3><p class=\"v2-note\">Provincie: <b>").Append(V(m.ProvincePct)).Append("</b></p>")
                .Append(Bars(m.Rows, " p-mini")).Append("</div>");
        }

        panels.Append("</div>");
        var worst = LowestShown(g.Multiples.Count > 2 ? g.Multiples[2].Rows : [], 2, highest: true);
        sb.Append(Card(
            "Verschillen tussen gemeenten",
            "Elk blok loopt van 0 tot 100%, zodat je kleine en grote gemeenten eerlijk kunt vergelijken.",
            panels.ToString(),
            worst.Count == 2
                ? $"Bied dezelfde hulp aan gemeenten met hetzelfde probleem, bijvoorbeeld in {worst[0]} en {worst[1]} samen met werkgevers."
                : "Bied dezelfde hulp aan gemeenten met hetzelfde probleem, samen met werkgevers."));

        sb.Append(MultiCard(
            "Werkzoekenden en alle vacatures per gemeente",
            $"Alle {g.SeekersTotal} werkzoekenden en alle {g.VacanciesTotal} vacatures, dus ook vacatures die niet meer openstaan.",
            g.SeekersVsVacancies,
            [("Werkzoekenden", "teal"), ("Alle vacatures", "gold")],
            "Investeer in vervoer tussen gemeenten met veel werkzoekenden en gemeenten met veel vacatures."));
    }

    // ------------------------------------------------------------------ Scholen

    private static string MonthChart(MunicipalityMonthlyDto monthly)
    {
        const int W = 480, H = 220, Left = 30, Right = 12, Top = 20, Bottom = 32;
        var points = monthly.Points;
        var cur = points.Select(p => p.Current.Value).ToList();
        var prev = points.Select(p => p.Compare?.Value).ToList();
        var hasPrev = points.Any(p => p.Compare is not null);
        var maxv = cur.Concat(prev).Select(v => v ?? 0).DefaultIfEmpty(0).Max();
        maxv = Math.Max(maxv, 10);
        var step = maxv <= 50 ? 10 : maxv <= 250 ? 50 : 100;
        var ymax = (maxv + step - 1) / step * step;
        var pw = (W - Left - Right) / (double)Math.Max(1, points.Count);
        double Y(int v) => H - Bottom - ((H - Bottom - Top) * v / (double)ymax);
        string F(double v) => v.ToString("0.0", CultureInfo.InvariantCulture);
        var svg = new StringBuilder($"""<svg class="p-chart" viewBox="0 0 {W} {H}" role="img" aria-label="Afgeronde tests per maand">""");
        for (var v = 0; v <= ymax; v += step)
        {
            svg.Append($"""<line x1="{Left}" x2="{W - Right}" y1="{F(Y(v))}" y2="{F(Y(v))}" stroke="#E4D9C4"/><text x="{Left - 5}" y="{F(Y(v) + 3)}" text-anchor="end">{v}</text>""");
        }

        for (var i = 0; i < points.Count; i++)
        {
            var x = Left + (pw * i) + (pw / 2);
            if (cur[i] is { } v && v >= MunicipalityPrivacy.MinCount)
            {
                svg.Append($"""<rect x="{F(x - 10)}" y="{F(Y(v))}" width="20" height="{F(H - Bottom - Y(v))}" rx="3" fill="#C89B3C"/>""");
                svg.Append($"""<text class="p-chart-val" x="{F(x)}" y="{F(Y(Math.Max(v, prev[i] ?? 0)) - 9)}" text-anchor="middle">{v}</text>""");
            }

            svg.Append($"""<text x="{F(x)}" y="{H - 12}" text-anchor="middle">{E(points[i].Label)}</text>""");
        }

        if (hasPrev)
        {
            var pts = string.Join(' ', Enumerable.Range(0, points.Count).Where(i => prev[i] is >= MunicipalityPrivacy.MinCount).Select(i => $"{F(Left + (pw * i) + (pw / 2))},{F(Y(prev[i]!.Value))}"));
            svg.Append($"""<polyline points="{pts}" fill="none" stroke="#586577" stroke-width="2" stroke-dasharray="4 4"/>""");
            for (var i = 0; i < points.Count; i++)
            {
                if (prev[i] is >= MunicipalityPrivacy.MinCount)
                {
                    svg.Append($"""<circle cx="{F(Left + (pw * i) + (pw / 2))}" cy="{F(Y(prev[i]!.Value))}" r="3" fill="#FDFBF6" stroke="#586577" stroke-width="1.5"/>""");
                }
            }
        }

        return svg.Append("</svg>").ToString();
    }

    private static string StatText(MunicipalityStat? s)
        => s is null ? V("–") : s.Value is { } v ? (v == 0 ? V("–") : E(v.ToString("N0", CultureInfo.GetCultureInfo("nl-NL")))) : V(MunicipalityPrivacy.SuppressedText);

    private static void Scholen(StringBuilder sb, Ctx c, ProvinceScholenTabDto s)
    {
        var schoolRows = s.Schools.Select(r => (IReadOnlyList<string>)["<b>" + E(r.Name) + "</b>", E(r.Gemeente), E(r.Test), Pill(r.Status, r.StatusTone), V(r.Result)]).ToList();
        var schoolNote = c.D.IsDemo
            ? "Voor deze demo zijn 4 extra demoscholen toegevoegd. Zo zijn er gemeenten met 2 scholen die delen. De provincie kan scholen niet beheren of uitnodigen."
            : "De provincie kan scholen niet beheren of uitnodigen.";
        sb.Append(Card(
            "Deelname per school",
            "De provincie ziet welke scholen meedoen. Uitslagen zie je alleen bij elkaar opgeteld.",
            Table(["School", "Gemeente", "Test", "Delen met gemeente", "Uitslag"], schoolRows) + NoteHtml(schoolNote),
            "Bespreek met gemeenten waar een school nog geen keuze maakte of waar weinig scholen meedoen. De gemeente kan zelf contact opnemen met de school."));

        var hero = s.ReachPct is { } pct
            ? $"""<div class="v2-hero-stat"><span class="v2-hero-stat__num">{E(pct)}</span><span class="v2-hero-stat__txt">{E(s.ReachText)}</span></div>"""
            : string.Empty;
        var reachTable = Table(
            ["Gemeente", "Afgeronde tests", "Deel van de codes"],
            s.Reach.Select(b =>
            {
                if (ProvinceDisclosure.IsHiddenText(b.ValueText))
                {
                    return (IReadOnlyList<string>)[b.Label, V(b.ValueText), V(b.ValueText)];
                }

                var (count, part) = SplitCount(b.ValueText.Replace(" van ", " · ", StringComparison.Ordinal));
                var share = b.ValueText.Contains(" van ", StringComparison.Ordinal) ? E($"{Math.Round(b.Fraction * 100):0}%") : part;
                return (IReadOnlyList<string>)[b.Label, count, share];
            }).ToList(),
            rawFirst: false);
        var lowest = LowestReach(s.Reach);
        var left = Card(
            "Bereik per gemeente",
            "Alleen gemeenten waar minstens 2 scholen cijfers delen.",
            hero + Bars(s.Reach),
            c.Act(
                lowest is null ? "Geef gemeenten waar een kleiner deel van de leerlingen de test afmaakt extra hulp." : $"Geef gemeenten waar een kleiner deel van de leerlingen de test afmaakt extra hulp, bijvoorbeeld {lowest}.",
                x => $"Kijk of {x} hulp nodig heeft om meer leerlingen de test te laten maken."),
            reachTable);

        string right;
        var compareLabel = c.D.Filters.Compares.FirstOrDefault(o => o.Value == c.D.Filters.Compare)?.Label;
        if (c.D.PupilsVisible && s.Monthly.Points.Count > 0)
        {
            var hasPrev = s.Monthly.Points.Any(p => p.Compare is not null);
            var body = Legend([(c.D.PeriodLabel, "gold")])
                       + (hasPrev && compareLabel is not null ? NoteHtml($"Stippellijn: {compareLabel.ToLower(CultureInfo.GetCultureInfo("nl-NL"))}.") : string.Empty)
                       + MonthChart(s.Monthly)
                       + NoteHtml("Een maand zonder balk heeft geen afgeronde tests, minder dan 5, of is nog niet begonnen.");
            var table = Table(
                ["Maand", E(c.D.PeriodLabel), E(hasPrev ? compareLabel ?? "Vergelijking" : "Vergelijking")],
                s.Monthly.Points.Select(p => (IReadOnlyList<string>)[p.Label, StatText(p.Current), StatText(p.Compare)]).ToList(),
                rawFirst: false);
            right = Card(
                "Afgeronde tests per maand",
                hasPrev && compareLabel is not null ? $"{c.D.PeriodLabel} vergeleken met {compareLabel.ToLower(CultureInfo.GetCultureInfo("nl-NL"))}." : c.D.PeriodLabel + ".",
                body,
                c.Act($"Plan een gezamenlijke beroepenweek voor heel {c.Short} vlak voordat de meeste leerlingen hun test maken.", x => $"Plan hulp voor {x} voordat de meeste leerlingen beginnen met testen."),
                table);
        }
        else
        {
            right = Card(
                "Afgeronde tests per maand",
                "Dit schooljaar vergeleken met vorig schooljaar.",
                EmptyBlock(),
                c.Act($"Plan een gezamenlijke beroepenweek voor heel {c.Short} vlak voordat de meeste leerlingen hun test maken.", x => $"Plan hulp voor {x} voordat de meeste leerlingen beginnen met testen."));
        }

        sb.Append(Grid(left, right));

        var visible = c.D.PupilsVisible;
        var dreamBody = visible && s.Dreams.Count > 0
            ? Bars(s.Dreams) + NoteHtml($"Overige beroepen samen: {s.OtherDreams} leerlingen.")
            : EmptyBlock();
        var kansBody = visible && s.Opportunity.Count > 0
            ? Bars(s.Opportunity) + NoteHtml($"Beroepen waar in {c.Short} naar verwachting werk blijft. De provincie ziet deze lijst alleen.")
            : EmptyBlock();
        sb.Append(Grid(
            Card(
                "Populaire droombanen",
                "Top 8 uit de vaste beroepenlijst" + (visible ? $" van {s.PupilTotal} leerlingen." : "."),
                dreamBody,
                "Organiseer provinciale meeloopdagen die aansluiten bij droombanen, met ook aandacht voor leerlingen die het nog niet weten.",
                visible && s.Dreams.Count > 0 ? CountTable(s.Dreams.Take(s.Dreams.Count - 1)) : null),
            Card(
                $"Belangrijke beroepen in {c.Short}",
                "Hoeveel leerlingen kiezen een beroep waar veel werk in is?",
                kansBody,
                "Investeer in kennismaking met technische beroepen en zorgberoepen die leerlingen nu weinig kiezen.",
                visible && s.Opportunity.Count > 0 ? CountTable(s.Opportunity) : null)));

        var half = (s.Subjects.Count + 1) / 2;
        var subjectBody = visible && s.Subjects.Count > 0
            ? "<div class=\"v2-heat-grid\">" + Bars(s.Subjects.Take(half)) + Bars(s.Subjects.Skip(half)) + "</div>"
            : EmptyBlock();
        sb.Append(Card(
            "Welke vakken vinden leerlingen leuk?",
            "Aantal leerlingen" + (visible ? $" van {s.PupilTotal}" : string.Empty) + " dat het vak leuk of heel leuk vindt. Alle balken gebruiken hetzelfde totaal.",
            subjectBody,
            $"Koppel provinciale lesprojecten aan populaire vakken, zoals techniek en natuur, om leerlingen kennis te laten maken met werk in {c.Short}.",
            visible && s.Subjects.Count > 0 ? CountTable(s.Subjects) : null));
    }

    private static string? LowestReach(IReadOnlyList<ProvinceBarDto> reach)
        => reach.Count < 2 ? null : reach.Where(r => r.Fraction > 0).OrderBy(r => r.Fraction).Select(r => r.Label).FirstOrDefault();

    // ------------------------------------------------------------------ Werkzoekenden

    private static void Werkzoekenden(StringBuilder sb, Ctx c, ProvinceWerkzoekendenTabDto w)
    {
        sb.Append(Card(
            "Van start naar werk: waar haken werkzoekenden af?",
            "De stappen van beginnen in Lobsy tot aangenomen.",
            Bars(w.Funnel) + NoteHtml($"Dit overzicht volgt mensen die na elkaar de stappen zetten. Alle sollicitaties samen: {w.Applications}. Eén persoon kan meer dan één keer solliciteren. Aangenomen wordt gemeld door de werkgever."),
            c.Act("Zet hulp in bij de eerste stappen in Lobsy, vooral in de gemeenten waar relatief weinig werkzoekenden de start afronden.", x => $"Help {x} met een inloopuur voor mensen die hulp nodig hebben bij de start in Lobsy."),
            CountTable(w.Funnel)));

        var wishes = "<div class=\"p-three\"><div><h3>Gewenste sectoren</h3>" + Bars(w.Sectors) + "</div><div><h3>Gewenste uren per week</h3>" + Bars(w.Hours)
                     + "</div><div><h3>Tijden en contract</h3>" + Bars(w.Times) + "</div></div>" + NoteHtml("Bij sectoren en tijden mogen mensen meer dan één keuze maken.");
        sb.Append(Card(
            "Wat zoeken werkzoekenden?",
            $"Voorkeuren van de {w.Started} werkzoekenden die klaar zijn met de start.",
            wishes,
            "Maak regionale afspraken met werkgevers over banen van 16 tot 32 uur, vooral overdag."));

        sb.Append(Card(
            "Leeftijd van werkzoekenden",
            $"Alle {w.JobSeekers} werkzoekenden in dit gebied.",
            Bars(w.Ages),
            "Bepaal waar de provincie projecten voor jongeren of voor oudere werkzoekenden steunt.",
            CountTable(w.Ages)));

        sb.Append(Grid(BarrierCard(c, w.Barriers, w.Started, true), TransportCard(c, w.Transport, true)));
    }

    // ------------------------------------------------------------------ Competenties

    private static void Competenties(StringBuilder sb, Ctx c, ProvinceCompetentiesTabDto k)
    {
        sb.Append("<div class=\"v2-info-box p-space\">Een competentie is iets wat je kunt, zoals samenwerken of plannen. Leerlingen en werkzoekenden maken een andere test. Daarom staan ze apart.</div>");
        string body;
        string? table = null;
        if (c.D.PupilsVisible && k.PupilStacks.Count > 0)
        {
            var b = new StringBuilder(Legend(CompetencySeries)).Append("<div class=\"v2-paired-list\">");
            foreach (var s in k.PupilStacks)
            {
                b.Append("<div class=\"p-comp\"><span class=\"v2-bar-label\">").Append(E(s.Label)).Append("</span><div>");
                if (s.Hidden)
                {
                    b.Append(V(s.Text));
                }
                else
                {
                    b.Append("<div class=\"p-stack\">");
                    foreach (var (share, tone) in new[] { (s.Strong, "teal"), (s.Middle, "gold"), (s.Grow, "coral") })
                    {
                        b.Append("<span style=\"width:").Append((share * 100).ToString("0.00", CultureInfo.InvariantCulture)).Append("%;background:").Append(ToneColor(tone)).Append("\"></span>");
                    }

                    b.Append("</div><small>").Append(E(s.Text)).Append("</small>");
                }

                b.Append("</div></div>");
            }

            body = b.Append("</div>").ToString();
            table = Table(["Competentie", "Sterk", "Midden", "Om in te groeien"], k.PupilStacks.Select(s => (IReadOnlyList<string>)[s.Cells[0], .. s.Cells.Skip(1).Select(V)]).ToList(), rawFirst: false);
        }
        else
        {
            body = EmptyBlock();
        }

        sb.Append(Card(
            "Competenties van leerlingen (groep 7 en 8)",
            "Uitslag van de nieuwste leerlingentest" + (c.D.PupilsVisible ? $", {k.PupilTotal} leerlingen." : "."),
            body,
            $"Steun gezamenlijke projecten voor scholen in {c.Short} rond plannen en organiseren.",
            table));

        sb.Append(Card(
            "Competenties van werkzoekenden",
            $"{k.Tested} van de {k.Started} werkzoekenden die klaar zijn met de start, hebben ook de test afgerond.",
            Bars(k.JobSeekers),
            "Kies provinciale cursussen en workshops op basis van wat werkzoekenden nog willen leren.",
            CountTable(k.JobSeekers)));

        sb.Append(InterestCard(c, k.InterestSeries, k.Interests, false));
    }

    // ------------------------------------------------------------------ Vacatures

    private static void Vacatures(StringBuilder sb, Ctx c, ProvinceVacaturesTabDto v)
    {
        sb.Append(KpiGrid(v.Kpis, four: true));
        var kindRows = v.Kinds.Select(k => (IReadOnlyList<string>)
        [
            $"""<span class="p-kind"><i class="v2-dot" style="background:{E(k.Color)}"></i>{E(k.Label)}</span>""",
            V(k.Open), V(k.Applications), V(k.NoReply), V(k.Filled), V(k.Wish),
        ]).ToList();
        sb.Append(Card(
            "Welk werk is er, en voor wie?",
            "De 7 soorten vacatures op Lobsy, naast wat werkzoekenden willen.",
            Table(["Soort vacature", "Open", "Sollicitaties", "Na 14 dagen geen reactie", "Vervuld", "Wat werkzoekenden willen"], kindRows, "p-vac", ["<b>" + E(v.KindsFooter[0]) + "</b>", .. v.KindsFooter.Skip(1).Select(V)])
            + NoteHtml("Vervulde vacatures en vacatures die gestopt zijn, staan niet meer open. Vacatures die nog niet geplaatst zijn, tellen alleen mee bij “Alle vacatures”."),
            "Steun projecten voor soorten werk waar te weinig aanbod is, zoals stages en passend werk voor iedereen."));

        var sectorNote = $"Deze tabel telt {v.SectorsPublished} geplaatste vacatures. "
                         + (v.HasUnpublished ? "Daarnaast zijn er vacatures van gemeenten die nog niet geplaatst zijn. " : string.Empty)
                         + "Alleen totalen per sector, nooit de naam van een werkgever. “Verborgen” betekent: weggelaten zodat een kleine groep niet uit te rekenen is.";
        sb.Append(Card(
            "Vacatures en sollicitaties via Lobsy, per sector",
            c.D.IsDemo ? $"De verdeling in de demo volgt ongeveer hoeveel mensen in {c.Short} in elke sector werken." : "Alle geplaatste vacatures, per sector.",
            Table(
                ["Sector", "Alle geplaatste vacatures", "Open", "Sollicitaties", "Na 14 dagen geen reactie", "Vervuld"],
                v.Sectors.Select(r => (IReadOnlyList<string>)[r[0], .. r.Skip(1).Select(V)]).ToList(),
                "p-vac",
                ["<b>" + E(v.SectorsFooter[0]) + "</b>", .. v.SectorsFooter.Skip(1).Select(V)],
                rawFirst: false) + NoteHtml(sectorNote),
            c.Act("Organiseer regionale banenmarkten en help werkgevers in sectoren waar sollicitanten vaak lang wachten op antwoord.", x => $"Bespreek met {x} en lokale werkgevers in welke sectoren vacatures blijven liggen.")));

        sb.Append(MultiCard(
            "Uren en tijden: vraag en aanbod",
            "Wat werkzoekenden zoeken, naast wat open vacatures bieden.",
            v.Hours,
            [($"Werkzoekenden ({v.Started})", "teal"), ($"Open vacatures ({v.OpenTotal})", "gold")],
            c.Act($"Maak met werkgevers in heel {c.Short} afspraken over kleinere banen met vaste uren overdag.", x => $"Breng werkgevers in {x} samen om te praten over werktijden die passen bij werkzoekenden.")));

        sb.Append(Grid(
            Card(
                "Stages: vraag en aanbod",
                $"Open stageplekken: {v.StageOpen}. Leerlingen en studenten die een stage zoeken: {v.StageSeekers}.",
                Bars(v.Stages) + NoteHtml($"Sollicitaties op stages: {v.StageApplications}. Vervulde stages: {v.StageFilled}."),
                c.Act("Werf in de hele provincie extra stageplekken, samen met scholen en werkgevers.", x => $"Help {x} en de scholen daar om extra stageplekken te vinden."),
                BarTable(v.Stages, value: "Open")),
            Card(
                "Ouderen die willen werken (65+)",
                $"Open vacatures voor 65+: {v.SeniorOpen}. Werkzoekenden van 65 jaar of ouder: {v.SeniorSeekers}.",
                Bars(v.Seniors) + NoteHtml($"Sollicitaties op vacatures voor 65+: {v.SeniorApplications}. Vervuld: {v.SeniorFilled}. We tonen geen aantallen onder de 5."),
                $"Moedig werkgevers in heel {c.Short} aan om licht werk met korte diensten aan te bieden aan oudere werkzoekenden.",
                BarTable(v.Seniors, value: "Open"))));
    }
}
