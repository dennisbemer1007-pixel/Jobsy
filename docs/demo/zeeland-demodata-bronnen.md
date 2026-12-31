# Demo Provincie Zeeland: bronnen en verdelingen

De demo **Provincie Zeeland** op acceptatie gebruikt **nepdata**. Alleen de *verdelingen*
(hoeveel per kern, per sector, per leeftijdsgroep) volgen openbare cijfers, zodat een wethouder
het beeld herkent. Alle personen, antwoorden, sollicitaties en klikken zijn gegenereerd.
Niets in de app zegt dat de data echt is; de scholen dragen "(Demo)" in hun naam.

Opgehaald op 31 december 2026 via de open-data-API van CBS (`https://opendata.cbs.nl/ODataApi/odata/<tabel>`)
en het open-databestand van DUO. Afronding: grootste-restmethode, zodat de totalen precies kloppen.

Een kern in de demo valt samen met de gemeente van dezelfde naam. Voor Veere, Terneuzen en Hulst
telt dus de hele gemeente mee, niet alleen de hoofdkern.

## 0. Opbouw van de demo

- **Provincie Zeeland** met 7 aangesloten demogemeenten: Middelburg, Vlissingen, Veere, Goes, Kapelle,
  Terneuzen en Hulst. Elke gemeente heeft de scholen, werkzoekenden en vacatures van haar eigen kern
  (de vroegere records van "Regio Zeeland", verplaatst per kern; aantallen en bronnen hieronder blijven gelijk).
- **Nog niet aangesloten:** Schouwen-Duiveland, Borsele en Sluis. Die staan alleen als naam bij de provincie
  en worden grijs getoond. Er zijn geen records voor.
- **Logins** (wachtwoord via `DemoUsersSeeder`, staat niet in dit document):
  - `provincie.zeeland@jobsy.local`: de provincie (alleen meekijken, alleen totalen).
  - `gemeente.zeeland@jobsy.local`: gemeente **Goes**. Goes is ook de werkgever van `hr.zeeland@jobsy.local`,
    dus de 6 vacatures van de gemeente zelf staan allemaal bij Goes.
  - `directie.<sleutel>.zeeland@jobsy.local`: de directeur van elke demoschool (zie §6).
- **Demo opnieuw vullen** (beheer of gemeente) vult de hele provincie opnieuw: alle 7 gemeenten tegelijk.
  De seeder is idempotent: twee keer draaien geeft dezelfde records.
- Elke aangesloten gemeente heeft een functie als aanspreekpunt (geen naam), bijvoorbeeld
  "Beleidsadviseur Werk en Inkomen".
- Toestemming van scholen voor een gemeente in een provincie gebruikt tekstversie **v1.1**: die noemt
  dat de totalen ook meetellen bij de provincie.

## 1. Werkzoekenden per kern (totaal 250)

- Bron: CBS StatLine, tabel **86165NED** *Kerncijfers wijken en buurten 2025*, onderwerp
  `AantalInwoners_5` (aantal inwoners), regio's GM0687, GM0718, GM0717, GM0664, GM0678, GM0715, GM0677.
- Peildatum: 1 januari 2025.
- URL: https://opendata.cbs.nl/ODataApi/odata/86165NED/TypedDataSet

| Kern (gemeente) | Inwoners | Aandeel | Demo-werkzoekenden |
|---|---:|---:|---:|
| Middelburg | 50.152 | 19,7% | 49 |
| Vlissingen | 45.755 | 18,0% | 45 |
| Veere | 21.945 | 8,6% | 22 |
| Goes | 40.120 | 15,8% | 39 |
| Kapelle | 13.012 | 5,1% | 13 |
| Terneuzen | 55.653 | 21,9% | 55 |
| Hulst | 27.378 | 10,8% | 27 |
| **Totaal** | 254.015 | 100% | **250** |

## 2. Leerlingen groep 7/8 per kern (dit schooljaar, totaal 360 codes)

- Bron: dezelfde tabel **86165NED**, onderwerp `k_0Tot15Jaar_8` (inwoners 0 tot 15 jaar), peildatum 1 januari 2025.
- Een aantal per groep 7/8 per kern is niet opgehaald; het aandeel 0–15 jaar dient als benadering.

