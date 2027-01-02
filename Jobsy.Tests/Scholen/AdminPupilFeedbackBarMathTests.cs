using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class AdminPupilFeedbackBarMathTests
{
    [Theory]
    [InlineData(2, 48, 4.17)]
    [InlineData(19, 48, 39.58)]
    [InlineData(1, 6, 16.67)]
    [InlineData(0, 10, 0)]
    [InlineData(3, 0, 0)]
    public void WidthPercent_uses_answer_total_not_submission_cap(int count, int totalAnswers, double expected)
    {
        Assert.Equal(expected, AdminPupilFeedbackBarMath.WidthPercent(count, totalAnswers));
    }

    [Fact]
    public void TotalAnswers_sums_panel_counts()
    {
        var counts = new Dictionary<string, int>
        {
            ["Helemaal niet leuk"] = 2,
            ["Oké"] = 9,
            ["Superleuk"] = 14,
        };
        Assert.Equal(25, AdminPupilFeedbackBarMath.TotalAnswers(counts));
    }
}