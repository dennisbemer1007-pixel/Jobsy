using Jobsy.Core.Entities;
using Jobsy.Core.Features;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Gemeente;

/// <summary>Keeps school-year totals of consenting schools fresh for the gemeente dashboard.</summary>
public sealed class MunicipalityAggregateRefreshJob(
    JobsyDbContext db,
    ISchoolAggregateSnapshotter snapshotter,
    IFeatureFlags features)
{
    public async Task<int> RunAsync(DateTime utcNow, CancellationToken cancellationToken = default)
    {
        if (!await features.IsEnabledAsync(PlatformFeature.Municipalities, cancellationToken))
        {
            return 0;
        }

        var year = SchoolYear.Current(DateOnly.FromDateTime(utcNow));
        // A snapshot without classes would replace the stored year totals with nothing.
        var schoolIds = await db.MunicipalitySchoolLinks.AsNoTracking()
            .Where(l => l.ConsentStatus == MunicipalityConsentStatus.Granted
                        && db.SchoolClasses.Any(c => c.SchoolId == l.SchoolId && c.SchoolYearStart == year))
            .Select(l => l.SchoolId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var rows = 0;
        foreach (var schoolId in schoolIds)
        {
            rows += await snapshotter.SnapshotSchoolYearAsync(schoolId, year, cancellationToken);
        }

        return rows;
    }
}

public sealed class MunicipalityAggregateRefreshHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<MunicipalityAggregateRefreshHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var job = scope.ServiceProvider.GetRequiredService<MunicipalityAggregateRefreshJob>();
                await job.RunAsync(DateTime.UtcNow, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Gemeente aggregate refresh failed.");
            }

            await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
        }
    }
}
