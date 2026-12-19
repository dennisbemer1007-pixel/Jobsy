using System.Security.Claims;
using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Infrastructure.Scholen.Passport;
using Jobsy.Web.Localization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace Jobsy.Tests.Scholen;

public sealed class ParentPassportServiceTests
{
    [Fact]
    public async Task OpenSession_uses_CreatedAtUtc_for_thirty_day_window()
    {
        await using var scope = CreateScope(out var db, out var service, out var codes);
        var schoolClass = await SeedClassAsync(db);
        var created = await codes.GenerateAsync(1, schoolClass);
        var code = created[0];
        code.Status = PupilCodeStatus.Completed;
        code.Result = MinimalResult(code, schoolClass.Id);
        code.CreatedAtUtc = DateTime.UtcNow.AddDays(-31);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var (pupilPlain, parentPlain) = ParentPlains(codes, code);
        var (ok, _, status) = await service.OpenSessionAsync(
            PupilCodeFormat.Display(pupilPlain),
            ParentCodeFormat.Display(parentPlain));
        Assert.Null(ok);
        Assert.Equal(404, status);
    }

    [Fact]
    public async Task OpenSession_accepts_completed_code_within_window()
    {
        await using var scope = CreateScope(out var db, out var service, out var codes);
        var schoolClass = await SeedClassAsync(db);
        var created = await codes.GenerateAsync(1, schoolClass);
        var code = created[0];
        code.Status = PupilCodeStatus.Completed;
        code.Result = MinimalResult(code, schoolClass.Id);
        code.CreatedAtUtc = DateTime.UtcNow.AddDays(-5);
        await db.SaveChangesAsync();

        var (pupilPlain, parentPlain) = ParentPlains(codes, code);
        var (ok, _, status) = await service.OpenSessionAsync(
            PupilCodeFormat.Display(pupilPlain),
            ParentCodeFormat.Display(parentPlain));
        Assert.Equal(200, status);
        Assert.NotNull(ok);
        Assert.Equal(code.Id, ok!.PupilCodeId);
    }

    [Fact]
    public void Ouder_copy_is_nl_en_without_em_dash_or_exclamation()
    {
        var nl = new Dictionary<string, string>(StringComparer.Ordinal);
        var en = new Dictionary<string, string>(StringComparer.Ordinal);
        var pl = new Dictionary<string, string>(StringComparer.Ordinal);
        var ro = new Dictionary<string, string>(StringComparer.Ordinal);
        var ar = new Dictionary<string, string>(StringComparer.Ordinal);
        UiStringsOuder.MergeAll(nl, en, pl, ro, ar);
        foreach (var value in nl.Values.Concat(en.Values))
        {
            Assert.DoesNotContain('—', value);
            Assert.DoesNotContain('!', value);
            Assert.DoesNotContain('%', value);
        }
    }

