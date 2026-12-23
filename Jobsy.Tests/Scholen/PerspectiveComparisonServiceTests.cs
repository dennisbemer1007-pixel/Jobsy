using Jobsy.Core.PerspectiveComparison;
using Jobsy.Core.Scholen.ParentQuestionnaire;

namespace Jobsy.Tests.Scholen;

public sealed class PerspectiveComparisonServiceTests
{
    [Fact]
    public void Same_side_counts_as_agreement_not_exact_value()
    {
        var subject = new Dictionary<string, int> { ["9063"] = 5, ["9010"] = 2 };
        var observer = new Dictionary<string, int> { ["9063"] = 4, ["9010"] = 1 };
        var result = PerspectiveComparisonService.Compare(ParentQuestionnaireCatalog.ItemIdsInOrder, subject, observer);
        Assert.Equal(2, result.AgreementCount);
        Assert.Empty(result.Differences);
    }

    [Fact]
    public void Opposite_sides_are_differences()
    {
        var subject = new Dictionary<string, int> { ["9063"] = 5 };
        var observer = new Dictionary<string, int> { ["9063"] = 1 };
        var result = PerspectiveComparisonService.Compare(ParentQuestionnaireCatalog.ItemIdsInOrder, subject, observer);
        Assert.Single(result.Differences);
        Assert.Equal(0, result.AgreementCount);
    }

    [Theory]
    [InlineData(1, PerspectiveLikertSide.A)]
    [InlineData(3, PerspectiveLikertSide.Neutral)]
    [InlineData(5, PerspectiveLikertSide.B)]
    public void Likert_side_mapping(int value, PerspectiveLikertSide expected)
        => Assert.Equal(expected, PerspectiveLikertSideRules.FromValue(value));
}
