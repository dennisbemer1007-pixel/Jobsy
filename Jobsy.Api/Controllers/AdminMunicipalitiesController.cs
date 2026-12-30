using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/admin/gemeenten")]
[Authorize(Policy = JobsyPolicies.RequireAdmin)]
public sealed class AdminMunicipalitiesController(IMunicipalityAdminService admin) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminMunicipalityDto>>> List(CancellationToken cancellationToken)
        => Ok(await admin.ListAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AdminMunicipalityDto>> Create(
        [FromBody] AdminCreateMunicipalityRequest request,
        CancellationToken cancellationToken)
        => Ok(await admin.CreateAsync(request, cancellationToken));

    [HttpGet("{municipalityId:guid}/scholen")]
    public async Task<ActionResult<IReadOnlyList<AdminMunicipalitySchoolLinkDto>>> GetSchools(
        Guid municipalityId,
        CancellationToken cancellationToken)
        => Ok(await admin.GetSchoolLinksAsync(municipalityId, cancellationToken));

    [HttpPut("{municipalityId:guid}/scholen")]
    public async Task<IActionResult> SetSchools(
        Guid municipalityId,
        [FromBody] AdminSetMunicipalitySchoolLinksRequest request,
        CancellationToken cancellationToken)
    {
        await admin.SetSchoolLinksAsync(municipalityId, request, cancellationToken);
        return NoContent();
    }

    [HttpGet("{municipalityId:guid}/regios")]
    public async Task<ActionResult<IReadOnlyList<AdminMunicipalityRegionDto>>> GetRegions(
        Guid municipalityId,
        CancellationToken cancellationToken)
        => Ok(await admin.GetRegionsAsync(municipalityId, cancellationToken));

    [HttpPut("{municipalityId:guid}/regios")]
    public async Task<IActionResult> SetRegions(
        Guid municipalityId,
        [FromBody] AdminSetMunicipalityRegionsRequest request,
        CancellationToken cancellationToken)
    {
        await admin.SetRegionsAsync(municipalityId, request, cancellationToken);
        return NoContent();
    }

    [HttpPost("{municipalityId:guid}/gebruikers")]
    public async Task<ActionResult<object>> CreateUser(
        Guid municipalityId,
        [FromBody] AdminCreateMunicipalityUserRequest request,
        CancellationToken cancellationToken)
    {
        var userId = await admin.CreateUserAsync(municipalityId, request, cancellationToken);
        return Ok(new { userId });
    }
}
