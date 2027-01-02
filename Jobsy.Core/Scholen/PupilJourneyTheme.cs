using Jobsy.Core.Enums;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Core.Scholen;

/// <summary>
/// Visual journey theme for groep 7/8 (same questions, different world).
/// Keys match approved mockups (<c>zee</c>, <c>tuin</c>, <c>ster</c>).
/// </summary>
public static class PupilJourneyTheme
{
    public const string ZeeExpeditie = "zee";
    public const string Eilandtuin = "tuin";
    public const string Sterrenkust = "ster";

    public static readonly IReadOnlyList<string> All = [ZeeExpeditie, Eilandtuin, Sterrenkust];

    public static bool IsValid(string? key)
        => !string.IsNullOrWhiteSpace(key)
           && All.Any(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase));

    public static string Normalize(string key)
    {
        var match = All.FirstOrDefault(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase));
        return match ?? throw new ArgumentOutOfRangeException(nameof(key), "Unknown journey theme.");
    }

    public static string NormalizeOrDefault(string? key)
        => IsValid(key) ? Normalize(key!) : ZeeExpeditie;

    public static string ShellCssClass(string? key)
        => IsValid(key) ? "ll-theme-" + Normalize(key!) : string.Empty;

    public static string Groep78ShellClass(string? key) => "t-" + NormalizeOrDefault(key);

    /// <summary>Short node label on the journey strip (mockup <c>jrow</c>, no “Het/De”).</summary>
    public static string StripTitleKey(string? themeKey, PupilGroep78JourneyNode node)
    {
        themeKey = NormalizeOrDefault(themeKey);
        if (node.Kind == PupilGroep78JourneyNodeKind.Puzzle)
        {
            var puzzle = node.Key.ToLowerInvariant();
            return (themeKey, puzzle) switch
            {
                (Eilandtuin, "schelpenrij") => "Leerling.G78.Strip.Tuin.schelpenrij",
                (Eilandtuin, "schatkaart") => "Leerling.G78.Strip.Tuin.schatkaart",
                (Eilandtuin, "vuurtorenlampen") => "Leerling.G78.Strip.Tuin.vuurtorenlampen",
                (Sterrenkust, "schelpenrij") => "Leerling.G78.Strip.Ster.schelpenrij",
                (Sterrenkust, "schatkaart") => "Leerling.G78.Strip.Ster.schatkaart",
                (Sterrenkust, "vuurtorenlampen") => "Leerling.G78.Strip.Ster.vuurtorenlampen",
                (_, "schelpenrij") => "Leerling.Puzzle.Schelpenrij.Short",
                (_, "schatkaart") => "Leerling.Puzzle.Schatkaart.Short",
                (_, "vuurtorenlampen") => "Leerling.G78.Strip.vuurtorenlampen",
                _ => "Leerling.Puzzle.Title",
            };
        }

        if (node.Kind == PupilGroep78JourneyNodeKind.Result)
        {
            return "LeerlingStory.Title";
        }

        var w = node.Key.ToLowerInvariant();
        return themeKey switch
        {
            Eilandtuin => $"Leerling.G78.Strip.Tuin.{w}",
            Sterrenkust => $"Leerling.G78.Strip.Ster.{w}",
            _ => $"Leerling.G78.Strip.{w}",
        };
    }

    public static string WorldTitleKey(string? themeKey, string worldKey)
    {
        themeKey = NormalizeOrDefault(themeKey);
        if (string.Equals(worldKey, "pauze-eiland", StringComparison.OrdinalIgnoreCase))
        {
            return themeKey == Sterrenkust
                ? "Leerling.World.Island.Title.Ster"
                : "Leerling.World.Island.Title";
        }

        return (themeKey, worldKey.ToLowerInvariant()) switch
        {
            (Eilandtuin, "koraalrif") => "Leerling.Theme.Tuin.Reef.Title",
            (Eilandtuin, "schatgrot") => "Leerling.Theme.Tuin.Cave.Title",
            (Eilandtuin, "vuurtoren") => "Leerling.Theme.Tuin.Lighthouse.Title",
            (Eilandtuin, "lagune") => "Leerling.Theme.Tuin.Lagoon.Title",
            (Sterrenkust, "koraalrif") => "Leerling.Theme.Ster.Reef.Title",
            (Sterrenkust, "schatgrot") => "Leerling.Theme.Ster.Cave.Title",
            (Sterrenkust, "vuurtoren") => "Leerling.Theme.Ster.Lighthouse.Title",
            (Sterrenkust, "lagune") => "Leerling.Theme.Ster.Lagoon.Title",
            _ => PupilWorldCatalog.Find(worldKey)?.TitleKey ?? "Leerling.World.Reef.Title",
        };
    }

    public static string WorldSubtitleKey(string? themeKey, string worldKey)
    {
        themeKey = NormalizeOrDefault(themeKey);
        if (string.Equals(worldKey, "pauze-eiland", StringComparison.OrdinalIgnoreCase))
        {
            return "Leerling.World.Island.Sub";
        }

        return themeKey switch
        {
            Eilandtuin => "Leerling.Theme.Tuin.World.Sub",
            Sterrenkust => "Leerling.Theme.Ster.World.Sub",
            _ => PupilWorldCatalog.Find(worldKey)?.SubtitleKey ?? "Leerling.World.Reef.Sub",
        };
    }

    public static string WorldBandImageStem(string? themeKey, string worldKey)
    {
        themeKey = NormalizeOrDefault(themeKey);
        var w = worldKey.ToLowerInvariant();
        if (w == "pauze-eiland")
        {
            return themeKey switch
            {
                Sterrenkust => "sterren-strand",
                Eilandtuin => "tuin-baai",
                _ => "eiland",
            };
        }

        return (themeKey, w) switch
        {
            (Eilandtuin, "koraalrif") => "tuin-koraal",
            (Eilandtuin, "schatgrot") => "grot",
            (Eilandtuin, "vuurtoren") => "vuurtoren",
            (Eilandtuin, "lagune") => "tuin-baai",
            (Sterrenkust, "koraalrif") => "sterren-strand",
            (Sterrenkust, "schatgrot") => "sterren-strand",
            (Sterrenkust, "vuurtoren") => "sterren-strand",
            (Sterrenkust, "lagune") => "sterren-strand",
            (ZeeExpeditie, "koraalrif") => "rif",
            (ZeeExpeditie, "schatgrot") => "grot",
            (ZeeExpeditie, "vuurtoren") => "vuurtoren",
            (ZeeExpeditie, "lagune") => "lagune",
            _ => themeKey switch
            {
                Sterrenkust => "sterren-strand",
                Eilandtuin => "tuin-baai",
                _ => "rif",
            },
        };
    }

    /// <summary>Maps progress world keys that are puzzle route ids back to a journey world for band art.</summary>
    public static string BandWorldKeyForProgress(string? currentWorldKey, string? puzzleKey = null)
    {
        var w = (currentWorldKey ?? "").Trim();
        if (IsPuzzleRouteKey(w))
        {
            w = "";
        }

        if (string.IsNullOrEmpty(w) && !string.IsNullOrWhiteSpace(puzzleKey))
        {
            w = "koraalrif";
        }

        return string.IsNullOrEmpty(w) ? "koraalrif" : w;
    }

    public static bool IsPuzzleRouteKey(string? key)
        => key?.Trim().ToLowerInvariant() is "schelpenrij" or "schatkaart" or "vuurtorenlampen";

    public static string WorldBandImagePath(string? themeKey, string worldKey)
        => $"/leerling/werelden/img/{WorldBandImageStem(themeKey, worldKey)}.jpg";

    public static string PuzzleTitleKey(string? themeKey, string puzzleKey)
    {
        var puzzle = puzzleKey.Trim().ToLowerInvariant();
        themeKey = NormalizeOrDefault(themeKey);
        return (themeKey, puzzle) switch
        {
            (Eilandtuin, "schelpenrij") => "Leerling.G78.Strip.Tuin.schelpenrij",
            (Eilandtuin, "schatkaart") => "Leerling.G78.Strip.Tuin.schatkaart",
            (Eilandtuin, "vuurtorenlampen") => "Leerling.G78.Strip.Tuin.vuurtorenlampen",
            (Sterrenkust, "schelpenrij") => "Leerling.G78.Strip.Ster.schelpenrij",
            (Sterrenkust, "schatkaart") => "Leerling.G78.Strip.Ster.schatkaart",
            (Sterrenkust, "vuurtorenlampen") => "Leerling.G78.Strip.Ster.vuurtorenlampen",
            (_, "schelpenrij") => "Leerling.Puzzle.Schelpenrij.Title",
            (_, "schatkaart") => "Leerling.Puzzle.Schatkaart.Title",
            (_, "vuurtorenlampen") => "Leerling.Puzzle.Vuurtoren.Title",
            _ => "Leerling.Puzzle.Title",
        };
    }

    public static string PuzzleLeadKey(string? themeKey, string puzzleKey)
    {
        var puzzle = puzzleKey.Trim().ToLowerInvariant();
        themeKey = NormalizeOrDefault(themeKey);
        return (themeKey, puzzle) switch
        {
            (ZeeExpeditie, "schatkaart") => "Leerling.Puzzle.Zee.Schatkaart.Lead",
            (ZeeExpeditie, "vuurtorenlampen") => "Leerling.Puzzle.Zee.Vuurtoren.Lead",
            (Eilandtuin, "schelpenrij") => "Leerling.Puzzle.Tuin.Schelpenrij.Lead",
            (Eilandtuin, "schatkaart") => "Leerling.Puzzle.Tuin.Schatkaart.Lead",
            (Eilandtuin, "vuurtorenlampen") => "Leerling.Puzzle.Tuin.Vuurtoren.Lead",
            (Sterrenkust, "schelpenrij") => "Leerling.Puzzle.Ster.Schelpenrij.Lead",
            (Sterrenkust, "schatkaart") => "Leerling.Puzzle.Ster.Schatkaart.Lead",
            (Sterrenkust, "vuurtorenlampen") => "Leerling.Puzzle.Ster.Vuurtoren.Lead",
            (_, "schelpenrij") => "Leerling.Puzzle.Schelpenrij.Lead",
            (_, "schatkaart") => "Leerling.Puzzle.Schatkaart.Lead",
            (_, "vuurtorenlampen") => "Leerling.Puzzle.Vuurtoren.Lead",
            _ => "Leerling.Puzzle.Lead",
        };
    }

    public const int PuzzleMatchUniquePairs = 8;

    /// <summary>One face id per memory card (16 entries = 8 pairs) before client shuffle.</summary>
    public static IReadOnlyList<string> PuzzleMatchPairIds(string? themeKey)
    {
        _ = NormalizeOrDefault(themeKey);
        var unique = Enumerable.Range(1, PuzzleMatchUniquePairs)
            .Select(static i => i.ToString(System.Globalization.CultureInfo.InvariantCulture));
        return unique.Concat(unique).ToList();
    }

    public static IReadOnlyList<string> PuzzleMatchUniqueFaceIds()
        => Enumerable.Range(1, PuzzleMatchUniquePairs)
            .Select(static i => i.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .ToList();

    public static string PuzzleSortAsset(string? themeKey, int size)
    {
        var theme = NormalizeOrDefault(themeKey);
        var clamped = Math.Clamp(size, 1, 4);
        var ext = theme == ZeeExpeditie ? "png" : "jpg";
        return $"/images/leerling/werelden/puzzles/{theme}/sort-{clamped}.{ext}";
    }

    public static string PuzzleMatchAsset(string? themeKey, string pairId)
    {
        if (!int.TryParse(pairId.Trim(), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var n))
        {
            n = 1;
        }

        n = Math.Clamp(n, 1, PuzzleMatchUniquePairs);
        var theme = NormalizeOrDefault(themeKey);
        return n switch
        {
            1 => $"/images/leerling/werelden/puzzles/{theme}/match-1.jpg",
            2 => $"/images/leerling/werelden/puzzles/{theme}/match-2.jpg",
            3 => $"/images/leerling/werelden/puzzles/{theme}/match-3.jpg",
            4 => PuzzleSortAsset(themeKey, 1),
            5 => PuzzleSortAsset(themeKey, 2),
            6 => PuzzleLampAsset(themeKey, 0),
            7 => PuzzleLampAsset(themeKey, 1),
            _ => PuzzleLampAsset(themeKey, 2),
        };
    }

    public static string PuzzleLampAsset(string? themeKey, int lampIndex)
    {
        var theme = NormalizeOrDefault(themeKey);
        var n = Math.Clamp(lampIndex + 1, 1, 3);
        return $"/images/leerling/werelden/puzzles/{theme}/lamp-{n}.jpg";
    }

    public static string PuzzleCardBackAsset(string? themeKey)
    {
        var theme = NormalizeOrDefault(themeKey);
        return $"/images/leerling/werelden/puzzles/{theme}/card-back.jpg";
    }

    public static (string Stem, string Position) ResultSceneBand(string? themeKey)
        => NormalizeOrDefault(themeKey) switch
        {
            Eilandtuin => ("dot-tuin-6", "center 55%"),
            Sterrenkust => ("dot-ster-5", "center 45%"),
            _ => ("lagune", "center 40%"),
        };

    public static IReadOnlyList<string> ResultTileStems(string? themeKey)
        => NormalizeOrDefault(themeKey) switch
        {
            Eilandtuin => ["dot-tuin-1", "dot-tuin-2", "dot-tuin-4", "dot-tuin-6"],
            Sterrenkust => ["dot-ster-1", "dot-ster-2", "dot-ster-4", "dot-ster-5"],
            _ => ["rif", "grot", "vuurtoren", "lagune"],
        };

    public static int PuzzleOrdinal(string puzzleKey)
        => puzzleKey.Trim().ToLowerInvariant() switch
        {
            "schelpenrij" => 1,
            "schatkaart" => 2,
            "vuurtorenlampen" => 3,
            _ => 1,
        };

    public static int PuzzleGateQuestion(string puzzleKey)
        => PupilG78SessionCopy.PuzzleGateQuestion(puzzleKey, scoringVersion: null);

    public static int PuzzleGateQuestion(string puzzleKey, string? scoringVersion)
        => PupilG78SessionCopy.PuzzleGateQuestion(puzzleKey, scoringVersion);

    public static string PuzzleIntroSubKey(string? themeKey, string puzzleKey)
    {
        var puzzle = puzzleKey.Trim().ToLowerInvariant();
        return puzzle switch
        {
            "schelpenrij" => SchelpenrijIntroSubKey(themeKey),
            _ => PuzzleLeadKey(themeKey, puzzleKey),
        };
    }

    public static string PuzzleIntroCoachKey(string puzzleKey)
        => puzzleKey.Trim().ToLowerInvariant() switch
        {
            "schatkaart" => "Leerling.G78.Puzzle.IntroBubble.Schatkaart",
            "vuurtorenlampen" => "Leerling.G78.Puzzle.IntroBubble.Vuurtoren",
            _ => "Leerling.G78.Puzzle.IntroBubble",
        };

    public static string PuzzleIntroStepKey(string puzzleKey, int step)
        => (puzzleKey.Trim().ToLowerInvariant(), step) switch
        {
            ("schatkaart", 1) => "Leerling.G78.Puzzle.Schatkaart.Step1",
            ("schatkaart", 2) => "Leerling.G78.Puzzle.Schatkaart.Step2",
            ("schatkaart", 3) => "Leerling.G78.Puzzle.Schatkaart.Step3",
            ("vuurtorenlampen", 1) => "Leerling.G78.Puzzle.Vuurtoren.Step1",
            ("vuurtorenlampen", 2) => "Leerling.G78.Puzzle.Vuurtoren.Step2",
            ("vuurtorenlampen", 3) => "Leerling.G78.Puzzle.Vuurtoren.Step3",
            ("schelpenrij", 3) => "Leerling.G78.Puzzle.Schelpenrij.Step3",
            (_, 1) => "Leerling.G78.Puzzle.Step1",
            (_, 2) => "Leerling.G78.Puzzle.Step2",
            (_, 3) => "Leerling.G78.Puzzle.Step3",
            _ => "Leerling.G78.Puzzle.Step1",
        };

    public static IReadOnlyList<int> SchelpenrijPatternSequence() => [1, 2, 2, 3, 1];

    public static int SchelpenrijPatternAnswer() => 2;

    public static IReadOnlyList<int> SchelpenrijPatternChoicePool() => [1, 2, 3, 4];

    public static IReadOnlyList<int> SchelpenrijPatternChoicesShuffled(int seed)
    {
        var list = SchelpenrijPatternChoicePool().ToList();
        var rng = new Random(seed);
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        return list;
    }

    /// <summary>Dutch pupil-facing name for pattern shell type 1–4 (see schelp-*.png art).</summary>
    public static string SchelpenrijShellNameKey(int shellType)
        => shellType switch
        {
            1 => "Leerling.G78.Puzzle.ShellName.1",
            2 => "Leerling.G78.Puzzle.ShellName.2",
            3 => "Leerling.G78.Puzzle.ShellName.3",
            4 => "Leerling.G78.Puzzle.ShellName.4",
            _ => "Leerling.G78.Puzzle.ShellName.Fallback",
        };

    public static string RouteBubbleKey(string? themeKey)
        => NormalizeOrDefault(themeKey) == Sterrenkust
            ? "Leerling.G78.Route.Bubble.Ster"
            : "Leerling.G78.Route.Bubble.ZeeTuin";

    public static string SchelpenrijIntroSubKey(string? themeKey)
        => NormalizeOrDefault(themeKey) switch
        {
            Sterrenkust => "Leerling.G78.Puzzle.IntroSub.Ster",
            Eilandtuin => "Leerling.G78.Puzzle.IntroSub.Tuin",
            _ => "Leerling.G78.Puzzle.IntroSub.Zee",
        };

    public static IEnumerable<string> AllPuzzleAssetPaths()
    {
        foreach (var theme in All)
        {
            for (var size = 1; size <= 4; size++)
            {
                yield return PuzzleSortAsset(theme, size).TrimStart('/');
            }

            for (var pair = 1; pair <= PuzzleMatchUniquePairs; pair++)
            {
                yield return PuzzleMatchAsset(theme, pair.ToString()).TrimStart('/');
            }

            for (var lamp = 1; lamp <= 3; lamp++)
            {
                yield return PuzzleLampAsset(theme, lamp - 1).TrimStart('/');
            }

            yield return PuzzleCardBackAsset(theme).TrimStart('/');
        }
    }
}
