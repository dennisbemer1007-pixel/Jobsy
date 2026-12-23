using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <param name="Lead">Fits after "Iemand" in the line above the story.</param>
/// <param name="Coach">Fits after "Kijk eens wat jij leuk vindt, zoals".</param>
/// <param name="Tag">What the pupil likes, never what the pupil is good at.</param>
public sealed record PupilG78V4InterestText(string Code, string Text, string Lead, string Coach, string Tag);

/// <summary>
/// Interest texts for g78-4, copied literally from docs/g78-4/blauwdruk-g78-4.md (section 2.4)
/// by Jobsy.Tests/tools/generate_g78_v4_bank.py. Examples only name activities from the four items of that interest.
/// </summary>
public static class PupilG78V4InterestTexts
{
    public static readonly IReadOnlyList<PupilG78V4InterestText> All =
    [
        new(
            CareerTestCatalog.Realistic,
            "Je bent graag bezig met doen en maken. Daar hoort bouwen en repareren bij, maar ook werken met machines of buiten in de natuur.",
            "die graag met de handen werkt",
            "dingen maken",
            "Maker"),
        new(
            CareerTestCatalog.Investigative,
            "Je wilt graag weten hoe iets zit. Daar horen proefjes en puzzels bij, maar ook informatie opzoeken of uitzoeken hoe een app of robot werkt.",
            "die graag dingen uitzoekt",
            "dingen uitzoeken",
            "Nieuwsgierig"),
        new(
            CareerTestCatalog.Artistic,
            "Je bedenkt graag zelf iets. Daar hoort ontwerpen, schrijven en inrichten bij, maar ook muziek, toneel of een filmpje.",
            "die graag zelf iets bedenkt",
            "zelf iets bedenken",
            "Bedenker"),
        new(
            CareerTestCatalog.Social,
            "Je helpt graag een ander. Daar hoort iets uitleggen bij, maar ook zorgen voor iemand, luisteren of een groep begeleiden.",
            "die graag een ander helpt",
            "een ander helpen",
            "Helper"),
        new(
            CareerTestCatalog.Enterprising,
            "Je regelt graag iets met anderen. Daar hoort een actie opzetten of iets verkopen bij, maar ook de leiding nemen of vertellen waarom jouw plan goed is.",
            "die graag iets regelt",
            "iets regelen",
            "Regelaar"),
        new(
            CareerTestCatalog.Conventional,
            "Je zorgt graag dat alles klopt. Daar hoort sorteren en een planning maken bij, maar ook bedragen bijhouden of foutjes opsporen.",
            "die graag zorgt dat alles klopt",
            "zorgen dat alles klopt",
            "Houdt van ordenen"),
    ];

    public static PupilG78V4InterestText For(string code)
        => All.First(t => string.Equals(t.Code, code, StringComparison.Ordinal));
}
