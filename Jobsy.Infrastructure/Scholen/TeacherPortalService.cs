using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.MboHbo;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Jobsy.Infrastructure.Scholen;

public interface ITeacherPortalService
{
    Task<IReadOnlyList<TeacherAssignedClassDto>> ListAssignedClassesAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default);

    Task<TeacherClassOverviewDto?> GetOverviewAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TeacherCodeRowDto>?> ListCodesAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default);

    Task<TeacherGroupInsightsDto?> GetGroupAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default);

    Task<TeacherDreamJobsDto?> GetDreamJobsAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default);

    Task<TeacherCodeDetailDto?> GetCodeDetailAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalCodeRowDto? Row, string? Error)> ReplaceCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalClassDetailDto? Detail, string? Error)> AddCodesAsync(
        ClaimsPrincipal user,
        Guid classId,
        int count,
        CancellationToken cancellationToken = default);

    Task<(SchoolPortalClassDetailDto? Detail, string? Error, string? ErrorCode)> SetTestWindowAsync(
        ClaimsPrincipal user,
        Guid classId,
        string action,
        DateOnly? closesOn,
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

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildHandleidingPdfAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildPupilReportPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildAllPassportsPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildClassOverviewCsvAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, string? Error)> BuildGroupInsightsPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default);

    Task<PupilG78PassportWebDto?> GetG78PassportWebForCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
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

    Task<(bool Ok, string? Error)> ResetParentCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, string? Error)> RedoGroep78PupilAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default);
}

public sealed class TeacherPortalService : ITeacherPortalService
{
    public const int CodesPreviewLimit = 10;

    private readonly JobsyDbContext _db;
    private readonly ISchoolScopeService _scope;
    private readonly IPupilCodeService _codes;
    private readonly ISchoolPortalService _schoolPortal;
    private readonly IPupilStoryRenderer _story;
    private readonly IPupilReportPdfService _pdf;
    private readonly IPupilPassportPdfService _passportV2;
    private readonly PupilPassportPdfModelBuilder _passportModelBuilder;
    private readonly IPersonalDataAccessLogger _accessLog;
    private readonly IPlatformFeatureService _features;
    private readonly IPupilQuestionSetRegistry _registry;

    public TeacherPortalService(
        JobsyDbContext db,
        ISchoolScopeService scope,
        IPupilCodeService codes,
        ISchoolPortalService schoolPortal,
        IPupilStoryRenderer story,
        IPupilReportPdfService pdf,
        IPupilPassportPdfService passportV2,
        PupilPassportPdfModelBuilder passportModelBuilder,
        IPersonalDataAccessLogger accessLog,
        IPlatformFeatureService features,
        IPupilQuestionSetRegistry registry)
    {
        _db = db;
        _scope = scope;
        _codes = codes;
        _schoolPortal = schoolPortal;
        _story = story;
        _pdf = pdf;
        _passportV2 = passportV2;
        _passportModelBuilder = passportModelBuilder;
        _accessLog = accessLog;
        _features = features;
        _registry = registry;
    }

    public async Task<IReadOnlyList<TeacherAssignedClassDto>> ListAssignedClassesAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        var userId = GetUserId(user);
        if (userId is null)
        {
            return [];
        }

