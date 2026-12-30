using System.Globalization;
using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Gemeente;

public static class GemeenteDashboardSsrHtml
{
    private static string E(string? s) => GemeentePortalSsrHelpers.E(s);

    public sealed record DashboardFilters(
        string Audience,
        string RegioId,
        string SchoolId,
        string Kern,
        string Group,
        string Period,
        string PeriodFrom,
        string PeriodTo);

    public static DashboardFilters ParseFilters(IQueryCollection query)
    {
        var audience = query["audience"].ToString();
        if (string.IsNullOrWhiteSpace(audience))
        {
            audience = "samen";
        }

        return new DashboardFilters(
            audience,
            query["regioId"].ToString(),
            query["schoolId"].ToString(),
            query["kern"].ToString(),
            query["group"].ToString(),
            string.IsNullOrWhiteSpace(query["period"].ToString()) ? "dit-schooljaar" : query["period"].ToString(),
            query["periodFrom"].ToString(),
            query["periodTo"].ToString());
    }

    public static string Dashboard(
        MunicipalityDashboardDto dash,
        DashboardFilters filters,
        string antiforgeryField,
        CultureState culture)
    {
        var sb = new StringBuilder();
        sb.Append("<div class=\"gm-title-row\"><h1>");
        sb.Append(E(culture["Gemeente.DashboardTitle"]));
        sb.Append("</h1></div><p class=\"gm-sub\">");
        sb.Append(E(culture["Gemeente.DashboardLead"]));
        sb.Append("</p><p class=\"sch-page-meta\">");
        sb.Append(E(dash.MunicipalityName));
        sb.Append(" · ");
        sb.Append(E(dash.PeriodLabel));
        sb.Append("</p>");
        if (!string.IsNullOrWhiteSpace(dash.PupilPeriodScopeNote))
        {
            sb.Append("<p class=\"gm-note\">");
            sb.Append(E(dash.PupilPeriodScopeNote));
            sb.Append("</p>");
        }

        sb.Append("<div class=\"gm-privacy\"><div><b>Privacy</b> — ");
        sb.Append(E(culture["Gemeente.Footer.Aggregates"]));
        sb.Append(" Leerling- en werkzoekergegevens worden nooit op naam getoond.</div></div>");

        AppendFilters(sb, dash, filters, antiforgeryField);

        AppendKpis(sb, dash, filters.Audience);

        AppendSchoolsSection(sb, dash);

        if (dash.ShowPupilSections)
        {
            AppendPupilSections(sb, dash);
        }

        if (dash.ShowJobSeekerSections)
        {
            AppendJobSeekerSections(sb, dash);
        }

        return sb.ToString();
    }

    private static void AppendFilters(
        StringBuilder sb,
        MunicipalityDashboardDto dash,
        DashboardFilters filters,
        string antiforgeryField)
    {
        sb.Append("<form class=\"gm-filters\" method=\"post\" action=\"/gemeente/filters\">");
        sb.Append(antiforgeryField);
        sb.Append("<fieldset class=\"gm-fieldset full\" style=\"border:0;padding:0;margin:0;background:transparent\"><legend class=\"visually-hidden\">Filters</legend>");

        sb.Append("<span class=\"gm-filter-label\">Doelgroep</span><div class=\"gm-seg\" role=\"radiogroup\" aria-label=\"Doelgroep\">");
        AppendAudienceRadio(sb, "samen", "Samen", filters.Audience);
        AppendAudienceRadio(sb, "leerlingen", "Leerlingen", filters.Audience);
        AppendAudienceRadio(sb, "werkzoekenden", "Werkzoekenden", filters.Audience);
        sb.Append("</div>");

        AppendSelect(sb, "regioId", "Regio", dash.Filters.Regions, filters.RegioId);
        AppendSelect(sb, "schoolId", "School", dash.Filters.Schools, filters.SchoolId);
        AppendSelect(sb, "kern", "Kern", dash.Filters.Kernen, filters.Kern);
        AppendSelect(sb, "group", "Groep of leerjaar", dash.Filters.Groups, filters.Group);
        AppendSelect(sb, "period", "Periode", dash.Filters.Periods, filters.Period);
        sb.Append("<label>Van<input type=\"date\" name=\"periodFrom\" value=\"");
        sb.Append(E(filters.PeriodFrom));
        sb.Append("\" /></label><label>Tot<input type=\"date\" name=\"periodTo\" value=\"");
        sb.Append(E(filters.PeriodTo));
        sb.Append("\" /></label>");

        sb.Append("<button type=\"submit\" class=\"gm-btn\">Toepassen</button>");
        sb.Append("</fieldset></form>");
    }

