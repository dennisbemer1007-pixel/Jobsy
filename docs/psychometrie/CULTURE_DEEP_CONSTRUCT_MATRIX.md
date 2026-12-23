# Werkcultuur diepteanalyse

**Catalogus:** `Jobsy.Core/Rules/DeepAnalysisCultureItems.cs` · **Runtime:** `DeepAnalysisCatalog`
**Vertalingen:** `Jobsy.Core/Data/DeepItems/{kind}-{lang}.json` (nl = embedded stems)

150 beschrijvingen van een werkplek: 6 cultuurdimensies × 25 (15 F, 10 R), steeds 5 items per werksituatie. Elk item gaat over de organisatie en nooit over de kandidaat; persoonlijkheid meten we alleen in de competentie-/persoonlijkheidstest. Betrouwbaarheid/normen: **nog te bepalen met pilotdata (n≈300)**.

**Eerste versie (id 1–150):** 6 cultuurdimensies × 15 + 5 persoonlijkheidsfacetten × 12, bewaard in `DeepAnalysisCultureItemsV1.cs` en `culture-v1-{lang}.json`. Wie daarop begon, rondt daarop af; afgeronde resultaten houden hun rapport en scores. De id's van de antwoorden bepalen de versie (`DeepAnalysisCatalog.UsesLegacyCultureBank`). Normgemiddelden tellen alleen de huidige versie.

**v3 free tier (25):** blijft v2-subset (`QuickScanFreeTierV3`); diep-scores zijn **andere itembank** maar zelfde domeinen/schalen → vergelijkbare interpretatie, geen stille herberekening Quick-Scan.

