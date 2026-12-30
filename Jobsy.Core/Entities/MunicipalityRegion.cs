namespace Jobsy.Core.Entities;

/// <summary>Deelgebied within a municipality area (group of kernen/plaatsen).</summary>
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

    /// <summary>Kern name, matched case-insensitively to the school link kern and the gemeente vacature plaats.</summary>
    public string PlaceName { get; set; } = string.Empty;

    /// <summary>Kern centre used to assign homes and vacancies to this kern (only the kern is ever shown).</summary>
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}
