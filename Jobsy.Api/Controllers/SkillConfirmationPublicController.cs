using Jobsy.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/public/skill-confirmation")]
[AllowAnonymous]
public class SkillConfirmationPublicController : ControllerBase
{
    private readonly SkillConfirmationService _skills;

    public SkillConfirmationPublicController(SkillConfirmationService skills)
    {
        _skills = skills;
    }

    [HttpGet("{token}")]
    [EnableRateLimiting("public-read")]
    public async Task<ActionResult> Open(string token, CancellationToken cancellationToken)
    {
        var view = await _skills.OpenAsync(token, cancellationToken);
        return view is null ? NotFound(new { state = "invalid" }) : Ok(view);
    }

    [HttpPost("{token}/submit")]
    [EnableRateLimiting("public-write")]
    public async Task<ActionResult> Submit(string token, [FromBody] SubmitSkillConfirmationBody? body, CancellationToken cancellationToken)
    {
        var answers = body?.Answers?
            .Select(a => new SkillConfirmationSubmitAnswer(a.SkillId, a.Choice, a.Comment))
            .ToList();
        var result = await _skills.SubmitAsync(
            token,
            body?.RoleText,
            body?.TruthConsent == true,
            body?.ProcessingConsent == true,
            answers,
            cancellationToken);
        return result == "ok" ? Ok(new { ok = true }) : BadRequest(new { error = result });
    }
}

public sealed record SubmitSkillConfirmationBody(
    string? RoleText,
    bool? TruthConsent,
    bool? ProcessingConsent,
    IReadOnlyList<SubmitSkillAnswerBody>? Answers);

public sealed record SubmitSkillAnswerBody(Guid SkillId, string? Choice, string? Comment);
