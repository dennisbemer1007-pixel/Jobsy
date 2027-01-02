namespace Jobsy.Core.Scholen;

/// <summary>Hobby / dislike chips for the pauze-eiland (sc-p3).</summary>
public static class PupilInterestChipCatalog
{
    public sealed record Chip(string Key, string LabelKey);

    public sealed record ChipGroup(string TitleKey, IReadOnlyList<Chip> Chips);

    /// <summary>Positive chips ("Wat vind jij leuk?") for legacy (non–groep 7/8) island.</summary>
    public static readonly IReadOnlyList<Chip> LikeChips =
    [
        new("sport", "Leerling.Chip.Sport"),
        new("buiten", "Leerling.Chip.Buiten"),
        new("dieren", "Leerling.Chip.Dieren"),
        new("gamen", "Leerling.Chip.Gamen"),
        new("tekenen", "Leerling.Chip.Tekenen"),
        new("muziek", "Leerling.Chip.Muziek"),
        new("koken", "Leerling.Chip.Koken"),
        new("fietsen-repareren", "Leerling.Chip.FietsenRepareren"),
        new("bouwen", "Leerling.Chip.Bouwen"),
        new("techniek", "Leerling.Chip.Techniek"),
        new("lezen", "Leerling.Chip.Lezen"),
        new("dansen", "Leerling.Chip.Dansen"),
        new("theater", "Leerling.Chip.Theater"),
        new("filmpjes", "Leerling.Chip.Filmpjes"),
        new("mode", "Leerling.Chip.Mode"),
        new("kleine-kinderen", "Leerling.Chip.KleineKinderen"),
        new("natuur", "Leerling.Chip.Natuur"),
        new("autos", "Leerling.Chip.Autos"),
        new("computers", "Leerling.Chip.Computers"),
        new("puzzels", "Leerling.Chip.Puzzels"),
        new("rekenen", "Leerling.Chip.Rekenen"),
        new("talen", "Leerling.Chip.Talen"),
        new("reizen", "Leerling.Chip.Reizen"),
        new("programmeren", "Leerling.Chip.Programmeren"),
    ];

    /// <summary>Dislike-only extras for legacy island (dislikes = likes + extras).</summary>
    public static readonly IReadOnlyList<Chip> DislikeExtraChips =
    [
        new("voor-de-klas", "Leerling.Chip.VoorDeKlas"),
        new("lang-stilzitten", "Leerling.Chip.LangStilzitten"),
        new("hard-werken-kou", "Leerling.Chip.HardWerkenKou"),
        new("veel-lezen", "Leerling.Chip.VeelLezen"),
        new("alleen-werken", "Leerling.Chip.AlleenWerken"),
        new("druk-lawaai", "Leerling.Chip.DrukLawaai"),
        new("vies-worden", "Leerling.Chip.ViesWorden"),
    ];

    public static IReadOnlyList<Chip> DislikeChips { get; } =
        LikeChips.Concat(DislikeExtraChips).ToList();

