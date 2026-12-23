using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Jobsy.Tests.Stubs;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Tests;

/// <summary>People who finished a test before the separate modules keep their result, answers and percentages.</summary>
public sealed class AdultTestModuleBackwardCompatibilityTests
{
    [Theory]
    [InlineData(AssessmentTestVersions.V1)]
    [InlineData(AssessmentTestVersions.V2)]
    [InlineData(AssessmentTestVersions.V3)]
    public async Task Finished_older_competence_test_still_reads_the_same(int version)
    {
        await using var db = CreateDb();
        var row = await AddFinishedCompetenceAsync(db, version);

        var dto = await Competence(db).GetAsync(row.UserId);

        Assert.Equal(CandidateCompetencyStatuses.Completed, dto.Status);
        Assert.Equal(version, dto.QuickScanVersion);
        Assert.Equal(TestDepthRules.FullCount(AssessmentKind.Competence, version), dto.AnsweredCount);
        Assert.Equal(row.SamenwerkenPercent, dto.Scores!.Samenwerken);
        Assert.Equal(row.ExtraversiePercent, dto.Scores.Extraversie);
        Assert.Null(dto.ModuleResult);
    }

    [Fact]
    public async Task Older_competence_result_is_shown_as_the_personality_it_measured()
    {
        await using var db = CreateDb();
        var row = await AddFinishedCompetenceAsync(db, AssessmentTestVersions.V3);

        var personality = await Personality(db).GetAsync(row.UserId);

        Assert.True(personality.FromEarlierScan);
        Assert.Equal(CandidateCompetencyStatuses.Completed, personality.Status);
        Assert.Equal(row.InnovatiePercent, personality.ModuleResult!.Percent(AssessmentModuleCatalog.PersonalityScales.Openness));
        Assert.Equal(row.SamenwerkenPercent, personality.ModuleResult.Percent(AssessmentModuleCatalog.PersonalityScales.Agreeableness));
        Assert.Empty(await db.CandidatePersonalityProfiles.ToListAsync());
    }

