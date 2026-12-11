using System.Net.Http;
using System.Net.Http.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Microsoft.JSInterop;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public async Task<IReadOnlyList<TeacherAssignedClassDto>> GetTeacherClassesAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<List<TeacherAssignedClassDto>>("api/teacher/classes", ct) ?? [];

    public async Task<TeacherClassOverviewDto?> GetTeacherOverviewAsync(Guid classId, CancellationToken ct = default)
        => await GetApiJsonAsync<TeacherClassOverviewDto>($"api/teacher/classes/{classId}/overview", ct);

    public async Task<IReadOnlyList<TeacherCodeRowDto>> GetTeacherCodesAsync(Guid classId, CancellationToken ct = default)
        => await GetApiJsonAsync<List<TeacherCodeRowDto>>($"api/teacher/classes/{classId}/codes", ct) ?? [];

    public async Task<SchoolPortalClassDetailDto?> AddTeacherCodesAsync(
        Guid classId,
        int count,
        CancellationToken ct = default)
    {
        var response = await PostApiJsonAsync(
            $"api/teacher/classes/{classId}/codes",
            new AddCodesRequest(count),
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ActionError(body));
        }

        return await ReadApiJsonAsync<SchoolPortalClassDetailDto>(response.Content, ct);
    }

    public async Task<TeacherGroupInsightsDto?> GetTeacherGroupAsync(Guid classId, CancellationToken ct = default)
        => await GetApiJsonAsync<TeacherGroupInsightsDto>($"api/teacher/classes/{classId}/group", ct);

    public async Task<TeacherDreamJobsDto?> GetTeacherDreamJobsAsync(Guid classId, CancellationToken ct = default)
        => await GetApiJsonAsync<TeacherDreamJobsDto>($"api/teacher/classes/{classId}/dreamjobs", ct);

    public async Task<PupilG78PassportWebDto?> GetTeacherG78PassportAsync(
        Guid classId,
        Guid codeId,
        CancellationToken ct = default)
        => await GetApiJsonAsync<PupilG78PassportWebDto>(
            $"api/teacher/classes/{classId:D}/codes/{codeId:D}/passport/g78", ct);

    public async Task<TeacherCodeDetailDto?> GetTeacherCodeDetailAsync(
        Guid classId,
        Guid codeId,
        CancellationToken ct = default)
        => await GetApiJsonAsync<TeacherCodeDetailDto>($"api/teacher/classes/{classId}/codes/{codeId}", ct);

    public async Task<bool> RedoTeacherGroep78PupilAsync(Guid classId, Guid codeId, CancellationToken ct = default)
    {
        using var response = await _http.PostAsync(
            $"api/teacher/classes/{classId:D}/codes/{codeId:D}/groep78-redo",
            null,
            ct);
        return response.IsSuccessStatusCode;
    }

    public async Task<SchoolPortalCodeRowDto?> ReplaceTeacherCodeAsync(
        Guid classId,
        Guid codeId,
        CancellationToken ct = default)
    {
        var response = await _http.PostAsync(
            $"api/teacher/classes/{classId}/codes/{codeId}/replace", null, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ActionError(body));
        }

        return await ReadApiJsonAsync<SchoolPortalCodeRowDto>(response.Content, ct);
    }

    public async Task<SchoolPortalClassDetailDto?> SetTeacherTestWindowAsync(
        Guid classId,
        string action,
        DateOnly? closesOn = null,
        CancellationToken ct = default)
    {
        var response = await PostApiJsonAsync(
            $"api/teacher/classes/{classId}/test-window",
            new TestWindowRequest(action, closesOn),
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ActionError(body));
        }

        return await ReadApiJsonAsync<SchoolPortalClassDetailDto>(response.Content, ct);
    }

    public Task DownloadTeacherCodeListPdfAsync(IJSRuntime js, Guid classId, CancellationToken ct = default)
        => DownloadNamedFileAsync($"api/teacher/classes/{classId}/codelist.pdf", js, "codelijst.pdf", ct);

    public Task DownloadTeacherCodeListCsvAsync(IJSRuntime js, Guid classId, CancellationToken ct = default)
        => DownloadNamedFileAsync($"api/teacher/classes/{classId}/codelist.csv", js, "codelijst.csv", ct);

    public Task<HttpResponseMessage> GetTeacherCodeListFileAsync(
        Guid classId,
        string extension,
        CancellationToken ct = default)
        => _http.GetAsync(
            $"api/teacher/classes/{classId:D}/codelist.{extension}?confirmed=1",
            HttpCompletionOption.ResponseHeadersRead,
            ct);

    public Task<HttpResponseMessage> GetTeacherHandleidingPdfAsync(CancellationToken ct = default)
        => _http.GetAsync("api/teacher/handleiding.pdf", HttpCompletionOption.ResponseHeadersRead, ct);

    public Task<HttpResponseMessage> GetTeacherOuderstrookjeFileAsync(
        Guid classId,
        Guid? codeId,
        CancellationToken ct = default)
    {
        var path = codeId is Guid cid
            ? $"api/teacher/classes/{classId:D}/codes/{cid:D}/ouderstrookje.pdf?confirmed=1"
            : $"api/teacher/classes/{classId:D}/ouderstrookjes.pdf?confirmed=1";
        return _http.GetAsync(path, HttpCompletionOption.ResponseHeadersRead, ct);
    }

    public Task<HttpResponseMessage> PostTeacherParentCodeResetAsync(
        Guid classId,
        Guid codeId,
        CancellationToken ct = default)
        => _http.PostAsync(
            $"api/teacher/classes/{classId:D}/codes/{codeId:D}/parent-code/reset",
            content: null,
            ct);

    public Task<HttpResponseMessage> GetTeacherPupilReportFileAsync(
        Guid classId,
        Guid codeId,
        CancellationToken ct = default)
        => _http.GetAsync(
            $"api/teacher/classes/{classId:D}/codes/{codeId:D}/report.pdf?confirmed=1",
            HttpCompletionOption.ResponseHeadersRead,
            ct);

    public Task<HttpResponseMessage> GetTeacherExportFileAsync(
        Guid classId,
        string fileName,
        CancellationToken ct = default)
        => _http.GetAsync(
            $"api/teacher/classes/{classId:D}/{fileName}?confirmed=1",
            HttpCompletionOption.ResponseHeadersRead,
            ct);

    public async Task DownloadTeacherPupilReportPdfAsync(
        IJSRuntime js,
        Guid classId,
        Guid codeId,
        string className,
        CancellationToken ct = default)
    {
        var response = await _http.GetAsync(
            $"api/teacher/classes/{classId}/codes/{codeId}/report.pdf", ct);
        response.EnsureSuccessStatusCode();
        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var safe = new string((className ?? "klas")
            .Select(c => c is ' ' or '/' or '.' or '+' ? '-' : c)
            .Where(c => char.IsLetterOrDigit(c) || c is '-' or '_')
            .ToArray()).Trim('-');
        if (string.IsNullOrWhiteSpace(safe))
        {
            safe = "klas";
        }

        await SendBrowserDownloadAsync(
            js,
            $"lobsy-ontdekkingsreis-{safe.ToLowerInvariant()}.pdf",
            Convert.ToBase64String(bytes),
            "application/pdf");
    }
}
