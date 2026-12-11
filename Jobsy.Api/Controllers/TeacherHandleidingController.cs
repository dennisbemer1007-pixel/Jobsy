using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/teacher")]
[Authorize(Policy = JobsyPolicies.RequireSchoolStaff)]
[SchoolsFeatureGate]
public sealed class TeacherHandleidingController : ControllerBase
{
    private readonly ITeacherPortalService _portal;

    public TeacherHandleidingController(ITeacherPortalService portal) => _portal = portal;

    [HttpGet("handleiding.pdf")]
    [Authorize(Roles = JobsyRoles.Teacher)]
    public async Task<IActionResult> HandleidingPdf(CancellationToken cancellationToken)
    {
        var (bytes, fileName, error) = await _portal.BuildHandleidingPdfAsync(User, cancellationToken);
        if (error == "forbidden")
        {
            return Forbid();
        }

        if (bytes is null || error is not null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(bytes, "application/pdf", fileName);
    }
}
