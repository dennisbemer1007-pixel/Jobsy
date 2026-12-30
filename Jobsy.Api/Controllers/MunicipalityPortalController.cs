using System.Security.Claims;
using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/municipality")]
[Authorize(Policy = JobsyPolicies.RequireMunicipality)]
[MunicipalityFeatureGate]
public sealed class MunicipalityPortalController(
    IMunicipalityScopeService scope,
    IMunicipalityDashboardService dashboard) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<MunicipalityDashboardDto>> GetDashboard(
        [FromQuery] string audience = "samen",
        [FromQuery] string? schoolId = null,
        [FromQuery] string? kern = null,
        [FromQuery] string? group = null,
        [FromQuery] string? regioId = null,
        [FromQuery] string? period = null,
        [FromQuery] DateOnly? periodFrom = null,
        [FromQuery] DateOnly? periodTo = null,
        CancellationToken cancellationToken = default)
    {
        var userId = ParseUserId();
        var municipalityId = await scope.RequireMunicipalityIdForUserAsync(userId, cancellationToken);
        var aud = ParseAudience(audience);
        var dto = await dashboard.GetDashboardAsync(
            municipalityId,
            aud,
            regioId,
            schoolId,
            kern,
            group,
            period,
            periodFrom,
            periodTo,
            cancellationToken);
        return Ok(dto);
    }

    private Guid ParseUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.Parse(sub!);
    }

    private static MunicipalityAudience ParseAudience(string raw) => raw.Trim().ToLowerInvariant() switch
    {
        "leerlingen" or "pupils" => MunicipalityAudience.Pupils,
        "werkzoekenden" or "jobseekers" => MunicipalityAudience.JobSeekers,
        _ => MunicipalityAudience.Together
    };
}
