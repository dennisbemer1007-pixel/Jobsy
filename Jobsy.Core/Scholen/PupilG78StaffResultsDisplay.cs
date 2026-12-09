using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;

namespace Jobsy.Core.Scholen;

/// <summary>Staff-facing RIASEC / value labels (facts only for G78).</summary>
public static class PupilG78StaffResultsDisplay
{
    public static string? InterestHollandCode(PupilResult? result, PupilProgress? progress, PupilQuestionSet questionSet)
    {
        if (result is null || questionSet != PupilQuestionSet.Groep78)
        {
            return result?.HollandCode;
        }

        return PupilG78Signal.DisplayHollandCode(result, progress);
    }

    public static string InterestDisplay(PupilResult? result, PupilProgress? progress, PupilQuestionSet questionSet)
    {
        var code = InterestHollandCode(result, progress, questionSet);
        return string.IsNullOrWhiteSpace(code) ? PupilG78Signal.NoClearPictureNl : code.Trim();
    }

    public static string? TopValueKey(PupilResult? result, PupilProgress? progress, PupilQuestionSet questionSet)
    {
        if (result is null || questionSet != PupilQuestionSet.Groep78)
        {
            return result?.TopValue;
        }

        return PupilG78Signal.FactualTopValueKey(result, progress);
    }
}
