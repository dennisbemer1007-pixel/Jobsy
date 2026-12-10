using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Core.Scholen;

/// <summary>Resolves the question-set definition for a pupil session (pinned scoring version wins).</summary>
public static class PupilSessionQuestionSet
{
    public static PupilQuestionSetDef Resolve(IPupilQuestionSetRegistry registry, PupilCode code, bool contrastQuestionsEnabled = false)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(code);

        if (code.SchoolClass?.QuestionSet == PupilQuestionSet.Groep78)
        {
            var version = PupilG78SessionVersions.Resolve(code, contrastQuestionsEnabled);
            return registry.ForClass(code.SchoolClass, version);
        }

        return registry.ForClass(code.SchoolClass!);
    }

    public static PupilQuestionSetDef Resolve(IPupilQuestionSetRegistry registry, SchoolClass schoolClass, PupilProgress? progress, PupilResult? result, bool contrastQuestionsEnabled = false)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(schoolClass);

        if (schoolClass.QuestionSet == PupilQuestionSet.Groep78)
        {
            var pinned = progress?.QuestionScoringVersion;
            if (string.IsNullOrEmpty(pinned))
            {
                pinned = result?.ScoringVersion;
            }

            if (!string.IsNullOrEmpty(pinned))
            {
                return registry.ForClass(schoolClass, PupilG78ScoringVersions.NormalizeOrDefault(pinned, contrastQuestionsEnabled));
            }

            var version = PupilG78ScoringVersions.NormalizeOrDefault(null, contrastQuestionsEnabled);
            return registry.ForClass(schoolClass, version);
        }

        return registry.ForClass(schoolClass);
    }
}
