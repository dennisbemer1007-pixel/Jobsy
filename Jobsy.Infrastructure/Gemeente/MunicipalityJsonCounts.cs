using System.Text.Json;

namespace Jobsy.Infrastructure.Gemeente;

internal static class MunicipalityJsonCounts
{
    public static Dictionary<string, int> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
            {
                return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            }

            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                if (prop.Value.TryGetInt32(out var n) && n > 0)
                {
                    dict[prop.Name] = n;
                }
            }

            return dict;
        }
        catch (JsonException)
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
    }

    public static Dictionary<string, int> Merge(IEnumerable<Dictionary<string, int>> bags)
    {
        var merged = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var bag in bags)
        {
            foreach (var (key, value) in bag)
            {
                merged[key] = merged.GetValueOrDefault(key) + value;
            }
        }

        return merged;
    }

    /// <summary>A JSON array of strings, such as the kansberoepen keys; empty when missing or invalid.</summary>
    public static List<string> ParseKeys(string? json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json ?? "[]") ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public static IReadOnlyList<(string Label, int Count)> Top(Dictionary<string, int> counts, int take, bool ascending = false)
    {
        var query = counts.Where(kv => kv.Value > 0);
        query = ascending
            ? query.OrderBy(kv => kv.Value).ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
            : query.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase);
        return query.Take(take).Select(kv => (kv.Key, kv.Value)).ToList();
    }
}
