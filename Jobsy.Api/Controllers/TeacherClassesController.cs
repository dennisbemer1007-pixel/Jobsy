using Jobsy.Api.Security;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Api.Controllers;

/// <summary>
/// Teacher (and assigned SchoolAdmin per D2) endpoints. Unassigned class → 404.
/// </summary>
[ApiController]
[Route("api/teacher/classes")]
[Authorize(Policy = JobsyPolicies.RequireSchoolStaff)]
[SchoolsFeatureGate]
public sealed class TeacherClassesController : ControllerBase
{
    private readonly ITeacherPortalService _portal;

    public TeacherClassesController(ITeacherPortalService portal) => _portal = portal;

    [HttpGet("~/api/teacher/classes")]
    public async Task<ActionResult<IReadOnlyList<TeacherAssignedClassDto>>> ListMine(
        CancellationToken cancellationToken)
    {
        var rows = await _portal.ListAssignedClassesAsync(User, cancellationToken);
        return Ok(rows);
    }

    [HttpGet("{classId:guid}/overview")]
    public async Task<ActionResult<TeacherClassOverviewDto>> Overview(
        Guid classId,
        CancellationToken cancellationToken)
    {
        var dto = await _portal.GetOverviewAsync(User, classId, cancellationToken);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet("{classId:guid}/codes")]
    public async Task<ActionResult<IReadOnlyList<TeacherCodeRowDto>>> Codes(
        Guid classId,
        CancellationToken cancellationToken)
    {
        var rows = await _portal.ListCodesAsync(User, classId, cancellationToken);
        return rows is null ? NotFound() : Ok(rows);
    }

    [HttpPost("{classId:guid}/codes")]
    public async Task<ActionResult<SchoolPortalClassDetailDto>> AddCodes(
        Guid classId,
        [FromBody] AddCodesRequest request,
        CancellationToken cancellationToken)
    {
        var (detail, error) = await _portal.AddCodesAsync(User, classId, request.Count, cancellationToken);
        if (error == "not_found")
        {
            return NotFound();
        }

        if (!string.IsNullOrEmpty(error))
        {
            return BadRequest(new { message = error });
        }

        if (detail is null)
        {
            return NotFound();
        }

        return Ok(detail);
    }

    [HttpGet("{classId:guid}/group")]
    public async Task<ActionResult<TeacherGroupInsightsDto>> Group(
        Guid classId,
        CancellationToken cancellationToken)
    {
        var dto = await _portal.GetGroupAsync(User, classId, cancellationToken);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet("{classId:guid}/dreamjobs")]
    public async Task<ActionResult<TeacherDreamJobsDto>> DreamJobs(
        Guid classId,
        CancellationToken cancellationToken)
    {
        var dto = await _portal.GetDreamJobsAsync(User, classId, cancellationToken);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet("{classId:guid}/codes/{codeId:guid}")]
    public async Task<ActionResult<TeacherCodeDetailDto>> CodeDetail(
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken)
    {
        var dto = await _portal.GetCodeDetailAsync(User, classId, codeId, cancellationToken);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost("{classId:guid}/codes/{codeId:guid}/groep78-redo")]
    public async Task<IActionResult> RedoGroep78Pupil(
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken)
    {
        var (ok, error) = await _portal.RedoGroep78PupilAsync(User, classId, codeId, cancellationToken);
        if (error == "not_found")
        {
            return NotFound();
        }

        return ok ? NoContent() : BadRequest();
    }

