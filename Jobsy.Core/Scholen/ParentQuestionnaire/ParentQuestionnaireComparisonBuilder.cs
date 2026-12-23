using System.Globalization;
using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Core.Scholen.ParentQuestionnaire;

/// <summary>Lays the parent's answers next to the child's. Same answers, same text; nothing is made up.</summary>
public static class ParentQuestionnaireComparisonBuilder
{
    public static ParentQuestionnaireComparisonDto Build(
        ParentQuestionnaireForm form,
        IReadOnlyDictionary<string, ParentQuestionnaireChildAnswer> child,
        IReadOnlyDictionary<string, int> parent,
        string? language)
    {
        var items = form.Questions.Select(q => Item(q, child[q.Id], parent[q.Id], language)).ToList();
        var same = items.Count(i => i.Kind == ParentComparisonKind.Same);
        var headline = same switch
        {
            0 => "Ouder.PQ.Result.Headline.None",
            _ when same == items.Count => "Ouder.PQ.Result.Headline.All",
            1 => "Ouder.PQ.Result.Headline.One",
            _ => "Ouder.PQ.Result.Headline.Some",
        };

        return new ParentQuestionnaireComparisonDto(
            string.Format(CultureInfo.InvariantCulture, T(headline), same, items.Count),
            T(same == items.Count ? "Ouder.PQ.Result.Lead.All" : "Ouder.PQ.Result.Lead"),
            items,
            T(same == items.Count ? "Ouder.PQ.Talk.Closing.All" : "Ouder.PQ.Talk.Closing"));

        string T(string key) => ParentQuestionnaireUi.Get(key, language);
    }

    private static ParentQuestionnaireComparisonItemDto Item(
        ParentQuestion question,
        ParentQuestionnaireChildAnswer child,
        int parentAnswer,
        string? language)
    {
        var text = question.Text(language);
        var parentSide = ParentQuestionSides.Of(parentAnswer);
        return new ParentQuestionnaireComparisonItemDto(
            question.Id,
            ParentQuestionnaireUi.Get($"Ouder.PQ.Theme.{question.Theme}", language),
            text.Title,
            Math.Abs((int)child.Side - (int)parentSide) switch
            {
                0 => ParentComparisonKind.Same,
                1 => ParentComparisonKind.Near,
                _ => ParentComparisonKind.Far,
            },
            Words(text, child.Side),
            Words(text, parentSide),
            child.Position,
            ParentQuestionSides.PositionOf(parentAnswer),
            text.TalkQuestion);
    }

    private static string Words(ParentQuestionText text, ParentQuestionSide side) => side switch
    {
        ParentQuestionSide.Low => text.Low,
        ParentQuestionSide.High => text.High,
        _ => text.Middle,
    };
}
