using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;

namespace Jobsy.Core.Scholen.ParentQuestionnaire;

public static class ParentQuestionnaireEligibility
{
    public static bool ChildHasG78V3Answers(PupilCode code)
    {
        if (code.Status != PupilCodeStatus.Completed
            || code.Result is null
            || code.SchoolClass?.QuestionSet != PupilQuestionSet.Groep78)
        {
            return false;
        }

        if (!string.Equals(code.Result.ScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal))
        {
            return false;
        }

        var subject = ParentQuestionnaireAnswersJson.Parse(code.Progress?.AnswersJson);
        return ParentQuestionnaireAnswersJson.HasAllRequired(subject);
    }
}
