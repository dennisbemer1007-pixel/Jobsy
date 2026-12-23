using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>Fixed Dutch B1 phrases per scored dimension. Choosing between them is always done on the pupil's answers.</summary>
internal static class PupilG78PortraitPhrases
{
    internal const string ManyDirections =
        "Je antwoorden gingen hier meerdere kanten op — en dat is helemaal mooi! Het betekent dat je flexibel bent en op verschillende plekken uit de voeten kunt. Je hebt nog alle ruimte om te ontdekken welke plek het best bij jou past.";

    internal const string ManyInterests =
        "Je vindt veel verschillende dingen ongeveer even leuk — dat betekent dat je nog breed aan het ontdekken bent.";

    internal const string ManyValues =
        "Je vindt meerdere dingen ongeveer even belangrijk. Dat mag: je hoeft nog niet te kiezen.";

    internal const string ManyStrengths =
        "Je antwoorden liggen hier dicht bij elkaar. Er springt nog niet één ding uit, en dat mag: je bent nog volop aan het ontdekken waar jij goed in bent.";

    internal const string QuietTeamPlayer =
        "Je hoeft niet de drukste in de groep te zijn om geweldig samen te werken — juist doordat je rustig luistert, werk je fijn met anderen samen.";

    internal const string AlmostThere =
        "Dit laat je al regelmatig zien. Met een beetje oefenen word je hier nóg sterker in.";

    internal static readonly string[] PlaceTagsOpen = ["Flexibel", "Open blik", "Veel mogelijkheden"];
    internal static readonly string[] TagsOpen = ["Open blik", "Nog aan het ontdekken"];

    internal sealed record Competency(
        string Opening,
        string Lower,
        string LeadNoun,
        string CoachWord,
        string Tag,
        string JobTrait);

    internal static Competency ForCompetency(string category) => category switch
    {
        CompetencyTestCatalog.Samenwerken => new(
            "Jij bent iemand op wie een groepje kan **bouwen**.",
            "samenwerken", "Een fijne samenwerker", "fijn samenwerken", "Samenwerker", "fijn met anderen samenwerkt"),
        CompetencyTestCatalog.Resultaatgerichtheid => new(
            "Jij houdt goed **overzicht**, ook als er veel tegelijk moet gebeuren.",
            "plannen en organiseren", "Een slimme planner", "slim plannen", "Goede planner", "je werk goed voorbereidt"),
        CompetencyTestCatalog.Stressbestendigheid => new(
            "Jij laat je **niet snel uit het veld slaan** als iets niet in één keer lukt.",
            "doorzetten", "Een echte doorzetter", "volhouden", "Doorzetter", "niet snel opgeeft"),
        CompetencyTestCatalog.Innovatie => new(
            "Jouw hoofd zit vol **verrassende invallen**.",
            "creatief denken", "Een creatieve denker", "nieuwe ideeën bedenken", "Creatieve denker", "graag nieuwe ideeën bedenkt"),
        CompetencyTestCatalog.Extraversie => new(
            "Jij weet meestal goed **onder woorden te brengen** wat je bedoelt.",
            "communiceren", "Een vlotte prater", "makkelijk praten met anderen", "Vlotte prater", "makkelijk met anderen praat"),
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown competency."),
    };

    internal sealed record Interest(
        char Letter,
        string Title,
        string Text,
        string Verb,
        string LeadPart,
        string CoachWord,
        string Tag);

    internal static Interest ForInterest(string category) => category switch
    {
        CareerTestCatalog.Realistic => new('R', "Maken en repareren",
            "Je bent graag met je handen bezig. Je ziet graag dat iets echt af is of het weer doet.",
            "dingen maken en repareren", "die graag met de handen werkt", "dingen zelf maken", "Handige maker"),
        CareerTestCatalog.Investigative => new('I', "Uitzoeken en ontdekken",
            "Je wilt weten hoe iets zit. Je kijkt, vraagt en probeert tot je het snapt.",
            "uitzoeken hoe iets werkt", "die wil weten hoe dingen werken", "alles uitzoeken", "Nieuwsgierig"),
        CareerTestCatalog.Artistic => new('A', "Bedenken en ontwerpen",
            "Je verzint graag zelf iets. Dat kan een tekening zijn, een verhaal, een dansje of een filmpje.",
            "zelf iets moois bedenken", "met een hoofd vol eigen ideeën", "iets moois maken", "Creatieve maker"),
        CareerTestCatalog.Social => new('S', "Helpen en uitleggen",
            "Je bent graag met anderen bezig. Je legt iets uit, helpt mee of let op of het goed gaat.",
            "anderen helpen en iets uitleggen", "met oog voor anderen", "anderen helpen", "Behulpzaam"),
        CareerTestCatalog.Enterprising => new('E', "Regelen en het voortouw nemen",
            "Je neemt graag het voortouw. Je bedenkt een plan en krijgt anderen mee.",
            "iets regelen en het voortouw nemen", "die graag het voortouw neemt", "het voortouw nemen", "Regelaar"),
        CareerTestCatalog.Conventional => new('C', "Ordenen en bijhouden",
            "Je houdt van overzicht. Je zorgt graag dat alles klopt en op de goede plek staat.",
            "zorgen dat alles klopt", "die graag alles op orde heeft", "zorgen dat alles klopt", "Houdt van overzicht"),
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown interest."),
    };

