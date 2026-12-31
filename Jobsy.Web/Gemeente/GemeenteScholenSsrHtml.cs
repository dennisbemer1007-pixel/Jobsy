using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using static Jobsy.Web.Gemeente.GemeenteHtml;

namespace Jobsy.Web.Gemeente;

/// <summary>Scholen beheren: linked schools, invitations, director changes and adding or linking a school by BRIN.</summary>
public static class GemeenteScholenPage
{
    public sealed record AddForm(
        string Brin,
        string Name,
        string RegionId,
        string Place,
        string DirectorName,
        string DirectorEmail,
        string? Error = null,
        MunicipalityBrinCheckDto? Check = null)
    {
        public static readonly AddForm Empty = new(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
    }

    public sealed record DirectorForm(Guid SchoolId, string Name, string Email, string? Error = null);

    public static string Render(
        MunicipalitySchoolsPageDto page,
        string antiforgeryField,
        GemeenteFlash? flash,
        AddForm? add = null,
        Guid? editDirector = null,
        Guid? confirmUnlink = null,
        DirectorForm? director = null)
    {
        add ??= AddForm.Empty;
        var sb = new StringBuilder(16_000);
        sb.Append("<header class=\"v2-header\"><div><div class=\"v2-title-row\"><h1>Scholen beheren</h1></div>")
            .Append("<p class=\"v2-subtitle\">Koppel scholen aan de regio, stuur uitnodigingen en zie welke scholen cijfers delen.</p></div></header>");
        if (flash is not null)
        {
            sb.Append(flash.Html());
        }

        sb.Append("<section class=\"v2-card\">");
        CardHead(
            sb,
            $"Gekoppelde scholen ({page.Schools.Count})",
            $"{page.Sharing} {(page.Sharing == 1 ? "school deelt" : "scholen delen")} totalen · {page.NoChoice} {(page.NoChoice == 1 ? "school heeft" : "scholen hebben")} nog geen keuze gemaakt · {page.OpenInvites} {(page.OpenInvites == 1 ? "uitnodiging staat" : "uitnodigingen staan")} open.");
        if (page.Schools.Count == 0)
        {
            Empty(sb, "Er zijn nog geen scholen gekoppeld. Voeg hieronder de eerste school toe.");
        }
        else
        {
            sb.Append("<div class=\"v2-table-wrap\"><table class=\"v2-table v2-table--mobile-cards\"><thead><tr><th scope=\"col\">School</th><th scope=\"col\">Regio · Kern</th><th scope=\"col\">Directeur</th><th scope=\"col\">Status</th><th scope=\"col\">Acties</th></tr></thead><tbody>");
            foreach (var s in page.Schools)
            {
                sb.Append("<tr id=\"school-").Append(s.SchoolId).Append("\"><td class=\"m-full\">").Append(E(s.Name));
                if (!string.IsNullOrWhiteSpace(s.BrinCode))
                {
                    sb.Append(" <span style=\"color:var(--v2-muted);font-weight:400;\">(BRIN ").Append(E(s.BrinCode)).Append(")</span>");
                }

                sb.Append("</td><td class=\"m-sub\">").Append(E(s.RegionKern)).Append("</td><td class=\"m-hide\">").Append(E(s.DirectorName ?? "–")).Append("</td><td>")
                    .Append(Pill(s.StatusLabel, s.StatusTone)).Append("</td><td class=\"m-actions\"><span class=\"v2-vac-actions\">");
                if (s.InviteOpen && s.CanManageDirector)
                {
                    sb.Append("<form class=\"v2-inline-form\" method=\"post\" action=\"").Append(GemeenteRoutes.ScholenHref).Append('/').Append(s.SchoolId).Append("/uitnodiging\">")
                        .Append(antiforgeryField).Append("<button type=\"submit\" class=\"v2-more-link\">Opnieuw uitnodigen</button></form>");
                }

                if (s.CanManageDirector)
                {
                    sb.Append("<a class=\"v2-more-link\" href=\"").Append(GemeenteRoutes.ScholenHref).Append("?directeur=").Append(s.SchoolId).Append("#school-").Append(s.SchoolId)
                        .Append("\">Directeur wijzigen</a>");
                }

                sb.Append("<a class=\"v2-chip-clear\" href=\"").Append(GemeenteRoutes.ScholenHref).Append("?ontkoppel=").Append(s.SchoolId)
                    .Append("#school-").Append(s.SchoolId).Append("\">Ontkoppelen</a></span></td></tr>");

                if (s.CanManageDirector && (editDirector == s.SchoolId || director?.SchoolId == s.SchoolId))
                {
                    var name = director?.Name ?? s.DirectorName ?? string.Empty;
                    var email = director?.Email ?? s.DirectorEmail ?? string.Empty;
                    sb.Append("<tr><td colspan=\"5\"><form class=\"v2-inline-edit\" method=\"post\" action=\"").Append(GemeenteRoutes.ScholenHref).Append('/').Append(s.SchoolId)
                        .Append("/directeur\">").Append(antiforgeryField).Append("<p style=\"margin:0 0 8px;font-weight:700;color:var(--v2-navy);\">Nieuwe directeur of schoolbeheerder voor ")
                        .Append(E(s.Name)).Append("</p>");
                    if (director?.Error is { } err)
                    {
                        sb.Append("<div class=\"v2-error-box\" role=\"alert\">").Append(E(err)).Append("</div>");
                    }

                    sb.Append("<div class=\"v2-form-grid\">");
                    Field(sb, "dir-naam-" + s.SchoolId, "naam", "Naam", name, "text", "name");
                    Field(sb, "dir-email-" + s.SchoolId, "email", "E-mailadres", email, "email", "email");
                    sb.Append("</div><p class=\"v2-field-hint\">Het e-mailadres moet bij de school horen. De nieuwe directeur krijgt een uitnodiging en beslist zelf over het delen van cijfers.</p><div class=\"v2-form-actions\"><button type=\"submit\" class=\"v2-btn-primary\">Uitnodiging versturen</button><a class=\"v2-btn-soft\" href=\"")
                        .Append(GemeenteRoutes.ScholenHref).Append("\">Annuleren</a></div></form></td></tr>");
                }

                if (confirmUnlink == s.SchoolId)
                {
                    sb.Append("<tr><td colspan=\"5\"><form class=\"v2-inline-edit\" method=\"post\" action=\"").Append(GemeenteRoutes.ScholenHref).Append('/').Append(s.SchoolId)
                        .Append("/ontkoppelen\">").Append(antiforgeryField).Append("<p style=\"margin:0 0 6px;font-weight:700;color:var(--v2-navy);\">")
                        .Append(E(s.Name)).Append(" ontkoppelen?</p><p class=\"v2-field-hint\">De school blijft gewoon in Lobsy. Alleen de koppeling met de gemeente verdwijnt, en de cijfers van deze school tellen niet meer mee.</p><div class=\"v2-form-actions\"><button type=\"submit\" class=\"v2-btn-primary\">Ja, ontkoppelen</button><a class=\"v2-btn-soft\" href=\"")
                        .Append(GemeenteRoutes.ScholenHref).Append("\">Annuleren</a></div></form></td></tr>");
                }
            }

            sb.Append("</tbody></table></div>");
        }

        sb.Append("</section>");

        sb.Append("<section class=\"v2-card\" id=\"school-toevoegen\">");
        CardHead(sb, "School toevoegen of koppelen", "We controleren eerst op BRIN-nummer. Bestaat de school al in Lobsy? Dan vraag je een koppeling aan in plaats van een nieuwe school.");
        if (add.Error is { } error)
        {
            sb.Append("<div class=\"v2-error-box\" role=\"alert\">").Append(E(error)).Append("</div>");
        }

        if (add.Check is { } check)
        {
            sb.Append(check.Valid && !check.LinkedElsewhere && !check.LinkedToThisMunicipality ? "<div class=\"v2-success-box\" role=\"status\">" : "<div class=\"v2-info-box\" role=\"status\" style=\"margin-bottom:14px;\">")
                .Append(E(check.Message)).Append("</div>");
        }

        sb.Append("<form method=\"post\" action=\"").Append(GemeenteRoutes.ScholenHref).Append("/toevoegen\">").Append(antiforgeryField).Append("<div class=\"v2-form-grid\">");
        Field(sb, "school-brin", "brin", "BRIN-nummer (4 tekens)", add.Brin, "text", "off", "maxlength=\"4\" pattern=\"[0-9]{2}[A-Za-z]{2}\" style=\"text-transform:uppercase;\"");
        Field(sb, "school-naam", "naam", "Naam van de school", add.Name, "text", "organization");
        sb.Append("<div class=\"v2-field\"><label for=\"school-regio\">Regio</label><select class=\"v2-select\" id=\"school-regio\" name=\"regio\">");
        foreach (var r in page.Regions)
        {
            sb.Append("<option value=\"").Append(E(r.Value)).Append('"').Append(r.Value == add.RegionId ? " selected" : string.Empty).Append('>').Append(E(r.Label)).Append("</option>");
        }

        sb.Append("</select></div>");
        Field(sb, "school-kern", "kern", "Kern / plaats", add.Place, "text", "address-level2");
        Field(sb, "school-dir", "directeur", "Naam directeur of schoolbeheerder", add.DirectorName, "text", "name");
        Field(sb, "school-email", "email", "E-mailadres directeur", add.DirectorEmail, "email", "email");
        sb.Append("<div class=\"v2-field v2-field--full\"><div class=\"v2-info-box\"><strong>Toestemming voor cijfers:</strong> De school beslist zelf of de gemeente de totalen van de school mag zien. De directeur krijgt die vraag na het inloggen.</div></div></div>");
        sb.Append("<div class=\"v2-form-actions\"><button type=\"submit\" class=\"v2-btn-primary\" name=\"actie\" value=\"versturen\">Uitnodiging versturen</button><button type=\"submit\" class=\"v2-btn-soft\" name=\"actie\" value=\"controleer\" formnovalidate>Controleer BRIN-nummer</button></div></form></section>");
        return sb.ToString();
    }

    internal static void Field(StringBuilder sb, string id, string name, string label, string value, string type, string autocomplete, string extra = "", string? error = null, bool full = false)
    {
        sb.Append("<div class=\"v2-field").Append(full ? " v2-field--full" : string.Empty).Append(error is null ? string.Empty : " has-error").Append("\"><label for=\"").Append(id).Append("\">")
            .Append(E(label)).Append("</label><input class=\"v2-input\" id=\"").Append(id).Append("\" name=\"").Append(name).Append("\" type=\"").Append(type)
            .Append("\" autocomplete=\"").Append(autocomplete).Append("\" value=\"").Append(E(value)).Append('"');
        if (extra.Length > 0)
        {
            sb.Append(' ').Append(extra);
        }

        if (error is not null)
        {
            sb.Append(" aria-invalid=\"true\" aria-describedby=\"").Append(id).Append("-err\"");
        }

        sb.Append(" />");
        if (error is not null)
        {
            sb.Append("<span class=\"v2-field-error\" id=\"").Append(id).Append("-err\">").Append(E(error)).Append("</span>");
        }

        sb.Append("</div>");
    }
}
