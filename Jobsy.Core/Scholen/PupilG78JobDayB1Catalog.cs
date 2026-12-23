namespace Jobsy.Core.Scholen;

public sealed record PupilG78JobDayPageTexts(
    string Intro,
    string KopWatJeVaakDoet,
    string KopDag,
    string GeenVerhaal,
    string Kreeft,
    string Terug);

public sealed record PupilG78JobDaySlot(string Tijd, string Tekst);

public sealed record PupilG78JobDayEntry(
    IReadOnlyList<string> WatJeVaakDoet,
    IReadOnlyList<PupilG78JobDaySlot> Dag);

/// <summary>Static B1 copy for groep 7/8 &quot;Een dag als …&quot; (scholen review H7).</summary>
public static class PupilG78JobDayB1Catalog
{
    public static readonly PupilG78JobDayPageTexts PageTexts = new(
        Intro: "Zo kan een dag eruitzien. Elke dag is een beetje anders.",
        KopWatJeVaakDoet: "Wat je vaak doet",
        KopDag: "Zo ziet een dag eruit",
        GeenVerhaal: "Over dit beroep heb ik nog geen dag-verhaal. Vraag het eens aan je juf of meester, of aan iemand die dit werk doet: hoe ziet jouw dag eruit?",
        Kreeft: "Lijkt dit je leuk? Of juist niet? Allebei is goed. Zo leer je wat bij je past.",
        Terug: "Terug naar je droombaan");

    /// <summary>Keys shown when matching returns no ideas (must all have catalog entries).</summary>
    public static readonly string[] FallbackJobKeys =
    [
        "dierenverzorger",
        "bioloog",
        "grafisch-ontwerper",
        "hovenier",
        "brandweer",
    ];

