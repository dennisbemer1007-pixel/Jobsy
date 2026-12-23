using Jobsy.Core.Entities;
using Jobsy.Core.Enums;

namespace Jobsy.Core.Rules;

/// <summary>How a module item is answered. Decides the scale length and the labels on screen.</summary>
public enum AssessmentItemFormat
{
    /// <summary>1–5, does not fit → fits very well (personality statements).</summary>
    Agreement = 0,

    /// <summary>1–5, almost never → almost always (observable behaviour).</summary>
    Frequency = 1,

    /// <summary>Four concrete reactions to a short work situation. The stored value is the chosen option (1–4).</summary>
    Situation = 2,

    /// <summary>1–5, not at all interesting → very interesting (activities).</summary>
    Interest = 3,

    /// <summary>1–5, not at all for me → completely for me (work environment).</summary>
    Preference = 4,

    /// <summary>1–6, not like me at all → very much like me (values, portrait style).</summary>
    Likeness = 5
}

/// <param name="Scale">Scale code inside the module, never a scale from another module.</param>
/// <param name="OptionWeights">Situation items only: 1–5 score per option, in display order.</param>
public sealed record AssessmentModuleItem(
    int Id,
    string Scale,
    bool Reverse,
    AssessmentItemFormat Format,
    string TextKey,
    IReadOnlyList<int>? OptionWeights = null)
{
    public int MaxAnswer => AssessmentModuleCatalog.MaxAnswer(Format);

    public bool IsValidAnswer(int value) => value >= 1 && value <= MaxAnswer;

    /// <summary>Text keys of the four reactions; empty for scale items.</summary>
    public IReadOnlyList<string> OptionTextKeys => Format == AssessmentItemFormat.Situation
        ? [TextKey + ".A", TextKey + ".B", TextKey + ".C", TextKey + ".D"]
        : [];
}

/// <summary>
/// Five separate adult modules (<see cref="AssessmentTestVersions.V4"/>). Each module only measures its own
/// construct: Big Five traits are never presented as competencies, and culture holds no personality facets.
/// Ids 1..<see cref="QuickCount"/> are the quick scan, in screen order; the ids after that extend it to the
/// standard length. Results from V1–V3 keep their own items and scoring.
/// </summary>
public static class AssessmentModuleCatalog
{
    public static class PersonalityScales
    {
        public const string Openness = "Openness";
        public const string Conscientiousness = "Conscientiousness";
        public const string Extraversion = "Extraversion";
        public const string Agreeableness = "Agreeableness";
        public const string EmotionalStability = "EmotionalStability";

        /// <summary>OCEAN order.</summary>
        public static readonly string[] All =
            [Openness, Conscientiousness, Extraversion, Agreeableness, EmotionalStability];
    }

    public static class CompetenceScales
    {
        public const string Collaborating = "Samenwerken";
        public const string Planning = "PlannenOrganiseren";
        public const string Communicating = "Communiceren";
        public const string ResultFocus = "Resultaatgerichtheid";
        public const string ProblemSolving = "ProbleemoplossendVermogen";
        public const string Adaptability = "Aanpassingsvermogen";
        public const string CustomerFocus = "Klantgerichtheid";
        public const string Initiative = "Initiatief";

        public static readonly string[] All =
        [
            Collaborating, Planning, Communicating, ResultFocus,
            ProblemSolving, Adaptability, CustomerFocus, Initiative
        ];
    }

    public static class CultureScales
    {
        /// <summary>Low = structure, high = autonomy.</summary>
        public const string Autonomy = "StructureAutonomy";

        /// <summary>Low = individual, high = team.</summary>
        public const string Team = "IndividualTeam";

        /// <summary>Low = stability, high = innovation.</summary>
        public const string Innovation = "StabilityInnovation";

        /// <summary>Low = result, high = relation.</summary>
        public const string Relation = "ResultRelation";

        /// <summary>Low = calm, high = pace.</summary>
        public const string Pace = "CalmPace";

        /// <summary>Low = hierarchy, high = equality.</summary>
        public const string Equality = "HierarchyEquality";

        public static readonly string[] All = [Autonomy, Team, Innovation, Relation, Pace, Equality];
    }

    public static class ValueScales
    {
        public const string SelfDirection = "SelfDirection";
        public const string Stimulation = "Stimulation";
        public const string Hedonism = "Hedonism";
        public const string Achievement = "SchwartzAchievement";
        public const string Power = "Power";
        public const string Security = "Security";
        public const string Conformity = "Conformity";
        public const string Tradition = "Tradition";
        public const string Benevolence = "Benevolence";
        public const string Universalism = "Universalism";

        public static readonly string[] All =
        [
            SelfDirection, Stimulation, Hedonism, Achievement, Power,
            Security, Conformity, Tradition, Benevolence, Universalism
        ];
    }

