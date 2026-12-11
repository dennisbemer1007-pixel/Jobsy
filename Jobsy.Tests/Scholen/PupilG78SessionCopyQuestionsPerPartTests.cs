using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78SessionCopyQuestionsPerPartTests
{
    [Theory]
    [InlineData(PupilG78ScoringVersions.V3, 20)]
    [InlineData(PupilG78ScoringVersions.V2, 15)]
    [InlineData(null, 15)]
    public void QuestionsPerPart_matches_version(string? version, int expected)
        => Assert.Equal(expected, PupilG78SessionCopy.QuestionsPerPart(version));
}
