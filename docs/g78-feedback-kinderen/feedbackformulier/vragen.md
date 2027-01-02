# Feedbackformulier groep 7/8

Goedgekeurd door Dennis. De bouwopdracht staat in ../stap-7-feedbackformulier.md.

## Wanneer
**Advies: alle 5 vragen op één pagina, nadat het kind "Dit ben jij" heeft gezien.** Zo ziet het kind meteen zijn uitslag, kan het ook zeggen of die uitslag klopt en hoeft het maar één keer te versturen.

- Na de laatste testvraag gaat het kind direct naar "Dit ben jij". De huidige tussenpagina "Klaar!" kan dan vervallen.
- De eerste keer dat het kind van "Dit ben jij" naar "Jouw DNA-paspoort" gaat, verschijnt dit formulier.
- "Verstuur en ga verder" en "Overslaan" brengen het kind naar het paspoort.
- Het formulier verschijnt maar één keer. Wie zelf de pagina sluit, vult niets in; daardoor kan er minder feedback binnenkomen dan wanneer het formulier vóór de uitslag staat.

## Opbouw
Eén korte pagina met grote knoppen. Zo hoeft het kind niet steeds op "Volgende" te tikken. Vier vragen gaan met aantikken; alleen de laatste is optioneel schrijven. Bij vraag 2 hoeft het kind per deel meestal maar één keer te tikken.

- Titel: **Wat vind jij van Lobsy?**
- Intro: **Nog 5 korte vragen. Je hoeft niet alles in te vullen.**
- Kreeft: **Help ons Lobsy nog leuker te maken!**
- Het kind kan alles laten voorlezen.
- **Overslaan** staat bovenaan en onderaan. Bij overslaan slaan we niets op.
- Alle vragen zijn vrijwillig. Ook een deels ingevuld formulier mag worden verstuurd. Is er niets ingevuld, dan werkt versturen als overslaan.
- In de echte app is vooraf niets aangevinkt. In de mockup zijn een paar antwoorden aangevinkt om te laten zien hoe een keuze eruitziet.

## De 5 vragen

### 1. Hoe leuk vond je de test?
Vijf smileys met tekst, één antwoord:
- Helemaal niet leuk
- Niet zo leuk
- Oké
- Leuk
- Superleuk

**Waarom:** geeft een algemeen beeld om testversies en scholen met elkaar te vergelijken. De woorden onder de smileys maken duidelijk wat elk gezichtje betekent.

### 2. Hoe vond je elk deel van de test?
Eén compact blok met zeven onderdelen, in de volgorde waarin het kind ze tegenkomt. Per onderdeel:
- Hoe leuk: **Leuk / Oké / Niet leuk**, met een gezichtje.
- Een extra vinkje: **Moeilijk te snappen**. Uitleg boven het blok: "Kies per deel een gezichtje. Waren de vragen moeilijk te snappen? Zet dan een vinkje."
- De spelletjes staan niet in het formulier, ook niet in de reisbalk bovenaan deze mockup.

| Deel in de mockup | Tekst eronder | Bron |
|---|---|---|
| Koraalrif | Hoe ben jij? | Reisbalk en vraagkaart uit het log van het doorlopen van de test (deel 1); repo: UiStringsScholen.cs, PupilG78V4UiStrings.cs |
| Schatgrot | Beroepentest | huidig-reis-deel2-390.png; repo: PupilWorldCatalog.cs, PupilG78V4UiStrings.cs |
| Pauze-eiland | Wat vind jij leuk? | huidig-eiland-leuk-390.png en huidig-eiland-niet-leuk-390.png; repo: UiStringsScholen.cs, Leerling.World.Island.Sub |
| Vuurtoren | Wat doe je vaak? | huidig-reis-deel3-390.png; repo: PupilG78V4UiStrings.cs |
| Lagune | Waar voel je je thuis? | huidig-reis-deel4-390.png; repo: PupilG78V4UiStrings.cs |
| Hoe vind jij je vakken? | — | Kop op huidig-vakken-390.png; repo: Leerling.Vakken.Heading. De paginatitel is "Vakkentest". |
| Droombaan | Welk beroep past bij jou? | huidig-droombaan-390.png; repo: Leerling.G78.Dream.Kicker |

