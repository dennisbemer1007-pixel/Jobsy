using System.Text.Json;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;

namespace Jobsy.Core.Gemeente;

/// <summary>Fixed tables used by the gemeente dashboard. Documented on "Hoe tellen we dit?".</summary>
public static class MunicipalityCatalog
{
    public const string TabSamenhang = "samenhang";
    public const string TabScholen = "scholen";
    public const string TabWerkzoekenden = "werkzoekenden";
    public const string TabCompetenties = "competenties";
    public const string TabVacatures = "vacatures";

    public static readonly IReadOnlyList<(string Key, string Label)> Tabs =
    [
        (TabSamenhang, "Samenhang"),
        (TabScholen, "Scholen"),
        (TabWerkzoekenden, "Werkzoekenden"),
        (TabCompetenties, "Competenties"),
        (TabVacatures, "Vacatures"),
    ];

    public static string NormalizeTab(string? tab)
    {
        var key = (tab ?? string.Empty).Trim().ToLowerInvariant();
        return Tabs.Any(t => t.Key == key) ? key : TabSamenhang;
    }

    // ---- Tests (never summed across question sets) ----

    public const string TestG78 = "groep-7-8";
    public const string TestVo = "vo";
    public const string TestMboHbo = "mbo-hbo";

    public static readonly IReadOnlyList<(string Key, string Label, string ShortLabel, PupilQuestionSet Set)> Tests =
    [
        (TestG78, "Groep 7 en 8", "Groep 7/8", PupilQuestionSet.Groep78),
        (TestVo, "VO leerjaar 1 en 2", "VO", PupilQuestionSet.Vo),
        (TestMboHbo, "MBO / HBO", "MBO/HBO", PupilQuestionSet.MboHbo),
    ];

    public static (string Key, string Label, string ShortLabel, PupilQuestionSet Set) ResolveTest(string? key)
        => Tests.FirstOrDefault(t => t.Key == (key ?? string.Empty).Trim().ToLowerInvariant()) is { Key: not null } hit
            ? hit
            : Tests[0];

    // ---- Interests (same six for pupils and job seekers) ----

    public sealed record Interest(char Code, string Label, string SectorsText, IReadOnlyList<string> Sectors);

    public static readonly IReadOnlyList<Interest> Interests =
    [
        new('R', "Maken en repareren", "bouw, productie, tuinbouw", [WorkTypeLabels.Bouw, WorkTypeLabels.Productie, WorkTypeLabels.Tuinbouw]),
        new('I', "Uitzoeken en ontdekken", "zorg, kantoor", [WorkTypeLabels.Zorg, WorkTypeLabels.Kantoor]),
        new('A', "Bedenken en ontwerpen", "geen vaste sector bij vacatures", []),
        new('S', "Helpen en uitleggen", "zorg, horeca", [WorkTypeLabels.Zorg, WorkTypeLabels.Horeca]),
        new('E', "Regelen en het voortouw nemen", "horeca, winkel, logistiek", [WorkTypeLabels.Horeca, WorkTypeLabels.Winkel, WorkTypeLabels.Logistiek]),
        new('C', "Ordenen en bijhouden", "logistiek, kantoor, winkel", [WorkTypeLabels.Logistiek, WorkTypeLabels.Kantoor, WorkTypeLabels.Winkel]),
    ];

    /// <summary>Top-3 interest letters from a Holland code such as "RSE".</summary>
    public static IReadOnlyList<char> InterestLetters(string? hollandCode)
        => string.IsNullOrWhiteSpace(hollandCode)
            ? []
            : hollandCode.Trim().ToUpperInvariant().Where(c => "RIASEC".Contains(c)).Distinct().Take(3).ToList();

    // ---- Vacancy kinds (banenkaart legend colours) ----

