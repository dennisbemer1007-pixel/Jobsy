namespace Jobsy.Tests;

/// <summary>
/// Promo end dates for tests that need an active free-publish window regardless of when the suite runs.
/// </summary>
internal static class FreePublishTestDates
{
    private static readonly TimeZoneInfo Dutch = ResolveDutchTimeZone();

    /// <summary>Inclusive end date guaranteed to still be active at test execution time.</summary>
    public static DateOnly ActiveUntil
    {
        get
        {
            var localToday = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Dutch));
            return localToday.AddMonths(6);
        }
    }

    private static TimeZoneInfo ResolveDutchTimeZone()
    {
        foreach (var id in new[] { "Europe/Amsterdam", "W. Europe Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        return TimeZoneInfo.Utc;
    }
}
