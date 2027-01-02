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
}
