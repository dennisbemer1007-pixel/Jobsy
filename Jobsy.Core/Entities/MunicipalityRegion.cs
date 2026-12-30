namespace Jobsy.Core.Entities;

/// <summary>Named region within a municipality (group of kernen/plaatsen).</summary>
public class MunicipalityRegion
{
    public Guid Id { get; set; }
    public Guid MunicipalityId { get; set; }
    public Municipality Municipality { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }

    public ICollection<MunicipalityRegionPlace> Places { get; set; } = new List<MunicipalityRegionPlace>();
}

public class MunicipalityRegionPlace
{
    public Guid RegionId { get; set; }
    public MunicipalityRegion Region { get; set; } = null!;

    /// <summary>Place name (kern), matched case-insensitively to <see cref="Entities.Scholen.School.City"/> and vacature plaats.</summary>
    public string PlaceName { get; set; } = string.Empty;
}
