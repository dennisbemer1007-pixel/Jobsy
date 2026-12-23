using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Rules;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Core.Scholen;

/// <summary>
/// Writes g78-4 scores to <see cref="PupilResult"/> and translates them for the older parts that still read
/// the five adult competencies and the Schwartz values (dream-job route, story keys, value bars).
/// </summary>
public static class PupilG78V4ResultScores
{
    public const string EnvSamen = "EnvSamen";
    public const string EnvZelfstandig = "EnvZelfstandig";
    public const string EnvStructuur = "EnvStructuur";
    public const string EnvVrijheid = "EnvVrijheid";
    public const string EnvRust = "EnvRust";
    public const string EnvDynamiek = "EnvDynamiek";

    /// <summary>No clear side anywhere: the pupil likes both.</summary>
    public const string EnvMix = "EnvMix";

    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private static readonly (string Dimension, string Left, string Right)[] WorkplaceSides =
    [
        (D.EnvSamenVsAlleen, EnvSamen, EnvZelfstandig),
        (D.EnvStructuurVsVrijheid, EnvStructuur, EnvVrijheid),
        (D.EnvRustVsDynamiek, EnvRust, EnvDynamiek),
    ];

    public static void Apply(PupilResult result, PupilG78V4Profile profile)
    {
        var interests = PupilG78V4Selection.From(profile).Interests;
        result.PersonalityScoresJson = profile.PersonalityJson();
        result.RiasecScoresJson = JsonSerializer.Serialize(profile.ToRiasecScores(), Json);
        result.CompetenceScoresJson = profile.CompetencyJson();
        result.CultureScoresJson = profile.EnvironmentJson();
        result.ValuesScoresJson = JsonSerializer.Serialize(LegacyValues(profile), Json);
        result.HollandCode = interests.Count == 0 ? null : string.Concat(interests.Select(i => D.LetterOf(i.Code)));
        result.TopCulture = TopWorkplace(profile);
        result.TopValue = TopValue(profile);
    }

    /// <summary>Strongest clear side of samen/zelfstandig, structuur/vrijheid and rust/dynamiek. Never null.</summary>
    public static string TopWorkplace(PupilG78V4Profile profile)
        => WorkplaceSides
            .Where(s => profile.Mean(s.Dimension) is not null && !PupilG78V4Coherence.HasBand(profile, s.Dimension, PupilG78V4Band.Mix))
            .OrderByDescending(s => Math.Abs(profile.Mean(s.Dimension)!.Value - 3))
            .Select(s => profile.Mean(s.Dimension) < 3 ? s.Left : s.Right)
            .FirstOrDefault() ?? EnvMix;

    public static string? TopValue(PupilG78V4Profile profile)
        => PupilG78V4Coherence.HasBand(profile, D.EnvBetekenisVsResultaat, PupilG78V4Band.Left)
            ? SchwartzValuesCatalog.Impact
            : PupilG78V4Coherence.HasBand(profile, D.EnvBetekenisVsResultaat, PupilG78V4Band.Right)
                ? SchwartzValuesCatalog.Achievement
                : null;

    /// <summary>Nearest adult competency per g78-4 dimension; only for rules that know nothing about g78-4.</summary>
    public static CompetencyScores LegacyCompetencies(PupilG78V4Profile profile) => new(
        Samenwerken: Index(profile.Mean(D.Samenwerken)),
        Resultaatgerichtheid: Index(Average(profile.Mean(D.PlannenEnOrganiseren), profile.Mean(D.Zorgvuldigheid))),
        Stressbestendigheid: Index(profile.Mean(D.Stabiliteit)),
        Innovatie: Index(profile.Mean(D.CreatiefDenken)),
        Extraversie: Index(profile.Mean(D.Communiceren)));

    public static SchwartzValuesScores LegacyValues(PupilG78V4Profile profile) => new(
        Autonomy: Index(profile.Mean(D.EnvStructuurVsVrijheid)),
        Connection: Opposite(profile.Mean(D.EnvSamenVsAlleen)),
        Achievement: Index(profile.Mean(D.EnvBetekenisVsResultaat)),
        Stability: Opposite(profile.Mean(D.EnvStructuurVsVrijheid)),
        Impact: Opposite(profile.Mean(D.EnvBetekenisVsResultaat)));

    /// <summary>Story keys only exist for the adult culture codes.</summary>
    public static string LegacyCultureKey(string? topCulture) => topCulture switch
    {
        EnvSamen => CulturePersonalityCatalog.Collaboration,
        EnvZelfstandig or EnvVrijheid => CulturePersonalityCatalog.Autonomy,
        EnvDynamiek => CulturePersonalityCatalog.Flexibility,
        _ => CulturePersonalityCatalog.PeopleFirst,
    };

    private static int? Index(double? mean) => mean is { } m ? PupilG78V4Profile.IndexFromMean(m) : null;

    private static int? Opposite(double? mean) => mean is { } m ? 100 - PupilG78V4Profile.IndexFromMean(m) : null;

    private static double? Average(double? a, double? b) => a is null ? b : b is null ? a : (a + b) / 2;
}
