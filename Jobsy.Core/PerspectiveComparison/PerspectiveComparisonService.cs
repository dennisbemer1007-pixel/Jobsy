using Jobsy.Core.Rules;

namespace Jobsy.Core.PerspectiveComparison;

/// <summary>
/// Compares a subject's answers with an observer's on a fixed item set (parents, colleagues, managers).
/// </summary>
public static class PerspectiveComparisonService
{
    public static PerspectiveComparisonResult Compare(
        IReadOnlyList<string> itemIdsInOrder,
        IReadOnlyDictionary<string, int> subjectAnswers,
        IReadOnlyDictionary<string, int> observerAnswers)
    {
        ArgumentNullException.ThrowIfNull(itemIdsInOrder);
        ArgumentNullException.ThrowIfNull(subjectAnswers);
        ArgumentNullException.ThrowIfNull(observerAnswers);

        var agreements = new List<PerspectiveComparisonAgreementItem>();
        var differences = new List<PerspectiveComparisonDifferenceItem>();

        foreach (var itemId in itemIdsInOrder)
        {
            if (!subjectAnswers.TryGetValue(itemId, out var subjectValue)
                || !observerAnswers.TryGetValue(itemId, out var observerValue)
                || !LikertAnswerJson.IsValidAnswer(subjectValue)
                || !LikertAnswerJson.IsValidAnswer(observerValue))
            {
                continue;
            }

            if (PerspectiveLikertSideRules.SameSide(subjectValue, observerValue))
            {
                agreements.Add(new PerspectiveComparisonAgreementItem(itemId, subjectValue, observerValue));
            }
            else
            {
                differences.Add(new PerspectiveComparisonDifferenceItem(
                    itemId,
                    subjectValue,
                    observerValue,
                    PerspectiveLikertSideRules.FromValue(subjectValue),
                    PerspectiveLikertSideRules.FromValue(observerValue)));
            }
        }

        var total = agreements.Count + differences.Count;
        return new PerspectiveComparisonResult(
            total,
            agreements.Count,
            differences.Count,
            agreements,
            differences);
    }
}
