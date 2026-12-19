namespace Jobsy.Core.PerspectiveComparison;

public sealed record PerspectiveComparisonAgreementItem(
    int ItemId,
    string Headline,
    string Summary);

public sealed record PerspectiveComparisonDifferenceItem(
    int ItemId,
    int DisplayOrder,
    string Headline,
    string SubjectChoiceLabel,
    string SubjectQuote,
    string ObserverChoiceLabel,
    string ObserverQuote,
    string WarmNote);

public sealed record PerspectiveConversationStarter(
    string Category,
    string Question);

public sealed record PerspectiveComparisonResult(
    int TotalItems,
    int AgreementCount,
    int DifferenceCount,
    IReadOnlyList<PerspectiveComparisonAgreementItem> Agreements,
    IReadOnlyList<PerspectiveComparisonDifferenceItem> Differences,
    IReadOnlyList<PerspectiveConversationStarter> ConversationStarters);
