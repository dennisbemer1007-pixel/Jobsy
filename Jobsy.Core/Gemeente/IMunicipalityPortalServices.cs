using Jobsy.Core.Contracts.Gemeente;

namespace Jobsy.Core.Gemeente;

public interface IMunicipalityScopeService
{
    Task<Guid> RequireMunicipalityIdForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}

public interface IMunicipalityDashboardService
{
    Task<MunicipalityDashboardDto> GetDashboardAsync(
        Guid municipalityId,
        MunicipalityAudience audience,
        string? regioId,
        string? schoolId,
        string? kern,
        string? group,
        string? period,
        DateOnly? periodFrom,
        DateOnly? periodTo,
        CancellationToken cancellationToken = default);
}

public interface IMunicipalitySchoolPortalService
{
    Task<MunicipalitySchoolsPageDto> GetSchoolsPageAsync(
        Guid municipalityId,
        CancellationToken cancellationToken = default);

    Task<Guid> CreateSchoolAndInviteDirectorAsync(
        Guid municipalityId,
        Guid actorUserId,
        MunicipalityCreateSchoolRequest request,
        CancellationToken cancellationToken = default);
}

public interface IMunicipalityVacancyService
{
    Task<MunicipalityVacancyListDto> GetListAsync(Guid municipalityId, CancellationToken cancellationToken = default);

    Task<Guid> SaveVacancyAsync(
        Guid municipalityId,
        Guid actorUserId,
        MunicipalityVacancyDraftRequest request,
        CancellationToken cancellationToken = default);
}

public interface IMunicipalityAdminService
{
    Task<IReadOnlyList<AdminMunicipalityDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<AdminMunicipalityDto> CreateAsync(AdminCreateMunicipalityRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminMunicipalitySchoolLinkDto>> GetSchoolLinksAsync(Guid municipalityId, CancellationToken cancellationToken = default);
    Task SetSchoolLinksAsync(Guid municipalityId, AdminSetMunicipalitySchoolLinksRequest request, CancellationToken cancellationToken = default);
    Task<Guid> CreateUserAsync(Guid municipalityId, AdminCreateMunicipalityUserRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminMunicipalityRegionDto>> GetRegionsAsync(Guid municipalityId, CancellationToken cancellationToken = default);
    Task SetRegionsAsync(Guid municipalityId, AdminSetMunicipalityRegionsRequest request, CancellationToken cancellationToken = default);
}
