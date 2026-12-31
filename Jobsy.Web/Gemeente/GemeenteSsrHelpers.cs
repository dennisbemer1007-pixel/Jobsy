using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Microsoft.AspNetCore.Antiforgery;

namespace Jobsy.Web.Gemeente;

/// <summary>Shared HTML building blocks for the gemeente portal (v2 design).</summary>
internal static class GemeenteHtml
{
    private static readonly CultureInfo Nl = CultureInfo.GetCultureInfo("nl-NL");

    public const string KreeftImage = "/images/kreeft/illustraties/kreeft-wachten.webp";
    public const string EmptyText = "Nog geen cijfers. Zodra 5 of meer mensen meedoen, zie je hier meer.";

    public static string E(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);

    public static string Fmt(int n) => n.ToString("N0", Nl);

    public static string Fmt(MunicipalityStat? stat) => stat?.Value is { } v ? Fmt(v) : MunicipalityPrivacy.SuppressedText;

    public static string Fmt(MunicipalityPct pct) => pct.Value is { } v ? $"{v}%" : MunicipalityPrivacy.SuppressedText;

    public static string Num(double value) => value.ToString("0.#", CultureInfo.InvariantCulture);

    public static string AntiforgeryField(AntiforgeryTokenSet tokens)
        => $"""<input type="hidden" name="{E(tokens.FormFieldName)}" value="{E(tokens.RequestToken)}" />""";

    public static string Icon(string name, int size = 16)
    {
        var body = name switch
        {
            "dashboard" => """<rect x="3" y="3" width="7" height="9" rx="1"/><rect x="14" y="3" width="7" height="5" rx="1"/><rect x="14" y="12" width="7" height="9" rx="1"/><rect x="3" y="16" width="7" height="5" rx="1"/>""",
            "school" => """<path d="M22 10v6M2 10l10-5 10 5-10 5z"/><path d="M6 12v5c3 3 9 3 12 0v-5"/>""",
            "briefcase" => """<rect x="2" y="7" width="20" height="14" rx="2"/><path d="M16 7V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v2"/>""",
            "town" => """<path d="M3 21h18M5 21V9l7-5 7 5v12M9 21v-6h6v6M9 11h.01M15 11h.01"/>""",
            "help" => """<circle cx="12" cy="12" r="10"/><path d="M9.09 9a3 3 0 0 1 5.83 1c0 2-3 3-3 3"/><line x1="12" y1="17" x2="12.01" y2="17"/>""",
            "print" => """<polyline points="6 9 6 2 18 2 18 9"/><path d="M6 18H4a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2"/><rect x="6" y="14" width="12" height="8"/>""",
            "lock" => """<rect x="3" y="11" width="18" height="11" rx="2"/><path d="M7 11V7a5 5 0 0 1 10 0v4"/>""",
            "filter" => """<polygon points="22 3 2 3 10 12.46 10 19 14 21 14 12.46 22 3"/>""",
            "table" => """<rect x="3" y="3" width="18" height="18" rx="2"/><line x1="3" y1="9" x2="21" y2="9"/><line x1="3" y1="15" x2="21" y2="15"/><line x1="9" y1="9" x2="9" y2="21"/>""",
            _ => string.Empty,
        };
        var cls = name is "dashboard" or "school" or "briefcase" or "help" or "town" ? " class=\"sch-sidebar__icon\"" : string.Empty;
        return $"""<svg{cls} width="{size}" height="{size}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">{body}</svg>""";
    }

    public static string Pill(string label, string tone)
        => $"""<span class="v2-pill v2-pill--{E(tone)}">{E(label)}</span>""";

    public static string TableToggle(bool shortLabel = false)
    {
        var table = shortLabel ? "Tabel" : "Toon als tabel";
        var chart = shortLabel ? "Grafiek" : "Toon als grafiek";
        return $"""<button type="button" class="v2-tbl-btn" data-gm-table-toggle aria-pressed="false" data-gm-table-label="{table}" data-gm-chart-label="{chart}">{Icon("table", 13)}<span data-gm-label>{table}</span></button>""";
    }

    public static string MoreLink(string label, string href)
        => $"""<a class="v2-more-link" href="{E(href)}">{E(label)}</a>""";

