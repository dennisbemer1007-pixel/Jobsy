namespace Jobsy.Core.Scholen;

/// <summary>
/// One thing the pupil really chose: agreed (4–5), liked (4–5), does often (4–5), or picked a side (1–2 left, 4–5 right).
/// <see cref="Clause"/> is a Dutch main clause starting with "je", so it fits after "Je …", "want je …" and "en je …".
/// </summary>
public sealed record PupilG78V4Fact(int ItemId, string Dimension, string Clause, int Strength);

/// <summary>Turns single answers into short je-sentences. Neutral or low answers never become a fact.</summary>
public static class PupilG78V4Evidence
{
    /// <summary>
    /// All facts of one dimension, strongest first. Except for interests, a fact must point the same way as the mean:
    /// "je bedenkt vaak eerst welke stappen" does not count when the pupil scores low on planning overall.
    /// </summary>
    public static IReadOnlyList<PupilG78V4Fact> FactsFor(PupilG78V4Profile profile, string dimension)
    {
        if (profile.Mean(dimension) is not { } mean)
        {
            return [];
        }

        var facts = AllFactsFor(profile, dimension);
        if (PupilG78V4Dimensions.Interests.Contains(dimension))
        {
            return facts;
        }

        var direction = Math.Sign(Math.Round(mean, 2) - 3);
        return facts
            .Where(f => Math.Sign(PupilG78V4Profile.ItemScore(PupilG78V4Profile.Question(f.ItemId), profile.Raw(f.ItemId)!.Value) - 3) == direction)
            .ToList();
    }

    /// <summary>All facts of one dimension, also the ones that point the other way than the mean. Strongest first.</summary>
    public static IReadOnlyList<PupilG78V4Fact> AllFactsFor(PupilG78V4Profile profile, string dimension)
    {
        var bipolar = PupilG78V4Dimensions.Environment.Contains(dimension);
        return PupilG78V4Profile.ItemIds(dimension)
            .Select(id => (Id: id, Raw: profile.Raw(id)))
            .Where(x => x.Raw is not null)
            .Where(x => bipolar ? x.Raw != 3 : x.Raw >= 4)
            .Select(x => new PupilG78V4Fact(x.Id, dimension, Clause(x.Id, x.Raw!.Value), Math.Abs(x.Raw!.Value - 3)))
            .OrderByDescending(f => f.Strength)
            .ThenBy(f => f.ItemId)
            .ToList();
    }

    public static PupilG78V4Fact? StrongestFor(PupilG78V4Profile profile, string dimension)
    {
        var facts = FactsFor(profile, dimension);
        return facts.Count > 0 ? facts[0] : null;
    }

    /// <summary>The je-clause for an answer. Only valid for answers that count as a fact.</summary>
    public static string Clause(int itemId, int raw)
    {
        if (raw == 3)
        {
            throw new ArgumentOutOfRangeException(nameof(raw), raw, "A neutral answer is not a fact.");
        }

        if (Activities.TryGetValue(itemId, out var activity))
        {
            return $"je vindt {activity} {LikingWord(raw)}";
        }

        if (Behaviours.TryGetValue(itemId, out var behaviour))
        {
            return string.Format(
                System.Globalization.CultureInfo.InvariantCulture,
                behaviour,
                raw == 5 ? "bijna altijd" : "vaak");
        }

        if (Sides.TryGetValue(itemId, out var side))
        {
            return raw < 3 ? side.Left : side.Right;
        }

        return Traits[itemId];
    }

    /// <summary>The best rated activity of an interest, in the words of the answer that was really given.</summary>
    public static string InterestSentence(PupilG78V4Profile profile, string interest)
    {
        var best = PupilG78V4Profile.ItemIds(interest)
            .Where(id => profile.Raw(id) is not null)
            .OrderByDescending(id => profile.Raw(id))
            .First();
        return $"Je vindt {Activity(best)} {LikingWord(profile.Raw(best)!.Value)}.";
    }

    public static string LikingWord(int raw) => raw switch
    {
        5 => "superleuk",
        4 => "leuk",
        3 => "wel oké",
        2 => "niet zo leuk",
        _ => "helemaal niet leuk",
    };

    /// <summary>The interest item as an activity: fits in "je vindt … leuk".</summary>
    public static string Activity(int itemId) => Activities[itemId];

