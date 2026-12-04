# Cursor prompt: Bewezen vaardigheden (skill confirmation) on the DNA-paspoort

> **Warnings:** deliver a Release build with 0 new warnings vs the base branch. Run `dotnet format whitespace` and `.github/scripts/count-build-warnings.sh` before opening the PR. No blanket `<NoWarn>`. Update `app.min.css` and asset versions (`Jobsy.Tests/update-asset-versions.py`, `Jobsy.Web/Hosting/wwwroot-asset-versions.json`) if you change CSS or wwwroot assets. Do **not** edit `.github/workflows/*`. Do **not** weaken existing guard tests.

## 0. Ground rules (read first)

- **Base branch:** start from the latest `origin/acceptatie`. Create a feature branch from that (for example `feat/skill-bevestiging`). **Open exactly one PR into `acceptatie`.** Do **not** merge. Do **not** push to `acceptatie` or `main`. Do **not** deploy.
- **Product decisions (approved by Dennis, 4 December 2026, Europe/Amsterdam):** follow `docs/prompts/skill-bevestiging/mockups/README.md` and the mockups in that folder **literally**. That folder lives on branch `docs/skill-bevestiging`. Root `.gitignore` contains `mockups/`, so get the files with `git fetch origin docs/skill-bevestiging && git checkout origin/docs/skill-bevestiging -- docs/prompts/skill-bevestiging`. Do not remove the global `mockups/` ignore rule. Do not invent extra candidate facts. Example data in the mockups (Sara Veldhuis and others) is fictional and for screenshots/tests only.
- **Language:** all candidate- and confirmer-facing copy is B1 Dutch or lower, no jargon. Put every UI string through `@Culture["…"]` in `Jobsy.Web/Localization/UiStrings*.cs` (nl, en, pl, ro, ar). Dutch copy is specified below or in the mockups; translate the other languages sensibly. Mail copy goes through `Jobsy.Core/Email/Localization/EmailStrings*.cs` (see `EmailStringsReferee.cs`).
- **Design:** Lobsy house style from the mockups and `.cursor/rules` / `design-system.mdc`. Soft cream/light-gold surfaces with thin lines. Dark blue `#0a2044` only for headings and small accents — **no large blue blocks**. Rounded cards, warm feel. Candidate pages: no illustrations, tight layout, B2 lobster bottom-right at about 88px, never covering buttons or text, never bring back the kreeft header strip. Confirmer and e-mail screens have no candidate bottom nav and no 88px lobster.
- **Feature flag, default OFF.** Do not enable this on productie. On acceptatie, leave it off unless a later, explicit request says otherwise.
- **Do not break the existing work-experience reference flow.** That feature stays as it is. Reuse its patterns; do not overload its tables or change its rules, mails, or tests to “fit” this work.

## 1. What this is (and what already exists)

Lobsy already has **work-experience reference verification** (geverifieerde referenties). This new feature is **confirmation of skills** (“Bewezen vaardigheden”) on the passport: a candidate asks someone they know (docent, colleague, supervisor, parent, …) to confirm specific skills. Family is allowed, but the **role is always visible**. The employer/partner passport shows only positive (“ja”) confirmations, never “nee” or “weet ik niet”, and never AI scores or RoleFit.

### 1.1 Existing patterns you must follow (acceptatie)

