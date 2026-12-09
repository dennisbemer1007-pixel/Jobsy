# Build prompt — G78 question set v3 (`g78-3`): 80 items, control items, soft "snel ingevuld" signal

**Status:** approved by Dennis on 2026-12-09. **Base branch:** `acceptatie`. **Deliver:** one PR into `acceptatie`. Do **not** merge it and do not deploy.

**Language rule:** these instructions are in English. Every Dutch text in this folder (item texts, UI texts in quotes, mockup texts) is final and must be copied **literally**: same words, punctuation, capitals and quotes. Do not rephrase, translate or "improve" any of it.

Files in this folder:

| File | What it is |
|---|---|
| `PROMPT.md` | This file. |
| `items-g78-3.json` | **Source of truth** for all 80 items: position, id, part/world, role, model, categoryA/categoryB, `textA`, `textB`, `voorbeeld`, text source. |
| `items-g78-3.md` | The same data as a readable table. |
| `mockups/screenshots/*.png` | Approved mockups at 390 px and 1280 px wide (a = pupil end screen, b = teacher class overview, c1 = teacher pupil detail, c2 = confirm popup). |
| `mockups/site/*.html` | Mockup HTML. It uses the real app CSS; only the `<style>` block in each page is new. Run `python3 -m http.server` in `mockups/site` to view it. |

---

## Step 0 — Read first

