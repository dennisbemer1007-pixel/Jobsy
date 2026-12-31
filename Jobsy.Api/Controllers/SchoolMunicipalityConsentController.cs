using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Scholen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/school/gemeente-delen")]
[Authorize(Policy = JobsyPolicies.RequireSchoolAdmin)]
[SchoolsFeatureGate]
[MunicipalityFeatureGate]
public sealed class SchoolMunicipalityConsentController(
    ISchoolScopeService scope,
    ISchoolMunicipalityConsentService consent) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SchoolMunicipalityConsentDto>>> Get(CancellationToken cancellationToken)
        => Ok(await consent.GetForSchoolAsync(scope.GetSchoolIdOrThrow(User), cancellationToken));

    [HttpPost]
    public async Task<ActionResult<MunicipalityActionResultDto>> Decide(
        [FromBody] SchoolMunicipalityConsentRequest request,
        CancellationToken cancellationToken)
        => Ok(await consent.DecideAsync(scope.GetSchoolIdOrThrow(User), MunicipalityClaims.UserId(User), request, cancellationToken));
}
