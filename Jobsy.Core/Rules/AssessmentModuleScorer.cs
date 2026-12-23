using System.Text.Json;
using System.Text.Json.Serialization;
using Jobsy.Core.Enums;

namespace Jobsy.Core.Rules;

/// <summary>Criterion band: a fixed part of the answer scale, not a comparison with other people.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ProfileBand>))]
public enum ProfileBand
{
    Low = 0,
    Middle = 1,
    Pronounced = 2
}

/// <summary>How clearly someone prefers one side of a scale with two poles.</summary>
public enum PolePreference
{
    None = 0,
    Leaning = 1,
    Strong = 2
}

/// <param name="Percent">Position on the answer scale, 0–100. For values: relative to the person's own mean.</param>
public sealed record ModuleScaleScore(string Scale, int Percent, ProfileBand Band);

/// <param name="Top">Personal top three, strongest first. Empty when the profile is flat.</param>
/// <param name="CloseTogether">The third and fourth place are too close to call, or the whole profile is flat.</param>
/// <param name="FromStandard">Scored on the standard length instead of the quick scan.</param>
public sealed record AssessmentModuleResult(
    IReadOnlyList<ModuleScaleScore> Scales,
    IReadOnlyList<string> Top,
    bool CloseTogether,
    bool FromStandard)
{
    public int? Percent(string scale)
        => Scales.FirstOrDefault(s => string.Equals(s.Scale, scale, StringComparison.Ordinal))?.Percent;
}

/// <summary>
/// Scores the separate modules. Results are read against the answer scale itself and against the person's own
/// profile. There is no comparison group: Lobsy has no Dutch norms yet and does not borrow foreign ones.
/// </summary>
public static class AssessmentModuleScorer
{
    /// <summary>Bands split the 0–100 answer scale in three equal parts.</summary>
    public const int MiddleFrom = 34;
    public const int PronouncedFrom = 67;

    /// <summary>Values are centred on 50, so a band says "less / about as / more important than your average".</summary>
    public const int ValuesMiddleFrom = 40;
    public const int ValuesPronouncedFrom = 61;

    /// <summary>Points on the 0–100 scale per answer step above or below the person's own mean.</summary>
    public const int PercentPerCentredStep = 20;

    public const int TopCount = 3;

    /// <summary>Differences below this are smaller than one answer step on a five-item scale.</summary>
    public const int MeaningfulDifference = 5;

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// The standard length counts only when it is complete. A half-finished extension would give some scales more
    /// items than others, so until then the quick scan decides.
    /// </summary>
    public static AssessmentModuleResult? Score(AssessmentKind kind, IReadOnlyDictionary<int, int> answers)
    {
        var fromStandard = AssessmentModuleCatalog.IsStandardComplete(kind, answers);
        var lastId = fromStandard
            ? AssessmentModuleCatalog.StandardCount(kind)
            : AssessmentModuleCatalog.QuickCount(kind);

        var keyed = new List<(string Scale, double Value, int Max)>();
        foreach (var item in AssessmentModuleCatalog.Items(kind))
        {
            if (item.Id <= lastId && answers.TryGetValue(item.Id, out var raw) && item.IsValidAnswer(raw))
            {
                keyed.Add((item.Scale, KeyedValue(item, raw), item.OptionWeights is null ? item.MaxAnswer : 5));
            }
        }

        if (keyed.Count == 0)
        {
            return null;
        }

        var ownMean = keyed.Average(k => k.Value);
        var scales = new List<ModuleScaleScore>();
        foreach (var scale in AssessmentModuleCatalog.Scales(kind))
        {
            var values = keyed.Where(k => k.Scale == scale).ToList();
            if (values.Count == 0)
            {
                continue;
            }

            var percent = kind == AssessmentKind.Values
                ? CentredPercent(values.Average(v => v.Value) - ownMean)
                : ToPercent(values.Average(v => (v.Value - 1) / (v.Max - 1)));
            scales.Add(new ModuleScaleScore(scale, percent, BandFor(kind, percent)));
        }

        return Compose(kind, scales, fromStandard);
    }

