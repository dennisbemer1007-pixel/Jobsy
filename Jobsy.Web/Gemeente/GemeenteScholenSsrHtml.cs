using System.Globalization;
using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Gemeente;

public static class GemeenteScholenSsrHtml
{
    private static string E(string? s) => GemeentePortalSsrHelpers.E(s);

    public static string ListPage(
        MunicipalitySchoolsPageDto data,
        bool showForm,
        string antiforgeryField,
        string? formError,
        CultureState culture)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"gm-title-row\"><h1>");
        sb.Append(E(culture["Gemeente.ScholenTitle"]));
        sb.Append("</h1></div><p class=\"gm-sub\">");
        sb.Append(E(culture["Gemeente.ScholenIntro"]));
        sb.Append("</p><p class=\"sch-page-meta\">");
        sb.Append(E(data.MunicipalityName));
        sb.Append(" · schooljaar ");
        sb.Append(E(data.SchoolYearLabel));
        sb.Append("</p>");

        sb.Append("<div class=\"gm-privacy\"><span aria-hidden=\"true\">🔒</span><div><b>");
        sb.Append(E("Je ziet nooit namen of losse antwoorden."));
        sb.Append("</b> ");
        sb.Append(E(culture["Gemeente.Footer.Aggregates"]));
        sb.Append(" Bij minder dan 5 personen tonen we niets. Cijfers van één school zie je alleen als die school toestemming geeft.</div></div>");

        sb.Append("<div class=\"sch-admin-toolbar\" style=\"margin-bottom:14px\"><a class=\"gm-btn\" href=\"#toevoegen\">");
        sb.Append(E("School toevoegen"));
        sb.Append("</a></div>");

        var s = data.Summary;
        sb.Append("<div class=\"gm-kpis\" style=\"grid-template-columns:repeat(3,1fr)\">");
        AppendKpi(sb, "Scholen", s.TotalSchools.ToString(CultureInfo.InvariantCulture), $"{s.ParticipatingSchools} doen mee");
        AppendKpi(sb, "Delen cijfers met de gemeente", s.SchoolsSharingStatistics.ToString(CultureInfo.InvariantCulture), "scholen gaven toestemming");
        AppendKpi(sb, "Uitnodiging directeur open", s.OpenDirectorInvites.ToString(CultureInfo.InvariantCulture), "nog niet geaccepteerd");
        sb.Append("</div>");

        sb.Append("<section class=\"gm-card\"><h3>Scholen in de gemeente</h3><p class=\"gm-sub\">Alleen totalen per school. Nooit per leerling.</p>");
        sb.Append("<table class=\"gm-table\"><thead><tr><th>School</th><th>Kern</th><th>Soort</th><th>Status</th><th class=\"num\">Tests afgerond</th><th>Delen met gemeente</th><th>Directeur</th></tr></thead><tbody>");
        foreach (var row in data.Schools)
        {
            sb.Append("<tr><td data-label=\"School\">");
            sb.Append(E(row.SchoolName));
            sb.Append("</td><td data-label=\"Kern\">");
            sb.Append(E(row.Kern));
            sb.Append("</td><td data-label=\"Soort\">");
            sb.Append(E(row.KindLabel));
            sb.Append("</td><td data-label=\"Status\">");
            sb.Append(Pill(row.ParticipationStatus));
            sb.Append("</td><td class=\"num\" data-label=\"Tests afgerond\">");
            sb.Append(row.TestsCompleted is int c && row.TestsTotal is int t ? E($"{c} van {t}") : E("—"));
            sb.Append("</td><td data-label=\"Delen met gemeente\">");
            sb.Append(SharePill(row.ShareWithMunicipalityStatus));
            sb.Append("</td><td data-label=\"Directeur\">");
            sb.Append(E(row.DirectorStatus));
            sb.Append("</td></tr>");
        }

        sb.Append("</tbody></table></section>");

        if (!string.IsNullOrWhiteSpace(formError))
        {
            sb.Append("<p class=\"state-message error\">");
            sb.Append(E(formError));
            sb.Append("</p>");
        }

        if (showForm)
        {
            AppendForm(sb, antiforgeryField, culture);
        }

        return sb.ToString();
    }

    private static void AppendForm(StringBuilder sb, string antiforgeryField, CultureState culture)
    {
        sb.Append("<section class=\"gm-card\" id=\"toevoegen\"><h3>School toevoegen</h3><p class=\"gm-sub\">");
        sb.Append(E("Vul de school in en koppel de directeur. De directeur krijgt een uitnodiging per e-mail."));
        sb.Append("</p><form class=\"gm-form\" method=\"post\" action=\"/gemeente/scholen\">");
        sb.Append(antiforgeryField);
        sb.Append("<label>Naam van de school<input name=\"name\" required placeholder=\"Bijvoorbeeld Basisschool De Horizon\" /></label>");
        sb.Append("<label>Plaats (kern)<input name=\"city\" required placeholder=\"Bijvoorbeeld Naaldwijk\" /></label>");
        sb.Append("<label>Soort school<select name=\"schoolKind\"><option>Basisschool</option><option>Voortgezet onderwijs</option></select></label>");
        sb.Append("<label>BRIN-nummer <span class=\"hint\">Niet verplicht.</span><input name=\"brinCode\" placeholder=\"Bijvoorbeeld 00XX\" /></label>");
        sb.Append("<fieldset class=\"gm-fieldset\"><legend>Directeur koppelen</legend>");
        sb.Append("<label>Naam van de directeur<input name=\"directorName\" required placeholder=\"Voor- en achternaam\" /></label>");
        sb.Append("<label>E-mailadres van de directeur<input name=\"directorEmail\" type=\"email\" required placeholder=\"naam@school.nl\" /></label>");
        sb.Append("<p class=\"gm-note\">De directeur logt in als schoolbeheerder en beheert zelf de klassen en leraren.</p></fieldset>");
        sb.Append("<p class=\"gm-note\">De school beslist zelf of de gemeente totalen van de school mag zien. Dat kan niet via dit scherm worden aangezet.</p>");
        sb.Append("<div class=\"gm-actions\"><button type=\"submit\" class=\"gm-btn\">School toevoegen en uitnodiging sturen</button>");
        sb.Append("<a class=\"gm-btn ghost\" href=\"/gemeente/scholen\">Annuleren</a></div></form></section>");
        _ = culture;
    }

    private static void AppendKpi(StringBuilder sb, string label, string value, string detail)
    {
        sb.Append("<div class=\"gm-kpi\"><div class=\"l\">");
        sb.Append(E(label));
        sb.Append("</div><div class=\"v\">");
        sb.Append(E(value));
        sb.Append("</div><div class=\"d\">");
        sb.Append(E(detail));
        sb.Append("</div></div>");
    }

    private static string Pill(string status)
    {
        var cls = status.Contains("Uitnodiging", StringComparison.Ordinal) ? "warn" : "ok";
        return $"<span class=\"gm-pill {cls}\">{E(status)}</span>";
    }

    private static string SharePill(string status)
    {
        var cls = status switch
        {
            var s when s.Contains("gegeven", StringComparison.OrdinalIgnoreCase) => "ok",
            var s when s.Contains("toestemming", StringComparison.OrdinalIgnoreCase) => "warn",
            _ => "off"
        };
        return $"<span class=\"gm-pill {cls}\">{E(status)}</span>";
    }
}