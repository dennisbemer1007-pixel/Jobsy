using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Web.Services;

public static class GratisDnaScoring
{
    public static OnboardingImpressionCore Compose(
        GratisDnaStoredAnswers answers,
        int testVersion = AssessmentTestVersions.V1)
    {
        var competency = ProvisionalAssessmentScores.ResolveCompetency(
            null,
            CompetencyTestCatalog.SerializeAnswers(answers.Competency),
            null, null, null, null, null,
            quickScanVersion: testVersion);

        var career = ProvisionalAssessmentScores.ResolveCareer(
            null,
            CareerTestCatalog.SerializeAnswers(answers.Career),
            null, null, null, null, null, null,
            quickScanVersion: testVersion);

        var culture = ProvisionalAssessmentScores.ResolveCulture(
            null,
            CulturePersonalityCatalog.SerializeAnswers(answers.Culture),
            null,
            quickScanVersion: testVersion);

        var values = ProvisionalAssessmentScores.ResolveValues(
            null,
            SchwartzValuesCatalog.SerializeAnswers(answers.Values),
            null, null, null, null, null,
            quickScanVersion: testVersion);

        return OnboardingImpressionComposer.Compose(
            competency.Scores,
            career.Scores,
            culture.Scores,
            values.Scores);
    }

    public static int CountAnswers(GratisDnaStoredAnswers answers)
        => answers.Competency.Count
           + answers.Career.Count
           + answers.Culture.Count
           + answers.Values.Count;
}
