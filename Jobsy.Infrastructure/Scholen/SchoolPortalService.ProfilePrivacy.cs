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

}