| Area | File / symbol |
|---|---|
| Feature enum | `Jobsy.Core/Features/PlatformFeature.cs` — add a new value, same style as `ReferenceVerification` (“Geverifieerde referenties… Default false.”) |
| Flag registry | `Jobsy.Core/Features/FeatureFlagRegistry.cs` — `Def("…Enabled", FeatureFlagAdminGroup.Kandidaat, PlatformFeature.…, pub, false)` |
| Settings column + resolver | `Jobsy.Infrastructure/Features/FeatureFlags.cs` and `PlatformFeatureSettings` (see how `ReferenceVerificationEnabled` is wired). Add an EF migration in `Jobsy.Infrastructure/Data/Migrations/`. |
| Flag gate on the web | Follow `Jobsy.Web/Features/ReferenceVerificationFeatureGate.cs` / `IReferenceVerificationFeatureGate.cs`. |
| Business rules | Follow `Jobsy.Core/Rules/ReferenceVerificationRules.cs` (limits, normalisation, consent version, display status) — **new** rules class, do not change the old one. |
| Service | Follow `Jobsy.Infrastructure/Services/ReferenceVerificationService.cs` (create request, hash token, send mail, open/submit/revoke, reminders). |
| Token hashing | `Jobsy.Core/Security/VerificationCodes.Hash` / `MatchesHash`. Store only the hash (64 chars), never the plaintext token. |
| Public API | Follow `Jobsy.Api/Controllers/ReferenceVerificationPublicController.cs`: `[AllowAnonymous]`, `[Route("api/public/…")]`, `[EnableRateLimiting("public-read")]` / `"public-write"`. |
| Candidate API | Follow `Jobsy.Api/Controllers/MeReferenceVerificationController.cs` under `[Route("api/me")]`. |
| Web API client | Follow `Jobsy.Web/Services/ApiClient/JobsyApiClient.ReferenceVerification.cs`. |
| Candidate request UI | Follow `Jobsy.Web/Components/Pages/Candidate/ReferenceVerificationRequestPage.razor` (`@page "/candidate/paspoort/referentie/vraag/{EntryId:guid}"`) and `PassportReferenceVerificationTab.razor`. |
| Public confirmer page (no account) | Follow `Jobsy.Web/Components/Pages/Public/WorkExperienceReferencePublicPage.razor` (`@page "/werk-referentie/{Token}"`, `@layout PublicLayout`) and `ReferenceConfirmationPage.razor` (`@page "/referentie/{Token}"`). |
| Mail composition | `ITransactionalMailer.SendAsync` (`Jobsy.Core/Interfaces/ITransactionalMailer.cs`). Compose with `Jobsy.Core/Email/TransactionalEmails.*`. Register in `Jobsy.Core/Email/EmailTemplateRegistry.cs` as `EmailKind.Essential` with a reason key (the existing referee mails use `"ReferenceAsked"`). Delivery goes through `TransactionalMailer` → `LettermintEmailSender` (`Jobsy.Infrastructure/Services/LettermintEmailSender.cs`, options in `Jobsy.Core/Options/LettermintOptions.cs`). |
| Mail links | `Jobsy.Core/Email/EmailLinks.cs` — add a helper like `WorkExperienceReference(token)` → `/werk-referentie/{token}`. |
| Mail copy | Add keys next to `Jobsy.Core/Email/Localization/EmailStringsReferee.cs` (nl/en/pl/ro/ar). |
| Reminder job | Follow `Jobsy.Infrastructure/Jobs/ReferenceVerificationReminderHostedService.cs` (`BackgroundService`, `IFeatureFlags.IsEnabledAsync`, then a service method). For hosted-job mail, pass `EmailSendOptions.IdempotencyKey` as `{key}:{entityId}:{yyyyMMdd}` so retries cannot double-send. |
| In-app notice to the candidate | `IUserNotificationService` / `NotificationCreateRequest` in `Jobsy.Core/Interfaces/IUserNotificationService.cs`. |
| Employer preview | `Jobsy.Web/Components/Candidate/Passport/PassportEmployerPreview.razor` and `Jobsy.Web/Passport/PassportSsrEmployerPreviewHtml.cs`. Partner/shared view must stay facts-only: no AI scores, no “Past deze baan”, no matches. |
| Passport shell | `Jobsy.Web/Components/Candidate/Passport/*`, `Jobsy.Web/Components/Pages/Candidate/CandidatePassportSsr.razor`, styles in `Jobsy.Web/wwwroot/css/features/mijn-paspoort.css` (and a new feature CSS if needed, registered in `Jobsy.Web/Hosting/PageAssetCatalog.cs`). |
| Time | Use `Jobsy.Core.Time.AmsterdamTime` for dates shown to users (Europe/Amsterdam). Store UTC in the database. |
| Account deletion | FK to `Users` with cascade, same as `WorkExperienceReferenceRequests` in `Jobsy.Infrastructure/Data/Migrations/20261018110600_AddReferenceVerification.cs`. |
| Retention / AVG | Add constants in `Jobsy.Core/Privacy/PrivacyConstants.cs` and a row in `Jobsy.Core/Legal/LegalRetention.cs` (tests in `Jobsy.Tests/LegalRetentionCatalogTests.cs` will fail if you forget). Extend `DataRetentionHostedService` if expired tokens or closed requests must be purged. |
| Existing tests to **leave intact** | `Jobsy.Tests/ReferenceVerification*.cs`, `PassportFitSsrGuardTests.cs`, `PassportSsrR3GuardTests.cs`, `R9cPaspoortBewaardGuardTests.cs`, `PageAssetCatalogVersionGuardTests.cs`, and other guard tests. |

