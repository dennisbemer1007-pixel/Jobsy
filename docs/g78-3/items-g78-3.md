# g78-3 — 80 items (v2, COTAN revision)

Source of truth: `items-g78-3.json`. This file is the same data as readable tables. **Status: DRAFT v2 — waiting for Dennis's approval.** After approval, copy every Dutch text literally.

Answer scale: 1 = Veel meer A · 2 = Een beetje meer A · 3 = Allebei even · 4 = Een beetje meer B · 5 = Veel meer B.

`categoryA`/`categoryB` = the scale whose **high** pole is that side. `—` on one side of a single-scale item = the **low** pole of the scale on the other side (it is not a foil any more).

## Scales

| Model | Scale | Label (NL) | Items | High pole on A | High pole on B | Positions |
|---|---|---|---|---|---|---|
| Competence | Samenwerken | Samenwerken | 6 | 3 | 3 | 2, 7, 10, 14, 68, 76 |
| Competence | Resultaatgerichtheid | Doorzetten en afmaken | 6 | 3 | 3 | 3, 9, 13, 19, 63, 79 |
| Competence | Stressbestendigheid | Rustig blijven | 6 | 3 | 3 | 8, 12, 16, 20, 66, 75 |
| Competence | Innovatie | Nieuwe dingen bedenken | 6 | 3 | 3 | 4, 11, 17, 69, 72, 77 |
| Competence | Extraversie | Energie van mensen | 6 | 3 | 3 | 1, 5, 15, 18, 71, 78 |
| Career | Realistic | R · Aanpakken met je handen | 10 | 5 | 5 | 22, 24, 28, 31, 33, 35, 39, 47, 61, 64 |
| Career | Investigative | I · Uitzoeken hoe het zit | 10 | 5 | 5 | 21, 24, 26, 29, 33, 36, 38, 40, 43, 67 |
| Career | Artistic | A · Iets moois of nieuws maken | 10 | 5 | 5 | 23, 28, 30, 34, 36, 39, 62, 67, 70, 80 |
| Career | Social | S · Mensen helpen en uitleggen | 10 | 5 | 5 | 23, 25, 29, 31, 34, 37, 43, 61, 65, 73 |
| Career | Enterprising | E · Leiden en overtuigen | 10 | 5 | 5 | 21, 25, 30, 32, 37, 40, 47, 55, 64, 70 |
| Career | Conventional | C · Netjes ordenen | 10 | 5 | 5 | 22, 26, 32, 35, 38, 55, 62, 65, 73, 80 |
| Values | Autonomy | Zelf kiezen | 6 | 3 | 3 | 41, 45, 51, 53, 56, 59 |
| Values | Stability | Zekerheid | 6 | 3 | 3 | 42, 45, 49, 52, 56, 60 |
| Values | Connection | Erbij horen | 6 | 3 | 3 | 42, 46, 50, 52, 54, 59 |
| Values | Achievement | Beter worden | 6 | 3 | 3 | 44, 46, 49, 51, 54, 58 |
| Values | Impact | Iets goeds doen voor anderen | 6 | 3 | 3 | 41, 44, 50, 53, 58, 60 |

## Items

