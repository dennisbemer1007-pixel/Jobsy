# Build task: admin area with 4 main tabs (Algemeen · Scholen · Onboarding · Vacatures)

You are a Cursor cloud agent working in `dennisbemer1007-pixel/Jobsy`. Build this step by step (steps 1–8). Dennis reviews each step on acceptatie, so keep every step small and working.

## Hard rules
- Base branch: **`acceptatie`**. Open **one pull request against `acceptatie`**. Never target `main`. Never merge.
- Do **not** edit anything under `.github/workflows/`.
- Do **not** weaken, skip or delete guard tests. If a test fails because of your change, fix the code, not the test. If a guard test asserts the old admin sidebar, explain in the PR and propose the update; do not silently change it.
- **Commit and push after every step** (1–8), with a clear message. Update the PR description after each step.
- Admin text: simple Dutch (B1), no jargon. The mockups use Dutch labels; keep them.
- Numbers on dashboards: **only real counts that exist in the app**. If a count does not exist yet, do **not** invent it and do **not** add a fake number. Leave the card out or show “nog niet beschikbaar”, and list it in the PR as an open point.
- No scores, percentages or rankings of children anywhere (AI Act). School counts are totals only; small groups stay masked (“< 5”) as the school report does today.
- House style: soft cream / light-gold areas, thin lines, rounded cards. Dark blue `#0a2044` only for headings, accents and the primary button. No large dark blocks.
- The Lobsy coach (lobster) stays bottom-right and must not cover buttons, also on mobile.
- Do not touch secrets, JWT keys, pupil codes or sessions.

## Reference files in this folder (`docs/admin-pijlers/`)
Approved mockups (Dennis approved them on 09-12-2026). Copy them literally: same colours, spacing, rounded cards, tab style.

| File | What it shows |
|---|---|
| `01-algemeen-overzicht.png`, `01b-algemeen-overzicht-mobiel.png` | Algemeen › Overzicht with the 3 pillar cards (a few key numbers each, link to the pillar tab), Te doen, Algemeen beheer tiles |
| `01c-scholen-dashboard-mobiel.png` | Scholen dashboard on mobile 390 (scrollable main tabs) |
| `02-scholen-dashboard.png`, `08-onboarding-dashboard.png`, `12-vacatures-dashboard.png` | Dashboard per pillar, same layout |
| `03-scholen-beheren.png`, `09-onboarding-beheren.png`, `13-vacatures-beheren.png` | Beheren: chips for the existing pages of the pillar + the list |
| `04-scholen-school-aanmaken-stap1.png`, `05-scholen-school-aanmaken-stap2-accounts.png` | School aanmaken in 2 steps (side drawer) |
| `06-scholen-accounts.png`, `10-onboarding-accounts.png`, `14-vacatures-accounts.png` | Accounts: form on the left, list on the right |
| `07-scholen-instellingen.png`, `11-onboarding-instellingen.png`, `15-vacatures-instellingen.png` | “Instellingen voor …” per pillar, **all** settings grouped |
| `16-algemeen-instellingen.png` | Algemeen › Instellingen, all settings grouped per pillar |
| `17-vergelijking-drie-pijlers.png` | The three pillar dashboards side by side: one identical template |
| `18-bevestig-schakelaar.png` | Confirmation popup “Weet je het zeker?” before a switch changes |
| `NOTES.md` | Mapping of existing admin pages to the new tabs and the setting-to-pillar mapping |
| `source/*.html` | HTML + CSS the mockups were rendered from. Use it for exact colours, sizes and spacing. |

---

## Step 1: the new admin shell (4 main tabs + sub-tabs)
- Replace the admin sidebar (`Jobsy.Web/Components/Admin/Shell/AdminSidebar.razor`, catalog `Jobsy.Web/Navigation/AdminNav.cs`) with:
  - **Main tabs on top:** Algemeen · Scholen · Onboarding · Vacatures (large, icon, small count pill for open to-dos, gold line on the active tab).
  - **Sub-tabs under the page title (small pills, lighter):**
    - Pillars: **Dashboard · Beheren · Accounts · Instellingen** (same order everywhere).
    - Algemeen: **Overzicht · Instellingen · Gebruikers & rollen · Financiën · Content · Beveiliging & systeem**.
- Same page template for all three pillars: title left, one primary button top-right (“+ School aanmaken” / “+ Kandidaat aanmaken” / “+ Vacature aanmaken”), then sub-tabs.
- Mobile (390): main tabs are one scrollable pill row (the next tab peeks in, with a small arrow hint). Sub-tabs scroll too. Nothing may be cut off.
- Keep the existing top bar (brand, environment badge, search, user) and breadcrumbs.
- URLs: propose `/admin` (Algemeen › Overzicht), `/admin/scholen…`, `/admin/onboarding…`, `/admin/vacatures…`. Use one shared layout/component for the shell and the sub-tabs (no copy-paste per pillar).
- **Old URLs keep working.** Existing admin routes must still open the right page. Use redirects or the existing aliases (`AdminNavItem.Aliases`). Add a test that every existing admin route resolves.
- **Commit:** "Admin: 4 main tabs and uniform sub-tabs"

