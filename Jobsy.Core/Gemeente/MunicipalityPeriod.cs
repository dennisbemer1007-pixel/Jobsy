using Jobsy.Core.Scholen;

namespace Jobsy.Core.Gemeente;

/// <summary>Resolved dashboard period for gemeente aggregates.</summary>
public sealed record MunicipalityPeriod(
    string Key,
    string DisplayLabel,
    DateTime RangeStartUtc,
    DateTime RangeEndUtc,
    int PrimarySchoolYearStart,
    bool IsSchoolYearScoped)
{
    public static MunicipalityPeriod Resolve(
        string? periodKey,
        DateOnly? customFrom,
        DateOnly? customTo,
        DateTime utcNow)
    {
        var today = DateOnly.FromDateTime(utcNow);
        var currentSy = SchoolYear.Current(today);
        var key = string.IsNullOrWhiteSpace(periodKey) ? "dit-schooljaar" : periodKey.Trim().ToLowerInvariant();

        if (key == "aangepast" && customFrom is not null && customTo is not null && customTo >= customFrom)
        {
            var start = customFrom.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var end = customTo.Value.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);
            return new MunicipalityPeriod(
                key,
                $"{customFrom:dd-MM-yyyy} t/m {customTo:dd-MM-yyyy}",
                start,
                end,
                currentSy,
                IsSchoolYearScoped: false);
        }

        return key switch
        {
            "vorig-schooljaar" => SchoolYearPeriod(currentSy - 1, "Vorig schooljaar"),
            "afgelopen-3-maanden" => Rolling(today, months: 3, currentSy, "Afgelopen 3 maanden"),
            "afgelopen-12-maanden" => Rolling(today, months: 12, currentSy, "Afgelopen 12 maanden"),
            _ => SchoolYearPeriod(currentSy, "Dit schooljaar"),
        };
    }

    private static MunicipalityPeriod SchoolYearPeriod(int schoolYearStart, string label)
    {
        var start = new DateTime(schoolYearStart, 8, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(schoolYearStart + 1, 8, 1, 0, 0, 0, DateTimeKind.Utc);
        return new MunicipalityPeriod(
            schoolYearStart == SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)) ? "dit-schooljaar" : "vorig-schooljaar",
            label,
            start,
            end,
            schoolYearStart,
            IsSchoolYearScoped: true);
    }

    private static MunicipalityPeriod Rolling(DateOnly today, int months, int schoolYearStart, string label)
    {
        var from = today.AddMonths(-months);
        var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = today.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);
        return new MunicipalityPeriod(
            months == 3 ? "afgelopen-3-maanden" : "afgelopen-12-maanden",
            label,
            start,
            end,
            schoolYearStart,
            IsSchoolYearScoped: false);
    }

    public bool ContainsUtc(DateTime? instant)
        => instant is not null && instant >= RangeStartUtc && instant < RangeEndUtc;
}