    [HttpGet("{classId:guid}/codes/{codeId:guid}/passport/g78")]
    public async Task<ActionResult<PupilG78PassportWebDto>> G78Passport(
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken)
    {
        var dto = await _portal.GetG78PassportWebForCodeAsync(User, classId, codeId, cancellationToken);
        Response.Headers.CacheControl = "no-store";
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet("{classId:guid}/codes/{codeId:guid}/report.pdf")]
    public async Task<IActionResult> ReportPdf(
        Guid classId,
        Guid codeId,
        [FromQuery] string? confirmed,
        CancellationToken cancellationToken)
    {
        var exportConfirmed = string.Equals(confirmed, "1", StringComparison.Ordinal);
        var (bytes, fileName, error) = await _portal.BuildPupilReportPdfAsync(
            User, classId, codeId, exportConfirmed, cancellationToken);
        if (error == "confirmation_required")
        {
            return BadRequest();
        }

        if (error == "not_found" || bytes is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(bytes, "application/pdf", fileName);
    }

    [HttpPost("{classId:guid}/codes/{codeId:guid}/replace")]
    public async Task<ActionResult<SchoolPortalCodeRowDto>> ReplaceCode(
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken)
    {
        var (row, error) = await _portal.ReplaceCodeAsync(User, classId, codeId, cancellationToken);
        if (error == "not_found" || row is null)
        {
            return NotFound();
        }

        return Ok(row);
    }

    [HttpPost("{classId:guid}/test-window")]
    public async Task<ActionResult<SchoolPortalClassDetailDto>> TestWindow(
        Guid classId,
        [FromBody] TestWindowRequest request,
        CancellationToken cancellationToken)
    {
        var (detail, error, code) = await _portal.SetTestWindowAsync(
            User, classId, request.Action, request.ClosesOn, cancellationToken);
        if (code == "not_found")
        {
            return NotFound();
        }

        if (code is "processor_agreement_missing" or "parental_info_missing")
        {
            return Conflict(new
            {
                error = code,
                message = error
            });
        }

        if (detail is null)
        {
            return BadRequest(new { error = code ?? "validation", message = error });
        }

        return Ok(detail);
    }

    [HttpGet("{classId:guid}/codelist.pdf")]
    public async Task<IActionResult> CodeListPdf(
        Guid classId,
        [FromQuery] string? confirmed,
        CancellationToken cancellationToken)
    {
        var exportConfirmed = string.Equals(confirmed, "1", StringComparison.Ordinal);
        var (bytes, fileName, error) = await _portal.BuildCodeListPdfAsync(
            User, classId, exportConfirmed, cancellationToken);
        if (error == "confirmation_required")
        {
            return BadRequest();
        }

        if (error == "not_found" || bytes is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(bytes, "application/pdf", fileName);
    }

    [HttpGet("{classId:guid}/ouderstrookjes.pdf")]
    public async Task<IActionResult> OuderstrookjesPdf(
        Guid classId,
        [FromQuery] string? confirmed,
        CancellationToken cancellationToken)
    {
        var exportConfirmed = string.Equals(confirmed, "1", StringComparison.Ordinal);
        var (bytes, fileName, error) = await _portal.BuildOuderstrookjesPdfAsync(
            User, classId, exportConfirmed, cancellationToken);
        if (error == "confirmation_required")
        {
            return BadRequest();
        }

        if (error == "not_found" || bytes is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(bytes, "application/pdf", fileName);
    }

    [HttpGet("{classId:guid}/codes/{codeId:guid}/ouderstrookje.pdf")]
    public async Task<IActionResult> SingleOuderstrookjePdf(
        Guid classId,
        Guid codeId,
        [FromQuery] string? confirmed,
        CancellationToken cancellationToken)
    {
        var exportConfirmed = string.Equals(confirmed, "1", StringComparison.Ordinal);
        var (bytes, fileName, error) = await _portal.BuildSingleOuderstrookjePdfAsync(
            User, classId, codeId, exportConfirmed, cancellationToken);
        if (error == "confirmation_required")
        {
            return BadRequest();
        }

        if (error == "not_found" || bytes is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(bytes, "application/pdf", fileName);
    }

    [HttpPost("{classId:guid}/codes/{codeId:guid}/parent-code/reset")]
    public async Task<IActionResult> ResetParentCode(
        Guid classId,
        Guid codeId,
        CancellationToken cancellationToken)
    {
        var (ok, error) = await _portal.ResetParentCodeAsync(User, classId, codeId, cancellationToken);
        if (error == "not_found" || !ok)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("{classId:guid}/codelist.csv")]
    public async Task<IActionResult> CodeListCsv(
        Guid classId,
        [FromQuery] string? confirmed,
        CancellationToken cancellationToken)
    {
        var exportConfirmed = string.Equals(confirmed, "1", StringComparison.Ordinal);
        var (bytes, fileName, error) = await _portal.BuildCodeListCsvAsync(
            User, classId, exportConfirmed, cancellationToken);
        if (error == "confirmation_required")
        {
            return BadRequest();
        }

        if (error == "not_found" || bytes is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(bytes, "text/csv; charset=utf-8", fileName);
    }

    [HttpGet("{classId:guid}/alle-paspoorten.pdf")]
    public async Task<IActionResult> AllPassportsPdf(
        Guid classId,
        [FromQuery] string? confirmed,
        CancellationToken cancellationToken)
    {
        var exportConfirmed = string.Equals(confirmed, "1", StringComparison.Ordinal);
        var (bytes, fileName, error) = await _portal.BuildAllPassportsPdfAsync(
            User, classId, exportConfirmed, cancellationToken);
        if (error == "confirmation_required")
        {
            return BadRequest();
        }

        if (error == "not_found" || bytes is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(bytes, "application/pdf", fileName);
    }

    [HttpGet("{classId:guid}/klasoverzicht.csv")]
    public async Task<IActionResult> ClassOverviewCsv(
        Guid classId,
        [FromQuery] string? confirmed,
        CancellationToken cancellationToken)
    {
        var exportConfirmed = string.Equals(confirmed, "1", StringComparison.Ordinal);
        var (bytes, fileName, error) = await _portal.BuildClassOverviewCsvAsync(
            User, classId, exportConfirmed, cancellationToken);
        if (error == "confirmation_required")
        {
            return BadRequest();
        }

        if (error == "not_found" || bytes is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(bytes, "text/csv; charset=utf-8", fileName);
    }

    [HttpGet("{classId:guid}/groepsbeeld.pdf")]
    public async Task<IActionResult> GroupInsightsPdf(
        Guid classId,
        [FromQuery] string? confirmed,
        CancellationToken cancellationToken)
    {
        var exportConfirmed = string.Equals(confirmed, "1", StringComparison.Ordinal);
        var (bytes, fileName, error) = await _portal.BuildGroupInsightsPdfAsync(
            User, classId, exportConfirmed, cancellationToken);
        if (error == "confirmation_required")
        {
            return BadRequest();
        }

        if (error == "group_locked")
        {
            return Conflict();
        }

        if (error == "not_found" || bytes is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "no-store";
        return File(bytes, "application/pdf", fileName);
    }

    [HttpPost("{classId:guid}/login-pause/clear")]
    public async Task<IActionResult> ClearLoginPause(
        Guid classId,
        [FromServices] IPupilPortalService pupilPortal,
        CancellationToken cancellationToken)
    {
        var (ok, error, status) = await pupilPortal.ClearLoginPauseAsync(User, classId, cancellationToken);
        if (!ok)
        {
            return StatusCode(status, error);
        }

        Response.Headers.CacheControl = "no-store";
        return Ok(new { ok = true });
    }

    [HttpGet("{classId:guid}/mbo-hbo-progress")]
    public async Task<ActionResult<TeacherMboHboClassProgressDto>> MboHboProgress(
        Guid classId,
        [FromServices] IPupilMboHboPortalService mboHbo,
        CancellationToken cancellationToken)
    {
        var dto = await mboHbo.GetTeacherClassProgressAsync(User, classId, cancellationToken);
        return dto is null ? NotFound() : Ok(dto);
    }
}