    /// <summary>First-round order: the first five cover the four matching axes, so a mini block can be scored.</summary>
    private static readonly string[] CompetenceRound =
    [
        CompetenceScales.Collaborating, CompetenceScales.ResultFocus, CompetenceScales.Adaptability,
        CompetenceScales.ProblemSolving, CompetenceScales.Communicating, CompetenceScales.Planning,
        CompetenceScales.CustomerFocus, CompetenceScales.Initiative
    ];

    private static readonly string[] CareerRound =
    [
        CareerTestCatalog.Realistic, CareerTestCatalog.Investigative, CareerTestCatalog.Social,
        CareerTestCatalog.Enterprising, CareerTestCatalog.Conventional, CareerTestCatalog.Artistic
    ];

    /// <summary>First-round order: the first five cover the axes company profiles know.</summary>
    private static readonly string[] CultureRound =
    [
        CultureScales.Autonomy, CultureScales.Team, CultureScales.Innovation,
        CultureScales.Relation, CultureScales.Equality, CultureScales.Pace
    ];

    /// <summary>First-round order: the first five cover one value per workplace driver.</summary>
    private static readonly string[] ValuesRound =
    [
        ValueScales.SelfDirection, ValueScales.Benevolence, ValueScales.Achievement,
        ValueScales.Security, ValueScales.Universalism, ValueScales.Stimulation,
        ValueScales.Conformity, ValueScales.Power, ValueScales.Tradition, ValueScales.Hedonism
    ];

    /// <summary>
    /// Option weights per situation item, in display order A–D. The most effective reaction sits on a
    /// different letter each time, so choosing one letter throughout does not pay off.
    /// </summary>
    private static readonly Dictionary<string, int[]> SituationWeights = new(StringComparer.Ordinal)
    {
        [CompetenceScales.Collaborating] = [2, 5, 1, 3],
        [CompetenceScales.ResultFocus] = [3, 1, 5, 2],
        [CompetenceScales.Adaptability] = [1, 3, 2, 5],
        [CompetenceScales.ProblemSolving] = [5, 2, 3, 1],
        [CompetenceScales.Communicating] = [2, 1, 5, 3],
        [CompetenceScales.Planning] = [1, 5, 3, 2],
        [CompetenceScales.CustomerFocus] = [3, 2, 1, 5],
        [CompetenceScales.Initiative] = [5, 1, 3, 2]
    };

    private static readonly Dictionary<AssessmentKind, IReadOnlyList<AssessmentModuleItem>> Banks = new()
    {
        // + + − + − (quick), then − + − + − : ten items per factor, five in each direction.
        [AssessmentKind.Personality] = Build(
            "Module.Personality", PersonalityScales.All,
            [false, false, true, false, true, true, false, true, false, true],
            _ => AssessmentItemFormat.Agreement),
        // Two behaviours and one situation (quick), then one behaviour and one reversed behaviour.
        [AssessmentKind.Competence] = Build(
            "Module.Competence", CompetenceRound,
            [false, false, false, false, true],
            round => round == 2 ? AssessmentItemFormat.Situation : AssessmentItemFormat.Frequency),
        // Every activity is rated on its own; there is nothing to reverse on an interest scale.
        [AssessmentKind.Career] = Build(
            "Module.Career", CareerRound,
            [false, false, false, false, false, false, false, false],
            _ => AssessmentItemFormat.Interest),
        // Half of the items describe the other pole.
        [AssessmentKind.Culture] = Build(
            "Module.Culture", CultureRound,
            [false, true, false, true, false, true],
            _ => AssessmentItemFormat.Preference),
        [AssessmentKind.Values] = Build(
            "Module.Values", ValuesRound,
            [false, false, false, false],
            _ => AssessmentItemFormat.Likeness)
    };

    public static IReadOnlyList<AssessmentKind> Kinds { get; } =
    [
        AssessmentKind.Personality, AssessmentKind.Competence, AssessmentKind.Career,
        AssessmentKind.Culture, AssessmentKind.Values
    ];

    public static int QuickCount(AssessmentKind kind) => kind switch
    {
        AssessmentKind.Personality => 25,
        AssessmentKind.Competence => 24,
        AssessmentKind.Career => 30,
        AssessmentKind.Culture => 24,
        AssessmentKind.Values => 20,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown module.")
    };

    public static int StandardCount(AssessmentKind kind) => Items(kind).Count;

    public static IReadOnlyList<AssessmentModuleItem> Items(AssessmentKind kind)
        => Banks.TryGetValue(kind, out var items)
            ? items
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown module.");

    public static AssessmentModuleItem? Find(AssessmentKind kind, int id)
    {
        var items = Items(kind);
        return id >= 1 && id <= items.Count ? items[id - 1] : null;
    }

    public static IReadOnlyList<string> Scales(AssessmentKind kind) => kind switch
    {
        AssessmentKind.Personality => PersonalityScales.All,
        AssessmentKind.Competence => CompetenceScales.All,
        AssessmentKind.Career => CareerTestCatalog.RiasecCodes,
        AssessmentKind.Culture => CultureScales.All,
        AssessmentKind.Values => ValueScales.All,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown module.")
    };

