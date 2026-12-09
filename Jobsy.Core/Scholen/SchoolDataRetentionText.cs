using System.Globalization;

namespace Jobsy.Core.Scholen;

/// <summary>Shared wording for school-year data deletion (AVG retention).</summary>
public static class SchoolDataRetentionText
{
    private static readonly CultureInfo DutchCulture = CultureInfo.GetCultureInfo("nl-NL");

    private static readonly TimeZoneInfo Amsterdam = ResolveAmsterdam();

    private static TimeZoneInfo ResolveAmsterdam()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Amsterdam");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        }
    }

    public static DateOnly TodayAmsterdam()
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Amsterdam);
        return DateOnly.FromDateTime(local);
    }
    public static DateOnly CutoffDate(int schoolYearStart, int cutoffMonth, int cutoffDay)
        => SchoolYear.EndsOn(schoolYearStart, cutoffMonth, cutoffDay);

    /// <summary>Dutch long date for school portal copy (nl-NL).</summary>
    public static string FormatDutchLongDate(DateOnly date)
        => date.ToString("d MMMM yyyy", DutchCulture);

    /// <summary>Always show on export pages.</summary>
    public static string ExportDeletionLine(int schoolYearStart, int cutoffMonth, int cutoffDay)
    {
        var cutoff = CutoffDate(schoolYearStart, cutoffMonth, cutoffDay);
        return $"Op {FormatDutchLongDate(cutoff)} worden de leerlinggegevens van {SchoolYear.Label(schoolYearStart)} verwijderd. Download wat je nodig hebt.";
    }

    /// <summary>Banner on overview — only in the last 30 days before cutoff.</summary>
    public static string? BannerIfWithin30Days(DateOnly today, int schoolYearStart, int cutoffMonth, int cutoffDay)
    {
        var cutoff = CutoffDate(schoolYearStart, cutoffMonth, cutoffDay);
        var days = cutoff.DayNumber - today.DayNumber;
        if (days is < 0 or > 30)
        {
            return null;
        }

        return ExportDeletionLine(schoolYearStart, cutoffMonth, cutoffDay);
    }
}
