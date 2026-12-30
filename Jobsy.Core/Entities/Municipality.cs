using Jobsy.Core.ValueObjects;

namespace Jobsy.Core.Entities;

/// <summary>
/// Municipality (gemeente) organisation. Vacancies use <see cref="CompanyId"/>; schools are linked separately.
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

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<MunicipalitySchoolLink> SchoolLinks { get; set; } = new List<MunicipalitySchoolLink>();
    public ICollection<MunicipalityRegion> Regions { get; set; } = new List<MunicipalityRegion>();
}

/// <summary>Links a school to a municipality. Statistics require explicit consent.</summary>
public class MunicipalitySchoolLink
{
    public Guid MunicipalityId { get; set; }
    public Municipality Municipality { get; set; } = null!;

    public Guid SchoolId { get; set; }

    /// <summary>When true, anonymised school aggregates may appear on the municipality dashboard.</summary>
    public bool ShareStatisticsWithMunicipality { get; set; }

    /// <summary>Display label from gemeente onboarding (e.g. Basisschool).</summary>
    public string? SchoolKindLabel { get; set; }

    public DateTime LinkedAtUtc { get; set; } = DateTime.UtcNow;
}