| Kern | Inwoners 0–15 jaar | Aandeel | Demo-leerlingcodes |
|---|---:|---:|---:|
| Middelburg | 7.635 | 21,2% | 76 |
| Vlissingen | 6.101 | 17,0% | 61 |
| Veere | 3.331 | 9,3% | 33 |
| Goes | 5.638 | 15,7% | 57 |
| Kapelle | 2.131 | 5,9% | 21 |
| Terneuzen | 7.703 | 21,4% | 77 |
| Hulst | 3.439 | 9,6% | 35 |
| **Totaal** | 35.978 | 100% | **360** |

De vergelijkingsklassen van vorig schooljaar (vier scholen) vallen buiten deze verdeling.
Hoeveel leerlingen een test afmaken, en in welke fase een school zit, is bewust per school verschillend
(geen toestemming, kleine eerste klas, klas die nog bezig is). Dat zijn demo-keuzes, geen cijfers.

## 3. Vacatures per kern (totaal 244 bij werkgevers, plus 6 van de gemeente zelf)

- Bron: CBS StatLine, tabel **83582NED** *Banen van werknemers in december; economische activiteit (SBI2008), regio*,
  onderwerp `BanenVanWerknemersInDecember_1`, bedrijfstak `T001081` (A-U alle economische activiteiten).
- Peildatum: december 2025 (CBS-status: voorlopige cijfers). Eenheid: x 1.000 banen.
- URL: https://opendata.cbs.nl/ODataApi/odata/83582NED/TypedDataSet

| Kern (gemeente) | Banen (x 1.000) | Aandeel | Demo-vacatures |
|---|---:|---:|---:|
| Middelburg | 22,2 | 18,7% | 46 |
| Vlissingen | 17,5 | 14,8% | 36 |
| Veere | 7,8 | 6,6% | 16 |
| Goes | 30,1 | 25,4% | 62 |
| Kapelle | 5,2 | 4,4% | 11 |
| Terneuzen | 28,0 | 23,6% | 57 |
| Hulst | 7,7 | 6,5% | 16 |
| **Totaal** | 118,5 | 100% | **244** |

## 4. Vacatures per sector

- Bron: tabel **83582NED** (zie hierboven), regio **AM24 Zeeland (arbeidsmarktregio)**, peildatum december 2025 (voorlopig).
- Regionale *vacature*cijfers per sector zijn bij CBS niet opgehaald: de vacaturetabellen
  (80472ned, 80567ned) zijn landelijk. Daarom volgt de verdeling het aantal **banen** per sector in Zeeland.
- Indeling naar de sectoren van Lobsy:

| Lobsy-sector | SBI-secties | Banen (x 1.000) | Aandeel | Demo-vacatures |
|---|---|---:|---:|---:|
| Zorg | Q Gezondheids- en welzijnszorg | 33,7 | 21,8% | 53 |
| Winkel | G Handel | 27,9 | 18,1% | 44 |
| Kantoor | J Informatie en communicatie (1,8), K Financiële dienstverlening (2,1), L Onroerend goed (1,5), M Specialistische zakelijke diensten (8,1), O Openbaar bestuur (10,5) | 24,0 | 15,6% | 38 |
| Productie | C Industrie (22,4), D Energievoorziening (1,3) | 23,7 | 15,4% | 37 |
| Horeca | I Horeca | 13,6 | 8,8% | 21 |
| Schoonmaak | N Verhuur en overige zakelijke diensten | 11,2 | 7,3% | 18 |
| Bouw | F Bouwnijverheid | 8,6 | 5,6% | 14 |
| Logistiek | H Vervoer en opslag | 8,0 | 5,2% | 13 |
| Tuinbouw | A Landbouw, bosbouw en visserij | 3,6 | 2,3% | 6 |
| **Totaal** | | 154,3 | 100% | **244** |

Niet meegenomen, omdat Lobsy er geen sector voor heeft: P Onderwijs (10,5), R Cultuur, sport en recreatie (2,4),
S Overige dienstverlening (1,5). B Delfstoffenwinning en E Waterbedrijven hebben in de bron geen waarde.
SBI N bevat naast schoonmaak ook uitzendbureaus en verhuur; de koppeling aan Schoonmaak is een benadering.

De soort vacature (regulier, uitzend, flex, stage MBO/VMBO/HBO, 65+, vrijwilligerswerk, inclusief) en
de 6 vacatures van de gemeente zelf zijn demo-keuzes; daarvoor is geen bronverdeling gebruikt.

## 5. Leeftijd van werkzoekenden