    private static void AppendAudienceRadio(StringBuilder sb, string value, string label, string selected)
    {
        var on = string.Equals(selected, value, StringComparison.OrdinalIgnoreCase)
                 || (value == "samen" && string.IsNullOrWhiteSpace(selected));
        sb.Append("<label class=\"gm-seg-item\"><input type=\"radio\" name=\"audience\" value=\"");
        sb.Append(E(value));
        sb.Append('"');
        if (on)
        {
            sb.Append(" checked");
        }

        sb.Append(" /><span");
        if (on)
        {
            sb.Append(" class=\"on\"");
        }

        sb.Append('>');
        sb.Append(E(label));
        sb.Append("</span></label>");
    }

    private static void AppendSelect(
        StringBuilder sb,
        string name,
        string label,
        IReadOnlyList<MunicipalityOptionDto> options,
        string selectedValue)
    {
        sb.Append("<label>");
        sb.Append(E(label));
        sb.Append("<select name=\"");
        sb.Append(E(name));
        sb.Append("\">");
        foreach (var opt in options)
        {
            sb.Append("<option value=\"");
            sb.Append(E(opt.Value));
            sb.Append('"');
            if (string.Equals(opt.Value, selectedValue, StringComparison.Ordinal))
            {
                sb.Append(" selected");
            }

            sb.Append('>');
            sb.Append(E(opt.Label));
            sb.Append("</option>");
        }

        sb.Append("</select></label>");
    }

    private static void AppendKpis(StringBuilder sb, MunicipalityDashboardDto dash, string audience)
    {
        var k = dash.Kpis;
        sb.Append("<div class=\"gm-kpis\">");
        AppendKpi(sb, "Scholen met deelnemers", k.ParticipatingSchools.ToString(CultureInfo.InvariantCulture), $"van {k.LinkedSchools} gekoppeld");
        if (IsPupilAudience(audience) || string.Equals(audience, "samen", StringComparison.OrdinalIgnoreCase))
        {
            AppendKpi(sb, "Leerlingen afgerond", k.PupilsCompleted.ToString(CultureInfo.InvariantCulture),
                $"van {k.PupilsTotal} ingeschreven");
        }

        if (IsJobSeekerAudience(audience) || string.Equals(audience, "samen", StringComparison.OrdinalIgnoreCase))
        {
            AppendKpi(sb, "Werkzoekenden afgerond", k.JobSeekersCompleted.ToString(CultureInfo.InvariantCulture), null);
            AppendKpi(sb, "Sollicitaties", k.ApplicationsInMunicipality.ToString(CultureInfo.InvariantCulture),
                $"{k.HiredInMunicipality} aangenomen");
        }

        sb.Append("</div>");
    }

    private static void AppendKpi(StringBuilder sb, string label, string value, string? detail)
    {
        sb.Append("<article class=\"gm-kpi\"><p class=\"l\">");
        sb.Append(E(label));
        sb.Append("</p><p class=\"v\">");
        sb.Append(E(value));
        if (!string.IsNullOrWhiteSpace(detail))
        {
            sb.Append(" <small>");
            sb.Append(E(detail));
            sb.Append("</small>");
        }

        sb.Append("</p></article>");
    }

    private static bool IsPupilAudience(string audience)
        => string.Equals(audience, "leerlingen", StringComparison.OrdinalIgnoreCase)
           || string.Equals(audience, "pupils", StringComparison.OrdinalIgnoreCase);

    private static bool IsJobSeekerAudience(string audience)
        => string.Equals(audience, "werkzoekenden", StringComparison.OrdinalIgnoreCase)
           || string.Equals(audience, "jobseekers", StringComparison.OrdinalIgnoreCase);

