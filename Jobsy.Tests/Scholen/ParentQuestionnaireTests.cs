using Jobsy.Core.PerspectiveComparison;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Xunit;

namespace Jobsy.Tests.Scholen;

public sealed class ParentQuestionnaireTests
{
    [Fact]
    public void Catalog_has_twenty_g78_v3_ids_in_order()
    {
        Assert.Equal(20, ParentQuestionnaireCatalog.QuestionCount);
        Assert.Equal(20, ParentQuestionnaireCatalog.ItemIds.Length);
        Assert.Equal(9010, ParentQuestionnaireCatalog.ItemIds[0]);
        Assert.Equal(9248, ParentQuestionnaireCatalog.ItemIds[^1]);
    }

    [Theory]
    [InlineData(1, 2, true)]
    [InlineData(4, 5, true)]
    [InlineData(2, 4, false)]
    [InlineData(3, 3, true)]
    public void BipolarContrast_same_lean_classification(int a, int b, bool same)
    {
        Assert.Equal(same, BipolarContrastAnswers.SameLean(a, b));
    }

    [Fact]
    public void ComparisonBuilder_counts_agreements_without_percentages()
    {
        var child = new Dictionary<int, int>();
        var parent = new Dictionary<int, int>();
        foreach (var id in ParentQuestionnaireCatalog.ItemIds)
        {
            child[id] = 2;
            parent[id] = 1;
        }

        parent[9063] = 4;
        var result = ParentQuestionnaireComparisonBuilder.Build(child, parent, "Sanne");
        Assert.Equal(20, result.TotalItems);
        Assert.Equal(19, result.AgreementCount);
        Assert.Equal(1, result.DifferenceCount);
        Assert.DoesNotContain(result.Differences, d => d.WarmNote.Contains('%'));
    }

    [Fact]
    public void Eligibility_requires_all_twenty_child_answers_on_g78_v3()
    {
        var answers = ParentQuestionnaireCatalog.ItemIds.ToDictionary(id => id, _ => 3);
        var code = new Jobsy.Core.Entities.Scholen.PupilCode
        {
            Result = new Jobsy.Core.Entities.Scholen.PupilResult { ScoringVersion = PupilG78ScoringVersions.V3 },
            Progress = new Jobsy.Core.Entities.Scholen.PupilProgress
            {
                AnswersJson = LikertAnswerJson.Serialize(answers, 10_000),
            },
        };
        Assert.True(ParentQuestionnaireEligibility.ChildHasRequiredG78V3Answers(code));
        answers.Remove(ParentQuestionnaireCatalog.ItemIds[0]);
        code.Progress.AnswersJson = LikertAnswerJson.Serialize(answers, 10_000);
        Assert.False(ParentQuestionnaireEligibility.ChildHasRequiredG78V3Answers(code));
    }
}