        var year = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow));
        var userSchoolId = await _db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.SchoolId)
            .FirstOrDefaultAsync(cancellationToken);

        var classIds = await _db.TeacherClassAssignments.AsNoTracking()
            .Where(a => a.TeacherUserId == userId)
            .Select(a => a.SchoolClassId)
            .ToListAsync(cancellationToken);

        var classes = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.School)
            .Where(c => classIds.Contains(c.Id)
                        && c.SchoolYearStart == year
                        && (userSchoolId == null || userSchoolId == Guid.Empty || c.SchoolId == userSchoolId)
                        && c.School != null
                        && c.School.IsActive)
            .OrderByDescending(c => c.Level == SchoolLevel.Groep78)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return classes
            .Select(c => new TeacherAssignedClassDto(
                c.Id,
                c.Name,
                c.Level,
                c.Year,
                c.SchoolYearStart,
                SchoolYear.Label(c.SchoolYearStart),
                c.QuestionSet))
            .ToList();
    }

    public async Task<TeacherClassOverviewDto?> GetOverviewAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanTeachClassAsync(user, classId, cancellationToken))
        {
            return null;
        }

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.PupilCodes)
            .ThenInclude(c => c.Progress)
            .Include(c => c.PupilCodes)
            .ThenInclude(c => c.Result)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return null;
        }

        var codes = schoolClass.PupilCodes.OrderBy(c => c.Number).ToList();
        var completed = codes.Count(c => c.Status == PupilCodeStatus.Completed);
        var inProgress = codes.Count(c => c.Status == PupilCodeStatus.InProgress);
        var notStarted = codes.Count(c => c.Status == PupilCodeStatus.NotStarted);
        var total = codes.Count;
        var pct = total == 0 ? 0d : Math.Round(100d * completed / total, 1);

        int? avgMinutes = null;
        if (completed >= 1)
        {
            if (schoolClass.QuestionSet == PupilQuestionSet.MboHbo)
            {
                var mboDurations = codes
                    .Where(c => c.Status == PupilCodeStatus.Completed
                                || PupilMboHboTeacherProgress.IsFullyComplete(c, schoolClass))
                    .Select(c => PupilMboHboProgressReset.ActiveMinutes(c.Progress))
                    .Where(m => m is > 0 and <= PupilMboHboProgressReset.MaxActiveMinutesForAverage)
                    .Select(m => m!.Value)
                    .ToList();
                avgMinutes = PupilMboHboProgressReset.MedianMinutes(mboDurations);
            }
            else
            {
                var durations = codes
                    .Where(c => c.Status == PupilCodeStatus.Completed)
                    .Select(c => c.Progress?.StartedAtUtc is DateTime started && c.Progress.CompletedAtUtc is DateTime done
                        ? (int?)Math.Round((done - started).TotalMinutes)
                        : null)
                    .Where(m => m is > 0 and < 24 * 60)
                    .Select(m => m!.Value)
                    .ToList();
                if (durations.Count >= 1)
                {
                    avgMinutes = (int)Math.Round(durations.Average());
                }
            }
        }

        var results = await _db.PupilResults.AsNoTracking()
            .Where(r => r.SchoolClassId == classId)
            .ToListAsync(cancellationToken);
        var group = schoolClass.QuestionSet == PupilQuestionSet.MboHbo
            ? MapMboGroupInsights(codes, schoolClass)
            : MapGroupInsights(results, schoolClass.QuestionSet);

        var preview = codes.Select(c => MapCodeRow(c, schoolClass)).ToList();
        var csvRows = codes
            .OrderBy(c => c.Number)
            .Select(c =>
            {
                var display = _codes.Unprotect(c.CodeProtected) is { } raw
                    ? PupilCodeFormat.Display(raw)
                    : "******";
                return TeacherClassOverviewCsv.BuildRow(c, schoolClass, display);
            })
            .ToList();
        var csvPreview = TeacherClassOverviewCsv.PreviewLines(csvRows);
        var snap = await _features.GetAsync(cancellationToken);
        var banner = SchoolPortalService.BuildRetentionBanner(
            SchoolPortalService.TodayAmsterdam(),
            schoolClass.SchoolYearStart,
            snap.SchoolRetentionCutoffMonth,
            snap.SchoolRetentionCutoffDay);

        return new TeacherClassOverviewDto(
            ClassId: schoolClass.Id,
            ClassName: schoolClass.Name,
            Level: schoolClass.Level,
            Year: schoolClass.Year,
            SchoolYearLabel: SchoolYear.Label(schoolClass.SchoolYearStart),
            CodeCount: total,
            CompletedCount: completed,
            InProgressCount: inProgress,
            NotStartedCount: notStarted,
            CompletedPercent: pct,
            AverageMinutes: avgMinutes,
            TestWindow: schoolClass.TestWindow,
            TestWindowClosesOn: schoolClass.TestWindowClosesOn,
            ParentalInfoConfirmed: schoolClass.ParentalInfoConfirmedAtUtc is not null,
            LoginPausedUntilUtc: schoolClass.LoginPausedUntilUtc,
            CodesPreview: preview,
            ClassOverviewCsvPreview: csvPreview,
            GroupInsights: group,
            QuestionSet: schoolClass.QuestionSet,
            RetentionBanner: banner,
            ShowParentCodeStripNotice: codes.Any(c => c.ParentCodeStripPrintedAtUtc is null));
    }

    public async Task<IReadOnlyList<TeacherCodeRowDto>?> ListCodesAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanTeachClassAsync(user, classId, cancellationToken))
        {
            return null;
        }

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return null;
        }

        var codes = await _db.PupilCodes.AsNoTracking()
            .Include(c => c.Progress)
            .Where(c => c.SchoolClassId == classId)
            .OrderBy(c => c.Number)
            .ToListAsync(cancellationToken);

        return codes.Select(c => MapCodeRow(c, schoolClass)).ToList();
    }

    public async Task<TeacherGroupInsightsDto?> GetGroupAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanTeachClassAsync(user, classId, cancellationToken))
        {
            return null;
        }

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return null;
        }

        var results = await _db.PupilResults.AsNoTracking()
            .Where(r => r.SchoolClassId == classId)
            .ToListAsync(cancellationToken);
        if (schoolClass.QuestionSet == PupilQuestionSet.MboHbo)
        {
            var codes = await _db.PupilCodes.AsNoTracking()
                .Include(c => c.Progress)
                .Where(c => c.SchoolClassId == classId)
                .ToListAsync(cancellationToken);
            return MapMboGroupInsights(codes, schoolClass);
        }

        return MapGroupInsights(results, schoolClass.QuestionSet);
    }

    public async Task<TeacherDreamJobsDto?> GetDreamJobsAsync(
        ClaimsPrincipal user,
        Guid classId,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanTeachClassAsync(user, classId, cancellationToken))
        {
            return null;
        }

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return null;
        }

        var results = await _db.PupilResults.AsNoTracking()
            .Where(r => r.SchoolClassId == classId)
            .ToListAsync(cancellationToken);
        var agg = ClassResultsAggregator.AggregateTeacherGroup(results, schoolClass.QuestionSet);
        return new TeacherDreamJobsDto(
            Visible: agg.Visible,
            CompletedCount: agg.CompletedCount,
            Jobs: agg.DreamJobs.Select(d => new NamedCountDto(d.Key, d.Count)).ToList(),
            UndecidedCount: agg.UndecidedDreamJobCount,
            NotFilledCount: agg.NotFilledDreamJobCount);
    }

    public async Task<TeacherCodeDetailDto?> GetCodeDetailAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default)
    {
        // D2 + §R: detail only when CanSeePerCodeDetail (assignment). Setting D4 does not apply.
        if (!await _scope.CanSeePerCodeDetailAsync(user, classId, cancellationToken))
        {
            return null;
        }

        var code = await _db.PupilCodes.AsNoTracking()
            .Include(c => c.Progress)
            .Include(c => c.Result)
            .Include(c => c.SchoolClass)
            .FirstOrDefaultAsync(c => c.Id == codeId && c.SchoolClassId == classId, cancellationToken);
        if (code?.SchoolClass is null)
        {
            return null;
        }

        var display = _codes.Unprotect(code.CodeProtected) is { } raw
            ? PupilCodeFormat.Display(raw)
            : "******";

        var (progressCurrent, totalQuestions) = ResolveProgressCounts(code, code.SchoolClass!);
        var questionSet = code.SchoolClass!.QuestionSet;
        var mboComplete = questionSet == PupilQuestionSet.MboHbo
                          && PupilMboHboTeacherProgress.IsFullyComplete(code, code.SchoolClass);

        // MBO/HBO has no PupilResult story until optional PDF build; 5/5 blocks is the real completion signal.
        var resultPending = !mboComplete
                            && code.Result is null
                            && (code.Status == PupilCodeStatus.Completed
                                || (totalQuestions > 0 && progressCurrent >= totalQuestions));

        int? duration = questionSet == PupilQuestionSet.MboHbo
            ? PupilMboHboProgressReset.ActiveMinutes(code.Progress)
            : code.Progress?.StartedAtUtc is DateTime started && code.Progress.CompletedAtUtc is DateTime done
                ? (int)Math.Round((done - started).TotalMinutes)
                : null;

        PupilStoryViewDto? story = null;
        DreamJobRouteStubDto? dream = null;
        IReadOnlyList<string> starters = [];
        IReadOnlyList<string> likes = [];
        IReadOnlyList<string> dislikes = [];
        string? likeOther = null;
        string? dislikeOther = null;

        if (questionSet != PupilQuestionSet.MboHbo
            && code.Status == PupilCodeStatus.Completed
            && code.Result is not null)
        {
            story = _story.Render(code.Result, code.Progress);
            dream = EnrichDreamTitle(_story.RenderDreamRoute(code.Result, code.Progress, PupilClassContext.From(code.SchoolClass!)));
            starters = _story.ConversationStarterKeys(code.Result);
            likes = ParseChipList(code.Progress?.LikesJson);
            dislikes = ParseChipList(code.Progress?.DislikesJson);
            likeOther = code.Progress?.LikeOtherWord;
            dislikeOther = code.Progress?.DislikeOtherWord;

            await LogPupilCodeViewAsync(user, codeId, cancellationToken);
        }
        else if (mboComplete)
        {
            await LogPupilCodeViewAsync(user, codeId, cancellationToken);
        }

        var pdfAvailable = questionSet == PupilQuestionSet.MboHbo
            ? mboComplete
            : code.Result is not null;

        IReadOnlyList<TeacherMboHboBlockOutcomeDto>? mboOutcomes = null;
        if (questionSet == PupilQuestionSet.MboHbo && mboComplete)
        {
            var state = PupilMboHboProgressState.Parse(code.Progress?.MboHboProgressJson);
            var level = code.SchoolClass!.Level;
            mboOutcomes = PupilMboHboCatalog.AllBlocks.Select(block =>
            {
                var (title, _, _) = PupilMboHboCopy.BlockMeta(block);
                var outcome = PupilMboHboScoring.BuildOutcome(block, state, level);
                IReadOnlyList<TeacherMboHboScoreBarDto> bars = block == PupilMboHboBlock.Beroepen
                    ? []
                    : outcome.Bars.Take(5)
                        .Select(b => new TeacherMboHboScoreBarDto(b.Label, b.Percent))
                        .ToList();
                return new TeacherMboHboBlockOutcomeDto(title, outcome.Summary, outcome.Highlights, bars);
            }).ToList();
        }

        TeacherG78V3SoftSignalDto? softSignal = null;
        if (questionSet == PupilQuestionSet.Groep78
            && PupilG78V3TeacherSignal.TryParseView(code.Result?.ConsistencyFlagsJson) is { } view)
        {
            softSignal = new TeacherG78V3SoftSignalDto(
                view.Clear,
                view.TooFast,
                view.Straightline,
                view.AttentionWrong,
                view.InconsistentPairs,
                view.ReviewDone);
        }

        return new TeacherCodeDetailDto(
            CodeId: code.Id,
            ClassId: classId,
            DisplayCode: display,
            ClassName: code.SchoolClass.Name,
            Status: code.Status,
            ProgressCurrent: progressCurrent,
            ProgressTotal: totalQuestions,
            CompletedAtUtc: code.Result?.CompletedAtUtc ?? code.Progress?.CompletedAtUtc,
            DurationMinutes: duration,
            Story: story,
            Likes: likes,
            Dislikes: dislikes,
            LikeOtherWord: likeOther,
            DislikeOtherWord: dislikeOther,
            ConversationStarterKeys: starters,
            DreamJob: dream,
            PdfAvailable: pdfAvailable,
            ResultPending: resultPending,
            QuestionSet: questionSet,
            MboHboOutcomes: mboOutcomes,
            G78V3SoftSignal: softSignal);
    }

    public async Task<(bool Ok, string? Error)> RedoGroep78PupilAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanSeePerCodeDetailAsync(user, classId, cancellationToken))
        {
            return (false, "not_found");
        }

        var code = await _db.PupilCodes
            .Include(c => c.Progress)
            .Include(c => c.Result)
            .Include(c => c.SchoolClass)
            .FirstOrDefaultAsync(c => c.Id == codeId && c.SchoolClassId == classId, cancellationToken);
        if (code?.SchoolClass is null || code.SchoolClass.QuestionSet != PupilQuestionSet.Groep78)
        {
            return (false, "not_found");
        }

        var features = await _features.GetAsync(cancellationToken);
        if (code.Result is not null)
        {
            _db.PupilResults.Remove(code.Result);
        }

        await ParentQuestionnaireService.RemoveAnswersAsync(_db, code.Id, cancellationToken);
        PupilG78V3Groep78Reset.ApplyTeacherRedo(code, code.SchoolClass.QuestionSet, features.G78ContrastQuestionsEnabled);
        await _db.SaveChangesAsync(cancellationToken);

        var userId = GetUserId(user) ?? Guid.Empty;
        var role = RoleClaimMatching.HasRole(user, JobsyRoles.SchoolAdmin)
            ? JobsyRoles.SchoolAdmin
            : JobsyRoles.Teacher;
        await _accessLog.LogAsync(new PersonalDataAccessEntry(
            userId,
            role,
            "school.pupil-code",
            "groep78-redo",
            SubjectPupilCodeId: codeId,
            SchoolId: code.SchoolClass.SchoolId,
            SchoolClassId: classId), cancellationToken);

        return (true, null);
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildPupilReportPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
    {
        if (!exportConfirmed)
        {
            return (null, null, "confirmation_required");
        }

        // §R: PDF only for assigned teacher (SchoolAdmin without assignment → 404).
        if (!await _scope.CanSeePerCodeDetailAsync(user, classId, cancellationToken))
        {
            return (null, null, "not_found");
        }

        var code = await _db.PupilCodes
            .Include(c => c.Progress)
            .Include(c => c.Result)
            .Include(c => c.SchoolClass)!.ThenInclude(c => c!.School)
            .FirstOrDefaultAsync(c => c.Id == codeId && c.SchoolClassId == classId, cancellationToken);
        if (code?.SchoolClass?.School is null)
        {
            return (null, null, "not_found");
        }

        var bytes = await TryRenderPupilReportPdfBytesAsync(code, cancellationToken);
        if (bytes is null)
        {
            return (null, null, "not_found");
        }

        var safeClass = SanitizeExportClassName(code.SchoolClass.Name);
        await LogPupilCodePdfAsync(user, code.SchoolClass.SchoolId, classId, codeId, cancellationToken);
        var prefix = code.SchoolClass.QuestionSet == PupilQuestionSet.MboHbo
            ? $"lobsy-mbo-hbo-paspoort-{safeClass.ToLowerInvariant()}.pdf"
            : $"lobsy-ontdekkingsreis-{safeClass.ToLowerInvariant()}.pdf";
        return (bytes, prefix, null);
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildAllPassportsPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
    {
        if (!exportConfirmed)
        {
            return (null, null, "confirmation_required");
        }

        if (!await _scope.CanSeePerCodeDetailAsync(user, classId, cancellationToken))
        {
            return (null, null, "not_found");
        }

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.School)
            .Include(c => c.PupilCodes)!.ThenInclude(c => c.Result)
            .Include(c => c.PupilCodes)!.ThenInclude(c => c.Progress)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass?.School is null)
        {
            return (null, null, "not_found");
        }

        var parts = new List<byte[]>();
        foreach (var code in schoolClass.PupilCodes.OrderBy(c => c.Number))
        {
            code.SchoolClass ??= schoolClass;
            var rendered = await TryRenderPupilReportPdfBytesAsync(code, cancellationToken);
            if (rendered is not null)
            {
                parts.Add(rendered);
            }
        }

        if (parts.Count == 0)
        {
            return (null, null, "not_found");
        }

        var merged = PdfByteCombiner.Combine(parts);
        var safeName = SanitizeExportClassName(schoolClass.Name);
        await LogClassExportAsync(
            user,
            classId,
            schoolClass.SchoolId,
            "school.export.alle-paspoorten-pdf",
            "download",
            cancellationToken);
        return (merged, $"Lobsy_alle-paspoorten_{safeName}.pdf", null);
    }

    private async Task<byte[]?> TryRenderPupilReportPdfBytesAsync(PupilCode code, CancellationToken cancellationToken)
    {
        if (code.SchoolClass?.School is null)
        {
            return null;
        }

        var display = _codes.Unprotect(code.CodeProtected) is { } raw
            ? PupilCodeFormat.Display(raw)
            : "******";

        if (code.SchoolClass.QuestionSet == PupilQuestionSet.MboHbo)
        {
            var state = PupilMboHboProgressState.Parse(code.Progress?.MboHboProgressJson);
            if (!state.AllBlocksComplete())
            {
                return null;
            }

            return Passport.PupilMboHboPassportPdfRenderer.Render(
                code, code.SchoolClass, code.SchoolClass.School.Name, display, displayNameOnPdf: null);
        }

        if (code.Status != PupilCodeStatus.Completed || code.Result is null)
        {
            return null;
        }

        var story = _story.Render(code.Result, code.Progress);
        var classContext = PupilClassContext.From(code.SchoolClass);
        var dream = _story.RenderDreamRoute(code.Result, code.Progress, classContext);
        var likes = ParseChipList(code.Progress?.LikesJson).Select(ChipDutch).ToList();
        var dislikes = ParseChipList(code.Progress?.DislikesJson).Select(ChipDutch).ToList();
        if (!string.IsNullOrWhiteSpace(code.Progress?.LikeOtherWord))
        {
            likes.Add(code.Progress.LikeOtherWord!);
        }

        if (!string.IsNullOrWhiteSpace(code.Progress?.DislikeOtherWord))
        {
            dislikes.Add(code.Progress.DislikeOtherWord!);
        }

        var features = await _features.GetAsync(cancellationToken);
        if (features.PupilPassportV2Enabled)
        {
            var passportModel = _passportModelBuilder.Build(
                code,
                code.SchoolClass,
                code.SchoolClass.School.Name,
                display,
                displayNameOnPdf: null);
            return _passportV2.Render(passportModel);
        }

        var model = new PupilReportPdfModel(
            SchoolName: code.SchoolClass.School.Name,
            ClassName: code.SchoolClass.Name,
            DisplayCode: display,
            Date: DateOnly.FromDateTime(code.Result.CompletedAtUtc),
            StoryBody: story.Body,
            Tiles: story.Tiles.Select(t => (t.KidLabel, t.Explanation)).ToList(),
            Likes: likes,
            Dislikes: dislikes,
            JobIdeas: story.JobIdeas,
            DreamJobTitle: string.IsNullOrWhiteSpace(dream.JobKey)
                           || string.Equals(dream.JobKey, PupilDreamJobFit.UndecidedKey, StringComparison.OrdinalIgnoreCase)
                ? null
                : dream.JobTitle,
            RouteSteps: dream.RouteSteps,
            Encouragement: dream.Encouragement,
            Footer: PupilVerhaalCopy.Get("LeerlingPdf.Footer", classContext));
        return _pdf.Render(model);
    }

    public async Task<PupilG78PassportWebDto?> GetG78PassportWebForCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanSeePerCodeDetailAsync(user, classId, cancellationToken))
        {
            return null;
        }

        var features = await _features.GetAsync(cancellationToken);
        if (!features.PupilPassportV2Enabled)
        {
            return new PupilG78PassportWebDto(Enabled: false);
        }

        var code = await _db.PupilCodes.AsNoTracking()
            .Include(c => c.Result)
            .Include(c => c.Progress)
            .Include(c => c.SchoolClass)!.ThenInclude(c => c!.School)
            .FirstOrDefaultAsync(c => c.Id == codeId && c.SchoolClassId == classId, cancellationToken);
        if (code?.SchoolClass?.School is null
            || code.SchoolClass.QuestionSet != PupilQuestionSet.Groep78
            || code.Status != PupilCodeStatus.Completed
            || code.Result is null)
        {
            return null;
        }

        var display = _codes.Unprotect(code.CodeProtected) is { } raw
            ? PupilCodeFormat.Display(raw)
            : "******";
        var passportModel = _passportModelBuilder.Build(
            code,
            code.SchoolClass,
            code.SchoolClass.School.Name,
            display,
            displayNameOnPdf: null);
        return PupilPassportWebMapper.ToGroep78Web(passportModel, enabled: true);
    }

    private static string ChipDutch(string key) => key switch
    {
        "sport" => "Sport",
        "buiten" => "Buiten zijn",
        "dieren" => "Dieren",
        "gamen" => "Gamen",
        "tekenen" => "Tekenen",
        "muziek" => "Muziek",
        "koken" => "Koken of bakken",
        "fietsen-repareren" => "Fietsen repareren",
        "bouwen" => "Bouwen & knutselen",
        "techniek" => "Techniek",
        "lezen" => "Lezen",
        "dansen" => "Dansen",
        "theater" => "Theater",
        "filmpjes" => "Filmpjes maken",
        "mode" => "Mode",
        "kleine-kinderen" => "Kleine kinderen",
        "natuur" => "Natuur",
        "autos" => "Auto's & motoren",
        "computers" => "Computers",
        "puzzels" => "Puzzels",
        "rekenen" => "Rekenen",
        "talen" => "Talen",
        "reizen" => "Reizen",
        "programmeren" => "Programmeren",
        "voor-de-klas" => "Voor de klas praten",
        "lang-stilzitten" => "Lang stilzitten",
        "hard-werken-kou" => "Hard werken in de kou",
        "veel-lezen" => "Veel lezen",
        "alleen-werken" => "Alleen werken",
        "druk-lawaai" => "Druk en lawaai",
        "vies-worden" => "Vies worden",
        _ => key
    };

    public Task<(SchoolPortalCodeRowDto? Row, string? Error)> ReplaceCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default)
        => ReplaceCodeAsTeacherAsync(user, classId, codeId, cancellationToken);

    public async Task<(SchoolPortalClassDetailDto? Detail, string? Error)> AddCodesAsync(
        ClaimsPrincipal user,
        Guid classId,
        int count,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanTeachClassAsync(user, classId, cancellationToken))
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
        if (current + count > SchoolPortalService.MaxCodesPerClass)
        {
            return (null, $"Maximaal {SchoolPortalService.MaxCodesPerClass} codes per klas (nu {current}).");
        }

        try
        {
            await _codes.GenerateAsync(count, entity, cancellationToken);
            entity.PupilCount = await _db.PupilCodes.CountAsync(c => c.SchoolClassId == classId, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException) when (count == 1)
        {
            // Concurrent "Code toevoegen" clicks can race on code Number; retry once with fresh counts.
            current = await _db.PupilCodes.CountAsync(c => c.SchoolClassId == classId, cancellationToken);
            if (current + count > SchoolPortalService.MaxCodesPerClass)
            {
                return (null, $"Maximaal {SchoolPortalService.MaxCodesPerClass} codes per klas (nu {current}).");
            }

            await _codes.GenerateAsync(count, entity, cancellationToken);
            entity.PupilCount = await _db.PupilCodes.CountAsync(c => c.SchoolClassId == classId, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        return (await MapTeacherClassDetailAsync(classId, cancellationToken), null);
    }

    public async Task<(SchoolPortalClassDetailDto? Detail, string? Error, string? ErrorCode)> SetTestWindowAsync(
        ClaimsPrincipal user,
        Guid classId,
        string action,
        DateOnly? closesOn,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanTeachClassAsync(user, classId, cancellationToken))
        {
            return (null, "not_found", "not_found");
        }

        return await SetTestWindowInternalAsync(user, classId, action, closesOn, cancellationToken);
    }

    public Task<(byte[]? Bytes, string? FileName, string? Error)> BuildCodeListPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
        => _schoolPortal.BuildCodeListPdfAsync(user, classId, exportConfirmed, cancellationToken);

    public Task<(byte[]? Bytes, string? FileName, string? Error)> BuildCodeListCsvAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
        => _schoolPortal.BuildCodeListCsvAsync(user, classId, exportConfirmed, cancellationToken);

    public Task<(byte[]? Bytes, string? FileName, string? Error)> BuildHandleidingPdfAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
        => _schoolPortal.BuildTeacherHandleidingPdfAsync(user, cancellationToken);

    public Task<(byte[]? Bytes, string? FileName, string? Error)> BuildOuderstrookjesPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
        => _schoolPortal.BuildOuderstrookjesPdfAsync(user, classId, exportConfirmed, cancellationToken);

    public Task<(byte[]? Bytes, string? FileName, string? Error)> BuildSingleOuderstrookjePdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
        => _schoolPortal.BuildSingleOuderstrookjePdfAsync(user, classId, codeId, exportConfirmed, cancellationToken);

    public async Task<(bool Ok, string? Error)> ResetParentCodeAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken = default)
    {
        if (!await _scope.CanTeachClassAsync(user, classId, cancellationToken))
        {
            return (false, "not_found");
        }

        var code = await _db.PupilCodes
            .Include(c => c.SchoolClass)
            .FirstOrDefaultAsync(c => c.Id == codeId && c.SchoolClassId == classId, cancellationToken);
        if (code?.SchoolClass is null)
        {
            return (false, "not_found");
        }

        await _codes.ResetParentCodeAsync(code, cancellationToken);
        await LogClassExportAsync(
            user,
            classId,
            code.SchoolClass.SchoolId,
            "school.parent-code.reset",
            "reset",
            cancellationToken);
        return (true, null);
    }

    private async Task<(SchoolPortalCodeRowDto? Row, string? Error)> ReplaceCodeAsTeacherAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken)
    {
        if (!await _scope.CanTeachClassAsync(user, classId, cancellationToken))
        {
            return (null, "not_found");
        }

        var code = await _db.PupilCodes
            .Include(c => c.Progress)
            .FirstOrDefaultAsync(c => c.Id == codeId && c.SchoolClassId == classId, cancellationToken);
        if (code is null)
        {
            return (null, "not_found");
        }

        await _codes.ReplaceAsync(code, cancellationToken);
        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .FirstAsync(c => c.Id == classId, cancellationToken);
        var totalQuestions = _registry.ForClass(schoolClass).Bank.AllItems.Count;
        var display = _codes.Unprotect(code.CodeProtected) is { } raw
            ? PupilCodeFormat.Display(raw)
            : "******";
        var answered = CountAnswers(code.Progress?.AnswersJson);
        var progressCurrent = code.Status switch
        {
            PupilCodeStatus.Completed => totalQuestions,
            PupilCodeStatus.InProgress => Math.Clamp(answered, 0, totalQuestions),
            _ => 0
        };
        return (new SchoolPortalCodeRowDto(
            code.Id,
            code.Number,
            display,
            code.Status,
            progressCurrent,
            totalQuestions,
            code.LastSeenAtUtc), null);
    }

    private async Task<(SchoolPortalClassDetailDto? Detail, string? Error, string? ErrorCode)> SetTestWindowInternalAsync(
        ClaimsPrincipal user,
        Guid classId,
        string action,
        DateOnly? closesOn,
        CancellationToken cancellationToken)
    {
        _ = user;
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
                    "De schoolbeheerder moet eerst bevestigen dat ouders zijn geïnformeerd.",
                    "parental_info_missing");
            }

            entity.TestWindow = TestWindowState.Open;
            entity.TestWindowClosesOn = closesOn;
        }
        else if (act == "close")
        {
            entity.TestWindow = TestWindowState.Closed;
            entity.TestWindowClosesOn = null;
        }
        else
        {
            return (null, "Onbekende actie.", "validation");
        }

        await _db.SaveChangesAsync(cancellationToken);
        return (await MapTeacherClassDetailAsync(classId, cancellationToken), null, null);
    }

    private async Task<SchoolPortalClassDetailDto?> MapTeacherClassDetailAsync(
        Guid classId,
        CancellationToken cancellationToken)
    {
        var entity = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.School)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var codes = await _db.PupilCodes.AsNoTracking()
            .Include(c => c.Progress)
            .Include(c => c.Result)
            .Where(c => c.SchoolClassId == classId)
            .OrderBy(c => c.Number)
            .ToListAsync(cancellationToken);

        var levelLocked = codes.Any(c =>
            c.Status != PupilCodeStatus.NotStarted || c.Progress is not null || c.Result is not null);
        var codeRows = codes.Select(c =>
        {
            var display = _codes.Unprotect(c.CodeProtected) is { } raw
                ? PupilCodeFormat.Display(raw)
                : "******";
            var totalQuestions = _registry.ForClass(entity).Bank.AllItems.Count;
            var answered = CountAnswers(c.Progress?.AnswersJson);
            var progressCurrent = c.Status switch
            {
                PupilCodeStatus.Completed => totalQuestions,
                PupilCodeStatus.InProgress => Math.Clamp(answered, 0, totalQuestions),
                _ => 0
            };
            return new SchoolPortalCodeRowDto(
                c.Id, c.Number, display, c.Status, progressCurrent, totalQuestions, c.LastSeenAtUtc);
        }).ToList();

        var snap = await _features.GetAsync(cancellationToken);
        string? g78ScoringVersion = entity.QuestionSet == PupilQuestionSet.Groep78
            ? PupilG78ClassDisplayVersion.ResolveForClass(codes, snap.G78ContrastQuestionsEnabled)
            : null;

        return new SchoolPortalClassDetailDto(
            entity.Id,
            entity.Name,
            entity.Level,
            entity.Year,
            entity.SchoolYearStart,
            SchoolYear.Label(entity.SchoolYearStart),
            entity.PupilCount,
            [],
            entity.ParentalInfoConfirmedAtUtc is not null,
            entity.ParentalInfoConfirmedAtUtc,
            null,
            entity.ParentalInfoTextVersion,
            entity.TestWindow,
            entity.TestWindowClosesOn,
            entity.School?.ProcessorAgreementSignedOn is not null,
            codeRows,
            entity.QuestionSet,
            levelLocked,
            g78ScoringVersion);
    }

    private TeacherGroupInsightsDto MapMboGroupInsights(
        IReadOnlyList<PupilCode> codes,
        SchoolClass schoolClass)
    {
        var completedStates = codes
            .Where(c => PupilMboHboTeacherProgress.IsFullyComplete(c, schoolClass))
            .Select(c => PupilMboHboProgressState.Parse(c.Progress?.MboHboProgressJson))
            .ToList();
        var agg = PupilMboHboGroupInsightsAggregator.Aggregate(completedStates, schoolClass.Level);
        return MapGroupInsightsFromAggregate(agg, PupilQuestionSet.MboHbo);
    }

    private TeacherGroupInsightsDto MapGroupInsights(
        IReadOnlyList<PupilResult> results,
        PupilQuestionSet questionSet)
    {
        var agg = ClassResultsAggregator.AggregateTeacherGroup(results, questionSet);
        return MapGroupInsightsFromAggregate(agg, questionSet);
    }

    private TeacherGroupInsightsDto MapGroupInsightsFromAggregate(
        TeacherGroupAggregate agg,
        PupilQuestionSet questionSet)
    {
        string? l1 = null;
        string? l2 = null;
        if (agg.Visible && agg.RiasecBars.Count > 0)
        {
            var ordered = agg.RiasecBars.OrderByDescending(b => b.Count).ThenBy(b => b.Key).ToList();
            l1 = ordered[0].Key;
            l2 = ordered.Count > 1 ? ordered[1].Key : ordered[0].Key;
        }

        var prompts = agg.Visible
            ? _story.ClassDiscussionPromptKeys(l1, l2)
            : Array.Empty<string>();
        return new TeacherGroupInsightsDto(
            Visible: agg.Visible,
            CompletedCount: agg.CompletedCount,
            RiasecBars: agg.RiasecBars
                .Select(b => new RiasecBarDto(b.Key, RiasecKidLabels.LabelKey(b.Key), b.Count))
                .ToList(),
            TopValues: agg.TopValues.Select(v => new NamedCountDto(v.Key, v.Count)).ToList(),
            DreamJobs: agg.DreamJobs.Select(d => new NamedCountDto(d.Key, d.Count)).ToList(),
            TopCultures: agg.TopCultures.Select(c => new NamedCountDto(c.Key, c.Count)).ToList(),
            CompetenceBands: agg.CompetenceBands.Select(c => new NamedCountDto(c.Key, c.Count)).ToList(),
            DiscussionPromptKeys: prompts,
            QuestionSet: questionSet,
            UndecidedDreamJobCount: agg.UndecidedDreamJobCount,
            NotFilledDreamJobCount: agg.NotFilledDreamJobCount);
    }

    private TeacherCodeRowDto MapCodeRow(PupilCode code, SchoolClass schoolClass)
    {
        var display = _codes.Unprotect(code.CodeProtected) is { } raw
            ? PupilCodeFormat.Display(raw)
            : "******";
        var (progressCurrent, totalQuestions) = ResolveProgressCounts(code, schoolClass);
        var maybeFast = PupilG78V3TeacherSignal.TryParseView(code.Result?.ConsistencyFlagsJson) is not null;
        return new TeacherCodeRowDto(
            code.Id,
            code.Number,
            display,
            code.Status,
            progressCurrent,
            totalQuestions,
            code.LastSeenAtUtc,
            maybeFast);
    }

    private (int Current, int Total) ResolveProgressCounts(PupilCode code, SchoolClass schoolClass)
    {
        if (schoolClass.QuestionSet == PupilQuestionSet.MboHbo)
        {
            return PupilMboHboTeacherProgress.ProgressCounts(code, schoolClass);
        }

        var def = ResolvePupilQuestionSetDef(code, schoolClass);
        var totalQuestions = def.Bank.AllItems.Count;
        var answered = CountAnswers(code.Progress?.AnswersJson);
        var progressCurrent = code.Status switch
        {
            PupilCodeStatus.Completed => totalQuestions,
            PupilCodeStatus.InProgress => Math.Clamp(answered, 0, totalQuestions),
            _ => 0
        };
        return (progressCurrent, totalQuestions);
    }

    private PupilQuestionSetDef ResolvePupilQuestionSetDef(PupilCode code, SchoolClass schoolClass)
    {
        if (schoolClass.QuestionSet == PupilQuestionSet.Groep78)
        {
            var g78Version = code.Progress?.QuestionScoringVersion ?? code.Result?.ScoringVersion;
            if (!string.IsNullOrWhiteSpace(g78Version))
            {
                return _registry.ForClass(schoolClass, g78Version);
            }
        }

        return _registry.ForClass(schoolClass);
    }

    private static int CountAnswers(string? answersJson)
    {
        if (string.IsNullOrWhiteSpace(answersJson))
        {
            return 0;
        }

        try
        {
            return System.Text.Json.JsonSerializer
                .Deserialize<Dictionary<string, int>>(answersJson)?.Count ?? 0;
        }
        catch
        {
            return 0;
        }
    }

    private static DreamJobRouteStubDto EnrichDreamTitle(DreamJobRouteStubDto stub)
    {
        if (string.IsNullOrWhiteSpace(stub.JobKey))
        {
            return stub with { JobTitle = null };
        }

        var job = DreamJobCatalog.All.FirstOrDefault(j =>
            string.Equals(j.Key, stub.JobKey, StringComparison.OrdinalIgnoreCase));
        return stub with { JobTitle = job?.TitleNl ?? stub.JobKey };
    }

    private static IReadOnlyList<string> ParseChipList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildClassOverviewCsvAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
    {
        if (!exportConfirmed)
        {
            return (null, null, "confirmation_required");
        }

        if (!await _scope.CanSeePerCodeDetailAsync(user, classId, cancellationToken))
        {
            return (null, null, "not_found");
        }

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.PupilCodes)!.ThenInclude(c => c.Result)
            .Include(c => c.PupilCodes)!.ThenInclude(c => c.Progress)
            .Include(c => c.School)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return (null, null, "not_found");
        }

        var rows = schoolClass.PupilCodes
            .OrderBy(c => c.Number)
            .Select(c =>
            {
                var display = _codes.Unprotect(c.CodeProtected) is { } raw
                    ? PupilCodeFormat.Display(raw)
                    : "******";
                return TeacherClassOverviewCsv.BuildRow(c, schoolClass, display);
            })
            .ToList();
        var bytes = TeacherClassOverviewCsv.BuildFileContent(rows);
        var safeName = SanitizeExportClassName(schoolClass.Name);
        await LogClassExportAsync(user, classId, schoolClass.SchoolId, "school.export.klasoverzicht-csv", "download", cancellationToken);
        return (bytes, $"Lobsy_klas-{safeName}_{DateOnly.FromDateTime(DateTime.UtcNow):yyyy-MM-dd}.csv", null);
    }

    public async Task<(byte[]? Bytes, string? FileName, string? Error)> BuildGroupInsightsPdfAsync(
        ClaimsPrincipal user,
        Guid classId,
        bool exportConfirmed,
        CancellationToken cancellationToken = default)
    {
        if (!exportConfirmed)
        {
            return (null, null, "confirmation_required");
        }

        var group = await GetGroupAsync(user, classId, cancellationToken);
        if (group is null)
        {
            return (null, null, "not_found");
        }

        if (!group.Visible)
        {
            return (null, null, "group_locked");
        }

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .Include(c => c.School)
            .FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return (null, null, "not_found");
        }

        QuestPDF.Settings.License = LicenseType.Community;
        var lines = new List<string>
        {
            $"Groepsbeeld — Klas {schoolClass.Name}",
            $"Afgerond: {group.CompletedCount} leerlingen",
            "",
            "Interesses:",
        };
        lines.AddRange(group.RiasecBars.Where(b => b.Count > 0).Select(b => $"{b.Letter}: {b.Count}"));
        var bytes = QuestPdfScholenDocument.GeneratePdf(
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Content().Padding(24).Column(col =>
                    {
                        foreach (var line in lines)
                        {
                            col.Item().Text(line);
                        }
                    });
                });
            }),
            "Groepsbeeld Lobsy");
        var safeName = SanitizeExportClassName(schoolClass.Name);
        await LogClassExportAsync(user, classId, schoolClass.SchoolId, "school.export.groepsbeeld-pdf", "download", cancellationToken);
        return (bytes, $"Lobsy_groepsbeeld-{safeName}.pdf", null);
    }

    private static string SanitizeExportClassName(string className)
    {
        var chars = className.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray();
        var safe = new string(chars);
        return string.IsNullOrWhiteSpace(safe) ? "klas" : safe;
    }

    private async Task LogClassExportAsync(
        ClaimsPrincipal user,
        Guid classId,
        Guid schoolId,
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

    private async Task LogPupilCodeViewAsync(
        ClaimsPrincipal user,
        Guid codeId,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user) ?? Guid.Empty;
        var role = RoleClaimMatching.HasRole(user, JobsyRoles.SchoolAdmin)
            ? JobsyRoles.SchoolAdmin
            : JobsyRoles.Teacher;
        await _accessLog.LogAsync(new PersonalDataAccessEntry(
            userId,
            role,
            "school.pupil-code",
            "view",
            SubjectPupilCodeId: codeId), cancellationToken);
    }

    private async Task LogPupilCodePdfAsync(
        ClaimsPrincipal user,
        Guid schoolId,
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(user) ?? Guid.Empty;
        var role = RoleClaimMatching.HasRole(user, JobsyRoles.SchoolAdmin)
            ? JobsyRoles.SchoolAdmin
            : JobsyRoles.Teacher;
        await _accessLog.LogAsync(new PersonalDataAccessEntry(
            userId,
            role,
            "school.pupil-code",
            "pdf",
            SubjectPupilCodeId: codeId,
            SchoolId: schoolId,
            SchoolClassId: classId), cancellationToken);
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var raw = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                  ?? user.FindFirst("sub")?.Value;
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
