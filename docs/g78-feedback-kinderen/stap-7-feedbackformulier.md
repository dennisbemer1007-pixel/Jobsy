# Stap 7 — Feedbackformulier na de test (groep 7/8)

Dennis heeft de mockups goedgekeurd. Hij heeft gekozenom bij elke inzending de **school ende week** te bewaren, **zonder leerlinggegevens**.

## Start enmockups

- Start op eeneigenfeaturebranch vanaf de nieuwste `origin/acceptatie`. Haal de benodigde documentatie uit `docs/g78-feedback-kinderen` zonder de hele documentatiebranch te mergen. Deze stap kan los van de eerdere stappen, maar moet aansluitenop de tekstenendroombanenvan stappen2 en4 als die al gemerged zijn.
- Leerling: `docs/g78-feedback-kinderen/feedbackformulier/mockup-01-feedback-leerling.html`, `-390.png` en`-1280.png` (dezelfde bestandsnaam met die uitgangen).
- Lobsy-beheer: `docs/g78-feedback-kinderen/feedbackformulier/mockup-02-feedback-beheer.html`, `-390.png` en`-1280.png`.
- Vragenenonderbouwing: `docs/g78-feedback-kinderen/feedbackformulier/vragen.md`.

## 1. Wanneer het kind het formulier ziet

1. Alleenvoor **groep 7/8**. Na de test gaat het kind zoals nu naar **"Dit benjij"** (`/leerling/dit-ben-jij`). Verander de bestaande afsluiting van de test niet.
2. Als het kind daarna vanuit "Dit benjij" op **"Jouw DNA-paspoort"** klikt, opent het formulier op eeneigenpagina, bijvoorbeeld `GET /leerling/feedback`. Na versturenof overslaan gaat het kind direct door naar **/leerling/paspoort**.
3. Toon het formulier **één keer per leerlingcode**. Na versturenén na overslaan gaat `PupilCode.FeedbackGegeven` op `true`. Daarna gaat die leerling direct naar het paspoort. Verversenvan eennog niet afgerond formulier mag de pagina opnieuw tonen, zodat eenverversing het formulier niet laat verdwijnen.
4. De server controleert dat de leerling in groep 7/8 zit, de test heeft afgerond enhet resultaat al kon bekijkenvanuit "Dit benjij". Gebruik voor de link vanuit "Dit benjij" eeneigenroute of markering; directe GET- of POST-verzoekenvan andere gebruikers, andere leeftijdsgroepenof vóór afronding wordengeweigerd.
5. Ouders, leerkrachtenenvoorbeeldweergavenkrijgenhet formulier niet enkunnengeenfeedback opslaan. Andere routes, zoals PDF enhet openenvan eendroombaan, blijvenwerken.
6. **"Overslaan"** staat zichtbaar **bovenaan enonderaan**, zoals in de mockup. Beide knoppendoenhetzelfde: geenfeedbackrecord opslaan, alleen`FeedbackGegeven= true` zettenennaar het paspoort gaan. Al aangevinkte antwoordenof ingevulde tekst wordenbij overslaan niet bewaard.
7. Alle vragenzijn vrijwillig. Eendeels ingevuld formulier mag wordenverstuurd. Is er helemaal niets ingevuld, behandel versturendan als overslaan.
8. Bij eenopslagfout: houd de invoer op de pagina entoon "Dat lukte niet. Probeer het nog eenkeer of kies Overslaan." De leerling moet altijd kunnenoverslaan.

## 2. Pagina entekstenvan de mockup

- Bovende kop: **Jouw mening**
- Kop: **Wat vind jij van Lobsy?**
- Intro: **Nog 5 korte vragen. Je hoeft niet alles in te vullen.**
- Voorlezenmet de bestaande voorleesfunctie: alle zichtbare vragenenantwoordopties.
- Kreeft: **Help ons Lobsy nog leuker te maken!**
- Privacyregel onderaan: **We bewarenje naam niet bij deze antwoorden. Je leraar ziet niet wat jij hier hebt gekozen.**
- Hoofdknop: **Verstuur enga verder**
- Bij het openenis **niets vooraf aangevinkt**. De aangevinkte antwoordenin de mockup latenalleenzienhoe eenkeuze eruitziet.
- Alle vijf vragenstaan op één pagina. Gebruik grote tikvlakken; op mobiel twee regels per onderdeel zoals in de mockup.

