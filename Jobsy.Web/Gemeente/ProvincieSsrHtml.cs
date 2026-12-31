using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using static Jobsy.Web.Gemeente.GemeenteHtml;

namespace Jobsy.Web.Gemeente;

/// <summary>Building blocks of the province pages (approved province mockup on top of the v2 design).</summary>
internal static partial class ProvincieHtml
{
    private static readonly HashSet<string> NotApplicable = new(StringComparer.Ordinal)
    {
        "–", "telt niet mee", "alleen samen geteld",
    };

    public const string DemoBadge = "Democijfers · verzonnen";

    public const string PrivacyText = "Je ziet nooit namen of losse antwoorden. Alleen totalen. Is een groep kleiner dan 5, dan staat er ‘minder dan 5’. Schoolcijfers per gemeente zie je alleen als minstens 2 scholen daar delen. Schoolcijfers tellen alleen mee als de school toestemming gaf.";

    /// <summary>A figure as HTML: hidden figures in italics, "not applicable" in muted text.</summary>
    public static string V(string? text)
    {
        if (ProvinceDisclosure.IsHiddenText(text) || text == "geen sector")
        {
            return $"""<span class="p-hidden">{E(text)}</span>""";
        }

        return text is not null && NotApplicable.Contains(text) ? $"""<span class="p-na">{E(text)}</span>""" : E(text);
    }

    public static string Short(string provinceName)
        => provinceName.StartsWith("Provincie ", StringComparison.Ordinal) ? provinceName["Provincie ".Length..] : provinceName;

    public static string ToneColor(string tone) => tone switch
    {
        "teal" => "var(--v2-teal)",
        "coral" => "var(--v2-coral)",
        "sky" => "var(--v2-sky)",
        "muted" => "var(--v2-sand)",
        _ => tone.StartsWith("var(", StringComparison.Ordinal) ? tone : "var(--v2-gold)",
    };

    public static string Header(string title, string sub, string? printHref, bool demo)
    {
        var sb = new StringBuilder();
        sb.Append("<header class=\"v2-header\"><div><div class=\"v2-title-row\"><h1>").Append(E(title)).Append("</h1>");
        if (demo)
        {
            sb.Append("<span class=\"v2-example-badge\">").Append(DemoBadge).Append("</span>");
        }

        sb.Append("</div><p class=\"v2-subtitle\">").Append(E(sub)).Append("</p></div>");
        if (printHref is not null)
        {
            sb.Append("<div class=\"v2-header-actions\"><a class=\"v2-btn-ghost\" href=\"").Append(E(printHref)).Append("\" data-gm-print>")
                .Append(Icon("print", 14)).Append("Printversie</a></div>");
        }

        return sb.Append("</header>").ToString();
    }

    public static string DemoLine(bool demo, int connected)
        => demo ? $"""<p class="p-demo"><b>Dit is een demo.</b> Alle cijfers zijn verzonnen. Alleen de {connected} aangesloten demogemeenten tellen mee.</p>""" : string.Empty;

    public static string Privacy()
        => $"""<div class="v2-privacy">{Icon("lock", 16)}<div>{E(PrivacyText)}</div></div>""";

    public static string Kpi(ProvinceKpiDto k)
    {
        var small = ProvinceDisclosure.IsHiddenText(k.Value) || k.Value.Length > 8 ? " p-kpi-small" : string.Empty;
        var sb = new StringBuilder();
        sb.Append("<div class=\"v2-kpi\"><div class=\"v2-kpi__top\"><span class=\"v2-kpi__label\">").Append(E(k.Label))
            .Append("</span></div><div class=\"v2-kpi__mid\"><span class=\"v2-kpi__val").Append(small).Append("\">").Append(V(k.Value)).Append("</span></div>");
        if (!string.IsNullOrEmpty(k.Sub))
        {
            sb.Append("<div class=\"v2-kpi__foot\"><b>").Append(E(k.Sub)).Append("</b></div>");
        }

        sb.Append("<div class=\"v2-kpi__foot\">").Append(E(k.Foot)).Append("</div>");
        if (!string.IsNullOrEmpty(k.Bench))
        {
            sb.Append("<div class=\"v2-bench\">").Append(E(k.Bench)).Append("</div>");
        }

        return sb.Append("</div>").ToString();
    }

