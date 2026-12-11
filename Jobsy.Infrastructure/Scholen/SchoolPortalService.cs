using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jobsy.Core.Admin;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Scholen;

public interface ISchoolPortalService
{
    Task EnsureTestWindowsClosedAsync(Guid schoolId, CancellationToken cancellationToken = default);

    Task<SchoolDashboardDto> GetDashboardAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SchoolTodoItemDto>> GetTodosAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SchoolPortalClassListItemDto>> ListClassesAsync(
        ClaimsPrincipal user,
        int? schoolYearStart,
        CancellationToken cancellationToken = default);

    Task<SchoolPortalClassDetailDto?> GetClassAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalClassDetailDto? Detail, string? Error)> CreateClassAsync(
        ClaimsPrincipal user,
        CreateSchoolClassRequest request,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalClassDetailDto? Detail, string? Error, string? ErrorCode)> UpdateClassAsync(
        ClaimsPrincipal user,
        Guid classId,
        UpdateSchoolClassRequest request,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, string? Error)> DeleteClassAsync(
        ClaimsPrincipal user,
        Guid classId,
        string confirmName,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalClassDetailDto? Detail, string? Error)> AddCodesAsync(
        ClaimsPrincipal user,
        Guid classId,
        int count,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalCodeRowDto? Row, string? Error)> ReplaceCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, string? Error)> DeleteCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildCodeListPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildCodeListCsvAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildSchoolClassTotalsCsvAsync(
        ClaimsPrincipal user,
        PupilQuestionSet? questionSetFilter,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildSchoolPerCodeCsvAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildOuderstrookjesPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildSingleOuderstrookjePdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalClassDetailDto? Detail, string? Error, string? ErrorCode)> SetParentalConfirmationAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool confirmed,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalClassDetailDto? Detail, string? Error, string? ErrorCode)> SetTestWindowAsync(
        ClaimsPrincipal user,
        Guid classId,
        string action,
        DateOnly? closesOn,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalResultsDto? Results, string? Error)> GetResultsAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SchoolPortalTeacherListItemDto>> ListTeachersAsync(
        ClaimsPrincipal user,
        Guid? classIdFilter,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, string? Error)> ChangeStaffRoleAsync(
        ClaimsPrincipal user,
        Guid staffUserId,
        string role,
        CancellationToken cancellationToken = default);

    Task<(SchoolStaffInviteResultDto? Result, string? Error, string? ErrorCode)> InviteTeacherAsync(
        ClaimsPrincipal user,
        InviteTeacherRequest request,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, string? Error)> AssignTeacherClassesAsync(
        ClaimsPrincipal user,
        Guid teacherUserId,
        IReadOnlyList<Guid> classIds,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, string? Error)> RemoveTeacherAsync(
        ClaimsPrincipal user,
        Guid teacherUserId,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, string? Error)> ResendTeacherInviteAsync(
        ClaimsPrincipal user,
        Guid teacherUserId,
        CancellationToken cancellationToken = default);

    Task<SchoolProfileDto?> GetProfileAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);

    Task<SchoolPrivacyDto?> GetPrivacyAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildSchoolAdminHandleidingPdfAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildTeacherHandleidingPdfAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default);

    Task<(SchoolEarlyDeleteResult? Result, string? Error)> DeleteCurrentSchoolYearDataAsync(
        ClaimsPrincipal user,
        string confirmPhrase,
        CancellationToken cancellationToken = default);
}

public sealed class SchoolPortalService : ISchoolPortalService
{
    public const int MaxCodesPerClass = 40;
    private static readonly Regex ClassNameRegex = new(
        @"^[\p{L}\d][\p{L}\d\-+./ ]*$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly TimeZoneInfo Amsterdam = ResolveAmsterdam();

    private static TimeZoneInfo ResolveAmsterdam()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Amsterdam");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        }
    }

    private readonly JobsyDbContext _db;
    private readonly ISchoolScopeService _scope;
    private readonly IPupilCodeService _codes;
    private readonly ISchoolCodeListPdfService _pdf;
    private readonly IParentOuderstrookjesPdfService _ouderstrookjesPdf;
    private readonly ISchoolStaffInviteService _invites;
    private readonly IPlatformFeatureService _features;
    private readonly IPersonalDataAccessLogger _accessLog;
    private readonly ISchoolAggregateSnapshotter _snapshotter;
    private readonly ISchoolRetentionService _retention;
    private readonly IPupilQuestionSetRegistry _registry;
    private readonly IAdminAuditLog _audit;
    private readonly ISchoolHandleidingPdfStore _handleiding;

    public SchoolPortalService(
        JobsyDbContext db,
        ISchoolScopeService scope,
        IPupilCodeService codes,
        ISchoolCodeListPdfService pdf,
        IParentOuderstrookjesPdfService ouderstrookjesPdf,
        ISchoolStaffInviteService invites,
        IPlatformFeatureService features,
        IPersonalDataAccessLogger accessLog,
        ISchoolAggregateSnapshotter snapshotter,
        ISchoolRetentionService retention,
        IPupilQuestionSetRegistry registry,
        IAdminAuditLog audit,
        ISchoolHandleidingPdfStore handleiding)
    {
        _db = db;
        _scope = scope;
        _codes = codes;
        _pdf = pdf;
        _ouderstrookjesPdf = ouderstrookjesPdf;
        _invites = invites;
        _features = features;
        _accessLog = accessLog;
        _snapshotter = snapshotter;
        _retention = retention;
        _registry = registry;
        _audit = audit;
        _handleiding = handleiding;
    }

    public async Task EnsureTestWindowsClosedAsync(Guid schoolId, CancellationToken cancellationToken = default)
    {
        var today = TodayAmsterdam();
        var open = await _db.SchoolClasses
            .Where(c => c.SchoolId == schoolId
                        && c.TestWindow == TestWindowState.Open
                        && c.TestWindowClosesOn != null
                        && c.TestWindowClosesOn < today)
            .ToListAsync(cancellationToken);
        if (open.Count == 0)
        {
            return;
        }

        foreach (var c in open)
        {
            c.TestWindow = TestWindowState.Closed;
        }

        await _db.SaveChangesAsync(cancellationToken);

        foreach (var year in open.Select(c => c.SchoolYearStart).Distinct())
        {
            await _snapshotter.SnapshotSchoolYearAsync(schoolId, year, cancellationToken);
        }
    }

    public async Task<SchoolDashboardDto> GetDashboardAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        await EnsureTestWindowsClosedAsync(schoolId, cancellationToken);
        var school = await _db.Schools.AsNoTracking().FirstAsync(s => s.Id == schoolId, cancellationToken);
        var snap = await _features.GetAsync(cancellationToken);
        var yearStart = SchoolYear.Current(TodayAmsterdam(), snap.SchoolRetentionCutoffMonth, snap.SchoolRetentionCutoffDay);

        var classes = await _db.SchoolClasses.AsNoTracking()
            .Where(c => c.SchoolId == schoolId && c.SchoolYearStart == yearStart)
            .Include(c => c.TeacherAssignments)
            .Include(c => c.PupilCodes)
            .OrderBy(c => c.Year).ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        var teacherIds = classes.SelectMany(c => c.TeacherAssignments.Select(a => a.TeacherUserId)).Distinct().ToList();
        var teachers = await _db.Users.AsNoTracking()
            .Where(u => u.SchoolId == schoolId && (u.Role == UserRole.Teacher || u.Role == UserRole.SchoolAdmin))
            .ToListAsync(cancellationToken);
        var teacherMap = teachers.ToDictionary(t => t.Id);

        var codeCount = classes.Sum(c => c.PupilCodes.Count);
        var completed = classes.Sum(c => c.PupilCodes.Count(p => p.Status == PupilCodeStatus.Completed));
        var withoutMfa = teachers.Count(t => t.IsActive && !t.AuthenticatorEnabled && t.Role == UserRole.Teacher);

