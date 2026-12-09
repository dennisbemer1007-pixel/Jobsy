# PROMPT D — "Een dag als …" voor kinderen (B1, eigen teksten, huisstijl)

## Pointer prompt (paste this in Cursor)

```
Repo dennisbemer1007-pixel/Jobsy, base branch `acceptatie`, model Composer 2.5 (no Fast).
Read docs/scholen-review-fixes/PROMPT-D.md and dag-als-b1.json on branch docs/scholen-review-fixes and do exactly that.
Fix review finding H7: the pupil page /leerling/beroep/{escoId}/dag shows our own B1 texts per job, times in order, house style and world band.
Copy every Dutch text from dag-als-b1.json literally. No English and no raw ESCO text for pupils.
Open one PR into `acceptatie` with screenshots at 390/1280 px. Do not merge.
```

---

Finding covered: **H7** (bioloog day showed English ESCO text "Gathering human, animal, insect …", adult words like "specimens", 15:00 before 11:00, "08:00Start" without a space, no house style and no world).
If the planned LOB-14 PR "beroepstegels en Een dag als" is launched first, the parent merges this prompt into that one; the texts in `dag-als-b1.json` stay the source.

## Step 0 — Read first

- `Jobsy.Web/Hosting/PupilLeerlingJourneyEndpoints.cs` → `GetLeerlingOccupationDayAsync` (`/leerling/beroep/{escoId:guid}/dag`)
- `Jobsy.Core/Scholen/PupilJobExploreDayLinks.cs`, `OccupationDayEscoResolve` (job key ↔ ESCO id), `Jobsy.Core/Careers/OccupationDaySkillsForKids.cs`, `UiStringsOccupationDay.cs`
- the droombaan SSR (`PupilDroombaanSsrHtml.cs`) for the band/card shell, `PupilJourneyTheme.ResultSceneBand`, `PupilGroep78SsrParts.Groep78CoachAside`
- `docs/scholen-review-fixes/dag-als-b1.json` (37 G78 jobs × 3 "Wat je vaak doet" + 5 time slots, page texts)

## Step 1 — Static B1 catalog

1. Add `Jobsy.Core/Scholen/PupilG78JobDayB1Catalog.cs` generated from `dag-als-b1.json` (copy texts literally; keep the JSON key order and the time order). Key = G78 job key (`bakker`, `brandweer`, …).
2. `titel` in the JSON is for reference only: the page heading uses the existing `PupilPassportLocalizedCopy.JobTitle(key, "nl")`, so tile and page always show the same name.
3. Guard tests: every job key that the G78 matching can return (`PupilRiasecJobIdeas` G78 pools + like-jobs + `FallbackJobPicks`) has an entry; times are strictly ascending; every time text is `HH:mm` and rendered with a separator (no "08:00Start").

## Step 2 — Pupil page

1. For a pupil (G78 session), resolve escoId → job key. If the key is in the catalog, render **only** the catalog content:
   - Heading: "Een dag als {beroep}" (existing key if present; lower-case the job title only if the existing heading already does)
   - Intro: `paginaTeksten.intro`
   - "Wat je vaak doet" (`kopWatJeVaakDoet`) with the 3 bullets
   - "Zo ziet een dag eruit" (`kopDag`) as a vertical timeline: time in a small gold pill, then the text; `<ol>` with `<time>` elements
   - Lobster coach bottom-right with `paginaTeksten.kreeft` (same coach component as the other pupil pages; on 390 px it must not cover the back button)
   - Back button: `paginaTeksten.terug` → `/leerling/droombaan`
2. If the key is **not** in the catalog: show heading + `paginaTeksten.geenVerhaal` + back button. Never fall back to ESCO / generated / English text for pupils.
3. Adults (candidate side) keep the current day page unchanged.
4. Layout = pupil house style: world band at the top (`ResultSceneBand(themeKey)`), cream card with thin light-gold border, `#0a2044` only for the heading. Same widths and spacing as the droombaan card.
5. Text size ≥ 16px for body, line-height ≥ 1.5. No horizontal scroll at 390 px.

## Step 3 — Tests

- `/leerling/beroep/{esco-of-bioloog}/dag` as a pupil: contains "Je telt hoeveel vogels er in het bos zijn.", contains no "Gathering", no "specimen", no "organisme"; times appear in ascending order.
- Unknown escoId: shows the `geenVerhaal` text.
- Candidate day page unchanged (snapshot of an existing test still passes).
- Playwright at 390: no horizontal scroll; lobster does not overlap the back button.

## Screenshots (390 and 1280)
Een dag als bioloog, brandweerman/-vrouw and kok; an unknown job (fallback text); all in the Zee-expeditie world and one in Sterrenkust.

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
