using System.Text.Json;
using System.Text.Json.Serialization;
using Jobsy.Core.Contracts;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Jobsy.Web.Models;
using Jobsy.Web.Services;

namespace Jobsy.Tests;

/// <summary>Fake API payloads for illustrated / stijl-A Playwright captures (Delft / Zaandam demo content).</summary>
public static class IllustratedPagesApiStub
{
    public static readonly Guid SampleVacancyId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    /// <summary>Stub JSON for Kok zonder eigen foto (beroepsfoto-evidence captures).</summary>
    public static bool BeroepenPhotoEvidence { get; set; }
    public static readonly Guid PhotoVacancyId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid SampleCompanyId = Guid.Parse("a1000000-0000-0000-0000-000000000001");
    public static readonly Guid SampleApplicationId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid SampleEmployerApplicationId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    /// <summary>When set, returned as mock-interview coach reply (screenshot tests).</summary>
    public static string? MockInterviewReplyOverride { get; set; }

    /// <summary>When true, /me/onboarding returns step 1 in progress (compact header preview captures).</summary>
    public static bool OnboardingWizardStep1Capture { get; set; }

    /// <summary>When true, /me/onboarding returns step 7 with test consent (mini-tests compact header captures).</summary>
    public static bool OnboardingWizardTestsStepCapture { get; set; }

    /// <summary>When true, kompas payloads use a minimal paspoort profile (many empty fields).</summary>
    public static bool PassportMinimalProfileCapture { get; set; }

    /// <summary>When true (via <c>JOBSY_PR1488_CAPTURE=1</c>), stub CV-like paspoort profile for evidence screenshots.</summary>
    public static bool Pr1488PaspoortCapture =>
        string.Equals(Environment.GetEnvironmentVariable("JOBSY_PR1488_CAPTURE"), "1", StringComparison.Ordinal);

    public static bool Pr1488GeboortedatumCapture =>
        string.Equals(Environment.GetEnvironmentVariable("JOBSY_PR1488_CAPTURE_DOB"), "1", StringComparison.Ordinal);

    internal static readonly DateOnly StubAdultDateOfBirth = new(1998, 4, 12);

