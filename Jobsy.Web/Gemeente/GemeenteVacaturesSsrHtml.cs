using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using static Jobsy.Web.Gemeente.GemeenteHtml;

namespace Jobsy.Web.Gemeente;

/// <summary>Vacatures van de gemeente: own vacancies (open, in controle, concept, gesloten) and the vacancy form.</summary>
public static class GemeenteVacaturesPage
{
    public sealed record FormState(MunicipalityVacancyFormDto Values, string? Error, IReadOnlyDictionary<string, string> FieldErrors, string? StatusKey);

    public static FormState NewForm(MunicipalityVacanciesPageDto page)
        => new(
            new MunicipalityVacancyFormDto(null, string.Empty, page.Kinds.Count > 0 ? page.Kinds[0].Value : string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty),
            null,
            new Dictionary<string, string>(),
            null);

    public static MunicipalityVacancySaveRequest ReadForm(IFormCollection form)
        => new(
            Guid.TryParse(form["id"], out var id) ? id : null,
            form["titel"].ToString().Trim(),
            form["soort"].ToString().Trim(),
            form["sector"].ToString().Trim(),
            form["plaats"].ToString().Trim(),
            form["loon"].ToString().Trim(),
            form["uren"].ToString().Trim(),
            form["open_tot"].ToString().Trim(),
            form["omschrijving"].ToString().Trim(),
            form["actie"].ToString() == "plaatsen");

    public static MunicipalityVacancyFormDto ToForm(MunicipalityVacancySaveRequest r)
        => new(r.Id, r.Title, r.Kind, r.Sector, r.Place, r.Wage, r.HoursPerWeek, r.OpenUntil, r.Description);

    public static string Render(MunicipalityVacanciesPageDto page, string antiforgeryField, GemeenteFlash? flash, FormState? form)
    {
        form ??= NewForm(page);
        var sb = new StringBuilder(16_000);
        sb.Append("<header class=\"v2-header\"><div><div class=\"v2-title-row\"><h1>Vacatures van de gemeente</h1></div>")
            .Append("<p class=\"v2-subtitle\">Plaats vacatures, stages of vrijwilligerswerk van de gemeente op de banenkaart.</p></div></header>");
        if (flash is not null)
        {
            sb.Append(flash.Html());
        }

        sb.Append("<div class=\"v2-privacy\">").Append(Icon("lock", 16)).Append("<div>");
        if (string.IsNullOrWhiteSpace(page.HrContactEmail))
        {
            sb.Append("Sollicitaties op vacatures van de gemeente worden behandeld via het werkgeversaccount van HR. In dit dashboard zie je alleen aantallen.");
        }
        else
        {
            sb.Append("Sollicitaties op vacatures van de gemeente worden behandeld via het werkgeversaccount van HR (<strong>").Append(E(page.HrContactEmail))
                .Append("</strong>). In dit dashboard zie je alleen aantallen.");
        }

        sb.Append("</div></div>");

        var s = page.Summary;
        sb.Append("<section class=\"v2-kpi-grid v2-kpi-grid--4\" aria-label=\"Kerncijfers vacatures\">");
        Kpi(sb, "Open vacatures", s.Open, $"{s.Drafts} {(s.Drafts == 1 ? "concept" : "concepten")} · {s.PendingApproval} {(s.PendingApproval == 1 ? "wacht" : "wachten")} op controle");
        Kpi(sb, "Keer geopend", s.TimesOpened, "op de banenkaart");
        Kpi(sb, "Sollicitaties", s.Applications, "op vacatures van de gemeente");
        Kpi(sb, "Vervuld (dit jaar)", s.FilledThisYear, "gemeld door HR in Lobsy");
        sb.Append("</section>");

        sb.Append("<section class=\"v2-card\">");
        CardHead(sb, "Overzicht vacatures", "Open, in controle, concepten en gesloten vacatures van de gemeente.");
        if (page.Vacancies.Count == 0)
        {
            Empty(sb, "Er staan nog geen vacatures van de gemeente op Lobsy. Plaats hieronder de eerste.");
        }
        else
        {
            sb.Append("<div class=\"v2-vac-list\">");
            foreach (var v in page.Vacancies)
            {
                sb.Append("<div class=\"v2-vac-item\" id=\"vacature-").Append(v.Id).Append("\"><div><p class=\"v2-vac-title\"><i class=\"v2-dot\" style=\"background:").Append(E(v.KindColor)).Append(";\"></i>")
                    .Append(E(v.Title)).Append(' ').Append(Pill(v.StatusLabel, v.StatusTone)).Append("</p><div class=\"v2-vac-meta\">").Append(E(v.Meta)).Append("</div></div><div class=\"v2-vac-right\">");
                if (v.StatusKey is "open" or "closed")
                {
                    sb.Append("<div class=\"v2-vac-stat\"><b>").Append(Fmt(v.TimesOpened)).Append("</b><span>keer geopend</span></div><div class=\"v2-vac-stat\"><b>")
                        .Append(Fmt(v.Applications)).Append("</b><span>sollicitaties</span></div>");
                }

                var edit = $"{GemeenteRoutes.VacaturesHref}?bewerk={v.Id}#vacature-formulier";
                switch (v.StatusKey)
                {
                    case "open":
                        sb.Append("<a class=\"v2-btn-ghost\" href=\"").Append(E(edit)).Append("\">Bewerken</a>");
                        PostButton(sb, antiforgeryField, $"{GemeenteRoutes.VacaturesHref}/{v.Id}/sluiten", "Sluiten", "v2-btn-ghost");
                        break;
                    case "pending":
                        sb.Append("<a class=\"v2-btn-ghost\" href=\"").Append(E(edit)).Append("\">Bewerken</a>");
                        break;
                    case "draft":
                        sb.Append("<a class=\"v2-btn-primary\" href=\"").Append(E(edit)).Append("\">Verder bewerken</a>");
                        break;
                    default:
                        PostButton(sb, antiforgeryField, $"{GemeenteRoutes.VacaturesHref}/{v.Id}/heropenen", "Heropenen", "v2-btn-ghost");
                        break;
                }

                sb.Append("</div></div>");
            }

            sb.Append("</div>");
        }

        sb.Append("</section>");

        AppendForm(sb, page, antiforgeryField, form);
        return sb.ToString();
    }

