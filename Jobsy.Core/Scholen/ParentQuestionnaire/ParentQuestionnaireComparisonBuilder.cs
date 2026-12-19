using Jobsy.Core.PerspectiveComparison;

namespace Jobsy.Core.Scholen.ParentQuestionnaire;

public static class ParentQuestionnaireComparisonBuilder
{
    private const string DefaultOutcomeQuestion =
        "Welk verschil tussen jouw antwoord en het mijne vond je het grappigst of meest verrassend?";

    public static PerspectiveComparisonResult Build(
        IReadOnlyDictionary<int, int> childAnswers,
        IReadOnlyDictionary<int, int> parentAnswers,
        string displayNamePlaceholder)
    {
        var name = string.IsNullOrWhiteSpace(displayNamePlaceholder) ? "je kind" : displayNamePlaceholder.Trim();

        return PerspectiveComparisonEngine.Compare(
            ParentQuestionnaireCatalog.ItemIds,
            childAnswers,
            parentAnswers,
            buildAgreement: id => BuildAgreement(id, childAnswers, name),
            buildDifference: (id, order) => BuildDifference(id, order, childAnswers, parentAnswers, name),
            buildConversation: diffIds => BuildConversation(diffIds));
    }

    private static PerspectiveComparisonAgreementItem? BuildAgreement(
        int itemId,
        IReadOnlyDictionary<int, int> childAnswers,
        string name)
    {
        var def = ParentQuestionnaireCatalog.Find(itemId);
        if (def is null || !childAnswers.TryGetValue(itemId, out var child))
        {
            return null;
        }

        var lean = BipolarContrastAnswers.ClassifyLean(child);
        var summary = lean switch
        {
            BipolarAnswerLean.LeanA => def.AgreementLeanA.Replace("{name}", name, StringComparison.Ordinal),
            BipolarAnswerLean.LeanB => def.AgreementLeanB.Replace("{name}", name, StringComparison.Ordinal),
            _ => def.AgreementNeutral.Replace("{name}", name, StringComparison.Ordinal),
        };

        return new PerspectiveComparisonAgreementItem(itemId, def.ShortTitle, summary);
    }

    private static PerspectiveComparisonDifferenceItem? BuildDifference(
        int itemId,
        int displayOrder,
        IReadOnlyDictionary<int, int> childAnswers,
        IReadOnlyDictionary<int, int> parentAnswers,
        string name)
    {
        var def = ParentQuestionnaireCatalog.Find(itemId);
        if (def is null
            || !childAnswers.TryGetValue(itemId, out var child)
            || !parentAnswers.TryGetValue(itemId, out var parent))
        {
            return null;
        }

        return new PerspectiveComparisonDifferenceItem(
            itemId,
            displayOrder,
            def.ShortTitle,
            ParentQuestionnaireScaleLabels.LabelNl(child),
            QuoteForLean(child, def.ChildOptionA, def.ChildOptionB),
            ParentQuestionnaireScaleLabels.LabelNl(parent),
            QuoteForLean(parent, def.ParentOptionA, def.ParentOptionB),
            def.DifferenceNote.Replace("{name}", name, StringComparison.Ordinal));
    }

    private static string QuoteForLean(int answer, string optionA, string optionB)
    {
        return BipolarContrastAnswers.ClassifyLean(answer) switch
        {
            BipolarAnswerLean.LeanA => optionA,
            BipolarAnswerLean.LeanB => optionB,
            _ => "Allebei even",
        };
    }

    private static IReadOnlyList<PerspectiveConversationStarter> BuildConversation(IReadOnlyList<int> diffIds)
    {
        var list = new List<PerspectiveConversationStarter>();
        foreach (var id in diffIds)
        {
            var def = ParentQuestionnaireCatalog.Find(id);
            if (def?.ConversationCategory is not null && def.ConversationQuestion is not null)
            {
                list.Add(new PerspectiveConversationStarter(def.ConversationCategory, def.ConversationQuestion));
            }
        }

        if (diffIds.Count > 0)
        {
            list.Add(new PerspectiveConversationStarter("Over jullie uitkomst", DefaultOutcomeQuestion));
        }

        return list;
    }
}
