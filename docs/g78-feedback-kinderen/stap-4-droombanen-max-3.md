# Stap 4 — Laatste vraag: maximaal 3 droombanen (groep 7/8)

## Mockups

- `docs/g78-feedback-kinderen/mockup-02-droombanen-kiezen-390.png` en `docs/g78-feedback-kinderen/mockup-02-droombanen-kiezen-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-02-droombanen-kiezen.html`
- `docs/g78-feedback-kinderen/mockup-03-droombanen-resultaat-390.png` en `docs/g78-feedback-kinderen/mockup-03-droombanen-resultaat-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-03-droombanen-resultaat.html`
- Huidige situatie (ter vergelijking): `docs/g78-feedback-kinderen/huidig-droombaan-kies1-390.png`, `docs/g78-feedback-kinderen/huidig-droombaan-uitslag-dierenarts-390.png`

Stap 6 bouwt op deze stap.

## Besluit van Dennis

Schoolniveaus (**vmbo, havo, vwo, mbo, hbo**) **mogen** bij groep 7/8 in de route naar een droombaan staan. Pas `Jobsy.Core/Scholen/PupilDreamJobGroep78Display.cs` hierop aan.

De nieuwe laatste vraag vervangt de huidige stap waarin het kind 1 beroep kiest. Dennis heeft dit bevestigd.

## Keuzevraag

1. Toon als laatste vraag **"Wat wil jij later worden?"**, op de plek van de huidige droombaanstap ("Welk beroep past bij jou?") op `/leerling/droombaan`. Verwijder de oude keuze voor 1 beroep uit de groep 7/8-route, zodat het kind niet twee keer hoeft te kiezen. Ook directe links en `?pick=1` tonen de nieuwe vraag.
2. Bovenaan: "Laatste vraag · Droombanen", "Kies maximaal 3 beroepen waar jij van droomt." Onder de kop: "Zoek een beroep of kies uit de lijst. Je mag er 1, 2 of 3 kiezen."
3. Het kind kiest uit een fotolijst of via het zoekveld "Zoek een beroep, bijvoorbeeld kok". Toon eerst 12 beroepen, met "Laat meer beroepen zien". Zoeken doorzoekt alle 58 beroepen. Mobiel 3 fotokaarten per rij, desktop (vanaf 900 px) 6.
4. Het kind kiest 1, 2 of 3 beroepen. Nogmaals tikken haalt een keuze weg. Bij 3 keuzes kan geen vierde worden gekozen totdat er één is weggehaald. Zoeken en "meer beroepen" behouden de gemaakte keuzes. Teller: "Jouw droombanen: 3 van 3", met "Tik op een beroep om te kiezen".
5. Knop **"Bekijk hoe ze bij mij passen"** slaat op en toont het resultaat. Zonder keuze is deze knop niet beschikbaar.
6. **"Ik weet het nog niet"** blijft een gelijkwaardige uitweg: sla de bestaande status onbeslist op, zonder droombanen, en ga verder via de bestaande route. Deze keuze sluit gekozen droombanen uit.
7. Kreeft: "Waar droom jij van? Kies maximaal 3 beroepen. Daarna laat ik je zien hoe ze bij jou passen."
8. Gebruik de bestaande echte, fotorealistische beroepsfoto's. Geen nieuwe, geïllustreerde of gegenereerde foto's.

## Opslag en migratie

- Nu staat er één droombaan in `PupilProgress.DreamJobKey` en `PupilResult.DreamJobKey` (plus `DreamJobDisplayTitle`). Breid de opslag uit met een EF Core-migratie, bijvoorbeeld een nieuwe nullable kolom `DreamJobKeysJson` voor een geordende JSON-lijst van maximaal 3 sleutels. Neem migratie en modelsnapshot mee in `Jobsy.Infrastructure/Data/Migrations`.
- Bestaande gegevens worden nu gelezen uit `Result.DreamJobKey`, anders `Progress.DreamJobKey`. Een bestaande ene droombaan blijft als lijst van één leesbaar. Behoud daarbij een bestaande eigen weergavenaam (`DreamJobDisplayTitle`). Bestaande onbesliste en lege antwoorden blijven onbeslist respectievelijk leeg.
- Een additive migratie met terugval op het oude veld is voldoende; een datamigratie moet idempotent zijn. Verwijder geen bestaande gegevens.
- Houd de oude velden consistent (bijvoorbeeld: eerste keuze in het oude veld) voor bestaande lezers, en gebruik één centrale lees- en schrijffunctie. Een expliciet lege nieuwe lijst of "Ik weet het nog niet" mag nooit terugvallen op een oude, verwijderde droombaan.
- Valideer **op de server**: alleen sleutels uit `DreamJobCatalog`, geen dubbelingen, maximaal 3, en niet combineren met onbeslist. Sla alles in één transactie op. Behoud antiforgery en controleer dat het kind alleen zijn eigen gegevens wijzigt.
- Controleer alle plekken die droombanen kopiëren, tonen, exporteren of verwijderen: paspoort, PDF, leraarweergave, klasoverzichten, exporteren en verwijderen van leerlinggegevens. Nieuwe velden vallen onder dezelfde privacy-, bewaar- en verwijderregels. Tel bij klasstatistieken per beroep elke gekozen droombaan één keer per kind; overzichten van unieke kinderen blijven unieke kinderen tellen.
- Laat het gedrag voor andere leeftijdsgroepen (één droombaan) werken.

