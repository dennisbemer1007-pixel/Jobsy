# PROMPT B — Privacy: oudercode op /ouder + ouderbrief die klopt

> **Status:** H5 is decided by Dennis (9-12-2026): separate parent code per pupil; /ouder asks pupil code + parent code.
> H4: Step 2 implements **option 1 (recommended)**. The parent agent confirms option 1 with Dennis before launching. If Dennis picks option 2, replace Step 2 by Appendix B2 before launch.

## Pointer prompt (paste this in Cursor)

```
Repo dennisbemer1007-pixel/Jobsy, base branch `acceptatie`, model Composer 2.5 (no Fast).
Read docs/scholen-review-fixes/PROMPT-B.md on branch docs/scholen-review-fixes and do exactly that.
Fix review findings H5 (oudercode), H4 (ouderbrief vs schoolbeheer), L9 (duur) and the B-part of L3 ("/ouder"-zinnen).
Copy every Dutch text literally. Security first: hash the parent code, rate-limit, log downloads.
Open one PR into `acceptatie` with screenshots at 390/1280 px. Do not merge.
```

---

Findings covered: **H5, H4, L9, L3 (pupil/teacher "/ouder" sentences)**. Also fixes the known "ouderbrief zegt 60 vragen" (count must follow the question set).

## Step 0 — Read first

- `Jobsy.Core/Entities/Scholen/PupilCode.cs` (`CodeLookupHash`, `CodeProtected`), `IPupilCodeService`, `PupilCodeFormat`
- `Jobsy.Infrastructure/Scholen/ParentPassportService.cs` (`OpenSessionAsync`, `ResolveCodeAsync`, `CreatePrincipal`), `IParentPassportLoginProtection`
- the /ouder page (search `Ouder.` keys and the parent login endpoint/SSR)
- `Jobsy.Web/Scholen/TeacherPortalReadOnlySsrHtml.cs` (`BuildMaterialsBody`), teacher code detail page, codelijst PDF renderer
- `Jobsy.Infrastructure/Scholen/SchoolPortalService.cs` (`OuderbriefTemplate`, Resultaten per code, `school.export.per-code-csv`)
- `Jobsy.Core/Scholen/PupilSessionDuration.cs`, `Jobsy.Web/wwwroot/docs/scholen/lesbrief-lobsy.html`
- `UiStringsScholen.cs` keys `School.Parents.LetterPrivacy` (~582) and the pupil line (~577), `PupilVerhaalCopy.cs` ~295–298

## Step 1 — H5: separate parent code

### Data and security
1. Add to `PupilCode`: `ParentCodeHash` (HMAC-SHA256 of the normalized parent code, same key handling as `CodeLookupHash` but a **different purpose/salt**), `ParentCodeProtected` (Data Protection, purpose `Scholen.ParentCode`, for reprint), `ParentCodeVersion` (int, starts at 1). EF migration; nullable for existing rows.
2. Format: 8 characters from the same unambiguous alphabet as pupil codes, shown as `XXXX-XXXX`. Normalize like pupil codes (case-insensitive, ignore spaces and dashes).
3. Generate a parent code when a pupil code is created. Existing codes without one: generate lazily the first time the ouderstrookjes PDF is built for that class (never at login). A code without a parent code **cannot** be opened on /ouder.
4. Login: find the code by pupil-code hash, then compare the parent-code hash in constant time (`CryptographicOperations.FixedTimeEquals`). One generic error for every failure (wrong pupil code, wrong parent code, missing parent code, expired). Never reveal which part was wrong.
5. Rate limiting: keep the existing 10 failures / 15 min per client IP. Add per pupil code: after 10 wrong parent codes within 24 h, parent login for that code pauses for 1 hour (same cooldown message).
6. The parent principal carries `ParentCodeVersion`; `ResolveCodeAsync` rejects a session whose version no longer matches. All existing parent sessions become invalid after deploy.
7. Never log codes (pupil or parent) in plain text.

