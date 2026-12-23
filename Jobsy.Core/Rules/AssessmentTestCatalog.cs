using Jobsy.Core.Enums;

namespace Jobsy.Core.Rules;

/// <summary>
/// Per-test metadata for the candidate Tests tab: copy keys, free/deep lengths,
/// and scientific model links (stored here — not hard-coded in markup).
/// </summary>
public static class AssessmentTestCatalog
{
    /// <summary>Free lengths are those of a new test; a stored result keeps the length of its own version.</summary>
    public static readonly AssessmentTestDefinition[] All =
    [
        new(
            AssessmentKind.Personality,
            TitleKey: "Test.Personality.Title",
            LeadKey: "Module.Lead.Personality",
            ScienceNoteKey: "Module.Science.Personality",
            FreeQuestionCount: 25,
            FreeMinutesApprox: 3,
            DeepQuestionCount: 150,
            ModelName: "Big Five (IPIP)",
            ModelUrl: "https://ipip.ori.org/",
            ModelSource:
            "Goldberg et al. (2006), The international personality item pool, Journal of Research in Personality 40(1), https://doi.org/10.1016/j.jrp.2005.08.007",
            FreeStartHref: "/candidate/personality",
            DeepStartHref: "/candidate/deep-analysis/competence"),
        new(
            AssessmentKind.Competence,
            TitleKey: "Test.Competence.Title",
            LeadKey: "Module.Lead.Competence",
            ScienceNoteKey: "Module.Science.Competence",
            FreeQuestionCount: 24,
            FreeMinutesApprox: 4,
            DeepQuestionCount: 150,
            ModelName: "Gedrags- en situatievragen (Lobsy)",
            ModelUrl: "https://doi.org/10.1037/0021-9010.90.6.1185",
            ModelSource:
            "Eigen vragen van Lobsy. Achtergrond: Bartram (2005), The Great Eight Competencies, Journal of Applied Psychology 90(6); McDaniel et al. (2007), Situational judgment tests, Personnel Psychology 60(1)",
            FreeStartHref: "/candidate/competencies",
            DeepStartHref: "/candidate/deep-analysis/competence"),
        new(
            AssessmentKind.Career,
            TitleKey: "Test.Career.Title",
            LeadKey: "Module.Lead.Career",
            ScienceNoteKey: "Module.Science.Career",
            FreeQuestionCount: 30,
            FreeMinutesApprox: 4,
            DeepQuestionCount: 200,
            ModelName: "RIASEC (Holland)",
            ModelUrl: "https://www.onetcenter.org/IP.html",
            ModelSource:
            "Holland (1959), A theory of vocational choice, Journal of Counseling Psychology 6(1), https://doi.org/10.1037/h0040767",
            FreeStartHref: "/candidate/career",
            DeepStartHref: "/candidate/deep-analysis/career"),
        new(
            AssessmentKind.Culture,
            TitleKey: "Test.Culture.Title",
            LeadKey: "Module.Lead.Culture",
            ScienceNoteKey: "Module.Science.Culture",
            FreeQuestionCount: 24,
            FreeMinutesApprox: 3,
            DeepQuestionCount: 150,
            ModelName: "Organizational Culture Profile + OCAI",
            ModelUrl: "https://doi.org/10.2307/256404",
            ModelSource:
            "O'Reilly, Chatman & Caldwell (1991), Academy of Management Journal 34(3). OCAI: Cameron & Quinn (2011), Diagnosing and Changing Organizational Culture",
            FreeStartHref: "/candidate/culture",
            DeepStartHref: "/candidate/deep-analysis/culture"),
        new(
            AssessmentKind.Values,
            TitleKey: "Test.Values.Title",
            LeadKey: "Module.Lead.Values",
            ScienceNoteKey: "Module.Science.Values",
            FreeQuestionCount: 20,
            FreeMinutesApprox: 3,
            DeepQuestionCount: 150,
            ModelName: "Schwartz Value Model",
            ModelUrl: "https://doi.org/10.9707/2307-0919.1116",
            ModelSource:
            "Schwartz (2012), An overview of the Schwartz theory of basic values, Online Readings in Psychology and Culture 2(1)",
            FreeStartHref: "/candidate/values",
            DeepStartHref: "/candidate/deep-analysis/values")
    ];

    public static AssessmentTestDefinition? TryGet(AssessmentKind kind)
        => All.FirstOrDefault(t => t.Kind == kind);

    public static AssessmentTestDefinition? TryGetByKey(string? key)
    {
        if (!AssessmentKindLabels.TryParse(key, out var kind))
        {
            return null;
        }

        return TryGet(kind);
    }

    public static string DetailHref(AssessmentKind kind)
        => $"/profiel/tests/{AssessmentKindLabels.ToSlug(kind)}";
}

public sealed record AssessmentTestDefinition(
    AssessmentKind Kind,
    string TitleKey,
    string LeadKey,
    string ScienceNoteKey,
    int FreeQuestionCount,
    int FreeMinutesApprox,
    int DeepQuestionCount,
    string ModelName,
    string ModelUrl,
    string ModelSource,
    string FreeStartHref,
    string DeepStartHref)
{
    public string Key => AssessmentKindLabels.ToSlug(Kind);
    public string DetailHref => AssessmentTestCatalog.DetailHref(Kind);
}
