# Teksten welkomstscherm groep 7/8 (letterlijk overnemen)

Alle tekst hieronder staat **letterlijk** zo in de app. Niet herschrijven, niet inkorten, geen extra zinnen.
Niveau B1 of lager, voor kinderen van 10 tot 12 jaar. Vaste teksten, geen AI.

**Hoe voeg je ze toe:** in `Jobsy.Web/Localization/UiStringsScholen.cs`, in dezelfde stijl als `nl["Leerling.Wereld.Title"] = ...`. 
`Leerling.*` is een NL-only prefix, dus alleen `nl[...]` is genoeg (geen en/pl/ro/ar nodig).
`{0}`, `{1}` zijn `string.Format`-plekken. Op de plekken met een bijnaam (zie kolom *Waar*) vul je de naam **alleen** met `textContent` in, nooit met `innerHTML`.

## Nieuwe sleutels

| Sleutel | Tekst | Waar |
|---|---|---|
| `Leerling.Welkom.DocumentTitle` | Welkom bij Lobsy | Tabblad-titel. Vervangt de titel Leerling.Wereld.Title op /leerling/wereld. |
| `Leerling.Welkom.Title.Anon` | Welkom! | Kop (h1) zonder bijnaam. |
| `Leerling.Welkom.Title.Named` | Welkom, {0}! | Kop (h1) met bijnaam. {0} = de bijnaam, alleen via textContent invullen. |
| `Leerling.Welkom.Lead` | Fijn dat je er bent! Vandaag ga je op ontdekkingsreis. Onderweg leer je jezelf beter kennen. | Eerste zin onder de kop. |
| `Leerling.Welkom.Nick.Label` | Hoe wil je genoemd worden? | Label bij het invulveld (echt `<label for>`). |
| `Leerling.Welkom.Nick.Placeholder` | Typ een bijnaam | Placeholder in het veld. |
| `Leerling.Welkom.Nick.Optional` | Dit hoeft niet. Je mag ook gewoon verder gaan. | Kleine tekst onder het label. |
| `Leerling.Welkom.Nick.Save` | Opslaan | Compacte knop naast het veld. |
| `Leerling.Welkom.Nick.Hint` | Kies een bijnaam, niet je echte naam. | Eerste privacyregel (met slotje). |
| `Leerling.Welkom.Nick.Privacy` | Je bijnaam blijft op dit apparaat. Lobsy en je school zien hem niet. Stop je? Dan wissen we hem. | Tweede privacyregel. |
| `Leerling.Welkom.Nick.Set` | Ik noem je {0}. Dat blijft alleen op dit apparaat. | Als er een bijnaam is. {0} = bijnaam, vet gedrukt (`<b>`), via textContent. |
| `Leerling.Welkom.Nick.Change` | Andere bijnaam | Link-knop bij de opgeslagen bijnaam. |
| `Leerling.Welkom.Nick.Clear` | Wissen | Link-knop bij de opgeslagen bijnaam. |
| `Leerling.Welkom.Nick.Error.Empty` | Typ eerst een bijnaam. Of ga gewoon verder zonder. | Foutmelding bij Opslaan met een leeg veld. |
| `Leerling.Welkom.Nick.Error.Chars` | Gebruik alleen letters, cijfers en spaties. | Foutmelding bij andere tekens (zie PROMPT.md voor de toegestane tekens). |
| `Leerling.Welkom.Nick.Error.TooLong` | Een bijnaam mag maximaal 20 tekens zijn. | Foutmelding bij meer dan 20 tekens (vangnet naast maxlength). |
| `Leerling.Welkom.Nick.Error.Storage` | Je bijnaam kan nu niet worden bewaard. Dat is niet erg. Je kunt gewoon verder. | Als localStorage niet werkt (bijvoorbeeld privévenster). |
| `Leerling.Welkom.Why.Title` | Waarom doe je dit? | Kop (h2). |
| `Leerling.Welkom.Why.Sub` | De vragen gaan over jou. Er zijn geen foute antwoorden. | Regel onder de kop. |
| `Leerling.Welkom.Why.1` | Je leert jezelf beter kennen. | Punt 1. |
| `Leerling.Welkom.Why.2` | Je ziet waar je goed in bent en waar je nog in kunt groeien. | Punt 2. |
| `Leerling.Welkom.Why.3` | Het helpt je kiezen: welke school na groep 8 en welk werk je leuk lijkt. | Punt 3. |
| `Leerling.Welkom.Why.4` | Je juf of meester en je ouders kunnen je daardoor beter helpen. | Punt 4. |
| `Leerling.Welkom.Parts.Title` | Dit ga je ontdekken | Kop (h2). |
| `Leerling.Welkom.Parts.Sub` | Je reis heeft 4 delen. Samen zijn dat {0} vragen. | {0} = PupilG78SessionCopy.TotalQuestions(versie) (80 of 60). |
| `Leerling.Welkom.Part.Label` | Deel {0} | Klein label boven elke deelkaart. {0} = 1 t/m 4. |
| `Leerling.Welkom.Part.Count` | {0} vragen | Onderaan elke deelkaart. {0} = PupilG78SessionCopy.QuestionsPerPart(versie) (20 of 15). |
| `Leerling.Welkom.Part.1.Title` | Hoe ben jij? | Deel 1, titel (h3). |
| `Leerling.Welkom.Part.1.Body` | Hoe jij samenwerkt, plant en iets nieuws probeert. En wat je doet als iets niet lukt. | Deel 1, tekst. |
| `Leerling.Welkom.Part.2.Title` | Wat doe je graag? | Deel 2, titel (h3). |
| `Leerling.Welkom.Part.2.Body` | Wat voor werk bij je past: iets maken, onderzoeken, bedenken, helpen, leiden of ordenen. | Deel 2, tekst. |
| `Leerling.Welkom.Part.3.Title` | Wat vind je belangrijk? | Deel 3, titel (h3). |
| `Leerling.Welkom.Part.3.Body` | Zelf kiezen, samen zijn, iets bereiken, rust en zekerheid, of iets goeds doen voor anderen. | Deel 3, tekst. |
| `Leerling.Welkom.Part.4.Title` | Waar voel je je thuis? | Deel 4, titel (h3). |
| `Leerling.Welkom.Part.4.Body` | Op wat voor plek je je fijn voelt: samen of alleen, vrij of met duidelijke regels, nieuw of bekend. | Deel 4, tekst. |
| `Leerling.Welkom.Extra.Puzzles` | Tussendoor 3 korte spelletjes | Pilletje 1. |
| `Leerling.Welkom.Extra.Island` | Halverwege een pauze-eiland | Pilletje 2. |
| `Leerling.Welkom.Extra.Duration` | {0} | Pilletje 3. {0} = PupilG78SessionCopy.DurationPhrase(versie) met een hoofdletter vooraan ("Ongeveer 45 tot 60 minuten" of "Ongeveer 30 minuten"). Geen vast getal in de tekst. |
| `Leerling.Welkom.Extra.Stop` | Stoppen en later verder mag | Pilletje 4. |
| `Leerling.Lobster.Name` | Lobsy | Naam boven in de tekstballon. |
| `Leerling.Lobster.Aria` | Lobsy, je maatje. Tik om te horen wat ik zeg. | aria-label van de kreeftknop. |
| `Leerling.Lobster.Hint` | Tik op mij | Korte tekst naast de kreeft in de balk onderaan (mobiel/tablet). |
| `Leerling.Lobster.Close` | Sluit wat Lobsy zegt | aria-label van het kruisje in de ballon. |
| `Leerling.Lobster.Next` | Volgende | Compacte knop in de ballon. |
| `Leerling.Lobster.Progress` | Tip {0} van {1} | Alleen voor schermlezers (visueel verborgen). |
| `Leerling.Welkom.Lobster.1.Named` | Hoi {0}! Ik ben Lobsy. Fijn dat je er bent. | Zin 1 met bijnaam. |
| `Leerling.Welkom.Lobster.1.Anon` | Hoi! Ik ben Lobsy. Fijn dat je er bent. | Zin 1 zonder bijnaam. |
| `Leerling.Welkom.Lobster.2` | Ik ga met je mee op je reis. Snap je iets niet? Vraag het aan je juf of meester. | Zin 2. |
| `Leerling.Welkom.Lobster.3` | Er zijn geen foute antwoorden. Kies wat bij jou past. | Zin 3. |
| `Leerling.Welkom.Lobster.4` | Klaar om te beginnen? Kies hieronder een wereld. Stoppen mag altijd. | Zin 4. |
| `Leerling.Welkom.Lobster.Saved` | Leuk je te ontmoeten, {0}! | Losse reactie direct na Opslaan. |
| `Leerling.Welkom.Lobster.Cleared` | Geen probleem. Je kunt ook zonder bijnaam verder. | Losse reactie direct na Wissen. |

