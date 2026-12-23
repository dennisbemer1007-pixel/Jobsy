using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Privacy;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Jobs;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using static Jobsy.Tests.AdultTestModuleBackwardCompatibilityTests;

namespace Jobsy.Tests;

/// <summary>The anonymous answer log must never be able to say who answered.</summary>
public sealed class PsychometricLogPrivacyTests
{
    /// <summary>Adding a column here is a privacy decision: it also belongs in the DPIA and on /privacy.</summary>
    private static readonly string[] AllowedColumns =
    [
        "AgeBand", "Id", "IsStandardLength", "ItemId", "Module", "RecordedWeek", "Response", "SessionHash", "TestVersion"
    ];

    private readonly PsychometricResponseBuffer _waiting = new();

    [Fact]
    public void Table_has_only_the_agreed_columns_and_no_link_to_any_other_table()
    {
        using var db = CreateDb();
        var entity = db.Model.FindEntityType(typeof(PsychometricResponse))!;

        Assert.Equal(AllowedColumns, entity.GetProperties().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Empty(entity.GetForeignKeys());
        Assert.Empty(entity.GetReferencingForeignKeys());
        Assert.Empty(entity.GetNavigations());
    }

    [Fact]
    public void Anonymizer_cannot_be_given_a_person()
    {
        var parameters = typeof(PsychometricAnonymizer).GetMethod(nameof(PsychometricAnonymizer.Create))!.GetParameters();
        Assert.DoesNotContain(parameters, p => p.ParameterType == typeof(Guid) || p.ParameterType == typeof(string) || p.ParameterType == typeof(User));
    }

    [Fact]
    public async Task Finished_test_is_logged_without_anything_about_the_person()
    {
        await using var db = CreateDb();
        var user = await AddUserAsync(db);
        var answers = Enumerable.Range(1, 25).ToDictionary(id => id, id => id % 5 + 1);

        await Personality(db, _waiting).SaveAsync(user.Id, answers, complete: true);

        await WriteWaitingAsync(db);
        var rows = await db.PsychometricResponses.AsNoTracking().ToListAsync();
        Assert.Equal(answers, rows.ToDictionary(r => r.ItemId, r => r.Response));
        Assert.All(rows, row =>
        {
            Assert.Equal(AssessmentKind.Personality, row.Module);
            Assert.Equal(AssessmentTestVersions.V4, row.TestVersion);
            Assert.False(row.IsStandardLength);
            Assert.Equal("25-34", row.AgeBand);
            Assert.Equal(DayOfWeek.Monday, row.RecordedWeek.DayOfWeek);
        });

        var log = JsonSerializer.Serialize(rows);
        foreach (var personal in new[]
                 {
                     user.Email, "Noor", "Testpersoon", "0612345678", user.Id.ToString(), user.Id.ToString("N"),
                     user.DateOfBirth!.Value.ToString("yyyy-MM-dd"), "@"
                 })
        {
            Assert.DoesNotContain(personal, log, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task Session_hash_cannot_be_recalculated_and_differs_per_test()
    {
        await using var db = CreateDb();
        var user = await AddUserAsync(db);
        await Personality(db, _waiting).SaveAsync(user.Id, Enumerable.Range(1, 25).ToDictionary(id => id, _ => 3), complete: true);
        await Competence(db, anonymousAnswers: _waiting).SaveAsync(user.Id, Enumerable.Range(1, 24).ToDictionary(id => id, _ => 2), complete: true);

        await WriteWaitingAsync(db);
        var hashes = await db.PsychometricResponses.Select(r => r.SessionHash).Distinct().ToListAsync();

        Assert.Equal(
            AssessmentModuleCatalog.Scales(AssessmentKind.Personality).Count + AssessmentModuleCatalog.Scales(AssessmentKind.Competence).Count,
            hashes.Count);
        foreach (var known in new[] { user.Id.ToString(), user.Id.ToString("N"), user.Email })
        {
            Assert.DoesNotContain(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(known))), hashes);
        }

        Assert.DoesNotContain(Convert.ToHexStringLower(SHA256.HashData(user.Id.ToByteArray())), hashes);
    }

    [Fact]
    public async Task Drafts_corrections_and_test_accounts_are_not_logged()
    {
        await using var db = CreateDb();
        var user = await AddUserAsync(db);
        var answers = Enumerable.Range(1, 25).ToDictionary(id => id, _ => 3);

        await Personality(db, _waiting).SaveAsync(user.Id, answers.Take(10).ToDictionary(), complete: false);
        await WriteWaitingAsync(db);
        Assert.Empty(await db.PsychometricResponses.ToListAsync());

        await Personality(db, _waiting).SaveAsync(user.Id, answers, complete: true);
        await Personality(db, _waiting).SaveAsync(user.Id, new Dictionary<int, int>(answers) { [1] = 5 }, complete: true);
        await WriteWaitingAsync(db);
        Assert.Equal(25, await db.PsychometricResponses.CountAsync());

        var internalUser = await AddUserAsync(db, isTestAccount: true);
        await Personality(db, _waiting).SaveAsync(internalUser.Id, answers, complete: true);
        await WriteWaitingAsync(db);
        Assert.Equal(25, await db.PsychometricResponses.CountAsync());
    }

    [Fact]
    public async Task Finishing_twice_at_the_same_moment_is_logged_once()
    {
        var name = Guid.NewGuid().ToString("N");
        await using var db = CreateDb(name);
        var answers = Enumerable.Range(1, 25).ToDictionary(id => id, id => id % 5 + 1);
        for (var person = 0; person < 20; person++)
        {
            var user = await AddUserAsync(db);
            await Personality(db, _waiting).SaveAsync(user.Id, answers, complete: false);

            using var start = new Barrier(4);
            await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Factory.StartNew(
                async () =>
                {
                    await using var request = CreateDb(name);
                    start.SignalAndWait();
                    await Personality(request, _waiting).SaveAsync(user.Id, answers, complete: true);
                },
                TaskCreationOptions.LongRunning).Unwrap()));

            await WriteWaitingAsync(db);
            Assert.Equal((person + 1) * 25, await db.PsychometricResponses.CountAsync());
        }
    }