## Resultaat

1. Kop **"Jouw droombanen"**, tekst "Dit zeggen jouw antwoorden over de beroepen die jij koos." Daaronder de legenda uit mockup-03.
2. Per gekozen droombaan één kaart, in de volgorde van kiezen, met foto, "★ Mijn droombaan" en de naam.
3. Toon hoe goed het beroep past: **Past goed**, **Past een beetje** of **Past nog niet**, met **3 balkjes** en zonder percentages.
   - Gebruik het bestaande aantal vervulde eisen uit `PupilDreamJobFit.Evaluate` en dezelfde grenzen als de bestaande aanmoediging daar:
     - 4 of 5 van de 5: **Past goed**, 3 groene balkjes.
     - 2 of 3 van de 5: **Past een beetje**, 2 goudkleurige balkjes.
     - 0 of 1 van de 5: **Past nog niet**, 1 grijsbeige balkje.
   - De algemene openingstekst over nieuwsgierigheid (`GenericHaveKey`) telt niet als vervulde eis.
4. Per droombaan:
   - **"Dit heb je al"**: wat het kind volgens de eigen antwoorden al laat zien.
   - **"Wat heb je nodig?"**: de bestaande vervolgstappen voor de overige eisen.
   - **"Zo kom je daar"**: de volledige route, in de bestaande volgorde. Mobiel onder elkaar, desktop naast elkaar.
5. Maak de renderer per droombaan herbruikbaar voor het paspoort in stap 6.
6. Navigatie onderaan: "Andere droombanen kiezen" (op de keuzevraag staan de eerdere keuzes weer aangevinkt), "Vorige", "Bewaar als PDF", "Verder naar paspoort". Zorg dat de PDF van groep 7/8 alle gekozen droombanen bevat.
7. Kreeft: "Knap gekozen! Hier zie je wat je al hebt en wat je nog kunt oefenen. In je paspoort vind je dit later terug."

## Schoolniveaus en de verkeerde stap "Doel"

- `PupilDreamJobGroep78Display.Sanitize` houdt nu voor groep 7/8 alleen de eerste routestap over en filtert schoolniveaus weg. Geef voortaan de volledige bestaande route terug, inclusief schoolniveaus, vakkeuzes en bestaande vervolgstappen. Gebruik de bestaande groep 7/8-varianten (`.G78`) waar die bestaan.
- In het huidige paspoort staat de eerste stap ("groep 7") nu verkeerd aangeduid als **"Doel"**. Oorzaak: `Jobsy.Core/Scholen/PupilPassport/PupilPassportPdfModelBuilder.cs` markeert de laatste overgebleven stap als doel (`isGoal = i == dream.RouteSteps.Count - 1`).
- Herstel dit op de resultatenpagina, in het paspoort en in de PDF. Bepaal het label uit de echte routestap:
  - eerste stap: **Nu**
  - tweede stap: **Later**
  - stap vóór het beroep (opleiding): **Opleiding**
  - alleen de daadwerkelijke doelstap (`.Goal`, het beroep zelf): **Doel**
- Als er een route met een ander aantal stappen bestaat, geef tussenstappen het label "Later" en houd het doel gekoppeld aan de echte `.Goal`-stap. Draag hiervoor gestructureerde stapgegevens over in plaats van te raden op basis van tekst.

## Grenzen

