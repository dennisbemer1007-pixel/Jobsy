using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Ops;

public static partial class AcceptatieGemeenteZeelandDemoEnsurer
{
    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, double>> SchoolBias =
        new Dictionary<string, IReadOnlyDictionary<string, double>>(StringComparer.Ordinal)
        {
            ["scheldewind"] = Bias((CareerTestCatalog.Artistic, 0.8), (CareerTestCatalog.Social, 0.5), (PupilG78V4Dimensions.Openheid, 0.5), (PupilG78V4Dimensions.CreatiefDenken, 0.5), (PupilG78V4Dimensions.EnvStructuurVsVrijheid, 0.6)),
            ["kompas"] = Bias((CareerTestCatalog.Realistic, 0.8), (CareerTestCatalog.Enterprising, 0.4), (PupilG78V4Dimensions.Extraversie, 0.4), (PupilG78V4Dimensions.Doorzetten, 0.4), (PupilG78V4Dimensions.EnvRustVsDynamiek, 0.6)),
            ["dijkwacht"] = Bias((CareerTestCatalog.Investigative, 0.7), (CareerTestCatalog.Conventional, 0.5), (PupilG78V4Dimensions.Zorgvuldigheid, 0.5), (PupilG78V4Dimensions.ProblemenOplossen, 0.5), (PupilG78V4Dimensions.EnvStructuurVsVrijheid, -0.6)),
            ["zout"] = Bias((CareerTestCatalog.Realistic, 0.6), (PupilG78V4Dimensions.Samenwerken, 0.5), (PupilG78V4Dimensions.EnvSamenVsAlleen, -0.5)),
            ["zeester"] = Bias((CareerTestCatalog.Social, 0.8), (CareerTestCatalog.Enterprising, 0.3), (PupilG78V4Dimensions.Vriendelijkheid, 0.6), (PupilG78V4Dimensions.Communiceren, 0.4), (PupilG78V4Dimensions.EnvBetekenisVsResultaat, -0.6)),
            ["polder"] = Bias((CareerTestCatalog.Realistic, 0.5), (CareerTestCatalog.Conventional, 0.6), (PupilG78V4Dimensions.PlannenEnOrganiseren, 0.4), (PupilG78V4Dimensions.EnvRustVsDynamiek, -0.5)),
            ["vuurtoren"] = Bias((CareerTestCatalog.Artistic, 0.6), (CareerTestCatalog.Investigative, 0.3), (PupilG78V4Dimensions.Openheid, 0.3)),
            ["vloedlijn"] = Bias((CareerTestCatalog.Social, 0.5), (CareerTestCatalog.Enterprising, 0.5), (PupilG78V4Dimensions.Extraversie, 0.3)),
        };

