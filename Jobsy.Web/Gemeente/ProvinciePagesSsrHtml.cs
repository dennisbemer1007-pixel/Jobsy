using System.Text;
using Jobsy.Core.Contracts.Gemeente;
using static Jobsy.Web.Gemeente.GemeenteHtml;
using static Jobsy.Web.Gemeente.ProvincieHtml;

namespace Jobsy.Web.Gemeente;

/// <summary>The province "Gemeenten" page: a read-only list of connected and not yet connected gemeenten.</summary>
public static class ProvincieGemeentenPage
{
    public const string ShowAll = "alle";
    public const string ShowConnected = "aangesloten";
    public const string ShowNotConnected = "niet-aangesloten";

    public static string NormalizeShow(string? value)
        => value is ShowConnected or ShowNotConnected ? value : ShowAll;

    public static string Render(ProvinceGemeentenPageDto p, string show)
    {
        var sb = new StringBuilder(16_000);
        sb.Append(Header("Gemeenten", $"Welke gemeenten in {p.ProvinceName} doen mee met Lobsy?", $"{ProvincieRoutes.GemeentenHref}?toon={show}&print=1", p.IsDemo));
        sb.Append(DemoLine(p.IsDemo, p.Connected)).Append(Privacy());
        var notConnected = p.Total - p.Connected;
        sb.Append("<div class=\"v2-kpi-grid p-space\">")
            .Append(Kpi(new ProvinceKpiDto("Aangesloten", p.Connected.ToString(System.Globalization.CultureInfo.InvariantCulture), $"van {p.Total} gemeenten", "Je kunt de totalen van deze gemeenten bekijken", null)))
            .Append(Kpi(new ProvinceKpiDto("Nog niet aangesloten", notConnected.ToString(System.Globalization.CultureInfo.InvariantCulture), null, "Van deze gemeenten zie je geen cijfers", null)))
            .Append(Kpi(new ProvinceKpiDto("Scholen die delen", p.SharingSchools.ToString(System.Globalization.CultureInfo.InvariantCulture), $"van {p.LinkedSchools} gekoppelde scholen", "Alleen scholen die zelf toestemming gaven", null)))
            .Append("</div>");

        var rows = p.Rows.Where(r => show switch
        {
            ShowConnected => r.Connected,
            ShowNotConnected => !r.Connected,
            _ => true,
        }).ToList();
        var tableRows = rows.Select(r => (IReadOnlyList<string>)(r.Id is { } id && r.Connected
            ? [
                Link(id, r.Name),
                E(r.Region),
                GemeenteHtml.Pill("Aangesloten", "ok"),
                string.IsNullOrWhiteSpace(r.ContactFunction) ? "<span class=\"p-na\">Nog geen contactpersoon</span>" : E(r.ContactFunction),
                V(r.SharingSchools),
                Link(id, "Bekijk dashboard"),
            ]
            : [
                "<b>" + E(r.Name) + "</b>",
                E(r.Region),
                GemeenteHtml.Pill("Nog niet aangesloten", "muted"),
                "<span class=\"p-na\">Nog geen contactpersoon</span>",
                V("–"),
                V("–"),
            ])).ToList();

        var filter = new StringBuilder("<form class=\"p-list-filters\" method=\"get\" action=\"").Append(ProvincieRoutes.GemeentenHref).Append("\" data-gm-filters>")
            .Append("<div class=\"v2-filter\"><label for=\"pv-toon\">Toon</label><select class=\"v2-select\" id=\"pv-toon\" name=\"toon\">");
        foreach (var (value, label) in new[] { (ShowAll, $"Alle {p.Total} gemeenten"), (ShowConnected, $"Aangesloten ({p.Connected})"), (ShowNotConnected, $"Nog niet aangesloten ({notConnected})") })
        {
            filter.Append("<option value=\"").Append(value).Append('"').Append(value == show ? " selected" : string.Empty).Append('>').Append(E(label)).Append("</option>");
        }

        filter.Append("</select></div><button type=\"submit\" class=\"v2-btn-primary v2-filters-apply\">Toepassen</button></form>");
        var list = filter
                   + (tableRows.Count == 0
                       ? NoteHtml("Er zijn geen gemeenten met deze status.")
                       : Table(["Gemeente", "Deelgebied", "Status", "Aanspreekpunt", "Scholen die delen", "Dashboard"], tableRows, "p-list", offRow: i => !rows[i].Connected));
        sb.Append(Card(
            $"Gemeenten in {p.ProvinceName}",
            "Deze lijst is alleen om te bekijken. Bij een gemeente staat welke functie het aanspreekpunt is, zonder naam.",
            list,
            "Neem contact op met gemeenten die nog niet meedoen. Help aangesloten gemeenten waar weinig scholen hun cijfers delen.",
            id: "gemeentenlijst"));

        sb.Append(Grid(
            Card(
                "Wat kan de provincie?",
                "De provincie kijkt alleen mee.",
                "<ul class=\"p-ticks\"><li>Totalen van alle aangesloten gemeenten bekijken.</li><li>Gemeenten met elkaar vergelijken en een printversie maken.</li><li>De provincie kan geen scholen toevoegen, uitnodigen of wijzigen.</li><li>De provincie ziet nooit namen of losse antwoorden.</li></ul>",
                "Vraag de Lobsy-beheerder om hulp als een gemeente nog niet in de lijst staat."),
            Card(
                "Zelf een vacature plaatsen?",
                "De provinciale omgeving is voor overzicht.",
                "<p class=\"p-text\">Wil de provincie zelf een vacature plaatsen? Gebruik daarvoor een gewoon werkgeversaccount in Lobsy.</p><p class=\"v2-note\">Met deze rol kun je geen vacatures plaatsen of wijzigen.</p>",
                "Gebruik een apart werkgeversaccount voor vacatures van de provincie zelf.")));
        return sb.ToString();
    }

