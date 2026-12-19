using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/parent/questionnaire")]
[SchoolsFeatureGate]
public sealed class ParentQuestionnaireController : ControllerBase
{
    private readonly IParentQuestionnaireService _questionnaire;
    private readonly IParentQuestionnaireGate _gate;

    public ParentQuestionnaireController(
        IParentQuestionnaireService questionnaire,
        IParentQuestionnaireGate gate)
    {
        _questionnaire = questionnaire;
        _gate = gate;
    }

    [HttpGet("status")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    public Task<IActionResult> Status(CancellationToken cancellationToken)
        => Map(() => _questionnaire.GetStatusAsync(User, cancellationToken));

    [HttpGet("question")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    public async Task<IActionResult> Question(
        [FromQuery] string? itemId,
        [FromQuery] string? lang,
        [FromQuery] string? childName,
        CancellationToken cancellationToken)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return NotFound();
        }

        var display = string.IsNullOrWhiteSpace(childName)
            ? ParentQuestionnaireUi.Get("Ouder.PQ.ChildPlaceholder", lang)
            : childName.Trim();
        return await Map(() => _questionnaire.GetQuestionAsync(User, itemId, lang, display, cancellationToken));
    }

    [HttpGet("comparison")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    public async Task<IActionResult> Comparison(
        [FromQuery] string? lang,
        [FromQuery] string? childName,
        CancellationToken cancellationToken)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return NotFound();
        }

        var display = string.IsNullOrWhiteSpace(childName)
            ? ParentQuestionnaireUi.Get("Ouder.PQ.ChildPlaceholder", lang)
            : childName.Trim();
        return await Map(() => _questionnaire.GetComparisonAsync(User, lang, display, cancellationToken));
    }

    [HttpPost("answer")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    [EnableRateLimiting("public-read")]
    public Task<IActionResult> SaveAnswer(
        [FromBody] ParentQuestionnaireSaveRequest request,
        CancellationToken cancellationToken)
        => Map(() => _questionnaire.SaveAnswerAsync(User, request.ItemId, request.Value, cancellationToken));

    [HttpPost("reset")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    public async Task<IActionResult> Reset(CancellationToken cancellationToken)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return NotFound();
        }

        await _questionnaire.ResetAsync(User, cancellationToken);
        return NoContent();
    }

    [HttpGet("~/ouder/gesprekskaart/pdf")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    public async Task<IActionResult> ConversationPdf(
        [FromQuery] string? lang,
        [FromQuery] string? childName,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return NotFound();
        }

        var display = string.IsNullOrWhiteSpace(childName)
            ? ParentQuestionnaireUi.Get("Ouder.PQ.ChildPlaceholder", lang)
            : childName.Trim();
        var (bytes, fileName, error, status) = await _questionnaire.BuildConversationPdfAsync(
            User, lang, display, cancellationToken);
        if (bytes is null)
        {
            return StatusCode(status, error);
        }

        return File(bytes, "application/pdf", fileName);
    }

    private async Task<IActionResult> Map<T>(Func<Task<(T? Ok, ParentPassportErrorDto? Error, int StatusCode)>> action)
    {
        Response.Headers.CacheControl = "no-store";
        var (ok, error, status) = await action();
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }
}