    [Fact]
    public void TestAnswers_dto_json_has_no_likert_values_or_scores()
    {
        var def = new PupilQuestionSetRegistry().Get(PupilQuestionSet.Groep78);
        var first = def.Bank.AllItems[0];
        var json = JsonSerializer.Serialize(new Dictionary<string, int> { [first.Id] = 4 });
        var dto = ParentPassportAnswersBuilder.Build(def, json);
        var serialized = JsonSerializer.Serialize(dto);
        Assert.DoesNotContain("AnswersJson", serialized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"4\"", serialized, StringComparison.Ordinal);
        Assert.DoesNotContain("score", serialized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("percent", serialized, StringComparison.OrdinalIgnoreCase);
        Assert.True(dto.Enabled);
        Assert.Single(dto.Sections[0].Items);
        Assert.Equal(first.TextKey, dto.Sections[0].Items[0].QuestionTextKey);
        Assert.Equal("Leerling.Answer.Quite", dto.Sections[0].Items[0].AnswerLabelKey);
    }

    [Fact]
    public async Task BuildAnswersPdfAsync_returns_pdf_for_completed_g78_code()
    {
        await using var scope = CreateScope(out var db, out var service, out var codes);
        var schoolClass = await SeedClassAsync(db);
        schoolClass.QuestionSet = PupilQuestionSet.Groep78;
        await db.SaveChangesAsync();
        var created = await codes.GenerateAsync(1, schoolClass);
        var code = created[0];
        code.Status = PupilCodeStatus.Completed;
        code.Result = MinimalResult(code, schoolClass.Id);
        var def = new PupilQuestionSetRegistry().Get(PupilQuestionSet.Groep78);
        var item = def.Bank.AllItems[0];
        db.PupilProgresses.Add(new PupilProgress
        {
            PupilCodeId = code.Id,
            AnswersJson = JsonSerializer.Serialize(new Dictionary<string, int> { [item.Id] = 5 }),
            LikesJson = "[]",
            DislikesJson = "[]",
            PuzzlesJson = "{}",
            StartedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            CompletedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var principal = service.CreatePrincipal(new ParentPassportSessionDto(
            code.Id,
            DateTimeOffset.UtcNow.AddDays(1).ToUnixTimeSeconds(),
            code.ParentCodeVersion));
        var (bytes, fileName, _, status) = await service.BuildAnswersPdfAsync(principal, "nl");
        Assert.Equal(200, status);
        Assert.NotNull(bytes);
        Assert.True(bytes!.Length > 1000);
        Assert.StartsWith("lobsy-testantwoorden-", fileName, StringComparison.Ordinal);
        Assert.EndsWith(".pdf", fileName, StringComparison.Ordinal);
    }

    [Fact]
    public void Answers_pdf_model_has_no_percent_sign_in_copy()
    {
        var def = new PupilQuestionSetRegistry().Get(PupilQuestionSet.Groep78);
        var item = def.Bank.AllItems[0];
        var json = JsonSerializer.Serialize(new Dictionary<string, int> { [item.Id] = 3 });
        var model = ParentPassportAnswersPdfModelBuilder.Build(
            def,
            json,
            "nl",
            "1A",
            "School",
            "ABCD-1234",
            DateTime.UtcNow);
        Assert.True(model.Enabled);
        Assert.DoesNotContain('%', model.Intro);
        Assert.DoesNotContain('%', model.Footer);
        Assert.Contains("Gekozen antwoord", model.AnswerLabel, StringComparison.Ordinal);
    }

    private static ServiceProvider CreateScope(
        out JobsyDbContext db,
        out ParentPassportService service,
        out PupilCodeService codes)
    {
        var services = new ServiceCollection();
        var context = CreateDb();
        db = context;
        var codeService = CreateCodeService(context);
        services.AddSingleton(context);
        services.AddSingleton(codeService);
        services.AddSingleton<IPupilStoryRenderer, PupilStoryRenderer>();
        services.AddSingleton<PupilPassportPdfModelBuilder>();
        services.AddSingleton<IPupilPassportPdfService, PupilPassportPdfService>();
        services.AddSingleton<IParentPassportAnswersPdfService, ParentPassportAnswersPdfService>();
        services.AddSingleton<IPlatformFeatureService, FixedFeatures>();
        services.AddSingleton<IPupilQuestionSetRegistry, PupilQuestionSetRegistry>();
        services.AddSingleton(_ => new ParentPassportService(
            context,
            codeService,
            _.GetRequiredService<PupilPassportPdfModelBuilder>(),
            _.GetRequiredService<IPupilPassportPdfService>(),
            _.GetRequiredService<IParentPassportAnswersPdfService>(),
            _.GetRequiredService<IPupilQuestionSetRegistry>(),
            _.GetRequiredService<IPlatformFeatureService>(),
            new ParentPassportLoginProtection(),
            new StubParentQuestionnaire(),
            TimeProvider.System));
        var sp = services.BuildServiceProvider();
        service = sp.GetRequiredService<ParentPassportService>();
        codes = codeService;
        return sp;
    }

    [Fact]
    public async Task OpenSession_wrong_parent_code_counts_failure()
    {
        await using var scope = CreateScope(out var db, out var service, out var codes);
        var schoolClass = await SeedClassAsync(db);
        var created = await codes.GenerateAsync(1, schoolClass);
        var code = created[0];
        code.Status = PupilCodeStatus.Completed;
        code.Result = MinimalResult(code, schoolClass.Id);
        await db.SaveChangesAsync();

        var (pupilPlain, parentPlain) = ParentPlains(codes, code);
        var wrong = parentPlain[0] == 'A' ? "BBBBBBBB" : "AAAAAAAA";
        var (ok, _, status) = await service.OpenSessionAsync(
            PupilCodeFormat.Display(pupilPlain),
            ParentCodeFormat.Display(wrong));
        Assert.Null(ok);
        Assert.Equal(404, status);
    }

    [Fact]
    public async Task OpenSession_rejects_stale_parent_code_version_on_resolve()
    {
        await using var scope = CreateScope(out var db, out var service, out var codes);
        var schoolClass = await SeedClassAsync(db);
        var created = await codes.GenerateAsync(1, schoolClass);
        var code = created[0];
        code.Status = PupilCodeStatus.Completed;
        code.Result = MinimalResult(code, schoolClass.Id);
        await db.SaveChangesAsync();

        var principal = service.CreatePrincipal(new ParentPassportSessionDto(
            code.Id,
            DateTimeOffset.UtcNow.AddDays(1).ToUnixTimeSeconds(),
            ParentCodeVersion: 1));
        code.ParentCodeVersion = 2;
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var (_, error, status) = await service.GetG78PassportWebAsync(principal, "nl");
        Assert.NotNull(error);
        Assert.Equal(404, status);
    }

    private static (string PupilPlain, string ParentPlain) ParentPlains(PupilCodeService codes, PupilCode code)
    {
        var pupil = codes.Unprotect(code.CodeProtected)!;
        var parent = codes.UnprotectParent(code.ParentCodeProtected)!;
        Assert.NotNull(parent);
        return (pupil, parent);
    }

    private static PupilResult MinimalResult(PupilCode code, Guid classId)
        => new()
        {
            PupilCodeId = code.Id,
            SchoolClassId = classId,
            CompletedAtUtc = DateTime.UtcNow,
            ScoringVersion = "test",
            StoryTemplateVersion = "test"
        };

    private static PupilCodeService CreateCodeService(JobsyDbContext db)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Scholen:CodeHmacKey"] = "test-hmac-key-for-scholen-unit-tests"
            })
            .Build();
        var env = new FakeHostEnvironment();
        var dp = DataProtectionProvider.Create(Path.Combine(Path.GetTempPath(), "scholen-dp-" + Guid.NewGuid()));
        return new PupilCodeService(db, dp, config, env);
    }

