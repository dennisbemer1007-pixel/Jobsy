using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Features;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Web.Help;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Jobsy.Tests.Scholen;

public class HandleidingScholenTests : IClassFixture<RoleFunctionalWebAppFactory>
{
    private static readonly Guid ClassId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
    private readonly RoleFunctionalWebAppFactory _factory;

    public HandleidingScholenTests(RoleFunctionalWebAppFactory factory) => _factory = factory;

    [Fact]
    public void SchoolDownloadLogLabels_describe_handleiding_downloads()
    {
        Assert.Equal(
            "Handleiding leraar (PDF) gedownload",
            SchoolDownloadLogLabels.Describe(SchoolHandleidingFiles.LeraarLogResource, "download"));
        Assert.Equal(
            "Handleiding schoolbeheerder (PDF) gedownload",
            SchoolDownloadLogLabels.Describe(SchoolHandleidingFiles.BeheerderLogResource, "download"));
    }

    [Fact]
    public void Resource_pdfs_match_docs_branch_sha256()
    {
        var root = FindRepoRoot();
        var leraarPath = Path.Combine(root, "Jobsy.Api/Resources/Scholen/handleiding-leraar.pdf");
        var beheerderPath = Path.Combine(root, "Jobsy.Api/Resources/Scholen/handleiding-beheerder.pdf");
        Assert.Equal(SchoolHandleidingFiles.LeraarSha256Hex, Sha256Hex(File.ReadAllBytes(leraarPath)));
        Assert.Equal(SchoolHandleidingFiles.BeheerderSha256Hex, Sha256Hex(File.ReadAllBytes(beheerderPath)));
    }

    [Fact]
    public void PupilLoginProtection_class_pause_is_fifteen_minutes()
    {
        Assert.Equal(TimeSpan.FromMinutes(15), PupilLoginProtection.ClassPauseDuration);
    }

    [Fact]
    public void SchoolTodoBuilder_uses_kwartier_wording_for_login_pause()
    {
        var input = new SchoolTodoInput(
            DateTime.UtcNow,
            new DateOnly(2026, 7, 15),
            new DateOnly(2026, 7, 31),
            [
                new SchoolTodoClassInput(
                    Guid.NewGuid(), "2B", HasTeacher: true, ParentalConfirmed: true,
                    TestWindow: TestWindowState.Open, TestWindowClosesOn: null,
                    CodeCount: 10, CompletedCount: 0,
                    LoginPausedUntilUtc: DateTime.UtcNow.AddMinutes(5))
            ],
            []);
        var items = SchoolTodoBuilder.Build(input);
        var pause = Assert.Single(items, i => i.Kind == SchoolTodoKind.PupilLoginPaused);
        Assert.Contains("een kwartier op pauze", pause.Title, StringComparison.Ordinal);
        Assert.DoesNotContain("30 minuten", pause.Title, StringComparison.Ordinal);
    }

