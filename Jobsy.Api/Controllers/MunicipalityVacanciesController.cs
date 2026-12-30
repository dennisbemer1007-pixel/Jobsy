using System.Security.Claims;
using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/municipality/vacatures")]
[Authorize(Policy = JobsyPolicies.RequireMunicipality)]
[MunicipalityFeatureGate]
public sealed class MunicipalityVacanciesController(
    IMunicipalityScopeService scope,
    IMunicipalityVacancyService vacancies) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<MunicipalityVacancyListDto>> List(CancellationToken cancellationToken)
    {
        var municipalityId = await scope.RequireMunicipalityIdForUserAsync(ParseUserId(), cancellationToken);
        return Ok(await vacancies.GetListAsync(municipalityId, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<object>> Save(
        [FromBody] MunicipalityVacancyDraftRequest request,
        CancellationToken cancellationToken)
    {
        var userId = ParseUserId();
        var municipalityId = await scope.RequireMunicipalityIdForUserAsync(userId, cancellationToken);
        var id = await vacancies.SaveVacancyAsync(municipalityId, userId, request, cancellationToken);
        return Ok(new { id });
    }

    private Guid ParseUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.Parse(sub!);
    }
}
