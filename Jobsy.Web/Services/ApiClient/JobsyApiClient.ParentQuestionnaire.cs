using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public Task<ParentQuestionnaireStatusDto?> GetParentQuestionnaireStatusAsync(CancellationToken ct = default)
        => GetParentQuestionnaireAsync<ParentQuestionnaireStatusDto>("status", ct);

    public Task<ParentQuestionnaireQuestionDto?> GetParentQuestionnaireQuestionAsync(
        int number,
        string language,
        CancellationToken ct = default)
        => GetParentQuestionnaireAsync<ParentQuestionnaireQuestionDto>($"question/{number}?lang={Uri.EscapeDataString(language)}", ct);

    public Task<ParentQuestionnaireComparisonDto?> GetParentQuestionnaireComparisonAsync(
        string language,
        CancellationToken ct = default)
        => GetParentQuestionnaireAsync<ParentQuestionnaireComparisonDto>($"comparison?lang={Uri.EscapeDataString(language)}", ct);

    public async Task<ParentQuestionnaireStatusDto?> SaveParentQuestionnaireAnswerAsync(
        int number,
        int value,
        CancellationToken ct = default)
    {
        using var response = await PostApiJsonAsync(
            "api/parent/questionnaire/answer",
            new ParentQuestionnaireSaveRequest(number, value),
            ct);
        return response.IsSuccessStatusCode
            ? await ReadApiJsonAsync<ParentQuestionnaireStatusDto>(response.Content, ct)
            : null;
    }

    public async Task EraseParentQuestionnaireAsync(CancellationToken ct = default)
    {
        using var response = await _http.PostAsync("api/parent/questionnaire/erase", content: null, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<(byte[]? Bytes, string? FileName, int StatusCode)> GetParentConversationCardPdfAsync(
        string? query,
        CancellationToken ct = default)
    {
        using var response = await _http.GetAsync($"/ouder/gesprekskaart/pdf{query}", ct);
        if (!response.IsSuccessStatusCode)
        {
            return (null, null, (int)response.StatusCode);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "lobsy-gesprekskaart.pdf";
        return (bytes, fileName, (int)response.StatusCode);
    }

    /// <summary>The API answers 404 while the feature is off; that is a normal answer here, not an error.</summary>
    private async Task<T?> GetParentQuestionnaireAsync<T>(string path, CancellationToken ct)
        where T : class
    {
        using var response = await _http.GetAsync($"api/parent/questionnaire/{path}", ct);
        return response.IsSuccessStatusCode ? await ReadApiJsonAsync<T>(response.Content, ct) : null;
    }
}
