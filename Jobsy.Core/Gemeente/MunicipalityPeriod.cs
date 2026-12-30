using System.Globalization;
using Jobsy.Core.Scholen;

namespace Jobsy.Core.Gemeente;

/// <summary>
/// Dashboard period for gemeente totals. Always whole calendar months (start inclusive, end exclusive),
/// so differences between two selections never isolate a few days.
/// </summary>
public sealed record MunicipalityPeriod(
    string Key,
    string Label,
    DateOnly StartMonth,
    DateOnly EndMonthExclusive)
{
    public const string ThisSchoolYear = "dit-schooljaar";
    public const string LastSchoolYear = "vorig-schooljaar";
    public const string Last3Months = "afgelopen-3-maanden";
    public const string Last12Months = "afgelopen-12-maanden";
    public const string Custom = "zelf";

    public const string CompareNone = "geen";
    public const string ComparePrevious = "vorige-periode";
    public const string CompareLastYear = "vorig-jaar";

    public const int MaxCustomMonths = 36;

    private static readonly string[] MonthShort = ["jan", "feb", "mrt", "apr", "mei", "jun", "jul", "aug", "sep", "okt", "nov", "dec"];

    public DateTime RangeStartUtc => StartMonth.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
    public DateTime RangeEndUtc => EndMonthExclusive.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    public int MonthCount => ((EndMonthExclusive.Year - StartMonth.Year) * 12) + EndMonthExclusive.Month - StartMonth.Month;

    public bool IsSchoolYear => Key is ThisSchoolYear or LastSchoolYear;

    public bool ContainsUtc(DateTime? instant)
        => instant is not null && instant >= RangeStartUtc && instant < RangeEndUtc;

    /// <summary>True when the interval [from, to) overlaps this period; <paramref name="toUtc"/> null means still open.</summary>
    public bool Overlaps(DateTime fromUtc, DateTime? toUtc)
        => fromUtc < RangeEndUtc && (toUtc is null || toUtc >= RangeStartUtc);

    public IReadOnlyList<DateOnly> Months()
    {
        var list = new List<DateOnly>();
        for (var m = StartMonth; m < EndMonthExclusive; m = m.AddMonths(1))
        {
            list.Add(m);
        }

        return list;
    }

    public static string MonthKey(DateOnly month) => month.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    public static string MonthLabel(DateOnly month) => MonthShort[month.Month - 1];

    public static string MonthYearLabel(DateOnly month) => $"{MonthShort[month.Month - 1]} {month.Year}";

    /// <summary>School years (start year) that have at least one month inside this period.</summary>
    public IReadOnlyList<int> SchoolYearStarts()
        => Months().Select(m => m.Month >= 8 ? m.Year : m.Year - 1).Distinct().OrderBy(y => y).ToList();

    public static MunicipalityPeriod Resolve(string? periodKey, string? fromMonth, string? toMonth, DateTime utcNow)
    {
        var today = DateOnly.FromDateTime(utcNow);
        var thisMonth = new DateOnly(today.Year, today.Month, 1);
        var currentSy = SchoolYear.Current(today);
        var key = string.IsNullOrWhiteSpace(periodKey) ? ThisSchoolYear : periodKey.Trim().ToLowerInvariant();

        switch (key)
        {
            case LastSchoolYear:
                return SchoolYearPeriod(currentSy - 1, LastSchoolYear, "Vorig schooljaar");
            case Last3Months:
                return new MunicipalityPeriod(Last3Months, "Afgelopen 3 maanden", thisMonth.AddMonths(-2), thisMonth.AddMonths(1));
            case Last12Months:
                return new MunicipalityPeriod(Last12Months, "Afgelopen 12 maanden", thisMonth.AddMonths(-11), thisMonth.AddMonths(1));
            case Custom when TryParseMonth(fromMonth, out var from) && TryParseMonth(toMonth, out var to):
                if (to < from)
                {
                    (from, to) = (to, from);
                }

                if (to > thisMonth)
                {
                    to = thisMonth;
                }

                if (from > to)
                {
                    from = to;
                }

                var endExclusive = to.AddMonths(1);
                if (((endExclusive.Year - from.Year) * 12) + endExclusive.Month - from.Month > MaxCustomMonths)
                {
                    from = endExclusive.AddMonths(-MaxCustomMonths);
                }

                var label = from == to
                    ? MonthYearLabel(from)
                    : $"{MonthYearLabel(from)} t/m {MonthYearLabel(to)}";
                return new MunicipalityPeriod(Custom, label, from, endExclusive);
            default:
                return SchoolYearPeriod(currentSy, ThisSchoolYear, "Dit schooljaar");
        }
    }

    /// <summary>The period to compare with, or null for <see cref="CompareNone"/>.</summary>
    public MunicipalityPeriod? CompareWith(string? compareKey)
    {
        var key = NormalizeCompare(compareKey);
        return key switch
        {
            ComparePrevious when IsSchoolYear
                => new MunicipalityPeriod("vergelijk", "vorig schooljaar", StartMonth.AddMonths(-12), EndMonthExclusive.AddMonths(-12)),
            ComparePrevious => new MunicipalityPeriod(
                "vergelijk",
                "vorige periode",
                StartMonth.AddMonths(-MonthCount),
                StartMonth),
            CompareLastYear => new MunicipalityPeriod(
                "vergelijk",
                "zelfde periode vorig jaar",
                StartMonth.AddMonths(-12),
                EndMonthExclusive.AddMonths(-12)),
            _ => null,
        };
    }

    public static string NormalizeCompare(string? compareKey)
    {
        var key = string.IsNullOrWhiteSpace(compareKey) ? ComparePrevious : compareKey.Trim().ToLowerInvariant();
        return key is CompareNone or ComparePrevious or CompareLastYear ? key : ComparePrevious;
    }

    public static bool TryParseMonth(string? value, out DateOnly month)
    {
        month = default;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        if (DateOnly.TryParseExact(value.Trim() + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            && parsed.Year is >= 2020 and <= 2100)
        {
            month = parsed;
            return true;
        }

        return false;
    }

    private static MunicipalityPeriod SchoolYearPeriod(int schoolYearStart, string key, string label)
        => new(key, label, new DateOnly(schoolYearStart, 8, 1), new DateOnly(schoolYearStart + 1, 8, 1));
}
