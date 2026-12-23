using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

/// <summary>Completed g78-3 pupil with typical ipsative score spread (for passport/scoring tests).</summary>
internal static class PupilG78V3PassportFixtures
{
    internal static (PupilResult Result, PupilProgress Progress, SchoolClass Class) CompletedModerateProfile()
    {
        var bank = new PupilQuestionBankG78V3();
        var answersByString = new Dictionary<string, int>(StringComparer.Ordinal);
        var answersByInt = new Dictionary<int, int>();
        foreach (var item in bank.AllItems)
        {
            answersByString[item.Id] = 3;
            answersByInt[item.NumericId] = 3;
        }

        // Tilt toward realistic / investigative careers and making.
        foreach (var itemId in new[] { 9206, 9210, 9214, 9218, 9222, 9226, 9230, 9234 })
        {
            answersByString[itemId.ToString()] = 5;
            answersByInt[itemId] = 5;
        }

        foreach (var itemId in new[] { 9205, 9209, 9213, 9217 })
        {
            answersByString[itemId.ToString()] = 1;
            answersByInt[itemId] = 1;
        }

        var items = bank.Questions;
        var competence = PupilG78BipolarScorer.ScoreCompetence(answersByInt, items);
        var riasec = PupilG78BipolarScorer.ScoreCareer(answersByInt, items);
        var values = PupilG78BipolarScorer.ScoreValues(answersByInt, items);
        var holland = CareerTestCatalog.HollandCode(riasec);

        var vakMap = new Dictionary<string, object>();
        foreach (var key in PupilVakScores.AllSubjectKeys)
        {
            vakMap[key] = new { leuk = 3, goed = 3 };
        }

        vakMap["natuur-techniek"] = new { leuk = 5, goed = 4 };
        vakMap["rekenen"] = new { leuk = 4, goed = 5 };

        var id = Guid.NewGuid();
        var result = new PupilResult
        {
            PupilCodeId = id,
            ScoringVersion = PupilG78ScoringVersions.V3,
            HollandCode = holland,
            TopValue = "Achievement",
            TopCulture = null,
            CultureScoresJson = null,
            CompetenceScoresJson = JsonSerializer.Serialize(competence),
            RiasecScoresJson = JsonSerializer.Serialize(riasec),
            ValuesScoresJson = JsonSerializer.Serialize(values),
            CompletedAtUtc = new DateTime(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc),
            DreamJobKey = "ingenieur",
        };
        var keys = PupilStoryTemplates.SelectKeys(result, ["techniek", "bouwen"], PupilQuestionSet.Groep78);
        result.StoryKeysJson = PupilStoryTemplates.Serialize(keys);

        var progress = new PupilProgress
        {
            PupilCodeId = id,
            LikesJson = """["techniek","bouwen"]""",
            DreamJobKey = "ingenieur",
            AnswersJson = JsonSerializer.Serialize(answersByString),
            VakScoresJson = JsonSerializer.Serialize(vakMap),
            QuestionScoringVersion = PupilG78ScoringVersions.V3,
        };

        var cls = new SchoolClass
        {
            Name = "8A",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78,
        };

        return (result, progress, cls);
    }
}
