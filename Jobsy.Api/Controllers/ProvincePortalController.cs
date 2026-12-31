using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

/// <summary>Read-only province portal: totals of the linked gemeenten. There are no write endpoints on purpose.</summary>
[ApiController]
[Route("api/province")]
[Authorize(Policy = JobsyPolicies.RequireProvince)]
[MunicipalityFeatureGate]
public sealed class ProvincePortalController(
    IProvinceScopeService scope,
    IProvinceDashboardService dashboard) : ControllerBase
{
    [HttpGet("dashboard")]
    public Task<ActionResult<ProvinceDashboardDto>> GetDashboard(
        [FromQuery] string? tab = null,
        [FromQuery] string? periode = null,
        [FromQuery] string? van = null,
        [FromQuery] string? tot = null,
        [FromQuery] string? vergelijk = null,
        [FromQuery] string? test = null,
        [FromQuery] string? soort = null,
        [FromQuery] string? sector = null,
        CancellationToken cancellationToken = default)
        => DashboardAsync(null, new ProvinceDashboardQuery(tab ?? string.Empty, periode, van, tot, vergelijk, test, soort, sector), cancellationToken);

    /// <summary>Meekijken: the dashboard of one linked gemeente, still only totals.</summary>
    [HttpGet("gemeenten/{municipalityId:guid}/dashboard")]
    public Task<ActionResult<ProvinceDashboardDto>> GetGemeenteDashboard(
        Guid municipalityId,
        [FromQuery] string? tab = null,
        [FromQuery] string? periode = null,
        [FromQuery] string? van = null,
        [FromQuery] string? tot = null,
        [FromQuery] string? vergelijk = null,
        [FromQuery] string? test = null,
        [FromQuery] string? soort = null,
        [FromQuery] string? sector = null,
        CancellationToken cancellationToken = default)
        => DashboardAsync(municipalityId, new ProvinceDashboardQuery(tab ?? string.Empty, periode, van, tot, vergelijk, test, soort, sector), cancellationToken);

    [HttpGet("gemeenten")]
    public async Task<ActionResult<ProvinceGemeentenPageDto>> GetGemeenten(CancellationToken cancellationToken)
    {
        var provinceId = await scope.RequireProvinceIdForUserAsync(MunicipalityClaims.UserId(User), cancellationToken);
        return Ok(await dashboard.GetGemeentenAsync(provinceId, cancellationToken));
    }

    private async Task<ActionResult<ProvinceDashboardDto>> DashboardAsync(Guid? municipalityId, ProvinceDashboardQuery query, CancellationToken cancellationToken)
    {
        var provinceId = await scope.RequireProvinceIdForUserAsync(MunicipalityClaims.UserId(User), cancellationToken);
        if (municipalityId is { } id && !await scope.IsLinkedAsync(provinceId, id, cancellationToken))
        {
            return NotFound();
        }

        try
        {
            return Ok(await dashboard.GetDashboardAsync(provinceId, municipalityId, query, cancellationToken));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