    public static string? ShortEnvironmentLabel(int itemId, int raw) => raw == 3 || !SideLabels.TryGetValue(itemId, out var label)
        ? null
        : raw < 3 ? label.Left : label.Right;

    private static readonly Dictionary<int, string> Traits = new()
    {
        [9401] = "je vindt het leuk om nieuwe dingen uit te proberen",
        [9406] = "je houdt graag vast aan een manier die je al kent",
        [9411] = "je verzint graag eigen ideeën die anders zijn dan bij anderen",
        [9416] = "je vindt een opdracht met één goed antwoord fijner dan een opdracht waarbij alles mag",
        [9402] = "je maakt je schoolwerk graag netjes en precies",
        [9407] = "je begint liever meteen dan dat je eerst de hele uitleg leest",
        [9412] = "je zorgt ervoor dat je afspraken nakomt",
        [9417] = "je maakt er snel een gezellige rommel van als je druk bezig bent",
        [9403] = "je wordt vrolijk van veel kinderen om je heen",
        [9408] = "je vindt het na een drukke schooldag fijn om even rustig alleen te zijn",
        [9413] = "je zegt in een groep vaak als een van de eersten wat je denkt",
        [9418] = "je luistert in een nieuw groepje meestal eerst rustig mee",
        [9404] = "je merkt het snel als iemand zich alleen of verdrietig voelt",
        [9409] = "je let vooral op je eigen dingen",
        [9414] = "je vindt het belangrijk dat iedereen in een groepje mee kan doen",
        [9419] = "je maakt liever eerst je eigen dingen af voordat je een ander helpt",
        [9405] = "je blijft meestal rustig als er iets onverwachts gebeurt",
        [9410] = "je merkt dat je snel zenuwachtig wordt voor iets spannends",
        [9415] = "je voelt je meestal snel weer goed als iets mislukt",
        [9420] = "je kunt na school nog lang nadenken over iets vervelends",
    };

    private static readonly Dictionary<int, string> Activities = new()
    {
        [9421] = "iets kapots uit elkaar halen en weer maken",
        [9427] = "iets stevigs bouwen met hout, metaal of gereedschap",
        [9433] = "buiten werken met dieren, planten of in de natuur",
        [9439] = "werken met grote machines, voertuigen of techniek",
        [9422] = "proefjes doen",
        [9428] = "een lastige puzzel of een raadsel uitpluizen",
        [9434] = "uitzoeken hoe een app, computerprogramma of robot werkt",
        [9440] = "informatie opzoeken tot je iets moeilijks helemaal snapt",
        [9423] = "een eigen poster, strip, logo of kledingstuk ontwerpen",
        [9429] = "muziek maken, toneelspelen of een filmpje maken",
        [9435] = "een spannend verhaal, gedicht of grappige tekst schrijven",
        [9441] = "een kamer, feestje of website mooi inrichten",
        [9424] = "een jonger kind uitleg geven of helpen",
        [9430] = "zorgen voor mensen die ziek zijn of steun nodig hebben",
        [9436] = "een training, spelletjesmiddag of workshop begeleiden",
        [9442] = "luisteren naar iemand met een probleem",
        [9425] = "een actie of marktje opzetten",
        [9431] = "anderen enthousiast maken voor jouw idee of iets verkopen",
        [9437] = "de leiding nemen in een groepje",
        [9443] = "voor een groep vertellen waarom jouw plan goed is",
        [9426] = "spullen, lijstjes of gegevens heel netjes sorteren",
        [9432] = "een planning of tijdschema maken",
        [9438] = "bedragen bijhouden en controleren of alles klopt",
        [9444] = "kleine foutjes opsporen in een tekst of opdracht",
    };

