using Jobsy.Core.Entities;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;

namespace Jobsy.Tests.Stubs;

internal sealed class StubMatchSnapshots : ICandidateMatchSnapshotService
{
    public Task<(IReadOnlyList<CandidateMatchedVacancyDto> Matches, string InsightsStatus)> GetAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
        => Task.FromResult<(IReadOnlyList<CandidateMatchedVacancyDto>, string)>(([], "Ready"));

    public Task SaveComputedAsync(
        Guid userId,
        IReadOnlyList<CandidateMatchedVacancyDto> matches,
        string inputFingerprint,
        CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task<string> ComputeInputFingerprintAsync(Guid userId, CancellationToken cancellationToken = default)
        => Task.FromResult("stub");

    public Task<IReadOnlyList<CandidateMatchedVacancyDto>> ComputeLiveAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<CandidateMatchedVacancyDto>>([]);

    public void InvalidateContextCache(Guid userId)
    {
    }

    public Task MarkInputsStaleAsync(Guid userId, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}

internal sealed class StubQueue : ICandidateInsightsQueue
{
    public bool TryEnqueue(Guid userId) => true;

    public ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken)
        => ValueTask.FromResult(Guid.Empty);

    public void MarkCompleted(Guid userId)
    {
    }
}

internal sealed class StubCommercial : IFlexCommercialService
{
    public Task<FlexCommercialSettingsDto> GetAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(new FlexCommercialSettingsDto(
            0,
            "test",
            FlexCommercialSettings.DefaultDeepAnalysisPriceEuro,
            FlexCommercialSettings.DefaultDeepAnalysisPriceEuro,
            FlexCommercialSettings.DefaultDeepAnalysisPriceEuro,
            FlexCommercialSettings.DefaultDeepAnalysisPriceEuro,
            0,
            0,
            FlexCommercialSettings.DefaultAcceptCandidatePilotCostTokens,
            null,
            FlexCommercialSettings.DefaultAcceptCandidateStandardCostTokens,
            true,
            DateTime.UtcNow));

    public Task<FlexCommercialSettingsDto> UpdateAsync(
        FlexCommercialSettingsUpdate update,
        CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public Task<bool> HasActiveAgencySubscriptionAsync(Guid companyId, CancellationToken cancellationToken = default)
        => Task.FromResult(false);

    public Task<AgencySubscriptionDto?> GetAgencySubscriptionAsync(
        Guid companyId,
        CancellationToken cancellationToken = default)
        => Task.FromResult<AgencySubscriptionDto?>(null);

    public Task<AgencySubscriptionDto> ActivateAgencySubscriptionAsync(
        Guid companyId,
        DateTime? startsAtUtc = null,
        string? note = null,
        CancellationToken cancellationToken = default)
        => throw new NotSupportedException();
}
