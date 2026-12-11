using Jobsy.Web.Localization;

namespace Jobsy.Tests.Scholen;

public sealed class PupilWelcomeG78TextsTests
{
    public static TheoryData<string, string> WelcomeTextRows =>
        new()
        {
            { "Leerling.Welkom.DocumentTitle", "Welkom bij Lobsy" },
            { "Leerling.Welkom.Title.Anon", "Welkom!" },
            { "Leerling.Welkom.Title.Named", "Welkom, {0}!" },
            { "Leerling.Welkom.Lead", "Fijn dat je er bent! Vandaag ga je op ontdekkingsreis. Onderweg leer je jezelf beter kennen." },
            { "Leerling.Welkom.Nick.Label", "Hoe wil je genoemd worden?" },
            { "Leerling.Welkom.Nick.Placeholder", "Typ een bijnaam" },
            { "Leerling.Welkom.Nick.Optional", "Dit hoeft niet. Je mag ook gewoon verder gaan." },
            { "Leerling.Welkom.Nick.Save", "Opslaan" },
            { "Leerling.Welkom.Nick.Hint", "Kies een bijnaam, niet je echte naam." },
            { "Leerling.Welkom.Nick.Privacy", "Je bijnaam blijft op dit apparaat. Lobsy en je school zien hem niet. Stop je? Dan wissen we hem." },
            { "Leerling.Welkom.Nick.Set", "Ik noem je {0}. Dat blijft alleen op dit apparaat." },
            { "Leerling.Welkom.Nick.Change", "Andere bijnaam" },
            { "Leerling.Welkom.Nick.Clear", "Wissen" },
            { "Leerling.Welkom.Nick.Error.Empty", "Typ eerst een bijnaam. Of ga gewoon verder zonder." },
            { "Leerling.Welkom.Nick.Error.Chars", "Gebruik alleen letters, cijfers en spaties." },
            { "Leerling.Welkom.Nick.Error.TooLong", "Een bijnaam mag maximaal 20 tekens zijn." },
            { "Leerling.Welkom.Nick.Error.Storage", "Je bijnaam kan nu niet worden bewaard. Dat is niet erg. Je kunt gewoon verder." },
            { "Leerling.Welkom.Why.Title", "Waarom doe je dit?" },
            { "Leerling.Welkom.Why.Sub", "De vragen gaan over jou. Er zijn geen foute antwoorden." },
            { "Leerling.Welkom.Why.1", "Je leert jezelf beter kennen." },
            { "Leerling.Welkom.Why.2", "Je ziet waar je goed in bent en waar je nog in kunt groeien." },
            { "Leerling.Welkom.Why.3", "Het helpt je kiezen: welke school na groep 8 en welk werk je leuk lijkt." },
            { "Leerling.Welkom.Why.4", "Je juf of meester en je ouders kunnen je daardoor beter helpen." },
            { "Leerling.Welkom.Parts.Title", "Dit ga je ontdekken" },
            { "Leerling.Welkom.Parts.Sub", "Je reis heeft 4 delen. Samen zijn dat {0} vragen." },
            { "Leerling.Welkom.Part.Label", "Deel {0}" },
            { "Leerling.Welkom.Part.Count", "{0} vragen" },
            { "Leerling.Welkom.Part.1.Title", "Hoe ben jij?" },
            { "Leerling.Welkom.Part.1.Body", "Hoe jij samenwerkt, plant en iets nieuws probeert. En wat je doet als iets niet lukt." },
            { "Leerling.Welkom.Part.2.Title", "Wat doe je graag?" },
            { "Leerling.Welkom.Part.2.Body", "Wat voor werk bij je past: iets maken, onderzoeken, bedenken, helpen, leiden of ordenen." },
            { "Leerling.Welkom.Part.3.Title", "Wat vind je belangrijk?" },
            { "Leerling.Welkom.Part.3.Body", "Zelf kiezen, samen zijn, iets bereiken, rust en zekerheid, of iets goeds doen voor anderen." },
            { "Leerling.Welkom.Part.4.Title", "Waar voel je je thuis?" },
            { "Leerling.Welkom.Part.4.Body", "Op wat voor plek je je fijn voelt: samen of alleen, vrij of met duidelijke regels, nieuw of bekend." },
            { "Leerling.Welkom.Extra.Puzzles", "Tussendoor 3 korte spelletjes" },
            { "Leerling.Welkom.Extra.Island", "Halverwege een pauze-eiland" },
            { "Leerling.Welkom.Extra.Duration", "{0}" },
            { "Leerling.Welkom.Extra.Stop", "Stoppen en later verder mag" },
            { "Leerling.Lobster.Name", "Lobsy" },
            { "Leerling.Lobster.Aria", "Lobsy, je maatje. Tik om te horen wat ik zeg." },
            { "Leerling.Lobster.Hint", "Tik op mij" },
            { "Leerling.Lobster.Close", "Sluit wat Lobsy zegt" },
            { "Leerling.Lobster.Next", "Volgende" },
            { "Leerling.Lobster.Progress", "Tip {0} van {1}" },
            { "Leerling.Welkom.Lobster.1.Named", "Hoi {0}! Ik ben Lobsy. Fijn dat je er bent." },
            { "Leerling.Welkom.Lobster.1.Anon", "Hoi! Ik ben Lobsy. Fijn dat je er bent." },
            { "Leerling.Welkom.Lobster.2", "Ik ga met je mee op je reis. Snap je iets niet? Vraag het aan je juf of meester." },
            { "Leerling.Welkom.Lobster.3", "Er zijn geen foute antwoorden. Kies wat bij jou past." },
            { "Leerling.Welkom.Lobster.4", "Klaar om te beginnen? Kies hieronder een wereld. Stoppen mag altijd." },
            { "Leerling.Welkom.Lobster.Saved", "Leuk je te ontmoeten, {0}!" },
            { "Leerling.Welkom.Lobster.Cleared", "Geen probleem. Je kunt ook zonder bijnaam verder." },
        };

    [Theory]
    [MemberData(nameof(WelcomeTextRows))]
    public void Nl_localization_matches_TEXTS_md(string key, string expected)
        => Assert.Equal(expected, UiStrings.Get(key, "nl"));
}
