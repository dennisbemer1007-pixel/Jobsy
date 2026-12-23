# Lobsy Test-Herontwerp Blauwdruk (`g78-4` & Volwassenen)

**Versie:** 1.0 (definitieve tekst- en psychometrische blauwdruk voor directe implementatie)
**Datum:** 22 december 2026
**Doelgroep:** Groep 7/8 (`PupilG78ScoringVersions.V4 = "g78-4"`, item-ID's `9401–9480`) én Volwassenen / Kandidaten (`AssessmentTestCatalog`)
**Status:** Klaar om letterlijk over te nemen in code (PR 2, PR 3 en PR 4 op `acceptatie`)

---

## 0. Uitgangspunten & kwaliteitsregels

1. **Vier zuivere, onderling onafhankelijke constructen:**
   - **Persoonlijkheid (Big Five)** meet hoe je van nature denkt, voelt en reageert.
   - **Beroepsinteresses (Holland RIASEC)** meet waar je energie en plezier van krijgt (normatief 1–5, géén A/B-dwangkeuze).
   - **Competenties** meet concreet, observeerbaar gedrag in school- en alledaagse situaties — **100% los van Big Five**.
   - **Werkomgeving & Waarden (Culture fit)** meet in wat voor omgeving je je thuis voelt en wat jij belangrijk vindt.
2. **Taalniveau groep 7/8 (B1 / 10–12 jaar):** korte, warme, herkenbare zinnen. Geen jargon, geen percentages (`%`), inclusief taalgebruik (*"thuis"*, *"ouders of verzorgers"*).
3. **Geen AI-hallucinatie:** elke zin in het rapport is 100% herleidbaar tot echte antwoorden van de leerling of kandidaat. Nooit hobby's, ervaring of eigenschappen verzinnen.
4. **Geen "goed vs. fout"-vragen:** omgekeerde items en bipolaire voorkeuren zijn aan beide kanten positief en respectabel geformuleerd, zonder dubbele ontkenningen.
5. **Eerlijke positionering:** Lobsy is een **wetenschappelijk geïnspireerd gespreks-, reflectie- en ontwikkelinstrument** — geen COTAN-gevalideerde selectietest.

---

## 1. Groep 7/8 — Volledig herontwerp `g78-4` (exact 80 vragen)

### Architectuur op de 4 bestaande `PupilWorld`-werelden

| Wereld (`PupilWorld`) | Blok | Construct | Aantal vragen | Item-ID's | Antwoordschaal |
|---|---|---|---:|---|---|
| **1. `Koraalrif`** | Deel 1 | Persoonlijkheid (Big Five, 5 × 4) | 20 | `9401–9420` | 1–5 Likert (*Past dit bij jou?*) |
| **2. `Schatgrot`** | Deel 2 | Beroepsinteresses (RIASEC, 6 × 4) | 24 | `9421–9444` | 1–5 Normatief (*Hoe leuk lijkt dit jou?*) |
| **3. `Vuurtoren`** | Deel 3 | Competenties (6 × 4 gedragsitems) | 24 | `9445–9468` | 1–5 Frequentie (*Hoe vaak doe jij dit?*) |
| **4. `Lagune`** | Deel 4 | Werkomgeving & Waarden (4 × 3) | 12 | `9469–9480` | 1–5 Voorkeur (*Links ↔ Rechts*) |
| **Totaal** | | **4 zuivere constructen** | **80** | **`9401–9480`** | |

*(Rustspelletjes blijven tussen de werelden: na Koraalrif, na Schatgrot [16-vlakken memory], en na Vuurtoren.)*

---

### Deel 1 — `PupilWorld.Koraalrif`: Persoonlijkheid (Big Five, 20 vragen, ID's `9401–9420`)

**Antwoordschaal (1–5):**
`1` = Helemaal niet · `2` = Een beetje niet · `3` = Soms wel, soms niet · `4` = Best wel · `5` = Helemaal wel

**Balans:** 5 dimensies × 4 items (per dimensie 2 normale items `+` en 2 omgekeerde items `-`, zonder dubbele ontkenningen en met respectabele formulering aan beide kanten).
**Aangeboden volgorde:** gemixt (round-robin over de 5 dimensies) zodat de leerling niet 4 keer hetzelfde thema achter elkaar krijgt.

#### 1A. Openheid & Nieuwsgierigheid (`BigFiveOpenheid`)
- **9401** (`+`): *"Ik vind het leuk om nieuwe dingen uit te proberen, ook als ik nog niet precies weet hoe het werkt."*
  - **Kreeft-uitleg:** *"Stel je voor dat er een nieuw spel of een nieuwe opdracht is die je nog nooit hebt gedaan. Word je daar nieuwsgierig van, of kijk je liever eerst even de kat uit de boom?"*
- **9406** (`-`, omgekeerd): *"Ik houd het liefst vast aan een manier die ik al ken en waarvan ik weet dat die werkt."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een werkstuk maakt. Kies je graag een vaste aanpak die altijd goed gaat, of probeer je liever steeds iets nieuws?"*
- **9411** (`+`): *"Ik verzin graag eigen ideeën, verhalen of oplossingen die anders zijn dan bij anderen."*
  - **Kreeft-uitleg:** *"Stel je voor dat de klas een poster maakt. Bedenk jij dan graag iets heel eigens wat niemand anders heeft?"*
- **9416** (`-`, omgekeerd): *"Ik vind opdrachten met één duidelijk goed antwoord fijner dan open opdrachten waar je zelf iets moet verzinnen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je mag kiezen tussen een rekenblad met vaste antwoorden of een leeg vel om zelf iets te maken. Wat past beter bij jou?"*

#### 1B. Zorgvuldigheid & Structuur (`BigFiveZorgvuldigheid`)
- **9402** (`+`): *"Ik maak mijn spullen en schoolwerk graag netjes en op tijd af."*
  - **Kreeft-uitleg:** *"Stel je voor dat je op vrijdag een opdracht moet inleveren. Zorg je er meestal voor dat hij ruim op tijd en verzorgd klaar is?"*
- **9407** (`-`, omgekeerd): *"Ik begin vaak liever meteen met doen dan dat ik eerst alles precies op een rij zet."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een grote bouwdoos openmaakt. Ga je liever direct lekker aan de slag, of sorteer je eerst rustig alle stukjes?"*
- **9412** (`+`): *"Als ik een afspraak maak met iemand, zorg ik ervoor dat ik die echt nakom."*
  - **Kreeft-uitleg:** *"Stel je voor dat je hebt beloofd iets mee te nemen voor een groepsopdracht. Kunnen anderen erop rekenen dat jij eraan denkt?"*
- **9417** (`-`, omgekeerd): *"Mijn tas, bureau of kamer wordt snel een gezellige rommel als ik druk bezig ben."*
  - **Kreeft-uitleg:** *"Stel je voor dat je lekker aan het tekenen, bouwen of leren bent. Blijft alles netjes op zijn plek, of ligt al snel alles door elkaar?"*

#### 1C. Extraversie & Energie (`BigFiveExtraversie`)
- **9403** (`+`): *"Ik krijg energie van veel mensen om mij heen en praat makkelijk met nieuwe kinderen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je op een sportdag of feestje bent waar je nog niet iedereen kent. Stap je makkelijk op iemand af voor een praatje?"*
- **9408** (`-`, omgekeerd): *"Na een drukke schooldag vind ik het heel fijn om even rustig alleen te zijn."*
  - **Kreeft-uitleg:** *"Stel je voor dat de bel gaat na een drukke dag op school. Laad je liever op in alle rust op je eigen plek, of zoek je meteen weer vrienden op?"*
- **9413** (`+`): *"In een groep zeg ik vaak als een van de eersten hardop wat ik denk."*
  - **Kreeft-uitleg:** *"Stel je voor dat de juf of meester een vraag stelt aan de klas. Deel je jouw idee snel hardop, of denk je er liever eerst stil over na?"*
- **9418** (`-`, omgekeerd): *"Ik luister in een nieuw groepje meestal eerst rustig mee voordat ik zelf veel zeg."*
  - **Kreeft-uitleg:** *"Stel je voor dat je bij een nieuwe club of groepje aanschuift. Kijk en luister je eerst even rustig rond voordat je het woord neemt?"*

#### 1D. Vriendelijkheid & Meedenken (`BigFiveVriendelijkheid`)
- **9404** (`+`): *"Ik merk het snel als iemand zich alleen of verdrietig voelt en probeer diegene te helpen."*
  - **Kreeft-uitleg:** *"Stel je voor dat een klasgenoot stil aan de kant zit in de pauze. Valt jou dat snel op en ga je er graag even bij zitten?"*
- **9409** (`-`, omgekeerd): *"Ik zeg liever direct en eerlijk wat ik ergens van vind, ook als iemand het daar niet meteen mee eens is."*
  - **Kreeft-uitleg:** *"Stel je voor dat iemand een plan heeft dat volgens jou niet gaat werken. Zeg je dat liever recht voor zijn raap, of verpak je het heel voorzichtig?"*
- **9414** (`+`): *"Ik vind het belangrijk dat iedereen in een groepje zich prettig voelt en mee kan doen."*
  - **Kreeft-uitleg:** *"Stel je voor dat jullie een spel kiezen op het plein. Let je erop dat het een spel is waar iedereen aan mee kan doen?"*
- **9419** (`-`, omgekeerd): *"Bij een spel of wedstrijd wil ik vooral graag winnen en ga ik vol voor het beste resultaat."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een potje voetbal of een bordspel speelt. Ga je er helemaal voor om eerste te worden, of maakt winnen jou minder uit?"*

#### 1E. Rust & Veerkracht (`BigFiveStabiliteit`)
- **9405** (`+`): *"Als er iets onverwachts gebeurt, blijf ik meestal rustig en kijk ik wat ik kan doen."*
  - **Kreeft-uitleg:** *"Stel je voor dat het rooster op school ineens verandert of iets anders loopt dan gedacht. Blijf je meestal kalm en pas je je makkelijk aan?"*
- **9410** (`-`, omgekeerd): *"Voor een spreekbeurt, toets of nieuwe situatie merk ik dat ik snel zenuwachtig word."*
  - **Kreeft-uitleg:** *"Stel je voor dat je morgen iets spannends moet doen voor de klas. Krijg je daar snel kriebels of spanning van in je buik?"*
- **9415** (`+`): *"Als iets een keer mislukt, ben ik dat meestal snel weer te boven."*
  - **Kreeft-uitleg:** *"Stel je voor dat een tekening mislukt of een toets tegenviel. Lukt het je meestal om na even balen weer vrolijk verder te gaan?"*
- **9420** (`-`, omgekeerd): *"Ik kan na school nog lang nadenken over iets vervelends dat die dag is gebeurd."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een klein meningsverschil had op het schoolplein. Blijft dat nog een tijdje door je hoofd spoken, of laat je het snel los?"*

---

### Deel 2 — `PupilWorld.Schatgrot`: Beroepsinteresses (Holland RIASEC — normatief, 24 vragen, ID's `9421–9444`)

**Antwoordschaal (1–5):**
`1` = Helemaal niet leuk · `2` = Niet zo leuk · `3` = Wel oké · `4` = Leuk · `5` = Superleuk

**Balans:** 6 RIASEC-letters × 4 concrete, herkenbare activiteiten (aangeboden in gemixte volgorde R–I–A–S–E–C). Geen A/B-dwangkeuze meer, zodat de leerling echte pieken (bijv. 4,75 op `R` en 1,75 op `C`) kan laten zien!

#### 2A. `Realistic` — Doen & Maken
- **9421**: *"Iets kapots uit elkaar halen om te kijken hoe het werkt en het weer te maken."*
  - **Kreeft-uitleg:** *"Stel je voor dat een fietsbel, wekker of speelgoedauto stuk is. Lijkt het jou gaaf om met gereedschap te kijken of je het kunt repareren?"*
- **9427**: *"Met hout, metaal of gereedschap iets stevigs bouwen dat je echt kunt gebruiken."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een vogelhuisje, zeepkist of stevige plank mag maken met een zaag en hamer. Klinkt dat als iets voor jou?"*
- **9433**: *"Buiten werken met dieren, planten of in de natuur bezig zijn."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een dag mag meehelpen in een moestuin, bij een dierenopvang of in het bos. Hoe leuk lijkt je dat?"*
- **9439**: *"Werken met grote machines, voertuigen of techniek die je zelf mag bedienen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je mag zien en leren hoe een brandweerwagen, tractor, boot of 3D-printer werkt. Word je daar enthousiast van?"*

#### 2B. `Investigative` — Onderzoeken & Uitpluizen
- **9422**: *"Proefjes doen om te ontdekken waarom iets in de natuur of wetenschap gebeurt."*
  - **Kreeft-uitleg:** *"Stel je voor dat je met proefjes test hoe een vulkaan werkt of waarom iets blijft drijven. Lijkt dat jou interessant?"*
- **9428**: *"Een lastige puzzel, raadsel of wiskundige vraag stap voor stap uitpluizen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een pittige breinbreker krijgt waarbij je goed moet nadenken om de code te kraken. Vind je dat leuk?"*
- **9434**: *"Uitzoeken hoe een computerprogramma, app of robot van binnen werkt."*
  - **Kreeft-uitleg:** *"Stel je voor dat je zelf kleine stukjes code mag schrijven om een spelletje of robot te laten bewegen. Hoe leuk lijkt je dat?"*
- **9440**: *"Informatie opzoeken over een moeilijk onderwerp totdat je het helemaal snapt."*
  - **Kreeft-uitleg:** *"Stel je voor dat je alles wilt weten over het heelal, het menselijk lichaam of de geschiedenis en daar diep induikt. Past dat bij jou?"*

#### 2C. `Artistic` — Bedenken & Ontwerpen
- **9423**: *"Een eigen poster, strip, logo of kledingstuk ontwerpen."*
  - **Kreeft-uitleg:** *"Stel je voor dat jij mag bepalen hoe een nieuwe poster, T-shirt of stripboek eruitziet, met kleuren en vormen die jij kiest."*
- **9429**: *"Muziek maken, toneelspelen of een filmpje bedenken en opnemen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je met muziek, toneel of een camera iets maakt om aan anderen te laten zien. Hoe leuk lijkt dat je?"*
- **9435**: *"Een spannend verhaal, gedicht of grappige tekst schrijven."*
  - **Kreeft-uitleg:** *"Stel je voor dat je zelf personages verzint en een eigen avontuur of grappig verhaal opschrijft."*
- **9441**: *"Een kamer, feestje of website mooi en origineel inrichten."*
  - **Kreeft-uitleg:** *"Stel je voor dat jij een ruimte of pagina helemaal mag stylen zodat het er gezellig en eigen uitziet."*

#### 2D. `Social` — Helpen & Begeleiden
- **9424**: *"Een jonger kind uitleg geven of helpen bij iets wat diegene lastig vindt."*
  - **Kreeft-uitleg:** *"Stel je voor dat een kind uit groep 3 moeite heeft met lezen of rekenen en jij mag rustig helpen. Lijkt je dat fijn om te doen?"*
- **9430**: *"Zorgen voor mensen die ziek zijn, pijn hebben of extra steun nodig hebben."*
  - **Kreeft-uitleg:** *"Stel je voor dat je iemand verzorgt, geruststelt of helpt om zich weer beter te voelen. Past dat bij jou?"*
- **9436**: *"Een sporttraining, spelletjesmiddag of workshop begeleiden voor een groep."*
  - **Kreeft-uitleg:** *"Stel je voor dat jij een groepje kinderen enthousiast maakt en uitlegt hoe een spel of training werkt."*
- **9442**: *"Luisteren naar iemand met een probleem en samen een goede oplossing zoeken."*
  - **Kreeft-uitleg:** *"Stel je voor dat een vriend of klasgenoot ergens mee zit en bij jou komt om erover te praten."*

#### 2E. `Enterprising` — Regelen & Ondernemen
- **9425**: *"Een actie, marktje of toernooi bedenken en zorgen dat alles goed geregeld is."*
  - **Kreeft-uitleg:** *"Stel je voor dat jullie geld ophalen voor een goed doel of een schooltoernooi organiseren, en jij regelt wie wat doet."*
- **9431**: *"Anderen enthousiast maken voor jouw idee of iets verkopen op een markt."*
  - **Kreeft-uitleg:** *"Stel je voor dat je op Koningsdag of op een schoolmarkt staat en mensen overtuigt om bij jouw kraampje te kijken."*
- **9437**: *"De leiding nemen in een groepje en knopen doorhakken als niemand kan kiezen."*
  - **Kreeft-uitleg:** *"Stel je voor dat een groepje twijfelt wat de volgende stap is. Lijkt het jou leuk om de knoop door te hakken en de groep op gang te helpen?"*
- **9443**: *"Voor een groep staan om een presentatie te geven of een debat te voeren."*
  - **Kreeft-uitleg:** *"Stel je voor dat je jouw plan of mening met pit mag presenteren voor een zaal of klas."*

#### 2F. `Conventional` — Ordenen & Precies werken
- **9426**: *"Spullen, lijstjes of gegevens heel netjes sorteren zodat alles direct te vinden is."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een volle kast, boekenhoek of map helemaal logisch op kleur, naam of nummer mag indelen."*
- **9432**: *"Een planning of tijdschema maken zodat een dag of project op rolletjes loopt."*
  - **Kreeft-uitleg:** *"Stel je voor dat jij voor een schoolreisje of project precies opschrijft hoe laat wat gebeurt en wat er mee moet."*
- **9438**: *"Bedragen bijhouden, uitrekenen en controleren of alles precies klopt."*
  - **Kreeft-uitleg:** *"Stel je voor dat jij de kas van een clubje of actie bijhoudt en narekent of elk eurocentje klopt."*
- **9444**: *"Een tekst of opdracht heel nauwkeurig nakijken om kleine foutjes op te sporen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je als een soort detective kleine foutjes in een lijst, tekst of berekening opspoort en verbetert."*

---

### Deel 3 — `PupilWorld.Vuurtoren`: Competenties (echte gedragsvragen, 24 vragen, ID's `9445–9468`)

**Antwoordschaal (1–5 frequentieschaal — *"Hoe vaak doe jij dit?"*):**
`1` = Bijna nooit · `2` = Af en toe · `3` = Soms · `4` = Vaak · `5` = Bijna altijd

**Balans:** 6 kerncompetenties × 4 concrete gedragsitems (per competentie 3 directe gedragsitems `+` en 1 omgekeerd spiegelitem `-`, gemixt aangeboden). Volledig los van Big Five: deze items meten *wat je doet* in herkenbare situaties.

#### 3A. Samenwerken (`Samenwerken`)
- **9445** (`+`): *"Bij een groepsopdracht verdeel ik samen met anderen de taken zodat iedereen iets te doen heeft."*
  - **Kreeft-uitleg:** *"Stel je voor dat je met drie klasgenoten een poster of presentatie maakt. Kijken jullie samen wie welk stukje pakt?"*
- **9451** (`+`): *"Als een groepsgenoot een ander idee heeft dan ik, luister ik eerst goed voordat ik reageer."*
  - **Kreeft-uitleg:** *"Stel je voor dat iemand iets heel anders voorstelt dan jij in gedachten had. Geef je dat idee eerst echt een eerlijke kans?"*
- **9457** (`+`): *"Als ik zie dat iemand in mijn groepje vastloopt, help ik diegene een stukje op weg."*
  - **Kreeft-uitleg:** *"Stel je voor dat jouw deel al bijna af is en een groepsgenoot komt er niet uit. Spring je dan even bij?"*
- **9463** (`-`, omgekeerd): *"Bij een groepsopdracht doe ik het liefst mijn eigen stuk helemaal alleen zonder veel te overleggen."*
  - **Kreeft-uitleg:** *"Stel je voor dat jullie samen aan een project werken. Werk je liever stil op je eigen eilandje, of stem je tussendoor vaak af?"*

#### 3B. Plannen en organiseren (`PlannenEnOrganiseren`)
- **9446** (`+`): *"Voordat ik aan een grote opdracht begin, bedenk ik eerst welke stappen ik ga zetten."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een werkstuk moet maken dat over twee weken af moet zijn. Bedenk je vooraf wat je eerst doet en wat daarna?"*
- **9452** (`+`): *"Ik houd tijdens een taak de tijd in de gaten zodat ik niet op het laatste moment hoef te haasten."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een half uur hebt voor een opdracht in de klas. Kijk je af en toe op de klok om te zien of je op schema ligt?"*
- **9458** (`+`): *"Ik leg de spullen die ik nodig heb (zoals boeken, sporttas of huiswerk) van tevoren klaar."*
  - **Kreeft-uitleg:** *"Stel je voor dat je morgen gym, muziekles of een toets hebt. Zorg je er meestal voor dat je spullen al klaarliggen?"*
- **9464** (`-`, omgekeerd): *"Ik merk pas op het laatste moment dat ik nog iets voor school of thuis moet afmaken."*
  - **Kreeft-uitleg:** *"Stel je voor dat je op zondagavond ineens denkt: o ja, morgen moet dit af! Gebeurt dat jou vaak of bijna nooit?"*

#### 3C. Communiceren (`Communiceren`)
- **9447** (`+`): *"Ik kan in duidelijke woorden uitleggen wat ik bedoel, zodat anderen mij goed begrijpen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je de spelregels van een nieuw spel uitlegt aan een vriend. Snappen anderen meteen hoe het werkt?"*
- **9453** (`+`): *"Als ik een opdracht niet goed snap, stel ik een vraag aan de juf, meester of iemand thuis."*
  - **Kreeft-uitleg:** *"Stel je voor dat een uitleg iets te snel ging. Durf je dan je vinger op te steken of om extra uitleg te vragen?"*
- **9459** (`+`): *"Als er een misverstand is, praat ik het rustig uit zodat we weer verder kunnen."*
  - **Kreeft-uitleg:** *"Stel je voor dat een vriend boos is omdat die iets verkeerd heeft begrepen. Lukt het jou om dat rustig met elkaar te bespreken?"*
- **9465** (`-`, omgekeerd): *"Ik vind het lastig om onder woorden te brengen wat ik precies denk of voel."*
  - **Kreeft-uitleg:** *"Stel je voor dat iemand vraagt waarom je ergens blij of juist niet blij mee bent. Vind je snel de juiste woorden, of is dat soms best zoeken?"*

#### 3D. Doorzetten (`Doorzetten`)
- **9448** (`+`): *"Als een opdracht moeilijk is, blijf ik het op verschillende manieren proberen totdat het lukt."*
  - **Kreeft-uitleg:** *"Stel je voor dat een moeilijke rekensom of lastige truc met sport niet in één keer lukt. Blijf je oefenen totdat je het onder de knie hebt?"*
- **9454** (`+`): *"Ook als een taak een beetje saai is, maak ik hem toch netjes af."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een stukje huiswerk of klusje moet doen waar je niet zoveel zin in hebt. Zet je toch even door tot het klaar is?"*
- **9460** (`+`): *"Als ik een fout maak, gebruik ik die om het de volgende keer beter te doen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een foutje ontdekt in je toets of bouwproject. Kijk je wat je ervan kunt leren voor de volgende keer?"*
- **9466** (`-`, omgekeerd): *"Als iets na twee keer proberen nog niet lukt, leg ik het meestal snel aan de kant."*
  - **Kreeft-uitleg:** *"Stel je voor dat je ergens flink op vastloopt. Stop je er dan liever mee om iets anders te doen, of bijt je je erin vast?"*

#### 3E. Problemen oplossen (`ProblemenOplossen`)
- **9449** (`+`): *"Als iets vastloopt, zoek ik rustig uit waar het probleem precies zit voordat ik iets verander."*
  - **Kreeft-uitleg:** *"Stel je voor dat een spelletje, fiets of opdracht niet werkt. Kijk je eerst stap voor stap wat er precies misgaat?"*
- **9455** (`+`): *"Ik kan een groot probleem opdelen in kleine stukjes die makkelijker op te lossen zijn."*
  - **Kreeft-uitleg:** *"Stel je voor dat een opdracht eerst veel te groot lijkt. Lukt het je om hem in kleine behapbare stapjes te knippen?"*
- **9461** (`+`): *"Als mijn eerste plan niet werkt, bedenk ik snel een plan B."*
  - **Kreeft-uitleg:** *"Stel je voor dat het regent tijdens een buitenspel of dat een onderdeel mist. Verzin je dan vlot een andere slimme oplossing?"*
- **9467** (`-`, omgekeerd): *"Als ik een onverwacht probleem tegenkom, wacht ik meestal eerst tot iemand anders het oplost."*
  - **Kreeft-uitleg:** *"Stel je voor dat er iets onverwachts misgaat bij een opdracht. Ga je zelf op onderzoek uit, of laat je liever iemand anders de oplossing bedenken?"*

#### 3F. Creatief denken (`CreatiefDenken`)
- **9450** (`+`): *"Ik bedenk vaak meerdere ideeën voor één vraag of opdracht, niet maar één."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een thema voor een klassenfeest mag bedenken. Komen er bij jou meteen drie of vier verschillende ideeën op?"*
- **9456** (`+`): *"Ik combineer graag spullen of ideeën op een nieuwe manier waar anderen nog niet aan dachten."*
  - **Kreeft-uitleg:** *"Stel je voor dat je van simpele spullen zoals karton, touw en stiften iets heel verrassends maakt."*
- **9462** (`+`): *"Ik stel graag 'wat als...'-vragen om nieuwe mogelijkheden te ontdekken."*
  - **Kreeft-uitleg:** *"Stel je voor dat jullie een bekend spel spelen. Denk je dan weleens: wat als we een nieuwe regel verzinnen waardoor het nóg leuker wordt?"*
- **9468** (`-`, omgekeerd): *"Ik kies bij een opdracht meestal liever voor een bestaand voorbeeld dan dat ik zelf iets nieuws bedenk."*
  - **Kreeft-uitleg:** *"Stel je voor dat er een mooi voorbeeld op het bord hangt. Maak je dat liever precies zo na, of geef je er je eigen draai aan?"*

---

### Deel 4 — `PupilWorld.Lagune`: Werkomgeving & Waarden (Culture fit, 12 vragen, ID's `9469–9480`)

**Antwoordschaal (1–5 voorkeursschaal met twee even positieve kanten):**
`1` = Duidelijk links · `2` = Liever links · `3` = Allebei even fijn · `4` = Liever rechts · `5` = Duidelijk rechts

*(Geen enkel antwoord is beter of slechter — deze 12 vragen onderbouwen rechtstreeks de secties **"Hier voel je je thuis"** en **"Dit vind je belangrijk"**.)*

#### 4A. Samenwerken vs. Zelfstandig werken (`EnvSamenVsAlleen`)
- **9469**:
  - **Links (1):** *"Ik werk het liefst samen in een gezellig team."*
  - **Rechts (5):** *"Ik werk het liefst rustig zelfstandig op mijn eigen tempo."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een opdracht mag kiezen: samen met een groepje overleggen, of lekker op je eigen manier zelfstandig werken?"*
- **9473**:
  - **Links (1):** *"Ik vind het leuk om met anderen te overleggen en samen ideeën te bedenken."*
  - **Rechts (5):** *"Ik denk liever eerst zelf rustig na voordat ik iets met anderen deel."*
  - **Kreeft-uitleg:** *"Stel je voor dat jullie een nieuw plan maken. Krijg je betere ideeën door samen te kletsen, of door eerst in stilte na te denken?"*
- **9477**:
  - **Links (1):** *"Ik vind het fijn als we als groep samen verantwoordelijk zijn voor het resultaat."*
  - **Rechts (5):** *"Ik vind het fijn als precies duidelijk is welk stuk helemaal van mij is."*
  - **Kreeft-uitleg:** *"Stel je voor dat jullie iets moois afleveren. Vind je het fijner om te zeggen 'dit hebben wij samen gemaakt' of 'dit stuk is helemaal van mij'?"*

#### 4B. Duidelijke structuur vs. Eigen vrijheid (`EnvStructuurVsVrijheid`)
- **9470**:
  - **Links (1):** *"Ik werk het fijnst met een duidelijk stappenplan en heldere regels."*
  - **Rechts (5):** *"Ik werk het fijnst als ik zelf mag kiezen hoe ik het aanpak."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een opdracht krijgt. Vind je het prettig als precies op papier staat wat stap 1, 2 en 3 is, of bepaal je dat liever zelf?"*
- **9474**:
  - **Links (1):** *"Ik vind het fijn als iemand duidelijk zegt wat er van mij verwacht wordt."*
  - **Rechts (5):** *"Ik vind het fijn om zelf uit te vogelen wat de beste aanpak is."*
  - **Kreeft-uitleg:** *"Stel je voor dat je begint aan iets nieuws. Wil je liever eerst een heldere uitleg, of ga je graag zelf op ontdekking?"*
- **9478**:
  - **Links (1):** *"Ik houd van vaste tijden en een overzichtelijk rooster."*
  - **Rechts (5):** *"Ik houd ervan als ik zelf kan schuiven met wanneer ik wat doe."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een weektaak krijgt. Werk je liever volgens een vast schema, of kies je per moment zelf waar je zin in hebt?"*

#### 4C. Rust & overzicht vs. Dynamiek & afwisseling (`EnvRustVsDynamiek`)
- **9471**:
  - **Links (1):** *"Ik voel me het best op een rustige plek waar ik me goed kan concentreren."*
  - **Rechts (5):** *"Ik voel me het best op een levendige plek waar veel gebeurt."*
  - **Kreeft-uitleg:** *"Stel je voor dat je ergens aan werkt. Werk je fijner in een rustige ruimte, of juist op een bruisende plek met beweging om je heen?"*
- **9475**:
  - **Links (1):** *"Ik werk liever één taak helemaal af voordat ik aan iets nieuws begin."*
  - **Rechts (5):** *"Ik vind het leuk om veel verschillende dingen door elkaar te doen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je een dag mag indelen. Focus je liever op één groot project, of wissel je graag vaak af tussen allerlei kleine dingen?"*
- **9479**:
  - **Links (1):** *"Ik vind het fijn als een dag ongeveer loopt zoals ik vooraf wist."*
  - **Rechts (5):** *"Ik vind het leuk als een dag vol verrassingen en onverwachte dingen zit."*
  - **Kreeft-uitleg:** *"Stel je voor dat er ineens iets onverwachts op het programma staat. Vind je dat juist spannend en leuk, of houd je liever vast aan het plan?"*

#### 4D. Helpen & betekenis vs. Presteren & resultaat (`EnvBetekenisVsResultaat`)
- **9472**:
  - **Links (1):** *"Het belangrijkste vind ik dat ik iets doe waarmee ik andere mensen of dieren help."*
  - **Rechts (5):** *"Het belangrijkste vind ik dat ik ergens heel goed in word en mooie resultaten haal."*
  - **Kreeft-uitleg:** *"Stel je voor dat je later terugkijkt op een fijne dag. Ben je dan het meest trots omdat je iemand hebt geholpen, of omdat je iets knaps hebt bereikt?"*
- **9476**:
  - **Links (1):** *"Ik kies liever een opdracht waar iedereen iets aan heeft, ook als het geen wedstrijd is."*
  - **Rechts (5):** *"Ik kies liever een uitdaging waarbij je kunt laten zien hoe goed je bent en een doel kunt halen."*
  - **Kreeft-uitleg:** *"Stel je voor dat je mag kiezen uit twee projecten: iets nuttigs voor de buurt of school maken, of een spannende uitdaging om een record te breken?"*
- **9480**:
  - **Links (1):** *"Een fijne sfeer waarin iedereen aardig voor elkaar is, vind ik het allerbelangrijkst."*
  - **Rechts (5):** *"Samen hard werken om het beste resultaat neer te zetten, vind ik het allerbelangrijkst."*
  - **Kreeft-uitleg:** *"Stel je voor dat je in een team zit. Wat geeft jou het beste gevoel: een supergezellige sfeer, of samen een topprestatie neerzetten?"*

---

## 2. Volledige B1-uitlegteksten voor het uitgebreide rapport (Paspoort-PDF + "Dit ben jij")

Alle teksten zijn op B1-niveau, zonder percentages (`%`), motiverend, concreet en inclusief (*"thuis"* / *"ouders of verzorgers"*).

### 2.1 De 6 competentie-bouwstenen

#### 1. Samenwerken
- **Wat is deze competentie?** Samenwerken betekent dat je goed met anderen kunt overleggen, taken verdeelt en elkaar helpt om samen een mooi resultaat te halen.
- **Als dit een kracht van jou is:** Jij bent iemand op wie een groepje kan bouwen. Je luistert naar ideeën van anderen en zorgt ervoor dat iedereen mee kan doen. Op school of bij een club merk je dat bijvoorbeeld als jij bij een groepsopdracht helpt om de taken eerlijk te verdelen en even bijspringt als een klasgenoot vastloopt.
- **Als je hier nog in kunt groeien:** Jij werkt nu vaak liever op je eigen manier, en dat is ook een mooie eigenschap. Door af en toe samen te sparren merk je dat twee hoofden soms nog slimmere ideeën bedenken dan één. **Oefentip voor deze week:** Vraag bij het volgende groepsproject of spelletje eerst aan één ander kind: *"Wat is jouw idee?"* en bouw daar samen op verder.

#### 2. Plannen en organiseren
- **Wat is deze competentie?** Plannen en organiseren betekent dat je vooruitkijkt, je spullen op orde houdt en je tijd slim indeelt zodat je werk op tijd af is.
- **Als dit een kracht van jou is:** Jij houdt goed overzicht, ook als er veel tegelijk moet gebeuren. Doordat je vooraf bedenkt welke stappen je gaat zetten, kom je minder snel in tijdnood. Op school of thuis zie je dat terug als je spullen op tijd klaarliggen en je een werkstuk rustig in stukjes afmaakt.
- **Als je hier nog in kunt groeien:** Jij duikt vaak liever meteen enthousiast in een opdracht dan dat je eerst een schema maakt. Een klein beetje voorbereiding helpt je om nog relaxter te werken zonder last-minute stress. **Oefentip voor deze week:** Schrijf deze week voor één opdracht of huiswerktaak eerst drie korte stapjes op een briefje en streep ze één voor één af.

#### 3. Communiceren
- **Wat is deze competentie?** Communiceren betekent dat je duidelijk kunt vertellen wat je denkt of voelt, vragen durft te stellen en rustig kunt luisteren naar een ander.
- **Als dit een kracht van jou is:** Jij weet meestal goed onder woorden te brengen wat je bedoelt, waardoor anderen jou snel begrijpen. Als iets onduidelijk is, durf je een vraag te stellen of het rustig uit te praten. Dat is superhandig bij een presentatie op school, maar ook als er op het plein of thuis eens een misverstand is.
- **Als je hier nog in kunt groeien:** Soms heb je al een heel goed idee in je hoofd, maar is het nog even zoeken naar de juiste woorden om het hardop te zeggen. Dat is heel normaal en je wordt er steeds makkelijker in door het klein te oefenen. **Oefentip voor deze week:** Stel deze week één keer een korte vraag in de klas of thuis als je iets nog niet helemaal snapt — je zult zien dat anderen daar vaak ook blij mee zijn.

#### 4. Doorzetten
- **Wat is deze competentie?** Doorzetten betekent dat je niet meteen opgeeft als iets moeilijk of saai is, maar blijft proberen totdat je verder komt.
- **Als dit een kracht van jou is:** Jij laat je niet snel uit het veld slaan als iets niet in één keer lukt. Als je een fout maakt, kijk je wat je ervan kunt leren en probeer je het gewoon opnieuw. Op school, bij sport of thuis merk je dat wanneer je een lastige som, nieuwe truc of klus toch netjes afmaakt.
- **Als je hier nog in kunt groeien:** Als iets flink tegenzit, is het heel begrijpelijk dat je zin hebt om het even weg te leggen. Toch geeft het een geweldig gevoel als je na een korte pauze ontdekt dat het tóch lukt. **Oefentip voor deze week:** Kies deze week één lastig klusje of moeilijke opdracht, spreek met jezelf af dat je het nog vijf minuten op een andere manier probeert, en vier het daarna even als je een stapje verder bent.

#### 5. Problemen oplossen
- **Wat is deze competentie?** Problemen oplossen betekent dat je rustig uitzoekt wat er misgaat, een groot probleem in kleine stukjes hakt en een slim plan B bedenkt.
- **Als dit een kracht van jou is:** Jij raakt niet snel in paniek als iets anders loopt dan gepland. Je kijkt stap voor stap waar het knoopje zit en verzint vlot een andere manier om verder te kunnen. Dat merk je op school of thuis als iets hapert bij een opdracht, spel of klus en jij met een handige oplossing komt.
- **Als je hier nog in kunt groeien:** Wanneer er ineens iets misgaat, is het heel logisch om even te kijken hoe een ander het aanpakt. Door zelf eerst één klein stapje te bedenken, merk je hoe slim je eigen oplossingen eigenlijk al zijn. **Oefentip voor deze week:** Loop je ergens tegenaan? Stel jezelf eerst de vraag: *"Wat is één klein ding dat ik nu zelf kan proberen?"* voordat je hulp vraagt.

#### 6. Creatief denken
- **Wat is deze competentie?** Creatief denken betekent dat je nieuwe, eigen ideeën verzint en dingen op een originele manier met elkaar kunt combineren.
- **Als dit een kracht van jou is:** Jouw hoofd zit vol verrassende invallen. Waar anderen stoppen bij het eerste idee, denk jij al snel *"wat als we het eens heel anders doen?"*. Op school of thuis komt dat prachtig uit bij het bedenken van verhalen, ontwerpen, spelregels of originele oplossingen.
- **Als je hier nog in kunt groeien:** Jij houdt vaak van duidelijke voorbeelden waarvan je weet dat ze goed werken — en dat geeft rust en houvast. Af en toe een beetje buiten de lijntjes denken kan daar een leuke extra draai aan geven. **Oefentip voor deze week:** Geef bij een opdracht, tekening of spelletje bewust één eigen twist aan een bestaand idee, gewoon om te zien wat er gebeurt.

---

### 2.2 Scoringsmodel & anti-tegenstrijdigheidsregels (`g78-4`)

#### A. Exacte rekenregels per blok
1. **Omgekeerde items (`-`):** `score = 6 - raw` (dus `1 → 5`, `2 → 4`, `3 → 3`, `4 → 2`, `5 → 1`).
2. **Dimensiescores:** rekenkundig gemiddelde van de items in die dimensie (schaal `1,00 – 5,00`), alleen tonen als beschrijvend profiel of visuele balk — **nooit als percentage (`%`)**.
3. **Competenties — harde exclusiviteitsregel (nooit dubbel!):**
   - **Sterke competenties (Krachten):** top 2 tot maximaal 3 competenties met gemiddelde `≥ 3,75`. (Als niemand `≥ 3,75` scoort: neem de hoogste 2 met eerlijke nuance *"Dit laat je het vaakst zien"*.)
   - **Groeicompetenties (Om in te groeien):** 1 tot maximaal 2 competenties met gemiddelde `≤ 3,25` **die NIET in de lijst Sterke competenties voorkomen** (`Except(strongCompetencies)`). Als alle 6 competenties `> 3,25` zijn, kies de allerlaagste 1–2 als *"Hier kun je nóg sterker in worden"* — nooit een kracht als groeipunt herhalen!
4. **RIASEC — echte top-3 code & beroepenmatch:**
   - Rangschik de 6 RIASEC-gemiddelden (`1,00 – 5,00`) van hoog naar laag.
   - **Hoofdinteresses:** top 2–3 letters met score `≥ 3,50` (of bij vlak profiel: top 2 met expliciete toelichting *"Je vindt veel verschillende dingen ongeveer even leuk — dat betekent dat je nog breed aan het ontdekken bent"*).
   - **Top 3–4 sectoren** (NOOIT alle 10 sectoren tonen!): selecteer alleen de 3 tot 4 hoogst matchende sectoren mét per sector één concrete zin die verwijst naar de hoogst scorende RIASEC-items van deze leerling.
   - **5 passende beroepen (met foto uit `wwwroot/images/beroepen/`):** rangschik beroepen via een gewogen matchscore:
     `MatchScore = 0,55 × RIASEC_Match + 0,25 × Competentie_Match + 0,20 × Werkomgeving_Match`
     Garandeer altijd **exact 4–5 niet-lege beroepen** (met veilige fallback als een filter te streng is) en per beroep één korte B1-zin die uitsluitend echte hoge antwoorden van deze leerling citeert.
5. **Werkomgeving & Waarden (Lagune, 1–5 bipolair):**
   - `≤ 2,33` → duidelijke voorkeur voor de linkerpool (bijv. *"Samen in een team"*).
   - `2,34 – 3,66` → *"Je vindt allebei fijn / goede mix"* (bijv. *"Zowel samen als af en toe rustig alleen"*).
   - `≥ 3,67` → duidelijke voorkeur voor de rechterpool (bijv. *"Rustig zelfstandig"*).
6. **Samenhang & anti-tegenstrijdigheidscheck (verplichte lint-regel vóór PDF/HTML-render):**
   - *Regel 1:* Een competentie mag nooit zowel in *Krachten* als in *Groeipunten* staan.
   - *Regel 2:* Als `BigFiveExtraversie ≤ 2,50` én `EnvSamenVsAlleen ≥ 3,67`, schrijf over *"rustig en zelfstandig werken"* en noem de leerling nergens *"een echte groepsprater"*. Als `BigFiveExtraversie ≤ 2,50` maar `Samenwerken ≥ 3,75`, benoem die combinatie positief en kloppend: *"Je hoeft niet de drukste in de groep te zijn om geweldig samen te werken — juist doordat je rustig luistert, werk je fijn met anderen samen."*
   - *Regel 3:* Elke bewering in het *"Dit ben jij"*-verhaal moet een `EvidenceItemId` uit de antwoorden van deze leerling hebben. Geen losse standaardzinnen die niet bij de antwoorden passen.
   - *Regel 4:* Geen enkele sectie mag leeg renderen of vervallen tot "alle 10 sectoren".

#### B. Opbouw van het uitgebreide Paspoort (6–7 overzichtelijke pagina's) & "Dit ben jij"-blad
- **Pagina 1 — Voorblad & "Dit ben jij"-verhaal:** warm, samenhangend persoonlijk verhaal (3 korte alinea's: wie je bent uit Deel 1, waar je blij van wordt uit Deel 2, hoe je werkt uit Deel 3 & 4) + Lobsy-kreeft als motivator.
- **Pagina 2 — Jouw Persoonlijkheid (Deel 1, Big Five):** 5 warme, visuele schuifbalken met korte B1-duiding per eigenschap.
- **Pagina 3 — Waar jij energie van krijgt (Deel 2, RIASEC):** top 3 interesses + top 3–4 passende sectoren (met concrete reden uit jouw antwoorden).
- **Pagina 4 — Jouw Competenties (Deel 3):** uitgebreide kaarten voor de 2–3 **Sterke competenties** én de 1–2 **Groeicompetenties** met volledige B1-uitleg + concrete oefentip voor deze week (uit sectie 2.1).
- **Pagina 5 — Beroepen om eens te bekijken:** 5 beroepenkaarten mét foto's, korte uitleg wat je doet op een werkdag en waarom het past bij jouw antwoorden.
- **Pagina 6 — Hier voel je je thuis & Dit vind je belangrijk (Deel 4):** de 4 werkomgeving- en waardenkaarten + concrete gesprekstips voor op school en **thuis** (met ouders of verzorgers).
- **Pagina 7 (compacte sluitpagina) — Hoe werkt jouw Lobsy Paspoort?:** eerlijke, geruststellende uitleg voor leerling, leerkracht en thuis dat dit een momentopname en gespreksstart is (geen stempel of einduitslag).