    private static readonly Dictionary<int, string> Behaviours = new()
    {
        [9445] = "je verdeelt bij een groepsopdracht {0} samen de taken",
        [9451] = "je luistert {0} eerst goed naar het idee van een ander",
        [9457] = "je helpt {0} iemand in je groepje die vastloopt",
        [9463] = "je doet bij een groepsopdracht {0} het liefst je eigen stuk alleen",
        [9446] = "je bedenkt {0} eerst welke stappen je gaat zetten",
        [9452] = "je houdt tijdens een taak {0} de tijd in de gaten",
        [9458] = "je legt je spullen {0} van tevoren klaar",
        [9464] = "je merkt {0} pas op het laatste moment dat iets nog af moet",
        [9447] = "je kunt {0} in duidelijke woorden uitleggen wat je bedoelt",
        [9453] = "je stelt {0} een vraag als je iets niet snapt",
        [9459] = "je praat een misverstand {0} rustig uit",
        [9465] = "je vindt het {0} lastig om te zeggen wat je precies denkt of voelt",
        [9448] = "je blijft {0} op verschillende manieren proberen tot het lukt",
        [9454] = "je maakt een saaie taak {0} toch netjes af",
        [9460] = "je leert {0} van een fout voor de volgende keer",
        [9466] = "je legt iets {0} aan de kant als het na twee keer niet lukt",
        [9449] = "je zoekt {0} rustig uit waar een probleem precies zit",
        [9455] = "je knipt een groot probleem {0} op in kleine stukjes",
        [9461] = "je bedenkt {0} snel een plan B",
        [9467] = "je wacht bij een probleem {0} eerst tot iemand anders het oplost",
        [9450] = "je bedenkt {0} meerdere ideeën voor één opdracht",
        [9456] = "je combineert {0} spullen of ideeën op een nieuwe manier",
        [9462] = "je stelt {0} 'wat als'-vragen",
        [9468] = "je houdt je {0} aan de stappen die je al kent",
    };

    private static readonly Dictionary<int, (string Left, string Right)> Sides = new()
    {
        [9469] = ("je werkt het liefst samen in een gezellig team", "je werkt het liefst rustig zelfstandig op je eigen tempo"),
        [9473] = ("je vindt het leuk om samen ideeën te bedenken", "je denkt liever eerst zelf rustig na"),
        [9477] = ("je bent graag als groep samen verantwoordelijk", "je weet graag precies welk stuk helemaal van jou is"),
        [9470] = ("je werkt het fijnst met een duidelijk stappenplan", "je kiest graag zelf hoe je iets aanpakt"),
        [9474] = ("je vindt het fijn als iemand duidelijk zegt wat er van je verwacht wordt", "je vogelt graag zelf uit wat de beste aanpak is"),
        [9478] = ("je houdt van vaste tijden en een overzichtelijk rooster", "je schuift graag zelf met wanneer je wat doet"),
        [9471] = ("je voelt je het best op een rustige plek", "je voelt je het best op een levendige plek"),
        [9475] = ("je vindt een dag fijn waarop je rustig met één ding bezig bent", "je vindt een dag fijn waarop je veel verschillende dingen doet"),
        [9479] = ("je vindt het fijn als een dag loopt zoals je vooraf wist", "je vindt een dag vol verrassingen leuk"),
        [9472] = ("je vindt het belangrijk om andere mensen of dieren te helpen", "je vindt het belangrijk om ergens heel goed in te worden"),
        [9476] = ("je kiest liever een opdracht waar iedereen iets aan heeft", "je kiest liever een uitdaging waarin je een doel kunt halen"),
        [9480] = ("je wordt blij als je werk iets goeds doet voor een ander", "je wordt blij als je werk een mooi resultaat geeft dat je kunt zien"),
    };

    private static readonly Dictionary<int, (string Left, string Right)> SideLabels = new()
    {
        [9469] = ("Samenwerken in een team", "Zelfstandig werken"),
        [9473] = ("Samen ideeën bedenken", "Eerst zelf rustig nadenken"),
        [9477] = ("Samen verantwoordelijk zijn", "Een eigen stuk werk"),
        [9470] = ("Een duidelijk stappenplan", "Zelf kiezen hoe je het aanpakt"),
        [9474] = ("Weten wat er van je verwacht wordt", "Zelf de beste aanpak vinden"),
        [9478] = ("Vaste tijden en overzicht", "Zelf je tijd indelen"),
        [9471] = ("Een rustige plek", "Een levendige plek"),
        [9475] = ("Rustig met één ding bezig zijn", "Veel verschillende dingen doen"),
        [9479] = ("Weten hoe de dag loopt", "Een dag vol verrassingen"),
        [9472] = ("Mensen of dieren helpen", "Ergens heel goed in worden"),
        [9476] = ("Iets doen waar iedereen iets aan heeft", "Een uitdaging met een doel"),
        [9480] = ("Iets goeds doen voor een ander", "Een mooi resultaat zien"),
    };
}
