# Admin-pijlers — mockups en afspraken (branch acceptatie)

Status: mockups goedgekeurd door Dennis (09-12-2026). Bron: code alleen gelezen via de GitHub-connector op acceptatie
(`Jobsy.Web/Navigation/AdminNav.cs`, `Jobsy.Web/Admin/PlatformSettingsCatalog.cs`, `Jobsy.Core/Features/FeatureFlagRegistry.cs`,
`Jobsy.Web/Components/Pages/Admin/Scholen/*`, `Jobsy.Web/Localization/UiStringsAdmin.cs`, `UiStringsFeatureFlags.cs`). Geen repo-wijzigingen buiten deze docs-map.

**Alle cijfers, namen en schakelaar-standen in de plaatjes zijn VOORBEELD.** Geen scores, percentages of ranglijsten van kinderen.

## Antwoorden van Dennis (09-12-2026)
1. Onboarding van werkgevers (aanvragen, werkgeververificatie, bedrijf aanmaken) blijft onder **Vacatures**.
2. Toon **alle** instellingen in elke pijler, maar overzichtelijk: gegroepeerd, met korte B1-uitleg. **Elke schakelaar opent eerst een bevestigingspopup** die in gewone taal uitlegt wat de gevolgen zijn, voordat hij echt omgaat.
3. Schoolbeheerders mogen in het schoolportaal zelf leraren uitnodigen (bestaat al: `/school/leraren/invite`, alleen rol SchoolAdmin). De beheerder kan het ook (Scholen › Accounts).

## Structuur
- **Hoofdtabs bovenaan:** Algemeen · Scholen · Onboarding · Vacatures. Groot, met icoon en teller.
- **Sub-tabs in elke pijler (klein, lichter, pil-vorm):** Dashboard · Beheren · Accounts · Instellingen.
- **Algemeen heeft eigen sub-tabs:** Overzicht · Instellingen · Gebruikers & rollen · Financiën · Content · Beveiliging & systeem.
- **Overal gelijk:** titel links, rechtsboven één knop “+ School / + Kandidaat / + Vacature aanmaken”, vier cijferkaarten, “Aandacht nodig” + één tabel, “Snel naar”.
- **Mobiel (390):** de hoofdtabs zijn een scrolbare rij (vierde tab piekt in beeld, met pijltje als hint). De sub-tabs scrollen ook.

## Bestaande beheerpagina's → nieuwe plek
Het huidige zijmenu (`AdminNav.cs`) heeft 9 groepen. Dit wordt herverdeeld. Oude URL's blijven werken (doorverwijzing of alias, zoals nu al met `Aliases`).

| Nu (AdminNav) | Nieuwe plek |
|---|---|
| Overzicht: Dashboard `/admin`, Te doen `/admin/te-doen`, To-do lijst `/admin/takenlijst`, Feedback `/admin/feedback` | Algemeen › Overzicht |
| Gebruikers & rollen: Alle gebruikers `/admin/gebruikers`, Rollen & rechten `/admin/gebruikers/rollen`, Sales & ambassadeurs `/admin/gebruikers/sales` | Algemeen › Gebruikers & rollen |
| Organisaties: Bedrijven & vestigingen `/admin/organisaties`, Aanvragen `/admin/organisaties/aanvragen`, Werkgeververificatie `/admin/werkgeververificatie` | Vacatures › Beheren (werkgever-onboarding) |
| Organisaties: Scholen `/admin/scholen`, `/admin/scholen/{id}`, `/admin/scholen/rapportage` | Scholen (Beheren; rapportage = Dashboard; bewaartermijn = Instellingen) |
| Organisaties: Regio's & domeinen `/admin/organisaties/regios` | Vacatures › Beheren (of Algemeen, open) |
| Organisaties: Paspoortpartners `/admin/paspoortpartners` | Onboarding › Beheren |
| Kandidaten & tests: Kandidaten `/admin/kandidaten`, Testonderzoek `/admin/research` | Onboarding › Beheren |
| Vacatures & matching: Vacatures, ATS-import, Moderatie, Categorieën & salaris | Vacatures › Beheren (knoppen boven de lijst) |
| Financiën: Omzet & transacties, Prijzen & pakketten, Goodwill & tokens, Uitbetalingen & btw | Algemeen › Financiën |
| Content & opleidingen: Werkgeversflyer, Opleidingen, Dag in het leven, Stamgegevens, E-mails & meldingen | Algemeen › Content |
| Platforminstellingen: Functies `/admin/instellingen`, Algemeen, Integraties & API | Algemeen › Instellingen |
| Beveiliging & audit: Auditlog, Gegevensinzage, 2FA & sessies, Privacy & AVG, Systeemlogs, Meldingen referent | Algemeen › Beveiliging & systeem |