## Step 2: Algemeen › Overzicht
- Three pillar cards (Scholen, Onboarding, Vacatures), each with 3 key numbers and a link “Naar Scholen →” to the pillar's Dashboard tab. Plus “Te doen” and the tiles “Algemeen beheer” (Instellingen, Gebruikers & rollen, Financiën, Content, Beveiliging & systeem, Te doen & feedback), as in `01-algemeen-overzicht.png`.
- Reuse the existing admin dashboard data (`AdminDashboardPanel`, `MetricDashboardCatalog`). Do not build a second metrics system.
- **Commit:** "Admin: Algemeen overview with 3 pillar cards"

## Step 3: dashboard per pillar (same template, real counts only)
Same layout for all three: 4 number cards, “Aandacht nodig” (left) + one overview table (right), “Snel naar” (existing pages of the pillar).
- **Scholen:** scholen actief, klassen, tests gestart, tests afgerond. Source: the existing school report (`/admin/scholen/rapportage`, KPI cards Scholen/Klassen/Gestart/Afgerond) and school list (ClassCount, TeacherCount, processor agreement). Overview table “Per niveau en leerjaar” (masked “< 5”).
- **Onboarding:** actieve kandidaten, open voor werk (existing metric keys `users_active_candidates`, `users_open_for_work`). “Onboarding afgerond” and “Tests afgerond” and “Tests per soort” are marked **NIEUW** in the mockup. Check whether the data exists. If not, leave the card out and list it as an open point. Counts only, no results of people.
- **Vacatures:** vacatures live, actieve werkgevers, sollicitaties, wacht op moderatie (existing keys `active_vacancies`, `companies_employers`, `applications`, moderation count). Table “Vacatures per soort”.
- **Commit:** "Admin: dashboard per pillar (real counts only)"

