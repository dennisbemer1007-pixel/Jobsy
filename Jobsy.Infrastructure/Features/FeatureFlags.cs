using Jobsy.Core.Features;
using Jobsy.Core.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Features;

/// <summary>
/// Cached platform feature flags backed by <see cref="IPlatformFeatureService"/>.
/// Registered as singleton; resolves the scoped feature service via <see cref="IServiceScopeFactory"/>.
/// </summary>
public sealed class FeatureFlags : IFeatureFlags
{
    public const string CacheKey = "jobsy.feature-flags";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(30);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<FeatureFlags> _logger;

    public FeatureFlags(
        IServiceScopeFactory scopeFactory,
        IMemoryCache cache,
        ILogger<FeatureFlags> logger)
    {
        _scopeFactory = scopeFactory;
        _cache = cache;
        _logger = logger;
    }

    public async ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CacheKey, out FeatureFlagSnapshot? cached) && cached is not null)
        {
            return cached;
        }

        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var features = scope.ServiceProvider.GetRequiredService<IPlatformFeatureService>();
            var snap = await features.GetAsync(cancellationToken);
            var flags = new FeatureFlagSnapshot(
                snap.EmployersEnabled,
                snap.CandidatePassportEnabled,
                snap.PassportPartnersEnabled,
                snap.PassportPdfV2Enabled,
                snap.PupilPassportV2Enabled,
                snap.StudentPassportEnabled,
                snap.PhoneVerificationEnabled,
                snap.SchoolsEnabled,
                snap.AmbassadorsEnabled,
                snap.WhatsAppRemindersEnabled,
                snap.CompactTestPdfEnabled,
                snap.HonestAdviceEnabled,
                snap.FutureJobsForYouEnabled,
                snap.EmployerPhase2Enabled,
                snap.CandidateExternalVacanciesEnabled,
                snap.ProactiveMatchingEnabled,
                snap.TestsV2Enabled,
                TestItemExamplesEnabled: snap.TestItemExamplesEnabled,
                TestProgressInsightEnabled: snap.TestProgressInsightEnabled,
                snap.EmployerFitQuestionnairesEnabled,
                snap.KandidatenkaartEnabled,
                snap.CompanyMapInitiativeEnabled,
                snap.AfterMatchEnabled,
                snap.ReferenceVerificationEnabled,
                snap.SkillConfirmationEnabled,
                snap.SensitiveExperienceEnabled,
                snap.TrainingPartnersEnabled,
                snap.TestJourneyIllustrationEnabled,
                snap.OnboardingFinaleV2Enabled,
                snap.OccupationDayInLifeEnabled,
                snap.TestEditModeEnabled,
                snap.SamplePdfEnabled,
                snap.TestDepthValueMockupEnabled,
                snap.UwvFeaturesEnabled,
                ActivityLogEnabled: snap.ActivityLogEnabled,
                CandidateCoachTonePreferencesEnabled: snap.CandidateCoachTonePreferencesEnabled,
                EmployerLoopbaanApkEnabled: snap.EmployerLoopbaanApkEnabled,
                MunicipalitiesEnabled: snap.MunicipalitiesEnabled);
            _cache.Set(CacheKey, flags, CacheTtl);
            return flags;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "Failed to load platform feature flags from DB; using defaults (Employers OFF, Schools OFF, Passport ON).");
            var fallback = FeatureFlagSnapshot.Defaults;
            _cache.Set(CacheKey, fallback, TimeSpan.FromSeconds(10));
            return fallback;
        }
    }

    public async ValueTask<bool> IsEnabledAsync(
        PlatformFeature feature,
        CancellationToken cancellationToken = default)
    {
        var snap = await GetAsync(cancellationToken);
        return snap.IsEnabled(feature);
    }

    public void Invalidate() => _cache.Remove(CacheKey);
}
