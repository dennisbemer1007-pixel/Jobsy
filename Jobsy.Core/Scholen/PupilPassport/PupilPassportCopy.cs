using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;

namespace Jobsy.Core.Scholen.PupilPassport;

/// <summary>NL copy for leerling DNA-paspoort v2 (tips, discovery, cards). Merged into UiStrings via PupilVerhaalCopy prefix.</summary>
public static class PupilPassportCopy
{
    private static readonly IReadOnlyDictionary<string, string> Strings = Build();

    public static IReadOnlyDictionary<string, string> All => Strings;

    public static string Get(string key) => Strings.TryGetValue(key, out var v) ? v : key;

    public static string JobDomain(string jobKey)
    {
        var letter = JobRiasecLetter(jobKey);
        return Get($"LeerlingPassport.Card.Domain.{letter}");
    }

    public static string JobBlurb(string jobKey, PupilQuestionSet set)
    {
        var specific = $"LeerlingPassport.Card.{jobKey}.Blurb";
        if (Strings.TryGetValue(specific, out var blurb))
        {
            return blurb;
        }

        return Get(set == PupilQuestionSet.Groep78
            ? "LeerlingPassport.Card.Blurb.Generic.G78"
            : "LeerlingPassport.Card.Blurb.Generic.Vo");
    }

    public static IReadOnlyList<string> DiscoveryQuestions(string? dreamJobKey, string? hollandCode)
    {
        if (!string.IsNullOrWhiteSpace(dreamJobKey)
            && !string.Equals(dreamJobKey, PupilDreamJobFit.UndecidedKey, StringComparison.OrdinalIgnoreCase))
        {
            var list = new List<string>();
            for (var i = 1; i <= 3; i++)
            {
                var key = $"LeerlingPassport.Discover.{dreamJobKey}.{i}";
                if (Strings.TryGetValue(key, out var q))
                {
                    list.Add(q);
                }
            }

            if (list.Count >= 2)
            {
                return list;
            }
        }

        var letter = string.IsNullOrWhiteSpace(hollandCode) ? 'S' : char.ToUpperInvariant(hollandCode[0]);
        return
        [
            Get($"LeerlingPassport.Discover.Letter.{letter}.1"),
            Get($"LeerlingPassport.Discover.Letter.{letter}.2"),
            Get($"LeerlingPassport.Discover.Letter.{letter}.3")
        ];
    }

    public static IReadOnlyList<string> HomeClassTips(string? dreamJobKey, char riasecLetter)
    {
        if (!string.IsNullOrWhiteSpace(dreamJobKey)
            && Strings.TryGetValue($"LeerlingPassport.Tip.{dreamJobKey}.1", out var t1))
        {
            var tips = new List<string> { t1 };
            if (Strings.TryGetValue($"LeerlingPassport.Tip.{dreamJobKey}.2", out var t2))
            {
                tips.Add(t2);
            }

            return tips;
        }

        return
        [
            Get($"LeerlingPassport.Tip.Letter.{riasecLetter}.1"),
            Get("LeerlingPassport.Tip.Generic.2")
        ];
    }

    public static string ArchetypeTagline(string? hollandCode)
    {
        if (string.IsNullOrWhiteSpace(hollandCode) || hollandCode.Length < 2)
        {
            return Get("LeerlingPassport.Vo.Archetype.Default");
        }

        var pair = $"{char.ToUpperInvariant(hollandCode[0])}{char.ToUpperInvariant(hollandCode[1])}";
        return Get($"LeerlingPassport.Vo.Archetype.{pair}");
    }

    public static char JobRiasecLetter(string jobKey)
    {
        foreach (var (letter, jobs) in PupilRiasecJobIdeas.ByLetter)
        {
            if (jobs.Any(j => string.Equals(j, jobKey, StringComparison.OrdinalIgnoreCase)))
            {
                return letter;
            }
        }

        return 'S';
    }

