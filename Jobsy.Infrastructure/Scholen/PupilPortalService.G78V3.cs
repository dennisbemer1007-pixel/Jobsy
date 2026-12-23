using System.Security.Claims;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Scholen;

public sealed partial class PupilPortalService
{
    public async Task<(PupilProgressStateDto? Ok, PupilErrorDto? Error, int StatusCode)> RespondG78V3ReviewOfferAsync(
        ClaimsPrincipal pupil,
        bool accept,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, includeResult: false, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        var def = await ResolveDefAsync(schoolClass, code, cancellationToken);
        if (!PupilG78V3FlowState.IsG78V3(def.ScoringVersion))
        {
            return (null, new PupilErrorDto("wrong_set", "Deze keuze hoort niet bij jouw test."), 400);
        }

        var progress = code.Progress;
        if (progress is null)
        {
            return (null, new PupilErrorDto("not_ready", "Je bent nog niet klaar met de vragenlijst."), 409);
        }

        var flow = PupilG78V3FlowState.Parse(progress.G78V3FlowJson);
        if (!flow.PendingOffer)
        {
            return (null, new PupilErrorDto("not_pending", "Deze stap is al afgehandeld."), 409);
        }

        if (accept)
        {
            if (flow.FlaggedGlobalIndices.Count == 0)
            {
                flow = PupilG78V3SessionFlow.DeclineReview(flow);
            }
            else
            {
                flow = PupilG78V3SessionFlow.AcceptReview(flow);
            }
        }
        else
        {
            flow = PupilG78V3SessionFlow.DeclineReview(flow);
        }

        progress.G78V3FlowJson = PupilG78V3FlowState.Serialize(flow);
        progress.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        await _db.SaveChangesAsync(cancellationToken);

        if (!accept || flow.ReviewSkipped)
        {
            _ = await TryFinalizeG78V3Async(code, cancellationToken);
            await _db.Entry(code).ReloadAsync(cancellationToken);
            if (code.Progress is not null)
            {
                await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
            }
        }

        return await GetProgressAsync(pupil, cancellationToken);
    }

    private async Task<bool> TryFinalizeG78V3Async(
        PupilCode code,
        CancellationToken cancellationToken)
    {
        try
        {
            await _results.BuildAsync(code.Id, cancellationToken);
            await _db.Entry(code).Reference(c => c.Result).LoadAsync(cancellationToken);
            if (code.Result is not null)
            {
                await ClearG78V3ResultBuildFailedAsync(code, cancellationToken);
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Pupil groep 7/8 result builder failed for {CodeId} session {SessionVersion}",
                code.Id,
                code.SessionVersion);
            await MarkG78V3ResultBuildFailedAsync(code, cancellationToken);
        }

        return false;
    }

    private async Task MarkG78V3ResultBuildFailedAsync(PupilCode code, CancellationToken cancellationToken)
    {
        if (code.Progress is null)
        {
            return;
        }

        var flow = PupilG78V3FlowState.Parse(code.Progress.G78V3FlowJson);
        if (flow.ResultBuildFailed)
        {
            return;
        }

        flow = flow with { ResultBuildFailed = true };
        code.Progress.G78V3FlowJson = PupilG78V3FlowState.Serialize(flow);
        code.Progress.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task ClearG78V3ResultBuildFailedAsync(PupilCode code, CancellationToken cancellationToken)
    {
        if (code.Progress is null)
        {
            return;
        }

        var flow = PupilG78V3FlowState.Parse(code.Progress.G78V3FlowJson);
        if (!flow.ResultBuildFailed)
        {
            return;
        }

        flow = flow with { ResultBuildFailed = false };
        code.Progress.G78V3FlowJson = PupilG78V3FlowState.Serialize(flow);
        await _db.SaveChangesAsync(cancellationToken);
    }

    internal static bool IsG78V3ResultBuildFailed(PupilProgress? progress)
        => PupilG78V3FlowState.Parse(progress?.G78V3FlowJson).ResultBuildFailed;

    private async Task<(bool OfferPending, bool Finalized)> TryG78V3CompletionAsync(
        PupilCode code,
        PupilQuestionSetDef def,
        PupilProgress progress,
        Dictionary<string, int> answers,
        CancellationToken cancellationToken)
    {
        if (!PupilG78V3FlowState.TracksSession(def.ScoringVersion))
        {
            return (false, false);
        }

        var flow = PupilG78V3FlowState.Parse(progress.G78V3FlowJson);
        if (flow.PendingOffer)
        {
            return (true, false);
        }

        var flags = PupilG78V3SessionFlow.ComputeFlags(def, answers, progress.AnswerMetaJson, flow);
        if (PupilG78V3SessionFlow.ShouldOfferReview(flags, flow) && def.Bank is PupilQuestionBankG78V3 bank)
        {
            var offered = PupilG78V3SessionFlow.StartPendingOffer(flow, bank, flags, answers, progress.AnswerMetaJson);
            if (offered.FlaggedGlobalIndices.Count > 0)
            {
                flow = offered;
                progress.G78V3FlowJson = PupilG78V3FlowState.Serialize(flow);
                await _db.SaveChangesAsync(cancellationToken);
                return (true, false);
            }
        }

        if (flow.ReviewActive && PupilG78V3SessionFlow.ReviewPassComplete(flow))
        {
            flow = flow with { ReviewDone = true, ReviewActive = false };
            progress.G78V3FlowJson = PupilG78V3FlowState.Serialize(flow);
            await _db.SaveChangesAsync(cancellationToken);
            var built = await TryFinalizeG78V3Async(code, cancellationToken);
            await _db.Entry(code).ReloadAsync(cancellationToken);
            return (false, built);
        }

        if (!flow.ReviewActive)
        {
            var built = await TryFinalizeG78V3Async(code, cancellationToken);
            await _db.Entry(code).ReloadAsync(cancellationToken);
            return (false, built);
        }

        return (false, false);
    }

    private static (bool LobsterChoiceOpen, bool FlaggedReviewMode, IReadOnlyList<int> Flagged, string NextStep) ResolveG78V3ProgressUi(
        PupilQuestionSetDef def,
        PupilProgress? progress,
        bool completed)
    {
        if (!PupilG78V3FlowState.TracksSession(def.ScoringVersion) || progress is null)
        {
            return (false, false, [], PupilFlow.ToNextStepToken(PupilFlowStepKind.Question));
        }

        var flow = PupilG78V3FlowState.Parse(progress.G78V3FlowJson);
        if (flow.PendingOffer)
        {
            return (true, false, flow.FlaggedGlobalIndices, PupilG78V3SessionFlow.NextStepOffer);
        }

        if (flow.ReviewActive)
        {
            return (false, true, flow.FlaggedGlobalIndices, PupilG78V3SessionFlow.NextStepReview);
        }

        if (completed)
        {
            return (false, false, [], PupilFlow.ToNextStepToken(PupilFlowStepKind.Done));
        }

        return (false, false, [], PupilFlow.ToNextStepToken(PupilFlowStepKind.Question));
    }
}
