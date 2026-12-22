using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Jobsy.Tests.Scholen;

/// <summary>
/// g78-3: full 80-item journey, stuck-session rebuild, and result-build error surfacing.
/// </summary>
public sealed class PupilG78V3ResultBuilderEndToEndTests : IClassFixture<RoleFunctionalWebAppFactory>
{
    private readonly RoleFunctionalWebAppFactory _factory;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public PupilG78V3ResultBuilderEndToEndTests(RoleFunctionalWebAppFactory factory) => _factory = factory;

    [Fact]
    public async Task Full_g78v3_session_yields_result_droombaan_and_teacher_klaar()
    {
        await EnableSchoolsAndContrastAsync();
        var seed = await SeedOpenClassAsync(scoringVersion: PupilG78ScoringVersions.V3);
        using var client = await LoginPupilAsync(_factory, seed);
        await SetJourneyThemeAsync(client);
        await PupilG78V3JourneyCompletionTests_AdvanceGroep78ToVakkenAsync(client, 80);
        var vakBody = await CompleteVakkenAsync(client);
        Assert.True(vakBody.Complete);
        await FinalizeG78JourneyAsync(client);

        var resultResponse = await client.GetAsync("api/pupil/result");
        Assert.Equal(HttpStatusCode.OK, resultResponse.StatusCode);
        var page = await resultResponse.Content.ReadFromJsonAsync<PupilResultPageDto>(Json);
        Assert.NotNull(page);
        Assert.False(string.IsNullOrWhiteSpace(page!.Story.Body));

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var code = await db.PupilCodes.AsNoTracking().FirstAsync(c => c.Id == seed.CodeId);
        Assert.Equal(PupilCodeStatus.Completed, code.Status);
        var result = await db.PupilResults.AsNoTracking().FirstAsync(r => r.PupilCodeId == seed.CodeId);
        Assert.Equal(PupilG78ScoringVersions.V3, result.ScoringVersion);
        Assert.Null(result.PersonalityScoresJson);
        Assert.Null(result.CultureScoresJson);
        Assert.Equal(1, await db.PupilResults.CountAsync(r => r.PupilCodeId == seed.CodeId));
    }

    [Fact]
    public async Task New_session_is_g78_4_and_stores_all_four_constructs()
    {
        await EnableSchoolsAndContrastAsync();
        using var factory = _factory.WithWebHostBuilder(b => b.UseSetting("G78ContrastQuestionsEnabled", "true"));
        var seed = await SeedOpenClassAsync(scoringVersion: null, factory);
        using var client = await LoginPupilAsync(factory, seed);
        await SetJourneyThemeAsync(client);
        var first = await client.GetFromJsonAsync<PupilProgressStateDto>("api/pupil/progress", Json);
        Assert.Equal("9401", first!.CurrentItemId);

        await PupilG78V3JourneyCompletionTests_AdvanceGroep78ToVakkenAsync(client, 80);
        Assert.True((await CompleteVakkenAsync(client)).Complete);
        await FinalizeG78JourneyAsync(client);

        var resultResponse = await client.GetAsync("api/pupil/result");
        Assert.Equal(HttpStatusCode.OK, resultResponse.StatusCode);
        var page = await resultResponse.Content.ReadFromJsonAsync<PupilResultPageDto>(Json);
        Assert.False(string.IsNullOrWhiteSpace(page!.Story.Body));
        Assert.DoesNotContain('%', page.Story.Body);

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var progress = await db.PupilProgresses.AsNoTracking().FirstAsync(p => p.PupilCodeId == seed.CodeId);
        Assert.Equal(PupilG78ScoringVersions.V4, progress.QuestionScoringVersion);
        var result = await db.PupilResults.AsNoTracking().FirstAsync(r => r.PupilCodeId == seed.CodeId);
        Assert.Equal(PupilG78ScoringVersions.V4, result.ScoringVersion);
        Assert.Equal(5, JsonDocument.Parse(result.PersonalityScoresJson!).RootElement.EnumerateObject().Count());
        var riasec = JsonSerializer.Deserialize<Jobsy.Core.Rules.RiasecScores>(result.RiasecScoresJson!, Json)!;
        Assert.All([riasec.Realistic, riasec.Investigative, riasec.Artistic, riasec.Social, riasec.Enterprising, riasec.Conventional], score => Assert.Equal(75, score));
        Assert.Equal(6, JsonDocument.Parse(result.CompetenceScoresJson!).RootElement.EnumerateObject().Count());
        Assert.Equal(4, JsonDocument.Parse(result.CultureScoresJson!).RootElement.EnumerateObject().Count());
        Assert.NotNull(result.TopCulture);
    }