    private static Dictionary<string, string> Build()
    {
        var d = new Dictionary<string, string>(StringComparer.Ordinal);
        d["LeerlingPassport.Header.G78"] = "MIJN DNA-PASPOORT";
        d["LeerlingPassport.Header.Vo"] = "DNA-paspoort · middelbare school";
        d["LeerlingPassport.Brand.Sub"] = "Expeditie · DNA-paspoort";
        d["LeerlingPassport.Kicker"] = "Expeditie afgerond";
        d["LeerlingPassport.Badge.Title"] = "Expeditie afgerond";
        d["LeerlingPassport.Badge.Sub"] = "Je route is compleet";
        d["LeerlingPassport.NameIntro"] = "Dit paspoort is van";
        d["LeerlingPassport.NamePrivacy"] = "Je naam schrijf je zelf op. Lobsy bewaart geen namen.";
        d["LeerlingPassport.Section.DitBenIk"] = "Dit ben jij";
        d["LeerlingPassport.Section.DitBenIk.Who"] = "Wat Lobsy onderweg leerde";
        d["LeerlingPassport.Section.Droom"] = "Hier droom ik van…";
        d["LeerlingPassport.Dream.Bubble"] = "{0}? Sterke keuze. Dit is je route.";
        d["LeerlingPassport.Section.Likes"] = "Dit vind ik leuk";
        d["LeerlingPassport.Route.Phase.Now"] = "Nu";
        d["LeerlingPassport.Route.Phase.Next"] = "Straks";
        d["LeerlingPassport.Route.Phase.Later"] = "Daarna";
        d["LeerlingPassport.Route.Phase.Goal"] = "Doel";
        d["LeerlingPassport.Page.Title"] = "Mijn DNA-paspoort";
        d["LeerlingPassport.Page.Back"] = "Terug naar Dit ben jij";
        d["LeerlingPassport.Page.Pdf"] = "Download PDF";
        d["LeerlingPassport.Page.NamePlaceholder"] = "Naam (optioneel, alleen op scherm en PDF)";
        d["LeerlingPassport.Section.Dislikes"] = "Liever niet";
        d["LeerlingPassport.Dislikes.Empty"] = "Je hebt niets aangevinkt dat je liever niet doet.";
        d["LeerlingPassport.OwnWord"] = "mijn eigen woord:";
        d["LeerlingPassport.Section.Strengths"] = "Hier ben ik goed in";
        d["LeerlingPassport.Strengths.Sub"] = "zo zie ik mezelf";
        d["LeerlingPassport.Section.Cards"] = "Mijn beroepenkaarten";
        d["LeerlingPassport.Cards.Sub"] = "om te ontdekken · geen vacatures";
        d["LeerlingPassport.Cards.Fit"] = "Past bij";
        d["LeerlingPassport.Section.Discover"] = "Dit wil ik nog ontdekken";
        d["LeerlingPassport.Section.Tip"] = "Tip voor thuis en in de klas";
        d["LeerlingPassport.Footer.G78"] =
            "Geen cijfer en geen schooladvies. Dit paspoort is om te ontdekken, voor jou, je ouders en je leraar.\nLobsy bewaart geen namen. Je antwoorden worden na dit schooljaar gewist.";
        d["LeerlingPassport.Footer.Vo"] =
            "Geen cijfer en geen schooladvies. Dit paspoort is om te ontdekken.\nLobsy bewaart geen namen. Je antwoorden worden na dit schooljaar gewist.";

        d["LeerlingPassport.Strength.Samenwerken.Title"] = "Samenwerken";
        d["LeerlingPassport.Strength.Resultaat.Title"] = "Doelen halen";
        d["LeerlingPassport.Strength.Stress.Title"] = "Rustig blijven";
        d["LeerlingPassport.Strength.Innovatie.Title"] = "Nieuwe ideeën";
        d["LeerlingPassport.Strength.Extraversie.Title"] = "Met mensen";
        d["LeerlingPassport.Strength.Zorgvuldig.Title"] = "Netjes werken";
        d["LeerlingPassport.Strength.Helpen.Title"] = "Helpen";
        d["LeerlingPassport.Strength.Onderzoek.Title"] = "Uitzoeken";
        d["LeerlingPassport.Strength.Praktisch.Title"] = "Zelf aanpakken";
        d["LeerlingPassport.Strength.Verbinding.Title"] = "Verbinding";
        d["LeerlingPassport.Strength.Doelen.Title"] = "Doelen";
        d["LeerlingPassport.Strength.Impact.Title"] = "Verschil maken";
        d["LeerlingPassport.Strength.Betrouwbaar.Title"] = "Betrouwbaar";
        d["LeerlingPassport.Footer.PageLabel"] = "pagina 1/1";

        d["LeerlingPassport.G78.Cover.Title"] = "Wie ben ik en\nwaar kan ik naartoe?";
        d["LeerlingPassport.G78.Cover.Sub"] = "Bijlagen bij je Lobsy-reis · groep 7/8";
        d["LeerlingPassport.G78.Cover.Kicker"] = "MIJN PASPOORT · BIJLAGEN";
        d["LeerlingPassport.G78.MockChrome"] = "VOORBEELDDATA · mockup";
        d["LeerlingPassport.G78.Cover.Intro"] =
            "Wat jij zelf over jezelf vertelde, op een rij. Om in jezelf te herkennen, om over te praten en om verder mee te ontdekken.";
        d["LeerlingPassport.G78.Cover.About"] = "Over dit document";
        d["LeerlingPassport.G78.Cover.Meta.Code"] = "Leerlingcode";
        d["LeerlingPassport.G78.Cover.Meta.Groep"] = "Groep";
        d["LeerlingPassport.G78.Cover.Meta.Datum"] = "Datum";
        d["LeerlingPassport.G78.Cover.Meta.Naam"] = "Naam";
        d["LeerlingPassport.G78.Meta.CodeLabel"] = "Leerlingcode";
        d["LeerlingPassport.G78.Toc.Title"] = "In dit document";
        d["LeerlingPassport.G78.Toc.1"] = "Wie ben ik?";
        d["LeerlingPassport.G78.Toc.2"] = "Wat ik leuk vind en belangrijk vind";
        d["LeerlingPassport.G78.Toc.3"] = "Waar kan ik naartoe?";
        d["LeerlingPassport.G78.Toc.4"] = "Zo gebruik je dit";
        d["LeerlingPassport.G78.Header.Part1"] = "BIJLAGE 1 · MIJN PASPOORT · DEEL 1";
        d["LeerlingPassport.G78.Header.Part2"] = "BIJLAGE 1 · MIJN PASPOORT · DEEL 2";
        d["LeerlingPassport.G78.Header.Where"] = "BIJLAGE 2 · MIJN PASPOORT";
        d["LeerlingPassport.G78.Header.Usage"] = "MIJN PASPOORT · GEBRUIK";
        d["LeerlingPassport.G78.Page.Who"] = "Wie ben ik?";
        d["LeerlingPassport.G78.Page.Subjects"] = "Wat ik leuk vind en belangrijk vind";
        d["LeerlingPassport.G78.Subjects.Empty"] = "Nog geen vakscores ingevuld.";
        d["LeerlingPassport.G78.Col.Leuk"] = "Leuk";
        d["LeerlingPassport.G78.Col.Belangrijk"] = "Belangrijk";
        d["LeerlingPassport.G78.Col.OpSchool"] = "Op school";
        d["LeerlingPassport.G78.Col.VrijeTijd"] = "In je vrije tijd";
        d["LeerlingPassport.G78.Page.Where"] = "Waar kan ik naartoe?";
        d["LeerlingPassport.G78.Page.Usage"] = "Zo gebruik je dit";
        d["LeerlingPassport.G78.Mirror.Title"] = "Zo zie jij jezelf";
        d["LeerlingPassport.G78.Mirror.Source"] =
            "Deze tekst komt alleen uit jouw eigen antwoorden. Herken je jezelf erin?";
        d["LeerlingPassport.G78.Riasec.Title"] = "Waar ik energie van krijg";
        d["LeerlingPassport.G78.Riasec.Sub"] = "Hoe vaak je koos voor dit soort dingen (van de 10 keer)";
        d["LeerlingPassport.G78.Riasec.R"] = "Maken & bouwen";
        d["LeerlingPassport.G78.Riasec.I"] = "Uitzoeken";
        d["LeerlingPassport.G78.Riasec.A"] = "Creatief zijn";
        d["LeerlingPassport.G78.Riasec.S"] = "Helpen";
        d["LeerlingPassport.G78.Riasec.E"] = "Leiden";
        d["LeerlingPassport.G78.Riasec.C"] = "Ordenen";
        d["LeerlingPassport.G78.Riasec.R.Desc"] = "Je vindt het fijn om iets met je handen te maken of te repareren.";
        d["LeerlingPassport.G78.Riasec.I.Desc"] = "Je wilt graag weten hoe iets werkt en zoekt dingen uit.";
        d["LeerlingPassport.G78.Riasec.A.Desc"] = "Soms bedenk of maak je graag iets nieuws.";
        d["LeerlingPassport.G78.Riasec.S.Desc"] = "Je helpt graag anderen en bent er voor ze.";
        d["LeerlingPassport.G78.Riasec.E.Desc"] = "Soms neem je graag de leiding.";
        d["LeerlingPassport.G78.Riasec.C.Desc"] = "Soms vind je het fijn als alles netjes op een rij staat.";
        d["LeerlingPassport.G78.Riasec.Pending"] = "Nog niet bekend. Rond eerst de vragen over wat je energie geeft af.";
        d["LeerlingPassport.G78.Culture.Title"] = "Waar ik me thuis voel";
        d["LeerlingPassport.G78.Strengths.Title"] = "Dit kan ik al goed";
        d["LeerlingPassport.G78.Strengths.Sub"] = "Jouw sterke punten uit de test";
        d["LeerlingPassport.G78.Strengths.Question"] = "Wanneer heb je dit laatst laten zien?";
        d["LeerlingPassport.G78.Growth.Title"] = "Hier kun je nog in groeien";
        d["LeerlingPassport.G78.Growth.Footnote"] = "Dit kun je later nog ontdekken.";
        d["LeerlingPassport.G78.Subjects.BlockTitle"] = "Mijn vakken";
        d["LeerlingPassport.G78.Subjects.Sub"] = "Zo heb jij je vakken zelf ingevuld";
        d["LeerlingPassport.G78.Subjects.Question"] =
            "Wat maakt jouw sterke vakken zo fijn? Welk groei-vak wil je verder ontdekken?";
        d["LeerlingPassport.G78.Values.Title"] = "Wat ik belangrijk vind";
        d["LeerlingPassport.G78.Values.Sub"] = "Jouw top 5";
        d["LeerlingPassport.G78.Values.Question"] = "Waar zie je dit terug in wat je graag doet?";
        d["LeerlingPassport.G78.Likes.Title"] = "Zo zie ik mezelf";
        d["LeerlingPassport.G78.Likes.Question"] = "Zouden je vrienden dit ook zo zeggen?";
        d["LeerlingPassport.G78.Likes.Empty"] = "Nog geen chips gekozen op het eiland.";
        d["LeerlingPassport.G78.Talk.Heading"] = "Om over te praten";
        d["LeerlingPassport.G78.Talk.Empty"] = "Kies samen een vraag om over te praten.";
        d["LeerlingPassport.G78.Where.Intro"] =
            "Dit zijn ideeën om eens te bekijken, gebaseerd op wat jij leuk vindt en goed kunt. Jij kiest zelf.";
        d["LeerlingPassport.G78.Beroep.Title"] = "10 soorten werk om te ontdekken";
        d["LeerlingPassport.G78.School.Title"] = "Schoolrichtingen om eens te bekijken";
        d["LeerlingPassport.G78.School.Sub"] = "Geen advies, wel een idee om over te praten";
        d["LeerlingPassport.G78.Jobs.Title"] = "5 banen die bij jou passen";
        d["LeerlingPassport.G78.Jobs.TitleFew"] = "Banen die bij jou passen";
        d["LeerlingPassport.G78.Jobs.FewSub"] = "Dit zijn de banen die het best bij jou passen.";
        d["LeerlingPassport.G78.Jobs.NoneYet"] =
            "Nog geen beroepen die goed aansluiten. Vul je vakken-test af; dan worden de suggesties scherper.";
        d["LeerlingPassport.G78.Jobs.MatchSuggest"] = "Dit past bij wat jij leuk vindt. Een idee om eens te bekijken.";
        d["LeerlingPassport.G78.Jobs.StaffMatchPercent"] = "Ongeveer {0}% past bij jou";
        d["LeerlingPassport.G78.Dream.Heading"] = "Mijn droombaan";
        d["LeerlingPassport.G78.Dream.Sub"] = "Zo zou je route eruit kunnen zien. Er zijn altijd meerdere wegen.";
        d["LeerlingPassport.G78.Dream.Question"] = "Wat lijkt je het leukst aan dit werk? Ken je iemand die dit doet?";
        d["LeerlingPassport.G78.Samen.Heading"] = "Om samen te doen";
        d["LeerlingPassport.G78.Route.Now"] = "nu";
        d["LeerlingPassport.G78.Route.Goal"] = "doel";
        d["LeerlingPassport.G78.Usage.Notice"] =
            "Wat dit wel en niet is. Dit document laat zien wat jij zelf hebt ingevuld. Het is een start voor een gesprek. Het is geen test met een uitslag, geen oordeel en geen schooladvies.";
        d["LeerlingPassport.G78.Usage.Parents.Tag"] = "VOOR OUDERS EN VERZORGERS";
        d["LeerlingPassport.G78.Usage.Parents.Heading"] = "Een goed gesprek in 3 stappen";
        d["LeerlingPassport.G78.Usage.Teachers.Tag"] = "VOOR DE LEERKRACHT";
        d["LeerlingPassport.G78.Usage.Teachers.Heading"] = "Inzetten in de klas";
        d["LeerlingPassport.G78.Write.Student"] = "Dit wil ik zelf zeggen";
        d["LeerlingPassport.G78.Write.Student.Sub"] = "Voor de leerling: dit klopt wel, dit klopt niet, of dit wil ik nog kwijt";
        d["LeerlingPassport.G78.Write.Parent"] = "Dit herken ik in jou";
        d["LeerlingPassport.G78.Write.Parent.Sub"] = "Voor de ouder of verzorger";
        d["LeerlingPassport.G78.Write.Together"] = "Onze afspraken";
        d["LeerlingPassport.G78.Write.Together.Sub"] =
            "Wat gaan we doen of ontdekken? (bijvoorbeeld een open dag, een gesprek of een meeloopdag)";
        d["LeerlingPassport.G78.Footer.Label.Cover"] = "Voorblad";
        d["LeerlingPassport.G78.Footer.Label.Part1"] = "Bijlage 1 · deel 1";
        d["LeerlingPassport.G78.Footer.Label.Part2"] = "Bijlage 1 · deel 2";
        d["LeerlingPassport.G78.Footer.Label.Where"] = "Bijlage 2";
        d["LeerlingPassport.G78.Footer.Label.Usage"] = "Gebruik";
        d["LeerlingPassport.G78.Culture.Empty"] = "Nog geen werkomgeving-antwoorden.";
        d["LeerlingPassport.G78.Talk.Title"] = "Vragen om over te praten";
        d["LeerlingPassport.G78.School.Disclaimer"] =
            "Het schooladvies van je leerkracht blijft leidend.";
        d["LeerlingPassport.G78.Samen.Title"] = "Opdracht voor thuis of in de klas";
        d["LeerlingPassport.G78.Usage.Lead"] =
            "Gebruik dit paspoort om te praten over wat je leuk vindt en wat je kunt. Er zijn geen foute antwoorden.";
        d["LeerlingPassport.G78.Usage.Parents"] = "Tips voor thuis";
        d["LeerlingPassport.G78.Usage.Parent.1"] = "Lees het samen. Laat je kind vertellen wat het herkent en wat niet.";
        d["LeerlingPassport.G78.Usage.Parent.2"] = "Kies één ding om samen te ontdekken, bijvoorbeeld een filmpje over een beroep.";
        d["LeerlingPassport.G78.Usage.Teachers"] = "Tips voor de leraar";
        d["LeerlingPassport.G78.Usage.Teacher.1"] = "Gebruik het als voorbereiding op het adviesgesprek in groep 8.";
        d["LeerlingPassport.G78.Usage.Teacher.2"] = "Begin het gesprek bij de spiegel: herken je dit?";
        d["LeerlingPassport.G78.Sign.Title"] = "Handtekeningen (optioneel)";
        d["LeerlingPassport.G78.Sign.Student"] = "Leerling";
        d["LeerlingPassport.G78.Sign.Parent"] = "Ouder/verzorger";
        d["LeerlingPassport.G78.Sign.Teacher"] = "Leerkracht";
        d["LeerlingPassport.G78.Footer.Page"] = "pagina";
        d["LeerlingPassport.G78.Footer.PageOf"] = "van";

        d["LeerlingPassport.Strength.Samenwerken.Sub"] = "ik luister en denk mee";
        d["LeerlingPassport.Strength.Zorgvuldig.Sub"] = "ik doe dingen netjes";
        d["LeerlingPassport.Strength.Helpen.Sub"] = "ik zie het als iemand vastzit";
        d["LeerlingPassport.Strength.Onderzoek.Sub"] = "ik wil weten hoe het zit";
        d["LeerlingPassport.Strength.Praktisch.Sub"] = "ik pak dingen graag zelf aan";
        d["LeerlingPassport.Strength.Resultaat.Sub"] = "ik werk doelgericht";
        d["LeerlingPassport.Strength.Stress.Sub"] = "ik blijf kalm als het druk is";
        d["LeerlingPassport.Strength.Innovatie.Sub"] = "ik bedenk graag nieuwe dingen";
        d["LeerlingPassport.Strength.Extraversie.Sub"] = "ik praat graag met anderen";
        d["LeerlingPassport.Strength.Verbinding.Sub"] = "ik werk het liefst samen";
        d["LeerlingPassport.Strength.Doelen.Sub"] = "ik houd van een duidelijk doel";
        d["LeerlingPassport.Strength.Impact.Sub"] = "ik wil iets betekenen voor anderen";
        d["LeerlingPassport.Strength.Betrouwbaar.Sub"] = "afspraken kan je op me rekenen";

        d["LeerlingPassport.Card.Domain.R"] = "Buiten & techniek";
        d["LeerlingPassport.Card.Domain.I"] = "Onderzoek";
        d["LeerlingPassport.Card.Domain.A"] = "Creatief";
        d["LeerlingPassport.Card.Domain.S"] = "Zorg & dieren";
        d["LeerlingPassport.Card.Domain.E"] = "Ondernemen";
        d["LeerlingPassport.Card.Domain.C"] = "Precies & netjes";
        d["LeerlingPassport.Card.Blurb.Generic.G78"] = "Een beroep om over na te denken. Geen vacature, wel een idee om verder te ontdekken.";
        d["LeerlingPassport.Card.Blurb.Generic.Vo"] = "Past bij jouw interesses. Om verder te verkennen, geen vacature.";

        d["LeerlingPassport.Card.dierenverzorger.Blurb"] =
            "Je zorgt elke dag voor dieren: eten geven, verzorgen en kijken of ze gezond zijn.";
        d["LeerlingPassport.Card.dierenarts.Blurb"] =
            "Je helpt dieren beter te worden. Je onderzoekt wat er mis is en werkt met mensen die zorgen.";
        d["LeerlingPassport.Card.bioloog.Blurb"] =
            "Je onderzoekt hoe planten en dieren leven, buiten in de natuur of in een lab.";
        d["LeerlingPassport.Card.fysiotherapeut.Blurb"] =
            "Je helpt mensen die pijn hebben of moeite met bewegen. Je oefent samen zodat het lichaam sterker wordt.";
        d["LeerlingPassport.Card.personal-trainer.Blurb"] =
            "Je helpt mensen fit te worden in een sportschool. Je bedenkt oefeningen en moedigt ze aan.";
        d["LeerlingPassport.Card.profsporter.Blurb"] =
            "Je traint heel hard om op topniveau te sporten. Je speelt wedstrijden voor een club of team.";
        d["LeerlingPassport.Card.hovenier.Blurb"] =
            "Je ontwerpt en maakt tuinen en parken. Je bent bijna de hele dag buiten.";
        d["LeerlingPassport.Card.fotograaf.Blurb"] =
            "Je maakt foto's van mensen, plekken of dieren. Je kiest goed licht en stelt je camera in.";

        d["LeerlingPassport.Discover.dierenarts.1"] = "Hoe ziet een dag bij de dierenarts eruit?";
        d["LeerlingPassport.Discover.dierenarts.2"] = "Welke vakken horen bij biologie op de middelbare school?";
        d["LeerlingPassport.Discover.dierenarts.3"] = "Ben ik ook goed in iets maken met mijn handen?";
        d["LeerlingPassport.Tip.dierenarts.1"] =
            "Ga samen naar een kinderboerderij of dierenasiel en vraag wat de verzorgers doen.";
        d["LeerlingPassport.Tip.dierenarts.2"] = "Vraag wat het leukst was. Er is geen goed of fout antwoord.";

        d["LeerlingPassport.Discover.Letter.R.1"] = "Waarmee zou jij graag met je handen werken?";
        d["LeerlingPassport.Discover.Letter.R.2"] = "Welke technische uitdaging lijkt jou interessant?";
        d["LeerlingPassport.Discover.Letter.R.3"] = "Welk beroep doe je het liefst buiten of met gereedschap?";
        d["LeerlingPassport.Discover.Letter.I.1"] = "Welk vraagstuk zou jij willen uitzoeken?";
        d["LeerlingPassport.Discover.Letter.I.2"] = "Welke proef of onderzoeksopdracht vond je leuk?";
        d["LeerlingPassport.Discover.Letter.I.3"] = "Welk vak geeft je het meeste 'weten hoe het zit'?";
        d["LeerlingPassport.Discover.Letter.A.1"] = "Welk vak vind je het leukst om iets te maken of te bedenken?";
        d["LeerlingPassport.Discover.Letter.A.2"] = "Waar zou jij graag iets moois of nieuws maken?";
        d["LeerlingPassport.Discover.Letter.A.3"] = "Welk beroep past bij tekenen, spelen of optreden?";
        d["LeerlingPassport.Discover.Letter.S.1"] = "Bij welk beroep help je anderen het meest?";
        d["LeerlingPassport.Discover.Letter.S.2"] = "Wanneer voel jij je het meest nuttig?";
        d["LeerlingPassport.Discover.Letter.S.3"] = "Welke stage of uitje past bij zorg of dieren?";
        d["LeerlingPassport.Discover.Letter.E.1"] = "Wat zou jij willen organiseren op school of thuis?";
        d["LeerlingPassport.Discover.Letter.E.2"] = "Bij welk beroep mag jij leiding geven of beslissen?";
        d["LeerlingPassport.Discover.Letter.E.3"] = "Welke stage laat je zien hoe ondernemen werkt?";
        d["LeerlingPassport.Discover.Letter.C.1"] = "Welke taken doe je het liefst netjes en op volgorde?";
        d["LeerlingPassport.Discover.Letter.C.2"] = "Welk beroep past bij precies werken met cijfers of regels?";
        d["LeerlingPassport.Discover.Letter.C.3"] = "Waar help jij anderen door goed plannen?";
        d["LeerlingPassport.Tip.Letter.R.1"] =
            "Kijk samen naar iets dat je met je handen hebt gemaakt of gerepareerd. Wat vond je het leukst?";
        d["LeerlingPassport.Tip.Letter.I.1"] =
            "Kies een onderwerp waar jij nieuwsgierig naar bent en zoek samen één feit op. Geen toets, wel ontdekken.";
        d["LeerlingPassport.Tip.Letter.A.1"] =
            "Teken of maak iets kleins thuis en vertel waarom je dit koos. Het hoeft niet perfect.";
        d["LeerlingPassport.Tip.Letter.S.1"] = "Praat thuis over momenten waarop je iemand hielp. Wat deed je precies?";
        d["LeerlingPassport.Tip.Letter.E.1"] =
            "Bedenk samen een mini-plan: wat zou jij organiseren op school of thuis? Wie helpt mee?";
        d["LeerlingPassport.Tip.Letter.C.1"] =
            "Sorteer iets dat rommelig is (boeken, spullen) en vertel wat je fijn vindt aan netjes werken.";
        d["LeerlingPassport.Tip.Generic.2"] = "Er is geen goed of fout antwoord; het gaat om ontdekken.";

        d["LeerlingPassport.Vo.Archetype.Default"] = "Nieuwsgierige ontdekker. Leert door te proberen";
        d["LeerlingPassport.Vo.Archetype.SI"] = "Zorgzame onderzoeker. Wil weten hoe het zit en helpt graag";
        d["LeerlingPassport.Vo.Section.Interests"] = "Mijn interesses";
        d["LeerlingPassport.Vo.Likes"] = "Dit vind ik leuk";
        d["LeerlingPassport.Vo.Dislikes"] = "Liever niet";
        d["LeerlingPassport.Vo.DnaTitle"] = "Mijn DNA in 4 lagen";
        d["LeerlingPassport.Vo.Strengths"] = "Sterke punten";
        d["LeerlingPassport.Vo.Sectors"] = "Sectoren die bij mij passen";
        d["LeerlingPassport.Vo.SideJobs"] = "Bijbanen en stages die bij mij passen";
        d["LeerlingPassport.Vo.SideJobs.Sub"] = "types werk · geen vacatures";
        d["LeerlingPassport.Vo.Dream"] = "Droombaan en studierichting";
        d["LeerlingPassport.Vo.Learn"] = "Wat ik wil leren";
        d["LeerlingPassport.Vo.OwnWords"] = "In mijn eigen woorden";
        d["LeerlingPassport.Vo.OwnWords.Note"] = "Geschreven door de leerling · niet aangepast door Lobsy";
        d["LeerlingPassport.Vo.Derived"] = "AFGELEID";
        d["LeerlingPassport.Vo.NamePrompt"] = "Naam op je paspoort (optioneel, alleen op de PDF)";

        d["LeerlingPassport.Vo.Form.Title"] = "Extra voor je DNA-paspoort";
        d["LeerlingPassport.Vo.Form.Lead"] = "Optioneel · staat op je PDF als je het invult";
        d["LeerlingPassport.Vo.Form.Subjects"] = "Leukste vakken";
        d["LeerlingPassport.Vo.Form.Profile"] = "Profiel";
        d["LeerlingPassport.Vo.Form.SideJob"] = "Wanneer kun je een bijbaan?";
        d["LeerlingPassport.Vo.Form.Travel"] = "Hoe kom je naar werk of stage?";
        d["LeerlingPassport.Vo.Form.Learn"] = "Wat wil je leren?";
        d["LeerlingPassport.Vo.Form.OwnWords"] = "In mijn eigen woorden";
        d["LeerlingPassport.Vo.Form.Save"] = "Opslaan en verder";
        d["LeerlingPassport.Vo.Form.Skip"] = "Overslaan";
        d["LeerlingPassport.Vo.Travel.Fiets"] = "Fiets";
        d["LeerlingPassport.Vo.Travel.Ov"] = "Openbaar vervoer";
        d["LeerlingPassport.Vo.Travel.FietsOv"] = "Fiets + OV";

        d["LeerlingPassport.Vo.SideJob.kinderboerderij.Title"] = "Hulp op een kinderboerderij";
        d["LeerlingPassport.Vo.SideJob.kinderboerderij.Sub"] = "dieren & buiten";
        d["LeerlingPassport.Vo.SideJob.kinderboerderij.Why"] = "Past bij zorgzaam zijn en dieren. Rustig meelopen en vragen stellen.";
        d["LeerlingPassport.Vo.SideJob.dierenkliniek-snuffel.Title"] = "Snuffelstage dierenkliniek";
        d["LeerlingPassport.Vo.SideJob.dierenkliniek-snuffel.Sub"] = "kort kijken · geen vacature";
        d["LeerlingPassport.Vo.SideJob.dierenkliniek-snuffel.Why"] = "Om te ontdekken hoe een dierenarts werkt. Vaak vanaf 15 jaar met begeleiding.";
        d["LeerlingPassport.Vo.SideJob.drogisterij-vakken.Title"] = "Vakkenvuller drogisterij";
        d["LeerlingPassport.Vo.SideJob.drogisterij-vakken.Sub"] = "netjes & zorgvuldig";
        d["LeerlingPassport.Vo.SideJob.drogisterij-vakken.Why"] = "Leuk als je van ordenen houdt; let op tijden (tot 19:00 als je 15 bent).";
        d["LeerlingPassport.Vo.SideJob.bibliotheek.Title"] = "Hulp in de bibliotheek";
        d["LeerlingPassport.Vo.SideJob.bibliotheek.Sub"] = "rustig & netjes";
        d["LeerlingPassport.Vo.SideJob.bibliotheek.Why"] = "Past bij lezen en puzzels. Boeken terugzetten en lezers helpen.";
        d["LeerlingPassport.Vo.SideJob.sportclub.Title"] = "Assistent bij een sportclub";
        d["LeerlingPassport.Vo.SideJob.sportclub.Sub"] = "team & buiten";
        d["LeerlingPassport.Vo.SideJob.sportclub.Why"] = "Leuk als je van sport houdt. Meehelpen met training of wedstrijddag.";
        d["LeerlingPassport.Vo.SideJob.techniek-werkplaats.Title"] = "Snuffelen in een werkplaats";
        d["LeerlingPassport.Vo.SideJob.techniek-werkplaats.Sub"] = "techniek · kort kijken";
        d["LeerlingPassport.Vo.SideJob.techniek-werkplaats.Why"] = "Om te zien hoe monteurs of makers werken. Vaak met begeleiding.";
        d["LeerlingPassport.Vo.SideJob.horeca-help.Title"] = "Hulp in de horeca";
        d["LeerlingPassport.Vo.SideJob.horeca-help.Sub"] = "avond · vanaf 16 jaar (13–15: niet 's avonds)";
        d["LeerlingPassport.Vo.SideJob.horeca-help.Why"] = "Past bij koken en contact. Vaak in de avond, let op schooltijden.";
        d["LeerlingPassport.Vo.SideJob.zorg-thuis.Title"] = "Hulp bij thuiszorg (indirect)";
        d["LeerlingPassport.Vo.SideJob.zorg-thuis.Sub"] = "zorg · 16+";
        d["LeerlingPassport.Vo.SideJob.zorg-thuis.Why"] = "Alleen via erkende organisaties. Om te ontdekken of zorg bij je past.";
        d["LeerlingPassport.Vo.SideJob.Meta.Weekend"] = "zaterdag";
        d["LeerlingPassport.Vo.SideJob.Meta.Weekday"] = "wo-middag";
        d["LeerlingPassport.Vo.SideJob.Meta.FromAge"] = "vanaf {0} jaar";
        d["LeerlingPassport.Vo.SideJob.Meta.WhyPrefix"] = "Waarom:";

        d["LeerlingPassport.Vo.Info.ExamAfterHbo"] = "examen in {0} · daarna hbo";
        d["LeerlingPassport.Vo.Info.SubjectsAlso"] = "ook {0}";
        d["LeerlingPassport.Vo.Info.SideJobHours"] = "max. 8 uur per week · overdag";
        d["LeerlingPassport.Vo.Info.TravelMax"] = "max. 20 min vanaf huis";
        d["LeerlingPassport.Vo.Learn.Placeholder"] = "Schrijf hier wat je wilt leren (optioneel).";
        d["LeerlingPassport.Vo.OwnWords.Placeholder"] = "Een korte zin in je eigen woorden (optioneel).";

        d["LeerlingPassport.Vo.Sector.dieren-natuur.Title"] = "Dieren & natuur";
        d["LeerlingPassport.Vo.Sector.dieren-natuur.B1"] = "Houdt van dieren en buiten zijn";
        d["LeerlingPassport.Vo.Sector.dieren-natuur.B2"] = "Zorgzaam én nieuwsgierig";
        d["LeerlingPassport.Vo.Sector.dieren-natuur.B3"] = "Stages in dierentuin, boerderij of natuur";
        d["LeerlingPassport.Vo.Sector.zorg.Title"] = "Zorg & welzijn";
        d["LeerlingPassport.Vo.Sector.zorg.B1"] = "Helpt graag, blijft rustig";
        d["LeerlingPassport.Vo.Sector.zorg.B2"] = "Werkt fijn in een vast team";
        d["LeerlingPassport.Vo.Sector.zorg.B3"] = "Verpleging, begeleiding of welzijn verkennen";
        d["LeerlingPassport.Vo.Sector.lab.Title"] = "Onderzoek & lab";
        d["LeerlingPassport.Vo.Sector.lab.B1"] = "Wil weten hoe iets werkt";
        d["LeerlingPassport.Vo.Sector.lab.B2"] = "Precies en zorgvuldig";
        d["LeerlingPassport.Vo.Sector.lab.B3"] = "Biologie, lab of data verkennen";
        d["LeerlingPassport.Vo.Sector.techniek.Title"] = "Techniek & buiten";
        d["LeerlingPassport.Vo.Sector.techniek.B1"] = "Houdt van praktisch aanpakken";
        d["LeerlingPassport.Vo.Sector.techniek.B2"] = "Buiten of in een werkplaats";
        d["LeerlingPassport.Vo.Sector.techniek.B3"] = "Monteur, bouw of duurzaamheid";
        d["LeerlingPassport.Vo.Sector.creatief.Title"] = "Creatief & media";
        d["LeerlingPassport.Vo.Sector.creatief.B1"] = "Tekent, maakt of bedenkt graag";
        d["LeerlingPassport.Vo.Sector.creatief.B2"] = "Visueel of met verhaal";
        d["LeerlingPassport.Vo.Sector.creatief.B3"] = "Design, media of vormgeving";
        d["LeerlingPassport.Vo.Sector.handel.Title"] = "Handel & organisatie";
        d["LeerlingPassport.Vo.Sector.handel.B1"] = "Houdt van plannen en regelen";
        d["LeerlingPassport.Vo.Sector.handel.B2"] = "Praat graag met mensen";
        d["LeerlingPassport.Vo.Sector.handel.B3"] = "Retail, events of ondernemen";
        d["LeerlingPassport.Vo.Sector.admin.Title"] = "Administratie & zorgvuldig werk";
        d["LeerlingPassport.Vo.Sector.admin.B1"] = "Netjes en gestructureerd";
        d["LeerlingPassport.Vo.Sector.admin.B2"] = "Houdt van duidelijke afspraken";
        d["LeerlingPassport.Vo.Sector.admin.B3"] = "Kantoor, finance of ordening";

        d["LeerlingPassport.Card.Fit.Curious"] = "nieuwsgierig";

        return d;
    }
}
