using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Careers;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Localization;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Jobsy.Api.Controllers;

[ApiController]
[Route("api/pupil")]
[SchoolsFeatureGate]
[EnableRateLimiting("pupil")]
public sealed class PupilController : ControllerBase
{
    private readonly IPupilPortalService _portal;
    private readonly IOccupationDayInLifeReader _days;

    public PupilController(IPupilPortalService portal, IOccupationDayInLifeReader days)
    {
        _portal = portal;
        _days = days;
    }

    [HttpGet("schools")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<PupilSchoolOptionDto>>> Schools(CancellationToken cancellationToken)
    {
        NoStore();
        return Ok(await _portal.ListSchoolsAsync(cancellationToken));
    }

    [HttpGet("schools/{schoolId:guid}/classes")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<PupilClassOptionDto>>> Classes(
        Guid schoolId,
        CancellationToken cancellationToken)
    {
        NoStore();
        var rows = await _portal.ListClassesAsync(schoolId, cancellationToken);
        return rows is null ? NotFound() : Ok(rows);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        [FromBody] PupilLoginRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var ua = Request.Headers.UserAgent.ToString();
        var (ok, error, status) = await _portal.LoginAsync(request, ip, ua, cancellationToken);
        if (ok is null)
        {
            return StatusCode(status, error);
        }

        var principal = _portal.CreatePrincipal(ok);
        await HttpContext.SignInAsync(
            PupilAuthDefaults.Scheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = false,
                AllowRefresh = true,
                ExpiresUtc = null
            });

        return Ok(ok);
    }

    [HttpGet("progress")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> Progress(CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.GetProgressAsync(User, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPut("progress/journey-theme")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> SaveJourneyTheme(
        [FromBody] PupilJourneyThemeRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.SaveJourneyThemeAsync(User, request.Key, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPut("progress/answers/{itemId}")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> SaveAnswer(
        string itemId,
        [FromBody] PupilAnswerRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.SaveAnswerAsync(User, itemId, request.Value, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPost("progress/g78v3-review-offer")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> G78V3ReviewOffer(
        [FromBody] PupilG78V3ReviewChoiceRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.RespondG78V3ReviewOfferAsync(User, request.Accept, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPut("progress/vakscores")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> SaveVakScores(
        [FromBody] PupilVakScoresRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.SaveVakScoresAsync(User, request, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPut("progress/chips")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> SaveChips(
        [FromBody] PupilChipsRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.SaveChipsAsync(User, request, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPut("progress/puzzles/{puzzleKey}")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> SavePuzzle(
        string puzzleKey,
        [FromBody] PupilPuzzleRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.SavePuzzleAsync(User, puzzleKey, request, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpGet("result")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> Result(CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.GetResultAsync(User, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPut("dreamjob")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> DreamJob(
        [FromBody] PupilDreamJobRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.SaveDreamJobAsync(User, request.Key, request.DisplayTitle, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpGet("vo-passport")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> GetVoPassport(CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.GetVoPassportAsync(User, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPut("vo-passport")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> SaveVoPassport(
        [FromBody] PupilVoPassportSaveRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.SaveVoPassportAsync(User, request, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpGet("occupation-day-in-life/{escoId:guid}")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> OccupationDay(
        Guid escoId,
        [FromQuery] string? lang,
        CancellationToken cancellationToken)
    {
        NoStore();
        var id = escoId.ToString("D");
        if (OccupationCatalog.Shared.Get(id) is null)
        {
            return NotFound(new { message = "Dit beroep kennen we niet." });
        }

        var response = await OccupationDayInLifeQuery.ToResponseAsync(_days, id, lang, cancellationToken);
        return Ok(OccupationDayInLifeController.ToClient(response));
    }

    [HttpGet("passport/g78")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> G78Passport(
        [FromQuery] string? naam,
        [FromQuery] string? lang,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.GetG78PassportWebAsync(User, naam, lang, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpGet("~/leerling/pdf")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> Pdf(
        [FromQuery] string? naam,
        [FromQuery] string? lang,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (bytes, fileName, error, status) = await _portal.BuildPdfAsync(User, naam, lang, cancellationToken);
        if (bytes is null)
        {
            return StatusCode(status, error);
        }

        return File(bytes, "application/pdf", fileName);
    }

    [HttpGet("feedback/form")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> FeedbackForm(CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.GetG78FeedbackFormAsync(User, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPost("feedback")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> FeedbackSubmit(
        [FromBody] PupilG78FeedbackSubmitRequest request,
        CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.SubmitG78FeedbackAsync(User, request, explicitSkip: false, cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPost("feedback/skip")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> FeedbackSkip(CancellationToken cancellationToken)
    {
        NoStore();
        var (ok, error, status) = await _portal.SubmitG78FeedbackAsync(
            User,
            new PupilG78FeedbackSubmitRequest(null, null, null, null, null),
            explicitSkip: true,
            cancellationToken);
        return ok is null ? StatusCode(status, error) : Ok(ok);
    }

    [HttpPost("logout")]
    [Authorize(Policy = JobsyPolicies.PupilSession)]
    public async Task<IActionResult> Logout()
    {
        NoStore();
        await HttpContext.SignOutAsync(PupilAuthDefaults.Scheme);
        return Ok(new { ok = true });
    }

    private void NoStore() => Response.Headers.CacheControl = "no-store";
}
