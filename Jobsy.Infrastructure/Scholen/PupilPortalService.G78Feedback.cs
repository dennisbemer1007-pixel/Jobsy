using System.Security.Claims;
using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Infrastructure.Scholen;

public sealed partial class PupilPortalService
{
    public async Task<(PupilG78FeedbackFormDto? Ok, PupilErrorDto? Error, int StatusCode)> GetG78FeedbackFormAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var def = await ResolveDefAsync(ctx.Class!, ctx.Code!, cancellationToken);
        return await _g78Feedback.GetFormAsync(ctx.Code!, ctx.Class!, def, cancellationToken);
    }

    public Task<(PupilG78FeedbackSubmitResponse? Ok, PupilErrorDto? Error, int StatusCode)> SubmitG78FeedbackAsync(
        ClaimsPrincipal pupil,
        PupilG78FeedbackSubmitRequest request,
        bool explicitSkip,
        CancellationToken cancellationToken = default)
        => SubmitG78FeedbackCoreAsync(pupil, request, explicitSkip, cancellationToken);

    private async Task<(PupilG78FeedbackSubmitResponse? Ok, PupilErrorDto? Error, int StatusCode)> SubmitG78FeedbackCoreAsync(
        ClaimsPrincipal pupil,
        PupilG78FeedbackSubmitRequest request,
        bool explicitSkip,
        CancellationToken cancellationToken)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var def = await ResolveDefAsync(ctx.Class!, ctx.Code!, cancellationToken);
        return await _g78Feedback.SubmitOrSkipAsync(ctx.Code!, ctx.Class!, def, request, explicitSkip, cancellationToken);
    }
}
