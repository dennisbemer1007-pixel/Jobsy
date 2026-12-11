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
}
