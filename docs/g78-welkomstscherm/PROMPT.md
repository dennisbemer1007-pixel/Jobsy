# Build brief: welkomstscherm groep 7/8 (leerlingreis) — one small PR to `acceptatie`

You are a Cursor cloud agent. Build exactly what this folder describes, **one small PR against `acceptatie`**. Never merge. Never target `main`.

Everything you need is in `docs/g78-welkomstscherm/`:

| File | What it is |
|---|---|
| `PROMPT.md` | this brief |
| `TEXTS.md` | **every Dutch string, exact**. Copy literally. Do not rewrite, shorten, or add sentences. |
| `mockup/welkom.html` + `mockup/css/…` + `mockup/js/…` + `mockup/images/…` | the approved mockup. It is a working page (open it via `python3 -m http.server` in `mockup/`). **Copy it literally**: same colours, spacing, rounded cards, class names, DOM structure, JS behaviour. The three CSS/JS pairs (`leerling-g78-welkom.*`, `leerling-g78-lobster.*`, `leerling-g78-nickname.js`) are the intended production files. |
| `screenshots/welkom-final-*.png` | what the result must look like at 390 px and 1280 px |

The mockup differs from production in only these ways (do **not** copy these parts): the yellow `.mock-flag` strip, the fake pupil chip `2A · K4M-7XP`, and the hard-coded numbers (80 vragen, 20 per deel, "Ongeveer 45 tot 60 minuten", the name "Sam"). Those come from real data (see 4.1). `mockup/css/features/leerling-werelden-kies.css` and `app.min.css` are snapshots of the repo files; the only intentional difference in `leerling-werelden-kies.css` is that the two `.wcard h2` rules also match `.wcard h3` (apply that same two-line change in the repo).

## 0. Preconditions (check first, stop if they fail)

1. This PR depends on PR #1514 (80-question list). Before you write any code, confirm that `Jobsy.Core/Scholen/PupilG78SessionCopy.cs` and `PupilSessionDuration.Groep78V3` exist on the latest `origin/acceptatie`. If they do not, **stop** and report this in the PR/chat. Do not recreate them.
2. Branch from the latest `origin/acceptatie`. Branch name: `cursor/g78-welkomstscherm-<suffix>`. Before opening the PR, merge `origin/acceptatie` once more; if `Jobsy.Tests/asset-versions.json` or `Jobsy.Web/Hosting/wwwroot-asset-versions.json` conflicts, resolve it by running `python3 Jobsy.Tests/update-asset-versions.py` (never by hand).
3. Work alone. No sub-agents. Finish everything in this one PR.

## 1. Goal

The first screen a groep 7/8 pupil sees after logging in is today "Kies jouw wereld" (`/leerling/wereld`, `PupilWereldSsrHtml`). Turn it into a real **welcome screen** that:

- greets the pupil, optionally with a **bijnaam** (nickname) the pupil types themselves;
- explains in a small, friendly way **why** they do this and **what** the route contains (4 delen, puzzles, pauze-eiland, duration, stopping is allowed);
- keeps the world choice (Zee-expeditie / Eilandtuin / Sterrenkust) at the bottom, unchanged in behaviour;
- has **one coach only**: the moving lobster, bottom-right. The old static portrait (`.kz-lob` / `.ring` / `.guide`) disappears from this page.

## 2. Decisions that are already made (do not change)

- **Nickname**: stored **only on the pupil's own device** (`localStorage`), cleared when the pupil stops (Pauze) and on the stop and login pages. It **never** goes to the server: not in a form, not in a URL, not in a fetch/XHR/beacon, not in a cookie, not in logs, not in the database, not in a PDF. Lobsy knows no pupil names, only codes.
- **One coach**: the moving lobster (`mockup/images/kreeft-beweegt/*.webp`, 3 layers: body, arm, eyes-closed) is the only coach and speaks 4 fixed sentences. Fixed texts only. **No AI, no chat, no free text input to the lobster.**
- **Read-aloud** is off by default and becomes a per-class setting in a later PR. This PR therefore shows **no speaker buttons** on the welcome page (no `Groep78SpeakButton`, no `read-aloud` markup here). Do not touch read-aloud on other pages.
- **No percentages** for pupils anywhere. Compliments only about progress (there is no progress on this screen, so there is no compliment).
- **Numbers and duration come from `PupilG78SessionCopy`** (4.1). No hard-coded 80/60, 20/15, or "45 tot 60 / 30 minuten" in code or strings.
- **House style**: cream and light-gold areas with thin lines; `#0a2044` only for headings and small accents; no large dark-blue blocks; existing fonts of the g78 shell (Fraunces headings, Lexend/Nunito Sans body, as the mockup renders); rounded cards; warm feel.
- **Buttons are compact** (46 px high, never full-width on desktop, no giant blocks). Dennis just complained about an oversized button on another screen.