    public const string KindRegulier = "regulier";
    public const string KindUitzend = "uitzendbureau";
    public const string KindFlex = "flex";
    public const string KindStage = "stage";
    public const string Kind65Plus = "65plus";
    public const string KindVrijwillig = "vrijwilligerswerk";
    public const string KindInclusief = "inclusief";

    public static readonly IReadOnlyList<(string Key, string Label, string Color)> VacancyKinds =
    [
        (KindRegulier, "Reguliere vacature", "#F54A1B"),
        (KindUitzend, VacancyCategoryDefaults.UitzendbureauLabel, VacancyCategoryDefaults.UitzendbureauColorHex),
        (KindFlex, "Flex-inzet", "#0D9488"),
        (KindStage, "Stageplekken", "#0EA5E9"),
        (Kind65Plus, VacancyCategoryDefaults.SuitableFor65PlusLabel, VacancyCategoryDefaults.SeniorPlusColorHex),
        (KindVrijwillig, "Vrijwilligerswerk", "#10B981"),
        (KindInclusief, "Inclusieve vacature", "#8B5CF6"),
    ];

    public static string KindColor(string key) => VacancyKinds.FirstOrDefault(k => k.Key == key).Color ?? "#F54A1B";

    public static string KindLabel(string key) => VacancyKinds.FirstOrDefault(k => k.Key == key).Label ?? "Reguliere vacature";

    /// <summary>
    /// Kinds a vacancy counts under. Highlight is a paid option, so it counts as regulier.
    /// The 65+ category and the "Geschikt voor 65+" label are counted together.
    /// </summary>
    public static IReadOnlyList<string> KindsOf(string? categorySlug, VacancyKind kind, bool suitableFor65Plus)
    {
        var primary = (categorySlug ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "uitzendbureau" => KindUitzend,
            "inclusief" => KindInclusief,
            "vrijwilligerswerk" => KindVrijwillig,
            "stageplekken" => KindStage,
            "65plus" => Kind65Plus,
            "flex" => KindFlex,
            _ => kind switch
            {
                VacancyKind.Internship => KindStage,
                VacancyKind.Volunteer => KindVrijwillig,
                VacancyKind.Flex => KindFlex,
                _ => KindRegulier,
            },
        };

        return suitableFor65Plus && primary != Kind65Plus ? [primary, Kind65Plus] : [primary];
    }

    public static string? CategorySlugForKind(string kindKey) => kindKey switch
    {
        KindRegulier => "regulier",
        KindUitzend => "uitzendbureau",
        KindFlex => "flex",
        KindStage => "stageplekken",
        Kind65Plus => "65plus",
        KindVrijwillig => "vrijwilligerswerk",
        KindInclusief => "inclusief",
        _ => null,
    };

    public static VacancyKind PlacementKindFor(string kindKey) => kindKey switch
    {
        KindStage => VacancyKind.Internship,
        KindVrijwillig => VacancyKind.Volunteer,
        KindFlex => VacancyKind.Flex,
        _ => VacancyKind.Regular,
    };

    /// <summary>Sector labels of a vacancy (branch labels first, flags as fallback).</summary>
    public static IReadOnlyList<string> SectorsOf(string? workTypeLabels, WorkType workTypes)
    {
        if (!string.IsNullOrWhiteSpace(workTypeLabels))
        {
            var parsed = workTypeLabels
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(l => WorkTypeLabels.All.FirstOrDefault(a => string.Equals(a, l, StringComparison.OrdinalIgnoreCase)))
                .Where(l => l is not null)
                .Select(l => l!)
                .Distinct()
                .ToList();
            if (parsed.Count > 0)
            {
                return parsed;
            }
        }

        return WorkTypeLabels.All.Where(l => workTypes.HasFlag(WorkTypeLabels.Parse(l)) && WorkTypeLabels.Parse(l) != WorkType.None).ToList();
    }

