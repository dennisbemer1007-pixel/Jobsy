using System.Globalization;
using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using F = Jobsy.Tests.Scholen.ParentQuestionnaireFixtures;

namespace Jobsy.Tests.Scholen;

public sealed class ParentQuestionnaireServiceTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Reading_never_stores_anything()
    {
        await using var db = CreateDb();
        var parent = Parent(await SeedAsync(db, F.V4(PupilG78V4Fixtures.Maker())));
        var service = Service(db);

        Assert.Equal((true, 21, 0, 1), await StatusAsync(service, parent));
        Assert.NotNull(await service.GetQuestionAsync(parent, 1, "nl", Ct));
        Assert.Null(await service.GetComparisonAsync(parent, "nl", Ct));
        Assert.Empty(db.PupilParentObserverAnswers);
    }

    [Theory]
    [InlineData(4, 21)]
    [InlineData(3, 20)]
    public async Task Comparison_appears_after_the_last_question(int version, int questions)
    {
        await using var db = CreateDb();
        var parent = Parent(await SeedAsync(db, version == 4 ? F.V4(PupilG78V4Fixtures.Maker()) : F.V3()));
        var service = Service(db);

        for (var number = 1; number <= questions; number++)
        {
            Assert.Null(await service.GetComparisonAsync(parent, "nl", Ct));
            var question = await service.GetQuestionAsync(parent, number, "nl", Ct);
            Assert.Equal((number, questions, (int?)null, 5), (question!.Number, question.Total, question.CurrentAnswer, question.Options.Count));
            Assert.NotNull(await service.SaveAnswerAsync(parent, number, 4, Ct));
        }

        Assert.Equal((true, questions, questions, null), await StatusAsync(service, parent));
        Assert.Equal(questions, (await service.GetComparisonAsync(parent, "nl", Ct))!.Items.Count);
        Assert.Equal(4, (await service.GetQuestionAsync(parent, 1, "en", Ct))!.CurrentAnswer);
        Assert.Single(db.PupilParentObserverAnswers);

        Assert.True(await service.EraseAsync(parent, Ct));
        Assert.Empty(db.PupilParentObserverAnswers);
        Assert.Null(await service.GetComparisonAsync(parent, "nl", Ct));
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(22, 3)]
    [InlineData(1, 0)]
    [InlineData(1, 6)]
    public async Task Unknown_question_or_answer_is_refused(int number, int value)
    {
        await using var db = CreateDb();
        var parent = Parent(await SeedAsync(db, F.V4(PupilG78V4Fixtures.Maker())));
        Assert.Null(await Service(db).SaveAnswerAsync(parent, number, value, Ct));
        Assert.Empty(db.PupilParentObserverAnswers);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task Nothing_is_there_while_a_flag_is_off(bool questionnaire, bool passport)
    {
        await using var db = CreateDb();
        var code = await SeedAsync(db, F.V4(PupilG78V4Fixtures.Maker()), answered: true);
        var parent = Parent(code);
        var service = new ParentQuestionnaireService(db, new Features(questionnaire, passport));

        Assert.Null(await service.GetStatusAsync(parent, Ct));
        Assert.Null(await service.GetQuestionAsync(parent, 1, "nl", Ct));
        Assert.Null(await service.SaveAnswerAsync(parent, 1, 3, Ct));
        Assert.Null(await service.GetComparisonAsync(parent, "nl", Ct));
        Assert.Null(await service.FindComparisonAsync(code, "nl", Ct));
        Assert.False(await service.EraseAsync(parent, Ct));
    }

    [Fact]
    public async Task Older_versions_of_the_questions_have_no_parent_questions()
    {
        await using var db = CreateDb();
        var code = F.V3();
        code.Result!.ScoringVersion = PupilG78ScoringVersions.V2;
        Assert.Equal((false, 0, 0, null), await StatusAsync(Service(db), Parent(await SeedAsync(db, code))));
    }

    [Fact]
    public async Task Session_with_an_old_parent_code_or_past_its_end_reads_nothing()
    {
        await using var db = CreateDb();
        var code = await SeedAsync(db, F.V4(PupilG78V4Fixtures.Maker()), answered: true);
        var service = Service(db);
        Assert.NotNull(await service.GetComparisonAsync(Parent(code), "nl", Ct));

        Assert.Null(await service.GetComparisonAsync(Parent(code, version: code.ParentCodeVersion + 1), "nl", Ct));
        Assert.Null(await service.GetStatusAsync(Parent(code, hours: -1), Ct));
        Assert.Null(await service.GetStatusAsync(new ClaimsPrincipal(new ClaimsIdentity()), Ct));
    }

    [Fact]
    public async Task New_parent_never_sees_answers_given_with_an_older_code()
    {
        await using var db = CreateDb();
        var code = await SeedAsync(db, F.V4(PupilG78V4Fixtures.Maker()), answered: true);
        code.ParentCodeVersion++;
        await db.SaveChangesAsync(Ct);

        var service = Service(db);
        Assert.Equal((true, 21, 0, 1), await StatusAsync(service, Parent(code)));
        Assert.Null(await service.GetComparisonAsync(Parent(code), "nl", Ct));
        Assert.Equal((true, 21, 1, 2), Values((await service.SaveAnswerAsync(Parent(code), 1, 5, Ct))!));
    }

    [Fact]
    public async Task New_codes_remove_the_parent_answers()
    {
        await using var db = CreateDb();
        var codes = new PupilCodeService(
            db,
            DataProtectionProvider.Create("parent-questionnaire-tests"),
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Scholen:CodeHmacKey"] = "test-hmac-key-for-scholen-unit-tests" }).Build(),
            new DevelopmentHost());

        var reset = await SeedAsync(db, F.V4(PupilG78V4Fixtures.Maker()), answered: true);
        await codes.ResetParentCodeAsync(reset, Ct);
        Assert.Empty(db.PupilParentObserverAnswers);

        var replaced = await SeedAsync(db, F.V4(PupilG78V4Fixtures.QuietHelper()), answered: true);
        await codes.ReplaceAsync(replaced, Ct);
        Assert.Empty(db.PupilParentObserverAnswers);
    }

    private static ParentQuestionnaireService Service(JobsyDbContext db) => new(db, new Features(true, true));

    private static async Task<(bool, int, int, int?)> StatusAsync(ParentQuestionnaireService service, ClaimsPrincipal parent)
        => Values((await service.GetStatusAsync(parent, Ct))!);

    private static (bool, int, int, int?) Values(Core.Contracts.Scholen.ParentQuestionnaireStatusDto s)
        => (s.Available, s.Total, s.Answered, s.NextNumber);

    private static ClaimsPrincipal Parent(PupilCode code, int? version = null, int hours = 2) => new(new ClaimsIdentity(
        [
            new Claim(ParentPassportClaimTypes.PupilCodeId, code.Id.ToString("D")),
            new Claim(ParentPassportClaimTypes.AccessExpiresUtc, DateTimeOffset.UtcNow.AddHours(hours).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture)),
            new Claim(ParentPassportClaimTypes.ParentCodeVersion, (version ?? code.ParentCodeVersion).ToString(CultureInfo.InvariantCulture)),
        ],
        ParentPassportAuthDefaults.Scheme));

    private static async Task<PupilCode> SeedAsync(JobsyDbContext db, PupilCode code, bool answered = false)
    {
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "Demo OBS",
            City = "Delft",
            AllowedEmailDomains = "[]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            CreatedAtUtc = DateTime.UtcNow,
        };
        code.SchoolClass!.School = school;
        code.SchoolClass.SchoolId = school.Id;
        code.SchoolClassId = code.SchoolClass.Id;
        code.Result!.SchoolClassId = code.SchoolClass.Id;
        db.PupilCodes.Add(code);
        if (answered)
        {
            db.PupilParentObserverAnswers.Add(new PupilParentObserverAnswers
            {
                PupilCodeId = code.Id,
                ParentCodeVersion = code.ParentCodeVersion,
                AnswersJson = System.Text.Json.JsonSerializer.Serialize(F.ParentSees(code)),
            });
        }

        await db.SaveChangesAsync(Ct);
        return code;
    }

    private static JobsyDbContext CreateDb() => new(
        new DbContextOptionsBuilder<JobsyDbContext>().UseInMemoryDatabase("ParentQuestionnaire-" + Guid.NewGuid()).Options);

    private sealed class Features(bool questionnaire, bool passport) : IPlatformFeatureService
    {
        public Task<PlatformFeatureSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new PlatformFeatureSnapshot(
                false,
                false,
                "https://lobsy.nl",
                DateTime.UtcNow,
                SchoolsEnabled: true,
                PupilPassportV2Enabled: passport,
                ParentQuestionnaireEnabled: questionnaire));

        public Task<PlatformFeatureSnapshot> UpdateAsync(PlatformFeatureUpdate update, CancellationToken cancellationToken = default)
            => GetAsync(cancellationToken);
    }

    private sealed class DevelopmentHost : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Tests";
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
