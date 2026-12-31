using System.Globalization;
using System.Text.Json;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Rules;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Jobsy.Infrastructure.Ops;

public static partial class AcceptatieGemeenteZeelandDemoEnsurer
{
    private static readonly string[] Sectors =
    [
        WorkTypeLabels.Zorg, WorkTypeLabels.Horeca, WorkTypeLabels.Logistiek, WorkTypeLabels.Tuinbouw,
        WorkTypeLabels.Winkel, WorkTypeLabels.Bouw, WorkTypeLabels.Productie, WorkTypeLabels.Kantoor, WorkTypeLabels.Schoonmaak,
    ];

    private static readonly int[] SeekerSectorWeights = [30, 22, 16, 9, 19, 8, 12, 14, 5];

    /// <summary>Werkzoekenden per age band: CBS 86271NED Zeeland 2025, ages spread evenly inside each band.</summary>
    private static readonly (int From, int To, int Count)[] AgeBands = [(16, 24, 98), (25, 44, 73), (45, 74, 79)];

    internal sealed record DemoSeeker(
        Guid Id,
        int Index,
        Kern Kern,
        string Name,
        string Email,
        DateOnly DateOfBirth,
        int Age,
        GeoPoint Home,
        string Transport,
        IReadOnlyList<string> Roles,
        DateTime? ReadyAtUtc,
        DateTime StartedAtUtc);

    internal static IReadOnlyList<int> SeekerAges()
    {
        var ages = new List<int>();
        foreach (var (from, to, count) in AgeBands)
        {
            var span = to - from + 1;
            for (var k = 0; k < count; k++)
            {
                ages.Add(from + (k * span / count));
            }
        }

        return ages
            .Select((age, k) => (age, order: Spread(k, 503, 1_000_000)))
            .OrderBy(x => x.order)
            .Select(x => x.age)
            .ToList();
    }

    private static async Task<List<DemoSeeker>> SeedSeekersAsync(JobsyDbContext db, IServiceProvider? services, DateTime now, CancellationToken ct)
    {
        var testsV2 = services?.GetService<IFeatureFlags>() is { } flags
                      && await flags.IsEnabledAsync(PlatformFeature.TestsV2, ct);
        var version = AssessmentTestVersions.ForNew(testsV2);
        var ages = SeekerAges();
        var ids = Enumerable.Range(0, ages.Count).Select(i => Id("seeker:" + i.ToString(CultureInfo.InvariantCulture))).ToList();
        var existing = await db.Users.IgnoreQueryFilters().Where(u => ids.Contains(u.Id)).ToDictionaryAsync(u => u.Id, ct);

        var result = new List<DemoSeeker>();
        var i = 0;
        foreach (var kern in Kernen)
        {
            for (var n = 0; n < kern.Seekers; n++, i++)
            {
                result.Add(SeedSeeker(db, existing, ids[i], kern, i, ages[i], version, now));
            }
        }

        foreach (var stale in await db.Users.IgnoreQueryFilters()
                     .Where(u => u.DemoMunicipalityId == MunicipalityId && !ids.Contains(u.Id))
                     .ToListAsync(ct))
        {
            stale.IsActive = false;
        }

        await db.SaveChangesAsync(ct);
        return result;
    }