| Pos | Id | Part | Role | Model | categoryA | categoryB | Keying | textA | textB | voorbeeld | jeA | jeB | Source |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| — | **1 Koraalrif** · "Hoe ben jij?" | | | | | | | | | | | | |
| 1 | 9010 | 1 Koraalrif | scored | Competence | Extraversie | — | single (A) | Ik voel me fijn in een drukke, grote groep. | Ik voel me fijn in een klein groepje of met één vriend. | Stel je voor: er is een feestje. Ga je het liefst de grote kring in, of zit je liever met één iemand? | Je voelt je fijn in een drukke, grote groep. | Je voelt je fijn in een klein groepje of met één vriend. | existing-g78-2 |
| 2 | 9203 | 1 Koraalrif | scored | Competence | — | Samenwerken | single (B) | Ik schrijf het antwoord alvast op. | Ik bespreek het eerst met mijn groepje. | Stel je voor: je weet het antwoord al, maar je groepje nog niet. | Als je het antwoord al weet, schrijf je het alvast op. | Als je het antwoord al weet, bespreek je het eerst met je groepje. | new-v2 |
| 3 | 9007 | 1 Koraalrif | scored | Competence | Resultaatgerichtheid | — | single (A) | Ik maak eerst een plan, dan begin ik. | Ik begin meteen en kijk wel waar ik uitkom. | Stel je voor: je hebt een werkstuk. Wat doe jij als eerste? | Je maakt eerst een plan, dan begin je. | Je begint meteen en kijkt wel waar je uitkomt. | existing-g78-2 |
| 4 | 9064 | 1 Koraalrif | scored | Competence | Innovatie | — | single (A) | Als iets niet lukt, probeer ik een heel andere aanpak. | Als iets niet lukt, probeer ik dezelfde aanpak nog eens goed. | Stel je voor: je toren van blokken valt steeds om. | Als iets niet lukt, probeer je een heel andere aanpak. | Als iets niet lukt, probeer je dezelfde aanpak nog eens goed. | g78-3-draft-unchanged |
| 5 | 9216 | 1 Koraalrif | scored | Competence | — | Extraversie | single (B) | Ik kijk eerst rustig hoe de nieuwe leerling is. | Ik ga meteen naar de nieuwe leerling toe om te kletsen. | Stel je voor: er komt een nieuwe leerling in je klas. | Je kijkt eerst rustig hoe de nieuwe leerling is. | Je gaat meteen naar de nieuwe leerling toe om te kletsen. | new-v2 |
| 6 | 9081 | 1 Koraalrif | consistency-pair-1 | — | — | — | — | Ik leer iets nieuws het liefst uit een boek. | Ik leer iets nieuws het liefst uit een filmpje. | Stel je voor: je wilt weten hoe een vulkaan werkt. | — | — | g78-3-draft-unchanged |
| 7 | 9061 | 1 Koraalrif | scored | Competence | Samenwerken | — | single (A) | Bij ruzie over een spel zoek ik een oplossing waar iedereen blij mee is. | Bij ruzie over een spel zeg ik duidelijk wat ik zelf wil. | Stel je voor: in de pauze wil de helft voetballen en de andere helft tikkertje. | Bij ruzie over een spel zoek je een oplossing waar iedereen blij mee is. | Bij ruzie over een spel zeg je duidelijk wat je zelf wilt. | g78-3-draft-unchanged |
| 8 | 9063 | 1 Koraalrif | scored | Competence | Stressbestendigheid | — | single (A) | Als er veel tegelijk moet, kan ik dat goed aan. | Als er veel tegelijk moet, doe ik liever één ding per keer. | Stel je voor: je hebt op één dag een toets, een spreekbeurt en training. | Als er veel tegelijk moet, kun je dat goed aan. | Als er veel tegelijk moet, doe je liever één ding per keer. | g78-3-draft-unchanged |
| 9 | 9206 | 1 Koraalrif | scored | Competence | — | Resultaatgerichtheid | single (B) | Ik oefen een paar keer, dan gaat het vast goed. | Ik oefen net zo lang tot alles goed gaat. | Stel je voor: je oefent voor een spreekbeurt. | Je oefent een paar keer, dan gaat het vast goed. | Je oefent net zo lang tot alles goed gaat. | new-v2 |
| 10 | 9006 | 1 Koraalrif | scored | Competence | Samenwerken | — | single (A) | Ik help liever een klasgenoot die vastzit. | Ik werk liever rustig verder aan mijn eigen blad. | Stel je voor: je buur snapt een som niet, en jij hebt zelf ook nog werk. | Je helpt liever een klasgenoot die vastzit. | Je werkt liever rustig verder aan je eigen blad. | existing-g78-2 |
| 11 | 9004 | 1 Koraalrif | scored | Competence | Innovatie | — | single (A) | Ik bedenk graag een nieuwe manier om iets te doen. | Ik doe het liever zoals we het altijd doen. | Stel je voor: bij techniek mag je een brug bouwen. Verzin jij een nieuwe vorm, of doe je het zoals het voorbeeld? | Je bedenkt graag een nieuwe manier om iets te doen. | Je doet het liever zoals we het altijd doen. | existing-g78-2 |
| 12 | 9208 | 1 Koraalrif | scored | Competence | — | Stressbestendigheid | single (B) | Als de tijd bijna om is, word ik een beetje onrustig. | Als de tijd bijna om is, blijf ik gewoon rustig. | Stel je voor: je zit in een toets en de tijd is bijna om. | Als de tijd bijna om is, word je een beetje onrustig. | Als de tijd bijna om is, blijf je gewoon rustig. | new-v2 |
| 13 | 9062 | 1 Koraalrif | scored | Competence | Resultaatgerichtheid | — | single (A) | Ik ga door tot mijn werk helemaal af is. | Ik stop als het goed genoeg is en doe dan iets anders. | Stel je voor: je knutselwerk is bijna af en de bel gaat zo. | Je gaat door tot je werk helemaal af is. | Je stopt als het goed genoeg is en doet dan iets anders. | g78-3-draft-unchanged |
| 14 | 9202 | 1 Koraalrif | scored | Competence | — | Samenwerken | single (B) | Ik probeer zelf zo vaak mogelijk te scoren. | Ik speel de bal graag over naar iemand die vrij staat. | Stel je voor: je speelt een partijtje voetbal of trefbal. | Bij een balspel probeer je zelf zo vaak mogelijk te scoren. | Bij een balspel speel je de bal graag over naar iemand die vrij staat. | new-v2 |
| 15 | 9005 | 1 Koraalrif | scored | Competence | Extraversie | — | single (A) | In een nieuwe groep praat ik snel met anderen. | In een nieuwe groep kijk ik eerst rustig rond. | Stel je voor: het is de eerste dag van schoolkamp. Wat doe jij het eerst? | In een nieuwe groep praat je snel met anderen. | In een nieuwe groep kijk je eerst rustig rond. | existing-g78-2 |
| 16 | 9013 | 1 Koraalrif | scored | Competence | Stressbestendigheid | — | single (A) | Als iets misgaat, probeer ik het opnieuw. | Als iets misgaat, heb ik even tijd nodig om bij te komen. | Stel je voor: een wedstrijd of opdracht gaat mis. Wat past het best bij jou? | Als iets misgaat, probeer je het opnieuw. | Als iets misgaat, heb je even tijd nodig om bij te komen. | existing-g78-2 |
| 17 | 9211 | 1 Koraalrif | scored | Competence | — | Innovatie | single (B) | Ik bouw het liefst wat op het plaatje staat. | Ik verzin het liefst zelf iets nieuws. | Stel je voor: je krijgt een doos met bouwsteentjes. | Met bouwsteentjes bouw je het liefst wat op het plaatje staat. | Met bouwsteentjes verzin je het liefst zelf iets nieuws. | new-v2 |
| 18 | 9214 | 1 Koraalrif | scored | Competence | Extraversie | — | single (A) | Ik steek graag mijn vinger op. | Ik luister liever naar wat de anderen vertellen. | Stel je voor: de leraar vraagt wie iets aan de klas wil vertellen. | Je steekt graag je vinger op als je iets aan de klas mag vertellen. | Je luistert liever naar wat de anderen aan de klas vertellen. | new-v2 |
| 19 | 9205 | 1 Koraalrif | scored | Competence | — | Resultaatgerichtheid | single (B) | Ik lever mijn rekenblad meteen in. | Ik kijk mijn rekenblad nog een keer na. | Stel je voor: je bent klaar met je rekenblad. | Als je klaar bent met je werk, lever je het meteen in. | Als je klaar bent met je werk, kijk je alles nog een keer na. | new-v2 |
| 20 | 9003 | 1 Koraalrif | scored | Competence | Stressbestendigheid | — | single (A) | Als iets tegenzit, ga ik rustig verder. | Als iets tegenzit, wil ik even stoppen en later verder gaan. | Stel je voor: je krijgt een laag cijfer terug. Wat doe jij daarna het liefst? | Als iets tegenzit, ga je rustig verder. | Als iets tegenzit, wil je even stoppen en later verder gaan. | existing-g78-2 |
| — | **puzzle after 20** | | | | | | | | | | | | |
| — | **2 Schatgrot** · "Wat doe je graag?" | | | | | | | | | | | | |
| 21 | 9066 | 2 Schatgrot | scored | Career | Enterprising | Investigative | contrast | Ik overtuig de klas graag van mijn plan voor het schoolreisje. | Ik zoek liever eerst alles op over de plek van het schoolreisje. | Stel je voor: de klas mag meebeslissen over het schoolreisje. | Je overtuigt de klas graag van je plan voor het schoolreisje. | Je zoekt liever eerst alles op over de plek van het schoolreisje. | g78-3-draft-unchanged |
| 22 | 9225 | 2 Schatgrot | scored | Career | Conventional | Realistic | contrast | Ik houd graag bij wie welke ballen heeft geleend. | Ik maak graag kapotte spullen weer heel. | Stel je voor: je mag helpen met de spullen van de gymles. | Je houdt graag bij wie welke ballen heeft geleend. | Je maakt graag kapotte spullen weer heel. | new-v2 |
| 23 | 9233 | 2 Schatgrot | scored | Career | Social | Artistic | contrast | Ik ontvang graag de bezoekers en laat ze alles zien. | Ik maak graag de versiering voor de gang. | Stel je voor: de school houdt een open dag. | Je ontvangt graag de bezoekers en laat ze alles zien. | Je maakt graag de versiering voor de gang. | new-v2 |
| 24 | 9219 | 2 Schatgrot | scored | Career | Investigative | Realistic | contrast | Ik bekijk graag met een vergrootglas hoe een kever eruitziet. | Ik timmer graag een vogelhuisje van hout. | Stel je voor: het is natuurmiddag op school. | Je bekijkt graag met een vergrootglas hoe een kever eruitziet. | Je timmert graag een vogelhuisje van hout. | new-v2 |
| 25 | 9236 | 2 Schatgrot | scored | Career | Social | Enterprising | contrast | Ik moedig graag kinderen aan die het spannend vinden. | Ik ben graag de aanvoerder die zegt wat we doen. | Stel je voor: jullie doen een groot spel met de hele school. | Je moedigt graag kinderen aan die het spannend vinden. | Je bent graag de aanvoerder die zegt wat jullie doen. | new-v2 |
| 26 | 9231 | 2 Schatgrot | scored | Career | Conventional | Investigative | contrast | Ik sorteer de schelpen graag op soort en grootte. | Ik zoek graag uit welk dier in een schelp heeft gewoond. | Stel je voor: de klas heeft een grote bak met schelpen. | Je sorteert de schelpen graag op soort en grootte. | Je zoekt graag uit welk dier in een schelp heeft gewoond. | new-v2 |
| 27 | 9082 | 2 Schatgrot | consistency-pair-2 | — | — | — | — | Ik schrijf een verhaal het liefst met pen op papier. | Ik schrijf een verhaal het liefst op een computer of tablet. | Stel je voor: je moet een verhaal schrijven voor de klas. | — | — | g78-3-draft-unchanged |
| 28 | 9221 | 2 Schatgrot | scored | Career | Artistic | Realistic | contrast | Ik bedenk graag een nieuw dansje. | Ik bouw graag het podium met echt gereedschap. | Stel je voor: groep 8 maakt een musical. | Je bedenkt graag een nieuw dansje. | Je bouwt graag het podium met echt gereedschap. | new-v2 |
| 29 | 9228 | 2 Schatgrot | scored | Career | Investigative | Social | contrast | Ik doe graag zelf een proefje om iets te ontdekken. | Ik help graag een groepje jongere kinderen met hun proefje. | Stel je voor: het is wetenschapsweek op school. | Je doet graag zelf een proefje om iets te ontdekken. | Je helpt graag een groepje jongere kinderen met hun proefje. | new-v2 |
| 30 | 9234 | 2 Schatgrot | scored | Career | Artistic | Enterprising | contrast | Ik ontwerp graag het logo van de club. | Ik ben graag de leider van de club. | Stel je voor: jullie beginnen een eigen club in de klas. | Je ontwerpt graag een logo voor een club. | Je bent graag de leider van een club. | new-v2 |
| 31 | 9019 | 2 Schatgrot | scored | Career | Social | Realistic | contrast | Ik leg iemand liever iets uit. | Ik bouw of maak liever iets met mijn handen. | Stel je voor: een klasgenoot snapt de som niet, en er ligt ook een bouwopdracht. Wat trek je het meest? | Je legt iemand liever iets uit. | Je bouwt of maakt liever iets met je handen. | existing-g78-2 |
| 32 | 9240 | 2 Schatgrot | scored | Career | Enterprising | Conventional | contrast | Ik ben graag de baas van de schoolkrant. | Ik controleer graag of alle woorden goed geschreven zijn. | Stel je voor: jullie maken een schoolkrant. | Je bent graag de baas van de schoolkrant. | Je controleert graag of alle woorden goed geschreven zijn. | new-v2 |
| 33 | 9218 | 2 Schatgrot | scored | Career | Realistic | Investigative | contrast | Ik zet graag de plantenbakken in elkaar. | Ik onderzoek graag welke plant het snelst groeit. | Stel je voor: de klas krijgt een moestuin. | Je zet graag de plantenbakken in elkaar. | Je onderzoekt graag welke plant het snelst groeit. | new-v2 |
| 34 | 9232 | 2 Schatgrot | scored | Career | Artistic | Social | contrast | Ik maak graag een mooie poster over mijn lievelingsboek. | Ik lees graag voor aan de kleuters. | Stel je voor: het is Kinderboekenweek. | Je maakt graag een mooie poster over je lievelingsboek. | Je leest graag voor aan de kleuters. | new-v2 |
| 35 | 9224 | 2 Schatgrot | scored | Career | Realistic | Conventional | contrast | Ik zet graag de nieuwe boekenkast in elkaar. | Ik zet graag alle boeken op de goede volgorde. | Stel je voor: de klas krijgt een nieuwe boekenhoek. | Je zet graag de nieuwe boekenkast in elkaar. | Je zet graag alle boeken op de goede volgorde. | new-v2 |
| 36 | 9227 | 2 Schatgrot | scored | Career | Artistic | Investigative | contrast | Ik schrijf graag een spannend verhaal over een dier. | Ik zoek graag uit hoe dieren de winter doorkomen. | Stel je voor: je maakt een werkstuk over dieren. | Je schrijft graag een spannend verhaal over een dier. | Je zoekt graag uit hoe dieren de winter doorkomen. | new-v2 |
| 37 | 9237 | 2 Schatgrot | scored | Career | Enterprising | Social | contrast | Ik zit graag in de leerlingenraad en beslis mee over de school. | Ik oefen graag lezen met een kind uit groep 4. | Stel je voor: je mag kiezen wat je extra doet op school. | Je zit graag in de leerlingenraad en beslist mee over de school. | Je oefent graag lezen met een kind uit groep 4. | new-v2 |
| 38 | 9230 | 2 Schatgrot | scored | Career | Investigative | Conventional | contrast | Ik zoek graag uit waarom het de ene dag warmer is dan de andere. | Ik schrijf de temperatuur graag elke dag netjes in een tabel. | Stel je voor: de klas houdt een maand lang het weer bij. | Je zoekt graag uit waarom het de ene dag warmer is dan de andere. | Je schrijft de temperatuur graag elke dag netjes in een tabel. | new-v2 |
| 39 | 9220 | 2 Schatgrot | scored | Career | Realistic | Artistic | contrast | Ik maak graag een wiebelende tafel weer stevig. | Ik schilder graag een vrolijke tekening op de muur. | Stel je voor: jullie lokaal wordt opgeknapt. | Je maakt graag een wiebelende tafel weer stevig. | Je schildert graag een vrolijke tekening op de muur. | new-v2 |
| 40 | 9065 | 2 Schatgrot | scored | Career | Investigative | Enterprising | contrast | Ik zoek graag zelf uit hoe iets in de natuur werkt. | Ik verkoop graag zelfgemaakte spullen op de schoolmarkt. | Stel je voor: het is projectweek en je mag zelf kiezen wat je doet. | Je zoekt graag zelf uit hoe iets in de natuur werkt. | Je verkoopt graag zelfgemaakte spullen op de schoolmarkt. | g78-3-draft-unchanged |
| — | **puzzle after 40** + Pauze-eiland | | | | | | | | | | | | |
| — | **3 Vuurtoren** · "Wat vind je belangrijk?" | | | | | | | | | | | | |
| 41 | 9247 | 3 Vuurtoren | scored | Values | Autonomy | Impact | contrast | Ik kies een project waarbij ik alles zelf mag bedenken. | Ik kies een project waarmee we iets doen voor oudere mensen in de buurt. | Stel je voor: jullie mogen een klassenproject kiezen. | Je kiest een project waarbij je alles zelf mag bedenken. | Je kiest een project waarmee jullie iets doen voor oudere mensen in de buurt. | new-v2 |
| 42 | 9243 | 3 Vuurtoren | scored | Values | Connection | Stability | contrast | Ik wil een team waarin ik me echt thuis voel. | Ik wil elke dag precies weten wat ik moet doen. | Stel je voor: je bent volwassen en hebt een baan. | Later wil je een team waarin je je echt thuis voelt. | Later wil je elke dag precies weten wat je moet doen. | new-v2 |
| 43 | 9229 | 3 Vuurtoren | scored | Career | Social | Investigative | contrast | Ik leer klasgenoten graag hoe ze de robot besturen. | Ik zoek graag zelf uit hoe de robot vanbinnen werkt. | Stel je voor: er staat een nieuwe robot in de klas. | Je leert klasgenoten graag hoe ze de robot besturen. | Je zoekt graag zelf uit hoe de robot vanbinnen werkt. | new-v2 |
| 44 | 9244 | 3 Vuurtoren | scored | Values | Achievement | Impact | contrast | Ik wil later heel goed worden in mijn werk. | Ik wil later werk doen waar andere mensen iets aan hebben. | Stel je voor: je denkt na over wat voor werk je later wilt doen. | Je wilt later heel goed worden in je werk. | Je wilt later werk doen waar andere mensen iets aan hebben. | new-v2 |
| 45 | 9031 | 3 Vuurtoren | scored | Values | Autonomy | Stability | contrast | Ik kies zelf hoe ik mijn spreekbeurt doe. | Ik vind het fijn als de leraar precies zegt hoe het moet. | Stel je voor: je mag een spreekbeurt doen als filmpje, poster of proefje — of je krijgt een vaste vorm. | Je kiest zelf hoe je je spreekbeurt doet. | Je vindt het fijn als de leraar precies zegt hoe het moet. | existing-g78-2 |
| 46 | 9043 | 3 Vuurtoren | scored | Values | Achievement | Connection | contrast | Ik kies een moeilijke opdracht omdat ik beter wil worden. | Ik kies een opdracht die we samen leuk kunnen doen. | Stel je voor: je mag een opdracht kiezen. Moeilijk en leerzaam, of samen en gezellig? | Je kiest een moeilijke opdracht omdat je beter wilt worden. | Je kiest een opdracht die jullie samen leuk kunnen doen. | existing-g78-2 |
| 47 | 9223 | 3 Vuurtoren | scored | Career | Enterprising | Realistic | contrast | Ik haal graag andere klassen over om te komen. | Ik zorg graag dat de lampen en de geluidsboxen werken. | Stel je voor: jullie organiseren een disco voor de bovenbouw. | Je haalt graag andere klassen over om naar een feest te komen. | Je zorgt graag dat de lampen en de geluidsboxen werken. | new-v2 |
| 48 | 9083 | 3 Vuurtoren | attention (expected 3) | — | — | — | — | Lees goed: kies bij deze vraag de middelste knop. | De middelste knop heet "Allebei even". | Stel je voor: een opdracht vertelt je zelf welk antwoord je moet kiezen. | — | — | g78-3-draft-unchanged |
| 49 | 9251 | 3 Vuurtoren | scored | Values | Stability | Achievement | contrast | Ik kies opdrachten waarvan ik zeker weet dat ik ze kan. | Ik kies moeilijke opdrachten, zodat ik meer leer. | Stel je voor: je mag kiezen welke rekenopdrachten je deze week maakt. | Je kiest opdrachten waarvan je zeker weet dat je ze kunt. | Je kiest moeilijke opdrachten, zodat je meer leert. | new-v2 |
| 50 | 9249 | 3 Vuurtoren | scored | Values | Connection | Impact | contrast | Ik kies de club waar mijn vrienden ook naartoe gaan. | Ik kies de club die zorgt voor de natuur rond de school. | Stel je voor: je mag na schooltijd een club op school kiezen. | Je kiest de club waar je vrienden ook naartoe gaan. | Je kiest de club die zorgt voor de natuur rond de school. | new-v2 |
| 51 | 9252 | 3 Vuurtoren | scored | Values | Achievement | Autonomy | contrast | Ik wil vooral dat het mijn beste werkstuk ooit wordt. | Ik wil vooral zelf kiezen waar het over gaat. | Stel je voor: je gaat een werkstuk maken. | Bij een werkstuk wil je vooral dat het je beste ooit wordt. | Bij een werkstuk wil je vooral zelf kiezen waar het over gaat. | new-v2 |
| 52 | 9242 | 3 Vuurtoren | scored | Values | Stability | Connection | contrast | Ik wil vooral snel weten hoe alles in die klas gaat. | Ik wil vooral snel vrienden maken in die klas. | Stel je voor: je komt in een nieuwe klas. | In een nieuwe klas wil je vooral snel weten hoe alles gaat. | In een nieuwe klas wil je vooral snel vrienden maken. | new-v2 |
| 53 | 9246 | 3 Vuurtoren | scored | Values | Impact | Autonomy | contrast | Ik kies werk waarmee ik de wereld een beetje beter maak. | Ik kies werk waarin ik zelf bepaal hoe ik het doe. | Stel je voor: je mag later zelf je werk kiezen. | Je kiest werk waarmee je de wereld een beetje beter maakt. | Je kiest werk waarin je zelf bepaalt hoe je het doet. | new-v2 |
| 54 | 9032 | 3 Vuurtoren | scored | Values | Connection | Achievement | contrast | Ik vier iets liever met mijn vrienden. | Ik oefen liever extra om ergens beter in te worden. | Stel je voor: je hebt een vrij uur. Samen iets kleins vieren, of extra oefenen voor een trucje of toets? | Je viert iets liever met je vrienden. | Je oefent liever extra om ergens beter in te worden. | existing-g78-2 |
| 55 | 9241 | 3 Vuurtoren | scored | Career | Conventional | Enterprising | contrast | Ik tel graag de stemmen en schrijf ze precies op. | Ik haal graag anderen over om op mijn spel te stemmen. | Stel je voor: de klas kiest welk spel jullie vrijdag doen. | Je telt graag de stemmen en schrijft ze precies op. | Je haalt graag anderen over om op jouw spel te stemmen. | new-v2 |
| 56 | 9034 | 3 Vuurtoren | scored | Values | Stability | Autonomy | contrast | Ik vind een vast rooster fijn. | Ik kies liever zelf wat ik wanneer doe. | Stel je voor: een week met een vast rooster, of een week waarin jij de volgorde kiest. | Je vindt een vast rooster fijn. | Je kiest liever zelf wat je wanneer doet. | existing-g78-2 |
| 57 | 9084 | 3 Vuurtoren | consistency-pair-1 | — | — | — | — | Als ik iets wil weten, pak ik het liefst een boek. | Als ik iets wil weten, kijk ik het liefst een filmpje. | Stel je voor: je maakt een spreekbeurt over dieren. | — | — | g78-3-draft-unchanged |
| 58 | 9245 | 3 Vuurtoren | scored | Values | Impact | Achievement | contrast | Ik help graag mee om de buurt van de school groener te maken. | Ik doe graag mee aan een wedstrijd om te laten zien wat ik kan. | Stel je voor: je mag kiezen wat je doet op de projectmiddag. | Je helpt graag mee om de buurt van de school groener te maken. | Je doet graag mee aan een wedstrijd om te laten zien wat je kunt. | new-v2 |
| 59 | 9248 | 3 Vuurtoren | scored | Values | Autonomy | Connection | contrast | In de pauze bepaal ik graag zelf wat ik ga doen. | In de pauze doe ik graag mee met wat mijn vrienden doen. | Stel je voor: het is pauze. | In de pauze bepaal je graag zelf wat je gaat doen. | In de pauze doe je graag mee met wat je vrienden doen. | new-v2 |
| 60 | 9250 | 3 Vuurtoren | scored | Values | Impact | Stability | contrast | Ik let er graag op dat de klas zuinig is met stroom en papier. | Ik kies graag een taak die elke dag op dezelfde manier gaat. | Stel je voor: je mag een vaste taak in de klas kiezen. | Je let er graag op dat de klas zuinig is met stroom en papier. | Je kiest graag een taak die elke dag op dezelfde manier gaat. | new-v2 |
| — | **puzzle after 60** | | | | | | | | | | | | |
| — | **4 Lagune** · "Nog meer over jou" | | | | | | | | | | | | |
| 61 | 9068 | 4 Lagune | scored | Career | Realistic | Social | contrast | Ik repareer graag een lekke fietsband. | Ik leg graag aan een jonger kind uit hoe iets werkt. | Stel je voor: je mag in de pauze helpen bij de fietsenstalling of bij de kleuterklas. | Je repareert graag een lekke fietsband. | Je legt graag aan een jonger kind uit hoe iets werkt. | g78-3-draft-unchanged |
| 62 | 9067 | 4 Lagune | scored | Career | Artistic | Conventional | contrast | Ik maak graag de kostuums en het decor. | Ik houd graag bij wie wanneer op moet. | Stel je voor: jullie maken samen een toneelstuk. | Je maakt graag de kostuums en het decor. | Je houdt graag bij wie wanneer op moet. | g78-3-draft-unchanged |
| 63 | 9207 | 4 Lagune | scored | Competence | — | Resultaatgerichtheid | single (B) | Ik begin met de taak waar ik de meeste zin in heb. | Ik begin met de taak die het belangrijkst is. | Stel je voor: je hebt een lijstje met taken voor vandaag. | Je begint met de taak waar je de meeste zin in hebt. | Je begint met de taak die het belangrijkst is. | new-v2 |
| 64 | 9222 | 4 Lagune | scored | Career | Realistic | Enterprising | contrast | Ik verzorg graag de geiten en de kippen. | Ik bepaal graag wie welke taak krijgt. | Stel je voor: de klas helpt een dag mee op een kinderboerderij. | Je verzorgt graag de geiten en de kippen. | Je bepaalt graag wie welke taak krijgt. | new-v2 |
| 65 | 9239 | 4 Lagune | scored | Career | Conventional | Social | contrast | Ik tel graag of iedereen weer in de bus zit. | Ik let graag op de jongere kinderen in de bus. | Stel je voor: jullie gaan met twee groepen op schoolreisje. | Je telt graag of iedereen weer in de bus zit. | Je let graag op de jongere kinderen in de bus. | new-v2 |
| 66 | 9210 | 4 Lagune | scored | Competence | — | Stressbestendigheid | single (B) | Als het plan ineens verandert, moet ik even wennen. | Als het plan ineens verandert, ga ik er gewoon in mee. | Stel je voor: het plan voor vandaag verandert ineens. | Als het plan ineens verandert, moet je even wennen. | Als het plan ineens verandert, ga je er gewoon in mee. | new-v2 |
| 67 | 9226 | 4 Lagune | scored | Career | Investigative | Artistic | contrast | Ik zoek graag uit waarom de maan er steeds anders uitziet. | Ik maak graag een tekening van de sterrenhemel. | Stel je voor: de klas werkt over de ruimte. | Je zoekt graag uit waarom de maan er steeds anders uitziet. | Je maakt graag een tekening van de sterrenhemel. | new-v2 |
| 68 | 9201 | 4 Lagune | scored | Competence | — | Samenwerken | single (B) | Ik maak mijn eigen stuk en de anderen doen hun stuk. | Ik overleg steeds met de anderen hoe het samen past. | Stel je voor: jullie maken met een groepje een poster. | In een groepje maak je je eigen stuk en doen de anderen hun stuk. | In een groepje overleg je steeds met de anderen hoe het samen past. | new-v2 |
| 69 | 9009 | 4 Lagune | scored | Competence | Innovatie | — | single (A) | Ik kies liever een spel dat ik nog niet ken. | Ik kies liever een spel dat ik al goed ken. | Stel je voor: je mag kiezen tussen een bekend spel en een nieuw spel. | Je kiest liever een spel dat je nog niet kent. | Je kiest liever een spel dat je al goed kent. | existing-g78-2 |
| 70 | 9235 | 4 Lagune | scored | Career | Enterprising | Artistic | contrast | Ik vertel de directeur graag waarom ons plan goed is. | Ik maak graag een filmpje over ons plan. | Stel je voor: jullie hebben een plan voor een nieuw schoolplein. | Je vertelt de directeur graag waarom jullie plan goed is. | Je maakt graag een filmpje over jullie plan. | new-v2 |
| 71 | 9217 | 4 Lagune | scored | Competence | — | Extraversie | single (B) | Ik loop graag rustig en kijk om me heen. | Ik praat graag de hele weg met anderen. | Stel je voor: je loopt met de klas naar de bibliotheek. | Onderweg met de klas loop je graag rustig en kijk je om je heen. | Onderweg met de klas praat je graag de hele weg met anderen. | new-v2 |
| 72 | 9213 | 4 Lagune | scored | Competence | — | Innovatie | single (B) | Ik gebruik de manier die we in de les hebben geleerd. | Ik zoek of het ook op een andere manier kan. | Stel je voor: je moet een lastige som oplossen. | Bij een lastige som gebruik je de manier uit de les. | Bij een lastige som zoek je of het ook op een andere manier kan. | new-v2 |
| 73 | 9238 | 4 Lagune | scored | Career | Social | Conventional | contrast | Ik leg graag de spelregels uit aan wie ze nog niet kent. | Ik houd graag de punten van alle spelletjes bij. | Stel je voor: jullie houden een spelletjesmiddag in de klas. | Je legt graag de spelregels uit aan wie ze nog niet kent. | Je houdt graag de punten van alle spelletjes bij. | new-v2 |
| 74 | 9085 | 4 Lagune | consistency-pair-2 | — | — | — | — | Aantekeningen maak ik het liefst met pen en papier. | Aantekeningen maak ik het liefst op een computer of tablet. | Stel je voor: je maakt aantekeningen tijdens een les. | — | — | g78-3-draft-unchanged |
| 75 | 9209 | 4 Lagune | scored | Competence | — | Stressbestendigheid | single (B) | Na een foutje voor de klas denk ik er nog lang aan. | Na een foutje voor de klas ben ik het snel weer vergeten. | Stel je voor: je maakt een foutje terwijl de klas het ziet. | Na een foutje voor de klas denk je er nog lang aan. | Na een foutje voor de klas ben je het snel weer vergeten. | new-v2 |
| 76 | 9011 | 4 Lagune | scored | Competence | Samenwerken | — | single (A) | In een groep luister ik eerst naar wat anderen willen. | In een groep houd ik vooral vast aan mijn eigen idee. | Stel je voor: jullie moeten samen een idee kiezen. Wat doe jij het eerst? | In een groep luister je eerst naar wat anderen willen. | In een groep houd je vooral vast aan je eigen idee. | existing-g78-2 |
| 77 | 9212 | 4 Lagune | scored | Competence | — | Innovatie | single (B) | Ik kies een uitje dat de klas al kent en leuk vond. | Ik bedenk een uitje dat we nog nooit hebben gedaan. | Stel je voor: jullie bedenken een uitje voor de klas. | Je kiest een uitje dat de klas al kent en leuk vond. | Je bedenkt een uitje dat jullie nog nooit hebben gedaan. | new-v2 |
| 78 | 9215 | 4 Lagune | scored | Competence | — | Extraversie | single (B) | Ik vertel het eerst aan één goede vriend. | Ik vertel het meteen aan iedereen om me heen. | Stel je voor: je hebt een leuk nieuwtje. | Een leuk nieuwtje vertel je eerst aan één goede vriend. | Een leuk nieuwtje vertel je meteen aan iedereen om je heen. | new-v2 |
| 79 | 9204 | 4 Lagune | scored | Competence | Resultaatgerichtheid | — | single (A) | Ik begin deze week al aan de boekbespreking. | Ik begin volgende week aan de boekbespreking, er is nog tijd genoeg. | Stel je voor: je moet over twee weken een boekbespreking houden. | Je begint al vroeg aan een taak die over twee weken af moet. | Je begint later aan een taak die over twee weken af moet, want er is tijd genoeg. | new-v2 |
| 80 | 9027 | 4 Lagune | scored | Career | Conventional | Artistic | contrast | Ik werk graag met een lijstje dat ik kan afvinken. | Ik verzin liever zelf hoe het eruit moet zien. | Stel je voor: je hebt een project. Pak je een checklist, of bedenk je zelf de vorm? | Je werkt graag met een lijstje dat je kunt afvinken. | Je verzint liever zelf hoe het eruit moet zien. | existing-g78-2 |

