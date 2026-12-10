using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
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
        AppendExportCard(sb, classId, "ouderstrookjes.pdf", "Ouderstrookjes", "PDF", "Leerlingcode en oudercode voor thuis.");
        AppendExportCard(sb, classId, "klasoverzicht.csv", "Klasoverzicht", "CSV", "Status, interesses en droombaan per code.");
        if (overview.GroupInsights.Visible)
        {
            AppendExportCard(sb, classId, "groepsbeeld.pdf", "Groepsbeeld", "PDF", "Anonieme totalen van de klas.");
            AppendExportCard(sb, classId, "alle-paspoorten.pdf", "Alle paspoorten", "PDF", "Eén bestand met alle afgeronde paspoorten van de klas.");
        }
        else
        {
            sb.Append("<div class=\"sch-card sch-export-card is-disabled\"><h3>");
            sb.Append(E("Groepsbeeld"));
            sb.Append("</h3><p class=\"muted\">");
            sb.Append(E($"Alleen als 5 of meer leerlingen klaar zijn. Nu: {overview.GroupInsights.CompletedCount}."));
            sb.Append("</p></div>");
        }

        sb.Append("</div>");

        AppendPreviewSection(sb, overview);
        AppendPerPupilSection(sb, classId, overview);

        sb.Append("<p class=\"muted\">");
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

    private static void AppendPreviewSection(StringBuilder sb, TeacherClassOverviewDto overview)
    {
        sb.Append("<section class=\"sch-export-stack\"><h2 class=\"sch-export-section-title\">");
        sb.Append(E("Voorbeeld (uit jouw klas)"));
        sb.Append("</h2><div class=\"sch-card sch-export-preview\"><p class=\"muted\">");
        sb.Append(E("Klasoverzicht (eerste regels):"));
        sb.Append("</p><pre class=\"sch-export-preview__sample\">");
        foreach (var line in overview.ClassOverviewCsvPreview)
        {
            if (line != overview.ClassOverviewCsvPreview[0])
            {
                sb.Append('\n');
            }

            sb.Append(E(line));
        }

        sb.Append("</pre>");
        if (overview.GroupInsights.Visible)
        {
            var top = overview.GroupInsights.RiasecBars.Where(b => b.Count > 0).Take(3)
                .Select(b =>
                    $"{RiasecKidLabels.NlWord(b.Letter)} {b.Count.ToString(CultureInfo.InvariantCulture)}");
            sb.Append("<p class=\"muted\">");
            sb.Append(E("Groepsbeeld (top interesses):"));
            sb.Append("</p><p>");
            sb.Append(E(string.Join(" · ", top)));
            sb.Append("</p>");
        }

        sb.Append("</div></section>");
    }

    private static void AppendPerPupilSection(StringBuilder sb, Guid classId, TeacherClassOverviewDto overview)
    {
        var done = overview.CodesPreview
            .Where(c => c.Status == PupilCodeStatus.Completed)
            .OrderBy(c => c.Number)
            .ToList();
        sb.Append("<section class=\"sch-export-stack\"><h2 class=\"sch-export-section-title\">");
        sb.Append(E("Per leerling (paspoort)"));
        sb.Append("</h2>");
        if (done.Count == 0)
        {
            sb.Append("<p class=\"muted\">");
            sb.Append(E("Nog geen afgeronde paspoorten."));
            sb.Append("</p></section>");
            return;
        }

        sb.Append("<ul class=\"sch-export-pupil-list\">");
        foreach (var row in done)
        {
            var href = $"/leraar/klas/{classId:D}/code/{row.Id:D}/report.pdf";
            sb.Append("<li><span class=\"sch-chip\">");
            sb.Append(E(row.DisplayCode));
            sb.Append("</span> <a class=\"btn-compact is-disabled\" data-sch-export-link data-href=\"");
            sb.Append(E(href));
            sb.Append("\" href=\"#\">");
            sb.Append(E("Paspoort PDF"));
            sb.Append("</a></li>");
        }

        sb.Append("</ul></section>");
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
