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

public sealed partial class SchoolPortalService : ISchoolPortalService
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

}
