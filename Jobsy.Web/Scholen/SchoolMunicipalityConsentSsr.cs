using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Gemeente;

namespace Jobsy.Web.Scholen;

/// <summary>School-portal block where the school decides whether a linked gemeente may see its totals.</summary>
public static class SchoolMunicipalityConsentSsr
{
    public const string Anchor = "gemeente";

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);

    public static string Block(IReadOnlyList<SchoolMunicipalityConsentDto> consents, string antiforgeryField, string? message, bool messageOk)
    {
        if (consents.Count == 0)
        {
            return string.Empty;
        }

        var sb = new StringBuilder(3000);
        sb.Append("<div id=\"").Append(Anchor).Append("\">");
        if (!string.IsNullOrWhiteSpace(message))
        {
            sb.Append("<p class=\"state-message").Append(messageOk ? string.Empty : " error").Append("\" role=\"status\">").Append(E(message)).Append("</p>");
        }

        foreach (var c in consents)
        {
            var (pill, tone) = c.Status switch
            {
                "granted" => ("Toestemming gegeven", "ok"),
                "declined" => ("Niet gedeeld", "muted"),
                "withdrawn" => ("Toestemming ingetrokken", "muted"),
                _ => ("Nog geen keuze gemaakt", "warn"),
            };
            sb.Append("<section class=\"sch-card sch-gm-consent\"><div class=\"sch-gm-consent__head\"><div><span class=\"sch-gm-consent__tag\">")
                .Append(c.Status == "pending" ? "Nieuwe vraag van " : "Vraag van ").Append(E(c.MunicipalityName)).Append("</span><h2>Delen met de gemeente</h2></div><span class=\"sch-pill sch-pill--")
                .Append(tone).Append("\">").Append(pill).Append("</span></div>");
            sb.Append("<p class=\"sch-gm-consent__lead\">De gemeente ziet dan alleen totalen van jullie school, nooit van groepen kleiner dan 5 en nooit namen. Je kunt dit altijd weer uitzetten.</p>");
            if (!string.IsNullOrWhiteSpace(c.ProvinceName))
            {
                sb.Append("<div class=\"sch-gm-consent__province\"><b>Deze keuze geldt ook voor de provincie.</b> De cijfers die jullie met de gemeente delen, tellen ook mee in de totalen van ")
                    .Append(E(c.ProvinceName)).Append(". De provincie ziet geen namen en geen losse antwoorden.</div>");
            }

            sb.Append("<div class=\"sch-gm-consent__grid\">")
                .Append("<div><strong>Wat ziet de gemeente wel?</strong><p>Alleen opgetelde cijfers van jullie school: deelname, interesses, droombanen, vakken en competenties.</p></div>")
                .Append("<div><strong>Wat ziet de gemeente nooit?</strong><p>Geen namen, geen losse leerlingantwoorden, geen klassen en nooit een groep kleiner dan 5 leerlingen.</p></div>")
                .Append("<div><strong>Altijd weer uit te zetten</strong><p>Trek je de toestemming in? Dan verdwijnen de cijfers van jullie school direct uit het ")
                .Append(string.IsNullOrWhiteSpace(c.ProvinceName) ? "gemeentedashboard" : "dashboard van de gemeente en van de provincie").Append(".</p></div></div>");

            if (c.DecidedAtUtc is { } at && c.Status != "pending")
            {
                sb.Append("<p class=\"muted sch-gm-consent__meta\">Keuze vastgelegd op ").Append(at.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                if (!string.IsNullOrWhiteSpace(c.DecidedByName))
                {
                    sb.Append(" door ").Append(E(c.DecidedByName));
                }

                sb.Append(" (tekstversie ").Append(E(c.TextVersion ?? c.CurrentTextVersion)).Append(").</p>");
            }

            sb.Append("<form method=\"post\" action=\"/school/privacy/gemeente\" class=\"sch-gm-consent__actions\">").Append(antiforgeryField)
                .Append("<input type=\"hidden\" name=\"municipalityId\" value=\"").Append(c.MunicipalityId.ToString("D")).Append("\" />");
            if (c.Status == "granted")
            {
                sb.Append("<button type=\"submit\" class=\"btn-compact sch-gm-consent__secondary\" name=\"share\" value=\"false\">Toestemming intrekken</button>");
            }
            else
            {
                sb.Append("<button type=\"submit\" class=\"btn-primary\" name=\"share\" value=\"true\">Ja, deel de totalen</button>");
                if (c.Status == "pending")
                {
                    sb.Append("<button type=\"submit\" class=\"btn-compact sch-gm-consent__secondary\" name=\"share\" value=\"false\">Nee, nu niet</button>");
                }
            }

            sb.Append("<span class=\"muted\">We leggen vast wie deze keuze maakt, op welke datum en bij welke tekstversie (").Append(E(c.CurrentTextVersion)).Append(").</span></form></section>");
        }

        sb.Append("</div>");
        return sb.ToString();
    }

    /// <summary>Short notice on the school home page while a gemeente is still waiting for an answer.</summary>
    public static string HomeBanner(IReadOnlyList<SchoolMunicipalityConsentDto> consents)
    {
        var pending = consents.FirstOrDefault(c => c.Status == "pending");
        return pending is null
            ? string.Empty
            : $"""<div class="sch-banner-info sch-gm-consent-banner" role="status"><strong>{E(pending.MunicipalityName)} vraagt of jullie totalen willen delen.</strong> Jullie beslissen zelf. <a href="/school/privacy#{Anchor}">Bekijk de vraag →</a></div>""";
    }
}
