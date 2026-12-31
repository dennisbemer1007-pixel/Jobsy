using System.Globalization;
using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Scholen;

namespace Jobsy.Infrastructure.Scholen;

/// <summary>
/// Test-content totals kept in school aggregates so they survive the yearly wipe of pupil results:
/// g78-4 competencies (strong / om in te groeien), subjects rated leuk, and completions per month.
/// </summary>
public sealed record SchoolAggregateContentCounts(
    IReadOnlyDictionary<string, int> CompetencyStrong,
    IReadOnlyDictionary<string, int> CompetencyGrow,
    int CompetencyScored,
    IReadOnlyDictionary<string, int> SubjectLikes,
    int SubjectScored,
    IReadOnlyDictionary<string, int> CompletedPerMonth)
{
    public const string G78V4ScoringVersion = "g78-4";

    /// <summary>Index for a g78-4 mean of 3,75 (strong).</summary>
    public const int StrongMinIndex = 69;

    /// <summary>Index for a g78-4 mean of 3,25 (om in te groeien).</summary>
    public const int GrowMaxIndex = 56;

    public const int LikeMin = 4;

    public static readonly SchoolAggregateContentCounts Empty = new(
        new Dictionary<string, int>(),
        new Dictionary<string, int>(),
        0,
        new Dictionary<string, int>(),
        0,
        new Dictionary<string, int>());

    public static SchoolAggregateContentCounts Count(
        IReadOnlyList<PupilResult> results,
        IReadOnlyList<string?> vakScoresOfCompletedPupils)
    {
        var strong = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var grow = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var scored = 0;
        var months = new Dictionary<string, int>(StringComparer.Ordinal);
        var codes = PupilG78V4CompetencyTexts.All.Select(c => c.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var result in results)
        {
            var month = result.CompletedAtUtc.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            months[month] = months.GetValueOrDefault(month) + 1;

            if (!string.Equals(result.ScoringVersion, G78V4ScoringVersion, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var any = false;
            foreach (var (code, index) in ParseScores(result.CompetenceScoresJson))
            {
                if (!codes.Contains(code))
                {
                    continue;
                }

                any = true;
                if (index >= StrongMinIndex)
                {
                    strong[code] = strong.GetValueOrDefault(code) + 1;
                }
                else if (index <= GrowMaxIndex)
                {
                    grow[code] = grow.GetValueOrDefault(code) + 1;
                }
            }

            if (any)
            {
                scored++;
            }
        }

        var likes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var subjectScored = 0;
        foreach (var json in vakScoresOfCompletedPupils)
        {
            var entries = PupilVakScores.Parse(json);
            if (entries.Count == 0)
            {
                continue;
            }

            subjectScored++;
            foreach (var entry in entries)
            {
                if (entry.Leuk >= LikeMin)
                {
                    likes[entry.SubjectKey] = likes.GetValueOrDefault(entry.SubjectKey) + 1;
                }
            }
        }

        return new SchoolAggregateContentCounts(strong, grow, scored, likes, subjectScored, months);
    }

    public static SchoolAggregateContentCounts Merge(IEnumerable<SchoolAggregateContentCounts> parts)
    {
        var list = parts.ToList();
        return new SchoolAggregateContentCounts(
            ClassResultsAggregator.MergeCounts(list.Select(p => p.CompetencyStrong)),
            ClassResultsAggregator.MergeCounts(list.Select(p => p.CompetencyGrow)),
            list.Sum(p => p.CompetencyScored),
            ClassResultsAggregator.MergeCounts(list.Select(p => p.SubjectLikes)),
            list.Sum(p => p.SubjectScored),
            ClassResultsAggregator.MergeCounts(list.Select(p => p.CompletedPerMonth)));
    }

    public static SchoolAggregateContentCounts FromAggregate(SchoolYearAggregate aggregate) => new(
        ParseCounts(aggregate.CompetencyStrongCountsJson),
        ParseCounts(aggregate.CompetencyGrowCountsJson),
        aggregate.CompetencyScoredCount,
        ParseCounts(aggregate.SubjectLikeCountsJson),
        aggregate.SubjectScoredCount,
        ParseCounts(aggregate.CompletedPerMonthJson));

    public void ApplyTo(SchoolClassAggregate aggregate)
    {
        aggregate.CompetencyStrongCountsJson = ToJson(CompetencyStrong);
        aggregate.CompetencyGrowCountsJson = ToJson(CompetencyGrow);
        aggregate.CompetencyScoredCount = CompetencyScored;
        aggregate.SubjectLikeCountsJson = ToJson(SubjectLikes);
        aggregate.SubjectScoredCount = SubjectScored;
        aggregate.CompletedPerMonthJson = ToJson(CompletedPerMonth);
    }

    public void ApplyTo(SchoolYearAggregate aggregate)
    {
        aggregate.CompetencyStrongCountsJson = ToJson(CompetencyStrong);
        aggregate.CompetencyGrowCountsJson = ToJson(CompetencyGrow);
        aggregate.CompetencyScoredCount = CompetencyScored;
        aggregate.SubjectLikeCountsJson = ToJson(SubjectLikes);
        aggregate.SubjectScoredCount = SubjectScored;
        aggregate.CompletedPerMonthJson = ToJson(CompletedPerMonth);
    }

    public static Dictionary<string, int> ParseCounts(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
            return parsed is null
                ? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, int>(parsed, StringComparer.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static string ToJson(IReadOnlyDictionary<string, int> counts)
        => JsonSerializer.Serialize(counts.OrderBy(kv => kv.Key, StringComparer.Ordinal).ToDictionary(kv => kv.Key, kv => kv.Value));

    private static IEnumerable<(string Code, int Index)> ParseScores(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            yield break;
        }

        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            yield break;
        }

        using (doc)
        {
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
            {
                yield break;
            }

            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                if (prop.Value.ValueKind != JsonValueKind.Number)
                {
                    continue;
                }

                yield return (prop.Name, (int)Math.Round(prop.Value.GetDouble(), MidpointRounding.AwayFromZero));
            }
        }
    }
}
