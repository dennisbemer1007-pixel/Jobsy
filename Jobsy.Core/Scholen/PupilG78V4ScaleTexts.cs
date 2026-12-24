namespace Jobsy.Core.Scholen;

/// <summary>Fixed B1 texts of one slider: the two ends, and one sentence for left, the middle and right.</summary>
public sealed record PupilG78V4ScaleText(
    string Code,
    string Title,
    string Explains,
    string LeftEnd,
    string RightEnd,
    string Left,
    string Middle,
    string Right);

/// <summary>
/// Slider texts for g78-4, copied literally from docs/g78-4/blauwdruk-g78-4.md (section 2.3)
/// by Jobsy.Tests/tools/generate_g78_v4_bank.py.
/// </summary>
public static class PupilG78V4ScaleTexts
{
    public static readonly IReadOnlyList<PupilG78V4ScaleText> All =
    [
        new(
            PupilG78V4Dimensions.Openheid,
            "Openheid",
            "Hoe graag je iets nieuws probeert.",
            "wat ik al ken",
            "iets nieuws",
            "Je kiest vaak voor wat je al kent. Dan weet je dat het werkt.",
            "Je houdt van wat je kent, en iets nieuws mag er ook bij.",
            "Je staat open voor iets nieuws. Dingen uitproberen of zelf bedenken past bij jou."),
        new(
            PupilG78V4Dimensions.Zorgvuldigheid,
            "Zorgvuldigheid",
            "Hoe netjes en precies je werkt.",
            "meteen beginnen",
            "netjes en precies",
            "Je begint graag snel. Heel precies werken hoeft voor jou niet altijd.",
            "De ene keer werk je heel netjes en precies, de andere keer begin je liever meteen.",
            "Je werkt graag netjes en precies. Eerst de uitleg lezen en afspraken nakomen horen daar ook bij."),
        new(
            PupilG78V4Dimensions.Extraversie,
            "Extraversie",
            "Hoe je omgaat met drukte en andere kinderen.",
            "liever rustig",
            "graag veel kinderen",
            "Rust past goed bij jou. Je hoeft niet altijd midden in de drukte te staan.",
            "Drukte is soms leuk, en rust is soms fijn. Allebei past bij jou.",
            "Je vindt het leuk als er veel kinderen om je heen zijn. In een groep zeggen wat je denkt, past ook bij jou."),
        new(
            PupilG78V4Dimensions.Vriendelijkheid,
            "Vriendelijkheid",
            "Hoe je op anderen let.",
            "eerst mijn eigen dingen",
            "eerst de ander",
            "Je eigen dingen gaan bij jou vaak voor. Daarna kijk je naar een ander.",
            "Je hebt oog voor anderen, en je eigen dingen zijn ook belangrijk voor je.",
            "Je hebt oog voor anderen. Je wilt graag dat iedereen zich fijn voelt."),
        new(
            PupilG78V4Dimensions.Stabiliteit,
            "Rust in je hoofd",
            "Hoe je omgaat met spanning.",
            "snel spanning",
            "vaak rustig",
            "Iets spannends voel je snel, en het blijft soms even in je hoofd. Dat hebben veel kinderen.",
            "Soms blijf je kalm, en soms voel je iets spannends wat langer.",
            "Bij iets spannends of onverwachts blijf je meestal rustig. Daarna ga je weer gewoon verder."),
        new(
            PupilG78V4Dimensions.EnvSamenVsAlleen,
            "Samen of zelfstandig",
            "Met wie je graag werkt.",
            "samen",
            "zelfstandig",
            "Jij kiest vaak voor samen werken.",
            "Samen en zelfstandig werken passen allebei bij jou.",
            "Jij kiest vaak voor zelfstandig werken."),
        new(
            PupilG78V4Dimensions.EnvStructuurVsVrijheid,
            "Duidelijke regels of vrijheid",
            "Hoeveel je zelf wilt kiezen.",
            "duidelijke regels",
            "vrijheid",
            "Jij kiest vaak voor duidelijke regels.",
            "Duidelijke regels zijn fijn voor jou, en zelf kiezen ook.",
            "Jij kiest graag zelf hoe je iets doet."),
        new(
            PupilG78V4Dimensions.EnvRustVsDynamiek,
            "Rustig of druk",
            "Hoe het om je heen mag zijn.",
            "rustig",
            "druk",
            "Jij kiest vaak voor rust.",
            "Rust en drukte passen allebei bij jou.",
            "Jij kiest vaak voor drukte en afwisseling."),
        new(
            PupilG78V4Dimensions.EnvBetekenisVsResultaat,
            "Betekenis of resultaat",
            "Waar je blij van wordt als je werkt.",
            "iets doen voor een ander",
            "een mooi resultaat",
            "Jij vindt het vaak het fijnst om iets goeds te doen voor een ander.",
            "Iets doen voor een ander en een mooi resultaat zijn allebei belangrijk voor jou.",
            "Jij vindt het vaak het fijnst als er een mooi resultaat is."),
    ];

    public static PupilG78V4ScaleText For(string code)
        => All.First(t => string.Equals(t.Code, code, StringComparison.Ordinal));
}