### /ouder page (Dutch, literal; parents are addressed with "u")
- Field 1 label: "Leerlingcode" — hint: "Deze code gebruikt uw kind in de klas."
- Field 2 label: "Oudercode" — hint: "Deze code staat op het ouderstrookje dat u van school kreeg."
- Button: "Bekijk het paspoort"
- Generic error: "Deze codes kloppen niet of horen niet bij elkaar. Kijk ze nog eens goed na. Lukt het niet? Vraag de leraar van uw kind om hulp."
- Keep the existing cooldown text.
- Both fields: `autocomplete="off"`, `inputmode="text"`, `autocapitalize="characters"`, visible labels, errors linked with `aria-describedby`. 390 px: fields and button not covered by the lobster.

### Ouderstrookjes PDF (teacher, per class)
- New download on "Codelijst & lesbrief" and on "Exporteren", same confirm checkbox + `?confirmed=1` flow as the code list, **logged** as `school.export.ouderstrookjes-pdf`.
- A4, 8 strips per page with dashed cut lines, one strip per code in code-list order. No pupil name stored or printed by Lobsy.
- Strip text (literal; `{…}` are values):
  - Title: "Ouderstrookje Lobsy"
  - "Naam van het kind (schrijft de leraar erop): ______________________"
  - "Met deze twee codes kunt u thuis het Lobsy-paspoort van uw kind bekijken."
  - "Leerlingcode: {leerlingcode}"
  - "Oudercode: {oudercode}"
  - "Ga naar lobsy.nl/ouder en vul allebei de codes in."
  - "Deel de oudercode niet met anderen. De codes werken tot {verwijderdatum}. Daarna worden de gegevens verwijderd."
- Card on "Codelijst & lesbrief":
  - Heading: "Ouderstrookjes (PDF)"
  - Text: "Print de strookjes en geef elk kind er één mee naar huis, in een dichte envelop. Op elk strookje staan de leerlingcode en een geheime oudercode. Alleen met allebei de codes kan een ouder het paspoort zien."
  - Button: "Ouderstrookjes downloaden"
  - One-time notice for classes created before this PR (show while any code in the class has never had its strip printed): "Nieuw: ouders hebben nu ook een oudercode nodig. Print de ouderstrookjes en geef ze mee naar huis."

### New parent code for one pupil (teacher code detail)
- Button: "Nieuwe oudercode maken"
- Confirm pop-up: title "Nieuwe oudercode maken?" — text "De oude oudercode werkt daarna niet meer. Print daarna een nieuw ouderstrookje voor deze leerling." — buttons "Ja, maak een nieuwe oudercode" / "Annuleren".
- Increments `ParentCodeVersion` (old parent sessions end). Logged as `school.parent-code.reset`.
- After reset, offer: "Ouderstrookje van deze leerling downloaden" (single strip PDF, confirm flow, logged as `school.export.ouderstrookje-pdf`).

### L3 (B-part): sentences that mention /ouder
- Pupil (`UiStringsScholen` ~577 and `PupilVerhaalCopy` ~295): "Je ouders kunnen thuis ook je paspoort en je antwoorden bekijken. Daarvoor krijgen ze een eigen strookje van school."
- Pupil variant without answers (`PupilVerhaalCopy` ~298): "Je ouders kunnen thuis ook je paspoort bekijken. Daarvoor krijgen ze een eigen strookje van school."
- Teacher line (~580): "De leraar van de klas ziet het volledige verhaal. Ouders zien alleen hun eigen kind, met de leerlingcode én de oudercode."

### Tests
Correct pair → 200; correct pupil code + wrong parent code → generic error, failure counted; code without parent code → generic error; per-code lock after 10 failures; reset invalidates old parent session; strip PDF contains no name and is logged; no parent code in any log line.

## Step 2 — H4: option 1 (recommended) — school admin sees per code only progress

