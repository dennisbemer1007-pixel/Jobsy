using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Tests.Scholen;

/// <summary>g78-4 pupils, described by the dimension mean the pupil should end up with (reverse items are handled here).</summary>
internal static class PupilG78V4Fixtures
{
    internal static readonly PupilQuestionBankG78V4 Bank = new();

    internal static readonly IReadOnlyList<string> AllDimensions =
        [.. D.Personality, .. D.Interests, .. D.Competencies, .. D.Environment];

    internal static Dictionary<int, int> Answers(int fallback, params (string Dimension, int Score)[] scores)
    {
        var wanted = scores.ToDictionary(s => s.Dimension, s => s.Score, StringComparer.Ordinal);
        return Bank.Questions.ToDictionary(
            q => q.Id,
            q => PupilG78V4Profile.ItemScore(q, wanted.GetValueOrDefault(q.Category, fallback)));
    }

    internal static Dictionary<int, int> Raw(int value) => Bank.Questions.ToDictionary(q => q.Id, _ => value);

    /// <summary>Every item is random; dimensions get a random leaning so clear profiles occur as often as flat ones.</summary>
    internal static Dictionary<int, int> Random(int seed)
    {
        var random = new Random(seed);
        var leaning = AllDimensions.ToDictionary(d => d, _ => random.Next(1, 6), StringComparer.Ordinal);
        var noise = random.Next(0, 4);
        return Bank.Questions.ToDictionary(
            q => q.Id,
            q => PupilG78V4Profile.ItemScore(q, Math.Clamp(leaning[q.Category] + random.Next(-noise, noise + 1), 1, 5)));
    }

    /// <summary>All-equal, all-extreme, one-dimension-out and random pupils.</summary>
    internal static IEnumerable<Dictionary<int, int>> DiversePupils(int randomCount)
    {
        foreach (var value in Enumerable.Range(1, 5))
        {
            yield return Raw(value);
            yield return Answers(value);
        }

        foreach (var dimension in AllDimensions)
        {
            yield return Answers(3, (dimension, 5));
            yield return Answers(3, (dimension, 1));
            yield return Answers(5, (dimension, 1));
            yield return Answers(1, (dimension, 5));
        }

        foreach (var seed in Enumerable.Range(1, randomCount))
        {
            yield return Random(seed);
        }
    }

    internal static Dictionary<int, int> Maker() => Answers(
        3,
        (D.InterestFor('R'), 5), (D.InterestFor('I'), 4), (D.InterestFor('C'), 2), (D.InterestFor('S'), 2),
        (D.ProblemenOplossen, 5), (D.Doorzetten, 4), (D.Communiceren, 2),
        (D.Extraversie, 2), (D.EnvSamenVsAlleen, 5), (D.EnvRustVsDynamiek, 2));

    internal static Dictionary<int, int> QuietHelper() => Answers(
        3,
        (D.InterestFor('S'), 5), (D.InterestFor('A'), 4), (D.InterestFor('R'), 1), (D.InterestFor('E'), 1),
        (D.Samenwerken, 5), (D.CreatiefDenken, 4), (D.PlannenEnOrganiseren, 2),
        (D.Extraversie, 1), (D.Vriendelijkheid, 5), (D.EnvSamenVsAlleen, 2), (D.EnvBetekenisVsResultaat, 1));

    internal static (PupilResult Result, PupilProgress Progress) Completed(IReadOnlyDictionary<int, int> answers)
    {
        var id = Guid.NewGuid();
        var progress = new PupilProgress
        {
            PupilCodeId = id,
            AnswersJson = JsonSerializer.Serialize(answers.ToDictionary(a => a.Key.ToString(), a => a.Value)),
            QuestionScoringVersion = PupilG78ScoringVersions.V4,
            LikesJson = """["dieren","tekenen"]""",
            DislikesJson = """["lang-stilzitten"]""",
            VakScoresJson = PupilVakScores.Serialize(PupilVakScores.AllSubjectKeys.ToDictionary(k => k, _ => (4, 4))),
            DreamJobKey = "dierenarts",
        };
        var result = new PupilResult
        {
            PupilCodeId = id,
            CompletedAtUtc = new DateTime(2026, 12, 22, 0, 0, 0, DateTimeKind.Utc),
            ScoringVersion = PupilG78ScoringVersions.V4,
            DreamJobKey = "dierenarts",
        };
        PupilG78V4ResultScores.Apply(result, PupilG78V4Profile.FromAnswers(answers));
        result.StoryKeysJson = PupilStoryTemplates.Serialize(
            PupilStoryTemplates.SelectKeys(result, ["dieren", "tekenen"], PupilQuestionSet.Groep78, progress));
        return (result, progress);
    }
}