### 1.2 Do not confuse with these existing models

- `CandidateCompetency` (`Jobsy.Core/Entities/CandidateCompetency.cs`) is the competence **Quick-Scan** (Big Five scores), not a list of skill labels.
- `WorkExperienceReferenceRequests` / `EndorsedCompetenceCodesJson` endorses test-competences as part of a **work-experience** reference. Leave that flow alone.
- There is **no** existing passport skill-list entity for labels like “Klanten helpen”. You need a new bounded context (suggested names below).

## 2. Feature flag

- Suggested names: `PlatformFeature.SkillConfirmation` and registry key `SkillConfirmationEnabled`.
- Default **false**. Admin group: `FeatureFlagAdminGroup.Kandidaat`.
- When the flag is off: no new menu/section, no new mails, no reminder job work, no public page that accepts new submissions (an already-issued link may show a calm “this is not available” state).
- Do not silently fall back to a development secret or enable the flag in production configs.

## 3. Data model

Introduce new tables (names may be adjusted, but keep them distinct from `WorkExperienceReferenceRequests`). Suggested shape:

### 3.1 Passport skill (`PassportSkills` or similar)

- `Id` (uuid), `UserId` (FK Users, cascade), `Label` (short B1 text, required), optional `TestName` (e.g. “Competenties” when origin is a Lobsy test).
- `Origin` computed for display: `self` (zelf ingevuld), `test` (Getest in Lobsy · {TestName}), `confirmed` (has at least one active, non-hidden, non-expired “ja”).
- `HiddenFromEmployers` (bool) — hiding is the candidate’s choice; applies per skill or per confirmation (see mockup 5: a confirmation can be hidden; the partner passport omits it).
- Timestamps: `CreatedAtUtc`, `UpdatedAtUtc`.

The candidate must be able to have skills that are only self-entered, only tested, only confirmed, or tested **and** confirmed (mockup 5 shows both pills). One skill may later get more than one confirmation; for v1 it is enough to support one active confirmation per skill, but do not make a unique constraint that would block a later “several people confirm the same skill” change (still an open product question — do not build multi-confirm UI now).

### 3.2 Confirmation request (`SkillConfirmationRequests`)

- `Id`, `UserId`, `ReferentName`, `ReferentEmail`, `SuggestedRole` (free text from the candidate: “Hoe ken je deze persoon?”).
- `Status`: `pending` / `confirmed` / `declined` / `revoked` / `expired` (closed after 2 months without a complete answer).
- Selected skills: a child table or JSON of skill ids (max 5, same cap as `ReferenceVerificationRules.MaxCompetencesOffered`).
- Candidate consents (both required before send):
  - `CandidateSendConsentAtUtc` — agrees to send the request (name + chosen skills only).
  - `CandidateProfileConsentAtUtc` — agrees that a “ja” may appear on their Lobsy profile (they still decide later whether employers see it).
  - `ConsentVersion` (string, like `ReferenceVerificationRules.ConsentVersion`).
- Reminder tracking: do **not** copy the old single `ReminderSentAtUtc`. Store enough to support the schedule below (e.g. `Reminder1SentAtUtc` … `Reminder4SentAtUtc`, or a child table of reminder events). Also `TwoWeekNoticeSentAtUtc` for the candidate notice.
- `CreatedAtUtc`, `UpdatedAtUtc`, `CompletedAtUtc`, `ClosesAtUtc` (created + 2 months).
- `Revoked` / withdraw by the candidate.

