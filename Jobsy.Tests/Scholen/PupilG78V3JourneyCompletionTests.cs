using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Jobsy.Tests.Scholen;

/// <summary>
/// End-to-end: g78-3 (80 vragen) en g78-2 (60) leveren een bereikbaar resultaat met verhaal na vakken.
/// </summary>
public sealed class PupilG78V3JourneyCompletionTests : IClassFixture<RoleFunctionalWebAppFactory>
{
    private readonly RoleFunctionalWebAppFactory _factory;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public PupilG78V3JourneyCompletionTests(RoleFunctionalWebAppFactory factory) => _factory = factory;

    [Theory]
    [InlineData(PupilG78ScoringVersions.V3, 80)]
    [InlineData(PupilG78ScoringVersions.V2, 60)]
    public async Task Full_journey_yields_dit_ben_jij_droombaan_and_passport_story(string scoringVersion, int expectedTotal)
    {
        await EnableSchoolsAndG78ContrastAsync();
        var seed = await SeedOpenClassAsync(scoringVersion);
        using var client = await LoginPupilAsync(_factory, seed);
        await SetJourneyThemeAsync(client);
        await AdvanceGroep78ToVakkenAsync(client, expectedTotal);

        var vakBody = await CompleteVakkenAsync(client);
        Assert.True(vakBody.Complete);
        await FinalizeG78JourneyAsync(client);
        var progressAfter = await client.GetFromJsonAsync<PupilProgressStateDto>("api/pupil/progress", Json);
        Assert.NotNull(progressAfter);
        Assert.True(progressAfter!.Completed);

        var resultResponse = await client.GetAsync("api/pupil/result");
        Assert.Equal(HttpStatusCode.OK, resultResponse.StatusCode);
        var page = await resultResponse.Content.ReadFromJsonAsync<PupilResultPageDto>(Json);
        Assert.NotNull(page);
        Assert.False(string.IsNullOrWhiteSpace(page!.Story.Body));
        Assert.Equal(expectedTotal, page.TotalItems);
        if (scoringVersion == PupilG78ScoringVersions.V3)
        {
            Assert.Contains("Je ", page.Story.Body, StringComparison.Ordinal);
        }

        var dreamResponse = await client.PutAsJsonAsync(
            "api/pupil/dreamjob",
            new PupilDreamJobRequest(Key: "brandweer", DisplayTitle: null));
        Assert.Equal(HttpStatusCode.OK, dreamResponse.StatusCode);

        var passportResponse = await client.GetAsync("api/pupil/passport/g78");
        Assert.Equal(HttpStatusCode.OK, passportResponse.StatusCode);
    }

    private async Task EnableSchoolsAndG78ContrastAsync()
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

    private async Task<SeedInfo> SeedOpenClassAsync(string pinScoringVersion)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();

        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "G78 Journey " + Guid.NewGuid().ToString("N")[..6],
            City = "Naaldwijk",
            AllowedEmailDomains = "[\"journey.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _factory.AdminId
        };
        db.Schools.Add(school);

        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "8B",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 2,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _factory.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();

        var generated = await codes.GenerateAsync(1, cls);
        var plain = codes.Unprotect(generated[0].CodeProtected)!;

        var progress = new PupilProgress
        {
            PupilCodeId = generated[0].Id,
            AnswersJson = "{}",
            CurrentIndex = 0,
            QuestionScoringVersion = pinScoringVersion,
            StartedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            JourneyThemeChosenAtUtc = DateTime.UtcNow
        };
        db.PupilProgresses.Add(progress);
        generated[0].Progress = progress;
        await db.SaveChangesAsync();

        return new SeedInfo(school.Id, cls.Id, generated[0].Id, plain);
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

    private static async Task AdvanceGroep78ToVakkenAsync(HttpClient client, int expectedTotal)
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

            if (progress.Completed)
            {
                Assert.Fail("Journey completed before vakken step.");
            }

            if (progress.NeedsIsland || string.Equals(progress.NextStep, "island", StringComparison.OrdinalIgnoreCase))
            {
                var chips = await client.PutAsJsonAsync(
                    "api/pupil/progress/chips",
                    new PupilChipsRequest(["tekenen", "dieren"], ["voor-de-klas"], null, null));
                Assert.Equal(HttpStatusCode.OK, chips.StatusCode);
                continue;
            }

            if (string.Equals(progress.NextStep, "g78v3-offer", StringComparison.OrdinalIgnoreCase))
            {
                var offer = await client.PostAsJsonAsync(
                    "api/pupil/progress/g78v3-review-offer",
                    new PupilG78V3ReviewChoiceRequest(Accept: false));
                Assert.Equal(HttpStatusCode.OK, offer.StatusCode);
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

        Assert.Fail("Expected vakken step within journey loop.");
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

            if (!string.IsNullOrWhiteSpace(progress.CurrentItemId))
            {
                var answer = await client.PutAsJsonAsync(
                    $"api/pupil/progress/answers/{progress.CurrentItemId}",
                    new PupilAnswerRequest(4));
                Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
                continue;
            }

            var result = await client.GetAsync("api/pupil/result");
            if (result.StatusCode == HttpStatusCode.OK)
            {
                return;
            }
        }

        Assert.Fail("G78 journey did not finalize to a loaded result.");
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
