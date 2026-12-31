# Blazor routes

Generated from `Jobsy.Web/Components/**/*.razor` `@page` directives and
`[Authorize]` / `[AllowAnonymous]` attributes. **Do not hand-edit the table** —
regenerate with:

```bash
JOBSY_UPDATE_ROUTES_DOC=1 dotnet test Jobsy.Tests/Jobsy.Tests.csproj \
  --filter "FullyQualifiedName~RoutesDocFreshness"
```

Guard: `Jobsy.Tests/RoutesDocFreshnessTests`.

## NL / EN mix

Routes intentionally mix Dutch and English segments (`/profiel`, `/carriere`,
`/banenkaart`, `/hoe-werkt-lobsy`, `/candidate/...`, `/employer/...`, `/vacancies/...`).
**Do not rename routes** for cosmetics — bookmarks, QR landings, and emails depend on them.
Product narrative per role: [`ROLES_AND_VIEWS.md`](../ROLES_AND_VIEWS.md).
Authorization intent: [`security/roles-matrix.md`](security/roles-matrix.md).

## Landing + banenkaart (landing 04–05)

- `/` — public landing page (static SSR, no MapLibre / no Blazor runtime; indexed). Signed-in users are **302** → role home (passport ON default: discovery/paspoort for candidates; passport OFF: `/banenkaart`). Legacy map deep-link query on `/` → **301** `/banenkaart?…`.
- `/banenkaart` — public job map (indexed).
- `/banen` — legacy; **301** → `/banenkaart` (query preserved; middleware, not a Blazor page).
- `/bewaard`, `/candidate/saved`, `/candidate/bewaard` — legacy Bewaard URLs; **302** → `/candidate/liked` (query preserved; `BewaardRedirectMiddleware`).

## Gemeente- en provincieportaal (server-rendered, achter `MunicipalitiesEnabled`)

Geen Blazor-pagina's, dus niet in de tabel hieronder. Rolwacht: `MunicipalityRoleGuardMiddleware`
(gemeente alleen `/gemeente/*`, provincie alleen `/provincie/*`).

- `/gemeente/dashboard/{tab}`, `/gemeente/scholen`, `/gemeente/vacatures`, `/gemeente/hoe-tellen-we-dit` — rol Municipality.
- `/provincie` en `/provincie/dashboard` — **302** → `/provincie/dashboard/samenhang`. Rol Province.
- `/provincie/dashboard/{tab}` — tabs `samenhang`, `gemeenten`, `scholen`, `werkzoekenden`, `competenties`, `vacatures`.
- `/provincie/gemeenten` — aangesloten en nog niet aangesloten gemeenten (alleen lezen).
- `/provincie/gemeenten/{id}/dashboard[/{tab}]` — meekijken bij één gemeente; **404** als die gemeente niet bij de provincie hoort.
- `/provincie/hoe-tellen-we-dit` — uitleg over de cijfers.
- Beheer: provinciesectie op `/admin/scholen/gemeenten` (provincie maken, gemeenten koppelen/ontkoppelen, gebruikers, demo opnieuw vullen).

## Access column

| Value | Meaning |
|-------|---------|
| `anonymous` | `[AllowAnonymous]` |
| `authenticated` | `[Authorize]` without `Roles=` |
| role list | `[Authorize(Roles="…")]` (Jobsy role claim names) |
| `any (no Authorize attribute)` | No attribute — Web has no FallbackPolicy |

## Table (313 routes)

