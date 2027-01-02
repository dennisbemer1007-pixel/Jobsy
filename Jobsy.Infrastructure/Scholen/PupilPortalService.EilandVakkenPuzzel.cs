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
            if (PupilG78V3FlowState.TracksSession(def.ScoringVersion))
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

        var groep78Island = schoolClass.QuestionSet == PupilQuestionSet.Groep78;
        var (likes, dislikes, error) = ValidateChips(request, groep78Island);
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
}