    private static void AppendSchoolsSection(StringBuilder sb, MunicipalityDashboardDto dash)
    {
        sb.Append("<section class=\"gm-section\"><h2>Scholen</h2><p class=\"gm-lead\">Deelneming en voortgang per school (geaggregeerd).</p>");
        sb.Append("<article class=\"gm-card\"><table class=\"gm-table\"><thead><tr><th>School</th><th>Kern</th><th>Groep</th><th class=\"num\">Afgerond</th><th>Status</th></tr></thead><tbody>");
        if (dash.Schools.Count == 0)
        {
            sb.Append("<tr><td colspan=\"5\" class=\"gm-muted-cell\">Nog geen scholen gekoppeld.</td></tr>");
        }
        else
        {
            foreach (var row in dash.Schools)
            {
                var completed = row.Completed is int c && row.Total is int t ? $"{c} / {t}" : "—";
                var pill = GemeentePortalSsrHelpers.SchoolStatusPill(row.Status);
                sb.Append("<tr><td data-label=\"School\">");
                sb.Append(E(row.SchoolName));
                sb.Append("</td><td data-label=\"Kern\">");
                sb.Append(E(row.Kern));
                sb.Append("</td><td data-label=\"Groep\">");
                sb.Append(E(row.GroupLabel));
                sb.Append("</td><td class=\"num\" data-label=\"Afgerond\">");
                sb.Append(E(completed));
                sb.Append("</td><td data-label=\"Status\"><span class=\"gm-pill ");
                sb.Append(pill);
                sb.Append("\">");
                sb.Append(E(GemeentePortalSsrHelpers.SchoolStatusLabel(row.Status)));
                sb.Append("</span></td></tr>");
            }
        }

        sb.Append("</tbody></table></article></section>");
    }

    private static void AppendPupilSections(StringBuilder sb, MunicipalityDashboardDto dash)
    {
        sb.Append("<section class=\"gm-section\"><h2>Leerlingen</h2><p class=\"gm-lead\">Trends uit de Lobsy-test op basisscholen.</p><div class=\"gm-grid2\">");

        sb.Append("<article class=\"gm-card\"><h3>Bereik per kern</h3><p class=\"gm-sub\">Afgeronde tests per kern (waar scholen akkoord gaven).</p>");
        if (dash.ReachByKern.Count == 0)
        {
            sb.Append("<p class=\"gm-note\">Nog onvoldoende gegevens.</p>");
        }
        else
        {
            GemeentePortalSsrHelpers.AppendBarList(sb, dash.ReachByKern, "gm-kern", wideCount: true);
        }

        sb.Append("</article>");

        sb.Append("<article class=\"gm-card\"><h3>Tests per maand</h3><p class=\"gm-sub\">Aantal afgeronde tests in dit schooljaar.</p>");
        AppendTrend(sb, dash.TestsPerMonth);
        sb.Append("</article>");

        sb.Append("<article class=\"gm-card\"><h3>Populaire droombanen</h3>");
        GemeentePortalSsrHelpers.AppendBarList(sb, dash.TopDreamJobs);
        sb.Append("</article>");

        sb.Append("<article class=\"gm-card\"><h3>Zeldzame droombanen</h3><p class=\"gm-sub\">Weinig gekozen, maar wel gemeten.</p>");
        GemeentePortalSsrHelpers.AppendBarList(sb, dash.RareDreamJobs);
        sb.Append("</article>");

        sb.Append("<article class=\"gm-card gm-span2\"><h3>Droombanen vs. vacatures</h3>");
        if (!string.IsNullOrWhiteSpace(dash.SectorCompareNote))
        {
            sb.Append("<p class=\"gm-tip\">");
            sb.Append(E(dash.SectorCompareNote));
            sb.Append("</p>");
        }

        AppendSectorCompare(sb, dash.DreamJobsVsVacancies);
        sb.Append("</article>");

        sb.Append("<article class=\"gm-card\"><h3>Sterke competenties (leerlingen)</h3>");
        GemeentePortalSsrHelpers.AppendBarList(sb, dash.StrongPupilCompetencies);
        sb.Append("</article>");

        sb.Append("<article class=\"gm-card\"><h3>Verbeterpunten (leerlingen)</h3>");
        GemeentePortalSsrHelpers.AppendBarList(sb, dash.WeakPupilCompetencies);
        sb.Append("</article>");

        sb.Append("<article class=\"gm-card\"><h3>Populaire vakken</h3>");
        GemeentePortalSsrHelpers.AppendBarList(sb, dash.PopularSubjects);
        sb.Append("</article>");

        sb.Append("<article class=\"gm-card\"><h3>Minder populaire vakken</h3>");
        GemeentePortalSsrHelpers.AppendBarList(sb, dash.UnpopularSubjects);
        sb.Append("</article>");

        sb.Append("</div></section>");
    }