### 3.3 Confirmer token (`SkillConfirmationTokens`)

- `RequestId`, `TokenHash` (64), `ExpiresAtUtc` (= request close, **2 months**, not the 14 days of `ReferenceVerificationRules.TokenDays`), `UsedAtUtc`, `CreatedAtUtc`.
- Unique index on `TokenHash`. Look up only by hash.

### 3.4 Confirmation answer (`SkillConfirmationAnswers` or columns on the request)

Per selected skill:

- Confirmer choice: `yes` / `unknown` / `no` (UI: “Ja, dit heb ik gezien” / “Weet ik niet” / “Nee”).
- Optional one-sentence comment (cap like `ReferenceVerificationRules.CommentMax`).
- Confirmer `RoleText` (free text, required) — this is the **visible role label** on the passport (e.g. “Docent”, “Moeder”, “Stagebegeleider, Supermarkt De Haven”).
- Confirmer consents (both required): truth (`ConfirmerTruthConsentAtUtc`) and processing of name, role and answer for the candidate’s passport (`ConfirmerProcessingConsentAtUtc`).
- `ValidUntilUtc` = completed + **1 year** (Dennis approved this duration).
- Do not store more personal data than name, email, role text, answers, consents, and timestamps.

### 3.5 Display rules

- **Candidate** sees every answer, including “nee” and “weet ik niet”, with a clear “Alleen jij ziet dit” where needed (mockup 5).
- **Partner / employer passport** shows only active, non-hidden, non-expired **yes** confirmations, each with: label, role, name, date, valid-until. Also self and test origins. Never “nee” / “weet ik niet”. Never AI scores, RoleFit, or matches. Include a short legend of the three origin labels, as in mockup 6.
- Expired confirmations fall back to “zelf ingevuld” or “getest” (if a test origin remains). Show “Vernieuw” on the candidate side before/when they expire (mockup 5). Renew starts a new request to the same person (or lets the candidate pick someone else).

## 4. Candidate flows (implement the mockups)

Mockups (open the PNGs; HTML+CSS are in the same folder):

| # | File | Screen |
|---|---|---|
| 1 | `01-vaardigheden.png` | Passport › Vaardigheden: list with origin labels + “Vraag iemand om te bevestigen” |
| 2 | `02-bevestiging-vragen.png` | Ask: pick ≤5 skills, name, work email allowed, free-text role with example chips, privacy note, **two** candidate checkboxes, send |
| 3 | `03-status-wacht.png` | Waiting after 2 weeks: reminder timeline, closes in 2 months, “Vraag iemand anders”, withdraw |
| 5 | `05-resultaat-paspoort.png` | Results: role labels, valid-until, Vernieuw, hide/show, candidate-only “weet ik niet” |
| 7 | `07-exporteer-badge.png` | “Exporteer als digitaal bewijs (Open Badge)” button, disabled, badge **Binnenkort** — no real export |

Suggested routes (keep the Dutch passport URL style):

- List/status: `/candidate/paspoort/vaardigheden` (section on the existing passport, not a new product area).
- Ask: `/candidate/paspoort/vaardigheid/vraag` (and optionally `?requestId=` when asking someone else / renewing).

Visible role chips in the list: a green “Bevestigd” pill plus a separate role pill (Docent, Moeder, Stagebegeleider, …), then name and organisation, then “{date} · Geldig tot {date}”.

Example chips for free-text role (not an enum): docent Engels, rector, teamleider afdeling brood, stagebegeleider, supermarktmanager, moeder, collega verhuizer. The user may type anything (within a sensible length cap).

Privacy note on screen 2 (B1): the confirmer sees only the candidate’s name and the chosen skills — not tests, story, or other data.

No heavy identity check on this form. A work or school email is allowed. **Do not show** any “we will verify this domain” UI. A silent, optional background hint (see §8) must stay invisible.

## 5. Confirmer flow (no account)