| Route | Component | Access |
|-------|-----------|--------|
| `/` | `Pages/Landing.razor` | anonymous |
| `/access-denied` | `Pages/AccessDenied.razor` | anonymous |
| `/account-maken` | `Pages/Public/AccountMaken.razor` | anonymous |
| `/account-maken/code` | `Pages/Public/AccountMakenCode.razor` | anonymous |
| `/account/mail-instellingen` | `Pages/Account/MailSettings.razor` | authenticated |
| `/account/mfa` | `Pages/Account/MfaPrompt.razor` | anonymous |
| `/account/mfa/herstelcodes-vernieuwen` | `Pages/Account/MfaRegenerateRecoveryCodes.razor` | authenticated |
| `/account/mfa/recovery-codes` | `Pages/Account/MfaRecoveryCodes.razor` | anonymous |
| `/account/mfa/setup` | `Pages/Account/MfaSetup.razor` | anonymous |
| `/account/wachtwoord-instellen` | `Pages/Account/SetPassword.razor` | anonymous |
| `/admin` | `Pages/Admin/AdminDashboard.razor` | Admin |
| `/admin/about` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/ambassadeurs` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/api-keys` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/ats-vacancies` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/beveiliging` | `Pages/Admin/AuditLogAdmin.razor` | Admin |
| `/admin/beveiliging/2fa` | `Pages/Admin/MfaSessionsAdmin.razor` | Admin |
| `/admin/beveiliging/gegevensinzage` | `Pages/Admin/PersonalDataAccessLogAdmin.razor` | Admin |
| `/admin/beveiliging/privacy` | `Pages/Admin/PrivacyAdmin.razor` | Admin |
| `/admin/beveiliging/referent-misbruik` | `Pages/Admin/ReferenceMisuseAdmin.razor` | Admin |
| `/admin/beveiliging/systeemlogs` | `Pages/Admin/LoggingAdmin.razor` | Admin |
| `/admin/cnames` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/cockpit` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/companies` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/company` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/content/dag-in-het-leven` | `Pages/Admin/OccupationDayAdmin.razor` | Admin |
| `/admin/content/emails` | `Pages/Admin/MailTestAdmin.razor` | Admin |
| `/admin/content/opleidingen` | `Pages/Admin/TrainingAdmin.razor` | Admin |
| `/admin/content/paginas` | `Pages/Admin/PaginasFlyerPage.razor` | Admin |
| `/admin/content/stamgegevens` | `Pages/Admin/StamgegevensPage.razor` | Admin |
| `/admin/exclusivity` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/feedback` | `Pages/Admin/FeedbackAdmin.razor` | Admin |
| `/admin/finance` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/financien` | `Pages/Admin/FinanceAdmin.razor` | Admin |
| `/admin/financien/goodwill` | `Pages/Admin/TokenAdmin.razor` | Admin |
| `/admin/financien/prijzen` | `Pages/Admin/PricesPage.razor` | Admin |
| `/admin/financien/uitbetalingen` | `Pages/Admin/TokenFinanceAdmin.razor` | Admin |
| `/admin/gebruikers` | `Pages/Admin/UsersAdmin.razor` | Admin |
| `/admin/gebruikers/rollen` | `Pages/Admin/RolesAdmin.razor` | Admin |
| `/admin/gebruikers/sales` | `Pages/Admin/SalesAmbassadeursPage.razor` | Admin |
| `/admin/instellingen` | `Pages/Admin/SettingsAdmin.razor` | Admin |
| `/admin/instellingen/algemeen` | `Pages/Admin/CompanySettingsAdmin.razor` | Admin |
| `/admin/instellingen/integraties` | `Pages/Admin/IntegratiesApiPage.razor` | Admin |
| `/admin/integrations` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/kandidaten` | `Pages/Admin/CandidatesAdmin.razor` | Admin |
| `/admin/logging` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/mail-test` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/marketing-flyer` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/masterdata` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/match-calibration` | `Pages/Admin/MatchCalibrationAdmin.razor` | Admin |
| `/admin/moderation` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/notifications` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/onboarding` | `Pages/Admin/Onboarding/OnboardingDashboard.razor` | Admin |
| `/admin/onboarding/accounts` | `Pages/Admin/Onboarding/OnboardingAccounts.razor` | Admin |
| `/admin/onboarding/instellingen` | `Pages/Admin/Onboarding/OnboardingInstellingen.razor` | Admin |
| `/admin/organisaties` | `Pages/Admin/CompaniesAdmin.razor` | Admin |
| `/admin/organisaties/aanvragen` | `Pages/Admin/OrganisationRequestsAdmin.razor` | Admin |
| `/admin/organisaties/regios` | `Pages/Admin/CnamesAdmin.razor` | Admin |
| `/admin/paspoortpartners` | `Pages/Admin/PassportPartnersAdmin.razor` | Admin |
| `/admin/personal-data-access-log` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/research` | `Pages/Admin/ResearchAdmin.razor` | Admin |
| `/admin/sales` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/sales-managers` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/scholen` | `Pages/Admin/Scholen/ScholenList.razor` | Admin |
| `/admin/scholen/accounts` | `Pages/Admin/Scholen/ScholenAccounts.razor` | Admin |
| `/admin/scholen/dashboard` | `Pages/Admin/Scholen/ScholenDashboard.razor` | Admin |
| `/admin/scholen/downloads` | `Pages/Admin/Scholen/ScholenDownloadsAdmin.razor` | Admin |
| `/admin/scholen/gemeenten` | `Pages/Admin/Scholen/GemeentenAdmin.razor` | Admin |
| `/admin/scholen/instellingen` | `Pages/Admin/Scholen/ScholenInstellingen.razor` | Admin |
| `/admin/scholen/rapportage` | `Pages/Admin/Scholen/ScholenRapportage.razor` | Admin |
| `/admin/scholen/{SchoolId:guid}` | `Pages/Admin/Scholen/ScholenDetail.razor` | Admin |
| `/admin/settings` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/takenlijst` | `Pages/Admin/BeheerTodosAdmin.razor` | Admin |
| `/admin/te-doen` | `Pages/Admin/TodoAdmin.razor` | Admin |
| `/admin/token-finance` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/tokens` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/training` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/users` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/vacancies` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/vacancy-categories` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/vacatures` | `Pages/Admin/VacanciesAdmin.razor` | Admin |
| `/admin/vacatures/accounts` | `Pages/Admin/Vacatures/VacaturesAccounts.razor` | Admin |
| `/admin/vacatures/ats` | `Pages/Admin/AtsVacanciesAdmin.razor` | Admin |
| `/admin/vacatures/categorieen` | `Pages/Admin/CategorieenSalarisPage.razor` | Admin |
| `/admin/vacatures/dashboard` | `Pages/Admin/Vacatures/VacaturesDashboard.razor` | Admin |
| `/admin/vacatures/instellingen` | `Pages/Admin/Vacatures/VacaturesInstellingen.razor` | Admin |
| `/admin/vacatures/moderatie` | `Pages/Admin/VacanciesModerationPage.razor` | Admin |
| `/admin/wages` | `Pages/Admin/AdminLegacyRedirect.razor` | Admin |
| `/admin/werkgeververificatie` | `Pages/Admin/WerkgeverVerificatieAdmin.razor` | Admin |
| `/algemene-voorwaarden` | `Pages/Legal/AlgemeneVoorwaarden.razor` | anonymous |
| `/ambassadeur` | `Pages/Ambassadeur/Dashboard.razor` | Ambassadeur |
| `/ambassadeur/finance` | `Pages/Ambassadeur/Finance.razor` | Ambassadeur |
| `/ambassadeur/onboarding` | `Pages/Ambassadeur/Onboarding.razor` | Ambassadeur |
| `/ambassadeur/payout-checkout` | `Pages/Ambassadeur/PayoutCheckoutStub.razor` | Ambassadeur |
| `/ambassadeur/ref/{TrackingCode}` | `Pages/Ambassadeur/Landing.razor` | anonymous |
| `/ambassadeur/toolkit` | `Pages/Ambassadeur/Toolkit.razor` | Ambassadeur |
| `/banenkaart` | `Pages/BanenkaartSsr.razor` | anonymous |
| `/bedrijvenkaart` | `Pages/Bedrijvenkaart.razor` | anonymous |
| `/bedrijvenkaart/ssr` | `Pages/BedrijvenkaartSsr.razor` | anonymous |
| `/branch` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/branch/applicants` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/branch/culture` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/branch/tokens` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/branch/vacancies` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/branch/vacancies/new` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/bronnen` | `Pages/Legal/Bronnen.razor` | anonymous |
| `/candidate/actions/set-unavailable` | `Pages/Candidate/SetUnavailableAction.razor` | any (no Authorize attribute) |
| `/candidate/actions/withdraw-others` | `Pages/Candidate/WithdrawOthersAction.razor` | any (no Authorize attribute) |
| `/candidate/adviseur-werk` | `Pages/Candidate/AdviseurWerk.razor` | Candidate |
| `/candidate/applications` | `Pages/Candidate/CandidateApplicationsSsr.razor` | Candidate, BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/candidate/applications/{ApplicationId:guid}/after-match/bevestiging` | `Pages/Candidate/CandidateAfterMatch.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/bevestiging-ssr` | `Pages/Candidate/CandidateAfterMatchBevestigingSsr.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/blazor` | `Pages/Candidate/CandidateAfterMatch.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/cancelled-ssr` | `Pages/Candidate/CandidateAfterMatchCancelledSsr.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/confirmed-ssr` | `Pages/Candidate/CandidateAfterMatchConfirmedSsr.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/herinneringen` | `Pages/Candidate/CandidateAfterMatch.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/herinneringen-ssr` | `Pages/Candidate/CandidateAfterMatchHerinneringenSsr.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/messages-ssr` | `Pages/Candidate/CandidateAfterMatchMessagesSsr.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/outcome-ssr` | `Pages/Candidate/CandidateAfterMatchPanelSsr.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/panel-ssr` | `Pages/Candidate/CandidateAfterMatchPanelSsr.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/pick-slot-ssr` | `Pages/Candidate/CandidateAfterMatchPickSlotSsr.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/reschedule-ssr` | `Pages/Candidate/CandidateAfterMatchRescheduleSsr.razor` | Candidate |
| `/candidate/applications/{ApplicationId:guid}/after-match/wait-ssr` | `Pages/Candidate/CandidateAfterMatchWaitSsr.razor` | Candidate |
| `/candidate/beroep/{EscoId:guid}/dag` | `Pages/Candidate/OccupationDayPage.razor` | Candidate |
| `/candidate/binnenkort` | `Pages/Candidate/CandidateBinnenkort.razor` | Candidate |
| `/candidate/career` | `Pages/Candidate/CareerTest.razor` | Candidate |
| `/candidate/competencies` | `Pages/Candidate/CompetencyTest.razor` | Candidate |
| `/candidate/culture` | `Pages/Candidate/CultureScan.razor` | Candidate |
| `/candidate/deep-analysis` | `Pages/Candidate/DeepAnalysis.razor` | Candidate |
| `/candidate/deep-analysis/checkout` | `Pages/Candidate/DeepAnalysisCheckout.razor` | Candidate |
| `/candidate/deep-analysis/{Kind}` | `Pages/Candidate/DeepAnalysis.razor` | Candidate |
| `/candidate/disc` | `Pages/Candidate/CultureScan.razor` | Candidate |
| `/candidate/external/add` | `Pages/Candidate/CandidateExternalVacancyAddSsr.razor` | Candidate |
| `/candidate/external/{Id:guid}` | `Pages/Candidate/CandidateExternalVacancyDetailSsr.razor` | Candidate |
| `/candidate/external/{Id:guid}/apply` | `Pages/Candidate/ExternalVacancyApply.razor` | Candidate |
| `/candidate/geboortedatum` | `Pages/Candidate/CandidateDateOfBirthSsr.razor` | Candidate |
| `/candidate/gevoelig-demo` | `Pages/Candidate/GevoeligDemo.razor` | Candidate |
| `/candidate/gevoelig-demo/{Screen}` | `Pages/Candidate/GevoeligDemo.razor` | Candidate |
| `/candidate/hoe-werkt-lobsy` | `Pages/Candidate/HowLobsyWorks.razor` | Candidate |
| `/candidate/home` | `Pages/Candidate/CandidateHomeRedirect.razor` | Candidate |
| `/candidate/kandidatenkaart-instellingen` | `Pages/Candidate/CandidateKandidatenkaartSettings.razor` | Candidate |
| `/candidate/kompas` | `Pages/Candidate/CandidateKompasSsr.razor` | Candidate |
| `/candidate/liked` | `Pages/Candidate/CandidateLikedSsr.razor` | anonymous |
| `/candidate/match` | `Pages/Candidate/CandidateMatchSsr.razor` | anonymous |
| `/candidate/match/blazor` | `Pages/Candidate/MatchPage.razor` | anonymous |
| `/candidate/ondernemerscheck` | `Pages/Candidate/OndernemersCheck.razor` | Candidate |
| `/candidate/ontdekkingsreis` | `Pages/Candidate/CandidateDiscoverySsr.razor` | Candidate |
| `/candidate/paspoort` | `Pages/Candidate/CandidatePassportSsr.razor` | Candidate |
| `/candidate/paspoort/referentie/vraag/{EntryId:guid}` | `Pages/Candidate/ReferenceVerificationRequestPage.razor` | Candidate |
| `/candidate/paspoort/referenties/{RequestId:guid}` | `Pages/Candidate/ReferenceVerificationDetailPage.razor` | Candidate |
| `/candidate/paspoort/vaardigheden` | `Pages/Candidate/SkillConfirmationPassportPage.razor` | Candidate |
| `/candidate/paspoort/vaardigheid/status/{RequestId:guid}` | `Pages/Candidate/SkillConfirmationPassportPage.razor` | Candidate |
| `/candidate/paspoort/vaardigheid/vraag` | `Pages/Candidate/SkillConfirmationAskPage.razor` | Candidate |
| `/candidate/passport` | `Pages/Candidate/CandidatePassportRedirect.razor` | any (no Authorize attribute) |
| `/candidate/personality` | `Pages/Candidate/PersonalityTest.razor` | Candidate |
| `/candidate/privacy` | `Pages/Candidate/CandidatePrivacy.razor` | Candidate |
| `/candidate/proactive-matching` | `Pages/Candidate/ProactiveMatching.razor` | Candidate |
| `/candidate/profile` | `Pages/Candidate/CandidateProfileSsr.razor` | Candidate |
| `/candidate/profile/bewerken` | `Pages/Candidate/CandidateProfileBewerkenSsr.razor` | Candidate |
| `/candidate/profile/bewerken/legacy` | `Pages/Candidate/Profile.razor` | Candidate |
| `/candidate/research-consent` | `Pages/Candidate/ResearchConsentFinish.razor` | Candidate |
| `/candidate/settings` | `Pages/Candidate/CandidateSettingsSsr.razor` | Candidate |
| `/candidate/share-in` | `Pages/Candidate/ShareIn.razor` | anonymous |
| `/candidate/shared` | `Pages/Candidate/Shared.razor` | Candidate |
| `/candidate/start` | `Pages/Candidate/OnboardingStartSsr.razor` | Candidate |
| `/candidate/start/kompas` | `Pages/Candidate/OnboardingKompasReadySsr.razor` | Candidate |
| `/candidate/start/nearby` | `Pages/Candidate/OnboardingStartNearbyRedirect.razor` | any (no Authorize attribute) |
| `/candidate/start/preview-strand` | `Pages/Candidate/OnboardingStartStrandPreviewSsr.razor` | Candidate |
| `/candidate/start/wizard` | `Pages/Candidate/OnboardingWizard.razor` | Candidate |
| `/candidate/talent-contacts` | `Pages/Candidate/CandidateTalentContacts.razor` | Candidate |
| `/candidate/tests` | `Pages/Candidate/TestsIndexRedirect.razor` | Candidate |
| `/candidate/uren` | `Pages/Candidate/MaqqieHours.razor` | Candidate |
| `/candidate/vacancies` | `Pages/Candidate/Vacancies.razor` | Candidate |
| `/candidate/values` | `Pages/Candidate/ValuesScan.razor` | Candidate |
| `/candidate/wat-drijft-jou` | `Pages/Candidate/WatDrijftJou.razor` | Candidate |
| `/carriere` | `Pages/Candidate/CandidateCareerSsr.razor` | Candidate |
| `/carriere/leren` | `Pages/Candidate/CareerLearnGrow.razor` | Candidate |
| `/contact` | `Pages/Legal/Contact.razor` | anonymous |
| `/deel/uwv-adviseur/{Token}` | `Pages/Public/UwvAdviseurDeel.razor` | anonymous |
| `/dev/na-de-match/{ScreenId}` | `Pages/Dev/NaDeMatchPreview.razor` | any (no Authorize attribute) |
| `/dna` | `Pages/Public/GratisDna.razor` | anonymous |
| `/employer/branches` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/company` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/csv-import` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/culture` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/kandidaatinzichten` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/onboarding-checkout` | `Pages/Employer/OnboardingCheckout.razor` | BranchManager, EnterpriseManager, Intermediary, Admin |
| `/employer/organization` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/regions` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/salary-tables` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/salary-tables/{TableId:guid}` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/sales` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/sales/payout-checkout` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/takeovers` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/talent` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/talent-contacts` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/tokens` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/users` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/employer/vacancies` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/Error` | `Pages/Error.razor` | anonymous |
| `/gebruiksvoorwaarden` | `Pages/Legal/Gebruiksvoorwaarden.razor` | anonymous |
| `/hoe-werkt-lobsy` | `Pages/HowLobsyWorks.razor` | anonymous |
| `/home` | `Pages/RoleHome.razor` | authenticated |
| `/home/metrics/{Key}` | `Pages/MetricDrilldownPage.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/info/onderzoek` | `Pages/Legal/Onderzoek.razor` | anonymous |
| `/intermediary` | `Pages/Intermediary/IntermediaryDashboard.razor` | Intermediary |
| `/intermediary/team` | `Pages/Intermediary/Team.razor` | Intermediary |
| `/koppeling/sleutel` | `Pages/Public/ApiKeyReveal.razor` | anonymous |
| `/lancering` | `Pages/WestlandTeaser.razor` | anonymous |
| `/login` | `Pages/Login.razor` | anonymous |
| `/mail/afmelden` | `Pages/Public/MailUnsubscribe.razor` | anonymous |
| `/melden` | `Pages/Public/Melden.razor` | anonymous |
| `/methodiek` | `Pages/Legal/Methodiek.razor` | anonymous |
| `/notifications` | `Pages/Notifications.razor` | authenticated |
| `/ontdek` | `Pages/Public/GratisDna.razor` | anonymous |
| `/partner` | `Pages/Partner/PartnerSales.razor` | anonymous |
| `/partner/{TrackingCode?}` | `Pages/Partner/PartnerSales.razor` | anonymous |
| `/pilot/{Code}` | `Pages/Public/PilotTest.razor` | any (no Authorize attribute) |
| `/preview/bedrijvenkaart/{Screen}` | `Pages/__Preview/BedrijvenkaartScreens.razor` | anonymous |
| `/preview/na-de-match/{ScreenId}` | `Pages/__Preview/NaDeMatchAccPreviewScreens.razor` | anonymous |
| `/preview/uwv-mockups` | `Pages/__Preview/UwvMockupScreens.razor` | anonymous |
| `/preview/uwv-mockups/{Screen}` | `Pages/__Preview/UwvMockupScreens.razor` | anonymous |
| `/privacy` | `Pages/Legal/Privacy.razor` | anonymous |
| `/privacy/data` | `Pages/Legal/PrivacyData.razor` | authenticated |
| `/profiel` | `Pages/Candidate/CandidateProfileSsr.razor` | Candidate |
| `/profiel/tests` | `Pages/Candidate/TestsIndexRedirect.razor` | Candidate |
| `/profiel/tests/{TestKey}` | `Pages/Candidate/TestDetail.razor` | Candidate |
| `/referentie/{Token}` | `Pages/Public/ReferenceConfirmationPage.razor` | anonymous |
| `/regional` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/regional/branches` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/regional/tokens` | `Pages/Werkgever/WerkgeverLegacyRedirect.razor` | authenticated |
| `/register` | `Pages/Register.razor` | anonymous |
| `/register/bedrijf` | `Pages/RegisterBedrijf.razor` | EnterpriseManager, BranchManager, Intermediary, Admin |
| `/register/externe-sollicitatie` | `Pages/ExternalEmployerRegister.razor` | anonymous |
| `/register/koppelen` | `Pages/RegisterKoppelen.razor` | authenticated |
| `/register/toegang` | `Pages/RegisterToegang.razor` | anonymous |
| `/register/verifieren` | `Pages/RegisterVerifieren.razor` | EnterpriseManager, BranchManager, Intermediary, Admin |
| `/register/verifieren/brief` | `Pages/RegisterVerifierenBrief.razor` | EnterpriseManager, BranchManager, Intermediary, Admin |
| `/sales` | `Pages/Sales/Dashboard.razor` | SalesManager |
| `/sales/aanbevelen` | `Pages/Sales/Recommend.razor` | SalesManager |
| `/sales/aanbevelen/bezwaar` | `Pages/Sales/RecommendObject.razor` | anonymous |
| `/sales/hulp` | `Pages/Sales/Help.razor` | SalesManager |
| `/sales/link` | `Pages/Sales/Link.razor` | SalesManager |
| `/sales/profiel` | `Pages/Sales/Profile.razor` | SalesManager |
| `/sales/profiel/iban-bevestigen` | `Pages/Sales/IbanConfirm.razor` | SalesManager |
| `/sales/start` | `Pages/Sales/Start.razor` | SalesManager |
| `/sales/wallet` | `Pages/Sales/Wallet.razor` | SalesManager |
| `/sales/wallet/uitbetalen` | `Pages/Sales/Wallet.razor` | SalesManager |
| `/sales/werkgevers` | `Pages/Sales/Employers.razor` | SalesManager |
| `/salesmanager` | `Pages/Sales/LegacySalesmanagerRedirect.razor` | SalesManager |
| `/salesmanager/invoices` | `Pages/Sales/LegacyInvoicesRedirect.razor` | SalesManager |
| `/salesmanager/onboarding` | `Pages/Sales/LegacyOnboardingRedirect.razor` | SalesManager |
| `/salesmanager/payout-checkout` | `Pages/Sales/LegacyPayoutRedirect.razor` | SalesManager |
| `/salesmanager/referrals` | `Pages/Sales/LegacyReferralsRedirect.razor` | SalesManager |
| `/salesmanager/toolkit` | `Pages/Sales/LegacyToolkitRedirect.razor` | SalesManager |
| `/scholen` | `Pages/ScholenPublic.razor` | anonymous |
| `/status/{Code:int}` | `Pages/Status/StatusPage.razor` | anonymous |
| `/toegankelijkheid` | `Pages/Legal/Toegankelijkheid.razor` | anonymous |
| `/toestemming` | `Pages/Public/ParentalConsent.razor` | anonymous |
| `/tokens/checkout-return` | `Pages/TokensCheckoutReturn.razor` | BranchManager, EnterpriseManager, Intermediary, Admin |
| `/tokens/checkout-stub` | `Pages/TokensCheckoutStub.razor` | BranchManager, EnterpriseManager, Intermediary, Admin |
| `/vaardigheid-bevestiging/{Token}` | `Pages/Public/SkillConfirmationPublicPage.razor` | anonymous |
| `/vacancies/{Id:guid}` | `Pages/VacancyDetail.razor` | anonymous |
| `/vestiging/{CompanyId:guid}` | `Pages/VestigingLanding.razor` | anonymous |
| `/wachtwoord-vergeten` | `Pages/Account/ForgotPassword.razor` | anonymous |
| `/werk-referentie/{Token}` | `Pages/Public/WorkExperienceReferencePublicPage.razor` | anonymous |
| `/werkgever` | `Pages/Werkgever/WerkgeverDashboard.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary |
| `/werkgever/kandidaatinzichten` | `Pages/Werkgever/CandidateInsights.razor` | BranchManager, RegionalManager, EnterpriseManager |
| `/werkgever/kandidatenkaart` | `Pages/Werkgever/Kandidatenkaart.razor` | BranchManager, RegionalManager, EnterpriseManager |
| `/werkgever/koppelingen` | `Pages/Werkgever/Koppelingen.razor` | EnterpriseManager, Admin |
| `/werkgever/loopbaan-apk` | `Pages/Werkgever/WerkgeverLoopbaanApk.razor` | EnterpriseManager, Admin |
| `/werkgever/loopbaan-apk/teams/{TeamId:guid}` | `Pages/Werkgever/WerkgeverLoopbaanApk.razor` | EnterpriseManager, Admin |
| `/werkgever/meldingen` | `Pages/Werkgever/Meldingen.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary |
| `/werkgever/open-voor-initiatief` | `Pages/Werkgever/OpenForInitiative.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/organisatie/profiel` | `Pages/Werkgever/CompanyProfile.razor` | BranchManager, EnterpriseManager, Admin, Intermediary |
| `/werkgever/organisatie/salaristabellen` | `Pages/Werkgever/SalaryTables.razor` | BranchManager, EnterpriseManager, Admin |
| `/werkgever/organisatie/salaristabellen/{TableId:guid}` | `Pages/Werkgever/SalaryTables.razor` | BranchManager, EnterpriseManager, Admin |
| `/werkgever/organisatie/team` | `Pages/Werkgever/Users.razor` | EnterpriseManager, Admin |
| `/werkgever/organisatie/vestigingen` | `Pages/Werkgever/BranchesRegions.razor` | RegionalManager, EnterpriseManager, Admin |
| `/werkgever/overnames` | `Pages/Werkgever/Takeovers.razor` | BranchManager, EnterpriseManager, Admin |
| `/werkgever/partner` | `Pages/Werkgever/PartnerSales.razor` | EnterpriseManager, Intermediary |
| `/werkgever/partner/uitbetalen` | `Pages/Werkgever/PartnerSalesPayoutCheckoutStub.razor` | EnterpriseManager, Intermediary |
| `/werkgever/sollicitaties` | `Pages/Werkgever/WerkgeverSollicitatiesEntry.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/initiatieven` | `Pages/Werkgever/InitiativeApplications.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/pipeline` | `Pages/Werkgever/Applicants.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/{ApplicationId:guid}` | `Pages/Werkgever/ApplicationCandidate.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/{ApplicationId:guid}/after-match` | `Pages/Werkgever/WerkgeverAfterMatchPanelSsr.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/{ApplicationId:guid}/after-match/blazor` | `Pages/Werkgever/WerkgeverAfterMatch.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/{ApplicationId:guid}/after-match/cancel-ssr` | `Pages/Werkgever/WerkgeverAfterMatchCancelSsr.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/{ApplicationId:guid}/after-match/messages-ssr` | `Pages/Werkgever/WerkgeverAfterMatchMessagesSsr.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/{ApplicationId:guid}/after-match/outcome-ssr` | `Pages/Werkgever/WerkgeverAfterMatchOutcomeSsr.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/{ApplicationId:guid}/after-match/panel-ssr` | `Pages/Werkgever/WerkgeverAfterMatchPanelSsr.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/{ApplicationId:guid}/after-match/propose-ssr` | `Pages/Werkgever/WerkgeverAfterMatchProposeSsr.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/sollicitaties/{ApplicationId:guid}/after-match/reschedule-ssr` | `Pages/Werkgever/WerkgeverAfterMatchRescheduleSsr.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/talentpool` | `Pages/Werkgever/TalentPool.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary |
| `/werkgever/te-doen` | `Pages/Werkgever/TeDoen.razor` | BranchManager, RegionalManager, EnterpriseManager |
| `/werkgever/tokens` | `Pages/Werkgever/Tokens.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary |
| `/werkgever/tokens/facturen` | `Pages/Werkgever/TokensFacturen.razor` | EnterpriseManager, Intermediary, Admin |
| `/werkgever/tokens/mutaties` | `Pages/Werkgever/TokensMutaties.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary |
| `/werkgever/tokens/verbruik` | `Pages/Werkgever/TokensVerbruik.razor` | RegionalManager, EnterpriseManager, Intermediary |
| `/werkgever/uren` | `Pages/Werkgever/MaqqieHoursApprove.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/vacatures` | `Pages/Werkgever/Vacancies.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/vacatures/nieuw` | `Pages/Werkgever/CreateVacancy.razor` | BranchManager, EnterpriseManager, Intermediary |
| `/werkgever/vacatures/{VacancyId:guid}/proactieve-shortlist` | `Pages/Werkgever/ProactiveVacancyShortlistPage.razor` | BranchManager, RegionalManager, EnterpriseManager, Intermediary, Admin |
| `/werkgever/wervingsmateriaal` | `Pages/Werkgever/Wervingsmateriaal.razor` | BranchManager, RegionalManager, EnterpriseManager, Admin |
| `/werkgevers/binnenkort` | `Pages/WerkgeversBinnenkort.razor` | anonymous |
| `/werven/{TrackingCode}` | `Pages/Ambassadeur/Landing.razor` | anonymous |
| `/westland` | `Pages/WestlandTeaser.razor` | anonymous |
| `/wie-zijn-wij` | `Pages/Legal/WieZijnWij.razor` | anonymous |
| `/__test/capture-test-block` | `Pages/__Test/CaptureTestBlockPreview.razor` | Candidate |
| `/__test/pwa-vacancy-apply-success` | `Pages/__Test/PwaVacancyApplySuccessPreview.razor` | any (no Authorize attribute) |
| `/{KvkNumber:regex(^\\d{{8}}$)}` | `Pages/CompanyPublicPage.razor` | anonymous |
| `/{KvkNumber:regex(^\\d{{8}}$)}/{Vestigingsnummer:regex(^\\d{{1,12}}$)}` | `Pages/CompanyPublicPage.razor` | anonymous |


