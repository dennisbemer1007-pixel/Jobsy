# g78-3 vragenlijst (80) — docs only

**Revision v2 (COTAN), approved by Dennis on 2026-12-09. Nothing is built yet.**

Start with `PROMPT.md` (build instructions, English). Background: `CONSTRUCT.md` (construct, scales, scoring, pilot plan, Dutch).
Items: `items-g78-3.json` (source of truth) / `items-g78-3.md` (readable tables, incl. changes vs draft 1). Mockups: `mockups/` (unchanged).

Summary of v2:
- 80 items shown = 75 scored + 5 control items (unchanged control items 9081–9085). Puzzle after 20/40/60, pauze-eiland after 40.
- Scales: Werkstijl 5 × 6 items, Interesses (RIASEC) 6 × 10 items (every letter pair twice), Waarden 5 × 6 items. Cultuur is no longer measured.
- Scoring: every item always counts; side A scale gets 6 − answer, side B scale gets the answer; scale % = (mean − 1) / 4 × 100. Scores run 0–100. g78-2 is unchanged.
- New ids 9201–9252; 23 scored ids kept with unchanged texts.
- Result texts per id and side: `jeA`/`jeB` (main clause; new for 9061–9068 and 9201–9252, identical to g78-2 for 9001–9060) and `datA`/`datB` (subordinate clause, all 75 scored ids). Leesproef word list: `CONSTRUCT.md` §13.

Decisions by Dennis (2026-12-09):
- v2 approved as is; Culture is dropped.
- All 80 items in one session, puzzle after 20/40/60, pauze-eiland after 40.
- Thresholds 55 / 60 / 70 unchanged for now (review after the pilot).
- Session duration text for g78-3: **"ongeveer 45 tot 60 minuten"**. New constant `PupilSessionDuration.Groep78V3`; the shared `Groep78` ("ongeveer 30 minuten") stays for g78-2. Places and routing: `PROMPT.md` Step 8.

Open notes for later (not part of the build): 9065 schoolmarkt (checked in the leesproef), which comparison test to use, a possible derived "werkplek" overview.

Places that hard-code item counts or id ranges (handled in `PROMPT.md` Steps 1, 8 and 9): `PupilQuestionSetRegistry` (worlds of 15, puzzles 15/30/45, island 30), `PupilFlow.IsKnownPupilItemId` (9001–9060, 9101–9200), `PupilQuestionBank.Count = 60` (g78-1), `SchoolPortalService.OuderbriefTemplate` ("60 korte vragen"), `UiStringsScholen` (`School.QuestionSet.Groep78`, `School.Class.SetNote.G78.Body`, `Leerling.G78.Island.MetaProgress`, `Leerling.G78.Island.JourneyMeta`, `Leerling.G78.Result.JourneyMeta`), `wwwroot/docs/scholen/lesbrief-lobsy.html`, `Help/PageHelpDocs.cs` ("Resultaat na 60 vragen"), per-id tables that only list 9001–9060, and tests that pin 60 / 15 per world.