    public static void CardHead(StringBuilder sb, string title, string? sub, string? tools = null)
    {
        sb.Append("<div class=\"v2-card__head\"><div><h3 class=\"v2-card__title\">").Append(E(title)).Append("</h3>");
        if (!string.IsNullOrWhiteSpace(sub))
        {
            sb.Append("<p class=\"v2-card__sub\">").Append(E(sub)).Append("</p>");
        }

        sb.Append("</div>");
        if (!string.IsNullOrEmpty(tools))
        {
            sb.Append("<div class=\"v2-card__tools\">").Append(tools).Append("</div>");
        }

        sb.Append("</div>");
    }

    public static void ActionBar(StringBuilder sb, string text)
        => sb.Append("<div class=\"v2-action-bar\"><b>Wat kun je hiermee?</b> ").Append(E(text)).Append("</div>");

    public static void Note(StringBuilder sb, string text)
        => sb.Append("<p class=\"v2-note\">").Append(E(text)).Append("</p>");

    public static void Empty(StringBuilder sb, string? text = null)
        => sb.Append("<div class=\"v2-empty\" role=\"status\"><img src=\"").Append(KreeftImage)
            .Append("\" alt=\"\" width=\"56\" height=\"56\" loading=\"lazy\" /><p>").Append(E(text ?? EmptyText)).Append("</p></div>");

    public static string FillClass(string tone) => tone switch
    {
        "teal" => "v2-bar-fill v2-bar-fill--teal",
        "coral" => "v2-bar-fill v2-bar-fill--coral",
        "muted" => "v2-bar-fill v2-bar-fill--muted",
        "navy" => "v2-bar-fill v2-bar-fill--navy",
        "sky" => "v2-bar-fill v2-bar-fill--sky",
        "senior" => "v2-bar-fill v2-bar-fill--senior",
        _ => "v2-bar-fill",
    };

    public static void Fill(StringBuilder sb, double fraction, string tone)
    {
        var pct = Math.Clamp(fraction, 0, 1) * 100;
        sb.Append("<div class=\"v2-bar-track\"><div class=\"").Append(FillClass(tone)).Append("\" style=\"width:")
            .Append(Num(pct)).Append("%\"></div></div>");
    }

    private static string ValueClass(MunicipalityBarRowDto row)
        => row.ValueText == MunicipalityPrivacy.SuppressedText ? "v2-bar-val v2-bar-val--lt5" : "v2-bar-val";

    public static void BarRow(StringBuilder sb, MunicipalityBarRowDto row, bool wide = false, bool mutedLabel = false)
    {
        sb.Append("<li class=\"v2-bar-row").Append(wide ? " v2-bar-row--wide" : string.Empty).Append("\"><span class=\"v2-bar-label")
            .Append(mutedLabel ? " v2-bar-label--muted" : string.Empty).Append("\">").Append(E(row.Label));
        if (!string.IsNullOrWhiteSpace(row.Sub))
        {
            sb.Append("<small>").Append(E(row.Sub)).Append("</small>");
        }

        sb.Append("</span>");
        Fill(sb, row.Fraction, row.Tone);
        sb.Append("<span class=\"").Append(ValueClass(row)).Append("\">").Append(E(row.ValueText)).Append("</span></li>");
    }

    public static void Bars(StringBuilder sb, IEnumerable<MunicipalityBarRowDto> rows, bool wide = false, string? extraClass = null)
    {
        sb.Append("<ul class=\"v2-bars").Append(extraClass is null ? string.Empty : " " + extraClass).Append("\">");
        foreach (var row in rows)
        {
            BarRow(sb, row, wide);
        }

        sb.Append("</ul>");
    }

    public static void Paired(StringBuilder sb, IEnumerable<MunicipalityPairedRowDto> rows)
    {
        sb.Append("<div class=\"v2-paired-list\">");
        foreach (var row in rows)
        {
            sb.Append("<div class=\"v2-paired-item\"><span class=\"v2-bar-label\">").Append(E(row.Label));
            if (!string.IsNullOrWhiteSpace(row.Sub))
            {
                sb.Append("<small>").Append(E(row.Sub)).Append("</small>");
            }

            sb.Append("</span><div class=\"v2-paired-bars\">");
            foreach (var line in row.Lines)
            {
                sb.Append("<div class=\"v2-paired-line\">");
                Fill(sb, line.Fraction, line.Tone);
                sb.Append("<span class=\"").Append(ValueClass(line)).Append("\">").Append(E(line.ValueText)).Append("</span></div>");
            }

            sb.Append("</div></div>");
        }

        sb.Append("</div>");
    }

