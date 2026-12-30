using Jobsy.Core.Gemeente;
using Jobsy.Core.Scholen;
using Xunit;

namespace Jobsy.Tests.Gemeente;

public sealed class MunicipalityPeriodTests
{
    [Fact]
    public void Rolling_period_is_not_school_year_scoped()
    {
        var now = new DateTime(2026, 3, 15, 12, 0, 0, DateTimeKind.Utc);
        var p = MunicipalityPeriod.Resolve("afgelopen-3-maanden", null, null, now);

        Assert.False(p.IsSchoolYearScoped);
        Assert.Equal("Afgelopen 3 maanden", p.DisplayLabel);
        Assert.True(p.ContainsUtc(now));
        Assert.False(p.ContainsUtc(now.AddMonths(-4)));
    }

    [Fact]
    public void Custom_period_uses_from_to_dates()
    {
        var now = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        var p = MunicipalityPeriod.Resolve(
            "aangepast",
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 1, 31),
            now);

        Assert.False(p.IsSchoolYearScoped);
        Assert.Contains("01-01-2026", p.DisplayLabel, StringComparison.Ordinal);
        Assert.True(p.ContainsUtc(new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc)));
        Assert.False(p.ContainsUtc(new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Current_school_year_period_matches_august_boundary()
    {
        var now = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc);
        var sy = SchoolYear.Current(DateOnly.FromDateTime(now));
        var p = MunicipalityPeriod.Resolve("dit-schooljaar", null, null, now);

        Assert.True(p.IsSchoolYearScoped);
        Assert.Equal(sy, p.PrimarySchoolYearStart);
        Assert.Equal("Dit schooljaar", p.DisplayLabel);
    }
}
