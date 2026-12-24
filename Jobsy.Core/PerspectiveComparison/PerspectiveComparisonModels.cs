namespace Jobsy.Core.PerspectiveComparison;

public sealed record PerspectiveComparisonItemInput(
    string ItemId,
    int SubjectValue,
    int ObserverValue);

public sealed record PerspectiveComparisonAgreementItem(
    string ItemId,
    int SubjectValue,
    int ObserverValue);

public sealed record PerspectiveComparisonDifferenceItem(
    string ItemId,
    int SubjectValue,
    int ObserverValue,
    PerspectiveLikertSide SubjectSide,
    PerspectiveLikertSide ObserverSide);

public sealed record PerspectiveComparisonResult(
    int TotalItems,
    int AgreementCount,
    int DifferenceCount,
    IReadOnlyList<PerspectiveComparisonAgreementItem> Agreements,
    IReadOnlyList<PerspectiveComparisonDifferenceItem> Differences);
