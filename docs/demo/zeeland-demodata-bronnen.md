# Demo Provincie Zeeland: bronnen en verdelingen

De demo **Provincie Zeeland** op acceptatie gebruikt **nepdata**. Alleen de *verdelingen*
(hoeveel per kern, per sector, per leeftijdsgroep) volgen openbare cijfers, zodat een wethouder
het beeld herkent. Alle personen, antwoorden, sollicitaties en klikken zijn gegenereerd.
Niets in de app zegt dat de data echt is; de scholen dragen "(Demo)" in hun naam.

Opgehaald op 31 december 2026 via de open-data-API van CBS (`https://opendata.cbs.nl/ODataApi/odata/<tabel>`)
en het open-databestand van DUO. Afronding: grootste-restmethode, zodat de totalen precies kloppen.

Een kern in de demo valt samen met de gemeente van dezelfde naam. Voor bijvoorbeeld Veere, Terneuzen,
Borsele en Schouwen-Duiveland telt dus de hele gemeente mee, niet alleen de hoofdkern.

## 0. Opbouw van de demo

- **Zeeland heeft 13 gemeenten** (CBS, tabel **85385NED** *Gebieden in Nederland*, provincie Zeeland):
  Borsele, Goes, Hulst, Kapelle, Middelburg, Noord-Beveland, Reimerswaal, Schouwen-Duiveland, Sluis, Terneuzen,
  Tholen, Veere en Vlissingen. Dezelfde 13 staan in het DUO-bestand (§6) onder provincie Zeeland.
- **Provincie Zeeland** heeft in de demo **11 aangesloten** demogemeenten: Middelburg, Vlissingen, Veere, Goes,
  Kapelle, Borsele, Reimerswaal, Terneuzen, Hulst, Sluis en Schouwen-Duiveland.
- **Nog niet aangesloten:** Noord-Beveland en Tholen. Zo is te zien hoe dat eruitziet. Noord-Beveland is de kleinste
  gemeente van Zeeland; Tholen ligt los van de rest (bij Brabant). Ze staan alleen als naam bij de provincie
  en worden grijs getoond. Er zijn geen records voor.
- Deelgebieden: Walcheren (Middelburg, Vlissingen, Veere), De Bevelanden (Goes, Kapelle, Borsele, Reimerswaal,
  Noord-Beveland), Zeeuws-Vlaanderen (Terneuzen, Hulst, Sluis), Schouwen-Duiveland en Tholen.
- **Logins** (wachtwoord via `DemoUsersSeeder`, staat niet in dit document):
  - `provincie.zeeland@jobsy.local`: de provincie (alleen meekijken, alleen totalen).
  - `gemeente.zeeland@jobsy.local`: gemeente **Goes**. Goes is ook de werkgever van `hr.zeeland@jobsy.local`,
    dus de 6 vacatures van de gemeente zelf staan allemaal bij Goes. De nieuwe gemeenten hebben geen eigen login.
  - `directie.<sleutel>.zeeland@jobsy.local`: de directeur van elke demoschool (zie §6).
- **Demo opnieuw vullen** (beheer of gemeente) vult de hele provincie opnieuw: alle 11 gemeenten tegelijk.
  De seeder is idempotent: twee keer draaien geeft dezelfde records.
- Elke aangesloten gemeente heeft een functie als aanspreekpunt (geen naam), bijvoorbeeld
  "Beleidsadviseur Werk en Inkomen". Dat is een demo-keuze.
- Toestemming van scholen voor een gemeente in een provincie gebruikt tekstversie **v1.1**: die noemt
  dat de totalen ook meetellen bij de provincie.
- **Totalen:** 480 werkzoekenden en 480 vacatures (474 bij werkgevers en 6 van de gemeente zelf). Het aantal
  werkzoekenden en vacatures per inwoner is bewust hoger dan in de eerste demo (250 en 250 bij 7 gemeenten),
  zodat ook kleine gemeenten genoeg records hebben voor de privacygrens van 5.

## 1. Werkzoekenden per gemeente (totaal 480)

- Bron: CBS StatLine, tabel **86165NED** *Kerncijfers wijken en buurten 2025*, onderwerp
  `AantalInwoners_5` (aantal inwoners), regio's GM0687, GM0718, GM0717, GM0664, GM0678, GM0654, GM0703, GM0715, GM0677, GM1714, GM1676, GM1695, GM0716.