### Vraag 1 — Hoe leuk vond je de test?
Vijf smileys met tekst, één antwoord, in deze volgorde:
**Helemaal niet leuk / Niet zo leuk / Oké / Leuk / Superleuk**

### Vraag 2 — Hoe vond je elk deel van de test?
Uitleg: **Kies per deel eengezichtje. Warende vragenmoeilijk te snappen? Zet dan eenvinkje.**

Eén rij per onderdeel, met eenrond icoontje, de naam van het onderdeel endaaronder waar het over ging.
- Drie keuzes, één antwoord: **Leuk / Oké / Niet leuk**, elk met eensmiley.
- Eenapart vinkje: **Moeilijk te snappen**. Standaard uit; het kind kan het weer uitzetten. Geef elke rij eentoegankelijke naam met het onderdeel erbij.
- **Geenspelletjes** in het formulier of in de reisbalk van deze feedbackpagina.

| Volgorde | Vaste sleutel | Zee-expeditie (`zee`, standaard) | Eilandtuin (`tuin`) | Sterrenkust (`ster`) | Tekst eronder |
|---|---|---|---|---|---|
| 1 | `koraalrif` | Koraalrif | Bloemenbaai | Duinpad | Hoe benjij? |
| 2 | `schatgrot` | Schatgrot | Kruidentuin | Maangrot | Beroepentest |
| 3 | `pauze-eiland` | Pauze-eiland | Pauze-eiland | Sterrenkamp | Wat vind jij leuk? |
| 4 | `vuurtoren` | Vuurtoren| Waterval | Sterrentoren| Wat doe je vaak? |
| 5 | `lagune` | Lagune | Zonnelagune | Sterrenbaai | Waar voel je je thuis? |
| 6 | `vakken` | Hoe vind jij je vakken? | Hoe vind jij je vakken? | Hoe vind jij je vakken? | — |
| 7 | `droombaan` | Droombaan | Droombaan | Droombaan | Welk beroep past bij jou? |

- **Hardcode deze namenniet.** Gebruik het gekozenthema van de leerling ende bestaande UI-teksten:
  - Wereldenenpauzepunt: `PupilJourneyTheme.WorldTitleKey` in `Jobsy.Core/Scholen/PupilJourneyTheme.cs`.
  - Icoontjes: dezelfde afbeeldingenals de bestaande reisbalk, via `PupilJourneyTheme.WorldBandImageStem` / `PupilGroep78Journey.DotImageStem` in `Jobsy.Web/wwwroot/leerling/werelden/img/`.
  - Ondertekst van de vier testdelen: `PupilG78ReisQuestionKicker.CultureKey` / `PupilG78V4ReisSection`, strings `Leerling.G78V4.ReisSection.*`.
  - Pauzepunt: `Leerling.World.Island.Sub`.
  - Vakken: `Leerling.Vakken.Heading`, met het boekicoon uit de mockup.
  - Droombaan: `Leerling.G78.Dream.Kicker` ende tekst van de bestaande vraag. Icoon: de bestaande zeekaart of het bijbehorende resultaatbeeld van het thema. Is stap 4 gemerged, gebruik dan **Droombanen** en**Wat wil jij later worden?** via de dan geldende UI-teksten.
  - Is stap 2 gemerged enheet `Hoe benjij?` nu `Wat past bij jou?`, toon dan automatisch de nieuwe tekst.

**Toon alleenonderdelendie deze leerling echt heeft afgerond.** Bepaal dit op de server uit bestaande voortgang enresultaten:
- Vier testdelen: alle vragenvan dat deel zijn beantwoord.
- Pauzepunt: `ChipsSavedAtUtc` is gevuld. Ook afrondenzonder iets te kiezentelt als afgerond.
- Vakken: de vakkentest is opgeslagen/afgerond (`VakScoresJson` of het bestaande afrondingssignaal).
- Droombaan: de leerling heeft de droombaanstap afgerond, inclusief eenopgeslagenkeuze "Ik weet het nog niet". Alleeneenaanbevolenberoep krijgentelt niet.
- Als de voortgang na afronding is gewist maar het bestaande `PupilResult` aantoont dat eendeel is afgerond, gebruik dan die bestaande gegevens. Van eendeel dat niet wordt getoond, wordt niets opgeslagen.
- De server weigert antwoordenvoor onderdelendie het kind niet heeft afgerond envoor onbekende sleutels.

