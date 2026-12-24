using Jobsy.Core.Enums;

namespace Jobsy.Tests;

/// <summary>"You took an earlier version of this test" is only for people who did.</summary>
public sealed class OlderTestResultNoticeTests
{
    [Theory]
    [InlineData(AssessmentTestVersions.V1, 0, false)]
    [InlineData(AssessmentTestVersions.V1, 12, true)]
    [InlineData(AssessmentTestVersions.V3, 25, true)]
    [InlineData(AssessmentTestVersions.V4, 24, false)]
    public void Only_older_answers_count_as_an_older_result(int version, int answered, bool expected)
        => Assert.Equal(expected, AssessmentTestVersions.HasOlderResult(version, answered));
}