- Peildatum: 1 januari 2025.
- URL: https://opendata.cbs.nl/ODataApi/odata/86165NED/TypedDataSet
- Verdeling: 480 werkzoekenden naar rato van de inwoners van de 11 aangesloten gemeenten.

| Gemeente | CBS-code | Inwoners | Aandeel | Demo-werkzoekenden |
|---|---|---:|---:|---:|
| Middelburg | GM0687 | 50.152 | 14,0% | 67 |
| Vlissingen | GM0718 | 45.755 | 12,8% | 61 |
| Veere | GM0717 | 21.945 | 6,1% | 29 |
| Goes | GM0664 | 40.120 | 11,2% | 54 |
| Kapelle | GM0678 | 13.012 | 3,6% | 18 |
| Borsele | GM0654 | 23.125 | 6,5% | 31 |
| Reimerswaal | GM0703 | 23.335 | 6,5% | 31 |
| Terneuzen | GM0715 | 55.653 | 15,5% | 75 |
| Hulst | GM0677 | 27.378 | 7,6% | 37 |
| Sluis | GM1714 | 23.094 | 6,5% | 31 |
| Schouwen-Duiveland | GM1676 | 34.412 | 9,6% | 46 |
| **Totaal aangesloten** | | 357.981 | 100% | **480** |
| Noord-Beveland (niet aangesloten) | GM1695 | 8.046 | | – |
| Tholen (niet aangesloten) | GM0716 | 26.942 | | – |

## 2. Leerlingen groep 7/8 per gemeente (dit schooljaar)

- Bron: dezelfde tabel **86165NED**, onderwerp `k_0Tot15Jaar_8` (inwoners 0 tot 15 jaar), peildatum 1 januari 2025.
- Een aantal per groep 7/8 per gemeente is niet opgehaald; het aandeel 0–15 jaar dient als benadering.
- **Basis:** 360 codes over de eerste 7 gemeenten naar rato van 0–15 jaar. De 4 nieuwe gemeenten krijgen
  codes met dezelfde verhouding (360 codes op 35.978 kinderen, afgerond).
- **In de demo:** Middelburg, Vlissingen, Goes en Terneuzen hebben daarbovenop een extra demoschool
  (zie §6), zodat daar minstens 2 scholen cijfers delen. Die extra klassen volgen geen bron.

| Gemeente | Inwoners 0–15 jaar | Basis (bron) | Codes in de demo |
|---|---:|---:|---:|
| Middelburg | 7.635 | 76 | 116 |
| Vlissingen | 6.101 | 61 | 105 |
| Veere | 3.331 | 33 | 33 |
| Goes | 5.638 | 57 | 103 |
| Kapelle | 2.131 | 21 | 21 |
| Borsele | 3.721 | 37 | 37 |
| Reimerswaal | 4.539 | 45 | 45 |
| Terneuzen | 7.703 | 77 | 113 |
| Hulst | 3.439 | 35 | 35 |
| Sluis | 2.837 | 28 | 28 |
| Schouwen-Duiveland | 4.765 | 48 | 48 |
| **Totaal** | 51.840 | **518** | **684** |

De vergelijkingsklassen van vorig schooljaar (vijf scholen) vallen buiten deze verdeling.
Hoeveel leerlingen een test afmaken, en in welke fase een school zit, is bewust per school verschillend
(geen toestemming, kleine eerste klas, klas die nog bezig is). Dat zijn demo-keuzes, geen cijfers.

## 3. Vacatures per gemeente (totaal 474 bij werkgevers, plus 6 van de gemeente zelf)

- Bron: CBS StatLine, tabel **83582NED** *Banen van werknemers in december; economische activiteit (SBI2008), regio*,
  onderwerp `BanenVanWerknemersInDecember_1`, bedrijfstak `T001081` (A-U alle economische activiteiten).
- Peildatum: december 2025 (periode `2025JJ00`, voorlopige cijfers). Eenheid: x 1.000 banen.
- URL: https://opendata.cbs.nl/ODataApi/odata/83582NED/TypedDataSet

