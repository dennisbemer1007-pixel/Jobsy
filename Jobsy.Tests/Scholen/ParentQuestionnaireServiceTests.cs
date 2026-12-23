using System.Text.Json;
using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Infrastructure.Scholen.Passport;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Jobsy.Tests.Scholen;

public sealed class ParentQuestionnaireServiceTests
{
    [Fact]
    public async Task Seed_marks_child_eligible_for_parent_questionnaire()
    {
        await using var db = CreateDb();
        var code = await SeedG78V3CompletedAsync(db);
        var loaded = await db.PupilCodes
            .Include(c => c.SchoolClass)
            .Include(c => c.Progress)
            .Include(c => c.Result)
            .SingleAsync(c => c.Id == code.Id);
        Assert.True(ParentQuestionnaireEligibility.ChildHasG78V3Answers(loaded));
    }

    [Fact]
    public async Task SaveAnswer_persists_and_marks_complete_at_20()
    {
        await using var db = CreateDb();
        var code = await SeedG78V3CompletedAsync(db);
        var gate = new FixedParentQuestionnaireGate(true);
        var svc = new ParentQuestionnaireService(db, gate, new ParentConversationCardPdfService(), TimeProvider.System);
        var principal = CreateParentPrincipal(code.Id);

        foreach (var id in ParentQuestionnaireCatalog.ItemIdsInOrder)
        {
            var (st, _, status) = await svc.SaveAnswerAsync(principal, id, 3, CancellationToken.None);
            Assert.Equal(200, status);
            Assert.NotNull(st);
        }

        var (finalStatus, _, _) = await svc.GetStatusAsync(principal, CancellationToken.None);
        Assert.True(finalStatus!.ParentCompleted);
        var row = await db.PupilParentObserverAnswers.SingleAsync();
        Assert.NotNull(row.CompletedAtUtc);
    }

    [Fact]
    public async Task GetStatus_returns_404_when_flag_disabled()
    {
        await using var db = CreateDb();
        var gate = new FixedParentQuestionnaireGate(false);
        var svc = new ParentQuestionnaireService(db, gate, new ParentConversationCardPdfService(), TimeProvider.System);
        var principal = CreateParentPrincipal(Guid.NewGuid());
        var (_, error, status) = await svc.GetStatusAsync(principal, CancellationToken.None);
        Assert.Equal(404, status);
        Assert.Equal("not_enabled", error!.Code);
    }

    private static ClaimsPrincipal CreateParentPrincipal(Guid codeId)
    {
        var claims = new[]
        {
            new Claim(ParentPassportClaimTypes.PupilCodeId, codeId.ToString("D")),
            new Claim(ParentPassportClaimTypes.AccessExpiresUtc,
                DateTimeOffset.UtcNow.AddHours(2).ToUnixTimeSeconds().ToString()),
            new Claim(ParentPassportClaimTypes.ParentCodeVersion, "1"),
        };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, ParentPassportAuthDefaults.Scheme));
    }

    private static JobsyDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new JobsyDbContext(options);
    }

    private static async Task<PupilCode> SeedG78V3CompletedAsync(JobsyDbContext db)
    {
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            City = "C",
            AllowedEmailDomains = "[]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            CreatedAtUtc = DateTime.UtcNow,
        };
        var schoolClass = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            School = school,
            Name = "8",
            Year = 8,
            SchoolYearStart = 2026,
            PupilCount = 30,
            CreatedAtUtc = DateTime.UtcNow,
            QuestionSet = PupilQuestionSet.Groep78,
        };
        var code = new PupilCode
        {
            Id = Guid.NewGuid(),
            SchoolClassId = schoolClass.Id,
            SchoolClass = schoolClass,
            Number = 1,
            CodeLookupHash = "hash",
            CodeProtected = "p",
            Status = PupilCodeStatus.Completed,
            CreatedAtUtc = DateTime.UtcNow,
        };
        var answers = ParentQuestionnaireCatalog.ItemIdsInOrder.ToDictionary(id => id, _ => 3);
        code.Progress = new PupilProgress
        {
            PupilCodeId = code.Id,
            AnswersJson = ParentQuestionnaireAnswersJson.Serialize(answers),
            LikesJson = "[]",
            DislikesJson = "[]",
            PuzzlesJson = "{}",
            QuestionScoringVersion = PupilG78ScoringVersions.V3,
        };
        code.Result = new PupilResult
        {
            PupilCodeId = code.Id,
            SchoolClassId = schoolClass.Id,
            CompletedAtUtc = DateTime.UtcNow,
            ScoringVersion = PupilG78ScoringVersions.V3,
            StoryTemplateVersion = "t",
            CompetenceScoresJson = "{}",
            RiasecScoresJson = "{}",
            ValuesScoresJson = "{}",
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(schoolClass);
        db.PupilCodes.Add(code);
        await db.SaveChangesAsync();
        return code;
    }

    private sealed class FixedParentQuestionnaireGate(bool enabled) : IParentQuestionnaireGate
    {
        public Task<bool> IsEnabledAsync(CancellationToken cancellationToken = default) => Task.FromResult(enabled);
    }
}
