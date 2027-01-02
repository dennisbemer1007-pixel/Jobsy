using System.Globalization;
using Bunit;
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

    [Fact]
    public void FormatWidthPercent_uses_invariant_dot_under_nl_NL_culture()
    {
        var prev = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("nl-NL");
            Assert.Equal("33.33%", AdminPupilFeedbackBarMath.FormatWidthPercent(1, 3));
            Assert.Equal("16.67%", AdminPupilFeedbackBarMath.FormatWidthPercent(1, 6));
            Assert.DoesNotContain(",", AdminPupilFeedbackBarMath.FormatWidthPercent(2, 6));
        }
        finally
        {
            CultureInfo.CurrentCulture = prev;
        }
    }
}

public sealed class ScholenFeedbackAdminBarStyleBunitTests : BunitContext
{
    [Fact]
    public void Rendered_bar_style_attribute_has_no_comma_under_nl_NL_culture()
    {
        var prev = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("nl-NL");
            var cut = Render(builder =>
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "class", "apf-bar");
                builder.AddAttribute(
                    2,
                    "style",
                    $"width:{AdminPupilFeedbackBarMath.FormatWidthPercent(2, 6)}");
                builder.CloseElement();
            });
            var style = cut.Find("span").GetAttribute("style");
            Assert.Equal("width:33.33%", style);
        }
        finally
        {
            CultureInfo.CurrentCulture = prev;
        }
    }
}
