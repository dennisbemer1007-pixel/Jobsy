using System.Globalization;

namespace Jobsy.Core.Scholen;

/// <summary>B1 singular/plural for KPI counts (e.g. 1 klas / 3 klassen).</summary>
public static class DutchCount
{
    public static string Format(int count, string singular, string plural)
        => count == 1
            ? string.Format(CultureInfo.InvariantCulture, "1 {0}", singular)
            : string.Format(CultureInfo.InvariantCulture, "{0} {1}", count.ToString(CultureInfo.InvariantCulture), plural);
}
