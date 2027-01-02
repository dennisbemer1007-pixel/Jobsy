# Stap 5 — "Waarom?" bij uitslagen (groep 7/8)

## Mockups

- `docs/g78-feedback-kinderen/mockup-06-dit-ben-jij-waarom-390.png` en `docs/g78-feedback-kinderen/mockup-06-dit-ben-jij-waarom-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-06-dit-ben-jij-waarom.html`
- `docs/g78-feedback-kinderen/mockup-07-paspoort-sterk-droombanen-390.png` en `docs/g78-feedback-kinderen/mockup-07-paspoort-sterk-droombanen-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-07-paspoort-sterk-droombanen.html`
- Huidige situatie (ter vergelijking): `docs/g78-feedback-kinderen/huidig-dit-ben-jij-390.png`, `docs/g78-feedback-kinderen/huidig-paspoort-390.png`

## Wat moet er veranderen

1. Voeg een klein knopje **"Waarom?"** toe aan **elke vaardigheid, elke themakaart en elk beroep** op **Dit ben jij** (`/leerling/dit-ben-jij`) en in het **paspoort** (`/leerling/paspoort`). Dit geldt ook voor vaardigheden waarin het kind nog kan groeien en voor droombanen.
2. Het knopje staat standaard dicht. Bij aantikken klapt direct eronder een blok open in dezelfde kaart; nogmaals aantikken sluit het. Andere kaarten blijven onafhankelijk.
3. Toon bovenaan "Deze antwoorden tellen mee voor [naam]". Daaronder per vraag de oorspronkelijke vraagtekst en het antwoord als **"Jij koos: …"**, zoals het kind het zag. Voorbeeld uit de mockup: "Als een opdracht moeilijk is, blijf ik het op verschillende manieren proberen totdat het lukt." — "Jij koos: Vaak".
4. Gebruik uitsluitend **`EvidenceItemIds`** van dat onderdeel (`Jobsy.Core/Contracts/Scholen/PupilG78PortraitDtos.cs`) en de daadwerkelijk opgeslagen antwoorden van deze leerling. Gebruik de juiste vragenlijstversie van die leerling om de vraag en het antwoord te vinden. Dubbele ID's één keer tonen.
5. Is `EvidenceItemIds` leeg, toon dan precies **"Hier zijn je antwoorden verdeeld"**. Raad nooit en vul niets aan met andere vragen, algemene uitleg of AI. ID's zonder bijbehorend opgeslagen antwoord worden niet getoond; blijft er niets over, toon dan dezelfde tekst.
6. Bij oudere opgeslagen resultaten geldt hetzelfde: geen afgeleide verklaring verzinnen.

## Vormgeving en toegankelijkheid

- Klein pilvormig knopje: rand 1 px `#d9c9a3`, achtergrond `#fffdf8`, tekst `#0A2044`, 13 px, en een klein pijltje (▸ dicht, ▾ open).
- Open blok: achtergrond `#FAF7F0`, rand `#e6dcc4`, afgeronde hoeken 12 px, met witte antwoordregels. Neem de CSS van `.mk-why` en `.mk-whybox` letterlijk over.
- Gebruik een echte knop (`button type="button"`) met `aria-expanded` en `aria-controls`, of `details`/`summary`. Werkt met toetsenbord en schermlezer. Nest geen knop in een andere knop of link.
- Op mobiel mogen lange antwoorden naar de volgende regel gaan, zonder horizontaal scrollen.
- Maak één gedeeld component voor beide pagina's.

## Code

- `Jobsy.Web/Scholen/PupilDitBenJijG78Html.cs` en `PupilDitBenJijG78Html.Profile.cs` (`.dbj-skill`, `.dbj-theme-card`, `.dbj-job-card`)
- `Jobsy.Web/Scholen/PupilG78PassportSsrHtml.cs`, `PupilPaspoortSsrHtml.cs`, `Jobsy.Core/Scholen/PupilPassport/`
- Lever de benodigde `EvidenceItemIds` en antwoorden via de bestaande DTO's aan het paspoort als die daar nog ontbreken. Voor een droombaan: gebruik alleen bewijs dat aantoonbaar bij dezelfde berekening hoort; anders de lege-statusmelding.
- Een leerling krijgt alleen zijn eigen antwoorden. Bestaande leerkracht- en privacyregels blijven gelden.

## Tests

- Elke vaardigheid, themakaart en elk beroep heeft op beide pagina's een "Waarom?".
- Juiste vragen en juiste antwoorden uit `EvidenceItemIds`; geen vragen die niet in de lijst staan.
- Lege lijst, ontbrekende antwoorden en oudere resultaten tonen "Hier zijn je antwoorden verdeeld".
- Openen en sluiten met klik en toetsenbord; geopende blokken vallen niet over de kreeft of buiten beeld.
- Screenshot op 390 en 1280 px met minstens één geopend blok.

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
