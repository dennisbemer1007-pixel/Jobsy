using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.MboHbo;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Jobsy.Tests.Scholen;

public class TeacherPortalApiTests : IClassFixture<RoleFunctionalWebAppFactory>
{
    private readonly RoleFunctionalWebAppFactory _factory;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public TeacherPortalApiTests(RoleFunctionalWebAppFactory factory) => _factory = factory;

    private HttpClient TeacherClient(Guid teacherId, bool mfaVerified = true)
        => JobsyTestAuth.CreateAuthenticatedClient(_factory, teacherId, mfaVerified: mfaVerified);

    private HttpClient SchoolStaffClient(Guid userId, bool mfaVerified = true)
        => JobsyTestAuth.CreateAuthenticatedClient(_factory, userId, mfaVerified: mfaVerified);

    [Fact]
    public async Task Pupil_who_starts_over_loses_the_answers_of_the_parent_too()
    {
        var ct = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classId) = await SeedSchoolWithClassAsync("8R", codeCount: 1);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        Guid codeId;
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            (await db.SchoolClasses.SingleAsync(c => c.Id == classId, ct)).QuestionSet = PupilQuestionSet.Groep78;
            codeId = await db.PupilCodes.Where(c => c.SchoolClassId == classId).Select(c => c.Id).SingleAsync(ct);
            db.PupilParentObserverAnswers.Add(new PupilParentObserverAnswers { PupilCodeId = codeId, ParentCodeVersion = 1 });
            await db.SaveChangesAsync(ct);
        }

        using var client = TeacherClient(teacherId);
        var redo = await client.PostAsync($"api/teacher/classes/{classId}/codes/{codeId}/groep78-redo", content: null, ct);

        Assert.True(redo.IsSuccessStatusCode, redo.StatusCode.ToString());
        await using var after = _factory.Services.CreateAsyncScope();
        Assert.False(await after.ServiceProvider.GetRequiredService<JobsyDbContext>().PupilParentObserverAnswers.AnyAsync(a => a.PupilCodeId == codeId, ct));
    }

    [Fact]
    public async Task Teacher_sees_only_assigned_classes_foreign_is_404()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (adminId, schoolId, class2B) = await SeedSchoolWithClassAsync("2B", codeCount: 8);
        var class3A = await SeedExtraClassAsync(schoolId, "3A", 5);
        var foreignClass = await SeedForeignClassAsync();
        var teacherId = await SeedTeacherAsync(schoolId, [class2B, class3A]);

        using var client = TeacherClient(teacherId);

        var mine = await client.GetFromJsonAsync<List<TeacherAssignedClassDto>>("api/teacher/classes", Json);
        Assert.NotNull(mine);
        Assert.Equal(2, mine!.Count);
        Assert.Contains(mine, c => c.ClassName == "2B");
        Assert.Contains(mine, c => c.ClassName == "3A");

        Assert.Equal(HttpStatusCode.OK,
            (await client.GetAsync($"api/teacher/classes/{class2B}/overview")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,
            (await client.GetAsync($"api/teacher/classes/{class3A}/codes")).StatusCode);

        var before = await client.GetFromJsonAsync<List<TeacherCodeRowDto>>($"api/teacher/classes/{class2B}/codes", Json);
        Assert.NotNull(before);
        var add = await client.PostAsJsonAsync($"api/teacher/classes/{class2B}/codes", new AddCodesRequest(1));
        Assert.Equal(HttpStatusCode.OK, add.StatusCode);
        var after = await client.GetFromJsonAsync<List<TeacherCodeRowDto>>($"api/teacher/classes/{class2B}/codes", Json);
        Assert.NotNull(after);
        Assert.Equal(before!.Count + 1, after!.Count);

        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync($"api/teacher/classes/{foreignClass}/overview")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync($"api/teacher/classes/{foreignClass}/codes")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync($"api/teacher/classes/{foreignClass}/group")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync($"api/teacher/classes/{foreignClass}/dreamjobs")).StatusCode);

        // Unassigned class in same school
        var unassigned = await SeedExtraClassAsync(schoolId, "9Z", 3);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync($"api/teacher/classes/{unassigned}/overview")).StatusCode);

        _ = adminId;
    }

    [Fact]
    public async Task Teacher_class_list_ignores_other_school_prior_year_and_inactive_school_assignments()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, class7A) = await SeedSchoolWithClassAsync("7A", codeCount: 3);
        var currentYear = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow));
        var ownClassIds = new List<Guid> { class7A };
        for (var i = 1; i <= 5; i++)
        {
            ownClassIds.Add(await SeedExtraClassAsync(schoolId, $"7{i}", 2));
        }

        var foreignClass = await SeedForeignClassAsync();
        var inactiveSchoolClass = await SeedClassOnInactiveSchoolAsync("8X");
        var priorYearClass = await SeedClassWithYearAsync(schoolId, "7OLD", currentYear - 1);

        var teacherId = await SeedTeacherAsync(
            schoolId,
            ownClassIds
                .Concat([foreignClass, inactiveSchoolClass, priorYearClass])
                .ToList());

        using var client = TeacherClient(teacherId);
        var mine = await client.GetFromJsonAsync<List<TeacherAssignedClassDto>>("api/teacher/classes", Json);
        Assert.NotNull(mine);
        Assert.Equal(6, mine!.Count);
        Assert.All(mine, c => Assert.Equal(currentYear, c.SchoolYearStart));
        Assert.DoesNotContain(mine, c => c.ClassName is "FX" or "8X" or "7OLD");
    }

    [Fact]
    public async Task Teacher_add_codes_parallel_requests_do_not_return_500()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classId) = await SeedSchoolWithClassAsync("8B", codeCount: 5);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        using var client1 = TeacherClient(teacherId);
        using var client2 = TeacherClient(teacherId);

        var add1 = client1.PostAsJsonAsync($"api/teacher/classes/{classId}/codes", new AddCodesRequest(1));
        var add2 = client2.PostAsJsonAsync($"api/teacher/classes/{classId}/codes", new AddCodesRequest(1));
        await Task.WhenAll(add1, add2);

        Assert.NotEqual(HttpStatusCode.InternalServerError, add1.Result.StatusCode);
        Assert.NotEqual(HttpStatusCode.InternalServerError, add2.Result.StatusCode);
        Assert.Contains(add1.Result.StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.BadRequest });
        Assert.Contains(add2.Result.StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.BadRequest });

        var rows = await client1.GetFromJsonAsync<List<TeacherCodeRowDto>>($"api/teacher/classes/{classId}/codes", Json);
        Assert.NotNull(rows);
        Assert.Equal(7, rows!.Count);
    }

    [Fact]
    public async Task Teacher_add_codes_at_max_returns_clear_bad_request()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classId) = await SeedSchoolWithClassAsync("8B", codeCount: SchoolPortalService.MaxCodesPerClass);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        using var client = TeacherClient(teacherId);

        var add = await client.PostAsJsonAsync($"api/teacher/classes/{classId}/codes", new AddCodesRequest(1));
        Assert.Equal(HttpStatusCode.BadRequest, add.StatusCode);
        var body = await add.Content.ReadAsStringAsync();
        Assert.Contains("Maximaal", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Code_of_other_class_returns_404_and_access_log_on_detail()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classA) = await SeedSchoolWithClassAsync("2B", codeCount: 6);
        var classB = await SeedExtraClassAsync(schoolId, "3A", 6);
        var teacherId = await SeedTeacherAsync(schoolId, [classA]);
        await SeedCompletedResultsAsync(classA, count: 1);
        await SeedCompletedResultsAsync(classB, count: 1);

        Guid codeA;
        Guid codeB;
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            codeA = await db.PupilCodes.Where(c => c.SchoolClassId == classA && c.Status == PupilCodeStatus.Completed)
                .Select(c => c.Id).FirstAsync();
            codeB = await db.PupilCodes.Where(c => c.SchoolClassId == classB && c.Status == PupilCodeStatus.Completed)
                .Select(c => c.Id).FirstAsync();
        }

        using var client = TeacherClient(teacherId);
        Assert.Equal(HttpStatusCode.OK,
            (await client.GetAsync($"api/teacher/classes/{classA}/codes/{codeA}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync($"api/teacher/classes/{classA}/codes/{codeB}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync($"api/teacher/classes/{classB}/codes/{codeB}")).StatusCode);

        await using var scope2 = _factory.Services.CreateAsyncScope();
        var db2 = scope2.ServiceProvider.GetRequiredService<JobsyDbContext>();
        Assert.True(await db2.PersonalDataAccessLogs.AnyAsync(l =>
            l.Resource == "school.pupil-code"
            && l.Action == "view"
            && l.SubjectPupilCodeId == codeA));
    }

    [Fact]
    public async Task SchoolAdmin_unassigned_404_assigned_ok_and_per_code_setting_ignored()
    {
        await EnableSchoolsAsync(true, perCode: false);
        var (adminId, schoolId, classId) = await SeedSchoolWithClassAsync("2B", codeCount: 6);
        await SeedCompletedResultsAsync(classId, count: 1);

        Guid codeId;
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            codeId = await db.PupilCodes.Where(c => c.SchoolClassId == classId && c.Status == PupilCodeStatus.Completed)
                .Select(c => c.Id).FirstAsync();
        }

        using var adminClient = SchoolStaffClient(adminId);
        Assert.Equal(HttpStatusCode.NotFound,
            (await adminClient.GetAsync($"api/teacher/classes/{classId}/codes/{codeId}")).StatusCode);

        await AssignTeacherAsync(adminId, classId);
        Assert.Equal(HttpStatusCode.OK,
            (await adminClient.GetAsync($"api/teacher/classes/{classId}/codes/{codeId}")).StatusCode);

        // Setting off must not affect teacher/assigned SchoolAdmin detail
        var detail = await adminClient.GetFromJsonAsync<TeacherCodeDetailDto>(
            $"api/teacher/classes/{classId}/codes/{codeId}", Json);
        Assert.NotNull(detail);
        Assert.NotNull(detail!.Story);
        _ = schoolId;
    }

    [Fact]
    public async Task Teacher_without_mfa_gets_403_on_pupil_group_insights()
    {
        await EnableSchoolsAsync(true, perCode: true);
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var schoolId = Guid.NewGuid();
        var classId = Guid.NewGuid();
        var teacherId = Guid.NewGuid();
        var year = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow));
        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "MFA",
            BrinCode = "MF01",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
        });
        db.SchoolClasses.Add(new SchoolClass
        {
            Id = classId,
            SchoolId = schoolId,
            Name = "7A",
            Level = SchoolLevel.Groep78,
            QuestionSet = PupilQuestionSet.Groep78,
            Year = 7,
            SchoolYearStart = year,
            PupilCount = 5,
            CreatedAtUtc = DateTime.UtcNow,
        });
        db.Users.Add(new User
        {
            Id = teacherId,
            Email = "no-mfa-teacher@example.com",
            FullName = "No MFA",
            Role = UserRole.Teacher,
            SchoolId = schoolId,
            IsActive = true,
        });
        db.TeacherClassAssignments.Add(new TeacherClassAssignment
        {
            TeacherUserId = teacherId,
            SchoolClassId = classId,
            CreatedAtUtc = DateTime.UtcNow,
        });
        await db.SaveChangesAsync();

        using var client = TeacherClient(teacherId, mfaVerified: false);
        var response = await client.GetAsync($"api/teacher/classes/{classId}/group");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Group_k_anonymity_and_dream_jobs_overig()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classId) = await SeedSchoolWithClassAsync("2B", codeCount: 10);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        using var client = TeacherClient(teacherId);

        await SeedCompletedResultsAsync(classId, count: 4, dreamKeys: ["arts", "arts", "kok", "piloot"]);
        var hidden = await client.GetFromJsonAsync<TeacherGroupInsightsDto>(
            $"api/teacher/classes/{classId}/group", Json);
        Assert.False(hidden!.Visible);
        Assert.Empty(hidden.RiasecBars);

        await SeedCompletedResultsAsync(classId, count: 1, dreamKeys: ["arts"], skip: 4);
        var shown = await client.GetFromJsonAsync<TeacherGroupInsightsDto>(
            $"api/teacher/classes/{classId}/group", Json);
        Assert.True(shown!.Visible);
        Assert.NotEmpty(shown.RiasecBars);

        var dreams = await client.GetFromJsonAsync<TeacherDreamJobsDto>(
            $"api/teacher/classes/{classId}/dreamjobs", Json);
        Assert.True(dreams!.Visible);
        Assert.Contains(dreams.Jobs, d => d.Key == "arts" && d.Count >= 2);
        Assert.Contains(dreams.Jobs, d => d.Key == "Overig");
    }

    [Fact]
    public async Task Teacher_dto_never_contains_raw_answers()
    {
        var forbidden = new[]
        {
            "AnswersJson", "answers", "Answers", "rawAnswers", "Likert", "AnswerValues"
        };

        foreach (var type in new[]
                 {
                     typeof(TeacherClassOverviewDto),
                     typeof(TeacherCodeRowDto),
                     typeof(TeacherGroupInsightsDto),
                     typeof(TeacherDreamJobsDto),
                     typeof(TeacherCodeDetailDto),
                     typeof(PupilStoryViewDto),
                     typeof(DreamJobRouteStubDto),
                 })
        {
            var names = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Select(p => p.Name)
                .ToList();
            Assert.DoesNotContain(names, n => forbidden.Contains(n, StringComparer.OrdinalIgnoreCase));
            Assert.DoesNotContain(names, n => n.Contains("Answer", StringComparison.OrdinalIgnoreCase)
                                              && !n.Contains("Conversation", StringComparison.OrdinalIgnoreCase));
        }

        // Runtime JSON sample
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classId) = await SeedSchoolWithClassAsync("2B", codeCount: 6);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        await SeedCompletedResultsAsync(classId, count: 1);
        Guid codeId;
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            codeId = await db.PupilCodes.Where(c => c.SchoolClassId == classId && c.Status == PupilCodeStatus.Completed)
                .Select(c => c.Id).FirstAsync();
            var progress = await db.PupilProgresses.FirstOrDefaultAsync(p => p.PupilCodeId == codeId);
            if (progress is null)
            {
                db.PupilProgresses.Add(new PupilProgress
                {
                    PupilCodeId = codeId,
                    AnswersJson = """{"q1":5,"q2":1}""",
                    CurrentIndex = 60,
                    LikesJson = """["tekenen"]""",
                    DislikesJson = "[]",
                    StartedAtUtc = DateTime.UtcNow.AddMinutes(-30),
                    UpdatedAtUtc = DateTime.UtcNow,
                    CompletedAtUtc = DateTime.UtcNow
                });
                await db.SaveChangesAsync();
            }
        }

        using var client = TeacherClient(teacherId);
        var json = await (await client.GetAsync($"api/teacher/classes/{classId}/codes/{codeId}")).Content.ReadAsStringAsync();
        Assert.DoesNotContain("AnswersJson", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("answersJson", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("\"q1\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Mbo_hbo_five_blocks_without_pupil_result_shows_pdf_not_pending()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classId) = await SeedMboHboClassAsync(codeCount: 1);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        Guid codeId;
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            codeId = await db.PupilCodes.Where(c => c.SchoolClassId == classId).Select(c => c.Id).FirstAsync();
            var state = new PupilMboHboProgressState();
            var now = DateTime.UtcNow.ToString("O");
            foreach (var block in PupilMboHboCatalog.AllBlocks)
            {
                state.BlocksCompleted[PupilMboHboProgressState.BlockKey(block)] = now;
            }

            db.PupilProgresses.Add(new PupilProgress
            {
                PupilCodeId = codeId,
                MboHboProgressJson = state.ToJson(),
                StartedAtUtc = DateTime.UtcNow.AddMinutes(-45),
                UpdatedAtUtc = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        using var client = TeacherClient(teacherId);
        var detail = await client.GetFromJsonAsync<TeacherCodeDetailDto>(
            $"api/teacher/classes/{classId}/codes/{codeId}", Json);
        Assert.NotNull(detail);
        Assert.False(detail!.ResultPending);
        Assert.True(detail.PdfAvailable);
        Assert.Equal(PupilQuestionSet.MboHbo, detail.QuestionSet);
        Assert.Equal(5, detail.ProgressCurrent);
        Assert.Null(detail.Story);
    }

    [Fact]
    public async Task Mbo_hbo_five_completed_blocks_unlock_group_from_progress_json()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classId) = await SeedMboHboClassAsync(codeCount: 5);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        var cat = PupilMboHboCatalog.Default;
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            var codes = await db.PupilCodes.Where(c => c.SchoolClassId == classId).ToListAsync();
            var now = DateTime.UtcNow.ToString("O");
            foreach (var code in codes)
            {
                var state = new PupilMboHboProgressState();
                foreach (var block in PupilMboHboCatalog.AllBlocks)
                {
                    state.BlocksCompleted[PupilMboHboProgressState.BlockKey(block)] = now;
                    foreach (var q in cat.QuestionsFor(block, SchoolLevel.Mbo2))
                    {
                        state.Answers[q.Id] = 4;
                    }
                }

                db.PupilProgresses.Add(new PupilProgress
                {
                    PupilCodeId = code.Id,
                    MboHboProgressJson = state.ToJson(),
                    StartedAtUtc = DateTime.UtcNow.AddMinutes(-40),
                    UpdatedAtUtc = DateTime.UtcNow
                });
            }

            await db.SaveChangesAsync();
        }

        using var client = TeacherClient(teacherId);
        var group = await client.GetFromJsonAsync<TeacherGroupInsightsDto>(
            $"api/teacher/classes/{classId}/group", Json);
        Assert.NotNull(group);
        Assert.True(group!.Visible);
        Assert.Equal(PupilQuestionSet.MboHbo, group.QuestionSet);
        Assert.NotEmpty(group.TopValues);
        Assert.NotEmpty(group.TopCultures);
        Assert.Equal(0, group.NotFilledDreamJobCount);
    }

    [Fact]
    public async Task Parental_info_missing_blocks_teacher_open_window()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classId) = await SeedSchoolWithClassAsync("2B", codeCount: 5);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        using var client = TeacherClient(teacherId);

        var open = await client.PostAsJsonAsync(
            $"api/teacher/classes/{classId}/test-window",
            new TestWindowRequest("open", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))));
        Assert.Equal(HttpStatusCode.Conflict, open.StatusCode);
        Assert.Contains("parental_info_missing", await open.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Five_finished_groep78_pupils_unlock_group_and_school_totals()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (adminId, _, classId, teacherId) = await SeedGroep78WithBuiltResultsAsync(5);

        using var teacher = TeacherClient(teacherId);
        var overview = await teacher.GetFromJsonAsync<TeacherClassOverviewDto>(
            $"api/teacher/classes/{classId}/overview", Json);
        Assert.NotNull(overview);
        Assert.True(overview!.GroupInsights.Visible);
        Assert.Equal(5, overview.GroupInsights.CompletedCount);
        Assert.NotNull(overview.AverageMinutes);

        var group = await teacher.GetFromJsonAsync<TeacherGroupInsightsDto>(
            $"api/teacher/classes/{classId}/group", Json);
        Assert.NotNull(group);
        Assert.True(group!.Visible);
        Assert.Equal(6, group.RiasecBars.Count);

        var dreams = await teacher.GetFromJsonAsync<TeacherDreamJobsDto>(
            $"api/teacher/classes/{classId}/dreamjobs", Json);
        Assert.NotNull(dreams);
        Assert.True(dreams!.Visible);

        using var admin = SchoolStaffClient(adminId);
        var results = await admin.GetFromJsonAsync<SchoolPortalResultsDto>(
            $"api/school/classes/{classId}/results", Json);
        Assert.NotNull(results);
        Assert.Equal(classId, results!.ClassId);
        Assert.True(results.Totals.TotalsVisible);
        Assert.DoesNotContain(
            results.PerCode ?? [],
            row => row.DisplayCode.Contains("LeerlingStory", StringComparison.Ordinal));
    }

    private async Task<(Guid AdminId, Guid SchoolId, Guid ClassId, Guid TeacherId)> SeedGroep78WithBuiltResultsAsync(
        int count)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var schoolId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var teacherId = Guid.NewGuid();
        var domain = $"g{schoolId:N}"[..12] + ".nl";
        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "Groep College",
            City = "Naaldwijk",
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
            FullName = "J. Visser",
            Role = UserRole.SchoolAdmin,
            SchoolId = schoolId,
            IsActive = true,
            AuthenticatorEnabled = true
        });
        db.Users.Add(new User
        {
            Id = teacherId,
            Email = $"t-{teacherId:N}@{domain}",
            FullName = "R. Jansen",
            Role = UserRole.Teacher,
            SchoolId = schoolId,
            IsActive = true,
            AuthenticatorEnabled = true
        });
        var classId = Guid.NewGuid();
        var schoolClass = new SchoolClass
        {
            Id = classId,
            SchoolId = schoolId,
            Name = "7A",
            Level = SchoolLevel.Groep78,
            Year = 7,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = count,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.SchoolClasses.Add(schoolClass);
        db.TeacherClassAssignments.Add(new TeacherClassAssignment
        {
            TeacherUserId = teacherId,
            SchoolClassId = classId,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var generated = await codes.GenerateAsync(count, schoolClass);
        var registry = scope.ServiceProvider.GetRequiredService<IPupilQuestionSetRegistry>();
        var bank = registry.Get(PupilQuestionSet.Groep78).Bank;
        var answers = bank.AllItems.ToDictionary(i => i.Id, _ => 4);
        var answersJson = JsonSerializer.Serialize(answers);
        var vakScoresJson = PupilVakScores.Serialize(
            PupilVakScores.AllSubjectKeys.ToDictionary(k => k, _ => (4, 4)));
        var now = DateTime.UtcNow;
        foreach (var code in generated)
        {
            db.PupilProgresses.Add(new PupilProgress
            {
                PupilCodeId = code.Id,
                AnswersJson = answersJson,
                CurrentIndex = bank.AllItems.Count,
                LikesJson = """["dieren","sport"]""",
                DislikesJson = """["lang-stilzitten"]""",
                VakScoresJson = vakScoresJson,
                StartedAtUtc = now.AddMinutes(-25),
                UpdatedAtUtc = now,
                CompletedAtUtc = now
            });
        }

        await db.SaveChangesAsync();
        var builder = scope.ServiceProvider.GetRequiredService<IPupilResultBuilder>();
        foreach (var code in generated)
        {
            await builder.BuildAsync(code.Id);
        }

        return (adminId, schoolId, classId, teacherId);
    }

    private async Task EnableSchoolsAsync(bool enabled, bool perCode)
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
        row.SchoolPerCodeResultsEnabled = perCode;
        await db.SaveChangesAsync();
    }

    private async Task<(Guid AdminId, Guid SchoolId, Guid ClassId)> SeedMboHboClassAsync(int codeCount)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var schoolId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var domain = $"m{schoolId:N}.nl"[..20] + ".nl";
        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "MBO Teacher College",
            City = "Naaldwijk",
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
            FullName = "J. Visser",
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
            Name = "M2T",
            Level = SchoolLevel.Mbo2,
            Year = 2,
            QuestionSet = PupilQuestionSet.MboHbo,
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

    private async Task<(Guid AdminId, Guid SchoolId, Guid ClassId)> SeedSchoolWithClassAsync(
        string className,
        int codeCount)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var schoolId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var domain = $"t{schoolId:N}.nl"[..20] + ".nl";
        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "Teacher College",
            City = "Naaldwijk",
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
            FullName = "J. Visser",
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
        var codes = scope.ServiceProvider.GetRequiredService<Infrastructure.Scholen.IPupilCodeService>();
        await codes.GenerateAsync(codeCount, schoolClass);
        return (adminId, schoolId, classId);
    }

    private async Task<Guid> SeedExtraClassAsync(Guid schoolId, string name, int codeCount)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var classId = Guid.NewGuid();
        var schoolClass = new SchoolClass
        {
            Id = classId,
            SchoolId = schoolId,
            Name = name,
            Level = SchoolLevel.Mavo,
            Year = 3,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = codeCount,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.SchoolClasses.Add(schoolClass);
        await db.SaveChangesAsync();
        var codes = scope.ServiceProvider.GetRequiredService<Infrastructure.Scholen.IPupilCodeService>();
        await codes.GenerateAsync(codeCount, schoolClass);
        return classId;
    }

    private async Task<Guid> SeedClassWithYearAsync(Guid schoolId, string name, int schoolYearStart)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var classId = Guid.NewGuid();
        db.SchoolClasses.Add(new SchoolClass
        {
            Id = classId,
            SchoolId = schoolId,
            Name = name,
            Level = SchoolLevel.Groep78,
            Year = 7,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = schoolYearStart,
            PupilCount = 2,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        return classId;
    }

    private async Task<Guid> SeedClassOnInactiveSchoolAsync(string name)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var schoolId = Guid.NewGuid();
        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "Inactive",
            City = "X",
            AllowedEmailDomains = "[]",
            IsActive = false,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _factory.AdminId
        });
        var classId = Guid.NewGuid();
        db.SchoolClasses.Add(new SchoolClass
        {
            Id = classId,
            SchoolId = schoolId,
            Name = name,
            Level = SchoolLevel.Groep78,
            Year = 7,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 2,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        return classId;
    }

    private async Task<Guid> SeedForeignClassAsync()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var schoolId = Guid.NewGuid();
        db.Schools.Add(new School
        {
            Id = schoolId,
            Name = "Other",
            City = "X",
            AllowedEmailDomains = "[]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _factory.AdminId
        });
        var classId = Guid.NewGuid();
        db.SchoolClasses.Add(new SchoolClass
        {
            Id = classId,
            SchoolId = schoolId,
            Name = "FX",
            Level = SchoolLevel.Havo,
            Year = 1,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 2,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        return classId;
    }

    private async Task<Guid> SeedTeacherAsync(Guid schoolId, IReadOnlyList<Guid> classIds)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var id = Guid.NewGuid();
        db.Users.Add(new User
        {
            Id = id,
            Email = $"t-{id:N}@school.nl",
            FullName = "R. Jansen",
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

    private async Task AssignTeacherAsync(Guid userId, Guid classId)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        db.TeacherClassAssignments.Add(new TeacherClassAssignment
        {
            TeacherUserId = userId,
            SchoolClassId = classId,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }

    private async Task SeedCompletedResultsAsync(
        Guid classId,
        int count,
        IReadOnlyList<string>? dreamKeys = null,
        int skip = 0)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = await db.PupilCodes.Where(c => c.SchoolClassId == classId)
            .OrderBy(c => c.Number)
            .Skip(skip)
            .Take(count)
            .ToListAsync();
        for (var i = 0; i < codes.Count; i++)
        {
            var c = codes[i];
            if (await db.PupilResults.AnyAsync(r => r.PupilCodeId == c.Id))
            {
                continue;
            }

            c.Status = PupilCodeStatus.Completed;
            var dream = dreamKeys is not null && i < dreamKeys.Count ? dreamKeys[i] : "arts";
            db.PupilResults.Add(new PupilResult
            {
                PupilCodeId = c.Id,
                SchoolClassId = classId,
                CompletedAtUtc = DateTime.UtcNow,
                HollandCode = "SAE",
                TopValue = "Helpen",
                TopCulture = "Klein team",
                DreamJobKey = dream,
                CompetenceScoresJson = """{"samenwerken":3.2,"communiceren":2.8}""",
                RiasecScoresJson = """{"S":3,"A":2,"E":1}""",
                ValuesScoresJson = "{}",
                CultureScoresJson = "{}",
                ScoringVersion = "1",
                StoryTemplateVersion = "t",
                StoryKeysJson = "[]"
            });
            db.PupilProgresses.Add(new PupilProgress
            {
                PupilCodeId = c.Id,
                AnswersJson = "{}",
                CurrentIndex = 60,
                LikesJson = """["tekenen"]""",
                DislikesJson = """["stilzitten"]""",
                LikeOtherWord = "fietsen",
                StartedAtUtc = DateTime.UtcNow.AddMinutes(-40),
                UpdatedAtUtc = DateTime.UtcNow,
                CompletedAtUtc = DateTime.UtcNow
            });
        }

        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Class_export_requires_confirmed_and_logs_school_scope()
    {
        await EnableSchoolsAsync(true, perCode: true);
        var (_, schoolId, classId) = await SeedSchoolWithClassAsync("3A", codeCount: 3);
        var teacherId = await SeedTeacherAsync(schoolId, [classId]);
        using var client = TeacherClient(teacherId);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            (await client.GetAsync($"api/teacher/classes/{classId}/codelist.csv")).StatusCode);
        Assert.Equal(
            HttpStatusCode.OK,
            (await client.GetAsync($"api/teacher/classes/{classId}/codelist.csv?confirmed=1")).StatusCode);

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        Assert.True(await db.PersonalDataAccessLogs.AnyAsync(l =>
            l.SchoolId == schoolId
            && l.SchoolClassId == classId
            && l.Resource == "school.codelist"
            && l.Action == "csv"));
    }
}