- Alle teksten komen uit bestaande gegevens: `DreamJobCatalog` (**58 droombanen**), `PupilDreamJobRoutes` (**5 eisen per beroep**) en de bestaande routes en teksten in `PupilVerhaalCopy.cs`. Berekening via `PupilDreamJobFit`, zonder AI.
- Wijkt een tekst in de mockup licht af van de brongegevens (bijvoorbeeld de algemene zin bij "Dit heb je al"), gebruik dan de bestaande brontekst. De vormgeving van de mockup blijft leidend.
- Ontbreekt een gegeven, verzin dan niets: zeg dat je het niet weet of laat het betreffende onderdeel weg.
- Voeg **geen snuffelstage** toe. Dat idee is geparkeerd.

## Code

- `Jobsy.Web/Scholen/PupilDroombaanSsrHtml.cs`
- `Jobsy.Web/Hosting/PupilDroombaanFormEndpoints.cs`
- `Jobsy.Infrastructure/Scholen/PupilPortalService.ResultaatDroombaan.cs` (`SaveDreamJobAsync`)
- `Jobsy.Core/Scholen/PupilDreamJobFit.cs`, `PupilDreamJobRoutes.cs`, `PupilDreamJobGroep78Display.cs`, `PupilStoryRenderer.cs`
- `Jobsy.Core/Rules/DreamJobCatalog.cs`

## Tests

- De nieuwe vraag vervangt de oude stap; zoeken vindt ook beroepen buiten de eerste 12.
- Opslaan en opnieuw tonen van 1, 2 en 3 droombanen, in dezelfde volgorde; 4, dubbele en onbekende keuzes worden door de server afgewezen.
- "Ik weet het nog niet", ook na eerdere keuzes.
- Migratie en terugwaarts lezen: bestaande ene droombaan, bestaande eigen naam, onbeslist en leeg.
- Voor alle 58 droombanen: 5 eisen, volledige route met schoolniveaus, alleen de laatste echte doelstap heet "Doel".
- Grenzen van de drie passingsniveaus: 0, 1, 2, 3, 4 en 5 vervulde eisen.
- Geen percentages en geen snuffelstage. Andere leeftijdsgroepen blijven werken.

## Algemene regels

- Bouw alleen deze stap, op een eigen featurebranch vanaf de nieuwste `origin/acceptatie`. Deze documentatie staat op `docs/g78-feedback-kinderen`; haal de benodigde bestanden uit `docs/g78-feedback-kinderen/` op zonder de hele documentatiebranch te mergen.
- Maak een PR naar **`acceptatie`, nooit naar `main`**. Niet mergen en niet deployen. Dennis bekijkt de PR eerst.
- Wijzig niets in `.github/workflows/*`.
- Verzwak, verwijder of sla geen (guard)tests over. Pas alleen tests aan waarvan de verwachting door deze goedgekeurde wijziging verandert, en behoud daarbij dezelfde of sterkere controle. **Voeg tests toe** voor het nieuwe gedrag.
- Alle teksten voor leerlingen zijn eenvoudig Nederlands, **B1 of lager**, zonder onverklaard jargon. Pas voorleesteksten mee aan en houd bestaande vertalingen werkend.
- Toon **geen percentages** aan leerlingen en ouders.
- Gebruik alleen bestaande gegevens en de eigen antwoorden van het kind. **0% hallucinatie**: geen AI die feiten, ervaring, vaardigheden of beroepen verzint.
- De kreeftcoach staat rechtsonder, op dezelfde plek als op de andere leerlingpagina's. Hij bedekt nooit knoppen, invoervelden of andere bedieningselementen. Maak ruimte voor de coach **alleen onderaan** de pagina, onder de inhoud. Niets mag over elkaar of buiten beeld vallen. Gebruik de bestaande kreeft en spraakballon.
- Neem de goedgekeurde mockup **letterlijk** over: dezelfde kleuren, lettertypen, afstanden, afgeronde kaarten en warme uitstraling. De HTML bevat de CSS; de PNG's zijn de visuele referentie. De gegevens in de mockups komen van één testkind: kopieer die niet als vaste inhoud naar de app.
- De wijziging geldt alleen voor groep 7/8. Laat andere leeftijdsgroepen en rollen ongewijzigd.
- Schrijf overzichtelijke, herbruikbare code. Werk bij gewijzigde CSS/JS de bestaande assetversies bij.
- Zet screenshots van **390 px en 1280 px** in de artifacts van de cloudagent en verwijs ernaar in de PR.
- Zorg dat de **CI groen** is voordat je de PR klaar meldt.
