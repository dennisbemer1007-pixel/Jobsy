using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Components.Shared.Questionnaire;

/// <summary>Builds the question list of a free test for the stored test version, in screen order.</summary>
public static class AssessmentFlowQuestions
{
    /// <summary>
    /// Module versions include the extra items that extend the scan to the standard length;
    /// <see cref="TestQuestionFlow"/> stops at its own target unless it is told to go on.
    /// </summary>
    public static List<TestQuestionFlow.FlowQuestion> Build(
        AssessmentKind kind,
        int quickScanVersion,
        CultureState culture,
        bool showExamples)
    {
        if (TestDepthRules.IsModule(kind, quickScanVersion))
        {
            return AssessmentModuleCatalog.Items(kind)
                .Select(item => new TestQuestionFlow.FlowQuestion(item.Id, culture[item.TextKey]))
                .ToList();
        }

        return TestDepthRules.QuestionIdsFor(kind, TestDepthLevel.Full, quickScanVersion)
            .Select(id =>
            {
                var item = Find(kind, quickScanVersion, id);
                var example = showExamples
                    ? AssessmentItemExamples.ExampleFor(kind, id, item.Domain, item.Reverse, culture.Language)
                    : null;
                return new TestQuestionFlow.FlowQuestion(id, culture[item.TextKey], example);
            })
            .ToList();
    }

    public static string DomainOf(AssessmentKind kind, int quickScanVersion, int id)
        => TestDepthRules.IsModule(kind, quickScanVersion)
            ? AssessmentModuleCatalog.Find(kind, id)?.Scale ?? ""
            : Find(kind, quickScanVersion, id).Domain;

    /// <summary>Intro line per test. Module tests have their own wording because the items differ.</summary>
    public static string Lead(AssessmentKind kind, int quickScanVersion, CultureState culture)
    {
        var count = TestDepthRules.FullCount(kind, quickScanVersion);
        return kind == AssessmentKind.Personality
            ? culture.Format("TestFlow.Lead.Personality", count)
            : TestDepthRules.IsModule(kind, quickScanVersion)
                ? culture.Format($"TestFlow.Lead.Module.{kind}", count)
                : AssessmentTestVersions.UsesV2ItemBank(quickScanVersion)
                    ? culture.Format($"TestFlow.Lead.{kind}.V2", count)
                    : culture[$"TestFlow.Lead.{kind}"];
    }

    /// <summary>Stored answers that fit the scale of their own question.</summary>
    public static Dictionary<int, int> ReadAnswers(
        AssessmentKind kind,
        int quickScanVersion,
        IReadOnlyDictionary<string, int>? stored)
    {
        var answers = new Dictionary<int, int>();
        foreach (var (key, value) in stored ?? new Dictionary<string, int>())
        {
            if (int.TryParse(key, out var id) && TestDepthRules.IsValidAnswer(kind, quickScanVersion, id, value))
            {
                answers[id] = value;
            }
        }

        return answers;
    }

    private static (string TextKey, string Domain, bool Reverse) Find(AssessmentKind kind, int version, int id)
    {
        if (kind == AssessmentKind.Career)
        {
            var career = AssessmentQuickScanCatalog.CareerQuestions(version).First(q => q.Id == id);
            return (career.TextKey, career.Category, career.Reverse);
        }

        var bank = kind switch
        {
            AssessmentKind.Culture => AssessmentQuickScanCatalog.CultureQuestions(version),
            AssessmentKind.Values => AssessmentQuickScanCatalog.ValuesQuestions(version),
            _ => AssessmentQuickScanCatalog.CompetenceQuestions(version)
        };
        var question = bank.First(q => q.Id == id);
        return (question.TextKey, question.Category, question.Reverse);
    }
}
