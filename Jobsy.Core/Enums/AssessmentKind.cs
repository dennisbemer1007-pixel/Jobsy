namespace Jobsy.Core.Enums;

/// <summary>
/// Separate assessment modules: competence (behaviour and work situations), career (RIASEC),
/// culture (work environment preferences), values (Schwartz) and personality (Big Five / IPIP).
/// Results from before <see cref="AssessmentTestVersions.V4"/> scored Big Five items under competence.
/// </summary>
public enum AssessmentKind
{
    Competence = 0,
    Career = 1,
    Culture = 2,
    Values = 3,

    /// <summary>Big Five personality, scored on its own and never relabelled to competencies.</summary>
    Personality = 4
}

public static class AssessmentKindLabels
{
    public const string Competence = "competence";
    public const string Career = "career";
    public const string Culture = "culture";
    public const string Values = "values";
    public const string Personality = "personality";

    public static bool TryParse(string? value, out AssessmentKind kind)
    {
        if (string.Equals(value, Competence, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "competentie", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "competenties", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "competency", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "competencies", StringComparison.OrdinalIgnoreCase))
        {
            kind = AssessmentKind.Competence;
            return true;
        }

        if (string.Equals(value, Career, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "beroep", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "beroepen", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "riasec", StringComparison.OrdinalIgnoreCase))
        {
            kind = AssessmentKind.Career;
            return true;
        }

        if (string.Equals(value, Culture, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "cultuur", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "cultuurscan", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "gedrag", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "disc", StringComparison.OrdinalIgnoreCase))
        {
            // Legacy "disc" / "gedrag" slugs redirect to the culture scan.
            kind = AssessmentKind.Culture;
            return true;
        }

        if (string.Equals(value, Values, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "waarden", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "drijfveren", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "schwartz", StringComparison.OrdinalIgnoreCase))
        {
            kind = AssessmentKind.Values;
            return true;
        }

        if (string.Equals(value, Personality, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "persoonlijkheid", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "bigfive", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "big-five", StringComparison.OrdinalIgnoreCase))
        {
            kind = AssessmentKind.Personality;
            return true;
        }

        kind = default;
        return false;
    }

    public static AssessmentKind ParseOrDefault(string? value, AssessmentKind fallback = AssessmentKind.Competence)
        => TryParse(value, out var kind) ? kind : fallback;

    /// <summary>
    /// The paid Big Five deep analysis is stored under <see cref="AssessmentKind.Competence"/>, from the time
    /// both were one test. Existing purchases and reports depend on that key.
    /// </summary>
    public static AssessmentKind ForDeepAnalysis(AssessmentKind kind)
        => kind == AssessmentKind.Personality ? AssessmentKind.Competence : kind;

    public static string ToSlug(AssessmentKind kind) => kind switch
    {
        AssessmentKind.Career => Career,
        AssessmentKind.Culture => Culture,
        AssessmentKind.Values => Values,
        AssessmentKind.Personality => Personality,
        _ => Competence
    };

    public static string ToDutch(AssessmentKind kind) => kind switch
    {
        AssessmentKind.Career => "Beroepentest",
        AssessmentKind.Culture => "Cultuurscan",
        AssessmentKind.Values => "Waarden & drijfveren",
        AssessmentKind.Personality => "Persoonlijkheidstest",
        _ => "Competentietest"
    };
}
