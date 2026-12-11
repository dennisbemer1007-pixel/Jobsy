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

public sealed partial class SchoolPortalService
{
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
