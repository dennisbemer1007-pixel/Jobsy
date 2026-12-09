# Build task: teacher dashboard, school role and export for schools (LOB-9)

You are a Cursor cloud agent working in `dennisbemer1007-pixel/Jobsy`. Build this step by step (steps 1–9). Dennis reviews the result on acceptatie, so keep every step small and working. **Commit and push after every step**, with a clear message, and update the PR description after each step.

Decisions from Dennis (09-12-2026):
- **Pupils and parents** never see match percentages. They only see the mini-meter (Subtiel 3).
- **Teachers** may see percentages, also the match % next to the mini-meter in the passport they open.
- **Progress** may be shown both as "x van y" **and** as %.
- **Teachers may view and download everything** (their own classes).
- The download checkbox **"Ik bewaar dit veilig"** is approved.
- **Roles:** a school admin may change a teacher into a school admin and a school admin into a teacher (both directions).
- **AIR code** (interessecode): add plain words next to the letters.
- **Log every download:** who, when, which pupil / class / export type.

Decisions from Dennis on the open points (09-12-2026, 13:49):
- **Privacy box on the teacher export page:** remove "geen percentages". Teachers may see percentages. The rest of the privacy text stays as in the mockup.
- **Words for the AIR code (interessecode):** use the existing app labels `Leraar.Riasec.*` (R = Maken, I = Onderzoeken, A = Creatief, S = Helpen, E = Leiden, C = Ordenen). Decided.
- **Teacher invite without a class is allowed.** A class can be linked later. The teacher list shows "Nog geen klas". A teacher without a class sees an empty state, not an error.
- **2FA reminder mail and Schoolrapport PDF:** if they do not exist yet, leave them out and list them in the PR.
- **Download log for the school admin:** on `/school/privacy` (School › Privacy & ouders). Decided.

## Hard rules
- Base branch: **`acceptatie`**. Open **one pull request against `acceptatie`**. Never target `main`. Never merge.
- Do **not** edit anything under `.github/workflows/`.
- Do **not** weaken, skip or delete guard tests (for example `NoPupilNameFieldsTests`, `MatchScoreNoPercentGuardTests`, `SchoolsFeatureGateGuardTests`). If a guard test fails because of your change, fix the code. If a guard test really asserts old behaviour, explain it in the PR and propose the update; do not silently change it.
- **Percentages:** pupils and parents never see a match percentage (only the mini-meter). Staff (teacher, school admin, Lobsy admin) may. The existing staff flag `showStaffMatchPercent` in `Jobsy.Web/Scholen/PupilG78PassportSsrHtml.cs` (already `true` from `Jobsy.Web/Scholen/TeacherCodeDetailSsrHtml.cs`) stays the switch for this. Do not add percentages to any pupil or parent page.
- **Facts only:** only show counts and data that exist in the app. Never invent numbers, names or dates. If data for a card, column or export does not exist, **leave it out** and list it in the PR as an open point.
- No pupil names anywhere. Lobsy only knows codes; the school keeps its own name list. Say this in the UI where the mockups say it.
- Anonymity: group results only from **5 completed tests** (`SchoolAnonymity.MinGroupSize = 5` in `Jobsy.Core/Scholen/SchoolAnonymity.cs`). Do not lower this.
- UI text: simple Dutch (B1), no unexplained jargon. Keep the Dutch labels from the mockups.
- House style: soft cream / light-gold areas, thin lines, rounded cards. Dark blue `#0a2044` only for headings, accents and the primary button. No large dark blocks.
- **Copy the mockups literally:** same colours, fonts, spacing, rounded cards, labels and badges (NIEUW / AANGEPAST are mockup annotations only, do not build them).
- The Lobsy coach (lobster) stays bottom-right (`BusinessCoachSsr.AppendDock` in `Jobsy.Web/Scholen/ScholenPortalSsrFrame.cs`) and must not cover buttons or input fields, also on mobile.
- Do not touch secrets, JWT keys, pupil codes or sessions. Never print passwords or secrets in logs, tests or the PR.
- Only **one** cloud agent works on this. Do not start other agents.