    /// <summary>Reverse-keyed scale value, or the 1–5 weight of the chosen reaction.</summary>
    public static double KeyedValue(AssessmentModuleItem item, int raw)
        => item.OptionWeights is { } weights
            ? weights[raw - 1]
            : item.Reverse ? item.MaxAnswer + 1 - raw : raw;

    public static ProfileBand BandFor(AssessmentKind kind, int percent)
    {
        var (middle, pronounced) = kind == AssessmentKind.Values
            ? (ValuesMiddleFrom, ValuesPronouncedFrom)
            : (MiddleFrom, PronouncedFrom);
        return percent >= pronounced ? ProfileBand.Pronounced : percent >= middle ? ProfileBand.Middle : ProfileBand.Low;
    }

    /// <summary>Around the middle there is no preference; the outer thirds of the scale count as a strong one.</summary>
    public static PolePreference PreferenceFor(int percent)
        => BandFor(AssessmentKind.Culture, percent) != ProfileBand.Middle
            ? PolePreference.Strong
            : Math.Abs(percent - 50) >= MeaningfulDifference * 2 ? PolePreference.Leaning : PolePreference.None;

    /// <summary>Builds the result from scale percentages, for instance a finished Big Five scan from before V4.</summary>
    public static AssessmentModuleResult Compose(
        AssessmentKind kind,
        IReadOnlyList<ModuleScaleScore> scales,
        bool fromStandard)
    {
        // Culture scales have two poles. A strong preference for either side makes the scale characteristic.
        int Strength(ModuleScaleScore s) => kind == AssessmentKind.Culture ? Math.Abs(s.Percent - 50) : s.Percent;

        var ranked = scales
            .Select((score, order) => (score, order))
            .OrderByDescending(x => Strength(x.score))
            .ThenBy(x => x.order)
            .Select(x => x.score)
            .ToList();
        var flat = ranked.Count > 1 && Strength(ranked[0]) - Strength(ranked[^1]) < MeaningfulDifference;
        var closeCut = ranked.Count > TopCount
            && Strength(ranked[TopCount - 1]) - Strength(ranked[TopCount]) < MeaningfulDifference;
        return new AssessmentModuleResult(
            scales,
            flat ? [] : ranked.Take(TopCount).Select(s => s.Scale).ToList(),
            flat || closeCut,
            fromStandard);
    }

    /// <summary>
    /// Personality profile for people who finished the older scan. Those items were Big Five items all along;
    /// only the labels were work competencies. The stored percentages stay as they are.
    /// </summary>
    public static AssessmentModuleResult? PersonalityFromLegacyCompetence(CompetencyScores? scores)
    {
        if (scores is not { IsComplete: true })
        {
            return null;
        }

        var scales = new List<ModuleScaleScore>();
        void Add(string scale, int? percent)
        {
            if (percent is int p)
            {
                scales.Add(new ModuleScaleScore(scale, p, BandFor(AssessmentKind.Personality, p)));
            }
        }

        Add(AssessmentModuleCatalog.PersonalityScales.Openness, scores.Innovatie);
        Add(AssessmentModuleCatalog.PersonalityScales.Conscientiousness, scores.Resultaatgerichtheid);
        Add(AssessmentModuleCatalog.PersonalityScales.Extraversion, scores.Extraversie);
        Add(AssessmentModuleCatalog.PersonalityScales.Agreeableness, scores.Samenwerken);
        Add(AssessmentModuleCatalog.PersonalityScales.EmotionalStability, scores.Stressbestendigheid);
        return Compose(AssessmentKind.Personality, scales, fromStandard: false);
    }

