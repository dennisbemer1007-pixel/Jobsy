using System.Globalization;

namespace Jobsy.Core.Scholen;

/// <summary>B1 singular/plural for KPI counts (e.g. 1 klas / 3 klassen).</summary>
public static class DutchCount
{
    public static string Format(int count, string singular, string plural)
        => count == 1
            ? string.Format(CultureInfo.InvariantCulture, "1 {0}", singular)
            : string.Format(CultureInfo.InvariantCulture, "{0} {1}", count.ToString(CultureInfo.InvariantCulture), plural);

    /// <summary>"1 van 1 collega heeft 2FA aan" / "2 van 3 collega's hebben 2FA aan".</summary>
    public static string MfaCollegaBanner(int mfaOn, int total)
    {
        var collegaWord = total == 1 ? "collega" : "collega's";
        var verb = mfaOn == 1 ? "heeft" : "hebben";
        return string.Format(
            CultureInfo.InvariantCulture,
            "{0} van {1} {2} {3} 2FA aan",
            mfaOn.ToString(CultureInfo.InvariantCulture),
            total.ToString(CultureInfo.InvariantCulture),
            collegaWord,
            verb);
    }
}