    private const string StubAdultDateOfBirthJson = """
        "dateOfBirth": "1998-04-12",
        "hasDateOfBirth": true,
        """;

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string BuildJson(string path, bool emptyAppsAndLikes = false, bool minimalPassportProfile = false)
    {
        if (path.Contains("/kompas/dna", StringComparison.OrdinalIgnoreCase))
        {
            var k = Pr1488PaspoortCapture
                ? BuildPr1488Kompas()
                : minimalPassportProfile || PassportMinimalProfileCapture
                ? BuildMinimalKompas()
#if ILLUSTRATED_CAPTURE_HOST
                : BuildMinimalKompas();
#else
                : PassportDeepOnboardingScreenshotTests.BuildKompas(completed: true);
#endif
            return Serialize(new CandidateDnaSummary
            {
                WhoAmI = k.WhoAmI,
                ProfileCompletenessPercent = k.ProfileCompletenessPercent,
                Competencies = new CandidateDnaCompetencySummary
                {
                    Status = "Completed",
                    AnsweredCount = 25,
                    QuestionCount = 25,
                    Scores = k.Competencies?.Scores,
                    DeepCompleted = true
                },
                CareerInterests = new CandidateDnaCareerSummary
                {
                    Status = "Completed",
                    AnsweredCount = 25,
                    QuestionCount = 25,
                    Scores = k.CareerInterests?.Scores,
                    DeepCompleted = true
                },
                Culture = new CandidateDnaCultureSummary
                {
                    Status = "Completed",
                    AnsweredCount = 18,
                    QuestionCount = 18,
                    DeepCompleted = true
                },
                Values = new CandidateDnaValuesSummary
                {
                    Status = "Completed",
                    AnsweredCount = 25,
                    QuestionCount = 25,
                    DeepCompleted = true
                }
            });
        }

        if (path.Contains("/kompas", StringComparison.OrdinalIgnoreCase))
        {
            if (Pr1488PaspoortCapture)
            {
                return Serialize(BuildPr1488Kompas());
            }

            if (minimalPassportProfile || PassportMinimalProfileCapture)
            {
                return Serialize(BuildMinimalKompas());
            }

#if ILLUSTRATED_CAPTURE_HOST
            var kompas = BuildMinimalKompas();
#else
            var kompas = PassportDeepOnboardingScreenshotTests.BuildKompas(completed: true);
#endif
            kompas.Profile!.FullName = "Sanne de Vries";
            kompas.Profile.FirstName = "Sanne";
            kompas.Profile.Role = "Candidate";
            if (kompas.WhoAmI is not null)
            {
                kompas.WhoAmI.Story =
                    "Sanne pakt taken concreet op en houdt het overzicht, ook als het druk wordt.";
            }

            return Serialize(kompas);
        }

        if (path.Contains("/site/status", StringComparison.OrdinalIgnoreCase))
        {
            return """{"maintenance":false,"expectedEndUtc":null}""";
        }

        if (path.Contains("/me/email-preferences", StringComparison.OrdinalIgnoreCase))
        {
            return """{"reminderEmailsEnabled":true,"optional":[{"key":"PushBom","enabled":true},{"key":"VacancyEngagementReminder","enabled":true}]}""";
        }

        if (path.Contains("/me/reminder-whatsapp", StringComparison.OrdinalIgnoreCase))
        {
            return """{"available":true,"optedIn":false,"phone":null}""";
        }

        if (path.Contains("/me/onboarding", StringComparison.OrdinalIgnoreCase)
            && !path.Contains("nearby", StringComparison.OrdinalIgnoreCase)
            && !path.Contains("discovery", StringComparison.OrdinalIgnoreCase))
        {
            if (OnboardingWizardStep1Capture)
            {
                return """
                    {
                      "currentStep": 1,
                      "startedAtUtc": "2026-01-15T08:00:00Z",
                      "completedAtUtc": null,
                      "isComplete": false,
                      "shouldShow": true,
                      "wizardVersion": 3,
                      "finishReached": false,
                      "steps": [{"step": 2, "completedAtUtc": null}]
                    }
                    """;
            }

            if (OnboardingWizardTestsStepCapture)
            {
                return """
                    {
                      "currentStep": 7,
                      "startedAtUtc": "2026-01-15T08:00:00Z",
                      "completedAtUtc": null,
                      "isComplete": false,
                      "shouldShow": true,
                      "wizardVersion": 3,
                      "finishReached": false,
                      "steps": []
                    }
                    """;
            }

            return """
                {
                  "currentStep": 10,
                  "startedAtUtc": "2026-01-15T08:00:00Z",
                  "completedAtUtc": "2026-10-01T12:00:00Z",
                  "isComplete": true,
                  "shouldShow": false,
                  "wizardVersion": 2,
                  "finishReached": true,
                  "steps": []
                }
                """;
        }

        if (path.Contains("/me/career-path/archived", StringComparison.OrdinalIgnoreCase))
        {
            return "[]";
        }

        if (path.Contains("/me/career-path/dream-options", StringComparison.OrdinalIgnoreCase))
        {
            return """
                {
                  "suggestions": [
                    { "catalogKey": "dierenarts", "title": "Dierenarts", "description": "Illustrated capture" }
                  ],
                  "results": []
                }
                """;
        }

        if (path.Contains("/me/career-path", StringComparison.OrdinalIgnoreCase))
        {
            return Serialize(SampleCareerPlan());
        }

        if (path.Contains("/me/career-interests", StringComparison.OrdinalIgnoreCase))
        {
            return """
                {
                  "status": "Completed",
                  "answeredCount": 25,
                  "questionCount": 25,
                  "completedAtUtc": "2026-09-01T10:00:00Z"
                }
                """;
        }

        if (path.Contains("/me/applications/", StringComparison.OrdinalIgnoreCase)
            && path.Contains("/after-match", StringComparison.OrdinalIgnoreCase))
        {
            return Serialize(BuildNotNowAfterMatchThread());
        }

        if (path.Contains("/me/applications", StringComparison.OrdinalIgnoreCase))
        {
            return emptyAppsAndLikes ? "[]" : Serialize(CandidateApplications());
        }

        if (path.Contains("/applications", StringComparison.OrdinalIgnoreCase)
            && !path.Contains("/by-vacancy", StringComparison.OrdinalIgnoreCase))
        {
            return Serialize(EmployerApplications());
        }

        if (path.Contains("/likes", StringComparison.OrdinalIgnoreCase)
            || path.Contains("/engagement/likes", StringComparison.OrdinalIgnoreCase))
        {
            return emptyAppsAndLikes ? "[]" : SampleLikeJson();
        }

        if (path.Contains("/engagement/shares", StringComparison.OrdinalIgnoreCase))
        {
            return "[]";
        }

        if (path.Contains("/company-map-initiative/pins", StringComparison.OrdinalIgnoreCase)
            || path.Contains("/bedrijvenkaart-client/pins", StringComparison.OrdinalIgnoreCase))
        {
            return SampleCompanyMapPinsJson(path);
        }

        if (path.Contains("/companies/mine", StringComparison.OrdinalIgnoreCase))
        {
            return $$"""
                [
                  {
                    "id": "{{SampleCompanyId}}",
                    "name": "Care & Co",
                    "address": "Westland",
                    "kvkNumber": "12345678",
                    "verificationStatus": "Verified",
                    "tokenBalance": 42,
                    "activeVacancies": 2,
                    "latitude": 51.9935,
                    "longitude": 4.2300
                  }
                ]
                """;
        }

        if (path.Contains("/vacancies/manage", StringComparison.OrdinalIgnoreCase))
        {
            return $$"""
                [
                  {
                    "id": "{{SampleVacancyId}}",
                    "title": "Medewerker dierenpension",
                    "companyId": "{{SampleCompanyId}}",
                    "companyName": "De Kooger Dierenopvang",
                    "companyAddress": "Zaandam",
                    "status": "Active",
                    "hourlyWage": 13.9,
                    "wageVisible": true
                  }
                ]
                """;
        }

        if (path.Contains("/regions", StringComparison.OrdinalIgnoreCase))
        {
            return "[]";
        }

        if (path.Contains("/travel", StringComparison.OrdinalIgnoreCase))
        {
            return """{"travelMinutes":9,"distanceKm":2.4}""";
        }

        if (path.Contains("/vacancy-categories/field-catalog", StringComparison.OrdinalIgnoreCase))
        {
            return "[]";
        }

        if (path.Contains("/vacancy-categories", StringComparison.OrdinalIgnoreCase))
        {
            return Serialize(SampleVacancyCategories());
        }

        if (path.Contains("/exclusivity-settings", StringComparison.OrdinalIgnoreCase))
        {
            return Serialize(SampleExclusivitySettings());
        }

        if (path.Contains("/masterdata", StringComparison.OrdinalIgnoreCase))
        {
            return "[]";
        }

        if (path.Contains("/tokens/balance", StringComparison.OrdinalIgnoreCase))
        {
            return $$"""[{"companyId":"{{SampleCompanyId}}","balance":42}]""";
        }

        if (path.Contains("/salary-tables", StringComparison.OrdinalIgnoreCase))
        {
            return Serialize(SampleSalaryTables());
        }

        if (path.Contains("/profile-extras", StringComparison.OrdinalIgnoreCase))
        {
            return """{"workTypeLabels":[],"cultureSliders":{},"valueCardIds":[]}""";
        }

        if (path.Contains("/categories", StringComparison.OrdinalIgnoreCase))
        {
            return "[]";
        }

        if (path.Contains("/me/profile", StringComparison.OrdinalIgnoreCase))
        {
            if (Pr1488PaspoortCapture || Pr1488GeboortedatumCapture)
            {
                return Pr1488ProfileJson(Pr1488GeboortedatumCapture && !Pr1488PaspoortCapture);
            }

            if (emptyAppsAndLikes)
            {
                return """
                    {
                      "fullName": "Onboarding E2E",
                      "firstName": "Onboarding",
                      "lastName": "E2E",
                      "role": "Candidate",
                    """ + StubAdultDateOfBirthJson + """
                      "openForWork": true,
                      "preferences": {}
                    }
                    """;
            }

            var testConsentLine = OnboardingWizardTestsStepCapture
                ? "\n                  \"testAiConsentAt\": \"2026-10-01T12:00:00Z\","
                : string.Empty;
            return $$"""
                {
                  "fullName": "Sam de Wit",
                  "firstName": "Sam",
                  "lastName": "de Wit",{{testConsentLine}}
                  "role": "Candidate",
                  {{StubAdultDateOfBirthJson}}
                  "openForWork": true,
                  "homeLatitude": 51.9935,
                  "homeLongitude": 4.2085,
                  "preferences": {
                    "homeAddress": "Kasweg 12, 2671 AB Naaldwijk",
                    "maxTravelMinutes": 20,
                    "preferredTransport": "Fiets",
                    "workRegion": null,
                    "aboutMe": "Ik werk graag in teamverband en houd van duidelijke afspraken."
                  }
                }
                """;
        }

        if (path.Contains("/me/who-am-i", StringComparison.OrdinalIgnoreCase))
        {
            return """
                {
                  "story": "Sanne pakt taken concreet op en houdt het overzicht.",
                  "status": "Ready",
                  "cultureCompleted": true
                }
                """;
        }

        if (path.Contains("/me/values", StringComparison.OrdinalIgnoreCase))
        {
            return """{"status":"Completed","answeredCount":25,"questionCount":25}""";
        }

        if (path.Contains("/public/companies/", StringComparison.OrdinalIgnoreCase))
        {
            return SamplePublicCompanyApiJson(path);
        }

        if (path.Contains("vacanc", StringComparison.OrdinalIgnoreCase))
        {
            if (path.Contains(PhotoVacancyId.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return PhotoVacancyJson();
            }

            if (path.Contains(SampleVacancyId.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return SampleVacancyJson();
            }

            if (path.Contains("/similar", StringComparison.OrdinalIgnoreCase))
            {
                return "[]";
            }

            if (path.Contains("/culture-fit", StringComparison.OrdinalIgnoreCase))
            {
                return """{"status":"Ready","fitPercent":78,"fitBand":"Good"}""";
            }

            return IllustratedPagesVacancyStub.JsonForPath(path);
        }

        if (path.Contains("/employer/onboarding", StringComparison.OrdinalIgnoreCase))
        {
            return """{"completed":true,"dismissedSuggestions":[]}""";
        }

        if (path.Contains("/mock-interview", StringComparison.OrdinalIgnoreCase))
        {
            var reply = MockInterviewReplyOverride
                        ?? "Vraag: Vertel kort waarom je solliciteert als medewerker dierenpension bij De Kooger Dierenopvang. Wat spreekt je aan in de vacature?";
            return $$"""
                {
                  "reply": {{JsonSerializer.Serialize(reply, Json)}},
                  "usedAi": false,
                  "disclaimer": ""
                }
                """;
        }

        if (path.Contains("/me/reference-verification/verified-competences", StringComparison.OrdinalIgnoreCase))
        {
            return """
                [
                  {
                    "code": "plan",
                    "label": "Plannen en organiseren",
                    "recognitionLine": "Bevestigd door referent",
                    "completedAtUtc": "2026-09-01T10:00:00Z"
                  }
                ]
                """;
        }

        if (path.Contains("/me/uwv", StringComparison.OrdinalIgnoreCase))
        {
            if (path.Contains("adviseur-share", StringComparison.OrdinalIgnoreCase))
            {
                return """{"token":"uwv-share-demo-token","expiresAtUtc":"2026-12-31T00:00:00Z"}""";
            }

            return """
                {
                  "ondernemerOutcomeKey": "explore",
                  "drijfverenDriverKeys": ["security", "connection", "growth"]
                }
                """;
        }

        return "{}";
    }

    public static bool ShouldStubVacancyCatalog(string path)
    {
        if (!path.StartsWith("/api/vacancies", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (path.Contains(SampleVacancyId.ToString(), StringComparison.OrdinalIgnoreCase)
            || path.Contains(PhotoVacancyId.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return path.Contains("/discover", StringComparison.OrdinalIgnoreCase)
               || path.Contains("/pins", StringComparison.OrdinalIgnoreCase)
               || path.Contains("/map-view", StringComparison.OrdinalIgnoreCase)
               || path.Contains("/cards", StringComparison.OrdinalIgnoreCase)
               || path.Contains("/banenkaart-catalog", StringComparison.OrdinalIgnoreCase)
               || path.Contains("/map-popup-photo", StringComparison.OrdinalIgnoreCase);
    }

    private static CareerPathPlanApiModel SampleCareerPlan()
        => new()
        {
            DreamTitle = "Dierenarts",
            DreamFitBand = "Good",
            MatchPercent = 72,
            MatchSummary = "Je bouwt stappen richting dierenarts met praktijk en opleiding.",
            GoalReached = false,
            Steps =
            [
                new CareerPathStepApiModel
                {
                    Id = "s1",
                    Order = 1,
                    Title = "Dierenoppas in de buurt",
                    Status = "Completed",
                    StepFitBand = "Good",
                    CourseStatuses = [new CareerPathCourseApiModel { Name = "EHBO dieren", OnProfile = true }]
                },
                new CareerPathStepApiModel
                {
                    Id = "s2",
                    Order = 2,
                    Title = "Mbo 4 paraveterinair",
                    Status = "Active",
                    StepFitBand = "Fair",
                    SkillsGap = ["Stage in dierenkliniek"],
                    CourseStatuses =
                    [
                        new CareerPathCourseApiModel { Name = "Dierengedrag basis", OnProfile = true },
                        new CareerPathCourseApiModel { Name = "Anatomie intro", OnProfile = false }
                    ],
                    ActionKinds = ["Vacancies"],
                    ActionHref = "/banenkaart",
                    ActionLabel = "Zoek banen"
                },
                new CareerPathStepApiModel
                {
                    Id = "s3",
                    Order = 3,
                    Title = "Dierenarts studie",
                    Status = "Open",
                    StepFitBand = "",
                    SkillsGap = ["Wiskunde B", "Biologie VWO"]
                }
            ]
        };

    private static string SampleVacancyJson(bool withPhoto = false)
    {
        if (BeroepenPhotoEvidence && !withPhoto)
        {
            return KokEvidenceVacancyJson();
        }

        const string descriptionSections =
            "<h2>Wat ga je doen?</h2><p>Je helpt met voeren, schoonmaken en aandacht voor de dieren.</p>" +
            "<h2>Wat vragen we?</h2><p>Je bent zorgvuldig en vindt het fijn om met dieren te werken.</p>" +
            "<h2>Wat bieden we?</h2><p>Een warm team, vaste uren en begeleiding.</p>";
        var image = withPhoto ? "\"/images/candidate-illustrated/finale-hero.jpg\"" : "null";
        return $$"""
            {
              "id": "{{SampleVacancyId}}",
              "title": "Medewerker dierenpension",
              "companyName": "De Kooger Dierenopvang",
              "companyAddress": "Kooger Dorpsweg 12, Koog aan de Zaan",
              "status": "Active",
              "openForWorkRequired": false,
              "fitPercent": 81,
              "fitBand": "Strong",
              "fitGate": "Open",
              "fitDimensions": { "culture": 84, "values": null, "competencies": 76, "interests": 90 },
              "fitWhyKinds": ["culture", "interest", "competency"],
              "wageVisible": true,
              "hourlyWage": 13.9,
              "minHoursPerWeek": 16,
              "maxHoursPerWeek": 24,
              "flexibleTimes": false,
              "latitude": 52.44,
              "longitude": 4.83,
              "workTypes": ["PartTime"],
              "startDate": "2026-01-01",
              "endDate": "2026-12-31",
              "kind": "Job",
              "imageUrl": {{image}},
              "companyLogoUrl": null,
              "travelMinutes": 9,
              "matchGaps": ["Werken in het weekend"],
              "description": "{{descriptionSections}}"
            }
            """;
    }

    private static string KokEvidenceVacancyJson()
    {
        const string descriptionSections =
            "<h2>Wat ga je doen?</h2><p>Je bereidt gerechten en werkt mee in een drukke keuken.</p>" +
            "<h2>Wat vragen we?</h2><p>Je houdt van koken en werkt netjes en veilig.</p>" +
            "<h2>Wat bieden we?</h2><p>Een gezellig team en vaste roosters.</p>";
        return $$"""
            {
              "id": "{{SampleVacancyId}}",
              "title": "Kok",
              "companyName": "Brasserie Westland",
              "companyAddress": "Kasweg 12, Naaldwijk",
              "status": "Active",
              "openForWorkRequired": false,
              "wageVisible": true,
              "hourlyWage": 16.5,
              "minHoursPerWeek": 24,
              "maxHoursPerWeek": 38,
              "flexibleTimes": false,
              "latitude": 51.9944,
              "longitude": 4.2097,
              "workTypes": ["Horeca"],
              "startDate": "2026-01-01",
              "endDate": "2026-12-31",
              "kind": "Job",
              "imageUrl": null,
              "companyLogoUrl": null,
              "travelMinutes": 12,
              "categoryFields": { "occupationEscoId": "90f75f67-495d-49fa-ab57-2f320e251d7e" },
              "description": "{{descriptionSections}}"
            }
            """;
    }

    private static string PhotoVacancyJson() => SampleVacancyJson(withPhoto: true);

    private static List<ApplicationItem> CandidateApplications()
        =>
        [
            new ApplicationItem
            {
                Id = SampleApplicationId,
                VacancyId = SampleVacancyId,
                VacancyTitle = "Medewerker dierenpension",
                CompanyName = "De Kooger Dierenopvang",
                LocationLabel = "Zaandam",
                Status = "EmployerContacting",
                CreatedAt = new DateTime(2026, 10, 2, 10, 0, 0, DateTimeKind.Utc),
                PictureUrl = "/images/candidate-illustrated/finale-hero.jpg",
                PictureKind = "Illustrated",
                Timeline =
                [
                    new ApplicationTimelineStepItem
                    {
                        Key = "Sent", LabelKey = "Kb.Timeline.Sent", State = "Done",
                        OccurredAtUtc = new DateTime(2026, 10, 2, 10, 0, 0, DateTimeKind.Utc)
                    },
                    new ApplicationTimelineStepItem
                    {
                        Key = "Seen", LabelKey = "Kb.Timeline.Seen", State = "Done",
                        OccurredAtUtc = new DateTime(2026, 10, 4, 10, 0, 0, DateTimeKind.Utc)
                    },
                    new ApplicationTimelineStepItem
                    {
                        Key = "Interview", LabelKey = "Kb.Timeline.Interview", State = "Current",
                        OccurredAtUtc = new DateTime(2026, 10, 9, 10, 0, 0, DateTimeKind.Utc)
                    },
                    new ApplicationTimelineStepItem
                    {
                        Key = "Outcome", LabelKey = "Kb.Timeline.Outcome", State = "Pending"
                    }
                ],
                NextStepKey = "Kb.Next.Practice"
            },
            new ApplicationItem
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                VacancyId = Guid.Parse("b1000001-0000-0000-0000-000000000001"),
                VacancyTitle = "Zorgmedewerker weekend",
                CompanyName = "Care & Co",
                LocationLabel = "Delft",
                Status = "Pending",
                CreatedAt = new DateTime(2026, 9, 20, 8, 0, 0, DateTimeKind.Utc),
                PictureUrl = "/images/vacancies/zorg.webp",
                PictureKind = "Photo",
                Timeline =
                [
                    new ApplicationTimelineStepItem
                    {
                        Key = "Sent", LabelKey = "Kb.Timeline.Sent", State = "Done",
                        OccurredAtUtc = new DateTime(2026, 9, 20, 8, 0, 0, DateTimeKind.Utc)
                    },
                    new ApplicationTimelineStepItem
                    {
                        Key = "Seen", LabelKey = "Kb.Timeline.Seen", State = "Current"
                    }
                ],
                NextStepKey = "Kb.Next.Wait"
            }
        ];

    private static List<EmployerApplicationItem> EmployerApplications()
        =>
        [
            new EmployerApplicationItem
            {
                Id = SampleEmployerApplicationId,
                VacancyId = SampleVacancyId,
                VacancyTitle = "Medewerker dierenpension",
                CompanyName = "De Kooger Dierenopvang",
                PreferredTransport = "Fiets",
                EstimatedTravelMinutes = 12,
                CreatedAt = new DateTime(2026, 10, 8, 9, 30, 0, DateTimeKind.Utc),
                Status = "Pending",
                CandidateCity = "Zaandam",
                DistanceKm = 3.2,
                PreferencesSummary = "16–24 uur · doordeweeks",
                CandidateName = "Sanne de Vries",
                Motivation = "Ik werk graag met dieren en zoek een vaste bijbaan.",
                CvPdfAvailable = true
            },
            new EmployerApplicationItem
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                VacancyId = SampleVacancyId,
                VacancyTitle = "Medewerker dierenpension",
                CompanyName = "De Kooger Dierenopvang",
                PreferredTransport = "OV",
                EstimatedTravelMinutes = 22,
                CreatedAt = new DateTime(2026, 10, 5, 14, 0, 0, DateTimeKind.Utc),
                Status = "EmployerContacting",
                RespondedAt = new DateTime(2026, 10, 6, 11, 0, 0, DateTimeKind.Utc),
                CandidateCity = "Amsterdam",
                DistanceKm = 14.1,
                CandidateName = "Jamal Bakker",
                PiiRevealed = true,
                CandidateEmail = "jamal@example.test",
                CvPdfAvailable = false
            },
            new EmployerApplicationItem
            {
                Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                VacancyId = SampleVacancyId,
                VacancyTitle = "Medewerker dierenpension",
                CompanyName = "De Kooger Dierenopvang",
                PreferredTransport = "Fiets",
                EstimatedTravelMinutes = 8,
                CreatedAt = new DateTime(2026, 9, 28, 16, 45, 0, DateTimeKind.Utc),
                Status = "Interview",
                CandidateCity = "Koog aan de Zaan",
                CandidateName = "Lotte Jansen",
                PiiRevealed = true
            }
        ];

    private static List<VacancyCategoryItem> SampleVacancyCategories()
        =>
        [
            new VacancyCategoryItem
            {
                Id = Guid.Parse("c1000000-0000-0000-0000-000000000001"),
                Slug = "zorg",
                Name = "Zorg & welzijn",
                ColorHex = "#3366cc",
                PublishCostTokens = 1,
                SortOrder = 1
            }
        ];

    private static List<ExclusivitySettingItem> SampleExclusivitySettings()
        =>
        [
            new ExclusivitySettingItem
            {
                Id = Guid.Parse("e1000000-0000-0000-0000-000000000001"),
                Name = "Standaard",
                IsOpenOption = true,
                SortOrder = 1
            }
        ];

    private static List<SalaryTableItem> SampleSalaryTables()
        =>
        [
            new SalaryTableItem
            {
                Id = Guid.Parse("s1000000-0000-0000-0000-000000000001"),
                Name = "CAO Retail 2026",
                CompanyId = SampleCompanyId,
                IsActive = true
            }
        ];

    private static string SampleLikeJson()
        => $$"""
            [{
              "vacancyId": "{{SampleVacancyId}}",
              "vacancyTitle": "Medewerker dierenpension",
              "companyName": "De Kooger Dierenopvang",
              "locationLabel": "Zaandam",
              "fitPercent": 81,
              "fitBand": "Strong",
              "createdAt": "2026-10-10T10:00:00Z",
              "savedStateKind": "Open",
              "imageUrl": null,
              "companyLogoUrl": null
            }]
            """;

    private static string Pr1488ProfileJson(bool geboortedatumOnly)
    {
        var dobBlock = geboortedatumOnly
            ? """
              "dateOfBirth": null,
              "hasDateOfBirth": false,
              """
            : StubAdultDateOfBirthJson;
        var extraRootBlock = geboortedatumOnly
            ? ""
            : """
              ,
              "testAiConsentAt": "2026-10-01T12:00:00Z",
              "uploadedCv": {
                "fileName": "ReportLabDeLindeCv.pdf",
                "contentType": "application/pdf",
                "sizeBytes": 1737,
                "uploadedAtUtc": "2026-11-19T10:00:00Z",
                "extractedAtUtc": "2026-11-19T10:01:00Z",
                "filledFields": [],
                "pendingProposalFields": ["werkervaring", "opleiding", "certificaten", "rijbewijs"],
                "confirmedFields": [],
                "suggestedProfile": {
                  "employers": [
                    { "employerName": "Huisartsenpraktijk De Linde", "role": "Verpleegkundige", "startMonth": "2019-01", "endMonth": "2024-12" },
                    { "employerName": "Dierenasiel Scheveningen", "role": "Vrijwilliger", "startMonth": "2022-01", "endMonth": null }
                  ],
                  "educations": ["MBO Verpleegkunde niveau 4"],
                  "educationSchool": "ROC Mondriaan",
                  "drivingLicenses": ["B"],
                  "certificates": [
                    { "name": "BHV", "year": 2023 },
                    { "name": "VCA-basis", "year": 2022 }
                  ]
                }
              }
              """;
        var employersBlock = geboortedatumOnly
            ? "{}"
            : """
              {
                "homeAddress": "Kasweg 12, 2671 AB Naaldwijk",
                "maxTravelMinutes": 25,
                "preferredTransport": "OV",
                "aboutMe": "Verpleegkundige met ervaring in de eerste lijn.",
                "employers": [
                  {
                    "employerName": "Huisartsenpraktijk De Linde",
                    "role": "Verpleegkundige",
                    "startMonth": "2019-01",
                    "endMonth": "2024-12",
                    "isCurrent": false,
                    "showsAsCurrent": false
                  },
                  {
                    "employerName": "Dierenasiel Scheveningen",
                    "role": "Vrijwilliger",
                    "startMonth": "2022-01",
                    "endMonth": null,
                    "isCurrent": false,
                    "showsAsCurrent": false
                  }
                ],
                "educations": ["MBO Verpleegkunde niveau 4"],
                "educationSchool": "ROC Mondriaan",
                "drivingLicenses": ["B"],
                "certificates": [
                  { "name": "BHV", "year": 2023 },
                  { "name": "VCA-basis", "year": 2022 }
                ]
              }
              """;
        return $$"""
            {
              "fullName": "Sanne de Vries",
              "firstName": "Sanne",
              "lastName": "de Vries",
              "role": "Candidate",
              {{dobBlock}}
              "openForWork": true,
              "emailVerified": true,
              "phoneVerified": true,
              "preferences": {{employersBlock}}{{extraRootBlock}}
            }
            """;
    }

    private static CandidateKompasState BuildPr1488Kompas()
    {
        var kompas = PassportDeepOnboardingScreenshotTests.BuildKompas(completed: true);
        kompas.Profile!.FullName = "Sanne de Vries";
        kompas.Profile.FirstName = "Sanne";
        kompas.Profile.LastName = "de Vries";
        kompas.Profile.Role = "Candidate";
        kompas.Profile.DateOfBirth = StubAdultDateOfBirth;
        kompas.Profile.HasDateOfBirth = true;
        kompas.Profile.OpenForWork = true;
        kompas.Profile.EmailVerified = true;
        kompas.Profile.PhoneVerified = true;
        kompas.Profile.TestAiConsentAt = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
        kompas.Profile.Preferences = new CandidatePreferences
        {
            HomeAddress = "Kasweg 12, 2671 AB Naaldwijk",
            MaxTravelMinutes = 25,
            PreferredTransport = "OV",
            AboutMe = "Verpleegkundige met ervaring in de eerste lijn.",
            Employers =
            [
                new CandidateEmployerHistory
                {
                    EmployerName = "Huisartsenpraktijk De Linde",
                    Role = "Verpleegkundige",
                    StartMonth = "2019-01",
                    EndMonth = "2024-12",
                    IsCurrent = false
                },
                new CandidateEmployerHistory
                {
                    EmployerName = "Dierenasiel Scheveningen",
                    Role = "Vrijwilliger",
                    StartMonth = "2022-01",
                    EndMonth = null,
                    IsCurrent = false
                }
            ],
            Educations = ["MBO Verpleegkunde niveau 4"],
            DrivingLicenses = ["B"],
            Certificates =
            [
                new CandidateCertificate { Name = "BHV", Year = 2023 },
                new CandidateCertificate { Name = "VCA-basis", Year = 2022 }
            ]
        };
        kompas.Profile.UploadedCv = new CandidateUploadedCvInfo
        {
            FileName = "ReportLabDeLindeCv.pdf",
            ContentType = "application/pdf",
            SizeBytes = 1737,
            UploadedAtUtc = new DateTime(2026, 11, 19, 10, 0, 0, DateTimeKind.Utc),
            ExtractedAtUtc = new DateTime(2026, 11, 19, 10, 1, 0, DateTimeKind.Utc),
            PendingProposalFields = ["werkervaring", "opleiding", "certificaten", "rijbewijs"],
            SuggestedProfile = new CvExtractedProfile(
                Educations: ["MBO Verpleegkunde niveau 4"],
                EducationSchool: "ROC Mondriaan",
                DrivingLicenses: ["B"],
                Employers:
                [
                    new CandidateEmployerHistoryDto(
                        "Huisartsenpraktijk De Linde",
                        Role: "Verpleegkundige",
                        StartMonth: "2019-01",
                        EndMonth: "2024-12"),
                    new CandidateEmployerHistoryDto(
                        "Dierenasiel Scheveningen",
                        Role: "Vrijwilliger",
                        StartMonth: "2022-01",
                        EndMonth: null)
                ],
                Certificates:
                [
                    new CandidateCertificateDto("BHV", 2023),
                    new CandidateCertificateDto("VCA-basis", 2022)
                ])
        };
        if (kompas.WhoAmI is not null)
        {
            kompas.WhoAmI.Story =
                "Sanne pakt taken concreet op en houdt het overzicht, ook als het druk wordt.";
        }

        return kompas;
    }

    private static CandidateKompasState BuildMinimalKompas()
    {
#if ILLUSTRATED_CAPTURE_HOST
        return new CandidateKompasState
        {
            ProfileCompletenessPercent = 8,
            Profile = new MeProfile
            {
                FullName = "Sanne de Vries",
                FirstName = "Sanne",
                Role = "Candidate",
                DateOfBirth = StubAdultDateOfBirth,
                HasDateOfBirth = true,
                Preferences = new CandidatePreferences()
            },
            WhoAmI = null
        };
#else
        var kompas = PassportDeepOnboardingScreenshotTests.BuildKompas(completed: false);
        kompas.ProfileCompletenessPercent = 8;
        kompas.Profile!.FullName = "Sanne de Vries";
        kompas.Profile.FirstName = "Sanne";
        kompas.Profile.Role = "Candidate";
        kompas.Profile.DateOfBirth = StubAdultDateOfBirth;
        kompas.Profile.HasDateOfBirth = true;
        kompas.Profile.Preferences = new CandidatePreferences();
        kompas.WhoAmI = null;
        return kompas;
#endif
    }

    private static string SamplePublicCompanyApiJson(string path)
    {
        if (path.Contains("/engagement", StringComparison.OrdinalIgnoreCase))
        {
            return "[]";
        }

        if (path.Contains("/vacancies", StringComparison.OrdinalIgnoreCase))
        {
            if (BeroepenPhotoEvidence)
            {
                return $$"""
                    [
                      {
                        "id": "{{SampleVacancyId}}",
                        "title": "Kok",
                        "companyName": "Brasserie Westland",
                        "companyId": "{{SampleCompanyId}}",
                        "companyAddress": "Kasweg 12, Naaldwijk",
                        "kvkNumber": "71001001",
                        "vestigingsnummer": "0001",
                        "workTypes": ["Horeca"],
                        "categoryName": "Horeca",
                        "latitude": 51.9944,
                        "longitude": 4.2097,
                        "kind": "Job",
                        "imageUrl": null,
                        "escoId": "90f75f67-495d-49fa-ab57-2f320e251d7e"
                      }
                    ]
                    """;
            }

            return $$"""
                [
                  {
                    "id": "{{SampleVacancyId}}",
                    "title": "Kasmedewerker",
                    "companyName": "KasWerk Naaldwijk",
                    "companyId": "{{SampleCompanyId}}",
                    "companyAddress": "Dijkweg 12, Naaldwijk",
                    "kvkNumber": "71001001",
                    "vestigingsnummer": "0001",
                    "workTypes": ["Regular"],
                    "categoryName": "Tuinbouw",
                    "latitude": 51.9944,
                    "longitude": 4.2097,
                    "kind": "Regular"
                  }
                ]
                """;
        }

        if (path.Contains("/71001001/0001", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith("/71001001/0001", StringComparison.OrdinalIgnoreCase))
        {
            return """
                {
                  "kvk": "71001001",
                  "kvkNumber": "71001001",
                  "vestigingsnummer": "0001",
                  "name": "KasWerk Naaldwijk",
                  "city": "Naaldwijk",
                  "branches": [
                    {
                      "name": "Naaldwijk",
                      "city": "Naaldwijk",
                      "vestigingsnummer": "0001",
                      "path": "/71001001/0001",
                      "vacancyCount": 1
                    }
                  ]
                }
                """;
        }

        if (path.Contains("/company-map-initiative/public/71001001/profile", StringComparison.OrdinalIgnoreCase))
        {
            return """
                {
                  "openForInitiative": false,
                  "openTeamCount": 0,
                  "rootCompanyId": "a1000000-0000-0000-0000-000000000001",
                  "teams": []
                }
                """;
        }

        return "{}";
    }

    private static string SampleCompanyMapPinsJson(string path)
    {
        var pins = new List<CompanyMapPinDto>
        {
            new(
                Guid.Parse("11111111-1111-1111-1111-111111111101"),
                Guid.Parse("11111111-1111-1111-1111-111111111101"),
                "Bakkerij De Korenaar",
                "Horeca",
                "Naaldwijk",
                51.994,
                4.210,
                true,
                false,
                2,
                1,
                null,
                null,
                "12345678",
                "/12345678"),
            new(
                Guid.Parse("11111111-1111-1111-1111-111111111102"),
                Guid.Parse("11111111-1111-1111-1111-111111111102"),
                "Care & Co",
                "Zorg",
                "De Lier",
                52.005,
                4.225,
                false,
                false,
                0,
                0,
                null,
                null,
                "87654321",
                "/87654321"),
            new(
                Guid.Parse("11111111-1111-1111-1111-111111111103"),
                Guid.Parse("11111111-1111-1111-1111-111111111103"),
                "Utrecht Hub BV",
                "Logistiek",
                "Utrecht",
                52.16,
                5.30,
                false,
                false,
                1,
                0,
                null,
                null,
                "11223344",
                "/11223344"),
            new(
                Guid.Parse("11111111-1111-1111-1111-111111111104"),
                Guid.Parse("11111111-1111-1111-1111-111111111104"),
                "Far Away BV",
                "Logistiek",
                "Groningen",
                53.22,
                6.57,
                false,
                false,
                1,
                0,
                null,
                null,
                "99887766",
                "/99887766"),
        };

        if (TryParsePinsQuery(path, out var lat, out var lng, out var radiusKm))
        {
            pins = pins.Where(p => HaversineKm(lat, lng, p.Latitude, p.Longitude) <= radiusKm).ToList();
        }

        return Serialize(pins);
    }

    private static bool TryParsePinsQuery(string path, out double lat, out double lng, out int radiusKm)
    {
        lat = 0;
        lng = 0;
        radiusKm = 25;
        var qIndex = path.IndexOf('?', StringComparison.Ordinal);
        if (qIndex < 0)
        {
            return false;
        }

        var query = path[(qIndex + 1)..];
        foreach (var part in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = part.Split('=', 2);
            if (kv.Length != 2)
            {
                continue;
            }

            var key = Uri.UnescapeDataString(kv[0]);
            var val = Uri.UnescapeDataString(kv[1]);
            if (key.Equals("lat", StringComparison.OrdinalIgnoreCase)
                && double.TryParse(val, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var parsedLat))
            {
                lat = parsedLat;
            }
            else if (key.Equals("lng", StringComparison.OrdinalIgnoreCase)
                     && double.TryParse(val, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var parsedLng))
            {
                lng = parsedLng;
            }
            else if (key.Equals("radiusKm", StringComparison.OrdinalIgnoreCase)
                     && int.TryParse(val, out var parsedRadius))
            {
                radiusKm = parsedRadius;
            }
        }

        return lat is >= -90 and <= 90 && lng is >= -180 and <= 180;
    }

    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double r = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                + Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180)
                * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return r * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static AfterMatchThreadDto BuildNotNowAfterMatchThread()
    {
        var start = new DateTime(2026, 10, 22, 8, 30, 0, DateTimeKind.Utc);
        return new AfterMatchThreadDto(
            AfterMatchDemoIds.NotNowApp,
            Guid.Parse("77777771-00a5-4000-8000-0000000000a5"),
            InterviewStatus.Done,
            AfterMatchContactShareState.From(InterviewStatus.Done, AfterMatchOutcomeKind.NotNow),
            AfterMatchOutcomeKind.NotNow,
            "Medewerker bakkerij",
            "Bakkerij De Korenaar",
            "9 min fietsen",
            InterviewFormat.OnSite,
            "Loosduinseweg 120, Den Haag",
            "Linda de Wit",
            null,
            start,
            start.AddMinutes(30),
            [],
            [],
            new AfterMatchReminderPreferenceDto(false, true, true),
            [],
            [],
            "Sanne de Vries",
            null,
            start.AddDays(-9),
            "Je was heel zorgvuldig en vriendelijk.");
    }

    private static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Json);
}
