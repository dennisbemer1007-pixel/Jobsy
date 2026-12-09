# Build prompt — G78 question set v3 (`g78-3`), revision v2 (COTAN): 80 items, new scoring, control items, soft "snel ingevuld" signal

**Status:** APPROVED v2 — approved by Dennis on 2026-12-09 (it replaces draft 1, commit `572136c`). **Base branch:** `acceptatie`. **Deliver:** one PR into `acceptatie`. Do **not** merge it and do not deploy.

**Language rule:** these instructions are in English. Every Dutch text in this folder (item texts, je-forms, dat-forms, UI texts in quotes, mockup texts) is final and must be copied **literally**: same words, punctuation, capitals and quotes. Do not rephrase, translate or "improve" any of it. Do not write new Dutch texts yourself; if a text is missing, list it in the PR as an open point.

Files in this folder:

| File | What it is |
|---|---|
| `PROMPT.md` | This file. |
| `CONSTRUCT.md` | Why the questionnaire looks like this (construct, scales, scoring, pilot plan). Read it; do not build anything from it that is not in this prompt. |
| `items-g78-3.json` | **Source of truth**: `meta`, `scales` and all 80 `items` (position, id, part/world, role, model, `categoryA`, `categoryB`, `keying`, `keyedSide`, `textA`, `textB`, `voorbeeld`, `jeA`, `jeB`, `datA`, `datB`, `textSource`). `changesVsDraft1` is documentation only. |
| `items-g78-3.md` | The same data as readable tables. |
| `mockups/screenshots/*.png` | Approved mockups at 390 px and 1280 px wide (a = pupil end screen, b = teacher class overview, c1 = teacher pupil detail, c2 = confirm popup). Unchanged from draft 1. |
| `mockups/site/*.html` | Mockup HTML. It uses the real app CSS; only the `<style>` block in each page is new. Run `python3 -m http.server` in `mockups/site` to view it. |

**What changed vs draft 1 (for orientation):** new scoring (every item always counts, scores 0–100); the Culture model is gone; Competence 5 × 6, RIASEC 6 × 10 (every letter pair twice), Values 5 × 6; 52 new item ids `9201–9252`; no `.v3` override keys any more; world 4 gets a g78-3 subtitle; je-forms (main clause) are delivered for 9061–9068 and 9201–9252, and dat-forms (subordinate clause) for all 75 scored ids.

**Decisions by Dennis (2026-12-09):** v2 approved as is; Culture is dropped; all 80 items in **one session** with a puzzle after 20, 40 and 60 and the pauze-eiland after 40; thresholds 55 / 60 / 70 stay **unchanged for now** (review after the pilot).

---

## Step 0 — Read first

