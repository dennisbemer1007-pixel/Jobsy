namespace Jobsy.Core.Entities;

/// <summary>
/// Province (provincie) that looks at the anonymous totals of its linked gemeenten. Only the Lobsy admin links
/// gemeenten; the province itself can change nothing.
/// </summary>
public class Province
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// JSON array with the names of all gemeenten in the province, also those not yet in Lobsy.
    /// Names without a linked <see cref="Municipality"/> are shown as "nog niet aangesloten".
    /// </summary>
    public string MunicipalityNamesJson { get; set; } = "[]";

    public bool IsActive { get; set; } = true;

    /// <summary>Version of the acceptatie demo data last seeded for this province; null for real provinces.</summary>
    public string? DemoSeedVersion { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<Municipality> Municipalities { get; set; } = new List<Municipality>();
}
