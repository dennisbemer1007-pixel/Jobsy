using Jobsy.Core.Interfaces;
using Jobsy.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/me/skill-confirmation")]
[Authorize(Policy = Jobsy.Core.Authorization.JobsyPolicies.RequireCandidate)]
public class MeSkillConfirmationController : ControllerBase
{
    private readonly IUserLookupService _users;
    private readonly SkillConfirmationService _skills;

    public MeSkillConfirmationController(IUserLookupService users, SkillConfirmationService skills)
    {
        _users = users;
        _skills = skills;
    }

    [HttpGet("skills")]
    public async Task<ActionResult> ListSkills(CancellationToken cancellationToken)
    {
        var user = await _users.FindByPrincipalAsync(User, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        if (!await _skills.IsFeatureEnabledAsync(cancellationToken))
        {
            return NotFound();
        }

        var prefs = MeController.ParsePreferences(user.PreferencesJson);
        var language = Jobsy.Core.Localization.JobsyLanguages.Normalize(prefs.Language);
        var rows = await _skills.ListSkillsAsync(user.Id, language, cancellationToken);
        return Ok(rows);
    }

    [HttpGet("requests/{requestId:guid}")]
    public async Task<ActionResult> GetRequest(Guid requestId, CancellationToken cancellationToken)
    {
        var user = await _users.FindByPrincipalAsync(User, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        if (!await _skills.IsFeatureEnabledAsync(cancellationToken))
        {
            return NotFound();
        }

        var detail = await _skills.GetRequestAsync(user.Id, requestId, cancellationToken);
        return detail is null ? NotFound() : Ok(detail);
    }

    [HttpGet("requests")]
    public async Task<ActionResult> ListRequests(CancellationToken cancellationToken)
    {
        var user = await _users.FindByPrincipalAsync(User, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        if (!await _skills.IsFeatureEnabledAsync(cancellationToken))
        {
            return NotFound();
        }

        return Ok(await _skills.ListPendingRequestsAsync(user.Id, cancellationToken));
    }

    [HttpPost("skills")]
    public async Task<ActionResult> AddSkill([FromBody] AddSkillBody? body, CancellationToken cancellationToken)
    {
        var user = await _users.FindByPrincipalAsync(User, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        var (ok, error, id) = await _skills.AddSelfSkillAsync(user.Id, body?.Label, cancellationToken);
        return ok ? Ok(new { ok = true, id }) : BadRequest(new { error });
    }

    [HttpPost("request")]
    public async Task<ActionResult> SendRequest([FromBody] SkillConfirmationRequestBody? body, CancellationToken cancellationToken)
    {
        var user = await _users.FindByPrincipalAsync(User, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        var (ok, error, requestId) = await _skills.RequestAsync(
            user.Id,
            body?.SkillIds ?? [],
            body?.ReferentName,
            body?.Email,
            body?.SuggestedRole,
            body?.SendConsent == true,
            body?.ProfileConsent == true,
            cancellationToken);
        return ok ? Ok(new { ok = true, requestId }) : BadRequest(new { error });
    }

    [HttpDelete("requests/{requestId:guid}")]
    public async Task<ActionResult> Revoke(Guid requestId, CancellationToken cancellationToken)
    {
        var user = await _users.FindByPrincipalAsync(User, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        var (ok, error) = await _skills.RevokeAsync(user.Id, requestId, cancellationToken);
        return ok ? Ok(new { ok = true }) : BadRequest(new { error });
    }

    [HttpPost("requests/{requestId:guid}/skills/{skillId:guid}/visibility")]
    public async Task<ActionResult> Hide(
        Guid requestId,
        Guid skillId,
        [FromBody] HideSkillBody? body,
        CancellationToken cancellationToken)
    {
        var user = await _users.FindByPrincipalAsync(User, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        var (ok, error) = await _skills.SetAnswerHiddenAsync(
            user.Id,
            requestId,
            skillId,
            body?.Hidden == true,
            cancellationToken);
        return ok ? Ok(new { ok = true }) : BadRequest(new { error });
    }

    [HttpGet("partner-passport")]
    public async Task<ActionResult> PartnerPassport(CancellationToken cancellationToken)
    {
        var user = await _users.FindByPrincipalAsync(User, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        if (!await _skills.IsFeatureEnabledAsync(cancellationToken))
        {
            return Ok(Array.Empty<object>());
        }

        var prefs = MeController.ParsePreferences(user.PreferencesJson);
        var language = Jobsy.Core.Localization.JobsyLanguages.Normalize(prefs.Language);
        return Ok(await _skills.PartnerPassportSkillsAsync(user.Id, language, cancellationToken));
    }

    [HttpGet("partner-facts")]
    public async Task<ActionResult> PartnerFacts(CancellationToken cancellationToken)
    {
        var user = await _users.FindByPrincipalAsync(User, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        if (!await _skills.IsFeatureEnabledAsync(cancellationToken))
        {
            return Ok(Array.Empty<object>());
        }

        return Ok(await _skills.PartnerFactsAsync(user.Id, cancellationToken));
    }
}

public sealed record AddSkillBody(string? Label);

public sealed record SkillConfirmationRequestBody(
    IReadOnlyList<Guid>? SkillIds,
    string? ReferentName,
    string? Email,
    string? SuggestedRole,
    bool? SendConsent,
    bool? ProfileConsent);

public sealed record HideSkillBody(bool? Hidden);
