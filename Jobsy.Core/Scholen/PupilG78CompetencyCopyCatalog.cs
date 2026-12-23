using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>One approved B1 explanation block for a competency.</summary>
/// <param name="Category">
/// Scored category from <see cref="CompetencyTestCatalog"/>. "Problemen oplossen" is only scored since g78-4, so it uses that code.
/// </param>
public sealed record PupilG78CompetencyCopy(
    string Key,
    string Category,
    string Label,
    string WhatIs,
    string Strength,
    string Growth,
    string WeeklyTip);

/// <summary>
/// Approved B1 competency copy (herontwerp-blauwdruk §2.1), shared by "Dit ben jij" and the passport PDF.
/// The wording is signed off: change the blueprint first, then this file.
/// </summary>
public static class PupilG78CompetencyCopyCatalog
{
    public const string WeeklyTipLabel = "Oefentip voor deze week";

    public static readonly IReadOnlyList<PupilG78CompetencyCopy> All =
    [
        new(
            "samenwerken",
            CompetencyTestCatalog.Samenwerken,
            "Samenwerken",
            "Samenwerken betekent dat je goed met anderen kunt overleggen, taken verdeelt en elkaar helpt om samen een mooi resultaat te halen.",
            "Jij bent iemand op wie een groepje kan bouwen. Je luistert naar ideeën van anderen en zorgt ervoor dat iedereen mee kan doen. Op school of bij een club merk je dat bijvoorbeeld als jij bij een groepsopdracht helpt om de taken eerlijk te verdelen en even bijspringt als een klasgenoot vastloopt.",
            "Jij werkt nu vaak liever op je eigen manier, en dat is ook een mooie eigenschap. Door af en toe samen te sparren merk je dat twee hoofden soms nog slimmere ideeën bedenken dan één.",
            "Vraag bij het volgende groepsproject of spelletje eerst aan één ander kind: \"Wat is jouw idee?\" en bouw daar samen op verder."),
        new(
            "plannen-organiseren",
            CompetencyTestCatalog.Resultaatgerichtheid,
            "Plannen en organiseren",
            "Plannen en organiseren betekent dat je vooruitkijkt, je spullen op orde houdt en je tijd slim indeelt zodat je werk op tijd af is.",
            "Jij houdt goed overzicht, ook als er veel tegelijk moet gebeuren. Doordat je vooraf bedenkt welke stappen je gaat zetten, kom je minder snel in tijdnood. Op school of thuis zie je dat terug als je spullen op tijd klaarliggen en je een werkstuk rustig in stukjes afmaakt.",
            "Jij duikt vaak liever meteen enthousiast in een opdracht dan dat je eerst een schema maakt. Een klein beetje voorbereiding helpt je om nog relaxter te werken zonder last-minute stress.",
            "Schrijf deze week voor één opdracht of huiswerktaak eerst drie korte stapjes op een briefje en streep ze één voor één af."),
        new(
            "communiceren",
            CompetencyTestCatalog.Extraversie,
            "Communiceren",
            "Communiceren betekent dat je duidelijk kunt vertellen wat je denkt of voelt, vragen durft te stellen en rustig kunt luisteren naar een ander.",
            "Jij weet meestal goed onder woorden te brengen wat je bedoelt, waardoor anderen jou snel begrijpen. Als iets onduidelijk is, durf je een vraag te stellen of het rustig uit te praten. Dat is superhandig bij een presentatie op school, maar ook als er op het plein of thuis eens een misverstand is.",
            "Soms heb je al een heel goed idee in je hoofd, maar is het nog even zoeken naar de juiste woorden om het hardop te zeggen. Dat is heel normaal en je wordt er steeds makkelijker in door het klein te oefenen.",
            "Stel deze week één keer een korte vraag in de klas of thuis als je iets nog niet helemaal snapt — je zult zien dat anderen daar vaak ook blij mee zijn."),
        new(
            "doorzetten",
            CompetencyTestCatalog.Stressbestendigheid,
            "Doorzetten",
            "Doorzetten betekent dat je niet meteen opgeeft als iets moeilijk of saai is, maar blijft proberen totdat je verder komt.",
            "Jij laat je niet snel uit het veld slaan als iets niet in één keer lukt. Als je een fout maakt, kijk je wat je ervan kunt leren en probeer je het gewoon opnieuw. Op school, bij sport of thuis merk je dat wanneer je een lastige som, nieuwe truc of klus toch netjes afmaakt.",
            "Als iets flink tegenzit, is het heel begrijpelijk dat je zin hebt om het even weg te leggen. Toch geeft het een geweldig gevoel als je na een korte pauze ontdekt dat het tóch lukt.",
            "Kies deze week één lastig klusje of moeilijke opdracht, spreek met jezelf af dat je het nog vijf minuten op een andere manier probeert, en vier het daarna even als je een stapje verder bent."),
        new(
            "problemen-oplossen",
            PupilG78V4Dimensions.ProblemenOplossen,
            "Problemen oplossen",
            "Problemen oplossen betekent dat je rustig uitzoekt wat er misgaat, een groot probleem in kleine stukjes hakt en een slim plan B bedenkt.",
            "Jij raakt niet snel in paniek als iets anders loopt dan gepland. Je kijkt stap voor stap waar het knoopje zit en verzint vlot een andere manier om verder te kunnen. Dat merk je op school of thuis als iets hapert bij een opdracht, spel of klus en jij met een handige oplossing komt.",
            "Wanneer er ineens iets misgaat, is het heel logisch om even te kijken hoe een ander het aanpakt. Door zelf eerst één klein stapje te bedenken, merk je hoe slim je eigen oplossingen eigenlijk al zijn.",
            "Loop je ergens tegenaan? Stel jezelf eerst de vraag: \"Wat is één klein ding dat ik nu zelf kan proberen?\" voordat je hulp vraagt."),
        new(
            "creatief-denken",
            CompetencyTestCatalog.Innovatie,
            "Creatief denken",
            "Creatief denken betekent dat je nieuwe, eigen ideeën verzint en dingen op een originele manier met elkaar kunt combineren.",
            "Jouw hoofd zit vol verrassende invallen. Waar anderen stoppen bij het eerste idee, denk jij al snel \"wat als we het eens heel anders doen?\". Op school of thuis komt dat prachtig uit bij het bedenken van verhalen, ontwerpen, spelregels of originele oplossingen.",
            "Jij houdt vaak van duidelijke voorbeelden waarvan je weet dat ze goed werken — en dat geeft rust en houvast. Af en toe een beetje buiten de lijntjes denken kan daar een leuke extra draai aan geven.",
            "Geef bij een opdracht, tekening of spelletje bewust één eigen twist aan een bestaand idee, gewoon om te zien wat er gebeurt."),
    ];

    /// <summary>g78-4 has its own codes for skills the older versions scored under a wider category.</summary>
    private static readonly Dictionary<string, string> G78V4Keys = new(StringComparer.OrdinalIgnoreCase)
    {
        [PupilG78V4Dimensions.PlannenEnOrganiseren] = "plannen-organiseren",
        [PupilG78V4Dimensions.Communiceren] = "communiceren",
        [PupilG78V4Dimensions.Doorzetten] = "doorzetten",
        [PupilG78V4Dimensions.CreatiefDenken] = "creatief-denken",
    };

    /// <summary>Copy for a scored competency category of any version; null for categories without an approved block.</summary>
    public static PupilG78CompetencyCopy? ForCategory(string? category)
        => string.IsNullOrWhiteSpace(category)
            ? null
            : All.FirstOrDefault(c => string.Equals(c.Category, category, StringComparison.OrdinalIgnoreCase))
              ?? (G78V4Keys.TryGetValue(category, out var key) ? All.First(c => c.Key == key) : null);
}
