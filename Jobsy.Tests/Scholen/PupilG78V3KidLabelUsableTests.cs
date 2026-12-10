using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78V3KidLabelUsableTests
{
    public static TheoryData<int, PupilPole> HighPoleCompetenceCases { get; } = new()
    {
        { 9009, PupilPole.A },
        { 9061, PupilPole.A },
        { 9062, PupilPole.A },
        { 9063, PupilPole.A },
        { 9064, PupilPole.A },
        { 9202, PupilPole.B },
        { 9204, PupilPole.A },
        { 9205, PupilPole.B },
        { 9206, PupilPole.B },
        { 9207, PupilPole.B },
        { 9209, PupilPole.B },
        { 9210, PupilPole.B },
        { 9213, PupilPole.B },
        { 9216, PupilPole.B },
    };

    [Theory]
    [MemberData(nameof(HighPoleCompetenceCases))]
    public void V3_high_pole_competence_je_form_is_usable_on_page(int itemId, PupilPole highPole)
    {
        var bank = new PupilQuestionBankG78V3();
        var q = bank.GetById(itemId.ToString(System.Globalization.CultureInfo.InvariantCulture))
             ?? throw new InvalidOperationException($"Item {itemId}");
        var towardB = highPole == PupilPole.B;
        Assert.True(
            PupilQuestionBankJeFormsG78V3.TryGet(itemId, towardB, out var text)
            || PupilQuestionBankJeFormsG78V2.TryGet(itemId, towardB, out text));
        Assert.False(string.IsNullOrWhiteSpace(text));

        var category = highPole == PupilPole.A ? q.Category : q.CategoryB ?? q.Category;
        var clause = new G78AnswerClause(itemId, category!, AssessmentKind.Competence, G78StoryBeat.Doen, text!, 5);
        Assert.True(PupilG78ContrastFactFilter.UsableOnPage(clause, contrastV2: false, g78V3: true));
    }
}