    private static readonly IReadOnlyDictionary<string, string[]> SchoolSubjects = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["scheldewind"] = ["tekenen", "muziek", "taal"],
        ["kompas"] = ["gym", "natuur-techniek", "handvaardigheid"],
        ["dijkwacht"] = ["rekenen", "natuur-techniek", "aardrijkskunde"],
        ["zout"] = ["handvaardigheid", "gym"],
        ["zeester"] = ["lezen", "taal", "geschiedenis"],
        ["polder"] = ["rekenen", "handvaardigheid", "aardrijkskunde"],
        ["vuurtoren"] = ["tekenen", "muziek"],
        ["vloedlijn"] = ["gym", "engels", "taal"],
    };

    private static readonly IReadOnlyDictionary<string, string[]> DreamJobsByInterest = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        [CareerTestCatalog.Realistic] = ["automonteur", "elektricien", "installateur", "timmerman", "hovenier", "brandweer"],
        [CareerTestCatalog.Investigative] = ["dierenarts", "programmeur", "wetenschapper", "arts", "ingenieur"],
        [CareerTestCatalog.Artistic] = ["kapper", "grafisch-ontwerper", "game-developer", "muzikant", "fotograaf"],
        [CareerTestCatalog.Social] = ["verpleegkundige", "leraar", "pedagogisch-medewerker", "politie", "verzorgende-ig"],
        [CareerTestCatalog.Enterprising] = ["profsporter", "ondernemer", "contentmaker", "politie", "verkoper"],
        [CareerTestCatalog.Conventional] = ["accountant", "bakker", "kok", "logistiek-medewerker", "ict-medewerker"],
    };

    private static IReadOnlyDictionary<string, double> Bias(params (string Key, double Value)[] values)
        => values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);

    internal static Guid ClassId(DemoSchool school, DemoClass cls)
        => Id($"class:{school.Key}:{cls.YearsAgo}:{cls.Name}");

    internal static IEnumerable<Guid> SeededClassIds()
        => Schools.SelectMany(s => s.Classes.Select(c => ClassId(s, c)));

    /// <summary>
    /// Real classes with pupil codes and g78-4 progress; finished pupils go through the production
    /// <see cref="PupilResultBuilder"/> and every school through <see cref="SchoolAggregateSnapshotter"/>.
    /// Codes carry no usable login: the lookup hash is not an HMAC of any typed code.
    /// </summary>
    private static async Task<int> SeedPupilsAsync(JobsyDbContext db, DateTime now, CancellationToken ct)
    {
        var bank = new PupilQuestionBankG78V4();
        var items = bank.AllItems;
        var dreamKeys = DreamJobCatalog.All.ToDictionary(d => d.Key, d => d.TitleNl, StringComparer.Ordinal);
        var currentYear = SchoolYear.Current(DateOnly.FromDateTime(now));
        var yearStart = new DateTime(currentYear, 9, 1, 0, 0, 0, DateTimeKind.Utc);
        var completedCodes = new List<Guid>();
        var codes = 0;

        for (var si = 0; si < Schools.Count; si++)
        {
            var school = Schools[si];
            var schoolId = Id("school:" + school.Key);
            var bias = SchoolBias.GetValueOrDefault(school.Key) ?? new Dictionary<string, double>();
            var subjects = SchoolSubjects.GetValueOrDefault(school.Key) ?? [];
            for (var ci = 0; ci < school.Classes.Count; ci++)
            {
                var cls = school.Classes[ci];
                var classId = ClassId(school, cls);
                var year = currentYear - cls.YearsAgo;
                DateTime start;
                if (cls.YearsAgo == 0)
                {
                    start = now.AddDays(-cls.StartDaysAgo);
                    var earliest = yearStart.AddDays(14);
                    if (start < earliest)
                    {
                        start = earliest < now.AddDays(-2) ? earliest : now.AddDays(-2);
                    }
                }
                else
                {
                    start = new DateTime(year + 1, 2, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(cls.StartDaysAgo);
                }

                var allDone = cls.Completed == cls.Size;
                db.SchoolClasses.Add(new SchoolClass
                {
                    Id = classId,
                    SchoolId = schoolId,
                    Name = cls.Name,
                    IsTestData = true,
                    Level = SchoolLevel.Groep78,
                    QuestionSet = PupilQuestionSet.Groep78,
                    Year = cls.Year,
                    SchoolYearStart = year,
                    PupilCount = cls.Size,
                    TestWindow = cls.YearsAgo > 0 || allDone ? TestWindowState.Closed : TestWindowState.Open,
                    TestWindowClosesOn = DateOnly.FromDateTime(start.AddDays(28)),
                    ParentalInfoConfirmedAtUtc = start.AddDays(-7),
                    ParentalInfoTextVersion = "demo",
                    CreatedAtUtc = start.AddDays(-10),
                });

                for (var n = 0; n < cls.Size; n++)
                {
                    var seed = (si * 1000) + (ci * 100) + n;
                    var codeId = Id($"code:{classId}:{n}");
                    var status = n < cls.Completed ? PupilCodeStatus.Completed
                        : n < cls.Completed + cls.InProgress ? PupilCodeStatus.InProgress
                        : PupilCodeStatus.NotStarted;
                    var code = new PupilCode
                    {
                        Id = codeId,
                        SchoolClassId = classId,
                        Number = n + 1,
                        CodeLookupHash = "zld-demo-" + codeId.ToString("N"),
                        CodeProtected = "demo",
                        Status = status == PupilCodeStatus.Completed ? PupilCodeStatus.InProgress : status,
                        CreatedAtUtc = start.AddDays(-10),
                    };
                    db.PupilCodes.Add(code);
                    codes++;
                    if (status == PupilCodeStatus.NotStarted)
                    {
                        continue;
                    }

                    var started = start.AddDays(Spread(seed, 5, 10)).AddHours(8 + Spread(seed, 7, 6));
                    if (started > now.AddHours(-3))
                    {
                        started = now.AddHours(-3 - Spread(seed, 9, 20));
                    }

                    var completedAt = started.AddMinutes(25 + Spread(seed, 13, 35));
                    var answerCount = status == PupilCodeStatus.Completed ? items.Count : 15 + Spread(seed, 17, items.Count - 30);
                    var answers = new Dictionary<string, int>(StringComparer.Ordinal);
                    for (var q = 0; q < answerCount; q++)
                    {
                        var item = items[q];
                        var level = 2.9
                                    + bias.GetValueOrDefault(item.Category)
                                    + ((Spread(seed, item.Category.Length * 31 + item.Category[0], 9) - 4) * 0.22)
                                    + ((Spread(seed * 97 + q, 19, 5) - 2) * 0.45);
                        var agree = Clamp((int)Math.Round(level), LikertAnswerJson.LikertMin, LikertAnswerJson.LikertMax);
                        answers[item.Id] = item.Reverse ? 6 - agree : agree;
                    }

                    var progress = new PupilProgress
                    {
                        PupilCodeId = codeId,
                        QuestionScoringVersion = PupilG78ScoringVersions.V4,
                        AnswersJson = System.Text.Json.JsonSerializer.Serialize(answers),
                        CurrentIndex = answerCount,
                        StartedAtUtc = started,
                        UpdatedAtUtc = status == PupilCodeStatus.Completed ? completedAt : started.AddMinutes(10),
                    };
                    if (status == PupilCodeStatus.Completed)
                    {
                        var vak = new Dictionary<string, (int Leuk, int Goed)>(StringComparer.Ordinal);
                        foreach (var subject in PupilVakScores.AllSubjectKeys)
                        {
                            var lift = subjects.Contains(subject) ? 1 : 0;
                            var leuk = Clamp(2 + lift + Spread(seed, subject.Length * 7 + subject[0], 3), 1, 5);
                            var goed = Clamp(leuk - 1 + Spread(seed, subject.Length * 11 + subject[^1], 3), 1, 5);
                            vak[subject] = (leuk, goed);
                        }

                        vak["handvaardigheid"] = vak["tekenen"];
                        progress.VakScoresJson = PupilVakScores.Serialize(vak);
                        var dream = DreamJobFor(school.Key, bias, seed, dreamKeys);
                        progress.DreamJobKey = dream.Key;
                        progress.DreamJobDisplayTitle = dream.Title;
                        progress.CompletedAtUtc = completedAt;
                        completedCodes.Add(codeId);
                    }

                    code.LastSeenAtUtc = progress.UpdatedAtUtc;
                    db.PupilProgresses.Add(progress);
                }
            }
        }

        await db.SaveChangesAsync(ct);

        var builder = new PupilResultBuilder(db, new PupilQuestionSetRegistry(), new NoContrastQuestions(), new FixedClock(now));
        foreach (var codeId in completedCodes)
        {
            await builder.BuildAsync(codeId, ct);
        }

        db.ChangeTracker.Clear();
        db.DemoMunicipalityScopeId = MunicipalityId;
        var snapshotter = new SchoolAggregateSnapshotter(db, new FixedClock(now));
        foreach (var school in Schools.Where(s => s.Classes.Count > 0))
        {
            await snapshotter.SnapshotAllYearsForSchoolAsync(Id("school:" + school.Key), ct);
        }

        return codes;
    }

    private static (string Key, string? Title) DreamJobFor(
        string schoolKey,
        IReadOnlyDictionary<string, double> bias,
        int seed,
        IReadOnlyDictionary<string, string> catalog)
    {
        if (Spread(seed, 23, 100) < 12)
        {
            return (PupilDreamJobFit.UndecidedKey, null);
        }

        var interests = bias.Where(b => DreamJobsByInterest.ContainsKey(b.Key) && b.Value > 0).Select(b => b.Key).ToList();
        var interest = interests.Count > 0 && Spread(seed, 29, 100) < 60
            ? interests[Spread(seed, 31, interests.Count)]
            : DreamJobsByInterest.Keys.ElementAt(Spread(seed + schoolKey.Length, 37, DreamJobsByInterest.Count));
        var pool = DreamJobsByInterest[interest].Where(catalog.ContainsKey).ToList();
        if (pool.Count == 0)
        {
            return (PupilDreamJobFit.UndecidedKey, null);
        }

        var key = pool[Spread(seed, 41, pool.Count)];
        return (key, catalog[key]);
    }

    private sealed class NoContrastQuestions : IG78ContrastQuestionsGate
    {
        public Task<bool> IsEnabledAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);
    }

    private sealed class FixedClock(DateTime utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc), TimeSpan.Zero);
    }
}
