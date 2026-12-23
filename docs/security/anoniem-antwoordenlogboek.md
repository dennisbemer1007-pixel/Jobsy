# Anoniem antwoordenlogboek (`PsychometricResponses`)

Bijlage bij de DPIA. Beschrijft wat het logboek bewaart, hoe het gescheiden blijft van de resultaten op naam, en wat
er aan risico overblijft.

## Doel

Per schaal de betrouwbaarheid toetsen (alfa, omega, item-restcorrelaties) en later Nederlandse referentiegroepen per
schaal maken. Publieke uitleg: `/methodiek` en `/privacy`.

## Wat erin staat

| Kolom | Inhoud |
| --- | --- |
| `Id` | willekeurige GUID, zonder tijd erin |
| `SessionHash` | houdt de antwoorden van **één schaal** van één afname bij elkaar; hash van willekeurige bytes die niet bewaard worden |
| `Module`, `TestVersion`, `IsStandardLength` | welke test, versie en lengte |
| `ItemId`, `Response` | vraagnummer en antwoord |
| `AgeBand` | brede leeftijdsgroep of `unknown` |
| `RecordedWeek` | maandag van de week waarin de test is afgerond |

Er staat geen naam, e-mailadres, account- of leerlingnummer, taal, geslacht, regio, tijdstip of verwijzing naar een
testresultaat in. De tabel heeft geen relaties met andere tabellen. Een kolom toevoegen is een privacybesluit:
`PsychometricLogPrivacyTests` houdt de lijst vast.

## Scheiding van de resultaten op naam

De antwoorden op naam (`Candidate…Profiles.AnswersJson`) staan in dezelfde database. Iemand met leestoegang tot de
database kon ze daardoor naast het logboek leggen. Vier maatregelen maken dat lastiger:

1. **Per schaal, niet per vragenlijst.** Een complete reeks van 25 tot 60 antwoorden is vrijwel uniek en dus een
   vingerafdruk. In het logboek hangen alleen de antwoorden van één schaal samen (meestal 3 tot 10). De schalen van één
   persoon zijn niet meer aan elkaar te koppelen.
2. **Niet in dezelfde transactie.** De antwoorden wachten in het geheugen (`PsychometricResponseBuffer`) tot er minstens
   tien afgeronde tests zijn. Daarna schrijft `PsychometricResponseHostedService` ze als één groep weg. Zo delen ze geen
   transactienummer (`xmin`) of moment met het resultaat op naam.
3. **Willekeurige volgorde.** De hele groep wordt geschud voordat hij wordt opgeslagen. Volgorde in de tabel zegt niets.
4. **Alleen grove kenmerken.** Leeftijdsgroep en week, geen datum of tijd.

## Wat overblijft

- Eén schaal van tien antwoorden kan nog steeds een zeldzaam patroon zijn. Wie de antwoorden op naam al heeft, kan zo'n
  patroon soms terugvinden. Het logboek vertelt dan niets nieuws over die persoon, maar volledig uitgesloten is de
  koppeling niet zolang de antwoorden op naam bestaan. Na verwijdering van het account is er niets meer om mee te
  vergelijken, behalve in back-ups zolang die bewaard blijven.
- Bij het afsluiten van de app worden wachtende antwoorden direct weggeschreven, ook als het er minder dan tien tests
  zijn. Zo'n kleine groep mengt minder.
- Bij een crash gaan wachtende antwoorden verloren. Dat is aanvaard: het zijn onderzoeksgegevens, het resultaat van de
  kandidaat is dan al opgeslagen.
- Verbanden **tussen** schalen (bijvoorbeeld factoranalyse over een hele test) kunnen niet uit dit logboek komen.
  Daarvoor is het onderzoek met toestemming (`AssessmentResearchAttempts`) bedoeld.
- Rijen van vóór deze werkwijze (alleen op acceptatie) hebben nog één `SessionHash` per vragenlijst. Leeg de tabel
  voordat acceptatiegegevens ergens anders voor worden gebruikt.

## Niet hetzelfde

`docs/psychometrie/scripts/export_anonymized_responses.sql` leest de antwoorden op naam en vervangt het accountnummer
door een code. Dat is pseudonimiseren, niet anonimiseren. Gebruik voor onderzoek zonder toestemming alleen
`PsychometricResponses`.
