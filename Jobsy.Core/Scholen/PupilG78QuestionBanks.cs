namespace Jobsy.Core.Scholen;

/// <summary>Session-scoped G78 banks (never choose by item id alone). g78-3: resolved by session version.</summary>
internal static class PupilG78QuestionBanks
{
    private static readonly PupilQuestionBank V1 = new();
    private static readonly PupilQuestionBankG78V2 V2 = new();

    internal static IPupilQuestionBank ForSession(bool contrastV2) => contrastV2 ? V2 : V1;

    internal static IEnumerable<PupilQuestion> ContrastQuestions(bool contrastV2)
        => contrastV2 ? V2.Questions : [];
}