    private static void AppendJobSeekerSections(StringBuilder sb, MunicipalityDashboardDto dash)
    {
        sb.Append("<section class=\"gm-section\"><h2>Werkzoekenden</h2><p class=\"gm-lead\">Activiteit van volwassen kandidaten in uw regio.</p><div class=\"gm-grid2\">");

        if (dash.JobSeekerFunnel is { } funnel)
        {
            sb.Append("<article class=\"gm-card gm-span2\"><h3>Funnel</h3><div class=\"gm-flow\">");
            AppendFlowStep(sb, funnel.Started, "Gestart");
            AppendFlowStep(sb, funnel.Completed, "Afgerond");
            AppendFlowStep(sb, funnel.Applied, "Gesolliciteerd");
            AppendFlowStep(sb, funnel.Hired, "Aangenomen");
            sb.Append("</div></article>");
        }

        if (dash.CandidateCompetencies is { } comp)
        {
            sb.Append("<article class=\"gm-card\"><h3>Sterk in paspoort</h3>");
            GemeentePortalSsrHelpers.AppendBarList(sb, comp.OftenStrong);
            sb.Append("</article><article class=\"gm-card\"><h3>Minder vaak sterk</h3>");
            GemeentePortalSsrHelpers.AppendBarList(sb, comp.LessOftenStrong);
            sb.Append("</article>");
        }

        sb.Append("<article class=\"gm-card\"><h3>Sollicitaties per sector</h3>");
        GemeentePortalSsrHelpers.AppendBarList(sb, dash.ApplicationsBySector);
        sb.Append("</article>");

        sb.Append("<article class=\"gm-card\"><h3>Vacatures vs. sollicitaties</h3>");
        if (!string.IsNullOrWhiteSpace(dash.SectorTableNote))
        {
            sb.Append("<p class=\"gm-tip\">");
            sb.Append(E(dash.SectorTableNote));
            sb.Append("</p>");
        }

        sb.Append("<table class=\"gm-table\"><thead><tr><th>Sector</th><th class=\"num\">Vacatures</th><th class=\"num\">Sollicitaties</th><th class=\"num\">Per vacature</th></tr></thead><tbody>");
        if (dash.SectorVacancyTable.Count == 0)
        {
            sb.Append("<tr><td colspan=\"4\" class=\"gm-muted-cell\">Geen gegevens.</td></tr>");
        }
        else
        {
            foreach (var row in dash.SectorVacancyTable)
            {
                sb.Append("<tr><td data-label=\"Sector\">");
                sb.Append(E(row.Sector));
                sb.Append("</td><td class=\"num\" data-label=\"Vacatures\">");
                sb.Append(row.Vacancies.ToString(CultureInfo.InvariantCulture));
                sb.Append("</td><td class=\"num\" data-label=\"Sollicitaties\">");
                sb.Append(row.Applications.ToString(CultureInfo.InvariantCulture));
                sb.Append("</td><td class=\"num\" data-label=\"Per vacature\">");
                sb.Append(row.PerVacancy.ToString("0.0", CultureInfo.InvariantCulture));
                sb.Append("</td></tr>");
            }
        }

        sb.Append("</tbody></table></article>");

        sb.Append("<article class=\"gm-card gm-span2\"><h3>Talent uit het buitenland</h3><p class=\"gm-sub\">");
        sb.Append(E(dash.AbroadTalentFootnote));
        sb.Append("</p><table class=\"gm-table\"><thead><tr><th>Beroep</th><th class=\"num\">Leerling-interesse</th><th class=\"num\">Passende werkzoekenden</th></tr></thead><tbody>");
        if (dash.AbroadTalentRows.Count == 0)
        {
            sb.Append("<tr><td colspan=\"3\" class=\"gm-muted-cell\">Geen rijen om te tonen.</td></tr>");
        }
        else
        {
            foreach (var row in dash.AbroadTalentRows)
            {
                sb.Append("<tr><td data-label=\"Beroep\">");
                sb.Append(E(row.Occupation));
                sb.Append("</td><td class=\"num\" data-label=\"Leerling-interesse\">");
                sb.Append(FormatNullable(row.PupilInterest));
                sb.Append("</td><td class=\"num\" data-label=\"Passende werkzoekenden\">");
                sb.Append(FormatNullable(row.MatchingJobSeekers));
                sb.Append("</td></tr>");
            }
        }

        sb.Append("</tbody></table></article></div></section>");
    }