## Instellingen per pijler (zelfde instelling, zelfde opgeslagen waarde, twee plekken)
Bron van de lijst: `PlatformSettingsCatalog.Entries` (acceptatie). Elke instelling heeft precies één pijler, of hoort bij geen pijler.

### Scholen (7) — “Instellingen voor scholen”
| Sleutel | Label in de app | Groep in mockup |
|---|---|---|
| SchoolsEnabled | Scholen-portalen actief | Scholen aan of uit |
| PupilPassportV2Enabled | Leerling-paspoort v2 | Paspoorten |
| StudentPassportEnabled | Student-paspoort | Paspoorten |
| G78ContrastQuestionsEnabled | Groep 7/8: contrastvragen (A/B) | Vragen en resultaten |
| SchoolPerCodeResultsEnabled | Resultaten per code voor schoolbeheer | Vragen en resultaten |
| SchoolRetentionCutoffMonth | Bewaartermijn-maand | Bewaartermijn |
| SchoolRetentionCutoffDay | Bewaartermijn-dag | Bewaartermijn |

### Onboarding (24) — “Instellingen voor onboarding”
| Groep in mockup | Sleutels |
|---|---|
| Starten met Lobsy | CandidatePassportEnabled, OnboardingFinaleV2Enabled, TestJourneyIllustrationEnabled |
| Tests en rapporten | TestsV2Enabled, TestItemExamplesEnabled, TestProgressInsightEnabled, FreeCandidateTestsEnabled, CompactTestPdfEnabled, PassportPdfV2Enabled, PassportPdfDnaBlocksEnabled, TestDepthValueMockupEnabled |
| Vertrouwen en privacy | SkillConfirmationEnabled, ReferenceVerificationEnabled, SensitiveExperienceEnabled |
| Contact en herinneringen | PhoneVerificationEnabled, WhatsAppRemindersEnabled, ActivityLogEnabled |
| Advies en coach | CandidateCoachTonePreferencesEnabled, HonestAdviceEnabled, FutureJobsForYouEnabled, UwvFeaturesEnabled |
| Onderzoek en partners | ResearchConsentEnabled, OccupationDayInLifeEnabled, PassportPartnersEnabled |

### Vacatures (22) — “Instellingen voor vacatures”
| Groep in mockup | Sleutels |
|---|---|
| Vacatures aan of uit | EmployersEnabled, EmployerPhase2Enabled |
| Plaatsen en controleren | VacancyContentModerationEnabled, FreePublishUntil, CandidateExternalVacanciesEnabled |
| Matching en na de match | ProactiveMatchingEnabled, MatchCalibrationV1Enabled, AfterMatchEnabled, EmployerFitQuestionnairesEnabled |
| Werkgevers en bedrijven | CompanyMapInitiativeEnabled, KandidatenkaartEnabled, CandidateInsightsEnabled, CandidateInsightsUnlockDays, CandidateInsightsUnlockPerBranch, TrainingPartnersEnabled |
| Loopbaan-APK | EmployerLoopbaanApkEnabled, LoopbaanApkBasisPrice, LoopbaanApkUitgebreidPrice, LoopbaanApkPriceUnit |
| Grenzen tegen misbruik | CandidateApplyPerMinuteLimit, CandidateApplyPerHourLimit, CandidateApplyPerDayLimit |

