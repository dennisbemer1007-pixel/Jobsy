using System.Text;
using Jobsy.Core.Gemeente;
using static Jobsy.Web.Gemeente.GemeenteHtml;

namespace Jobsy.Web.Gemeente;

/// <summary>"Hoe tellen we dit?": plain-language explanation of every number on the dashboard.</summary>
public static class GemeenteUitlegPage
{
    private static readonly (string Title, (string Term, string Text)[] Items)[] Sections =
    [
        ("Privacy", [
            ("Minder dan 5", "Is een groep kleiner dan 5 mensen, dan tonen we geen getal maar ‘minder dan 5’. Ook een percentage tonen we dan niet."),
            ("Geen namen", "Je ziet nooit namen, adressen of losse antwoorden. Alleen totalen."),
            ("Toestemming school", "Cijfers van een school tellen alleen mee als de directie van die school toestemming gaf. Trekt een school de toestemming in, dan telt die school vanaf dat moment nergens meer mee."),
            ("Deelgebieden", "Leerlingcijfers per deelgebied tonen we alleen als daar minstens 2 scholen cijfers delen. Zo is een losse school niet te herkennen."),
            ("Woonplaats", "Van werkzoekenden kennen we alleen de kern waar ze wonen, nooit het adres."),
            ("Andere gemeenten", "Je ziet alleen scholen, werkzoekenden en vacatures in je eigen gebied."),
        ]),
        ("Periode en vergelijken", [
            ("Hele maanden", "Een periode is altijd een of meer hele maanden. Een schooljaar loopt van 1 augustus tot en met 31 juli."),
            ("Vergelijken", "‘Vorige periode’ is even lang en ligt direct ervoor. ‘Zelfde periode vorig jaar’ is dezelfde maanden een jaar eerder. Het pijltje bij een kerncijfer is het verschil in aantallen."),
            ("Bijgewerkt op", "Schoolcijfers worden een paar keer per dag bijgewerkt. Geeft een school toestemming, dan tellen de cijfers meteen mee."),
        ]),
        ("Scholen", [
            ("Tests afgerond", "Leerlingen die de test helemaal hebben afgemaakt, tegenover het aantal uitgedeelde codes."),
            ("Soorten test", "Groep 7 en 8, voortgezet onderwijs en MBO/HBO zijn verschillende tests. We tellen ze nooit bij elkaar op. Kies de test in het filter."),
            ("Droombanen", "Uit de vaste beroepenlijst van Lobsy. Beroepen die minder dan 5 leerlingen kozen, tellen we samen als ‘Overig’."),
            ("Kansberoepen", "Maximaal 10 beroepen die de gemeente zelf kiest uit dezelfde lijst."),
            ("Vakken", "Een vak telt als ‘leuk’ als een leerling het leuk of heel leuk vindt."),
        ]),
        ("Werkzoekenden", [
            ("Afgeronde start", "Volwassenen die de start in Lobsy hebben afgerond en in je gebied wonen."),
            ("Aangenomen", "Alleen als een werkgever dat in Lobsy heeft gemeld."),
            ("Verborgen talent", $"Werkzoekenden met een goede match (groen of oranje) bij een open vacature in je gebied, in de laatste {MunicipalityCatalog.MatchWindowDays} dagen, die zelf niet in die sector zoeken."),
            ("Drempels", "Bij goede matches kijken we wat er nog tussen zit: reistijd zonder auto, uren en dagdelen, een rijbewijs, een diploma of ervaring. Eén match kan meer drempels hebben."),
            ("30 minuten fietsen", "We rekenen hemelsbreed vanaf het midden van de kern waar iemand woont naar de plaats van de vacature, met een gewone fietssnelheid."),
        ]),
        ("Competenties en interesses", [
            ("Leerlingen", "Alleen de test voor groep 7 en 8 meet competenties. Sterk is een hoge score op een competentie, om in te groeien een lage score."),
            ("Werkzoekenden", $"Werkzoekenden maken een andere test. Sterk betekent een score van {MunicipalityCatalog.JobSeekerStrongMinPercent} of meer op 100."),
            ("Interesses", "Iedereen krijgt een top 3 van de 6 interesses. Daarom is het totaal meer dan 100%."),
        ]),
        ("Vacatures", [
            ("Open", "Vacatures die op Lobsy staan en nog niet zijn gesloten of verlopen."),
            ("Keer geopend", "Hoe vaak een vacature werd bekeken op Lobsy."),
            ("Geen reactie na 14 dagen", $"Het deel van de vacatures dat {MunicipalityCatalog.NoReactionDays} dagen na plaatsen nog geen enkele sollicitatie via Lobsy had."),
            ("Vervuld", "Een vacature is vervuld als de werkgever iemand aannam via Lobsy of de vacature als vervuld markeerde."),
        ]),
    ];

    public static string Render()
    {
        var sb = new StringBuilder(8000);
        sb.Append("<header class=\"v2-header\"><div><div class=\"v2-title-row\"><h1>Hoe tellen we dit?</h1></div><p class=\"v2-subtitle\">Zo komen de cijfers op het dashboard tot stand.</p></div></header>");
        sb.Append("<div class=\"v2-explain\">");
        foreach (var (title, items) in Sections)
        {
            sb.Append("<section class=\"v2-card\"><h2 class=\"v2-card__title\" style=\"margin-bottom:10px;\">").Append(E(title)).Append("</h2><dl>");
            foreach (var (term, text) in items)
            {
                sb.Append("<dt>").Append(E(term)).Append("</dt><dd>").Append(E(text)).Append("</dd>");
            }

            sb.Append("</dl></section>");
        }

        sb.Append("</div><p class=\"v2-note\"><a class=\"v2-more-link\" href=\"").Append(GemeenteRoutes.TabHref(MunicipalityCatalog.TabSamenhang)).Append("\">← Terug naar het dashboard</a></p>");
        return sb.ToString();
    }
}