1. Schoolbeheer › Resultaten › "Per code": columns **Code** and **Status** only ("Afgerond", "Bezig", "Nog niet gestart" — same words as today). Interesses, drijfveer and droombaan are shown only in "Totalen per klas", from 5 completed tests (existing rule).
2. Lead text on that page: "Per code zie je alleen of de test klaar is. Uitkomsten zie je als totaal per klas, vanaf 5 afgeronde tests. Namen zie je hier nooit."
3. "Per code (CSV)" for the school admin: columns `code;status` only. Still behind the confirm checkbox and logged (`school.export.per-code-csv`).
4. The teacher's own pages and exports are **unchanged** (the teacher keeps outcomes per code and percentages).
5. `School.Parents.LetterPrivacy` = "Ouders bekijken het paspoort en de antwoorden van hun eigen kind op lobsy.nl/ouder. Daarvoor hebben ze de leerlingcode én de oudercode nodig. Die staan op het ouderstrookje. De leraar ziet de uitkomsten per code. De schoolbeheerder ziet per code alleen de voortgang, en uitkomsten als totaal vanaf 5 leerlingen."
6. Tests: school admin per-code page and CSV contain no interest/value/dream-job data; class totals still hidden below 5.

## Step 3 — New ouderbrief (H4 + L9 + "60 vragen")

`OuderbriefTemplate.For(...)` takes the question-set **def** (or item count) instead of a hard-coded count. Groep 7/8 letter (literal; `{regel}` = count line below):

```
Beste ouder(s)/verzorger(s),

Op school gaan we werken met Lobsy. Dat is een online ontdekkingsreis. Uw kind ontdekt wat het leuk vindt, wat het belangrijk vindt en welke beroepen daarbij kunnen passen. {regel}

Belangrijk:
• Lobsy bewaart geen namen. Iedere leerling krijgt een code van school. Alleen de school weet welke code bij welke naam hoort.
• Er is geen kunstmatige intelligentie op de gegevens van uw kind. Er zijn geen vacatures, geen reclame en geen contact met werkgevers.
• De school is verantwoordelijk voor de gegevens (verwerkingsverantwoordelijke). Lobsy verwerkt de gegevens in opdracht van de school (verwerker).
• Wie ziet wat?
  – Uw kind ziet zijn eigen uitkomst. Daarin staan geen cijfers of percentages.
  – U ziet thuis het paspoort en de antwoorden van uw eigen kind. Daarvoor heeft u de leerlingcode én de oudercode nodig. Die staan op het ouderstrookje dat u van school krijgt.
  – De leraar van de klas ziet per code de voortgang en de uitkomst. Daarbij ziet de leraar ook hoe goed een beroep past, in procenten.
  – De schoolbeheerder ziet per code alleen of de test klaar is. Uitkomsten ziet de schoolbeheerder alleen als totaal per klas, vanaf 5 afgeronde tests.
• De gegevens van uw kind worden na het schooljaar automatisch verwijderd (standaard op 31 juli). Anonieme totalen vanaf 5 leerlingen kunnen voor rapportage bewaard blijven.

Bezwaar: wilt u niet dat uw kind meedoet, of wilt u de gegevens laten verwijderen? Neem dan contact op met school. De school kan de code van uw kind direct laten verwijderen.

Met vriendelijke groet,
Schoolleiding
```

Count lines (L9; duration measured at ~50 min in 2 tests — to be re-checked in the pilot):
- g78-1 / g78-2 (60 items): "Uw kind beantwoordt 60 korte vragen. Dat duurt ongeveer 45 minuten."
- g78-3 (80 items): "Uw kind beantwoordt 80 korte vragen. Dat duurt ongeveer 45 tot 60 minuten."
- Derive the number from the def's item count; choose the duration text by count (≤ 60 → first, > 60 → second).

