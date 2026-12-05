using Jobsy.Core.Features;
using Jobsy.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Jobs;

public sealed class SkillConfirmationReminderHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SkillConfirmationReminderHostedService> _logger;

    public SkillConfirmationReminderHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<SkillConfirmationReminderHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromMinutes(13), stoppingToken);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var flags = scope.ServiceProvider.GetRequiredService<IFeatureFlags>();
                if (await flags.IsEnabledAsync(PlatformFeature.SkillConfirmation, stoppingToken))
                {
                    var skills = scope.ServiceProvider.GetRequiredService<SkillConfirmationService>();
                    var actions = await skills.ProcessDueJobsAsync(stoppingToken);
                    if (actions > 0)
                    {
                        _logger.LogInformation("Skill confirmation jobs processed: {Count}.", actions);
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Skill confirmation reminder job failed.");
            }

            await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
        }
    }
}
