namespace Jobsy.Core.Contracts.Scholen;

/// <param name="Available">False when the child's version of the questions has no parent questions.</param>
/// <param name="NextNumber">First question without an answer; null when all are answered.</param>
public sealed record ParentQuestionnaireStatusDto(
    bool Available,
    int Total,
    int Answered,
    int? NextNumber)
{
    public bool Completed => Available && NextNumber is null;
}

/// <param name="StatementA">Empty when the question has no two sides.</param>
/// <param name="Options">Labels of answer 1 to 5.</param>
public sealed record ParentQuestionnaireQuestionDto(
    int Number,
    int Total,
    string Theme,
    string Lead,
    string Question,
    string StatementA,
    string StatementB,
    IReadOnlyList<string> Options,
    int? CurrentAnswer);

public sealed record ParentQuestionnaireSaveRequest(int Number, int Value);

public enum ParentComparisonKind
{
    Same,
    Near,
    Far,
}

/// <param name="Child">What the child says, in a few words.</param>
/// <param name="ChildPosition">0 (left end) to 100 (right end). Only for drawing: never print it.</param>
public sealed record ParentQuestionnaireComparisonItemDto(
    string Id,
    string Theme,
    string Title,
    ParentComparisonKind Kind,
    string Child,
    string Parent,
    int ChildPosition,
    int ParentPosition,
    string TalkQuestion);

/// <summary>Every question once, in the order of the passport.</summary>
public sealed record ParentQuestionnaireComparisonDto(
    string Headline,
    string Lead,
    IReadOnlyList<ParentQuestionnaireComparisonItemDto> Items,
    string ClosingQuestion);
