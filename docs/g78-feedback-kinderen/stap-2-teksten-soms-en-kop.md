# Stap 2 — Teksten met "soms" en kop "Wat past bij jou?" (groep 7/8)

## Bron en mockups

- `docs/g78-feedback-kinderen/tekst-voorstellen.md` (leidend voor de teksten)
- `docs/g78-feedback-kinderen/mockup-06-dit-ben-jij-waarom-390.png` en `docs/g78-feedback-kinderen/mockup-06-dit-ben-jij-waarom-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-06-dit-ben-jij-waarom.html`
- `docs/g78-feedback-kinderen/mockup-07-paspoort-sterk-droombanen-390.png` en `docs/g78-feedback-kinderen/mockup-07-paspoort-sterk-droombanen-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-07-paspoort-sterk-droombanen.html`

Dit is alleen een tekstwijziging. Verander de indeling niet.

## Wat moet er veranderen

1. Pas **alle 22 herschrijvingen** uit sectie 2 van `tekst-voorstellen.md` **letterlijk** toe. Bij zinnen die met `…` beginnen of eindigen zijn die tekens alleen aanduidingen van een fragment: vervang alleen het letterlijke fragment en laat de omringende tekst staan.
2. Verander de kop **"Hoe ben jij?"** in **"Wat past bij jou?"** boven deel 1 van de reis (koraalrif) en op de welkomstpagina bij "Dit ga je ontdekken". De twee andere alternatieven in sectie 1 zijn niet gekozen. De bestaande uitleg onder de kop op de welkomstpagina blijft staan.
3. Behoud alle **antwoordknoppen** zoals ze zijn. Sectie 3 bevat alleen optionele voorstellen; die zijn niet goedgekeurd. Verander dus ook "Soms wel, soms niet" en "Soms" in de antwoordknoppen niet.
4. Verander geen scores, selectievoorwaarden, antwoord-ID's of opgeslagen antwoorden. De groeipunten 11 t/m 14 blijven alleen verschijnen als het kind het bijbehorende antwoord echt gaf.

## Vindplaatsen

| Nr. | Bestand |
|---|---|
| 1–6, 15–16 | `Jobsy.Core/Scholen/PupilG78V4StoryBuilder.cs` |
| 7–9 | `Jobsy.Core/Scholen/PupilG78V4ScaleTexts.cs` |
| 10 | `Jobsy.Core/Scholen/PupilG78V4Report.cs` |
| 11–14 | `Jobsy.Core/Scholen/PupilG78V4CompetencyTexts.cs` |
| 17 | `Jobsy.Core/Scholen/PupilG78Portrait.cs` |
| 18–20 | `Jobsy.Core/Scholen/PupilPassport/PupilPassportCopy.cs` |
| 21–22 | `Jobsy.Core/Scholen/PupilG78CompetencyCopyCatalog.cs` |

Kop: `PupilG78V4UiStrings.cs` (`Leerling.G78V4.ReisSection.koraalrif`), `PupilLeerlingScholenStrings.cs` en `UiStringsScholen.cs` (`Leerling.World.Reef.Sub`), `UiStringsScholen.cs` (`Leerling.Welkom.Part.1.Title`).

Zoek ook naar kopieën van deze zinnen voor voorlezen, PDF en leraarweergave van dezelfde groep 7/8-uitslag, zodat die overeenkomen.

## Bestaande gegevens

Controleer of bestaande resultaten en PDF's de verhaaltekst opslaan of bij het tonen opnieuw opbouwen. Zorg dat ook bestaande groep 7/8-uitslagen de nieuwe formulering tonen, zonder antwoorden of scores te verliezen. Laat letterlijke weergaven van vragen en antwoorden van het kind zelf ongemoeid.

## Tests

- Parametertest over alle 22 herschrijvingen: de nieuwe tekst is exact gelijk aan het voorstel en wordt onder dezelfde voorwaarde getoond; de oude tekst verschijnt niet meer.
- De kop "Wat past bij jou?" staat op de reis- en welkomstpagina.
- De antwoordknoppen en hun scores zijn ongewijzigd.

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
