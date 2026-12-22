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
        var tracksSession = PupilG78V3FlowState.TracksSession(def.ScoringVersion);
        var reviewActive = tracksSession && earlyFlow.ReviewActive;

        if ((code.Status == PupilCodeStatus.Completed || code.Progress?.CompletedAtUtc is not null) && !reviewActive)
        {
            return (null, new PupilErrorDto("already_completed", "Je reis is al klaar."), 409);
        }

        if (tracksSession && earlyFlow.PendingOffer)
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

        if (tracksSession)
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
                if (tracksSession)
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
}