## Bestaande sleutels die blijven (niet aanpassen)

| Sleutel | Tekst | Opmerking |
|---|---|---|
| `Leerling.Wereld.Title` | Kies jouw wereld | Wordt de kop (h2) van het wereld-blok. |
| `Leerling.Wereld.Lead` | Kies wat jij mooi vindt. Tik op een wereld. | Regel onder die kop. |
| `Leerling.Wereld.Heading` | Kies jouw wereld. | Alleen nog als `aria-label` van de wereldkaarten. |
| `Leerling.Wereld.ChooseGo` | Kies deze wereld | |
| `Leerling.Wereld.Zee.Title` / `.Desc` | Zee-expeditie / Varen langs riffen, grotten en een vuurtoren. Stoer en avontuurlijk. | |
| `Leerling.Wereld.Tuin.Title` / `.Desc` | Eilandtuin / Bloemen, koraal en warme baaien. Kleurrijk en zonnig. | |
| `Leerling.Wereld.Ster.Title` / `.Desc` | Sterrenkust / Een rustige kust in de nacht. Je route is een sterrenbeeld. | |
| `Leerling.Wereld.SameBold` | Zelfde vragen en spellen, alleen een andere wereld. | |
| `Leerling.Wereld.SameRest` | Wisselen kan later altijd, via Pauze. Je antwoorden blijven bewaard. | |
| `Leerling.Login.NoName` | Je naam hoeft niet. Lobsy kent alleen je code. | Loginpagina. Niet aanpassen. |