- Route e.g. `/vaardigheid-bevestiging/{Token}`, `@layout PublicLayout`, no login.
- Mockups: `04-bevestiger-390.png`, `04-bevestiger-1280.png`.
- Token in the path must be the **plaintext** one-time token from the mail; reject if missing, wrong length, unknown hash, used, revoked, or expired (`ClosesAtUtc`). Rate-limit like the existing public reference endpoints.
- Per skill: Ja / Weet ik niet / Nee. Optional one-sentence comment. Required free-text “Jouw functie of rol” with the same example chips. Two required checkboxes: “Ik bevestig dit naar waarheid.” and “Ik ga akkoord dat Lobsy mijn naam, rol en antwoord bewaart voor het paspoort van {naam}.”
- Fix the avatar initial so the letter is fully visible (the mockups already do; do not reuse a CSS rule that styles `.who span` and clips the initial — that was a mockup bug we fixed).
- After submit, a calm thank-you state. Do not show the candidate’s other data.

## 6. Mails and reminder schedule

Mockups: `08-mail-verzoek-390.png` / `-1280.png`, `09-mail-herinnering-390.png` / `-1280.png`. Keep them short, B1, cream/gold, no large blue blocks.

Register two (or three) templates, same style as:

- `WorkExperienceReference` / `WorkExperienceReferenceReminder` in `EmailTemplateRegistry.cs` (`EmailKind.Essential`, reason `"ReferenceAsked"` or a sibling reason if you need a separate one).

**Request mail** (to the confirmer): who asks, the skill list, “you only see the name and these skills”, CTA “Bevestigen”, close date, “if you received this by mistake, you can ignore it”.

**Reminder mail** (to the confirmer): short reminder, skill list, CTA, close date.

**Schedule** (from `CreatedAtUtc`, Amsterdam calendar days is acceptable if you document it; be consistent and test it):

1. Day 0: request mail.
2. Day 3: reminder 1, if still pending.
3. Day 10 (3+7): reminder 2.
4. Day 17 (3+7+7): reminder 3.
5. Day 24 (3+7+7+7): reminder 4 (last).
6. Day 14 (2 weeks): **notify the candidate** (in-app via `IUserNotificationService`, and a short mail to the candidate if that fits existing candidate-mail patterns) that it is not filled in yet, that the request **closes after 2 months**, and suggest “vraag iemand anders”. The candidate UI must also show that reminders were sent (timeline in mockup 3).
7. Day 60 (2 months): request closes; token no longer works; status `expired`.

The candidate may withdraw (`intrekken`) at any time while pending. “Vraag iemand anders” opens the ask form again (new request). Automatic reminders continue until close, withdraw, or an answer.

## 7. Partner / employer passport

Extend the shared/employer preview (`PassportEmployerPreview.razor`, `PassportSsrEmployerPreviewHtml.cs`, and the shared-with-employers / partner passport surface) so that when the candidate has shared the passport, the viewer sees mockup 6:

- Only facts and **yes** confirmations, with role + name + validity.
- Legend of the three origin labels.
- Hidden confirmations omitted.
- Explicitly **no** AI scores, no “past deze baan”, no matches.

## 8. Optional silent mail-domain hint

Optional only: a server-side check that the confirmer address looks like a work/school domain (not a generic consumer inbox). If you add it, store a private flag at most. **Never show it** to the candidate, the confirmer, or the employer. No UI, no badge, no copy. Skip this entirely rather than invent a visible “verified” mark.

## 9. Open Badge export

Implement only the **disabled** “Exporteer als digitaal bewijs (Open Badge)” button with a “Binnenkort” badge and the short note from mockup 7. No badge issuance, no wallet integration, no new vendor dependency.

## 10. AVG

- Record both candidate consents and both confirmer consents with timestamps and a `ConsentVersion`.
- Candidate can withdraw a pending request and can hide a confirmation from employers.
- Deleting the candidate account must delete requests, tokens, answers, and skills (cascade).
- Add retention constants + a `LegalRetention` row (and tests). Proposal: keep a completed confirmation until `ValidUntilUtc` plus a short grace, or until the account is deleted; keep pending tokens only until `ClosesAtUtc` plus a short grace; then purge in `DataRetentionHostedService`.
- Do not log plaintext tokens, raw confirmer answers in application logs, or e-mail bodies with personal data at info level.
- Never print secrets, JWT keys, or shared acceptatie passwords in tests, comments, or PR text.