## Werkgever legacy redirects (D2)

Old `/employer`, `/branch` and `/regional` URLs answer **301** to `/werkgever/…`
for at least one release. Source: `WerkgeverLegacyRoutes.Table`.
// Remove after {release}

| Old | New |
|-----|-----|
| `/employer/vacancies` | `/werkgever/vacatures` |
| `/branch/vacancies` | `/werkgever/vacatures` |
| `/branch/vacancies/new` | `/werkgever/vacatures/nieuw` |
| `/branch/applicants` | `/werkgever/sollicitaties` |
| `/employer/talent` | `/werkgever/talentpool` |
| `/employer/talent-contacts` | `/werkgever/talentpool?tab=contact` |
| `/employer/kandidaatinzichten` | `/werkgever/kandidaatinzichten` |
| `/employer/branches` | `/werkgever/organisatie/vestigingen` |
| `/regional/branches` | `/werkgever/organisatie/vestigingen` |
| `/employer/regions` | `/werkgever/organisatie/vestigingen?tab=regios` |
| `/employer/organization` | `/werkgever/organisatie/vestigingen` |
| `/employer/users` | `/werkgever/organisatie/team` |
| `/employer/company` | `/werkgever/organisatie/profiel` |
| `/employer/culture` | `/werkgever/organisatie/profiel?tab=cultuur` |
| `/branch/culture` | `/werkgever/organisatie/profiel?tab=cultuur` |
| `/employer/salary-tables` | `/werkgever/organisatie/salaristabellen` |
| `/employer/tokens` | `/werkgever/tokens` |
| `/branch/tokens` | `/werkgever/tokens` |
| `/regional/tokens` | `/werkgever/tokens` |
| `/employer/csv-import` | `/werkgever/koppelingen?tab=csv` |
| `/employer/takeovers` | `/werkgever/overnames` |
| `/employer/sales` | `/werkgever/partner` |
| `/employer/sales/payout-checkout` | `/werkgever/partner/uitbetalen` |
| `/branch` | `/werkgever` |
| `/regional` | `/werkgever` |

