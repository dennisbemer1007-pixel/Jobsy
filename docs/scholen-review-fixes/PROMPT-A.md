# PROMPT A — Eerlijke uitkomst (ouder-pdf, droombaan, Dit ben jij, matching) + codelijst-404

## Pointer prompt (paste this in Cursor)

```
Repo dennisbemer1007-pixel/Jobsy, base branch `acceptatie`, model Composer 2.5 (no Fast).
Read docs/scholen-review-fixes/PROMPT-A.md on branch docs/scholen-review-fixes and do exactly that.
Fix review findings K1, K2, H1, H2, H3, H6, M1, M6, M7, M8, L10 and the A-parts of L3 and L8.
Copy every Dutch text literally. Write the failing tests first, then fix.
Open one PR into `acceptatie` with screenshots at 390/1280 px. Do not merge.
```

---

Findings covered: **K1, K2, H1, H2, H3, H6, M1, M6, M7, M8, L10, L3 (pupil text "beroepentest"), L8 (one source per session + contract tests)**.
Evidence (review of 9-12-2026): parent PDF shows v1 questions with "Nee/Soms/Best wel" and the raw key `Leerling.G78.Answer.Yes`; an all-"Allebei even" pupil gets "Dit zijn 5 beroepen die goed bij jou passen"; every job's why-panel says "dit kwam in je antwoorden niet naar voren" while the passport says "goed in Doorzetten"; "Je zorgt graag voor anderen" twice; one hobby click = +25.5 points; teacher "Codelijst printen" → 404.

## Step 0 — Read first

- `Jobsy.Core/Scholen/QuestionSets/PupilQuestionSetRegistry.cs` (`ForClass`, `GetGroep78`, `FindByItemId` — v1 and v2 share ids 9001–9060, so `FindByItemId` always returns v1 for G78)
- `Jobsy.Core/Scholen/PupilG78SessionVersions.cs`, `PupilG78ScoringVersions.cs`, `PupilG78ContrastAnswerPhrases.IsContrastSession`
- `Jobsy.Infrastructure/Scholen/ParentPassportService.cs` (line ~186: `_registry.ForClass(code.SchoolClass)` **without** the session version → v1 bank and v1 labels = root cause of K1; also check that `ResolveCodeAsync` includes `Progress`)
- `Jobsy.Core/Scholen/PupilPassport/ParentPassportAnswersBuilder.cs`, `ParentPassportAnswersPdfModel.cs`, `ParentPassportAnswersPdfCopy.cs` and the QuestPDF renderer for the answers PDF
- `Jobsy.Core/Scholen/PupilG78CompetenceFromAnswers.cs`, `PupilG78JobMatchExplanation.cs`, `PupilG78MiniMeter.cs`, `PupilDreamJobFit.cs`, `PupilDreamJobRoutes.cs`, `PupilVerhaalCopy.cs` (`LeerlingDroom.Need.*`)
- `Jobsy.Core/Scholen/PupilG78CareerScoring.cs`, `Matching/PupilCareerMatchWeights.cs`, `Matching/PupilCareerMatchSelection.cs`, `PupilG78JobSuggestions.cs`
- `Jobsy.Web/Scholen/PupilDroombaanSsrHtml.cs` (`BuildJobPickList` fills up to 5 with `Story.JobIdeas` and `FallbackJobPicks`; `ResolveJobPickMiniMeter` gives fillers a meter label) and `PupilGroep78MockHtml.cs`
- `Jobsy.Core/Scholen/PupilG78StorySummaries.cs` (`BuildVakStoryNames`, `TopValueSummary`, `TopCultureSummary`, "beroepentest" lines ~226), `Jobsy.Web/Scholen/PupilDitBenJijSsrHtml.cs`
- `Jobsy.Web/Scholen/TeacherPortalReadOnlySsrHtml.cs` (`BuildMaterialsBody`), `Jobsy.Web/Hosting/TeacherCodeListFileEndpoints.cs` (returns 400 when `confirmed=1` is missing; the error pipeline turns that into a 404), `Jobsy.Web/wwwroot/js/teacher-export.js` (existing confirm-checkbox flow on Exporteren)
- `Jobsy.Web/Hosting/ErrorPagesExtensions.cs`, `ErrorResponse.cs`, `Jobsy.Web/Localization/UiStringsStatus.cs` (404 buttons)