## 11. Tests

- **Unit:** rules (schedule, close date, validity = 1 year, origin labels, partner filter hides non-yes and hidden items, consent required, max 5 skills, token hash lookup, revoke). Follow `Jobsy.Tests/ReferenceVerificationTests.cs` and `ReferenceVerificationEligibilityTests.cs`.
- **API / service:** create, open, submit, decline, revoke, renew, reminder idempotency. Follow `ReferenceVerificationService` tests.
- **UI (bUnit and/or Playwright):** ask form, waiting timeline, confirmer page (390 and a 1280 assertion if you already do that for `/werk-referentie/`), partner preview facts-only. Follow `Jobsy.Tests/ReferenceVerificationRequestFlowPlaywrightTests.cs` and `ReferenceVerificationBunitTests.cs`. Soft-skip Playwright when `JOBSY_E2E_BASE_URL` is absent, same as existing tests.
- **E2E-functional:** add coverage so `.github/workflows/e2e-functional.yml` stays green — do not edit the workflow file itself.
- Existing unit baseline has known failures (on the order of 57–60). **No new failures.** Known flake: `PassportClientSaveIntegrationTests.Save_data_redirects_with_saved_flag` may appear alone; do not “fix” it by weakening the test.
- `LegalRetentionCatalogTests` and feature-flag registry tests must be updated for the new constants/flag, not skipped.

## 12. Gate (required before you open the PR)

1. `dotnet format whitespace` on the changed projects (and style/analyzers if the repo’s usual check does).
2. Release build: **0 warnings** vs the base branch. Use `.github/scripts/count-build-warnings.sh`. No blanket `<NoWarn>`.
3. If you changed CSS or static assets: rebuild `Jobsy.Web/wwwroot/css/app.min.css` the same way this repo already does, and update `Jobsy.Web/Hosting/wwwroot-asset-versions.json` via `Jobsy.Tests/update-asset-versions.py`. `PageAssetCatalog` / `PageAssetCatalogVersionGuardTests` must stay green.
4. E2E-functional green. Unit: 0 new failures.
5. **Do not** change `.github/workflows/*`.
6. **Do not** weaken existing guard tests.
7. Stop after opening the PR to `acceptatie` and reporting. **Do not merge.**

## 13. Pointers for UI copy (Dutch, B1)

Use the mockup wording. Essentials:

- Origin: “Zelf ingevuld”, “Getest in Lobsy · {testnaam}”, “Bevestigd” + role pill.
- Ask: “Vraag iemand om te bevestigen”, “Hoe ken je deze persoon?”, “Een werkmail van school of werk mag.”
- Candidate consents: “Ik ga akkoord met het versturen van dit verzoek. {naam} ziet alleen mijn naam en de vaardigheden die ik kies.” and “Ik ga akkoord dat zijn/haar antwoord op mijn profiel in Lobsy kan komen, als hij/zij iets bevestigt. Ik bepaal later zelf of werkgevers dit zien.”
- Confirmer consents: “Ik bevestig dit naar waarheid.” and “Ik ga akkoord dat Lobsy mijn naam, rol en antwoord bewaart voor het paspoort van {naam}.”
- Waiting: “Ahmed heeft nog niet geantwoord” (use the real name), timeline, “Vraag iemand anders”, “Verzoek intrekken”.
- Validity: “Een bevestiging is 1 jaar geldig. Daarna kun je die vernieuwen.” Button: “Vernieuw”.
- Partner: “Je ziet alleen bevestigingen met ‘ja’.”

## 14. Out of scope

- Binding the confirmer as a future job-seeker via their e-mail (parked idea).
- Multiple simultaneous confirmations on one skill (data model should not block it later; no UI now).
- Real Open Badge / EU wallet export.
- Visible verification of work/school e-mail.
- Changing the existing work-experience reference feature, Mendix, or CI workflows.

When you are done: open the PR to `acceptatie`, paste a short summary (flag name, main routes, reminder schedule, 1-year validity), link the mockup folder, and **stop**. Do not merge.