### Vraag 3 — Hoe lang vond je de test?
Eén antwoord: **Te kort / Precies goed / Te lang**

### Vraag 4 — Herkenje jezelf in "Dit benjij"?
Eén antwoord: **Ja, dat benik / Eendeel klopt / Nee, dat benik niet / Weet ik niet**

### Vraag 5 — Heb je nog eentip voor ons? (niet verplicht)
- Waarschuwing bovenhet tekstveld: **Schrijf geennamenop.**
- Placeholder: **Schrijf hier je tip...**
- Teller: **0 van 200 tekens**, die mee verandert.
- Optioneel, maximaal **200 tekens**. Valideer in de browser én op de server. Langere tekst niet opslaan; toon eeneenvoudige melding enbehoud de invoer. Lege tekst of alleenspaties wordt `null`.
- De tip gaat niet naar eenAI-dienst.

## 3. Gegevensmodel enmigratie

Voeg eenanonieme entiteit toe, bijvoorbeeld `AnonymousPupilFeedback` in `Jobsy.Core/Entities/Scholen/`. Namenmogenaansluitenop bestaande conventies.

| Veld | Type eninhoud |
|---|---|
| `Id` | Willekeurige Guid, primary key. Geenoplopend nummer enniet afgeleid van de leerling. |
| `TestVersion` | Verplichte tekst: de bestaande testversie van het afgeronde resultaat, zoals `g78-4` (`PupilResult.ScoringVersion`, `PupilG78ScoringVersions`). |
| `SchoolId` | Verplichte Guid van de school. |
| `IsoYear`, `IsoWeek` | Verplichte integers. Berekenmet `ISOWeek.GetYear` en`ISOWeek.GetWeekOfYear` op de lokale datum in Europe/Amsterdam. Gebruik het ISO-jaar, ook rond oud ennieuw. |
| `OverallFun` | Nullable, vraag 1: waarde 1–5 in de volgorde hierboven. |
| `Length` | Nullable, vraag 3: `te-kort`, `precies-goed`, `te-lang`. |
| `Recognition` | Nullable, vraag 4: `ja`, `gedeeltelijk`, `nee`, `weet-ik-niet`. |
| Onderdelen| Voor elk getoond onderdeel: vaste `PartKey`, nullable `Fun` (`leuk`, `oke`, `niet-leuk`) en`Difficult` (bool). Sla dit op in eeneigenanonieme kindtabel `AnonymousPupilFeedbackPart` met unieke combinatie van `FeedbackId` en`PartKey`. Geenleerlinggegevens. |

- **Tips:** bewaar de optionele tip (maximaal 200 tekens) anoniem. Bij voorkeur in eenaparte tabel `AnonymousPupilFeedbackTip` met alleeneenwillekeurige `Id`, `TestVersion`, `SchoolId`, `IsoYear`, `IsoWeek` en`Text`, zonder koppeling naar het feedbackrecord. Zo kan de beheerder tips filterenzonder ze aan de andere antwoordente koppelen.
- **Verbodenin alle feedbacktabellen:** leerling-id, leerlingcode of hash daarvan, klas-id of klasnaam, naam of bijnaam, sessie-id, IP-adres, user-agent, exact tijdstip, ennavigatie- of auditgegevens die naar eenleerling terugleiden. Geen`CreatedAt`, `UpdatedAt` of algemene auditinterceptor die zulke veldentoevoegt.
- Bepaal testversie, school enweek **op de server** uit de ingelogde leerling: `PupilCode → SchoolClass → School`. Neem deze waardennooit over uit het formulier.
- Voeg aan `PupilCode` (`Jobsy.Core/Entities/Scholen/PupilCode.cs`) toe: **`bool FeedbackGegeven`**, standaard `false`. Geennavigatie tussen`PupilCode` ende feedbacktabellen. Toon deze vlag niet aan leerkrachtenof ouders.
- Sla de feedback enhet zettenvan de vlag op in **één databasetransactie**. Zet de vlag met eenatomaire voorwaardelijke update (`WHERE FeedbackGegeven= false`) of gelijkwaardige concurrencycontrole. Bij twee gelijktijdige inzendingenwordt er precies één opgeslagen. Eentweede inzending slaat niets op enstuurt de leerling door naar het paspoort. Mislukt het opslaan, draai alles terug.
- Beveilig POST-verzoekenmet de bestaande antiforgery-controle. Valideer alle antwoordwaardenaan de serverkant.
- Log geeninhoud van feedback of tips, enmaak geenauditlog of analytics die eenleerling aan eenfeedbackrecord koppelt.

