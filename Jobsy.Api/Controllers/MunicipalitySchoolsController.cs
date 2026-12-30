using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/municipality/scholen")]
[Authorize(Policy = JobsyPolicies.RequireMunicipality)]
[MunicipalityFeatureGate]
public sealed class MunicipalitySchoolsController(
    IMunicipalityScopeService scope,
    IMunicipalitySchoolPortalService schools) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<MunicipalitySchoolsPageDto>> GetSchools(CancellationToken cancellationToken)
        => Ok(await schools.GetSchoolsPageAsync(await MunicipalityIdAsync(cancellationToken), cancellationToken));

    [HttpGet("brin")]
    public async Task<ActionResult<MunicipalityBrinCheckDto>> CheckBrin([FromQuery] string? code, CancellationToken cancellationToken)
        => Ok(await schools.CheckBrinAsync(await MunicipalityIdAsync(cancellationToken), code, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<MunicipalityActionResultDto>> AddOrLink(
        [FromBody] MunicipalitySchoolRequest request,
        CancellationToken cancellationToken)
        => Ok(await schools.AddOrLinkSchoolAsync(await MunicipalityIdAsync(cancellationToken), MunicipalityClaims.UserId(User), request, cancellationToken));

    [HttpPost("{schoolId:guid}/uitnodiging")]
    public async Task<ActionResult<MunicipalityActionResultDto>> ResendInvite(Guid schoolId, CancellationToken cancellationToken)
        => Ok(await schools.ResendInviteAsync(await MunicipalityIdAsync(cancellationToken), MunicipalityClaims.UserId(User), schoolId, cancellationToken));

    [HttpPost("{schoolId:guid}/directeur")]
    public async Task<ActionResult<MunicipalityActionResultDto>> ChangeDirector(
        Guid schoolId,
        [FromBody] MunicipalityDirectorRequest request,
        CancellationToken cancellationToken)
        => Ok(await schools.ChangeDirectorAsync(await MunicipalityIdAsync(cancellationToken), MunicipalityClaims.UserId(User), schoolId, request, cancellationToken));

    [HttpPost("{schoolId:guid}/ontkoppelen")]
    public async Task<ActionResult<MunicipalityActionResultDto>> Unlink(Guid schoolId, CancellationToken cancellationToken)
        => Ok(await schools.UnlinkAsync(await MunicipalityIdAsync(cancellationToken), schoolId, cancellationToken));

    private Task<Guid> MunicipalityIdAsync(CancellationToken cancellationToken)
        => scope.RequireMunicipalityIdForUserAsync(MunicipalityClaims.UserId(User), cancellationToken);
}
