using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Microsoft.AspNetCore.Antiforgery;

namespace Jobsy.Web.Gemeente;

internal static class GemeentePortalSsrHelpers
{
    public static string E(string? s) => WebUtility.HtmlEncode(s ?? "");

    public static string AntiforgeryField(AntiforgeryTokenSet tokens)
        => $"""<input type="hidden" name="{E(tokens.FormFieldName)}" value="{E(tokens.RequestToken)}" />""";

    public static void AppendBarList(
        StringBuilder sb,
        IReadOnlyList<MunicipalityBarDto> bars,
        string? extraUlClass = null,
        bool wideCount = false)
    {
        sb.Append("<ul class=\"gm-bars");
        if (!string.IsNullOrEmpty(extraUlClass))
        {
            sb.Append(' ');
            sb.Append(extraUlClass);
        }

        if (wideCount)
        {
            sb.Append(" wide");
        }

        sb.Append("\">");
        var max = bars.Count == 0 ? 1 : bars.Max(b => BarVisualValue(b));
        foreach (var bar in bars)
        {
            AppendBarItem(sb, bar, max);
        }

        sb.Append("</ul>");
    }

    public static void AppendBarItem(StringBuilder sb, MunicipalityBarDto bar, int max)
    {
        var value = BarVisualValue(bar);
        var pct = max <= 0 ? 0 : (int)Math.Round(100.0 * value / max);
        if (pct < 4 && value > 0)
        {
            pct = 4;
        }

        sb.Append("<li><span class=\"n\">");
        sb.Append(E(bar.Label));
        if (!string.IsNullOrWhiteSpace(bar.Note))
        {
            sb.Append(" <span class=\"gm-muted-cell\">(");
            sb.Append(E(bar.Note));
            sb.Append(")</span>");
        }

        sb.Append("</span><span class=\"gm-track\"><span class=\"gm-fill\" style=\"width:");
        sb.Append(pct.ToString(CultureInfo.InvariantCulture));
        sb.Append("%\"></span></span><span class=\"c\">");
        sb.Append(FormatBarCount(bar));
        sb.Append("</span></li>");
    }

    public static string FormatBarCount(MunicipalityBarDto bar)
    {
        if (bar.Total is int total && total > 0)
        {
            return $"{bar.Count.ToString(CultureInfo.InvariantCulture)} / {total.ToString(CultureInfo.InvariantCulture)}";
        }

        return bar.Count.ToString(CultureInfo.InvariantCulture);
    }

    private static int BarVisualValue(MunicipalityBarDto bar)
        => bar.Total is > 0 ? bar.Count : bar.Count;

    public static string SchoolStatusPill(MunicipalitySchoolParticipationStatus status)
        => status switch
        {
            MunicipalitySchoolParticipationStatus.Visible => "ok",
            MunicipalitySchoolParticipationStatus.NoConsent => "off",
            _ => "warn",
        };

    public static string SchoolStatusLabel(MunicipalitySchoolParticipationStatus status)
        => status switch
        {
            MunicipalitySchoolParticipationStatus.Visible => "Zichtbaar",
            MunicipalitySchoolParticipationStatus.NoConsent => "Geen akkoord",
            _ => "Te weinig gegevens",
        };

}