1. Read `items-g78-3.json` completely, and `CONSTRUCT.md` §3–§6.
2. Read these files on `acceptatie`:
   - `Jobsy.Core/Scholen/PupilQuestionBank.cs` (`PupilQuestion` record), `PupilQuestionBankG78V2.cs`, `PupilQuestionBankNlStringsG78V2.cs`, `PupilQuestionBankJeFormsG78V2.cs`
   - `Jobsy.Core/Scholen/QuestionSets/PupilQuestionSetRegistry.cs` (the `_g78V2` definition) and `PupilFlow.cs` (`IsKnownPupilItemId`)
   - `Jobsy.Core/Scholen/PupilG78ScoringVersions.cs`
   - `Jobsy.Core/Rules/PupilG78ContrastLikertScorer.cs`, `Jobsy.Core/Rules/LikertAnswerJson.cs` (`ToPercent`)
   - `Jobsy.Core/Scholen/PupilG78ContrastPoleSupport.cs`
   - `Jobsy.Infrastructure/Scholen/PupilResultBuilder.cs` (it only uses A/B scoring when the version is `g78-2`)
   - `Jobsy.Core/Scholen/PupilPassport/PupilPassportPdfModelBuilder.cs` (`BuildCultureSliders`) and every place that renders "Waar ik me thuis voel" / `CultureScoresJson` for groep 7/8
   - `Jobsy.Web/Hosting/PupilLeerlingJourneyEndpoints.cs` and `Jobsy.Web/Scholen/PupilReisReview.cs` (`?at=` / `?prev=` review from PR #1505)
   - `Jobsy.Web/Scholen/TeacherKlasOverviewSsrHtml.cs` and `Jobsy.Web/Scholen/TeacherCodeDetailSsrHtml.cs`
3. Open all 8 PNGs in `mockups/screenshots/`. Build them literally: same colours, fonts, spacing, rounded cards, lobster position and warm feel.

## Step 1 — New scoring version `g78-3` (new sessions only)

1. In `PupilG78ScoringVersions`, add `V3 = "g78-3"` and update `IsKnown`.
   - **New** groep 7/8 sessions get `g78-3` when the contrast flag is on. The default for new sessions becomes V3; V1/V2 logic stays unchanged.
   - **Existing** sessions keep their pinned version (`PupilProgress.QuestionScoringVersion`). A session on `g78-2` continues with the same 60 items, texts and scoring and gives the same result as today. Never migrate or re-score existing sessions.
2. Add a `PupilQuestionBankG78V3` with the 80 items **in the exact order of `position`** from `items-g78-3.json`. Each world has 20 items (Koraalrif 1–20, Schatgrot 21–40, Vuurtoren 41–60, Lagune 61–80). Worlds 3 and 4 contain items of more than one model; that is intended.
3. In `PupilQuestionSetRegistry`, add a `_g78V3` definition:
   - Same as `_g78V2`, but with 20 items per world.
   - `IslandAfter: 40`.
   - `PuzzleSlots`: `(20, "schelpenrij")`, `(40, "schatkaart")`, `(60, "vuurtorenlampen")`.
   - All 80 items are answered in **one session** (approved). Do not split the list over two sessions.
   - Adjust `ItemsPerPlate`/`PlateCount` so that 80 items fit (for example 8 × 10). Check how plates are used and keep the visuals identical.
   - Route by pinned version: V1 → `_g78`, V2 → `_g78V2`, V3 → `_g78V3`.
4. In `PupilFlow.IsKnownPupilItemId`, add exactly these ranges: `9061–9068`, `9081–9085`, `9201–9252`. (Draft 1's `9069–9075` are **not** used.) Keep `9001–9060` and `9101–9200`.

## Step 2 — Texts (literal)

1. **Item texts.** For every id with `textSource` `"new-v2"` (9201–9252) or `"g78-3-draft-unchanged"` (9061–9068, 9081–9085): add `LeerlingQ.{id}.A`, `LeerlingQ.{id}.B` and `LeerlingQ.{id}.Voorbeeld` with `textA`, `textB` and `voorbeeld` from the JSON.
2. Ids with `textSource` `"existing-g78-2"` reuse the existing g78-2 keys **unchanged**. Add a test that the JSON texts of these ids are identical to the existing strings.
3. **No override keys.** Draft 1's `LeerlingQ.{id}.v3.*` keys for 9022/9028/9049/9051/9056/9057 are dropped: none of these ids is in g78-3. Do **not** change any existing `LeerlingQ.{id}.*` string; g78-2 must keep showing its texts.
4. **Je-forms (main clause).** Add a V3 je-form table (for example `PupilQuestionBankJeFormsG78V3`) with `jeA` / `jeB` from the JSON for 9061–9068 and 9201–9252, keyed by id and side exactly like `PupilQuestionBankJeFormsG78V2`. For 9001–9060 the V3 path falls back to the V2 table (the texts are identical; the JSON repeats them). Control items have no je-forms. All entries must pass `PupilG78QuestionJeForms.HasBareStemAfterJe` = false.
   **Dat-forms (subordinate clause).** Add a V3 dat-form table (for example `PupilQuestionBankDatFormsG78V3`) with `datA` / `datB` from the JSON for **all 75 scored ids** (including 9001–9060), keyed by id and side. A dat-form is the same fact as the je-form of that side, in subordinate word order, lower-case `je`, no period (for example `"je rustig verdergaat als iets tegenzit"`). In the g78-3 path, `PupilG78ContrastAnswerPhrases.TryGetSubordinate` and every other place that needs the chosen side as a subclause (after "dat", "omdat", "zoals") must use the dat-form of the **chosen side**. Never build a subclause by stripping "Je " from a je-form: many je-forms start with a context phrase ("Als iets tegenzit, …", "Bij een balspel …") and would give broken sentences. The legacy `PupilG78QuestionDatForms` (one text per id, g78-1) is **not** used for g78-3. g78-2 keeps its current behaviour. All dat-forms must pass `HasBareStemAfterJe` = false.
5. **World subtitle (g78-3 only).** World 4 (`lagune`) gets the subtitle **"Nog meer over jou"** (EN: **"More about you"**) for g78-3 sessions, via a new key such as `Leerling.World.Lagoon.Sub.G78V3`. The existing `Leerling.World.Lagoon.Sub` ("Waar voel je je thuis?") stays for g78-1/g78-2. Worlds 1–3 keep their subtitles.
6. **Other languages:** add the new keys to the existing EN (and other) string tables in the same way as the g78-2 items. Where no approved translation exists, fall back to Dutch exactly as the g78-2 bank does today. Do not invent translations; if a guard requires them, report that in the PR.
7. Keep the pupil UI unchanged: "Wat past het beste bij jou?", A/B cards, the "Stel je voor" panel and the 1–5 labels.

## Step 3 — Scale mapping and scoring (g78-3 only)

### 3a. Mapping

Map every scored item from the JSON:

| JSON | `PupilQuestion` |
|---|---|
| `keying: "contrast"` (both categories set) | `Category = categoryA`, `CategoryB = categoryB` |
| `keying: "single"`, `keyedSide: "A"` (`categoryA` = X, `categoryB` = null) | `Category = X`, `CategoryB = null`, high pole = A |
| `keying: "single"`, `keyedSide: "B"` (`categoryA` = null, `categoryB` = X) | `Category = X`, `CategoryB = null`, high pole = **B** |

`PupilQuestion.Category` is non-nullable, so add an explicit field for the keyed side (for example `PupilPole HighPole = PupilPole.A`, default A so every existing bank is unchanged). **Do not reuse `Reverse`.**

**Meaning of `null` in g78-3:** a side without a category is the **low pole of the same scale**, not a foil. It still counts (see 3b).

Add one helper and use it everywhere g78-3 needs "which scale does this side support": `ScaleForSide(q, side)` → contrast: A → `Category`, B → `CategoryB`; single: the high-pole side → `Category`, the other side → `null`. Update `PupilG78ContrastPoleSupport.StrengthCategory` so it respects `HighPole` (for every g78-2 item `HighPole` is A, so g78-2 behaviour cannot change; prove that with a test).

### 3b. Scorer

Add a new scorer for g78-3 (for example `PupilG78BipolarScorer`). **Do not change `PupilG78ContrastLikertScorer`**; g78-2 keeps using it.

For every **scored** item that has a valid answer `a` (1–5):
- if a scale X is on side A (contrast `Category`, or single with high pole A): X gets **`6 − a`** points;
- if a scale Y is on side B (contrast `CategoryB`, or single with high pole B): Y gets **`a`** points.

Every scored item **always** counts for its scale(s), whatever the pupil chose. Scale % = `LikertAnswerJson.ToPercent(points)` = `round((mean − 1) / 4 × 100, AwayFromZero)`. A scale with no answered items → `null`.

Control items (`role` `consistency-pair-1`, `consistency-pair-2`, `attention`) have no category, never count in any score, Holland code or top value, and are skipped in paraphrases, growth, strength picks, passport text and `PupilG78ItemDimensionMap`. Give `PupilQuestion` an explicit role (for example `PupilItemRole.Scored | ConsistencyPair | Attention`) and filter on the role **before** scoring; do not rely on "category is empty".

Expected results with the real g78-3 bank (put these in unit tests; "others" = all other items answered 3):

| Answers | Expected |
|---|---|
| All 80 items answered 3 | every scale 50 |
| All 80 items answered 1 | every scale 50 |
| All 80 items answered 5 | every scale 50 |
| The 6 Extraversie items: first 5 (by position) "veel meer" toward the low pole, the 6th "een beetje meer" toward the low pole; others 3 | Extraversie 4 |
| The 6 Extraversie items "een beetje meer" toward the high pole; others 3 | Extraversie 75 |
| The 10 Social items: first 9 (by position) "veel meer" toward S, the 10th "een beetje meer" toward S; others 3 | Social 98; Conventional 43; Realistic, Investigative, Artistic, Enterprising 40 |
| The 10 Realistic items "een beetje meer" toward R; others 3 | Realistic 75; the other five letters 45 |

("veel meer toward a scale on A" = answer 1, on B = answer 5; "een beetje meer" = 2 or 4.)

### 3c. Results

1. In `PupilResultBuilder`, use `PupilG78ContrastLikertScorer` for `g78-2` and the new scorer for `g78-3`, each with the bank that belongs to the version. `g78-3` must not fall back to the Likert catalogs.
2. **Culture is not measured in g78-3.** Do not call any culture scoring for g78-3; store `CultureScoresJson = null`. Every groep 7/8 screen, PDF and teacher/group view that shows culture ("Waar ik me thuis voel", culture sliders, top culture, `TopCultures`) must **hide that part** for g78-3 results. Do not show "Nog geen werkomgeving-antwoorden." for g78-3 (it would suggest something is missing). g78-2 results keep showing it.
3. Holland code, top value, tie rules and the job-match weights stay as they are on `acceptatie` (if PR #1507 "PR A" has been merged by then, keep its weights). Do not change other result logic.
4. **Thresholds:** scores now run 0–100 instead of 50–100. Do **not** change any threshold. Instead, list in the PR every comparison of a scale or job % against a fixed number that the g78-3 path reaches (for example `PupilG78JobMatchExplanation` `< 55` / `< 50`, `PupilDreamJobNeed.Threshold = 60`, the 70 % "past" limit and the mini-meter bands), with file and line. Dennis decided on 2026-12-09 that these thresholds stay **unchanged for now**; the list is for the review after the pilot.
5. **Per-id tables.** Many tables only know ids 9001–9060 (`PupilG78OppositePairs`, `PupilG78AnswerConflicts`, `PupilG78CompetenceAnswerParaphrases`, `PupilG78HighAnswerParaphrases`, `PupilG78ItemThemes`, `PupilG78CompetencyExampleItems`, `PupilG78CompetencyZoForms`, `PupilG78JobCompetencyMapping`, `PupilG78QuestionDatForms`, `PupilG78FactTileComposer`, `PupilQuestionStoryParaphrase`, page lint/coherence). For g78-3:
   - ids that are not in a table are **skipped**; never generate a replacement Dutch sentence from the item stem except through the je-forms and dat-forms from Step 2.4;
   - evidence lists that only contain ids that are not in g78-3 (for example `[9002, 9012]` in `PupilG78JobCompetencyMapping`) give **no evidence**; the text must then not claim it (facts only, "dat weet ik nog niet");
   - the je-form and dat-form tables from Step 2.4 cover **every** scored g78-3 id and both sides; these are the only per-id **texts** for g78-3. The other tables above are keyword, theme or g78-1 tables. Do not write Dutch texts for them; list in the PR, per table, which g78-3 ids have no entry and what the g78-3 path does instead;
   - **kid-label check:** `PupilG78ContrastFactFilter.UsableOnPage` drops a competence sentence when `PupilG78CompetencyExampleItems.ChosenFactSupportsKidLabel` finds none of its keywords. Every g78-3 competence item is single-scale and its high-pole je-form was written for that scale, so in the **g78-3 path only** the high-pole je-form of a competence item counts as supporting its keyed scale by id (no keyword check). Keep the keyword lists and the g78-2 behaviour exactly as they are (do not loosen them). Without this, these 14 high-pole sentences would never show: 9009 A, 9061 A, 9062 A, 9063 A, 9064 A, 9202 B, 9204 A, 9205 B, 9206 B, 9207 B, 9209 B, 9210 B, 9213 B, 9216 B. Add a test that each of them is usable on the page for a g78-3 result;
   - the low-pole sentences (the side with `category` `null`) are written to be neutral and may be shown as plain facts through the existing foil filter (`AllowedCompetenceFoil`), as in g78-2.
6. Check every place that loops over "all G78 items" (story, tiles, paraphrases, opposite pairs, page lint/coherence). New scored ids must be handled or explicitly skipped; control ids must always be skipped. Do not weaken any existing lint or guard.

## Step 4 — Store time per answer

1. Add per-answer meta to `PupilProgress`: a nullable `AnswerMetaJson` column, map item id → `{ "ms": <duration>, "at": <utc> }`. Add an EF migration.
2. The duration is the time from rendering the question to the answer POST. Measure it server-side from the previous answer's timestamp, or from the question-render timestamp. The server is the trusted value; a client value may be used only as a hint and is capped.
3. Re-answering (review) updates the entry and keeps the first duration in `"firstMs"`.
4. Existing rows: `AnswerMetaJson = null`. All detection that needs timings must handle `null` without errors.

## Step 5 — Detection (g78-3 only, no lie scales)

Compute these signals when the pupil finishes (and again after a review). Store them on the result as `ConsistencyFlagsJson`, for example `{"pairs":[...],"straightline":bool,"tooFast":bool,"attentionWrong":bool,"clear":bool,"reviewOffered":bool,"reviewDone":bool}`.

| Signal | Rule |
|---|---|
| Inconsistent pair | `|answer(9081) − answer(9084)| ≥ 3`, or `|answer(9082) − answer(9085)| ≥ 3`. |
| Straightlining | ≥ 12 identical answers in a row (in shown order, control items included), **or** ≥ 80 % of all 80 answers have the same value. |
| Too fast | Median answer duration < 1.5 s, **or** ≥ 30 % of answers < 1.0 s (only when timings exist). |
| Attention wrong | Answer on 9083 ≠ 3. |

**Clear signal** (`clear = true`): too fast **or** straightlining **or** attention wrong **or** both pairs inconsistent. A single inconsistent pair is stored but is **not** a clear signal.

Put all thresholds as named constants in one class with unit tests.

## Step 6 — Pupil: lobster prompt only at the end, only on a clear signal

1. **During** the test: no popup, no lobster message and no warning, ever.
2. At the end, only if `clear = true` and only once per session, show the end screen from `mockups/screenshots/a-leerling-klaar-*.png` (HTML in `mockups/site/leerling-klaar.html`):
   - Kicker "Alle vragen af", title "Klaar!", text "Je hebt alle vragen beantwoord."
   - Lobster coach text, literal: **"Wauw, jij was snel! Wil je een paar vragen nog even rustig bekijken?"** with "Lees voor".
   - Buttons: primary **"Ja, even kijken"**, ghost **"Nee, ik ben klaar"**.
   - Lobster placement as in the mockup. Desktop: right column, bottom-right. Mobile: under the buttons, lobster on the right, never covering a button or input.
   - The mockup's CONCEPT flag and the fake code chip are mockup-only: do not build them.
3. **"Ja, even kijken"** → review mode for the flagged questions only:
   - Fast answers < 1.0 s, both items of an inconsistent pair, the straightline run, and 9083 when wrong.
   - Reuse the `?at=<globalIndex>` review from PR #1505. Note: `?at=` currently does not work once the session is done (the done branch returns earlier). Extend it so a finished g78-3 session in review mode can open flagged items and **change** the answer.
   - After the last flagged item, recompute the result and the flags, then show the normal result. Never ask again.
4. **"Nee, ik ben klaar"** → the normal result.
5. Pupils and parents never see percentages, raw answers or the word "controle". No smileys.

## Step 7 — Teacher dashboard: soft note + "Laat opnieuw doen"

Teachers may see percentages as today, but no raw answers.

1. **Class overview** (`TeacherKlasOverviewSsrHtml`), see `mockups/screenshots/b-leraar-klasoverzicht-*.png`:
   - On the tile of a pupil with `clear = true`, show a soft gold chip **"Misschien snel ingevuld"**.
   - Add the legend item **"Zacht signaal: misschien snel ingevuld"**.
   - Chip CSS as in the mockup: background `#f8efd4`, 1 px border `#e3cf94`, text `#5b4310`, 999 px radius, small gold dot. No red.
2. **Pupil detail** (`TeacherCodeDetailSsrHtml`), see `c1-leraar-leerling-detail-*.png`. Under the header, show a soft note card (cream gradient `#fffaf0 → #fbf3dc`, 1 px border `#e3cf94`, 14 px radius) with:
   - Title **"Misschien snel ingevuld"**.
   - **"De antwoorden van deze leerling kwamen heel snel achter elkaar. Dat kan toeval zijn. Het paspoort past dan misschien minder goed."** Use this sentence when `tooFast`. For the other signals, replace only its first sentence with:
     - straightlining: **"Deze leerling koos heel vaak hetzelfde antwoord."**
     - pairs: **"Bij twee bijna gelijke vragen gaf deze leerling heel verschillende antwoorden."**
     - attention: **"Bij de leesvraag koos deze leerling niet de middelste knop."**
     - Keep "Dat kan toeval zijn. Het paspoort past dan misschien minder goed." after it.
   - Muted line **"De leerling heeft hier niets van gezien. Alleen een vriendelijke vraag van Lobsy. Je ziet geen losse antwoorden."**
   - Button **"Laat opnieuw doen"** (existing `btn-compact btn-compact--gold`, min-height 44 px) and muted **"Dit hoeft niet. Je beslist zelf."**
   - If the pupil already reviewed, the note stays but the signal reflects the recomputed flags.
3. **Confirm popup** (reuse `.sch-dialog-backdrop` / `.sch-dialog`), see `c2-leraar-bevestig-popup-*.png`:
   - Title **"Weet je het zeker?"**, text **"De antwoorden van deze leerling worden gewist. De code blijft hetzelfde."**
   - Buttons **"Ja, opnieuw laten doen"** (primary) and **"Annuleren"**.
   - The dialog card is cream `#fffaf0` with a 1 px border `#e3cf94`.
   - Mobile: full-width stacked buttons.
4. **Server action "opnieuw laten doen"** (POST, antiforgery, teacher must own the class, audit log):
   - Clear answers, answer meta, flags and result for that pupil code; keep the code.
   - The next start is pinned to the current default version (g78-3).
   - Existing groep 7/8 has no redo today (`ApplyFreshStart` is MBO/HBO only); add it only for this teacher action.
   - Do not touch other pupils or classes.
5. **No lie scales.** No wording like "liegen", "niet eerlijk" or "onbetrouwbaar".

## Step 8 — "60 vragen" texts → correct per version

These texts must show the right count for the class's version. g78-3 → 80. Keep 60 where a class or session is still on g78-2 if the text is session-specific; otherwise use the current default (80).

| File | Text |
|---|---|
| `Jobsy.Infrastructure/Scholen/SchoolPortalService.cs` (`OuderbriefTemplate`, ouderbrief) | "De vragenlijst bestaat uit 60 korte vragen en duurt …" → **80** for g78-3 |
| `Jobsy.Web/Localization/UiStringsScholen.cs` | `School.QuestionSet.Groep78` "Vragenlijst groep 7/8 (60 vragen)" → **"Vragenlijst groep 7/8 (80 vragen)"** |
| `Jobsy.Web/Localization/UiStringsScholen.cs` | `School.Class.SetNote.G78.Body` (60 vragen) |
| `Jobsy.Web/Localization/UiStringsScholen.cs` | `Leerling.G78.Island.MetaProgress` "30 van 60 klaar" → **"40 van 80 klaar"** for g78-3 |
| `Jobsy.Web/Localization/UiStringsScholen.cs` | `Leerling.G78.Island.JourneyMeta` |
| `Jobsy.Web/Localization/UiStringsScholen.cs` | `Leerling.G78.Result.JourneyMeta` "alle 60 vragen" |
| `Jobsy.Web/wwwroot/docs/scholen/lesbrief-lobsy.html` | "In groep 7/8 zijn dat 60 vragen." → **80** |
| `Jobsy.Web/Help/PageHelpDocs.cs:735` | "Resultaat na 60 vragen" |

Also: `Jobsy.Core/Scholen/QuestionSets/PupilQuestionSetRegistry.cs` comment "Groep78 (60 items)" and `Jobsy.Core/Scholen/PupilQuestionBank.cs` `Count = 60` belong to g78-1; leave them, but do not use them for g78-3 (use the V3 bank count). `School.Class.SetNote.G78.Body` still says "(Nee … Ja!)" (v1 labels); for g78-3 do not change it, list it in the PR.

**Session duration (decision by Dennis, 2026-12-09):** g78-3 shows **"ongeveer 45 tot 60 minuten"** (literal, with "tot", not a dash).

`Jobsy.Core/Scholen/PupilSessionDuration.cs` has one shared constant `Groep78 = "ongeveer 30 minuten"`. It feeds five places: the pupil start note `Leerling.Start.NoteTime` ("Duurt " + Groep78 + ".", via `PupilQuestionSetRegistry.StartTimeKey`), `School.Class.SetNote.G78.Body`, `School.Material.Step4`, the ouderbrief (`OuderbriefTemplate.Groep78CountLine`) and, in the lesbrief, as a test-checked value. Handle it like this:

1. **Keep** `Groep78 = "ongeveer 30 minuten"` unchanged (g78-1/g78-2). **Add** `public const string Groep78V3 = "ongeveer 45 tot 60 minuten";`. Never replace the shared constant.
2. **Pupil start screen** (`PupilStartSsrHtml`, `Leerling.Start.NoteTime`): add `Leerling.Start.NoteTime.G78V3` = **"Duurt ongeveer 45 tot 60 minuten."**. For the `_g78V3` definition in `PupilQuestionSetRegistry`, set `StartTimeKey` to that new key. V1 and V2 keep `Leerling.Start.NoteTime`. A pinned g78-2 session shows 30 minutes, a g78-3 session 45 tot 60.
3. **Per-class teacher texts** (`School.Class.SetNote.G78.Body`, `School.Class.SetNote.G78.Title` if it has a duration): resolve the class's current groep 7/8 version the same way as for the question count (Step 1) and pick g78-3 or g78-2 accordingly. If the class version cannot be known, use the default (g78-3).
4. **`School.Material.Step4`** "Start de ontdekkingsreis (groep 7/8: …, VO: …)": this is one shared text about the general material. Use the default (g78-3): "Start de ontdekkingsreis (groep 7/8: " + `PupilSessionDuration.Groep78V3` + ", VO: " + `PupilSessionDuration.VoLessons` + ")". If you can resolve the viewing school's groep 7/8 version easily, pick per school; otherwise g78-3.
5. **Ouderbrief** (`OuderbriefTemplate.Groep78CountLine`): g78-3 text **"De vragenlijst bestaat uit 80 korte vragen en duurt ongeveer 45 tot 60 minuten."** Choose it when the class's version is g78-3, or when it is unknown and g78-3 is the default. g78-2 keeps "60 korte vragen … ongeveer 30 minuten". See ouderbrief versioning below.
6. **Lesbrief** `Jobsy.Web/wwwroot/docs/scholen/lesbrief-lobsy.html:21`: "**Groep 7/8: ongeveer 30 minuten.** Middelbare school: 2 lesdelen van 40–45 minuten." → **"Groep 7/8: ongeveer 45 tot 60 minuten.** Middelbare school: 2 lesdelen van 40–45 minuten." (default g78-3). This file is a static HTML without version routing; do not split it unless the repo already has versions of it.
7. Look for other groep 7/8 duration texts ("30 minuten", "duurt") in the school, pupil, help (`PageHelpDocs.cs`), lesbrief and ouderbrief files (NL and EN) and list in the PR each one you found, with the version it shows.
8. **Tests:** `Jobsy.Tests/Scholen/SchoolPortalRetestTests.cs` asserts that the Groep78 constant occurs in `Leerling.Start.NoteTime`, `School.Material.Step4`, the ouderbrief and the lesbrief. Keep the Groep78 constant and the g78-2 expectations. Add g78-3 tests that assert `Groep78V3` ("ongeveer 45 tot 60 minuten") in the g78-3 start note, class note, ouderbrief and lesbrief, and that a pinned g78-2 session still shows "ongeveer 30 minuten". Do not weaken these tests.
9. No EN text is decided for the duration. If an EN variant of one of these keys exists or a guard needs one, do not invent it: list it in the PR.

**Ouderbrief versioning:** if the ouderbrief text changes, bump `ParentalInfoTexts.CurrentVersion` only if the repo requires that for content changes. Mention it in the PR.

## Step 9 — Tests (do not weaken guards)

1. Tests that pin 60 / 15 per world / puzzles 15-30-45 / island 30 must stay valid for **g78-2** and get a **g78-3** counterpart. Never just change 60 → 80 in a g78-2 test.
2. Add tests for:
   - V3 bank: 80 items; order, ids, roles, categories and `HighPole` exactly equal to `items-g78-3.json` (load the JSON in the test from `docs/g78-3/items-g78-3.json`, or embed a copy as a test fixture).
   - Design: 75 scored + 5 control; every scale count and A/B balance equals `scales` in the JSON (Competence 6 per scale with 3 high on A and 3 on B; RIASEC 10 per letter with 5 on A; Values 6 per value with 3 on A); every RIASEC letter pair appears exactly twice, once in each orientation.
   - Texts: every `LeerlingQ.*` key of V3, every V3 je-form and every V3 dat-form resolves to the exact JSON text (literal compare); `existing-g78-2` texts equal the existing strings.
   - Registry: 20 per world, puzzles after 20/40/60, island after 40; world 4 subtitle "Nog meer over jou" only for g78-3.
   - Version routing: new session → g78-3; pinned g78-2 session → 60 items, old texts and old scoring (golden test with a fixed g78-2 answer set: identical result before and after this PR).
   - Scorer: all rows of the table in Step 3b; control items never change any score (answering them 1 or 5 changes nothing); `StrengthCategory` with `HighPole = B`.
   - Culture: a g78-3 result has `CultureScoresJson = null` and renders no culture section in pupil web, passport PDF, parent view and teacher views; a g78-2 result still does.
   - Detection thresholds at the boundaries: pair gap 2 vs 3; 11 vs 12 in a row; 79 % vs 80 %; median 1.49 s vs 1.5 s; 29 % vs 30 % under 1.0 s; attention 3 vs ≠ 3; the `clear` combination rule; `null` timings.
   - Pupil end screen: prompt only when `clear`, never during the test, only once.
   - Teacher: chip + note render; redo POST clears answers, keeps the code, and needs ownership + antiforgery.
   - A full g78-3 result for 3 fixed answer sets (all 3; all 1; a mixed set) renders the pupil passport without exceptions and passes page lint/coherence.
3. Update the G78 parity/golden tests for the V3 bank. Keep the V2 ones.

## Step 10 — Gate (all must be true before you report done)

- Release build: **0 warnings**.
- `dotnet format whitespace` clean.
- CI **code-quality** and **e2e-functional** green.
- **0 PR-only unit-test failures** vs the `acceptatie` baseline (about 37 known baseline failures). List any new failure and fix it.
- Asset-version manifest bumped with `Jobsy.Tests/update-asset-versions.py` for every changed CSS/JS asset.
- **No edits** under `.github/workflows/`.
- No guard test, lint or threshold weakened, skipped or deleted.
- Open **one PR into `acceptatie`**. **Do not merge** and do not deploy; Dennis reviews on Acceptatie.
- Attach **Playwright screenshots at 390 px and 1280 px** to the PR:
  1. Pupil end screen with the lobster prompt.
  2. Teacher class overview with the chip.
  3. Teacher pupil detail with the note.
  4. The confirm popup.

  Compare them side by side with `mockups/screenshots/` and fix any visible difference.
- PR description: short summary per step, test list, screenshots, and open points: ouderbrief version, the threshold list (Step 3c.4, for the review after the pilot), the per-table list from Step 3c.5, and any guard that needs translations.
- Open notes for later (**not** part of this PR, do not build): 9065 mentions a schoolmarkt (the leesproef checks it), which comparison test to use, and a possible derived "werkplek" overview.
