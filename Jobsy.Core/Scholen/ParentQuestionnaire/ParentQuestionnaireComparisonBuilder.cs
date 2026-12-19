using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.PerspectiveComparison;

namespace Jobsy.Core.Scholen.ParentQuestionnaire;

public static class ParentQuestionnaireComparisonBuilder
{
    public static ParentQuestionnaireComparisonDto Build(
        IReadOnlyDictionary<string, int> subjectAnswers,
        IReadOnlyDictionary<string, int> observerAnswers,
        Func<string, string> resolve,
        string childNameDisplay)
    {
        var comparison = PerspectiveComparisonService.Compare(
            ParentQuestionnaireCatalog.ItemIdsInOrder,
            subjectAnswers,
            observerAnswers);

        var agreements = comparison.Agreements
            .Select(a => ToAgreementItem(a, resolve))
            .ToList();

        var differences = comparison.Differences
            .Select(d => ToDifferenceItem(d, resolve, childNameDisplay))
            .ToList();

        var talkStarters = differences
            .Select(d => new ParentQuestionnaireTalkStarterDto(
                resolve(ParentQuestionnaireCatalog.ConversationTopicKey(d.ItemId)),
                resolve(ParentQuestionnaireCatalog.ConversationQuestionKey(d.ItemId))))
            .ToList();

        talkStarters.Add(new ParentQuestionnaireTalkStarterDto(
            resolve("Ouder.PQ.Talk.MetaTopic"),
            resolve("Ouder.PQ.Talk.MetaQuestion")));

        var diffCount = comparison.DifferenceCount;
        var headline = diffCount == 0
            ? resolve("Ouder.PQ.Result.Headline.AllAgree")
            : string.Format(resolve("Ouder.PQ.Result.Headline.WithDiff"), diffCount);

        var lead = string.Format(
            resolve("Ouder.PQ.Result.Lead"),
            comparison.AgreementCount,
            diffCount);

        return new ParentQuestionnaireComparisonDto(
            Enabled: true,
            Total: comparison.TotalItems,
            AgreementCount: comparison.AgreementCount,
            DifferenceCount: diffCount,
            SummaryHeadline: headline,
            SummaryLead: lead,
            Agreements: agreements,
            Differences: differences,
            TalkStarters: talkStarters,
            KeepPasportNote: resolve("Ouder.PQ.Result.KeepPasport"));
    }

    private static ParentQuestionnaireComparisonItemDto ToAgreementItem(
        PerspectiveComparisonAgreementItem item,
        Func<string, string> resolve)
    {
        var index = ParentQuestionnaireCatalog.IndexOf(item.ItemId);
        return new ParentQuestionnaireComparisonItemDto(
            item.ItemId,
            index,
            ThemeTag(index, item.ItemId, resolve),
            resolve(ParentQuestionnaireCatalog.AgreementTitleKey(item.ItemId)),
            SubjectPick: Pick(item.SubjectValue, item.ItemId, resolve, isParent: false),
            ObserverPick: Pick(item.ObserverValue, item.ItemId, resolve, isParent: true),
            Note: resolve(ParentQuestionnaireCatalog.AgreementBodyKey(item.ItemId)));
    }

    private static ParentQuestionnaireComparisonItemDto ToDifferenceItem(
        PerspectiveComparisonDifferenceItem item,
        Func<string, string> resolve,
        string childNameDisplay)
    {
        var index = ParentQuestionnaireCatalog.IndexOf(item.ItemId);
        return new ParentQuestionnaireComparisonItemDto(
            item.ItemId,
            index,
            ThemeTag(index, item.ItemId, resolve),
            resolve(ParentQuestionnaireCatalog.DifferenceTitleKey(item.ItemId)),
            SubjectPick: Pick(item.SubjectValue, item.ItemId, resolve, isParent: false, childNameDisplay),
            ObserverPick: Pick(item.ObserverValue, item.ItemId, resolve, isParent: true),
            Note: resolve(ParentQuestionnaireCatalog.DifferenceNoteKey(item.ItemId)));
    }

    private static string ThemeTag(int index, string itemId, Func<string, string> resolve)
        => string.Format(
            resolve("Ouder.PQ.Result.ItemTag"),
            index,
            resolve(ParentQuestionnaireCatalog.ThemeKey(itemId)));

    private static ParentQuestionnaireComparisonPickDto Pick(
        int value,
        string itemId,
        Func<string, string> resolve,
        bool isParent,
        string? childNameDisplay = null)
    {
        var label = resolve(ParentQuestionnaireCatalog.ContrastAnswerLabelKey(value));
        var pole = PerspectiveLikertSideRules.DominantPole(value);
        var quote = pole is null
            ? resolve("Ouder.PQ.Result.Quote.Neutral")
            : QuoteForSide(itemId, pole.Value, resolve, isParent);

        var who = isParent
            ? resolve("Ouder.PQ.Result.Who.Parent")
            : string.Format(resolve("Ouder.PQ.Result.Who.Child"), childNameDisplay ?? resolve("Ouder.PQ.ChildPlaceholder"));

        return new ParentQuestionnaireComparisonPickDto(who, label, quote);
    }

    private static string QuoteForSide(string itemId, char side, Func<string, string> resolve, bool isParent)
    {
        var key = isParent
            ? ParentQuestionnaireCatalog.ParentSideKey(itemId, side)
            : ParentQuestionnaireCatalog.ChildSideKey(itemId, side);
        var text = resolve(key);
        return QuoteWrap(text);
    }

    internal static string QuoteWrap(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return "";
        }

        var trimmed = text.Trim().TrimEnd('.');
        return $"\"{trimmed}.\"";
    }
}
