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

}
