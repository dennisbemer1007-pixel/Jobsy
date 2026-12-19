using System.Net.Http.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen.PupilPassport;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public async Task<PupilG78PassportWebDto?> GetParentG78PassportAsync(
        string? language = null,
        CancellationToken ct = default)
    {
        var query = string.IsNullOrWhiteSpace(language)
            ? ""
            : $"?lang={Uri.EscapeDataString(language)}";
        return await GetApiJsonAsync<PupilG78PassportWebDto>($"api/parent/passport/g78{query}", ct);
    }

    public async Task<(byte[]? Bytes, string? FileName, int StatusCode)> GetParentPassportPdfAsync(
        string? query,
        CancellationToken ct = default)
    {
        var path = string.IsNullOrEmpty(query) ? "/ouder/pdf" : $"/ouder/pdf{query}";
        using var response = await _http.GetAsync(path, ct);
        if (!response.IsSuccessStatusCode)
        {
            return (null, null, (int)response.StatusCode);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? "lobsy-dna-paspoort.pdf";
        return (bytes, fileName, (int)response.StatusCode);
    }

    public async Task<(byte[]? Bytes, string? FileName, int StatusCode)> GetParentAnswersPdfAsync(
        string? query,
        CancellationToken ct = default)
    {
        var path = string.IsNullOrEmpty(query) ? "/ouder/antwoorden/pdf" : $"/ouder/antwoorden/pdf{query}";
        using var response = await _http.GetAsync(path, ct);
        if (!response.IsSuccessStatusCode)
        {
            return (null, null, (int)response.StatusCode);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? "lobsy-testantwoorden.pdf";
        return (bytes, fileName, (int)response.StatusCode);
    }

    public async Task<ParentQuestionnaireQuestionDto?> GetParentQuestionnaireQuestionAsync(
        int displayNumber,
        string? language = null,
        CancellationToken ct = default)
    {
        var query = string.IsNullOrWhiteSpace(language)
            ? $"?displayNumber={displayNumber}"
            : $"?displayNumber={displayNumber}&lang={Uri.EscapeDataString(language)}";
        return await GetApiJsonAsync<ParentQuestionnaireQuestionDto>(
            $"api/parent/passport/parent-questionnaire/question{query}",
            ct);
    }

    public async Task<(bool Ok, int StatusCode)> SaveParentQuestionnaireAnswerAsync(
        int displayNumber,
        int answer,
        CancellationToken ct = default)
    {
        using var response = await _http.PutAsJsonAsync(
            $"api/parent/passport/parent-questionnaire/question/{displayNumber}",
            new ParentQuestionnaireAnswerRequest(answer),
            ct);
        return (response.IsSuccessStatusCode, (int)response.StatusCode);
    }

    public async Task<ParentQuestionnaireComparisonPortalDto?> GetParentQuestionnaireComparisonAsync(
        string? displayName,
        string? language = null,
        CancellationToken ct = default)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(displayName))
        {
            parts.Add($"displayName={Uri.EscapeDataString(displayName)}");
        }

        if (!string.IsNullOrWhiteSpace(language))
        {
            parts.Add($"lang={Uri.EscapeDataString(language)}");
        }

        var query = parts.Count == 0 ? "" : "?" + string.Join('&', parts);
        return await GetApiJsonAsync<ParentQuestionnaireComparisonPortalDto>(
            $"api/parent/passport/parent-questionnaire/comparison{query}",
            ct);
    }

    public async Task RestartParentQuestionnaireAsync(CancellationToken ct = default)
    {
        using var response = await _http.PostAsync("api/parent/passport/parent-questionnaire/restart", null, ct);
        response.EnsureSuccessStatusCode();
    }
}
