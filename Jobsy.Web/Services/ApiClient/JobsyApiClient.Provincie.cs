using Jobsy.Core.Contracts.Gemeente;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    /// <param name="municipalityId">A linked gemeente to look at, or null for the whole province.</param>
    public Task<ProvinceDashboardDto?> GetProvinceDashboardAsync(Guid? municipalityId, ProvinceDashboardQuery query, CancellationToken ct = default)
    {
        var parts = new List<string> { $"tab={Uri.EscapeDataString(query.Tab)}" };
        void Add(string key, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                parts.Add($"{key}={Uri.EscapeDataString(value)}");
            }
        }

        Add("periode", query.Period);
        Add("van", query.FromMonth);
        Add("tot", query.ToMonth);
        Add("vergelijk", query.Compare);
        Add("test", query.Test);
        Add("soort", query.VacancyKind);
        Add("sector", query.Sector);
        var path = municipalityId is { } id ? $"api/province/gemeenten/{id}/dashboard" : "api/province/dashboard";
        return GetApiJsonAsync<ProvinceDashboardDto>(path + "?" + string.Join('&', parts), ct);
    }

    public Task<ProvinceGemeentenPageDto?> GetProvinceGemeentenAsync(CancellationToken ct = default)
        => GetApiJsonAsync<ProvinceGemeentenPageDto>("api/province/gemeenten", ct);

    public async Task<IReadOnlyList<AdminProvinceDto>> GetAdminProvincesAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<List<AdminProvinceDto>>("api/admin/provincies", ct) ?? [];

    public Task<AdminProvinceDetailDto?> GetAdminProvinceAsync(Guid id, CancellationToken ct = default)
        => GetApiJsonAsync<AdminProvinceDetailDto>($"api/admin/provincies/{id}", ct);

    public Task<AdminProvinceDto> CreateAdminProvinceAsync(AdminCreateProvinceRequest request, CancellationToken ct = default)
        => PostGemeenteAsync<AdminProvinceDto>("api/admin/provincies", request, ct);

    public Task<MunicipalityActionResultDto> LinkAdminProvinceGemeenteAsync(Guid id, Guid municipalityId, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/admin/provincies/{id}/gemeenten", new AdminProvinceLinkRequest(municipalityId), ct);

    public async Task UnlinkAdminProvinceGemeenteAsync(Guid id, Guid municipalityId, CancellationToken ct = default)
        => await EnsureGemeenteOkAsync(await _http.DeleteAsync($"api/admin/provincies/{id}/gemeenten/{municipalityId}", ct), ct);

    public Task<MunicipalityActionResultDto> CreateAdminProvinceUserAsync(Guid id, AdminCreateMunicipalityUserRequest request, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/admin/provincies/{id}/gebruikers", request, ct);

    public Task<AdminMunicipalityDemoDto?> GetAdminProvinceDemoAsync(Guid id, CancellationToken ct = default)
        => GetApiJsonAsync<AdminMunicipalityDemoDto>($"api/admin/provincies/{id}/demo", ct);

    public Task<MunicipalityActionResultDto> ResetAdminProvinceDemoAsync(Guid id, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/admin/provincies/{id}/demo-opnieuw-vullen", new { }, ct);
}
