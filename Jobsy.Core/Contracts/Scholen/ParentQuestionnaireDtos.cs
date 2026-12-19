namespace Jobsy.Core.Contracts.Scholen;

public sealed record ParentQuestionnairePortalDto(
    bool FeatureEnabled,
    bool Eligible,
    bool Completed,
    bool CanStart,
    int AnsweredCount);

public sealed record ParentQuestionnaireQuestionDto(
    int ItemId,
    int DisplayNumber,
    int TotalQuestions,
    string ThemeBadge,
    string SituationPrompt,
    string PromptHeading,
    string ChildOptionA,
    string ChildOptionB,
    string ParentOptionA,
    string ParentOptionB,
    IReadOnlyList<ParentQuestionnaireScaleOptionDto> ScaleOptions,
    int? CurrentAnswer,
    bool HasPrevious,
    bool HasNext);

public sealed record ParentQuestionnaireScaleOptionDto(int Value, string Label);

public sealed record ParentQuestionnaireComparisonPortalDto(
    bool Enabled,
    int TotalQuestions,
    int AgreementCount,
    int DifferenceCount,
    string SummaryHeadline,
    string SummaryLead,
    IReadOnlyList<ParentQuestionnaireAgreementCardDto> Agreements,
    IReadOnlyList<ParentQuestionnaireDifferenceCardDto> Differences,
    IReadOnlyList<ParentQuestionnaireTalkCardDto> ConversationStarters);

public sealed record ParentQuestionnaireAgreementCardDto(
    int DisplayNumber,
    string SectionTag,
    string Title,
    string Body);

public sealed record ParentQuestionnaireDifferenceCardDto(
    int DisplayOrder,
    string Title,
    string ChildChoiceLabel,
    string ChildQuote,
    string ParentChoiceLabel,
    string ParentQuote,
    string Note);

public sealed record ParentQuestionnaireTalkCardDto(string Category, string Question);

public sealed record ParentQuestionnaireAnswerRequest(int Answer);
