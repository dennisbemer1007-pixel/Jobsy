using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public Task<ParentQuestionnaireStatusDto?> GetParentQuestionnaireStatusAsync(CancellationToken ct = default)
        => GetApiJsonAsync<ParentQuestionnaireStatusDto>("api/parent/questionnaire/status", ct);

    public Task<ParentQuestionnaireQuestionDto?> GetParentQuestionnaireQuestionAsync(
        string? itemId,
        string? lang,
        string? childName,
        CancellationToken ct = default)
    {
        var qs = BuildParentQuestionnaireQuery(itemId, lang, childName);
        return GetApiJsonAsync<ParentQuestionnaireQuestionDto>($"api/parent/questionnaire/question{qs}", ct);
    }

    public Task<ParentQuestionnaireComparisonDto?> GetParentQuestionnaireComparisonAsync(
        string? lang,
        string? childName,
        CancellationToken ct = default)
    {
        var qs = BuildParentQuestionnaireQuery(null, lang, childName);
        return GetApiJsonAsync<ParentQuestionnaireComparisonDto>($"api/parent/questionnaire/comparison{qs}", ct);
    }

    public async Task<bool> SaveParentQuestionnaireAnswerAsync(
        string itemId,
        int value,
        CancellationToken ct = default)
    {
        using var response = await PostApiJsonAsync(
            "api/parent/questionnaire/answer",
            new ParentQuestionnaireSaveRequest(itemId, value),
            ct);
        return response.IsSuccessStatusCode;
    }

    public async Task<(byte[]? Bytes, string? FileName, int StatusCode)> GetParentConversationPdfAsync(
        string? query,
        CancellationToken ct = default)
    {
        var path = string.IsNullOrEmpty(query) ? "/ouder/gesprekskaart/pdf" : $"/ouder/gesprekskaart/pdf{query}";
        using var response = await _http.GetAsync(path, ct);
        if (!response.IsSuccessStatusCode)
        {
            return (null, null, (int)response.StatusCode);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "gesprekskaart.pdf";
        return (bytes, fileName, (int)response.StatusCode);
    }

    private static string BuildParentQuestionnaireQuery(string? itemId, string? lang, string? childName)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(itemId))
        {
            parts.Add($"itemId={Uri.EscapeDataString(itemId)}");
        }

        if (!string.IsNullOrWhiteSpace(lang))
        {
            parts.Add($"lang={Uri.EscapeDataString(lang)}");
        }

        if (!string.IsNullOrWhiteSpace(childName))
        {
            parts.Add($"childName={Uri.EscapeDataString(childName)}");
        }

        return parts.Count == 0 ? "" : "?" + string.Join("&", parts);
    }
}