**EF-migratie:** maak één gewone EF Core-migratie in `Jobsy.Infrastructure/Data/Migrations/` voor de nieuwe tabellenen`PupilCode.FeedbackGegeven`, inclusief bijgewerkte `JobsyDbContext` enmodelsnapshot. Controleer of bestaande idempotente migratievoorzieningenook moetenwordenbijgewerkt. Bestaande leerlingenkrijgen`false`. Voeg eenindex toe op `SchoolId`, `IsoYear`, `IsoWeek` waar dat nuttig is voor de filters.

## 4. Beheeroverzicht

- Eigenpagina, bijvoorbeeld **/admin/scholen/feedback-leerlingen**, met eenlink vanuit het bestaande Lobsy-beheer.
- **AlleenLobsy-admin** (`JobsyRoles.Admin`). Beveilig zowel de webpagina als elk achterliggend API-endpoint. Schooladmins, leerkrachten, leerlingen, ouders, gemeenten, provincies enniet-ingelogde bezoekers krijgengeentoegang.
- Gewone, strakke pagina zoals mockup 2: crème `#FAF7F0` / `#F6EFE1`, dunne randen, `#0A2044` alleenvoor koppenenaccenten. Geenwereldenachtergrond.
- Titel: **Feedback van leerlingen**. Ondertitel: **Alle antwoordensamen, zonder namen. Alleenzichtbaar voor Lobsy beheer.**
- Filters, samente gebruiken: **Periode** (Laatste 4 weken, Laatste 12 weken, Alle periodes), **School** (Alle scholenof één school) enals extra **Testversie**. Standaard: laatste 4 weken, alle scholenenalle testversies.
- Toon het aantal ingevulde formulieren.
- **Per deel:** gemiddelde leukheid (Niet leuk = 1, Oké = 2, Leuk = 3), aantallenLeuk, Oké enNiet leuk, enaantal **Moeilijk te snappen** tenopzichte van het aantal reacties voor dat deel. Toon voor het gemiddelde alleende ingevulde leukheidsantwoorden. Tel antwoordenvan verschillende wereldensamenop de vaste onderdeelsleutel entoon de neutrale onderwerpnaam erbij, zodat het overzicht voor alle thema's klopt.
- **Markeer het deel met de meeste antwoorden"Moeilijk te snappen"** met eenlichte achtergrond enhet label **Meeste moeilijke vragen**, plus de regel **"Bekijk eerst: …"** erboven. Bij eengelijke stand: markeer alle delenmet dat hoogste aantal. Zijn er geenmeldingen: markeer niets.
- Toon daaronder de aantallenper antwoord voor vraag 1, 3 en4. Tel niet-beantwoorde vragenapart als "Niet ingevuld" of laat zienhoeveel antwoordener zijn; verzin geenantwoorden.
- **Lijst met vrije tips**, in willekeurige volgorde, HTML-gecodeerd als gewone tekst. Pagineer bij veel tips.
- **Tips enandere feedback per leerling wordennooit getoond aan leerkrachten**, ook niet via schooladmin, ouders, provincie, exports, PDF's of andere API's.
- Toon bij eenselectie met **1 tot enmet 4** ingevulde formulierengeencijfers engeentips, maar: "Er zijn nog te weinig antwoordenom te tonen." Bij 0: "Er is nog geenfeedback voor deze keuze."
- Kopieer **geenvoorbeeldgegevens** uit de mockup naar de applicatie. Het label "Voorbeeldgegevens" hoort alleenbij de mockup.

