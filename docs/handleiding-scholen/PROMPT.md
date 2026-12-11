# Bouwprompt — Handleiding (PDF) in lerarenportaal en schoolbeheer

Model: composer-2.5, fast = false. Start vanaf `acceptatie`. Maak één PR naar `acceptatie` (nooit naar `main`). Niet mergen, niet deployen.

## Bronbestanden (staan op branch `docs/handleiding-scholen`)
- `docs/handleiding-scholen/TEXTS.md` — definitieve tekst. Niets herschrijven.
- `docs/handleiding-scholen/handleiding-leraar.pdf` en `handleiding-beheerder.pdf` — de goedgekeurde PDF's. Kopieer ze byte-voor-byte.
- `docs/handleiding-scholen/mockups/*-1280.png` en `*-390.png` — zo moet de knop eruitzien.

## Wat je bouwt
1. **Bestanden.** Zet de twee PDF's in `Jobsy.Api/Resources/Scholen/` (als Content, CopyToOutputDirectory). **Niet** in `wwwroot`: dan kun je de download niet loggen en zou iedereen het bestand kunnen ophalen.
2. **API.**
   - `GET api/teacher/handleiding.pdf` (rol Teacher) → `handleiding-leraar.pdf`.
   - `GET api/school/handleiding.pdf` (rol SchoolAdmin) → `handleiding-beheerder.pdf`.
   - Log elke download via het bestaande patroon (`IPersonalDataAccessLogger.LogAsync(new PersonalDataAccessEntry(...))`, net als `LogSchoolExportAsync` in `Jobsy.Infrastructure/Scholen/SchoolPortalService.cs` en `LogClassExportAsync` in `TeacherPortalService.cs`), met `SchoolId` van de gebruiker en `SchoolClassId: null`.
   - Resource-namen: `school.docs.handleiding-leraar-pdf` en `school.docs.handleiding-beheerder-pdf`, action `download`.
   - Voeg aan `Jobsy.Core/Scholen/SchoolDownloadLogLabels.cs` toe: `"Handleiding leraar (PDF) gedownload"` en `"Handleiding schoolbeheerder (PDF) gedownload"`.
3. **Web (proxy, zoals `TeacherCodeListFileEndpoints.cs` / `SchoolCodeListFileEndpoints.cs`).**
   - `GET /leraar/handleiding.pdf` → API, `Content-Disposition: attachment; filename="lobsy-handleiding-leraar.pdf"`.
   - `GET /school/handleiding.pdf` → API, filename `lobsy-handleiding-schoolbeheerder.pdf`.
   - `Cache-Control: no-store`.
4. **Knop.** Eén compacte knop `Handleiding (PDF)` (`class="btn-compact"`, `data-testid="handleiding-pdf"`), in de bestaande kaart **Lesbrief**, direct rechts naast `Lesbrief openen`, in een `sch-admin-toolbar` (flex, gap 8px, wrap):
   - leraar: `TeacherPortalReadOnlySsrHtml.BuildMaterialsBody` (`/leraar/klas/{id}/materiaal`), href `/leraar/handleiding.pdf`;
   - schoolbeheerder: `SchoolPortalSsrHtml.Materials` (`/school/materiaal`), href `/school/handleiding.pdf`.
   - Geen los blok, geen grote knop, geen nieuwe CSS als het kan. Label via `UiStringsScholen.cs`: `nl["School.Material.Handleiding"] = "Handleiding (PDF)";`.

## Tests (verplicht)
- Labels: `SchoolDownloadLogLabels.Describe` geeft de twee nieuwe teksten.
- API: leraar krijgt `application/pdf` (begint met `%PDF`) en er staat precies 1 logregel met de juiste resource, rol en `SchoolId`. Hetzelfde voor de schoolbeheerder. Leraar → beheerder-PDF: 403. Anoniem: geen toegang.
- Downloadlog op `/school/privacy` toont "Handleiding leraar (PDF) gedownload".
- SSR: beide materiaalpagina's bevatten precies één `data-testid="handleiding-pdf"` met de juiste href en de tekst `Handleiding (PDF)`.
- Bestand: de PDF's in `Resources/Scholen` zijn byte-gelijk aan die op de docs-branch (hash-test).
- Playwright-screenshots van beide pagina's op **390 en 1280 px**, in de PR.

