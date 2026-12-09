# PROMPT E — Reis-details: pauze-eiland, schelpenpuzzel, lampenpuzzel, knop Vorige, namen per wereld

## Pointer prompt (paste this in Cursor)

```
Repo dennisbemer1007-pixel/Jobsy, base branch `acceptatie`, model Composer 2.5 (no Fast).
Read docs/scholen-review-fixes/PROMPT-E.md on branch docs/scholen-review-fixes and do exactly that.
Fix review findings M2, L1, L2, L6 and L7 on the pupil journey (eiland, puzzels, vraagscherm, route).
Copy every Dutch text literally. Keep the visuals of the approved worlds; only fix what is listed.
Open one PR into `acceptatie` with screenshots at 390/1280 px. Do not merge.
```

---

Findings covered: **M2, L1, L2, L6, L7**.
Overlap: LOB-14 has planned PRs for pauze-eiland, moeilijkere puzzels and the question screen. If one of those is launched first, the parent moves the matching step from this prompt into it (texts below stay the source). Work must hold for g78-2 (puzzle every 15) and g78-3 (puzzle every 20).

## Step 0 — Read first

- `Jobsy.Web/Scholen/PupilEilandSsrHtml.cs` (~line 133: like-step "+ Iets anders" has no panel; dislike-step panel at ~154–158), the island JS (`data-ll-other-toggle`), `PupilPortalService` name check for the free word (~1508–1538)
- `Jobsy.Core/Scholen/PupilJourneyTheme.cs` (`StripTitleKey`, `WorldTitleKey`, `Schelpenrij*`, puzzle assets per theme), `Jobsy.Web/Scholen/PupilGroep78MockHtml.cs` (~96–101 schelpen buttons)
- `Jobsy.Web/wwwroot/js/leerling-journey-ssr.js` (~1079–1082 lampen replay)
- `UiStringsScholen.cs` lines ~476 (`Leerling.G78.Route.Bubble`), ~497–521 (strip names), ~524–526 (`IntroSub`), ~557–560 (island other), ~635, ~702–712
- `Jobsy.Web/wwwroot/css/features/leerling-werelden-kies.css` (button styles)

## Step 1 — M2: "+ Iets anders" on the "leuk" step

1. Add the same panel as on step 2 to step 1: input `name="LikeOther"`, `maxlength="24"`, same name/number/@ check and error text as the dislike word, saved to `PupilProgress.LikeOtherWord`.
2. Texts (literal):
   - `Leerling.G78.Island.LikeOtherLabel` = "Wat vind jij nog meer leuk? Schrijf het in één of twee woorden."
   - placeholder: reuse `Leerling.G78.Island.OtherPlaceholder` ("bijv. paardrijden")
   - warning: reuse `Leerling.G78.Island.OtherWarn` + `OtherWarnBody`
3. The panel opens when "Iets anders" is tapped (`aria-expanded` on the button, focus moves to the input). Test: tapping opens it; a name like "Sanne" is refused with the existing message; "skaten" is saved and shows on Dit ben jij under the likes.

## Step 2 — L1: schelpenpuzzel with unique, named choices

1. Choices become **3 unique** options (no duplicate buttons). Keep the pattern logic; adapt `SchelpenrijPatternChoices()` to return each type once (shuffled with a fixed seed per session so it is stable on reload).
2. Give every type a name. Open the actual puzzle images of each theme and pick, per image, the matching Dutch name from this list (do not invent other names): "sint-jakobsschelp" (waaiervorm), "kokkel" (rond, met ribbels), "mossel" (langwerpig, donker), "wenteltrap" (puntig en gedraaid), "zeester", "ster", "maan", "bloem", "blad". If an image matches none, describe it plainly: "de kleine schelp", "de middelste schelp", "de grote schelp".
3. Accessibility (literal patterns):
   - each button: `aria-label="Kies de {naam}"`
   - example row: `aria-label="Voorbeeldrij: {naam1}, {naam2}, {naam2}, {naam3}, {naam1}, en dan een open plek. Welke hoort op de open plek?"` (use the real sequence)
4. Test: 3 buttons, 3 distinct `aria-label`s, exactly one correct.

## Step 3 — L2: disabled "Vorige" looks disabled

On question 1 and on island step 1 the disabled "Vorige" button gets: `opacity: .45; cursor: default; box-shadow: none;` and `aria-disabled="true"`, and no hover effect. One CSS rule for `.btn[disabled]` in the pupil journey (no per-page copies). Test: computed opacity < 0.6 and cursor not pointer.

## Step 4 — L6: lampenpuzzel explains a wrong tap

After a wrong tap: show "Bijna! Kijk nog eens goed." in a `role="status"` bubble for 1.5 s, then replay the pattern. Respect `prefers-reduced-motion` (no flashing; show the pattern as steps). Key: `Leerling.G78.Puzzle.Lampen.TryAgain`.

## Step 5 — L7: own names per world, one name per stop

1. One name per stop: the strip label and the title above the puzzle/world use the **same** text.
2. Names (literal):

| Stop | Zee-expeditie (`zee`) | Eilandtuin (`tuin`) | Sterrenkust (`ster`) |
|---|---|---|---|
| world 1 | Koraalrif | Bloemenbaai | Duinpad |
| world 2 | Schatgrot | Kruidentuin | Maangrot |
| world 3 | Vuurtoren | Waterval | Sterrentoren |
| world 4 | Lagune | Zonnelagune | Sterrenbaai |
| pauze | Pauze-eiland | Pauze-eiland | Sterrenkamp |
| puzzel 1 | Schelpenrij | Bloemenrij* | Sterrenrij* |
| puzzel 2 | Schatkaart | Tuinkaart | Sterrenkaart |
| puzzel 3 | Vuurtorenlampen | Lampionnen | Sterrenlicht |

   \* Only if that theme's puzzle-1 images show flowers resp. stars. If they show shells, use "Schelpenrij" for that theme.
3. `IntroSub` texts: Zee "Vind het patroon in de rij schelpen op het rif." (unchanged); Tuin "Vind het patroon in de rij bloemen in de kruidentuin." (or, if the images are shells: "Vind het patroon in de rij schelpen in de kruidentuin."); Ster "Vind het patroon in de rij sterren op het maanstrand." (or with shells: "Vind het patroon in de rij schelpen op het maanstrand.").
4. Route bubble per theme, `{0}` = the def's puzzle interval (15 for g78-2, 20 for g78-3 — read it from the def, never hard-code):
   - zee and tuin: "Na elke {0} vragen wacht er een korte puzzel. Halverwege rust je even uit op het Pauze-eiland."
   - ster: "Na elke {0} vragen wacht er een korte puzzel. Halverwege rust je even uit in het Sterrenkamp."
5. Test: for each theme, strip names == page titles; no "Vuurtoren" or "Pauze-eiland" or "Schelpenrij" text on a Sterrenkust page (except where step 5.2 footnote applies).

## Screenshots (390 and 1280)
Island step 1 with the open "Iets anders" field, schelpenpuzzel, lampenpuzzel "Bijna!" state, question 1 with the faded Vorige button, route strip in all three worlds.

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
