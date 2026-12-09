# PROMPT F — Opruimen: grote scholen-bestanden opsplitsen (geen gedrag veranderen)

## Pointer prompt (paste this in Cursor)

```
Repo dennisbemer1007-pixel/Jobsy, base branch `acceptatie`, model Composer 2.5 (no Fast).
Read docs/scholen-review-fixes/PROMPT-F.md on branch docs/scholen-review-fixes and do exactly that.
Fix the F-part of review finding L8: split the largest scholen files into smaller ones. Pure refactor, no behaviour or text change.
All existing tests and screenshots must stay identical.
Open one PR into `acceptatie`. Do not merge.
```

---

Finding covered: **L8 (part F)** — very large files make handover hard: `PupilPortalService` (~1,830 lines), `SchoolPortalService` (~1,887), `PupilLeerlingJourneyEndpoints` (~1,500), `leerling-werelden-kies.css` (~3,950 lines, ~30× `!important`). Part A of L8 (one question-set source per session + contract tests) is done in PR A; start F only after A–E are merged, and not while g78-3 (LOB-13) is in flight (merge conflicts).

## Rules
- **No behaviour change**: same routes, same HTML output, same texts, same CSS result. Only moves, renames of private members and extraction into new files/classes.
- Keep public interfaces (`IPupilPortalService`, `ISchoolPortalService`) unchanged; use `partial` classes or internal helper classes per topic.
- Small, reviewable commits (one topic per commit).

## Steps
1. `SchoolPortalService`: move `OuderbriefTemplate` and the retention-text helpers to their own files; split the rest by topic (klassen, leraren, resultaten/export, privacy/log) as `partial` files of ≤ 500 lines each.
2. `PupilPortalService`: split by topic (sessie/antwoorden, eiland/vakken, resultaat/droombaan, vrije tekst-controle) as `partial` files.
3. `PupilLeerlingJourneyEndpoints`: one file per page group (start/wereld/reis, eiland/vakken/puzzel, dit-ben-jij/paspoort/droombaan/dag, mbo-hbo); the `Map…` method stays the single entry point.
4. `leerling-werelden-kies.css`: split per component into `features/leerling/*.css` with the same cascade order; remove `!important` only where a specificity-equal selector gives the identical computed style (prove with the existing Playwright screenshot tests). Update the asset-version manifest.
5. Remove any remaining `new PupilQuestionBank…()` calls outside the registry (inject/resolve via the registry instead).
6. Proof in the PR body: line counts before/after; full test run with the same failures as baseline; screenshot tests unchanged.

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