    [Fact]
    public void Text_corrections_mbo_ouderstrook_lesbrief_and_help()
    {
        var nl = new Dictionary<string, string>();
        UiStringsScholen.MergeNl(nl);
        Assert.Equal(
            "5 testen (vakken, interesse, competentie, beroepen, werkwaarden) · ongeveer 45 tot 60 minuten totaal.",
            nl["School.Class.SetNote.MboHbo.Body"]);

        var root = FindRepoRoot();
        var lesbrief = File.ReadAllText(Path.Combine(root, "Jobsy.Web/wwwroot/docs/scholen/lesbrief-lobsy.html"));
        Assert.Contains("De schoolbeheerder bevestigt dat ouders zijn geïnformeerd.", lesbrief, StringComparison.Ordinal);

        var codeDetail = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Scholen/TeacherCodeDetailSsrHtml.cs"));
        Assert.Contains("verwijder het als ik klaar ben.", codeDetail, StringComparison.Ordinal);
        Assert.DoesNotContain("verwijder het als ik klaar bent.", codeDetail, StringComparison.Ordinal);

        var help = PageHelpDocs.TryGet("/school/leraren");
        Assert.NotNull(help);
        Assert.Contains("Bij het uitnodigen kies je de rol: Leraar of Schoolbeheerder.", help!.HowItWorks, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Ssr_material_pages_include_single_handleiding_pdf_button()
    {
        var culture = new CultureState(null!, null!, null!);
        await culture.SetLanguageAsync("nl");

        var teacherHtml = TeacherPortalReadOnlySsrHtml.BuildMaterialsBody(ClassId, culture);
        Assert.Equal(1, CountOccurrences(teacherHtml, "data-testid=\"handleiding-pdf\""));
        Assert.Contains("href=\"/leraar/handleiding.pdf\"", teacherHtml, StringComparison.Ordinal);
        Assert.Contains("Handleiding (PDF)", teacherHtml, StringComparison.Ordinal);

        var schoolHtml = SchoolPortalSsrHtml.Materials(culture);
        Assert.Equal(1, CountOccurrences(schoolHtml, "data-testid=\"handleiding-pdf\""));
        Assert.Contains("href=\"/school/handleiding.pdf\"", schoolHtml, StringComparison.Ordinal);
        Assert.Contains("Handleiding (PDF)", schoolHtml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Teacher_gets_leraar_pdf_and_log_row()
    {
        await EnableSchoolsAsync(true);
        var (_, schoolId, classId) = await SeedSchoolWithClassAsync("2B", 3);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        using var teacher = TeacherClient(teacherId);

        var response = await teacher.GetAsync("api/teacher/handleiding.pdf");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("no-store", response.Headers.CacheControl?.ToString());
        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.StartsWith("%PDF", Encoding.ASCII.GetString(bytes.AsSpan(0, 4)));

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var log = await db.PersonalDataAccessLogs.AsNoTracking()
            .Where(l => l.Resource == SchoolHandleidingFiles.LeraarLogResource && l.Action == "download")
            .OrderByDescending(l => l.OccurredAt)
            .FirstAsync();
        Assert.Equal(JobsyRoles.Teacher, log.ActorRole);
        Assert.Equal(schoolId, log.SchoolId);
        Assert.Null(log.SchoolClassId);
    }

    [Fact]
    public async Task School_admin_gets_beheerder_pdf_and_log_row()
    {
        await EnableSchoolsAsync(true);
        var (adminId, schoolId, _) = await SeedSchoolWithClassAsync("3A", 2);
        using var client = TeacherClient(adminId);

        var response = await client.GetAsync("api/school/handleiding.pdf");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.StartsWith("%PDF", Encoding.ASCII.GetString(bytes.AsSpan(0, 4)));

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var log = await db.PersonalDataAccessLogs.AsNoTracking()
            .Where(l => l.Resource == SchoolHandleidingFiles.BeheerderLogResource && l.Action == "download")
            .OrderByDescending(l => l.OccurredAt)
            .FirstAsync();
        Assert.Equal(JobsyRoles.SchoolAdmin, log.ActorRole);
        Assert.Equal(schoolId, log.SchoolId);
        Assert.Null(log.SchoolClassId);
    }

    [Fact]
    public async Task Teacher_cannot_download_beheerder_pdf_and_anonymous_forbidden()
    {
        await EnableSchoolsAsync(true);
        var (_, schoolId, classId) = await SeedSchoolWithClassAsync("2B", 2);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        using var teacher = TeacherClient(teacherId);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await teacher.GetAsync("api/school/handleiding.pdf")).StatusCode);

        using var anon = _factory.CreateClient();
        Assert.True(
            (await anon.GetAsync("api/teacher/handleiding.pdf")).StatusCode
            is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden);
        Assert.True(
            (await anon.GetAsync("api/school/handleiding.pdf")).StatusCode
            is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Privacy_download_log_label_shows_handleiding_leraar()
    {
        await EnableSchoolsAsync(true);
        var (adminId, schoolId, classId) = await SeedSchoolWithClassAsync("2B", 2);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);

        using var teacher = TeacherClient(teacherId);
        Assert.Equal(HttpStatusCode.OK, (await teacher.GetAsync("api/teacher/handleiding.pdf")).StatusCode);

        using var admin = TeacherClient(adminId);
        var privacy = await admin.GetFromJsonAsync<SchoolPrivacyDto>("api/school/privacy", Json);
        Assert.NotNull(privacy);
        var entry = Assert.Single(
            privacy!.RecentDownloads,
            d => d.Resource == SchoolHandleidingFiles.LeraarLogResource && d.Action == "download");
        Assert.Equal(
            "Handleiding leraar (PDF) gedownload",
            SchoolDownloadLogLabels.Describe(entry.Resource, entry.Action));

        var culture = new CultureState(null!, null!, null!);
        await culture.SetLanguageAsync("nl");
        var privacyHtml = SchoolPortalSsrHtml.Privacy(
            privacy,
            antiforgery: "test",
            culture,
            deleteError: null,
            deleteDone: null,
            deleteConfirmValue: "VERWIJDER");
        Assert.Contains("Handleiding leraar (PDF) gedownload", privacyHtml, StringComparison.Ordinal);
    }

    private HttpClient TeacherClient(Guid userId, bool mfaVerified = true)
        => JobsyTestAuth.CreateAuthenticatedClient(_factory, userId, mfaVerified: mfaVerified);

    private async Task EnableSchoolsAsync(bool enabled)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (row is null)
        {
            row = new PlatformFeatureSettings
            {
                Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee")
            };
            db.PlatformFeatureSettings.Add(row);
        }

        row.SchoolsEnabled = enabled;
        await db.SaveChangesAsync();
    }

    private async Task<(Guid AdminId, Guid SchoolId, Guid ClassId)> SeedSchoolWithClassAsync(
        string className,
        int codeCount)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var schoolId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var domain = $"h{schoolId:N}.nl"[..16] + ".nl";
        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "Handleiding College",
            City = "Test",
            AllowedEmailDomains = JsonSerializer.Serialize(new[] { domain }),
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _factory.AdminId
        });
        db.Users.Add(new User
        {
            Id = adminId,
            Email = $"sa-{adminId:N}@{domain}",
            FullName = "School Admin",
            Role = UserRole.SchoolAdmin,
            SchoolId = schoolId,
            IsActive = true,
            AuthenticatorEnabled = true
        });
        var classId = Guid.NewGuid();
        var schoolClass = new SchoolClass
        {
            Id = classId,
            SchoolId = schoolId,
            Name = className,
            Level = SchoolLevel.Havo,
            Year = 2,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = codeCount,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.SchoolClasses.Add(schoolClass);
        await db.SaveChangesAsync();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        await codes.GenerateAsync(codeCount, schoolClass);
        return (adminId, schoolId, classId);
    }

    private async Task<Guid> SeedTeacherAsync(Guid schoolId, IReadOnlyList<Guid> classIds)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var id = Guid.NewGuid();
        db.Users.Add(new User
        {
            Id = id,
            Email = $"t-{id:N}@handleiding.test",
            FullName = "Leraar",
            Role = UserRole.Teacher,
            SchoolId = schoolId,
            IsActive = true,
            AuthenticatorEnabled = true
        });
        foreach (var classId in classIds)
        {
            db.TeacherClassAssignments.Add(new TeacherClassAssignment
            {
                TeacherUserId = id,
                SchoolClassId = classId,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        await db.SaveChangesAsync();
        return id;
    }

    private static int CountOccurrences(string haystack, string needle)
    {
        var count = 0;
        var index = 0;
        while ((index = haystack.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += needle.Length;
        }

        return count;
    }

    private static string Sha256Hex(byte[] bytes)
    {
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static string FindRepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir, "Jobsy.Api")))
            {
                return dir;
            }

            dir = Directory.GetParent(dir)?.FullName;
        }

        throw new InvalidOperationException("Repo root not found.");
    }
}
