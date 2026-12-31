using System.Net.Http.Json;
using Jobsy.Core.Contracts.Gemeente;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public async Task<IReadOnlyList<AdminMunicipalityDto>> GetAdminMunicipalitiesAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<List<AdminMunicipalityDto>>("api/admin/gemeenten", ct) ?? [];

    public Task<AdminMunicipalityDetailDto?> GetAdminMunicipalityAsync(Guid id, CancellationToken ct = default)
        => GetApiJsonAsync<AdminMunicipalityDetailDto>($"api/admin/gemeenten/{id}", ct);

    public Task<AdminMunicipalityDto> CreateAdminMunicipalityAsync(AdminCreateMunicipalityRequest request, CancellationToken ct = default)
        => PostGemeenteAsync<AdminMunicipalityDto>("api/admin/gemeenten", request, ct);

    public async Task UpdateAdminMunicipalityAsync(Guid id, AdminUpdateMunicipalityRequest request, CancellationToken ct = default)
        => await EnsureGemeenteOkAsync(await _http.PutAsJsonAsync($"api/admin/gemeenten/{id}", request, ct), ct);

    public async Task SetAdminMunicipalityRegionsAsync(Guid id, AdminSetMunicipalityRegionsRequest request, CancellationToken ct = default)
        => await EnsureGemeenteOkAsync(await _http.PutAsJsonAsync($"api/admin/gemeenten/{id}/regios", request, ct), ct);

    public Task<MunicipalityActionResultDto> LinkAdminMunicipalitySchoolAsync(Guid id, AdminLinkSchoolRequest request, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/admin/gemeenten/{id}/scholen", request, ct);

    public async Task UnlinkAdminMunicipalitySchoolAsync(Guid id, Guid schoolId, CancellationToken ct = default)
        => await EnsureGemeenteOkAsync(await _http.DeleteAsync($"api/admin/gemeenten/{id}/scholen/{schoolId}", ct), ct);

    public Task<MunicipalityActionResultDto> CreateAdminMunicipalityUserAsync(Guid id, AdminCreateMunicipalityUserRequest request, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/admin/gemeenten/{id}/gebruikers", request, ct);

    public Task<AdminMunicipalityDemoDto?> GetAdminMunicipalityDemoAsync(Guid id, CancellationToken ct = default)
        => GetApiJsonAsync<AdminMunicipalityDemoDto>($"api/admin/gemeenten/{id}/demo", ct);

    public Task<MunicipalityActionResultDto> ResetAdminMunicipalityDemoAsync(Guid id, CancellationToken ct = default)
        => PostGemeenteAsync<MunicipalityActionResultDto>($"api/admin/gemeenten/{id}/demo-opnieuw-vullen", new { }, ct);

    private static async Task EnsureGemeenteOkAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw new ApiErrorException(
                ApiErrorException.Validation,
                (int)response.StatusCode,
                userMessage: ActionError(await response.Content.ReadAsStringAsync(ct)));
        }
    }
}
