using Jobsy.Core.Rules;
using Jobsy.Core.ValueObjects;

namespace Jobsy.Core.Gemeente;

/// <summary>
/// A kern (village or town centre) of a municipality, the smallest area the dashboard shows.
/// <see cref="MaxDistanceKm"/> overrides the resolver radius when kernen of several gemeenten are combined.
/// </summary>
public sealed record MunicipalityKern(string Name, Guid RegionId, string RegionName, GeoPoint Centre, double? MaxDistanceKm = null);

/// <summary>
/// Assigns a point (home or work address) to the nearest kern within the municipality's radius.
/// Only the kern name leaves this class; points are never stored or shown.
/// </summary>
public sealed class MunicipalityKernResolver(IReadOnlyList<MunicipalityKern> kernen, double maxDistanceKm)
{
    public IReadOnlyList<MunicipalityKern> Kernen { get; } = kernen;

    public double MaxDistanceKm { get; } = maxDistanceKm;

    public MunicipalityKern? Resolve(GeoPoint? point)
    {
        if (point is null || Kernen.Count == 0)
        {
            return null;
        }

        MunicipalityKern? best = null;
        var bestKm = double.MaxValue;
        foreach (var kern in Kernen)
        {
            var km = GeoDistance.HaversineKm(kern.Centre, point);
            if (km <= (kern.MaxDistanceKm ?? MaxDistanceKm) && km < bestKm)
            {
                best = kern;
                bestKm = km;
            }
        }

        return best;
    }

    public MunicipalityKern? ByName(string? name)
        => string.IsNullOrWhiteSpace(name)
            ? null
            : Kernen.FirstOrDefault(k => string.Equals(k.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));
}
