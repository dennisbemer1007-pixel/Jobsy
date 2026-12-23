using System.Globalization;
using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

/// <summary>Completed g78-3 pupils. Answers are written as item id plus chosen side; every other question gets "allebei even".</summary>
internal static class PupilG78V3PortraitFixtures
{
    /// <summary>The pupil of the approved mockup: precise, works together, repairs things, likes Engels, mode and auto's.</summary>
    internal static (PupilResult Result, PupilProgress Progress) Mockup() => Build(
        "9203B 9061A 9006A 9202B 9201B 9011A 9007A 9205B! 9206B 9062B 9204A 9207A 9063A 9013A 9209A 9208A "
        + "9211A 9213A! 9212A 9009B 9004B 9064A 9010B 9216A 9005B 9217A 9214B 9215A "
        + "9225B! 9222B! 9227B! 9219B 9068A 9223B 9218A 9066A 9234B 9229B 9239B 9232B 9240A 9224A 9019B 9231B "
        + "9252B! 9245B! 9250B 9246B 9244A 9251B 9249A 9034B 9031A 9247A",
        ["mode", "autos", "koken"],
        ("engels", 5, 4), ("natuur-techniek", 4, 4), ("rekenen", 3, 4));

    internal static (PupilResult Result, PupilProgress Progress) QuietHelper() => Build(
        "9203B! 9061A! 9006A! 9202B 9201B! 9011A! 9007A 9204A 9206B 9213A 9211A 9212A! 9009B 9004B 9064B "
        + "9010B! 9216A! 9005B! 9217A 9214B! 9215A 9208B 9003A 9209A "
        + "9236A! 9222A! 9227B 9239B! 9232B! 9228B! 9237B! 9219A 9233A 9068B 9238A "
        + "9243A! 9242B! 9249A! 9034A! 9031B! 9247B! 9244B 9250A 9248B",
        ["dieren", "lezen"],
        ("lezen", 5, 5), ("taal", 4, 4));

    internal static (PupilResult Result, PupilProgress Progress) CreativeStarter() => Build(
        "9064A! 9004A! 9211B! 9009A! 9213B! 9212B! 9010A! 9216B! 9005A! 9214A! 9217B 9215B! "
        + "9007B! 9206A 9062B! 9205A! 9207A! 9204B! 9203A 9201A 9063B 9013B "
        + "9221A! 9234A! 9232A! 9227A! 9226B! 9220B! 9235B! 9067A! 9027B! 9233B! 9240A 9223A "
        + "9247A! 9031A! 9252B! 9248A! 9034B! 9246B!",
        ["tekenen", "filmpjes", "dansen"],
        ("tekenen", 5, 5), ("muziek", 5, 4));

    internal static (PupilResult Result, PupilProgress Progress) EverythingEven() => Build("", []);

    internal static IEnumerable<(string Name, (PupilResult Result, PupilProgress Progress) Pupil)> All()
    {
        yield return ("mockup", Mockup());
        yield return ("quiet-helper", QuietHelper());
        yield return ("creative-starter", CreativeStarter());
        yield return ("everything-even", EverythingEven());
        var (result, progress, _) = PupilG78V3PassportFixtures.CompletedModerateProfile();
        yield return ("moderate", (result, progress));
    }

    /// <summary>Scored exactly like a real session, so tests see the same averages as production.</summary>
    internal static (PupilResult Result, PupilProgress Progress) FromAnswers(
        IReadOnlyDictionary<int, int> answers,
        IReadOnlyList<string> likes,
        params (string Subject, int Leuk, int Goed)[] subjects)
    {
        var items = new PupilQuestionBankG78V3().Questions;
        var career = PupilG78BipolarScorer.ScoreCareer(answers, items);
        var values = PupilG78BipolarScorer.ScoreValues(answers, items);
        var id = Guid.NewGuid();
        var result = new PupilResult
        {
            PupilCodeId = id,
            ScoringVersion = PupilG78ScoringVersions.V3,
            HollandCode = CareerTestCatalog.HollandCode(career),
            TopValue = SchwartzValuesCatalog.Autonomy,
            CompetenceScoresJson = JsonSerializer.Serialize(PupilG78BipolarScorer.ScoreCompetence(answers, items)),
            RiasecScoresJson = JsonSerializer.Serialize(career),
            ValuesScoresJson = JsonSerializer.Serialize(values),
            CompletedAtUtc = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc),
        };
        var progress = new PupilProgress
        {
            PupilCodeId = id,
            AnswersJson = JsonSerializer.Serialize(answers.ToDictionary(a => a.Key.ToString(CultureInfo.InvariantCulture), a => a.Value)),
            LikesJson = JsonSerializer.Serialize(likes),
            VakScoresJson = PupilVakScores.Serialize(subjects.ToDictionary(s => s.Subject, s => (s.Leuk, s.Goed))),
            QuestionScoringVersion = PupilG78ScoringVersions.V3,
        };
        result.StoryKeysJson = PupilStoryTemplates.Serialize(
            PupilStoryTemplates.SelectKeys(result, likes, PupilQuestionSet.Groep78, progress));
        return (result, progress);
    }

    private static (PupilResult Result, PupilProgress Progress) Build(
        string choices,
        string[] likes,
        params (string Subject, int Leuk, int Goed)[] subjects)
    {
        var answers = new PupilQuestionBankG78V3().AllItems.ToDictionary(i => i.NumericId, _ => 3);
        foreach (var choice in choices.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var strong = choice.EndsWith('!');
            var token = choice.TrimEnd('!');
            var id = int.Parse(token[..^1], CultureInfo.InvariantCulture);
            Assert.True(answers.ContainsKey(id), $"{id} is not a g78-3 question.");
            answers[id] = token[^1] == 'B' ? (strong ? 5 : 4) : (strong ? 1 : 2);
        }

        // The wizard only finishes when every subject has a score; "tekenen" is stored under two keys.
        var scored = subjects.ToDictionary(x => x.Subject, x => x);
        if (scored.TryGetValue("tekenen", out var drawing))
        {
            scored["handvaardigheid"] = ("handvaardigheid", drawing.Leuk, drawing.Goed);
        }

        return FromAnswers(
            answers,
            likes,
            [.. PupilVakScores.AllSubjectKeys.Select(k => scored.TryGetValue(k, out var own) ? own : (k, 3, 3))]);
    }
}
