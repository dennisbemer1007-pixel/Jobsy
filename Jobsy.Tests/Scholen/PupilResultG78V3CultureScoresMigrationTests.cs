using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Jobsy.Tests.Scholen;

/// <summary>
/// g78-3 stores <see cref="PupilResult.CultureScoresJson"/> as null; schema from
/// <c>AddScholenFoundation</c> required NOT NULL until this migration.
/// </summary>
public sealed class PupilResultG78V3CultureScoresMigrationTests
{
    [Fact]
    public void Migration_alters_CultureScoresJson_to_nullable()
    {
        var path = Path.Combine(
            FindRepoRoot(),
            "Jobsy.Infrastructure",
            "Data",
            "Migrations",
            "20261213111937_MakePupilResultCultureScoresNullable.cs");
        Assert.True(File.Exists(path), path);
        var src = File.ReadAllText(path);
        Assert.Contains("AlterColumn<string>", src, StringComparison.Ordinal);
        Assert.Contains("\"CultureScoresJson\"", src, StringComparison.Ordinal);
        Assert.Contains("\"PupilResults\"", src, StringComparison.Ordinal);
        Assert.Contains("nullable: true", src, StringComparison.Ordinal);
        Assert.Contains("oldNullable: false", src, StringComparison.Ordinal);
        Assert.Contains("WHERE \"CultureScoresJson\" IS NULL", src, StringComparison.Ordinal);
    }

    [Fact]
    public async Task G78V3_result_with_null_culture_scores_persists_on_migrated_postgres_schema()
    {
        var baseConnection = Environment.GetEnvironmentVariable("ConnectionStrings__JobsyDb");
        if (string.IsNullOrWhiteSpace(baseConnection))
        {
            return;
        }

        var admin = new NpgsqlConnectionStringBuilder(baseConnection) { Database = "postgres", Pooling = false };
        try
        {
            await using var probe = new NpgsqlConnection(admin.ConnectionString);
            await probe.OpenAsync();
        }
        catch (Exception ex) when (ex is NpgsqlException or System.Net.Sockets.SocketException or TimeoutException)
        {
            return;
        }

        var databaseName = $"jobsy_g78v3_culture_{Guid.NewGuid():N}";
        var builder = new NpgsqlConnectionStringBuilder(baseConnection)
        {
            Database = databaseName,
            Pooling = false
        };
        await ExecuteAdminAsync(admin.ConnectionString, $"CREATE DATABASE \"{databaseName}\"");
        try
        {
            var services = new ServiceCollection();
            services.AddDbContext<JobsyDbContext>(o =>
                o.UseNpgsql(builder.ConnectionString, npgsql => npgsql.UseNetTopologySuite()));
            await using var sp = services.BuildServiceProvider();
            Guid codeId;
            Guid classId;
            await using (var scope = sp.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
                await db.Database.MigrateAsync();
                Assert.Empty(await db.Database.GetPendingMigrationsAsync());

                var schoolId = Guid.NewGuid();
                classId = Guid.NewGuid();
                codeId = Guid.NewGuid();
                db.Schools.Add(new School
                {
                    Id = schoolId,
                    Name = "Migration",
                    City = "X",
                    AllowedEmailDomains = """["x.nl"]""",
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow
                });
                db.SchoolClasses.Add(new SchoolClass
                {
                    Id = classId,
                    SchoolId = schoolId,
                    Name = "8A",
                    Level = SchoolLevel.Groep78,
                    QuestionSet = PupilQuestionSet.Groep78,
                    Year = 8,
                    SchoolYearStart = 2026,
                    PupilCount = 1,
                    CreatedAtUtc = DateTime.UtcNow
                });
                db.PupilCodes.Add(new PupilCode
                {
                    Id = codeId,
                    SchoolClassId = classId,
                    Number = 1,
                    CodeLookupHash = "hash",
                    CodeProtected = "prot",
                    Status = PupilCodeStatus.Completed,
                    SessionVersion = 1,
                    CreatedAtUtc = DateTime.UtcNow
                });
                db.PupilResults.Add(new PupilResult
                {
                    PupilCodeId = codeId,
                    SchoolClassId = classId,
                    CompletedAtUtc = DateTime.UtcNow,
                    CompetenceScoresJson = "{}",
                    RiasecScoresJson = "{}",
                    ValuesScoresJson = "{}",
                    CultureScoresJson = null,
                    TopCulture = null,
                    ScoringVersion = PupilG78ScoringVersions.V3,
                    StoryTemplateVersion = "1",
                    StoryKeysJson = "[]",
                    ConsistencyFlagsJson = """{"pairs":[],"straightline":false}"""
                });
                await db.SaveChangesAsync();
            }

            await using (var scope = sp.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
                var row = await db.PupilResults.AsNoTracking().SingleAsync(r => r.PupilCodeId == codeId);
                Assert.Equal(PupilG78ScoringVersions.V3, row.ScoringVersion);
                Assert.Null(row.CultureScoresJson);
                Assert.Null(row.TopCulture);
            }

            await using var conn = new NpgsqlConnection(builder.ConnectionString);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(
                """
                SELECT is_nullable FROM information_schema.columns
                WHERE table_schema = 'public' AND table_name = 'PupilResults' AND column_name = 'CultureScoresJson'
                """,
                conn);
            var nullable = (string?)await cmd.ExecuteScalarAsync();
            Assert.Equal("YES", nullable);
        }
        finally
        {
            NpgsqlConnection.ClearAllPools();
            await ExecuteAdminAsync(admin.ConnectionString, $"DROP DATABASE IF EXISTS \"{databaseName}\" WITH (FORCE)");
        }
    }

    private static async Task ExecuteAdminAsync(string connectionString, string sql)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Jobsy.sln")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException("Jobsy.sln not found.");
    }
}