    [Fact]
    public async Task Extending_to_the_standard_length_is_logged_once_as_a_complete_set()
    {
        await using var db = CreateDb();
        var user = await AddUserAsync(db);
        var quick = Enumerable.Range(1, 25).ToDictionary(id => id, _ => 3);
        await Personality(db, _waiting).SaveAsync(user.Id, quick, complete: true);
        await Personality(db, _waiting).SaveAsync(user.Id, Enumerable.Range(1, 50).ToDictionary(id => id, _ => 3), complete: true);

        await WriteWaitingAsync(db);
        var sets = await db.PsychometricResponses.GroupBy(r => r.IsStandardLength)
            .Select(g => new { Standard = g.Key, Count = g.Count() }).ToListAsync();
        Assert.Equal(25, sets.Single(s => !s.Standard).Count);
        Assert.Equal(50, sets.Single(s => s.Standard).Count);
    }

    [Theory]
    [InlineData(AssessmentKind.Personality, AssessmentTestVersions.V4)]
    [InlineData(AssessmentKind.Competence, AssessmentTestVersions.V4)]
    [InlineData(AssessmentKind.Career, AssessmentTestVersions.V4)]
    [InlineData(AssessmentKind.Culture, AssessmentTestVersions.V4)]
    [InlineData(AssessmentKind.Values, AssessmentTestVersions.V4)]
    [InlineData(AssessmentKind.Competence, AssessmentTestVersions.V1)]
    [InlineData(AssessmentKind.Career, AssessmentTestVersions.V1)]
    [InlineData(AssessmentKind.Culture, AssessmentTestVersions.V1)]
    [InlineData(AssessmentKind.Values, AssessmentTestVersions.V1)]
    [InlineData(AssessmentKind.Culture, AssessmentTestVersions.V2)]
    [InlineData(AssessmentKind.Values, AssessmentTestVersions.V3)]
    public void Full_answer_pattern_cannot_be_put_back_together(AssessmentKind kind, int version)
    {
        var ids = TestDepthRules.AllCatalogIds(kind, version).Take(TestDepthRules.FullCount(kind, version)).ToList();
        var answers = ids.ToDictionary(id => id, id => id % 5 + 1);

        var rows = PsychometricAnonymizer.Create(kind, version, answers, new DateOnly(1998, 5, 1), new DateTime(2026, 12, 23, 14, 5, 6, DateTimeKind.Utc));

        // Nothing is lost, but no group of answers holds more than one scale.
        Assert.Equal(answers, rows.ToDictionary(r => r.ItemId, r => r.Response));
        var groups = rows.GroupBy(r => r.SessionHash).ToList();
        Assert.True(groups.Count >= 4, $"{kind} v{version}: {groups.Count} group(s)");
        Assert.All(groups, group => Assert.InRange(group.Count(), 1, 12));

        // Everything the groups still share is a bucket: no value on a row narrows it down to one finish.
        Assert.Single(rows.Select(r => (r.Module, r.TestVersion, r.IsStandardLength, r.AgeBand, r.RecordedWeek)).Distinct());
        Assert.Equal(new DateOnly(2026, 12, 21), rows[0].RecordedWeek);
    }