| Special | Behaviour |
|---------|------------|
| `/home` (employer roles only) | 301 → `/werkgever` |
| `/employer/onboarding-checkout`, `/tokens/checkout-return`, `/tokens/checkout-stub` | **unchanged** (payment return URLs) |

## Minimal API (public shell)

Not Blazor `@page` routes — documented here for discoverability (landing stack).

| Route | Notes |
|-------|-------|
| `/taal/{lang}` | Sets `Jobsy.Culture` cookie; 302 to local `returnUrl` only; `noindex` |
| `/account/cookie-consent/analytics-token` | POST; same-origin analytics consent token for static cookie banner |
| `/account/email-code/start` | POST; antiforgery; starts passwordless e-mail code (Web → API) |
| `/account/email-code/verify` | POST; antiforgery; verifies code and signs in |
| `/mail/afmelden` | POST; RFC 8058 one-click / form unsubscribe (no antiforgery; rate-limited) |
| `/account/mail-instellingen` | POST; antiforgery; save optional mail toggles (Web → API) |
| `/melden` | POST; antiforgery; forwards a content report to `api/reports` (rate-limited; no IP stored) |
| `/partner/flyer.pdf` | GET; anonymous; proxies the partner flyer pdf (`?code=` optional); 302 → `/` with werkgevers-actief OFF; rate-limited |
| `/register?van=ontdek` | GET; 302 → `/account-maken?van=ontdek` (legacy test CTA) |
| `/banen` | GET/HEAD; **301** → `/banenkaart` (+ query) |
| `/bewaard` | GET/HEAD; **302** → `/candidate/liked` (+ query) |
| `/candidate/saved` | GET/HEAD; **302** → `/candidate/liked` (+ query) |
| `/candidate/bewaard` | GET/HEAD; **302** → `/candidate/liked` (+ query) |