    public static void Legend(StringBuilder sb, params (string Color, string Label)[] items)
    {
        sb.Append("<div class=\"v2-legend\">");
        foreach (var (color, label) in items)
        {
            sb.Append("<span><i class=\"v2-dot\" style=\"background:").Append(E(color)).Append(";\"></i>").Append(E(label)).Append("</span>");
        }

        sb.Append("</div>");
    }

    /// <summary>Accessible table alternative for a chart, shown by "Toon als tabel" (and always without JavaScript).</summary>
    public static void TableAlt(StringBuilder sb, string caption, IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<string>> rows)
    {
        sb.Append("<div class=\"v2-tablealt v2-table-wrap\"><table class=\"v2-table\"><caption class=\"v2-sr-only\">").Append(E(caption))
            .Append("</caption><thead><tr>");
        for (var i = 0; i < headers.Count; i++)
        {
            sb.Append(i == 0 ? "<th scope=\"col\">" : "<th scope=\"col\" class=\"num\">").Append(E(headers[i])).Append("</th>");
        }

        sb.Append("</tr></thead><tbody>");
        foreach (var row in rows)
        {
            sb.Append("<tr>");
            for (var i = 0; i < row.Count; i++)
            {
                sb.Append(i == 0 ? "<th scope=\"row\">" : "<td class=\"num\">").Append(E(row[i])).Append(i == 0 ? "</th>" : "</td>");
            }

            sb.Append("</tr>");
        }

        sb.Append("</tbody></table></div>");
    }

    public static void BarTable(StringBuilder sb, string caption, string firstHeader, IEnumerable<MunicipalityBarRowDto> rows, string valueHeader = "Aantal")
        => TableAlt(sb, caption, [firstHeader, valueHeader], rows.Select(r => (IReadOnlyList<string>)[r.Sub is null ? r.Label : $"{r.Label} ({r.Sub})", r.ValueText]));

    public static void PairedTable(StringBuilder sb, string caption, string firstHeader, IReadOnlyList<MunicipalityPairedRowDto> rows)
    {
        var headers = new List<string> { firstHeader };
        if (rows.Count > 0)
        {
            headers.AddRange(rows[0].Lines.Select(l => l.Label));
        }

        TableAlt(sb, caption, headers, rows.Select(r => (IReadOnlyList<string>)[r.Label, .. r.Lines.Select(l => l.ValueText)]));
    }

    public static string Sparkline(IReadOnlyList<int>? points, string color)
    {
        if (points is null || points.Count < 2)
        {
            return string.Empty;
        }

        var max = points.Max();
        var min = points.Min();
        var span = Math.Max(1, max - min);
        var coords = points.Select((v, i) => (X: 2 + (i * 64.0 / (points.Count - 1)), Y: 21 - ((v - min) * 18.0 / span))).ToList();
        var line = string.Join(' ', coords.Select(c => $"{Num(c.X)},{Num(c.Y)}"));
        var last = coords[^1];
        return $"""<svg width="68" height="24" viewBox="0 0 68 24" aria-hidden="true"><polyline fill="none" stroke="{E(color)}" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" points="{line}"/><circle cx="{Num(last.X)}" cy="{Num(last.Y)}" r="2.8" fill="{E(color)}"/></svg>""";
    }

    public static string Donut(int pct, string label)
    {
        const double circumference = 2 * Math.PI * 46;
        var on = circumference * Math.Clamp(pct, 0, 100) / 100.0;
        return $"""<svg width="122" height="122" viewBox="0 0 120 120" role="img" aria-label="{pct}% {E(label)}"><circle cx="60" cy="60" r="46" fill="none" stroke="#EFE4CE" stroke-width="13"/><circle cx="60" cy="60" r="46" fill="none" stroke="#0D9488" stroke-width="13" stroke-dasharray="{Num(on)} {Num(circumference - on)}" stroke-linecap="round" transform="rotate(-90 60 60)"/><text x="60" y="57" text-anchor="middle" font-family="Fraunces, Georgia, serif" font-weight="700" font-size="24" fill="#0A2044">{pct}%</text><text x="60" y="75" text-anchor="middle" font-family="Nunito Sans, sans-serif" font-weight="600" font-size="10.5" fill="#586577">{E(label)}</text></svg>""";
    }

