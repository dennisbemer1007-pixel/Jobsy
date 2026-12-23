using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/parent/passport")]
[SchoolsFeatureGate]
public sealed class ParentPassportController : ControllerBase
{
    private readonly IParentPassportService _parent;
    private readonly IParentPassportLoginProtection _loginProtection;

    public ParentPassportController(
        IParentPassportService parent,
        IParentPassportLoginProtection loginProtection)
    {
        _parent = parent;
        _loginProtection = loginProtection;
    }

    [HttpPost("session")]
    [AllowAnonymous]
    [EnableRateLimiting("public-read")]
    public async Task<IActionResult> OpenSession(
        [FromBody] ParentPassportCodeRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var partition = _loginProtection.ClientPartition(
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers.UserAgent.ToString());
        var (ok, error, status) = await _parent.OpenSessionAsync(
            request.PupilCode,
            request.ParentCode,
            partition,
            cancellationToken);
        if (ok is null)
        {
            return StatusCode(status, error);
        }

        var principal = _parent.CreatePrincipal(ok);
        await HttpContext.SignInAsync(
            ParentPassportAuthDefaults.Scheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = false,
                AllowRefresh = false,
                ExpiresUtc = DateTimeOffset.FromUnixTimeSeconds(ok.AccessExpiresUnix)
            });

        return Ok(new
        {
            ok = true,
            pupilCodeId = ok.PupilCodeId,
            accessExpiresUnix = ok.AccessExpiresUnix,
            parentCodeVersion = ok.ParentCodeVersion
        });
    }

    [HttpGet("g78")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    public async Task<IActionResult> G78Passport(
        [FromQuery] string? lang,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _parent.GetG78PassportWebAsync(User, lang, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpGet("~/ouder/antwoorden/pdf")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    public async Task<IActionResult> AnswersPdf(
        [FromQuery] string? lang,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (bytes, fileName, error, status) = await _parent.BuildAnswersPdfAsync(User, lang, cancellationToken);
        if (bytes is null)
        {
            return StatusCode(status, error);
        }

        return File(bytes, "application/pdf", fileName);
    }

    [HttpGet("~/ouder/pdf")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    public async Task<IActionResult> Pdf(
        [FromQuery] string? lang,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (bytes, fileName, error, status) = await _parent.BuildPdfAsync(User, lang, cancellationToken);
        if (bytes is null)
        {
            return StatusCode(status, error);
        }

        return File(bytes, "application/pdf", fileName);
    }

    [HttpGet("~/ouder/gesprekskaart/pdf")]
    [Authorize(Policy = JobsyPolicies.ParentPassportSession)]
    public async Task<IActionResult> ConversationCardPdf(
        [FromQuery] string? lang,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (bytes, fileName, error, status) = await _parent.BuildConversationCardPdfAsync(User, lang, cancellationToken);
        if (bytes is null)
        {
            return StatusCode(status, error);
        }

        return File(bytes, "application/pdf", fileName);
    }

    private void NoStore() => Response.Headers.CacheControl = "no-store";
}