    private static string FormatNullable(int? value)
        => value is int v ? v.ToString(CultureInfo.InvariantCulture) : "—";

    private static void AppendFlowStep(StringBuilder sb, int value, string label)
    {
        sb.Append("<div><p class=\"v\">");
        sb.Append(value.ToString(CultureInfo.InvariantCulture));
        sb.Append("</p><p class=\"l\">");
        sb.Append(E(label));
        sb.Append("</p></div>");
    }

    private static void AppendTrend(StringBuilder sb, IReadOnlyList<MunicipalityMonthCountDto> months)
    {
        if (months.Count == 0)
        {
            sb.Append("<p class=\"gm-note\">Nog onvoldoende gegevens.</p>");
            return;
        }

        var max = months.Max(m => m.Count);
        sb.Append("<div class=\"gm-trend\">");
        foreach (var m in months)
        {
            var h = max <= 0 ? 4 : (int)Math.Round(100.0 * m.Count / max);
            if (h < 8 && m.Count > 0)
            {
                h = 8;
            }

            sb.Append("<div><b>");
            sb.Append(m.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append("</b><i style=\"height:");
            sb.Append(h.ToString(CultureInfo.InvariantCulture));
            sb.Append("%\"></i>");
            sb.Append(E(m.MonthLabel));
            sb.Append("</div>");
        }

        sb.Append("</div>");
    }

    private static void AppendSectorCompare(StringBuilder sb, IReadOnlyList<MunicipalitySectorCompareDto> rows)
    {
        if (rows.Count == 0)
        {
            sb.Append("<p class=\"gm-note\">Nog onvoldoende gegevens.</p>");
            return;
        }

        var maxInterest = rows.Max(r => r.PupilInterest);
        var maxVac = rows.Max(r => r.Vacancies);
        sb.Append("<div class=\"gm-legend\"><span><i style=\"background:var(--gm-bar)\"></i>Leerling-interesse</span><span><i style=\"background:var(--gm-bar2)\"></i>Vacatures</span></div><div class=\"gm-cmp\">");
        foreach (var row in rows)
        {
            var iPct = maxInterest <= 0 ? 0 : (int)Math.Round(100.0 * row.PupilInterest / maxInterest);
            var vPct = maxVac <= 0 ? 0 : (int)Math.Round(100.0 * row.Vacancies / maxVac);
            sb.Append("<div class=\"row\"><span>");
            sb.Append(E(row.Sector));
            sb.Append("</span><div class=\"pair\"><div><span class=\"gm-track\"><span class=\"gm-fill\" style=\"width:");
            sb.Append(iPct.ToString(CultureInfo.InvariantCulture));
            sb.Append("%\"></span></span><span class=\"v\">");
            sb.Append(row.PupilInterest.ToString(CultureInfo.InvariantCulture));
            sb.Append(" leerlingen</span></div><div><span class=\"gm-track\"><span class=\"gm-fill alt\" style=\"width:");
            sb.Append(vPct.ToString(CultureInfo.InvariantCulture));
            sb.Append("%\"></span></span><span class=\"v\">");
            sb.Append(row.Vacancies.ToString(CultureInfo.InvariantCulture));
            sb.Append(" vacatures</span></div></div></div>");
        }

        sb.Append("</div>");
    }

}