    [Fact]
    public async Task Unfinished_older_test_can_be_finished_with_its_own_questions()
    {
        await using var db = CreateDb();
        var userId = Guid.NewGuid();
        var ids = TestDepthRules.AllCatalogIds(AssessmentKind.Values, AssessmentTestVersions.V3);
        db.CandidateValuesProfiles.Add(new CandidateValuesProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = CandidateCompetencyStatuses.Draft,
            AnswersJson = Answers(ids.Take(5)),
            QuickScanVersion = AssessmentTestVersions.V3,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var full = ids.Take(TestDepthRules.FullCount(AssessmentKind.Values, AssessmentTestVersions.V3)).ToDictionary(id => id, id => id % 5 + 1);
        var dto = await Values(db).SaveAsync(userId, full, complete: true);

        Assert.Equal(CandidateCompetencyStatuses.Completed, dto.Status);
        Assert.Equal(AssessmentTestVersions.V3, dto.QuickScanVersion);
        Assert.Null((await db.CandidateValuesProfiles.SingleAsync()).ModuleScoresJson);
    }

    [Fact]
    public async Task New_test_keeps_the_old_result_until_it_is_finished_and_then_moves_personality()
    {
        await using var db = CreateDb();
        var old = await AddFinishedCompetenceAsync(db, AssessmentTestVersions.V3);
        var (userId, samenwerken, innovatie) = (old.UserId, old.SamenwerkenPercent, old.InnovatiePercent);
        var adjustments = new AssessmentAdjustmentService(db);
        await new AssessmentRetakeService(db, adjustments, QuickScanTestSupport.FeatureFlagsOn)
            .StartAsync(userId, AssessmentKind.Competence, AssessmentVariant.Quick);

        var started = await db.CandidateCompetencies.AsNoTracking().SingleAsync();
        Assert.Equal(AssessmentTestVersions.V4, started.QuickScanVersion);
        Assert.Equal(CandidateCompetencyStatuses.Completed, started.Status);
        Assert.Equal(samenwerken, started.SamenwerkenPercent);

        var answers = Enumerable.Range(1, 24).ToDictionary(id => id, id => id % 4 + 1);
        await Competence(db).SaveAsync(userId, answers, complete: true);

        var row = await db.CandidateCompetencies.AsNoTracking().SingleAsync();
        Assert.NotNull(row.ModuleScoresJson);
        Assert.Null(row.ExtraversiePercent);
        var kept = await db.CandidatePersonalityProfiles.SingleAsync();
        Assert.Equal(AssessmentTestVersions.V3, kept.QuickScanVersion);
        Assert.Equal(innovatie, AssessmentModuleScorer.Deserialize(kept.ModuleScoresJson)!
            .Percent(AssessmentModuleCatalog.PersonalityScales.Openness));
        Assert.Equal(0, (await adjustments.GetAsync(userId, AssessmentKind.Competence, AssessmentVariant.Quick)).Used);
    }

    [Fact]
    public async Task Stopping_the_new_test_brings_the_old_answers_back()
    {
        await using var db = CreateDb();
        var old = await AddFinishedCompetenceAsync(db, AssessmentTestVersions.V3);
        var answersBefore = old.AnswersJson;
        var retakes = new AssessmentRetakeService(db, new AssessmentAdjustmentService(db), QuickScanTestSupport.FeatureFlagsOn);

        var attempt = await retakes.StartAsync(old.UserId, AssessmentKind.Competence, AssessmentVariant.Quick);
        await retakes.AbandonAsync(old.UserId, attempt.Id);

        var row = await db.CandidateCompetencies.AsNoTracking().SingleAsync();
        Assert.Equal(AssessmentTestVersions.V3, row.QuickScanVersion);
        Assert.Equal(answersBefore, row.AnswersJson);
        Assert.Equal(CandidateCompetencyStatuses.Completed, row.Status);
    }

    [Fact]
    public async Task With_the_flag_off_new_people_still_get_the_first_version()
    {
        await using var db = CreateDb();
        var userId = Guid.NewGuid();
        var answers = Enumerable.Range(1, 25).ToDictionary(id => id, _ => 4);

        var dto = await Competence(db, on: false).SaveAsync(userId, answers, complete: true);

        Assert.Equal(AssessmentTestVersions.V1, dto.QuickScanVersion);
        Assert.Null(dto.ModuleResult);
    }

    internal static CandidateCompetencyService Competence(
        JobsyDbContext db, bool on = true, PsychometricResponseBuffer? anonymousAnswers = null)
        => new(db, new StubCommercial(), new StubMatchSnapshots(), new StubQueue(), new NoOpAssessmentResearchService(),
            Guard(db), on ? QuickScanTestSupport.FeatureFlagsOn : QuickScanTestSupport.FeatureFlagsOff,
            anonymousAnswers ?? new PsychometricResponseBuffer());

    internal static CandidateValuesService Values(JobsyDbContext db)
        => new(db, new StubCommercial(), new StubQueue(), new NoOpAssessmentResearchService(), new StubMatchSnapshots(),
            Guard(db), QuickScanTestSupport.FeatureFlagsOn, new PsychometricResponseBuffer());

    internal static CandidatePersonalityService Personality(
        JobsyDbContext db, PsychometricResponseBuffer? anonymousAnswers = null)
        => new(db, new NoOpAssessmentResearchService(), Guard(db), anonymousAnswers ?? new PsychometricResponseBuffer());

    internal static JobsyDbContext CreateDb(string? name = null)
        => new(new DbContextOptionsBuilder<JobsyDbContext>().UseInMemoryDatabase(name ?? Guid.NewGuid().ToString("N")).Options);

    private static AssessmentSaveGuard Guard(JobsyDbContext db) => new(db, new AssessmentAdjustmentService(db));

    private static string Answers(IEnumerable<int> ids)
        => System.Text.Json.JsonSerializer.Serialize(ids.ToDictionary(id => id.ToString(), id => id % 5 + 1));

    private static async Task<CandidateCompetency> AddFinishedCompetenceAsync(JobsyDbContext db, int version)
    {
        var ids = TestDepthRules.AllCatalogIds(AssessmentKind.Competence, version)
            .Take(TestDepthRules.FullCount(AssessmentKind.Competence, version));
        var row = new CandidateCompetency
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Status = CandidateCompetencyStatuses.Completed,
            QuickScanVersion = version,
            AnswersJson = Answers(ids),
            SamenwerkenPercent = 71,
            ResultaatgerichtheidPercent = 62,
            StressbestendigheidPercent = 38,
            InnovatiePercent = 84,
            ExtraversiePercent = 45,
            RiasecTagsJson = "[]",
            MatchTagsJson = "[]",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-40),
            UpdatedAtUtc = DateTime.UtcNow.AddDays(-40),
            CompletedAtUtc = DateTime.UtcNow.AddDays(-40)
        };
        db.CandidateCompetencies.Add(row);
        await db.SaveChangesAsync();
        return row;
    }
}
