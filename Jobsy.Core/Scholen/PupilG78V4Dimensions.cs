using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>Dimension codes of the four independent g78-4 constructs. List order is the tie-break order.</summary>
public static class PupilG78V4Dimensions
{
    public const string Openheid = "BigFiveOpenheid";
    public const string Zorgvuldigheid = "BigFiveZorgvuldigheid";
    public const string Extraversie = "BigFiveExtraversie";
    public const string Vriendelijkheid = "BigFiveVriendelijkheid";
    public const string Stabiliteit = "BigFiveStabiliteit";

    public const string Samenwerken = "Samenwerken";
    public const string PlannenEnOrganiseren = "PlannenEnOrganiseren";
    public const string Communiceren = "Communiceren";
    public const string Doorzetten = "Doorzetten";
    public const string ProblemenOplossen = "ProblemenOplossen";
    public const string CreatiefDenken = "CreatiefDenken";

    /// <summary>Low mean = left pole (samen), high mean = right pole (zelfstandig).</summary>
    public const string EnvSamenVsAlleen = "EnvSamenVsAlleen";
    public const string EnvStructuurVsVrijheid = "EnvStructuurVsVrijheid";
    public const string EnvRustVsDynamiek = "EnvRustVsDynamiek";
    public const string EnvBetekenisVsResultaat = "EnvBetekenisVsResultaat";

    public static readonly IReadOnlyList<string> Personality =
        [Openheid, Zorgvuldigheid, Extraversie, Vriendelijkheid, Stabiliteit];

    public static readonly IReadOnlyList<string> Interests =
    [
        CareerTestCatalog.Realistic,
        CareerTestCatalog.Investigative,
        CareerTestCatalog.Artistic,
        CareerTestCatalog.Social,
        CareerTestCatalog.Enterprising,
        CareerTestCatalog.Conventional,
    ];

    public static readonly IReadOnlyList<string> Competencies =
        [Samenwerken, PlannenEnOrganiseren, Communiceren, Doorzetten, ProblemenOplossen, CreatiefDenken];

    public static readonly IReadOnlyList<string> Environment =
        [EnvSamenVsAlleen, EnvStructuurVsVrijheid, EnvRustVsDynamiek, EnvBetekenisVsResultaat];

    public static string InterestFor(char letter) => char.ToUpperInvariant(letter) switch
    {
        'R' => CareerTestCatalog.Realistic,
        'I' => CareerTestCatalog.Investigative,
        'A' => CareerTestCatalog.Artistic,
        'S' => CareerTestCatalog.Social,
        'E' => CareerTestCatalog.Enterprising,
        'C' => CareerTestCatalog.Conventional,
        _ => throw new ArgumentOutOfRangeException(nameof(letter), letter, "Not a RIASEC letter."),
    };

    public static char LetterOf(string interest) => interest[0];
}
