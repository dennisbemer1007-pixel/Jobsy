# Scholenkant — fixes voor alle 27 bevindingen uit de review van 9 december 2026

Bron: review-Page "Review scholenkant Lobsy (groep 7/8)" (code op `acceptatie` commit 3b39506 + acceptatie.lobsy.nl, 9-12-2026).
Opdracht van Dennis: **"fix alle bevindingen"**. Niets is weggelaten: elke bevinding staat hieronder bij precies één PR (bij L3 en L8 is de bevinding over twee PR's verdeeld; dat staat erbij).

Alle Nederlandse teksten in deze map zijn definitief en zijn met maximale zorg geschreven (B1). De bouwagent neemt ze **letterlijk** over.

## Volgorde (één cloud agent tegelijk, Composer 2.5, nooit Fast)

| PR | Bestand | Onderwerp | Status |
|---|---|---|---|
| A | `PROMPT-A.md` | Eerlijke uitkomst: ouder-pdf, droombaan, Dit ben jij, matching + codelijst-404 | klaar om te starten |
| B | `PROMPT-B.md` | Privacy: oudercode op /ouder + ouderbrief die klopt | H5 besloten door Dennis (aparte oudercode). **H4: wacht op bevestiging van optie 1** (zie hieronder) |
| C | `PROMPT-C.md` | Leraar- en schoolportaal: export, leraren, logboek, taal, contrast, pdf-tags | klaar na B |
| D | `PROMPT-D.md` + `dag-als-b1.json` | "Een dag als …" voor kinderen in B1 | klaar na C |
| E | `PROMPT-E.md` | Reis-details: pauze-eiland, schelpenpuzzel, lampenpuzzel, knop Vorige, namen per wereld | klaar na D |
| F | `PROMPT-F.md` | Opruimen code (grote bestanden), geen gedrag veranderen | als laatste, optioneel moment |

Planning met LOB-13 / LOB-14: g78-3 (80 vragen, `docs/g78-3-vragenlijst-80`) en de LOB-14-PR's (welkomstscherm, vraagscherm, pauze-eiland, puzzels, beroepstegels) staan al in de rij. Alle fixes hier moeten werken voor **g78-2** en mogen **g78-3 niet blokkeren**: nooit vaste id-reeksen (9001–9060), nooit `new PupilQuestionBankG78V2()` in nieuwe code, altijd de vragenset van de **sessie** via de registry. Als een LOB-14-PR eerder komt dan D of E, mag de parent die punten daar in meenemen; dan vervalt dat deel van D/E.

## Overzicht: elke bevinding → PR

| # | Ernst | Bevinding (kort) | PR |
|---|---|---|---|
| K1 | Kritiek | Ouder-pdf toont oude vragen, Nee/Soms en ruwe sleutel `Leerling.G78.Answer.Yes` | A |
| K2 | Kritiek | Verzonnen uitkomsten bij neutrale antwoorden; "Past echt bij jou" onder 70% | A |
| H1 | Hoog | Uitleg per beroep zegt "kwam niet naar voren" terwijl paspoort "goed in Doorzetten" zegt | A |
| H2 | Hoog | "Dit heb je al": dubbele regel, "Netjes" op verkeerde schaal | A |
| H3 | Hoog | Eén hobby-klik = +25,5 punt (aan/uit) | A |
| H4 | Hoog | Ouderbrief belooft "schoolbeheerder ziet totalen", maar ziet per code | B (optie 1, wacht op bevestiging) |
| H5 | Hoog | Alleen de leerlingcode opent /ouder met alle antwoorden | B (besloten: aparte oudercode) |
| H6 | Hoog | "Codelijst printen" en "Download CSV" bij leraar → 404 | A |
| H7 | Hoog | "Een dag als": Engelse ESCO-tekst, jargon, tijden door elkaar, geen huisstijl | D |
| M1 | Middel | "Meest plezier in" klopt niet met wat het kind invulde | A |
| M2 | Middel | Pauze-eiland stap 1: "+ Iets anders" doet niets | E |
| M3 | Middel | Klasoverzicht-CSV in het Engels, RAS, interne sleutel; voorbeeld leeg | C |
| M4 | Middel | Leraren blijven "Uitgenodigd" na inloggen | C |
| M5 | Middel | Downloadlogboek technisch en Engels | C |
| M6 | Middel | Lege blokken op Dit ben jij | A |
| M7 | Middel | Droombaan 1280: i-knop over het label, uitleg 11px | A |
| M8 | Middel | Droombaan-check 390: kaart en ballon 15px te breed | A |
| L1 | Laag | Schelpenpuzzel: 5 knoppen, 3 soorten, geen namen | E |
| L2 | Laag | Knop Vorige uitgeschakeld maar ziet er actief uit | E |
| L3 | Laag | Taalfouten (enkel/meervoud), "/ouder", "beroepentest" | A (leerlingteksten "beroepentest"), B ("/ouder"-zinnen), C (leraar/school enkel-meervoud) |
| L4 | Laag | Contrast onder WCAG AA; tabel niet met toetsenbord te scrollen | C |
| L5 | Laag | Pdf's niet getagd | C |
| L6 | Laag | Lampenpuzzel begint opnieuw zonder uitleg | E |
| L7 | Laag | Sterrenkust/Eilandtuin gebruiken zee-namen; namen niet gelijk | E |
| L8 | Laag | Grote bestanden; vragenbank 14× opnieuw; geen contracttest | A (één bron per sessie + contracttests), F (bestanden opsplitsen) |
| L9 | Laag | "Ongeveer 30 minuten" klopt niet (gemeten 50 min) | B (ouderbrief + lesbrief) |
| L10 | Laag | 404-pagina toont kandidaat-knoppen aan medewerkers | A |

Telling: 2 K + 7 H + 8 M + 10 L = 27. Allemaal toegewezen.

## Advies H4 (ouderbrief tegenover wat de schoolbeheerder ziet)

**Advies: optie 1 — de schoolbeheerder ziet per code alleen de voortgang (Klaar / Bezig / Nog niet gestart). Uitkomsten (interesses, drijfveer, droombaan) ziet de schoolbeheerder alleen als totaal per klas, vanaf 5 afgeronde tests.**

Waarom:
- De schoolbeheerder (directie, ib'er) heeft geen uitkomst per kind nodig om zijn werk te doen; de leraar wel. Minder zien is beter (AVG: dataminimalisatie, privacy by design).
- De belofte in de ouderbrief ("totalen vanaf 5") wordt dan waar. Ouders hoeven niets nieuws te lezen dat onrustig maakt.
- Het past bij de bestaande grens van 5 die al overal in Lobsy zit.
- Nadeel: de "Per code (CSV)" van de schoolbeheerder bevat daarna alleen code + status. Wie uitkomsten per kind nodig heeft, vraagt het aan de leraar.

Optie 2 (niet geadviseerd): alles laten zoals het is en de brief eerlijk maken. De tekst daarvoor staat in `PROMPT-B.md`, bijlage B2. Kiest Dennis optie 2, dan vervangt de parent in PROMPT-B stap 2 door bijlage B2 vóór de start.

## Besluit H5 (Dennis, 9-12-2026)

Aparte oudercode per leerling. /ouder vraagt de leerlingcode **én** de oudercode. De oudercode staat op een ouderstrookje dat de leraar print en meegeeft. Details en teksten: `PROMPT-B.md`.

## Gate (geldt voor elke PR)

- Release build: 0 warnings.
- `dotnet format whitespace` schoon.
- `quality` en `e2e-functional` groen.
- 0 nieuwe unit-test-fouten ten opzichte van de `acceptatie`-baseline (de test-job heeft daar 37 bekende fouten).
- Asset-version-manifest bijgewerkt met `python3 Jobsy.Tests/update-asset-versions.py` als er css/js verandert.
- Geen wijzigingen in `.github/workflows/`.
- Guard-tests niet afzwakken (niet verwijderen, niet overslaan, geen lagere grenzen).
- Screenshots op 390 en 1280 px in de PR-body.
- PR naar `acceptatie`. **Niet mergen.** Merge alleen na een expliciet ja van Dennis.

## Harde regels (in elke prompt herhaald)

- Alleen eigen feiten van het kind. Nooit iets verzinnen. Geen signaal → "Dat weet ik nog niet" / "Hier weet ik nog niet genoeg over".
- Leerling en ouder zien nooit een percentage, alleen het mini-metertje. De leraar ziet wel percentages.
- Elke download wordt gelogd.
- Nederlands op B1-niveau, geen vaktaal.
- Huisstijl: crème en lichtgoud met dunne lijnen; #0a2044 alleen voor koppen en kleine accenten.
- De kreeft staat rechtsonder en bedekt op mobiel geen knoppen of invoervelden.
- Nooit een wachtwoord, sleutel of geheim in code, logs, PR-tekst of screenshots.
