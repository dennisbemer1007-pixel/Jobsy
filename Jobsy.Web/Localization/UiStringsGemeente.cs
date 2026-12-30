namespace Jobsy.Web.Localization;

public static class UiStringsGemeente
{
    public static void MergeAll(
        Dictionary<string, string> nl,
        Dictionary<string, string> en,
        Dictionary<string, string> pl,
        Dictionary<string, string> ro,
        Dictionary<string, string> ar)
    {
        void Add(string key, string nlText, string enText)
        {
            nl[key] = nlText;
            en[key] = enText;
            pl[key] = enText;
            ro[key] = enText;
            ar[key] = enText;
        }

        Add("Gemeente.ProductLabel", "Lobsy voor gemeenten", "Lobsy for municipalities");
        Add("Gemeente.RoleChip", "Gemeente", "Municipality");
        Add("Gemeente.FeatureDisabled", "Gemeenten is nog niet ingeschakeld.", "Municipalities are not enabled yet.");
        Add("Gemeente.Nav.Group", "OVERZICHT", "OVERVIEW");
        Add("Gemeente.Nav.GroupOverview", "OVERZICHT", "OVERVIEW");
        Add("Gemeente.Nav.GroupSchools", "SCHOLEN", "SCHOOLS");
        Add("Gemeente.Nav.GroupWork", "WERK", "WORK");
        Add("Gemeente.Nav.Dashboard", "Dashboard", "Dashboard");
        Add("Gemeente.Nav.Scholen", "Scholen", "Schools");
        Add("Gemeente.Nav.Scholen.Short", "Scholen", "Schools");
        Add("Gemeente.ScholenTitle", "Scholen", "Schools");
        Add("Gemeente.ScholenIntro", "Beheer de scholen in de gemeente en zie hoe ze meedoen.", "Manage schools in your municipality and see how they participate.");
        Add("Gemeente.Nav.Dashboard.Short", "Dashboard", "Dashboard");
        Add("Gemeente.Nav.Vacatures", "Vacatures", "Vacancies");
        Add("Gemeente.Nav.Vacatures.Short", "Vacatures", "Vacancies");
        Add("Gemeente.Nav.Help", "Hulp voor gemeenten", "Help for municipalities");
        Add("Gemeente.Footer.Aggregates",
            "Je ziet nooit namen of losse antwoorden. Alleen totalen.",
            "You never see names or individual answers. Only totals.");
        Add("Gemeente.DashboardTitle", "Dashboard", "Dashboard");
        Add("Gemeente.DashboardLead", "Hoe doen scholen en werkzoekenden in de gemeente het, en waar is sturing nodig?", "How are schools and job seekers doing in the municipality, and where is guidance needed?");
        Add("Gemeente.VacaturesTitle", "Vacatures", "Vacancies");
        Add("Gemeente.LoadFailed", "Gegevens laden mislukt. Probeer het opnieuw.", "Failed to load data. Please try again.");
    }
}