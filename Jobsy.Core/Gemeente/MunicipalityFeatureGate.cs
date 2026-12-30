using Jobsy.Core.Features;
using Jobsy.Core.Interfaces;

namespace Jobsy.Core.Gemeente;

public static class MunicipalityFeatureGate
{
    public static async Task<bool> IsEnabledAsync(
        IPlatformFeatureService features,
        CancellationToken cancellationToken = default)
    {
        var snap = await features.GetAsync(cancellationToken);
        return snap.MunicipalitiesEnabled;
    }

    public static async Task<bool> IsEnabledAsync(
        IFeatureFlags features,
        CancellationToken cancellationToken = default)
    {
        var snap = await features.GetAsync(cancellationToken);
        return snap.IsEnabled(PlatformFeature.Municipalities);
    }
}