| Id | Domein | Keying | NL stem (referentie) |
|----|--------|--------|----------------------|
| 151 | Autonomy | F | Een baas die zegt wat er af moet en de aanpak aan jou overlaat. |
| 152 | Autonomy | R | Een stappenplan aan de muur dat iedereen precies volgt. |
| 153 | Autonomy | F | Een team waarin ieder zijn eigen manier van werken mag hebben. |
| 154 | Autonomy | R | Een baas die voordoet hoe elke taak moet. |
| 155 | Autonomy | F | Een functie met veel ruimte en weinig voorschriften. |
| 156 | Autonomy | F | Een werkdag die je helemaal zelf mag indelen. |
| 157 | Autonomy | R | Een rooster waarin per uur staat wat je doet. |
| 158 | Autonomy | F | Pauze nemen op het moment dat jij kiest. |
| 159 | Autonomy | R | Een planner die elke ochtend de taken uitdeelt. |
| 160 | Autonomy | F | Zelf bepalen of je thuis of op de zaak werkt. |
| 161 | Autonomy | F | Een bedrijf waar jij kleine problemen meteen mag oplossen. |
| 162 | Autonomy | R | Eerst toestemming nodig hebben voordat je iets anders doet dan normaal. |
| 163 | Autonomy | F | Een eigen potje geld voor kleine aankopen. |
| 164 | Autonomy | R | Een baas die elke beslissing zelf neemt. |
| 165 | Autonomy | F | Een klant direct een oplossing mogen geven, zonder te bellen met kantoor. |
| 166 | Autonomy | F | Een leidinggevende die alleen langskomt als jij daarom vraagt. |
| 167 | Autonomy | R | Een leidinggevende die een paar keer per dag je werk bekijkt. |
| 168 | Autonomy | F | Een zaak die draait op vertrouwen, zonder controlelijsten. |
| 169 | Autonomy | R | Een vaste controle aan het eind van elke dienst. |
| 170 | Autonomy | F | Een hele week werken zonder tussentijds verslag. |
| 171 | Autonomy | F | Een project dat van begin tot eind van jou is. |
| 172 | Autonomy | R | Een functie waarin precies staat wat wel en niet bij je taak hoort. |
| 173 | Autonomy | F | Je eigen doelen voor het jaar mogen opschrijven. |
| 174 | Autonomy | R | Een handboek met regels voor elke situatie. |
| 175 | Autonomy | F | Zelf kiezen met welk gereedschap of programma je werkt. |
| 176 | Informal | F | Een bedrijf waar iedereen 'je' en 'jij' zegt, ook tegen de directie. |
| 177 | Informal | R | Een werkplek waar je de leiding met 'u' aanspreekt. |
| 178 | Informal | F | Een baas met wie je ook over het weekend praat. |
| 179 | Informal | R | Gesprekken die alleen over het werk gaan. |
| 180 | Informal | F | Een ploeg waar veel grapjes worden gemaakt. |
| 181 | Informal | F | In je gewone kleren naar je werk kunnen. |
| 182 | Informal | R | Een zaak met strenge kledingregels. |
| 183 | Informal | F | Een kantine waar directie en personeel aan dezelfde tafel eten. |
| 184 | Informal | R | Een kantoor waar het er altijd netjes en zakelijk uitziet. |
| 185 | Informal | F | Een plek die je mag versieren met eigen foto's en planten. |
| 186 | Informal | F | Een dag ruilen met een kort appje. |
| 187 | Informal | R | Vrij vragen met een officieel formulier. |
| 188 | Informal | F | Een directeur bij wie je zo binnenloopt. |
| 189 | Informal | R | Een afspraak maken als je iemand van de leiding wilt spreken. |
| 190 | Informal | F | Dingen snel regelen bij het koffieapparaat. |
| 191 | Informal | F | Overleg aan de keukentafel in plaats van in een vergaderzaal. |
| 192 | Informal | R | Vergaderen met een vaste agenda en een verslag. |
| 193 | Informal | F | Hardop mogen zeggen dat iets een slecht plan is. |
| 194 | Informal | R | Afspraken die altijd op papier komen. |
| 195 | Informal | F | Nieuws horen van je collega's en niet via een officiële brief. |
| 196 | Informal | F | Een bedrijf dat verjaardagen viert met taart. |
| 197 | Informal | R | Een bedrijf waar werk en privé helemaal gescheiden blijven. |
| 198 | Informal | F | Elke vrijdag samen iets drinken na de dienst. |
| 199 | Informal | R | Een baan waar je collega's niets over je thuis vragen. |
| 200 | Informal | F | Een groepsapp vol foto's en grappen. |
| 201 | Collaboration | F | Een klus die je met een paar mensen tegelijk doet. |
| 202 | Collaboration | R | Een deel van het werk waar niemand anders aan komt. |
| 203 | Collaboration | F | Een ploeg die samen begint en samen naar huis gaat. |
| 204 | Collaboration | R | De meeste uren van de dag alleen werken. |
| 205 | Collaboration | F | Werk dat alleen lukt als iedereen meedoet. |
| 206 | Collaboration | F | Een ruimte waarin het hele team bij elkaar zit. |
| 207 | Collaboration | R | Een eigen kamer met de deur dicht. |
| 208 | Collaboration | F | Een grote tafel waaraan je met anderen werkt. |
| 209 | Collaboration | R | Een baan waarbij je niemand om je heen hebt. |
| 210 | Collaboration | F | Een werkvloer waar altijd iemand naast je staat. |
| 211 | Collaboration | F | Elke dag beginnen met een kort gesprek met de hele ploeg. |
| 212 | Collaboration | R | Een werkplek met zo weinig mogelijk overleg. |
| 213 | Collaboration | F | Een vaste maat met wie je alles bespreekt. |
| 214 | Collaboration | R | Een handleiding waarin je zelf het antwoord opzoekt. |
| 215 | Collaboration | F | Plannen die het team samen maakt. |
| 216 | Collaboration | F | Een bonus die de hele groep samen verdeelt. |
| 217 | Collaboration | R | Een bonus voor wat jij alleen hebt bereikt. |
| 218 | Collaboration | F | Doelen die voor het hele team gelden. |
| 219 | Collaboration | R | Een lijst waarop ieders eigen resultaat staat. |
| 220 | Collaboration | F | Een bedrijf waar afdelingen veel samen doen. |
| 221 | Collaboration | F | Een team waarin mensen elkaars werk kunnen overnemen. |
| 222 | Collaboration | R | Een taak die blijft liggen tot jij er weer bent. |
| 223 | Collaboration | F | Een vak leren door met een ander mee te lopen. |
| 224 | Collaboration | R | Leren met een cursus die je alleen achter een scherm volgt. |
| 225 | Collaboration | F | Een rooster dat jullie onderling verdelen. |
| 226 | Flexibility | F | Een baan waarin geen dag hetzelfde is. |
| 227 | Flexibility | R | Altijd op dezelfde tijd beginnen en stoppen. |
| 228 | Flexibility | F | Pas in de ochtend horen wat er die dag moet gebeuren. |
| 229 | Flexibility | R | Een vaste lijst met taken voor elke dag. |
| 230 | Flexibility | F | Een planning die tijdens de dag nog kan veranderen. |
| 231 | Flexibility | F | Wisselende diensten in plaats van vaste dagen. |
| 232 | Flexibility | R | Een rooster dat maanden vooruit bekend is. |
| 233 | Flexibility | F | De ene week veel uren werken en de andere week weinig. |
| 234 | Flexibility | R | Elke week dezelfde vrije dag hebben. |
| 235 | Flexibility | F | Een bericht krijgen of je vandaag extra wilt komen werken. |
| 236 | Flexibility | F | Een baan waarbij je steeds op andere plekken bent. |
| 237 | Flexibility | R | Elke dag naar hetzelfde adres rijden. |
| 238 | Flexibility | F | Een bedrijf met meer vestigingen waar je kunt invallen. |
| 239 | Flexibility | R | Een bureau of kluisje dat altijd van jou is. |
| 240 | Flexibility | F | De ene dag buiten werken en de andere dag binnen. |
| 241 | Flexibility | F | Een functie waarin je drie of vier rollen hebt. |
| 242 | Flexibility | R | Een functie met steeds dezelfde taken. |
| 243 | Flexibility | F | Bijspringen op een andere afdeling als het daar druk is. |
| 244 | Flexibility | R | Eén vak waarin je jarenlang hetzelfde werk doet. |
| 245 | Flexibility | F | Werk waar onverwachte klussen bij horen. |
| 246 | Flexibility | F | Een bedrijf dat het plan omgooit als een klant iets anders wil. |
| 247 | Flexibility | R | Een bedrijf dat het plan altijd volgt, ook bij spoed. |
| 248 | Flexibility | F | Halverwege de dag met iets heel anders beginnen. |
| 249 | Flexibility | R | Een week die precies gaat zoals hij gepland was. |
| 250 | Flexibility | F | Een zaak waar het in de zomer heel anders is dan in de winter. |
| 251 | Innovation | F | Een bedrijf dat ideeën van het personeel meteen test. |
| 252 | Innovation | R | Een bedrijf dat alleen verandert als het echt moet. |
| 253 | Innovation | F | Een middag per maand om samen nieuwe plannen te bedenken. |
| 254 | Innovation | R | Een baas die zegt: zo doen we het hier altijd. |
| 255 | Innovation | F | Een prijs voor het beste idee van het jaar. |
| 256 | Innovation | F | Een bedrijf dat als eerste met nieuwe techniek werkt. |
| 257 | Innovation | R | Machines en programma's die al jaren hetzelfde zijn. |
| 258 | Innovation | F | Werken met robots, apps of slimme machines. |
| 259 | Innovation | R | Een bedrijf dat wacht tot anderen iets nieuws hebben getest. |
| 260 | Innovation | F | Een plek waar je proefversies van programma's krijgt. |
| 261 | Innovation | F | Een bedrijf dat vaak met nieuwe producten komt. |
| 262 | Innovation | R | Een zaak die al vijftig jaar hetzelfde maakt. |
| 263 | Innovation | F | Een jong bedrijf dat nog van alles uitzoekt. |
| 264 | Innovation | R | Een bekend bedrijf met een lange geschiedenis. |
| 265 | Innovation | F | Een merk dat dingen anders doet dan de rest. |
| 266 | Innovation | F | Een team dat elke paar maanden kijkt wat er beter kan. |
| 267 | Innovation | R | Vaste methodes die iedereen uit zijn hoofd kent. |
| 268 | Innovation | F | Een werkplek waar een proef ook mag mislukken. |
| 269 | Innovation | R | Een vak dat je leert zoals het altijd is gedaan. |
| 270 | Innovation | F | Op bezoek gaan bij andere bedrijven om iets nieuws te zien. |
| 271 | Innovation | F | Een functie die elk jaar een beetje verandert. |
| 272 | Innovation | R | Een beroep dat over tien jaar nog precies zo bestaat. |
| 273 | Innovation | F | Een bedrijf dat proeven doet met andere werktijden. |
| 274 | Innovation | R | Een bedrijf waar oude gewoontes worden bewaard. |
| 275 | Innovation | F | Elk jaar les krijgen in een nieuwe techniek. |
| 276 | PeopleFirst | F | Een baas die vraagt hoe het thuis gaat. |
| 277 | PeopleFirst | R | Een baas die vooral naar de cijfers kijkt. |
| 278 | PeopleFirst | F | Een baas die weet wat je naast je werk doet. |
| 279 | PeopleFirst | R | Een baas die kort zegt hoeveel er vandaag af moet. |
| 280 | PeopleFirst | F | Twee keer per jaar een gesprek dat alleen over jou gaat. |
| 281 | PeopleFirst | F | Een bedrijf dat een goede sfeer net zo belangrijk vindt als omzet. |
| 282 | PeopleFirst | R | Een scherm aan de muur met de verkoop van vandaag. |
| 283 | PeopleFirst | F | Een beoordeling waarin meetelt hoe je met anderen omgaat. |
| 284 | PeopleFirst | R | Een bedrijf waar je hogerop komt door de beste cijfers. |
| 285 | PeopleFirst | F | Een feestje als iemand iets moeilijks heeft geleerd. |
| 286 | PeopleFirst | F | Een bedrijf dat je vrij geeft als er thuis iets is. |
| 287 | PeopleFirst | R | Een bedrijf waar het werk altijd voorgaat. |
| 288 | PeopleFirst | F | Een rooster dat rekening houdt met je gezin. |
| 289 | PeopleFirst | R | Een contract waarin staat hoeveel je per maand moet halen. |
| 290 | PeopleFirst | F | Iemand op het werk bij wie je terechtkunt met zorgen. |
| 291 | PeopleFirst | F | De tijd mogen nemen voor een klant die wil praten. |
| 292 | PeopleFirst | R | Zo veel mogelijk klanten per uur helpen. |
| 293 | PeopleFirst | F | Werk dat om mensen draait en niet om aantallen. |
| 294 | PeopleFirst | R | Een teller die laat zien hoeveel je al hebt gedaan. |
| 295 | PeopleFirst | F | Een winkel waar een goed gesprek meer telt dan een snelle verkoop. |
| 296 | PeopleFirst | F | Een bedrijf dat mensen de tijd geeft om het werk te leren. |
| 297 | PeopleFirst | R | Een bedrijf dat snel afscheid neemt van wie te weinig haalt. |
| 298 | PeopleFirst | F | Een zaak waar ook mensen met een beperking meewerken. |
| 299 | PeopleFirst | R | Een bedrijf waar je meer verdient als je meer verkoopt. |
| 300 | PeopleFirst | F | Een baas die het voor zijn mensen opneemt. |

**Legenda:** F = forward; R = reverse (`6 −` ruwe score).
