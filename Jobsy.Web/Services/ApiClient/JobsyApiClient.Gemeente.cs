using Jobsy.Core.Contracts.Gemeente;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public async Task<MunicipalityDashboardDto?> GetMunicipalityDashboardAsync(MunicipalityDashboardQuery query, CancellationToken ct = default)
    {
        var parts = new List<string> { $"tab={Uri.EscapeDataString(query.Tab)}" };
        void Add(string key, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                parts.Add($"{key}={Uri.EscapeDataString(value)}");
            }
        }

        Add("regio", query.RegionId?.ToString());
        Add("periode", query.Period);
        Add("van", query.FromMonth);
        Add("tot", query.ToMonth);
        Add("vergelijk", query.Compare);
        Add("school", query.SchoolId?.ToString());
        Add("test", query.Test);
        Add("soort", query.VacancyKind);
        Add("sector", query.Sector);
        return await GetApiJsonAsync<MunicipalityDashboardDto>("api/municipality/dashboard?" + string.Join('&', parts), ct);
    }

    public Task<MunicipalitySchoolsPageDto?> GetMunicipalitySchoolsAsync(CancellationToken ct = default)
        => GetApiJsonAsync<MunicipalitySchoolsPageDto>("api/municipality/scholen", ct);

    public Task<MunicipalityBrinCheckDto?> CheckMunicipalityBrinAsync(string code, CancellationToken ct = default)
        => GetApiJsonAsync<MunicipalityBrinCheckDto>("api/municipality/scholen/brin?code=" + Uri.EscapeDataString(code), ct);

    public Task<MunicipalityActionResultDto> AddMunicipalitySchoolAsync(MunicipalitySchoolRequest request, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>("api/municipality/scholen", request, ct);

    public Task<MunicipalityActionResultDto> ResendMunicipalitySchoolInviteAsync(Guid schoolId, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/municipality/scholen/{schoolId}/uitnodiging", new { }, ct);

    public Task<MunicipalityActionResultDto> ChangeMunicipalitySchoolDirectorAsync(Guid schoolId, MunicipalityDirectorRequest request, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/municipality/scholen/{schoolId}/directeur", request, ct);

    public Task<MunicipalityActionResultDto> UnlinkMunicipalitySchoolAsync(Guid schoolId, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/municipality/scholen/{schoolId}/ontkoppelen", new { }, ct);

    public Task<MunicipalityVacanciesPageDto?> GetMunicipalityVacanciesAsync(CancellationToken ct = default)
        => GetApiJsonAsync<MunicipalityVacanciesPageDto>("api/municipality/vacatures", ct);

    public Task<MunicipalityVacancyFormDto?> GetMunicipalityVacancyAsync(Guid id, CancellationToken ct = default)
        => GetApiJsonAsync<MunicipalityVacancyFormDto>($"api/municipality/vacatures/{id}", ct);

    public Task<MunicipalityVacancySaveResultDto> SaveMunicipalityVacancyAsync(MunicipalityVacancySaveRequest request, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityVacancySaveResultDto>("api/municipality/vacatures", request, ct);

    public Task<MunicipalityActionResultDto> CloseMunicipalityVacancyAsync(Guid id, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/municipality/vacatures/{id}/sluiten", new { }, ct);

    public Task<MunicipalityActionResultDto> ReopenMunicipalityVacancyAsync(Guid id, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/municipality/vacatures/{id}/heropenen", new { }, ct);

    public async Task<IReadOnlyList<SchoolMunicipalityConsentDto>> GetSchoolMunicipalityConsentAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<List<SchoolMunicipalityConsentDto>>("api/school/gemeente-delen", ct) ?? [];

    public Task<MunicipalityActionResultDto> DecideSchoolMunicipalityConsentAsync(SchoolMunicipalityConsentRequest request, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>("api/school/gemeente-delen", request, ct);

    private async Task<T> PostGemeenteAsync<T>(string url, object body, CancellationToken ct)
        where T : class
    {
        var response = await PostApiJsonAsync(url, body, ct);
        if (!response.IsSuccessStatusCode)
        {
            var text = await response.Content.ReadAsStringAsync(ct);
            throw new ApiErrorException(ApiErrorException.Validation, (int)response.StatusCode, userMessage: ActionError(text));
        }

        return await ReadApiJsonAsync<T>(response.Content, ct)
               ?? throw new InvalidOperationException("Leeg antwoord.");
    }
}
