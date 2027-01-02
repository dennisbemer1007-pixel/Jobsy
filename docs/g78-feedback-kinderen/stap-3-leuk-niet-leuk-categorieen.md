# Stap 3 — Leuk en niet leuk in dezelfde categorieën (groep 7/8)

## Mockups

- `docs/g78-feedback-kinderen/mockup-04-leuk-categorieen-390.png` en `docs/g78-feedback-kinderen/mockup-04-leuk-categorieen-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-04-leuk-categorieen.html`
- `docs/g78-feedback-kinderen/mockup-05-niet-leuk-categorieen-390.png` en `docs/g78-feedback-kinderen/mockup-05-niet-leuk-categorieen-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-05-niet-leuk-categorieen.html`
- Huidige situatie (ter vergelijking): `docs/g78-feedback-kinderen/huidig-eiland-leuk-390.png`, `docs/g78-feedback-kinderen/huidig-eiland-niet-leuk-390.png`

## Wat moet er veranderen

1. Stap 1 (leuk) en stap 2 (niet leuk) op Pauze-eiland gebruiken **precies dezelfde 29 onderwerpen**, in dezelfde 8 groepen en dezelfde volgorde. Gebruik één gedeelde definitie en één gedeelde renderer.
2. Koppen: **"Wat vind jij leuk?"** en **"Wat vind jij niet leuk?"**. Boven de kop blijft "Wat jij leuk vindt" respectievelijk "Wat jij niet leuk vindt".
3. Per groep een afgeronde kaart; binnen elke groep een raster met **2 kolommen**, op mobiel en desktop. Op desktop (vanaf 900 px) staan de groepskaarten zelf in 2 kolommen.
4. Neem de bestaande iconen van de mockup over. Toon onder de groepen het actuele aantal gekozen onderwerpen, bijvoorbeeld "Je koos 3 dingen. Niets kiezen mag ook." (enkelvoud: "Je koos 1 ding."). Niets kiezen blijft toegestaan.
5. Kreeft bij leuk: "Kies wat jij leuk vindt. Kijk per groepje, dan vind je het sneller." Kreeft bij niet leuk: "Dit is dezelfde lijst als net. Kies wat jij niet leuk vindt."

| Groep | Onderwerpen (label — bestaande sleutel) |
|---|---|
| Mensen | Kleine kinderen — `kleine-kinderen` · Voor de klas praten — `voor-de-klas` |
| Dieren & natuur | Dieren — `dieren` · Natuur — `natuur` · Buiten zijn — `buiten` |
| Maken & techniek | Techniek — `techniek` · Bouwen & knutselen — `bouwen` · Fietsen repareren — `fietsen-repareren` · Auto's & motoren — `autos` |
| Creatief | Tekenen — `tekenen` · Muziek — `muziek` · Dansen — `dansen` · Theater — `theater` · Filmpjes maken — `filmpjes` · Mode — `mode` · Koken of bakken — `koken` |
| Sport & bewegen | Sport — `sport` |
| Denken, taal & computers | Rekenen — `rekenen` · Puzzels — `puzzels` · Computers — `computers` · Programmeren — `programmeren` · Gamen — `gamen` · Lezen — `lezen` · Talen — `talen` |
| Op reis | Reizen — `reizen` |
| Hoe je werkt | Alleen werken — `alleen-werken` · Lang stilzitten — `lang-stilzitten` · Druk en lawaai — `druk-lawaai` · Vies worden — `vies-worden` · Hard werken in de kou — `hard-werken-kou` |

Dit zijn alle huidige onderwerpen plus de onderwerpen die nu alleen bij "niet leuk" staan. **"Veel lezen"** (`veel-lezen`) is een dubbeling van **"Lezen"** (`lezen`) en komt niet meer als keuze voor.

## Bestaande antwoorden en opslag

- Behoud alle bestaande sleutels. Sla sleutels op, geen labels.
- Zet oud opgeslagen `veel-lezen` om naar `lezen` binnen dezelfde lijst (leuk of niet leuk) en verwijder dubbelingen, met behoud van volgorde. Kies een veilige aanpak: een idempotente datamigratie, of normalisatie bij lezen met opslag van de nieuwe waarde bij de volgende keer opslaan. Maak in beide gevallen ook de invoer achterwaarts compatibel voor formulieren die nog `veel-lezen` versturen.
- Andere bestaande antwoorden en de bestaande vrije velden `LikeOtherWord`/`DislikeOtherWord` blijven behouden. Verwijder beschadigde of onbekende bestaande gegevens niet stilzwijgend.
- De server laat antwoorden weg die niet in de toegestane lijst staan (`ValidateChips`). Zet oude sleutels daarom om **vóór** die controle, anders gaat het antwoord verloren. Accepteer voor groep 7/8 alle 29 sleutels bij zowel leuk als niet leuk.
- Behoud de bestaande regel dat hetzelfde onderwerp niet tegelijk leuk en niet leuk is. Pas die regel toe na het omzetten van `veel-lezen`. Toon in de UI het bestaande gedrag voor overlappende keuzes, zodat het kind ziet welke keuze geldt.

## Code

- `Jobsy.Core/Scholen/PupilInterestChipCatalog.cs`
- `Jobsy.Web/Scholen/PupilEilandSsrHtml.cs`, `Jobsy.Web/Scholen/PupilGroep78MockHtml.cs`, `Jobsy.Web/Scholen/PupilGroep78ChipIcons.cs`
- `Jobsy.Web/wwwroot/js/leerling-journey-ssr.js`
- `Jobsy.Infrastructure/Scholen/PupilPortalService.ResultaatDroombaan.cs`
- Controleer alle gebruikers van `LikeChips`, `DislikeChips` en losse labeltabellen, zodat de extra onderwerpen ook in Dit ben jij, het paspoort, de PDF en de leraarweergave verschijnen: onder meer `PupilG78Portrait.cs`, `PupilDitBenJijG78Html.cs`, `PupilG78MirrorTemplate.cs`, `PupilPassport/PupilPassportPdfModelBuilder.cs` en `TeacherPortalService.cs`.
- Voorkom dat gedeelde catalogi andere leeftijdsgroepen veranderen.
- Verander bestaande scoring niet buiten wat nodig is om `veel-lezen` als `lezen` te behandelen. Verzin geen nieuwe koppelingen tussen onderwerpen en beroepen.

## Tests

- Beide stappen tonen exact dezelfde 29 unieke sleutels in de 8 groepen; "Veel lezen" staat er niet bij.
- Elk van de 29 onderwerpen kan als leuk of als niet leuk worden opgeslagen en opnieuw worden getoond.
- Oude antwoorden blijven behouden; `veel-lezen` wordt `lezen`; `veel-lezen` en `lezen` samen worden één antwoord; herhaald lezen/opslaan verandert niets meer.
- Lege selectie, overlappende keuzes, vrije oude antwoorden en andere leeftijdsgroepen blijven werken.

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