| Gemeente | Banen (x 1.000) | Aandeel | Demo-vacatures |
|---|---:|---:|---:|
| Middelburg | 22,2 | 13,9% | 66 |
| Vlissingen | 17,5 | 11,0% | 52 |
| Veere | 7,8 | 4,9% | 23 |
| Goes | 30,1 | 18,9% | 89 |
| Kapelle | 5,2 | 3,3% | 16 |
| Borsele | 9,2 | 5,8% | 27 |
| Reimerswaal | 10,3 | 6,5% | 31 |
| Terneuzen | 28,0 | 17,6% | 83 |
| Hulst | 7,7 | 4,8% | 23 |
| Sluis | 8,3 | 5,2% | 25 |
| Schouwen-Duiveland | 13,2 | 8,3% | 39 |
| **Totaal** | 159,5 | 100% | **474** |

## 4. Vacatures per sector, per gemeente

- Bron: tabel **83582NED** (zie hierboven), **per gemeente** en per SBI-sectie, december 2025 (voorlopig).
- Regionale *vacature*cijfers per sector zijn bij CBS niet opgehaald: de vacaturetabellen
  (80472ned, 80567ned) zijn landelijk. Daarom volgt de verdeling het aantal **banen** per sector in elke gemeente.
  Zo krijgen Terneuzen en Vlissingen veel productie (haven en industrie), Veere, Sluis en Schouwen-Duiveland
  veel horeca (toerisme), Reimerswaal veel handel en tuinbouw (fruit, mosselen), en Goes veel zorg.
- Indeling naar de sectoren van Lobsy:

| Lobsy-sector | SBI-secties |
|---|---|
| Zorg | Q Gezondheids- en welzijnszorg |
| Winkel | G Handel |
| Kantoor | J Informatie en communicatie, K Financiële dienstverlening, L Onroerend goed, M Specialistische zakelijke diensten, O Openbaar bestuur |
| Productie | C Industrie, D Energievoorziening |
| Horeca | I Horeca |
| Schoonmaak | N Verhuur en overige zakelijke diensten |
| Bouw | F Bouwnijverheid |
| Logistiek | H Vervoer en opslag |
| Tuinbouw | A Landbouw, bosbouw en visserij |

- Niet meegenomen, omdat Lobsy er geen sector voor heeft: P Onderwijs, R Cultuur, sport en recreatie,
  S Overige dienstverlening. SBI N bevat naast schoonmaak ook uitzendbureaus en verhuur; de koppeling aan
  Schoonmaak is een benadering.
- **Geheime cellen:** CBS publiceert sommige cellen niet om bedrijven te beschermen (in de API leeg). Die tellen
  als 0. Voorbeelden: D Energievoorziening in Borsele (kerncentrale), C Industrie in Veere, Hulst en Sluis,
  I Horeca en H Vervoer in Kapelle. Daardoor hebben die gemeenten in de demo 0 vacatures in die sector.
- Per gemeente: banen per Lobsy-sector (x 1.000) en daaronder de demo-vacatures (grootste-restmethode).

