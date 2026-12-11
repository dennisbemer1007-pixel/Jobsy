using System.Security.Claims;
using System.Text.Json;
using Jobsy.Core.Authorization;
using Jobsy.Core.Careers;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.MboHbo;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Scholen;

public interface IPupilPortalService
{
    Task<IReadOnlyList<PupilSchoolOptionDto>> ListSchoolsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PupilClassOptionDto>?> ListClassesAsync(
        Guid schoolId,
        CancellationToken cancellationToken = default);

    Task<(PupilLoginResponse? Ok, PupilErrorDto? Error, int StatusCode)> LoginAsync(
        PupilLoginRequest request,
        string? clientIp,
        string? userAgent,
        CancellationToken cancellationToken = default);

    Task<(PupilProgressStateDto? Ok, PupilErrorDto? Error, int StatusCode)> GetProgressAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default);

    Task<(PupilJourneyThemeResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveJourneyThemeAsync(
        ClaimsPrincipal pupil,
        string themeKey,
        CancellationToken cancellationToken = default);

    Task<(PupilAnswerResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveAnswerAsync(
        ClaimsPrincipal pupil,
        string itemId,
        int value,
        CancellationToken cancellationToken = default);

    Task<(PupilProgressStateDto? Ok, PupilErrorDto? Error, int StatusCode)> RespondG78V3ReviewOfferAsync(
        ClaimsPrincipal pupil,
        bool accept,
        CancellationToken cancellationToken = default);

    Task<(PupilVakScoresResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveVakScoresAsync(
        ClaimsPrincipal pupil,
        PupilVakScoresRequest request,
        CancellationToken cancellationToken = default);

    Task<(PupilChipsResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveChipsAsync(
        ClaimsPrincipal pupil,
        PupilChipsRequest request,
        CancellationToken cancellationToken = default);

    Task<(PupilPuzzleResponse? Ok, PupilErrorDto? Error, int StatusCode)> SavePuzzleAsync(
        ClaimsPrincipal pupil,
        string puzzleKey,
        PupilPuzzleRequest request,
        CancellationToken cancellationToken = default);

    Task<(PupilResultPageDto? Ok, PupilErrorDto? Error, int StatusCode)> GetResultAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default);

    Task<(PupilDreamJobResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveDreamJobAsync(
        ClaimsPrincipal pupil,
        string? key,
        string? displayTitle,
        CancellationToken cancellationToken = default);

    Task<(PupilVoPassportDto? Ok, PupilErrorDto? Error, int StatusCode)> GetVoPassportAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default);

    Task<(PupilVoPassportDto? Ok, PupilErrorDto? Error, int StatusCode)> SaveVoPassportAsync(
        ClaimsPrincipal pupil,
        PupilVoPassportSaveRequest request,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, PupilErrorDto? Error, int StatusCode)> BuildPdfAsync(
        ClaimsPrincipal pupil,
        string? displayNameOnPdf = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    Task<(PupilG78PassportWebDto? Ok, PupilErrorDto? Error, int StatusCode)> GetG78PassportWebAsync(
        ClaimsPrincipal pupil,
        string? displayNameOnPdf = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, PupilErrorDto? Error, int StatusCode)> ClearLoginPauseAsync(
        ClaimsPrincipal staff,
        Guid classId,
        CancellationToken cancellationToken = default);

    ClaimsPrincipal CreatePrincipal(PupilLoginResponse login);
}

public sealed partial class PupilPortalService : IPupilPortalService
{
    public const string GenericCodeError = "invalid_code";
    public const string WindowClosedError = "window_closed";
    public const string LoginPausedError = "login_paused";
    public const string CooldownError = "cooldown";
    public const string SchoolInactiveError = "school_inactive";
    public const string SessionInvalidError = "session_invalid";

    private readonly JobsyDbContext _db;
    private readonly IPupilCodeService _codes;
    private readonly IPupilLoginProtection _protection;
    private readonly IPupilQuestionSetRegistry _registry;
    private readonly IPupilResultBuilder _results;
    private readonly IPupilMboHboResultBuilder _mboResults;
    private readonly ISchoolScopeService _scope;
    private readonly IMemoryCache _cache;
    private readonly IPupilStoryRenderer _story;
    private readonly IPupilReportPdfService _pdf;
    private readonly IPupilPassportPdfService _passportV2;
    private readonly PupilPassportPdfModelBuilder _passportModelBuilder;
    private readonly IPlatformFeatureService _features;
    private readonly IG78ContrastQuestionsGate _g78Contrast;
    private readonly IOccupationDayInLifeReader _occupationDays;
    private readonly TimeProvider _clock;
    private readonly ILogger<PupilPortalService> _logger;

    public PupilPortalService(
        JobsyDbContext db,
        IPupilCodeService codes,
        IPupilLoginProtection protection,
        IPupilQuestionSetRegistry registry,
        IPupilResultBuilder results,
        IPupilMboHboResultBuilder mboResults,
        ISchoolScopeService scope,
        IMemoryCache cache,
        IPupilStoryRenderer story,
        IPupilReportPdfService pdf,
        IPupilPassportPdfService passportV2,
        PupilPassportPdfModelBuilder passportModelBuilder,
        IPlatformFeatureService features,
        IG78ContrastQuestionsGate g78Contrast,
        IOccupationDayInLifeReader occupationDays,
        ILogger<PupilPortalService> logger,
        TimeProvider? clock = null)
    {
        _db = db;
        _codes = codes;
        _protection = protection;
        _registry = registry;
        _results = results;
        _mboResults = mboResults;
        _scope = scope;
        _cache = cache;
        _story = story;
        _pdf = pdf;
        _passportV2 = passportV2;
        _passportModelBuilder = passportModelBuilder;
        _features = features;
        _g78Contrast = g78Contrast;
        _occupationDays = occupationDays;
        _logger = logger;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<IReadOnlyList<PupilSchoolOptionDto>> ListSchoolsAsync(
        CancellationToken cancellationToken = default)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var currentYear = SchoolYear.Current(DateOnly.FromDateTime(now));

        var schools = await _db.Schools.AsNoTracking()
            .Where(s => s.IsActive && s.ProcessorAgreementSignedOn != null)
            .OrderBy(s => s.Name)
            .Select(s => new { s.Id, s.Name, s.City })
            .ToListAsync(cancellationToken);

        var classMeta = await _db.SchoolClasses.AsNoTracking()
            .Where(c => schools.Select(s => s.Id).Contains(c.SchoolId))
            .Select(c => new
            {
                c.SchoolId,
                c.TestWindow,
                c.SchoolYearStart,
                HasCompleted = c.PupilCodes.Any(p => p.Status == PupilCodeStatus.Completed)
            })
            .ToListAsync(cancellationToken);

        var result = new List<PupilSchoolOptionDto>();
        foreach (var s in schools)
        {
            var classes = classMeta.Where(c => c.SchoolId == s.Id).ToList();
            var open = classes.Any(c => c.TestWindow == TestWindowState.Open);
            var readOnly = !open && classes.Any(c =>
                c.SchoolYearStart == currentYear
                && c.TestWindow == TestWindowState.Closed
                && c.HasCompleted);
            if (!open && !readOnly)
            {
                continue;
            }

            result.Add(new PupilSchoolOptionDto(s.Id, s.Name, s.City, readOnly && !open));
        }

        return result;
    }

    public async Task<IReadOnlyList<PupilClassOptionDto>?> ListClassesAsync(
        Guid schoolId,
        CancellationToken cancellationToken = default)
    {
        var school = await _db.Schools.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == schoolId && s.IsActive && s.ProcessorAgreementSignedOn != null,
                cancellationToken);
        if (school is null)
        {
            return null;
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        var currentYear = SchoolYear.Current(DateOnly.FromDateTime(now));

        var classes = await _db.SchoolClasses.AsNoTracking()
            .Where(c => c.SchoolId == schoolId)
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Level,
                c.Year,
                c.TestWindow,
                c.SchoolYearStart,
                c.QuestionSet,
                HasCompleted = c.PupilCodes.Any(p => p.Status == PupilCodeStatus.Completed)
            })
            .ToListAsync(cancellationToken);

        var result = new List<PupilClassOptionDto>();
        foreach (var c in classes)
        {
            var open = c.TestWindow == TestWindowState.Open;
            var readOnly = !open
                           && c.SchoolYearStart == currentYear
                           && c.TestWindow == TestWindowState.Closed
                           && c.HasCompleted;
            if (!open && !readOnly)
            {
                continue;
            }

            var label = $"{c.Name} · {FormatLevel(c.Level)} {c.Year}";
            result.Add(new PupilClassOptionDto(
                c.Id, label, c.Name, c.Level, c.Year, readOnly && !open, c.QuestionSet));
        }

        return result;
    }

    public async Task<(PupilLoginResponse? Ok, PupilErrorDto? Error, int StatusCode)> LoginAsync(
        PupilLoginRequest request,
        string? clientIp,
        string? userAgent,
        CancellationToken cancellationToken = default)
    {
        var partition = _protection.ClientPartition(clientIp, userAgent);
        var now = _clock.GetUtcNow().UtcDateTime;

        if (!_protection.TryAcquireClassPartition(request.ClassId, partition))
        {
            var earlySet = await ResolveQuestionSetAsync(request.ClassId, cancellationToken);
            return (null, LoginErr(CooldownError, earlySet, PupilCopy.LoginCooldown(earlySet)), 429);
        }

        var schoolClass = await _db.SchoolClasses
            .Include(c => c.School)
            .FirstOrDefaultAsync(c => c.Id == request.ClassId, cancellationToken);
        if (schoolClass is null
            || schoolClass.SchoolId != request.SchoolId
            || schoolClass.School is null
            || !schoolClass.School.IsActive
            || schoolClass.School.ProcessorAgreementSignedOn is null)
        {
            _protection.RecordFailure(request.ClassId, partition);
            await MaybePauseClassAsync(request.ClassId, cancellationToken);
            return GenericFail(schoolClass?.QuestionSet ?? PupilQuestionSet.Groep78);
        }

        if (schoolClass.LoginPausedUntilUtc is DateTime paused && paused > now)
        {
            return (null, LoginErr(LoginPausedError, schoolClass.QuestionSet,
                PupilCopy.LoginCooldown(schoolClass.QuestionSet)), 429);
        }

        if (!PupilCodeFormat.TryNormalize(request.Code, out var normalized))
        {
            _protection.RecordFailure(request.ClassId, partition);
            await MaybePauseClassAsync(request.ClassId, cancellationToken);
            return GenericFail(schoolClass.QuestionSet);
        }

        var hash = _codes.LookupHash(normalized);
        var code = await _db.PupilCodes
            .Include(c => c.Progress)
            .Include(c => c.Result)
            .FirstOrDefaultAsync(
                c => c.SchoolClassId == request.ClassId && c.CodeLookupHash == hash,
                cancellationToken);

        if (code is null)
        {
            _protection.RecordFailure(request.ClassId, partition);
            await MaybePauseClassAsync(request.ClassId, cancellationToken);
            return GenericFail(schoolClass.QuestionSet);
        }

        if (code.LockedUntilUtc is DateTime locked && locked > now)
        {
            return (null, LoginErr(CooldownError, schoolClass.QuestionSet,
                PupilCopy.LoginCooldown(schoolClass.QuestionSet)), 429);
        }

        var def = await ResolveDefAsync(schoolClass, code, cancellationToken);
        await EnsureResultAsync(code, def, cancellationToken);

        var answersAtLogin = ParseAnswers(code.Progress?.AnswersJson);
        var completed = schoolClass.QuestionSet == PupilQuestionSet.MboHbo
            ? code.Status == PupilCodeStatus.Completed
              && PupilMboHboProgressState.Parse(code.Progress?.MboHboProgressJson).AllBlocksComplete()
            : code.Status == PupilCodeStatus.Completed
              && code.Result is not null
              && def.Bank.AllItems.All(i => answersAtLogin.ContainsKey(i.Id));
        if (schoolClass.TestWindow != TestWindowState.Open && !completed)
        {
            return (null, LoginErr(WindowClosedError, schoolClass.QuestionSet,
                PupilCopy.LoginWindow(schoolClass.QuestionSet)), 409);
        }

        // Success path
        _protection.ClearFailures(request.ClassId, partition);
        var successCount = _protection.RecordCodeSuccess(code.Id);
        if (successCount > PupilLoginProtection.CodeSuccessLimit)
        {
            code.LockedUntilUtc = now.Add(PupilLoginProtection.CodeLockDuration);
        }

        code.SessionVersion++;
        code.LastSeenAtUtc = now;
        await _db.SaveChangesAsync(cancellationToken);
        _cache.Remove($"pupil-sv:{code.Id:D}");
        _cache.Remove($"pupil-session:{code.Id:D}");

        var total = def.Bank.AllItems.Count;
        var currentIndex = code.Progress?.CurrentIndex ?? 0;
        if (code.Progress is not null && !string.IsNullOrWhiteSpace(code.Progress.AnswersJson))
        {
            currentIndex = FirstUnansweredIndex(def, code.Progress.AnswersJson);
            if (code.Progress.CurrentIndex != currentIndex && !completed)
            {
                code.Progress.CurrentIndex = currentIndex;
                await _db.SaveChangesAsync(cancellationToken);
            }
        }

        var redirect = PupilMboHboEntryPaths.AfterLogin(
            schoolClass.QuestionSet,
            code.Status,
            code.Progress,
            completed);

        var display = PupilCodeFormat.Display(normalized);
        var response = new PupilLoginResponse(
            redirect,
            code.Id,
            schoolClass.Id,
            schoolClass.SchoolId,
            schoolClass.Name,
            display,
            code.Status,
            currentIndex,
            total,
            code.SessionVersion);

        return (response, null, 200);
    }

    public ClaimsPrincipal CreatePrincipal(PupilLoginResponse login)
    {
        var iat = _clock.GetUtcNow().ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture);
        var claims = new List<Claim>
        {
            new(PupilClaimTypes.PupilCodeId, login.PupilCodeId.ToString("D")),
            new(PupilClaimTypes.ClassId, login.ClassId.ToString("D")),
            new(PupilClaimTypes.SchoolId, login.SchoolId.ToString("D")),
            new(PupilClaimTypes.SessionVersion, login.SessionVersion.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new(PupilClaimTypes.IssuedAt, iat),
            new(PupilClaimTypes.ClassLabel, login.ClassLabel),
            new(PupilClaimTypes.CodeDisplay, login.CodeDisplay),
        };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, PupilAuthDefaults.Scheme));
    }

    public async Task<(PupilProgressStateDto? Ok, PupilErrorDto? Error, int StatusCode)> GetProgressAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        var def = await ResolveDefAsync(schoolClass, code, cancellationToken);
        await EnsureResultAsync(code, def, cancellationToken);

        var answers = ParseAnswers(code.Progress?.AnswersJson);
        var total = def.Bank.AllItems.Count;
        var answered = answers.Count;
        var islandDone = code.Progress?.ChipsSavedAtUtc is not null;
        var puzzles = ParsePuzzles(code.Progress?.PuzzlesJson);
        var vakkenDone = VakkenComplete(def, code.Progress);
        var g78Ui = ResolveG78V3ProgressUi(def, code.Progress, code.Status == PupilCodeStatus.Completed
                        || code.Progress?.CompletedAtUtc is not null
                        || code.Result is not null);
        var completed = (code.Status == PupilCodeStatus.Completed
                        || code.Progress?.CompletedAtUtc is not null
                        || code.Result is not null)
                        && !g78Ui.LobsterChoiceOpen
                        && !g78Ui.FlaggedReviewMode;
        var windowOpen = schoolClass.TestWindow == TestWindowState.Open;
        var step = completed
            ? new PupilFlowStep(PupilFlowStepKind.Done, total, null, null, null)
            : PupilFlow.Next(def, answers, islandDone, puzzles, vakkenDone);
        var nextStep = g78Ui.LobsterChoiceOpen || g78Ui.FlaggedReviewMode
            ? g78Ui.NextStep
            : PupilFlow.ToNextStepToken(step.Kind);
        var needsIsland = step.Kind == PupilFlowStepKind.Island;
        var currentIndex = step.Kind == PupilFlowStepKind.Done
            ? total
            : step.Index;
        var item = step.Kind == PupilFlowStepKind.Question
            ? def.Bank.GetByGlobalIndex(step.Index)
            : null;
        var plates = def.PlatesShed(answered);
        var likes = ParseTagList(code.Progress?.LikesJson);
        var dislikes = ParseTagList(code.Progress?.DislikesJson);

        return (new PupilProgressStateDto(
            code.Id,
            schoolClass.Name,
            pupil.FindFirst(PupilClaimTypes.CodeDisplay)?.Value ?? "",
            code.Status,
            currentIndex,
            total,
            answered,
            plates,
            answered >= total || plates >= def.PlateCount,
            item?.Id,
            step.Kind == PupilFlowStepKind.Island ? "pauze-eiland" : item?.WorldKey ?? step.WorldKey,
            answers,
            windowOpen,
            completed,
            needsIsland,
            islandDone,
            vakkenDone,
            likes,
            dislikes,
            code.Progress?.LikeOtherWord,
            code.Progress?.DislikeOtherWord,
            schoolClass.QuestionSet,
            nextStep,
            step.PuzzleKey,
            code.Progress?.JourneyThemeKey,
            code.Progress?.JourneyThemeChosenAtUtc,
            def.ScoringVersion,
            g78Ui.LobsterChoiceOpen,
            g78Ui.FlaggedReviewMode,
            g78Ui.Flagged), null, 200);
    }

    public async Task<(PupilJourneyThemeResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveJourneyThemeAsync(
        ClaimsPrincipal pupil,
        string themeKey,
        CancellationToken cancellationToken = default)
    {
        if (!PupilJourneyTheme.IsValid(themeKey))
        {
            return (null, new PupilErrorDto("validation", "Onbekende wereld."), 400);
        }

        var ctx = await ResolveSessionAsync(pupil, includeResult: false, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        if (schoolClass.QuestionSet != PupilQuestionSet.Groep78)
        {
            return (null, new PupilErrorDto("wrong_set", "Deze keuze hoort alleen bij groep 7/8."), 400);
        }

        if (code.Status == PupilCodeStatus.Completed || code.Progress?.CompletedAtUtc is not null)
        {
            return (null, new PupilErrorDto("already_completed", "Je reis is al klaar."), 409);
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        var progress = code.Progress;
        if (progress is null)
        {
            progress = new PupilProgress
            {
                PupilCodeId = code.Id,
                StartedAtUtc = now,
                UpdatedAtUtc = now,
            };
            _db.PupilProgresses.Add(progress);
            code.Progress = progress;
        }

        progress.JourneyThemeKey = PupilJourneyTheme.Normalize(themeKey);
        progress.JourneyThemeChosenAtUtc = now;
        progress.UpdatedAtUtc = now;

        await _db.SaveChangesAsync(cancellationToken);

        var redirect = PupilGroep78EntryPaths.AfterThemeChosen(code.Status, progress);
        return (new PupilJourneyThemeResponse(progress.JourneyThemeKey, redirect), null, 200);
    }

    public async Task<(PupilAnswerResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveAnswerAsync(
        ClaimsPrincipal pupil,
        string itemId,
        int value,
        CancellationToken cancellationToken = default)
    {
        if (value is < 1 or > 5)
        {
            return (null, new PupilErrorDto("validation", "Antwoord moet 1–5 zijn."), 400);
        }

        for (var attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                return await SaveAnswerCoreAsync(pupil, itemId, value, attempt > 0, cancellationToken);
            }
            catch (DbUpdateException ex) when (attempt == 0)
            {
                _logger.LogDebug(ex, "Concurrent pupil answer save for {ItemId}, retrying once", itemId);
                InvalidatePupilSessionCache(pupil);
            }
        }

        return (null, new PupilErrorDto("conflict", "Kon antwoord niet opslaan. Probeer opnieuw."), 409);
    }

    private async Task<(PupilAnswerResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveAnswerCoreAsync(
        ClaimsPrincipal pupil,
        string itemId,
        int value,
        bool forceReload,
        CancellationToken cancellationToken)
    {
        var ctx = await ResolveSessionAsync(pupil, includeResult: false, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        if (Groep78ThemeRequired(schoolClass.QuestionSet, code.Progress) is { } themeErr)
        {
            return (null, themeErr, 409);
        }

        var def = await ResolveDefAsync(schoolClass, code, cancellationToken);
        var item = def.Bank.GetById(itemId);
        if (item is null)
        {
            if (_registry.All.Any(d => d.Set != def.Set && d.Bank.GetById(itemId) is not null))
            {
                return (null, new PupilErrorDto("wrong_set", "Deze vraag hoort niet bij jouw test."), 400);
            }

            return (null, new PupilErrorDto("not_found", "Vraag niet gevonden."), 404);
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        var earlyFlow = PupilG78V3FlowState.Parse(code.Progress?.G78V3FlowJson);
        var isG78V3 = PupilG78V3FlowState.IsG78V3(def.ScoringVersion);
        var reviewActive = isG78V3 && earlyFlow.ReviewActive;

        if ((code.Status == PupilCodeStatus.Completed || code.Progress?.CompletedAtUtc is not null) && !reviewActive)
        {
            return (null, new PupilErrorDto("already_completed", "Je reis is al klaar."), 409);
        }

        if (isG78V3 && earlyFlow.PendingOffer)
        {
            return (null, new PupilErrorDto("offer_pending", "Kies eerst of je nog even wilt kijken."), 409);
        }

        if (schoolClass.TestWindow != TestWindowState.Open)
        {
            return (null, LoginErr(WindowClosedError, schoolClass.QuestionSet,
                PupilCopy.AnswersSavedWindow(schoolClass.QuestionSet)), 409);
        }

        var progress = code.Progress;
        if (progress is null)
        {
            progress = new PupilProgress
            {
                PupilCodeId = code.Id,
                AnswersJson = "{}",
                CurrentIndex = 0,
                StartedAtUtc = now,
                UpdatedAtUtc = now
            };
            _db.PupilProgresses.Add(progress);
            code.Progress = progress;
        }
        else if (forceReload)
        {
            await _db.Entry(code).ReloadAsync(cancellationToken);
            await _db.Entry(progress).ReloadAsync(cancellationToken);
        }

        var answers = ParseAnswers(progress.AnswersJson);
        var islandDone = progress.ChipsSavedAtUtc is not null;
        var puzzles = ParsePuzzles(progress.PuzzlesJson);
        var flow = PupilG78V3FlowState.Parse(progress.G78V3FlowJson);
        var step = PupilFlow.Next(def, answers, islandDone, puzzles, VakkenComplete(def, progress));
        var alreadyAnswered = answers.ContainsKey(item.Id);
        var allowed = reviewActive
            ? flow.FlaggedGlobalIndices.Contains(item.GlobalIndex)
            : alreadyAnswered
              || (step.Kind == PupilFlowStepKind.Question && item.GlobalIndex <= step.Index);

        if (!allowed)
        {
            await _db.Entry(code).ReloadAsync(cancellationToken);
            await _db.Entry(progress).ReloadAsync(cancellationToken);
            answers = ParseAnswers(progress.AnswersJson);
            islandDone = progress.ChipsSavedAtUtc is not null;
            puzzles = ParsePuzzles(progress.PuzzlesJson);
            step = PupilFlow.Next(def, answers, islandDone, puzzles, VakkenComplete(def, progress));
            alreadyAnswered = answers.ContainsKey(item.Id);
            if (alreadyAnswered && answers[item.Id] == value)
            {
                return (BuildAnswerResponse(def, progress, answers, completed: false, resultPending: false), null, 200);
            }

            allowed =
                alreadyAnswered
                || (step.Kind == PupilFlowStepKind.Question && item.GlobalIndex <= step.Index);
            if (!allowed)
            {
                return (null, new PupilErrorDto(
                    "step_pending",
                    "Eerst de volgende stap afronden.",
                    PupilFlow.ToNextStepToken(step.Kind),
                    step.PuzzleKey), 409);
            }
        }

        if (alreadyAnswered && answers[item.Id] == value)
        {
            return (BuildAnswerResponse(def, progress, answers, completed: false, resultPending: false), null, 200);
        }

        if (isG78V3)
        {
            var since = progress.UpdatedAtUtc > progress.StartedAtUtc ? progress.UpdatedAtUtc : progress.StartedAtUtc;
            var durationMs = (long)Math.Max(0, (now - since).TotalMilliseconds);
            var meta = PupilG78V3AnswerMeta.Parse(progress.AnswerMetaJson);
            PupilG78V3AnswerMeta.RecordAnswer(meta, item.Id, now, durationMs, alreadyAnswered);
            progress.AnswerMetaJson = PupilG78V3AnswerMeta.Serialize(meta);
        }

        answers[item.Id] = value;
        progress.AnswersJson = JsonSerializer.Serialize(answers);
        progress.UpdatedAtUtc = now;
        code.LastSeenAtUtc = now;
        if (code.Status == PupilCodeStatus.NotStarted)
        {
            code.Status = PupilCodeStatus.InProgress;
        }

        var total = def.Bank.AllItems.Count;
        progress.CurrentIndex = FirstUnansweredIndex(def, progress.AnswersJson);
        var allAnswered = answers.Count >= total
                        && def.Bank.AllItems.All(i => answers.ContainsKey(i.Id));
        var resultPending = false;
        var completed = false;

        if (reviewActive)
        {
            flow = PupilG78V3SessionFlow.MarkReviewVisit(flow, item.GlobalIndex);
            progress.G78V3FlowJson = PupilG78V3FlowState.Serialize(flow);
        }

        await _db.SaveChangesAsync(cancellationToken);

        if (allAnswered)
        {
            var vakkenDone = VakkenComplete(def, progress);
            if (vakkenDone)
            {
                if (isG78V3)
                {
                    var (offerPending, _) = await TryG78V3CompletionAsync(
                        code,
                        def,
                        progress,
                        answers,
                        cancellationToken);
                    if (offerPending)
                    {
                        answers = ParseAnswers(progress.AnswersJson);
                        return (
                            BuildAnswerResponse(def, progress, answers, completed: false, resultPending: false),
                            null,
                            200);
                    }

                    await _db.Entry(code).ReloadAsync(cancellationToken);
                    if (code.Progress is not null)
                    {
                        await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
                        progress = code.Progress;
                    }

                    await _db.Entry(code).Reference(c => c.Result).LoadAsync(cancellationToken);
                    completed = code.Status == PupilCodeStatus.Completed && code.Result is not null;
                    resultPending = !completed && !reviewActive;
                }
                else
                {
                    try
                    {
                        await _results.BuildAsync(code.Id, cancellationToken);
                        await _db.Entry(code).ReloadAsync(cancellationToken);
                        if (code.Progress is not null)
                        {
                            await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
                        }

                        await _db.Entry(code).Reference(c => c.Result).LoadAsync(cancellationToken);
                        completed = code.Status == PupilCodeStatus.Completed && code.Result is not null;
                        if (!completed)
                        {
                            resultPending = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Pupil result builder failed for {CodeId}", code.Id);
                        await _db.Entry(code).ReloadAsync(cancellationToken);
                        if (code.Progress is not null)
                        {
                            await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
                        }

                        resultPending = true;
                        completed = false;
                    }
                }
            }
        }
        else if (reviewActive)
        {
            var (_, finalized) = await TryG78V3CompletionAsync(code, def, progress, answers, cancellationToken);
            if (finalized)
            {
                await _db.Entry(code).ReloadAsync(cancellationToken);
                if (code.Progress is not null)
                {
                    await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
                    progress = code.Progress;
                }

                await _db.Entry(code).Reference(c => c.Result).LoadAsync(cancellationToken);
                completed = code.Status == PupilCodeStatus.Completed && code.Result is not null;
            }
        }

        answers = ParseAnswers(progress.AnswersJson);
        return (BuildAnswerResponse(def, progress, answers, completed, resultPending), null, 200);
    }

    private static PupilAnswerResponse BuildAnswerResponse(
        PupilQuestionSetDef def,
        PupilProgress progress,
        Dictionary<string, int> answers,
        bool completed,
        bool resultPending)
    {
        var total = def.Bank.AllItems.Count;
        var vakkenComplete = VakkenComplete(def, progress);
        var g78Ui = ResolveG78V3ProgressUi(def, progress, completed);
        var nextFlowStep = completed && !g78Ui.LobsterChoiceOpen && !g78Ui.FlaggedReviewMode
            ? new PupilFlowStep(PupilFlowStepKind.Done, total, null, null, null)
            : PupilFlow.Next(
                def,
                answers,
                progress.ChipsSavedAtUtc is not null,
                ParsePuzzles(progress.PuzzlesJson),
                vakkenComplete);
        var needsIsland = nextFlowStep.Kind == PupilFlowStepKind.Island;
        string? nextId = nextFlowStep.Kind == PupilFlowStepKind.Question ? nextFlowStep.ItemId : null;
        string? nextWorld = nextFlowStep.Kind == PupilFlowStepKind.Island
            ? "pauze-eiland"
            : nextFlowStep.WorldKey;
        var responseIndex = nextFlowStep.Kind == PupilFlowStepKind.Done ? total : nextFlowStep.Index;
        var useG78Step = g78Ui.LobsterChoiceOpen || g78Ui.FlaggedReviewMode;
        var nextStepToken = useG78Step
            ? g78Ui.NextStep
            : PupilFlow.ToNextStepToken(nextFlowStep.Kind);

        return new PupilAnswerResponse(
            responseIndex,
            answers.Count,
            def.PlatesShed(answers.Count),
            completed && !g78Ui.LobsterChoiceOpen && !g78Ui.FlaggedReviewMode,
            nextId,
            nextWorld,
            needsIsland,
            resultPending,
            nextStepToken,
            nextFlowStep.PuzzleKey);
    }

    private void InvalidatePupilSessionCache(ClaimsPrincipal pupil)
    {
        var codeId = pupil.FindFirst(PupilClaimTypes.PupilCodeId)?.Value;
        if (string.IsNullOrWhiteSpace(codeId) || !Guid.TryParse(codeId, out var id))
        {
            return;
        }

        _cache.Remove($"pupil-sv:{id:D}");
        _cache.Remove($"pupil-session:{id:D}");
    }

    public async Task<(PupilVakScoresResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveVakScoresAsync(
        ClaimsPrincipal pupil,
        PupilVakScoresRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var ctx = await ResolveSessionAsync(pupil, includeResult: false, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        if (Groep78ThemeRequired(schoolClass.QuestionSet, code.Progress) is { } vakThemeErr)
        {
            return (null, vakThemeErr, 409);
        }

        var def = await ResolveDefAsync(schoolClass, code, cancellationToken);
        if (def.Set != PupilQuestionSet.Groep78)
        {
            return (null, new PupilErrorDto("wrong_set", "De vakkentest hoort niet bij jouw test."), 400);
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        if (code.Status == PupilCodeStatus.Completed || code.Progress?.CompletedAtUtc is not null)
        {
            return (null, new PupilErrorDto("already_completed", "Je reis is al klaar."), 409);
        }

        if (schoolClass.TestWindow != TestWindowState.Open)
        {
            return (null, LoginErr(WindowClosedError, schoolClass.QuestionSet,
                PupilCopy.AnswersSavedWindow(schoolClass.QuestionSet)), 409);
        }

        var progress = code.Progress;
        if (progress is null)
        {
            return (null, new PupilErrorDto("not_started", "Begin eerst met de reis."), 409);
        }

        var answers = ParseAnswers(progress.AnswersJson);
        var total = def.Bank.AllItems.Count;
        var allAnswered = answers.Count >= total
                          && def.Bank.AllItems.All(i => answers.ContainsKey(i.Id));
        if (!allAnswered)
        {
            return (null, new PupilErrorDto("step_pending", "Eerst alle vragen afmaken.", "question", null), 409);
        }

        var merged = ParseVakScoreMap(progress.VakScoresJson);
        foreach (var entry in request.Scores)
        {
            if (string.IsNullOrWhiteSpace(entry.SubjectKey)
                || entry.Leuk is < 1 or > 5
                || entry.Goed is < 1 or > 5)
            {
                return (null, new PupilErrorDto("validation", "Kies voor elk vak een cijfer van 1 tot 5."), 400);
            }

            if (!PupilVakScores.AllSubjectKeys.Contains(entry.SubjectKey, StringComparer.OrdinalIgnoreCase))
            {
                return (null, new PupilErrorDto("validation", "Onbekend vak."), 400);
            }

            merged[entry.SubjectKey] = (entry.Leuk, entry.Goed);
        }

        progress.VakScoresJson = PupilVakScores.Serialize(merged);
        progress.UpdatedAtUtc = now;
        code.LastSeenAtUtc = now;

        var completed = false;
        var resultPending = false;
        await _db.SaveChangesAsync(cancellationToken);

        if (PupilVakScores.IsComplete(progress.VakScoresJson))
        {
            if (PupilG78V3FlowState.IsG78V3(def.ScoringVersion))
            {
                var (offerPending, _) = await TryG78V3CompletionAsync(
                    code,
                    def,
                    progress,
                    answers,
                    cancellationToken);
                if (offerPending)
                {
                    await _db.Entry(code).ReloadAsync(cancellationToken);
                    if (code.Progress is not null)
                    {
                        await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
                        progress = code.Progress;
                    }
                }
                else
                {
                    await _db.Entry(code).ReloadAsync(cancellationToken);
                    if (code.Progress is not null)
                    {
                        await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
                        progress = code.Progress;
                    }

                    await _db.Entry(code).Reference(c => c.Result).LoadAsync(cancellationToken);
                    completed = code.Status == PupilCodeStatus.Completed && code.Result is not null;
                    if (!completed)
                    {
                        resultPending = true;
                    }
                }
            }
            else
            {
                try
                {
                    await _results.BuildAsync(code.Id, cancellationToken);
                    await _db.Entry(code).ReloadAsync(cancellationToken);
                    await _db.Entry(code).Reference(c => c.Result).LoadAsync(cancellationToken);
                    completed = code.Status == PupilCodeStatus.Completed && code.Result is not null;
                    if (!completed)
                    {
                        resultPending = true;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Pupil result builder failed after vakken for {CodeId}", code.Id);
                    resultPending = true;
                }
            }
        }

        var vakkenDone = VakkenComplete(def, progress);
        var g78Ui = ResolveG78V3ProgressUi(def, progress, completed);
        var step = completed
            ? new PupilFlowStep(PupilFlowStepKind.Done, total, null, null, null)
            : PupilFlow.Next(def, answers, progress.ChipsSavedAtUtc is not null, ParsePuzzles(progress.PuzzlesJson), vakkenDone);
        if (g78Ui.LobsterChoiceOpen || g78Ui.FlaggedReviewMode)
        {
            step = new PupilFlowStep(
                PupilFlowStepKind.Question,
                progress.CurrentIndex,
                null,
                null,
                null);
        }

        var nextStep = g78Ui.LobsterChoiceOpen || g78Ui.FlaggedReviewMode
            ? g78Ui.NextStep
            : PupilFlow.ToNextStepToken(step.Kind);
        if (resultPending && string.Equals(nextStep, "done", StringComparison.OrdinalIgnoreCase))
        {
            nextStep = PupilFlow.ToNextStepToken(PupilFlowStepKind.Question);
        }

        return (new PupilVakScoresResponse(
            PupilVakScores.IsComplete(progress.VakScoresJson),
            completed,
            resultPending,
            nextStep), null, 200);
    }

    public async Task<(PupilChipsResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveChipsAsync(
        ClaimsPrincipal pupil,
        PupilChipsRequest request,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        if (Groep78ThemeRequired(schoolClass.QuestionSet, code.Progress) is { } chipsThemeErr)
        {
            return (null, chipsThemeErr, 409);
        }

        var now = _clock.GetUtcNow().UtcDateTime;

        if (code.Status == PupilCodeStatus.Completed || code.Progress?.CompletedAtUtc is not null)
        {
            return (null, new PupilErrorDto("already_completed", "Je reis is al klaar."), 409);
        }

        if (schoolClass.TestWindow != TestWindowState.Open)
        {
            return (null, LoginErr(WindowClosedError, schoolClass.QuestionSet,
                PupilCopy.AnswersSavedWindow(schoolClass.QuestionSet)), 409);
        }

        var (likes, dislikes, error) = ValidateChips(request);
        if (error is not null)
        {
            return (null, error, 400);
        }

        var progress = code.Progress;
        if (progress is null)
        {
            progress = new PupilProgress
            {
                PupilCodeId = code.Id,
                AnswersJson = "{}",
                CurrentIndex = 0,
                StartedAtUtc = now,
                UpdatedAtUtc = now
            };
            _db.PupilProgresses.Add(progress);
            code.Progress = progress;
        }

        progress.LikesJson = JsonSerializer.Serialize(likes);
        progress.DislikesJson = JsonSerializer.Serialize(dislikes);
        progress.ChipsSavedAtUtc = now;
        progress.UpdatedAtUtc = now;
        code.LastSeenAtUtc = now;

        var def = await ResolveDefAsync(schoolClass, code, cancellationToken);
        var nextIndex = FirstUnansweredIndex(def, progress.AnswersJson);
        progress.CurrentIndex = nextIndex;
        await _db.SaveChangesAsync(cancellationToken);

        var answers = ParseAnswers(progress.AnswersJson);
        var step = PupilFlow.Next(def, answers, islandDone: true, ParsePuzzles(progress.PuzzlesJson), VakkenComplete(def, progress));
        return (new PupilChipsResponse(
            true,
            step.Kind == PupilFlowStepKind.Done ? def.Bank.AllItems.Count : step.Index,
            step.ItemId,
            step.WorldKey,
            PupilFlow.ToNextStepToken(step.Kind),
            step.PuzzleKey), null, 200);
    }

    public async Task<(PupilPuzzleResponse? Ok, PupilErrorDto? Error, int StatusCode)> SavePuzzleAsync(
        ClaimsPrincipal pupil,
        string puzzleKey,
        PupilPuzzleRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(puzzleKey))
        {
            return (null, new PupilErrorDto("validation", "Puzzel ontbreekt."), 400);
        }

        puzzleKey = puzzleKey.Trim();
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        if (Groep78ThemeRequired(schoolClass.QuestionSet, code.Progress) is { } puzzleThemeErr)
        {
            return (null, puzzleThemeErr, 409);
        }

        var def = await ResolveDefAsync(schoolClass, code, cancellationToken);
        if (def.Set != PupilQuestionSet.Groep78
            || !def.PuzzleSlots.Any(s => string.Equals(s.PuzzleKey, puzzleKey, StringComparison.OrdinalIgnoreCase)))
        {
            return (null, new PupilErrorDto("not_found", "Deze puzzel hoort niet bij jouw test."), 404);
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        if (code.Status == PupilCodeStatus.Completed || code.Progress?.CompletedAtUtc is not null)
        {
            return (null, new PupilErrorDto("already_completed", "Je reis is al klaar."), 409);
        }

        if (schoolClass.TestWindow != TestWindowState.Open)
        {
            return (null, LoginErr(WindowClosedError, schoolClass.QuestionSet,
                PupilCopy.AnswersSavedWindow(schoolClass.QuestionSet)), 409);
        }

        var progress = code.Progress;
        if (progress is null)
        {
            return (null, new PupilErrorDto("not_started", "Begin eerst met de reis."), 409);
        }

        var answers = ParseAnswers(progress.AnswersJson);
        var islandDone = progress.ChipsSavedAtUtc is not null;
        var puzzles = ParsePuzzles(progress.PuzzlesJson);
        var step = PupilFlow.Next(def, answers, islandDone, puzzles, VakkenComplete(def, progress));
        if (step.Kind != PupilFlowStepKind.Puzzle
            || !string.Equals(step.PuzzleKey, puzzleKey, StringComparison.OrdinalIgnoreCase))
        {
            return (null, new PupilErrorDto(
                "step_pending",
                "Deze puzzel is nu niet aan de beurt.",
                PupilFlow.ToNextStepToken(step.Kind),
                step.PuzzleKey), 409);
        }

        var status = string.Equals(request.Status, "skipped", StringComparison.OrdinalIgnoreCase)
            ? PupilPuzzleStatus.Skipped
            : PupilPuzzleStatus.Done;
        puzzles[puzzleKey] = status;
        progress.PuzzlesJson = JsonSerializer.Serialize(
            puzzles.ToDictionary(kv => kv.Key, kv => (int)kv.Value, StringComparer.Ordinal));
        progress.UpdatedAtUtc = now;
        code.LastSeenAtUtc = now;
        await _db.SaveChangesAsync(cancellationToken);

        var next = PupilFlow.Next(def, answers, islandDone, puzzles, VakkenComplete(def, progress));
        return (new PupilPuzzleResponse(
            true,
            next.Kind == PupilFlowStepKind.Done ? def.Bank.AllItems.Count : next.Index,
            next.ItemId,
            next.WorldKey,
            next.Kind == PupilFlowStepKind.Island,
            PupilFlow.ToNextStepToken(next.Kind),
            next.PuzzleKey), null, 200);
    }

    public async Task<(PupilResultPageDto? Ok, PupilErrorDto? Error, int StatusCode)> GetResultAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        var def = await ResolveDefAsync(schoolClass, code, cancellationToken);
        await EnsureResultAsync(code, def, cancellationToken);
        if (code.Status != PupilCodeStatus.Completed || code.Result is null)
        {
            return (null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        var story = _story.Render(code.Result, code.Progress);
        var dream = _story.RenderDreamRoute(code.Result, code.Progress, PupilClassContext.From(schoolClass));
        var likes = ResolveChipLabels(ParseTagList(code.Progress?.LikesJson));
        var dislikes = ResolveChipLabels(ParseTagList(code.Progress?.DislikesJson));
        if (!string.IsNullOrWhiteSpace(code.Progress?.LikeOtherWord))
        {
            likes = likes.Concat([code.Progress!.LikeOtherWord!]).ToList();
        }

        if (!string.IsNullOrWhiteSpace(code.Progress?.DislikeOtherWord))
        {
            dislikes = dislikes.Concat([code.Progress!.DislikeOtherWord!]).ToList();
        }

        var schoolName = await _db.Schools.AsNoTracking()
            .Where(s => s.Id == schoolClass.SchoolId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? "";

        IReadOnlyList<PupilG78JobSuggestionDto>? jobSuggestions = null;
        if (def.Set == PupilQuestionSet.Groep78 && code.Result is not null)
        {
            jobSuggestions = PupilG78JobSuggestions.Build(code.Result, code.Progress);
        }

        var flags = await _features.GetAsync(cancellationToken);
        var resultRow = code.Result!;
        var templateKeys = PupilStoryTemplates.TryParse(resultRow.StoryKeysJson)
                         ?? PupilStoryTemplates.SelectKeys(resultRow, likes);
        var g78Scoring = def.Set == PupilQuestionSet.Groep78
            ? PupilG78ScoringSnapshot.From(resultRow, code.Progress)
            : null;
        var partial = new PupilResultPageDto(
            ClassLabel: schoolClass.Name,
            CodeDisplay: pupil.FindFirst(PupilClaimTypes.CodeDisplay)?.Value ?? "",
            SchoolName: schoolName,
            Story: story,
            Likes: likes,
            Dislikes: dislikes,
            DreamJob: dream,
            DreamJobKey: code.Result?.DreamJobKey ?? code.Progress?.DreamJobKey,
            TotalItems: def.Bank.AllItems.Count,
            QuestionSet: def.Set,
            JobSuggestions: jobSuggestions,
            G78Scoring: g78Scoring);
        var jobChips = await PupilJobExploreDayLinks.BuildChipsAsync(
            partial,
            templateKeys.JobIdeaKeys,
            _occupationDays,
            flags.OccupationDayInLifeEnabled,
            cancellationToken);
        return (partial with { JobExploreChips = jobChips }, null, 200);
    }

    public async Task<(PupilDreamJobResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveDreamJobAsync(
        ClaimsPrincipal pupil,
        string? key,
        string? displayTitle,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        if (code.Status != PupilCodeStatus.Completed || code.Result is null || code.Progress is null)
        {
            return (null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        if (string.IsNullOrWhiteSpace(key))
        {
            return (null, new PupilErrorDto("invalid_key", "Kies een beroep uit de lijst."), 400);
        }

        var trimmed = key.Trim();
        if (!PupilDreamJobFit.IsKnownJobKey(trimmed))
        {
            return (null, new PupilErrorDto("invalid_key", "Onbekend beroep."), 400);
        }

        var storeKey = string.Equals(trimmed, PupilDreamJobFit.UndecidedKey, StringComparison.OrdinalIgnoreCase)
            ? PupilDreamJobFit.UndecidedKey
            : DreamJobCatalog.All.First(j =>
                string.Equals(j.Key, trimmed, StringComparison.OrdinalIgnoreCase)).Key;

        code.Progress.DreamJobKey = storeKey;
        code.Progress.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        code.Result.DreamJobKey = storeKey;
        var display = string.IsNullOrWhiteSpace(displayTitle) ? null : displayTitle.Trim();
        if (display is { Length: > 96 })
        {
            display = display[..96];
        }

        code.Progress.DreamJobDisplayTitle = display;
        code.Result.DreamJobDisplayTitle = display;

        var fit = PupilDreamJobFit.Evaluate(code.Result, code.Progress, storeKey);
        code.Result.FitSnapshotJson = fit is null ? null : PupilDreamJobFit.SerializeSnapshot(fit.Snapshot);
        await _db.SaveChangesAsync(cancellationToken);

        var dream = _story.RenderDreamRoute(code.Result, code.Progress, PupilClassContext.From(ctx.Class!));
        return (new PupilDreamJobResponse(storeKey, dream), null, 200);
    }

    public async Task<(PupilVoPassportDto? Ok, PupilErrorDto? Error, int StatusCode)> GetVoPassportAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var enabled = await VoPassportExtrasEnabledAsync(ctx.Class!, cancellationToken);
        if (!enabled)
        {
            return (new PupilVoPassportDto(false, [], null, [], null, null, []), null, 200);
        }

        return (MapVoPassportDto(ctx.Code!.Progress, enabled: true), null, 200);
    }

    public async Task<(PupilVoPassportDto? Ok, PupilErrorDto? Error, int StatusCode)> SaveVoPassportAsync(
        ClaimsPrincipal pupil,
        PupilVoPassportSaveRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var enabled = await VoPassportExtrasEnabledAsync(ctx.Class!, cancellationToken);
        if (!enabled)
        {
            return (null, new PupilErrorDto("disabled", "Deze stap is niet beschikbaar."), 404);
        }

        var code = ctx.Code!;
        if (code.Status != PupilCodeStatus.Completed || code.Progress is null)
        {
            return (null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        var progress = code.Progress;
        var fav = (request.FavoriteSubjects ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).Take(6).ToList();
        var side = (request.SideJobAvailability ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).Take(6).ToList();
        var learn = (request.LearningGoals ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).Take(5).ToList();
        var own = string.IsNullOrWhiteSpace(request.OwnWords) ? null : request.OwnWords.Trim()[..Math.Min(500, request.OwnWords.Trim().Length)];

        progress.VoFavoriteSubjectsJson = fav.Count > 0 ? JsonSerializer.Serialize(fav) : null;
        progress.VoProfileKey = string.IsNullOrWhiteSpace(request.ProfileKey) ? null : request.ProfileKey.Trim();
        progress.VoSideJobAvailabilityJson = side.Count > 0 ? JsonSerializer.Serialize(side) : null;
        progress.VoTravelModeKey = string.IsNullOrWhiteSpace(request.TravelModeKey) ? null : request.TravelModeKey.Trim();
        progress.VoOwnWords = own;
        progress.VoLearningGoalsJson = learn.Count > 0 ? JsonSerializer.Serialize(learn) : null;
        progress.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        await _db.SaveChangesAsync(cancellationToken);

        return (MapVoPassportDto(progress, enabled: true), null, 200);
    }

    private async Task<bool> VoPassportExtrasEnabledAsync(SchoolClass schoolClass, CancellationToken cancellationToken)
    {
        if (schoolClass.QuestionSet != PupilQuestionSet.Vo)
        {
            return false;
        }

        var features = await _features.GetAsync(cancellationToken);
        return features.PupilPassportV2Enabled;
    }

    private static PupilVoPassportDto MapVoPassportDto(PupilProgress? progress, bool enabled)
        => new(
            enabled,
            ParseTagList(progress?.VoFavoriteSubjectsJson),
            progress?.VoProfileKey,
            ParseTagList(progress?.VoSideJobAvailabilityJson),
            progress?.VoTravelModeKey,
            progress?.VoOwnWords,
            ParseTagList(progress?.VoLearningGoalsJson));

    public async Task<(byte[]? Bytes, string? FileName, PupilErrorDto? Error, int StatusCode)> BuildPdfAsync(
        ClaimsPrincipal pupil,
        string? displayNameOnPdf = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        var schoolName = await _db.Schools.AsNoTracking()
            .Where(s => s.Id == schoolClass.SchoolId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? "";
        var display = pupil.FindFirst(PupilClaimTypes.CodeDisplay)?.Value ?? "";
        displayNameOnPdf = SanitizeDisplayName(displayNameOnPdf);

        if (schoolClass.QuestionSet == PupilQuestionSet.MboHbo)
        {
            var mhboState = PupilMboHboProgressState.Parse(code.Progress?.MboHboProgressJson);
            if (!mhboState.AllBlocksComplete())
            {
                return (null, null, new PupilErrorDto("not_completed", "Je paspoort komt vrij als alle 5 testen af zijn."), 409);
            }

            await _mboResults.BuildAsync(code.Id, cancellationToken);

            var mhboBytes = Passport.PupilMboHboPassportPdfRenderer.Render(
                code, schoolClass, schoolName, display, displayNameOnPdf);
            var mhboName = $"lobsy-mbo-hbo-paspoort-{SanitizeFilePart(schoolClass.Name)}.pdf";
            return (mhboBytes, mhboName, null, 200);
        }

        if (code.Status != PupilCodeStatus.Completed || code.Result is null)
        {
            return (null, null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        var features = await _features.GetAsync(cancellationToken);
        byte[] bytes;
        if (features.PupilPassportV2Enabled)
        {
            var passportModel = _passportModelBuilder.Build(
                code, schoolClass, schoolName, display, displayNameOnPdf, language ?? "nl");
            bytes = _passportV2.Render(passportModel);
        }
        else
        {
            var model = BuildPdfModel(code, schoolClass, schoolName, display);
            bytes = _pdf.Render(model);
        }

        var fileName = features.PupilPassportV2Enabled
            ? $"lobsy-dna-paspoort-{SanitizeFilePart(schoolClass.Name)}.pdf"
            : $"lobsy-ontdekkingsreis-{SanitizeFilePart(schoolClass.Name)}.pdf";
        return (bytes, fileName, null, 200);
    }

    public async Task<(PupilG78PassportWebDto? Ok, PupilErrorDto? Error, int StatusCode)> GetG78PassportWebAsync(
        ClaimsPrincipal pupil,
        string? displayNameOnPdf = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        var features = await _features.GetAsync(cancellationToken);
        if (!features.PupilPassportV2Enabled
            || schoolClass.QuestionSet != PupilQuestionSet.Groep78)
        {
            return (new PupilG78PassportWebDto(Enabled: false), null, 200);
        }

        if (code.Status != PupilCodeStatus.Completed || code.Result is null)
        {
            return (null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        var schoolName = await _db.Schools.AsNoTracking()
            .Where(s => s.Id == schoolClass.SchoolId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? "";
        var display = pupil.FindFirst(PupilClaimTypes.CodeDisplay)?.Value ?? "";
        displayNameOnPdf = SanitizeDisplayName(displayNameOnPdf);
        var passportModel = _passportModelBuilder.Build(
            code, schoolClass, schoolName, display, displayNameOnPdf, language ?? "nl");
        var dto = PupilPassportWebMapper.ToGroep78Web(passportModel, enabled: true);
        var dayEnabled = (await _features.GetAsync(cancellationToken)).OccupationDayInLifeEnabled;
        dto = await PupilPassportDayLinkEnricher.WithDayLinksAsync(
            dto,
            passportModel.TopJobKeys,
            _occupationDays,
            dayEnabled,
            cancellationToken);
        dto = PupilPassportWebMapper.WithoutStaffMatchPercents(dto);
        return (dto, null, 200);
    }

    private static string? SanitizeDisplayName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var trimmed = name.Trim();
        if (trimmed.Length > 48)
        {
            trimmed = trimmed[..48];
        }

        return trimmed;
    }

    private PupilReportPdfModel BuildPdfModel(
        PupilCode code,
        SchoolClass schoolClass,
        string schoolName,
        string displayCode)
    {
        var result = code.Result!;
        var classContext = PupilClassContext.From(schoolClass);
        var story = _story.Render(result, code.Progress);
        var dream = _story.RenderDreamRoute(result, code.Progress, classContext);
        var likes = ResolveChipLabels(ParseTagList(code.Progress?.LikesJson));
        var dislikes = ResolveChipLabels(ParseTagList(code.Progress?.DislikesJson));
        if (!string.IsNullOrWhiteSpace(code.Progress?.LikeOtherWord))
        {
            likes = likes.Concat([code.Progress!.LikeOtherWord!]).ToList();
        }

        if (!string.IsNullOrWhiteSpace(code.Progress?.DislikeOtherWord))
        {
            dislikes = dislikes.Concat([code.Progress!.DislikeOtherWord!]).ToList();
        }

        var date = DateOnly.FromDateTime(result.CompletedAtUtc == default
            ? _clock.GetUtcNow().UtcDateTime
            : result.CompletedAtUtc);

        return new PupilReportPdfModel(
            SchoolName: schoolName,
            ClassName: schoolClass.Name,
            DisplayCode: displayCode,
            Date: date,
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
    }

    private static List<string> ResolveChipLabels(IReadOnlyList<string> keys)
        => keys.Select(ChipDutch).ToList();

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

    private static string SanitizeFilePart(string name)
    {
        var cleaned = new string(name.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray());
        return string.IsNullOrWhiteSpace(cleaned) ? "klas" : cleaned.ToLowerInvariant();
    }

    private static (List<string> Likes, List<string> Dislikes, PupilErrorDto? Error) ValidateChips(PupilChipsRequest request)
    {
        var allowedLike = PupilInterestChipCatalog.LikeChips.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        var allowedDislike = PupilInterestChipCatalog.DislikeChips.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);

        var likes = (request.Likes ?? [])
            .Where(k => !string.IsNullOrWhiteSpace(k) && allowedLike.Contains(k.Trim()))
            .Select(k => k.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var dislikes = (request.Dislikes ?? [])
            .Where(k => !string.IsNullOrWhiteSpace(k) && allowedDislike.Contains(k.Trim()))
            .Select(k => k.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        // Exclusivity: a chip can't be in both groups.
        var overlap = likes.Intersect(dislikes, StringComparer.Ordinal).ToList();
        if (overlap.Count > 0)
        {
            foreach (var key in overlap)
            {
                dislikes.Remove(key);
            }
        }

        // Pauze-eiland: vrije-tekst LikeOther/DislikeOther niet meer via chips-endpoint (kolommen blijven voor bestaande data).
        return (likes, dislikes, null);
    }

    public async Task<(bool Ok, PupilErrorDto? Error, int StatusCode)> ClearLoginPauseAsync(
        ClaimsPrincipal staff,
        Guid classId,
        CancellationToken cancellationToken = default)
    {
        var canTeach = await _scope.CanTeachClassAsync(staff, classId, cancellationToken);
        var canManage = await _scope.CanManageClassAsync(staff, classId, cancellationToken);
        if (!canTeach && !canManage)
        {
            return (false, new PupilErrorDto("not_found", "Klas niet gevonden."), 404);
        }

        var schoolClass = await _db.SchoolClasses.FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return (false, new PupilErrorDto("not_found", "Klas niet gevonden."), 404);
        }

        schoolClass.LoginPausedUntilUtc = null;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null, 200);
    }

    private async Task MaybePauseClassAsync(Guid classId, CancellationToken cancellationToken)
    {
        var count = _protection.RecordClassHourFailure(classId);
        if (count < PupilLoginProtection.ClassHourFailLimit)
        {
            return;
        }

        var schoolClass = await _db.SchoolClasses.FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return;
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        schoolClass.LoginPausedUntilUtc = now.Add(PupilLoginProtection.ClassPauseDuration);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogWarning(
            "Pupil login paused for class {ClassId} ({ClassName}) until {UntilUtc} after {Count} failures/hour.",
            classId, schoolClass.Name, schoolClass.LoginPausedUntilUtc, count);
    }

    private async Task<(PupilCode? Code, SchoolClass? Class, PupilErrorDto? Error, int StatusCode)> ResolveSessionAsync(
        ClaimsPrincipal pupil,
        bool includeResult = true,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(pupil.FindFirst(PupilClaimTypes.PupilCodeId)?.Value, out var codeId)
            || !int.TryParse(pupil.FindFirst(PupilClaimTypes.SessionVersion)?.Value, out var claimVersion))
        {
            return (null, null, new PupilErrorDto(SessionInvalidError, "Sessie ongeldig."), 401);
        }

        IQueryable<PupilCode> query = _db.PupilCodes
            .AsSplitQuery()
            .Include(c => c.Progress)
            .Include(c => c.SchoolClass)!.ThenInclude(sc => sc!.School);
        if (includeResult)
        {
            query = query.Include(c => c.Result);
        }

        var code = await query.FirstOrDefaultAsync(c => c.Id == codeId, cancellationToken);

        if (code?.SchoolClass?.School is null)
        {
            return (null, null, new PupilErrorDto(SessionInvalidError, "Sessie ongeldig."), 401);
        }

        if (!code.SchoolClass.School.IsActive)
        {
            return (null, null, new PupilErrorDto(SchoolInactiveError, "School is niet actief."), 401);
        }

        if (code.SessionVersion != claimVersion)
        {
            return (null, null, new PupilErrorDto(SessionInvalidError, "Sessie beëindigd."), 401);
        }

        return (code, code.SchoolClass, null, 200);
    }

    /// <summary>
    /// Self-heal: when every item of this class's test is answered (or status is already Completed) but
    /// <see cref="PupilResult"/> is missing, retry <see cref="IPupilResultBuilder.BuildAsync"/> once.
    /// </summary>
    private async Task<bool> EnsureResultAsync(
        PupilCode code,
        PupilQuestionSetDef def,
        CancellationToken cancellationToken)
    {
        if (def.Set == PupilQuestionSet.MboHbo)
        {
            return code.Result is not null;
        }

        if (code.Result is not null)
        {
            return true;
        }

        var answers = ParseAnswers(code.Progress?.AnswersJson);
        var total = def.Bank.AllItems.Count;
        var allAnswered = answers.Count >= total
                          && def.Bank.AllItems.All(i => answers.ContainsKey(i.Id));
        if (!allAnswered && code.Status != PupilCodeStatus.Completed)
        {
            return false;
        }

        if (def.Set == PupilQuestionSet.Groep78 && !VakkenComplete(def, code.Progress))
        {
            return false;
        }

        try
        {
            await _results.BuildAsync(code.Id, cancellationToken);
            await _db.Entry(code).ReloadAsync(cancellationToken);
            if (code.Progress is not null)
            {
                await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
            }

            await _db.Entry(code).Reference(c => c.Result).LoadAsync(cancellationToken);
            return code.Result is not null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Pupil result builder failed for {CodeId}", code.Id);
            try
            {
                await _db.Entry(code).ReloadAsync(cancellationToken);
                if (code.Progress is not null)
                {
                    await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
                }
            }
            catch
            {
                // Best-effort restore; the warning above already captured the builder failure.
            }

            return false;
        }
    }

    private static (PupilLoginResponse? Ok, PupilErrorDto? Error, int StatusCode) GenericFail(
        PupilQuestionSet set)
        => (null, LoginErr(GenericCodeError, set, PupilCopy.LoginInvalid(set)), 400);

    private static PupilErrorDto? Groep78ThemeRequired(PupilQuestionSet set, PupilProgress? progress)
        => PupilGroep78EntryPaths.RequiresThemeChoice(set, progress)
            ? new PupilErrorDto("theme_required", "Kies eerst jouw wereld.")
            : null;

    private static PupilErrorDto LoginErr(string code, PupilQuestionSet set, string message)
        => new(code, message, QuestionSet: set);

    private async Task<PupilQuestionSet> ResolveQuestionSetAsync(
        Guid classId,
        CancellationToken cancellationToken)
    {
        var set = await _db.SchoolClasses.AsNoTracking()
            .Where(c => c.Id == classId)
            .Select(c => (PupilQuestionSet?)c.QuestionSet)
            .FirstOrDefaultAsync(cancellationToken);
        return set ?? PupilQuestionSet.Groep78;
    }

    private static Dictionary<string, PupilPuzzleStatus> ParsePuzzles(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, PupilPuzzleStatus>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            var raw = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
            if (raw is null)
            {
                return new Dictionary<string, PupilPuzzleStatus>(StringComparer.OrdinalIgnoreCase);
            }

            var map = new Dictionary<string, PupilPuzzleStatus>(StringComparer.OrdinalIgnoreCase);
            foreach (var (key, value) in raw)
            {
                if (Enum.IsDefined(typeof(PupilPuzzleStatus), value))
                {
                    map[key] = (PupilPuzzleStatus)value;
                }
            }

            return map;
        }
        catch (JsonException)
        {
            return new Dictionary<string, PupilPuzzleStatus>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static Dictionary<string, int> ParseAnswers(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json)
                   ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static IReadOnlyList<string> ParseTagList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static int FirstUnansweredIndex(PupilQuestionSetDef def, string answersJson)
        => PupilFlow.FirstUnansweredIndex(def, ParseAnswers(answersJson));

    private static bool VakkenComplete(PupilQuestionSetDef def, PupilProgress? progress)
        => def.Set != PupilQuestionSet.Groep78
           || PupilVakScores.IsComplete(progress?.VakScoresJson);

    private static Dictionary<string, (int Leuk, int Goed)> ParseVakScoreMap(string? json)
    {
        var map = new Dictionary<string, (int Leuk, int Goed)>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in PupilVakScores.Parse(json))
        {
            map[entry.SubjectKey] = (entry.Leuk, entry.Goed);
        }

        return map;
    }

    private async Task<PupilQuestionSetDef> ResolveDefAsync(
        SchoolClass schoolClass,
        PupilCode code,
        CancellationToken cancellationToken)
    {
        if (schoolClass.QuestionSet != PupilQuestionSet.Groep78)
        {
            return _registry.ForClass(schoolClass);
        }

        var enabled = await _g78Contrast.IsEnabledAsync(cancellationToken);
        var version = PupilG78SessionVersions.Resolve(code, enabled);
        if (code.Progress is not null)
        {
            PupilG78SessionVersions.PinIfEmpty(code.Progress, version);
        }

        return _registry.ForClass(schoolClass, version);
    }

    private static string FormatLevel(SchoolLevel level) => level switch
    {
        SchoolLevel.VmboB => "vmbo-b",
        SchoolLevel.VmboK => "vmbo-k",
        SchoolLevel.VmboGt => "vmbo-gt",
        SchoolLevel.Mavo => "mavo",
        SchoolLevel.Havo => "havo",
        SchoolLevel.Vwo => "vwo",
        SchoolLevel.Mix => "mix",
        SchoolLevel.Groep78 => "groep",
        _ => "anders"
    };
}