## 3. Files (read them first, then change as listed)

| File | Change |
|---|---|
| `Jobsy.Web/Scholen/PupilWereldSsrHtml.cs` | Rebuild `BuildBody` to produce the markup of `mockup/welkom.html` (everything inside `<main class="wrap kz-overlap" data-wk-root>` plus the lobster `<aside>`, but **not** the header, footer or `.mock-flag`). Keep the world cards, the `<form method="post">` per world card, the antiforgery field, the `ThemeKey` field, the `data-testid="ll-wereld-…"` ids, the "Gekozen" marker and `.same` block exactly as they work today. Add a last optional parameter `string? scoringVersion = null` (existing callers/tests keep compiling). World card titles become `<h3>` (CSS in 4.5). |
| `Jobsy.Web/Scholen/PupilG78LobsterCoachSsr.cs` (**new**) | Small static class that renders the lobster `<aside data-lob-coach …>` from the mockup, from a record of exact strings (4 lines + saved + cleared). Reusable by later pages; the welcome page is the first user. |
| `Jobsy.Core/Scholen/PupilG78SessionCopy.cs` | Add `public static int QuestionsPerPart(string? scoringVersion) => TotalQuestions(scoringVersion) / 4;` with a unit test. Nothing else in this class changes. |
| `Jobsy.Web/Hosting/PupilLeerlingJourneyEndpoints.cs` (`GetWereldAsync`) | Pass `progress.QuestionScoringVersion` to `BuildBody`; use `culture["Leerling.Welkom.DocumentTitle"]` as page title; ask the frame for the lobster (below). |
| `Jobsy.Web/Seo/PageSeoCatalog.cs` (line with `["/leerling/wereld"]`) | Use `Leerling.Welkom.DocumentTitle` for the private title. Update the tests that assert the old key/text (do not delete them, change the expectation). |
| `Jobsy.Web/Scholen/PupilLeerlingSsrFrame.cs` | (a) `BuildChip`: add `data-ll-pupil-code="{code}"` (HTML-encoded `CodeDisplay`) to the `.chip-code` span; the visible text stays `"{class} · {code}"`. (b) New option `HasLobsterCoach` on `PupilLeerlingSsrDocumentOptions`: when true, add class `has-lobster` to `.ll-g78-shell` and load `js/leerling-g78-welkom.js` and `js/leerling-g78-lobster.js` (after `leerling-journey-ssr.js`). (c) On **every** g78 shell page load `js/leerling-g78-nickname.js` (so the Pauze form clears the nickname from any page). Use `WwwrootAssetCatalog.UrlLeadingSlash(...)` like the other scripts. |
| `Jobsy.Web/wwwroot/js/leerling-g78-nickname.js` (**new**) | Copy of `mockup/js/leerling-g78-nickname.js`. |
| `Jobsy.Web/wwwroot/js/leerling-g78-welkom.js` (**new**) | Copy of `mockup/js/leerling-g78-welkom.js`. |
| `Jobsy.Web/wwwroot/js/leerling-g78-lobster.js` (**new**) | Copy of `mockup/js/leerling-g78-lobster.js`. |
| `Jobsy.Web/wwwroot/css/features/leerling-g78-welkom.css` (**new**) | Copy of `mockup/css/features/leerling-g78-welkom.css`. Linked only on `/leerling/wereld`. |
| `Jobsy.Web/wwwroot/css/features/leerling-g78-lobster.css` (**new**) | Copy of `mockup/css/features/leerling-g78-lobster.css`. Linked only on `/leerling/wereld` for now (comment in code: "add routes as pages adopt the lobster"). |
| `Jobsy.Web/Hosting/PageAssetCatalog.LeerlingTheme.cs` | Extend `LeerlingGroep78ThemeStylesheets(path)` so `/leerling/wereld` returns theme + `leerling-g78-lobster.css` + `leerling-g78-welkom.css` (in that order, after the theme sheet). All other routes return exactly what they return today. Keep `IncludesLeerlingGroep78ThemeStyles` as is. Update `LeerlingGroep78ThemeCssCatalogTests` by **adding** assertions, never by loosening existing ones. |
| `Jobsy.Web/wwwroot/css/features/leerling-werelden-kies.css` | Only: `.wcard h2` → `.wcard h2, .wcard h3` in the two places (desktop rule and the mobile media query). Then **remove** CSS that is now dead: only classes you proved unused with `rg` over `Jobsy.Web` (for example `.kz-head`, `.kz-h`, `.kz-lead`, `.kz-lob` if nothing else uses them; `.guide`, `.ring`, `.bubble`, `.d-only`, `.m-only` are still used by other pages, so keep them). If you are not 100% sure, keep it. |
| `Jobsy.Web/wwwroot/images/kreeft/beweegt/arm.webp`, `body.webp`, `eyes-closed.webp` (**new**) | Copy the three files from `mockup/images/kreeft-beweegt/` **byte for byte** (already optimised: 360×360 WebP with alpha, same box so the layers stay aligned). Reference them with `WwwrootAssetCatalog.UrlLeadingSlash("images/kreeft/beweegt/body.webp")` etc. so the asset-version script sees them. |
| `Jobsy.Web/Localization/UiStringsScholen.cs` | Add every key from `TEXTS.md` as `nl["…"] = "…";` (the `Leerling.` prefix is NL-only, so no en/pl/ro/ar needed). Remove `Leerling.Wereld.Kicker` and `Leerling.Wereld.Coach` only if `rg` shows nothing else uses them. Keep `Leerling.Wereld.ReadAloud` (other pages use it). Leave `Leerling.Login.NoName` untouched. |
| `Jobsy.Web/Scholen/PupilLeerlingLoginSsrHtml.cs` + `Jobsy.Web/wwwroot/js/leerling-login.js` | In `leerling-login.js` add a few lines: on load, remove every `localStorage` key that starts with `ll.nick.` (a pupil logging in on a shared Chromebook must never see the previous pupil's nickname). Wrap in try/catch. Nothing else changes there. |
| `Jobsy.Tests/asset-versions.json`, `Jobsy.Web/Hosting/wwwroot-asset-versions.json` | Regenerate with `python3 Jobsy.Tests/update-asset-versions.py`. Bump `?v=` where the script/CONTRIBUTING.md says so for changed existing assets (`leerling-werelden-kies.css`, `leerling-login.js`). |

Do **not** touch: workflow files (`.github/workflows/*`), `*.gz` files, other pupil pages, the pupil routes' behaviour, `/leerling/wereld/save` (`PostWereldAsync`), the database, migrations, teacher/school pages.

## 4. Exact behaviour

### 4.1 Server markup and numbers

- Reproduce `mockup/welkom.html` between `<main …>` and `</main>`, then the `<aside data-lob-coach …>`.
- `h1`: server renders `Leerling.Welkom.Title.Anon` and the two templates as `data-title-anon` / `data-title-named` (as in the mockup). The nickname block (`[data-wk-nick-edit]`, `[data-wk-nick-set]`) is rendered **`hidden`**; the JS shows the right one. Without JavaScript the page works as "Welkom!" + world choice (progressive enhancement).
- "Waarom doe je dit?": 4 `<li>` with the 4 icons from the mockup.
- "Dit ga je ontdekken": `Parts.Sub` with `{0} = PupilG78SessionCopy.TotalQuestions(scoringVersion)`; four `.wk-part` cards; each `Part.Count` with `{0} = PupilG78SessionCopy.QuestionsPerPart(scoringVersion)`. The 4 pills: puzzles, island, duration, stop. Duration pill = `PupilG78SessionCopy.DurationPhrase(scoringVersion)` with the first letter upper-cased (`"ongeveer 45 tot 60 minuten"` → `"Ongeveer 45 tot 60 minuten"`; g78-2 gives "Ongeveer 30 minuten"). Build the string through `string.Format`/replace on the key `Leerling.Welkom.Extra.Duration`.
- "Kies jouw wereld" `h2` uses the existing key `Leerling.Wereld.Title`, the sub uses `Leerling.Wereld.Lead`. The world cards, `.same` note and their texts are the existing ones.
- All dynamic text is HTML-encoded (`PupilLeerlingSsrParts.E`). The lobster lines are put in `data-*` attributes (HTML-attribute encoded; the line list as JSON in `data-lob-lines`, encoded with `System.Text.Json` then attribute-encoded). The nickname is **never** rendered by the server.

### 4.2 The lobster (`leerling-g78-lobster.css/js`, `PupilG78LobsterCoachSsr`)

Copy the mockup. Behaviour that must hold:

- **Wide screens (≥ 1280 px)**: fixed bottom-right (right 24 px, bottom 22 px), lobster 150×160. The page keeps a free lane on both sides (`--lob-lane: 190px`, rules `.ll-g78-shell.has-lobster > .wrap` and `> footer`), so the lobster never sits on top of content.
- **Smaller screens (< 1280 px, incl. all phones and tablets)**: a fixed bottom **dock bar** (84 px, cream, thin gold top line) with the lobster (80 px) at the right and the hint "Tik op mij" at the left. The page gets `padding-bottom` equal to the dock and `scroll-padding-bottom`, so nothing can hide under it and focused fields scroll into view above it. When the pupil scrolls down more than 60 px the dock **gets smaller** (52 px, lobster 48 px, hint fades out); at the top it grows back. This is the "on mobile the lobster gets smaller when scrolling" rule.
- **Speech bubble**: opens on tap/click on the lobster (first tap: sentence 1; next taps or the "Volgende" button: next sentence, wraps around). Close with the × or Escape; focus returns to the lobster button. On the dock layout the bubble closes automatically when the pupil scrolls > 60 px or focuses something outside the coach.
- **Greeting on arrival**: once per browser session (`sessionStorage` key `ll.lob.greeted`), 500 ms after load, the bubble opens with sentence 1 **only if it does not overlap any link, button or input**; otherwise it stays closed and the lobster just waves. (On a 360×640 phone it stays closed because the nickname field is there; that is correct.)
- **Reactions**: when the nickname is saved the lobster jumps and says `Leerling.Welkom.Lobster.Saved`; when cleared, `…Cleared`. Sentence 1 uses the named or anonymous variant depending on the stored nickname.
- **Never covers a button or input** (hard rule): wide layout = lane; dock layout = reserved space. Do not add any other `position: fixed` element near it.
- **`prefers-reduced-motion: reduce`**: all lobster animations off (`animation: none`), bubble and dock transitions off, no jump; the greeting still shows, without motion.
- Images: 3 `<img>` layers with `alt=""` inside an `aria-hidden` stage; the **button** carries the accessible name (`Leerling.Lobster.Aria`). Use `loading="eager"` `decoding="async"` and explicit `width`/`height` (360) in markup to avoid layout shift.

### 4.3 Nickname (`leerling-g78-nickname.js`, `leerling-g78-welkom.js`)

Copy the mockup. Rules:

- Key `ll.nick.<pupil code>` where the code is read from `.chip-code[data-ll-pupil-code]`. Value `{"n": "<name>", "t": <ms since epoch>}`. Expires after 7 days (read returns null and removes it).
- Allowed: 1–20 characters after trimming and collapsing spaces; Unicode letters and digits, space, `-` and `'`; must start with a letter or digit. Anything else shows `Leerling.Welkom.Nick.Error.Chars`; empty shows `…Error.Empty`; too long `…Error.TooLong`; storage unavailable `…Error.Storage`.
- **The input is NOT inside a `<form>`.** Enter is handled with a `keydown` listener. (A `<form>` without JS would put the nickname in the URL.) The input has no `name` attribute. The world-card forms stay separate and post only `ThemeKey` + antiforgery.
- The nickname is written into the page **only with `textContent`**, never `innerHTML`.
- Cleared: (a) on submit of any `form[data-ll-pause-form]` (capture phase, runs before the existing pause handler), (b) when the page path is `/leerling/stop`, (c) on the login page (`leerling-login.js`), (d) "Wissen" link.
- The three new JS files must contain **no** `fetch(`, `XMLHttpRequest`, `sendBeacon`, `WebSocket`, `document.cookie`, `.submit(`, `innerHTML` or `eval`.

### 4.4 Accessibility

- Real `<label for>` for the nickname field; help and error linked with `aria-describedby`; errors in a `role="alert"` paragraph; `aria-invalid` set on error.
- One `h1` (Welkom), `h2` per block, `h3` for the part cards and world cards. Landmarks: `main` for the content.
- All interactive elements keyboard reachable, visible focus ring (`outline: 3px solid #c9a54e`), touch targets ≥ 44 px (the lobster button, ×, "Volgende", "Opslaan", the two link-buttons).
- The speech bubble is `role="group"` with a labelled name; its text is in an `aria-live="polite"` paragraph; progress ("Tip 2 van 4") for screen readers in a visually hidden span. Colour contrast ≥ 4.5:1 for text (check the cream/gold combinations in the mockup; they pass).
- `prefers-reduced-motion` as in 4.2.

### 4.5 CSS notes

- Class names `wk-*` and `lob-*` are final. I checked that no existing CSS in `Jobsy.Web/wwwroot/css` uses `wk-` or `lob-`. Run `rg` again before you commit.
- CSS goes into the two new files only (plus the two-line `.wcard h3` change). Do not edit `app.css`/`app.min.css`.

## 5. Reuse, no duplication

Reuse: `PupilLeerlingSsrParts.E`, `PupilGroep78SsrParts.NextSvg` / `CheckSvg`, the existing world-card markup and CSS (`.worlds`, `.wcard`, `.same`), `.btn .btn-main` (the Opslaan button is `class="btn btn-main wk-nick__save"`), the existing icon SVG strings, `PupilG78SessionCopy`, `PupilJourneyTheme`, `WwwrootAssetCatalog.UrlLeadingSlash`. New helpers have clear names (`PupilG78LobsterCoachSsr`, `PupilWelcomeCopy` if you need a small helper for the 4 variable strings). No copy-pasted blocks, no magic numbers (named constants for 20 characters / 7 days live in the JS file header exactly as in the mockup).

## 6. Tests (all must pass; add, never weaken)

1. **Unit (xUnit)**
   - `PupilG78SessionCopy.QuestionsPerPart`: `V3 → 20`, `V2 → 15`, `null → 15`.
   - `PupilWereldSsrHtml.BuildBody` renders: v3 → "80 vragen", "20 vragen" ×4, "Ongeveer 45 tot 60 minuten"; v2/null → "60 vragen", "15 vragen" ×4, "Ongeveer 30 minuten". No `read-aloud`/`speak` markup. Contains the 3 world `<form>`s with only `ThemeKey` + antiforgery inputs, `data-testid="ll-wereld-zee|tuin|ster"`. The nickname input is **not inside any `<form>`** (parse the HTML and assert). No `kz-lob`, no `class="guide"`, no `ring` portrait. The 4 lobster lines and the exact titles are present (compare with the strings in `TEXTS.md`).
   - Every key in `TEXTS.md` exists in `nl` with the exact text (a table-driven test).
   - Source guard: the three new JS files do not contain the forbidden tokens listed in 4.3.
   - Existing tests that assert the old welcome markup (`PupilWereldSsrTests`, SEO title tests, `PageRouteStylesHeadTests`, `LeerlingGroep78ThemeCssCatalogTests`, `LocalizationTests`, `B1WordListTests`, `PupilPagesNoCandidateChromeTests`) must keep their intent: change an expectation only when the **decision** above changed it, and say so in the PR body.
2. **Playwright** (use the same harness style as `PupilOccupationDayGroep78LayoutPlaywrightTests`/`PassportDayLinkScreenshotHarness`: render the real `PupilWereldSsrHtml.BuildBody` into the pupil shell with the real CSS and JS from `wwwroot`; seeded/demo data only; **no real pupil codes**; for the pupil code use a fake like `K4M-7XP`). New file `Jobsy.Tests/Scholen/PupilWelcomeG78PlaywrightTests.cs`, collection `PlaywrightSmoke`:
   - Widths **360, 375, 390 and 1280**: `document.documentElement.scrollWidth <= innerWidth` for (a) empty state, (b) nickname set, (c) error shown, (d) bubble open.
   - **No overlap**: for each width, scroll through the page in 150 px steps (wide layout) and assert the lobster button rect never intersects any visible `a[href], button, input` rect outside the coach. For the dock layout, `focus()` every link/button/input in turn and assert it is fully above the dock (bottom ≤ innerHeight − current dock height) and that the last footer link is above the dock after scrolling to the bottom. The auto-greeting bubble, when open at load, overlaps no link/button/input.
   - Dock shrinks: at `scrollY = 0` the dock is 84 px, after scrolling 400 px it is 52 px.
   - **Nickname never leaves the device**: record every request (`page.Request`), type a nickname (for example `Zoë-Bo'b 7`), save, change, clear, tap the lobster, submit a world form; assert no request URL, header, post body or cookie contains the nickname; assert `input.closest('form') == null`.
   - **Cleared on stop**: with a stored nickname, submit a `form[data-ll-pause-form]` (add one in the harness) and assert no `ll.nick.*` key remains; load a page at path `/leerling/stop` and assert the same; run the login script and assert the same.
   - Validation: empty, `<b>x</b>`, 21 characters, valid names with accents/hyphen/apostrophe; expiry after 7 days (set `t` in the past); storage disabled (override `localStorage` to throw) shows the storage message and the page still works.
   - The nickname is shown as text: a nickname like `a&b` renders literally and creates no element.
   - Reduced motion: with `ReducedMotion = Reduce` the `.lob-stage` computed `animation-name` is `none`.
   - Keyboard: Tab reaches the field, Opslaan, the lobster, and Escape closes the bubble and returns focus to the lobster.
3. **Screenshot tests** are not required in the suite; you take the screenshots for the PR (section 8).

## 7. Gate (all green before you open the PR)

- `dotnet build -c Release` with **0 warnings**.
- `dotnet format whitespace --verify-no-changes` clean.
- The full unit test suite and the new Playwright tests pass locally; `quality` and `e2e-functional` green in CI.
- Asset versions: run `python3 Jobsy.Tests/update-asset-versions.py` after the last asset change and commit the two manifests; `AssetVersionGuardTests` passes.
- **No** workflow edits, **no** `.gz` files in the diff, **no** weakened or deleted guard tests, no new `#pragma warning disable`.
- `git diff --stat origin/acceptatie...HEAD` touches only the files in section 3.

## 8. Screenshots and PR

Take screenshots of the **real rendered page** (the test harness with the real CSS/JS; not the mockup) at **390 px and 1280 px** for every changed scene, and link them in the PR description as Cursor artifact links (same style as PR #1513):

1. empty state with the greeting bubble (390 and 1280);
2. nickname filled in ("Sam"), bubble closed (390 and 1280);
3. lobster tapped, bubble open on sentence 2 (390 and 1280);
4. scrolled to the world cards, small dock on 390 and lane layout on 1280;
5. empty-field error (390 and 1280);
6. the same page for a g78-2 pupil (60 vragen, "Ongeveer 30 minuten") at 390 and 1280.

Compare each with `screenshots/welkom-final-*.png`; differences must be explained in the PR body or fixed.

PR rules: title `Welkomstscherm groep 7/8: bijnaam, uitleg en bewegende kreeft`; base `acceptatie`; body in Dutch at B1 level with: what changed (5 bullets), the screenshot links, the list of tests, "Niet gemerged: wacht op Dennis na acc-check". Mention that read-aloud buttons are intentionally gone from this page until the per-class setting exists. **Never merge.** Do not use real pupil codes anywhere (tests, screenshots, PR text). Do not print or store any password or secret.

## 9. If something is unclear

Prefer the mockup over this text for visuals, `TEXTS.md` over everything for words. If a decision is missing, choose the simplest option that keeps the rules in section 2, and list the choice under "Keuzes" in the PR body. Do not expand the scope (no read-aloud setting, no help-questions list behind the lobster, no changes to other pupil pages, no database).