| Gemeente | Zorg | Winkel | Kantoor | Productie | Horeca | Schoonmaak | Bouw | Logistiek | Tuinbouw |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Middelburg | 4,8 → **17** | 3,5 → **12** | 5,5 → **19** | 1,4 → **5** | 1,6 → **5** | 0,9 → **3** | 0,6 → **2** | 0,5 → **2** | 0,2 → **1** |
| Vlissingen | 2,8 → **10** | 2,5 → **8** | 2,1 → **7** | 2,9 → **10** | 1,0 → **3** | 2,3 → **8** | 0,7 → **2** | 1,1 → **4** | 0,0 → **0** |
| Veere | 0,9 → **3** | 1,2 → **4** | 1,1 → **4** | 0,0 → **0** | 2,3 → **7** | 0,5 → **2** | 0,5 → **2** | 0,1 → **0** | 0,4 → **1** |
| Goes | 10,4 → **35** | 4,8 → **16** | 4,7 → **16** | 1,8 → **6** | 1,3 → **5** | 1,3 → **5** | 1,0 → **3** | 0,8 → **3** | 0,1 → **0** |
| Kapelle | 1,0 → **4** | 1,1 → **4** | 0,5 → **2** | 0,9 → **3** | 0,0 → **0** | 0,1 → **0** | 0,4 → **2** | 0,0 → **0** | 0,3 → **1** |
| Borsele | 1,3 → **5** | 1,0 → **3** | 1,2 → **4** | 1,3 → **5** | 0,2 → **1** | 0,4 → **1** | 1,0 → **3** | 1,2 → **4** | 0,3 → **1** |
| Reimerswaal | 0,4 → **1** | 2,6 → **8** | 0,9 → **3** | 1,7 → **6** | 0,4 → **1** | 1,4 → **5** | 0,5 → **2** | 0,8 → **3** | 0,7 → **2** |
| Terneuzen | 5,2 → **17** | 3,0 → **10** | 2,8 → **9** | 7,7 → **25** | 1,3 → **4** | 1,7 → **5** | 1,6 → **5** | 2,2 → **7** | 0,2 → **1** |
| Hulst | 2,1 → **8** | 1,6 → **6** | 1,0 → **4** | 0,0 → **0** | 0,6 → **2** | 0,2 → **1** | 0,4 → **1** | 0,3 → **1** | 0,1 → **0** |
| Sluis | 1,1 → **4** | 1,9 → **7** | 1,0 → **3** | 0,0 → **0** | 2,0 → **7** | 0,4 → **1** | 0,3 → **1** | 0,3 → **1** | 0,2 → **1** |
| Schouwen-Duiveland | 1,8 → **6** | 2,7 → **8** | 1,9 → **6** | 1,4 → **4** | 2,1 → **7** | 0,7 → **2** | 0,9 → **3** | 0,3 → **1** | 0,5 → **2** |
| **Totaal** | **110** | **86** | **77** | **64** | **42** | **33** | **26** | **26** | **10** |

De soort vacature (regulier, uitzend, flex, stage MBO/VMBO/HBO, 65+, vrijwilligerswerk, inclusief) en
de 6 vacatures van de gemeente zelf zijn demo-keuzes; daarvoor is geen bronverdeling gebruikt.
De demowerkgevers zijn verzonnen en dragen "(demo)" in hun naam. Vier lokale demowerkgevers nemen de vacatures
van één sector in één gemeente: Industrie Sloegebied (Borsele, productie), Fruitteelt Reimerswaal (tuinbouw),
Strandpaviljoen Renesse (Schouwen-Duiveland, horeca) en Hotel Cadzand-Bad (Sluis, horeca).

## 5. Leeftijd van werkzoekenden

- Bron: CBS StatLine, tabel **86271NED** *Arbeidsdeelname; regionale indeling 2025*, regio AM24 Zeeland
  (arbeidsmarktregio), periode 2025 (definitief).
  Onderwerpen `Beroepsbevolking_2` (x 1.000) en `Werkloosheidspercentage_13`, per leeftijdsgroep.
- URL: https://opendata.cbs.nl/ODataApi/odata/86271NED/TypedDataSet
- De afgeronde aantallen werklozen in de tabel (3, 2 en 2 duizend) zijn te grof. Daarom:
  werklozen per groep = beroepsbevolking x werkloosheidspercentage.

| Leeftijd | Beroepsbevolking (x 1.000) | Werkloosheid | Werklozen (afgeleid, x 1.000) | Aandeel | Demo-werkzoekenden |
|---|---:|---:|---:|---:|---:|
| 15 tot 25 jaar | 36 | 7,3% | 2,63 | 39,0% | 187 |
| 25 tot 45 jaar | 79 | 2,5% | 1,98 | 29,3% | 141 |
| 45 tot 75 jaar | 97 | 2,2% | 2,13 | 31,7% | 152 |
| **Totaal** | | | 6,74 | 100% | **480** |

- **Aandeel 65+: niet opgehaald.** De tabel kent alleen de groep 45 tot 75 jaar, en een UWV-cijfer per
  leeftijd voor Zeeland is niet opgehaald. Binnen 45–74 jaar zijn de leeftijden daarom **neutraal (gelijk)
  verdeeld**. Dat geeft 10 van de 30 leeftijden = 50 demo-werkzoekenden van 65 tot en met 74 jaar.
- Binnen 15–24 en 25–44 jaar zijn de leeftijden ook gelijk verdeeld (15–24 start bij 16 jaar).
- Student, werkstatus, uren, reistijd en sectorwens zijn demo-keuzes, geen bronverdeling.

## 6. Schoolnamen

- Bron: DUO Open Onderwijsdata, bestand **"Alle schoolvestigingen basisonderwijs"**
  (`02.-alle-schoolvestigingen-basisonderwijs.csv`), Last-Modified 1 december 2026.