## Step 1 — One source per session (L8 part A, prerequisite for K1/H1)

1. Add one helper, e.g. `PupilSessionQuestionSet.Resolve(IPupilQuestionSetRegistry registry, PupilCode code)` (or a method on the registry), that returns the `PupilQuestionSetDef` for **this session**: G78 → `PupilG78SessionVersions.Resolve(code, contrastFlag)` → `registry.ForClass(class, version)`; other sets → `registry.ForClass(class)`. For finished sessions the pinned `Progress.QuestionScoringVersion` / `Result.ScoringVersion` wins; never fall back to v1 when a version is pinned.
2. Use it in `ParentPassportService` (answers PDF and passport), and in every code path you touch in this PR (droombaan explanation, mini-meter, story summaries).
3. Replace `new PupilQuestionBankG78V2()` / `new PupilQuestionBank()` inside `PupilG78CompetenceFromAnswers` and `PupilG78JobMatchExplanation` by the bank of the resolved def (pass the def or the bank in). Static readonly cached banks are fine where a def cannot be passed, but they must be chosen by **session version**, never by item id.
4. `FindByItemId` must not be used to decide the version for G78. If a caller still needs it, give it the version. Leave a `// g78-3: resolved by session version` comment where you change this.

## Step 2 — K1: parent answers PDF follows the session's question set

1. `ParentPassportAnswersBuilder.Build(def, answersJson)` gets the **session** def (Step 1).
2. For A/B items (def uses `Leerling.G78.Contrast.Answer.*` labels / items with `TextKeyA` and `TextKeyB`), each item in the PDF shows both sentences and the choice:
   - line 1: `A: {tekst A}`
   - line 2: `B: {tekst B}`
   - line 3: `Gekozen: {label}` where label is one of "Veel meer A", "Een beetje meer A", "Allebei even", "Een beetje meer B", "Veel meer B".
   For v1 (Likert) sessions keep today's layout (question + chosen label).
3. Never show a raw key. If a label or text key cannot be resolved, skip that item and log a warning (no key in the PDF). Add a guard test: no string in the PDF model matches `^[A-Z][A-Za-z0-9]*(\.[A-Za-z0-9]+)+$`.
4. New Dutch PDF copy for A/B sessions (`ParentPassportAnswersPdfCopy`, add keys; keep the v1 copy for v1 sessions):
   - Header: "ANTWOORDEN VAN UW KIND"
   - Intro: "Bij elke vraag zag uw kind twee zinnen: A en B. Uw kind koos welke zin het beste past. Hieronder ziet u per vraag beide zinnen en wat uw kind koos. Er staan geen scores of percentages bij."
   - Scale line (under the intro): "De keuzes waren: Veel meer A · Een beetje meer A · Allebei even · Een beetje meer B · Veel meer B."
   - AnswerLabel: "Gekozen"
   - Footer: "Dit is geen cijfer en geen schooladvies. Lobsy bewaart geen namen. De antwoorden worden na dit schooljaar verwijderd."