    private static string Link(Guid id, string label)
        => $"""<a class="p-link" href="{E(ProvincieRoutes.GemeenteHref(id))}">{E(label)} <span aria-hidden="true">›</span></a>""";
}

/// <summary>"Hoe tellen we dit?" for the province.</summary>
public static class ProvincieUitlegPage
{
    public static string Render(bool demo, int connected)
    {
        var items = new List<(string Title, string Text)>
        {
            ("Waar komen de cijfers vandaan?", "Van klassen en tests van leerlingen, van werkzoekenden die een profiel maken, en van vacatures en sollicitaties. De provincie ziet dezelfde soort totalen als een gemeente, opgeteld voor alle aangesloten gemeenten."),
            ("Nooit losse antwoorden", "Je ziet nooit namen, adressen of losse antwoorden. Ook niet als je meekijkt bij één gemeente."),
            ("Minder dan 5", "Is een groep kleiner dan 5? Dan staat er ‘minder dan 5’. Dit geldt voor de hele provincie en voor elke gemeente apart. Bij te kleine groepen tonen we ook geen percentage."),
            ("Verborgen", "Staat er ‘verborgen’? Dan laten we een getal weg dat zelf groot genoeg is. Anders kun je een kleine groep uitrekenen door het totaal min de andere getallen te nemen."),
            ("Te weinig scholen", "Delen er in een gemeente minder dan 2 scholen? Dan staan de schoolcijfers van die gemeente op ‘te weinig scholen’. Deze scholen kunnen wel meetellen in het totaal van de provincie."),
            ("Toestemming van scholen", "Cijfers van een school tellen alleen mee als de school toestemming gaf. De toestemming voor de gemeente geldt ook voor de totalen van de provincie. Zet de school het delen uit? Dan tellen de cijfers niet meer mee."),
            ("Gemeenten die nog niet meedoen", "Van gemeenten die nog niet zijn aangesloten, staan geen cijfers in het dashboard."),
        };
        if (demo)
        {
            items.Add(("Democijfers", $"Alle cijfers in deze demo zijn verzonnen. Alleen de {connected} aangesloten demogemeenten tellen mee. Scholen hebben “(Demo)” achter hun naam. Voor deze demo zijn 4 extra demoscholen toegevoegd, zodat een aantal gemeenten minstens 2 delende scholen heeft."));
        }

        var sb = new StringBuilder(Header("Hoe tellen we dit?", "Uitleg over de cijfers en de privacy in het dashboard van de provincie.", ProvincieRoutes.UitlegHref + "?print=1", demo));
        sb.Append(DemoLine(demo, connected));
        foreach (var (title, text) in items)
        {
            sb.Append(Card(title, null, "<p class=\"p-text\">" + E(text) + "</p>", null));
        }

        return sb.ToString();
    }
}