## Reference files in this folder (`docs/school-leraren/`)
Approved mockups. The top strip of each image explains the labels NIEUW (proposal) and AANGEPAST (existing part that changes).

| File | What it shows |
|---|---|
| `0-overzicht-1-lerarendashboard.png` | Overview: teacher dashboard, desktop + mobile |
| `0-overzicht-2-schoolrol.png` | Overview: school role (leraren page + invite), desktop + mobile |
| `0-overzicht-3-export.png` | Overview: export for teacher and school admin, desktop + mobile |
| `1-lerarendashboard-groepsbeeld-desktop.png`, `…-mobiel.png` | Teacher class overview, 5 or more pupils finished: status tiles, KPIs, progress, groepsbeeld, code table with "Open paspoort" |
| `1-lerarendashboard-vergrendeld-desktop.png`, `…-mobiel.png` | Same page, fewer than 5 finished: groepsbeeld locked ("Nog 3 afgeronde tests nodig.") |
| `2-schoolrol-overzicht-desktop.png`, `…-mobiel.png` | School › Team › Leraren: "Wie mag wat?", "Waarom 2FA?" in 3 steps, 2FA count + reminder, "1 klas zonder leraar", table with column **Rol** and "Rol wijzigen" |
| `2-schoolrol-uitnodigen-klassen-desktop.png`, `…-mobiel.png` | Invite with **Rol** choice, classes, 2FA required; "Dit ziet Daan" preview; "Wat gebeurt er daarna?"; "Klassen wijzigen voor …" |
| `3-export-leraar-desktop.png`, `…-mobiel.png` | Teacher › Exporteren: deletion date, privacy box, export cards, per-pupil list, previews, "Voor je downloadt" checkbox |
| `3-export-schoolbeheerder-desktop.png`, `…-mobiel.png` | School › Resultaten: interessecode with words, "Exporteren ⌄" menu |
| `source/*.html` | HTML + CSS the mockups were rendered from. Use it for exact colours, sizes and spacing. |
| `source/*.py`, `source/img/` | Scripts and lobster image used to render the mockups (reference only). |

## Existing code to reuse (checked on `acceptatie`, 09-12-2026)
Do not build second versions of these. Extend them.

**Teacher portal (web, SSR HTML)**
- Routes: `Jobsy.Web/Hosting/TeacherPortalOverviewEndpoints.cs` (`/leraar/klas/{classId}`, `/leraar/klas/{classId}/code/{codeId}`), `TeacherPortalCodesEndpoints.cs`, `TeacherPortalReadOnlyEndpoints.cs` (`/groep`, `/droombanen`, `/materiaal`), `TeacherCodeListFileEndpoints.cs` (`codelist.pdf`, `codelist.csv`), `TeacherPupilReportPdfEndpoints.cs` (`code/{codeId}/report.pdf`).
- Pages: `Jobsy.Web/Scholen/TeacherKlasOverviewSsrHtml.cs` (class overview, KPI row, code table, groepsbeeld preview), `TeacherCodesSsrHtml.cs`, `TeacherGroupInsightsSsrHtml.cs`, `TeacherCodeDetailSsrHtml.cs` (opens the G78 passport for staff with `showStaffMatchPercent: true`), `TeacherOverviewChartSvg.cs` (donut).
- Navigation / shell: `Jobsy.Web/Navigation/ScholenNav.cs` (`TeacherGroupsForClass`, teacher bottom nav), `Jobsy.Web/Scholen/ScholenPortalShell.cs`, `ScholenPortalSsrFrame.cs`.
- Service: `Jobsy.Infrastructure/Scholen/TeacherPortalService.cs` (`ITeacherPortalService`: overview, codes, group, dream jobs, code detail, `BuildPupilReportPdfAsync`, `BuildCodeListPdfAsync/CsvAsync`).
- DTOs: `Jobsy.Core/Contracts/Scholen/TeacherPortalDtos.cs` (`TeacherClassOverviewDto` has `CompletedCount`, `InProgressCount`, `NotStartedCount`, `CompletedPercent`, `RetentionBanner`; `TeacherGroupInsightsDto.Visible`; `RiasecBarDto`).

