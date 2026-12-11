using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78WelcomeCopyTests
{
    private static readonly IPupilQuestionSetRegistry Registry = new PupilQuestionSetRegistry();

    [Theory]
    [InlineData(PupilG78ScoringVersions.V3, 80, 20)]
    [InlineData(PupilG78ScoringVersions.V2, 60, 15)]
    public void Metrics_match_registered_question_banks(string version, int total, int perPart)
    {
        var (actualTotal, actualPerPart, durationKey) = PupilG78WelcomeCopy.Metrics(Registry, version);
        var def = Registry.GetGroep78(version);

        Assert.Equal(def.Bank.AllItems.Count, actualTotal);
        Assert.Equal(def.Worlds[0].ItemCount, actualPerPart);
        Assert.Equal(total, actualTotal);
        Assert.Equal(perPart, actualPerPart);
        Assert.Equal(def.StartTimeKey, durationKey);
    }

    [Fact]
    public void Metrics_without_explicit_version_uses_g78_2_bank_for_harness_defaults()
    {
        var (total, perPart, durationKey) = PupilG78WelcomeCopy.Metrics(Registry, questionScoringVersion: null);
        var def = Registry.GetGroep78(PupilG78ScoringVersions.V2);
        Assert.Equal(def.Bank.AllItems.Count, total);
        Assert.Equal(60, total);
        Assert.Equal(15, perPart);
        Assert.Equal("Leerling.Start.NoteTime", durationKey);
    }
}