## Kleine tekstcorrecties in de app

Dennis heeft vijf punten besloten. Pas precies deze teksten aan, letterlijk zoals hieronder. Verander verder niets aan gedrag of opmaak. Gevonden op `acceptatie` (commit `0473bcb`).

1. **Inlogpauze na te veel foute codes = een kwartier.**
   - `Jobsy.Core/Scholen/SchoolTodoBuilder.cs`, regel 79 (pagina `Te doen`, `/school/te-doen`):
     nu: `$"Veel foute codes bij klas {c.ClassName}. Inloggen staat 30 minuten op pauze."`
     nieuw: `$"Veel foute codes bij klas {c.ClassName}. Inloggen staat een kwartier op pauze."`
   - Dit is de enige plek in de app die bij deze inlogpauze "30 minuten" zegt. Andere "30 minuten"-teksten (bijvoorbeeld wachtwoord-reset, landing, groep 7/8 met 60 vragen) hebben hier niets mee te maken: laat die staan.
   - Let op: in de code duurt de klaspauze nu 30 minuten (`Jobsy.Core/Scholen/PupilLoginProtection.cs`, regel 40: `ClassPauseDuration = TimeSpan.FromMinutes(30)`). Verander die duur **niet** in deze PR; pas alleen de tekst aan en meld dit punt in de PR-beschrijving.

2. **MBO/HBO duurt ongeveer 45 tot 60 minuten.**
   - `Jobsy.Web/Localization/UiStringsScholen.cs`, regel 97 (klasformulier, `School.Class.SetNote.MboHbo.Body`):
     nu: `"5 testen (vakken, interesse, competentie, beroepen, werkwaarden) · ca. 50 minuten totaal."`
     nieuw: `"5 testen (vakken, interesse, competentie, beroepen, werkwaarden) · ongeveer 45 tot 60 minuten totaal."`

3. **Taalfout op het ouderstrookje-download (leerlingpagina van de leraar).**
   - `Jobsy.Web/Scholen/TeacherCodeDetailSsrHtml.cs`, regel 490:
     nu: `Ik bewaar dit bestand veilig en verwijder het als ik klaar bent.`
     nieuw: `Ik bewaar dit bestand veilig en verwijder het als ik klaar ben.`
   - Andere plekken met deze zin zeggen al "klaar ben". Laat die staan.

4. **Lesbrief: de schoolbeheerder bevestigt dat ouders zijn geïnformeerd (niet de leraar).**
   - `Jobsy.Web/wwwroot/docs/scholen/lesbrief-lobsy.html`, regel 17:
     nu: `<li>Bevestig dat ouders zijn geïnformeerd.</li>`
     nieuw: `<li>De schoolbeheerder bevestigt dat ouders zijn geïnformeerd.</li>`

5. **Help-tekst op `/school/leraren`: er is wel een rolkeuze.**
   - `Jobsy.Web/Help/PageHelpDocs.cs`, regel 674 (veld `HowItWorks` van `["/school/leraren"]`):
     nu: `"Nodig leraren uit, koppel eigen klassen en volg 2FA-status. Geen rolkeuze: altijd leraar."`
     nieuw: `"Nodig leraren uit, koppel eigen klassen en volg 2FA-status. Bij het uitnodigen kies je de rol: Leraar of Schoolbeheerder."`
   - Het uitnodigformulier heeft een veld **Rol** met de keuze Leraar / Schoolbeheerder (`Jobsy.Web/Scholen/SchoolPortalSsrHtml.cs`, rond regel 855).

**Tests voor deze correcties:** voeg kleine tests toe die de vijf nieuwe teksten controleren. Pas tests aan die de oude tekst verwachten, maar maak geen guard-test zwakker. Maak van de twee materiaalpagina's én van de vijf gecorrigeerde plekken screenshots op **390 en 1280 px** en zet ze in de PR.

## Regels
- Geen wijzigingen in workflows. Geen guard-tests zwakker maken. Geen `.gz` in de diff.
- Bump asset-versies met `update-asset-versions.py` als je CSS of JS wijzigt.
- Release-build 0 warnings, `dotnet format whitespace` schoon.
- Gebruik nergens echte leerlingcodes of accounts.