    /// <summary>Groep 7/8 pauze-eiland: same chips for likes and dislikes, grouped UI.</summary>
    public static readonly IReadOnlyList<ChipGroup> G78IslandChipGroups =
    [
        new("Leerling.G78.Island.Group.Mensen",
        [
            new("kleine-kinderen", "Leerling.Chip.KleineKinderen"),
            new("voor-de-klas", "Leerling.Chip.VoorDeKlas"),
        ]),
        new("Leerling.G78.Island.Group.DierenNatuur",
        [
            new("dieren", "Leerling.Chip.Dieren"),
            new("natuur", "Leerling.Chip.Natuur"),
            new("buiten", "Leerling.Chip.Buiten"),
        ]),
        new("Leerling.G78.Island.Group.MakenTechniek",
        [
            new("techniek", "Leerling.Chip.Techniek"),
            new("bouwen", "Leerling.Chip.Bouwen"),
            new("fietsen-repareren", "Leerling.Chip.FietsenRepareren"),
            new("autos", "Leerling.Chip.Autos"),
        ]),
        new("Leerling.G78.Island.Group.Creatief",
        [
            new("tekenen", "Leerling.Chip.Tekenen"),
            new("muziek", "Leerling.Chip.Muziek"),
            new("dansen", "Leerling.Chip.Dansen"),
            new("theater", "Leerling.Chip.Theater"),
            new("filmpjes", "Leerling.Chip.Filmpjes"),
            new("mode", "Leerling.Chip.Mode"),
            new("koken", "Leerling.Chip.Koken"),
        ]),
        new("Leerling.G78.Island.Group.SportBewegen",
        [
            new("sport", "Leerling.Chip.Sport"),
        ]),
        new("Leerling.G78.Island.Group.DenkenTaalComputers",
        [
            new("rekenen", "Leerling.Chip.Rekenen"),
            new("puzzels", "Leerling.Chip.Puzzels"),
            new("computers", "Leerling.Chip.Computers"),
            new("programmeren", "Leerling.Chip.Programmeren"),
            new("gamen", "Leerling.Chip.Gamen"),
            new("lezen", "Leerling.Chip.Lezen"),
            new("talen", "Leerling.Chip.Talen"),
        ]),
        new("Leerling.G78.Island.Group.OpReis",
        [
            new("reizen", "Leerling.Chip.Reizen"),
        ]),
        new("Leerling.G78.Island.Group.HoeJeWerkt",
        [
            new("alleen-werken", "Leerling.Chip.AlleenWerken"),
            new("lang-stilzitten", "Leerling.Chip.LangStilzitten"),
            new("druk-lawaai", "Leerling.Chip.DrukLawaai"),
            new("vies-worden", "Leerling.Chip.ViesWorden"),
            new("hard-werken-kou", "Leerling.Chip.HardWerkenKou"),
        ]),
    ];

    public static IReadOnlyList<Chip> G78IslandChips { get; } =
        G78IslandChipGroups.SelectMany(g => g.Chips).ToList();

    public static IReadOnlySet<string> G78IslandChipKeySet { get; } =
        G78IslandChips.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);

    public const string LegacyVeelLezenKey = "veel-lezen";
    public const string LezenKey = "lezen";

    public static string NormalizeChipKey(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return "";
        }

        var key = raw.Trim();
        return string.Equals(key, LegacyVeelLezenKey, StringComparison.Ordinal)
            ? LezenKey
            : key;
    }

    /// <summary>Maps legacy <c>veel-lezen</c> to <c>lezen</c> and removes duplicates, preserving order.</summary>
    public static List<string> NormalizeChipKeys(IEnumerable<string>? keys)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var raw in keys ?? [])
        {
            var normalized = NormalizeChipKey(raw);
            if (normalized.Length == 0 || !seen.Add(normalized))
            {
                continue;
            }

            result.Add(normalized);
        }

        return result;
    }

    public static Chip? TryGetG78IslandChip(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        var normalized = NormalizeChipKey(key);
        return G78IslandChips.FirstOrDefault(c => string.Equals(c.Key, normalized, StringComparison.Ordinal));
    }

    /// <summary>Filters and normalizes chip keys; removes overlap from dislikes (dislikes lose).</summary>
    public static (List<string> Likes, List<string> Dislikes) FilterChipSelections(
        IEnumerable<string>? likes,
        IEnumerable<string>? dislikes,
        bool groep78Island)
    {
        var allowedLike = groep78Island
            ? G78IslandChipKeySet
            : LikeChips.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        var allowedDislike = groep78Island
            ? G78IslandChipKeySet
            : DislikeChips.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);

        var likeList = NormalizeChipKeys(likes).Where(allowedLike.Contains).ToList();
        var dislikeList = NormalizeChipKeys(dislikes).Where(allowedDislike.Contains).ToList();

        var overlap = likeList.Intersect(dislikeList, StringComparer.Ordinal).ToList();
        foreach (var key in overlap)
        {
            dislikeList.Remove(key);
        }

        return (likeList, dislikeList);
    }

    public static readonly System.Text.RegularExpressions.Regex OtherWordPattern =
        new(@"^[\p{L} \-]{1,24}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant | System.Text.RegularExpressions.RegexOptions.Compiled);

    public const int OtherWordMaxLength = 24;
    public const string OtherChipKey = "__other__";
}
