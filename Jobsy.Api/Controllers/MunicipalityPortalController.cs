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
        [FromQuery] string? tab = null,
        [FromQuery] Guid? regio = null,
        [FromQuery] string? periode = null,
        [FromQuery] string? van = null,
        [FromQuery] string? tot = null,
        [FromQuery] string? vergelijk = null,
        [FromQuery] Guid? school = null,
        [FromQuery] string? test = null,
        [FromQuery] string? soort = null,
        [FromQuery] string? sector = null,
        CancellationToken cancellationToken = default)
    {
        var municipalityId = await scope.RequireMunicipalityIdForUserAsync(MunicipalityClaims.UserId(User), cancellationToken);
        var query = new MunicipalityDashboardQuery(
            MunicipalityCatalog.NormalizeTab(tab),
            regio,
            periode,
            van,
            tot,
            vergelijk,
            school,
            test,
            soort,
            sector);
        return Ok(await dashboard.GetDashboardAsync(municipalityId, query, cancellationToken));
    }
}

internal static class MunicipalityClaims
{
    public static Guid UserId(ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return Guid.TryParse(sub, out var id) ? id : throw new UnauthorizedAccessException("Geen gebruiker.");
    }
}
