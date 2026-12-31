using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/admin/gemeenten")]
[Authorize(Policy = JobsyPolicies.RequireAdmin)]
public sealed class AdminMunicipalitiesController(
    IMunicipalityAdminService admin,
    IMunicipalityDemoResetService demoReset) : ControllerBase
{
    [HttpGet("{municipalityId:guid}/demo")]
    public async Task<ActionResult<AdminMunicipalityDemoDto>> DemoStatus(Guid municipalityId, CancellationToken cancellationToken)
        => Ok(await demoReset.GetStatusAsync(municipalityId, cancellationToken));

    [HttpPost("{municipalityId:guid}/demo-opnieuw-vullen")]
    public async Task<ActionResult<MunicipalityActionResultDto>> ResetDemo(Guid municipalityId, CancellationToken cancellationToken)
    {
        var result = await demoReset.ResetAsync(municipalityId, cancellationToken);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminMunicipalityDto>>> List(CancellationToken cancellationToken)
        => Ok(await admin.ListAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AdminMunicipalityDto>> Create(
        [FromBody] AdminCreateMunicipalityRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await admin.CreateAsync(request, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{municipalityId:guid}")]
    public async Task<ActionResult<AdminMunicipalityDetailDto>> Get(Guid municipalityId, CancellationToken cancellationToken)
    {
        var detail = await admin.GetAsync(municipalityId, cancellationToken);
        return detail is null ? NotFound() : Ok(detail);
    }

    [HttpPut("{municipalityId:guid}")]
    public async Task<IActionResult> Update(
        Guid municipalityId,
        [FromBody] AdminUpdateMunicipalityRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await admin.UpdateAsync(municipalityId, request, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{municipalityId:guid}/regios")]
    public async Task<IActionResult> SetRegions(
        Guid municipalityId,
        [FromBody] AdminSetMunicipalityRegionsRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await admin.SetRegionsAsync(municipalityId, request, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{municipalityId:guid}/scholen")]
    public async Task<ActionResult<MunicipalityActionResultDto>> LinkSchool(
        Guid municipalityId,
        [FromBody] AdminLinkSchoolRequest request,
        CancellationToken cancellationToken)
        => Ok(await admin.LinkSchoolAsync(municipalityId, request, cancellationToken));

    [HttpDelete("{municipalityId:guid}/scholen/{schoolId:guid}")]
    public async Task<IActionResult> UnlinkSchool(Guid municipalityId, Guid schoolId, CancellationToken cancellationToken)
    {
        await admin.UnlinkSchoolAsync(municipalityId, schoolId, cancellationToken);
        return NoContent();
    }

    [HttpPost("{municipalityId:guid}/gebruikers")]
    public async Task<ActionResult<MunicipalityActionResultDto>> CreateUser(
        Guid municipalityId,
        [FromBody] AdminCreateMunicipalityUserRequest request,
        CancellationToken cancellationToken)
        => Ok(await admin.CreateUserAsync(municipalityId, request, cancellationToken));
}
