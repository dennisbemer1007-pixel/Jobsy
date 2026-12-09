using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.Matching;

namespace Jobsy.Tests.Scholen;

/// <summary>Worked examples from PROMPT-A (new weights 55/25/20, graded hobby).</summary>
public sealed class PupilG78CareerScoringProfilesTests
{
    [Theory]
    [InlineData(0.50, 0.50, 0.40, 48)]
    [InlineData(0.50, 0.50, 0.75, 55)]
    [InlineData(0.50, 0.50, 1.00, 60)]
    [InlineData(0.65, 0.60, 0.40, 58.75)]
    [InlineData(0.65, 0.60, 0.75, 65.75)]
    [InlineData(0.65, 0.60, 1.00, 70.75)]
    [InlineData(0.85, 0.75, 0.40, 73.5)]
    [InlineData(0.85, 0.75, 0.75, 80.5)]
    [InlineData(0.85, 0.75, 1.00, 85.5)]
    [InlineData(0.85, 0.40, 0.40, 64.75)]
    [InlineData(0.85, 0.40, 0.75, 71.75)]
    [InlineData(0.85, 0.40, 1.00, 76.75)]
    public void Weighted_score_matches_prompt_table(double riasecFit, double subjectFit, double chipFit, double expectedPercent)
    {
        var score = PupilCareerMatchWeights.G78Riasec * riasecFit
                    + PupilCareerMatchWeights.G78Vakken * subjectFit
                    + PupilCareerMatchWeights.G78Overige * chipFit;
        var percent = score * 100;
        Assert.InRange(percent, expectedPercent - 0.5, expectedPercent + 0.5);
    }

    [Fact]
    public void Neutral_profile_never_reaches_seventy_with_any_hobby_grade()
    {
        foreach (var chip in new[] { PupilCareerMatchWeights.G78ChipNeutral, PupilCareerMatchWeights.G78ChipOneMatch, PupilCareerMatchWeights.G78ChipTwoOrMore })
        {
            var score = PupilCareerMatchWeights.G78Riasec * 0.5
                        + PupilCareerMatchWeights.G78Vakken * 0.5
                        + PupilCareerMatchWeights.G78Overige * chip;
            Assert.True(score < PupilCareerMatchWeights.DefaultMinMatch);
        }
    }
}