## Changes vs draft 1 (commit 572136c)

| Id | Old pos | New pos | Status | Reason |
|---|---|---|---|---|
| 9001 | 1 | — | vervalt | Sociaal wenselijk en mat vooral meeleven, niet samenwerken. Vervangen door 9201. |
| 9002 | 2 | — | vervalt | Kant B klonk lui ('ik ga eerst iets leuks doen'). Vervangen door 9205 (gemeten kant op B). |
| 9003 | 3 | 20 | blijft | Tekst en schaal ongewijzigd. |
| 9061 | 4 | 7 | blijft | Tekst en schaal ongewijzigd. |
| 9004 | 5 | 11 | blijft | Tekst en schaal ongewijzigd. |
| 9081 | 6 | 6 | blijft | Controlevraag ongewijzigd. |
| 9005 | 7 | 15 | blijft | Tekst en schaal ongewijzigd. |
| 9062 | 8 | 13 | blijft | Tekst en schaal ongewijzigd. |
| 9006 | 9 | 10 | blijft | Tekst en schaal ongewijzigd. |
| 9007 | 10 | 3 | blijft | Tekst en schaal ongewijzigd. |
| 9008 | 11 | — | vervalt | Kant B vroeg twee dingen (haast voelen én stoppen). Gesplitst: het tijdsdruk-deel staat nu in 9208; stoppen zit al in 9003. |
| 9009 | 12 | 69 | blijft | Tekst en schaal ongewijzigd. |
| 9063 | 13 | 8 | blijft | Tekst en schaal ongewijzigd. |
| 9010 | 14 | 1 | blijft | Tekst en schaal ongewijzigd. |
| 9011 | 15 | 76 | blijft | Tekst en schaal ongewijzigd. |
| 9064 | 16 | 4 | blijft | Tekst en schaal ongewijzigd. |
| 9012 | 17 | — | vervalt | Kant B klonk lui ('pas als het bijna af moet zijn'). Vervangen door 9204. |
| 9013 | 18 | 16 | blijft | Tekst en schaal ongewijzigd. |
| 9014 | 19 | — | vervalt | Bijna gelijk aan 9004. Vervangen door 9211. |
| 9015 | 20 | — | vervalt | Bijna dezelfde situatie als 9010 (grote kring of één vriend). Vervangen door 9214. |
| 9016 | 21 | — | vervalt | R stond altijd tegenover S en steeds bouwen tegenover helpen. Beroepen opnieuw opgebouwd: elke letter staat nu 2 keer tegenover elke andere letter. |
| 9017 | 22 | — | vervalt | I stond alleen tegenover E. Beroepen opnieuw opgebouwd. |
| 9018 | 23 | — | vervalt | A stond alleen tegenover C, en kant A noemde drie dingen ('teken, maak muziek of verzin'). |
| 9065 | 24 | 40 | blijft | Tekst en schaal ongewijzigd. |
| 9019 | 25 | 31 | blijft | Tekst en schaal ongewijzigd. |
| 9020 | 26 | — | vervalt | Zelfde reden als 9017. |
| 9082 | 27 | 27 | blijft | Controlevraag ongewijzigd. |
| 9066 | 28 | 21 | blijft | Tekst en schaal ongewijzigd. |
| 9021 | 29 | — | vervalt | A stond alleen tegenover C. Beroepen opnieuw opgebouwd. |
| 9022 | 30 | — | vervalt | Zelfde reden als 9016 (repareren/bouwen tegenover helpen, 7 van de 19 beroepenvragen R tegen S). |
| 9023 | 31 | — | vervalt | A stond alleen tegenover C, en kant A noemde drie dingen ('verhaal, dans of outfit'). |
| 9024 | 32 | — | vervalt | Zelfde reden als 9016. |
| 9067 | 33 | 62 | blijft | Tekst en schaal ongewijzigd. |
| 9025 | 34 | — | vervalt | Zelfde reden als 9017. |
| 9026 | 35 | — | vervalt | Zelfde reden als 9017. |
| 9068 | 36 | 61 | blijft | Tekst en schaal ongewijzigd. |
| 9027 | 37 | 80 | blijft | Tekst en schaal ongewijzigd. |
| 9028 | 38 | — | vervalt | Zelfde reden als 9016. |
| 9029 | 39 | — | vervalt | A stond alleen tegenover C, en kant A noemde drie dingen ('tekening, toneel of filmpje'). |
| 9030 | 40 | — | vervalt | Vroeg twee dingen ('help of speel'). Plus reden 9016. |
| 9031 | 41 | 45 | blijft | Tekst en schaal ongewijzigd. |
| 9032 | 42 | 54 | blijft | Tekst en schaal ongewijzigd. |
| 9033 | 43 | — | vervalt | Bijna de spiegel van 9032. Waarden opnieuw verdeeld: elke waarde staat tegenover elke andere waarde. |
| 9069 | 44 | — | vervalt | Impact stond tegenover 'zelf heel leuk' (sociaal wenselijk). Vervangen door 9244. |
| 9034 | 45 | 56 | blijft | Tekst en schaal ongewijzigd. |
| 9035 | 46 | — | vervalt | Noemde de voedselbank (kan pijnlijk zijn) en zette Impact tegenover "zelf leuk". Vervangen door 9245. |
| 9036 | 47 | — | vervalt | Zelf kiezen tegen Zekerheid had 7 vragen; nu 2 (9031, 9034) zodat elke waarde tegenover elke andere staat. |
| 9083 | 48 | 48 | blijft | Controlevraag ongewijzigd. |
| 9037 | 49 | — | vervalt | Erbij horen tegen Beter worden had 6 vragen; nu 2 (9032, 9043). |
| 9070 | 50 | — | vervalt | Impact stond tegenover 'zelf spannend'. Vervangen door 9246. |
| 9038 | 51 | — | vervalt | Zelfde reden als 9037; ging ook over een prijs of hoog cijfer. |
| 9039 | 52 | — | vervalt | Zelfde reden als 9036. |
| 9040 | 53 | — | vervalt | Impact stond tegenover 'eigen hobby' (sociaal wenselijk). Vervangen door 9247. |
| 9041 | 54 | — | vervalt | Zelfde reden als 9036. |
| 9042 | 55 | — | vervalt | Vroeg twee dingen (moeilijk én alleen). Het 'moeilijke opdracht'-deel staat nu in 9251. |
| 9071 | 56 | — | vervalt | Mat durven of iets nieuws proberen, maar telde als Zelf kiezen. Vervalt. |
| 9084 | 57 | 57 | blijft | Controlevraag ongewijzigd. |
| 9043 | 58 | 46 | blijft | Tekst en schaal ongewijzigd. |
| 9044 | 59 | — | vervalt | Zelfde reden als 9036. |
| 9045 | 60 | — | vervalt | Impact stond tegenover 'mijn eigen ding'. Vervangen door 9249. |
| 9046 | 61 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9047 | 62 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9072 | 63 | — | vervalt | Kleding hangt af van thuis, geld of geloof. Vervalt met het onderdeel Cultuur. |
| 9048 | 64 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9049 | 65 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9050 | 66 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9051 | 67 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9073 | 68 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9052 | 69 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9053 | 70 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9054 | 71 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9074 | 72 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9055 | 73 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9085 | 74 | 74 | blijft | Controlevraag ongewijzigd. |
| 9056 | 75 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9075 | 76 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9057 | 77 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9058 | 78 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9059 | 79 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9060 | 80 | — | vervalt | Onderdeel Cultuur (soort werkplek) vervalt: abstract voor 10 tot 12 jaar, dubbel met Zelf kiezen, Samenwerken en Nieuwe dingen bedenken, en schalen van 3 of 4 vragen. |
| 9203 | — | 2 | nieuw | Samenwerken: 6e vraag, gemeten kant op B. |
| 9216 | — | 5 | nieuw | Energie van mensen: gemeten kant op B. |
| 9206 | — | 9 | nieuw | Doorzetten en afmaken: gemeten kant op B. |
| 9208 | — | 12 | nieuw | Splitst 9008: kant B vroeg twee dingen (haast voelen én stoppen). Nu één gevoel per kant; gemeten kant op B. |
| 9202 | — | 14 | nieuw | Samenwerken: 6e vraag, gemeten kant op B, nieuwe situatie (sport). |
| 9211 | — | 17 | nieuw | Vervangt 9014 (bijna gelijk aan 9004); gemeten kant op B. |
| 9214 | — | 18 | nieuw | Vervangt 9015 (bijna dezelfde situatie als 9010: grote kring of één vriend). |
| 9205 | — | 19 | nieuw | Vervangt 9002: kant B klonk lui ('iets leuks doen en kijk later wel'); gemeten kant op B. |
| 9225 | — | 22 | nieuw | Nieuw paar C tegen R. |
| 9233 | — | 23 | nieuw | Nieuw paar S tegen A. |
| 9219 | — | 24 | nieuw | Nieuw paar I tegen R. |
| 9236 | — | 25 | nieuw | Nieuw paar S tegen E. |
| 9231 | — | 26 | nieuw | Nieuw paar C tegen I. |
| 9221 | — | 28 | nieuw | Nieuw paar A tegen R. |
| 9228 | — | 29 | nieuw | Nieuw paar I tegen S. |
| 9234 | — | 30 | nieuw | Nieuw paar A tegen E. |
| 9240 | — | 32 | nieuw | Nieuw paar E tegen C. |
| 9218 | — | 33 | nieuw | Nieuw paar R tegen I. |
| 9232 | — | 34 | nieuw | Nieuw paar A tegen S. |
| 9224 | — | 35 | nieuw | Nieuw paar R tegen C. |
| 9227 | — | 36 | nieuw | Nieuw paar A tegen I. |
| 9237 | — | 37 | nieuw | Nieuw paar E tegen S. |
| 9230 | — | 38 | nieuw | Nieuw paar I tegen C. |
| 9220 | — | 39 | nieuw | Nieuw paar R tegen A. |
| 9247 | — | 41 | nieuw | Vervangt 9040: Impact stond tegenover 'eigen hobby' (sociaal wenselijk). |
| 9243 | — | 42 | nieuw | Erbij horen tegen Zekerheid (nieuw paar). |
| 9229 | — | 43 | nieuw | Nieuw paar S tegen I. |
| 9244 | — | 44 | nieuw | Vervangt 9069: Impact stond tegenover 'zelf leuk' (sociaal wenselijk). Nu twee goede kanten. |
| 9223 | — | 47 | nieuw | Nieuw paar E tegen R. |
| 9251 | — | 49 | nieuw | Zekerheid tegen Beter worden. Neemt 'moeilijke opdracht' over uit 9042 zonder 'alleen' (9042 vroeg twee dingen). |
| 9249 | — | 50 | nieuw | Vervangt 9045: Impact stond tegenover 'mijn eigen ding'. |
| 9252 | — | 51 | nieuw | Beter worden tegen Zelf kiezen (nieuw paar). |
| 9242 | — | 52 | nieuw | Zekerheid tegen Erbij horen (nieuw paar). |
| 9246 | — | 53 | nieuw | Vervangt 9070: Impact stond tegenover 'zelf spannend' (sociaal wenselijk). |
| 9241 | — | 55 | nieuw | Nieuw paar C tegen E. |
| 9245 | — | 58 | nieuw | Vervangt 9035 (voedselbank kan pijnlijk zijn; Impact tegenover 'zelf leuk'). |
| 9248 | — | 59 | nieuw | Zelf kiezen tegen Erbij horen (nieuw paar). |
| 9250 | — | 60 | nieuw | Impact tegen Zekerheid (nieuw paar). 9071 mat eerder durven dan Zelf kiezen en vervalt. |
| 9207 | — | 63 | nieuw | Doorzetten en afmaken: gemeten kant op B. |
| 9222 | — | 64 | nieuw | Nieuw paar R tegen E (R niet alleen bouwen of repareren). |
| 9239 | — | 65 | nieuw | Nieuw paar C tegen S. |
| 9210 | — | 66 | nieuw | Rustig blijven: gemeten kant op B. |
| 9226 | — | 67 | nieuw | Nieuw paar I tegen A. |
| 9201 | — | 68 | nieuw | Samenwerken: gemeten kant op B (tegenwicht); vervangt 9001 (sociaal wenselijk, mat vooral meeleven). |
| 9235 | — | 70 | nieuw | Nieuw paar E tegen A. |
| 9217 | — | 71 | nieuw | Energie van mensen: gemeten kant op B. |
| 9213 | — | 72 | nieuw | Nieuwe dingen bedenken: gemeten kant op B. |
| 9238 | — | 73 | nieuw | Nieuw paar S tegen C. |
| 9209 | — | 75 | nieuw | Rustig blijven: gemeten kant op B. |
| 9212 | — | 77 | nieuw | Nieuwe dingen bedenken: gemeten kant op B. |
| 9215 | — | 78 | nieuw | Energie van mensen: gemeten kant op B. |
| 9204 | — | 79 | nieuw | Vervangt 9012: kant B klonk lui ('pas als het bijna af moet zijn'). |