    private static void Kpi(StringBuilder sb, string label, int value, string foot)
        => sb.Append("<div class=\"v2-kpi\"><span class=\"v2-kpi__label\">").Append(E(label)).Append("</span><span class=\"v2-kpi__val\">").Append(Fmt(value))
            .Append("</span><span class=\"v2-kpi__foot\">").Append(E(foot)).Append("</span></div>");

    private static void PostButton(StringBuilder sb, string antiforgeryField, string action, string label, string cls)
        => sb.Append("<form class=\"v2-inline-form\" method=\"post\" action=\"").Append(E(action)).Append("\">").Append(antiforgeryField)
            .Append("<button type=\"submit\" class=\"").Append(cls).Append("\">").Append(E(label)).Append("</button></form>");

    private static void AppendForm(StringBuilder sb, MunicipalityVacanciesPageDto page, string antiforgeryField, FormState form)
    {
        var v = form.Values;
        var editing = v.Id is not null;
        var live = form.StatusKey is "open" or "pending";
        sb.Append("<section class=\"v2-card\" id=\"vacature-formulier\">");
        CardHead(
            sb,
            editing ? "Vacature bewerken" : "Nieuwe vacature plaatsen",
            "Vul loon, einddatum en werklocatie altijd eerlijk in. We gebruiken de werklocatie voor de pin op de banenkaart.");
        if (form.Error is { } error)
        {
            sb.Append("<div class=\"v2-error-box\" role=\"alert\">").Append(E(error)).Append("</div>");
        }

        string? Err(string key) => form.FieldErrors.TryGetValue(key, out var e) ? e : null;

        sb.Append("<form method=\"post\" action=\"").Append(GemeenteRoutes.VacaturesHref).Append("\" novalidate>").Append(antiforgeryField);
        if (v.Id is { } id)
        {
            sb.Append("<input type=\"hidden\" name=\"id\" value=\"").Append(id).Append("\" />");
        }

        sb.Append("<div class=\"v2-form-grid\">");
        GemeenteScholenPage.Field(sb, "vac-titel", "titel", "Functietitel *", v.Title, "text", "off", "maxlength=\"120\"", Err("title"));
        Select(sb, "vac-soort", "soort", "Soort vacature *", page.Kinds, v.Kind, Err("kind"), null);
        Select(sb, "vac-sector", "sector", "Sector *", page.Sectors, v.Sector, Err("sector"), "Kies een sector");
        GemeenteScholenPage.Field(sb, "vac-plaats", "plaats", "Plaats of werkadres (voor de banenkaart) *", v.Place, "text", "street-address", string.Empty, Err("place"));
        GemeenteScholenPage.Field(sb, "vac-loon", "loon", "Loon per uur of schaal *", v.Wage, "text", "off", "placeholder=\"€ 16,40 per uur (schaal 4)\"", Err("wage"));
        GemeenteScholenPage.Field(sb, "vac-uren", "uren", "Uren per week *", v.HoursPerWeek, "text", "off", "inputmode=\"numeric\" placeholder=\"32 of 32-36\"", Err("hours"));
        GemeenteScholenPage.Field(sb, "vac-open-tot", "open_tot", "Open tot *", v.OpenUntil, "text", "off", "inputmode=\"numeric\" placeholder=\"dd-mm-jjjj\"", Err("openUntil"));
        var descErr = Err("description");
        sb.Append("<div class=\"v2-field v2-field--full").Append(descErr is null ? string.Empty : " has-error")
            .Append("\"><label for=\"vac-omschrijving\">Korte omschrijving (B1-taal) *</label><textarea class=\"v2-textarea\" id=\"vac-omschrijving\" name=\"omschrijving\" maxlength=\"4000\"")
            .Append(descErr is null ? string.Empty : " aria-invalid=\"true\" aria-describedby=\"vac-omschrijving-err\"").Append('>').Append(E(v.Description)).Append("</textarea>");
        if (descErr is not null)
        {
            sb.Append("<span class=\"v2-field-error\" id=\"vac-omschrijving-err\">").Append(E(descErr)).Append("</span>");
        }

        sb.Append("</div></div><div class=\"v2-form-actions\">");
        if (live)
        {
            sb.Append("<button type=\"submit\" class=\"v2-btn-primary\" name=\"actie\" value=\"opslaan\">Wijzigingen opslaan</button>");
        }
        else
        {
            sb.Append("<button type=\"submit\" class=\"v2-btn-primary\" name=\"actie\" value=\"plaatsen\">Vacature plaatsen</button><button type=\"submit\" class=\"v2-btn-soft\" name=\"actie\" value=\"concept\">Opslaan als concept</button>");
        }

        if (editing)
        {
            sb.Append("<a class=\"v2-btn-ghost\" href=\"").Append(GemeenteRoutes.VacaturesHref).Append("\">Annuleren</a>");
        }

        sb.Append("</div></form></section>");
    }

