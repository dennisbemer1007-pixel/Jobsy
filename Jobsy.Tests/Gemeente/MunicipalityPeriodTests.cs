using Jobsy.Core.Gemeente;
using Jobsy.Core.Scholen;
using Xunit;

namespace Jobsy.Tests.Gemeente;

public sealed class MunicipalityPeriodTests
{
    [Fact]
    public void Rolling_period_covers_whole_months_up_to_this_month()
    {
        var now = new DateTime(2026, 3, 15, 12, 0, 0, DateTimeKind.Utc);
        var p = MunicipalityPeriod.Resolve(MunicipalityPeriod.Last3Months, null, null, now);

        Assert.False(p.IsSchoolYear);
        Assert.Equal("Afgelopen 3 maanden", p.Label);
        Assert.Equal(new DateOnly(2026, 1, 1), p.StartMonth);
        Assert.Equal(new DateOnly(2026, 4, 1), p.EndMonthExclusive);
        Assert.True(p.ContainsUtc(now));
        Assert.False(p.ContainsUtc(new DateTime(2025, 12, 31, 23, 0, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Custom_period_uses_whole_months_and_never_runs_into_the_future()
    {
        var now = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc);
        var p = MunicipalityPeriod.Resolve(MunicipalityPeriod.Custom, "2026-01", "2026-09", now);

        Assert.Equal(new DateOnly(2026, 1, 1), p.StartMonth);
        Assert.Equal(new DateOnly(2026, 7, 1), p.EndMonthExclusive);
        Assert.Equal(6, p.MonthCount);
        Assert.Equal("jan 2026 t/m jun 2026", p.Label);
    }

    [Fact]
    public void Custom_period_with_swapped_months_is_put_in_order()
    {
        var now = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc);
        var p = MunicipalityPeriod.Resolve(MunicipalityPeriod.Custom, "2026-04", "2026-02", now);

        Assert.Equal(new DateOnly(2026, 2, 1), p.StartMonth);
        Assert.Equal(new DateOnly(2026, 5, 1), p.EndMonthExclusive);
    }

    [Fact]
    public void Custom_period_without_valid_months_falls_back_to_this_school_year()
    {
        var now = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc);
        var p = MunicipalityPeriod.Resolve(MunicipalityPeriod.Custom, "2026-13", "nope", now);

        Assert.Equal(MunicipalityPeriod.ThisSchoolYear, p.Key);
    }

    [Fact]
    public void Current_school_year_runs_from_august_to_july()
    {
        var now = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc);
        var sy = SchoolYear.Current(DateOnly.FromDateTime(now));
        var p = MunicipalityPeriod.Resolve(MunicipalityPeriod.ThisSchoolYear, null, null, now);

        Assert.True(p.IsSchoolYear);
        Assert.Equal(new DateOnly(sy, 8, 1), p.StartMonth);
        Assert.Equal(new DateOnly(sy + 1, 8, 1), p.EndMonthExclusive);
        Assert.Equal([sy], p.SchoolYearStarts());
        Assert.Equal("Dit schooljaar", p.Label);
    }

    [Fact]
    public void Compare_previous_for_school_year_is_last_school_year()
    {
        var now = new DateTime(2026, 12, 30, 0, 0, 0, DateTimeKind.Utc);
        var p = MunicipalityPeriod.Resolve(MunicipalityPeriod.ThisSchoolYear, null, null, now);
        var c = p.CompareWith(MunicipalityPeriod.ComparePrevious);

        Assert.NotNull(c);
        Assert.Equal(p.StartMonth.AddMonths(-12), c.StartMonth);
        Assert.Null(p.CompareWith(MunicipalityPeriod.CompareNone));
    }

    [Fact]
    public void Compare_previous_for_rolling_period_is_the_block_before_it()
    {
        var now = new DateTime(2026, 12, 30, 0, 0, 0, DateTimeKind.Utc);
        var p = MunicipalityPeriod.Resolve(MunicipalityPeriod.Last3Months, null, null, now);
        var c = p.CompareWith(MunicipalityPeriod.ComparePrevious)!;

        Assert.Equal(new DateOnly(2026, 7, 1), c.StartMonth);
        Assert.Equal(p.StartMonth, c.EndMonthExclusive);
    }
}
