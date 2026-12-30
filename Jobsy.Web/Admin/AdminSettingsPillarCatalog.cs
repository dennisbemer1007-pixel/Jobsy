namespace Jobsy.Web.Admin;

/// <summary>Maps each platform setting key to exactly one pillar and a UI group label key (B1, Dutch via UiStrings).</summary>
public static class AdminSettingsPillarCatalog
{
    public static readonly IReadOnlyDictionary<string, (AdminSettingsPillar Pillar, string UiGroupKey)> ByKey =
        new Dictionary<string, (AdminSettingsPillar, string)>(StringComparer.Ordinal)
        {
            // Scholen (7)
            ["SchoolsEnabled"] = (AdminSettingsPillar.Scholen, "AdminPillar.Settings.Group.ScholenOnOff"),
            ["MunicipalitiesEnabled"] = (AdminSettingsPillar.Scholen, "AdminPillar.Settings.Group.ScholenOnOff"),
            ["PupilPassportV2Enabled"] = (AdminSettingsPillar.Scholen, "AdminPillar.Settings.Group.Paspoorten"),
            ["StudentPassportEnabled"] = (AdminSettingsPillar.Scholen, "AdminPillar.Settings.Group.Paspoorten"),
            ["G78ContrastQuestionsEnabled"] = (AdminSettingsPillar.Scholen, "AdminPillar.Settings.Group.VragenResultaten"),
            ["ParentQuestionnaireEnabled"] = (AdminSettingsPillar.Scholen, "AdminPillar.Settings.Group.VragenResultaten"),
            ["SchoolPerCodeResultsEnabled"] = (AdminSettingsPillar.Scholen, "AdminPillar.Settings.Group.VragenResultaten"),
            ["SchoolRetentionCutoffMonth"] = (AdminSettingsPillar.Scholen, "AdminPillar.Settings.Group.Bewaartermijn"),
            ["SchoolRetentionCutoffDay"] = (AdminSettingsPillar.Scholen, "AdminPillar.Settings.Group.Bewaartermijn"),

            // Onboarding (24)
            ["CandidatePassportEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.StartLobsy"),
            ["OnboardingFinaleV2Enabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.StartLobsy"),
            ["TestJourneyIllustrationEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.StartLobsy"),
            ["TestsV2Enabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.TestsRapporten"),
            ["TestItemExamplesEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.TestsRapporten"),
            ["TestProgressInsightEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.TestsRapporten"),
            ["FreeCandidateTestsEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.TestsRapporten"),
            ["CompactTestPdfEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.TestsRapporten"),
            ["PassportPdfV2Enabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.TestsRapporten"),
            ["PassportPdfDnaBlocksEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.TestsRapporten"),
            ["TestDepthValueMockupEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.TestsRapporten"),
            ["SkillConfirmationEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.VertrouwenPrivacy"),
            ["ReferenceVerificationEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.VertrouwenPrivacy"),
            ["SensitiveExperienceEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.VertrouwenPrivacy"),
            ["PhoneVerificationEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.ContactHerinneringen"),
            ["WhatsAppRemindersEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.ContactHerinneringen"),
            ["ActivityLogEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.ContactHerinneringen"),
            ["CandidateCoachTonePreferencesEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.AdviesCoach"),
            ["HonestAdviceEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.AdviesCoach"),
            ["FutureJobsForYouEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.AdviesCoach"),
            ["UwvFeaturesEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.AdviesCoach"),
            ["ResearchConsentEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.OnderzoekPartners"),
            ["OccupationDayInLifeEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.OnderzoekPartners"),
            ["PassportPartnersEnabled"] = (AdminSettingsPillar.Onboarding, "AdminPillar.Settings.Group.OnderzoekPartners"),

            // Vacatures (22)
            ["EmployersEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.VacaturesOnOff"),
            ["EmployerPhase2Enabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.VacaturesOnOff"),
            ["VacancyContentModerationEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.PlaatsenControleren"),
            ["FreePublishUntil"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.PlaatsenControleren"),
            ["CandidateExternalVacanciesEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.PlaatsenControleren"),
            ["ProactiveMatchingEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.MatchingNaMatch"),
            ["MatchCalibrationV1Enabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.MatchingNaMatch"),
            ["AfterMatchEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.MatchingNaMatch"),
            ["EmployerFitQuestionnairesEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.MatchingNaMatch"),
            ["CompanyMapInitiativeEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.WerkgeversBedrijven"),
            ["KandidatenkaartEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.WerkgeversBedrijven"),
            ["CandidateInsightsEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.WerkgeversBedrijven"),
            ["CandidateInsightsUnlockDays"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.WerkgeversBedrijven"),
            ["CandidateInsightsUnlockPerBranch"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.WerkgeversBedrijven"),
            ["TrainingPartnersEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.WerkgeversBedrijven"),
            ["EmployerLoopbaanApkEnabled"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.LoopbaanApk"),
            ["LoopbaanApkBasisPrice"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.LoopbaanApk"),
            ["LoopbaanApkUitgebreidPrice"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.LoopbaanApk"),
            ["LoopbaanApkPriceUnit"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.LoopbaanApk"),
            ["CandidateApplyPerMinuteLimit"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.GrenzenMisbruik"),
            ["CandidateApplyPerHourLimit"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.GrenzenMisbruik"),
            ["CandidateApplyPerDayLimit"] = (AdminSettingsPillar.Vacatures, "AdminPillar.Settings.Group.GrenzenMisbruik"),

            // Alleen Algemeen (11)
            ["AmbassadorsEnabled"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.Sales"),
            ["MfaPolicy"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.Beveiliging"),
            ["SessionInactivityTimeoutMinutes"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.Beveiliging"),
            ["SupportAccessNotifyAdmins"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.Beveiliging"),
            ["SupportAccessNotifySubject"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.Beveiliging"),
            ["TestEditModeEnabled"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.DemoTest"),
            ["SamplePdfEnabled"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.DemoTest"),
            ["AuthenticatorEnabled"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.DemoTest"),
            ["PublicWebBaseUrl"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.AlgemeenPlatform"),
            ["InactiveCompanyDays"] = (AdminSettingsPillar.None, "AdminPillar.Settings.Group.AlgemeenPlatform"),
        };

    public static AdminSettingsPillar PillarFor(string key)
        => ByKey.TryGetValue(key, out var m) ? m.Pillar : AdminSettingsPillar.None;

    public static string UiGroupFor(string key)
        => ByKey.TryGetValue(key, out var m) ? m.UiGroupKey : "AdminPillar.Settings.Group.AlgemeenPlatform";

    public static IReadOnlyList<PlatformSettingDescriptor> EntriesForPillar(AdminSettingsPillar pillar)
        => PlatformSettingsCatalog.Entries.Where(e => PillarFor(e.Key) == pillar).ToList();

    public static string PillarLabelKey(AdminSettingsPillar pillar)
        => pillar switch
        {
            AdminSettingsPillar.Scholen => "AdminPillar.Scholen",
            AdminSettingsPillar.Onboarding => "AdminPillar.Onboarding",
            AdminSettingsPillar.Vacatures => "AdminPillar.Vacatures",
            _ => "AdminPillar.Algemeen"
        };
}
