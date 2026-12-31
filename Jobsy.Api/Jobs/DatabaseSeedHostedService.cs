using Jobsy.Core.Features;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Ops;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Hosting;
using Jobsy.Infrastructure.Ops;
using Jobsy.Infrastructure.Scholen;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Jobsy.Api.Jobs;

/// <summary>
/// Runs EF migrate + seed after the host starts accepting HTTP.
/// BackgroundService does not block Kestrel listen / Render health checks.
/// Migration failures stop the host; non-fatal seed errors are logged so the API stays up.
/// </summary>
public sealed class DatabaseSeedHostedService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<DatabaseSeedHostedService> _logger;

    public DatabaseSeedHostedService(
        IServiceProvider services,
        IConfiguration configuration,
        IHostEnvironment environment,
        ILogger<DatabaseSeedHostedService> logger)
    {
        _services = services;
        _configuration = configuration;
        _environment = environment;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await JobsyDbSeeder.MigrateAsync(_services);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(
                ex,
                "Database migrate failed during startup (see JobsyDbSeeder logs for EF Database.MigrateAsync exception detail and pending migration id).");
            _logger.LogError("Database migrate failed during startup — full exception: {ExceptionDetail}", ex.ToString());
            throw;
        }

        try
        {
            await SystemAdminAccountProvisioner.ProvisionAsync(
                _services, _configuration, _logger, stoppingToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "SystemAdmin provisioning failed during startup.");
            throw;
        }

        var allowSeed = _environment.IsDevelopment()
                        || _configuration.GetValue("Seed:Enabled", false);
        _logger.LogInformation(
            "Startup data path: seed={Seed} service={Service} publicWeb={PublicWeb} seedEnabled={SeedEnabled}",
            allowSeed,
            _configuration["RENDER_SERVICE_NAME"],
            _configuration["PublicWebBaseUrl"],
            _configuration.GetValue("Seed:Enabled", false));
        if (allowSeed)
        {
            try
            {
                await JobsyDbSeeder.SeedDataAsync(_services);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Keep API available (salesmanager endpoints, auth, etc.) even if demo seed flakes.
                _logger.LogError(ex, "Database seed failed during startup; API continues without full seed.");
            }
        }

        await TryRepairAcceptatieTestCandidateAsync(stoppingToken);
        await TryEnsureOnboardingE2eAccProfileAsync(stoppingToken);
        await TryEnsureDemoRecordingCandidatesAsync(stoppingToken);
        await TryEnsureAcceptatieSollicitatiesDemoAsync(stoppingToken);
        await TryEnsureAcceptatieScholenClass2ACodesAsync(stoppingToken);
        await TryEnsureAcceptatieScholenMboHboDemoAsync(stoppingToken);
        await TryEnsureAcceptatieGemeenteZeelandDemoAsync(stoppingToken);

        try
        {
            var index = _services.GetRequiredService<IVacancyDiscoveryIndex>();
            index.Invalidate();
            await index.RefreshAsync(stoppingToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Banenkaart index refresh after seed failed; the 15s job will retry.");
        }
    }

    /// <summary>
    /// Acceptatie only. Rewrites the seeded complete candidate's assessment rows.
    /// The guard refuses production, and this never calls the full seed.
    /// </summary>
    private async Task TryRepairAcceptatieTestCandidateAsync(CancellationToken stoppingToken)
    {
        try
        {
            var input = TestAccountGuardInputFactory.FromConfiguration(
                _configuration, _environment, isWebRuntime: true);
            var guard = TestAccountEnvironmentGuard.Evaluate(input);
            if (!guard.Allowed)
            {
                _logger.LogInformation(
                    "Test-account assessment repair skipped ({Codes}).",
                    guard.CodesSummary());
                return;
            }

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            var seeder = new TestAccountsSeedService(db, _configuration);
            var repaired = await seeder.RepairCompleteCandidateAssessmentsAsync(_logger, stoppingToken);
            if (!repaired)
            {
                _logger.LogInformation("Test-account assessment repair skipped (account missing).");
                return;
            }

            await db.SaveChangesAsync(stoppingToken);
            _logger.LogInformation("Test-account assessment repair applied.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Test-account assessment repair failed; API continues.");
        }
    }

    /// <summary>
    /// Acceptatie only: idempotent sollicitaties mockup rows for the CLI test candidate
    /// (incl. <c>lobsy-test@mail.grokbot.com</c> when flagged as test account).
    /// </summary>
    private async Task TryEnsureOnboardingE2eAccProfileAsync(CancellationToken stoppingToken)
    {
        try
        {
            if (!AcceptatieConfigurationExtensions.IsAcceptatieDeployment(_configuration))
            {
                return;
            }

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            await OnboardingE2eProfileEnsurer.EnsureAsync(db, _logger, stoppingToken);
            if (db.ChangeTracker.HasChanges())
            {
                await db.SaveChangesAsync(stoppingToken);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Onboarding E2E profile ensure failed; API continues.");
        }
    }

    private async Task TryEnsureAcceptatieScholenClass2ACodesAsync(CancellationToken stoppingToken)
    {
        try
        {
            if (!AcceptatieConfigurationExtensions.IsAcceptatieDeployment(_configuration))
            {
                return;
            }

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            var pupilCodes = scope.ServiceProvider.GetService<IPupilCodeService>();
            if (pupilCodes is null)
            {
                _logger.LogInformation(
                    "Acceptatie scholen 2A codes: skipped (Scholen:CodeHmacKey / IPupilCodeService unavailable).");
                return;
            }

            await AcceptatieScholenClass2APupilCodesEnsurer.TryEnsureAsync(
                db,
                pupilCodes,
                _configuration,
                _logger,
                stoppingToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Acceptatie scholen 2A pupil codes ensure failed; API continues.");
        }
    }

    private async Task TryEnsureAcceptatieScholenMboHboDemoAsync(CancellationToken stoppingToken)
    {
        try
        {
            if (!AcceptatieConfigurationExtensions.IsAcceptatieDeployment(_configuration))
            {
                return;
            }

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            var pupilCodes = scope.ServiceProvider.GetService<IPupilCodeService>();
            if (pupilCodes is null)
            {
                _logger.LogInformation(
                    "Acceptatie MBO/HBO demo: skipped (Scholen:CodeHmacKey / IPupilCodeService unavailable).");
                return;
            }

            await AcceptatieScholenMboHboDemoEnsurer.TryEnsureAsync(
                db,
                pupilCodes,
                _configuration,
                _logger,
                stoppingToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Acceptatie MBO/HBO demo ensure failed; API continues.");
        }
    }

    private async Task TryEnsureAcceptatieGemeenteZeelandDemoAsync(CancellationToken stoppingToken)
    {
        try
        {
            if (!AcceptatieConfigurationExtensions.IsAcceptatieDeployment(_configuration))
            {
                return;
            }

            using var scope = _services.CreateScope();
            var features = scope.ServiceProvider.GetRequiredService<IFeatureFlags>();
            if (!await features.IsEnabledAsync(PlatformFeature.Municipalities, stoppingToken))
            {
                return;
            }

            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            await AcceptatieGemeenteZeelandDemoEnsurer.TryEnsureAsync(
                db, _configuration, _logger, services: scope.ServiceProvider, cancellationToken: stoppingToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Acceptatie gemeente Zeeland demo ensure failed; API continues.");
        }
    }

    private async Task TryEnsureDemoRecordingCandidatesAsync(CancellationToken stoppingToken)
    {
        try
        {
            if (!AcceptatieConfigurationExtensions.IsAcceptatieDeployment(_configuration))
            {
                return;
            }

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            await AcceptatieDemoRecordingCandidatesEnsurer.EnsureAsync(db, _logger, stoppingToken);
            if (db.ChangeTracker.HasChanges())
            {
                await db.SaveChangesAsync(stoppingToken);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Demo recording candidates ensure failed; API continues.");
        }
    }

    private async Task TryEnsureAcceptatieSollicitatiesDemoAsync(CancellationToken stoppingToken)
    {
        try
        {
            var input = TestAccountGuardInputFactory.FromConfiguration(
                _configuration, _environment, isWebRuntime: false);
            _logger.LogInformation(
                "Acceptatie sollicitaties demo probe: service={Service} deployment={Deployment} testAccountsEnabled={TestAccountsEnabled} dbName={DatabaseName} dbParseFailed={DbParseFailed} apiHost={ApiHost} (web SSR uses ApiBaseUrl → same API DB when configured for lobsy-acc-api).",
                input.RenderServiceName,
                input.DeploymentEnvironment,
                input.TestAccountsEnabled,
                input.DatabaseName ?? "(null)",
                input.ConnectionStringParseFailed,
                input.ApiBaseUrlHost ?? "(null)");
            var guard = TestAccountEnvironmentGuard.Evaluate(input);
            if (!guard.Allowed)
            {
                AcceptatieSollicitatiesDemoStartupState.Record(
                    "skipped_guard:" + guard.CodesSummary());
                foreach (var failure in guard.Failures)
                {
                    _logger.LogInformation(
                        "Acceptatie sollicitaties demo skipped: {Code} — {Message}",
                        failure.Code,
                        failure.Message);
                }

                return;
            }

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
            try
            {
                await JobsyDbSeeder.EnsureAfterMatchDemoApplicationsAsync(db, _logger);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Acceptatie after-match employer demo seed failed; continuing.");
            }

            var applied = await TestAccountsSollicitatiesDemoSeeder.TryEnsureForAcceptatieAsync(
                db,
                _configuration,
                guard,
                _logger,
                cancellationToken: stoppingToken);
            if (!applied)
            {
                AcceptatieSollicitatiesDemoStartupState.Record("skipped_no_candidate_or_manager");
                _logger.LogInformation(
                    "Acceptatie sollicitaties demo skipped (no allowlisted candidate or branch manager).");
            }
            else
            {
                var candidate = await TestAccountsSollicitatiesDemoSeeder.FindAcceptatieDemoCandidateAsync(
                    db,
                    _configuration,
                    _logger,
                    stoppingToken);
                if (candidate is not null)
                {
                    var outcome = await TestAccountsSollicitatiesDemoSeeder.BuildDemoHealthOutcomeAsync(
                        db,
                        candidate.Id,
                        stoppingToken);
                    AcceptatieSollicitatiesDemoStartupState.Record(outcome);
                }
                else
                {
                    AcceptatieSollicitatiesDemoStartupState.Record("applied");
                }
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            AcceptatieSollicitatiesDemoStartupState.RecordError(ex);
            _logger.LogError(ex, "Acceptatie sollicitaties demo ensure failed; API continues.");
        }
    }
}
