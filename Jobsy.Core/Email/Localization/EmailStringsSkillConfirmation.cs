namespace Jobsy.Core.Email.Localization;

internal static class EmailStringsSkillConfirmation
{
    public static IReadOnlyDictionary<string, string> Merge(IReadOnlyDictionary<string, string> source, string language)
    {
        var copy = new Dictionary<string, string>(source, StringComparer.Ordinal);
        foreach (var pair in For(language))
        {
            copy[pair.Key] = pair.Value;
        }

        return copy;
    }

    private static IReadOnlyDictionary<string, string> For(string language) => language switch
    {
        "en" => En,
        "pl" => Pl,
        "ro" => Ro,
        "ar" => Ar,
        _ => Nl
    };

    private static readonly Dictionary<string, string> Nl = new(StringComparer.Ordinal)
    {
        ["Email.SkillConfAsk.Subject"] = "{0} vraagt je om vaardigheden te bevestigen",
        ["Email.SkillConfAsk.Preheader"] = "Je ziet alleen de naam en de gekozen vaardigheden",
        ["Email.SkillConfAsk.Heading"] = "Kun je dit bevestigen?",
        ["Email.SkillConfAsk.P1"] = "{0} vraagt je om te kijken of hij of zij deze vaardigheden echt kan:",
        ["Email.SkillConfAsk.Skills"] = "Vaardigheden",
        ["Email.SkillConfAsk.Close"] = "Dit verzoek sluit op {0}.",
        ["Email.SkillConfAsk.Note"] = "Kreeg je deze mail per ongeluk? Je kunt hem negeren.",
        ["Email.SkillConfAsk.Cta"] = "Bevestigen",
        ["Email.SkillConfAsk.Eyebrow"] = "Vaardigheden",
        ["Email.SkillConfReminder.Subject"] = "Herinnering: {0} wacht nog op jou",
        ["Email.SkillConfReminder.Preheader"] = "Korte herinnering",
        ["Email.SkillConfReminder.Heading"] = "Nog even tijd",
        ["Email.SkillConfReminder.P1"] = "{0} wacht nog op jouw antwoord over deze vaardigheden:",
        ["Email.SkillConfReminder.Close"] = "Het verzoek sluit op {0}.",
        ["Email.SkillConfReminder.Cta"] = "Bevestigen",
        ["Email.SkillConfReminder.Eyebrow"] = "Herinnering"
    };

    private static readonly Dictionary<string, string> En = new(StringComparer.Ordinal)
    {
        ["Email.SkillConfAsk.Subject"] = "{0} asks you to confirm skills",
        ["Email.SkillConfAsk.Preheader"] = "You only see their name and the chosen skills",
        ["Email.SkillConfAsk.Heading"] = "Can you confirm this?",
        ["Email.SkillConfAsk.P1"] = "{0} asks whether they truly have these skills:",
        ["Email.SkillConfAsk.Skills"] = "Skills",
        ["Email.SkillConfAsk.Close"] = "This request closes on {0}.",
        ["Email.SkillConfAsk.Note"] = "Received this by mistake? You can ignore it.",
        ["Email.SkillConfAsk.Cta"] = "Confirm",
        ["Email.SkillConfAsk.Eyebrow"] = "Skills",
        ["Email.SkillConfReminder.Subject"] = "Reminder: {0} is still waiting",
        ["Email.SkillConfReminder.Preheader"] = "Short reminder",
        ["Email.SkillConfReminder.Heading"] = "Still time",
        ["Email.SkillConfReminder.P1"] = "{0} is still waiting for your answer about these skills:",
        ["Email.SkillConfReminder.Close"] = "The request closes on {0}.",
        ["Email.SkillConfReminder.Cta"] = "Confirm",
        ["Email.SkillConfReminder.Eyebrow"] = "Reminder"
    };

    private static readonly Dictionary<string, string> Pl = En;
    private static readonly Dictionary<string, string> Ro = En;
    private static readonly Dictionary<string, string> Ar = En;
}
