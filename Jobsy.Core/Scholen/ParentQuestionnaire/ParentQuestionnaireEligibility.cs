using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen.ParentQuestionnaire;

public static class ParentQuestionnaireEligibility
{
    public static bool ChildHasRequiredG78V3Answers(PupilCode? code)
    {
        if (code?.Result is null || code.Progress is null)
        {
            return false;
        }

        if (!string.Equals(code.Result.ScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal)
            && !string.Equals(code.Progress.QuestionScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal))
        {
            return false;
        }

        var answers = LikertAnswerJson.Parse(code.Progress.AnswersJson, maxQuestionId: 10_000);
        foreach (var id in ParentQuestionnaireCatalog.ItemIds)
        {
            if (!answers.TryGetValue(id, out var raw) || !LikertAnswerJson.IsValidAnswer(raw))
            {
                return false;
            }
        }

        return true;
    }
}
