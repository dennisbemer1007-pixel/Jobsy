namespace Jobsy.Core.Rules;

/// <summary>
/// Culture deep test: 150 descriptions of a workplace, 6 culture dimensions × 25, five per work situation, ids
/// 151–300. Every item describes the organisation and never the candidate, so no personality trait is measured.
/// <c>Data/DeepItems/culture-{lang}.json</c> holds the other languages, written per language and not machine-translated.
/// </summary>
internal static class DeepAnalysisCultureItems
{
    internal sealed record Situation(string Domain, string Example, (bool Reverse, string Prompt)[] Items);

    public static IReadOnlyList<Situation> Situations { get; } =
    [
        // Autonomy — 25 items
        new(CulturePersonalityCatalog.Autonomy, "Voorbeeld: je krijgt een nieuwe taak. Wie bepaalt hoe je die aanpakt?",
        [
            (false, "Een baas die zegt wat er af moet en de aanpak aan jou overlaat."),
            (true, "Een stappenplan aan de muur dat iedereen precies volgt."),
            (false, "Een team waarin ieder zijn eigen manier van werken mag hebben."),
            (true, "Een baas die voordoet hoe elke taak moet."),
            (false, "Een functie met veel ruimte en weinig voorschriften."),
        ]),
        new(CulturePersonalityCatalog.Autonomy, "Voorbeeld: er liggen vijf taken klaar. Wie kiest met welke je begint?",
        [
            (false, "Een werkdag die je helemaal zelf mag indelen."),
            (true, "Een rooster waarin per uur staat wat je doet."),
            (false, "Pauze nemen op het moment dat jij kiest."),
            (true, "Een planner die elke ochtend de taken uitdeelt."),
            (false, "Zelf bepalen of je thuis of op de zaak werkt."),
        ]),
        new(CulturePersonalityCatalog.Autonomy, "Voorbeeld: een klant wil zijn geld terug. Mag je dat zelf regelen?",
        [
            (false, "Een bedrijf waar jij kleine problemen meteen mag oplossen."),
            (true, "Eerst toestemming nodig hebben voordat je iets anders doet dan normaal."),
            (false, "Een eigen potje geld voor kleine aankopen."),
            (true, "Een baas die elke beslissing zelf neemt."),
            (false, "Een klant direct een oplossing mogen geven, zonder te bellen met kantoor."),
        ]),
        new(CulturePersonalityCatalog.Autonomy, "Voorbeeld: je werkt een middag aan een klus. Hoe vaak komt er iemand kijken?",
        [
            (false, "Een leidinggevende die alleen langskomt als jij daarom vraagt."),
            (true, "Een leidinggevende die een paar keer per dag je werk bekijkt."),
            (false, "Een zaak die draait op vertrouwen, zonder controlelijsten."),
            (true, "Een vaste controle aan het eind van elke dienst."),
            (false, "Een hele week werken zonder tussentijds verslag."),
        ]),
        new(CulturePersonalityCatalog.Autonomy, "Voorbeeld: er is een project van een maand. Wie heeft het in handen?",
        [
            (false, "Een project dat van begin tot eind van jou is."),
            (true, "Een functie waarin precies staat wat wel en niet bij je taak hoort."),
            (false, "Je eigen doelen voor het jaar mogen opschrijven."),
            (true, "Een handboek met regels voor elke situatie."),
            (false, "Zelf kiezen met welk gereedschap of programma je werkt."),
        ]),

        // Informal — 25 items
        new(CulturePersonalityCatalog.Informal, "Voorbeeld: je stelt een vraag aan je baas. Hoe praten jullie met elkaar?",
        [
            (false, "Een bedrijf waar iedereen 'je' en 'jij' zegt, ook tegen de directie."),
            (true, "Een werkplek waar je de leiding met 'u' aanspreekt."),
            (false, "Een baas met wie je ook over het weekend praat."),
            (true, "Gesprekken die alleen over het werk gaan."),
            (false, "Een ploeg waar veel grapjes worden gemaakt."),
        ]),
        new(CulturePersonalityCatalog.Informal, "Voorbeeld: het is maandagochtend. Hoe zie je eruit en hoe ziet je werkplek eruit?",
        [
            (false, "In je gewone kleren naar je werk kunnen."),
            (true, "Een zaak met strenge kledingregels."),
            (false, "Een kantine waar directie en personeel aan dezelfde tafel eten."),
            (true, "Een kantoor waar het er altijd netjes en zakelijk uitziet."),
            (false, "Een plek die je mag versieren met eigen foto's en planten."),
        ]),
        new(CulturePersonalityCatalog.Informal, "Voorbeeld: je wilt een dag ruilen. Hoe regel je dat?",
        [
            (false, "Een dag ruilen met een kort appje."),
            (true, "Vrij vragen met een officieel formulier."),
            (false, "Een directeur bij wie je zo binnenloopt."),
            (true, "Een afspraak maken als je iemand van de leiding wilt spreken."),
            (false, "Dingen snel regelen bij het koffieapparaat."),
        ]),
        new(CulturePersonalityCatalog.Informal, "Voorbeeld: er is overleg. Hoe gaat het eraan toe?",
        [
            (false, "Overleg aan de keukentafel in plaats van in een vergaderzaal."),
            (true, "Vergaderen met een vaste agenda en een verslag."),
            (false, "Hardop mogen zeggen dat iets een slecht plan is."),
            (true, "Afspraken die altijd op papier komen."),
            (false, "Nieuws horen van je collega's en niet via een officiële brief."),
        ]),
        new(CulturePersonalityCatalog.Informal, "Voorbeeld: iemand in het team is jarig. Wat gebeurt er dan?",
        [
            (false, "Een bedrijf dat verjaardagen viert met taart."),
            (true, "Een bedrijf waar werk en privé helemaal gescheiden blijven."),
            (false, "Elke vrijdag samen iets drinken na de dienst."),
            (true, "Een baan waar je collega's niets over je thuis vragen."),
            (false, "Een groepsapp vol foto's en grappen."),
        ]),

        // Collaboration — 25 items
        new(CulturePersonalityCatalog.Collaboration, "Voorbeeld: er moet een grote bestelling weg. Hoe is het werk verdeeld?",
        [
            (false, "Een klus die je met een paar mensen tegelijk doet."),
            (true, "Een deel van het werk waar niemand anders aan komt."),
            (false, "Een ploeg die samen begint en samen naar huis gaat."),
            (true, "De meeste uren van de dag alleen werken."),
            (false, "Werk dat alleen lukt als iedereen meedoet."),
        ]),
        new(CulturePersonalityCatalog.Collaboration, "Voorbeeld: je komt binnen op je werk. Waar is jouw plek?",
        [
            (false, "Een ruimte waarin het hele team bij elkaar zit."),
            (true, "Een eigen kamer met de deur dicht."),
            (false, "Een grote tafel waaraan je met anderen werkt."),
            (true, "Een baan waarbij je niemand om je heen hebt."),
            (false, "Een werkvloer waar altijd iemand naast je staat."),
        ]),
        new(CulturePersonalityCatalog.Collaboration, "Voorbeeld: de dag begint. Is er eerst overleg of gaat iedereen aan de slag?",
        [
            (false, "Elke dag beginnen met een kort gesprek met de hele ploeg."),
            (true, "Een werkplek met zo weinig mogelijk overleg."),
            (false, "Een vaste maat met wie je alles bespreekt."),
            (true, "Een handleiding waarin je zelf het antwoord opzoekt."),
            (false, "Plannen die het team samen maakt."),
        ]),
        new(CulturePersonalityCatalog.Collaboration, "Voorbeeld: het doel van deze maand is gehaald. Wie krijgt de beloning?",
        [
            (false, "Een bonus die de hele groep samen verdeelt."),
            (true, "Een bonus voor wat jij alleen hebt bereikt."),
            (false, "Doelen die voor het hele team gelden."),
            (true, "Een lijst waarop ieders eigen resultaat staat."),
            (false, "Een bedrijf waar afdelingen veel samen doen."),
        ]),
        new(CulturePersonalityCatalog.Collaboration, "Voorbeeld: een collega is ziek. Wie doet dat werk?",
        [
            (false, "Een team waarin mensen elkaars werk kunnen overnemen."),
            (true, "Een taak die blijft liggen tot jij er weer bent."),
            (false, "Een vak leren door met een ander mee te lopen."),
            (true, "Leren met een cursus die je alleen achter een scherm volgt."),
            (false, "Een rooster dat jullie onderling verdelen."),
        ]),

        // Flexibility — 25 items
        new(CulturePersonalityCatalog.Flexibility, "Voorbeeld: het is acht uur 's ochtends. Weet je al hoe je dag eruitziet?",
        [
            (false, "Een baan waarin geen dag hetzelfde is."),
            (true, "Altijd op dezelfde tijd beginnen en stoppen."),
            (false, "Pas in de ochtend horen wat er die dag moet gebeuren."),
            (true, "Een vaste lijst met taken voor elke dag."),
            (false, "Een planning die tijdens de dag nog kan veranderen."),
        ]),
        new(CulturePersonalityCatalog.Flexibility, "Voorbeeld: je krijgt je rooster voor volgende week. Hoe ziet dat eruit?",
        [
            (false, "Wisselende diensten in plaats van vaste dagen."),
            (true, "Een rooster dat maanden vooruit bekend is."),
            (false, "De ene week veel uren werken en de andere week weinig."),
            (true, "Elke week dezelfde vrije dag hebben."),
            (false, "Een bericht krijgen of je vandaag extra wilt komen werken."),
        ]),
        new(CulturePersonalityCatalog.Flexibility, "Voorbeeld: je gaat naar je werk. Is dat elke dag dezelfde plek?",
        [
            (false, "Een baan waarbij je steeds op andere plekken bent."),
            (true, "Elke dag naar hetzelfde adres rijden."),
            (false, "Een bedrijf met meer vestigingen waar je kunt invallen."),
            (true, "Een bureau of kluisje dat altijd van jou is."),
            (false, "De ene dag buiten werken en de andere dag binnen."),
        ]),
        new(CulturePersonalityCatalog.Flexibility, "Voorbeeld: op een andere afdeling is hulp nodig. Hoort dat bij jouw werk?",
        [
            (false, "Een functie waarin je drie of vier rollen hebt."),
            (true, "Een functie met steeds dezelfde taken."),
            (false, "Bijspringen op een andere afdeling als het daar druk is."),
            (true, "Eén vak waarin je jarenlang hetzelfde werk doet."),
            (false, "Werk waar onverwachte klussen bij horen."),
        ]),
        new(CulturePersonalityCatalog.Flexibility, "Voorbeeld: een klant belt met een spoedvraag. Wat gebeurt er met het plan?",
        [
            (false, "Een bedrijf dat het plan omgooit als een klant iets anders wil."),
            (true, "Een bedrijf dat het plan altijd volgt, ook bij spoed."),
            (false, "Halverwege de dag met iets heel anders beginnen."),
            (true, "Een week die precies gaat zoals hij gepland was."),
            (false, "Een zaak waar het in de zomer heel anders is dan in de winter."),
        ]),

        // Innovation — 25 items
        new(CulturePersonalityCatalog.Innovation, "Voorbeeld: iemand in het bedrijf heeft een idee. Wat gebeurt ermee?",
        [
            (false, "Een bedrijf dat ideeën van het personeel meteen test."),
            (true, "Een bedrijf dat alleen verandert als het echt moet."),
            (false, "Een middag per maand om samen nieuwe plannen te bedenken."),
            (true, "Een baas die zegt: zo doen we het hier altijd."),
            (false, "Een prijs voor het beste idee van het jaar."),
        ]),
        new(CulturePersonalityCatalog.Innovation, "Voorbeeld: er komt een nieuw apparaat op de markt. Wanneer heeft jouw werk het?",
        [
            (false, "Een bedrijf dat als eerste met nieuwe techniek werkt."),
            (true, "Machines en programma's die al jaren hetzelfde zijn."),
            (false, "Werken met robots, apps of slimme machines."),
            (true, "Een bedrijf dat wacht tot anderen iets nieuws hebben getest."),
            (false, "Een plek waar je proefversies van programma's krijgt."),
        ]),
        new(CulturePersonalityCatalog.Innovation, "Voorbeeld: kijk naar wat het bedrijf verkoopt. Is dat elk jaar iets anders?",
        [
            (false, "Een bedrijf dat vaak met nieuwe producten komt."),
            (true, "Een zaak die al vijftig jaar hetzelfde maakt."),
            (false, "Een jong bedrijf dat nog van alles uitzoekt."),
            (true, "Een bekend bedrijf met een lange geschiedenis."),
            (false, "Een merk dat dingen anders doet dan de rest."),
        ]),
        new(CulturePersonalityCatalog.Innovation, "Voorbeeld: het werk kan misschien sneller. Wordt dat uitgezocht?",
        [
            (false, "Een team dat elke paar maanden kijkt wat er beter kan."),
            (true, "Vaste methodes die iedereen uit zijn hoofd kent."),
            (false, "Een werkplek waar een proef ook mag mislukken."),
            (true, "Een vak dat je leert zoals het altijd is gedaan."),
            (false, "Op bezoek gaan bij andere bedrijven om iets nieuws te zien."),
        ]),
        new(CulturePersonalityCatalog.Innovation, "Voorbeeld: over vijf jaar bestaat je functie nog. Ziet die er dan anders uit?",
        [
            (false, "Een functie die elk jaar een beetje verandert."),
            (true, "Een beroep dat over tien jaar nog precies zo bestaat."),
            (false, "Een bedrijf dat proeven doet met andere werktijden."),
            (true, "Een bedrijf waar oude gewoontes worden bewaard."),
            (false, "Elk jaar les krijgen in een nieuwe techniek."),
        ]),

        // PeopleFirst — 25 items
        new(CulturePersonalityCatalog.PeopleFirst, "Voorbeeld: je begint aan je dienst. Waar begint je baas over?",
        [
            (false, "Een baas die vraagt hoe het thuis gaat."),
            (true, "Een baas die vooral naar de cijfers kijkt."),
            (false, "Een baas die weet wat je naast je werk doet."),
            (true, "Een baas die kort zegt hoeveel er vandaag af moet."),
            (false, "Twee keer per jaar een gesprek dat alleen over jou gaat."),
        ]),
        new(CulturePersonalityCatalog.PeopleFirst, "Voorbeeld: het is het eind van de maand. Waar gaat het gesprek over?",
        [
            (false, "Een bedrijf dat een goede sfeer net zo belangrijk vindt als omzet."),
            (true, "Een scherm aan de muur met de verkoop van vandaag."),
            (false, "Een beoordeling waarin meetelt hoe je met anderen omgaat."),
            (true, "Een bedrijf waar je hogerop komt door de beste cijfers."),
            (false, "Een feestje als iemand iets moeilijks heeft geleerd."),
        ]),
        new(CulturePersonalityCatalog.PeopleFirst, "Voorbeeld: je kind of je moeder is ziek. Hoe gaat het bedrijf daarmee om?",
        [
            (false, "Een bedrijf dat je vrij geeft als er thuis iets is."),
            (true, "Een bedrijf waar het werk altijd voorgaat."),
            (false, "Een rooster dat rekening houdt met je gezin."),
            (true, "Een contract waarin staat hoeveel je per maand moet halen."),
            (false, "Iemand op het werk bij wie je terechtkunt met zorgen."),
        ]),
        new(CulturePersonalityCatalog.PeopleFirst, "Voorbeeld: er staat een rij klanten. Wat telt het meest?",
        [
            (false, "De tijd mogen nemen voor een klant die wil praten."),
            (true, "Zo veel mogelijk klanten per uur helpen."),
            (false, "Werk dat om mensen draait en niet om aantallen."),
            (true, "Een teller die laat zien hoeveel je al hebt gedaan."),
            (false, "Een winkel waar een goed gesprek meer telt dan een snelle verkoop."),
        ]),
        new(CulturePersonalityCatalog.PeopleFirst, "Voorbeeld: iemand kan het werk niet goed bijhouden. Wat doet het bedrijf?",
        [
            (false, "Een bedrijf dat mensen de tijd geeft om het werk te leren."),
            (true, "Een bedrijf dat snel afscheid neemt van wie te weinig haalt."),
            (false, "Een zaak waar ook mensen met een beperking meewerken."),
            (true, "Een bedrijf waar je meer verdient als je meer verkoopt."),
            (false, "Een baas die het voor zijn mensen opneemt."),
        ]),
    ];
}
