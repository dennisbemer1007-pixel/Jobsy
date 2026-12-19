using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Core.Scholen.PupilPassport;

public sealed record ParentPassportConversationPdfModel(
    bool Enabled,
    string Language,
    string ClassLabel,
    string SchoolName,
    string DisplayName,
    string DateLabel,
    ParentQuestionnaireComparisonPortalDto Comparison);