    internal sealed record Value(string Title, string Clause, string Tag);

    internal static Value ForValue(string category) => category switch
    {
        SchwartzValuesCatalog.Autonomy => new("Zelf kiezen", "dat je zelf mag kiezen hoe je iets doet", "Eigen keuzes"),
        SchwartzValuesCatalog.Connection => new("Samen met anderen", "dat je samen bent met mensen bij wie je je fijn voelt", "Samen met vrienden"),
        SchwartzValuesCatalog.Achievement => new("Ergens goed in worden", "dat je ergens goed in wordt", "Trots op je werk"),
        SchwartzValuesCatalog.Stability => new("Weten waar je aan toe bent", "dat je weet waar je aan toe bent", "Duidelijk plan"),
        SchwartzValuesCatalog.Impact => new("Iets goeds doen", "dat je iets goeds doet voor een ander of voor de natuur", "Iets goeds doen"),
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown value."),
    };

    /// <summary>g78-3 answers that deserve their own keyword instead of the general one of the dimension.</summary>
    internal static readonly IReadOnlyDictionary<string, string> TagByAnswer = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["9203B"] = "Overlegt eerst",
        ["9061A"] = "Zoekt een oplossing",
        ["9006A"] = "Helpt een ander",
        ["9202B"] = "Speelt samen",
        ["9201B"] = "Overlegt graag",
        ["9011A"] = "Goede luisteraar",
        ["9007A"] = "Maakt een plan",
        ["9206B"] = "Oefent goed",
        ["9062A"] = "Maakt dingen af",
        ["9205B"] = "Zorgvuldig",
        ["9207B"] = "Kiest wat belangrijk is",
        ["9204A"] = "Begint op tijd",
        ["9063A"] = "Houdt het hoofd koel",
        ["9208B"] = "Blijft rustig",
        ["9013A"] = "Probeert opnieuw",
        ["9003A"] = "Gaat rustig verder",
        ["9210B"] = "Beweegt mee",
        ["9209B"] = "Kijkt vooruit",
        ["9064A"] = "Zoekt een andere weg",
        ["9004A"] = "Bedenkt nieuwe manieren",
        ["9211B"] = "Eigen ideeën",
        ["9009A"] = "Probeert iets nieuws",
        ["9213B"] = "Zoekt een andere manier",
        ["9212B"] = "Verrassende ideeën",
        ["9010A"] = "Houdt van drukte",
        ["9216B"] = "Stapt op anderen af",
        ["9005A"] = "Praat snel mee",
        ["9214A"] = "Durft te vertellen",
        ["9217B"] = "Gezellige prater",
        ["9215B"] = "Vertelt graag",
        ["9222B"] = "Taakverdeler",
        ["9236B"] = "Aanvoerder",
        ["9234B"] = "Leider",
        ["9227B"] = "Dierenonderzoeker",
        ["9222A"] = "Dierenvriend",
        ["9225B"] = "Handige maker",
        ["9227A"] = "Verhalenmaker",
        ["9229B"] = "Techneut",
    };

    /// <summary>Hobby chip as the end of "omdat je …".</summary>
    internal static readonly IReadOnlyDictionary<string, string> HobbyClause = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["sport"] = "van sport houdt",
        ["buiten"] = "graag buiten bent",
        ["dieren"] = "van dieren houdt",
        ["gamen"] = "graag gamet",
        ["tekenen"] = "graag tekent",
        ["muziek"] = "van muziek houdt",
        ["koken"] = "graag kookt of bakt",
        ["fietsen-repareren"] = "graag fietsen repareert",
        ["bouwen"] = "graag bouwt en knutselt",
        ["techniek"] = "van techniek houdt",
        ["lezen"] = "graag leest",
        ["dansen"] = "graag danst",
        ["theater"] = "van theater houdt",
        ["filmpjes"] = "graag filmpjes maakt",
        ["mode"] = "van mode houdt",
        ["kleine-kinderen"] = "graag met kleine kinderen bezig bent",
        ["natuur"] = "van de natuur houdt",
        ["autos"] = "van auto's en motoren houdt",
        ["computers"] = "graag met computers bezig bent",
        ["puzzels"] = "van puzzels houdt",
        ["rekenen"] = "graag rekent",
        ["talen"] = "van talen houdt",
        ["reizen"] = "van reizen houdt",
        ["programmeren"] = "graag programmeert",
    };
}
