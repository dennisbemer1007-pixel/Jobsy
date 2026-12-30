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
public sealed class MunicipalitySchoolsController(
    IMunicipalityScopeService scope,
    IMunicipalitySchoolPortalService schools) : ControllerBase
{
    [HttpGet("scholen")]
    public async Task<ActionResult<MunicipalitySchoolsPageDto>> GetSchools(CancellationToken cancellationToken)
    {
        var municipalityId = await scope.RequireMunicipalityIdForUserAsync(ParseUserId(), cancellationToken);
        return Ok(await schools.GetSchoolsPageAsync(municipalityId, cancellationToken));
    }

    [HttpPost("scholen")]
    public async Task<ActionResult<object>> CreateSchool(
        [FromBody] MunicipalityCreateSchoolRequest request,
        CancellationToken cancellationToken)
    {
        var userId = ParseUserId();
        var municipalityId = await scope.RequireMunicipalityIdForUserAsync(userId, cancellationToken);
        try
        {
            var schoolId = await schools.CreateSchoolAndInviteDirectorAsync(
                municipalityId,
                userId,
                request,
                cancellationToken);
            return Ok(new { schoolId });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private Guid ParseUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.Parse(sub!);
    }
}