    private static readonly Dictionary<string, PupilG78JobDayEntry> ByKey = new(StringComparer.OrdinalIgnoreCase)
    {
        ["bakker"] = new(
            new[] {
            "Je maakt brood, broodjes en taart.",
            "Je kneedt deeg en zet het in de oven.",
            "Je werkt heel vroeg, als anderen nog slapen."
            },
            new PupilG78JobDaySlot[]
            {
            new("04:00", "Je begint. Je maakt het deeg voor het brood."),
            new("06:00", "Het brood gaat de oven in. Het ruikt lekker!"),
            new("08:00", "Je legt alles netjes in de winkel."),
            new("10:00", "Je maakt taarten en koekjes voor vandaag."),
            new("12:00", "Je maakt alles schoon. Je werkdag is klaar.")
            }),
        ["hovenier"] = new(
            new[] {
            "Je maakt tuinen en parken mooi.",
            "Je plant bomen, struiken en bloemen.",
            "Je bent bijna de hele dag buiten."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:00", "Je laadt gereedschap en planten in de bus."),
            new("09:00", "Je graaft gaten en zet nieuwe struiken in de grond."),
            new("12:00", "Pauze. Je eet je brood op in het gras."),
            new("13:00", "Je maait het gras en knipt de heg."),
            new("16:00", "Je kijkt samen met de klant naar de nieuwe tuin.")
            }),
        ["timmerman"] = new(
            new[] {
            "Je maakt dingen van hout, zoals deuren en trappen.",
            "Je meet en zaagt heel precies.",
            "Je werkt vaak op een bouwplaats."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:00", "Je komt aan op de bouwplaats en zet je helm op."),
            new("08:00", "Je meet de planken op en zaagt ze op maat."),
            new("10:00", "Je zet samen met een collega een trap in elkaar."),
            new("12:00", "Pauze met je collega's in de bouwkeet."),
            new("13:00", "Je hangt een nieuwe deur op. Past hij precies?")
            }),
        ["elektricien"] = new(
            new[] {
            "Je legt stroomdraden aan in huizen en gebouwen.",
            "Je maakt lampen, stopcontacten en meterkasten.",
            "Je werkt altijd heel veilig."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:30", "Je kijkt in de planning naar welk huis je gaat."),
            new("08:30", "Je zet eerst de stroom uit. Veiligheid gaat voor."),
            new("10:00", "Je legt draden aan voor nieuwe stopcontacten."),
            new("12:30", "Pauze. Je eet iets in de bus."),
            new("14:00", "Je test of alles goed werkt. De lampen gaan aan!")
            }),
        ["automonteur"] = new(
            new[] {
            "Je repareert auto's die kapot zijn.",
            "Je zoekt met een computer uit wat er mis is.",
            "Je vervangt banden, remmen en olie."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:00", "De eerste klant brengt zijn auto naar de garage."),
            new("08:30", "Je zet de auto omhoog, zodat je eronder kunt kijken."),
            new("10:00", "Je sluit de computer aan. Die laat zien wat er stuk is."),
            new("13:00", "Je zet nieuwe remmen op de auto."),
            new("16:00", "Je maakt een proefrit. Alles werkt weer!")
            }),
        ["schilder"] = new(
            new[] {
            "Je verft muren, deuren en kozijnen.",
            "Je maakt alles eerst glad en schoon.",
            "Je werkt binnen en buiten, soms hoog op een steiger."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:30", "Je laadt verf, kwasten en rollers in de bus."),
            new("08:30", "Je dekt de vloer af, zodat er geen verf op komt."),
            new("10:00", "Je schuurt de deur mooi glad."),
            new("13:00", "Je verft de muur in een nieuwe kleur."),
            new("16:00", "Je maakt je kwasten schoon en ruimt alles op.")
            }),
        ["dierenarts"] = new(
            new[] {
            "Je onderzoekt zieke dieren en maakt ze beter.",
            "Je geeft prikjes en soms medicijnen.",
            "Je legt aan de baasjes uit wat er aan de hand is."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:00", "Je opent de praktijk. De eerste hond zit al te wachten."),
            new("09:00", "Een kat krijgt een prikje, zodat ze niet ziek wordt."),
            new("11:00", "Je opereert een konijn. Je werkt heel voorzichtig."),
            new("13:30", "Je belt een baasje: het gaat weer goed met zijn hond."),
            new("15:00", "Je rijdt naar een boerderij om naar een koe te kijken.")
            }),
        ["bioloog"] = new(
            new[] {
            "Je onderzoekt hoe planten en dieren leven.",
            "Je werkt buiten in de natuur en binnen in een lab.",
            "Je schrijft op wat je ontdekt."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je trekt je laarzen aan en gaat naar het bos."),
            new("09:30", "Je telt hoeveel vogels er in het bos zijn."),
            new("11:00", "Je neemt een beetje water mee uit de sloot."),
            new("13:30", "In het lab bekijk je het water onder een microscoop."),
            new("15:30", "Je schrijft op wat je hebt ontdekt.")
            }),
        ["programmeur"] = new(
            new[] {
            "Je schrijft code: opdrachten voor de computer.",
            "Je maakt apps, websites of programma's.",
            "Je zoekt fouten en lost ze op."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je bespreekt met je team wat er vandaag moet gebeuren."),
            new("09:30", "Je schrijft code voor een nieuwe knop in een app."),
            new("12:00", "Je luncht met je collega's."),
            new("13:00", "De app doet iets raars. Je zoekt de fout."),
            new("16:00", "Gevonden! Je laat je collega zien wat je hebt gemaakt.")
            }),
        ["wetenschapper"] = new(
            new[] {
            "Je zoekt antwoorden op vragen die nog niemand weet.",
            "Je doet proeven en meet heel precies.",
            "Je vertelt anderen wat je hebt ontdekt."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je leest wat andere onderzoekers al hebben ontdekt."),
            new("10:00", "Je doet een proef in het lab."),
            new("12:30", "Je luncht en praat met collega's over je proef."),
            new("14:00", "Je zet de uitkomsten in een tabel op de computer."),
            new("16:00", "Je bedenkt welke proef je morgen doet.")
            }),
        ["ingenieur"] = new(
            new[] {
            "Je bedenkt hoe je iets slim bouwt, zoals een brug of een machine.",
            "Je rekent en tekent op de computer.",
            "Je werkt samen met bouwers en technici."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je tekent een nieuwe brug op de computer."),
            new("10:00", "Je rekent uit hoe sterk de brug moet zijn."),
            new("12:00", "Je eet samen met je team."),
            new("13:30", "Je gaat naar de bouwplaats om te kijken hoe het gaat."),
            new("15:30", "Er is een probleem. Je bedenkt samen een oplossing.")
            }),
        ["doktersassistent"] = new(
            new[] {
            "Je helpt de huisarts in de praktijk.",
            "Je neemt de telefoon op en maakt afspraken.",
            "Je meet de bloeddruk en helpt bij kleine wondjes."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:00", "De telefoon gaat al. Je maakt afspraken voor mensen."),
            new("09:30", "Je meet de bloeddruk van een meneer."),
            new("11:00", "Je haalt de draadjes weg uit een wondje dat genezen is."),
            new("13:00", "Je ruimt de spreekkamer op en maakt alles schoon."),
            new("15:00", "Je legt een moeder uit hoe ze haar kind kan verzorgen.")
            }),
        ["kok"] = new(
            new[] {
            "Je kookt lekker eten in een restaurant.",
            "Je snijdt groente, bakt vlees of vis en maakt sauzen.",
            "Je werkt snel en samen met andere koks."
            },
            new PupilG78JobDaySlot[]
            {
            new("10:00", "Je pakt de boodschappen uit die vanochtend zijn gebracht."),
            new("11:00", "Je snijdt groente en maakt de saus klaar."),
            new("16:30", "Je eet zelf snel iets, voordat het druk wordt."),
            new("17:30", "De eerste gasten komen. Het wordt druk in de keuken!"),
            new("22:00", "Je maakt de keuken schoon. Morgen weer!")
            }),
        ["fotograaf"] = new(
            new[] {
            "Je maakt mooie foto's, bijvoorbeeld van een bruiloft.",
            "Je kijkt goed naar licht en kleur.",
            "Je maakt de foto's nog mooier op de computer."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je pakt je camera en je lampen in."),
            new("10:00", "Je maakt foto's van een nieuwe winkel."),
            new("12:30", "Je kijkt even naar de foto's op je camera."),
            new("14:00", "Op de computer kies je de mooiste foto's uit."),
            new("16:00", "Je stuurt de foto's naar de klant.")
            }),
        ["muzikant"] = new(
            new[] {
            "Je speelt muziek, alleen of in een band.",
            "Je oefent veel, elke dag.",
            "Je treedt op voor publiek."
            },
            new PupilG78JobDaySlot[]
            {
            new("10:00", "Je oefent een nieuw liedje op je gitaar."),
            new("13:00", "Je oefent samen met je band."),
            new("16:00", "Je rijdt naar de zaal waar je vanavond speelt."),
            new("18:00", "Je test of de microfoons en boxen goed klinken."),
            new("20:30", "Het optreden begint. Het publiek zingt mee!")
            }),
        ["grafisch-ontwerper"] = new(
            new[] {
            "Je ontwerpt logo's, posters en plaatjes.",
            "Je werkt veel op de computer.",
            "Je luistert goed naar wat de klant wil."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je praat met een klant over een nieuw logo."),
            new("10:00", "Je maakt een paar schetsen op papier."),
            new("13:00", "Je werkt het beste idee mooi uit op de computer."),
            new("15:00", "Je kiest kleuren en letters die goed passen."),
            new("16:30", "Je laat het ontwerp zien aan de klant.")
            }),
        ["acteur"] = new(
            new[] {
            "Je speelt een rol in toneel, film of op tv.",
            "Je leert je tekst uit je hoofd.",
            "Je oefent veel met de andere spelers."
            },
            new PupilG78JobDaySlot[]
            {
            new("10:00", "Je leert je tekst voor een nieuwe voorstelling."),
            new("13:00", "Je oefent met de andere spelers. De regisseur zegt hoe het beter kan."),
            new("17:00", "Je eet iets en rust even uit."),
            new("19:00", "Je trekt je kostuum aan en je gezicht wordt geschminkt."),
            new("20:00", "Het doek gaat open. Je speelt je rol!")
            }),
        ["contentmaker"] = new(
            new[] {
            "Je maakt filmpjes en berichten voor internet.",
            "Je bedenkt ideeën die mensen leuk vinden.",
            "Je filmt, knipt je filmpje en zet het online."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:30", "Je bedenkt een idee voor een nieuw filmpje."),
            new("11:00", "Je filmt op een mooie plek."),
            new("13:00", "Je knipt de stukjes film aan elkaar op de computer."),
            new("15:00", "Je zet muziek en tekst bij het filmpje."),
            new("17:00", "Je zet het filmpje online en leest de reacties.")
            }),
        ["dierenverzorger"] = new(
            new[] {
            "Je zorgt voor dieren, bijvoorbeeld in een dierentuin of een asiel.",
            "Je geeft ze eten en maakt hun hok schoon.",
            "Je let goed op of de dieren gezond zijn."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:00", "Je loopt een rondje en kijkt of alle dieren gezond zijn."),
            new("08:30", "Je maakt het eten klaar en geeft de dieren te eten."),
            new("10:00", "Je maakt de hokken schoon."),
            new("13:00", "Je vertelt bezoekers over de dieren."),
            new("15:00", "Je speelt met een dier, zodat het zich niet verveelt.")
            }),
        ["leraar"] = new(
            new[] {
            "Je geeft les aan een klas met kinderen.",
            "Je legt dingen uit, zodat iedereen het snapt.",
            "Je helpt kinderen die iets lastig vinden."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:00", "Je zet alles klaar in de klas."),
            new("08:30", "De kinderen komen binnen. Je begint met rekenen."),
            new("10:15", "Pauze. Je let op het plein of alles goed gaat."),
            new("13:00", "Je leest voor uit een spannend boek."),
            new("15:30", "Je kijkt het werk na en bereidt de les van morgen voor.")
            }),
        ["verpleegkundige"] = new(
            new[] {
            "Je zorgt voor mensen die ziek zijn.",
            "Je geeft medicijnen en verzorgt wondjes.",
            "Je praat met patiënten en stelt ze gerust."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:00", "Je collega vertelt hoe het vannacht ging."),
            new("08:00", "Je helpt een mevrouw met wassen en aankleden."),
            new("10:00", "Je geeft medicijnen aan de mensen die je verzorgt."),
            new("12:30", "Je eet snel iets met je collega's."),
            new("14:00", "Je vertelt de dokter hoe het met een patiënt gaat.")
            }),
        ["pedagogisch-medewerker"] = new(
            new[] {
            "Je zorgt voor kleine kinderen, bijvoorbeeld op een kinderopvang.",
            "Je speelt, knutselt en leest voor.",
            "Je let op dat alle kinderen veilig zijn."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:30", "De eerste kinderen worden gebracht. Je zegt ze gedag."),
            new("09:00", "Je knutselt met de kinderen."),
            new("11:30", "Je eet samen met de kinderen."),
            new("12:30", "De kleintjes gaan slapen. Jij ruimt op."),
            new("16:00", "Je vertelt de ouders hoe de dag ging.")
            }),
        ["fysiotherapeut"] = new(
            new[] {
            "Je helpt mensen die pijn hebben als ze bewegen.",
            "Je geeft oefeningen om sterker te worden.",
            "Je legt uit hoe je spieren werken."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je eerste patiënt heeft pijn aan haar knie."),
            new("09:00", "Je laat haar oefeningen doen om sterker te worden."),
            new("11:00", "Je helpt een voetballer die zijn enkel heeft verzwikt."),
            new("13:00", "Je schrijft op hoe het met je patiënten gaat."),
            new("15:00", "Je oefent met een opa die weer goed wil leren lopen.")
            }),
        ["personal-trainer"] = new(
            new[] {
            "Je helpt mensen om fit en sterk te worden.",
            "Je bedenkt oefeningen die bij iemand passen.",
            "Je moedigt mensen aan als het zwaar is."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:00", "Je eerste klant komt al vroeg sporten."),
            new("09:00", "Je maakt een sportplan voor een nieuwe klant."),
            new("12:00", "Je sport zelf ook even."),
            new("17:00", "Je geeft een groepsles in het park."),
            new("19:00", "Je moedigt een klant aan: nog drie keer!")
            }),
        ["ondernemer"] = new(
            new[] {
            "Je hebt een eigen bedrijf.",
            "Je bedenkt wat je verkoopt en hoe je klanten vindt.",
            "Je beslist veel zelf, en je let op het geld."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je leest je mail en maakt een plan voor vandaag."),
            new("10:00", "Je praat met een klant over een nieuwe opdracht."),
            new("12:30", "Je luncht met iemand die misschien met je wil samenwerken."),
            new("14:00", "Je kijkt of je genoeg geld verdient."),
            new("16:00", "Je bedenkt een nieuw idee voor je bedrijf.")
            }),
        ["politie"] = new(
            new[] {
            "Je zorgt dat het veilig is op straat.",
            "Je helpt mensen die in de problemen zitten.",
            "Je werkt bijna altijd samen met een collega."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:00", "Je trekt je uniform aan en hoort wat er vandaag speelt."),
            new("08:00", "Je rijdt samen met je collega door de wijk."),
            new("10:00", "Je helpt bij een ongeluk met een fiets."),
            new("13:00", "Je praat met kinderen op een school over veiligheid."),
            new("15:00", "Je schrijft op wat er vandaag is gebeurd.")
            }),
        ["evenementenorganisator"] = new(
            new[] {
            "Je organiseert feesten, festivals en andere evenementen.",
            "Je regelt van alles: de plek, het eten, de muziek en de veiligheid.",
            "Je belt en mailt veel met andere mensen."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je maakt een lijst van alles wat nog geregeld moet worden."),
            new("10:30", "Je belt met een band die op het feest gaat spelen."),
            new("13:00", "Je bekijkt de plek waar het festival komt."),
            new("15:00", "Je regelt eten en drinken voor de gasten."),
            new("17:00", "Je kijkt je lijst na. Bijna alles is klaar!")
            }),
        ["verkoper"] = new(
            new[] {
            "Je helpt klanten in een winkel.",
            "Je vertelt wat een product kan.",
            "Je rekent af bij de kassa."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je zet nieuwe spullen in de rekken."),
            new("10:00", "De winkel gaat open. De eerste klant komt binnen."),
            new("11:00", "Je helpt een meneer een goede fiets te kiezen."),
            new("14:00", "Je rekent af bij de kassa."),
            new("17:30", "Je telt het geld en ruimt de winkel op.")
            }),
        ["journalist"] = new(
            new[] {
            "Je schrijft nieuwsberichten en verhalen.",
            "Je stelt vragen aan mensen en zoekt uit wat waar is.",
            "Je werkt voor een krant, een website, de radio of de tv."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je bespreekt met je collega's welk nieuws er is."),
            new("10:00", "Je belt iemand die iets bijzonders heeft gezien."),
            new("12:00", "Je gaat naar een school om kinderen vragen te stellen."),
            new("14:00", "Je schrijft je verhaal op de computer."),
            new("16:00", "Je kijkt of alles klopt. Dan gaat het online.")
            }),
        ["brandweer"] = new(
            new[] {
            "Je blust branden en redt mensen en dieren.",
            "Je helpt bij ongelukken en bij overstromingen.",
            "Je oefent veel en houdt je lichaam fit."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:00", "Je dienst begint. Je controleert de brandweerauto."),
            new("09:30", "Je oefent met je ploeg: snel de slang uitrollen."),
            new("11:00", "Het alarm gaat! Je rijdt met zwaailichten naar een brand."),
            new("13:00", "Terug op de kazerne maak je alles weer schoon."),
            new("15:00", "Je sport, zodat je sterk blijft voor je werk.")
            }),
        ["kapper"] = new(
            new[] {
            "Je knipt en föhnt haar.",
            "Je luistert goed naar wat de klant wil.",
            "Je geeft tips om je haar te verzorgen."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je zet de scharen, kammen en föhn klaar."),
            new("09:30", "Je eerste klant wil een nieuw kapsel."),
            new("11:00", "Je wast het haar en knipt het in model."),
            new("13:00", "Je verft het haar van een mevrouw."),
            new("17:00", "Je veegt de vloer en maakt alles schoon.")
            }),
        ["logistiek-medewerker"] = new(
            new[] {
            "Je zorgt dat spullen op de goede plek komen.",
            "Je werkt in een groot magazijn.",
            "Je pakt bestellingen in en laadt vrachtwagens."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:00", "Je begint in het magazijn. Een vrachtwagen wordt uitgeladen."),
            new("08:00", "Je zet de nieuwe dozen op de goede plek."),
            new("10:00", "Je pakt bestellingen in voor klanten."),
            new("12:00", "Pauze in de kantine."),
            new("13:00", "Je rijdt met de heftruck dozen naar de vrachtwagen.")
            }),
        ["ict-medewerker"] = new(
            new[] {
            "Je helpt mensen als hun computer niet werkt.",
            "Je zorgt dat het internet en de computers goed werken.",
            "Je legt uit hoe programma's werken."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je kijkt welke vragen er vandaag zijn binnengekomen."),
            new("09:00", "Je helpt een collega die niet kan inloggen."),
            new("11:00", "Je zet een nieuwe laptop klaar."),
            new("14:00", "Je zorgt dat de computers veilig zijn tegen virussen."),
            new("16:00", "Je legt uit hoe een nieuw programma werkt.")
            }),
        ["profsporter"] = new(
            new[] {
            "Sporten is je werk, bijvoorbeeld voetbal of hockey.",
            "Je traint bijna elke dag.",
            "Je let goed op wat je eet en hoe lang je slaapt."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je ontbijt gezond."),
            new("10:00", "Je traint met je team op het veld."),
            new("12:30", "Je eet samen met je teamgenoten."),
            new("14:00", "Je doet oefeningen in de sportschool."),
            new("16:00", "Je kijkt met de trainer naar filmpjes van de vorige wedstrijd.")
            }),
        ["game-developer"] = new(
            new[] {
            "Je maakt computerspellen.",
            "Je bedenkt levels, figuren en spelregels.",
            "Je test het spel steeds weer."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je bespreekt met je team wat er in het spel moet komen."),
            new("10:00", "Je bouwt een nieuw level."),
            new("13:00", "Je test het level. De sprong is nog te moeilijk."),
            new("15:00", "Je past het aan en probeert het opnieuw."),
            new("16:30", "Kinderen spelen het spel en vertellen wat ze ervan vinden.")
            }),
        ["bouwkundige"] = new(
            new[] {
            "Je tekent en plant hoe een gebouw eruit komt te zien.",
            "Je rekent uit hoeveel materiaal er nodig is.",
            "Je kijkt of er goed en veilig gebouwd wordt."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:00", "Je tekent een nieuw huis op de computer."),
            new("10:00", "Je rekent uit hoeveel stenen en hout er nodig zijn."),
            new("13:00", "Je gaat naar de bouwplaats en zet je helm op."),
            new("14:00", "Je kijkt of alles wordt gebouwd zoals op de tekening."),
            new("16:00", "Je bespreekt met de bouwers wat er morgen gebeurt.")
            }),
        ["advocaat"] = new(
            new[] {
            "Je helpt mensen die een probleem hebben met de wet.",
            "Je leest veel en zoekt uit wat de regels zeggen.",
            "Je spreekt voor iemand bij de rechter."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je leest de papieren van een nieuwe zaak."),
            new("10:00", "Je praat met een klant over zijn probleem."),
            new("13:00", "Je zoekt uit wat de wet zegt."),
            new("14:30", "In de rechtbank vertel je het verhaal van je klant."),
            new("16:30", "Je schrijft een brief voor je klant.")
            }),
        ["accountant"] = new(
            new[] {
            "Je kijkt of de cijfers van een bedrijf kloppen.",
            "Je rekent uit hoeveel geld erin komt en eruit gaat.",
            "Je legt uit wat er slimmer kan met het geld."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je zet je computer aan en bekijkt de cijfers van een winkel."),
            new("10:00", "Je ziet een getal dat niet klopt. Je zoekt uit hoe dat komt."),
            new("12:30", "Pauze. Je luncht met je collega's."),
            new("13:30", "Je gaat langs bij een bedrijf en stelt vragen."),
            new("16:00", "Je schrijft op wat je hebt gevonden.")
            }),
        ["apotheker"] = new(
            new[] {
            "Je zorgt dat mensen het goede medicijn krijgen.",
            "Je kijkt of medicijnen veilig samen kunnen.",
            "Je legt uit hoe je een medicijn gebruikt."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "De apotheek gaat open. Je bekijkt de nieuwe recepten."),
            new("10:00", "Je kijkt of twee medicijnen veilig samen kunnen."),
            new("11:30", "Je belt met een arts over een recept."),
            new("14:00", "Je legt een vader uit hoe hij het drankje moet geven."),
            new("16:30", "Je telt welke medicijnen bijna op zijn en bestelt nieuwe.")
            }),
        ["architect"] = new(
            new[] {
            "Je bedenkt hoe een nieuw gebouw eruit gaat zien.",
            "Je tekent op papier en op de computer.",
            "Je maakt soms een klein model van het gebouw."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je tekent een plan voor een nieuwe school."),
            new("10:30", "Je vraagt aan de juffen en meesters wat zij nodig hebben."),
            new("13:00", "Je maakt een klein model van karton."),
            new("14:30", "Je past je tekening aan. Er moet meer licht naar binnen."),
            new("16:00", "Je kijkt op de bouwplaats hoe een ander gebouw groeit.")
            }),
        ["arts"] = new(
            new[] {
            "Je onderzoekt mensen die ziek zijn of pijn hebben.",
            "Je zoekt uit wat er aan de hand is.",
            "Je vertelt wat iemand kan helpen om beter te worden."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:00", "Je praat met je collega's over de patiënten van vandaag."),
            new("09:00", "Je luistert naar het hart van een patiënt."),
            new("11:00", "Je bekijkt een foto van een gebroken arm."),
            new("14:00", "Je legt een kind rustig uit wat er gaat gebeuren."),
            new("16:30", "Je schrijft op wat je hebt gezien en gedaan.")
            }),
        ["astronaut"] = new(
            new[] {
            "Je doet proefjes in de ruimte.",
            "Je oefent jarenlang voordat je de ruimte in gaat.",
            "Je werkt met een klein team en helpt elkaar."
            },
            new PupilG78JobDaySlot[]
            {
            new("06:00", "Je wordt wakker in het ruimtestation. Je zweeft uit je slaapzak."),
            new("08:00", "Je praat via de radio met het team op aarde."),
            new("10:00", "Je doet een proefje met plantjes in de ruimte."),
            new("14:00", "Je sport twee uur. Zo blijven je spieren sterk."),
            new("19:00", "Je eet met je team en kijkt naar de aarde.")
            }),
        ["beveiliger"] = new(
            new[] {
            "Je zorgt dat een gebouw of feest veilig is.",
            "Je loopt rondes en let goed op.",
            "Je helpt mensen die de weg zoeken of zich zorgen maken."
            },
            new PupilG78JobDaySlot[]
            {
            new("14:00", "Je begint. Je hoort van je collega wat er vandaag is gebeurd."),
            new("15:00", "Je loopt een ronde en kijkt of alle deuren goed dicht zijn."),
            new("17:00", "Je wijst een bezoeker de weg."),
            new("19:30", "Er gaat een alarm af. Je gaat rustig kijken wat er is."),
            new("22:00", "Je schrijft op wat je hebt gezien. Een collega neemt het over.")
            }),
        ["cabinepersoneel"] = new(
            new[] {
            "Je helpt reizigers in het vliegtuig.",
            "Je legt uit wat iedereen moet doen om veilig te vliegen.",
            "Je deelt eten en drinken uit."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:00", "Je ontmoet je team. Samen bespreek je de vlucht."),
            new("08:00", "De reizigers stappen in. Je helpt met de koffers."),
            new("08:45", "Je laat zien hoe je de gordel vastmaakt."),
            new("10:00", "Je loopt met een karretje eten en drinken door het vliegtuig."),
            new("12:00", "Je bent geland. Je zegt iedereen gedag.")
            }),
        ["data-scientist"] = new(
            new[] {
            "Je zoekt met de computer naar patronen in heel veel cijfers.",
            "Je maakt grafieken, zodat anderen het snappen.",
            "Je helpt mensen slim te kiezen met cijfers."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je krijgt een vraag: wanneer is het druk in de trein?"),
            new("10:00", "Je haalt heel veel cijfers op met je computer."),
            new("13:00", "Je schrijft een programma dat in de cijfers zoekt."),
            new("15:00", "Je ziet een patroon! Je maakt er een grafiek van."),
            new("16:30", "Je laat je collega's zien wat je hebt ontdekt.")
            }),
        ["horecamedewerker"] = new(
            new[] {
            "Je zorgt dat gasten het fijn hebben.",
            "Je brengt eten en drinken naar de tafel.",
            "Je werkt samen met de keuken en je team."
            },
            new PupilG78JobDaySlot[]
            {
            new("11:00", "Je zet de tafels klaar voor de lunch."),
            new("12:00", "De eerste gasten komen. Je wijst ze een tafel."),
            new("13:00", "Het is druk! Je brengt borden en glazen rond."),
            new("15:30", "Een gast wil betalen. Je rekent af."),
            new("17:00", "Je maakt de tafels schoon. Een collega neemt het over.")
            }),
        ["installateur"] = new(
            new[] {
            "Je maakt verwarming, water en zonnepanelen in huizen.",
            "Je zoekt uit waarom iets het niet meer doet.",
            "Je sluit buizen en draden veilig aan."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:30", "Je laadt je bus in met buizen en gereedschap."),
            new("08:30", "Bij een gezin is het koud. Je zoekt uit wat er stuk is."),
            new("10:30", "De verwarming doet het weer. Iedereen is blij!"),
            new("13:00", "Je legt met een collega zonnepanelen op een dak."),
            new("16:00", "Je test of alles goed en veilig werkt.")
            }),
        ["loodgieter"] = new(
            new[] {
            "Je maakt kranen, wc's en waterleidingen.",
            "Je zoekt waar een lek zit en maakt het dicht.",
            "Je zorgt dat water goed wegloopt."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:30", "Je kijkt in je bus of je alle spullen hebt."),
            new("08:30", "Er drupt water door een plafond. Jij zoekt het lek."),
            new("10:00", "Je zet een nieuw stuk buis in de leiding."),
            new("13:00", "Je maakt een nieuwe wc en wastafel vast."),
            new("15:30", "Je zet de kraan open en kijkt of alles droog blijft.")
            }),
        ["makelaar"] = new(
            new[] {
            "Je helpt mensen een huis te kopen of te verkopen.",
            "Je laat mensen een huis van binnen zien.",
            "Je praat met kopers en verkopers over de prijs."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je leest berichten van mensen die een huis zoeken."),
            new("10:30", "Je bekijkt een huis en meet de kamers op."),
            new("13:00", "Je leidt een gezin rond in een huis met een tuin."),
            new("15:00", "Je belt met de verkoper over de prijs."),
            new("16:30", "Een huis is verkocht! Je zet alles netjes op papier.")
            }),
        ["marketeer"] = new(
            new[] {
            "Je bedenkt hoe je iets bekend maakt.",
            "Je maakt plannen voor reclame en filmpjes.",
            "Je kijkt of mensen je reclame leuk vinden."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je bedenkt met je team een plan voor een nieuw drankje."),
            new("10:30", "Je schrijft een korte zin die mensen onthouden."),
            new("13:00", "Je kiest de mooiste foto voor een poster."),
            new("14:30", "Je bekijkt hoeveel mensen het filmpje hebben gezien."),
            new("16:00", "Je vertelt je team wat goed werkt en wat beter kan.")
            }),
        ["militair"] = new(
            new[] {
            "Je oefent veel, zodat je klaar bent om te helpen.",
            "Je werkt in een hecht team.",
            "Je helpt mensen veilig te houden, in Nederland en ver weg."
            },
            new PupilG78JobDaySlot[]
            {
            new("06:30", "Je staat op en maakt je bed netjes op."),
            new("07:30", "Je sport buiten met je team."),
            new("10:00", "Je oefent hoe je de weg vindt met kaart en kompas."),
            new("13:30", "Je controleert je spullen en maakt ze schoon."),
            new("16:00", "Je bespreekt met je team wat goed ging.")
            }),
        ["notaris"] = new(
            new[] {
            "Je legt belangrijke afspraken vast op papier.",
            "Je leest heel precies of alles klopt.",
            "Je legt moeilijke regels in gewone taal uit."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je leest de papieren voor een huis dat is verkocht."),
            new("10:30", "Je ziet een foutje in een naam en maakt het goed."),
            new("11:30", "Twee mensen kopen samen een huis. Je leest de afspraken voor."),
            new("14:00", "Je praat met een oma over wat zij later wil geven aan haar familie."),
            new("16:00", "Je bergt alle papieren veilig op.")
            }),
        ["piloot"] = new(
            new[] {
            "Je bestuurt een vliegtuig.",
            "Je kijkt vooraf naar het weer en de route.",
            "Je werkt samen met een tweede piloot."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:00", "Je bekijkt het weer en de route van vandaag."),
            new("08:00", "Je loopt om het vliegtuig heen en kijkt of alles goed is."),
            new("09:00", "Je stijgt op. Beneden worden de huizen heel klein."),
            new("11:00", "Je praat via de radio met mensen op de grond."),
            new("12:00", "Je zet het vliegtuig rustig aan de grond.")
            }),
        ["psycholoog"] = new(
            new[] {
            "Je praat met mensen die ergens mee zitten.",
            "Je luistert goed en stelt vragen.",
            "Je zoekt samen naar wat kan helpen."
            },
            new PupilG78JobDaySlot[]
            {
            new("09:00", "Je leest wat je vorige week hebt opgeschreven."),
            new("09:30", "Je praat met een jongen die vaak bang is."),
            new("11:00", "Je oefent met iemand hoe je rustig wordt."),
            new("14:00", "Je bespreekt met collega's wat goed kan helpen."),
            new("16:00", "Je schrijft op wat je vandaag hebt gehoord.")
            }),
        ["rechter"] = new(
            new[] {
            "Je luistert naar twee kanten van een verhaal.",
            "Je kijkt wat er in de wet staat.",
            "Je beslist wat eerlijk is volgens de regels."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je leest de papieren van de zaak van vandaag."),
            new("10:00", "De zitting begint. Je stelt vragen aan alle mensen."),
            new("12:30", "Pauze. Je denkt na over wat je hebt gehoord."),
            new("14:00", "Je overlegt met andere rechters."),
            new("16:00", "Je schrijft op wat je beslist en waarom.")
            }),
        ["tandarts"] = new(
            new[] {
            "Je kijkt of tanden en kiezen gezond zijn.",
            "Je maakt gaatjes heel precies dicht.",
            "Je vertelt hoe je je tanden goed poetst."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je zet je spullen klaar. Alles is heel schoon."),
            new("09:00", "Je bekijkt de tanden van een meisje met een spiegeltje."),
            new("10:30", "Je maakt een gaatje dicht."),
            new("13:30", "Iemand vindt het spannend. Je vertelt rustig wat je doet."),
            new("16:00", "Je bekijkt foto's van kiezen voor morgen.")
            }),
        ["verloskundige"] = new(
            new[] {
            "Je helpt als er een baby wordt geboren.",
            "Je kijkt of het goed gaat met moeder en baby.",
            "Je beantwoordt vragen van ouders die een baby krijgen."
            },
            new PupilG78JobDaySlot[]
            {
            new("08:30", "Je luistert naar het hartje van een baby in de buik."),
            new("10:00", "Je beantwoordt vragen van een vader en moeder."),
            new("12:00", "De telefoon gaat: er komt een baby! Je gaat er snel heen."),
            new("15:30", "De baby is er. Je kijkt of alles goed gaat."),
            new("17:00", "Je gaat langs bij een baby van drie dagen oud.")
            }),
        ["verzorgende-ig"] = new(
            new[] {
            "Je helpt mensen die niet alles meer zelf kunnen.",
            "Je helpt met wassen, aankleden en eten.",
            "Je maakt tijd voor een praatje."
            },
            new PupilG78JobDaySlot[]
            {
            new("07:30", "Je hoort van een collega hoe de nacht was."),
            new("08:00", "Je helpt een mevrouw met wassen en aankleden."),
            new("10:30", "Je drinkt koffie met de bewoners en maakt een praatje."),
            new("13:00", "Je geeft medicijnen op de goede tijd."),
            new("15:00", "Je schrijft op hoe het vandaag met iedereen ging.")
            }),
    };

    public static bool TryGet(string? jobKey, out PupilG78JobDayEntry entry)
    {
        if (string.IsNullOrWhiteSpace(jobKey))
        {
            entry = null!;
            return false;
        }

        return ByKey.TryGetValue(jobKey.Trim(), out entry!);
    }

    public static IReadOnlyCollection<string> AllJobKeys => ByKey.Keys;
}