    public static string KpiGrid(IEnumerable<ProvinceKpiDto> kpis, bool four = false)
        => (four ? "<div class=\"v2-kpi-grid v2-kpi-grid--4 p-four\">" : "<div class=\"v2-kpi-grid\">") + string.Concat(kpis.Select(Kpi)) + "</div>";

    public static string Track(double fraction, string tone)
    {
        var sb = new StringBuilder();
        Fill(sb, fraction, tone);
        return sb.ToString();
    }

    public static string BarRow(ProvinceBarDto b)
        => "<li class=\"v2-bar-row\"><span class=\"v2-bar-label\">" + E(b.Label)
           + (string.IsNullOrEmpty(b.Sub) ? string.Empty : "<small>" + V(b.Sub) + "</small>")
           + "</span>" + Track(b.Fraction, b.Tone) + "<span class=\"v2-bar-val\">" + V(b.ValueText) + "</span></li>";

    public static string Bars(IEnumerable<ProvinceBarDto> bars, string extra = "")
        => "<ul class=\"v2-bars p-bars" + extra + "\">" + string.Concat(bars.Select(BarRow)) + "</ul>";

    public static string Legend(IEnumerable<(string Label, string Tone)> series)
        => "<div class=\"v2-legend\">" + string.Concat(series.Select(s => $"""<span><i class="v2-dot" style="background:{ToneColor(s.Tone)}"></i>{E(s.Label)}</span>""")) + "</div>";

    public static string Paired(IEnumerable<ProvincePairedDto> rows, IReadOnlyList<(string Label, string Tone)> series)
    {
        var sb = new StringBuilder(Legend(series)).Append("<div class=\"v2-paired-list\">");
        foreach (var row in rows)
        {
            sb.Append("<div class=\"v2-paired-item p-pair\"><span class=\"v2-bar-label\">").Append(E(row.Label));
            if (!string.IsNullOrEmpty(row.Sub))
            {
                sb.Append("<small>").Append(E(row.Sub)).Append("</small>");
            }

            sb.Append("</span><div class=\"v2-paired-bars\">");
            foreach (var line in row.Lines)
            {
                sb.Append("<div class=\"v2-paired-line p-pline\">").Append(Track(line.Fraction, line.Tone)).Append("<span class=\"v2-bar-val\">").Append(V(line.ValueText)).Append("</span></div>");
            }

            sb.Append("</div></div>");
        }

        return sb.Append("</div>").ToString();
    }

    public static string PairedTable(IReadOnlyList<ProvincePairedDto> rows, IReadOnlyList<string> series, string first = "Onderdeel")
        => Table([first, .. series], rows.Select(r => (IReadOnlyList<string>)[r.Label, .. r.Lines.Select(l => V(l.ValueText))]).ToList(), rawFirst: false);

    public static string BarTable(IEnumerable<ProvinceBarDto> bars, string first = "Onderdeel", string value = "Aantal")
        => Table([first, value], bars.Select(b => (IReadOnlyList<string>)[b.Label, V(b.ValueText)]).ToList(), rawFirst: false);

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tags();

