# PROMPT C — Leraar- en schoolportaal: export, leraren, logboek, taal, contrast, pdf-tags

## Pointer prompt (paste this in Cursor)

```
Repo dennisbemer1007-pixel/Jobsy, base branch `acceptatie`, model Composer 2.5 (no Fast).
Read docs/scholen-review-fixes/PROMPT-C.md on branch docs/scholen-review-fixes and do exactly that.
Fix review findings M3, M4, M5, L4, L5 and the C-part of L3 (enkelvoud/meervoud in leraar- en schoolportaal).
Teacher and school-admin screens only; copy every Dutch text literally.
Open one PR into `acceptatie` with screenshots at 390/1280 px. Do not merge.
```

---

Findings covered: **M3, M4, M5, L3 (teacher/admin plurals), L4, L5**.
Start this after PR B is merged (B changes the school-admin per-code view; do not undo that).

## Step 0 — Read first

- `Jobsy.Infrastructure/Scholen/TeacherPortalService.cs` (`school.export.klasoverzicht-csv`, the preview on Exporteren)
- `Jobsy.Web/Scholen/TeacherPortalReadOnlySsrHtml.cs` / the Exporteren SSR page
- `Jobsy.Infrastructure/Scholen/SchoolPortalService.cs` (teachers list status, download log, dashboard KPIs)
- `Jobsy.Web/Localization/UiStringsScholen.cs` (`School.Dim.Val.*`, `School.Status.*`, `Leraar.ClassStatus.Summary` ~323, `School.Kpi.Classes`, `Leraar.Kpi.Codes`, `School.Teachers.StatusInvited` ~166)
- the RIASEC word labels already used on Schoolbeheer › Resultaten ("Maken · Creatief · Helpen") — reuse that helper
- QuestPDF renderers for pupil passport, parent answers, codelijst, groepsbeeld

## Step 1 — M3: Klasoverzicht (CSV) in plain Dutch, preview = file

1. Columns (header literal): `code;status;afgerond_op;interesses;belangrijkste_drijfveer;droombaan`
2. Values:
   - status: "Afgerond", "Bezig", "Nog niet gestart" (same words as the screens; no `Completed`/`NotStarted`)
   - afgerond_op: `dd-MM-yyyy` (Europe/Amsterdam), empty when not finished
   - interesses: the top RIASEC words joined with ", " (e.g. "Maken, Creatief, Helpen") — no letter code like "RAS"
   - belangrijkste_drijfveer: the existing `School.Dim.Val.*` words (e.g. "Samen met anderen", "Verschil maken") — no `Impact`/`Connection`
   - droombaan: the job **title** (`PupilPassportLocalizedCopy.JobTitle(key, "nl")`, e.g. "Dierenverzorger"), or "Nog niet gekozen"; never an internal key
   - when PR A's `PupilG78Signal` says there is no fact: "Nog geen duidelijk beeld"
3. UTF-8 with BOM, `;` separator (Excel NL).
4. The preview "Klasoverzicht (eerste regels)" on Exporteren is produced by **the same builder** (first 3 rows), so it can never differ from the file. Test: preview rows == first 3 data rows of the CSV.
5. Line under the card stays "Status, interesses en droombaan per code."

## Step 2 — M4: teacher status "Actief"

1. A staff account shows "Uitgenodigd" until its first successful login (password + 2FA). After that: "Actief".
2. Add `School.Teachers.StatusActive` = "Actief". Derive from existing data (e.g. last login / 2FA enabled); add a field only if nothing usable exists.
3. Test: invited-only account → "Uitgenodigd"; account that logged in → "Actief".

## Step 3 — M5: readable download log

1. "Wat" column: map event keys to Dutch (literal). Unknown keys → "Bestand gedownload".

| Event key | Text |
|---|---|
| `school.export.klasoverzicht-csv` | "Klasoverzicht (CSV) gedownload" |
| `school.export.groepsbeeld-pdf` | "Groepsbeeld (PDF) gedownload" |
| `school.export.alle-paspoorten-pdf` | "Alle paspoorten (PDF) gedownload" |
| `school.export.per-code-csv` | "Overzicht per code (CSV) gedownload" |
| `school.export.klassentotalen-csv` | "Totalen per klas (CSV) gedownload" |
| `school.export.codelijst-pdf` | "Codelijst (PDF) gedownload" |
| `school.export.codelijst-csv` | "Codelijst (CSV) gedownload" |
| `school.export.ouderstrookjes-pdf` | "Ouderstrookjes (PDF) gedownload" |
| `school.export.ouderstrookje-pdf` | "Ouderstrookje van één leerling (PDF) gedownload" |
| `school.parent-code.reset` | "Nieuwe oudercode gemaakt" |
| per-pupil passport PDF (find its key) | "Paspoort van één leerling (PDF) gedownload" |

2. "Wie" column: "{naam} ({rol})" with rol "leraar" or "schoolbeheerder" — never "Teacher"/"SchoolAdmin". If the name already ends with a role word (demo data "Demo Leraar"), still show the role in brackets; do not strip names.
3. Test: every `school.export.*` key that the code can write has a Dutch text (reflection/grep-based guard test over the source keys).

## Step 4 — L3 (C-part): singular/plural

- `Leraar.ClassStatus.Summary`: split into singular/plural: 1 → "1 van de {1} leerlingen is klaar." ; otherwise "{0} van de {1} leerlingen zijn klaar." (keep the rest of the sentence parts as they are, also pluralized correctly).
- KPI tiles: "1 klas" / "{n} klassen"; "1 code" / "{n} codes"; "1 leraar" / "{n} leraren"; "1 leerling" / "{n} leerlingen". Labels in lower case after the number.
- Add one small helper `DutchCount.Format(n, "klas", "klassen")` and use it; no ad-hoc ifs.
- Test the 0, 1 and 2 cases (0 → "0 klassen").

## Step 5 — L4: contrast and keyboard (WCAG AA)

1. "Hier ben je" on the route: background must give ≥ 4.5:1 with white text. Use a darker gold from the palette (e.g. `#8f5d1d`; verify the ratio and pick the closest gold that passes).
2. Orange text on the passport: ≥ 4.5:1 and at least 12px.
3. Grey labels in the teacher pages: ≥ 4.5:1 on their background.
4. Scrollable results tables: wrapper gets `tabindex="0"`, `role="region"` and `aria-label="Resultaten per code"` (or the table's caption).
5. Run axe-core (Playwright) on the route, passport, teacher class overview and school Resultaten: 0 serious/critical contrast issues. Add or extend the e2e check.

## Step 6 — L5: tagged PDFs

1. Check whether QuestPDF 2025.12.4 supports tagged PDF / PDF/UA. If yes, enable it for: pupil passport, parent answers PDF, codelijst, ouderstrookjes, groepsbeeld.
2. In all cases set document metadata: Title (e.g. "Paspoort Lobsy"), Language `nl-NL`, Author "Lobsy".
3. If tagging is not supported in this version: do **not** upgrade packages in this PR; set the metadata and write in the PR body "Tagging: niet ondersteund in QuestPDF 2025.12.4 — voorstel: …".
4. Test: `pdfinfo` (or a PdfPig check) shows the Title and, if supported, `Tagged: yes`.

## Screenshots (390 and 1280)
Exporteren with the preview, the downloaded CSV opened as text, Leraren list, Privacy › Downloads, school dashboard KPIs, teacher class overview summary line.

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
