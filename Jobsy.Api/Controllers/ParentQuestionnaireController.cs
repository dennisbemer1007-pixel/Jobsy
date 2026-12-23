using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Jobsy.Api.Controllers;

/// <summary>Questions for the parent about the child. Everything is 404 while <c>ParentQuestionnaireEnabled</c> is off.</summary>
[ApiController]
[Route("api/parent/questionnaire")]
[SchoolsFeatureGate]
[Authorize(Policy = JobsyPolicies.ParentPassportSession)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ParentQuestionnaireController : ControllerBase
{
    private readonly IParentQuestionnaireService _questionnaire;

    public ParentQuestionnaireController(IParentQuestionnaireService questionnaire) => _questionnaire = questionnaire;

    [HttpGet("status")]
    public async Task<IActionResult> Status(CancellationToken cancellationToken)
        => OkOrNotFound(await _questionnaire.GetStatusAsync(User, cancellationToken));

    [HttpGet("question/{number:int}")]
    public async Task<IActionResult> Question(int number, [FromQuery] string? lang, CancellationToken cancellationToken)
        => OkOrNotFound(await _questionnaire.GetQuestionAsync(User, number, lang, cancellationToken));

    [HttpGet("comparison")]
    public async Task<IActionResult> Comparison([FromQuery] string? lang, CancellationToken cancellationToken)
        => OkOrNotFound(await _questionnaire.GetComparisonAsync(User, lang, cancellationToken));

    [HttpPost("answer")]
    [EnableRateLimiting("public-read")]
    public async Task<IActionResult> SaveAnswer(
        [FromBody] ParentQuestionnaireSaveRequest request,
        CancellationToken cancellationToken)
        => OkOrNotFound(await _questionnaire.SaveAnswerAsync(User, request.Number, request.Value, cancellationToken));

    [HttpPost("erase")]
    [EnableRateLimiting("public-read")]
    public async Task<IActionResult> Erase(CancellationToken cancellationToken)
        => await _questionnaire.EraseAsync(User, cancellationToken) ? NoContent() : NotFound();

    private IActionResult OkOrNotFound(object? value) => value is null ? NotFound() : Ok(value);
}