1. Read `items-g78-3.json` completely.
2. Read these files on `acceptatie`:
   - `Jobsy.Core/Scholen/PupilQuestionBankG78V2.cs`
   - `Jobsy.Core/Scholen/PupilQuestionBankNlStringsG78V2.cs`
   - `Jobsy.Core/Scholen/QuestionSets/PupilQuestionSetRegistry.cs` (the `_g78V2` definition)
   - `Jobsy.Core/Scholen/PupilG78ScoringVersions.cs`
   - `Jobsy.Core/Rules/PupilG78ContrastLikertScorer.cs`
   - `Jobsy.Core/Scholen/PupilG78ContrastPoleSupport.cs`
   - `Jobsy.Infrastructure/Scholen/PupilResultBuilder.cs` (it only uses A/B scoring when the version is `g78-2`)
   - `Jobsy.Core/Scholen/PupilFlow.cs` (`IsKnownPupilItemId`)
   - `Jobsy.Web/Hosting/PupilLeerlingJourneyEndpoints.cs` and `Jobsy.Web/Scholen/PupilReisReview.cs` (`?at=` / `?prev=` review from PR #1505)
   - `Jobsy.Web/Scholen/TeacherKlasOverviewSsrHtml.cs` and `Jobsy.Web/Scholen/TeacherCodeDetailSsrHtml.cs`
3. Open all 8 PNGs in `mockups/screenshots/`. Build them literally: same colours, fonts, spacing, rounded cards, lobster position and warm feel.

## Step 1 — New scoring version `g78-3` (new sessions only)

1. In `PupilG78ScoringVersions`, add `V3 = "g78-3"` and update `IsKnown`.
   - **New** groep 7/8 sessions get `g78-3` when the contrast flag is on. The default for new sessions becomes V3; V1/V2 logic stays unchanged.
   - **Existing** sessions keep their pinned version (`PupilProgress.QuestionScoringVersion`). A session on `g78-2` continues with the same 60 items and gives the same result as today. Never migrate or re-score existing sessions.
2. Add a `PupilQuestionBankG78V3` with the 80 items **in the exact order of `position`** from `items-g78-3.json`. Each world has 20 items (Koraalrif 1–20, Schatgrot 21–40, Vuurtoren 41–60, Lagune 61–80).
3. In `PupilQuestionSetRegistry`, add a `_g78V3` definition:
   - Same as `_g78V2`, but with 20 items per world.
   - `IslandAfter: 40`.
   - `PuzzleSlots`: `(20, "schelpenrij")`, `(40, "schatkaart")`, `(60, "vuurtorenlampen")`.
   - Adjust `ItemsPerPlate`/`PlateCount` so that 80 items fit (for example 8 × 10). Check how plates are used and keep the visuals identical.
   - Route by pinned version: V1 → `_g78`, V2 → `_g78V2`, V3 → `_g78V3`.
4. In `PupilFlow.IsKnownPupilItemId`, add 9061–9075 and 9081–9085.

## Step 2 — Item texts (literal)

1. **Ids 9061–9075 and 9081–9085** (`textSource: "new"`): add `LeerlingQ.{id}.A`, `LeerlingQ.{id}.B` and `LeerlingQ.{id}.Voorbeeld` with `textA`, `textB` and `voorbeeld` from the JSON.
2. **Ids 9022, 9028, 9049, 9051, 9056 and 9057** (`textSource: "g78-3-override"`): the new texts apply to **g78-3 only**.
   - Add override keys `LeerlingQ.{id}.v3.A`, `.v3.B` and `.v3.Voorbeeld`, and let the V3 bank use those keys for these 6 ids.
   - **Do not change** the existing `LeerlingQ.{id}.*` strings: g78-2 sessions must keep showing the old texts.
3. All other ids (`textSource: "existing"`) reuse the existing g78-2 keys unchanged.
4. **Other languages:** add the new keys to the existing EN (and other) string tables in the same way as the g78-2 items. Where no approved translation exists, fall back to Dutch exactly as the g78-2 bank does today. Do not invent translations unless the repo already requires them; if a guard requires them, report that in the PR.
5. Keep the pupil UI unchanged: "Wat past het beste bij jou?", A/B cards, the "Stel je voor" panel and the 1–5 labels.

## Step 3 — Scale mapping and scoring

1. Map every scored item exactly as in the JSON (`model`, `categoryA`, `categoryB`; `null` = that side credits nothing).
2. **9051, 9056 and 9057 in g78-3:** side B scores nothing (`categoryB = null`), like 9050. Under g78-2 these ids keep their current mapping. Do not change g78-2 scoring.
3. **Control items** (role `consistency-pair-1`, `consistency-pair-2`, `attention`) have **no category**.
   - They never count in any score, Holland code, top value or top culture.
   - They do not count in paraphrases, growth, strength picks, passport text or `PupilG78ItemDimensionMap`.
   - Give `PupilQuestion` an explicit role (for example `PupilItemRole.Scored | ConsistencyPair | Attention`). Filter on that role **before** scoring; do not rely on "category is empty".
4. In `PupilResultBuilder`, use `PupilG78ContrastLikertScorer` for **both** `g78-2` and `g78-3`, with the bank that belongs to the version. Today only `g78-2` takes this path; `g78-3` must not fall back to the Likert catalogs.
5. Do not change the scorer maths. It is: 1–2 → category A gets `6 − raw`; 4–5 → category B gets `raw`; 3 → 3 for the item's categories; percent = (avg − 1) / 4 × 100.
6. Do not change the job-match weights (0.45 RIASEC / 0.25 vakken / 0.30 'leuk'-chips) or the other result logic.
7. Check every place that loops over "all G78 items" (story, tiles, paraphrases, `PupilG78OppositePairs`, page lint/coherence). New scored ids must be handled, or explicitly skipped where the existing tables only list 9001–9060. Control ids must always be skipped. Do not weaken any existing lint or guard.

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

Also check `PupilSessionDuration.Groep78` ("ongeveer 30 minuten"). Do not change the duration without Dennis; mention it in the PR.

**Ouderbrief versioning:** if the ouderbrief text changes, bump `ParentalInfoTexts.CurrentVersion` only if the repo requires that for content changes. Mention it in the PR.

## Step 9 — Tests (do not weaken guards)

1. Tests that pin 60 / 15 per world / puzzles 15-30-45 / island 30 must stay valid for **g78-2** and get a **g78-3** counterpart. Never just change 60 → 80 in a g78-2 test.
2. Add tests for:
   - V3 bank: 80 items, order and positions exactly equal to `items-g78-3.json` (load the JSON in the test from `docs/g78-3/items-g78-3.json`, or embed a copy as a test fixture).
   - Texts: every `LeerlingQ.*` key of V3 resolves to the exact JSON text (literal compare).
   - Registry: 20 per world, puzzles after 20/40/60, island after 40.
   - Version routing: new session → g78-3; pinned g78-2 session → 60 items and old texts (9022/9028/9049/9051/9056/9057 unchanged).
   - Scoring: control items excluded (answering them extreme changes no score); 9051/9056/9057 side B gives nothing in g78-3 but still credits in g78-2; `PupilResultBuilder` takes the A/B path for g78-3.
   - Detection thresholds at the boundaries: pair gap 2 vs 3; 11 vs 12 in a row; 79 % vs 80 %; median 1.49 s vs 1.5 s; 29 % vs 30 % under 1.0 s; attention 3 vs ≠ 3; the `clear` combination rule; `null` timings.
   - Pupil end screen: prompt only when `clear`, never during the test, only once.
   - Teacher: chip + note render; redo POST clears answers, keeps the code, and needs ownership + antiforgery.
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
- PR description: short summary per step, test list, screenshots, and open points (ouderbrief version, session duration).