    public static string? CategoryField(string? categoryFieldsJson, string key)
    {
        if (string.IsNullOrWhiteSpace(categoryFieldsJson))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(categoryFieldsJson);
            if (doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty(key, out var value))
            {
                return value.ValueKind switch
                {
                    JsonValueKind.String => value.GetString(),
                    JsonValueKind.True => "true",
                    JsonValueKind.False => "false",
                    JsonValueKind.Number => value.GetRawText(),
                    _ => null,
                };
            }
        }
        catch (JsonException)
        {
        }

        return null;
    }

    // ---- Drempels (gap codes stored in match snapshots as "kind:code") ----

    public sealed record Barrier(string Key, string Label, string Sub, string Tone);

    public static readonly IReadOnlyList<Barrier> Barriers =
    [
        new("reistijd", "Reistijd zonder auto", "vervoer / fietsafstand", "coral"),
        new("uren", "Uren en dagdelen", "overdag vs. avond/weekend", "coral"),
        new("rijbewijs", "Rijbewijs nodig", "rijbewijs B of eigen auto", "gold"),
        new("diploma", "Diploma of certificaat", "bijv. VCA of heftruck", "gold"),
        new("ervaring", "Ervaring", "werkervaring in dit soort werk", "muted"),
        new("competentie", "Competentie", "vaardigheden uit de test", "muted"),
    ];

    /// <summary>Barrier keys for one match. Travel only counts as "zonder auto" for people without a car.</summary>
    public static IReadOnlySet<string> BarriersOf(IEnumerable<string>? gapCodes, bool hasCar)
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        if (gapCodes is null)
        {
            return set;
        }

        foreach (var raw in gapCodes)
        {
            var parts = (raw ?? string.Empty).Split(':', 2);
            var kind = parts[0].Trim().ToLowerInvariant();
            var code = parts.Length > 1 ? parts[1].Trim().ToLowerInvariant() : string.Empty;
            switch (kind)
            {
                case "travel" when !hasCar:
                    set.Add("reistijd");
                    break;
                case "hours":
                case "dayparts":
                    set.Add("uren");
                    break;
                case "experience" when code.Contains("license", StringComparison.Ordinal):
                    set.Add("rijbewijs");
                    break;
                case "experience" when code.Contains("education", StringComparison.Ordinal) || code.Contains("certificate", StringComparison.Ordinal):
                    set.Add("diploma");
                    break;
                case "experience":
                    set.Add("ervaring");
                    break;
                case "competency":
                    set.Add("competentie");
                    break;
            }
        }

        return set;
    }

    // ---- Pupil competencies (g78-4) and subjects ----

    public static IReadOnlyList<(string Code, string Label)> PupilCompetencies
        => PupilG78V4CompetencyTexts.All.Select(c => (c.Code, c.Title)).ToList();

    public static readonly IReadOnlyList<string> SubjectKeys =
    [
        "rekenen", "lezen", "spelling", "taal", "engels", "schrijven",
        "aardrijkskunde", "geschiedenis", "natuur-techniek", "tekenen", "muziek", "gym",
    ];

    public static readonly IReadOnlyList<(string Key, string Label, string Hint)> JobSeekerCompetencies =
    [
        ("Samenwerken", "Samenwerken", "Hoe fijn jij in een team en met klanten of collega’s optrekt."),
        ("Resultaatgerichtheid", "Resultaatgerichtheid", "Of je afmaakt wat je belooft en netjes werkt."),
        ("Stressbestendigheid", "Stressbestendigheid", "Hoe rustig je blijft als het druk of onverwacht is."),
        ("Innovatie", "Innovatie / probleemoplossen", "Of je nieuwe wegen zoekt als iets vastloopt."),
    ];

    public const int JobSeekerStrongMinPercent = Rules.CompetencySkillBands.StrongMin;
    public const int MatchWindowDays = 30;
    public const int NoReactionDays = 14;
    public const double BikeMinutes = 30;
    public const int AdultAge = 18;
    public const int SeniorAge = 65;
}
