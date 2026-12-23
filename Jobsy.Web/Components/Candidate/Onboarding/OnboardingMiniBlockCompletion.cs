using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Web.Components.Candidate.Onboarding;

/// <summary>
/// Per-block mini (5/5) completion for onboarding steps 7–10. Answers are scoped per assessment store, not by id overlap across blocks.
/// </summary>
internal static class OnboardingMiniBlockCompletion
{
    /// <summary>Unset or 0 stored version uses tier default (V4 when TestsV2); otherwise normalize stored version.</summary>
    public static int ResolveQuickScanVersion(int? storedVersion, bool testsV2Enabled)
    {
        if (storedVersion is not int v || v <= 0)
        {
            return AssessmentTestVersions.ForNew(testsV2Enabled);
        }

        return AssessmentTestVersions.Normalize(v);
    }

    public static AssessmentKind AssessmentKindForWizardStep(int step) => step switch
    {
        8 => AssessmentKind.Career,
        9 => AssessmentKind.Culture,
        10 => AssessmentKind.Values,
        _ => AssessmentKind.Competence
    };

    public static int[] MiniQuestionIds(int wizardStep, int quickScanVersion)
        => TestDepthRules.MiniIds(AssessmentKindForWizardStep(wizardStep), quickScanVersion);

    public static bool IsMiniBlockComplete(
        int wizardStep,
        int quickScanVersion,
        IReadOnlyDictionary<int, int> answers)
    {
        var miniIds = MiniQuestionIds(wizardStep, quickScanVersion);
        var kind = AssessmentKindForWizardStep(wizardStep);
        return miniIds.All(id =>
            answers.TryGetValue(id, out var value) && TestDepthRules.IsValidAnswer(kind, quickScanVersion, id, value));
    }

    public static bool IsMiniBlockComplete(
        AssessmentKind kind,
        int quickScanVersion,
        Dictionary<string, int>? answers)
    {
        if (answers is not { Count: > 0 })
        {
            return false;
        }

        var miniIds = TestDepthRules.MiniIds(kind, quickScanVersion);
        return miniIds.All(id =>
            answers.TryGetValue(id.ToString(), out var value)
            && TestDepthRules.IsValidAnswer(kind, quickScanVersion, id, value));
    }

    public static int FirstUnansweredMiniIndex(
        int wizardStep,
        int quickScanVersion,
        IReadOnlyDictionary<int, int> answers)
    {
        var miniIds = MiniQuestionIds(wizardStep, quickScanVersion);
        var kind = AssessmentKindForWizardStep(wizardStep);
        for (var i = 0; i < miniIds.Length; i++)
        {
            if (!answers.TryGetValue(miniIds[i], out var value)
                || !TestDepthRules.IsValidAnswer(kind, quickScanVersion, miniIds[i], value))
            {
                return i;
            }
        }

        return Math.Max(0, miniIds.Length - 1);
    }

    public static Dictionary<int, int> ScopeToMiniIds(
        AssessmentKind kind,
        int quickScanVersion,
        IReadOnlyDictionary<int, int> source)
    {
        var allowed = TestDepthRules.MiniIds(kind, quickScanVersion).ToHashSet();
        var scoped = new Dictionary<int, int>();
        foreach (var (id, value) in source)
        {
            if (allowed.Contains(id) && TestDepthRules.IsValidAnswer(kind, quickScanVersion, id, value))
            {
                scoped[id] = value;
            }
        }

        return scoped;
    }

    public static Dictionary<int, int> MergeVisible(
        int wizardStep,
        int quickScanVersion,
        IReadOnlyDictionary<int, int> serverAnswers,
        IReadOnlyDictionary<int, int> sessionAnswers)
    {
        var miniIds = MiniQuestionIds(wizardStep, quickScanVersion);
        var merged = new Dictionary<int, int>();
        foreach (var id in miniIds)
        {
            if (sessionAnswers.TryGetValue(id, out var session))
            {
                merged[id] = session;
            }
            else if (serverAnswers.TryGetValue(id, out var server))
            {
                merged[id] = server;
            }
        }

        return merged;
    }
}
