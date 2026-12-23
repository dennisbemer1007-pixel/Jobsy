using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Jobs;

/// <summary>
/// Writes the anonymous test answers once enough finished tests are waiting. At shutdown the rest is written, even
/// if that is a small batch.
/// </summary>
public sealed class PsychometricResponseHostedService(
    PsychometricResponseBuffer buffer,
    IServiceScopeFactory scopes,
    ILogger<PsychometricResponseHostedService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await WriteAsync(PsychometricResponseBuffer.MinimumTests, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Shutdown: StopAsync writes the rest.
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        await WriteAsync(minimumTests: 1, cancellationToken);
    }

    private async Task WriteAsync(int minimumTests, CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await buffer.WriteAsync(scope.ServiceProvider.GetRequiredService<JobsyDbContext>(), minimumTests, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Only the error type: the text of a failed insert could hold answers.
            logger.LogWarning("Writing the anonymous test answers failed ({Error}); they stay waiting.", ex.GetType().Name);
        }
    }
}
