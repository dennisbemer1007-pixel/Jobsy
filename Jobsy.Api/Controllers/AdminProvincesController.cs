using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

/// <summary>Lobsy admin: provinces, which gemeenten belong to them, and province logins.</summary>
[ApiController]
[Route("api/admin/provincies")]
[Authorize(Policy = JobsyPolicies.RequireAdmin)]
public sealed class AdminProvincesController(
    IProvinceAdminService admin,
    IMunicipalityDemoResetService demoReset) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminProvinceDto>>> List(CancellationToken cancellationToken)
        => Ok(await admin.ListAsync(cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AdminProvinceDto>> Create([FromBody] AdminCreateProvinceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await admin.CreateAsync(request, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new MunicipalityActionResultDto(false, ex.Message));
        }
    }

    [HttpGet("{provinceId:guid}")]
    public async Task<ActionResult<AdminProvinceDetailDto>> Get(Guid provinceId, CancellationToken cancellationToken)
        => await admin.GetAsync(provinceId, cancellationToken) is { } detail ? Ok(detail) : NotFound();

    [HttpPost("{provinceId:guid}/gemeenten")]
    public async Task<ActionResult<MunicipalityActionResultDto>> Link(Guid provinceId, [FromBody] AdminProvinceLinkRequest request, CancellationToken cancellationToken)
    {
        var result = await admin.LinkAsync(provinceId, request.MunicipalityId, cancellationToken);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{provinceId:guid}/gemeenten/{municipalityId:guid}")]
    public async Task<ActionResult<MunicipalityActionResultDto>> Unlink(Guid provinceId, Guid municipalityId, CancellationToken cancellationToken)
    {
        var result = await admin.UnlinkAsync(provinceId, municipalityId, cancellationToken);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{provinceId:guid}/gebruikers")]
    public async Task<ActionResult<MunicipalityActionResultDto>> CreateUser(
        Guid provinceId,
        [FromBody] AdminCreateMunicipalityUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await admin.CreateUserAsync(provinceId, request, cancellationToken);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{provinceId:guid}/demo")]
    public async Task<ActionResult<AdminMunicipalityDemoDto>> DemoStatus(Guid provinceId, CancellationToken cancellationToken)
        => Ok(await demoReset.GetStatusAsync(provinceId, cancellationToken));

    [HttpPost("{provinceId:guid}/demo-opnieuw-vullen")]
    public async Task<ActionResult<MunicipalityActionResultDto>> ResetDemo(Guid provinceId, CancellationToken cancellationToken)
    {
        var result = await demoReset.ResetAsync(provinceId, cancellationToken);
        return result.Ok ? Ok(result) : BadRequest(result);
    }
}