    /// <summary>Bars for the current period with a dashed line for the comparison period; hidden months stay empty.</summary>
    public static string MonthChart(MunicipalityMonthlyDto monthly, string ariaLabel)
    {
        var points = monthly.Points;
        var values = points.SelectMany(p => new[] { p.Current.Value, p.Compare?.Value }).OfType<int>().ToList();
        var max = values.Count == 0 ? 10 : values.Max();
        var step = NiceStep(max);
        var top = Math.Max(step * 3, (int)Math.Ceiling(max / (double)step) * step);
        const double x0 = 30, x1 = 426, y0 = 149, yTop = 18;
        double Y(int v) => y0 - ((y0 - yTop) * v / top);
        var slot = (x1 - x0) / Math.Max(1, points.Count);
        var bar = Math.Min(30, slot * 0.55);

        var sb = new StringBuilder();
        sb.Append("<svg class=\"v2-linechart\" viewBox=\"0 0 440 175\" width=\"100%\" role=\"img\" aria-label=\"").Append(E(ariaLabel)).Append("\">");
        for (var v = 0; v <= top; v += step)
        {
            var y = Y(v);
            sb.Append("<line x1=\"30\" y1=\"").Append(Num(y)).Append("\" x2=\"426\" y2=\"").Append(Num(y)).Append("\" stroke=\"#EDE5D5\" stroke-width=\"1\"/>");
            sb.Append("<text x=\"24\" y=\"").Append(Num(y + 3.5)).Append("\" text-anchor=\"end\" font-size=\"10\" fill=\"#586577\">").Append(Fmt(v)).Append("</text>");
        }

        var line = new List<string>();
        for (var i = 0; i < points.Count; i++)
        {
            var cx = x0 + (slot * i) + (slot / 2);
            var p = points[i];
            if (p.Current.Value is { } cur)
            {
                var y = Y(cur);
                sb.Append("<rect x=\"").Append(Num(cx - (bar / 2))).Append("\" y=\"").Append(Num(y)).Append("\" width=\"").Append(Num(bar))
                    .Append("\" height=\"").Append(Num(y0 - y)).Append("\" rx=\"6\" fill=\"#C89B3C\"/>");
                sb.Append("<text x=\"").Append(Num(cx)).Append("\" y=\"").Append(Num(y - 5)).Append("\" text-anchor=\"middle\" font-size=\"10.5\" font-weight=\"700\" fill=\"#0A2044\">")
                    .Append(Fmt(cur)).Append("</text>");
            }

            sb.Append("<text x=\"").Append(Num(cx)).Append("\" y=\"167\" text-anchor=\"middle\" font-size=\"11\" font-weight=\"600\" fill=\"#586577\">").Append(E(p.Label)).Append("</text>");
            if (p.Compare?.Value is { } cmp)
            {
                line.Add($"{Num(cx)},{Num(Y(cmp))}");
            }
        }

        if (line.Count > 1)
        {
            sb.Append("<polyline fill=\"none\" stroke=\"#0A2044\" stroke-width=\"2\" stroke-dasharray=\"4 4\" points=\"").Append(string.Join(' ', line)).Append("\"/>");
        }

        foreach (var pt in line)
        {
            var xy = pt.Split(',');
            sb.Append("<circle cx=\"").Append(xy[0]).Append("\" cy=\"").Append(xy[1]).Append("\" r=\"3\" fill=\"#FDFBF6\" stroke=\"#0A2044\" stroke-width=\"2\"/>");
        }

        sb.Append("</svg>");
        return sb.ToString();
    }

    private static int NiceStep(int max)
    {
        foreach (var s in new[] { 5, 10, 20, 25, 50, 60, 100, 200, 250, 500, 1000 })
        {
            if (max / s <= 4)
            {
                return s;
            }
        }

        return 2000;
    }
}