    [Fact]
    public void Order_of_the_rows_is_random()
    {
        var answers = Enumerable.Range(1, 50).ToDictionary(id => id, _ => 3);
        List<int> Order() => PsychometricAnonymizer
            .Create(AssessmentKind.Personality, AssessmentTestVersions.V4, answers, null, DateTime.UtcNow)
            .Select(r => r.ItemId).ToList();

        var first = Order();
        Assert.NotEqual(first.Order(), first);
        Assert.NotEqual(first, Order());
    }

    [Fact]
    public async Task Answers_wait_for_other_tests_before_they_reach_the_database()
    {
        await using var db = CreateDb();
        var answers = Enumerable.Range(1, 25).ToDictionary(id => id, id => id % 5 + 1);
        for (var person = 1; person < PsychometricResponseBuffer.MinimumTests; person++)
        {
            await Personality(db, _waiting).SaveAsync((await AddUserAsync(db)).Id, answers, complete: true);
        }

        Assert.Equal(0, await _waiting.WriteAsync(db, PsychometricResponseBuffer.MinimumTests, CancellationToken.None));
        Assert.Empty(await db.PsychometricResponses.ToListAsync());

        await Personality(db, _waiting).SaveAsync((await AddUserAsync(db)).Id, answers, complete: true);
        var written = await _waiting.WriteAsync(db, PsychometricResponseBuffer.MinimumTests, CancellationToken.None);

        Assert.Equal(PsychometricResponseBuffer.MinimumTests * 25, written);
        Assert.Equal(written, await db.PsychometricResponses.CountAsync());
        Assert.Equal(0, await _waiting.WriteAsync(db, 1, CancellationToken.None));
    }

    [Fact]
    public async Task Failed_batch_stays_waiting()
    {
        _waiting.Add(PsychometricAnonymizer.Create(
            AssessmentKind.Personality, AssessmentTestVersions.V4, Enumerable.Range(1, 25).ToDictionary(id => id, _ => 3), null, DateTime.UtcNow));
        var closed = CreateDb();
        await closed.DisposeAsync();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => _waiting.WriteAsync(closed, 1, CancellationToken.None));

        await using var db = CreateDb();
        Assert.Equal(25, await _waiting.WriteAsync(db, 1, CancellationToken.None));
    }

    [Fact]
    public async Task Waiting_answers_are_written_when_the_app_stops()
    {
        var name = Guid.NewGuid().ToString("N");
        await using var services = new ServiceCollection().AddScoped(_ => CreateDb(name)).BuildServiceProvider();
        var job = new PsychometricResponseHostedService(
            _waiting, services.GetRequiredService<IServiceScopeFactory>(), NullLogger<PsychometricResponseHostedService>.Instance);
        await job.StartAsync(CancellationToken.None);
        _waiting.Add(PsychometricAnonymizer.Create(
            AssessmentKind.Personality, AssessmentTestVersions.V4, Enumerable.Range(1, 25).ToDictionary(id => id, _ => 3), null, DateTime.UtcNow));

        await job.StopAsync(CancellationToken.None);

        await using var db = CreateDb(name);
        Assert.Equal(25, await db.PsychometricResponses.CountAsync());
    }

    [Theory]
    [InlineData("2010-06-01", "under-18")]
    [InlineData("2008-12-23", "18-24")]
    [InlineData("2008-12-24", "under-18")]
    [InlineData("1970-01-01", "55+")]
    [InlineData("2030-01-01", "unknown")]
    [InlineData(null, "unknown")]
    public void Age_is_stored_as_a_broad_group(string? born, string expected)
        => Assert.Equal(expected, PsychometricAnonymizer.AgeBandFor(
            born is null ? null : DateOnly.Parse(born, System.Globalization.CultureInfo.InvariantCulture), new DateOnly(2026, 12, 23)));

    private Task<int> WriteWaitingAsync(JobsyDbContext db) => _waiting.WriteAsync(db, minimumTests: 1, CancellationToken.None);

    private static async Task<User> AddUserAsync(JobsyDbContext db, bool isTestAccount = false)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = $"noor-{Guid.NewGuid():N}@voorbeeld.test",
            FirstName = "Noor",
            LastName = "Testpersoon",
            PhoneNumber = "0612345678",
            DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-28)),
            IsTestAccount = isTestAccount
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }
}
