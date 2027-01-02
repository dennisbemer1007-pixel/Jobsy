using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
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

public sealed class PupilG78FeedbackTests : IClassFixture<RoleFunctionalWebAppFactory>
{
    private readonly RoleFunctionalWebAppFactory _factory;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public PupilG78FeedbackTests(RoleFunctionalWebAppFactory factory) => _factory = factory;

    [Fact]
    public async Task Anonymous_feedback_tables_have_no_pupil_identifiers()
    {
        var feedbackProps = typeof(AnonymousPupilFeedback).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain("PupilCodeId", feedbackProps);
        Assert.DoesNotContain("CreatedAtUtc", feedbackProps);

        await using var scope = _factory.Services.CreateAsyncScope();
        var ctx = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var entityType = ctx.Model.FindEntityType(typeof(AnonymousPupilFeedback));
        Assert.NotNull(entityType);
        Assert.Empty(entityType.GetForeignKeys());
    }

    [Fact]
    public async Task Skip_marks_feedback_given_without_storing_row()
    {
        var client = await LoginCompletedPupilAsync();
        var skip = await client.PostAsJsonAsync("api/pupil/feedback/skip", new { });
        Assert.Equal(HttpStatusCode.OK, skip.StatusCode);

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        Assert.Equal(0, await db.AnonymousPupilFeedbacks.CountAsync());
        var progress = await client.GetFromJsonAsync<PupilProgressStateDto>("api/pupil/progress", Json);
        Assert.True(progress!.FeedbackGegeven);
    }

    [Fact]
    public async Task Submit_persists_anonymous_school_and_week()
    {
        var client = await LoginCompletedPupilAsync();
        var body = new PupilG78FeedbackSubmitRequest(
            4,
            PupilG78FeedbackConstants.LengthPreciesGoed,
            PupilG78FeedbackConstants.RecognitionJa,
            [new PupilG78FeedbackPartSubmitDto("koraalrif", PupilG78FeedbackConstants.FunLeuk, false)],
            "Leuk platform");
        var response = await client.PostAsJsonAsync("api/pupil/feedback", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.AnonymousPupilFeedbacks.Include(f => f.Parts).SingleAsync();
        Assert.True(row.IsoYear >= 2020);
        Assert.True(row.IsoWeek is >= 1 and <= 53);
        Assert.NotEqual(Guid.Empty, row.SchoolId);
        Assert.False(string.IsNullOrWhiteSpace(row.TestVersion));
        Assert.Contains(row.Parts, p => p.PartKey == "koraalrif");
    }

    [Fact]
    public async Task Second_submit_does_not_duplicate()
    {
        var client = await LoginCompletedPupilAsync();
        var body = new PupilG78FeedbackSubmitRequest(3, null, null, null, null);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("api/pupil/feedback", body)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("api/pupil/feedback", body)).StatusCode);
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        Assert.Equal(1, await db.AnonymousPupilFeedbacks.CountAsync());
    }

    [Fact]
    public async Task Admin_aggregate_requires_admin_role()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("api/admin/schools/feedback-leerlingen");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Tip_over_200_chars_rejected()
    {
        var client = await LoginCompletedPupilAsync();
        var body = new PupilG78FeedbackSubmitRequest(null, null, null, null, new string('x', 201));
        var response = await client.PostAsJsonAsync("api/pupil/feedback", body);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<HttpClient> LoginCompletedPupilAsync()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (row is null)
        {
            db.PlatformFeatureSettings.Add(new PlatformFeatureSettings
            {
                Id = Guid.NewGuid(),
                SchoolsEnabled = true,
            });
        }
        else
        {
            row.SchoolsEnabled = true;
        }

        db.AnonymousPupilFeedbackParts.RemoveRange(await db.AnonymousPupilFeedbackParts.ToListAsync());
        db.AnonymousPupilFeedbacks.RemoveRange(await db.AnonymousPupilFeedbacks.ToListAsync());
        db.AnonymousPupilFeedbackTips.RemoveRange(await db.AnonymousPupilFeedbackTips.ToListAsync());
        await db.SaveChangesAsync();

        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "G78 Feedback",
            City = "Test",
            AllowedEmailDomains = "[\"fb.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _factory.AdminId,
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
            PupilCount = 1,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _factory.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow,
        };
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();
        var generated = await codes.GenerateAsync(1, cls);
        var plain = codes.Unprotect(generated[0].CodeProtected)!;
        generated[0].Status = PupilCodeStatus.Completed;
        generated[0].FeedbackGegeven = false;
        db.PupilProgresses.Add(new PupilProgress
        {
            PupilCodeId = generated[0].Id,
            AnswersJson = "{}",
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            ChipsSavedAtUtc = DateTime.UtcNow,
            VakScoresJson = PupilVakScores.Serialize(
                PupilVakScores.AllSubjectKeys.ToDictionary(k => k, _ => (4, 4))),
            CompletedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        });
        db.PupilResults.Add(new PupilResult
        {
            PupilCodeId = generated[0].Id,
            SchoolClassId = cls.Id,
            CompletedAtUtc = DateTime.UtcNow,
            ScoringVersion = PupilG78ScoringVersions.V3,
            StoryTemplateVersion = "1",
            CompetenceScoresJson = "{}",
            RiasecScoresJson = "{}",
            ValuesScoresJson = "{}",
            StoryKeysJson = "[]",
        });
        await db.SaveChangesAsync();

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var login = await client.PostAsJsonAsync(
            "api/pupil/login",
            new PupilLoginRequest(school.Id, cls.Id, plain));
        login.EnsureSuccessStatusCode();
        return client;
    }
}