    /// <summary>Text key for a scale name in the interface.</summary>
    public static string ScaleTextKey(AssessmentKind kind, string scale)
        => kind == AssessmentKind.Career ? $"Career.Riasec.{scale}" : $"Module.Scale.{scale}";

    /// <summary>
    /// Text key for a characteristic scale. Culture scales have two poles, so the preferred side is named.
    /// </summary>
    public static string TopTextKey(AssessmentKind kind, ModuleScaleScore score)
        => kind == AssessmentKind.Culture ? PoleTextKey(score) : ScaleTextKey(kind, score.Scale);

    public static string PoleTextKey(ModuleScaleScore score)
        => $"Module.Pole.{score.Scale}.{(score.Percent >= 50 ? "High" : "Low")}";

    public static int MaxAnswer(AssessmentItemFormat format) => format switch
    {
        AssessmentItemFormat.Situation => 4,
        AssessmentItemFormat.Likeness => 6,
        _ => 5
    };

    /// <summary>
    /// Loose check for places that do not know the question's scale yet (form posts, autosave buffers).
    /// The services check every answer against its own item before saving.
    /// </summary>
    public static bool IsPossibleAnswer(int value) => value is >= 1 and <= 6;

    public static bool HasAll(AssessmentKind kind, IReadOnlyDictionary<int, int> answers, int count)
    {
        for (var id = 1; id <= count; id++)
        {
            if (!answers.TryGetValue(id, out var value) || Find(kind, id) is not { } item || !item.IsValidAnswer(value))
            {
                return false;
            }
        }

        return true;
    }

    public static bool IsQuickComplete(AssessmentKind kind, IReadOnlyDictionary<int, int> answers)
        => HasAll(kind, answers, QuickCount(kind));

    public static bool IsStandardComplete(AssessmentKind kind, IReadOnlyDictionary<int, int> answers)
        => HasAll(kind, answers, StandardCount(kind));

    /// <summary>
    /// True when <paramref name="next"/> keeps every quick-scan answer of a finished scan and only adds the
    /// extra standard items. Going deeper is not a correction, so it must not cost an adjustment.
    /// </summary>
    public static bool IsPureExtension(
        AssessmentKind kind,
        IReadOnlyDictionary<int, int> stored,
        IReadOnlyDictionary<int, int> next)
    {
        if (!IsQuickComplete(kind, stored) || IsStandardComplete(kind, stored) || next.Count <= stored.Count)
        {
            return false;
        }

        for (var id = 1; id <= QuickCount(kind); id++)
        {
            if (!next.TryGetValue(id, out var value) || value != stored[id])
            {
                return false;
            }
        }

        return true;
    }

    public static string? ValidateAnswers(
        AssessmentKind kind,
        IReadOnlyDictionary<int, int> answers,
        bool requireComplete)
    {
        foreach (var (id, value) in answers)
        {
            if (Find(kind, id) is not { } item)
            {
                return "Onbekend vraagnummer in deze vragenlijst.";
            }

            if (!item.IsValidAnswer(value))
            {
                return "Dit antwoord past niet bij de schaal van de vraag.";
            }
        }

        return requireComplete && !IsQuickComplete(kind, answers)
            ? $"Beantwoord alle {QuickCount(kind)} vragen om de vragenlijst af te ronden."
            : null;
    }

    /// <summary>Drops unknown ids and values that fall outside the scale of that item.</summary>
    public static Dictionary<int, int> KeepValid(AssessmentKind kind, IReadOnlyDictionary<int, int> answers)
        => answers
            .Where(pair => Find(kind, pair.Key)?.IsValidAnswer(pair.Value) == true)
            .OrderBy(pair => pair.Key)
            .ToDictionary(pair => pair.Key, pair => pair.Value);

    /// <summary>The module bank in the shape the older quick-scan code reads.</summary>
    public static IReadOnlyList<CompetencyQuestion> AsCompetencyQuestions(AssessmentKind kind)
        => Items(kind).Select(item => new CompetencyQuestion(item.Id, item.Scale, item.Reverse, item.TextKey)).ToList();

    public static IReadOnlyList<CareerQuestion> AsCareerQuestions()
        => Items(AssessmentKind.Career)
            .Select(item => new CareerQuestion(item.Id, item.Scale, item.Reverse, item.TextKey))
            .ToList();

    private static List<AssessmentModuleItem> Build(
        string keyPrefix,
        string[] scales,
        bool[] reversePerRound,
        Func<int, AssessmentItemFormat> formatPerRound)
    {
        var items = new List<AssessmentModuleItem>(scales.Length * reversePerRound.Length);
        for (var round = 0; round < reversePerRound.Length; round++)
        {
            foreach (var scale in scales)
            {
                var format = formatPerRound(round);
                items.Add(new AssessmentModuleItem(
                    items.Count + 1,
                    scale,
                    reversePerRound[round],
                    format,
                    $"{keyPrefix}.{scale}.{round + 1}",
                    format == AssessmentItemFormat.Situation ? SituationWeights[scale] : null));
            }
        }

        return items;
    }
}
