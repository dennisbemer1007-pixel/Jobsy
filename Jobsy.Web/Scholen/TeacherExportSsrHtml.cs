using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

public static class TeacherExportSsrHtml
{
    public static string BuildBody(
        Guid classId,
        TeacherClassOverviewDto overview,
        string retentionLine,
        CultureState culture)
    {
        var sb = new StringBuilder();
        sb.Append("<header class=\"sch-page-header\"><h1>");
        sb.Append(E(culture["Leraar.Nav.Export"]));
        sb.Append("</h1><p class=\"muted\">Klas ");
        sb.Append(E(overview.ClassName));
        sb.Append(" · ");
        sb.Append(E(overview.SchoolYearLabel));
        sb.Append(" · ");
        sb.Append(overview.CodeCount.ToString(CultureInfo.InvariantCulture));
        sb.Append(" codes, ");
        sb.Append(overview.CompletedCount.ToString(CultureInfo.InvariantCulture));
        sb.Append(" klaar</p>");
        sb.Append("<p class=\"sch-banner-info\">");
        sb.Append(E(retentionLine));
        sb.Append("</p></header>");

        sb.Append("<section class=\"sch-card sch-card--cream\"><h2>");
        sb.Append(E("Dit zijn gegevens van kinderen"));
        sb.Append("</h2><ul class=\"sch-prompt-list\"><li>");
        sb.Append(E("Je ziet codes, geen namen. De namenlijst houd je zelf."));
        sb.Append("</li><li>");
        sb.Append(E("Alleen wat de leerling zelf invulde."));
        sb.Append("</li><li>");
        sb.Append(E("Geen cijfers, geen ranglijst."));
        sb.Append("</li><li>");
        sb.Append(E("Bewaar het bestand veilig: op de schoolschijf. Niet in een gewone e-mail of op een USB-stick."));
        sb.Append("</li><li>");
        sb.Append(E("Verwijder het bestand als je klaar bent."));
        sb.Append("</li><li>");
        sb.Append(E("Lobsy schrijft op wie wat downloadt. Alleen de school kan dit lezen."));
        sb.Append("</li></ul></section>");

        sb.Append("<h2 class=\"sch-export-section-title\">");
        sb.Append(E("Hele klas"));
        sb.Append("</h2><div class=\"sch-export-grid\">");
        AppendExportCard(sb, classId, "codelist.pdf", "Codelijst", "PDF", "Om uit te printen. Elk kind krijgt een code.");
        AppendExportCard(sb, classId, "codelist.csv", "Codelijst", "CSV", "Voor je eigen administratie.");
        AppendExportCard(sb, classId, "klasoverzicht.csv", "Klasoverzicht", "CSV", "Status, interesses en droombaan per code.");
        if (overview.GroupInsights.Visible)
        {
            AppendExportCard(sb, classId, "groepsbeeld.pdf", "Groepsbeeld", "PDF", "Anonieme totalen van de klas.");
        }
        else
        {
            sb.Append("<div class=\"sch-card sch-export-card is-disabled\"><h3>");
            sb.Append(E("Groepsbeeld"));
            sb.Append("</h3><p class=\"muted\">");
            sb.Append(E($"Alleen als 5 of meer leerlingen klaar zijn. Nu: {overview.GroupInsights.CompletedCount}."));
            sb.Append("</p></div>");
        }

        sb.Append("</div><p class=\"muted\">");
        sb.Append(E("Wat zit er niet in? Namen, losse antwoorden of scores. Alleen de uitkomst die de leerling zelf zag."));
        sb.Append("</p>");

        sb.Append("<section class=\"sch-card\" data-sch-export-confirm><h2>");
        sb.Append(E("Voor je downloadt"));
        sb.Append("</h2><label class=\"sch-export-confirm\"><input type=\"checkbox\" data-sch-export-checkbox /> ");
        sb.Append(E("Ik bewaar dit bestand veilig en verwijder het als ik klaar ben."));
        sb.Append("</label></section>");

        sb.Append("<script src=\"/js/teacher-export.js\" defer></script>");
        return sb.ToString();
    }

    private static void AppendExportCard(
        StringBuilder sb,
        Guid classId,
        string file,
        string title,
        string kind,
        string hint)
    {
        var basePath = $"/leraar/klas/{classId:D}/{file}";
        sb.Append("<div class=\"sch-card sch-export-card\"><div class=\"sch-export-card__head\"><h3>");
        sb.Append(E(title));
        sb.Append("</h3><span class=\"sch-chip\">");
        sb.Append(E(kind));
        sb.Append("</span></div><p class=\"muted\">");
        sb.Append(E(hint));
        sb.Append("</p><a class=\"btn-compact btn-compact--gold is-disabled\" data-sch-export-link data-href=\"");
        sb.Append(E(basePath));
        sb.Append("\" href=\"#\">");
        sb.Append(E("Download"));
        sb.Append("</a></div>");
    }

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");
}
