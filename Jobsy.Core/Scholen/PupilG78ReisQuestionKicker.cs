namespace Jobsy.Core.Scholen;

/// <summary>
/// Friendly section titles on reis question cards (not themed world names).</summary>
public static class PupilG78ReisQuestionKicker
{
    public static string CultureKey(string worldKey)
        => worldKey.ToLowerInvariant() switch
        {
            "koraalrif" => "Leerling.G78V4.ReisSection.koraalrif",
            "schatgrot" => "Leerling.G78V4.ReisSection.schatgrot",
            "vuurtoren" => "Leerling.G78V4.ReisSection.vuurtoren",
            "lagune" => "Leerling.G78V4.ReisSection.lagune",
            "pauze-eiland" => "Leerling.World.Island.Sub",
            _ => PupilWorldCatalog.Find(worldKey)?.SubtitleKey ?? "Leerling.World.Reef.Sub",
        };
}
