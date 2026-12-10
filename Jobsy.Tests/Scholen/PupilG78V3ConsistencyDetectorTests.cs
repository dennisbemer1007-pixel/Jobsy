using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78V3ConsistencyDetectorTests
{
    [Fact]
    public void Attention_wrong_marks_clear_when_answer_not_3()
    {
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var bank = (PupilQuestionBankG78V3)def.Bank;
        var answers = bank.Questions.ToDictionary(q => q.Id, _ => 2);
        answers[PupilG78V3ConsistencyThresholds.AttentionItemId] = 1;

        var flags = PupilG78V3ConsistencyDetector.Compute(bank.Questions, answers, answerMetaJson: null);

        Assert.True(flags.AttentionWrong);
        Assert.True(flags.Clear);
    }

    [Fact]
    public void Single_inconsistent_pair_is_not_clear()
    {
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(PupilG78ScoringVersions.V3);
        var bank = (PupilQuestionBankG78V3)def.Bank;
        var answers = new Dictionary<int, int>();
        for (var i = 0; i < bank.Questions.Count; i++)
        {
            var q = bank.Questions[i];
            answers[q.Id] = (i % 5) + 1;
        }

        answers[PupilG78V3ConsistencyThresholds.Pair1IdA] = 1;
        answers[PupilG78V3ConsistencyThresholds.Pair1IdB] = 5;
        answers[PupilG78V3ConsistencyThresholds.AttentionItemId] = 3;

        var flags = PupilG78V3ConsistencyDetector.Compute(bank.Questions, answers, null);

        Assert.Single(flags.Pairs);
        Assert.False(flags.Clear);
    }
}