## Step 4: Beheren per pillar (existing pages re-grouped)
Move the existing admin pages into the new tabs **without rewriting them**. Put chips above the list for the pages of that pillar (see `NOTES.md`, table “Bestaande beheerpagina's → nieuwe plek”):
- **Scholen › Beheren:** `/admin/scholen` (list, columns stay: Naam, Plaats, BRIN, Status, Overeenkomst, Klassen, Leraren), school detail, rapportage.
- **Onboarding › Beheren:** `/admin/kandidaten`, `/admin/research`, `/admin/paspoortpartners`.
- **Vacatures › Beheren:** `/admin/vacatures`, `/admin/vacatures/ats`, `/admin/vacatures/moderatie`, `/admin/vacatures/categorieen`, `/admin/organisaties`, `/admin/organisaties/aanvragen`, `/admin/werkgeververificatie`. **Employer onboarding stays under Vacatures** (Dennis, 09-12-2026).
- **Commit:** "Admin: Beheren per pillar, existing pages re-grouped"

## Step 5: School aanmaken in 2 steps + Accounts
- The button “+ School aanmaken” opens the existing side drawer (`ScholenList.razor`, `EntDrawer`). Extend it to **2 steps**:
  - **Step 1 – School:** Naam, Plaats, BRIN-code (optional), E-maildomeinen (optional), Actief. Buttons: “Opslaan en door naar accounts”, “Alleen opslaan”, “Annuleren”. (Same fields as today.)
  - **Step 2 – Accounts:** Schoolbeheerder (naam, e-mail; this invite exists today in the school detail “Schoolbeheerders” tab) and **Leraren (optional, one e-mail per line)**. Buttons: “Uitnodigingen versturen”, “Later doen”. Show the 2FA note: school admins and teachers set up 2FA themselves at first login.
- **Scholen › Accounts** tab: left “Account aanmaken” (choose school, school admin, teachers), right the list of accounts of that school with a 2FA column.
- **Onboarding › Accounts** and **Vacatures › Accounts** use the same layout: form left, list right. Reuse existing invite/user code (`UsersAdminSection`, company create). Do not create new roles.
- **Schoolbeheerder invites teachers:** this already exists in the school portal (`POST /school/leraren/invite`, only SchoolAdmin). Keep it as it is. Do not add a second way. The admin gets the same ability in Scholen › Accounts (reuse the same API/service and validation, e.g. allowed e-mail domains).
- **Commit:** "Admin: school aanmaken in 2 steps and accounts per pillar"

## Step 6: settings in the pillar AND in general Instellingen (same value)
- Add **Instellingen** sub-tab in each pillar: “Instellingen voor scholen / onboarding / vacatures”.
- Show **all** settings of that pillar (Dennis: “toon ze allemaal”), **grouped** in small cards with a short B1 description. Grouping as in `07`, `11`, `15` and `NOTES.md`:
  - Scholen (7): Scholen aan of uit · Paspoorten · Vragen en resultaten · Bewaartermijn.
  - Onboarding (24): Starten met Lobsy · Tests en rapporten · Vertrouwen en privacy · Contact en herinneringen · Advies en coach · Onderzoek en partners.
  - Vacatures (22): Vacatures aan of uit · Werkgevers en bedrijven · Plaatsen en controleren · Matching en na de match · Loopbaan-APK · Grenzen tegen misbruik.
- **Algemeen › Instellingen** (`/admin/instellingen`, `PlatformSettingsEditor`, `PlatformSettingsCatalog`): group by pillar (Scholen, Onboarding, Vacatures) and then “Alleen hier (hoort bij geen pijler)” (Sales, Beveiliging, Demo & test, Algemeen; 11 items). Each pillar setting gets the label “Ook onder Scholen ↗” (or Onboarding / Vacatures).
- **One stored value.** The pillar view and the general view are two views of the same setting (same catalog entry, same database field). Changing it in one place changes it in the other. No copies, no second table.
- Make the mapping **data-driven**: add a pillar property to `PlatformSettingDescriptor` (or a small mapping table next to it), so a new setting gets a pillar in one place. Add a test that every catalog entry has exactly one pillar or is marked “geen pijler”.
- The grey key names under each setting in the mockups (`SchoolsEnabled` …) are for the developer only. Do **not** show them in the UI.
- **Commit:** "Admin: pillar settings mirrored in general Instellingen (same value)"

## Step 7: confirmation popup on every toggle
- **Every** change of a switch or value (in a pillar and in Algemeen › Instellingen) first opens the popup in `18-bevestig-schakelaar.png`:
  - Title: “Weet je het zeker?”
  - Name of the setting; from → to (Aan → Uit), shown with two small switches.
  - “Wat gebeurt er als je dit uitzet?” with 2–3 short bullets in plain Dutch (B1).
  - “Wie merkt het?” (who is affected).
  - Buttons: **Annuleren** and **Ja, zet uit** / **Ja, zet aan**.
- Annuleren / Esc / click outside = nothing changes. Only “Ja” saves. Keyboard focus goes into the popup and returns to the switch afterwards; the popup has `role="dialog"` and `aria-modal`.
- Text source: reuse the existing impact texts (`ImpactKey`, e.g. “School- en leerlingportalen zijn niet bereikbaar.”) and descriptions in `UiStringsFeatureFlags`/`UiStringsAdmin`. Where no impact text exists, write a short neutral B1 sentence from the existing description. **Never invent consequences.** List in the PR which settings have no impact text yet.
- The catalog already has `ConfirmOnChange` / `ConfirmWhen` for some settings. Extend that mechanism to all settings instead of building a second one.
- Values (numbers, dates) also ask for confirmation before saving.
- **Commit:** "Admin: confirmation popup before every setting change"

## Step 8: polish, mobile and screenshots
- Check 1280 and 390 for all four tabs and all sub-tabs. Fix clipping, overlapping and the coach covering buttons.
- Take Playwright screenshots at **1280** and **390** of: Algemeen overzicht, each pillar dashboard, Scholen Beheren, School aanmaken step 1 and 2, Scholen/Onboarding/Vacatures Instellingen, Algemeen Instellingen, and the confirmation popup.
- **Commit:** "Admin: polish and screenshots"

---

## Gate (must pass before you mark the PR ready)
1. `dotnet build -c Release` with **0 warnings**.
2. `dotnet format whitespace --verify-no-changes` clean.
3. Unit tests: **no new failures** compared with the acceptatie baseline. Record the baseline first (run the tests on `acceptatie`) and put both results in the PR. About 43 known failures exist since 5 December; those are not yours.
4. Playwright screenshots at **1280** and **390** (step 8), attached to the PR, next to the matching mockup.

## Pull request
- Base: `acceptatie`. Do not merge. Mark it ready for review only when the gate passes.
- Title: “Admin: 4 hoofdtabs (Algemeen · Scholen · Onboarding · Vacatures), dashboards per pijler, instellingen met bevestiging”
- Body:
  - what changed per step,
  - table of old admin URLs → new place (and how the old URL still works),
  - table setting → pillar (from `NOTES.md`),
  - list of counts that do not exist yet (open points),
  - list of settings without an impact text,
  - screenshots 1280 / 390 next to the mockups,
  - gate results.