**School portal (school admin)**
- Pages: `Jobsy.Web/Hosting/SchoolPortalEndpoints.cs` (`/school/leraren`, `/school/resultaten`, …). Forms: `Jobsy.Web/Hosting/SchoolPortalFormEndpoints.cs`:
  - **`POST /school/leraren/invite`** (invite), `POST /school/leraren/{teacherUserId}/assign` (classes), `…/resend`, `…/remove`. All `SchoolAdminOnly`.
- HTML: `Jobsy.Web/Scholen/SchoolPortalSsrHtml.cs` (`TeachersList(...)` = Leraren page + invite form, `Results(...)` = Resultaten with the "Interessecode" column).
- API: `Jobsy.Api/Controllers/SchoolTeachersController.cs` (`api/school/teachers`: list, classes, resend-invite, delete), `SchoolPortalController.cs`, `SchoolClassesController.cs`.
- Services: `Jobsy.Infrastructure/Scholen/SchoolPortalService.cs`, `SchoolStaffInviteService.cs` (`ISchoolStaffInviteService` already has `InviteTeacherAsync` **and** `InviteSchoolAdminAsync`; the private `InviteAsync` takes a role), `SchoolScopeService.cs` (who may see which class).
- Invite data: `SchoolStaffInvite.Role` (`Jobsy.Core/Entities/Scholen/SchoolStaffInvite.cs`). `InviteTeacherRequest(FullName, Email, ClassIds)` has **no role field yet**.
- Teacher list DTO `SchoolPortalTeacherListItemDto` (`Jobsy.Core/Contracts/Scholen/SchoolPortalDtos.cs`) has **no role field yet**.
- "Klas zonder leraar" already exists as a to-do: `SchoolTodoKind.ClassWithoutTeacher` in `Jobsy.Core/Scholen/SchoolTodoBuilder.cs`.
- Lobsy admin invites teachers per school too: `Jobsy.Api/Controllers/AdminSchoolsController.cs` (`{schoolId}/invite-teacher`, `{schoolId}/invite-admin`) and `Jobsy.Web/Components/Admin/Sections/ScholenAccountsSection.razor`.

**Passport**
- Web: `Jobsy.Web/Scholen/PupilG78PassportSsrHtml.cs`, mini-meter `PupilG78MiniMeterChipHtml.cs`.
- PDF: `Jobsy.Infrastructure/Scholen/PupilReportPdfService.cs`, `Passport/PupilPassportPdfService.cs`, `Passport/PupilPassportGroep78PdfRenderer.cs` (QuestPDF).

**Deletion date**
- `SchoolPortalService.BuildRetentionBanner(...)` builds "Op {datum} worden de leerlinggegevens van {schooljaar} verwijderd. Download wat je nodig hebt." It only shows in the last 30 days. Cutoff comes from `Jobsy.Core/Scholen/SchoolYear.cs` (default 31 July).

**Audit / access logging (reuse for the download log)**
- `PersonalDataAccessLog` (`Jobsy.Core/Entities/PersonalDataAccessLog.cs`): append-style AVG log "who accessed whose data, which resource, when". Fields: `OccurredAt`, `ActorUserId`, `ActorRole`, `SubjectPupilCodeId`, `Resource` (for example `school.pupil-code`, `school.codelist`), `Action` (`view`, `pdf`, `export`, `download`, …), `Reason`, `IpHash`. Retention 730 days (`PrivacyConstants.PersonalDataAccessLogRetentionDays`).
- Writer: `IPersonalDataAccessLogger` / `PersonalDataAccessLogger` (`Jobsy.Core/Interfaces/IPersonalDataAccessLogger.cs`, `Jobsy.Infrastructure/Services/PersonalDataAccessLogger.cs`).
- Already used for staff: `TeacherPortalService.LogPupilCodeViewAsync` / `LogPupilCodePdfAsync` (passport view / PDF per code) and `SchoolPortalService.LogCodelistAccessAsync` (code list, with `Reason: "classId=…"`).
- Lobsy admin already has a viewer: API `GET api/admin/personal-data-access-log` (`Jobsy.Api/Controllers/AdminController.cs`), page `/admin/beveiliging/gegevensinzage`.
- Separate admin action trail: `AdminAuditEvent` + `AdminAuditLog` (append-only via `AdminAuditAppendOnlyInterceptor`). Use it for role changes (`AdminAuditKeys.UserRoleChange`), not for downloads.

