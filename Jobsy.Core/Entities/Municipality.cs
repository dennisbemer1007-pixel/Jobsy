using Jobsy.Core.ValueObjects;

namespace Jobsy.Core.Entities;

/// <summary>
/// Municipality (gemeente) organisation or area (e.g. a province-wide region). Vacancies use <see cref="CompanyId"/>; schools are linked separately.
/// </summary>
public class Municipality
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Employer company used for gemeente vacatures on the banenkaart.</summary>
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    /// <summary>Optional map centre; defaults to company location for candidate radius matching.</summary>
    public GeoPoint? CenterLocation { get; set; }

    /// <summary>Radius (km) around <see cref="CenterLocation"/> / company for adult candidate matching.</summary>
    public int MatchRadiusKm { get; set; } = 22;

    /// <summary>Maximum distance (km) from a kern centre for a home or vacancy location to belong to that kern.</summary>
    public int KernMaxDistanceKm { get; set; } = 8;

    /// <summary>E-mail of the HR employer account that handles applications on gemeente vacatures.</summary>
    public string? HrContactEmail { get; set; }

    /// <summary>JSON array of <c>DreamJobCatalog</c> keys the municipality follows as kansberoepen (max 10).</summary>
    public string OpportunityDreamJobKeysJson { get; set; } = "[]";

    public bool IsActive { get; set; } = true;

    /// <summary>Province whose dashboard counts this gemeente; set only by the Lobsy admin.</summary>
    public Guid? ProvinceId { get; set; }
    public Province? Province { get; set; }

    /// <summary>Function of the contact person (never a name), shown to the province.</summary>
    public string? ContactFunction { get; set; }

    /// <summary>Version of the acceptatie demo data last seeded for this gemeente; null for real gemeenten.</summary>
    public string? DemoSeedVersion { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<MunicipalitySchoolLink> SchoolLinks { get; set; } = new List<MunicipalitySchoolLink>();
    public ICollection<MunicipalityRegion> Regions { get; set; } = new List<MunicipalityRegion>();
}

/// <summary>Links a school to a municipality. Statistics require explicit consent given by the school itself.</summary>
public class MunicipalitySchoolLink
{
    public Guid MunicipalityId { get; set; }
    public Municipality Municipality { get; set; } = null!;

    public Guid SchoolId { get; set; }

    /// <summary>True only while <see cref="ConsentStatus"/> is <see cref="MunicipalityConsentStatus.Granted"/>.</summary>
    public bool ShareStatisticsWithMunicipality { get; set; }

    public MunicipalityConsentStatus ConsentStatus { get; set; } = MunicipalityConsentStatus.Pending;
    public DateTime? ConsentDecidedAtUtc { get; set; }
    public Guid? ConsentDecidedByUserId { get; set; }
    public string? ConsentTextVersion { get; set; }

    /// <summary>Display label from gemeente onboarding (e.g. Basisschool).</summary>
    public string? SchoolKindLabel { get; set; }

    /// <summary>Deelgebied of the municipality the school belongs to.</summary>
    public Guid? RegionId { get; set; }

    /// <summary>Kern (place) of the school within its region.</summary>
    public string? PlaceName { get; set; }

    public string? DirectorName { get; set; }
    public string? DirectorEmail { get; set; }
    public DateTime? InvitedAtUtc { get; set; }

    /// <summary>
    /// True when this gemeente added the school to Lobsy through its portal. Only then may the gemeente
    /// (re)invite or change the director, and only while no director has accepted or logged in.
    /// </summary>
    public bool CreatedByMunicipality { get; set; }

    public DateTime LinkedAtUtc { get; set; } = DateTime.UtcNow;
}

public enum MunicipalityConsentStatus
{
    Pending = 0,
    Granted = 1,
    Declined = 2,
    Withdrawn = 3
}

/// <summary>Audit trail of school consent decisions for sharing totals with a municipality.</summary>
public class MunicipalitySchoolConsentEvent
{
    public Guid Id { get; set; }
    public Guid MunicipalityId { get; set; }
    public Guid SchoolId { get; set; }
    public MunicipalityConsentStatus Decision { get; set; }
    public Guid DecidedByUserId { get; set; }
    public string TextVersion { get; set; } = string.Empty;
    public DateTime AtUtc { get; set; }
}