    [Fact]
    public async Task Stuck_session_without_pinned_version_rebuilds_on_progress_read()
    {
        await EnableSchoolsAndContrastAsync();
        var seed = await SeedStuckG78V3SessionAsync();
        using var client = await LoginPupilAsync(_factory, seed);

        var progress = await client.GetFromJsonAsync<PupilProgressStateDto>("api/pupil/progress", Json);
        Assert.NotNull(progress);
        Assert.False(progress!.ResultBuildFailed);

        var resultResponse = await client.GetAsync("api/pupil/result");
        Assert.Equal(HttpStatusCode.OK, resultResponse.StatusCode);

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var code = await db.PupilCodes.AsNoTracking().FirstAsync(c => c.Id == seed.CodeId);
        Assert.Equal(PupilCodeStatus.Completed, code.Status);
        Assert.Equal(PupilG78ScoringVersions.V3, await db.PupilProgresses.AsNoTracking()
            .Where(p => p.PupilCodeId == seed.CodeId)
            .Select(p => p.QuestionScoringVersion)
            .FirstAsync());
    }

    [Fact]
    public async Task Builder_failure_sets_result_build_failed_and_blocks_completed_flag()
    {
        await EnableSchoolsAndContrastAsync();
        var fail = new PupilResultSelfHealTests_FailCountResultBuilder(int.MaxValue);
        using var factory = CreateFactory(fail);
        var seed = await SeedStuckG78V3SessionAsync(factory);
        using var client = await LoginPupilAsync(factory, seed);

        var progress = await client.GetFromJsonAsync<PupilProgressStateDto>("api/pupil/progress", Json);
        Assert.NotNull(progress);
        Assert.True(progress!.ResultBuildFailed);
        Assert.False(progress.Completed);
        Assert.Equal(PupilCodeStatus.InProgress, progress.Status);

        var resultResponse = await client.GetAsync("api/pupil/result");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, resultResponse.StatusCode);
        var err = await resultResponse.Content.ReadFromJsonAsync<PupilErrorDto>(Json);
        Assert.Equal("result_build_failed", err!.Error);
    }

    private WebApplicationFactory<Jobsy.Api.ApiAssemblyMarker> CreateFactory(
        PupilResultSelfHealTests_FailCountResultBuilder failState)
    {
        _ = _factory.CreateClient();
        return _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IPupilResultBuilder>();
                services.AddScoped<IPupilResultBuilder>(sp =>
                {
                    var real = ActivatorUtilities.CreateInstance<PupilResultBuilder>(sp);
                    return new PupilResultSelfHealTests_ThrowingThenRealResultBuilder(failState, real);
                });
            });
        });
    }

    private async Task EnableSchoolsAndContrastAsync()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (row is null)
        {
            row = new PlatformFeatureSettings
            {
                Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"),
                SchoolsEnabled = true,
                G78ContrastQuestionsEnabled = true
            };
            db.PlatformFeatureSettings.Add(row);
        }
        else
        {
            row.SchoolsEnabled = true;
            row.G78ContrastQuestionsEnabled = true;
        }

        await db.SaveChangesAsync();
    }

    private async Task<SeedInfo> SeedOpenClassAsync(
        string? scoringVersion,
        WebApplicationFactory<Jobsy.Api.ApiAssemblyMarker>? factory = null)
    {
        await using var scope = (factory ?? _factory).Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();

        var (school, cls, codeRow, plain) = await SeedClassCoreAsync(db, codes, _factory.AdminId);
        var progress = new PupilProgress
        {
            PupilCodeId = codeRow.Id,
            AnswersJson = "{}",
            CurrentIndex = 0,
            QuestionScoringVersion = scoringVersion,
            StartedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            JourneyThemeChosenAtUtc = DateTime.UtcNow
        };
        db.PupilProgresses.Add(progress);
        codeRow.Progress = progress;
        await db.SaveChangesAsync();
        return new SeedInfo(school.Id, cls.Id, codeRow.Id, plain);
    }

    private async Task<SeedInfo> SeedStuckG78V3SessionAsync(
        WebApplicationFactory<Jobsy.Api.ApiAssemblyMarker>? factory = null)
    {
        factory ??= _factory;
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();

        var (school, cls, codeRow, plain) = await SeedClassCoreAsync(db, codes, _factory.AdminId);
        var bank = new PupilQuestionBankG78V3();
        var answers = bank.AllItems.ToDictionary(i => i.Id, _ => 4);
        var vakJson = PupilVakScores.Serialize(
            PupilVakScores.AllSubjectKeys.ToDictionary(k => k, _ => (4, 4)));

        var progress = new PupilProgress
        {
            PupilCodeId = codeRow.Id,
            AnswersJson = JsonSerializer.Serialize(answers),
            CurrentIndex = bank.AllItems.Count,
            QuestionScoringVersion = null,
            VakScoresJson = vakJson,
            ChipsSavedAtUtc = DateTime.UtcNow,
            G78V3FlowJson = PupilG78V3FlowState.Serialize(PupilG78V3FlowState.Empty with { ReviewSkipped = true, ReviewOffered = true }),
            StartedAtUtc = DateTime.UtcNow.AddMinutes(-30),
            UpdatedAtUtc = DateTime.UtcNow,
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            JourneyThemeChosenAtUtc = DateTime.UtcNow
        };
        db.PupilProgresses.Add(progress);
        codeRow.Progress = progress;
        codeRow.Status = PupilCodeStatus.InProgress;
        await db.SaveChangesAsync();
        return new SeedInfo(school.Id, cls.Id, codeRow.Id, plain);
    }

    private static async Task<(School school, SchoolClass cls, PupilCode code, string plain)> SeedClassCoreAsync(
        JobsyDbContext db,
        IPupilCodeService codes,
        Guid adminId)
    {
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "G78V3 Result " + Guid.NewGuid().ToString("N")[..6],
            City = "Naaldwijk",
            AllowedEmailDomains = "[\"g78v3result.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = adminId
        };
        db.Schools.Add(school);

        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "8C",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 1,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = adminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();

        var generated = await codes.GenerateAsync(1, cls);
        var plain = codes.Unprotect(generated[0].CodeProtected)!;
        return (school, cls, generated[0], plain);
    }

    private static async Task<HttpClient> LoginPupilAsync(
        WebApplicationFactory<Jobsy.Api.ApiAssemblyMarker> factory,
        SeedInfo seed)
    {
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var login = await client.PostAsJsonAsync("api/pupil/login", new PupilLoginRequest(
            seed.SchoolId, seed.ClassId, seed.PlainCode));
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        return client;
    }

    private static async Task SetJourneyThemeAsync(HttpClient client)
    {
        var theme = await client.PutAsJsonAsync(
            "api/pupil/progress/journey-theme",
            new PupilJourneyThemeRequest(PupilJourneyTheme.ZeeExpeditie));
        Assert.Equal(HttpStatusCode.OK, theme.StatusCode);
    }

    private static async Task PupilG78V3JourneyCompletionTests_AdvanceGroep78ToVakkenAsync(HttpClient client, int expectedTotal)
    {
        for (var step = 0; step < 250; step++)
        {
            await CompletePendingPuzzleAsync(client);
            var progress = await client.GetFromJsonAsync<PupilProgressStateDto>("api/pupil/progress", Json);
            Assert.NotNull(progress);
            Assert.Equal(expectedTotal, progress!.TotalItems);
            if (string.Equals(progress.NextStep, "vakken", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (string.Equals(progress.NextStep, "g78v3-offer", StringComparison.OrdinalIgnoreCase))
            {
                var offer = await client.PostAsJsonAsync(
                    "api/pupil/progress/g78v3-review-offer",
                    new PupilG78V3ReviewChoiceRequest(Accept: false));
                Assert.Equal(HttpStatusCode.OK, offer.StatusCode);
                continue;
            }

            if (progress.NeedsIsland || string.Equals(progress.NextStep, "island", StringComparison.OrdinalIgnoreCase))
            {
                var chips = await client.PutAsJsonAsync(
                    "api/pupil/progress/chips",
                    new PupilChipsRequest(["tekenen", "dieren"], ["voor-de-klas"], null, null));
                Assert.Equal(HttpStatusCode.OK, chips.StatusCode);
                continue;
            }

            if (string.Equals(progress.NextStep, "puzzle", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            Assert.False(string.IsNullOrWhiteSpace(progress.CurrentItemId));
            var answer = await client.PutAsJsonAsync(
                $"api/pupil/progress/answers/{progress.CurrentItemId}",
                new PupilAnswerRequest(4));
            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        }

        Assert.Fail("Expected vakken step.");
    }

    private static async Task CompletePendingPuzzleAsync(HttpClient client)
    {
        var progress = await client.GetFromJsonAsync<PupilProgressStateDto>("api/pupil/progress", Json);
        if (progress is null || !string.Equals(progress.NextStep, "puzzle", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(progress.NextPuzzleKey))
        {
            return;
        }

        var done = await client.PutAsJsonAsync(
            $"api/pupil/progress/puzzles/{Uri.EscapeDataString(progress.NextPuzzleKey)}",
            new PupilPuzzleRequest("done"));
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
    }

    private static async Task FinalizeG78JourneyAsync(HttpClient client)
    {
        for (var attempt = 0; attempt < 12; attempt++)
        {
            var progress = await client.GetFromJsonAsync<PupilProgressStateDto>("api/pupil/progress", Json);
            Assert.NotNull(progress);
            if (progress!.Completed)
            {
                return;
            }

            if (string.Equals(progress.NextStep, "g78v3-offer", StringComparison.OrdinalIgnoreCase))
            {
                var offer = await client.PostAsJsonAsync(
                    "api/pupil/progress/g78v3-review-offer",
                    new PupilG78V3ReviewChoiceRequest(Accept: false));
                Assert.Equal(HttpStatusCode.OK, offer.StatusCode);
                continue;
            }

            var result = await client.GetAsync("api/pupil/result");
            if (result.StatusCode == HttpStatusCode.OK)
            {
                return;
            }
        }

        Assert.Fail("G78 journey did not finalize.");
    }

    private static async Task<PupilVakScoresResponse> CompleteVakkenAsync(HttpClient client)
    {
        var inputs = PupilVakScores.AllSubjectKeys
            .Select(k => new PupilVakScoreInput(k, 4, 4))
            .ToList();
        var response = await client.PutAsJsonAsync(
            "api/pupil/progress/vakscores",
            new PupilVakScoresRequest(inputs));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PupilVakScoresResponse>(Json);
        Assert.NotNull(body);
        return body!;
    }

    private sealed record SeedInfo(Guid SchoolId, Guid ClassId, Guid CodeId, string PlainCode);
}

/// <summary>Expose self-heal test doubles to g78v3 result tests (same assembly).</summary>
internal sealed class PupilResultSelfHealTests_FailCountResultBuilder
{
    private int _remaining;
    public PupilResultSelfHealTests_FailCountResultBuilder(int failTimes) => _remaining = failTimes;
    public bool ShouldFail()
    {
        if (_remaining <= 0)
        {
            return false;
        }

        _remaining--;
        return true;
    }
}

internal sealed class PupilResultSelfHealTests_ThrowingThenRealResultBuilder : IPupilResultBuilder
{
    private readonly PupilResultSelfHealTests_FailCountResultBuilder _state;
    private readonly IPupilResultBuilder _inner;

    public PupilResultSelfHealTests_ThrowingThenRealResultBuilder(
        PupilResultSelfHealTests_FailCountResultBuilder state,
        IPupilResultBuilder inner)
    {
        _state = state;
        _inner = inner;
    }

    public Task BuildAsync(Guid pupilCodeId, CancellationToken cancellationToken = default)
    {
        if (_state.ShouldFail())
        {
            throw new InvalidOperationException("Simulated pupil result builder failure.");
        }

        return _inner.BuildAsync(pupilCodeId, cancellationToken);
    }
}