**Interessecode (AIR) words**
- The teacher groepsbeeld already writes the word with the letter: `TeacherGroupInsightsSsrHtml.cs` → `$"{culture[b.KidLabelKey]} ({b.Letter})"`, labels `Leraar.Riasec.*` in `Jobsy.Web/Localization/UiStringsScholen.cs`: R = Maken, I = Onderzoeken, A = Creatief, S = Helpen, E = Leiden, C = Ordenen.
- The school Resultaten table shows only the letters (`row.InterestCode`).

**Styling:** `Jobsy.Web/wwwroot/css/features/scholen.css`. **Texts:** `Jobsy.Web/Localization/UiStringsScholen.cs`.

---

## Step 1: teacher dashboard – "Zo staat de klas ervoor" and progress
Mockups: `1-lerarendashboard-groepsbeeld-desktop.png`, `1-lerarendashboard-vergrendeld-desktop.png` (+ mobile).
- On `/leraar/klas/{classId}` (`TeacherKlasOverviewSsrHtml.cs`) add the new card **"Zo staat de klas ervoor"** under the header buttons: one sentence "5 van de 8 leerlingen zijn klaar. 1 is bezig. 2 moeten nog beginnen." and one small tile per pupil code with the code and status (Klaar / Bezig / Nog niet gestart). Legend: "Klaar: tik om het paspoort te openen", "Bezig", "Nog niet gestart". A tile of a finished pupil links to `/leraar/klas/{classId}/code/{codeId}`.
- KPI "Afgerond": keep "5/8", add the line **"5 van 8 leerlingen"** and keep the existing percentage (`CompletedPercent`). So progress shows **x van y and %**.
- Header buttons: add **"Exporteren"** (gold outline, download icon). It links to the new export page (step 6). Until step 6 exists, leave the button out.
- Add "Downloaden › Exporteren" to the teacher side menu and make sure the mobile bottom nav still fits.
- Use only the counts from `TeacherClassOverviewDto`. No new computed scores.
- **Commit:** "Leraar: Zo staat de klas ervoor + voortgang als x van y en %"

## Step 2: teacher dashboard – groepsbeeld from 5 and "Open paspoort"
- Card **"Groepsbeeld van de klas"** with badge "Anoniem · vanaf 5 afgeronde tests":
  - 5 or more finished (`TeacherGroupInsightsDto.Visible`, based on `SchoolAnonymity.MinGroupSize`): show the three columns Interesses in de klas / Wat drijft de klas / Droombanen ("x van 5"), the text "Dit zijn de antwoorden van de 5 leerlingen die klaar zijn. Je ziet geen namen en niet wie wat koos.", "Gesprek in de klas" and the link "Alle groepsresultaten" to `/leraar/klas/{classId}/groep`. Reuse the data and rendering of `TeacherGroupInsightsSsrHtml.cs` / the existing insights preview.
  - Fewer than 5: locked state with 5 dots ("2 van 5 afgeronde tests") and "Nog 3 afgeronde tests nodig. Dan verschijnt hier het groepsbeeld. We wachten op 5 kinderen, zodat je nooit kunt zien wat één kind koos. Dit is om de privacy van de kinderen."
- Code table "Leerlingcodes":
  - New search field "Zoek op code of nummer" and filter chips Alle / Afgerond / Bezig / Nog niet gestart (client-side filter on the rows that are already loaded is fine).
  - Column **Paspoort**: finished → button **"Open paspoort"** to the existing code detail page; not finished → grey text "Paspoort komt na afronden". (Today the link says "Bekijk", `Leraar.Codes.View`.)
  - Progress column keeps the bar + "60/60".
  - Footer: "De volgorde is de volgorde van de codes. Er is geen ranglijst."
