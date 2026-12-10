using System.Globalization;
using System.Text.Json;

namespace Jobsy.Core.Scholen;

/// <summary>Per-answer timing map on <see cref="Entities.Scholen.PupilProgress.AnswerMetaJson"/> (g78-3).</summary>
public static class PupilG78V3AnswerMeta
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public sealed record Entry(long Ms, DateTime AtUtc, long? FirstMs);

    public static Dictionary<string, Entry> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, Entry>(StringComparer.Ordinal);
        }

        try
        {
            var raw = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, JsonOptions);
            if (raw is null)
            {
                return new Dictionary<string, Entry>(StringComparer.Ordinal);
            }

            var map = new Dictionary<string, Entry>(raw.Count, StringComparer.Ordinal);
            foreach (var (key, el) in raw)
            {
                if (!TryParseEntry(el, out var entry))
                {
                    continue;
                }

                map[key] = entry;
            }

            return map;
        }
        catch
        {
            return new Dictionary<string, Entry>(StringComparer.Ordinal);
        }
    }

    public static string Serialize(IReadOnlyDictionary<string, Entry> map)
        => JsonSerializer.Serialize(map, JsonOptions);

    public static void RecordAnswer(
        Dictionary<string, Entry> map,
        string itemId,
        DateTime atUtc,
        long durationMs,
        bool isReanswer)
    {
        durationMs = Math.Clamp(durationMs, 0, 120_000);
        if (map.TryGetValue(itemId, out var existing) && isReanswer)
        {
            map[itemId] = new Entry(durationMs, atUtc, existing.FirstMs ?? existing.Ms);
            return;
        }

        map[itemId] = new Entry(durationMs, atUtc, null);
    }

    public static long DurationMsOrDefault(Entry? entry, long fallbackMs = 2500)
        => entry?.Ms ?? fallbackMs;

    private static bool TryParseEntry(JsonElement el, out Entry entry)
    {
        entry = default!;
        if (!el.TryGetProperty("ms", out var msEl) || !msEl.TryGetInt64(out var ms))
        {
            return false;
        }

        if (!el.TryGetProperty("at", out var atEl) || !DateTime.TryParse(
                atEl.GetString(),
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out var atUtc))
        {
            atUtc = DateTime.UtcNow;
        }

        long? firstMs = null;
        if (el.TryGetProperty("firstMs", out var firstEl) && firstEl.TryGetInt64(out var f))
        {
            firstMs = f;
        }

        entry = new Entry(ms, atUtc.ToUniversalTime(), firstMs);
        return true;
    }
}
