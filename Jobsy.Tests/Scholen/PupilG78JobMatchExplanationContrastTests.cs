using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78JobMatchExplanationContrastTests
{
    [Fact]
    public void Bioloog_mixed_contrast_session_has_positive_reflection_not_unknown_phrase()
    {
        var (result, progress) = PupilG78ContrastV2Fixtures.MixedToward();
        var html = PupilG78JobMatchExplanation.BuildHtml("bioloog", result, progress, "nl");
        Assert.Contains("je gaf aan dat", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("dit kwam in je antwoorden niet naar voren", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("hierover weet ik nog niet genoeg", html, StringComparison.OrdinalIgnoreCase);
    }
}
