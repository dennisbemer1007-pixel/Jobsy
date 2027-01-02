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

public sealed partial class PupilPortalService
{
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
        var resultBuildFailed = PupilG78V3FlowState.TracksSession(def.ScoringVersion)
                                && IsG78V3ResultBuildFailed(code.Progress);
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
        PupilQuestionItem? item = null;
        if (g78Ui.FlaggedReviewMode && g78Ui.Flagged.Count > 0 && code.Progress is not null)
        {
            var reviewFlow = PupilG78V3FlowState.Parse(code.Progress.G78V3FlowJson);
            var reviewAt = PupilG78V3SessionFlow.FirstUnvisitedFlaggedIndex(reviewFlow) ?? g78Ui.Flagged[0];
            currentIndex = reviewAt;
            item = def.Bank.GetByGlobalIndex(reviewAt);
        }
        else if (step.Kind == PupilFlowStepKind.Question)
        {
            item = def.Bank.GetByGlobalIndex(step.Index);
        }
        var plates = def.PlatesShed(answered);
        var likes = PupilInterestChipCatalog.NormalizeChipKeys(ParseTagList(code.Progress?.LikesJson));
        var dislikes = PupilInterestChipCatalog.NormalizeChipKeys(ParseTagList(code.Progress?.DislikesJson));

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
            g78Ui.Flagged,
            resultBuildFailed), null, 200);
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
}
