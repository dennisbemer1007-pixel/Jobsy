namespace Jobsy.Core.Scholen;

/// <summary>One competency block. <see cref="GrowthOpening"/> is the first sentence of the growth text: the only part that says something about the pupil.</summary>
public sealed record PupilG78V4CompetencyText(
    string Code,
    string Title,
    string WhatIsIt,
    string Strength,
    string GrowthOpening,
    string GrowthRest,
    string PracticeTip);

/// <summary>
/// B1 competency texts for g78-4, copied literally from docs/g78-4/blauwdruk-g78-4.md (section 2.1)
/// by Jobsy.Tests/tools/generate_g78_v4_bank.py.
/// </summary>
public static class PupilG78V4CompetencyTexts
{
    public const string PracticeTipLead = "Oefentip voor deze week:";

    public static readonly IReadOnlyList<PupilG78V4CompetencyText> All =
    [
        new(
            PupilG78V4Dimensions.Samenwerken,
            "Samenwerken",
            "Samenwerken betekent dat je naar elkaar luistert, samen de taken verdeelt en elkaar helpt.",
            "In een groepje denk en doe jij vaak goed mee. Dat is fijn voor de hele groep, bijvoorbeeld als jullie samen een poster of presentatie maken.",
            "Soms doe je bij een groepsopdracht het liefst je eigen stuk, en dat mag.",
            "Samen overleggen kan ook helpen: dan hoor je ideeën die je zelf nog niet had.",
            "Vraag bij een groepsopdracht of spelletje aan één ander kind: \"Wat is jouw idee?\" Bedenk daarna samen hoe jullie verdergaan."),
        new(
            PupilG78V4Dimensions.PlannenEnOrganiseren,
            "Plannen en organiseren",
            "Plannen en organiseren betekent dat je eerst bedenkt wat je gaat doen, je spullen op tijd klaarlegt en op de tijd let.",
            "Jij bereidt je werk vaak goed voor. Dat is handig bij een werkstuk of een toets: met een goede voorbereiding hoef je minder te haasten.",
            "Soms begin je liever meteen aan een opdracht.",
            "Een klein beetje plannen kan helpen, want dan hoef je aan het eind minder te haasten.",
            "Schrijf voor één opdracht eerst drie korte stapjes op een briefje. Streep ze daarna één voor één af."),
        new(
            PupilG78V4Dimensions.Communiceren,
            "Communiceren",
            "Communiceren betekent dat je duidelijk vertelt wat je denkt of voelt, een vraag stelt als je iets niet snapt en een misverstand rustig uitpraat.",
            "Met praten en uitleggen kom jij vaak verder. Dat is handig in de klas, en ook als jullie elkaar thuis of op het plein even niet begrijpen.",
            "Soms is het voor jou nog zoeken naar de juiste woorden.",
            "Dat is heel normaal, en door te oefenen wordt het steeds makkelijker.",
            "Stel één keer een vraag, in de klas of thuis, als je iets nog niet helemaal snapt."),
        new(
            PupilG78V4Dimensions.Doorzetten,
            "Doorzetten",
            "Doorzetten betekent dat je blijft proberen als iets moeilijk is, een saaie taak toch afmaakt en leert van een fout.",
            "Ook als iets even tegenzit, ga jij vaak door. Dat helpt bij een lastige som, en ook bij een klusje dat niet zo leuk is.",
            "Blijven proberen is best lastig als iets niet meteen lukt.",
            "Neem gerust even pauze en probeer het daarna nog een keer. Het voelt goed als het dan toch lukt.",
            "Kies één lastige opdracht of één lastig klusje. Probeer het nog vijf minuten op een andere manier. Ben je een stapje verder? Dan mag je trots zijn."),
        new(
            PupilG78V4Dimensions.ProblemenOplossen,
            "Problemen oplossen",
            "Problemen oplossen betekent dat je rustig uitzoekt wat er misgaat, een groot probleem in kleine stukjes knipt en een plan B bedenkt.",
            "Gaat er iets mis, dan zoek jij vaak naar een manier om verder te komen. Dat is handig bij een opdracht, een spel of iets dat het niet meer doet.",
            "Als er iets misgaat, is het heel gewoon om eerst te kijken wat een ander doet.",
            "Je kunt ook zelf met één klein stapje beginnen. Zo leer je steeds beter hoe je iets oplost.",
            "Loop je vast? Vraag jezelf eerst af: \"Wat is één klein ding dat ik nu zelf kan proberen?\" Daarna mag je altijd hulp vragen."),
        new(
            PupilG78V4Dimensions.CreatiefDenken,
            "Creatief denken",
            "Creatief denken betekent dat je meer dan één idee bedenkt, 'wat als'-vragen stelt en dingen op een nieuwe manier combineert.",
            "Jij komt vaak met nieuwe ideeën. Dat komt goed van pas als je iets mag bedenken, zoals een spel, een verhaal of een plan voor een klassenfeest.",
            "Als je iets bedenkt, houd je je soms aan de stappen die je al kent.",
            "Dat geeft houvast, en je kunt er ook eens iets nieuws bij proberen.",
            "Verander bij een opdracht, een tekening of een spelletje één ding op jouw eigen manier. Kijk maar wat er gebeurt."),
    ];

    public static PupilG78V4CompetencyText For(string code)
        => All.First(t => string.Equals(t.Code, code, StringComparison.Ordinal));
}