Repo: dennisbemer1007-pixel/Jobsy, branch acceptatie, commit 263caf064. De volgorde komt uit Jobsy.Core/Scholen/PupilWorldCatalog.cs en Jobsy.Core/Scholen/QuestionSets/PupilFlow.cs.

- De ronde icoontjes van de vijf werelden zijn dezelfde afbeeldingen als in de reisbalk (Jobsy.Web/wwwroot/leerling/werelden/img/: rif, grot, eiland, vuurtoren en lagune). Voor de vakken staat er een eenvoudig boekicoon. Voor Droombaan is de zeekaart gebruikt, die bij "Dit ben jij" staat.
- De mockup toont de Zee-expeditie. Een kind kan ook Eilandtuin of Sterrenkust kiezen; die werelden hebben andere namen en deels andere afbeeldingen. Toon in de app de namen en icoontjes van de wereld die het kind koos. Sla de antwoorden op onder vaste onderdeelsleutels (koraalrif, schatgrot, enz.), zodat alle kinderen samen geteld worden.
- Als "Hoe ben jij?" straks "Wat past bij jou?" wordt, neemt het feedbackformulier die nieuwe naam over.
- Als de goedgekeurde stap met maximaal 3 droombanen live staat, wordt "Droombaan" daar **"Droombanen"**, met "Wat wil jij later worden?" eronder.
- Toon alleen onderdelen die het kind echt heeft gedaan. De huidige Droombaan-stap kan na "Dit ben jij" komen. Wie dat onderdeel nog niet zag, krijgt die rij niet, of het formulier komt nadat ook die stap gedaan is.

**Waarom:** Dennis wil weten wat kinderen van elk deel van de test vinden. Zo is te zien welk deel minder leuk is en welke vragen duidelijker moeten. Eén tik per deel houdt het snel; het vinkje is alleen nodig als een deel moeilijk was.

### 3. Hoe lang vond je de test?
Eén antwoord:
- Te kort
- Precies goed
- Te lang

**Waarom:** laat zien of we vragen moeten schrappen of de test beter moeten verdelen.

### 4. Herken je jezelf in "Dit ben jij"?
Eén antwoord:
- Ja, dat ben ik
- Een deel klopt
- Nee, dat ben ik niet
- Weet ik niet

**Waarom:** meet of kinderen de uitslag herkennen. "Weet ik niet" voorkomt dat een kind een antwoord moet kiezen als het twijfelt.

### 5. Heb je nog een tip voor ons? (niet verplicht)
Vrij tekstveld, maximaal 200 tekens.
- Waarschuwing boven het veld: **Schrijf geen namen op.**
- Voorbeeld in het lege veld: **Schrijf hier je tip...**

**Waarom:** levert concrete tips en onbekende problemen op die niet in de keuzes staan. Dit is de enige open vraag, zodat het formulier snel blijft.

## Privacy
Tekst voor het kind: **We bewaren je naam niet bij deze antwoorden. Je leraar ziet niet wat jij hier hebt gekozen.**

- Bewaar geen naam, leerlingcode, klas, IP-adres, exact tijdstip of koppeling met de testantwoorden van het kind.
- Alleen Lobsy beheer ziet de opgetelde antwoorden. Leerkrachten zien geen feedback per kind.
- **Besluit van Dennis:** bewaar bij elke inzending de testversie, de school en de ISO-week met ISO-jaar. Geen leerlinggegevens.
- Toon alleen resultaten als een selectie minstens 5 ingevulde formulieren heeft, zodat kleine groepen niet herkenbaar zijn.
- Bewaar vrije opmerkingen los van de gekozen antwoorden en toon ze in willekeurige volgorde.

## Beheeroverzicht
Een gewone pagina voor Lobsy beheer, met filters voor periode, school en testversie.
- Bovenaan staat een overzicht per deel van de test: gemiddelde leukheid (Niet leuk = 1, Oké = 2, Leuk = 3), het aantal keer Leuk, Oké en Niet leuk, en het aantal kinderen dat de vragen moeilijk te snappen vond.
- Het deel met de meeste antwoorden "Moeilijk te snappen" is gemarkeerd. In deze voorbeeldgegevens is dat Vuurtoren (18 van 48).
- Daaronder staan de andere vragen en de vrije opmerkingen.
- Alle aantallen en opmerkingen in deze mockup zijn **voorbeeldgegevens**. De filters zijn ter illustratie; alleen de beginweergave bevat voorbeeldgegevens.
