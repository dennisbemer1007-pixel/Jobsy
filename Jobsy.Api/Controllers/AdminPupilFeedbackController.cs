using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/admin/schools/feedback-leerlingen")]
[Authorize(Policy = JobsyPolicies.RequireAdmin)]
public sealed class AdminPupilFeedbackController : ControllerBase
{
    private readonly IPupilG78FeedbackService _feedback;

    public AdminPupilFeedbackController(IPupilG78FeedbackService feedback) => _feedback = feedback;

    [HttpGet]
    public async Task<ActionResult<AdminPupilFeedbackAggregateDto>> Get(
        [FromQuery] string period = "4w",
        [FromQuery] Guid? schoolId = null,
        [FromQuery] string? testVersion = null,
        [FromQuery] int tipsPage = 1,
        CancellationToken cancellationToken = default)
    {
        Response.Headers.CacheControl = "no-store";
        var query = new AdminPupilFeedbackQuery(period, schoolId, testVersion, tipsPage);
        return Ok(await _feedback.GetAdminAggregateAsync(query, cancellationToken));
    }
}
