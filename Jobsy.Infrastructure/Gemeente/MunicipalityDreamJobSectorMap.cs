using Jobsy.Core.Rules;

namespace Jobsy.Infrastructure.Gemeente;

internal static class MunicipalityDreamJobSectorMap
{
    private static readonly Dictionary<string, string> JobKeyToSector = new(StringComparer.OrdinalIgnoreCase)
    {
        ["tuinbouwmedewerker"] = WorkTypeLabels.Tuinbouw,
        ["logistiek-medewerker"] = WorkTypeLabels.Logistiek,
        ["verzorgende"] = WorkTypeLabels.Zorg,
        ["kok"] = WorkTypeLabels.Horeca,
        ["voetballer"] = "Sport en bewegen",
        ["dierenarts"] = WorkTypeLabels.Zorg,
        ["leraar"] = WorkTypeLabels.Kantoor,
        ["politieagent"] = WorkTypeLabels.Kantoor,
        ["monteur"] = WorkTypeLabels.Bouw,
        ["schoonmaker"] = WorkTypeLabels.Schoonmaak,
        ["productiemedewerker"] = WorkTypeLabels.Productie
    };

    public static string? SectorForDreamJobKey(string key)
    {
        if (JobKeyToSector.TryGetValue(key.Trim(), out var sector))
        {
            return sector;
        }

        var normalized = key.Replace(" ", "-", StringComparison.Ordinal);
        if (JobKeyToSector.TryGetValue(normalized, out sector))
        {
            return sector;
        }

        if (key.Contains("tuin", StringComparison.OrdinalIgnoreCase))
        {
            return WorkTypeLabels.Tuinbouw;
        }

        if (key.Contains("logist", StringComparison.OrdinalIgnoreCase))
        {
            return WorkTypeLabels.Logistiek;
        }

        if (key.Contains("zorg", StringComparison.OrdinalIgnoreCase)
            || key.Contains("verzor", StringComparison.OrdinalIgnoreCase))
        {
            return WorkTypeLabels.Zorg;
        }

        if (key.Contains("kok", StringComparison.OrdinalIgnoreCase)
            || key.Contains("horeca", StringComparison.OrdinalIgnoreCase))
        {
            return WorkTypeLabels.Horeca;
        }

        if (key.Contains("sport", StringComparison.OrdinalIgnoreCase)
            || key.Contains("voetbal", StringComparison.OrdinalIgnoreCase))
        {
            return "Sport en bewegen";
        }

        return null;
    }

    public static string DisplayDreamJob(string key)
    {
        if (DreamJobCatalog.TryResolveKey(key, out var resolved))
        {
            var entry = DreamJobCatalog.All.FirstOrDefault(e =>
                string.Equals(e.Key, resolved, StringComparison.OrdinalIgnoreCase));
            if (entry is not null)
            {
                return entry.TitleNl;
            }
        }

        return key.Replace("-", " ", StringComparison.Ordinal);
    }
}