- Bron: CBS StatLine, tabel **86271NED** *Arbeidsdeelname; regionale indeling 2025*, regio AM24 Zeeland
  (arbeidsmarktregio), periode 2025 (definitief).
  Onderwerpen `Beroepsbevolking_2` (x 1.000) en `Werkloosheidspercentage_13`, per leeftijdsgroep.
- URL: https://opendata.cbs.nl/ODataApi/odata/86271NED/TypedDataSet
- De afgeronde aantallen werklozen in de tabel (3, 2 en 2 duizend) zijn te grof. Daarom:
  werklozen per groep = beroepsbevolking x werkloosheidspercentage.

| Leeftijd | Beroepsbevolking (x 1.000) | Werkloosheid | Werklozen (afgeleid, x 1.000) | Aandeel | Demo-werkzoekenden |
|---|---:|---:|---:|---:|---:|
| 15 tot 25 jaar | 36 | 7,3% | 2,63 | 39,0% | 98 |
| 25 tot 45 jaar | 79 | 2,5% | 1,98 | 29,3% | 73 |
| 45 tot 75 jaar | 97 | 2,2% | 2,13 | 31,7% | 79 |
| **Totaal** | | | 6,74 | 100% | **250** |

- **Aandeel 65+: niet opgehaald.** De tabel kent alleen de groep 45 tot 75 jaar, en een UWV-cijfer per
  leeftijd voor Zeeland is niet opgehaald. Binnen 45–74 jaar zijn de leeftijden daarom **neutraal (gelijk)
  verdeeld**. Dat geeft 10 van de 30 leeftijden = 26 demo-werkzoekenden van 65 tot en met 74 jaar.
- Binnen 15–24 en 25–44 jaar zijn de leeftijden ook gelijk verdeeld (15–24 start bij 16 jaar).
- Student, werkstatus, uren, reistijd en sectorwens zijn demo-keuzes, geen bronverdeling.

## 6. Schoolnamen

- Bron: DUO Open Onderwijsdata, bestand **"Alle schoolvestigingen basisonderwijs"**
  (`02.-alle-schoolvestigingen-basisonderwijs.csv`), Last-Modified 1 december 2026.
- URL: https://duo.nl/open_onderwijsdata/images/02.-alle-schoolvestigingen-basisonderwijs.csv
- Alleen de **naam** wordt gebruikt, met "(Demo)" erachter, bij een school in dezelfde plaats.
- **Niet** overgenomen: BRIN- of vestigingscode, adres, telefoon, website, directeur of e-mail.
  De demo-scholen hebben een nepcode `DEMO-ZLD-01` t/m `DEMO-ZLD-13`. Die past niet in het echte
  BRIN-patroon (2 cijfers + 2 letters), dus een echte school die zich later aanmeldt wordt nooit
  aan demo-data gekoppeld. Directeuren blijven de demo-accounts `directie.<sleutel>.zeeland@jobsy.local`.
- Toestemming, klassen en resultaten bij deze namen zijn verzonnen voor de demo en zeggen niets over de echte school.

| Demo-sleutel (vast id) | Demo-naam | Plaats | Naam in DUO-bestand |
|---|---|---|---|
| scheldewind | De Stroming (Demo) | Middelburg | De Stroming |
| kompas | De Wissel (Demo) | Vlissingen | De Wissel |
| vloedlijn | Het Vlot (Demo) | Vlissingen | Het Vlot |
| dijkwacht | De Tweemaster (Demo) | Goes | Openbare Basisschool De Tweemaster |
| zout | De Linge (Demo) | Kapelle | Christelijke Basisschool de Linge |
| zeester | De Twijn (Demo) | Terneuzen | De Twijn |
| kreek | De Parel (Demo) | Terneuzen | Christelijke Basisschool de Parel |
| polder | De Wereldboom (Demo) | Hulst | Basisschool De Wereldboom |
| vuurtoren | De Magdalon (Demo) | Veere | SVS De Magdalon |
| ankerplaats | De Ankerplaats (Demo) | Middelburg | — (extra demoschool) |
| duindoorn | De Duindoorn (Demo) | Vlissingen | — (extra demoschool) |
| wilgenhof | De Wilgenhof (Demo) | Goes | — (extra demoschool) |
| brug | De Brug (Demo) | Terneuzen | — (extra demoschool) |

De vier extra demoscholen zijn nodig zodat Middelburg, Vlissingen, Goes en Terneuzen elk minstens 2 delende
scholen hebben (anders toont de provincie "te weinig scholen"). Hun namen zijn verzonnen; ze heten
"(Demo)" zoals de andere demoscholen.