- Percentages for teachers: if the passport on the code detail page shows the mini-meter, teachers keep the match % next to it (`showStaffMatchPercent: true`). Do not change pupil or parent pages.
- **Commit:** "Leraar: groepsbeeld vanaf 5 en Open paspoort per leerling"

## Step 3: interessecode (AIR) with plain words
Mockup: `3-export-schoolbeheerder-desktop.png` ("Per code" table, column Interessecode: "AIR" with "Praktisch · Onderzoekend · Creatief" under it).
- On school `/school/resultaten`, "Per code" table (`SchoolPortalSsrHtml.Results`): show the letters in bold and under them the words, separated by " · ".
- Use **one shared helper** that maps letters to words, based on the existing `Leraar.Riasec.*` labels, so teacher and school views use the same words. Do not hard-code a second list.
- Same treatment wherever staff sees an interessecode per code (teacher code list / code detail), if it is shown there.
- **Decided:** use the existing app labels `Leraar.Riasec.*`: R = Maken, I = Onderzoeken, A = Creatief, S = Helpen, E = Leiden, C = Ordenen. The mockup shows other words ("Praktisch · Onderzoekend · Creatief"); do not copy those words. Copy the mockup's layout (letters bold, words under them).
- **Commit:** "Resultaten: interessecode met woorden erbij"

## Step 4: school role – Leraren page
Mockups: `2-schoolrol-overzicht-desktop.png` (+ mobile). Page `/school/leraren` (`SchoolPortalSsrHtml.TeachersList`).
- Card **"Wie mag wat?"**:
  - "Een leraar of een schoolbeheerder. Je kiest dit als je iemand uitnodigt. Je kunt het later wijzigen."
  - **Schoolbeheerder:** "Regelt klassen, codes, leraren en privacy. Ziet alle klassen en de totalen van de school."
  - **Leraar:** "Ziet alleen de eigen klassen: codes, voortgang en paspoorten van de leerlingen."
- Card **"Waarom 2FA?"** with 3 steps: **1 Wachtwoord** (Zoals altijd.) › **2 Code uit de app** (Op je telefoon.) › **3 Binnen** (Klaar!). Under it: "Inloggen met Microsoft of Google van school telt ook." This is an explanation only; do not change the MFA logic (`SchoolStaffMfaGate`).
- Banner **"3 van 4 collega's hebben 2FA aan"** / "1 collega moet het nog instellen. Dat kan in 2 minuten." + button "Stuur herinnering aan …". Count from `AuthenticatorEnabled` on the list. If there is no existing reminder mail for school staff, show the count but leave the reminder button out and list it in the PR.
- Banner **"1 klas zonder leraar"** / "Klas 8B heeft nog geen leraar." + "Leraar kiezen" (opens the class assignment). Reuse `SchoolTodoKind.ClassWithoutTeacher` from `SchoolTodoBuilder`; do not compute it twice.
- Table: add column **Rol** (pill "Schoolbeheerder" / "Leraar") after Naam. Add **Rol** to `SchoolPortalTeacherListItemDto`. Columns: Naam, Rol, Eigen klassen, 2FA, Status, Laatst ingelogd, actions. Footer: "Een leraar ziet alleen de klassen die je aanvinkt. Een schoolbeheerder ziet alle klassen."
- **Commit:** "Schoolrol: Wie mag wat, 2FA in 3 stappen, kolom Rol, klassen zonder leraar"

