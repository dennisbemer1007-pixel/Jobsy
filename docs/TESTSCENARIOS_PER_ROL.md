# Testscenario’s per rol (UAT-catalogus)

Aantal rijen: **823**. Handmatige testdekking van **elke rol**, **elke primaire knop/link/nav-item**, plus **unhappy paths** (validatie, 401/403, lege staten, tokens tekort, AVG, IDOR, timeouts). Kolommen: **Rol** · **Testscenario** · **Verwacht resultaat**.

Bronnen: `ROLES_AND_VIEWS.md`, `REQUIREMENTS.md`, `SECURITY.md`, Blazor-pagina’s onder `Jobsy.Web/Components`, `RoleNavCatalog`, functionele specs in `docs/`.

§2 (cross-cutting chrome) moet **per ingelogde rol** herhaald worden; die herhaling zit niet extra in het rij-aantal.

## Inhoud

- [1. Gast (niet ingelogd)](#1-gast-niet-ingelogd) — 148 scenario’s
- [2. Alle ingelogde rollen (cross-cutting chrome)](#2-alle-ingelogde-rollen-cross-cutting-chrome) — 33 scenario’s
- [3. Kandidaat](#3-kandidaat) — 126 scenario’s
- [4. Filiaalmanager (BranchManager)](#4-filiaalmanager-branchmanager) — 101 scenario’s
- [5. Regiomanager (RegionalManager)](#5-regiomanager-regionalmanager) — 22 scenario’s
- [6. Bedrijfsmanager (EnterpriseManager)](#6-bedrijfsmanager-enterprisemanager) — 55 scenario’s
- [7. Intermediair](#7-intermediair) — 31 scenario’s
- [8. Salesmanager](#8-salesmanager) — 37 scenario’s
- [9. Ambassadeur](#9-ambassadeur) — 19 scenario’s
- [10. Admin](#10-admin) — 100 scenario’s
- [11. Kruisrol-autorisatie (unhappy, elke verboden URL)](#11-kruisrol-autorisatie-unhappy-elke-verboden-url) — 18 scenario’s
- [12. Gedeelde dialogen, betalingen, matching & AVG-randen](#12-gedeelde-dialogen-betalingen-matching-avg-randen) — 116 scenario’s

## Hoe te gebruiken

1. Start API + Web (zie `README.md`). Demo-wachtwoord overal: `Jobsy123!`.
2. Voer **§2 cross-cutting** uit voor **elke** ingelogde rol.
3. Voer daarna de rol-specifieke tabel volledig uit (happy én unhappy).
4. Rond af met **§11 kruisrol-autorisatie** en resterende randen in **§12**.
5. Markeer een rij af als de UI **en** de API het verwachte resultaat tonen (geen PII-lek in HTML, network of toasts).

| E-mail | Rol |
|--------|-----|
| `kandidaat@jobsy.local` | Kandidaat |
| `kandidaat.denhaag@jobsy.local` | Kandidaat (andere reistijd) |
| `kandidaat.ver@jobsy.local` | Kandidaat (lage match / vangnet) |
| `ondernemer@jobsy.local` | Filiaalmanager |
| `regio@jobsy.local` | Regiomanager |
| `enterprise@jobsy.local` | Bedrijfsmanager |
| `intermediair@jobsy.local` | Intermediair |
| `sales@jobsy.local` | Salesmanager |
| `ambassadeur@jobsy.local` | Ambassadeur |
| `admin@jobsy.local` | Admin |

Frontend default: `http://localhost:5201`. Entry: `/` = banenkaart, `/home` = role dashboard.

### Automatische scripts (shortcut `999`)

Elke grid-rij is een uitvoerbaar testscript `UAT-0001` … in `Jobsy.Tests/Uat/` (`dotnet test --filter Suite=Uat999`). Dat dekt routes/authz, bottom-nav, how-to-links, chrome en per-rol API happy/unhappy paths. Stuur **`999`** om de suite te draaien en failures te laten fixen (geen merge naar `main`).

### Bekende gaps in product (geen testdefect als 404)

- `/admin/launch` (lancerings-KPI) staat in de specs maar heeft **geen** Razor-pagina.
- `/admin/vacatures` en `/admin/content/emails` zijn placeholders.

---

## 1. Gast (niet ingelogd)

Start in een private window. Cookie-banner nog niet beantwoord. Geen bottom-navigatie.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Gast | Open `/`. | Banenkaart (lijst + kaart) laadt zonder login. Geen bottom-nav. Header toont logo, taalkeuze en **Inloggen**. |
| Gast | Klik logo **Lobsy**. | Blijft op of navigeert naar `/`. |
| Gast | Klik footer **Privacy**. | Pagina `/privacy` met privacyverklaring; link naar **Mijn gegevens** en mailto privacy. |
| Gast | Klik op `/privacy` de link **Mijn gegevens** (`/privacy/data`). | Redirect naar login (Authorize). Na login zou export beschikbaar zijn. |
| Gast | Klik footer **Algemene voorwaarden**. | `/algemene-voorwaarden` toont voorwaarden. |
| Gast | Klik footer **Gebruiksvoorwaarden**. | `/gebruiksvoorwaarden` toont gebruiksvoorwaarden. |
| Gast | Klik footer **Wie zijn wij**. | `/wie-zijn-wij` toont About-CMS-content (of leeg/placeholder als niet gevuld). |
| Gast | Klik footer **Onze methodiek**. | `/methodiek` toont "Hoe werkt Lobsy? Onze methodiek in het kort": vier bouwstenen, wat Lobsy wel en niet is, en een contactlink. |
| Gast | Klik footer **Westland**. | Teaser `/westland` in teaser-layout (livedatum 18 nov, tarieven, CTA’s). |
| Gast | Open `/lancering`. | Zelfde teaser als `/westland`. |
| Gast | Cookie-banner: **Alleen noodzakelijk**. | Banner verdwijnt. Geen analytics-POST. Keuze onthouden (localStorage + cookie). |
| Gast | Cookie-banner: **Accepteer cookies**. | Banner verdwijnt. Analytics mag fire’n (`X-Jobsy-Cookie-Consent`). |
| Gast | Cookie-banner: klik Privacy-link in de banner. | `/privacy` opent; banner mag zichtbaar blijven tot een keuze. |
| Gast | Herlaad na cookie-keuze. | Banner blijft weg. |
| Gast | Taalkeuze: **Nederlands**. | UI blijft/wordt NL. |
| Gast | Taalkeuze: **English**. | UI-labels schakelen naar Engels; kaart blijft werken. |
| Gast | Taalkeuze: **Polski**, **Română**. | UI schakelt; geen crash. |
| Gast | Taalkeuze: **العربية**. | UI RTL; layout blijft bruikbaar (filters, kaart, login). |
| Gast | Klik **Inloggen** in de header. | `/login` als modal; achtergrond banenkaart. |
| Gast | Login-modal: klik backdrop of **×**. | Terug naar banenkaart `/` (niet naar een protected returnUrl). |
| Gast | Login-modal: **Terug naar de kaart**. | Zelfde: `/`. |
| Gast | Login: **Registreer via KVK**. | `/register` wizard stap KVK. |
| Gast | Login: leeg e-mail/wachtwoord submit. | HTML5 required blokkeert of serverfout; geen sessie. |
| Gast | Login: ongeldig wachtwoord (`niet@bestaat.nl` / `fout`). | Foutmelding (geen stacktrace/PII); blijft op login. |
| Gast | Login: Microsoft-knop terwijl Entra niet geconfigureerd is. | Knop disabled + tooltip ‘niet geconfigureerd’. |
| Gast | Login: Google-knop terwijl Google niet geconfigureerd is. | Knop disabled + tooltip. |
| Gast | Login: Microsoft/Google wél geconfigureerd, daarna IdP-annulering. | Terug op login met foutcode; geen half-sessie. |
| Gast | Login: Google-account met `email_verified=false`. | Weigering; geen accountkoppeling. |
| Gast | Open `/login?error=session-expired`. | Melding dat de sessie is verlopen; kan opnieuw inloggen. |
| Gast | Open `/login?returnUrl=https://evil.example`. | returnUrl wordt genegeerd/gesaneerd; geen open redirect. |
| Gast | Open `/login?returnUrl=/admin/users`. | Na geslaagde kandidaat-login géén toegang tot admin (Access Denied of home); local returnUrl alleen als toegestaan. |
| Gast | Open `/access-denied`. | Tekst over geen toegang; links **Naar home** en **Inloggen**. |
| Gast | Access-denied: **Naar home** zonder login. | Challenge naar login of `/` volgens FallbackPolicy. |
| Gast | Open `/Error`. | Generieke foutpagina, eventueel request-referentie, **geen** stacktrace; link **Naar de banenkaart**. |
| Gast | Foutpagina: klik **Naar de banenkaart**. | `/`. |
| Gast | Banenkaart: vul adres + kies suggestie. | Origin gezet; resultaten op reistijd; suggesties sluiten. |
| Gast | Banenkaart: adres wissen (**Clear**). | Origin weg; empty-state zonder reistijd of fallback-weergave. |
| Gast | Banenkaart: **Gebruik mijn locatie** + toestemming. | GPS-origin; lijst herberekend. |
| Gast | Banenkaart: locatie **weigeren**. | Foutmelding locatie; geen crash; handmatig adres blijft mogelijk. |
| Gast | Banenkaart: locatie unavailable (timeout). | Foutmelding; filters blijven staan. |
| Gast | Banenkaart: open **Filters**. | Filter sheet/bar met keyword, type, categorie, leeftijd, loon, reistijd, uren, vervoer, radius. |
| Gast | Filters: **Annuleren** zonder toepassen. | Sheet dicht; oude filters blijven. |
| Gast | Filters: **Toepassen/Zoeken** met combinatie (Fiets, 30 min, categorie Regulier). | Lijst + kaart gefilterd; chip-count klopt. |
| Gast | Filters: **Filters wissen** / chip wissen. | Die filter weg; resultaten herladen. |
| Gast | Filters: alle chips **wissen**. | Terug naar default; badge 0. |
| Gast | Filters: leeftijd selecteren. | Lonencolom mag zichtbaar worden (wages hidden zonder leeftijd). |
| Gast | Filters: zonder leeftijd lonen bekijken op kaart/lijst. | Geen loonbedragen (privacy). |
| Gast | Filters: categorie **65+** / geschikt 65+. | Alleen passende vacatures; geen interne categoryFields-leak in UI. |
| Gast | Filters: categorie **Uitzendbureau**. | Uitzend-vacatures; label ‘Aangeboden door …’ waar van toepassing. |
| Gast | Filters: min-loon > max-loon. | Validatie of lege set; geen 500. |
| Gast | Filters: radius 1 km vs 50 km. | Set groeit/krimpt logisch rond origin. |
| Gast | Vervoer wisselen: Fiets / Auto / OV / Lopen. | Reistijden en volgorde veranderen; loading-state. |
| Gast | Sorteren: afstand / type / recent / A–Z / Z–A. | Lijst herschikt; kaart selectie blijft bruikbaar. |
| Gast | Mobiel: toggle **Lijst** / **Kaart**. | Weergave wisselt; selectie behouden. |
| Gast | Klik **Toon meer** (paginatie kaarten). | Extra vacatures; geen duplicaten-crash. |
| Gast | Klik jobcard / **Bekijk**. | `/vacancies/{id}` detail. |
| Gast | Klik kaartmarker. | Detail/selectie van die vacature. |
| Gast | Klik featured tile in highlight-carousel. | Die vacature geselecteerd/geopend. |
| Gast | Open/sluit kaartlegenda. | Legenda toont categoriekleuren; sluit weer. |
| Gast | Deep-link `/?company={id}` of `?companies=`. | Focus op vacatures van dat bedrijf; overige filters werken nog. |
| Gast | Deep-link onbekend company-id. | Lege of fallback-lijst; geen 500. |
| Gast | API/kaart load failure (netwerk uit). | Melding load failed; retry mogelijk via herladen/zoeken. |
| Gast | Lege resultaten (onmogelijke filters). | Empty-state copy (met/zonder origin). |
| Gast | Banenkaart: **Bewaar** (zoekopdracht). | Niet zichtbaar voor gasten (alleen na inloggen). |
| Gast | Toggle **Mijn vacatures** (gast). | Niet zichtbaar of zonder effect (alleen werkgeverrollen). |
| Gast | Vacaturedetail: **Terug naar kaart**. | `/`. |
| Gast | Vacaturedetail: **Like**. | Redirect login met returnUrl naar deze vacature. |
| Gast | Vacaturedetail: **Delen**. | ShareModal: WhatsApp, E-mail, Facebook, LinkedIn, X, Telegram, Signal, Kopieer link. |
| Gast | ShareModal: elk kanaal aanklikken. | Deeplink/share-URL opent of kopieert; modal blijft bruikbaar. |
| Gast | ShareModal: **Kopieer link** (clipboard geblokkeerd). | Foutmelding of fallback; geen crash. |
| Gast | ShareModal sluiten. | Terug op detail. |
| Gast | Vacaturedetail: bedrijfsnaam-link. | Publieke pagina `/{kvk}/{vestiging}` indien aanwezig. |
| Gast | Vacaturedetail: vervoer wijzigen. | Reistijd herberekend of melding ‘locatie nodig’. |
| Gast | Vacaturedetail: **Route** zonder locatietoestemming. | Fout of prompt; geen crash. |
| Gast | Vacaturedetail: **Route** mét locatie. | Externe maps-directions. |
| Gast | Vacaturedetail: **Street View**. | Externe Street View of foutmelding. |
| Gast | Vacaturedetail: **Video kijken** indien URL. | Externe video; ontbreekt: knop niet getoond. |
| Gast | Vacaturedetail: geboortedatum opslaan voor loon. | Login-als-kandidaat vereist. |
| Gast | Vacaturedetail: **Solliciteren**. | CTA **Inloggen om te solliciteren** → `/login?returnUrl=…`. |
| Gast | Vacaturedetail: mock-interview CTA. | Niet beschikbaar of login-gate (alleen kandidaat). |
| Gast | Vacaturedetail: onbekende GUID. | Niet-gevonden/fout; geen PII; geen 500-HTML met exception. |
| Gast | Open `/{8-cijferig kvk}`. | Publiek bedrijfsprofiel: vestigingen + vacatures, List/Map, terug naar kaart. |
| Gast | Open `/{kvk}/{vestigingsnummer}`. | Publieke vestigingspagina / flyer-pad. |
| Gast | Open onbekend kvk-pad. | Not-found empty-state of 404, geen 500. |
| Gast | Bedrijfspagina: List/Map toggle + jobcard. | Werkt analoog aan kaart; detail opent. |
| Gast | Bedrijfspagina: klik andere vestiging. | Navigeert naar die vestigings-URL. |
| Gast | Open `/vestiging/{companyId}` (QR). | Redirect naar publieke vestigings-URL of `/?company=`. |
| Gast | Open `/vestiging/{onbekende-guid}`. | Fout/redirect zonder 500. |
| Gast | Open `/partner`. | Partnerlandingspagina: tarieven, **Registreren**, flyer-download, WhatsApp, mail. |
| Gast | Partner: **Registreren**. | `/register` zonder of met lege ref. |
| Gast | Partner: **Download flyer**. | PDF-download; bij fout een melding. |
| Gast | Partner: WhatsApp- en mail-CTA. | WhatsApp/mail-deeplink met pitch. |
| Gast | Open `/partner/SM-XXXXXX` (geldige salescode). | Zelfde lander met ingebedde trackingcode; register `?ref=SM-…`. |
| Gast | Open `/partner/AM-XXXXXX` of ongeldige code. | Tracking genegeerd; generieke partnerpagina (AM hoort bij `/werven`). |
| Gast | Open `/werven/{ongeldige-code}`. | Flash + redirect `/login` **zonder** ambassadeur-cookie. |
| Gast | Open `/werven/{geldige-AM-code}`. | Referral-cookie gezet; redirect `/login?ref=…`. |
| Gast | Open `/ambassadeur/ref/{code}`. | Zelfde gedrag als `/werven/{code}`. |
| Gast | Teaser `/westland`: **Registreren**. | `/register`. |
| Gast | Teaser: **Inloggen** in teaser-header. | `/login`. |
| Gast | Teaser: **Naar de banenkaart**. | `/`. |
| Gast | Teaser: **Meer over Lobsy**. | `/wie-zijn-wij`. |
| Gast | Teaser: WhatsApp Dennis. | WhatsApp-deeplink. |
| Gast | Teaser: klik UTM/QR-variant (`?utm_source=…`). | Pagina laadt; teaser-engagement event (geen IP in logs). |
| Gast | Feedback-knop: openen. | Screenshot-capture (of skip) + dialog type Bug/Error/Feature. |
| Gast | Feedback: leeg versturen. | Validatie of disabled submit. |
| Gast | Feedback: type Bug + tekst + **Versturen**. | Bedankt-melding; geen e-mail in het record; URL zonder query. |
| Gast | Feedback: Annuleren/sluiten. | Dialog dicht; geen record. |
| Gast | Feedback: screenshot-capture faalt. | Tekst kan nog steeds verstuurd; foutmelding capture. |
| Gast | Lobsy-assistent rechterrand-tab openen. | Niet zichtbaar voor gasten; ingelogde rollen (niet Ambassadeur) zien een tab zoals Feedback. |
| Gast | Assistent: vraag versturen. | Antwoord of typing; follow-up links navigeren. |
| Gast | Assistent: disclaimer-link. | `/gebruiksvoorwaarden`. |
| Gast | Assistent: API-fout. | Fout in paneel; rechterrand-tab blijft bruikbaar. |
| Gast | Assistent sluiten. | Rechterrand-tab terug. |
| Gast | Direct URL `/home`. | Login-challenge (FallbackPolicy). |
| Gast | Direct `/candidate/profile`, `/employer/vacancies`, `/admin/instellingen`, `/salesmanager`, `/ambassadeur`. | Login-challenge; geen data-leak in HTML. |
| Gast | Direct `/candidate/applications`. | Login-challenge. |
| Gast | Direct `/candidate/shared`. | Login-challenge. |
| Gast | Open `/candidate/liked` als gast. | Gate: doorgaan via Google / Apple(→login) / e-mail-login met returnUrl; géén liked-data. |
| Gast | Liked-gate: kies e-mail/login. | `/login` met returnUrl `/candidate/liked`. |
| Gast | Open `/banen`. | 301 naar `/banenkaart` (query behouden). |
| Gast | Open `/register` stap 1: lege KVK zoeken. | Validatie required. |
| Gast | Register: ongeldig KVK-nummer. | Fout of lege vestigingen; geen crash. |
| Gast | Register: stub KVK `12345678` (werkgever) **Zoek vestigingen**. | Lijst vestigingen; bezette tonen ‘in gebruik’ zonder eigenaar-PII. |
| Gast | Register: vestiging die al in gebruik is. | Geen Toevoegen; **claim**-pad aangeboden. |
| Gast | Register: claim-pad starten. | Contact/claim-flow i.p.v. nieuwe org; takeover later bij eigenaar. |
| Gast | Register: vrije vestiging kiezen. | Stap Scope. |
| Gast | Register: scope **Organisatie** vs **Alleen deze vestiging**. | Volgende stap Contact; rol/scope server-side (geen Intermediair claimen met de hand). |
| Gast | Register: stub KVK `55667788` (SBI 78). | Na verificatie Intermediair; niet tijdens KVK-storing. |
| Gast | Register: KVK-storing (unavailable). | Handmatig vestiging + **Doorgaan (KVK in afwachting)**; geen Intermediair-rol; publiceren/tokens later geblokkeerd tot Verified. |
| Gast | Register KVK-pending: **Terug**. | Terug naar KVK-stap. |
| Gast | Register contact: wachtwoord te kort / mismatch. | Validatiefout; niet verzonden. |
| Gast | Register contact: voorwaarden/privacy niet aangevinkt. | Submit disabled of fout. |
| Gast | Register: sales/ambassadeur-code in veld (SM-/AM-). | Code meegestuurd; ongeldige code genegeerd of fout. |
| Gast | Register: geldige submit. | Activatie/OTP-stap; e-mailcode. |
| Gast | Register: verkeerde activatiecode. | Code geweigerd; na max pogingen geblokkeerd/rate-limit. |
| Gast | Register: **Code opnieuw versturen**. | Nieuwe code; oude ongeldig of beide binnen window. |
| Gast | Register: verlopen code. | Fout verlopen; opnieuw aanvragen. |
| Gast | Open `/register/activate` (met of zonder token). | 301 naar `/register`. |
| Gast | Activate met geldige token. | Succes + naar login; wachtwoord niet in UI buiten Development. |
| Gast | Activate takeover-wachtend. | Melding wacht op eigenaar; naar login. |
| Gast | Activate ongeldige/gebruikte token. | Fout; geen accountactivatie. |
| Gast | Notificatiebel. | Niet zichtbaar. |
| Gast | TokenWalletChip. | Niet zichtbaar. |
| Gast | Uitloggen-knop. | Niet zichtbaar; wel Inloggen. |
| Gast | Consent-reaccept dialog. | Niet getoond. |
| Gast | PageHelp `?` op banenkaart indien aanwezig. | Help-panel Doel/Werking of verborgen als geen doc. |
| Gast | Open `/swagger` op Web-host. | Niet de API-swagger; of 404. API-swagger buiten Development uit tenzij flag. |
| Gast | Open `/tokens/checkout-stub` of payout-stubs. | Login of 403; geen anonieme betaling. |


---

## 2. Alle ingelogde rollen (cross-cutting chrome)

Voer deze set **eenmaal per rol** uit (Kandidaat, Filiaalmanager, Regiomanager, Bedrijfsmanager, Intermediair, Salesmanager, Ambassadeur, Admin). Demo-wachtwoord: `Jobsy123!`.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Alle ingelogde rollen | Na login vanaf `/` of `/banen`. | Redirect naar `/home` (role dashboard). `/banenkaart` blijft de kaart. Andere local returnUrls blijven behouden. |
| Alle ingelogde rollen | Klik header **Uitloggen**. | POST logout + antiforgery; landt op `/`; sessie weg. |
| Alle ingelogde rollen | Uitloggen en daarna Back-button naar `/home`. | Opnieuw login-challenge; geen cached dashboard-PII. |
| Alle ingelogde rollen | Klik elke footer-link (Privacy, Voorwaarden, Gebruik, Wie zijn wij, Westland). | Pagina’s laden; sessie blijft; terug-nav werkt. |
| Alle ingelogde rollen | Wissel taal nl/en/pl/ro/ar. | Labels vertalen; RTL voor ar; formulieren blijven intact. |
| Alle ingelogde rollen | Klik PageHelp `?` op een pagina mét helpdoc. | Panel Doel / Werking / Waarvoor. |
| Alle ingelogde rollen | Klik PageHelp op een pagina zonder doc. | Knop verborgen of leeg; geen crash. |
| Alle ingelogde rollen | Open **Notificaties**-bel. | Paneel; empty-state ‘Nog geen berichten’ of lijst; badge klopt. |
| Alle ingelogde rollen | Notificatie: **Alles gelezen**. | Badge 0; items read. |
| Alle ingelogde rollen | Klik een notificatie-item / action-link. | Mark read + navigatie naar DeepLink/ActionUrl. |
| Alle ingelogde rollen | Notificaties: paneel sluiten en heropenen na ~45s poll. | Nieuwe items verschijnen zonder volledige reload. |
| Alle ingelogde rollen | Feedback Bug/Error/Feature versturen vanaf role-home. | Thanks; admin ziet rolweergavenaam, geen e-mail, URL zonder query. |
| Alle ingelogde rollen | Feedback Annuleren. | Geen ticket. |
| Alle ingelogde rollen | Lobsy-assistent: vraag over de eigen rol. | Antwoord + eventuele deep links naar eigen schermen. |
| Alle ingelogde rollen | Assistent: follow-up link klikken. | Navigeert intern; chat mag open blijven of sluiten. |
| Alle ingelogde rollen | Cookie-banner als keuze al gemaakt. | Niet opnieuw; analytics alleen bij accept. |
| Alle ingelogde rollen | Idle > geconfigureerde timeout (default 30 min, clamp 5–480). | Redirect `/login?error=session-expired`. |
| Alle ingelogde rollen | Tampered `Jobsy.LastActivity` cookie. | Sessie verlopen; opnieuw inloggen. |
| Alle ingelogde rollen | Open `/privacy/data`. | AVG-pagina: **Exporteer JSON** en **Account afmelden**. |
| Alle ingelogde rollen | Klik **Exporteer JSON**. | JSON met eigen data (sollicitaties/engagement/registraties/payouts waar van toepassing); geen andermans PII; geen screenshot-bytes van feedback. |
| Alle ingelogde rollen | Export terwijl API faalt. | Foutmelding; geen lege ‘succes’. |
| Alle ingelogde rollen | **Account afmelden**: sluiten zonder code. | Geen anonymisatie. |
| Alle ingelogde rollen | Afmelden: reden + **Stuur code**. | E-mailcode; UI naar 6-cijferig veld. |
| Alle ingelogde rollen | Afmelden: verkeerde code (tot 5×) / 6e poging. |  geweigerd; daarna geblokkeerd + rate-limit `otp-verify`. |
| Alle ingelogde rollen | Afmelden: **Opnieuw versturen** / **Terug**. | Nieuwe code of terug naar reden; geen logout tot bevestigd. |
| Alle ingelogde rollen | Afmelden: geldige code bevestigen. | Account geblokkeerd + geanonimiseerd (IBAN/snapshots/CV-bytes); logout; logs tonen reden-code zonder free-text ReasonOther. |
| Alle ingelogde rollen | Na afmelden opnieuw inloggen. | Geweigerd / inactief account. |
| Alle ingelogde rollen | Open `/Error` ingelogd. | Generieke fout + referentie; **Naar de banenkaart**. |
| Alle ingelogde rollen | Open `/access-denied`. | Uitleg + links home/login. |
| Alle ingelogde rollen | Access-denied: **Naar home**. | `/home` van eigen rol. |
| Alle ingelogde rollen | CSRF: logout zonder antiforgery nabootsen. | Request geweigerd; sessie blijft tot echte logout. |
| Alle ingelogde rollen | Open API zonder cookie (`api/…` gevoelige routes). | 401; geen PII. |
| Alle ingelogde rollen | Klik logo in header. | `/` banenkaart; als werkgever eventueel ‘mijn vacatures’-optie. |


---

## 3. Kandidaat

Account: `kandidaat@jobsy.local` / `Jobsy123!`. Bottom-nav: Zoeken · Bewaard · Sollicitaties · Carrière · Profiel. Hoe werkt Lobsy staat in het account-menu (userknop). Geen TokenWalletChip. Extra accounts: `kandidaat.denhaag@jobsy.local`, `kandidaat.ver@jobsy.local` (reistijd/vangnet).

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Kandidaat | Login met demo-account. | `/home` kandidaat-dashboard **Mijn Lobsy Kompas** (tabbladen **Mijn DNA** / **Profiel** / **Tests** / **Functiefit**) plus KPI’s sollicitaties/likes/shares/reacties. |
| Kandidaat | Home: Kompas-tabbladen Mijn DNA / Profiel / Tests / Functiefit. | Vier tabs; DNA=Jouw verhaal + Samenvatting van je tests (leeg→**Naar de tests**); Profiel=sectienav Persoonlijk/Voorkeuren/Beschikbaarheid/CV; Tests=tegeloverzicht + detail `/profiel/tests/{key}`; Fit=4 stappen Functiefit checker. |
| Kandidaat | Mijn DNA: leeg tot eerste test afgerond. | **Jouw verhaal** empty + knop **Naar de tests**; testkaarten **Nog niet gedaan** + **Start test**. |
| Kandidaat | Mijn DNA: deels afgerond toont bekende uitkomsten + incompleet. | Afgeronde tests als samenvattingskaarten; open tests **Nog niet gedaan**; geen aparte incompleet-badge. |
| Kandidaat | Home: Kompas toont Quick-Scan 25 vs diepte-analyse 150 + PDF als klaar. | Status zichtbaar; PDF-knop alleen na afgeronde diepte-analyse; geen extra nav-tab. |
| Kandidaat | Home: **Mijn Beroepen-kompas** toont Super-match / Sterke keus / Handige verbreding. | Groepen >95% / >85% / >75%; sectie **Wat betekent dit voor jou?**; geen RIASEC/OCEAN in kandidaattekst. |
| Kandidaat | Download loopbaan-PDF na uitgebreide beroepentest (150). | Gekleurd Lobsy-logo; Super-match/Sterke keus/Handige verbreding; **Wat betekent dit voor jou?**; geen RIASEC/OCEAN. |
| Kandidaat | Banenkaart na uitgebreide beroepentest. | Match-% weegt **Mijn Beroepen-kompas** zwaarder; Super-match vacatures stijgen; filter scherper. |
| Kandidaat | Uitgebreide beroepentest (150) levert algemene beroepen via OpenAI. | Beroepen uit de Nederlandse arbeidsmarkt (niet beperkt tot Lobsy-vacatures); Jip-en-Janneke; Super-match/Sterke keus/Handige verbreding; opgeslagen in **Mijn Beroepen-kompas**; zonder key lokale catalogus. |
| Kandidaat | Banenkaart koppelt algemene beroepstags aan actuele vacatures. | Algemeen beroep (bijv. verpleegkundige) matcht vacatures in Den Haag/Westland via zoeksleutels. |
| Kandidaat | Home: harde criteria reistijd/vervoer (incl. e-bike)/rijbewijs/beschikbaarheid (per direct/parttime/seizoen) opslaan. | Voorkeuren opgeslagen; banenkaart herberekent match-%. |
| Kandidaat | Bottom-nav **Zoeken**. | `/` banenkaart. |
| Kandidaat | Bottom-nav **Bewaard**. | `/candidate/liked`. |
| Kandidaat | Vacatures: open een vacature en terug naar Vacatures. | Onlangs bekeken toont die vacature (localStorage, alleen IDs). |
| Kandidaat | Bottom-nav **Sollicitaties**. | `/candidate/applications`. |
| Kandidaat | Bottom-nav **Carrière**. | `/carriere`. |
| Kandidaat | Bottom-nav **Profiel**. | `/candidate/profile` (active ook op `/profiel` en `/home`; `/profiel` redirect). |
| Kandidaat | Account-menu (userknop) **Hoe werkt Lobsy**. | `/candidate/hoe-werkt-lobsy`. |
| Kandidaat | TokenWalletChip. | Niet zichtbaar. |
| Kandidaat | Home: KPI’s sollicitaties/likes/shares/reacties. | KPI-tegels zichtbaar (weekdefault); loading-skeletons bij laden. |
| Kandidaat | Home: klik elke KPI-tegel (sollicitaties, likes, shares, reacties). | Tegel selected; drilldown-lijst; overview-link naar bijbehorende lijstpagina. |
| Kandidaat | Home: drilldown-item klikken. | Navigeert naar vacature of lijstitem. |
| Kandidaat | Home: drilldown overview-link. | Naar `/candidate/applications`, liked of shared afhankelijk van metric. |
| Kandidaat | Home: API-fout metrics. | Foutmelding; geen lege stille pagina. |
| Kandidaat | Home: periode zonder data. | Tegels 0; drilldown empty. |
| Kandidaat | Banenkaart als ingelogde kandidaat (alle gast-filters herhalen). | Zelfde filters; likes/apply beschikbaar; origin mag uit profiel-thuislocatie komen. |
| Kandidaat | Banenkaart: match-% op lijstkaart en pin (live). | Percentage + kleur; geen PII-lek; gast ziet geen match-%. |
| Kandidaat | Banenkaart: **Cultuur Fit** op kaart/popup als harde criteria kloppen. | Label Hoog/Midden/Laag + Jip-en-Janneke-onderbouwing; geen OCEAN-jargon; gast ziet geen cultuurfit. |
| Kandidaat | Banenkaart: filter **Alleen >80% match** + sorteren **Beste match**. | Lijst en kaart tonen alleen hoge scores; volgorde hoog→laag. |
| Kandidaat | Banenkaart: **?** / uitleg waarom deze match. | Breakdown reistijd/beschikbaarheid/beroepsrichting/competenties; link naar profiel. |
| Kandidaat | Banenkaart: **Zoekopdracht bewaren**. | Gaat naar liked (ingelogd, geen gate). |
| Kandidaat | Vacaturedetail: **Like** (uit → aan). | Liked; toast; hart-state aan. |
| Kandidaat | Vacaturedetail: **Like** nogmaals (aan → uit). | Like verwijderd; toast removed. |
| Kandidaat | Like terwijl API faalt. | Fout in `_message`; UI niet desync-crash. |
| Kandidaat | Vacaturedetail: **Delen** + elk kanaal. | ShareModal; share geteld in engagement na daadwerkelijk delen/kopiëren volgens implementatie. |
| Kandidaat | Detail: **Route** / **Street View** / **Video** / bedrijfsnaam. | Zelfde als gast, plus ingelogde locatie uit profiel indien gezet. |
| Kandidaat | Detail: geboortedatum opslaan. | Loon naar leeftijd; validatie ongeldige datum. |
| Kandidaat | Detail: DOB in de toekomst / onvolledig. | Validatiefout; niet opgeslagen. |
| Kandidaat | Mock-interview CTA openen. | Coach-modal start. |
| Kandidaat | Mock-interview: vraag beantwoorden **Verstuur**. | Volgende vraag/progress/hints. |
| Kandidaat | Mock-interview: **Opnieuw starten**. | Gesprek reset. |
| Kandidaat | Mock-interview: disclaimer + sluiten. | Modal dicht; vacature blijft. |
| Kandidaat | Mock-interview: API-fout. | Fout in modal; Restart blijft. |
| Kandidaat | Solliciteren: incomplete profiel (geen beschikbaarheid/rijbewijs/ervaring/opleiding/over-jou/te weinig recensies). | Checklist + **Profiel aanvullen** met returnUrl; OTP nog niet. |
| Kandidaat | Solliciteren: vacature met `MinimumReferences` > aantal complete recensies. | Apply geblokkeerd tot recensies compleet (contact+email+telefoon). |
| Kandidaat | Solliciteren: stage-exclusiviteit zonder studentnummer/school-mail/opleiding/leerjaar. | CTA geblokkeerd tot exclusivity-velden. |
| Kandidaat | Solliciteren: school-domein matcht niet (exclusivity regex/domain). | Geblokkeerd of validatiefout. |
| Kandidaat | Solliciteren: match ≥ 50%, profiel compleet, voorwaarden+werkvergunning aan, optionele motivatie ≤500. | OTP-stap; code per e-mail. |
| Kandidaat | Apply: voorwaarden of werkvergunning uit. | Submit disabled / validatie ‘akkoord vereist’. |
| Kandidaat | Apply: motivatie > 500 tekens. | Niet meer invoerbaar of validatiefout. |
| Kandidaat | Apply: authenticator-checkbox (feature flag aan). | Mag aan; zonder flag niet storend. |
| Kandidaat | Apply OTP: verkeerde 6 cijfers. | `CodeRejected`; na 5 fout + rate-limit. |
| Kandidaat | Apply OTP: **Opnieuw versturen**. | Nieuwe code; kan opnieuw bevestigen. |
| Kandidaat | Apply OTP: geldige code **Bevestigen**. | Sollicitatie verstuurd; success-panel; alleen verified telt in lijsten/metrics. |
| Kandidaat | Apply: al gesolliciteerd op dezelfde vacature. | Success/al-gesolliciteerd panel; geen tweede OTP; link **Mijn sollicitaties**; optioneel Direct contact. |
| Kandidaat | Direct-contact modal: WhatsApp / Bellen / Mail / Sluiten. | Deeplinks naar werkgeverkanalen indien aangeboden ná apply; sluiten werkt. |
| Kandidaat | Apply match < 50% (Gulden Middenweg) — o.a. `kandidaat.ver@jobsy.local`. | Panel matchscore; **Ja, pas mijn profiel aan** vs **Toch doorgaan** (vangnet-flag). |
| Kandidaat | Vangnet: **Profiel aanpassen**. | Naar profiel met returnUrl; apply niet voltooid. |
| Kandidaat | Vangnet: **Toch doorgaan** + OTP afronden. | Sollicitatie met `ViaSafetyNet`; werkgever ziet match-% + vangnet-indicatie. |
| Kandidaat | Apply: wettelijke leeftijd/taak-vinkjes vacature (nacht/arbeidstijden). | Hard block als profiel/leeftijd niet voldoet; geen UI-minimumleeftijd-veld omzeilen. |
| Kandidaat | Apply: links privacy/voorwaarden in de flow. | Openen legal pages; flow-state behouden bij terug. |
| Kandidaat | Match-breakdown op kaart/detail openen. | Modal met breakdown + adviezen; sluiten werkt. |
| Kandidaat | Sollicitaties: tabs **Alles / Open / Afgewezen / Gematched**. | Lijst filtert; empty-tab copy. |
| Kandidaat | Sollicitaties: klik rij. | Vacaturedetail. |
| Kandidaat | Sollicitaties: **Lobsy-CV downloaden**. | PDF-download eigen Lobsy-CV. |
| Kandidaat | Sollicitaties: **Intrekken** + bevestigen. | Status Withdrawn; snapshots/upload-CV gewist; melding. |
| Kandidaat | Intrekken: annuleren in confirm. | Status ongewijzigd. |
| Kandidaat | Intrekken: API-fout. | Foutmelding; rij blijft. |
| Kandidaat | Sollicitaties empty → **naar kaart**. | `/`. |
| Kandidaat | Liked: subnav **Geliked** / **Gedeeld**. | `/candidate/liked` vs `/candidate/shared`. |
| Kandidaat | Liked: klik card. | Vacaturedetail; unlike vanaf detail werkt terug in lijst na refresh. |
| Kandidaat | Liked empty → Discover `/`. | Kaart. |
| Kandidaat | Shared: lijst + kanaal; empty → kaart. | Toont share-kanaal; empty CTA. |
| Kandidaat | Hoe werkt Lobsy: alle stappen lezen. | 6 stappen + deep links. |
| Kandidaat | How-to: link **Banenkaart** `/`. | Kaart. |
| Kandidaat | How-to: link **Profiel**. | `/profiel`. |
| Kandidaat | How-to: links **Bewaard** en **Gedeeld**. | Liked/shared. |
| Kandidaat | How-to: link solliciteren `#`. | Geen navigatie of no-op (anchor). |
| Kandidaat | How-to: link **Mijn sollicitaties**. | Applications. |
| Kandidaat | How-to: primary CTA **Naar de kaart** (voltooit how-to). | API `CompleteCandidateHowTo`; nav `/`; fout API: melding maar nav mag doorgaan. |
| Kandidaat | How-to: secondary **Naar profiel**. | `/profiel`. |
| Kandidaat | Profiel: **Open voor werk** aan/uit + opslaan. | OpenForWork gezet; PushBom-doelgroep wijzigt. |
| Kandidaat | Profiel: naam, telefoon, WhatsApp wijzigen + **Opslaan**. | Opgeslagen; validatie te lange/lege verplichte velden. |
| Kandidaat | Profiel: thuisadres suggestie kiezen. | HomeLocation gezet (PushBom/reistijd). |
| Kandidaat | Profiel: adres **wissen** + opslaan. | Locatie leeg; matching/reistijd limited. |
| Kandidaat | Profiel: adres vrije tekst zonder suggestie. | Fout ‘kies uit suggesties’ of niet-geocoded. |
| Kandidaat | Profiel: max reistijd + vervoer. | Opgeslagen; kaart gebruikt voorkeur. |
| Kandidaat | Profiel: interesses, rijbewijzen, over-jou, standaardmotivatie. | Opgeslagen; AI-coach soft tips mogen tonen, PII-in-tekst hard block. |
| Kandidaat | AboutMe met telefoonnummer/e-mail in vrije tekst. | Coach/moderatie blokkeert of waarschuwt PII; niet stiekem publiceren. |
| Kandidaat | Profiel: uren min/max + dagdelenmatrix / tijden in overleg. | Matrix opgeslagen; overlap-logica voor match-%. |
| Kandidaat | Profiel: eigen CV uploaden PDF. | Upload OK; OpenAI vult alleen lege duidelijke velden; Lobsy-CV vermeldt eigen CV. |
| Kandidaat | CV uploaden DOCX. | Zelfde pad. |
| Kandidaat | CV uploaden .exe / te groot / leeg. | Validatiefout; geen extractie. |
| Kandidaat | CV **vervangen** / **downloaden** / **verwijderen**. | Nieuw bestand / download / verwijderd; extractie niet overschrijft gevulde velden. |
| Kandidaat | CV-extractie zonder OpenAI-key. | Upload blijft staan; geen extractie; geen fout-body in logs. |
| Kandidaat | Ervaring CRUD: toevoegen, wijzigen, verwijderen. | Lijst klopt na opslaan. |
| Kandidaat | Opleiding CRUD. | Opgeslagen. |
| Kandidaat | Certificaten CRUD. | Opgeslagen. |
| Kandidaat | Recensies: toevoegen werkgever+contact+e-mail+telefoon. | Complete recensie telt voor MinimumReferences. |
| Kandidaat | Recensie incompleet opslaan. | Telt niet als complete reference. |
| Kandidaat | Recensie max bereikt. | Geen extra add of fout. |
| Kandidaat | Recensie verwijderen. | Telling daalt; apply-gate kan terugkomen. |
| Kandidaat | Profiel **Opslaan** success. | Bevestiging; data persistent na reload. |
| Kandidaat | Profiel opslaan API-fout / not found. | Foutmelding. |
| Kandidaat | **Download Lobsy-CV** vanaf profiel. | Voorbeeld-PDF (QuestPDF) met profiel + optionele motivatie. |
| Kandidaat | Profiel-kop **Competentietest** met progress bars/radar. | Toont 4+ extraversie-scores ná afronden; anders CTA om te starten. |
| Kandidaat | Knop **Test opnieuw invullen / aanpassen**. | Opent `/candidate/competencies` met bestaande antwoorden. |
| Kandidaat | Competentietest 25 Likert-vragen (Big Five/OCEAN). | Vijf categorieën; omgekeerde items; tussentijds **Draft** opslaan mag incompleet. |
| Kandidaat | Competentietest **Afronden** met 25 antwoorden. | Status Completed; percentages 0–100 opgeslagen; matches herberekend. |
| Kandidaat | Beroepentest 25 Likert-vragen (RIASEC). | Mijn Beroepen-kompas + tags; top 10 actieve vacatures; route `/candidate/career`. |
| Kandidaat | Diepte-analyse upsell (€ 2,99) per test. | Checkout `/candidate/deep-analysis/checkout` → 150 vragen `/candidate/deep-analysis/competence` of `/candidate/deep-analysis/career` → PDF-rapport. |
| Kandidaat | Contactverzoeken van werkgevers `/candidate/talent-contacts`. | Inbox; binnen 48 uur reageren (akkoord / al voorzien / geen interesse); geen extra menu-tab. |
| Kandidaat | Profiel rechts: **Top 10 vacatures**. | Strikt aflopend matchingpercentage; alleen ≥ 60%; max 10. |
| Kandidaat | Vraagteken bij matchpercentage (hover/klik). | Jip-en-Janneke: waarom de match hoog is (ervaring + competenties) én waar het gat zit. |
| Kandidaat | Profiel **Afmelden** → UnsubscribeDialog. | Zelfde OTP-forget als `/privacy/data`. |
| Kandidaat | Deep-link `/candidate/actions/withdraw-others` geldige token: **Ja, trek andere sollicitaties in**. | Andere open sollicitaties ingetrokken; naar applications. |
| Kandidaat | Withdraw-others: **Liever niet**. | Geen wijziging; terug applications/home. |
| Kandidaat | Withdraw-others: ongeldige/verlopen token. | Fout; geen mass-withdraw. |
| Kandidaat | Deep-link `/candidate/actions/set-unavailable`: **Ja, zet op Niet beschikbaar**. | OpenForWork uit; naar profiel. |
| Kandidaat | Set-unavailable: **Annuleren**. | Geen wijziging. |
| Kandidaat | Set-unavailable: ongeldige token. | Fout. |
| Kandidaat | Open `/hoe-werkt-lobsy` (employer-pad). | AllowAnonymous + runtime redirect `/home` (niet de employer-guide; kandidaat-guide is `/candidate/hoe-werkt-lobsy`). |
| Kandidaat | Open `/employer/vacancies`, `/branch/applicants`, `/admin/gebruikers`, `/salesmanager`. | 403 / access-denied / redirect home — geen werkgever-PII. |
| Kandidaat | Open `/employer/tokens`. | Geen tokenwallet; 403. |
| Kandidaat | Consent-reaccept dialog. | Niet getoond (kandidaat herbevestigt per sollicitatie). |
| Kandidaat | Solliciteren zonder nieuwe consent-checkbox bij consent-bump. | Per-apply akkoord verplicht; oude sollicitaties blijven. |
| Kandidaat | Notifications: sollicitatie-statuswijziging (accept/reject). | Bell toont item; deep link naar applications/detail. |
| Kandidaat | Tweede kandidaat `kandidaat.denhaag@jobsy.local` vs `kandidaat.ver@jobsy.local` op dezelfde vacature. | Reistijd/match-% verschilt; geen data-mix tussen accounts. |
| Kandidaat | `/carriere` zonder plan: kies een droombaan en klik **Maak mijn plan**. | Eén kaart met de vraag waar je naartoe wil groeien; knop gaat na de eerste klik op disabled (één generatie); daarna het overzicht met de groeiende schelpen. Geen percentages, geen “stip op de horizon”. |
| Kandidaat | `/carriere` overzicht: open de stap die **nu aan de beurt** is. | `/carriere?stap={n}` met de stapkaart; alleen deze stap heeft een afrondknop. |
| Kandidaat | Stap afronden en daarna **ongedaan maken**. | Groeimoment (“Je nieuwe schaal past”) met de volgende stap; ongedaan maken zet de stap terug zonder de rest van het plan te wijzigen. |
| Kandidaat | Open via `?stap=` een stap die nog niet aan de beurt is. | Stap is leesbaar maar heeft **geen** afrondknop; afronden kan alleen op de huidige stap. |
| Kandidaat | Droombaan wijzigen: dialoog openen en weer sluiten. | Plan en voortgang onveranderd; de dialoog vertelt wat je meeneemt. |
| Kandidaat | Droombaan wijzigen naar een andere baan en daarna het oude plan uit **Eerdere plannen** terugzetten. | Nieuw plan met behoud van gehaalde stappen (“Die tellen mee”); het oude plan staat in het archief (30 dagen) en komt na terugzetten weer bovenaan. |
| Kandidaat | Stapdetail: zoek een knop om een cursus zelf af te vinken. | Bestaat niet; cursussen bewijs je via het paspoort. `POST api/me/career-path/courses/claim` geeft **410** en raakt je certificaten niet. |
| Kandidaat | `/candidate/talent-contacts` met een openstaand contactverzoek (mobiel 390 en desktop 1440). | Eerst de vraag of je je gegevens wil delen met een preview van wat de werkgever ziet; pas na **Ja** de bedrijfsgegevens. Bij **Nee** blijft “Je zei nee” staan en wordt niets gedeeld. |
| Kandidaat | `/candidate/hoe-werkt-lobsy`. | Vijf stenen in volgorde ontdekkingsreis/start → paspoort → carrière → banenkaart → sollicitaties; de huidige steen heeft `aria-current="step"`; links blijven binnen de kandidaatroutes. |
| Kandidaat | Zet de taal op `en`, `pl`, `ro` en `ar` en open carrière, contactverzoeken en de how-to. | Alles vertaald (geen `Career.`/`TalentC.`/`HowC.`-sleutels als tekst); in `ar` is `dir=rtl`, spiegelt de scène mee en is er geen horizontale overflow op 390. |
| Kandidaat | Zet in het systeem “verminder beweging” aan en rond een stap af. | Het groeimoment is er wel, maar zonder animatie van de kreeft of de vallende schaal. |
| Kandidaat | Werkgevers-feature UIT: open carrière, contactverzoeken en de how-to. | Geen vacature- of banenkaartlinks meer op deze pagina’s; de rest van het plan blijft werken. |
| Kandidaat | Navigeer met de muis en daarna met Tab over carrière, contactverzoeken en de how-to. | Muisklik op de titel geeft geen focuskader; de eerste Tab landt zichtbaar op een element. |
| Kandidaat | Open `/candidate/personality`. | Persoonlijkheidstest laadt los van de competentietest, met eigen vragen en een eigen uitslag. |


---

## 4. Filiaalmanager (BranchManager)

Account: `ondernemer@jobsy.local`. Bottom-nav: Home · Banenkaart · Vacatures · Sollicitaties · Talentpool · Mijn tokens · Bedrijfsgegevens · Overnames (alleen bij inbox). Hoe werkt Lobsy staat in het account-menu (userknop). Tokenchip → `/branch/tokens`.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Filiaalmanager | Login → `/home`. | Vestiging-KPI’s Bento, periode-tabs, Top/Flop vacatures, raamflyer. |
| Filiaalmanager | Klik elke bottom-nav-item. | Juiste route; actieve state; Overnames verborgen als inbox leeg. |
| Filiaalmanager | TokenWalletChip klikken. | `/branch/tokens`. |
| Filiaalmanager | Home: periode Dag–Jaar. | KPI’s + Top/Flop herladen. |
| Filiaalmanager | Home: klik elke metric-tegel. | `/home/metrics/{key}?period=…` drilldown. |
| Filiaalmanager | Metric-drilldown: periode wisselen + **← Dashboard**. | Nieuwe periode; terug `/home`. |
| Filiaalmanager | Drilldown overview-link (vacancies/applicants/tokens). | Juiste lijstpagina. |
| Filiaalmanager | Drilldown leeg / API-fout. | Empty of error; geen 500. |
| Filiaalmanager | Top/Flop: klik vacature. | `/vacancies/{id}`. |
| Filiaalmanager | Raamflyer: scope vestiging, A4, **Download**. | PDF per vestiging. |
| Filiaalmanager | Raamflyer: A3. | A3-PDF. |
| Filiaalmanager | Raamflyer: downloadfout. | Melding. |
| Filiaalmanager | Banenkaart: toggle **Mijn vacatures** aan. | Alleen eigen open vacatures; uit = publiek. |
| Filiaalmanager | Mijn vacatures zonder actieve open vacatures. | Melding ‘Je beheert geen actieve open vacatures.’ |
| Filiaalmanager | Hoe werkt Lobsy `/hoe-werkt-lobsy`: alle stappen + primary **Vacatures** + secondary **Home**. | Branch-guide; deep links `/home`, `/branch/vacancies`, applicants, tokens, company, takeovers, kaart. |
| Filiaalmanager | How-to: klik elke deep link in de stappen. | Landt op genoemd scherm. |
| Filiaalmanager | Vacatures `/branch/vacancies` (= `/employer/vacancies`): **Nieuwe vacature**. | `/branch/vacancies/new`. |
| Filiaalmanager | Vacatures: zoekveld + sort start/eind. | Client-side filter/sort. |
| Filiaalmanager | Vacatures: salary-table filter wissen (`?salaryTableId=`). | Filter weg; volle lijst. |
| Filiaalmanager | Vacatures: rij / dubbelklik / **Bekijken**. | Detail `/vacancies/{id}`. |
| Filiaalmanager | Vacatures: metric-cel klikken. | Detail met `?metric=`. |
| Filiaalmanager | Rijmenu **Contactvoorkeur** opslaan (kanalen aan/uit). | Direct-contact voorkeur opgeslagen. |
| Filiaalmanager | Contactvoorkeur dialog annuleren. | Geen wijziging. |
| Filiaalmanager | **E-mailcheck aanzetten/uitzetten**. | RequireEmailVerification togglet; apply-OTP-plicht volgt. |
| Filiaalmanager | **Dupliceren**. | Create-pagina `?from={id}` vooringevuld concept. |
| Filiaalmanager | **Bewerken** draft/active. | `?edit={id}`. |
| Filiaalmanager | Bewerken/dupliceren van incomplete draft. | Duplicate verborgen tot compleet; edit mag. |
| Filiaalmanager | **Publiceren** op complete Draft. | PublishOptionsDialog: basis aan (disabled), Highlight, PushBom, Verlengen. |
| Filiaalmanager | Publish dialog: alleen basis, voldoende tokens. | Status Active; tokens afgeboekt (Publish). |
| Filiaalmanager | Publish: Highlight aan (categorie staat het toe). | Extra tokenkost; highlight zichtbaar op kaart/carousel. |
| Filiaalmanager | Publish: Highlight terwijl categorie Highlight uit heeft. | Optie verborgen/disabled. |
| Filiaalmanager | Publish: PushBom aan → preview 0 kandidaten. | Bevestigen disabled. |
| Filiaalmanager | Publish: PushBom met bereik + bevestigen. | PushBom verstuurd; spend PushBom; OpenForWork-kandidaten in radius. |
| Filiaalmanager | Publish: Extend aanvinken. | +extend-kost; looptijd +14d. |
| Filiaalmanager | Publish: **Annuleren**. | Blijft Draft; geen spend. |
| Filiaalmanager | Publish bij onvoldoende tokens **mét** kooprecht. | TokenTopUpDialog / Mollie; na betaling pending actie uitgevoerd. |
| Filiaalmanager | Publish bij onvoldoende tokens **zonder** kooprecht (TokensManagedByEnterprise). | Status **PendingApproval**; geen Mollie; EM/Admin moet goedkeuren. |
| Filiaalmanager | Publish: KVK nog niet Verified (pending registratie). | Publiceren geblokkeerd. |
| Filiaalmanager | Actieve vacature: **Highlight**. | Spend of top-up; al gehighlight: knop weg. |
| Filiaalmanager | Actieve vacature: **PushBom** → confirm dialog. | Preview + bevestigen/annuleren; 0 reach = disabled. |
| Filiaalmanager | Actieve vacature: **Verlengen**. | Looptijd + tokens of top-up. |
| Filiaalmanager | Actieve vacature: **Deactiveren**. | Archived/inactive; verdwijnt van publieke kaart. |
| Filiaalmanager | Gearchiveerd: **Reactiveren**. | Extend-pad; tokens nodig. |
| Filiaalmanager | **Goedkeuren** PendingApproval. | Knop **niet** zichtbaar (alleen EM/Admin). |
| Filiaalmanager | Lifecycle-actie API-fout. | Melding; status ongewijzigd. |
| Filiaalmanager | Nieuwe vacature: verplichten leeg opslaan. | Validatie; niet opgeslagen. |
| Filiaalmanager | Nieuwe vacature: titel, categorie, beschrijving (toolbar H2/B/I/lijst/link), media-URL’s. | Concept opslaan lukt; moderatie-dialog kan ‘Tekst aanpassen’ eisen. |
| Filiaalmanager | Nieuwe vacature: 3 tot 5 **cultuurpijlers** (Cultuur & teamfit). | Opslaan vereist 3–5 keuzes; opgeslagen op de vacature; <3 of >5 geeft validatie. |
| Filiaalmanager | Moderatie-dialog: tekst aanpassen vs negeren/sluiten. | Aanpassen houdt draft; publiceren pas na acceptabele tekst. |
| Filiaalmanager | Create: extra categorevelden, exclusivity stage, salaristabel, rijbewijs, opleiding, min werkgevers/recensies, uren, dagdelen / in overleg, wettelijke vinkjes + `[i]` tooltips. | Velden opgeslagen; legal flags verplicht voor matching. |
| Filiaalmanager | Create: direct contact + kanalen. | Na apply ziet kandidaat contactmodal. |
| Filiaalmanager | Create: e-mailverificatie-toggle. | Apply vereist OTP als aan. |
| Filiaalmanager | Create: meerdere vestigingen — max vestigingen overschrijden. | Validatie/disabled extra. |
| Filiaalmanager | Create: vestiging van een **ander** bedrijf kiezen. | Niet in lijst / 403 bij API. |
| Filiaalmanager | **Opslaan als concept** success. | Terug naar lijst als Draft. |
| Filiaalmanager | Create: intermediair-KVK-blok. | Niet getoond (geen uitzend-KVK-plicht). |
| Filiaalmanager | Sollicitaties `/branch/applicants`: filters Alles/Open/Accepted/Matched/Rejected. | Client filter; telling klopt (alleen e-mail-verified). |
| Filiaalmanager | Applicants: rij uitklappen vóór Accept. | Motivatie, afstand (km zonder adres), beschikbaarheid, leeftijd, match-%; **geen** naam/e-mail/telefoon/adres/CV; copy ‘accepteer om te tonen’. |
| Filiaalmanager | Download Lobsy-CV / eigen CV vóór Accept. | Knoppen weg of 403; geen PDF. |
| Filiaalmanager | **Accepteren**. | Status Accepted; naam/adres + beide CV-downloads zichtbaar; e-mail/telefoon nog niet. |
| Filiaalmanager | Na Accept: naam/adres zichtbaar; e-mail/telefoon pas na Hired. | Progressive disclosure; recensie-contacten niet vóór Accept. |
| Filiaalmanager | **Weigeren** → confirm **Weigeren**. | Rejected; PII blijft verborgen. |
| Filiaalmanager | Weigeren: dialog sluiten/annuleren. | Status ongewijzigd. |
| Filiaalmanager | Na Accept: **Uitnodigen**. | EmployerContacting. |
| Filiaalmanager | Na Accept/Contacting: **Matchen**. | Confirm: afwijzen overige + vacature sluiten checkboxes; Hired/Filled. |
| Filiaalmanager | Match: overige afwijzen aan, sluiten vacature aan. | Andere kandidaten FilledElsewhere/Rejected; vacature niet meer Active. |
| Filiaalmanager | Match: beide opties uit. | Alleen deze Hired; vacature/anderen volgens rules. |
| Filiaalmanager | Match/invite/reject API-fout. | Fout; status rollback visueel. |
| Filiaalmanager | Download Lobsy-CV na Accept. | PDF zonder e-mail/telefoon tot Hired. |
| Filiaalmanager | Download geüpload CV na Accept (als aanwezig). | Bestand; ontbreekt: knop weg. |
| Filiaalmanager | Match-% kleur + breakdown klikken. | Breakdown-modal; vangnet-indicatie indien ViaSafetyNet. |
| Filiaalmanager | Applicants van vacature andere vestiging (ID in URL/API). | Leeg of 403; tenant-scope. |
| Filiaalmanager | Talentpool `/employer/talent`: filters tags/reistijd/vervoer/beschikbaarheid/rijbewijs. | Anonieme kaarten zonder naam/e-mail/06; **geen leeftijdsfilter**. |
| Filiaalmanager | Talentpool: leeftijd-query `minAge`/`maxAge`. | API 400; UI toont geen leeftijdsveld. |
| Filiaalmanager | Talentpool: **Start contact (1 token)**. | Token afgeboekt; kandidaat krijgt notificatie naar `/candidate/talent-contacts`. |
| Filiaalmanager | Contactverzoeken `/employer/talent-contacts`: 48 uur zonder reactie **Intrekken & token terug**. | Token teruggestort; na gedeeld contact geen refund. |
| Filiaalmanager | Tokens `/branch/tokens` zonder enterprise-beheer: pakket kiezen + iDEAL/creditcard. | Mollie checkout; webhook bijschrijving; log Purchase. |
| Filiaalmanager | Tokens: checkout annuleren bij Mollie. | Geen tokens; terug wallet; pending actie niet uitgevoerd. |
| Filiaalmanager | Tokens: `/tokens/checkout-return` success. | Poll tot bijschrijving; redirect/actie uitgevoerd; chip-saldo omhoog. |
| Filiaalmanager | Checkout-return zonder paymentId / timeout. | Fout + **Opnieuw proberen** + link tokens. |
| Filiaalmanager | Checkout-return: **Opnieuw proberen**. | Herberekent status; geen dubbele spend (idempotent). |
| Filiaalmanager | Dev stub `/tokens/checkout-stub`. | Simuleert betaling indien AllowStubPayments. |
| Filiaalmanager | Tokens wanneer TokensManagedByEnterprise. | Geen koop-UI; melding; read-only saldo/logs. |
| Filiaalmanager | Tokenlog filter. | Logs herladen; geen plaintext e-mails; geen full IBAN. |
| Filiaalmanager | Allocate-tokens UI. | Niet beschikbaar. |
| Filiaalmanager | Bedrijfsgegevens `/employer/company`: KVK read-only, contactvoorkeur opslaan. | Opgeslagen voor vestiging/org-select indien meerdere. |
| Filiaalmanager | Company: betaalvoorkeur + factuurhistorie PDF. | PDF-download; full IBAN nergens in UI. |
| Filiaalmanager | Company: e-mailverificatie org-default. | Mag gezet worden volgens auth; CSV-toggle alleen org-root (waarschijnlijk hidden). |
| Filiaalmanager | Company: API-key genereren/mailen/deactiveren/copy. | Modals; secret één keer; copy-fout netjes. |
| Filiaalmanager | Overnames `/employer/takeovers` met inbox: **Goedkeuren**. | Org-merge; inbox leeg → nav-item mag verdwijnen. |
| Filiaalmanager | Overnames: **Afwijzen**. | Request rejected; claimant krijgt geen eigendom. |
| Filiaalmanager | Takeover zonder e-mailverificatie claimant. | Niet in inbox / niet approvebaar tot verified. |
| Filiaalmanager | Open `/employer/users`, `/employer/organization`, `/employer/regions`, `/employer/salary-tables`, `/employer/csv-import`. | 403/access-denied (geen EM). |
| Filiaalmanager | Open `/admin/*`. | 403. |
| Filiaalmanager | Open `/regional/branches` als BM zonder lidmaatschap. | 403 of lege niet-jouw regio. |
| Filiaalmanager | Approve-publish API direct aanroepen. | 403. |
| Filiaalmanager | Consent-bump: blocking **Akkoord en verder** (niet-kandidaat). | Geen dismiss; links legal; na akkoord app bruikbaar; client-supplied ConsentVersion genegeerd. |
| Filiaalmanager | Consent dialog: sluiten/Escape. | Blijft blokkeren tot akkoord. |
| Filiaalmanager | Als claim `HasCandidateApplications`: extra nav **Mijn sollicitaties**. | Read-only candidate applications; **geen** Intrekken. |
| Filiaalmanager | Als `HasSalesReferral`: tokens-navlabel **Mijn Saldo & Tracking**. | Zelfde tokens-URL; tracking zichtbaar. |
| Filiaalmanager | `/branch` alias. | Redirect `/home`. |
| Filiaalmanager | Vacaturedetail publiek van eigen vacature. | Zichtbaar; apply-als-kandidaat niet (tenzij dual-role). |


---

## 5. Regiomanager (RegionalManager)

Account: `regio@jobsy.local`. Bottom-nav: Home · Banenkaart · Vacatures · Mijn vestigingen. Hoe werkt Lobsy staat in het account-menu (userknop). Read-only op vacature-lifecycle en applicants-react. Tokenchip → `/employer/tokens`.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Regiomanager | Login → `/home`. | Regio-KPI’s; raamflyer met overview-optie; Top/Flop. |
| Regiomanager | Klik elke bottom-nav + Tokenchip. | Home, `/`, `/employer/vacancies`, `/regional/branches`, how-to; chip `/employer/tokens`. |
| Regiomanager | Home periode-tabs, metric-tegels, drilldown, Top/Flop, raamflyer A4/A3 overview + vestiging. | Zelfde patronen als BM maar regio-scope. |
| Regiomanager | How-to: alle deep links (home, vacancies, branches, tokens, kaart) + CTA’s. | Regional-guide; primary **Mijn vestigingen**. |
| Regiomanager | Vacatures: zoeken/sorteren/bekijken/metrics. | Werkt. |
| Regiomanager | Vacatures: Nieuwe vacature / Publiceren / Highlight / PushBom / Verlengen / Deactiveren / Dupliceren / Bewerken / Contact / E-mailcheck / Approve. | Niet zichtbaar of disabled (`_canManageVacancy` false). |
| Regiomanager | Direct `/branch/vacancies/new`. | 403 (CreateVacancy-roles zonder RM). |
| Regiomanager | Applicants: filters + uitklappen. | Pre-PII screening zichtbaar; **geen** Accept/Reject/Invite/Match/CV-download-acties. |
| Regiomanager | Applicants react API forceren. | 403. |
| Regiomanager | Tokens `/employer/tokens`: saldo + logs + filter. | Read-only; geen kopen; lead regio. |
| Regiomanager | Link `/regional/tokens`. | Balances + vacatures; **geen** allocate-form (`_canAllocate` false). |
| Regiomanager | Regional tokens: link terug employer tokens. | Werkt. |
| Regiomanager | Mijn vestigingen `/regional/branches`: lijst tokens + actieve vacatures. | Alleen eigen regio-vestigingen. |
| Regiomanager | Branches: EM-invite / KVK-register knoppen. | Niet zichtbaar (AuthorizeView EM). |
| Regiomanager | Open `/employer/users`, organization, regions edit, salary create, csv-import, takeovers approve. | 403 (tenzij toevallig ook EM — niet in demo). |
| Regiomanager | Open `/admin/*`, `/salesmanager`, `/ambassadeur`. | 403. |
| Regiomanager | Banenkaart **Mijn vacatures**. | Vacatures in regio-scope of melding geen actieve. |
| Regiomanager | `/regional` alias. | Redirect `/home`. |
| Regiomanager | Consent-reaccept + AVG export/afmelden. | Zelfde blocking consent als andere non-candidates; export zonder andermans kandidaat-PII voorbij accept-regels. |
| Regiomanager | Optional candidate-applications claim. | Read-only mijn sollicitaties indien gezet. |
| Regiomanager | Drilldown `/home/metrics/{key}` onbekende key. | Leeg/fout; geen 500. |
| Regiomanager | Tenant: vacature/tokens van andere regio via ID. | 403/leeg. |


---

## 6. Bedrijfsmanager (EnterpriseManager)

Account: `enterprise@jobsy.local`. Mobiel: Home · Kaart · Vacatures · Sollicitaties · Tokens · Gebruikers. Desktop extra: **Organisatie** (desktop-only). Hoe werkt Lobsy staat in het account-menu (userknop). Tokenchip → `/employer/tokens`.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Bedrijfsmanager | Login desktop → `/home`. | Org-KPI’s, Top/Flop, raamflyer overview, Organization in bottom-nav. |
| Bedrijfsmanager | Login/smalle viewport: Organization-item. | Verborgen (`desktop-only`); overige ops-nav zichtbaar. |
| Bedrijfsmanager | Klik elke mobile-nav + Tokenchip + How-to. | Juiste routes; chip `/employer/tokens`. |
| Bedrijfsmanager | Desktop: **Organisatie**. | `/employer/organization` hub + subnav. |
| Bedrijfsmanager | Home: alle periode-tabs, tegels, drilldowns, Top/Flop, flyer A4/A3 vestiging+overview. | Downloads/KPI’s org-breed. |
| Bedrijfsmanager | How-to Enterprise: alle stappen + links home/vacancies/tokens/users/organization + CTA’s. | Guide klopt; organization-link op desktop bruikbaar. |
| Bedrijfsmanager | Vacatures: volledige lifecycle zoals BM (new, edit, duplicate, contact, e-mailcheck, publish options, highlight, PushBom, extend, deactivate, reactivate). | Acties slagen binnen org-scope. |
| Bedrijfsmanager | PendingApproval: **Goedkeuren**. | Publish voltooid (tokens/org-pot volgens rules); vacature Active of fout als nog geen saldo. |
| Bedrijfsmanager | Approve zonder saldo. | Fout of top-up; niet stiekem gratis tenzij Always-free categorie / free-publish-until. |
| Bedrijfsmanager | Applicants: volledige Accept → PII → Invite → Match (met/zonder others/close) → Reject + CV-downloads. | Zelfde progressive disclosure. |
| Bedrijfsmanager | Tokens: checkboxes **tokenbeheer per vestiging** opslaan. | BM van die vestiging kan daarna niet meer kopen. |
| Bedrijfsmanager | Tokens: beheer uitzetten voor vestiging. | BM mag weer kopen. |
| Bedrijfsmanager | Tokens kopen in organisatiopot (elk pakket Standard/FirstYear/Enterprise + betaalmethode). | Mollie; pot omhoog; Purchase-log; geen incasso-herhaling. |
| Bedrijfsmanager | Tokens: checkout cancel / fail webhook / dubbele webhook. | Geen dubbele bijschrijving; fail = geen tokens. |
| Bedrijfsmanager | Tokens **uitgeven** naar aangevinkte vestigingen. | Allocation-log; vestigingssaldo omhoog; pot omlaag. |
| Bedrijfsmanager | Uitgeven zonder selectie / bedrag 0 / meer dan pot. | Validatie; geen negatief saldo. |
| Bedrijfsmanager | Tokenlog filter op bedrijfsnaam. | Gefilterde logs; geredigeerde e-mails. |
| Bedrijfsmanager | Link `/regional/tokens` als EM. | Allocate-UI zichtbaar; toewijzen werkt. |
| Bedrijfsmanager | Partner-tabs op tokens (toolkit/referrals) indien affiliate. | Copy/share flyer; `/employer/sales` redirect naar tokens-tab. |
| Bedrijfsmanager | `/employer/onboarding-checkout` €2500 stub (indien gebruikt). | Stub-checkout of niet in nav; geen prod-charge zonder Mollie. |
| Bedrijfsmanager | Gebruikers `/employer/users`: lijst. | EM/RM/BM van de org. |
| Bedrijfsmanager | User **bewerken**: naam, rol EM/RM/BM, primary + memberships, actief. | Opgeslagen; verkeerde rol (Admin/Candidate) niet kiesbaar. |
| Bedrijfsmanager | User inactief zetten. | Kan niet meer inloggen / 403 op org-API. |
| Bedrijfsmanager | User membership andere org geven. | Niet mogelijk / 403. |
| Bedrijfsmanager | **Uitnodigen** via WgInviteDrawer e-mail+rol+bereik (vestiging/regio). | Invite-mail stub; user verschijnt/pending. Rolkaarten + privacyregel; één invite-UI. |
| Bedrijfsmanager | Invite: ongeldig e-mail / bestaande user / lege naam. | Validatie. |
| Bedrijfsmanager | Organisatie-nav: Vestigingen & regio's, Team & rechten, Bedrijfsprofiel, Salaristabellen, Koppelingen, Overnames, Wervingsmateriaal. | Juiste `/werkgever/organisatie/…` of Meer-pagina; sidebar actief. |
| Bedrijfsmanager | Organization op **mobiel** openen via URL. | DesktopPreferredNotice; pagina’s blijven beperkt bruikbaar. |
| Bedrijfsmanager | Subnav: elk org-item aanklikken. | Active state; inhoud wisselt. |
| Bedrijfsmanager | Company details: alle velden + contact/billing/CSV-flag (root) + API keys generate/email/deactivate/copy. | Opslaan OK; secrets niet in page-source na reload; IBAN gemaskeerd. |
| Bedrijfsmanager | API-key copy modal sluiten zonder copy. | Key niet later terugleesbaar in full. |
| Bedrijfsmanager | Vestigingen: **EnterpriseManager uitnodigen** (org+email+naam). | Invite. |
| Bedrijfsmanager | Per vestiging **BranchManager uitnodigen**. | Invite gekoppeld aan vestiging. |
| Bedrijfsmanager | KVK lookup + **Registreer vestiging**. | Nieuwe establishment in org. |
| Bedrijfsmanager | KVK lookup leeg/fout / vestiging al in gebruik. | Melding; claim/takeover i.p.v. duplicaat. |
| Bedrijfsmanager | Vestigingen: link takeovers. | `/employer/takeovers`. |
| Bedrijfsmanager | Regio’s: **aanmaken** naam+org+vestiging-checkboxes. | Regio bestaat; RM-scope. |
| Bedrijfsmanager | Regio **bewerken** / **verwijderen**. | Update/delete; vestigingen los. |
| Bedrijfsmanager | Regio: **RegionalManager uitnodigen**. | Invite. |
| Bedrijfsmanager | Regio zonder vestigingen opslaan / delete met gekoppelde RM. | Validatie of cascade-melding. |
| Bedrijfsmanager | Salaristabellen: lijst → detail → **nieuw** (schalen 15–21+, actief, allowed branches). | Tabel kiesbaar op vacatures. |
| Bedrijfsmanager | Salaristabel bewerken + link gefilterde vacatures + vacaturedetail. | Filter `salaryTableId`; detail opent. |
| Bedrijfsmanager | Systeem-WML-tabel bewerken. | Niet editable. |
| Bedrijfsmanager | Salaristabel: ongeldige tarieven / geen naam. | Validatie. |
| Bedrijfsmanager | CSV-import (flag aan): org + default branch, dropzone geldige CSV, **Import N rijen**. | Draft-vacatures; celebrate → Vacatures. |
| Bedrijfsmanager | CSV: ontbrekende verplichte uren/legal flags. | Failed rows; inline edit + **Opnieuw aanbieden**. |
| Bedrijfsmanager | CSV: dagdelen leeg. | Importeert als ‘Tijden in overleg’. |
| Bedrijfsmanager | CSV: verkeerd bestandstype / leeg / te groot. | Fout; geen half-import-crash. |
| Bedrijfsmanager | CSV-nav item als flag uit. | Niet in hub/nav. |
| Bedrijfsmanager | Takeovers: **Goedkeuren** / **Afwijzen**. | Merge of reject; org-boom klopt. |
| Bedrijfsmanager | Free-publish-until / always-free categorie. | Publiceren zonder token of met 0-kost volgens settings. |
| Bedrijfsmanager | Open `/admin/*`, `/intermediary/team`, `/salesmanager/invoices`. | 403. |
| Bedrijfsmanager | PartnerSales payout stub `/employer/partner-sales` paden indien in UI. | Alleen EM/Intermediary authorize; payout IBAN gemaskeerd. |
| Bedrijfsmanager | Consent-reaccept blocking. | Verplicht vóór org-beheer. |
| Bedrijfsmanager | HasCandidateApplications / HasSalesReferral nav-varianten. | Read-only sollicitaties; Saldo & Tracking-label. |


---

## 7. Intermediair

Account: `intermediair@jobsy.local`. Bottom-nav: Home · Kaart · Vacatures · Bedrijvenoverzicht · Team · Tokens. Hoe werkt Lobsy staat in het account-menu (userknop). Geen raamflyer. Vacaturecategorie vast Uitzendbureau; KVK-vestiging verplicht.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Intermediair | Login → `/home`. | KPI-dashboard **zonder** raamflyer; links vacancies/tokens/applicants. |
| Intermediair | Elke bottom-nav + Tokenchip + How-to. | Clients `/intermediary`, team, tokens `/employer/tokens`; how-to intermediary-guide. |
| Intermediair | How-to: alle deep links (home, clients, vacancies, tokens, kaart) + CTA’s. | Landt correct. |
| Intermediair | Home periode/tegels/drilldown/TopFlop. | Werkt; geen flyer-download. |
| Intermediair | Bedrijvenoverzicht: periode-tabs. | Client-performance herlaadt. |
| Intermediair | Hero-tiles / statusbadges (pending, expiring, low tokens). | Tellingen; klikbaar waar geïmplementeerd. |
| Intermediair | Rij **Vacatures** (`?q=company`). | Gefilterde vacancy-lijst van opdrachtgever. |
| Intermediair | Rij **Sollicitaties**. | Applicants voor die client/vacatures. |
| Intermediair | Rij **Boost** → tokens. | Wallet om te kopen/boost. |
| Intermediair | Lege clients / API-fout. | Empty/error. |
| Intermediair | Team: lijst collega’s. | Alleen Intermediary-rol zelfde org. |
| Intermediair | Team **uitnodigen** e-mail+naam. | Invite als Intermediary; gedeelde vacatures/saldo. |
| Intermediair | Invite als BranchManager/Admin. | Niet mogelijk in UI. |
| Intermediair | Invite ongeldig/duplicaat. | Validatie. |
| Intermediair | Vacatures: lifecycle publish/highlight/PushBom/extend/deactivate (geen Approve). | Werkt op eigen/client-vacatures; Approve-knop weg. |
| Intermediair | Nieuwe vacature: zonder KVK/opdrachtgever opslaan. | Geblokkeerd; KVK verplicht. |
| Intermediair | Create: KVK **Zoek vestigingen** + kies vestiging / bekende opdrachtgever. | Company gezet. |
| Intermediair | Create: KVK onbekend/storing. | Fout; niet publiceren tot Verified. |
| Intermediair | Create: checkbox verberg opdrachtgever op kaart. | `ShowClientAddressOnMap` uit; publiek **Aangeboden door [intermediair]**. |
| Intermediair | Create: checkbox uit (toon adres). | Opdrachtgeveradres op kaart volgens rules. |
| Intermediair | Categorie-dropdown. | Vergrendeld Uitzendbureau. |
| Intermediair | Applicants full react + PII na Accept + CV’s. | Zelfde AVG-regels. |
| Intermediair | Tokens kopen (niet enterprise-managed) + logs. | Mollie; eigen pot. |
| Intermediair | Tokens allocate naar ‘vestigingen’. | Niet (geen EM-allocate). |
| Intermediair | Company page `/employer/company`. | Contact/billing/API zoals employer. |
| Intermediair | Open `/employer/organization`, `/employer/users` (EM-users), `/employer/branches` EM-invites. | 403 of geen EM-acties. |
| Intermediair | Open `/admin/*`. | 403. |
| Intermediair | CSV/API import zonder KVK. | Rejected rows (spec). |
| Intermediair | Partner-tabs op tokens / partner payout stub. | Affiliate copy/share indien geclaimd; IBAN gemaskeerd. |
| Intermediair | Consent-reaccept. | Blocking. |
| Intermediair | HasCandidateApplications nav. | Read-only eigen sollicitaties. |


---

## 8. Salesmanager

Account: `sales@jobsy.local` (meestal tier-0 na seed). Bottom-nav: Home · Sales-toolkit · Referrals · Onboarding · Facturen. Hoe werkt Lobsy staat in het account-menu (userknop). Geen TokenWalletChip. Publieke lander `/partner/{SM-code}`.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Salesmanager | Login onboarding incompleet → `/home`. | Gate + **Start onboarding**; beperkte KPI’s. |
| Salesmanager | Elke bottom-nav. | Juiste SM-routes; How-to `/hoe-werkt-lobsy` sales-guide. |
| Salesmanager | Tokenchip. | Verborgen. |
| Salesmanager | Home na onboarding: KPI saldo, trackingcode, uninvoiced, suppliers + lijsten. | Data laadt; links naar referrals indien `CanRecruitSalesManagers`. |
| Salesmanager | Home load-fout / lege suppliers. | Error/empty. |
| Salesmanager | `/salesmanager` alias. | Redirect `/home`. |
| Salesmanager | How-to: links onboarding, toolkit, partner-URL of toolkit-fallback, home, invoices + CTA’s. | Partnerlink = `/partner/{code}` als code bekend. |
| Salesmanager | Onboarding: lege submit. | Validatie KvK/BTW/NAW. |
| Salesmanager | Onboarding: **Gegevens opslaan** geldig (IBAN optioneel). | Profiel opgeslagen; IBAN later nodig voor payout. |
| Salesmanager | Onboarding: **Ondertekenen & trackingcode** vóór opslaan. | Disabled. |
| Salesmanager | Ondertekenen na opslaan. | Trackingcode `SM-…`; naar dashboard-state. |
| Salesmanager | Onboarding al compleet. | Toont code + naar dashboard. |
| Salesmanager | Onboarding API-fout save/sign. | Melding. |
| Salesmanager | Toolkit vóór onboarding. | Gate **Start onboarding**. |
| Salesmanager | Toolkit: tracking + partner-URL, **Download PDF-flyer**, WhatsApp, Mail, **Open partnerpagina**, tarieven read-only. | Download/share/open werken; fouten netjes. |
| Salesmanager | Toolkit flyer download fail. | Melding. |
| Salesmanager | Referrals als **tier-1** (`!CanRecruit`). | Tekst: wel ondernemers werven, geen SM-referrals; toont eigen trackingcode; geen indien-form. |
| Salesmanager | Referrals **tier-0**: form naam/e-mail/motivatie < 10 tekens. | Validatie minlength. |
| Salesmanager | Tier-0: **Indienen ter goedkeuring** geldig. | Pending in lijst. |
| Salesmanager | Referrals: lege lijst / API-fout. | Empty/error. |
| Salesmanager | Na admin-reject: rejection reason zichtbaar. | Reden in lijst; geen automatische account. |
| Salesmanager | Na admin-approve. | Nieuwe SM (Dev mag temp password tonen bij admin, niet per se hier). |
| Salesmanager | Facturen: lijst + **Download PDF** per factuur. | PDF; fail → melding. |
| Salesmanager | Facturen: **Uitbetalen** met IBAN + saldo. | Dialog bedrag excl. BTW; **Alles**; **Bevestigen via Mollie**. |
| Salesmanager | Payout: `!CanPayout` (geen IBAN / €0). | BlockReason; bevestigen disabled. |
| Salesmanager | Payout: ongeldig bedrag > saldo / 0 / negatief. | Validatie. |
| Salesmanager | Payout: Mollie fail/cancel. | Geen ledger-afboeking; terug invoices. |
| Salesmanager | Payout success `?paid=`. | Success-melding; saldo omlaag; factuur Issued/Paid-flow. |
| Salesmanager | Payout-checkout stub `/salesmanager/payout-checkout` zonder paymentId. | Fout/terug; knoppen Uitbetalen stub / Cancel → invoices. |
| Salesmanager | Payout-checkout met paymentId (Dev stub). | Complete of fout; AllowStubPayments buiten Dev uit. |
| Salesmanager | UI toont full IBAN. | Nooit; alleen masked. |
| Salesmanager | Open `/employer/vacancies`, `/admin/financien`, `/ambassadeur/finance`, `/candidate/profile`. | 403. |
| Salesmanager | Open `/partner/{eigen-code}` ingelogd. | Publieke lander; register-CTA met ref. |
| Salesmanager | Ondernemer registreert met SM-ref en koopt tokens. | CommissionLedger ~15% + upline 3% binnen 1 jaar FirstYearStartedAt; idempotent webhook. |
| Salesmanager | Tokenaankoop referred ondernemer ná commissie-duur. | Geen extra SM-commissie. |
| Salesmanager | Consent-reaccept. | Blocking. |
| Salesmanager | AVG-export. | Bevat eigen payouts/ledger/invoices; geen full IBAN. |


---

## 9. Ambassadeur

Account: `ambassadeur@jobsy.local`. Bottom-nav: Home · Toolkit · Financieel · Onboarding. Hoe werkt Lobsy staat in het account-menu (userknop). Tracking `AM-…`. Publiek `/werven/{code}`.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Ambassadeur | Login incompleet onboarding → `/home`. | Gate + Start onboarding. |
| Ambassadeur | Elke bottom-nav + How-to. | Toolkit/finance/onboarding/home; geen tokenchip. |
| Ambassadeur | `/ambassadeur` alias. | `/home`. |
| Ambassadeur | Home na onboarding: KPI kandidaten, sollicitaties, tracking **Kopieer link**, commissiemeter, saldo’s, **Naar financieel**, recente lijsten. | Copy schrijft AM-link; clipboard-fail silent/melding. |
| Ambassadeur | Home load-fout / lege lijsten. | Error/empty. |
| Ambassadeur | How-to: onboarding, toolkit, `/werven/{code}` of toolkit-fallback, home, finance + CTA’s. | Deep links kloppen. |
| Ambassadeur | Onboarding save/sign/validatie/fouten (zelfde patroon als SM, code `AM-…`). | Na sign commissieband + dashboard/toolkit-links. |
| Ambassadeur | Toolkit vóór onboarding. | Gate. |
| Ambassadeur | Toolkit: **Download kandidaten-flyer**, **Kopieer trackinglink**, **Download ondernemers-flyer**, **Open registratie met code** (`/register?ref=AM-…`). | Downloads/copy/register-ref werken; fouten netjes. |
| Ambassadeur | Ondernemersflyer QR. | QR wijst naar register/partner-stroom met AM-code / start-highlight volgens spec. |
| Ambassadeur | Finance: ledger + invoices read-only + **Bedrag laten uitkeren**. | Modal; `?paid=` success. |
| Ambassadeur | Payout zonder IBAN / 0 beschikbaar. | BlockReason; Doorgaan disabled. |
| Ambassadeur | Payout geldig → checkout stub `/ambassadeur/payout-checkout`. | Complete/Cancel → finance; geen full IBAN. |
| Ambassadeur | Payout stub zonder paymentId / fail. | Fout + terug. |
| Ambassadeur | Kandidaat via `/werven/{code}` registreert/solliciteert. | KPI kandidaten/sollicitaties omhoog; cookie ref. |
| Ambassadeur | Referred ondernemer koopt tokens. | Ambassadeurcommissie tokens ~15% binnen window; drempel 50 / +1% / admin-max. |
| Ambassadeur | Open `/partner/AM-code`. | AM-code **niet** als partner-SM; generieke partner of ignore — werven-pad is leidend. |
| Ambassadeur | Open `/salesmanager/*`, `/admin/*`, `/employer/tokens`. | 403. |
| Ambassadeur | Consent-reaccept + AVG export (payouts/ledger). | Blocking consent; masked IBAN in export/UI. |


---

## 10. Admin

Account: `admin@jobsy.local`. Bottom-nav: Home · Kaart · Vacatures · Financieel · Bedrijven · Settings. Settings-subnav bevat extra modules. Tokenchip niet de employer-wallet (chip hidden of `/home`). `/admin` en `/admin` → `/home`. `/admin/launch` is spec, **niet geïmplementeerd**.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Admin | Login → `/home` AdminHomePanel. | Platform-KPI’s, periode-tabs, Top/Flop, drilldowns. |
| Admin | `/admin` en `/admin`. | Redirect `/home`. |
| Admin | Elke bottom-nav: Home, `/`, `/admin/vacatures`, `/admin/vacatures/ats`, `/admin/financien`, `/admin/organisaties`, `/admin/instellingen`. | Juiste pagina; ATS alleen voor Admin; Settings extra paths actief houden Settings-tab. |
| Admin | PageShell **← Beheer** op een admin-pagina. | `/home`. |
| Admin | Home: elke metric-tegel + drilldown + overview-links (logging, companies, API keys, users, tokenlog, vacancies). | DrilldownGrid; overview landt op module. |
| Admin | Home Top/Flop vacatureklik + load-fout + lege drilldown. | Detail of error/empty; KPI’s blijven. |
| Admin | Settings-subnav: klik **elk** item (Settings, CNAMEs, Company, About, Marketing flyer, Masterdata, Vacaturecategorieën, Opleidingen, Exclusivity, Integraties, Mail test, API keys, Notifications, Users, Logging, Feedback, Wages). | Elke module laadt; active state. Pills wrappen zodat rechter items klikbaar blijven. |
| Admin | Bedrijven: zoek + filter Employer/Intermediary. | Client filter. |
| Admin | Bedrijven: links users / vacancies / tokenlog / sales-managers. | Query-prefill op doelpagina. |
| Admin | Bedrijven: **+ Tokens** GrantTokensDialog: amount 0 / leeg note / 0.4 / 1001. | Validatie 0.5–1000 + verplichte note. |
| Admin | Grant: geldig bedrag+note **Goodwill toekennen**. | Saldo omhoog; Grant-log; dialog dicht. |
| Admin | Grant: Annuleren / API-fout. | Geen bijschrijving / melding. |
| Admin | Bedrijven: KVK zoeken + **Toevoegen** vrije vestiging. | Company registered. |
| Admin | KVK toevoegen die al in gebruik is. | Disabled/fout; geen dubbele eigenaar-PII. |
| Admin | KVK leeg stub / register fail. | Melding. |
| Admin | Users: zoek, rol-filter, company-type, early-adapter checkbox, `?companyId=`. | Read-only tabel; empty ‘Geen gebruikers’. |
| Admin | Users: klikken om rol te wijzigen in UI. | Geen inline privilege-escalatie (read-only). |
| Admin | Vacancies admin: zoek, sort start/eind, metric-kolom, titel-link, dubbelklik, menu **Bekijken / Verlengen / Deactiveren** (alleen Active). | Acties; Archived zonder extend/deactiveren-menu volgens UI. |
| Admin | Vacancies: extend/deactivate API-fout / lege lijst. | Melding/empty. |
| Admin | Finance: tabs/links KPI’s, Tokenlog, token-finance, tokens, sales, sales-managers, ambassadeurs. | Navigatie klopt. |
| Admin | Finance: periode-tabs + KPI-tegels drilldown. | tokens_balance/purchased/spent, pushboms, extensions. |
| Admin | Finance tokenlog: zoek + Enter/zoekknop. | Gefilterd; **geen plaintext e-mail**; geen full IBAN. |
| Admin | Finance KPI/log errors. | Error states. |
| Admin | `/admin/financien/goodwill` Goodwill: zoek bedrijf + Grant dialog + sublinks. | Zelfde grant-rules. |
| Admin | Token-finance tabs: Aankopen, Inkoop/SM, Goodwill, BTW-buffer, BTW-aangiftes. | Tabellen per tab. |
| Admin | Token-finance: jaar/kwartaal filter + **Vernieuwen**. | Herlaadt. |
| Admin | Export CSV aankopen/goodwill. | CSV-download; fail → melding. |
| Admin | Per-rij PDF. | PDF of fout. |
| Admin | BTW-aangifte wizard: periode, preview, **Genereer** / **Annuleren**. | Aangifte; Annuleren geen write. |
| Admin | Wizard als periode al declared / geen open lines. | Genereer disabled. |
| Admin | Sales `/admin/financien/prijzen`: sublinks finance/sales/sales-managers/**Partnerpagina**. | Partner publieke pagina. |
| Admin | Sales: €/token, carousel/pulse, dagen, start-highlight bonus **Opslaan**. | Settings persistent. |
| Admin | Sales: SM direct%, indirect%, duur dagen Opslaan. | Commissie-rules wijzigen voor nieuwe settlements. |
| Admin | Sales: per vacaturetype cost/active Opslaan. | Publish-kost volgt categorie/type. |
| Admin | Pakketten: velden + Active + Opslaan + Delete + **+ Pakket**. | CRUD; ongeldige prijs/tokens validatie. |
| Admin | Sales load/save errors. | Meldingen. |
| Admin | Sales-managers: invite tier-0 naam+e-mail **Uitnodigen**. | Account/pending; Dev temp password mogelijk. |
| Admin | Invite ongeldig e-mail / leeg. | Validatie. |
| Admin | Pending referral **Goedkeuren**. | SM provisioned (tier-1). |
| Admin | Pending **Afwijzen**. | Reden ‘Afgewezen door admin’; SM ziet reason. |
| Admin | SM-lijst rij → detail suppliers read-only. | Geen PII-leak buiten scope. |
| Admin | Detail factuur **Markeer betaald** (Issued). | Status Paid; niet-Issued knop weg. |
| Admin | Lege pending / API-fout approve. | Empty/melding. |
| Admin | Ambassadeurs: drempel/#/%/max **Opslaan**. | 50/+1%/max volgens defaults overschrijfbaar. |
| Admin | Ambassadeur uitnodigen. | Account; Dev temp password mogelijk. |
| Admin | Override % **Set** / **Clear**. | Individuele commissie; clear terug naar formule. |
| Admin | Ongeldige override (boven max / negatief). | Validatie. |
| Admin | Settings: **Vernieuwen** integratie-tiles. | Ping-status kleuren. |
| Admin | Settings shortcuts Mail test + CNAMEs. | Nav. |
| Admin | Platform features: AI-moderation, authenticator stub, expose activation links, public base URL, inactive days, session timeout, free-publish-until, **Promo uitzetten**, Opslaan. | Flags persistent; session timeout clamp 5–480. |
| Admin | Expose activation links **aan** buiten bewustzijn. | Alleen Development-intentie; check dat prod-flag uit blijft in prod-config (review). |
| Admin | Token packs prijs/active Opslaan. | Koop-UI volgt. |
| Admin | Spend costs per reden Opslaan. | Publish/Highlight/PushBom/Extend kost. |
| Admin | PushBom radius/max travel Opslaan; tier Min/Max/Tokens/Active Opslaan; Delete; **+ Tier**. | CRUD; overlapping tiers validatie of acceptatie volgens code. |
| Admin | Early adapter naam/grant/discount/active Opslaan. | Early-adapter logica. |
| Admin | Integraties-pagina: elke tile expand. | Secret fields masked. |
| Admin | Tile: **i** help + docs-link. | Help; externe docs indien URL. |
| Admin | Tile: **Save** geldige secrets. | Encrypted via Data Protection; UI masked na save. |
| Admin | Tile: **Test verbinding** success/fail. | Groen/rood + LastPingMessage; geen secret in fout. |
| Admin | Tile: **Secrets wissen** / **Omgeving opnieuw gebruiken**. | Secrets weg / env fallback. |
| Admin | Mail-tile: test-to + **Stuur testmail**. | OK of SMTP-fout. |
| Admin | Mail-test pagina: **Send all** + per template **Send one** leeg/ongeldig/geldig To. | Resultaat OK/error per template; rate/fout netjes. |
| Admin | API-keys: zoek, status All/Active/Inactive, **Deactiveren** (alleen active). | Inactive; empty ‘Geen API-keys’. |
| Admin | Deactiveren al inactive. | Knop weg. |
| Admin | Feedback: type/status Filter, lege lijst. | Filtert; empty. |
| Admin | Feedback: **Prompt** dialog — screenshot (admin-only), prompt edit, review-checkbox, **Start** zonder ack. | Start geblokkeerd. |
| Admin | Prompt Start mét review, status niet Launched/Finished. | Launch; PR-link; Refresh PR; Close. |
| Admin | Prompt locked Launched/Finished. | Start geblokkeerd. |
| Admin | Feedback **Mark resolved**. | Status resolved; screenshot blijft tot retentie/forget. |
| Admin | Logging: level, category, from/to, Filter, `?level=Error`. | Geen plaintext e-mails in messages; empty ‘Geen logs’. |
| Admin | CNAMEs: **?** help-panel checklist DNS/Render/Entra/Mollie, sluiten / Begrepen. | Panel togglen. |
| Admin | CNAME: Vernieuwen; form hostname/display/slogan/adres-autocomplete (**Wis**/suggesties)/background/Active **Save** / **Cancel**. | Host opgeslagen; Cancel reset. |
| Admin | CNAME list **Edit** / **Delete**. | Update/delete; fouten getoond. |
| Admin | CNAME: lege hostname / geen suggesties. | Validatie / lege suggesties. |
| Admin | Company settings: velden + **gemaskeerd Knab BTW-IBAN**; Save; IBAN ongewijzigd laten vs nieuwe full IBAN. | Masked display; full alleen server-side na wijziging. |
| Admin | About: title/lead/body toolbar H2/B/I/List/Link/Section **Save** + preview + link `/wie-zijn-wij`. | HTML gesaneerd (geen script); publieke pagina updated. |
| Admin | Marketing flyer: alle copy-velden, **Download PDF**, **Reset**, **Save**. | PDF; Reset herstelt defaults; Save persistent. |
| Admin | Masterdata: elke categorie-tab; item Value/Label/Sort/Active/ShowOnCandidate/ShowOnVacancy **Save** / **Delete** / Add. | Keuzelijsten in create/profile volgen; delete soft/blocked indien in gebruik volgens code. |
| Admin | Vacancy categories: name/color/publish tokens/sort/Active/Always free/Highlight(+tokens)/PushBom(+tokens of leeg=range)/map filter/legend/extra fields **Save** / **Delete** / Add. | Kaartlegenda + create-dropdown + tokenlogica volgen; naam verplicht; delete mag soft-deactivate. |
| Admin | Categorie slug highlight intern. | Niet als publieke filtercategorie ‘highlight’. |
| Admin | Exclusivity: name/domain/regex/sort/educations/Active/Open-for-all Save/Delete/Add. | Delete geblokkeerd voor open-optie; apply-gate gebruikt domain/regex. |
| Admin | Wages: per rate HourlyRate Save + **Halfjaarlijkse WML-update (stub)**. | Tarieven updated; stub-actie bevestigt/no-op volgens implementatie. |
| Admin | `/admin/vacatures` en `/admin/content/emails`. | Placeholder ‘Nog niet beschikbaar’; geen crash. |
| Admin | `/admin/launch`. | 404 of niet in nav (spec ontbreekt in UI) — documenteer als known gap. |
| Admin | Banenkaart als admin + Mijn vacatures indien getoond. | Platformbreed of verborgen volgens rol-check. |
| Admin | Vacature lifecycle via employer-lijst `/employer/vacancies` (Authorize bevat Admin). | Manage+Approve mogelijk; tenant-scope admin-override volgens policy. |
| Admin | Applicants `/branch/applicants` als Admin. | React toegestaan; PII pas na Accept; audit/scope niet lekken over alle kandidaten onnodig. |
| Admin | Open `/tokens/checkout-return` als Admin. | Authorize toestaat; zonder payment zinloze fout + retry. |
| Admin | Create vacancy `/branch/vacancies/new` als Admin. | Authorize **zonder** Admin — 403 (alleen BM/EM/Intermediary). |
| Admin | Organization hub `/employer/organization`. | 403 (alleen EM). |
| Admin | Intermediary team / salesmanager invoices / ambassadeur finance. | 403. |
| Admin | Demo-header-auth zonder DevelopmentAuthSecret buiten Dev. | 401/fail-closed. |
| Admin | PlatformLogs zoeken op een bekend e-mailadres in plaintext. | Geen treffers; alleen geredigeerd. |
| Admin | Grant tokens note met PII. | Opgeslagen in ledger; vermijd e-mail in note (procesregel). |
| Admin | Consent-reaccept. | Blocking voor admin-account bij version bump. |
| Admin | AVG-export eigen admin-user. | Minimale PII; geen hele platformdump via `/privacy/data`. |
| Admin | How-to `/hoe-werkt-lobsy` / `/candidate/hoe-werkt-lobsy`. | Beide zonder Admin: employer-how-to = 403; kandidaat-how-to is sinds carrière 05 **Candidate-only** → 403. Admin heeft geen how-to-link in het accountmenu. |
| Admin | Feedback widget + assistent op admin-pagina. | Werkt; feedback meta rol Admin. |
| Admin | Session timeout setting op 5 min: idle. | Herlogin session-expired. |
| Admin | Integratie-secret in repo/appsettings committen (review). | Mag niet; secrets via Data Protection / env. |


---

## 11. Kruisrol-autorisatie (unhappy, elke verboden URL)

Herhaal per actor. Verwacht overal: login-challenge (anoniem) of **403 / `/access-denied` / redirect `/home` zonder data**. Geen JSON-PII in error bodies.

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Kandidaat | Open `/admin/instellingen`, `/admin/gebruikers`, `/admin/beveiliging/systeemlogs`, `/admin/financien/uitbetalingen`, `/employer/users`, `/employer/organization`, `/branch/applicants`, `/salesmanager/toolkit`, `/ambassadeur/toolkit`. | Geen toegang. |
| Filiaalmanager | Open `/admin/organisaties`, `/employer/users`, `/employer/regions`, `/intermediary/team`, `/salesmanager/invoices`, `/ambassadeur/finance`, `/regional/tokens` allocate POST. | Geen toegang / geen allocate. |
| Regiomanager | Open `/branch/vacancies/new`, `/employer/users`, `/admin/vacatures/categorieen?tab=salaris`, `/employer/csv-import`, applicants **Accept**-API, tokens **kopen**-API. | 403. |
| Bedrijfsmanager | Open `/admin/financien/prijzen`, `/admin/instellingen/integraties?tab=api`, `/intermediary` (clients dashboard), `/salesmanager/referrals`. | 403. |
| Intermediair | Open `/employer/organization`, `/admin/financien`, `/salesmanager/onboarding`, approve-publish. | 403. |
| Salesmanager | Open `/employer/tokens`, `/branch/applicants`, `/admin/gebruikers/sales`, `/candidate/liked` (authorize candidate liked mag AllowAnonymous gate — niet de data van anderen). | 403 op employer/admin; liked toont eigen/geen andermans likes. |
| Ambassadeur | Open `/admin/gebruikers/sales?tab=ambassadeurs`, `/salesmanager/referrals`, `/employer/vacancies`. | 403. |
| Admin | Als user A data van user B opvragen via gewijzigde IDs (vacancy/application/export). | Alleen platform-scope waar bedoeld; privacy-export blijft **eigen** data; application-PDF zonder PiiRevealed = 403. |
| Gast | IDOR: `/api/applications/{id}/cv`, `/api/privacy/export`, `/api/tokens/grant`. | 401. |
| Filiaalmanager | IDOR: applicants/CV van andere companyId. | 403; geen PII. |
| Intermediair | IDOR: vacancy muteren van niet-gekoppelde opdrachtgever (`IntermediaryCompanyId`). | 403. |
| Bedrijfsmanager | IDOR: `/employer/users` van andere org. | 403/lege lijst. |
| Salesmanager | IDOR: factuur-PDF van andere SM. | 403. |
| Ambassadeur | IDOR: finance ledger andere AM. | 403. |
| Kandidaat | IDOR: `/candidate/profile` via andere user-id (indien query). | Alleen eigen profiel; geen parameter-override. |
| Alle werkgeverrollen | Pre-accept application JSON bevat email/phone/address/full name. | Mag niet; alleen screeningvelden. |
| Alle rollen | Response headers CSP/HSTS/X-Content-Type-Options/X-Frame-Options/Referrer-Policy controleren op `/` en `/login`. | Headers aanwezig (HSTS buiten Dev). |
| Alle rollen | Iframe-embed van `/login` of `/`. | X-Frame-Options DENY / CSP frame-ancestors blokkeert clickjacking. |


---

## 12. Gedeelde dialogen, betalingen, matching & AVG-randen

Voer uit met de rol die de dialoog daadwerkelijk ziet (werkgever voor publish/top-up; kandidaat voor apply/share; non-candidate voor consent).

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|--------------------|
| Filiaalmanager / Bedrijfsmanager / Intermediair | TokenTopUpDialog: kies exact-match pack vs bulkapakket, start Mollie, voltooi. | Tokens bij + oorspronkelijke actie (publish/highlight/PushBom/extend) automatisch. |
| Filiaalmanager / Bedrijfsmanager / Intermediair | TokenTopUpDialog sluiten zonder betalen. | Geen spend; originele actie niet uitgevoerd (draft blijft draft). |
| Filiaalmanager / Bedrijfsmanager / Intermediair | PushBomConfirmDialog: Annuleren na preview. | Geen send/spend. |
| Filiaalmanager / Bedrijfsmanager / Intermediair | PushBom terwijl 0 OpenForWork in radius. | Disabled/melding. |
| Filiaalmanager / Bedrijfsmanager / Intermediair | Categorie Always-free / gratis-tot-datum. | Publish zonder debit of 0-kost; daarna wél tokens. |
| Kandidaat | ShareModal elk van de 8 kanalen + sluiten + kopieer twee keer. | Geen dubbele crash; tweede copy OK. |
| Gast / Kandidaat | DirectContactModal vóór sollicitatie. | Niet getoond. |
| Kandidaat | DirectContactModal ná sollicitatie zonder kanalen werkgever. | Niet getoond of leeg sluiten. |
| Non-kandidaat | ConsentReaccept: links Privacy / Voorwaarden / Gebruik in de dialog. | Pagina’s open; dialog blijft verplicht tot Akkoord. |
| Non-kandidaat | POST accept-consent met vervalste lagere ConsentVersion in body. | Server zet `PrivacyConstants.CurrentConsentVersion`; bump niet te omzeilen. |
| Kandidaat | Apply zonder OTP maar met verdachte client `EmailVerified=true`. | Server negeert; sollicitatie niet verified tot echte code. |
| Werkgever | Dashboard counts inclusief unverified applications. | Tellen **niet**; alleen `EmailVerifiedAt != null`. |
| Admin | Unsubscribe-log zoeken: free-text ReasonOther. | Niet gelogd; wel reden-code. |
| Kandidaat | Na withdraw: werkgever probeert oude CV-link. | 404/403; bytes gewist. |
| Alle rollen | Feedback screenshot GET als non-admin. | 403; niet in list-API. |
| Gast | Feedback POST zonder consent/analytics verwarring. | Feedback mag; analytics alleen na cookie-accept. |
| Salesmanager / Ambassadeur | Payout UI toont IBAN NL00BANK0123456789 voluit. | Fail — moet `NL00****6789`-stijl mask zijn. |
| Admin | Company VAT IBAN field prefill. | Masked; placeholder om ongewijzigd te laten. |
| Alle rollen | Lobsy-assistent stuurt naar `/gebruiksvoorwaarden`. | Legal page; sessie blijft. |
| Filiaalmanager | PublishOptionsDialog PushBom vink + daarna tokens tekort → top-up → return. | Flags bewaard; PushBom gaat alsnog de deur uit. |
| Bedrijfsmanager | Twee tabbladen: allocate in A, kopen in B, beide submit. | Geen negatief; optimistic concurrency/fout. |
| Kandidaat | Twee tabbladen dubbel OTP bevestigen. | Eén sollicitatie; tweede idempotent/fout al aangevraagd. |
| Gast | Registratie dubbel submit (double-click). | Eén registratie; busy disabled button. |
| Alle rollen | Taal wisselen midden in een open dialog (publish/feedback/login). | Dialog blijft zinvol vertaald of sluit netjes; geen lost submit. |
| Kandidaat | Profiel opslaan tijdens How-to primary click parallel. | Geen corrupte profile; errors zichtbaar. |
| Admin | Save settings + direct tegengestelde waarde in tweede tab. | Last-write-wins of conflict; geen half JSON. |
| Filiaalmanager | Vacature deactiveren die open applications heeft. | Applications blijven historisch; kaart weg; PII-regels ongewijzigd. |
| Bedrijfsmanager | Match + close vacancy terwijl tweede manager Invite klikt. | Eén winner; andere fout/stale. |
| Regiomanager | Flyer downloaden voor vestiging buiten regio. | Niet in dropdown / 403. |
| Intermediair | PushBom op client-vacature. | Bereik t.o.v. vacaturelocatie; spend van intermediair-saldo. |
| Admin | WML-update stub tijdens open vacatures met WML-tabel. | Bestaande vacatures volgen tabelregels; geen mass-corrupt. |
| Gast | Teaser WhatsApp + Register + Login + Meer over Lobsy + kaart-CTA (alle knoppen). | Elke CTA juiste bestemming; UTM blijft in eerste hop waar relevant. |
| Gast | Partnerpagina tweede register-link onderaan. | Zelfde `/register` (+ ref indien code). |
| Kandidaat | Liked subnav exact **Geliked** en **Gedeeld** aanklikken (heen en weer). | Active tab; data wisselt. |
| Bedrijfsmanager | Organization subnav alle 7 modules heen-en-weer. | Geen stale form submit over modules. |
| Admin | Finance sublinks alle 6 doelen. | Landen op finance/tokens/token-finance/sales/SM/AM. |
| Salesmanager | Bottom-nav 6 items inclusief How-to twee keer rondklikken. | Geen lost state; onboarding-gate blijft tot afgerond. |
| Ambassadeur | Bottom-nav 5 items rondklikken. | Zelfde. |
| Filiaalmanager | Bottom-nav 8 items (incl. takeovers als inbox vol) rondklikken. | Takeovers verdwijnt na legen inbox na refresh. |
| Kandidaat | Bottom-nav 5 items rondklikken. | How-to candidate-path niet employer-path. |
| Admin | Bottom-nav 6 items + daarna settings-subnav volledige ronde. | Geen mixed-in employer-nav. |
| Alle rollen | Open `/wie-zijn-wij` na Admin About-save met XSS-poging in body. | Script niet uitgevoerd (sanitized). |
| Gast | Company public page List + Map + back-to-map + logo. | Alle drie de controls. |
| Gast | Vacaturedetail alle zichtbare knoppen in volgorde: terug, like, share, bedrijf, vervoer, route, street view, video, apply. | Elke control reageert zoals gast-sectie. |
| Kandidaat | Zelfde detail-knoppen plus mock interview plus apply-stappen plus direct contact. | Volledige happy path + één abort per stap (sluiten/annuleren). |
| Kandidaat | Apply-stap Profiel-checklist CTA, daarna terug met returnUrl. | Landt terug op vacature apply-flow. |
| Filiaalmanager | RowActionsMenu openen en **elk** item voor Draft, Active, PendingApproval, Archived (voor zover zichtbaar). | Geen Approve; overige acties per status. |
| Bedrijfsmanager | RowActionsMenu inclusief Approve op PendingApproval. | Approve zichtbaar en werkend. |
| Regiomanager | RowActionsMenu. | Alleen View (en metrics); geen mutatie-items. |
| Admin | Admin-vacancies menu View/Extend/Deactivate + employer-vacancies Approve indien gebruikt. | Platformacties slagen of tonen API-fout. |
| Kandidaat | Unsubscribe reden-dropdown elke waarde + ‘Anders’ textarea. | Anders vereist tekst of mag leeg volgens validatie; code-send werkt. |
| Kandidaat | Profiel ervaring/opleiding/certificaat/recensie: Add, Save, Edit, Delete (elk één keer). | CRUD compleet. |
| Bedrijfsmanager | Users: open edit, wijzig niets, sluit/annuleer. | Geen write. |
| Bedrijfsmanager | Regions: open create, Cancel. | Geen regio extra. |
| Admin | CNAME Add, Cancel; Category Add, Cancel; Pack + Pakket, Cancel/Delete nieuw. | Geen weesrecords of netjes rollback. |
| Admin | GrantTokensDialog openen vanaf Companies én vanaf `/admin/financien/goodwill`. | Zelfde validatie/gedrag. |
| Admin | Integration tile **elke** integratie (KVK, Mollie, Mail, OpenAI, Entra, Google, Cursor webhook, …) Save+Test+Clear. | Ping per stuk; fail-closed zonder key. |
| Filiaalmanager / Bedrijfsmanager | `/tokens/checkout-return` link **Terug naar tokens** na fout. | `/employer/tokens` (BM-wallet mag alias zijn; BM primair `/branch/tokens` — volg zichtbare href). |
| Kandidaat | Notification action-url naar withdraw-others / set-unavailable. | Bevestigingspagina’s met Ja/Nee. |
| Alle ingelogde rollen | Notificatie zonder DeepLink (alleen tekst). | Mark read; geen navigatiefout. |
| Gast | Login Microsoft/Google enabled: start OIDC en sluit popup/back. | Geen orphan cookie-login; kan lokaal wachtwoord proberen. |
| Gast | Register wizard **Terug** op elke stap 2–4. | Vorige stap; ingevulde KVK blijft. |
| Gast | Register: telefoon ongeldig / e-mail ongeldig. | Validatie. |
| Gast | Register: voorwaarden-links in contactstap. | Legal pages; wizard-state behouden. |
| Kandidaat | Open `/register` al ingelogd. | Wizard mag; of redirect home — geen tweede employer-account per ongeluk zonder bewuste flow. |
| Filiaalmanager | Open `/login` al ingelogd. | Naar home of login-modal dismiss naar kaart volgens huidige auth-middleware. |
| Alle rollen | Deep-link `/home/metrics/` zonder key / XSS in `label` query. | Geen HTML-injectie; veilige titel. |
| Bedrijfsmanager | CSV celebrate dialog: sluiten vs **Vacatures**. | Beide naar veilige staat; drafts zichtbaar in lijst. |
| Admin | Mail-test Send all met onbereikbare SMTP. | Alle templates error; UI blijft. |
| Admin | Feedback prompt Start terwijl Cursor-webhook secret ontbreekt (niet-Dev). | Fail-closed; geen silent success. |
| Gast | Crawl/public map: UI toont geen interne IDs-leak in zichtbare copy; view-source vacaturelijst geen e-mail. | Geen PII in publieke markup. |
| Kandidaat | Lobsy-CV preview bevat geen werkgever-only interne notities. | Alleen eigen profielvelden + motivatie. |
| Werkgever | Na Accept: beide downloads; na Withdraw dezelfde IDs. | Tweede keer 403/leeg. |
| Admin | Early-adapter user + grant-job (indien hosted service). | Maandelijkse grant volgens settings of zichtbaar in tokenlog. |
| Admin | Data-retention: geen actie in UI maar controleer dat logging-pagina oude gepurgéde events niet toont na retentie. | Geen oneindige PII in logs. |
| Filiaalmanager | HighlightVacancyCarousel op publieke kaart toont eigen highlight na aankoop. | Carousel bevat vacature; gast ziet hem ook. |
| Kandidaat | OpenForWork uit + werkgever PushBom. | Niet in PushBom-bereik. |
| Kandidaat | OpenForWork aan, buiten radius/reistijd. | Niet in bereik; binnen wel. |
| Intermediair | Publieke kaart: uitzendvacature pin + ‘Aangeboden door’. | Geen verborgen opdrachtgever als hide-flag aan. |
| Gast | 65+ filter toont flagged reguliere vacatures + 65+ categorie; low-match demo-vacature niet. | Filterstrictheid volgens discover-API. |
| Kandidaat | Match-breakdown modal sluiten met overlay/Escape/knop. | Focus terug; solliciteren nog mogelijk. |
| Filiaalmanager | Create-vacancy rich-text **Link** met `javascript:` URL. | Gesaneerd of geblokkeerd. |
| Admin | About-page link-tool `javascript:` / img onerror. | Sanitized op `/wie-zijn-wij`. |
| Alle rollen | Language Arabic: bottom-nav, dialogs, map controls nog klikbaar. | RTL layout zonder overlapping die knoppen onbereikbaar maakt. |
| Gast | `/banen` bookmark na login. | `/banen` → 301 `/banenkaart`; post-login `/`/`/banen` → `/home`. |
| Kandidaat | Vacature met video ontbreekt vs aanwezig. | Knop alleen indien URL. |
| Kandidaat | Vacature zonder Street View/route mogelijk (geen coördinaten). | Foutmelding i.p.v. dode knop-crash. |
| Bedrijfsmanager | Invite BM op vestiging + login als die user (mail-link stub). | Role BranchManager scoped; ziet niet hele org-users. |
| Bedrijfsmanager | Invite RM + login. | Ziet regio-vestigingen; geen publish. |
| Admin | Invite SM tier-0 + login + onboarding. | CanRecruit true; referrals-form zichtbaar. |
| Admin | Approve SM-referral + login als tier-1. | Referrals-form **niet**; tracking wel. |
| Admin | Invite ambassadeur + onboarding + toolkit flyers. | AM-code; beide flyers. |
| Gast | Claim occupied establishment + eigenaar (BM) takeover **afwijzen**. | Claimant krijgt geen toegang; vestiging blijft eigenaar. |
| Gast | Claim + eigenaar **goedkeuren**. | Org-merge volgens takeover-rules; e-mailverificatie vereist vóór approve. |
| Filiaalmanager | Takeovers-pagina zonder items via directe URL. | Empty-state; nav-item hidden. |
| Kandidaat | Hoe-werkt primary klik zonder netwerk. | Melding; navigatie naar kaart mag als in code catch. |
| Alle ingelogde rollen | Feedback type wisselen Bug→Error→Feature vóór submit. | Juiste type opgeslagen in admin-lijst. |
| Admin | Feedback filters combinatie type+status geen hits. | Empty. |
| Admin | Logging from > to datum. | Leeg of validatie; geen 500. |
| Admin | CNAME address autocomplete kies suggestie vs Wis. | Veld gevuld / leeg. |
| Admin | Vacancy category PushBom tokens leeg laten. | Range-price uit PushBom-tiers. |
| Admin | Vacancy category Always free + toch publish tokens > 0. | Free wint of cost volgens implementatie — vastleggen wat UI/API doet. |
| Filiaalmanager | Publish incomplete draft (IsIncompleteDraft). | Geen Publiceren-knop. |
| Filiaalmanager | Dupliceren incomplete draft. | Geen Duplicate-knop. |
| Kandidaat | Applications Intrekken op reeds Withdrawn. | Knop weg / fout. |
| Kandidaat | Applications read-only als werkgever met claim (niet kandidaat-primary). | Lead read-only; geen Intrekken — dit met een dual-role user. |
| Regiomanager | Tokenchip vs ontbrekende ‘Mijn tokens’ in bottom-nav. | Chip gaat naar `/employer/tokens`; nav heeft geen Tokens-item (by design). |
| Salesmanager | How-to partnerlink zonder trackingcode. | Valt terug op `/salesmanager/toolkit`. |
| Ambassadeur | How-to wervenlink zonder code. | `/ambassadeur/toolkit`. |
| Gast | Open `/westland` in TeaserLayout: header Registreren + Inloggen + brand `/westland`. | Geen MainLayout-bottom-nav. |
| Gast | Na van teaser naar `/` : MainLayout chrome (footer, feedback, assistant, cookies). | Terug standaard chrome. |
| Kandidaat | Metric tile dubbelklik/spam. | Eén drilldown-load; disabled tijdens loading. |
| Bedrijfsmanager | Allocate spam-click. | Busy/disabled; één allocation. |
| Admin | Grant spam-click. | Eén grant of idempotente fout. |
| Kandidaat | Apply submit spam-click tijdens OTP verify. | Eén application. |
| Gast | Register search spam-click. | Eén lookup; busy state. |

## 13. Werkgever redesign (`/werkgever`) — BM / RM / VM

| Rol | Testscenario | Verwacht resultaat |
|-----|--------------|-------------------|
| Bedrijfsmanager | Dashboard `/werkgever` openen (1440 + 390). | h1 = Dashboard; KPI’s, Te doen, trechter; geen Engelse jargonlabels. |
| Bedrijfsmanager | Vacatures: tabs, filters, publicatieaanvraag goedkeuren. | Alleen BM keurt goed; uitlichten/pushbericht/verlengen in plain Dutch. |
| Bedrijfsmanager | Sollicitaties pipeline: accepteren → uitnodigen → aannemen. | Statuslabels Uitgenodigd / Aangenomen; PII per privacyfase. |
| Bedrijfsmanager | Organisatie: vestigingen tree + Team & rechten + één invite drawer. | Alleen BM nodigt uit; RM/VM hebben geen invite-UI. |
| Bedrijfsmanager | Tokens: saldo & kopen, verbruik toewijzen, mutaties, facturen. | Kopen + allocate werken; facturen zichtbaar. |
| Bedrijfsmanager | Kandidaatinzichten: gratis + unlock (tokens) + CSV. | Locked data niet in network; unlock toont expiry. |
| Regiomanager | Dashboard + Signalen + vacatures/sollicitaties/tokens/inzichten. | Alleen-lezen hint; acties disabled/403; geen kopen/unlock. |
| Vestigingsmanager | Dashboard scoped; vacatures/sollicitaties eigen vestiging; tokens aanvragen. | Geen kopen/facturen; publicatieaanvraag bij tekort; inzichten unlock alleen bij per-vestiging scope. |
| Alle drie | Legacy URL `/employer/vacancies` openen. | 301/redirect naar `/werkgever/vacatures`; geen oude hrefs in nav. |

---