        var classRows = classes.Select(c =>
        {
            var names = c.TeacherAssignments
                .Select(a => teacherMap.GetValueOrDefault(a.TeacherUserId)?.FullName)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Cast<string>()
                .ToList();
            var codes = c.PupilCodes.Count;
            var done = c.PupilCodes.Count(p => p.Status == PupilCodeStatus.Completed);
            var started = c.PupilCodes.Count(p => p.Status is PupilCodeStatus.InProgress or PupilCodeStatus.Completed);
            return new SchoolDashboardClassRowDto(
                c.Id,
                c.Name,
                names.Count == 0 ? null : string.Join(", ", names),
                codes,
                started,
                done,
                codes == 0 ? 0 : Math.Round(100d * done / codes, 0),
                c.TestWindow,
                c.TestWindowClosesOn);
        }).ToList();

        var todos = await BuildTodosInternalAsync(schoolId, classes, snap, maxItems: 5, cancellationToken);

        // One test at a time — never mix G78 + VO on the dashboard RIASEC strip.
        IReadOnlyList<NamedCountDto>? riasec = null;
        var completedBySet = classes
            .SelectMany(c => c.PupilCodes
                .Where(p => p.Status == PupilCodeStatus.Completed)
                .Select(p => (p.Id, c.QuestionSet)))
            .GroupBy(x => x.QuestionSet)
            .Select(g => (Set: g.Key, Ids: g.Select(x => x.Id).ToList()))
            .OrderByDescending(g => g.Ids.Count)
            .FirstOrDefault();
        if (completedBySet.Ids is { Count: >= SchoolAnonymity.MinGroupSize })
        {
            var results = await _db.PupilResults.AsNoTracking()
                .Where(r => completedBySet.Ids.Contains(r.PupilCodeId))
                .ToListAsync(cancellationToken);
            riasec = ClassResultsAggregator.SchoolRiasecTop3(results, completedBySet.Set)
                .Select(n => new NamedCountDto(n.Key, n.Count))
                .ToList();
        }

