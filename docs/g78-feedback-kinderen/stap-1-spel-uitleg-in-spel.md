# Stap 1 — Speluitleg direct in het spel (groep 7/8)

## Afhankelijkheid

Bouw dit pas **nadat PR #1553** (moeilijkere en wisselende spelletjes: Schelpenrij, Schatkaart/memory en Vuurtorenlampen) **in `acceptatie` is gemerged**, en start vanaf die versie. Is #1553 nog niet gemerged, stop dan en meld dit. Behoud alle spelregels, moeilijkheid, randomisatie en memory-correcties uit #1553.

## Mockups

- `docs/g78-feedback-kinderen/mockup-01-spel-uitleg-memory-390.png` en `docs/g78-feedback-kinderen/mockup-01-spel-uitleg-memory-1280.png`
- HTML: `docs/g78-feedback-kinderen/mockup-01-spel-uitleg-memory.html`
- Huidige situatie (ter vergelijking): `docs/g78-feedback-kinderen/huidig-puzzel-schatkaart-memory-uitleg-390.png`, `docs/g78-feedback-kinderen/huidig-puzzel-schelpenrij-uitleg-390.png`, `docs/g78-feedback-kinderen/huidig-puzzel-vuurtorenlampen-uitleg-390.png`

## Wat moet er veranderen

1. Verwijder bij alle drie de groep 7/8-puzzels (Schelpenrij, Schatkaart en Vuurtorenlampen) de aparte uitlegpagina vóór het spel. Dat geldt ook voor de knop "Start de puzzel", de stappenlijst en de dubbele uitleg in de spelkaart.
2. Het spel staat **direct** op het scherm zodra het kind de puzzel opent. Het kind hoeft niet eerst op een startknop te drukken.
3. De bestaande kreeftcoach legt het spel in 1–2 zinnen uit. Gebruik dezelfde tekst voor de mobiele en desktopcoach en voor "Lees voor".
   - **Schelpenrij:** "Kijk goed naar de rij en zoek het patroon. Welke schelp hoort op de lege plek?"
   - **Schatkaart:** "Draai steeds twee kaarten om. Zijn ze hetzelfde? Dan heb je een paar. Vind alle paren!"
   - **Vuurtorenlampen:** "Kijk goed hoe de lampen oplichten en onthoud de volgorde. Tik de lampen daarna in dezelfde volgorde na."
4. Behoud "Overslaan", "Verder met de reis", de bestaande spelterugkoppeling en de bestaande knop om het lichtpatroon nog een keer te bekijken. Na afloop mag de bestaande afsluitende feedback verschijnen.

## Code

- `Jobsy.Web/Scholen/PupilPuzzelSsrHtml.cs`: render voor groep 7/8 geen `.ll-puzzle-intro` meer en render `.ll-puzzle-play` zonder `hidden`.
- `Jobsy.Web/wwwroot/js/leerling-journey-ssr.js`: de startknop (`bindPuzzleIntro`) maakt nu het spel zichtbaar en start Vuurtorenlampen. Initialiseer alle drie de spellen direct bij het laden en bij opnieuw betreden van de pagina, precies één keer (geen dubbele timers of klikhandlers).
- Verwijder de dubbele `.ll-puzzle__hint` uit de groep 7/8-spelkaart, zoals in de mockup. Controleer JavaScript die naar dit element verwijst; meldingen zoals "probeer nog eens" moeten blijven werken.
- `Jobsy.Core/Scholen/PupilJourneyTheme.cs` (`PuzzleIntroCoachKey`) en de bestaande lokalisatiebestanden: gebruik de nieuwe coachteksten. Verwijder alleen sleutels die nergens meer worden gebruikt.
- De HTML-mockup bevat de oude uitleg nog als verborgen element, omdat hij uit een opgeslagen pagina komt. In de app wordt die uitleg echt verwijderd.

## Tests

- Voor elk van de drie spellen: geen uitlegpagina en geen startknop, spel direct zichtbaar, juiste coach- en voorleestekst.
- Een kind kan elk spel direct spelen, overslaan en doorgaan; het resultaat wordt correct opgeslagen. Bestaande voortgang blijft werken.
- De tests van #1553 voor moeilijkheid, wisselende puzzels en memory blijven groen.
- Screenshots van alle drie de spellen op 390 en 1280 px.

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
