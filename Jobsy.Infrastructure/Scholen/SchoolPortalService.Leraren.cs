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

}