    /// <summary>Table with a label per cell for the mobile detail view. Cells are HTML; the first cell is text unless <paramref name="rawFirst"/>.</summary>
    public static string Table(
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> rows,
        string cls = "",
        IReadOnlyList<string>? footer = null,
        bool rawFirst = true,
        Func<int, bool>? offRow = null)
    {
        var sb = new StringBuilder("<div class=\"v2-table-wrap\"><table class=\"v2-table v2-table--mobile-detail");
        if (cls.Length > 0)
        {
            sb.Append(' ').Append(cls);
        }

        sb.Append("\"><thead><tr>");
        foreach (var h in headers)
        {
            sb.Append("<th scope=\"col\">").Append(h).Append("</th>");
        }

        sb.Append("</tr></thead><tbody>");
        void Row(IReadOnlyList<string> r, bool off, bool raw)
        {
            sb.Append(off ? "<tr class=\"p-off-row\">" : "<tr>");
            for (var i = 0; i < r.Count; i++)
            {
                if (i == 0)
                {
                    sb.Append("<td class=\"m-head\">").Append(raw ? r[0] : E(r[0])).Append("</td>");
                    continue;
                }

                var label = i < headers.Count ? E(System.Net.WebUtility.HtmlDecode(Tags().Replace(headers[i], " ").Trim())) : string.Empty;
                sb.Append("<td data-label=\"").Append(label).Append('"').Append(r[i].Length == 0 ? " class=\"p-empty-cell\"" : string.Empty)
                    .Append("><span>").Append(r[i]).Append("</span></td>");
            }

            sb.Append("</tr>");
        }

        for (var i = 0; i < rows.Count; i++)
        {
            Row(rows[i], offRow?.Invoke(i) == true, rawFirst);
        }

        sb.Append("</tbody>");
        if (footer is not null)
        {
            sb.Append("<tbody class=\"p-total\">");
            Row(footer, false, true);
            sb.Append("</tbody>");
        }

        return sb.Append("</table></div>").ToString();
    }

    public static string Card(string title, string? sub, string body, string? action, string? table = null, (string Label, string Href)? more = null, string? id = null, string cls = "")
    {
        var sb = new StringBuilder("<section class=\"v2-card");
        if (cls.Length > 0)
        {
            sb.Append(' ').Append(cls);
        }

        sb.Append('"');
        if (id is not null)
        {
            sb.Append(" id=\"").Append(E(id)).Append('"');
        }

        sb.Append("><div><div class=\"v2-card__head\"><div><h2 class=\"v2-card__title\">").Append(E(title)).Append("</h2>");
        if (!string.IsNullOrEmpty(sub))
        {
            sb.Append("<p class=\"v2-card__sub\">").Append(E(sub)).Append("</p>");
        }

        sb.Append("</div><div class=\"v2-card__tools\">");
        if (table is not null)
        {
            sb.Append("<button type=\"button\" class=\"v2-tbl-btn\" data-gm-table-toggle aria-pressed=\"false\" data-gm-table-label=\"Toon als tabel\" data-gm-chart-label=\"Verberg tabel\"><span data-gm-label>Toon als tabel</span></button>");
        }

        if (more is { } m)
        {
            sb.Append("<a class=\"v2-more-link\" href=\"").Append(E(m.Href)).Append("\">").Append(E(m.Label)).Append(" →</a>");
        }

        sb.Append("</div></div>");
        sb.Append(body);
        if (table is not null)
        {
            sb.Append("<div class=\"p-alt-table\">").Append(table).Append("</div>");
        }

        sb.Append("</div>");
        if (!string.IsNullOrEmpty(action))
        {
            sb.Append("<div class=\"v2-action-bar\"><b>Wat kun je hiermee?</b> ").Append(E(action)).Append("</div>");
        }

        return sb.Append("</section>").ToString();
    }

    public static string Grid(params string[] cards) => "<div class=\"v2-grid-2\">" + string.Concat(cards) + "</div>";

    public static string NoteHtml(string text) => "<p class=\"v2-note\">" + E(text) + "</p>";

    public static string EmptyBlock(string title = ProvinceDisclosure.TooFewSchoolsText)
        => $"""<div class="p-empty"><span class="p-hidden p-empty-title">{E(title)}</span><p>We tonen dit als er genoeg scholen of mensen zijn.</p></div>""";

    public static string Date(DateOnly d) => d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

    public static string JoinNames(IReadOnlyList<string> names)
        => names.Count <= 1 ? string.Join(string.Empty, names) : string.Join(", ", names.Take(names.Count - 1)) + " en " + names[^1];
}