### Alleen onder Algemeen (11) — “Alleen hier (hoort bij geen pijler)”
| Groep in mockup | Sleutels |
|---|---|
| Sales | AmbassadorsEnabled |
| Beveiliging | MfaPolicy, SessionInactivityTimeoutMinutes, SupportAccessNotifyAdmins, SupportAccessNotifySubject |
| Demo & test | TestEditModeEnabled, SamplePdfEnabled, AuthenticatorEnabled |
| Algemeen | PublicWebBaseUrl, InactiveCompanyDays, Onderhoudsmodus (`MaintenancePanel`) |

Totaal 7 + 24 + 22 + 11 = 64 (63 catalogusregels + onderhoudsmodus). De indeling volgt de voorkeur: kandidaat/tests → Onboarding, werkgever/vacature → Vacatures, scholen → Scholen.
Grensgevallen om te bevestigen: Paspoortpartners, Dag in het leven, Werkgevers opnieuw benaderen (nu bij Algemeen).

## Bevestigingspopup (zie `18-bevestig-schakelaar.png`)
- Verschijnt bij **elke** wijziging van een schakelaar of waarde, in de pijler én in Algemeen › Instellingen.
- Inhoud: titel “Weet je het zeker?”, naam van de instelling, van → naar (Aan → Uit), “Wat gebeurt er als je dit uitzet?” (gevolgen in eenvoudig Nederlands, B1), “Wie merkt het?”, knoppen Annuleren / Ja, zet uit (of “Ja, zet aan”).
- De tekst per instelling komt uit bestaande impact-teksten (`ImpactKey`, bijv. “School- en leerlingportalen zijn niet bereikbaar.”) en anders uit de bestaande beschrijving. Nooit tekst verzinnen die gevolgen noemt die niet bestaan.
- Annuleren = niets verandert. Pas na “Ja” wordt opgeslagen. Bestaande bevestiging (`ConfirmOnChange`, `ConfirmWhen`) wordt hergebruikt/uitgebreid, niet verwijderd.

## Wat is nieuw
- Hoofdtabs + sub-tabs (nu zijmenu met 9 groepen).
- Dashboard per pijler (nu alleen platformbreed dashboard + Scholen-rapportage).
- Onboarding-cijfers die nog niet als admin-cijfer bestaan: onboarding gestart/afgerond, tests afgerond, tests per soort. Alleen aantallen. Met “NIEUW”-label in de mockup.
- Knop “+ … aanmaken” op dezelfde plek in elke pijler.
- School aanmaken in twee stappen (school → accounts).
- Admin kan leraren uitnodigen (ook meerdere tegelijk) in Scholen › Accounts.
- Blok “Instellingen voor …” in elke pijler; Algemeen › Instellingen gegroepeerd per pijler met label “Ook onder …”.
- Bevestigingspopup bij elke schakelaar.

## Bestanden in deze map
| Bestand | Inhoud |
|---|---|
| 01-algemeen-overzicht.png (+ 01b mobiel) | Algemeen › Overzicht met de drie pijlers |
| 01c-scholen-dashboard-mobiel.png | Scholen-dashboard op mobiel |
| 02 / 08 / 12 | Dashboard Scholen / Onboarding / Vacatures (desktop) |
| 03 / 09 / 13 | Beheren |
| 04, 05 | School aanmaken: stap 1 (school), stap 2 (accounts) |
| 06 / 10 / 14 | Accounts |
| 07 / 11 / 15 | Instellingen per pijler, alle instellingen gegroepeerd |
| 16 | Algemeen › Instellingen, alle instellingen gegroepeerd per pijler |
| 17 | Vergelijking: drie pijlers, één opzet |
| 18 | Bevestigingspopup “Weet je het zeker?” |
| source/ | HTML-bronnen, generator (`build.py`, `shot.py`), kreeft-afbeelding |
| PROMPT.md | Bouwopdracht voor één Cursor cloud agent |
