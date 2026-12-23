using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Privacy;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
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

        await Personality(db).SaveAsync(user.Id, answers, complete: true);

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
        await Personality(db).SaveAsync(user.Id, Enumerable.Range(1, 25).ToDictionary(id => id, _ => 3), complete: true);
        await Competence(db).SaveAsync(user.Id, Enumerable.Range(1, 24).ToDictionary(id => id, _ => 2), complete: true);

        var hashes = await db.PsychometricResponses.Select(r => r.SessionHash).Distinct().ToListAsync();

        Assert.Equal(2, hashes.Count);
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

        await Personality(db).SaveAsync(user.Id, answers.Take(10).ToDictionary(), complete: false);
        Assert.Empty(await db.PsychometricResponses.ToListAsync());

        await Personality(db).SaveAsync(user.Id, answers, complete: true);
        await Personality(db).SaveAsync(user.Id, new Dictionary<int, int>(answers) { [1] = 5 }, complete: true);
        Assert.Equal(25, await db.PsychometricResponses.CountAsync());

        var internalUser = await AddUserAsync(db, isTestAccount: true);
        await Personality(db).SaveAsync(internalUser.Id, answers, complete: true);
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
            await Personality(db).SaveAsync(user.Id, answers, complete: false);

            using var start = new Barrier(4);
            await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Factory.StartNew(
                async () =>
                {
                    await using var request = CreateDb(name);
                    start.SignalAndWait();
                    await Personality(request).SaveAsync(user.Id, answers, complete: true);
                },
                TaskCreationOptions.LongRunning).Unwrap()));

            Assert.Equal((person + 1) * 25, await db.PsychometricResponses.CountAsync());
        }
    }

    [Fact]
    public async Task Extending_to_the_standard_length_is_logged_once_as_a_complete_set()
    {
        await using var db = CreateDb();
        var user = await AddUserAsync(db);
        var quick = Enumerable.Range(1, 25).ToDictionary(id => id, _ => 3);
        await Personality(db).SaveAsync(user.Id, quick, complete: true);
        await Personality(db).SaveAsync(user.Id, Enumerable.Range(1, 50).ToDictionary(id => id, _ => 3), complete: true);

        var sets = await db.PsychometricResponses.GroupBy(r => r.IsStandardLength)
            .Select(g => new { Standard = g.Key, Count = g.Count() }).ToListAsync();
        Assert.Equal(25, sets.Single(s => !s.Standard).Count);
        Assert.Equal(50, sets.Single(s => s.Standard).Count);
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
