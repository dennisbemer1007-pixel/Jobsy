using System.Globalization;
using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Gemeente;

public static class GemeenteVacaturesSsrHtml
{
    private static string E(string? s) => GemeentePortalSsrHelpers.E(s);

    public sealed record VacancyFormModel(
        Guid? Id,
        string Title,
        string Description,
        string Kind,
        string Sector,
        string Place,
        string HoursPerWeek,
        string StartDate,
        bool SuitableFor65Plus,
        bool RecruitsAbroad);

    public static string ListPage(
        MunicipalityVacancyListDto data,
        bool showForm,
        VacancyFormModel? form,
        string antiforgeryField,
        string? formError,
        CultureState culture)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"gm-title-row\"><h1>");
        sb.Append(E(culture["Gemeente.VacaturesTitle"]));
        sb.Append("</h1></div><p class=\"gm-sub\">");
        sb.Append(E(culture["Gemeente.VacaturesLead"]));
        sb.Append("</p><p class=\"sch-page-meta\">");
        sb.Append(E(data.MunicipalityName));
        sb.Append("</p>");

        sb.Append("<div class=\"gm-kpis\">");
        var s = data.Summary;
        AppendKpi(sb, "Totaal", s.Total);
        AppendKpi(sb, "Open", s.Open);
        AppendKpi(sb, "Gesloten", s.Closed);
        AppendKpi(sb, "Sollicitaties", s.Applications, $"{s.Impressions} impressies");
        sb.Append("</div>");

        sb.Append("<div class=\"gm-actions\" style=\"margin-bottom:16px\"><a class=\"gm-btn\" href=\"/gemeente/vacatures?nieuw=1\">Nieuwe vacature</a></div>");

        if (!string.IsNullOrWhiteSpace(formError))
        {
            sb.Append("<p class=\"state-message error\">");
            sb.Append(E(formError));
            sb.Append("</p>");
        }

        if (showForm && form is not null)
        {
            AppendForm(sb, form, antiforgeryField);
        }

        foreach (var vac in data.Vacancies)
        {
            sb.Append("<article class=\"gm-vac\"><div class=\"ph\"><span>");
            sb.Append(E(vac.KindLabel));
            sb.Append("</span></div><div><span class=\"kind\">");
            sb.Append(E(vac.KindLabel));
            sb.Append("</span><h3>");
            sb.Append(E(vac.Title));
            sb.Append("</h3><p class=\"meta\">");
            sb.Append(E(vac.SectorLabel));
            sb.Append(" · ");
            sb.Append(E(vac.Place));
            sb.Append(" · ");
            sb.Append(E(vac.HoursLabel));
            sb.Append("</p><p class=\"meta\">Status: ");
            sb.Append(E(vac.StatusLabel));
            if (vac.IsDraft)
            {
                sb.Append(" · <a href=\"/gemeente/vacatures?bewerk=");
                sb.Append(vac.Id.ToString("D"));
                sb.Append("\">Bewerken</a>");
            }

            sb.Append("</p></div><div class=\"stats\"><div><p class=\"v\">");
            sb.Append(vac.Impressions.ToString(CultureInfo.InvariantCulture));
            sb.Append("</p><p class=\"l\">Impressies</p></div><div><p class=\"v\">");
            sb.Append(vac.Applications.ToString(CultureInfo.InvariantCulture));
            sb.Append("</p><p class=\"l\">Sollicitaties</p></div></div></article>");
        }

        if (data.Vacancies.Count == 0)
        {
            sb.Append("<p class=\"gm-note\">Nog geen vacatures. Maak een concept aan om te beginnen.</p>");
        }

        return sb.ToString();
    }

    private static void AppendKpi(StringBuilder sb, string label, int value, string? detail = null)
    {
        sb.Append("<article class=\"gm-kpi\"><p class=\"l\">");
        sb.Append(E(label));
        sb.Append("</p><p class=\"v\">");
        sb.Append(value.ToString(CultureInfo.InvariantCulture));
        if (!string.IsNullOrWhiteSpace(detail))
        {
            sb.Append(" <small>");
            sb.Append(E(detail));
            sb.Append("</small>");
        }

        sb.Append("</p></article>");
    }

    private static void AppendForm(StringBuilder sb, VacancyFormModel form, string antiforgeryField)
    {
        sb.Append("<article class=\"gm-card gm-section\"><h2>");
        sb.Append(form.Id is null ? "Nieuwe vacature" : "Vacature bewerken");
        sb.Append("</h2><form class=\"gm-form\" method=\"post\" action=\"/gemeente/vacatures\">");
        sb.Append(antiforgeryField);
        if (form.Id is Guid id)
        {
            sb.Append("<input type=\"hidden\" name=\"id\" value=\"");
            sb.Append(id.ToString("D"));
            sb.Append("\" />");
        }

        sb.Append("<label class=\"full\">Titel<input type=\"text\" name=\"title\" required maxlength=\"200\" value=\"");
        sb.Append(E(form.Title));
        sb.Append("\" /></label>");
        sb.Append("<label class=\"full\">Omschrijving<textarea name=\"description\" required maxlength=\"8000\">");
        sb.Append(E(form.Description));
        sb.Append("</textarea></label>");
        sb.Append("<label>Soort<select name=\"kind\"><option value=\"regulier\"");
        if (string.Equals(form.Kind, "regulier", StringComparison.OrdinalIgnoreCase))
        {
            sb.Append(" selected");
        }

        sb.Append(">Reguliere vacature</option><option value=\"stage\"");
        if (string.Equals(form.Kind, "stage", StringComparison.OrdinalIgnoreCase))
        {
            sb.Append(" selected");
        }

        sb.Append(">Stage</option><option value=\"vrijwilligerswerk\"");
        if (string.Equals(form.Kind, "vrijwilligerswerk", StringComparison.OrdinalIgnoreCase))
        {
            sb.Append(" selected");
        }

        sb.Append(">Vrijwilligerswerk</option></select></label>");
        sb.Append("<label>Sector<input type=\"text\" name=\"sector\" value=\"");
        sb.Append(E(form.Sector));
        sb.Append("\" placeholder=\"Bijv. Zorg\" /></label>");
        sb.Append("<label>Plaats<input type=\"text\" name=\"place\" required value=\"");
        sb.Append(E(form.Place));
        sb.Append("\" /></label>");
        sb.Append("<label>Uren per week<input type=\"number\" name=\"hoursPerWeek\" min=\"0\" step=\"0.5\" value=\"");
        sb.Append(E(form.HoursPerWeek));
        sb.Append("\" /></label>");
        sb.Append("<label>Startdatum<input type=\"date\" name=\"startDate\" value=\"");
        sb.Append(E(form.StartDate));
        sb.Append("\" /></label>");
        sb.Append("<label class=\"gm-check full\"><input type=\"checkbox\" name=\"suitableFor65Plus\" value=\"true\"");
        if (form.SuitableFor65Plus)
        {
            sb.Append(" checked");
        }

        sb.Append(" /> Geschikt voor 65+</label>");
        sb.Append("<label class=\"gm-check full\"><input type=\"checkbox\" name=\"recruitsAbroad\" value=\"true\"");
        if (form.RecruitsAbroad)
        {
            sb.Append(" checked");
        }

        sb.Append(" /> Werven ook in het buitenland</label>");
        sb.Append("<div class=\"gm-actions full\">");
        sb.Append("<button type=\"submit\" name=\"publish\" value=\"false\" class=\"gm-btn ghost\">Concept opslaan</button>");
        sb.Append("<button type=\"submit\" name=\"publish\" value=\"true\" class=\"gm-btn\">Publiceren</button>");
        sb.Append("<a class=\"gm-btn ghost\" href=\"/gemeente/vacatures\">Annuleren</a>");
        sb.Append("</div></form></article>");
    }

    public static bool TryParseForm(IFormCollection form, out VacancyFormModel model, out MunicipalityVacancyDraftRequest apiRequest)
    {
        Guid? id = Guid.TryParse(form["id"], out var parsed) ? parsed : null;
        var title = form["title"].ToString().Trim();
        var description = form["description"].ToString().Trim();
        var kind = form["kind"].ToString().Trim();
        var sector = form["sector"].ToString().Trim();
        var place = form["place"].ToString().Trim();
        var hoursRaw = form["hoursPerWeek"].ToString();
        decimal? hours = decimal.TryParse(hoursRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out var h) ? h : null;
        DateOnly? start = DateOnly.TryParse(form["startDate"], out var sd) ? sd : null;
        var suitable65 = form["suitableFor65Plus"].Count > 0;
        var abroad = form["recruitsAbroad"].Count > 0;
        var publish = string.Equals(form["publish"], "true", StringComparison.OrdinalIgnoreCase);

        model = new VacancyFormModel(id, title, description, kind, sector, place, hoursRaw, form["startDate"].ToString(), suitable65, abroad);
        apiRequest = new MunicipalityVacancyDraftRequest(
            id,
            title,
            description,
            kind,
            string.IsNullOrWhiteSpace(sector) ? null : sector,
            place,
            hours,
            start,
            suitable65,
            abroad,
            publish);
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description) || string.IsNullOrWhiteSpace(place))
        {
            return false;
        }

        return true;
    }
}
