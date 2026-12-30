using Jobsy.Core.Contracts.Gemeente;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public async Task<MunicipalityDashboardDto?> GetMunicipalityDashboardAsync(
        string audience = "samen",
        string? regioId = null,
        string? schoolId = null,
        string? kern = null,
        string? group = null,
        string? period = null,
        DateOnly? periodFrom = null,
        DateOnly? periodTo = null,
        CancellationToken ct = default)
    {
        var query = new List<string> { $"audience={Uri.EscapeDataString(audience)}" };
        if (!string.IsNullOrWhiteSpace(regioId))
        {
            query.Add($"regioId={Uri.EscapeDataString(regioId)}");
        }

        if (!string.IsNullOrWhiteSpace(schoolId))
        {
            query.Add($"schoolId={Uri.EscapeDataString(schoolId)}");
        }

        if (!string.IsNullOrWhiteSpace(kern))
        {
            query.Add($"kern={Uri.EscapeDataString(kern)}");
        }

        if (!string.IsNullOrWhiteSpace(group))
        {
            query.Add($"group={Uri.EscapeDataString(group)}");
        }

        if (!string.IsNullOrWhiteSpace(period))
        {
            query.Add($"period={Uri.EscapeDataString(period)}");
        }

        if (periodFrom is not null)
        {
            query.Add($"periodFrom={periodFrom:yyyy-MM-dd}");
        }

        if (periodTo is not null)
        {
            query.Add($"periodTo={periodTo:yyyy-MM-dd}");
        }

        var url = "api/municipality/dashboard?" + string.Join('&', query);
        return await GetApiJsonAsync<MunicipalityDashboardDto>(url, ct);
    }

    public async Task<MunicipalityVacancyListDto?> GetMunicipalityVacanciesAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<MunicipalityVacancyListDto>("api/municipality/vacatures", ct);

    public async Task<MunicipalitySchoolsPageDto?> GetMunicipalitySchoolsAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<MunicipalitySchoolsPageDto>("api/municipality/scholen", ct);

    public async Task<Guid?> CreateMunicipalitySchoolAsync(
        MunicipalityCreateSchoolRequest request,
        CancellationToken ct = default)
    {
        var response = await PostApiJsonAsync("api/municipality/scholen", request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ActionError(body));
        }

        var payload = await ReadApiJsonAsync<SaveSchoolResponse>(response.Content, ct);
        return payload?.SchoolId;
    }

    private sealed record SaveSchoolResponse(Guid SchoolId);

    public async Task<Guid?> SaveMunicipalityVacancyAsync(
        MunicipalityVacancyDraftRequest request,
        CancellationToken ct = default)
    {
        var response = await PostApiJsonAsync("api/municipality/vacatures", request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ActionError(body));
        }

        var payload = await ReadApiJsonAsync<SaveVacancyResponse>(response.Content, ct);
        return payload?.Id;
    }

    private sealed record SaveVacancyResponse(Guid Id);
}
