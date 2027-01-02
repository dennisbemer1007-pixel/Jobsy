# Stap 6 — Paspoort: sterke punten en droombanen (groep 7/8)

## Afhankelijkheden

- Bouw op het vereenvoudigde paspoort uit **PR #1552**, nadat die PR in `acceptatie` is gemerged. Is #1552 nog niet gemerged, stop dan en meld dit.
- Start vanaf de nieuwste `acceptatie` waarin ook **stap 4** (opslag en weergave van maximaal 3 droombanen) en **stap 5** ("Waarom?") zijn gemerged. Stap 2 levert de nieuwe teksten zonder "soms".
- Behoud de vereenvoudiging en de kreeftwijzigingen uit #1552. #1552 gaat vooral over het kandidatenpaspoort; laat dat kandidatenpaspoort in deze stap ongewijzigd.

## Mockups

- `docs/g78-feedback-kinderen/mockup-07-paspoort-sterk-droombanen-390.png` en `docs/g78-feedback-kinderen/mockup-07-paspoort-sterk-droombanen-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-07-paspoort-sterk-droombanen.html`
- Huidige situatie (ter vergelijking): `docs/g78-feedback-kinderen/huidig-paspoort-390.png`, `docs/g78-feedback-kinderen/huidig-paspoort-met-droombaan-390.png`

## Wat moet er veranderen

1. **"Wat jou zo sterk maakt"**
   - Vervang de huidige vier kaarten (`.lp-g78__worlds`) door één kaart met de kop "Wat jou zo sterk maakt" en de regel "Vier kanten van jou, uit je eigen antwoorden."
   - Toon de vier kanten als **genummerde lijst onder elkaar** (1–4), op mobiel én desktop: "Zo ben jij", "Dit doe je graag", "Dit vind je belangrijk", "Hier voel je je thuis". Elk nummer staat in een rondje, met dunne lijnen tussen de regels.
   - Schrijf concreet, op basis van de bestaande teksten en de antwoorden van het kind. Gebruik de herschreven teksten uit stap 2. Geen **"soms"** in deze beschrijvingen. Verzin geen sterke punten.
   - Ontbreekt een van de kanten, nummer dan alleen de aanwezige regels doorlopend.
2. **Beroepenkaarten**
   - Behoud de beroepen die uit de antwoorden van het kind komen en voeg de maximaal 3 gekozen droombanen toe.
   - Elke droombaankaart krijgt het label **"★ Droombaan"**, een rand van 2 px `#0A2044`, de foto van dat beroep, "Jouw droombaan", de passingsweergave met 3 balkjes en "Gekozen door jou". Neem geen tekst of foto over van een andere beroepkaart.
   - Staat dezelfde droombaan al als beroep bij de aanbevolen beroepen, toon dat beroep dan één keer en markeer die kaart als droombaan.
   - Werk de kopregel bij met de werkelijke aantallen, bijvoorbeeld "4 uit jouw antwoorden + 3 droombanen · geen vacatures". Gebruik correct enkelvoud/meervoud en laat het droombaandeel weg als er geen droombanen zijn.
3. **Nieuwe sectie "Mijn droombanen"**
   - Vervangt de oude sectie "Hier droom ik van…".
   - Kop **"Mijn droombanen"**, daaronder "De beroepen die jij koos, en wat je kunt doen om daar te komen."
   - Per droombaan dezelfde kaart als in stap 4: foto, hoe goed het past (**Past goed / Past een beetje / Past nog niet**, 3 balkjes), **"Dit heb je al"**, **"Wat heb je nodig?"** en **"Zo kom je daar"**. Hergebruik het component en de berekening uit stap 4.
   - Schoolniveaus mogen in de route staan (besluit Dennis). Alleen het beroep zelf heet **"Doel"**.
   - Bij "Ik weet het nog niet" of geen droombaan: geen verzonnen beroepen. Behoud de bestaande neutrale weergave en een link om later een droombaan te kiezen.
4. **"Waarom?" op de kaarten**
   - Elke beroepenkaart, inclusief droombanen, krijgt het kleine knopje "Waarom?" uit stap 5.
   - Behoud ook "Waarom?" bij elke sterke kant/thema in de nieuwe lijst en bij eventuele vaardigheden. De lijst in mockup-07 toont die knopjes niet, maar stap 5 vraagt ze voor elke themakaart in het paspoort; plaats ze daarom onderaan bij elke regel in dezelfde stijl.
   - Gebruik het gedeelde component: vragen uit `EvidenceItemIds` met "Jij koos: …", of "Hier zijn je antwoorden verdeeld" als er geen bewijs is.

## Gegevens

- Alleen bestaande gegevens en eigen antwoorden. Geen percentages, geen snuffelstage.
- Bestaande leerlingen met één opgeslagen droombaan blijven die ene droombaan zien.
- Neem de nieuwe inhoud consistent mee in de PDF-export van het groep 7/8-paspoort, voor zover de PDF dezelfde onderdelen bevat.

## Code

- `Jobsy.Web/Scholen/PupilG78PassportSsrHtml.cs` en `PupilPaspoortSsrHtml.cs`
- `Jobsy.Core/Scholen/PupilPassport/PupilPassportPdfModelBuilder.cs`, `PupilPassportWebMapper.cs`
- `Jobsy.Web/wwwroot/css/features/leerling-paspoort-g78.css`

## Tests

- De sterke punten staan als genummerde lijst onder elkaar, met concrete teksten zonder "soms" voor de herschreven zinnen.
- Paspoort met 0, 1, 2 en 3 droombanen, met een oude opgeslagen droombaan, en met een droombaan die ook een aanbevolen beroep is.
- Juiste labels, foto's, passing en routes per droombaan; alleen het einddoel heet "Doel".
- "Waarom?" werkt op alle gevraagde kaarten.
- Bestaande paspoortfuncties (PDF, voorlezen, kaarten bekijken) blijven werken.
- Controleer bij het scrollen op 390 en 1280 px dat de kreeft geen bediening bedekt.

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
