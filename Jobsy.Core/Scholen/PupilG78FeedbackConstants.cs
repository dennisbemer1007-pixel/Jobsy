using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Core.Scholen;

public static class PupilG78FeedbackConstants
{
    public const string LengthTeKort = "te-kort";
    public const string LengthPreciesGoed = "precies-goed";
    public const string LengthTeLang = "te-lang";

    public const string RecognitionJa = "ja";
    public const string RecognitionGedeeltelijk = "gedeeltelijk";
    public const string RecognitionNee = "nee";
    public const string RecognitionWeetIkNiet = "weet-ik-niet";

    public const string FunLeuk = "leuk";
    public const string FunOke = "oke";
    public const string FunNietLeuk = "niet-leuk";

    public const int MaxTipLength = 200;

    public const int MinAdminAggregateCount = 5;

    public static readonly IReadOnlyList<string> OverallFunAdminLabelsInOrder =
    [
        "Helemaal niet leuk",
        "Niet zo leuk",
        "Oké",
        "Leuk",
        "Superleuk",
    ];

    public static readonly IReadOnlyList<string> LengthAdminLabelsInOrder =
    [
        "Te kort",
        "Precies goed",
        "Te lang",
    ];

    public static readonly IReadOnlyList<string> RecognitionAdminLabelsInOrder =
    [
        "Ja, dat ben ik",
        "Een deel klopt",
        "Nee, dat ben ik niet",
        "Weet ik niet",
    ];

    public static readonly IReadOnlyList<string> PartKeysInOrder =
    [
        "koraalrif",
        "schatgrot",
        "pauze-eiland",
        "vuurtoren",
        "lagune",
        "vakken",
        "droombaan",
    ];

    public static readonly IReadOnlySet<string> AllPartKeys =
        PartKeysInOrder.ToHashSet(StringComparer.OrdinalIgnoreCase);

    public static string OverallFunAdminLabel(int? value) => value switch
    {
        1 => OverallFunAdminLabelsInOrder[0],
        2 => OverallFunAdminLabelsInOrder[1],
        3 => OverallFunAdminLabelsInOrder[2],
        4 => OverallFunAdminLabelsInOrder[3],
        5 => OverallFunAdminLabelsInOrder[4],
        _ => "Niet ingevuld",
    };

    public static string LengthAdminLabel(string? value) => value switch
    {
        LengthTeKort => LengthAdminLabelsInOrder[0],
        LengthPreciesGoed => LengthAdminLabelsInOrder[1],
        LengthTeLang => LengthAdminLabelsInOrder[2],
        _ => "Niet ingevuld",
    };

    public static string RecognitionAdminLabel(string? value) => value switch
    {
        RecognitionJa => RecognitionAdminLabelsInOrder[0],
        RecognitionGedeeltelijk => RecognitionAdminLabelsInOrder[1],
        RecognitionNee => RecognitionAdminLabelsInOrder[2],
        RecognitionWeetIkNiet => RecognitionAdminLabelsInOrder[3],
        _ => "Niet ingevuld",
    };

    public static bool TryParseOverallFun(int value, out int normalized)
    {
        normalized = value;
        return value is >= 1 and <= 5;
    }

    public static bool IsValidLength(string? value)
        => value is LengthTeKort or LengthPreciesGoed or LengthTeLang;

    public static bool IsValidRecognition(string? value)
        => value is RecognitionJa or RecognitionGedeeltelijk or RecognitionNee or RecognitionWeetIkNiet;

    public static bool IsValidPartFun(string? value)
        => value is FunLeuk or FunOke or FunNietLeuk;

    /// <summary>Neutral admin label (zee-theme world name + subtitle).</summary>
    public static string NeutralAdminPartTitle(string partKey) => partKey.ToLowerInvariant() switch
    {
        "koraalrif" => "Koraalrif",
        "schatgrot" => "Schatgrot",
        "pauze-eiland" => "Pauze-eiland",
        "vuurtoren" => "Vuurtoren",
        "lagune" => "Lagune",
        "vakken" => "Hoe vind jij je vakken?",
        "droombaan" => "Droombaan",
        _ => partKey,
    };

    public static string NeutralAdminPartSubtitle(string partKey) => partKey.ToLowerInvariant() switch
    {
        "koraalrif" => "Hoe ben jij?",
        "schatgrot" => "Beroepentest",
        "pauze-eiland" => "Wat vind jij leuk?",
        "vuurtoren" => "Wat doe je vaak?",
        "lagune" => "Waar voel je je thuis?",
        "droombaan" => "Welk beroep past bij jou?",
        _ => "",
    };

    /// <summary>Round icon URL for the pupil feedback form (matches journey mockup assets).</summary>
    public static string FeedbackPartIconUrl(string partKey, string themeKey)
    {
        partKey = partKey.ToLowerInvariant();
        if (partKey == "vakken")
        {
            return "/leerling/werelden/img/vakken-boek.png";
        }

        if (partKey == "droombaan")
        {
            return "/leerling/werelden/img/zeekaart.jpg";
        }

        if (partKey == "pauze-eiland")
        {
            return PupilJourneyTheme.WorldBandImagePath(themeKey, partKey);
        }

        return PupilJourneyTheme.WorldBandImagePath(themeKey, partKey)
            .Replace(".jpg", "-390w.jpg", StringComparison.Ordinal);
    }

    public static PupilG78FeedbackPartDto BuildFeedbackPartDto(string partKey, string themeKey)
    {
        partKey = partKey.ToLowerInvariant();
        var titleKey = partKey switch
        {
            "pauze-eiland" => PupilJourneyTheme.WorldTitleKey(themeKey, "pauze-eiland"),
            "vakken" => "Leerling.Vakken.Heading",
            "droombaan" => "Leerling.G78.Dream.Kicker",
            _ => PupilJourneyTheme.WorldTitleKey(themeKey, partKey),
        };
        string? subtitleKey = partKey switch
        {
            "koraalrif" or "schatgrot" or "vuurtoren" or "lagune" => PupilG78V4ReisSection.KickerKey(partKey),
            "pauze-eiland" => "Leerling.World.Island.Sub",
            "droombaan" => "Leerling.G78.Dream.Title",
            _ => null,
        };

        return new PupilG78FeedbackPartDto(
            partKey,
            titleKey,
            subtitleKey,
            FeedbackPartIconUrl(partKey, themeKey));
    }
}
