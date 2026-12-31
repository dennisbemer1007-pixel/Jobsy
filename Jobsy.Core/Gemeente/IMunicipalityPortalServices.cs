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
        MunicipalityDashboardQuery query,
        CancellationToken cancellationToken = default);
}

public interface IMunicipalitySchoolPortalService
{
    Task<MunicipalitySchoolsPageDto> GetSchoolsPageAsync(Guid municipalityId, CancellationToken cancellationToken = default);

    Task<MunicipalityBrinCheckDto> CheckBrinAsync(Guid municipalityId, string? brinCode, CancellationToken cancellationToken = default);

    Task<MunicipalityActionResultDto> AddOrLinkSchoolAsync(
        Guid municipalityId,
        Guid actorUserId,
        MunicipalitySchoolRequest request,
        CancellationToken cancellationToken = default);

    Task<MunicipalityActionResultDto> ResendInviteAsync(
        Guid municipalityId,
        Guid actorUserId,
        Guid schoolId,
        CancellationToken cancellationToken = default);

    Task<MunicipalityActionResultDto> ChangeDirectorAsync(
        Guid municipalityId,
        Guid actorUserId,
        Guid schoolId,
        MunicipalityDirectorRequest request,
        CancellationToken cancellationToken = default);

    Task<MunicipalityActionResultDto> UnlinkAsync(Guid municipalityId, Guid schoolId, CancellationToken cancellationToken = default);
}

public interface IMunicipalityVacancyService
{
    Task<MunicipalityVacanciesPageDto> GetPageAsync(Guid municipalityId, CancellationToken cancellationToken = default);

    Task<MunicipalityVacancyFormDto?> GetFormAsync(Guid municipalityId, Guid vacancyId, CancellationToken cancellationToken = default);

    Task<MunicipalityVacancySaveResultDto> SaveAsync(
        Guid municipalityId,
        Guid actorUserId,
        MunicipalityVacancySaveRequest request,
        CancellationToken cancellationToken = default);

    Task<MunicipalityActionResultDto> CloseAsync(Guid municipalityId, Guid vacancyId, CancellationToken cancellationToken = default);

    Task<MunicipalityActionResultDto> ReopenAsync(Guid municipalityId, Guid vacancyId, CancellationToken cancellationToken = default);
}

/// <summary>School side of the opt-in: the school decides itself whether its totals are shared.</summary>
public interface ISchoolMunicipalityConsentService
{
    Task<IReadOnlyList<SchoolMunicipalityConsentDto>> GetForSchoolAsync(Guid schoolId, CancellationToken cancellationToken = default);

    Task<MunicipalityActionResultDto> DecideAsync(
        Guid schoolId,
        Guid actorUserId,
        SchoolMunicipalityConsentRequest request,
        CancellationToken cancellationToken = default);
}

public interface IMunicipalityAdminService
{
    Task<IReadOnlyList<AdminMunicipalityDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<AdminMunicipalityDto> CreateAsync(AdminCreateMunicipalityRequest request, CancellationToken cancellationToken = default);
    Task<AdminMunicipalityDetailDto?> GetAsync(Guid municipalityId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid municipalityId, AdminUpdateMunicipalityRequest request, CancellationToken cancellationToken = default);
    Task SetRegionsAsync(Guid municipalityId, AdminSetMunicipalityRegionsRequest request, CancellationToken cancellationToken = default);
    Task<MunicipalityActionResultDto> LinkSchoolAsync(Guid municipalityId, AdminLinkSchoolRequest request, CancellationToken cancellationToken = default);
    Task UnlinkSchoolAsync(Guid municipalityId, Guid schoolId, CancellationToken cancellationToken = default);
    Task<MunicipalityActionResultDto> CreateUserAsync(Guid municipalityId, AdminCreateMunicipalityUserRequest request, CancellationToken cancellationToken = default);
}

public interface IMunicipalityDemoResetService
{
    Task<AdminMunicipalityDemoDto> GetStatusAsync(Guid municipalityId, CancellationToken cancellationToken = default);
    Task<MunicipalityActionResultDto> ResetAsync(Guid municipalityId, CancellationToken cancellationToken = default);
}

public static class MunicipalityConsentText
{
    public const string CurrentVersion = "v1.0";
}