## Step 5: school role – invite with role, "Dit ziet Daan", role change
Mockups: `2-schoolrol-uitnodigen-klassen-desktop.png` (+ mobile).
- Invite form (`/school/leraren?invite=1`, posts to **`POST /school/leraren/invite`**): add **Rol** choice with two cards: **Leraar** ("Ziet alleen de eigen klassen.") and **Schoolbeheerder** ("Ziet alle klassen en regelt het team.").
  - Extend `InviteTeacherRequest` with an optional role (default Leraar, so existing callers and the Lobsy admin invite keep working). In `InviteTeacherAsync` in the web form endpoint, pass the role to the existing `ISchoolStaffInviteService` (`InviteTeacherAsync` / `InviteSchoolAdminAsync`). Do not write a second invite flow.
  - Classes: checkboxes with "ook: Bram Bakker" or "nog geen leraar". For a school admin the class choice is not needed.
  - Box "Tweestapsverificatie · Verplicht": "Na de eerste keer inloggen stelt de leraar een authenticator-app in. Inloggen met Microsoft of Google van school telt ook."
  - Keep the existing school e-mail domain check.
  - **Decided: a teacher invite without a class is allowed.** Today two places reject it with "Koppel minstens één klas.": the web form validation in `Jobsy.Web/Hosting/SchoolPortalFormEndpoints.cs` and `SchoolStaffInviteService.InviteAsync` in `Jobsy.Infrastructure/Scholen/SchoolStaffInviteService.cs`. Remove that requirement for the **invite** only. Keep the check that chosen classes belong to the school. Do not weaken any guard test; if a test asserts the old rule, explain it in the PR and propose the update.
  - The class can be linked later with the existing "Klassen wijzigen" flow (`POST /school/leraren/{id}/assign`).
  - In the Leraren table, a teacher without a class shows the chip **"Nog geen klas"** (see `2-schoolrol-overzicht-desktop.png`, row Daan de Groot).
  - A teacher without a class who logs in must see an **empty state, not an error**. `/leraar` (`Jobsy.Web/Hosting/TeacherPortalEntryEndpoints.cs`) already shows an empty state with `Leraar.NoClass` = "Je hebt nog geen klas. Vraag je schoolbeheerder om je aan een klas te koppelen." Reuse it and check that no other teacher page or API call fails for a teacher without classes. Add a test for invite without a class and for the empty state.
- Right side **"Dit ziet Daan"**: "Met de rol Leraar en de klassen 7A en 7B:" ✓ Codes en voortgang van 7A en 7B ✓ Paspoort van elke leerling die klaar is ✓ Groepsbeeld (vanaf 5 afgeronde tests) ✗ Geen andere klassen ✗ Geen schoolgegevens of andere leraren ✗ Geen namen. Die houdt de school zelf bij. For role Schoolbeheerder the list changes to what a school admin sees. Update the preview when the role or classes change (small script, progressive enhancement).
- **"Wat gebeurt er daarna?"**: 1 Daan krijgt een e-mail met een knop. 2 Daan kiest een wachtwoord. 3 Daan zet 2FA aan met een app op de telefoon. 4 Daan ziet zijn klassen.
- **"Klassen wijzigen voor {naam}"**: reuse the existing assign flow (`?assign=`, `POST /school/leraren/{id}/assign`). Add the hint "Klas 8B heeft nog geen leraar. Kies een leraar, zodat de ouders en kinderen iemand hebben om te vragen."
- **Role change (both directions), school admin only:**
  - Row action **"Rol wijzigen"**. Confirmation popup: "Rol wijzigen voor Bram Bakker?" with one sentence about what changes ("Bram ziet dan alle klassen en kan leraren beheren." / "Bram ziet dan alleen de eigen klassen.").
  - New form endpoint `POST /school/leraren/{teacherUserId}/role`, `SchoolAdminOnly`, antiforgery. Only between `Teacher` and `SchoolAdmin`, only within the same school (use `SchoolScopeService`).
  - Safety: a school admin may not remove the last active school admin of a school; show "Er moet altijd één schoolbeheerder zijn." The person keeps 2FA.
  - Write an audit entry with `AdminAuditKeys.UserRoleChange` (old role → new role, no passwords).
  - After a change the user's rights follow the new role on the next request; if the role is cached in the login cookie, explain in the PR what happens.
- **Commit:** "Schoolrol: rol kiezen bij uitnodigen, Dit ziet Daan, rol wijzigen"

