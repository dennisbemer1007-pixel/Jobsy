using System.Text;
using System.Text.Json;
using Jobsy.Core.Enums;
using Jobsy.Core.Contracts;
using Jobsy.Core.Features;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Services;

public sealed class CandidateDiscoveryOverviewService(JobsyDbContext db, IFeatureFlags flags) : ICandidateDiscoveryOverviewService
{
    public async Task<CandidateDiscoveryOverviewPanelDto> GetPanelAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var testsV2 = await flags.IsEnabledAsync(PlatformFeature.TestsV2, cancellationToken);
        var competency = await db.CandidateCompetencies.AsNoTracking()
            .Where(c => c.UserId == userId)
            .Select(c => new { c.UpdatedAtUtc, c.AnswersJson, c.QuickScanVersion })
            .FirstOrDefaultAsync(cancellationToken);
        var career = await db.CandidateCareerInterests.AsNoTracking()
            .Where(c => c.UserId == userId)
            .Select(c => new { c.UpdatedAtUtc, c.AnswersJson, c.QuickScanVersion })
            .FirstOrDefaultAsync(cancellationToken);
        var culture = await db.CandidateCulturePersonalityProfiles.AsNoTracking()
            .Where(c => c.UserId == userId)
            .Select(c => new { c.UpdatedAtUtc, c.AnswersJson, c.QuickScanVersion })
            .FirstOrDefaultAsync(cancellationToken);
        var values = await db.CandidateValuesProfiles.AsNoTracking()
            .Where(c => c.UserId == userId)
            .Select(c => new { c.UpdatedAtUtc, c.AnswersJson, c.QuickScanVersion })
            .FirstOrDefaultAsync(cancellationToken);
        var onboarding = await db.CandidateOnboardings.AsNoTracking()
            .Where(o => o.UserId == userId)
            .Select(o => new { o.CompletedAtUtc, o.StartedAtUtc, o.StepsJson })
            .FirstOrDefaultAsync(cancellationToken);

        var revision = $"{BuildRevision(
            onboarding?.CompletedAtUtc,
            onboarding?.StartedAtUtc,
            competency?.UpdatedAtUtc,
            career?.UpdatedAtUtc,
            culture?.UpdatedAtUtc,
            values?.UpdatedAtUtc)}:{onboarding?.StepsJson?.Length ?? 0}";

        return new CandidateDiscoveryOverviewPanelDto(
            revision,
            CountValidAnswers(competency?.AnswersJson, HighestAnswer(competency?.QuickScanVersion)),
            CountValidAnswers(career?.AnswersJson, HighestAnswer(career?.QuickScanVersion)),
            CountValidAnswers(culture?.AnswersJson, HighestAnswer(culture?.QuickScanVersion)),
            CountValidAnswers(values?.AnswersJson, HighestAnswer(values?.QuickScanVersion)),
            QuickScanVersionPolicy.ResolveVersionForNew(competency?.QuickScanVersion, testsV2),
            QuickScanVersionPolicy.ResolveVersionForNew(career?.QuickScanVersion, testsV2),
            QuickScanVersionPolicy.ResolveVersionForNew(culture?.QuickScanVersion, testsV2),
            QuickScanVersionPolicy.ResolveVersionForNew(values?.QuickScanVersion, testsV2));
    }

    internal static string BuildRevision(params DateTime?[] stamps)
    {
        var sb = new StringBuilder(64);
        foreach (var stamp in stamps)
        {
            sb.Append(stamp?.Ticks.ToString("x") ?? "0").Append('|');
        }

        return sb.ToString();
    }

    /// <summary>Only the modules have six answer steps (values); the older tests stop at five.</summary>
    private static int HighestAnswer(int? quickScanVersion)
        => AssessmentTestVersions.UsesModules(AssessmentTestVersions.Normalize(quickScanVersion)) ? 6 : 5;

    internal static int CountValidAnswers(string? answersJson, int highestAnswer = 5)
    {
        if (string.IsNullOrWhiteSpace(answersJson) || answersJson == "{}")
        {
            return 0;
        }

        try
        {
            using var doc = JsonDocument.Parse(answersJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
            {
                return 0;
            }

            var count = 0;
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                if (prop.Value.ValueKind == JsonValueKind.Number
                    && prop.Value.TryGetInt32(out var n)
                    && n >= 1 && n <= highestAnswer)
                {
                    count++;
                }
            }

            return count;
        }
        catch
        {
            return 0;
        }
    }
}