5. Order: by world, then in the order the pupil saw the items (the def's bank order). Include every item the pupil answered (g78-3 control items too — they were real questions).
6. Tests: build the PDF model for (a) a g78-2 session with 60 answers and (b) a g78-1 session. Assert for (a): first item contains "A: Ik merk het eerst als iemand in de groep stil of verdrietig is." and a "Gekozen: …" line matching the stored value; no "Nee", "Soms", "Best wel"; no raw key. Assert for (b) unchanged v1 output.

## Step 3 — H1: why-panel uses the real answers

1. Write the failing test first: a g78-2 session with 60 A/B answers (mixed sides) through `PupilG78JobMatchExplanation.Build(...)` for "bioloog" must produce at least one "je gaf aan dat …" line and **no** "dit kwam in je antwoorden niet naar voren".
2. Find and fix the root cause. Suspects, check in this order: (a) `progress` is null or not included where `JobSuggestions`/mini-meter are built for the droombaan page (`PupilPortalService` ~line 1084, `PupilG78ScoringSnapshot.ToEntities`); (b) `IsContrastSession` false because the pinned version is not on the snapshot; (c) `ParseAnswers` uses the wrong bank so no ids match. Fix the cause, not the symptom.
3. Reflection texts (replace in `PupilG78CompetenceFromAnswers`; Dutch literal, lower-case start because they follow "Job asks X — "):
   - pupil chose the matching side (effective ≥ 4): keep "je gaf aan dat {clause}"
   - pupil answered "Allebei even" on all evidence items: "hierover koos je 'Allebei even'."
   - pupil leaned to the other side: "dit kwam minder naar voren in je antwoorden."
   - no answered evidence item / no answers: "hierover weet ik nog niet genoeg."
   The sentence "dit kwam in je antwoorden niet naar voren." must no longer exist anywhere.
4. Consistency rule (test it): if the passport/Dit ben jij shows competence X under "Hier ben ik goed in", no why-panel line whose need maps to X may say "minder naar voren" or "weet ik nog niet". Same input → same verdict on every screen. Put the verdict in one function and call it from passport, why-panel, "Dit heb je al" and mini-meter.

## Step 4 — H2: "Dit heb je al" without doubles or wrong scales

1. Labels follow the **signal**, not the job. In `PupilDreamJobRoutes` replace:
   - every `N("Netjes", CompetenceResultaat)` → `N("Plannen", CompetenceResultaat)`
   - every `N("Netjes", ValueAchievement)` and `N("Doorzetten", ValueAchievement)` and `N("Doorzetten", CompetenceResultaat)` → `N("Afmaken", ValueAchievement)` resp. `N("Plannen", CompetenceResultaat)`
   - `N("Netjes", ValueStability)` → `N("Betrouwbaar", ValueStability)`; `N("Netjes", CompetenceInnovatie, …)` → `N("Nieuw", CompetenceInnovatie, …)`
   - every need on `ValueConnection` (now labelled "Zorgen" or "Helpen") → `N("Verbinding", ValueConnection)`
   - "Doorzetten" is reserved for `CompetenceStress` (that is what the passport calls Stressbestendigheid).
2. New texts in `PupilVerhaalCopy` (add; remove `LeerlingDroom.Need.Netjes*` if no longer used):
   - `LeerlingDroom.Need.Plannen` = "Je plant je werk goed"
   - `LeerlingDroom.Need.Plannen.Next` = "Maak een lijstje voordat je aan een taak begint"
   - `LeerlingDroom.Need.Afmaken` = "Je maakt af waar je aan begint"
   - `LeerlingDroom.Need.Afmaken.Next` = "Maak een lastige taak helemaal af"
   - `LeerlingDroom.Need.Verbinding` = "Je vindt contact met anderen belangrijk"
   - `LeerlingDroom.Need.Verbinding.Next` = "Vraag eens hoe het met een klasgenoot gaat"
   - only if missing: `LeerlingDroom.Need.Betrouwbaar` = "Je bent betrouwbaar", `.Next` = "Kom je afspraken na"
3. De-duplicate: within one job, the "Dit heb je al" list and the "Wat je nog kunt leren" list never show the same sentence twice (dedupe on the final text).
4. "Dit heb je al" and the why-panel use the same verdict function from Step 3.4. Test: dierenverzorger has no duplicate line; no job shows "Je werkt netjes".

## Step 5 — K2 + H3: only real matches, graded hobby part

### 5a. Scoring (H3)

Change `PupilCareerMatchWeights` (G78 only; MBO weights unchanged):

| Part | Now | New |
|---|---|---|
| Riasec (60 questions) | 0.45 | **0.55** |
| Vakken | 0.25 | **0.25** |
| Hobby's (pauze-eiland) | 0.30 | **0.20** |

`JobChipFit` becomes graded (constants in `PupilCareerMatchWeights`):
- no likes, or likes but none fits the job: **0.40** (today 0.25 / 0.15 — clicking must never score lower than not clicking)
- exactly 1 chosen hobby fits the job: **0.75**
- 2 or more chosen hobbies fit the job: **1.00**

Effect of one hobby click: max **+7 points** (today +25.5). Threshold stays **70%**. Worked examples (riasecFit, subjectFit → score):

| Profile | Today: no click / 1 click | New: no click / 1 click / 2 clicks |
|---|---|---|
| Neutral (0.50, 0.50) | 39.5 / **65** | 48 / 55 / 60 — never ≥70 ✔ |
| Mild (0.65, 0.60) | 48.75 / **74.25 ✔ passes on one click** | 58.75 / 65.75 / 70.75 |
| Strong (0.85, 0.75) | **61.5 ✘ fails without hobby** / 87 | **73.5 ✔** / 80.5 / 85.5 |
| Strong answers, weak subjects (0.85, 0.40) | 52.75 / 78 | 64.75 / 71.75 / 76.75 |

Add `PupilG78CareerScoringProfilesTests` with these four fixed profiles and assert the "New" column (±0.5). Teachers will see different percentages after this PR; mention that in the PR body.

### 5b. No signal → no winner (K2)

1. Add one class `PupilG78Signal` with constants and helpers used everywhere a "top" thing is named (top RIASEC letters, top value, top culture, strengths): a dimension is a **fact** only when (1) the pupil gave at least 2 non-neutral answers pointing to it, (2) its score is at least `MinScore = 60` on the 0–100 scale, and (3) it is higher than the next dimension by at least `MinMargin = 5`. Ties → no winner. (If the scale is not 0–100, convert and explain in the PR.)
2. `PupilG78StorySummaries.TopValueSummary`/`TopCultureSummary` and the RIASEC story line return "" when there is no fact. Test: an all-3 session produces no "Je vindt het belangrijk om zelf te kunnen kiezen." and no RIASEC line.
3. Teacher view and school admin view show "Nog geen duidelijk beeld" instead of a computed interest code/value when there is no fact (no "RAS" from a tie).

### 5c. Droombaan pick screen (K2)

1. `BuildJobPickList`: the list = real matches (score ≥ 0.70 from `TopJobMatches`) first. Fill up to 5 **only** under a separate heading, and fillers get **no mini-meter, no label, no "Waarom past dit bij jou?" panel**, only title + short blurb.
2. The mini-meter and its labels ("Past een beetje", "Past goed bij jou", "Past echt bij jou") appear **only** on jobs with score ≥ 0.70. Test: a job at 0.69 never shows a label.
3. Texts (`UiStringsScholen`, Dutch, literal):
   - When there are real matches (n ≥ 1):
     - `Leerling.G78.Dream.Intro.One` = "Dit beroep past bij jouw antwoorden."
     - `Leerling.G78.Dream.Intro.Many` = "Deze {0} beroepen passen bij jouw antwoorden."
     - `Leerling.G78.Dream.Coach` = "Kijk rustig naar deze beroepen. Tik op een beroep om te lezen waarom het bij je past. Kies er één, of tik op: Ik vind er geen leuk. Druk daarna op Bevestigen."
     - `Leerling.G78.Dream.Title` stays "Welk beroep past bij jou?"
   - Filler heading and line (only when fillers are shown):
     - `Leerling.G78.Dream.ExploreTitle` = "Om eens te bekijken"
     - `Leerling.G78.Dream.ExploreLead` = "Deze beroepen passen niet speciaal bij je antwoorden. Ze zijn wel leuk om te ontdekken."
   - When there is **no** real match (n = 0):
     - `Leerling.G78.Dream.Intro.None` = "Uit je antwoorden weet ik nog niet welk beroep bij je past. Dat is helemaal niet erg."
     - `Leerling.G78.Dream.Title.None` = "Welk beroep lijkt jou leuk?"
     - `Leerling.G78.Dream.Coach.None` = "Dat weet ik nog niet! Je antwoorden wijzen nog niet één kant op. Dat mag. Kijk eens bij deze beroepen, of zoek zelf een beroep dat je leuk lijkt."
   - `Leerling.G78.Dream.NoneBlurb` = "Niets voor jou? Dat mag. Je gaat gewoon verder."
   - Remove the old "Dit zijn 5 beroepen die goed bij jou passen. Dat zien we aan jouw antwoorden!" everywhere (intro + coach). Guard test: that sentence does not exist in the repo.
4. Droombaan-check (`BuildGroep78DreamCheck`): `Leerling.G78.Dream.SuggestionsLead` = "Deze beroepen passen bij jouw antwoorden:" and show it only when there is ≥ 1 real match.
5. The pupil PDF/passport use the same list (real matches only for "past bij jou").

## Step 6 — M1: "meest plezier in"

1. `BuildVakStoryNames`: rank by **Leuk** (desc), then Goed (desc), then the fixed subject catalog order. Take subjects with the highest Leuk score, only if ≥ 4, max 3.
2. Texts:
   - ≤ 3 subjects share the top: "Op school vind je {lijst} het leukst."
   - more than 3 share the top Leuk score: "Op school vind je onder andere {lijst} het leukst."
   - no subject with Leuk ≥ 4: no sentence.
3. Story, passport and pupil PDF call the same helper. Test with the review case (Taal, Schrijven, Tekenen, Muziek = Leuk 5; Lezen, Geschiedenis, Gym = Leuk 4) → "Op school vind je onder andere taal, schrijven en tekenen het leukst."

## Step 7 — M6: no empty blocks on Dit ben jij

1. A block (ZO BEN JIJ, DIT DOE JE GRAAG, DIT VIND JE BELANGRIJK, HIER VOEL JE JE THUIS) with no facts keeps its heading and shows exactly: "Hier weet ik nog niet genoeg over. Je antwoorden gingen hier niet duidelijk één kant op."
2. "Je houdt van" without content is not rendered at all.
3. When fewer than 2 of the 4 blocks have facts **and** at least half of all answers were "Allebei even", the lobster line on Dit ben jij is: "Je koos vaak 'Allebei even'. Dat mag! Daardoor weet ik nog niet zo veel over jou. Wat ik wél weet, zie je hieronder."
4. Test with an all-3 session: no empty block, no invented sentence.

## Step 8 — L3 (pupil part)

Replace in `PupilG78StorySummaries` and `PupilG78JobMatchExplanation`:
- "In de beroepentest kwam vooral {0} naar voren." → "In je antwoorden over werk kwam vooral {0} naar voren."
- "In de beroepentest kwam vooral {0} en {1} naar voren." → "In je antwoorden over werk kwamen vooral {0} en {1} naar voren."
- "In de beroepentest kwam {0} bij jou naar voren." → "In je antwoorden over werk kwam {0} bij jou naar voren."
These lines only appear when `PupilG78Signal` says there is a fact.

## Step 9 — M7 + M8: droombaan layout

1. M7 (1280): the i-button gets its own place next to the job title (not over the "Past … bij jou" label). The why-text under each job is at least **15px** (line-height ≥ 1.45).
2. M8 (390): `.ll-dream-check` and `.ll-g78-coach-mobile` must not overflow: no fixed widths/negative margins; `max-width: 100%`, `box-sizing: border-box`. Playwright check at 390 px: `document.documentElement.scrollWidth <= 390` on /leerling/droombaan (pick + check).
3. Lobster stays bottom-right and does not cover the Bevestigen button at 390 px (check bounding boxes in the test).

## Step 10 — H6 + L10: codelijst without 404

1. On "Codelijst & lesbrief" (`BuildMaterialsBody`) use the **same confirm flow as Exporteren**: the checkbox "Ik bewaar dit bestand veilig en verwijder het als ik klaar ben." (reuse the existing key) and the two buttons stay disabled until it is ticked; then they link with `?confirmed=1`. Reuse `teacher-export.js` (no copy-paste of the script).
2. `TeacherCodeListFileEndpoints` and `SchoolCodeListFileEndpoints`: when `confirmed` is missing, **redirect** (302) to the class's Exporteren page (`/leraar/klas/{id}/exporteren`, resp. the school equivalent) instead of returning 400.
3. Check that codelist PDF and CSV downloads are written to the download log (event keys e.g. `school.export.codelijst-pdf`, `school.export.codelijst-csv`). Add logging if missing. Test it.
4. L10 — 404 page buttons depend on the role:
   - Teacher: button "Naar mijn klassen" → `/leraar`
   - School admin: button "Naar het schoolportaal" → `/school`
   - Pupil: keep "Naar je reis"
   - Everyone else: unchanged ("Naar Mijn Lobsy" etc.)
5. Tests: GET materiaal link without confirm → 302 to exporteren; with confirm → file + log row; 404 page as teacher shows "Naar mijn klassen" and not "Naar je reis".

## Step 11 — Contract test (L8 part A)

Add `G78SessionContractTests`: one g78-2 session (60 A/B answers, mixed) goes through passport model, parent answers PDF model, droombaan job list + why-panels, Dit ben jij, and teacher klasoverzicht row. Assert: same version everywhere; no raw keys; no v1 texts; no "%" in pupil/parent outputs; teacher row has a percentage. Make the test data-driven so a g78-3 case can be added later by one line.

## Screenshots for the PR body (390 and 1280)

Parent answers PDF page 1 (render to PNG), droombaan with real matches, droombaan for an all-"Allebei even" pupil, droombaan-check at 390, Dit ben jij for the all-3 pupil, teacher Codelijst & lesbrief with the checkbox, 404 as teacher.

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
