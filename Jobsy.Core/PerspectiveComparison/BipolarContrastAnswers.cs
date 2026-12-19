using Jobsy.Core.Rules;

namespace Jobsy.Core.PerspectiveComparison;

/// <summary>Shared five-point bipolar contrast scale (g78-2/g78-3 parent & pupil).</summary>
public static class BipolarContrastAnswers
{
    public static bool IsValid(int value) => LikertAnswerJson.IsValidAnswer(value);

    public static BipolarAnswerLean ClassifyLean(int answerValue) => answerValue switch
    {
        1 or 2 => BipolarAnswerLean.LeanA,
        3 => BipolarAnswerLean.Neutral,
        4 or 5 => BipolarAnswerLean.LeanB,
        _ => BipolarAnswerLean.Neutral,
    };

    public static bool SameLean(int subjectAnswer, int observerAnswer)
        => ClassifyLean(subjectAnswer) == ClassifyLean(observerAnswer);
}