## Kandidaat banen notes

- Banenkaart list mode: query `?weergave=lijst` on `/banenkaart`. Persisted in `sessionStorage jobsy.kb.weergave`.
- Employer viewed hook: `POST api/applications/{id}/viewed` (07) records at most one `EmployerViewed` timeline event.
- Werkgevers gating (paspoort 01): when `PlatformFeature.Employers` lands, candidate job pages/APIs return the feature gate / `404 feature_disabled`. Until then KB-FALLBACK(C) comments mark the intended sites.
- Map route constant: `KbRoutes.Map` (`/banenkaart`). Saved: `KbRoutes.Saved` (`/candidate/liked`). With passport ON, Bewaard is a tab under Sollicitaties.

## Carrière notes

- `/carriere` deep-links one step with `?stap={n}`; an unknown or future step falls back to the overview.
- `/candidate/talent-contacts` only shows employer contact details after the candidate accepts; a Pending request shows the share preview first.
- `/candidate/hoe-werkt-lobsy` is the candidate how-to guide (Kandidaat only); other roles get their own guide and never see the five stones.
- Career API: `GET api/me/career-path/dream-options`, `GET api/me/career-path/archived`, `POST api/me/career-path/archived/{id}/restore`, `GET api/me/talent-contacts/{id}/share-preview`, `GET api/me/journey-summary`.
- `POST api/me/career-path/courses/claim` is a **410 Gone** stub (`use_passport_proof`); candidates prove courses through the passport. Removed after 2026-10-30.

## Notes

- **Admin redesign 06.4 must host `PayoutRunsSection` in a tab Rondes** on `/admin/financien/uitbetalingen` and keep mark-paid closing payout requests. Until then the fallback is `/admin/sales-managers?tab=uitbetalingen`.