VO letter: keep its current text, but replace its school-admin bullet with: "• De schoolbeheerder ziet per code alleen of de test klaar is. Uitkomsten ziet de schoolbeheerder alleen als totaal per klas, vanaf 5 afgeronde tests."

`PupilSessionDuration.Groep78` = "ongeveer 45 minuten". Lesbrief (`lesbrief-lobsy.html`), groep 7/8 line: "Groep 7/8: ongeveer 45 minuten. Plan een heel lesuur in. Sommige kinderen hebben wat meer tijd nodig." (VO line unchanged.)

Test: letter for a g78-2 class says "60 korte vragen", for a g78-3 def "80 korte vragen" (use a fake def with 80 items if g78-3 is not merged yet); no "30 minuten" left in the Groep78 letter/lesbrief.

## Screenshots (390 and 1280)
/ouder with two fields + error state, ouderstrookjes PDF page 1 (PNG), teacher Codelijst & lesbrief with the new card, code detail with the reset pop-up, school admin Resultaten per code, Privacy page with the new ouderbrief.

---

## Appendix B2 — only if Dennis chooses option 2 (keep per-code view for the school admin)

Skip Step 2.1–2.4. Use this school-admin bullet in both letters instead of the option-1 bullet:
"– De schoolbeheerder ziet per code de voortgang en een korte uitkomst: de interesses, de belangrijkste drijfveer en de droombaan. Totalen per klas ziet de schoolbeheerder vanaf 5 afgeronde tests."
and `School.Parents.LetterPrivacy` ends with: "De leraar ziet de uitkomsten per code. De schoolbeheerder ziet per code de voortgang en een korte uitkomst."

## Gate (must all pass before you mark the PR ready)

1. Release build with **0 warnings** (`dotnet build -c Release`).
2. `dotnet format whitespace --verify-no-changes` is clean.
3. CI jobs `quality` and `e2e-functional` are green.
4. Unit tests: **0 new failures** compared with the `acceptatie` baseline. The test job has **37 known failures** on `acceptatie`; list in the PR body which failures you see and prove none of them is new (same test names as on base).
5. If any css/js changed: run `python3 Jobsy.Tests/update-asset-versions.py` and commit the updated manifests.
6. **No edits** under `.github/workflows/`.
7. **Do not weaken guard tests**: do not delete, skip, `[Fact(Skip=…)]`, or loosen thresholds of existing tests. If a test asserts an old spec that this prompt changes on purpose (e.g. old weights or old texts), update the expectation to the new spec and list each such change in the PR body under "Bewust aangepaste tests".
8. Screenshots at **390 px and 1280 px** of every changed screen in the PR body.
9. Open the PR against **`acceptatie`**. **Do not merge. Do not deploy.**
10. Never print, log, commit or screenshot a password, token, key or other secret. Do not use any real staff session.

## Hard rules (always)

- Texts may only use the pupil's **own facts** (answers, chosen hobbies, subject scores, chosen job). Never invent. No signal → say so ("Dat weet ik nog niet" / "Hier weet ik nog niet genoeg over").
- Pupils and parents **never** see a percentage; only the mini-meter. Teachers do see percentages.
- **Every download is logged.**
- Dutch at **B1** level, no jargon, no English words in pupil/parent UI.
- House style: soft cream / light-gold areas with thin lines; `#0a2044` only for headings and small accents (no large dark-blue blocks).
- The lobster coach sits bottom-right and must not cover buttons or input fields on mobile.
- Question set: always resolve the definition from the **session's pinned scoring version** via `IPupilQuestionSetRegistry` (g78-1, g78-2 now; g78-3 with 80 items is coming on `docs/g78-3-vragenlijst-80`). Never hard-code item ranges like 9001–9060, never `new PupilQuestionBankG78V2()` in new code, never pick a bank by item id alone (v1, v2 and v3 share ids).

**Language rule:** these instructions are English. Every Dutch text in quotes is final and must be copied **literally** (same words, punctuation, capitals, quotes). Do not rephrase or "improve" it.
