using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Features;
using Jobsy.Core.Gemeente;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Hosting;
using Jobsy.Infrastructure.Ops;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Gemeente;

/// <summary>
/// Admin "Demo opnieuw vullen": only for the acceptatie demo province or one of its demo gemeenten, only on
/// acceptatie and only with the gemeente feature on. Reseeds the whole province demo and touches nothing else.
/// </summary>
public sealed class MunicipalityDemoResetService(
    JobsyDbContext db,
    IConfiguration configuration,
    IFeatureFlags features,
    IServiceProvider services,
    ILogger<MunicipalityDemoResetService> logger) : IMunicipalityDemoResetService
{
    public async Task<AdminMunicipalityDemoDto> GetStatusAsync(Guid municipalityId, CancellationToken cancellationToken = default)
        => new(await CanResetAsync(municipalityId, cancellationToken));

    public async Task<MunicipalityActionResultDto> ResetAsync(Guid municipalityId, CancellationToken cancellationToken = default)
    {
        if (!await CanResetAsync(municipalityId, cancellationToken))
        {
            return new MunicipalityActionResultDto(false, "Demo opnieuw vullen kan alleen voor de demoprovincie en haar gemeenten op acceptatie.");
        }

        var done = await AcceptatieGemeenteZeelandDemoEnsurer.ReseedAsync(
            db, configuration, logger, services: services, cancellationToken: cancellationToken);
        return done
            ? new MunicipalityActionResultDto(true, "De demo is opnieuw gevuld.")
            : new MunicipalityActionResultDto(false, "Demo opnieuw vullen is niet gelukt.");
    }

    private async Task<bool> CanResetAsync(Guid municipalityId, CancellationToken cancellationToken)
        => AcceptatieGemeenteZeelandDemoEnsurer.IsDemoArea(municipalityId)
           && AcceptatieConfigurationExtensions.IsAcceptatieDeployment(configuration)
           && await features.IsEnabledAsync(PlatformFeature.Municipalities, cancellationToken);
}