## 5. Tests

Voeg tests toe voor:
- **Flow:** na "Dit benjij" op weg naar het paspoort verschijnt het formulier één keer; versturenende overslaan-knoppenboven- enonderaan leidennaar het paspoort; daarna verschijnt het formulier niet meer. Overslaan slaat geenfeedback op.
- **Onderdelenenthema's:** alleenafgeronde delenwordengetoond; juiste namenenicoontjes voor `zee`, `tuin` en`ster`; geenspelletjes; de server weigert niet-afgeronde of onbekende delen.
- **Validatie:** alle antwoordwaarden, gedeeltelijk invullen, leeg formulier, tip van 200 tekens toegestaan en201 tekens geweigerd.
- **Eén inzending:** tweede engelijktijdige inzending gevenmaximaal één record.
- **Privacy:** controleer entiteitenén EF-model/databasekolommenvan alle feedbacktabellen: geenleerling-, code-, klas-, naam-, sessie-, IP- of exacte tijdveldenengeenrelatie naar `PupilCode`. Eeninzending bewaart de school entestversie van de server ende juiste ISO-week, ook bij eenjaarwisseling. Handmatig meegestuurde school- of versiewaardenwordengenegeerd.
- **Autorisatie:** alleen`Admin` kan de overzichtspagina enalle bijbehorende API's openen. Test `Teacher`, `SchoolAdmin`, leerling, `Province`, `Municipality` enanoniem op toegang geweigerd. Test ook dat tips enfeedback niet voorkomenin leerkrachtpagina's, API's enexports.
- **Beheer:** filters periode, school entestversie; juiste tellingen; markering van het deel met de meeste "Moeilijk te snappen"; kleine groepenverborgen; tips veilig als tekst weergegeven.
- **Migratie:** de migratie werkt op eennieuwe database enop eenbestaande database met leerlingcodes.

## Algemene regels

- Bouw alleendeze stap, op eeneigenfeaturebranch vanaf de nieuwste `origin/acceptatie`.
- Maak eenPR naar **`acceptatie`, nooit naar `main`**. Niet mergenenniet deployen. Dennis bekijkt de PR eerst.
- Wijzig niets in `.github/workflows/*`.
- Verzwak, verwijder of sla geen(guard)tests over. Pas alleentests aan waarvan de verwachting door deze goedgekeurde wijziging verandert, enbehoud daarbij dezelfde of sterkere controle. **Voeg tests toe.**
- Alle tekstenvoor leerlingenzijn eenvoudig Nederlands, **B1 of lager**, zonder onverklaard jargon enzonder het woord **"soms"**. Pas voorleestekstenmee aan enhoud bestaande vertalingenwerkend.
- Toon **geenpercentages** aan leerlingenenouders.
- De kreeftcoach staat **rechtsonder**, op dezelfde plek als op de andere leerlingpagina's. Hij bedekt nooit knoppen, invoerveldenof andere bedieningselementen. Maak ruimte voor de coach alleenonderaan de pagina, onder de inhoud. Niets mag over elkaar of buitenbeeld vallen. Gebruik de bestaande kreeft enspraakballon.
- Neem de goedgekeurde mockups **letterlijk** over: dezelfde kleuren, lettertypen, afstanden, afgeronde kaartenenwarme uitstraling. De HTML bevat de CSS; de PNG's zijn de visuele referentie.
- Alleengroep 7/8. Laat andere leeftijdsgroepenongewijzigd.
- Schrijf overzichtelijke, herbruikbare code. Werk bij gewijzigde CSS/JS de bestaande assetversies bij.
- Zet screenshots van **390 px en1280 px** van zowel het leerlingformulier als het beheeroverzicht in de artifacts van de cloudagent enverwijs ernaar in de PR.
- Zorg dat de **CI groen** is voordat je de PR klaar meldt.
