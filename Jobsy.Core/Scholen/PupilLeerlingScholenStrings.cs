namespace Jobsy.Core.Scholen;

/// <summary>Leerling shell strings (worlds, answer scale) for Core PDF and localized parent exports.</summary>
public static class PupilLeerlingScholenStrings
{
    public static bool TryGet(string key, string? language, out string value)
    {
        if (PupilVerhaalLocalized.IsEnglish(language))
        {
            if (En.TryGetValue(key, out value!) || PupilG78V4UiStrings.En.TryGetValue(key, out value!))
            {
                return true;
            }
        }

        if (Nl.TryGetValue(key, out value!) || PupilG78V4UiStrings.Nl.TryGetValue(key, out value!))
        {
            return true;
        }

        value = "";
        return false;
    }

    public static string Get(string key, string? language)
        => TryGet(key, language, out var v) ? v : key;

    private static readonly Dictionary<string, string> Nl = new(StringComparer.Ordinal)
    {
        ["Leerling.World.Reef.Title"] = "Het koraalrif",
        ["Leerling.World.Reef.Sub"] = "Hoe ben jij?",
        ["Leerling.World.Cave.Title"] = "De schatgrot",
        ["Leerling.World.Cave.Sub"] = "Wat doe je graag?",
        ["Leerling.World.Lighthouse.Title"] = "De vuurtoren",
        ["Leerling.World.Lighthouse.Sub"] = "Wat vind je belangrijk?",
        ["Leerling.World.Lagoon.Title"] = "De lagune",
        ["Leerling.World.Lagoon.Sub"] = "Waar voel je je thuis?",
        ["Leerling.World.Lagoon.Sub.G78V3"] = "More about you",
        ["Leerling.Answer.No"] = "Nee",
        ["Leerling.Answer.NotReally"] = "Niet echt",
        ["Leerling.Answer.Sometimes"] = "Soms",
        ["Leerling.Answer.Quite"] = "Best wel",
        ["Leerling.Answer.Yes"] = "Ja",
        ["Leerling.G78.Answer.Yes"] = "Ja!",
        ["Leerling.G78.Contrast.Answer.1"] = "Veel meer A",
        ["Leerling.G78.Contrast.Answer.2"] = "Een beetje meer A",
        ["Leerling.G78.Contrast.Answer.3"] = "Allebei even",
        ["Leerling.G78.Contrast.Answer.4"] = "Een beetje meer B",
        ["Leerling.G78.Contrast.Answer.5"] = "Veel meer B",
    };

    private static readonly Dictionary<string, string> En = new(StringComparer.Ordinal)
    {
        ["Leerling.World.Reef.Title"] = "The coral reef",
        ["Leerling.World.Reef.Sub"] = "What are you like?",
        ["Leerling.World.Cave.Title"] = "The treasure cave",
        ["Leerling.World.Cave.Sub"] = "What do you like to do?",
        ["Leerling.World.Lighthouse.Title"] = "The lighthouse",
        ["Leerling.World.Lighthouse.Sub"] = "What matters to you?",
        ["Leerling.World.Lagoon.Title"] = "The lagoon",
        ["Leerling.World.Lagoon.Sub"] = "Where do you feel at home?",
        ["Leerling.World.Lagoon.Sub.G78V3"] = "More about you",
        ["Leerling.Answer.No"] = "No",
        ["Leerling.Answer.NotReally"] = "Not really",
        ["Leerling.Answer.Sometimes"] = "Sometimes",
        ["Leerling.Answer.Quite"] = "Quite",
        ["Leerling.Answer.Yes"] = "Yes",
        ["Leerling.G78.Answer.Yes"] = "Yes!",
        ["Leerling.G78.Contrast.Answer.1"] = "Much more A",
        ["Leerling.G78.Contrast.Answer.2"] = "A bit more A",
        ["Leerling.G78.Contrast.Answer.3"] = "Both equal",
        ["Leerling.G78.Contrast.Answer.4"] = "A bit more B",
        ["Leerling.G78.Contrast.Answer.5"] = "Much more B",
    };
}
