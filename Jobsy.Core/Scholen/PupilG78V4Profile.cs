using System.Globalization;
using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>
/// g78-4 scores: one mean (1.00–5.00) per dimension, per construct, from that construct's own items only.
/// A dimension without any answer is absent, so no text can claim something about it.
/// </summary>
public sealed class PupilG78V4Profile
{
    private static readonly PupilQuestionBankG78V4 Bank = new();
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    private static readonly Dictionary<int, PupilQuestion> QuestionsById = Bank.Questions.ToDictionary(q => q.Id);

    private static readonly Dictionary<string, IReadOnlyList<int>> ItemsByDimension = Bank.Questions
        .GroupBy(q => q.Category, StringComparer.Ordinal)
        .ToDictionary(g => g.Key, g => (IReadOnlyList<int>)g.Select(q => q.Id).ToList(), StringComparer.Ordinal);

    private readonly IReadOnlyDictionary<string, double> _means;

    private PupilG78V4Profile(IReadOnlyDictionary<int, int> answers, IReadOnlyDictionary<string, double> means)
    {
        Answers = answers;
        _means = means;
    }

    /// <summary>Raw answers (1–5) of g78-4 items only.</summary>
    public IReadOnlyDictionary<int, int> Answers { get; }

    public IReadOnlyDictionary<string, double> Personality => Construct(PupilG78V4Dimensions.Personality);

    public IReadOnlyDictionary<string, double> Interests => Construct(PupilG78V4Dimensions.Interests);

    public IReadOnlyDictionary<string, double> Competencies => Construct(PupilG78V4Dimensions.Competencies);

    public IReadOnlyDictionary<string, double> Environment => Construct(PupilG78V4Dimensions.Environment);

    public double? Mean(string dimension) => _means.TryGetValue(dimension, out var mean) ? mean : null;

    /// <summary>Mean on a 0–1 scale; a missing dimension counts as neutral.</summary>
    public double Fit01(string dimension) => ((Mean(dimension) ?? 3.0) - 1) / 4.0;

    public int? Raw(int itemId) => Answers.TryGetValue(itemId, out var raw) ? raw : null;

    public static bool IsV4(PupilResult? result)
        => string.Equals(result?.ScoringVersion, PupilG78ScoringVersions.V4, StringComparison.Ordinal);

    public static IReadOnlyList<int> ItemIds(string dimension) => ItemsByDimension[dimension];

    public static PupilQuestion Question(int itemId) => QuestionsById[itemId];

    /// <summary>Reverse items count as <c>6 - raw</c>.</summary>
    public static int ItemScore(PupilQuestion question, int raw) => question.Reverse ? 6 - raw : raw;

    public static PupilG78V4Profile FromAnswers(IReadOnlyDictionary<int, int> answers)
    {
        var known = answers
            .Where(a => QuestionsById.ContainsKey(a.Key) && LikertAnswerJson.IsValidAnswer(a.Value))
            .ToDictionary(a => a.Key, a => a.Value);
        var means = Bank.Questions
            .Where(q => known.ContainsKey(q.Id))
            .GroupBy(q => q.Category, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Average(q => ItemScore(q, known[q.Id])), StringComparer.Ordinal);
        return new PupilG78V4Profile(known, means);
    }

    /// <summary>Scores from the saved answers; dimensions without answers come from the stored result.</summary>
    public static PupilG78V4Profile From(PupilResult result, PupilProgress? progress)
    {
        var fromAnswers = FromAnswers(ParseAnswers(progress?.AnswersJson));
        var means = new Dictionary<string, double>(fromAnswers._means, StringComparer.Ordinal);
        foreach (var json in new[]
                 {
                     result.PersonalityScoresJson,
                     result.RiasecScoresJson,
                     result.CompetenceScoresJson,
                     result.CultureScoresJson,
                 })
        {
            foreach (var (code, index) in ParseStored(json))
            {
                if (ItemsByDimension.TryGetValue(code, out var items))
                {
                    means.TryAdd(code, MeanFromIndex(index, items.Count));
                }
            }
        }

        return new PupilG78V4Profile(fromAnswers.Answers, means);
    }

    /// <summary>The 0–100 position the result columns use for every scoring version (1.00 → 0, 5.00 → 100).</summary>
    public static int IndexFromMean(double mean)
        => (int)Math.Round((mean - 1) * 25, MidpointRounding.AwayFromZero);

    /// <summary>Exact inverse of <see cref="IndexFromMean"/> for a fully answered dimension of <paramref name="itemCount"/> items.</summary>
    public static double MeanFromIndex(int index, int itemCount)
        => 1 + Math.Round(Math.Clamp(index, 0, 100) / 25.0 * itemCount, MidpointRounding.AwayFromZero) / itemCount;

    public string PersonalityJson() => ToJson(PupilG78V4Dimensions.Personality);

    public string CompetencyJson() => ToJson(PupilG78V4Dimensions.Competencies);

    public string EnvironmentJson() => ToJson(PupilG78V4Dimensions.Environment);

    public RiasecScores ToRiasecScores() => new(
        Index(CareerTestCatalog.Realistic),
        Index(CareerTestCatalog.Investigative),
        Index(CareerTestCatalog.Artistic),
        Index(CareerTestCatalog.Social),
        Index(CareerTestCatalog.Enterprising),
        Index(CareerTestCatalog.Conventional));

    private int? Index(string dimension) => Mean(dimension) is { } mean ? IndexFromMean(mean) : null;

    private string ToJson(IReadOnlyList<string> dimensions)
        => JsonSerializer.Serialize(Construct(dimensions).ToDictionary(d => d.Key, d => IndexFromMean(d.Value)));

    private Dictionary<string, double> Construct(IReadOnlyList<string> dimensions)
        => dimensions.Where(_means.ContainsKey).ToDictionary(d => d, d => _means[d], StringComparer.Ordinal);

    private static Dictionary<int, int> ParseAnswers(string? json)
    {
        var map = new Dictionary<int, int>();
        if (string.IsNullOrWhiteSpace(json))
        {
            return map;
        }

        try
        {
            foreach (var (key, value) in JsonSerializer.Deserialize<Dictionary<string, int>>(json, JsonOpts) ?? [])
            {
                if (int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                {
                    map[id] = value;
                }
            }
        }
        catch (JsonException)
        {
            map.Clear();
        }

        return map;
    }

    private static List<(string Code, int Index)> ParseStored(string? json)
    {
        var list = new List<(string, int)>();
        if (string.IsNullOrWhiteSpace(json))
        {
            return list;
        }

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
            {
                return list;
            }

            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                if (prop.Value.ValueKind == JsonValueKind.Number && prop.Value.TryGetInt32(out var index))
                {
                    list.Add((char.ToUpperInvariant(prop.Name[0]) + prop.Name[1..], index));
                }
            }
        }
        catch (JsonException)
        {
            list.Clear();
        }

        return list;
    }
}
