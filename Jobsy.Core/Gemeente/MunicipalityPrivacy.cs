using Jobsy.Core.Contracts.Gemeente;

namespace Jobsy.Core.Gemeente;

/// <summary>
/// Single place for the gemeente small-number rules. Every count that leaves the API goes through here:
/// below <see cref="MinCount"/> it becomes "minder dan 5", and a percentage is only shown when both
/// the part and the whole are at least <see cref="MinCount"/>.
/// </summary>
public static class MunicipalityPrivacy
{
    public const int MinCount = 5;
    public const int MinSharingSchoolsForRegion = 2;
    public const string SuppressedText = "minder dan 5";

    public static MunicipalityStat Count(int value)
        => value < MinCount ? MunicipalityStat.Hidden : new MunicipalityStat(value);

    public static MunicipalityPct Percent(int part, int whole)
    {
        if (whole < MinCount || part < MinCount || part > whole)
        {
            return MunicipalityPct.Hidden;
        }

        return new MunicipalityPct((int)Math.Round(part * 100.0 / whole, MidpointRounding.AwayFromZero));
    }

    /// <summary>Percentage where a small part may be shown as "minder dan 5" without hiding the whole row.</summary>
    public static bool CanShowShare(int whole) => whole >= MinCount;

    /// <summary>Change between two periods, only when both counts are allowed to be shown.</summary>
    public static int? Delta(int current, int? previous)
    {
        if (previous is null || current < MinCount || previous < MinCount)
        {
            return null;
        }

        return current - previous.Value;
    }

    /// <summary>A sparkline only when no point would reveal a small number.</summary>
    public static IReadOnlyList<int>? Sparkline(IReadOnlyList<int> points)
        => points.Count >= 2 && points.All(p => p >= MinCount) ? points : null;

    public static bool RegionVisible(int sharingSchoolsInRegion) => sharingSchoolsInRegion >= MinSharingSchoolsForRegion;

    public static string Format(MunicipalityStat stat)
        => stat.Value is { } v ? v.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("nl-NL")) : SuppressedText;

    public static string Format(MunicipalityPct pct) => pct.Value is { } v ? $"{v}%" : "–";
}