    private static DemoSeeker SeedSeeker(
        JobsyDbContext db,
        Dictionary<Guid, User> existing,
        Guid userId,
        Kern kern,
        int i,
        int age,
        int testVersion,
        DateTime now)
    {
        var hasCar = age >= 18 && Spread(i, 3, 100) < 45;
        var role1 = Weighted(Sectors, SeekerSectorWeights, i, 59);
        var role2 = Spread(i, 61, 3) == 0 ? role1 : Weighted(Sectors, SeekerSectorWeights, i, 63);
        var roles = role1 == role2 ? new[] { role1 } : new[] { role1, role2 };
        var statuses = new List<string> { WorkStatusCatalog.Zoekend };
        if (age >= 65)
        {
            statuses.Add(WorkStatusCatalog.GepensioneerdWerkt);
        }
        else if (age <= 23 && Spread(i, 67, 100) < 70)
        {
            statuses.Add(WorkStatusCatalog.Student);
        }
        else if (Spread(i, 71, 100) < 18)
        {
            statuses.Add(WorkStatusCatalog.Flex);
        }
        else if (age >= 30 && Spread(i, 73, 100) < 14)
        {
            statuses.Add(WorkStatusCatalog.Herintreder);
        }

        var student = statuses.Contains(WorkStatusCatalog.Student);
        var contracts = student
            ? new[] { "oproep", "tijdelijk" }
            : (Spread(i, 79, 4)) switch
            {
                0 => ["vast"],
                1 => ["tijdelijk", "uitzend"],
                2 => ["oproep"],
                _ => ["vast", "tijdelijk"],
            };
        var eveningOnly = student || Spread(i, 83, 6) == 1;
        var availability = new Dictionary<string, string[]>();
        foreach (var day in new[] { "Ma", "Di", "Wo", "Do", "Vr" })
        {
            availability[day] = eveningOnly ? ["Avond"] : ["Ochtend", "Middag"];
        }

        if (student || Spread(i, 89, 4) == 3)
        {
            availability["Za"] = ["Ochtend", "Middag"];
        }

        var transport = hasCar ? "Auto" : Spread(i, 97, 3) == 1 ? "OV" : "Fiets";
        var minHours = student ? 6 + Spread(i, 101, 3) * 2 : age >= 65 ? 4 + Spread(i, 103, 3) * 4 : 12 + Spread(i, 107, 4) * 4;
        var maxHours = student ? minHours + 6 : age >= 65 ? minHours + 8 : minHours + 8 + Spread(i, 109, 4) * 4;
        var prefs = new Dictionary<string, object?>
        {
            ["roles"] = roles,
            ["maxTravelMinutes"] = 15 + Spread(i, 113, 6) * 5,
            ["preferredTransport"] = transport,
            ["hasOwnCar"] = hasCar,
            ["availability"] = availability,
            ["minHoursPerWeek"] = minHours,
            ["maxHoursPerWeek"] = maxHours,
            ["workStatuses"] = statuses,
            ["contractPreferences"] = contracts,
            ["hobbies"] = Spread(i, 127, 8) == 3 ? new[] { "volunteering" } : Array.Empty<string>(),
        };

        if (!existing.TryGetValue(userId, out var user))
        {
            user = new User { Id = userId, Role = UserRole.Candidate };
            db.Users.Add(user);
        }

        var dob = DateOnly.FromDateTime(now).AddYears(-age).AddDays(-Spread(i, 131, 300));
        user.Email = $"werkzoekende.zld{i:000}@jobsy.local";
        user.FullName = $"Werkzoekende Zeeland {i:000}";
        user.Role = UserRole.Candidate;
        user.IsActive = true;
        user.OpenForWork = false;
        user.IsTestAccount = true;
        user.DemoMunicipalityId = MunicipalityId;
        user.HomeLocation = Near(kern, i);
        user.DateOfBirth = dob;
        user.PreferencesJson = JsonSerializer.Serialize(prefs, CamelJson);
        user.CandidateHowToCompletedAt = null;

        var started = now.AddDays(-(4 + Spread(i, 137, 360))).AddHours(-Spread(i, 139, 12));
        var outcome = Spread(i, 149, 100);
        var lastStep = outcome < 78 ? OnboardingWizardCatalog.StepCount : outcome < 90 ? 3 + Spread(i, 151, 6) : 1;
        var finished = outcome < 78;
        var steps = "[]";
        var at = started;
        for (var step = 1; step <= lastStep; step++)
        {
            steps = OnboardingStepAnalytics.MarkStarted(steps, step, at, OnboardingWizardCatalog.WizardVersionV2);
            at = at.AddMinutes(2 + Spread(i * 13 + step, 157, 7));
            if (step < lastStep || finished)
            {
                steps = OnboardingStepAnalytics.MarkCompleted(steps, step, at, OnboardingWizardCatalog.WizardVersionV2);
            }
        }

        DateTime? readyAt = finished ? at : null;
        db.CandidateOnboardings.Add(new CandidateOnboarding
        {
            Id = Id("onboarding:" + i.ToString(CultureInfo.InvariantCulture)),
            UserId = userId,
            WizardVersion = OnboardingWizardCatalog.WizardVersionV2,
            CurrentStep = lastStep,
            FinishReached = finished,
            StartedAtUtc = started,
            CompletedAtUtc = readyAt,
            Source = "zeeland-demo",
            StepsJson = steps,
            UpdatedAtUtc = at,
        });
        if (readyAt is { } done)
        {
            user.CandidateHowToCompletedAt = done;
            if (Spread(i, 163, 100) < 80)
            {
                AddCompetencyTest(db, userId, i, testVersion, TestMoment(done, i, 167, now));
            }

            if (Spread(i, 173, 100) < 70)
            {
                AddCareerTest(db, userId, i, testVersion, TestMoment(done, i, 179, now));
            }
        }

        return new DemoSeeker(userId, i, kern, user.FullName, user.Email, dob, age, user.HomeLocation!, transport, roles, readyAt, started);
    }

    private static DateTime TestMoment(DateTime onboardingDone, int i, int salt, DateTime now)
    {
        var at = onboardingDone.AddHours(Spread(i, salt, 24 * 20));
        return at < now.AddHours(-1) ? at : onboardingDone.AddMinutes(15);
    }