## Step 6: export page for the teacher
Mockups: `3-export-leraar-desktop.png` (+ mobile).
- New page **`/leraar/klas/{classId}/exporteren`** (teacher + school admin of that school, same scope checks as the other teacher pages). Menu item "Downloaden › Exporteren". Header: "Exporteren", "Klas 7A · Groep 7 · 2026–2027 · 8 codes, 5 klaar".
- **Deletion date** line: "Op 1 juli 2027 worden de leerlinggegevens van 2026–2027 verwijderd. Download wat je nodig hebt." Reuse the date logic of `SchoolPortalService.BuildRetentionBanner` but **always** show it on this page (the banner itself only shows in the last 30 days). Refactor the date calculation into a shared helper instead of copying it.
- **Privacy box "Dit zijn gegevens van kinderen"**. Text as in the mockup, but **without "geen percentages"** (decided: teachers may see percentages):
  - "Je ziet codes, geen namen. De namenlijst houd je zelf."
  - "Alleen wat de leerling zelf invulde."
  - "Geen cijfers, geen ranglijst."
  - "Bewaar het bestand veilig: op de schoolschijf. Niet in een gewone e-mail of op een USB-stick."
  - "Verwijder het bestand als je klaar bent."
  - "Lobsy schrijft op wie wat downloadt. Alleen de school kan dit lezen."
- **Hele klas** cards:
  - Codelijst PDF → existing `codelist.pdf`.
  - Codelijst CSV → existing `codelist.csv`.
  - **Klasoverzicht CSV** (new): per code status, afgerond op, interesses, wat je belangrijk vindt, droombaan. No name column. Only data the pupil filled in.
  - **Alle paspoorten PDF** (new): one PDF with one passport per finished pupil. Build it by rendering each passport with the existing pupil passport PDF code (`TeacherPortalService.BuildPupilReportPdfAsync` path / `PupilPassportGroep78PdfRenderer`) and combining the pages in one QuestPDF document. Only finished pupils.
  - **Groepsbeeld PDF** (new): the anonymous groepsbeeld, only from 5 finished tests (`SchoolAnonymity.MinGroupSize`). Use the same group data as the groepsbeeld card. Below 5: card disabled with "Alleen als 5 of meer leerlingen klaar zijn. Nu: 2."
  - "Wat zit er niet in?": "Namen, losse antwoorden of scores. Alleen de uitkomst die de leerling zelf zag." (The mockup says "scores of percentages"; "percentages" is removed here too, for the same decision.)
- **Eén leerling**: list of finished pupils with "Paspoort (PDF)" → existing `report.pdf`.
- Previews "Zo ziet het klasoverzicht eruit" and "Zo ziet een paspoort-PDF eruit" as in the mockup (small static example built from the real class data; if not feasible, leave out and list it).
- **"Voor je downloadt"** box: checkbox **"Ik bewaar dit bestand veilig en verwijder het als ik klaar ben."** Every download button on this page is disabled until the box is checked. Also check on the server: the download endpoints for these exports require the confirmation (for example a form POST or a `confirmed=1` parameter); without it, no file and no log entry. Show the file name ("Bestandsnaam: Lobsy_klas-7A_2026-12-09.csv").
- Teachers may download everything of their own classes. Do not add extra limits for teachers.
- **Commit:** "Export: exportpagina voor de leraar met privacybox en bevestiging"

## Step 7: export menu for the school admin
Mockups: `3-export-schoolbeheerder-desktop.png` (+ mobile). Page `/school/resultaten`.
- New button **"Exporteren ⌄"** top-right with a dropdown:
  - **Totalen per klas** (CSV): "Alleen klassen met 5 of meer afgeronde tests".
  - **Per code (klas 7A)** (CSV): "Status, interesses, drijfveer, droombaan".
  - **Schoolrapport** (PDF): "Anonieme totalen van de hele school".
- Reuse existing exports where they exist (`ISchoolReportingService.ExportCsvAsync` is the Lobsy admin "rapportage.csv"; check whether it can be scoped to one school). If a school report PDF does not exist, leave that item out and list it in the PR. Do not build a PDF with invented content.
- Same privacy line and same required checkbox "Ik bewaar dit veilig" before a download.
- School admins only see their own school.
- **Commit:** "Export: exportmenu voor de schoolbeheerder"

