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
    public async Task<ActionResult<MunicipalityVacanciesPageDto>> List(CancellationToken cancellationToken)
        => Ok(await vacancies.GetPageAsync(await MunicipalityIdAsync(cancellationToken), cancellationToken));

    [HttpGet("{vacancyId:guid}")]
    public async Task<ActionResult<MunicipalityVacancyFormDto>> Get(Guid vacancyId, CancellationToken cancellationToken)
    {
        var form = await vacancies.GetFormAsync(await MunicipalityIdAsync(cancellationToken), vacancyId, cancellationToken);
        return form is null ? NotFound() : Ok(form);
    }

    [HttpPost]
    public async Task<ActionResult<MunicipalityVacancySaveResultDto>> Save(
        [FromBody] MunicipalityVacancySaveRequest request,
        CancellationToken cancellationToken)
        => Ok(await vacancies.SaveAsync(await MunicipalityIdAsync(cancellationToken), MunicipalityClaims.UserId(User), request, cancellationToken));

    [HttpPost("{vacancyId:guid}/sluiten")]
    public async Task<ActionResult<MunicipalityActionResultDto>> Close(Guid vacancyId, CancellationToken cancellationToken)
        => Ok(await vacancies.CloseAsync(await MunicipalityIdAsync(cancellationToken), vacancyId, cancellationToken));

    [HttpPost("{vacancyId:guid}/heropenen")]
    public async Task<ActionResult<MunicipalityActionResultDto>> Reopen(Guid vacancyId, CancellationToken cancellationToken)
        => Ok(await vacancies.ReopenAsync(await MunicipalityIdAsync(cancellationToken), vacancyId, cancellationToken));

    private Task<Guid> MunicipalityIdAsync(CancellationToken cancellationToken)
        => scope.RequireMunicipalityIdForUserAsync(MunicipalityClaims.UserId(User), cancellationToken);
}