    private static Dictionary<int, int> GeneratedAnswers<TQuestion>(
        AssessmentKind kind,
        int version,
        IEnumerable<TQuestion> questions,
        Func<TQuestion, int> id,
        Func<TQuestion, string> category,
        Func<TQuestion, bool> reverse,
        int i,
        int salt)
    {
        var modules = AssessmentTestVersions.UsesModules(version);
        var answers = new Dictionary<int, int>();
        foreach (var q in questions)
        {
            var qid = id(q);
            var max = LikertAnswerJson.LikertMax;
            if (modules)
            {
                if (qid > AssessmentModuleCatalog.QuickCount(kind) || AssessmentModuleCatalog.Find(kind, qid) is not { } item)
                {
                    continue;
                }

                max = item.MaxAnswer;
            }

            if (max != LikertAnswerJson.LikertMax)
            {
                answers[qid] = 1 + Spread((i * 131) + qid, salt + 1, max);
                continue;
            }

            var cat = category(q);
            var level = 3.0
                        + ((Spread(i, salt + (cat.Length * 17) + cat[0], 9) - 4) * 0.3)
                        + ((Spread((i * 131) + qid, salt, 5) - 2) * 0.45);
            var agree = Clamp((int)Math.Round(level), LikertAnswerJson.LikertMin, LikertAnswerJson.LikertMax);
            answers[qid] = reverse(q) ? LikertAnswerJson.LikertMax + LikertAnswerJson.LikertMin - agree : agree;
        }

        return answers;
    }

    private static void AddCompetencyTest(JobsyDbContext db, Guid userId, int i, int version, DateTime at)
    {
        var questions = QuickScanAssessmentBridge.CompetenceQuestions(version);
        var answers = GeneratedAnswers(AssessmentKind.Competence, version, questions, q => q.Id, q => q.Category, q => q.Reverse, i, 181);
        var error = QuickScanAssessmentBridge.ValidateAnswers(AssessmentKind.Competence, answers, true, version);
        var scores = AssessmentQuickScanCatalog.ScoreCompetence(answers, version);
        if (error is not null || scores is not { IsComplete: true })
        {
            throw new InvalidOperationException($"Zeeland demo competency answers are incomplete for version {version}: {error}");
        }

        db.CandidateCompetencies.Add(new CandidateCompetency
        {
            Id = Id("competency:" + i.ToString(CultureInfo.InvariantCulture)),
            UserId = userId,
            Status = CandidateCompetencyStatuses.Completed,
            AnswersJson = QuickScanAssessmentBridge.SerializeAnswers(AssessmentKind.Competence, answers, version),
            QuickScanVersion = version,
            QuickScanHighestAnswered = answers.Count,
            SamenwerkenPercent = scores.Samenwerken,
            ResultaatgerichtheidPercent = scores.Resultaatgerichtheid,
            StressbestendigheidPercent = scores.Stressbestendigheid,
            InnovatiePercent = scores.Innovatie,
            ExtraversiePercent = scores.Extraversie,
            RiasecTagsJson = "[]",
            MatchTagsJson = CompetencyTestCatalog.SerializeTags(QuickScanAssessmentBridge.DeriveCompetencyTags(scores, version)),
            ModuleScoresJson = AssessmentModuleSession.ScoresJson(AssessmentKind.Competence, version, answers),
            CreatedAtUtc = at.AddMinutes(-12),
            UpdatedAtUtc = at,
            CompletedAtUtc = at,
        });
    }

    private static void AddCareerTest(JobsyDbContext db, Guid userId, int i, int version, DateTime at)
    {
        var questions = QuickScanAssessmentBridge.CareerQuestions(version);
        var answers = GeneratedAnswers(AssessmentKind.Career, version, questions, q => q.Id, q => q.Category, q => q.Reverse, i, 191);
        var error = QuickScanAssessmentBridge.ValidateAnswers(AssessmentKind.Career, answers, true, version);
        var scores = QuickScanAssessmentBridge.ScoreCareer(answers, version);
        if (error is not null || scores is not { IsComplete: true })
        {
            throw new InvalidOperationException($"Zeeland demo career answers are incomplete for version {version}: {error}");
        }

        var tags = QuickScanAssessmentBridge.DeriveCareerTags(scores, version);
        db.CandidateCareerInterests.Add(new CandidateCareerInterest
        {
            Id = Id("interest:" + i.ToString(CultureInfo.InvariantCulture)),
            UserId = userId,
            Status = CandidateCompetencyStatuses.Completed,
            AnswersJson = QuickScanAssessmentBridge.SerializeAnswers(AssessmentKind.Career, answers, version),
            QuickScanVersion = version,
            QuickScanHighestAnswered = answers.Count,
            RealisticPercent = scores.Realistic,
            InvestigativePercent = scores.Investigative,
            ArtisticPercent = scores.Artistic,
            SocialPercent = scores.Social,
            EnterprisingPercent = scores.Enterprising,
            ConventionalPercent = scores.Conventional,
            HollandCode = QuickScanAssessmentBridge.HollandCode(scores, version),
            RiasecTagsJson = CareerTestCatalog.SerializeTags(tags),
            MatchTagsJson = CareerTestCatalog.SerializeTags(tags),
            ModuleScoresJson = AssessmentModuleSession.ScoresJson(AssessmentKind.Career, version, answers),
            CreatedAtUtc = at.AddMinutes(-10),
            UpdatedAtUtc = at,
            CompletedAtUtc = at,
        });
    }
}
