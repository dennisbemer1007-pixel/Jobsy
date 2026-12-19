namespace Jobsy.Core.Contracts.Scholen;

public sealed record ParentQuestionnaireStatusDto(
    bool Enabled,
    bool ChildEligible,
    bool ParentCompleted,
    int AnsweredCount,
    string? ContinueAtItemId);

public sealed record ParentQuestionnaireQuestionDto(
    string ItemId,
    int Index,
    int Total,
    string SituationText,
    string QuestionText,
    string StatementA,
    string StatementB,
    string ThemeLabel,
    string WorldLabel,
    int? CurrentAnswer,
    string ReassuranceNote);

public sealed record ParentQuestionnaireSaveRequest(string ItemId, int Value);

public sealed record ParentQuestionnaireComparisonPickDto(
    string WhoLabel,
    string ChoiceLabel,
    string Quote);

public sealed record ParentQuestionnaireComparisonItemDto(
    string ItemId,
    int Index,
    string ThemeTag,
    string Title,
    ParentQuestionnaireComparisonPickDto SubjectPick,
    ParentQuestionnaireComparisonPickDto ObserverPick,
    string Note);

public sealed record ParentQuestionnaireComparisonDto(
    bool Enabled,
    int Total,
    int AgreementCount,
    int DifferenceCount,
    string SummaryHeadline,
    string SummaryLead,
    IReadOnlyList<ParentQuestionnaireComparisonItemDto> Agreements,
    IReadOnlyList<ParentQuestionnaireComparisonItemDto> Differences,
    IReadOnlyList<ParentQuestionnaireTalkStarterDto> TalkStarters,
    string KeepPasportNote);

public sealed record ParentQuestionnaireTalkStarterDto(string Topic, string Question);
