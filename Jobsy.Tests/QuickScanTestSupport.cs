using Jobsy.Core.Features;
using Jobsy.Infrastructure.Services;

namespace Jobsy.Tests;

internal static class QuickScanTestSupport
{
    internal static readonly IFeatureFlags FeatureFlagsOff = new FixedFeatureFlags(false);
    internal static readonly IFeatureFlags FeatureFlagsOn = new FixedFeatureFlags(true);

    private sealed class FixedFeatureFlags(bool enabled) : IFeatureFlags
    {
        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(FeatureFlagSnapshot.Defaults);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(enabled);

        public void Invalidate()
        {
        }
    }
}
