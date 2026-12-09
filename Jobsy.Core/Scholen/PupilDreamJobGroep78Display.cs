using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;

namespace Jobsy.Core.Scholen;

/// <summary>Removes school-level and subject-choice advice from dream-job routes for groep 7/8.</summary>
public static class PupilDreamJobGroep78Display
{
    private static readonly string[] SchoolAdviceTokens =
    [
        "vmbo",
        "mavo",
        "havo",
        "vwo",
        "mbo",
        "hbo",
        "praktijkroute",
        "profiel",
        "biologie",
        "scheikunde",
        "diploma",
        "propedeuse",
        "niveau",
    ];

    public static DreamJobRouteStubDto Sanitize(DreamJobRouteStubDto raw, PupilClassContext ctx)
    {
        if (ctx.Set != PupilQuestionSet.Groep78)
        {
            return raw;
        }

        var steps = raw.RouteSteps.Count > 0
            ? new[] { raw.RouteSteps[0] }
            : Array.Empty<string>();

        return raw with
        {
            RouteSteps = steps,
            LearnItems = FilterLines(raw.LearnItems),
            AltRoute = ContainsSchoolAdvice(raw.AltRoute) ? null : raw.AltRoute,
        };
    }

    private static IReadOnlyList<string> FilterLines(IReadOnlyList<string> lines)
        => lines.Where(l => !ContainsSchoolAdvice(l)).ToList();

    private static bool ContainsSchoolAdvice(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        foreach (var token in SchoolAdviceTokens)
        {
            if (text.Contains(token, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
