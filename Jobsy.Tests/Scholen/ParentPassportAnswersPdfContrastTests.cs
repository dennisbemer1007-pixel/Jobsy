using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Tests.Scholen;

public sealed class ParentPassportAnswersPdfContrastTests
{
    [Fact]
    public void G78v2_pdf_model_shows_ab_lines_and_contrast_copy()
    {
        var (result, progress) = PupilG78ContrastV2Fixtures.MixedToward();
        var def = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V2);
        var model = ParentPassportAnswersPdfModelBuilder.Build(
            def,
            progress.AnswersJson,
            "nl",
            "1A",
            "School",
            "ABCD-1234",
            result.CompletedAtUtc);
        Assert.True(model.Enabled);
        Assert.Contains("ANTWOORDEN VAN UW KIND", model.HeaderTitle, StringComparison.Ordinal);
        Assert.Contains("Veel meer A", model.Intro, StringComparison.Ordinal);
        Assert.DoesNotContain("Nee", model.Intro, StringComparison.Ordinal);
        var first = model.Sections.SelectMany(s => s.Items).First();
        Assert.Contains("A: Ik merk het eerst als iemand in de groep stil of verdrietig is.", first.ContrastLineA, StringComparison.Ordinal);
        Assert.Equal("Gekozen", model.AnswerLabel);
        Assert.False(ParentPassportAnswersPdfModelBuilder.LooksLikeRawKey(first.Answer));
    }

    [Fact]
    public void G78v1_pdf_model_keeps_likert_layout()
    {
        var def = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V1);
        var item = def.Bank.AllItems[0];
        var json = $$"""{"{{item.Id}}":4}""";
        var model = ParentPassportAnswersPdfModelBuilder.Build(
            def, json, "nl", "1A", "School", "ABCD-1234", DateTime.UtcNow);
        Assert.True(model.Enabled);
        Assert.Contains("TESTANTWOORDEN", model.HeaderTitle, StringComparison.Ordinal);
        Assert.Null(model.Sections[0].Items[0].ContrastLineA);
    }
}