## Step 8: download log (every download), visible to school admin and Lobsy admin
Decision: **log every download** by school staff: who, when, which pupil / class / export type.
- Reuse **`PersonalDataAccessLog`** + **`IPersonalDataAccessLogger`**. Do not create a parallel log.
  - It already logs passport views/PDFs per pupil code and code list downloads (class id in `Reason`). Make **all** export/download endpoints write a log entry: codelist PDF/CSV, klasoverzicht CSV, alle paspoorten PDF, groepsbeeld PDF, pupil passport PDF, school admin exports. Action `download` (or the existing `pdf`/`export` values, keep them consistent).
  - For "which pupil / class / export type" the table has `SubjectPupilCodeId` and `Reason`, but no school or class column. Prefer a small additive migration with nullable `SchoolId`, `SchoolClassId` and an export-type key (for example `school.export.klasoverzicht-csv`). If you keep class id in `Reason`, explain why in the PR. Never store pupil names; pupil codes are fine.
  - Downloads are logged even if the file is generated again later; one entry per download.
- **School admin view (decided):** a list "Downloads" on **`/school/privacy`** (School › Privacy & ouders). Columns: Wanneer, Wie, Rol, Wat (export type), Klas, Code. Only the own school. Text: "Lobsy schrijft op wie wat downloadt. Alleen de school kan dit lezen."
- **Lobsy admin view:** under **Admin › Scholen** (sub-tabs Dashboard · Beheren · Accounts · Instellingen, `Jobsy.Web/Navigation/AdminPillarNav.cs`). Add a "Downloads" list, filtered per school, reusing the data of `GET api/admin/personal-data-access-log`. Put it as a chip under Beheren; do not add a fifth sub-tab.
- Show times in Europe/Amsterdam.
- **Commit:** "Downloads: elke download gelogd, zichtbaar voor schoolbeheerder en Lobsy-admin"

## Step 9: polish, mobile and screenshots
- Check 1280 and 390 for every screen in this brief. Fix clipping, overlapping and the coach covering buttons or fields.
- Playwright screenshots at **1280** and **390** of: teacher class overview (groepsbeeld shown), teacher class overview (groepsbeeld locked), school Leraren page, invite with role + "Dit ziet Daan", role-change popup, teacher export page (checkbox unchecked and checked), school admin export menu, download log (school admin) and download log (Lobsy admin › Scholen). Put each screenshot next to the matching mockup.
- **Commit:** "School/leraren: polish en screenshots"

---

## Still to list in the PR (not decided)
1. **2FA reminder button** and **Schoolrapport PDF** for the school admin: if the underlying mail / PDF does not exist yet, leave them out and list them in the PR.

The other earlier open points are decided; see "Decisions from Dennis on the open points" at the top.

## Gate (must pass before you mark the PR ready)
1. `dotnet build -c Release` with **0 warnings**.
2. `dotnet format whitespace --verify-no-changes` clean.
3. Unit tests: **no new failures** compared with the acceptatie baseline. Record the baseline first (run the tests on `acceptatie`) and put both results in the PR. The acceptatie base had about 39–40 known failures; those are not yours.
4. CI checks **quality** and **e2e-functional** green.
5. Playwright screenshots at **1280** and **390** (step 9), attached to the PR.

## Pull request
- Base: `acceptatie`. Do not merge. Mark it ready for review only when the gate passes.
- Title: "Scholen: lerarendashboard, schoolrol (rol wijzigen) en export met downloadlog"
- Body:
  - **Per-step table**: step · what changed · status · commit.
  - Table of new/changed URLs and endpoints (old → new).
  - Download log: which downloads are logged, which fields, where school admin and Lobsy admin see it.
  - List of cards/exports left out because the data does not exist.
  - The "still to list" point above, plus any other cards or exports you left out.
  - How the decisions at the top were applied (privacy text without "geen percentages", `Leraar.Riasec.*` words, invite without a class + empty state, download log on `/school/privacy`).
  - Screenshots 1280 / 390 next to the mockups.
  - Gate results: build, format, unit tests vs acceptatie baseline, quality, e2e.
