namespace Jobsy.Core.Gemeente;

/// <summary>Fixed lists for the province portal ("Lobsy voor provincies").</summary>
public static class ProvinceCatalog
{
    public const string TabGemeenten = "gemeenten";

    /// <summary>Compare option that only exists while looking at one gemeente.</summary>
    public const string CompareProvince = "provincie";

    public static readonly IReadOnlyList<(string Key, string Label)> Tabs =
    [
        (MunicipalityCatalog.TabSamenhang, "Samenhang"),
        (TabGemeenten, "Gemeenten"),
        (MunicipalityCatalog.TabScholen, "Scholen"),
        (MunicipalityCatalog.TabWerkzoekenden, "Werkzoekenden"),
        (MunicipalityCatalog.TabCompetenties, "Competenties"),
        (MunicipalityCatalog.TabVacatures, "Vacatures"),
    ];

    public static string NormalizeTab(string? tab, bool allowGemeenten = true)
    {
        var t = (tab ?? string.Empty).Trim().ToLowerInvariant();
        if (t == TabGemeenten)
        {
            return allowGemeenten ? t : MunicipalityCatalog.TabSamenhang;
        }

        return MunicipalityCatalog.NormalizeTab(t);
    }

    public sealed record AgeBand(string Key, string Label, int Min, int MaxExclusive);

    /// <summary>Job seekers in Lobsy are adults, so the first band starts at <see cref="MunicipalityCatalog.AdultAge"/>.</summary>
    public static readonly IReadOnlyList<AgeBand> AgeBands =
    [
        new("18-25", "18 tot 25 jaar", MunicipalityCatalog.AdultAge, 25),
        new("25-45", "25 tot 45 jaar", 25, 45),
        new("45-75", "45 tot 75 jaar", 45, 75),
    ];

    public sealed record Tile(string Name, int Row, int Column, int Span);

    public sealed record Water(string Label, int Row, int Column, int Span);

    public sealed record Layout(
        IReadOnlyList<Tile> Tiles,
        IReadOnlyList<Water> Water,
        IReadOnlyDictionary<string, string> Regions,
        int Columns = 4);

    /// <summary>Tile maps: tiles lie roughly where the real gemeenten are. Only provinces with a layout get a map.</summary>
    public static readonly IReadOnlyDictionary<string, Layout> Layouts = new Dictionary<string, Layout>(StringComparer.OrdinalIgnoreCase)
    {
        ["Provincie Zeeland"] = new(
            [
                new("Schouwen-Duiveland", 1, 2, 2),
                new("Tholen", 1, 5, 1),
                new("Veere", 2, 1, 1),
                new("Noord-Beveland", 2, 2, 1),
                new("Goes", 2, 3, 1),
                new("Kapelle", 2, 4, 1),
                new("Reimerswaal", 2, 5, 1),
                new("Middelburg", 3, 1, 1),
                new("Borsele", 3, 2, 2),
                new("Vlissingen", 4, 1, 1),
                new("Sluis", 5, 2, 1),
                new("Terneuzen", 5, 3, 1),
                new("Hulst", 5, 4, 2),
            ],
            [
                new("Noord", 1, 1, 1),
                new("Oosterschelde", 1, 4, 1),
                new("Westerschelde", 4, 2, 4),
                new("Zeeuws-Vlaanderen", 5, 1, 1),
            ],
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Middelburg"] = "Walcheren",
                ["Vlissingen"] = "Walcheren",
                ["Veere"] = "Walcheren",
                ["Goes"] = "De Bevelanden",
                ["Kapelle"] = "De Bevelanden",
                ["Borsele"] = "De Bevelanden",
                ["Reimerswaal"] = "De Bevelanden",
                ["Noord-Beveland"] = "De Bevelanden",
                ["Terneuzen"] = "Zeeuws-Vlaanderen",
                ["Hulst"] = "Zeeuws-Vlaanderen",
                ["Sluis"] = "Zeeuws-Vlaanderen",
                ["Schouwen-Duiveland"] = "Schouwen-Duiveland",
                ["Tholen"] = "Tholen",
            },
            Columns: 5),
    };

    public static Layout? LayoutFor(string provinceName) => Layouts.GetValueOrDefault(provinceName);

    /// <summary>Deelgebied of a gemeente; the gemeente itself when the province has no known regions.</summary>
    public static string RegionOf(string provinceName, string gemeente)
        => LayoutFor(provinceName)?.Regions.GetValueOrDefault(gemeente) ?? gemeente;

    /// <summary>Tile colour level by open vacancies.</summary>
    public static string TileLevel(int open) => open < 10 ? "p-l1" : open < 20 ? "p-l2" : "p-l3";
}
