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

}