## Sleutels die verdwijnen van de welkomstpagina

- `Leerling.Wereld.Kicker` ("Voor je begint") en `Leerling.Wereld.Coach` ("Ik ga met je mee, in elke wereld."): niet meer gebruikt op dit scherm. Verwijder de sleutels alleen als `rg` laat zien dat niets anders ze gebruikt.
- `Leerling.Wereld.ReadAloud` blijft bestaan: andere pagina's gebruiken hem nog.

## Regels voor de bijnaam

- Lengte: 1 tot en met 20 tekens, na het weghalen van extra spaties aan het begin, einde en in het midden.
- Toegestaan: letters (ook met accent, bijvoorbeeld é, ë, ç), cijfers, spatie, koppelteken (-) en apostrof ('). Begint met een letter of cijfer.
- Alles anders (bijvoorbeeld @, <, >, /, emoji) geeft de foutmelding `Leerling.Welkom.Nick.Error.Chars`.
- De naam gaat alleen naar de kreeft en de kop via `textContent`.

## De 4 zinnen van de kreeft, in vaste volgorde

1. Hoi Sam! Ik ben Lobsy. Fijn dat je er bent.   (zonder bijnaam: Hoi! Ik ben Lobsy. Fijn dat je er bent.)
2. Ik ga met je mee op je reis. Snap je iets niet? Vraag het aan je juf of meester.
3. Er zijn geen foute antwoorden. Kies wat bij jou past.
4. Klaar om te beginnen? Kies hieronder een wereld. Stoppen mag altijd.

Complimenten: alleen over voortgang. Op dit scherm is er nog geen voortgang, dus er staat geen compliment in. De zinnen zeggen niets over wat het kind kan of is.