- URL: https://duo.nl/open_onderwijsdata/images/02.-alle-schoolvestigingen-basisonderwijs.csv
- Alleen de **naam** wordt gebruikt, met "(Demo)" erachter, bij een school in dezelfde gemeente.
- **Niet** overgenomen: BRIN- of vestigingscode, adres, telefoon, website, directeur of e-mail.
  De demo-scholen hebben een nepcode `DEMO-ZLD-01` t/m `DEMO-ZLD-20`. Die past niet in het echte
  BRIN-patroon (2 cijfers + 2 letters), dus een echte school die zich later aanmeldt wordt nooit
  aan demo-data gekoppeld. Directeuren blijven de demo-accounts `directie.<sleutel>.zeeland@jobsy.local`.
- Toestemming, klassen en resultaten bij deze namen zijn verzonnen voor de demo en zeggen niets over de echte school.
- De vier extra scholen uit de eerste provinciedemo hadden verzonnen namen; die zijn nu vervangen door echte
  DUO-namen uit dezelfde gemeente (sleutel en id blijven gelijk).
- Een gemeente met minder dan 2 delende scholen toont "te weinig scholen". In de demo geldt dat voor
  Veere, Kapelle, Hulst en Sluis (bewust, om die regel te laten zien).

| Demo-sleutel (vast id) | Demo-naam | Gemeente | Naam en plaats in DUO-bestand | Toestemming | Fase |
|---|---|---|---|---|---|
| scheldewind | De Stroming (Demo) | Middelburg | De Stroming, Middelburg | gegeven | 3 klassen klaar |
| ankerplaats | De Aventurijn (Demo) | Middelburg | De Aventurijn, Middelburg | gegeven | klassen klaar |
| kompas | De Wissel (Demo) | Vlissingen | De Wissel, Vlissingen | gegeven | klassen klaar |
| vloedlijn | Het Vlot (Demo) | Vlissingen | Het Vlot, Vlissingen | geweigerd | telt niet mee |
| duindoorn | De Omnibus (Demo) | Vlissingen | De Omnibus, Vlissingen | gegeven | klassen bijna klaar |
| vuurtoren | De Magdalon (Demo) | Veere | SVS De Magdalon | nog niet beslist | telt niet mee |
| dijkwacht | De Tweemaster (Demo) | Goes | Openbare Basisschool De Tweemaster, Goes | gegeven | klassen klaar |
| wilgenhof | De Wingerd (Demo) | Goes | De Wingerd, Goes | gegeven | klassen klaar |
| zout | De Linge (Demo) | Kapelle | Christelijke Basisschool de Linge | gegeven | kleine groep 7 |
| leeuwerik | De Leeuwerik (Demo) | Borsele | De Leeuwerik, Lewedorp | gegeven | klas klaar |
| regenboog | De Regenboog (Demo) | Borsele | Basisschool De Regenboog, Nieuwdorp | gegeven | klas nog bezig |
| zevensprong | De Zevensprong (Demo) | Reimerswaal | De Zevensprong, Krabbendijke | gegeven | klassen klaar, ook vorig jaar |
| parelmoer | Parelmoer (Demo) | Reimerswaal | OBS Parelmoer, Yerseke | gegeven | klas bijna klaar |
| zeester | De Twijn (Demo) | Terneuzen | De Twijn, Terneuzen | gegeven | groep 8b nog bezig |
| kreek | De Parel (Demo) | Terneuzen | Christelijke Basisschool de Parel, Terneuzen | uitnodiging open | geen klassen |
| brug | De Steiger (Demo) | Terneuzen | Basisschool De Steiger, Terneuzen | gegeven | klas bijna klaar |
| polder | De Wereldboom (Demo) | Hulst | Basisschool De Wereldboom | gegeven | klassen klaar |
| kustschool | De Kustschool (Demo) | Sluis | Openbare Basisschool De Kustschool, Cadzand | gegeven | klas klaar |
| kirreweie | De Kirreweie (Demo) | Schouwen-Duiveland | Openbare Basisschool De Kirreweie, Burgh-Haamstede | gegeven | klassen klaar |
| morgenster | De Morgenster (Demo) | Schouwen-Duiveland | De Morgenster, Kerkwerve | gegeven | net gestart |
