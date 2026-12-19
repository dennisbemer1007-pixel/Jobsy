namespace Jobsy.Core.PerspectiveComparison;

/// <summary>
/// Compares a subject's answers with an observer's on the same item ids (reusable for parent, APK, onboarding).
/// </summary>
public static class PerspectiveComparisonEngine
{
    public static PerspectiveComparisonResult Compare(
        IReadOnlyList<int> itemIds,
        IReadOnlyDictionary<int, int> subjectAnswers,
        IReadOnlyDictionary<int, int> observerAnswers,
        Func<int, PerspectiveComparisonAgreementItem?>? buildAgreement = null,
        Func<int, int, PerspectiveComparisonDifferenceItem?>? buildDifference = null,
        Func<IReadOnlyList<int>, IReadOnlyList<PerspectiveConversationStarter>>? buildConversation = null)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        ArgumentNullException.ThrowIfNull(subjectAnswers);
        ArgumentNullException.ThrowIfNull(observerAnswers);

        var agreements = new List<PerspectiveComparisonAgreementItem>();
        var differences = new List<PerspectiveComparisonDifferenceItem>();
        var diffIds = new List<int>();

        foreach (var itemId in itemIds)
        {
            if (!subjectAnswers.TryGetValue(itemId, out var subject)
                || !observerAnswers.TryGetValue(itemId, out var observer)
                || !BipolarContrastAnswers.IsValid(subject)
                || !BipolarContrastAnswers.IsValid(observer))
            {
                continue;
            }

            if (BipolarContrastAnswers.SameLean(subject, observer))
            {
                var agree = buildAgreement?.Invoke(itemId);
                if (agree is not null)
                {
                    agreements.Add(agree);
                }
            }
            else
            {
                diffIds.Add(itemId);
                var diff = buildDifference?.Invoke(itemId, differences.Count + 1);
                if (diff is not null)
                {
                    differences.Add(diff);
                }
            }
        }

        var conversation = buildConversation?.Invoke(diffIds)
                           ?? [];

        return new PerspectiveComparisonResult(
            itemIds.Count,
            agreements.Count,
            differences.Count,
            agreements,
            differences,
            conversation);
    }
}