    /// <summary>
    /// The four axes vacancy matching asks for. Staying effective when plans change or pressure rises
    /// (adaptability) answers the vacancy question about pressure; problem solving answers "Innovatie /
    /// probleemoplossen". Extraversion is personality and stays out of matching.
    /// </summary>
    public static CompetencyScores? ToCompetencyScores(AssessmentModuleResult? result)
        => result is null
            ? null
            : new CompetencyScores(
                result.Percent(AssessmentModuleCatalog.CompetenceScales.Collaborating),
                result.Percent(AssessmentModuleCatalog.CompetenceScales.ResultFocus),
                result.Percent(AssessmentModuleCatalog.CompetenceScales.Adaptability),
                result.Percent(AssessmentModuleCatalog.CompetenceScales.ProblemSolving));

    public static RiasecScores? ToRiasecScores(AssessmentModuleResult? result)
        => result is null
            ? null
            : new RiasecScores(
                result.Percent(CareerTestCatalog.Realistic),
                result.Percent(CareerTestCatalog.Investigative),
                result.Percent(CareerTestCatalog.Artistic),
                result.Percent(CareerTestCatalog.Social),
                result.Percent(CareerTestCatalog.Enterprising),
                result.Percent(CareerTestCatalog.Conventional));

    /// <summary>
    /// Company profiles have no pace dimension and the module has no "changing plans" dimension, so
    /// <see cref="CulturePersonalityScores.Flexibility"/> and the personality facets stay empty.
    /// </summary>
    public static CulturePersonalityScores? ToCultureScores(AssessmentModuleResult? result)
        => result is null
            ? null
            : new CulturePersonalityScores(
                Autonomy: result.Percent(AssessmentModuleCatalog.CultureScales.Autonomy),
                Informal: result.Percent(AssessmentModuleCatalog.CultureScales.Equality),
                Collaboration: result.Percent(AssessmentModuleCatalog.CultureScales.Team),
                Innovation: result.Percent(AssessmentModuleCatalog.CultureScales.Innovation),
                PeopleFirst: result.Percent(AssessmentModuleCatalog.CultureScales.Relation));

    /// <summary>
    /// Groups the ten Schwartz values into the five workplace drivers matching uses, along Schwartz's own circle.
    /// Hedonism has no counterpart in a vacancy and is only shown in the candidate's own result.
    /// </summary>
    public static SchwartzValuesScores? ToValuesScores(AssessmentModuleResult? result)
    {
        if (result is null)
        {
            return null;
        }

        int? Mean(params string[] scales)
        {
            var known = scales.Select(result.Percent).OfType<int>().ToList();
            return known.Count == 0 ? null : (int)Math.Round(known.Average(), MidpointRounding.AwayFromZero);
        }

        return new SchwartzValuesScores(
            Autonomy: Mean(AssessmentModuleCatalog.ValueScales.SelfDirection, AssessmentModuleCatalog.ValueScales.Stimulation),
            Connection: Mean(AssessmentModuleCatalog.ValueScales.Benevolence),
            Achievement: Mean(AssessmentModuleCatalog.ValueScales.Achievement, AssessmentModuleCatalog.ValueScales.Power),
            Stability: Mean(
                AssessmentModuleCatalog.ValueScales.Security,
                AssessmentModuleCatalog.ValueScales.Conformity,
                AssessmentModuleCatalog.ValueScales.Tradition),
            Impact: Mean(AssessmentModuleCatalog.ValueScales.Universalism));
    }

    public static string Serialize(AssessmentModuleResult result) => JsonSerializer.Serialize(result, JsonOptions);

    public static AssessmentModuleResult? Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            var result = JsonSerializer.Deserialize<AssessmentModuleResult>(json, JsonOptions);
            return result?.Scales is { Count: > 0 } ? result : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static int ToPercent(double share)
        => Math.Clamp((int)Math.Round(share * 100, MidpointRounding.AwayFromZero), 0, 100);

    /// <summary>MRAT centring (Schwartz): how much more or less important than this person's own average answer.</summary>
    private static int CentredPercent(double difference)
        => Math.Clamp((int)Math.Round(50 + (difference * PercentPerCentredStep), MidpointRounding.AwayFromZero), 0, 100);
}