    private static void Select(StringBuilder sb, string id, string name, string label, IReadOnlyList<MunicipalityOptionDto> options, string selected, string? error, string? placeholder)
    {
        sb.Append("<div class=\"v2-field").Append(error is null ? string.Empty : " has-error").Append("\"><label for=\"").Append(id).Append("\">").Append(E(label))
            .Append("</label><select class=\"v2-select\" id=\"").Append(id).Append("\" name=\"").Append(name).Append('"')
            .Append(error is null ? string.Empty : $" aria-invalid=\"true\" aria-describedby=\"{id}-err\"").Append('>');
        if (placeholder is not null)
        {
            sb.Append("<option value=\"\"").Append(string.IsNullOrEmpty(selected) ? " selected" : string.Empty).Append('>').Append(E(placeholder)).Append("</option>");
        }

        foreach (var o in options)
        {
            sb.Append("<option value=\"").Append(E(o.Value)).Append('"').Append(string.Equals(o.Value, selected, StringComparison.OrdinalIgnoreCase) ? " selected" : string.Empty)
                .Append('>').Append(E(o.Label)).Append("</option>");
        }

        sb.Append("</select>");
        if (error is not null)
        {
            sb.Append("<span class=\"v2-field-error\" id=\"").Append(id).Append("-err\">").Append(E(error)).Append("</span>");
        }

        sb.Append("</div>");
    }
}