    private static async Task<SchoolClass> SeedClassAsync(JobsyDbContext db)
    {
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "T",
            City = "C",
            AllowedEmailDomains = "[]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            CreatedAtUtc = DateTime.UtcNow
        };
        var sc = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            School = school,
            Name = "1A",
            Year = 1,
            SchoolYearStart = 2026,
            PupilCount = 40,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(sc);
        await db.SaveChangesAsync();
        return sc;
    }

    private static JobsyDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseInMemoryDatabase("ParentPassport-" + Guid.NewGuid())
            .Options;
        return new JobsyDbContext(options);
    }

    private sealed class FixedFeatures : IPlatformFeatureService
    {
        public Task<PlatformFeatureSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new PlatformFeatureSnapshot(
                false,
                false,
                "https://lobsy.nl",
                DateTime.UtcNow,
                SchoolsEnabled: true,
                PupilPassportV2Enabled: true));

        public Task<PlatformFeatureSnapshot> UpdateAsync(
            PlatformFeatureUpdate update,
            CancellationToken cancellationToken = default)
            => GetAsync(cancellationToken);
    }

    private sealed class FakeHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Tests";
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    private sealed class StubParentQuestionnaire : IParentQuestionnaireService
    {
        public Task<ParentQuestionnairePortalDto?> BuildPortalStatusAsync(PupilCode code, CancellationToken cancellationToken = default)
            => Task.FromResult<ParentQuestionnairePortalDto?>(null);

        public Task<(ParentQuestionnaireQuestionDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetQuestionAsync(
            ClaimsPrincipal parent,
            int displayNumber,
            string? language,
            CancellationToken cancellationToken = default)
            => Task.FromResult<(ParentQuestionnaireQuestionDto?, ParentPassportErrorDto?, int)>((null, null, 404));

        public Task<(bool Ok, ParentPassportErrorDto? Error, int StatusCode)> SaveAnswerAsync(
            ClaimsPrincipal parent,
            int displayNumber,
            int answer,
            CancellationToken cancellationToken = default)
            => Task.FromResult((false, (ParentPassportErrorDto?)null, 404));

        public Task<(ParentQuestionnaireComparisonPortalDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetComparisonAsync(
            ClaimsPrincipal parent,
            string? displayName,
            string? language,
            CancellationToken cancellationToken = default)
            => Task.FromResult<(ParentQuestionnaireComparisonPortalDto?, ParentPassportErrorDto?, int)>((null, null, 404));

        public Task<(byte[]? Bytes, string? FileName, ParentPassportErrorDto? Error, int StatusCode)> BuildConversationPdfAsync(
            ClaimsPrincipal parent,
            string? displayName,
            string? language,
            CancellationToken cancellationToken = default)
            => Task.FromResult<(byte[]?, string?, ParentPassportErrorDto?, int)>((null, null, null, 404));

        public Task<(bool Ok, ParentPassportErrorDto? Error, int StatusCode)> RestartAsync(
            ClaimsPrincipal parent,
            CancellationToken cancellationToken = default)
            => Task.FromResult((false, (ParentPassportErrorDto?)null, 404));
    }
}
