using Jobsy.Core.Enums;
using Jobsy.Core.Reports;

namespace Jobsy.Tests;

public class DeepReportCapabilitiesTests
{
    [Theory]
    [InlineData(AssessmentKind.Competence, 5)]
    [InlineData(AssessmentKind.Career, 6)]
    [InlineData(AssessmentKind.Culture, 6)]
    [InlineData(AssessmentKind.Values, 6)]
    public void Each_kind_exposes_its_paid_cards(AssessmentKind kind, int cards)
    {
        var keys = DeepReportCapabilities.CardKeys(kind);
        Assert.Equal(cards, keys.Count);
        Assert.True(DeepReportCapabilities.For(kind).PdfPageCount >= 7);
    }

    [Fact]
    public void Comparison_hidden_when_lobsy_norms_not_ready()
    {
        var visible = DeepReportCapabilities.VisibleCards(AssessmentKind.Career, lobsyNormsReady: false);
        Assert.DoesNotContain(visible, c => c.Key == DeepReportCardKey.Comparison);
        Assert.Contains(DeepReportCapabilities.VisibleCards(AssessmentKind.Career, true),
            c => c.Key == DeepReportCardKey.Comparison);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Personality_report_has_no_comparison_group(bool lobsyNormsReady)
    {
        var visible = DeepReportCapabilities.VisibleCards(AssessmentKind.Competence, lobsyNormsReady);
        Assert.DoesNotContain(visible, c => c.Key == DeepReportCardKey.Comparison);
    }

    [Fact]
    public void Career_includes_holland_code()
    {
        Assert.True(DeepReportCapabilities.HasCard(AssessmentKind.Career, DeepReportCardKey.HollandCode));
        Assert.False(DeepReportCapabilities.HasCard(AssessmentKind.Competence, DeepReportCardKey.HollandCode));
    }
}