        return new SchoolDashboardDto(
            school.Name,
            school.City,
            SchoolYear.Label(yearStart),
            classes.Count,
            codeCount,
            completed,
            codeCount == 0 ? 0 : Math.Round(100d * completed / codeCount, 0),
            teachers.Count(t => t.IsActive && t.Role == UserRole.Teacher),
            withoutMfa,
            classRows,
            todos,
            riasec,
            BuildRetentionBanner(today: TodayAmsterdam(), yearStart, snap.SchoolRetentionCutoffMonth, snap.SchoolRetentionCutoffDay));
    }

    public async Task<IReadOnlyList<SchoolTodoItemDto>> GetTodosAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        await EnsureTestWindowsClosedAsync(schoolId, cancellationToken);
        var snap = await _features.GetAsync(cancellationToken);
        var yearStart = SchoolYear.Current(TodayAmsterdam(), snap.SchoolRetentionCutoffMonth, snap.SchoolRetentionCutoffDay);
        var classes = await _db.SchoolClasses.AsNoTracking()
            .Where(c => c.SchoolId == schoolId && c.SchoolYearStart == yearStart)
            .Include(c => c.TeacherAssignments)
            .Include(c => c.PupilCodes)
            .ToListAsync(cancellationToken);
        return await BuildTodosInternalAsync(schoolId, classes, snap, maxItems: int.MaxValue, cancellationToken);
    }

    public async Task<IReadOnlyList<SchoolPortalClassListItemDto>> ListClassesAsync(
        ClaimsPrincipal user,
        int? schoolYearStart,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        await EnsureTestWindowsClosedAsync(schoolId, cancellationToken);
        var snap = await _features.GetAsync(cancellationToken);
        var year = schoolYearStart
                   ?? SchoolYear.Current(TodayAmsterdam(), snap.SchoolRetentionCutoffMonth, snap.SchoolRetentionCutoffDay);

        var classes = await _db.SchoolClasses.AsNoTracking()
            .Where(c => c.SchoolId == schoolId && c.SchoolYearStart == year)
            .Include(c => c.TeacherAssignments)
            .Include(c => c.PupilCodes)
            .OrderBy(c => c.Year).ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        var teacherIds = classes.SelectMany(c => c.TeacherAssignments.Select(a => a.TeacherUserId)).Distinct().ToList();
        var teacherNames = await _db.Users.AsNoTracking()
            .Where(u => teacherIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        return classes.Select(c => new SchoolPortalClassListItemDto(
            c.Id,
            c.Name,
            c.Level,
            c.Year,
            c.SchoolYearStart,
            SchoolYear.Label(c.SchoolYearStart),
            c.TeacherAssignments
                .Select(a => teacherNames.GetValueOrDefault(a.TeacherUserId) ?? "")
                .Where(n => n.Length > 0)
                .ToList(),
            c.PupilCodes.Count,
            c.PupilCodes.Count(p => p.Status == PupilCodeStatus.Completed),
            c.ParentalInfoConfirmedAtUtc != null,
            c.TestWindow,
            c.TestWindowClosesOn,
            c.QuestionSet)).ToList();
    }

    public async Task<SchoolPortalClassDetailDto?> GetClassAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        await EnsureTestWindowsClosedAsync(schoolId, cancellationToken);
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return null;
        }

        return await MapClassDetailAsync(classId, cancellationToken);
    }

    public async Task<(SchoolPortalClassDetailDto? Detail, string? Error)> CreateClassAsync(
        ClaimsPrincipal user,
        CreateSchoolClassRequest request,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        if (!RoleClaimMatching.HasRole(user, JobsyRoles.SchoolAdmin))
        {
            return (null, "forbidden");
        }

        var nameError = ValidateClassName(request.ClassName);
        if (nameError is not null)
        {
            return (null, nameError);
        }

        var yearError = SchoolLevelRules.ValidateYear(request.Level, request.Year);
        if (yearError is not null)
        {
            return (null, yearError);
        }

        if (request.PupilCount is < 1 or > MaxCodesPerClass)
        {
            return (null, $"Aantal leerlingen moet 1–{MaxCodesPerClass} zijn.");
        }

        var snap = await _features.GetAsync(cancellationToken);
        var yearStart = request.SchoolYearStart
                        ?? SchoolYear.Current(TodayAmsterdam(), snap.SchoolRetentionCutoffMonth, snap.SchoolRetentionCutoffDay);
        var name = request.ClassName.Trim();

        if (await _db.SchoolClasses.AnyAsync(
                c => c.SchoolId == schoolId && c.SchoolYearStart == yearStart && c.Name == name,
                cancellationToken))
        {
            return (null, "Er bestaat al een klas met deze naam in dit schooljaar.");
        }

        var teacherIds = (request.TeacherUserIds ?? []).Distinct().ToList();
        if (teacherIds.Count > 0)
        {
            var ok = await TeachersBelongToSchoolAsync(schoolId, teacherIds, cancellationToken);
            if (!ok)
            {
                return (null, "Een of meer leraren horen niet bij deze school.");
            }
        }

        var entity = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = schoolId,
            Name = name,
            Level = request.Level,
            QuestionSet = SchoolLevelRules.QuestionSetFor(request.Level),
            Year = request.Year,
            SchoolYearStart = yearStart,
            PupilCount = request.PupilCount,
            TestWindow = TestWindowState.NotOpen,
            CreatedAtUtc = DateTime.UtcNow
        };
        _db.SchoolClasses.Add(entity);
        foreach (var tid in teacherIds)
        {
            _db.TeacherClassAssignments.Add(new TeacherClassAssignment
            {
                TeacherUserId = tid,
                SchoolClassId = entity.Id,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        await _codes.GenerateAsync(request.PupilCount, entity, cancellationToken);
        return (await MapClassDetailAsync(entity.Id, cancellationToken), null);
    }

    public async Task<(SchoolPortalClassDetailDto? Detail, string? Error, string? ErrorCode)> UpdateClassAsync(
        ClaimsPrincipal user,
        Guid classId,
        UpdateSchoolClassRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return (null, "not_found", "not_found");
        }

        var nameError = ValidateClassName(request.ClassName);
        if (nameError is not null)
        {
            return (null, nameError, "validation");
        }

        var yearError = SchoolLevelRules.ValidateYear(request.Level, request.Year);
        if (yearError is not null)
        {
            return (null, yearError, "validation");
        }

        var entity = await _db.SchoolClasses
            .Include(c => c.TeacherAssignments)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (entity is null)
        {
            return (null, "not_found", "not_found");
        }

        if (SchoolLevelRules.StartedCodesBlockChange(entity.Level, request.Level)
            && await ClassHasStartedCodesAsync(classId, cancellationToken))
        {
            return (null,
                "Soort klas ligt vast: er zijn al leerlingen van deze klas begonnen.",
                "level_locked");
        }

        var name = request.ClassName.Trim();
        if (await _db.SchoolClasses.AnyAsync(
                c => c.SchoolId == entity.SchoolId
                     && c.SchoolYearStart == entity.SchoolYearStart
                     && c.Name == name
                     && c.Id != classId,
                cancellationToken))
        {
            return (null, "Er bestaat al een klas met deze naam in dit schooljaar.", "validation");
        }

        var teacherIds = (request.TeacherUserIds ?? []).Distinct().ToList();
        if (teacherIds.Count > 0
            && !await TeachersBelongToSchoolAsync(entity.SchoolId, teacherIds, cancellationToken))
        {
            return (null, "Een of meer leraren horen niet bij deze school.", "validation");
        }

        entity.Name = name;
        entity.Level = request.Level;
        entity.QuestionSet = SchoolLevelRules.QuestionSetFor(request.Level);
        entity.Year = request.Year;

        _db.TeacherClassAssignments.RemoveRange(entity.TeacherAssignments);
        foreach (var tid in teacherIds)
        {
            _db.TeacherClassAssignments.Add(new TeacherClassAssignment
            {
                TeacherUserId = tid,
                SchoolClassId = entity.Id,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        return (await MapClassDetailAsync(classId, cancellationToken), null, null);
    }

    public async Task<(bool Ok, string? Error)> DeleteClassAsync(
        ClaimsPrincipal user,
        Guid classId,
        string confirmName,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return (false, "not_found");
        }

        var entity = await _db.SchoolClasses.FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (entity is null)
        {
            return (false, "not_found");
        }

        if (!string.Equals(confirmName?.Trim(), entity.Name, StringComparison.Ordinal))
        {
            return (false, "Typ de klasnaam ter bevestiging.");
        }

        _db.SchoolClasses.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(SchoolPortalClassDetailDto? Detail, string? Error)> AddCodesAsync(
        ClaimsPrincipal user,
        Guid classId,
        int count,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return (null, "not_found");
        }

        if (count < 1)
        {
            return (null, "Aantal moet minstens 1 zijn.");
        }

        var entity = await _db.SchoolClasses
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (entity is null)
        {
            return (null, "not_found");
        }

        var current = await _db.PupilCodes.CountAsync(c => c.SchoolClassId == classId, cancellationToken);
        if (current + count > MaxCodesPerClass)
        {
            return (null, $"Maximaal {MaxCodesPerClass} codes per klas (nu {current}).");
        }

        try
        {
            await _codes.GenerateAsync(count, entity, cancellationToken);
            entity.PupilCount = await _db.PupilCodes.CountAsync(c => c.SchoolClassId == classId, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException) when (count == 1)
        {
            current = await _db.PupilCodes.CountAsync(c => c.SchoolClassId == classId, cancellationToken);
            if (current + count > MaxCodesPerClass)
            {
                return (null, $"Maximaal {MaxCodesPerClass} codes per klas (nu {current}).");
            }

            await _codes.GenerateAsync(count, entity, cancellationToken);
            entity.PupilCount = await _db.PupilCodes.CountAsync(c => c.SchoolClassId == classId, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        return (await MapClassDetailAsync(classId, cancellationToken), null);
    }

    public async Task<(SchoolPortalCodeRowDto? Row, string? Error)> ReplaceCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return (null, "not_found");
        }

        var code = await _db.PupilCodes
            .Include(c => c.Progress)
            .Include(c => c.SchoolClass)
            .FirstOrDefaultAsync(c => c.Id == codeId && c.SchoolClassId == classId, cancellationToken);
        if (code?.SchoolClass is null)
        {
            return (null, "not_found");
        }

        await _codes.ReplaceAsync(code, cancellationToken);
        var total = _registry.ForClass(code.SchoolClass).Bank.AllItems.Count;
        return (MapCodeRow(code, total), null);
    }

    public async Task<(bool Ok, string? Error)> DeleteCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return (false, "not_found");
        }

        var code = await _db.PupilCodes
            .Include(c => c.Progress)
            .Include(c => c.Result)
            .FirstOrDefaultAsync(c => c.Id == codeId && c.SchoolClassId == classId, cancellationToken);
        if (code is null)
        {
            return (false, "not_found");
        }

        if (code.Progress is not null)
        {
            _db.PupilProgresses.Remove(code.Progress);
        }

        if (code.Result is not null)
        {
            _db.PupilResults.Remove(code.Result);
        }

        _db.PupilCodes.Remove(code);

        var schoolClass = await _db.SchoolClasses.FirstAsync(c => c.Id == classId, cancellationToken);
        schoolClass.PupilCount = Math.Max(0, schoolClass.PupilCount - 1);
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildCodeListPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
    {
        if (!exportConfirmed)
        {
            return (null, null, "confirmation_required");
        }

        var pack = await LoadCodeListRowsAsync(user, classId, cancellationToken);
        if (pack is null)
        {
            return (null, null, "not_found");
        }

        var bytes = _pdf.Render(pack.Value.SchoolName, pack.Value.ClassName, pack.Value.YearLabel, pack.Value.Rows);
        await LogCodelistAccessAsync(user, classId, pack.Value.SchoolId, "pdf", cancellationToken);
        return (bytes, $"codelijst-{SanitizeFile(pack.Value.ClassName)}.pdf", null);
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildCodeListCsvAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
    {
        if (!exportConfirmed)
        {
            return (null, null, "confirmation_required");
        }

        var pack = await LoadCodeListRowsAsync(user, classId, cancellationToken);
        if (pack is null)
        {
            return (null, null, "not_found");
        }

        var bytes = SchoolCodeListCsv.Build(pack.Value.Rows);
        await LogCodelistAccessAsync(user, classId, pack.Value.SchoolId, "csv", cancellationToken);
        return (bytes, $"codelijst-{SanitizeFile(pack.Value.ClassName)}.csv", null);
    }

    public Task<(byte[]? Bytes, string? FileName, string? Error)> BuildOuderstrookjesPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
        => BuildOuderstrookjesPdfCoreAsync(user, classId, codeId: null, exportConfirmed, cancellationToken);

    public Task<(byte[]? Bytes, string? FileName, string? Error)> BuildSingleOuderstrookjePdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
        => BuildOuderstrookjesPdfCoreAsync(user, classId, codeId, exportConfirmed, cancellationToken);

    private async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildOuderstrookjesPdfCoreAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid? codeId,
        bool exportConfirmed,
        CancellationToken cancellationToken)
    {
        if (!exportConfirmed)
        {
            return (null, null, "confirmation_required");
        }

        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken)
            && !await _scope.CanTeachClassAsync(user, classId, cancellationToken))
        {
            return (null, null, "not_found");
        }

        await _codes.EnsureParentCodesForClassAsync(classId, cancellationToken);
        var schoolClass = await _db.SchoolClasses
            .Include(c => c.School)
            .Include(c => c.PupilCodes)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass?.School is null)
        {
            return (null, null, "not_found");
        }

        var codes = schoolClass.PupilCodes.OrderBy(c => c.Number).ToList();
        if (codeId is Guid single)
        {
            codes = codes.Where(c => c.Id == single).ToList();
            if (codes.Count == 0)
            {
                return (null, null, "not_found");
            }
        }

        var rows = codes.Select(c =>
        {
            var pupil = _codes.Unprotect(c.CodeProtected) is { } pr
                ? PupilCodeFormat.Display(pr)
                : "******";
            var parent = _codes.UnprotectParent(c.ParentCodeProtected) is { } pa
                ? ParentCodeFormat.Display(pa)
                : "******";
            var ends = ParentAccessEndsLabel(c);
            return new ParentOuderstrookjeRow(pupil, parent, ends);
        }).ToList();

        var bytes = _ouderstrookjesPdf.Render(rows);
        var now = DateTime.UtcNow;
        foreach (var c in codes)
        {
            c.ParentCodeStripPrintedAtUtc = now;
        }

        await _db.SaveChangesAsync(cancellationToken);
        var logResource = codeId is null ? "school.export.ouderstrookjes-pdf" : "school.export.ouderstrookje-pdf";
        await LogSchoolExportAsync(user, schoolClass.SchoolId, classId, logResource, "download", cancellationToken);
        var suffix = codeId is null
            ? SanitizeFile(schoolClass.Name)
            : SanitizeFile(codes[0].Number.ToString(CultureInfo.InvariantCulture));
        var fileName = codeId is null
            ? $"ouderstrookjes-{suffix}.pdf"
            : $"ouderstrookje-{suffix}.pdf";
        return (bytes, fileName, null);
    }

    private static string ParentAccessEndsLabel(PupilCode code)
    {
        var ends = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTimeFromUtc(
                code.CreatedAtUtc.Add(ParentPassportAuthDefaults.AccessWindow),
                Amsterdam));
        return ends.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildSchoolClassTotalsCsvAsync(
        ClaimsPrincipal user,
        PupilQuestionSet? questionSetFilter,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
    {
        if (!exportConfirmed)
        {
            return (null, null, "confirmation_required");
        }

        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var snap = await _features.GetAsync(cancellationToken);
        var yearStart = SchoolYear.Current(
            TodayAmsterdam(),
            snap.SchoolRetentionCutoffMonth,
            snap.SchoolRetentionCutoffDay);

        var classQuery = _db.SchoolClasses.AsNoTracking()
            .Where(c => c.SchoolId == schoolId && c.SchoolYearStart == yearStart);
        if (questionSetFilter is PupilQuestionSet qs)
        {
            classQuery = classQuery.Where(c => c.QuestionSet == qs);
        }

        var classes = await classQuery
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Level,
                c.Year,
                c.QuestionSet,
                c.PupilCount,
                Started = c.PupilCodes!.Count(pc => pc.Progress != null),
                Completed = c.PupilCodes!.Count(pc => pc.Status == PupilCodeStatus.Completed),
            })
            .ToListAsync(cancellationToken);

        var eligible = classes.Where(c => c.Completed >= 5).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("klas;niveau;leerjaar;vragenlijst;codes;gestart;afgerond");
        foreach (var c in eligible)
        {
            var setLabel = c.QuestionSet == PupilQuestionSet.Groep78 ? "groep78" : c.QuestionSet.ToString().ToLowerInvariant();
            sb.Append(EscapeCsvField(c.Name)).Append(';')
                .Append(c.Level).Append(';')
                .Append(c.Year.ToString(CultureInfo.InvariantCulture)).Append(';')
                .Append(setLabel).Append(';')
                .Append(c.PupilCount.ToString(CultureInfo.InvariantCulture)).Append(';')
                .Append(c.Started.ToString(CultureInfo.InvariantCulture)).Append(';')
                .Append(c.Completed.ToString(CultureInfo.InvariantCulture))
                .AppendLine();
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        await LogSchoolExportAsync(user, schoolId, classId: null, "school.export.klassentotalen-csv", "download", cancellationToken);
        var suffix = questionSetFilter?.ToString().ToLowerInvariant() ?? "alle";
        return (bytes, $"Lobsy_klassentotalen_{suffix}_{DateOnly.FromDateTime(DateTime.UtcNow):yyyy-MM-dd}.csv", null);
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildSchoolPerCodeCsvAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
    {
        if (!exportConfirmed)
        {
            return (null, null, "confirmation_required");
        }

        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return (null, null, "not_found");
        }

        var snap = await _features.GetAsync(cancellationToken);
        if (!snap.SchoolPerCodeResultsEnabled)
        {
            return (null, null, "per_code_disabled");
        }

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.PupilCodes)!.ThenInclude(c => c.Result)
            .Include(c => c.PupilCodes)!.ThenInclude(c => c.Progress)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return (null, null, "not_found");
        }

        var csv = BuildPerCodeCsvContent(schoolClass);
        await LogSchoolExportAsync(user, schoolClass.SchoolId, classId, "school.export.per-code-csv", "download", cancellationToken);
        var safeName = SanitizeFile(schoolClass.Name);
        return (csv, $"Lobsy_per-code_{safeName}_{DateOnly.FromDateTime(DateTime.UtcNow):yyyy-MM-dd}.csv", null);
    }

    public async Task<(SchoolPortalClassDetailDto? Detail, string? Error, string? ErrorCode)> SetParentalConfirmationAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool confirmed,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return (null, "not_found", "not_found");
        }

        var entity = await _db.SchoolClasses.FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (entity is null)
        {
            return (null, "not_found", "not_found");
        }

        var userId = GetUserId(user);
        if (confirmed)
        {
            entity.ParentalInfoConfirmedAtUtc = DateTime.UtcNow;
            entity.ParentalInfoConfirmedByUserId = userId;
            entity.ParentalInfoTextVersion = ParentalInfoTexts.CurrentVersion;
        }
        else
        {
            if (entity.TestWindow != TestWindowState.NotOpen)
            {
                return (null, "Bevestiging intrekken kan alleen zolang het testvenster nog nooit open is geweest.", "window_already_opened");
            }

            entity.ParentalInfoConfirmedAtUtc = null;
            entity.ParentalInfoConfirmedByUserId = null;
            entity.ParentalInfoTextVersion = null;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return (await MapClassDetailAsync(classId, cancellationToken), null, null);
    }

    public async Task<(SchoolPortalClassDetailDto? Detail, string? Error, string? ErrorCode)> SetTestWindowAsync(
        ClaimsPrincipal user,
        Guid classId,
        string action,
        DateOnly? closesOn,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return (null, "not_found", "not_found");
        }

        var entity = await _db.SchoolClasses
            .Include(c => c.School)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (entity is null)
        {
            return (null, "not_found", "not_found");
        }

        var act = (action ?? "").Trim().ToLowerInvariant();
        if (act is "open" or "reopen")
        {
            if (entity.School?.ProcessorAgreementSignedOn is null)
            {
                return (null,
                    "Eerst moet de verwerkersovereenkomst geregistreerd zijn.",
                    "processor_agreement_missing");
            }

            if (entity.ParentalInfoConfirmedAtUtc is null)
            {
                return (null,
                    "Bevestig eerst dat ouders zijn geïnformeerd.",
                    "parental_info_missing");
            }

            var snap = await _features.GetAsync(cancellationToken);
            var today = TodayAmsterdam();
            var cutoff = SchoolYear.EndsOn(
                entity.SchoolYearStart,
                snap.SchoolRetentionCutoffMonth,
                snap.SchoolRetentionCutoffDay);

            if (closesOn is DateOnly close)
            {
                if (close < today)
                {
                    return (null, "Sluitdatum moet vandaag of later zijn.", "invalid_closes_on");
                }

                if (close > cutoff)
                {
                    return (null, $"Sluitdatum mag niet na {cutoff:dd-MM-yyyy} liggen.", "invalid_closes_on");
                }

                entity.TestWindowClosesOn = close;
            }
            else if (act == "open")
            {
                entity.TestWindowClosesOn = null;
            }

            entity.TestWindow = TestWindowState.Open;
        }
        else if (act == "close")
        {
            entity.TestWindow = TestWindowState.Closed;
        }
        else
        {
            return (null, "Onbekende actie. Gebruik open, close of reopen.", "invalid_action");
        }

        await _db.SaveChangesAsync(cancellationToken);
        if (act == "close")
        {
            await _snapshotter.SnapshotSchoolYearAsync(entity.SchoolId, entity.SchoolYearStart, cancellationToken);
        }

        return (await MapClassDetailAsync(classId, cancellationToken), null, null);
    }

    public async Task<(SchoolPortalResultsDto? Results, string? Error)> GetResultsAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default)
    {
        // api/school is SchoolAdmin-only; foreign class → 404 via manage check.
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken))
        {
            return (null, "not_found");
        }

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.PupilCodes)
            .ThenInclude(pc => pc.Progress)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return (null, "not_found");
        }

        var results = await _db.PupilResults.AsNoTracking()
            .Where(r => r.SchoolClassId == classId)
            .ToListAsync(cancellationToken);
        var totals = ClassResultsAggregator.Aggregate(
            results, schoolClass.PupilCodes.Count, schoolClass.QuestionSet);

        var snap = await _features.GetAsync(cancellationToken);
        // D4: when setting off, perCode is null (server-enforced — not just UI-hidden).
        IReadOnlyList<SchoolPortalPerCodeResultDto>? perCode = null;
        if (snap.SchoolPerCodeResultsEnabled)
        {
            var byCode = results.ToDictionary(r => r.PupilCodeId);
            perCode = schoolClass.PupilCodes
                .OrderBy(c => c.Number)
                .Select(c =>
                {
                    var display = _codes.Unprotect(c.CodeProtected) is { } raw
                        ? PupilCodeFormat.Display(raw)
                        : "******";
                    return new SchoolPortalPerCodeResultDto(
                        c.Id,
                        display,
                        c.Status,
                        InterestCode: null,
                        TopValue: null,
                        DreamJobKey: null);
                })
                .ToList();
        }

        return (new SchoolPortalResultsDto(
            classId,
            schoolClass.Name,
            snap.SchoolPerCodeResultsEnabled,
            totals,
            perCode,
            schoolClass.QuestionSet), null);
    }

    public async Task<IReadOnlyList<SchoolPortalTeacherListItemDto>> ListTeachersAsync(
        ClaimsPrincipal user,
        Guid? classIdFilter,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var teachers = await _db.Users.AsNoTracking()
            .Where(u => u.SchoolId == schoolId
                        && (u.Role == UserRole.Teacher || u.Role == UserRole.SchoolAdmin)
                        && u.IsActive)
            .OrderBy(u => u.FullName)
            .ToListAsync(cancellationToken);

        var ids = teachers.Select(t => t.Id).ToList();
        var assignments = await _db.TeacherClassAssignments.AsNoTracking()
            .Where(a => ids.Contains(a.TeacherUserId))
            .Join(_db.SchoolClasses.AsNoTracking(),
                a => a.SchoolClassId,
                c => c.Id,
                (a, c) => new { a.TeacherUserId, c.Id, c.Name })
            .ToListAsync(cancellationToken);

        var list = teachers.Select(t =>
        {
            var classes = assignments
                .Where(a => a.TeacherUserId == t.Id)
                .Select(a => new SchoolPortalTeacherClassChipDto(a.Id, a.Name))
                .OrderBy(c => c.ClassName)
                .ToList();
            var staffRole = t.Role == UserRole.SchoolAdmin ? JobsyRoles.SchoolAdmin : JobsyRoles.Teacher;
            return new SchoolPortalTeacherListItemDto(
                t.Id,
                t.FullName,
                t.Email,
                classes,
                t.AuthenticatorEnabled,
                t.LastLoginAtUtc is null || !t.AuthenticatorEnabled,
                t.LastLoginAtUtc,
                t.IsActive,
                staffRole);
        }).ToList();

        if (classIdFilter is Guid filter)
        {
            list = list.Where(t => t.Classes.Any(c => c.ClassId == filter)).ToList();
        }

        return list;
    }

    public async Task<(SchoolStaffInviteResultDto? Result, string? Error, string? ErrorCode)> InviteTeacherAsync(
        ClaimsPrincipal user,
        InviteTeacherRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!RoleClaimMatching.HasRole(user, JobsyRoles.SchoolAdmin))
        {
            return (null, "forbidden", "forbidden");
        }

        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var actorId = GetUserId(user) ?? Guid.Empty;
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return (null, "Vul een naam in.", "name_required");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return (null, "Vul een school-e-mail in.", "email_required");
        }

        if (!LooksLikeEmail(request.Email))
        {
            return (null, "Dit e-mailadres klopt niet.", "email_invalid");
        }

        var classIds = (request.ClassIds ?? []).Distinct().ToList();
        if (classIds.Count > 0)
        {
            var count = await _db.SchoolClasses.CountAsync(
                c => c.SchoolId == schoolId && classIds.Contains(c.Id), cancellationToken);
            if (count != classIds.Count)
            {
                return (null, "Klassen moeten tot deze school behoren.", "invalid_class");
            }
        }

        var inviteRole = string.Equals(request.Role, JobsyRoles.SchoolAdmin, StringComparison.OrdinalIgnoreCase)
            ? JobsyRoles.SchoolAdmin
            : JobsyRoles.Teacher;

        try
        {
            var result = inviteRole == JobsyRoles.SchoolAdmin
                ? await _invites.InviteSchoolAdminAsync(
                    schoolId,
                    request.FullName,
                    request.Email,
                    actorId,
                    cancellationToken)
                : await _invites.InviteTeacherAsync(
                    schoolId,
                    request.FullName,
                    request.Email,
                    classIds,
                    actorId,
                    cancellationToken);
            return (new SchoolStaffInviteResultDto(
                result.InviteId,
                result.UserId,
                result.Email,
                result.Role,
                result.ExpiresAtUtc), null, null);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("email_domain_not_allowed", StringComparison.Ordinal))
        {
            return (null, "Gebruik een e-mailadres van de school.", "email_domain_not_allowed");
        }
        catch (ArgumentException ex)
        {
            return (null, string.IsNullOrWhiteSpace(ex.Message)
                ? "Dat lukte niet. Probeer het opnieuw."
                : ex.Message, "validation");
        }
        catch (InvalidOperationException ex)
        {
            return (null, ex.Message, "invite_failed");
        }
    }

    public async Task<(bool Ok, string? Error)> AssignTeacherClassesAsync(
        ClaimsPrincipal user,
        Guid teacherUserId,
        IReadOnlyList<Guid> classIds,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var teacher = await _db.Users.FirstOrDefaultAsync(
            u => u.Id == teacherUserId && u.SchoolId == schoolId
                 && (u.Role == UserRole.Teacher || u.Role == UserRole.SchoolAdmin),
            cancellationToken);
        if (teacher is null)
        {
            return (false, "not_found");
        }

        var ids = (classIds ?? []).Distinct().ToList();
        if (ids.Count > 0)
        {
            var count = await _db.SchoolClasses.CountAsync(
                c => c.SchoolId == schoolId && ids.Contains(c.Id), cancellationToken);
            if (count != ids.Count)
            {
                return (false, "Klassen moeten tot deze school behoren.");
            }
        }

        var existing = await _db.TeacherClassAssignments
            .Where(a => a.TeacherUserId == teacherUserId)
            .ToListAsync(cancellationToken);
        _db.TeacherClassAssignments.RemoveRange(existing);
        foreach (var cid in ids)
        {
            _db.TeacherClassAssignments.Add(new TeacherClassAssignment
            {
                TeacherUserId = teacherUserId,
                SchoolClassId = cid,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ChangeStaffRoleAsync(
        ClaimsPrincipal user,
        Guid staffUserId,
        string role,
        CancellationToken cancellationToken = default)
    {
        if (!RoleClaimMatching.HasRole(user, JobsyRoles.SchoolAdmin))
        {
            return (false, "forbidden");
        }

        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var actorId = GetUserId(user) ?? Guid.Empty;
        var target = await _db.Users.FirstOrDefaultAsync(
            u => u.Id == staffUserId && u.SchoolId == schoolId && u.IsActive,
            cancellationToken);
        if (target is null
            || target.Role is not (UserRole.Teacher or UserRole.SchoolAdmin))
        {
            return (false, "not_found");
        }

        var newRole = string.Equals(role, JobsyRoles.SchoolAdmin, StringComparison.OrdinalIgnoreCase)
            ? UserRole.SchoolAdmin
            : UserRole.Teacher;
        var oldStaffRole = target.Role == UserRole.SchoolAdmin
            ? JobsyRoles.SchoolAdmin
            : JobsyRoles.Teacher;
        var newStaffRole = newRole == UserRole.SchoolAdmin
            ? JobsyRoles.SchoolAdmin
            : JobsyRoles.Teacher;
        if (target.Role == newRole)
        {
            return (true, null);
        }

        if (target.Role == UserRole.SchoolAdmin && newRole == UserRole.Teacher)
        {
            var adminCount = await _db.Users.CountAsync(
                u => u.SchoolId == schoolId && u.Role == UserRole.SchoolAdmin && u.IsActive,
                cancellationToken);
            if (adminCount <= 1)
            {
                return (false, "Er moet altijd één schoolbeheerder zijn.");
            }
        }

        _audit.Stage(new AdminAuditEntry(
            AdminAuditKeys.UserRoleChange,
            AdminAuditKeys.TargetTypes.User,
            TargetId: target.Id.ToString("D"),
            TargetLabel: target.FullName,
            DetailsJson: JsonSerializer.Serialize(new { from = oldStaffRole, to = newStaffRole }),
            ActorUserId: actorId,
            ActorRole: JobsyRoles.SchoolAdmin,
            ActorKind: AdminAuditKeys.ActorKinds.Admin));
        target.Role = newRole;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> RemoveTeacherAsync(
        ClaimsPrincipal user,
        Guid teacherUserId,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var teacher = await _db.Users.FirstOrDefaultAsync(
            u => u.Id == teacherUserId && u.SchoolId == schoolId && u.Role == UserRole.Teacher,
            cancellationToken);
        if (teacher is null)
        {
            return (false, "not_found");
        }

        var assignments = await _db.TeacherClassAssignments
            .Where(a => a.TeacherUserId == teacherUserId)
            .ToListAsync(cancellationToken);
        _db.TeacherClassAssignments.RemoveRange(assignments);
        teacher.IsActive = false;
        teacher.SessionVersion++;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ResendTeacherInviteAsync(
        ClaimsPrincipal user,
        Guid teacherUserId,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var teacher = await _db.Users.AsNoTracking().FirstOrDefaultAsync(
            u => u.Id == teacherUserId && u.SchoolId == schoolId && u.Role == UserRole.Teacher,
            cancellationToken);
        if (teacher is null)
        {
            return (false, "not_found");
        }

        var classIds = await _db.TeacherClassAssignments.AsNoTracking()
            .Where(a => a.TeacherUserId == teacherUserId)
            .Select(a => a.SchoolClassId)
            .ToListAsync(cancellationToken);
        var actorId = GetUserId(user) ?? Guid.Empty;
        try
        {
            await _invites.InviteTeacherAsync(
                schoolId, teacher.FullName, teacher.Email, classIds, actorId, cancellationToken);
            return (true, null);
        }
        catch (InvalidOperationException ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<SchoolProfileDto?> GetProfileAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var school = await _db.Schools.AsNoTracking().FirstOrDefaultAsync(s => s.Id == schoolId, cancellationToken);
        if (school is null)
        {
            return null;
        }

        var domains = ParseDomains(school.AllowedEmailDomains);
        return new SchoolProfileDto(
            school.Id,
            school.Name,
            school.City,
            school.BrinCode,
            domains,
            school.ProcessorAgreementSignedOn,
            school.ProcessorAgreementVersion,
            school.IsActive);
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildSchoolAdminHandleidingPdfAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        if (!RoleClaimMatching.HasRole(user, JobsyRoles.SchoolAdmin))
        {
            return (null, null, "forbidden");
        }

        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var bytes = _handleiding.BeheerderBytes;
        await LogSchoolExportAsync(
            user,
            schoolId,
            classId: null,
            SchoolHandleidingFiles.BeheerderLogResource,
            "download",
            cancellationToken);
        return (bytes, SchoolHandleidingFiles.BeheerderDownloadFileName, null);
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildTeacherHandleidingPdfAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        if (!RoleClaimMatching.HasRole(user, JobsyRoles.Teacher))
        {
            return (null, null, "forbidden");
        }

        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var bytes = _handleiding.LeraarBytes;
        await LogSchoolExportAsync(
            user,
            schoolId,
            classId: null,
            SchoolHandleidingFiles.LeraarLogResource,
            "download",
            cancellationToken);
        return (bytes, SchoolHandleidingFiles.LeraarDownloadFileName, null);
    }

    public async Task<SchoolPrivacyDto?> GetPrivacyAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var school = await _db.Schools.AsNoTracking().FirstOrDefaultAsync(s => s.Id == schoolId, cancellationToken);
        if (school is null)
        {
            return null;
        }

        var snap = await _features.GetAsync(cancellationToken);
        var today = TodayAmsterdam();
        var yearStart = SchoolYear.Current(today, snap.SchoolRetentionCutoffMonth, snap.SchoolRetentionCutoffDay);
        var cutoff = SchoolYear.EndsOn(yearStart, snap.SchoolRetentionCutoffMonth, snap.SchoolRetentionCutoffDay);

        var classes = await _db.SchoolClasses.AsNoTracking()
            .Where(c => c.SchoolId == schoolId && c.SchoolYearStart == yearStart)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
        var confirmerIds = classes
            .Where(c => c.ParentalInfoConfirmedByUserId is not null)
            .Select(c => c.ParentalInfoConfirmedByUserId!.Value)
            .Distinct()
            .ToList();
        var names = await _db.Users.AsNoTracking()
            .Where(u => confirmerIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var itemCountBySet = classes
            .GroupBy(c => c.QuestionSet)
            .ToDictionary(
                g => g.Key,
                g => g.Key == PupilQuestionSet.Groep78
                    ? _registry.GetGroep78(PupilG78ScoringVersions.V3).Bank.AllItems.Count
                    : 100);
        var letters = itemCountBySet.Keys
            .OrderBy(s => (int)s)
            .Select(s => new SchoolOuderbriefDto(s, OuderbriefTemplate.For(s, itemCountBySet[s])))
            .ToList();

        var downloads = await LoadRecentDownloadLogAsync(schoolId, cancellationToken);

        return new SchoolPrivacyDto(
            school.ProcessorAgreementSignedOn,
            school.ProcessorAgreementVersion,
            cutoff,
            SchoolYear.Label(yearStart),
            classes.Select(c => new SchoolPrivacyClassConfirmationDto(
                c.Id,
                c.Name,
                c.ParentalInfoConfirmedAtUtc != null,
                c.ParentalInfoConfirmedAtUtc,
                c.ParentalInfoConfirmedByUserId is Guid id
                    ? names.GetValueOrDefault(id)
                    : null)).ToList(),
            letters,
            downloads);
    }

    public async Task<(SchoolEarlyDeleteResult? Result, string? Error)> DeleteCurrentSchoolYearDataAsync(
        ClaimsPrincipal user,
        string confirmPhrase,
        CancellationToken cancellationToken = default)
    {
        if (!string.Equals(
                confirmPhrase?.Trim(),
                SchoolRetentionService.ConfirmDeleteYearPhrase,
                StringComparison.Ordinal))
        {
            return (null, "Typ VERWIJDER ter bevestiging.");
        }

        var schoolId = _scope.GetSchoolIdOrThrow(user);
        var snap = await _features.GetAsync(cancellationToken);
        var yearStart = SchoolYear.Current(
            TodayAmsterdam(),
            snap.SchoolRetentionCutoffMonth,
            snap.SchoolRetentionCutoffDay);
        var result = await _retention.DeleteSchoolYearNowAsync(schoolId, yearStart, cancellationToken);
        return (result, null);
    }

    private async Task<IReadOnlyList<SchoolTodoItemDto>> BuildTodosInternalAsync(
        Guid schoolId,
        List<SchoolClass> classes,
        PlatformFeatureSnapshot snap,
        int maxItems,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var today = TodayAmsterdam();
        var pending = await _db.SchoolStaffInvites.AsNoTracking()
            .Where(i => i.SchoolId == schoolId
                        && i.Role == JobsyRoles.Teacher
                        && i.AcceptedAtUtc == null
                        && i.RevokedAtUtc == null
                        && i.ExpiresAtUtc > now
                        && i.CreatedAtUtc <= now.AddDays(-3))
            .ToListAsync(cancellationToken);

        var input = new SchoolTodoInput(
            now,
            today,
            SchoolYear.EndsOn(
                SchoolYear.Current(today, snap.SchoolRetentionCutoffMonth, snap.SchoolRetentionCutoffDay),
                snap.SchoolRetentionCutoffMonth,
                snap.SchoolRetentionCutoffDay),
            classes.Select(c => new SchoolTodoClassInput(
                c.Id,
                c.Name,
                c.TeacherAssignments.Count > 0,
                c.ParentalInfoConfirmedAtUtc != null,
                c.TestWindow,
                c.TestWindowClosesOn,
                c.PupilCodes.Count,
                c.PupilCodes.Count(p => p.Status == PupilCodeStatus.Completed),
                c.LoginPausedUntilUtc)).ToList(),
            pending.Select(i => new SchoolTodoInviteInput(
                i.Id,
                i.InvitedUserId,
                i.FullName,
                i.CreatedAtUtc)).ToList());

        return SchoolTodoBuilder.Build(input, maxItems)
            .Select(t => new SchoolTodoItemDto(
                t.Kind.ToString(),
                t.Title,
                t.Href,
                t.ClassId,
                t.TeacherUserId,
                t.DueOn))
            .ToList();
    }

    private async Task<SchoolPortalClassDetailDto?> MapClassDetailAsync(
        Guid classId,
        CancellationToken cancellationToken)
    {
        var entity = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.School)
            .Include(c => c.TeacherAssignments)
            .Include(c => c.PupilCodes).ThenInclude(p => p.Progress)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var teacherIds = entity.TeacherAssignments.Select(a => a.TeacherUserId).ToList();
        var teachers = await _db.Users.AsNoTracking()
            .Where(u => teacherIds.Contains(u.Id))
            .Select(u => new SchoolPortalTeacherChipDto(u.Id, u.FullName))
            .ToListAsync(cancellationToken);

        string? confirmer = null;
        if (entity.ParentalInfoConfirmedByUserId is Guid cid)
        {
            confirmer = await _db.Users.AsNoTracking()
                .Where(u => u.Id == cid)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var total = _registry.ForClass(entity).Bank.AllItems.Count;
        var codes = entity.PupilCodes
            .OrderBy(c => c.Number)
            .Select(c => MapCodeRow(c, total))
            .ToList();

        var levelLocked = await ClassHasStartedCodesAsync(classId, cancellationToken);
        var snap = await _features.GetAsync(cancellationToken);
        string? g78ScoringVersion = entity.QuestionSet == PupilQuestionSet.Groep78
            ? PupilG78ClassDisplayVersion.ResolveForClass(entity.PupilCodes, snap.G78ContrastQuestionsEnabled)
            : null;

        return new SchoolPortalClassDetailDto(
            entity.Id,
            entity.Name,
            entity.Level,
            entity.Year,
            entity.SchoolYearStart,
            SchoolYear.Label(entity.SchoolYearStart),
            entity.PupilCount,
            teachers,
            entity.ParentalInfoConfirmedAtUtc != null,
            entity.ParentalInfoConfirmedAtUtc,
            confirmer,
            entity.ParentalInfoTextVersion,
            entity.TestWindow,
            entity.TestWindowClosesOn,
            entity.School?.ProcessorAgreementSignedOn != null,
            codes,
            entity.QuestionSet,
            levelLocked,
            g78ScoringVersion);
    }

    /// <summary>
    /// True when any code of the class has started (status, progress row, or result row).
    /// Used for the level-lock rule — never loads answers.
    /// </summary>
    private Task<bool> ClassHasStartedCodesAsync(Guid classId, CancellationToken cancellationToken)
        => _db.PupilCodes.AsNoTracking().AnyAsync(
            c => c.SchoolClassId == classId
                 && (c.Status != PupilCodeStatus.NotStarted
                     || _db.PupilProgresses.Any(p => p.PupilCodeId == c.Id)
                     || _db.PupilResults.Any(r => r.PupilCodeId == c.Id)),
            cancellationToken);

    private SchoolPortalCodeRowDto MapCodeRow(PupilCode c, int totalQuestions)
    {
        var display = _codes.Unprotect(c.CodeProtected) is { } raw
            ? PupilCodeFormat.Display(raw)
            : "******";
        var answered = CountAnswers(c.Progress?.AnswersJson);
        var current = c.Status switch
        {
            PupilCodeStatus.Completed => totalQuestions,
            PupilCodeStatus.InProgress => answered,
            _ => 0
        };
        return new SchoolPortalCodeRowDto(
            c.Id,
            c.Number,
            display,
            c.Status,
            current,
            totalQuestions,
            c.LastSeenAtUtc);
    }

    private static int CountAnswers(string? answersJson)
    {
        if (string.IsNullOrWhiteSpace(answersJson))
        {
            return 0;
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(answersJson)?.Count ?? 0;
        }
        catch
        {
            return 0;
        }
    }

    private async Task<(Guid SchoolId, string SchoolName, string ClassName, string YearLabel, IReadOnlyList<SchoolCodeListRow> Rows)?>
        LoadCodeListRowsAsync(ClaimsPrincipal user, Guid classId, CancellationToken cancellationToken)
    {
        if (!await _scope.CanManageClassAsync(user, classId, cancellationToken)
            && !await _scope.CanTeachClassAsync(user, classId, cancellationToken))
        {
            return null;
        }

        var entity = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.School)
            .Include(c => c.PupilCodes)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (entity?.School is null)
        {
            return null;
        }

        var rows = entity.PupilCodes
            .OrderBy(c => c.Number)
            .Select(c =>
            {
                var display = _codes.Unprotect(c.CodeProtected) is { } raw
                    ? PupilCodeFormat.Display(raw)
                    : "******";
                return new SchoolCodeListRow(c.Number, display);
            })
            .ToList();

        return (entity.SchoolId, entity.School.Name, entity.Name, SchoolYear.Label(entity.SchoolYearStart), rows);
    }

    private async Task LogCodelistAccessAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid schoolId,
        string action,
        CancellationToken cancellationToken)
    {
        await LogSchoolExportAsync(user, schoolId, classId, "school.codelist", action, cancellationToken);
    }

    private async Task LogSchoolExportAsync(
        ClaimsPrincipal user,
        Guid schoolId,
        Guid? classId,
        string resource,
        string action,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user) ?? Guid.Empty;
        var role = RoleClaimMatching.HasRole(user, JobsyRoles.SchoolAdmin)
            ? JobsyRoles.SchoolAdmin
            : JobsyRoles.Teacher;
        await _accessLog.LogAsync(new PersonalDataAccessEntry(
            userId,
            role,
            resource,
            action,
            SchoolId: schoolId,
            SchoolClassId: classId), cancellationToken);
    }

    private async Task<IReadOnlyList<SchoolDownloadLogItemDto>> LoadRecentDownloadLogAsync(
        Guid schoolId,
        CancellationToken cancellationToken)
    {
        var rows = await _db.PersonalDataAccessLogs.AsNoTracking()
            .Where(l => l.SchoolId == schoolId)
            .OrderByDescending(l => l.OccurredAt)
            .Take(80)
            .ToListAsync(cancellationToken);

        var actorIds = rows.Select(r => r.ActorUserId).Distinct().ToList();
        var actors = await _db.Users.AsNoTracking()
            .Where(u => actorIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var classIds = rows.Where(r => r.SchoolClassId is Guid).Select(r => r.SchoolClassId!.Value).Distinct().ToList();
        var classNames = await _db.SchoolClasses.AsNoTracking()
            .Where(c => classIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

        var codeIds = rows.Where(r => r.SubjectPupilCodeId is Guid).Select(r => r.SubjectPupilCodeId!.Value).Distinct().ToList();
        var codeHints = new Dictionary<Guid, string>();
        if (codeIds.Count > 0)
        {
            var codes = await _db.PupilCodes.AsNoTracking()
                .Where(c => codeIds.Contains(c.Id))
                .Select(c => new { c.Id, c.CodeProtected })
                .ToListAsync(cancellationToken);
            foreach (var code in codes)
            {
                var display = _codes.Unprotect(code.CodeProtected) is { } raw
                    ? PupilCodeFormat.Display(raw)
                    : "code";
                codeHints[code.Id] = display;
            }
        }

        return rows.Select(r =>
        {
            var className = r.SchoolClassId is Guid cid ? classNames.GetValueOrDefault(cid) : null;
            string? detail = r.SubjectPupilCodeId is Guid pid
                ? codeHints.GetValueOrDefault(pid)
                : null;
            return new SchoolDownloadLogItemDto(
                r.OccurredAt,
                actors.GetValueOrDefault(r.ActorUserId) ?? "—",
                r.ActorRole,
                r.Resource,
                r.Action,
                className,
                detail);
        }).ToList();
    }

    private byte[] BuildPerCodeCsvContent(SchoolClass schoolClass)
    {
        var sb = new StringBuilder();
        sb.AppendLine("code;status");
        foreach (var code in schoolClass.PupilCodes.OrderBy(c => c.Number))
        {
            var display = _codes.Unprotect(code.CodeProtected) is { } raw
                ? PupilCodeFormat.Display(raw)
                : "******";
            var status = SchoolPerCodeStatusLabel(code.Status);
            sb.Append(EscapeCsvField(display));
            sb.Append(';').Append(EscapeCsvField(status));
            sb.AppendLine();
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    private static string SchoolPerCodeStatusLabel(PupilCodeStatus status) => status switch
    {
        PupilCodeStatus.Completed => "Afgerond",
        PupilCodeStatus.InProgress => "Bezig",
        _ => "Nog niet gestart",
    };

    private static string EscapeCsvField(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
        }

        return value;
    }

    private async Task<bool> TeachersBelongToSchoolAsync(
        Guid schoolId,
        IReadOnlyList<Guid> teacherIds,
        CancellationToken cancellationToken)
    {
        var count = await _db.Users.CountAsync(
            u => teacherIds.Contains(u.Id)
                 && u.SchoolId == schoolId
                 && (u.Role == UserRole.Teacher || u.Role == UserRole.SchoolAdmin)
                 && u.IsActive,
            cancellationToken);
        return count == teacherIds.Count;
    }

    private static string? ValidateClassName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Klasnaam is verplicht.";
        }

        var trimmed = name.Trim();
        if (trimmed.Length > 12)
        {
            return "Klasnaam mag max. 12 tekens zijn.";
        }

        if (!ClassNameRegex.IsMatch(trimmed))
        {
            return "Klasnaam mag alleen letters, cijfers, spaties, streepjes, punten, plussen en schuine strepen bevatten.";
        }

        return null;
    }

    private static IReadOnlyList<string> ParseDomains(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    internal static string SanitizeFile(string name)
    {
        var mapped = name.Select(ch => ch is ' ' or '/' or '.' or '+' ? '-' : ch);
        var chars = mapped.Where(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_').ToArray();
        var text = new string(chars).Trim('-');
        while (text.Contains("--", StringComparison.Ordinal))
        {
            text = text.Replace("--", "-", StringComparison.Ordinal);
        }

        return text.Length == 0 ? "klas" : text;
    }

    private static bool LooksLikeEmail(string email)
    {
        var trimmed = email.Trim();
        if (trimmed.Any(char.IsWhiteSpace))
        {
            return false;
        }

        var at = trimmed.IndexOf('@');
        if (at <= 0 || at != trimmed.LastIndexOf('@') || at >= trimmed.Length - 3)
        {
            return false;
        }

        var domain = trimmed[(at + 1)..];
        return domain.Contains('.', StringComparison.Ordinal)
               && !domain.StartsWith('.')
               && !domain.EndsWith('.');
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var raw = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                  ?? user.FindFirst("sub")?.Value;
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    internal static string? BuildRetentionBanner(
        DateOnly today,
        int schoolYearStart,
        int cutoffMonth,
        int cutoffDay)
        => SchoolDataRetentionText.BannerIfWithin30Days(today, schoolYearStart, cutoffMonth, cutoffDay);

    public static DateOnly TodayAmsterdam()
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Amsterdam);
        return DateOnly.FromDateTime(local);
    }
}

/// <summary>Static Dutch ouderbrief templates — one letter per test type.</summary>
public static class OuderbriefTemplate
{
    public const string Groep78Intro =
        """
        Beste ouder(s)/verzorger(s),

        Op school gaan we werken met Lobsy. Dat is een online ontdekkingsreis. Uw kind ontdekt wat het leuk vindt, wat het belangrijk vindt en welke beroepen daarbij kunnen passen. {regel}

        Belangrijk:
        • Lobsy bewaart geen namen. Iedere leerling krijgt een code van school. Alleen de school weet welke code bij welke naam hoort.
        • Er is geen kunstmatige intelligentie op de gegevens van uw kind. Er zijn geen vacatures, geen reclame en geen contact met werkgevers.
        • De school is verantwoordelijk voor de gegevens (verwerkingsverantwoordelijke). Lobsy verwerkt de gegevens in opdracht van de school (verwerker).
        • Wie ziet wat?
          – Uw kind ziet zijn eigen uitkomst. Daarin staan geen cijfers of percentages.
          – U ziet thuis het paspoort en de antwoorden van uw eigen kind. Daarvoor heeft u de leerlingcode én de oudercode nodig. Die staan op het ouderstrookje dat u van school krijgt.
          – De leraar van de klas ziet per code de voortgang en de uitkomst. Daarbij ziet de leraar ook hoe goed een beroep past, in procenten.
          – De schoolbeheerder ziet per code alleen of de test klaar is. Uitkomsten ziet de schoolbeheerder alleen als totaal per klas, vanaf 5 afgeronde tests.
        • De gegevens van uw kind worden na het schooljaar automatisch verwijderd (standaard op 31 juli). Anonieme totalen vanaf 5 leerlingen kunnen voor rapportage bewaard blijven.

        Bezwaar: wilt u niet dat uw kind meedoet, of wilt u de gegevens laten verwijderen? Neem dan contact op met school. De school kan de code van uw kind direct laten verwijderen.

        Met vriendelijke groet,
        Schoolleiding
        """;

    public const string VoIntro =
        """
        Beste ouder(s)/verzorger(s),

        Op school gaan we met Lobsy werken: een digitale ontdekkingstocht waarmee leerlingen hun interesses, drijfveren en een mogelijke droombaan verkennen. De vragenlijst bestaat uit 100 korte vragen en wordt in twee lesdelen gemaakt.

        Belangrijk:
        • Lobsy bewaart geen namen. Iedere leerling krijgt een code van school. Alleen de school weet welke code bij welke naam hoort.
        • Er is geen kunstmatige intelligentie op de gegevens van uw kind. Er zijn geen vacatures, geen reclame en geen contact met werkgevers.
        • De school is verantwoordelijk voor de gegevens (verwerkingsverantwoordelijke). Lobsy verwerkt de gegevens in opdracht van de school (verwerker).
        • Wie ziet wat?
          – Uw kind ziet zijn eigen uitkomst. Daarin staan geen cijfers of percentages.
          – U ziet thuis het paspoort en de antwoorden van uw eigen kind. Daarvoor heeft u de leerlingcode én de oudercode nodig. Die staan op het ouderstrookje dat u van school krijgt.
          – De leraar van de klas ziet per code de voortgang en de uitkomst. Daarbij ziet de leraar ook hoe goed een beroep past, in procenten.
          – De schoolbeheerder ziet per code alleen of de test klaar is. Uitkomsten ziet de schoolbeheerder alleen als totaal per klas, vanaf 5 afgeronde tests.
        • De gegevens van uw kind worden na het schooljaar automatisch verwijderd (standaard op 31 juli). Anonieme totalen vanaf 5 leerlingen kunnen voor rapportage bewaard blijven.

        Bezwaar: wilt u niet dat uw kind meedoet, of wilt u de gegevens laten verwijderen? Neem dan contact op met school. De school kan de code van uw kind direct laten verwijderen.

        Met vriendelijke groet,
        Schoolleiding
        """;

    public static string BuildGroep78CountLine(int itemCount)
        => itemCount <= 60
            ? $"Uw kind beantwoordt 60 korte vragen. Dat duurt {PupilSessionDuration.Groep78}."
            : "Uw kind beantwoordt 80 korte vragen. Dat duurt ongeveer 45 tot 60 minuten.";

    /// <summary>Count line for default g78-2 item count (tests).</summary>
    public static string Groep78CountLine => BuildGroep78CountLine(60);

    public const string VoCountLine =
        "De vragenlijst bestaat uit 100 korte vragen en wordt in " + PupilSessionDuration.VoLetter + " gemaakt.";

    public static string For(PupilQuestionSet set, int groep78ItemCount = 60)
        => set == PupilQuestionSet.Groep78
            ? Groep78Intro.Replace("{regel}", BuildGroep78CountLine(groep78ItemCount), StringComparison.Ordinal)
            : VoIntro;

    /// <summary>Legacy alias — VO letter. Prefer <see cref="For"/>.</summary>
    public static string DutchText => For(PupilQuestionSet.Vo);
}
