namespace Jobsy.Web.Localization;

/// <summary>
/// Legal document chrome and the "In het kort" summaries (public-pages 02–05).
/// The full legal text itself stays Dutch razor markup (D3); only chrome and summaries live here.
/// nl and en are final; pl / ro / ar are B1 drafts listed in <c>docs/i18n/public-pages-review.md</c>.
/// </summary>
public static class UiStringsLegal
{
    public static void MergeAll(
        Dictionary<string, string> nl, Dictionary<string, string> en,
        Dictionary<string, string> pl, Dictionary<string, string> ro,
        Dictionary<string, string> ar)
    {
        void Add(string key, string nlText, string enText, string plText, string roText, string arText)
        {
            nl[key] = nlText;
            en[key] = enText;
            pl[key] = plText;
            ro[key] = roText;
            ar[key] = arText;
        }

        // —— Document chrome ——
        Add("Legal.OfficialNote",
            "De Nederlandse tekst is de officiële versie. De blokken ‘In het kort’ staan in jouw taal (nl, en, pl, ro, ar).",
            "The Dutch text is the official version. The ‘In short’ blocks are in your language (nl, en, pl, ro, ar).",
            "Tekst niderlandzki jest wersją oficjalną. Bloki „W skrócie” są w twoim języku (nl, en, pl, ro, ar).",
            "Textul în neerlandeză este versiunea oficială. Casetele „Pe scurt” sunt în limba ta (nl, en, pl, ro, ar).",
            "النص الهولندي هو النسخة الرسمية. فقرات «باختصار» بلغتك (nl, en, pl, ro, ar).");
        Add("Legal.InShort",
            "In het kort",
            "In short",
            "W skrócie",
            "Pe scurt",
            "باختصار");
        Add("Legal.DutchText",
            "Nederlandse tekst (officieel):",
            "Dutch text (official):",
            "Tekst niderlandzki (oficjalny):",
            "Text în neerlandeză (oficial):",
            "النص الهولندي (الرسمي):");
        Add("Legal.TocTitle",
            "Op deze pagina",
            "On this page",
            "Na tej stronie",
            "Pe această pagină",
            "في هذه الصفحة");
        Add("Legal.TocMobile",
            "Inhoud ({0} onderdelen)",
            "Contents ({0} sections)",
            "Spis treści ({0} części)",
            "Cuprins ({0} secțiuni)",
            "المحتوى ({0} أقسام)");
        Add("Legal.Print",
            "Afdrukken of opslaan als pdf",
            "Print or save as pdf",
            "Wydrukuj lub zapisz jako pdf",
            "Printează sau salvează ca pdf",
            "اطبع أو احفظ كملف pdf");
        Add("Legal.VersionLine",
            "Versie {0} · geldig vanaf {1}",
            "Version {0} · in effect from {1}",
            "Wersja {0} · obowiązuje od {1}",
            "Versiunea {0} · valabilă de la {1}",
            "الإصدار {0} · سارٍ من {1}");
        Add("Legal.SummaryLanguages",
            "Samenvatting in 5 talen",
            "Summary in 5 languages",
            "Podsumowanie w 5 językach",
            "Rezumat în 5 limbi",
            "ملخص بخمس لغات");
        Add("Legal.Changes",
            "Wat is er veranderd?",
            "What has changed?",
            "Co się zmieniło?",
            "Ce s-a schimbat?",
            "ما الذي تغيّر؟");
        Add("Legal.MyData",
            "Mijn gegevens",
            "My data",
            "Moje dane",
            "Datele mele",
            "بياناتي");

        // —— Document hero copy ——
        Add("Legal.Eyebrow.Privacy",
            "Privacy",
            "Privacy",
            "Prywatność",
            "Confidențialitate",
            "الخصوصية");
        Add("Legal.Eyebrow.Terms",
            "Voorwaarden",
            "Terms",
            "Warunki",
            "Condiții",
            "الشروط");
        Add("Privacy.Doc.Lead",
            "Welke gegevens we gebruiken, waarom, en wat jouw rechten zijn. In gewone taal.",
            "Which data we use, why, and what your rights are. In plain language.",
            "Jakich danych używamy, dlaczego i jakie masz prawa. Prostym językiem.",
            "Ce date folosim, de ce și care sunt drepturile tale. În limbaj simplu.",
            "ما البيانات التي نستخدمها، ولماذا، وما هي حقوقك. بلغة بسيطة.");
        Add("Terms.Employer.Lead",
            "De afspraken tussen jouw bedrijf en Lobsy.",
            "The agreements between your company and Lobsy.",
            "Ustalenia między twoją firmą a Lobsy.",
            "Acordurile dintre firma ta și Lobsy.",
            "الاتفاقات بين شركتك و Lobsy.");
        Add("Terms.Candidate.Lead",
            "De afspraken als je Lobsy gebruikt om werk te vinden.",
            "The agreements when you use Lobsy to find work.",
            "Ustalenia, gdy używasz Lobsy do szukania pracy.",
            "Acordurile când folosești Lobsy ca să găsești de lucru.",
            "الاتفاقات عند استخدام Lobsy للبحث عن عمل.");

        // —— Identity card (02.6) ——
        Add("Legal.IdentityCard.Name",
            "Naam",
            "Name",
            "Nazwa",
            "Nume",
            "الاسم");
        Add("Legal.IdentityCard.Address",
            "Adres",
            "Address",
            "Adres",
            "Adresă",
            "العنوان");
        Add("Legal.IdentityCard.PostalAddress",
            "Postadres",
            "Postal address",
            "Adres do korespondencji",
            "Adresă poștală",
            "عنوان البريد");
        Add("Legal.IdentityCard.Phone",
            "Telefoon",
            "Phone",
            "Telefon",
            "Telefon",
            "الهاتف");
        Add("Legal.IdentityCard.Kvk",
            "KvK",
            "KvK (Dutch trade register)",
            "KvK (niderlandzki rejestr firm)",
            "KvK (registrul comerțului din Țările de Jos)",
            "رقم السجل التجاري (KvK)");
        Add("Legal.IdentityCard.Vat",
            "Btw-nummer",
            "VAT number",
            "Numer VAT",
            "Număr TVA",
            "رقم ضريبة القيمة المضافة");
        Add("Legal.IdentityCard.PrivacyQuestions",
            "Privacyvragen",
            "Privacy questions",
            "Pytania o prywatność",
            "Întrebări despre confidențialitate",
            "أسئلة الخصوصية");
        Add("Legal.IdentityCard.Contact",
            "Contact",
            "Contact",
            "Kontakt",
            "Contact",
            "جهة الاتصال");

        // —— Processor table (02.7) ——
        Add("Legal.Processors.Caption",
            "Partijen die voor ons werken (verwerkers):",
            "Parties that work for us (processors):",
            "Podmioty, które dla nas pracują (podmioty przetwarzające):",
            "Părțile care lucrează pentru noi (operatori împuterniciți):",
            "الجهات التي تعمل لصالحنا (المعالِجون):");
        Add("Legal.Processors.Party",
            "Partij",
            "Party",
            "Podmiot",
            "Parte",
            "الجهة");
        Add("Legal.Processors.Where",
            "Waar",
            "Where",
            "Gdzie",
            "Unde",
            "المكان");
        Add("Legal.Processors.Purpose",
            "Waarvoor",
            "What for",
            "Po co",
            "Pentru ce",
            "الغرض");
        Add("Legal.Processors.Data",
            "Welke gegevens",
            "Which data",
            "Jakie dane",
            "Ce date",
            "ما البيانات");
        Add("Legal.Processors.Basis",
            "Grondslag doorgifte",
            "Transfer basis",
            "Podstawa przekazania",
            "Baza transferului",
            "أساس النقل");
        Add("Legal.Processors.Planned",
            "vanaf de start van deze functie",
            "from the start of this feature",
            "od uruchomienia tej funkcji",
            "de la lansarea acestei funcții",
            "من بداية هذه الميزة");
        Add("Legal.Transfer.Eu",
            "Binnen de EU",
            "Inside the EU",
            "W obrębie UE",
            "În interiorul UE",
            "داخل الاتحاد الأوروبي");
        Add("Legal.Transfer.Dpf",
            "EU-VS Data Privacy Framework of standaardcontractbepalingen",
            "EU-US Data Privacy Framework or standard contractual clauses",
            "EU-US Data Privacy Framework albo standardowe klauzule umowne",
            "EU-US Data Privacy Framework sau clauze contractuale standard",
            "إطار خصوصية البيانات بين الاتحاد الأوروبي والولايات المتحدة أو الشروط التعاقدية النموذجية");
        Add("Legal.Transfer.Scc",
            "Standaardcontractbepalingen van de EU",
            "EU standard contractual clauses",
            "Standardowe klauzule umowne UE",
            "Clauzele contractuale standard ale UE",
            "الشروط التعاقدية النموذجية للاتحاد الأوروبي");
        Add("Legal.Transfer.Adequacy",
            "Adequaatheidsbesluit van de EU",
            "EU adequacy decision",
            "Decyzja UE o odpowiednim stopniu ochrony",
            "Decizia UE privind caracterul adecvat",
            "قرار الكفاية الصادر عن الاتحاد الأوروبي");
        Add("Legal.Processors.TransferNote",
            "Buiten de EU gebruiken we het EU-VS Data Privacy Framework of de standaardcontractbepalingen van de EU.",
            "Outside the EU we use the EU-US Data Privacy Framework or the EU standard contractual clauses.",
            "Poza UE korzystamy z ram EU-US Data Privacy Framework albo standardowych klauzul umownych UE.",
            "În afara UE folosim EU-US Data Privacy Framework sau clauzele contractuale standard ale UE.",
            "خارج الاتحاد الأوروبي نستخدم إطار خصوصية البيانات بين الاتحاد الأوروبي والولايات المتحدة أو الشروط التعاقدية النموذجية للاتحاد.");

        MergeProcessorRows(Add);

        // —— Cookie table (03.2 §6) ——
        Add("Legal.Cookies.Name",
            "Naam",
            "Name",
            "Nazwa",
            "Nume",
            "الاسم");
        Add("Legal.Cookies.Why",
            "Waarvoor",
            "What for",
            "Po co",
            "Pentru ce",
            "الغرض");
        Add("Legal.Cookies.HowLong",
            "Hoe lang",
            "How long",
            "Jak długo",
            "Cât timp",
            "المدة");
        Add("Legal.Cookies.Needed",
            "Nodig?",
            "Needed?",
            "Konieczne?",
            "Necesar?",
            "ضروري؟");

        // —— Retention table (02.7) ——
        Add("Legal.Retention.What",
            "Wat",
            "What",
            "Co",
            "Ce",
            "ما");
        Add("Legal.Retention.HowLong",
            "Hoe lang",
            "How long",
            "Jak długo",
            "Cât timp",
            "المدة");
        Add("Legal.Retention.Caption",
            "De termijnen komen rechtstreeks uit de code, zodat deze pagina en het systeem gelijk blijven.",
            "The periods come straight from the code, so this page and the system stay in sync.",
            "Terminy pochodzą wprost z kodu, więc ta strona i system są zgodne.",
            "Termenele vin direct din cod, așa că pagina și sistemul rămân identice.",
            "المدد تأتي مباشرة من الكود، لذلك تبقى الصفحة والنظام متطابقين.");
        Add("Legal.Retention.UnverifiedApplication",
            "Onbevestigde sollicitaties",
            "Unconfirmed applications",
            "Niepotwierdzone zgłoszenia",
            "Candidaturi neconfirmate",
            "طلبات غير مؤكدة");
        Add("Legal.Retention.UnconfirmedRegistration",
            "Registratie zonder bevestigde code",
            "Registration without a confirmed code",
            "Rejestracja bez potwierdzonego kodu",
            "Înregistrare fără cod confirmat",
            "تسجيل بدون رمز مؤكد");
        Add("Legal.Retention.CancelledRegistration",
            "Geannuleerde registraties",
            "Cancelled registrations",
            "Anulowane rejestracje",
            "Înregistrări anulate",
            "تسجيلات ملغاة");
        Add("Legal.Retention.ActionLinks",
            "Eenmalige links en actiecodes",
            "One-time links and action codes",
            "Jednorazowe linki i kody akcji",
            "Linkuri unice și coduri de acțiune",
            "روابط لمرة واحدة ورموز الإجراءات");
        Add("Legal.Retention.SkillConfirmation",
            "Afgesloten verzoeken bewezen vaardigheden",
            "Closed skill confirmation requests",
            "Zamknięte prośby o potwierdzenie umiejętności",
            "Solicitări închise de confirmare a competențelor",
            "طلبات تأكيد المهارات المغلقة");
        Add("Legal.Retention.PlatformLogs",
            "Platformlogs en feedback-screenshots",
            "Platform logs and feedback screenshots",
            "Logi platformy i zrzuty ekranu z opinii",
            "Jurnalele platformei și capturile din feedback",
            "سجلات المنصة ولقطات الشاشة في الملاحظات");
        Add("Legal.Retention.Engagement",
            "Klik- en bezoekstatistieken en meldingen",
            "Click and visit statistics and notifications",
            "Statystyki kliknięć i wizyt oraz powiadomienia",
            "Statistici de clicuri și vizite și notificări",
            "إحصاءات النقر والزيارات والإشعارات");
        Add("Legal.Retention.AccessLog",
            "Log van wie jouw gegevens inzag",
            "Log of who viewed your data",
            "Rejestr osób, które zobaczyły twoje dane",
            "Jurnalul celor care ți-au văzut datele",
            "سجل من اطّلع على بياناتك");
        Add("Legal.Retention.SalesLinkClicks",
            "Dagtotalen van sales-linkklikken",
            "Daily totals of sales link clicks",
            "Dzienne sumy kliknięć linków sprzedażowych",
            "Totaluri zilnice ale clicurilor pe linkuri de vânzări",
            "الإجماليات اليومية لنقرات روابط المبيعات");
        Add("Legal.Retention.SalesManagerApplication",
            "Aanmeldingen als salesmanager",
            "Sales manager applications",
            "Zgłoszenia na opiekuna sprzedaży",
            "Candidaturi de manager de vânzări",
            "طلبات العمل كمدير مبيعات");
        Add("Legal.Retention.Invoices",
            "Facturen, commissies en uitbetalingen",
            "Invoices, commissions and payouts",
            "Faktury, prowizje i wypłaty",
            "Facturi, comisioane și plăți",
            "الفواتير والعمولات والمدفوعات");
        Add("Legal.Retention.AdminAudit",
            "Auditlog van beheeracties",
            "Audit log of admin actions",
            "Dziennik audytu działań administratora",
            "Jurnal de audit al acțiunilor de administrare",
            "سجل تدقيق إجراءات الإدارة");
        Add("Legal.Retention.ContentReports",
            "Meldingen over een vacature of bedrijfspagina (e-mail korter)",
            "Reports about a vacancy or company page (e-mail kept shorter)",
            "Zgłoszenia o ofercie lub stronie firmy (e-mail krócej)",
            "Raportări despre un job sau o pagină de firmă (e-mailul mai scurt)",
            "التبليغات عن وظيفة أو صفحة شركة (البريد لفترة أقصر)");
        Add("Legal.Retention.SchoolPupil",
            "School: leerlingcodes en uitslagen per klas",
            "School: pupil codes and class results",
            "Szkoła: kody uczniów i wyniki klasy",
            "Școală: coduri de elevi și rezultate pe clasă",
            "المدرسة: رموز التلاميذ ونتائج الصف");
        Add("Legal.Retention.Account",
            "Account, tests en uitslagen",
            "Account, tests and results",
            "Konto, testy i wyniki",
            "Cont, teste și rezultate",
            "الحساب والاختبارات والنتائج");

        // —— Change log (D16) ——
        Add("Legal.Change.Privacy.2026-10-09",
            "Nieuw in de lijst: PDOK (Kadaster, Nederland) en Nominatim (OpenStreetMap Foundation, Verenigd Koninkrijk) voor adressen. Kaarttegels van OpenFreeMap komen via Cloudflare. Pushmeldingen zijn versleuteld. Een routeknop opent Google Maps met je locatie, alleen als je klikt. Video’s van YouTube of Vimeo laden pas na een klik. Feedback die een beheerder start, stuurt je naam, een schermafbeelding en het pagina-adres naar Cursor en GitHub.",
            "New in the list: PDOK (Kadaster, Netherlands) and Nominatim (OpenStreetMap Foundation, United Kingdom) for addresses. OpenFreeMap map tiles come via Cloudflare. Push notifications are encrypted. A route button opens Google Maps with your location, only when you click. Videos from YouTube or Vimeo load only after a click. Feedback that an admin starts sends your name, a screenshot and the page address to Cursor and GitHub.",
            "Nowe na liście: PDOK (Kadaster, Holandia) i Nominatim (OpenStreetMap Foundation, Wielka Brytania) do adresów. Kafelki map OpenFreeMap idą przez Cloudflare. Powiadomienia push są zaszyfrowane. Przycisk trasy otwiera Google Maps z twoją lokalizacją, tylko po kliknięciu. Filmy z YouTube lub Vimeo ładują się dopiero po kliknięciu. Opinia, którą uruchamia administrator, wysyła twoje imię, zrzut ekranu i adres strony do Cursor i GitHub.",
            "Nou în listă: PDOK (Kadaster, Olanda) și Nominatim (OpenStreetMap Foundation, Regatul Unit) pentru adrese. Dalele de hartă OpenFreeMap vin prin Cloudflare. Notificările push sunt criptate. Un buton de rută deschide Google Maps cu locația ta, doar când apeși. Videoclipurile de pe YouTube sau Vimeo se încarcă doar după un clic. Feedbackul pornit de un administrator trimite numele tău, o captură de ecran și adresa paginii către Cursor și GitHub.",
            "جديد في القائمة: PDOK (Kadaster، هولندا) و Nominatim (مؤسسة OpenStreetMap، المملكة المتحدة) للعناوين. مربعات خريطة OpenFreeMap تمر عبر Cloudflare. إشعارات الدفع مشفّرة. زر المسار يفتح خرائط Google مع موقعك، فقط عند الضغط. فيديوهات YouTube أو Vimeo تُحمَّل فقط بعد الضغط. الملاحظات التي يبدأها مشرف ترسل اسمك ولقطة الشاشة وعنوان الصفحة إلى Cursor و GitHub.");
        Add("Legal.Change.Privacy.2026-10-08",
            "De zin over waar je gegevens staan komt uit de lijst. E-mail kan via Lettermint in Nederland, in de EU. OpenAI blijft buiten de EU. Bij Mistral zeggen we alleen bij het EU-adres dat de verwerking in de EU gebeurt. Bij het wereldwijde adres belooft Mistral geen plek. Account en facturen van Mistral kunnen buiten de EU staan.",
            "The sentence about where your data is comes from the list. E-mail can go through Lettermint in the Netherlands, in the EU. OpenAI stays outside the EU. For Mistral we say processing happens in the EU only with the EU address. With the global address Mistral promises no place. Mistral account and billing data can be handled outside the EU.",
            "Zdanie o tym, gdzie są twoje dane, pochodzi z listy. E-mail może iść przez Lettermint w Holandii, w UE. OpenAI zostaje poza UE. Przy Mistral piszemy, że przetwarzanie jest w UE, tylko przy adresie UE. Przy adresie globalnym Mistral nie obiecuje miejsca. Konto i faktury Mistral mogą być obsługiwane poza UE.",
            "Fraza despre unde sunt datele tale vine din listă. E-mailul poate merge prin Lettermint în Olanda, în UE. OpenAI rămâne în afara UE. La Mistral spunem că prelucrarea este în UE doar la adresa UE. La adresa globală Mistral nu promite un loc. Contul și facturile Mistral pot fi gestionate în afara UE.",
            "الجملة عن مكان بياناتك تأتي من القائمة. يمكن أن يمر البريد عبر Lettermint في هولندا، داخل الاتحاد الأوروبي. يبقى OpenAI خارج الاتحاد الأوروبي. بالنسبة إلى Mistral نقول إن المعالجة داخل الاتحاد الأوروبي فقط عند عنوان الاتحاد الأوروبي. عند العنوان العالمي لا تعد Mistral بمكان. قد تُعالَج بيانات الحساب والفواتير لدى Mistral خارج الاتحاد الأوروبي.");
        Add("Legal.Change.Privacy.2026-10-07",
            "De tekst over Mistral volgt het adres van de AI. Alleen bij het EU-adres zeggen we dat de verwerking in de EU gebeurt. Bij het wereldwijde adres belooft Mistral geen plek. Account en facturen van Mistral kunnen buiten de EU staan.",
            "The Mistral text follows the AI address. Only with the EU address do we say that processing happens in the EU. With the global address Mistral promises no place. Mistral account and billing data can be handled outside the EU.",
            "Tekst o Mistral zależy od adresu AI. Tylko przy adresie UE piszemy, że przetwarzanie odbywa się w UE. Przy adresie globalnym Mistral nie obiecuje miejsca. Konto i faktury Mistral mogą być obsługiwane poza UE.",
            "Textul despre Mistral urmează adresa AI. Doar la adresa UE spunem că prelucrarea are loc în UE. La adresa globală Mistral nu promite un loc. Contul și facturile Mistral pot fi gestionate în afara UE.",
            "نص Mistral يتبع عنوان الذكاء الاصطناعي. نقول إن المعالجة داخل الاتحاد الأوروبي فقط عند عنوان الاتحاد الأوروبي. عند العنوان العالمي لا تعد Mistral بمكان. قد تُعالَج بيانات الحساب والفواتير لدى Mistral خارج الاتحاد الأوروبي.");
        Add("Legal.Change.Privacy.2026-10-06",
            "De AI-rij in de lijst met verwerkers volgt de instelling. Standaard is dat OpenAI (Verenigde Staten). Zet je de AI op Mistral, dan staat Mistral AI (Parijs, gegevens in de EU) in de lijst en OpenAI niet.",
            "The AI row in the processor list follows the setting. By default that is OpenAI (United States). If you switch AI to Mistral, the list shows Mistral AI (Paris, data in the EU) and not OpenAI.",
            "Wiersz AI na liście podmiotów zależy od ustawienia. Domyślnie to OpenAI (Stany Zjednoczone). Gdy przełączysz AI na Mistral, lista pokazuje Mistral AI (Paryż, dane w UE), a nie OpenAI.",
            "Rândul AI din lista de procesatori urmează setarea. Implicit este OpenAI (Statele Unite). Dacă treci AI pe Mistral, lista arată Mistral AI (Paris, date în UE) și nu OpenAI.",
            "صف الذكاء الاصطناعي في قائمة المعالجين يتبع الإعداد. الافتراضي هو OpenAI (الولايات المتحدة). إذا بدّلت الذكاء الاصطناعي إلى Mistral، تظهر Mistral AI (باريس، البيانات في الاتحاد الأوروبي) وليس OpenAI.");
        Add("Legal.Change.Privacy.2026-10-05",
            "De lijst met bedrijven die voor ons werken zegt nu waar het bedrijf zit en waar de gegevens staan. De zin over waar je gegevens staan komt uit die lijst. E-mail kan via Lettermint in Nederland, in de EU.",
            "The list of companies that work for us now says where the company is based and where the data sits. The sentence about where your data is comes from that list. E-mail can go through Lettermint in the Netherlands, in the EU.",
            "Lista firm, które dla nas pracują, podaje teraz gdzie jest firma i gdzie są dane. Zdanie o tym, gdzie są twoje dane, pochodzi z tej listy. E-mail może iść przez Lettermint w Holandii, w UE.",
            "Lista firmelor care lucrează pentru noi spune acum unde este firma și unde stau datele. Fraza despre unde sunt datele tale vine din acea listă. E-mailul poate merge prin Lettermint în Olanda, în UE.",
            "قائمة الشركات التي تعمل لصالحنا تذكر الآن أين تقع الشركة وأين توجد البيانات. الجملة عن مكان بياناتك تأتي من هذه القائمة. يمكن أن يمر البريد عبر Lettermint في هولندا، داخل الاتحاد الأوروبي.");
        Add("Legal.Change.Privacy.2026-10-04",
            "Eerlijke tekst over waar gegevens staan: de app en database in Frankfurt, en diensten van Amerikaanse bedrijven in de lijst met verwerkers. Nieuw stuk: AI en jouw gegevens. Geen scores voor werkgevers, geen AI op leerlinggegevens, AI-antwoorden zijn gelabeld en je kunt een mens om uitleg vragen.",
            "Honest text about where data sits: the app and database in Frankfurt, and services of American companies in the processor list. New part: AI and your data. No scores for employers, no AI on pupil data, AI answers are labelled and you can ask a person to explain.",
            "Uczciwy tekst o tym, gdzie są dane: aplikacja i baza we Frankfurcie oraz usługi amerykańskich firm na liście podmiotów. Nowa część: AI i twoje dane. Brak ocen dla pracodawców, brak AI przy danych uczniów, odpowiedzi AI są oznaczone i możesz poprosić człowieka o wyjaśnienie.",
            "Text sincer despre unde stau datele: aplicația și baza la Frankfurt și servicii ale firmelor americane în lista de procesatori. Parte nouă: AI și datele tale. Fără scoruri pentru angajatori, fără AI pe datele elevilor, răspunsurile AI sunt etichetate și poți cere unei persoane o explicație.",
            "نص صادق عن مكان البيانات: التطبيق وقاعدة البيانات في فرانكفورت، وخدمات شركات أمريكية في قائمة المعالجين. جزء جديد: الذكاء الاصطناعي وبياناتك. لا درجات لأصحاب العمل، ولا ذكاء اصطناعي على بيانات التلاميذ، وإجابات الذكاء الاصطناعي موسومة ويمكنك أن تطلب الشرح من شخص.");
        Add("Legal.Change.Privacy.2026-10",
            "Nieuwe opzet in gewone taal: een samenvatting per onderdeel in 5 talen, de volledige lijst met partijen die voor ons werken, een apart stuk over cookies, en de bewaartermijnen en leeftijden rechtstreeks uit de code.",
            "New structure in plain language: a summary per section in 5 languages, the full list of parties working for us, a separate cookie section, and retention periods and ages straight from the code.",
            "Nowy układ prostym językiem: podsumowanie każdej części w 5 językach, pełna lista podmiotów pracujących dla nas, osobna część o plikach cookie oraz terminy i granice wieku wprost z kodu.",
            "Structură nouă în limbaj simplu: un rezumat pentru fiecare secțiune în 5 limbi, lista completă a părților care lucrează pentru noi, o secțiune separată despre cookie-uri și termenele și vârstele direct din cod.",
            "هيكل جديد بلغة بسيطة: ملخص لكل قسم بخمس لغات، والقائمة الكاملة للجهات التي تعمل لصالحنا، وقسم منفصل لملفات تعريف الارتباط، ومدد الاحتفاظ والأعمار مباشرة من الكود.");
        Add("Legal.Change.Privacy.2026-09",
            "Tests, talentpool en AI-functies toegevoegd aan de verklaring.",
            "Tests, talent pool and AI features added to the statement.",
            "Do dokumentu dodano testy, bazę talentów i funkcje AI.",
            "Au fost adăugate testele, rezerva de talente și funcțiile AI.",
            "أُضيفت الاختبارات ومجموعة المواهب وميزات الذكاء الاصطناعي إلى البيان.");
        Add("Legal.Change.Terms.2026-10",
            "Nieuwe opzet: een samenvatting per onderdeel in 5 talen en één versiedatum uit de code.",
            "New structure: a summary per section in 5 languages and one version date from the code.",
            "Nowy układ: podsumowanie każdej części w 5 językach i jedna data wersji z kodu.",
            "Structură nouă: un rezumat pentru fiecare secțiune în 5 limbi și o singură dată de versiune din cod.",
            "هيكل جديد: ملخص لكل قسم بخمس لغات وتاريخ إصدار واحد من الكود.");
        Add("Legal.Change.Terms.2026-08",
            "Eerste versie met tokens, matching en jeugdige arbeid.",
            "First version covering tokens, matching and young workers.",
            "Pierwsza wersja z tokenami, dopasowaniem i pracą młodzieży.",
            "Prima versiune cu tokenuri, potrivire și munca minorilor.",
            "النسخة الأولى التي تشمل الرموز والمطابقة وعمل الشباب.");

        MergePrivacySections(Add);
        MergeTermsChrome(Add);
        MergeTermsSections(Add);
    }

    private delegate void AddString(string key, string nl, string en, string pl, string ro, string ar);

    /// <summary>Purpose and data of every <c>LegalProcessors</c> row (03.3).</summary>
    private static void MergeProcessorRows(AddString Add)
    {
        Add("Legal.Processor.render.Purpose",
            "De app en de database hosten",
            "Hosting the app and the database",
            "Hosting aplikacji i bazy danych",
            "Găzduirea aplicației și a bazei de date",
            "استضافة التطبيق وقاعدة البيانات");
        Add("Legal.Processor.render.Data",
            "Alle gegevens van je account en het platform",
            "All account and platform data",
            "Wszystkie dane konta i platformy",
            "Toate datele contului și ale platformei",
            "جميع بيانات الحساب والمنصة");
        Add("Legal.Processor.cloudflare.Purpose",
            "Beveiliging, bescherming tegen aanvallen en snelle levering",
            "Security, protection against attacks and fast delivery",
            "Bezpieczeństwo, ochrona przed atakami i szybkie dostarczanie",
            "Securitate, protecție împotriva atacurilor și livrare rapidă",
            "الأمان والحماية من الهجمات وسرعة التحميل");
        Add("Legal.Processor.cloudflare.Data",
            "Je IP-adres en gegevens over je verzoek",
            "Your IP address and request data",
            "Twój adres IP i dane żądania",
            "Adresa ta IP și datele cererii",
            "عنوان IP وبيانات الطلب");
        Add("Legal.Processor.resend.Purpose",
            "E-mail versturen",
            "Sending e-mail",
            "Wysyłanie e-maili",
            "Trimiterea de e-mailuri",
            "إرسال البريد الإلكتروني");
        Add("Legal.Processor.resend.Data",
            "Je e-mailadres, je naam en de inhoud van de mail",
            "Your e-mail address, your name and the content of the mail",
            "Twój e-mail, imię i treść wiadomości",
            "Adresa de e-mail, numele și conținutul mesajului",
            "بريدك الإلكتروني واسمك ومحتوى الرسالة");
        Add("Legal.Processor.lettermint.Purpose",
            "E-mail versturen",
            "Sending e-mail",
            "Wysyłanie e-maili",
            "Trimiterea de e-mailuri",
            "إرسال البريد الإلكتروني");
        Add("Legal.Processor.lettermint.Data",
            "Je e-mailadres, je naam en de inhoud van de mail",
            "Your e-mail address, your name and the content of the mail",
            "Twój e-mail, imię i treść wiadomości",
            "Adresa de e-mail, numele și conținutul mesajului",
            "بريدك الإلكتروني واسمك ومحتوى الرسالة");
        Add("Privacy.Where.Title",
            "Waar staan je gegevens?",
            "Where is your data?",
            "Gdzie są twoje dane?",
            "Unde sunt datele tale?",
            "أين توجد بياناتك؟");
        Add("Privacy.Where.Hosting",
            "Onze app en database staan in Frankfurt, in de EU.",
            "Our app and database are in Frankfurt, in the EU.",
            "Nasza aplikacja i baza danych są we Frankfurcie, w UE.",
            "Aplicația și baza noastră de date sunt la Frankfurt, în UE.",
            "تطبيقنا وقاعدة البيانات في فرانكفورت، داخل الاتحاد الأوروبي.");
        Add("Privacy.Where.American",
            "Deze diensten zijn van Amerikaanse bedrijven: {0}.",
            "These services are from American companies: {0}.",
            "Te usługi są od amerykańskich firm: {0}.",
            "Aceste servicii sunt ale unor companii americane: {0}.",
            "هذه الخدمات من شركات أمريكية: {0}.");
        Add("Privacy.Where.AllEu",
            "Al je gegevens blijven in de EU, bij Europese bedrijven.",
            "All your data stays in the EU, with European companies.",
            "Wszystkie twoje dane zostają w UE, u europejskich firm.",
            "Toate datele tale rămân în UE, la companii europene.",
            "كل بياناتك تبقى في الاتحاد الأوروبي، لدى شركات أوروبية.");
        Add("Privacy.Where.Swiss",
            "{0} zit in Zwitserland. De EU vindt de bescherming daar even goed.",
            "{0} is in Switzerland. The EU treats the protection there as just as good.",
            "{0} jest w Szwajcarii. UE uznaje ochronę tam za tak samo dobrą.",
            "{0} este în Elveția. UE consideră protecția de acolo la fel de bună.",
            "{0} في سويسرا. يرى الاتحاد الأوروبي أن الحماية هناك جيدة بنفس القدر.");
        Add("Privacy.Where.OutsideEu",
            "Je gegevens gaan ook buiten de EU, via {0}.",
            "Your data also goes outside the EU, through {0}.",
            "Twoje dane idą też poza UE, przez {0}.",
            "Datele tale merg și în afara UE, prin {0}.",
            "تذهب بياناتك أيضاً خارج الاتحاد الأوروبي، عبر {0}.");
        Add("Legal.Processor.sentry.Purpose",
            "Foutmeldingen zodat we storingen kunnen oplossen",
            "Error reports so we can fix outages",
            "Raporty błędów, żebyśmy mogli usuwać awarie",
            "Rapoarte de erori ca să putem repara defecțiunile",
            "تقارير الأخطاء لإصلاح الأعطال");
        Add("Legal.Processor.sentry.Data",
            "Technische gegevens over de fout. Geen inhoud van formulieren",
            "Technical data about the error. No form content",
            "Dane techniczne o błędzie. Bez treści formularzy",
            "Date tehnice despre eroare. Fără conținut din formulare",
            "بيانات تقنية عن الخطأ. بدون محتوى النماذج");
        Add("Legal.Processor.mollie.Purpose",
            "Betalingen",
            "Payments",
            "Płatności",
            "Plăți",
            "المدفوعات");
        Add("Legal.Processor.mollie.Data",
            "Het bedrag, de status en de betaalmethode. Lobsy krijgt geen kaartgegevens",
            "The amount, the status and the payment method. Lobsy receives no card data",
            "Kwota, status i metoda płatności. Lobsy nie dostaje danych karty",
            "Suma, starea și metoda de plată. Lobsy nu primește date de card",
            "المبلغ والحالة وطريقة الدفع. لا يتلقى Lobsy بيانات البطاقة");
        Add("Legal.Processor.pingen.Purpose",
            "Verificatiebrieven per post versturen",
            "Sending verification letters by post",
            "Wysyłanie listów weryfikacyjnych pocztą",
            "Trimiterea scrisorilor de verificare prin poștă",
            "إرسال خطابات التحقق بالبريد");
        Add("Legal.Processor.pingen.Data",
            "De bedrijfsnaam, het adres en de code in de brief",
            "The company name, the address and the code in the letter",
            "Nazwa firmy, adres i kod w liście",
            "Numele firmei, adresa și codul din scrisoare",
            "اسم الشركة والعنوان والرمز في الخطاب");
        Add("Legal.Processor.pingen.Planned",
            "vanaf de start van brief-verificatie",
            "from the start of letter verification",
            "od uruchomienia weryfikacji listem",
            "de la începutul verificării prin scrisoare",
            "من بداية التحقق بالخطاب");
        Add("Legal.Processor.openai.Purpose",
            "AI-functies die jij zelf kiest",
            "AI features you choose yourself",
            "Funkcje AI, które sam wybierasz",
            "Funcții AI pe care le alegi tu",
            "ميزات الذكاء الاصطناعي التي تختارها");
        Add("Legal.Processor.openai.Data",
            "De tekst die je invult. Bij cv-uitlezen de hele tekst van je cv",
            "The text you enter. For cv reading the whole text of your cv",
            "Tekst, który wpisujesz. Przy czytaniu CV cała treść CV",
            "Textul pe care îl introduci. La citirea CV-ului, tot textul CV-ului",
            "النص الذي تكتبه. وعند قراءة السيرة الذاتية كامل نصها");
        Add("Legal.Processor.mistral.Purpose",
            "AI-functies die jij zelf kiest",
            "AI features you choose yourself",
            "Funkcje AI, które sam wybierasz",
            "Funcții AI pe care le alegi tu",
            "ميزات الذكاء الاصطناعي التي تختارها");
        Add("Legal.Processor.mistral.Data",
            "De tekst die je invult. Bij cv-uitlezen de hele tekst van je cv. Dat is verwerking in de EU",
            "The text you enter. For cv reading the whole text of your cv. Processing happens in the EU",
            "Tekst, który wpisujesz. Przy czytaniu CV cała treść CV. Przetwarzanie odbywa się w UE",
            "Textul pe care îl introduci. La citirea CV-ului, tot textul CV-ului. Prelucrarea are loc în UE",
            "النص الذي تكتبه. وعند قراءة السيرة الذاتية كامل نصها. تتم المعالجة في الاتحاد الأوروبي");
        Add("Legal.Processor.mistral.Data.Global",
            "De tekst die je invult. Bij cv-uitlezen de hele tekst van je cv. Mistral belooft geen plek voor de verwerking",
            "The text you enter. For cv reading the whole text of your cv. Mistral promises no place for the processing",
            "Tekst, który wpisujesz. Przy czytaniu CV cała treść CV. Mistral nie obiecuje miejsca przetwarzania",
            "Textul pe care îl introduci. La citirea CV-ului, tot textul CV-ului. Mistral nu promite un loc pentru prelucrare",
            "النص الذي تكتبه. وعند قراءة السيرة الذاتية كامل نصها. لا تعد Mistral بمكان للمعالجة");
        Add("Legal.Processor.mistral.EuNote",
            "Verwerking bij Mistral AI gebeurt in de EU. Account en facturen van Mistral kunnen buiten de EU staan.",
            "Processing at Mistral AI happens in the EU. Mistral account and billing data can be handled outside the EU.",
            "Przetwarzanie w Mistral AI odbywa się w UE. Konto i faktury Mistral mogą być obsługiwane poza UE.",
            "Prelucrarea la Mistral AI are loc în UE. Contul și facturile Mistral pot fi gestionate în afara UE.",
            "تتم المعالجة لدى Mistral AI داخل الاتحاد الأوروبي. قد تُعالَج بيانات الحساب والفواتير لدى Mistral خارج الاتحاد الأوروبي.");
        Add("Legal.Processor.mistral.GlobalNote",
            "Mistral belooft geen plek voor de verwerking. Account en facturen van Mistral kunnen buiten de EU staan.",
            "Mistral promises no place for the processing. Mistral account and billing data can be handled outside the EU.",
            "Mistral nie obiecuje miejsca przetwarzania. Konto i faktury Mistral mogą być obsługiwane poza UE.",
            "Mistral nu promite un loc pentru prelucrare. Contul și facturile Mistral pot fi gestionate în afara UE.",
            "لا تعد Mistral بمكان للمعالجة. قد تُعالَج بيانات الحساب والفواتير لدى Mistral خارج الاتحاد الأوروبي.");
        Add("Legal.Transfer.NoPlace",
            "Mistral noemt geen plek voor deze verwerking",
            "Mistral names no place for this processing",
            "Mistral nie podaje miejsca tego przetwarzania",
            "Mistral nu indică un loc pentru această prelucrare",
            "لا تحدد Mistral مكاناً لهذه المعالجة");
        Add("Legal.Processor.cursor.Purpose",
            "Feedback die een beheerder doorstuurt",
            "Feedback that an admin sends on",
            "Opinia, którą przekazuje administrator",
            "Feedback pe care îl trimite un administrator",
            "ملاحظات يمررها مشرف");
        Add("Legal.Processor.cursor.Data",
            "Je naam, een schermafbeelding, het adres van de pagina en je feedbacktekst. Een beheerder start dit. De tekst komt in GitHub.",
            "Your name, a screenshot, the page address and your feedback text. An admin starts this. The text goes to GitHub.",
            "Twoje imię, zrzut ekranu, adres strony i treść opinii. Uruchamia to administrator. Tekst trafia do GitHub.",
            "Numele tău, o captură de ecran, adresa paginii și textul feedbackului. Un administrator pornește asta. Textul ajunge în GitHub.",
            "اسمك ولقطة الشاشة وعنوان الصفحة ونص الملاحظة. يبدأ هذا مشرف. يصل النص إلى GitHub.");
        Add("Legal.Processor.google-ms.Purpose",
            "Inloggen met je Google- of Microsoft-account",
            "Signing in with your Google or Microsoft account",
            "Logowanie kontem Google lub Microsoft",
            "Autentificare cu contul Google sau Microsoft",
            "تسجيل الدخول بحساب Google أو Microsoft");
        Add("Legal.Processor.google-ms.Data",
            "Je gecontroleerde e-mailadres en een inlogcode",
            "Your verified e-mail address and a login id",
            "Twój potwierdzony e-mail i identyfikator logowania",
            "Adresa de e-mail verificată și un cod de autentificare",
            "بريدك الموثّق ورمز تسجيل الدخول");
        Add("Legal.Processor.kvk.Purpose",
            "Bedrijven controleren",
            "Checking companies",
            "Weryfikacja firm",
            "Verificarea firmelor",
            "التحقق من الشركات");
        Add("Legal.Processor.kvk.Data",
            "Het KvK-nummer en het vestigingsnummer",
            "The KvK number and the establishment number",
            "Numer KvK i numer oddziału",
            "Numărul KvK și numărul unității",
            "رقم السجل التجاري ورقم الفرع");
        Add("Legal.Processor.routing.Purpose",
            "Reistijd en reiszones uitrekenen",
            "Calculating travel time and travel zones",
            "Obliczanie czasu podróży i strefy dojazdu",
            "Calcularea timpului de călătorie și a zonelor",
            "حساب وقت التنقل ونطاقات التنقل");
        Add("Legal.Processor.routing.Data",
            "Coördinaten van vertrek en bestemming, en je vervoermiddel",
            "Coordinates of start and destination, and your transport mode",
            "Współrzędne początku i celu oraz środek transportu",
            "Coordonatele de plecare și destinație și mijlocul de transport",
            "إحداثيات الانطلاق والوصول ووسيلة التنقل");
        Add("Legal.Processor.maps.Purpose",
            "Kaarttegels tonen",
            "Showing map tiles",
            "Pokazywanie kafelków mapy",
            "Afișarea dalelor de hartă",
            "عرض مربعات الخريطة");
        Add("Legal.Processor.maps.Data",
            "Je IP-adres en het stuk kaart dat je bekijkt. De tegels komen via Cloudflare.",
            "Your IP address and the part of the map you view. The tiles come via Cloudflare.",
            "Twój adres IP i fragment mapy, który oglądasz. Kafelki idą przez Cloudflare.",
            "Adresa ta IP și zona de hartă pe care o vezi. Dalele vin prin Cloudflare.",
            "عنوان IP والجزء الذي تشاهده من الخريطة. المربعات تمر عبر Cloudflare.");
        Add("Legal.Processor.pdok.Purpose",
            "Adressen opzoeken",
            "Looking up addresses",
            "Wyszukiwanie adresów",
            "Căutarea adreselor",
            "البحث عن العناوين");
        Add("Legal.Processor.pdok.Data",
            "Het adres of de postcode die je typt",
            "The address or postcode you type",
            "Adres lub kod pocztowy, który wpisujesz",
            "Adresa sau codul poștal pe care îl scrii",
            "العنوان أو الرمز البريدي الذي تكتبه");
        Add("Legal.Processor.nominatim.Purpose",
            "Adressen opzoeken, ook vanuit je locatie",
            "Looking up addresses, also from your location",
            "Wyszukiwanie adresów, także z twojej lokalizacji",
            "Căutarea adreselor, și din locația ta",
            "البحث عن العناوين، وأيضاً من موقعك");
        Add("Legal.Processor.nominatim.Data",
            "Het adres dat je typt, of je GPS-locatie als we die omzetten naar een adres",
            "The address you type, or your GPS location when we turn it into an address",
            "Adres, który wpisujesz, albo lokalizacja GPS, gdy zamieniamy ją na adres",
            "Adresa pe care o scrii, sau locația GPS când o transformăm într-o adresă",
            "العنوان الذي تكتبه، أو موقع GPS عندما نحوّله إلى عنوان");
        Add("Legal.Processor.google-maps.Purpose",
            "Een route openen, alleen als je klikt",
            "Opening a route, only when you click",
            "Otwarcie trasy, tylko po kliknięciu",
            "Deschiderea unei rute, doar când apeși",
            "فتح مسار، فقط عند الضغط");
        Add("Legal.Processor.google-maps.Data",
            "Je locatie en de plek van de vacature, als je op de routeknop klikt",
            "Your location and the place of the job, when you click the route button",
            "Twoja lokalizacja i miejsce oferty, gdy klikniesz przycisk trasy",
            "Locația ta și locul jobului, când apeși butonul de rută",
            "موقعك ومكان الوظيفة، عندما تضغط زر المسار");
        Add("Legal.Processor.push.Purpose",
            "Meldingen op je telefoon, alleen als je die aanzet",
            "Notifications on your phone, only if you turn them on",
            "Powiadomienia na telefonie, tylko gdy je włączysz",
            "Notificări pe telefon, doar dacă le activezi",
            "إشعارات على هاتفك، فقط إذا شغّلتها");
        Add("Legal.Processor.push.Data",
            "Een code van je apparaat en de tekst van de melding. De tekst is versleuteld. Google, Apple, Mozilla en Microsoft kunnen hem niet lezen.",
            "A code of your device and the text of the notification. The text is encrypted. Google, Apple, Mozilla and Microsoft cannot read it.",
            "Kod twojego urządzenia i treść powiadomienia. Tekst jest zaszyfrowany. Google, Apple, Mozilla i Microsoft nie mogą go odczytać.",
            "Un cod al dispozitivului și textul notificării. Textul este criptat. Google, Apple, Mozilla și Microsoft nu îl pot citi.",
            "رمز جهازك ونص الإشعار. النص مشفّر. لا يستطيع Google أو Apple أو Mozilla أو Microsoft قراءته.");
        Add("Legal.Processor.video.Purpose",
            "Video’s, pas nadat jij op play klikt",
            "Videos, only after you click play",
            "Filmy, dopiero po kliknięciu play",
            "Videoclipuri, doar după ce apeși play",
            "الفيديوهات، فقط بعد الضغط على التشغيل");
        Add("Legal.Processor.video.Data",
            "Pas na een klik: je IP-adres en gegevens over je apparaat. Daarvoor laden we niets van YouTube of Vimeo.",
            "Only after a click: your IP address and data about your device. Before that we load nothing from YouTube or Vimeo.",
            "Dopiero po kliknięciu: twój adres IP i dane o urządzeniu. Wcześniej nie ładujemy nic z YouTube ani Vimeo.",
            "Doar după un clic: adresa ta IP și date despre dispozitiv. Înainte nu încărcăm nimic de pe YouTube sau Vimeo.",
            "فقط بعد الضغط: عنوان IP وبيانات عن جهازك. قبل ذلك لا نحمّل شيئاً من YouTube أو Vimeo.");
    }

    /// <summary>Privacy section titles and summaries (03 writes the Dutch bodies).</summary>
    private static void MergePrivacySections(AddString Add)
    {
        Add("Privacy.Sec.wie.Title",
            "Wie is verantwoordelijk?",
            "Who is responsible?",
            "Kto jest odpowiedzialny?",
            "Cine este responsabil?",
            "من المسؤول؟");
        Add("Privacy.Sec.wie.Summary",
            "Lobsy is verantwoordelijk voor je gegevens. Vragen? Mail ons. We hebben geen functionaris gegevensbescherming; dat hoeft voor ons niet.",
            "Lobsy is responsible for your data. Questions? Send us an e-mail. We have no data protection officer; we are not required to have one.",
            "Lobsy odpowiada za twoje dane. Masz pytania? Napisz do nas. Nie mamy inspektora ochrony danych; nie musimy go mieć.",
            "Lobsy răspunde pentru datele tale. Ai întrebări? Scrie-ne. Nu avem responsabil cu protecția datelor; nu suntem obligați.",
            "‏Lobsy مسؤول عن بياناتك. لديك سؤال؟ راسلنا. ليس لدينا مسؤول حماية بيانات؛ وهذا غير إلزامي لنا.");
        Add("Privacy.Sec.gegevens.Title",
            "Welke gegevens gebruiken we?",
            "Which data do we use?",
            "Jakich danych używamy?",
            "Ce date folosim?",
            "ما البيانات التي نستخدمها؟");
        Add("Privacy.Sec.gegevens.Summary",
            "Alleen wat nodig is: je account, wat je zoekt, waar je vandaan reist en wat je ons zelf stuurt.",
            "Only what is needed: your account, what you look for, where you travel from and what you send us yourself.",
            "Tylko to, co potrzebne: twoje konto, czego szukasz, skąd dojeżdżasz i co sam nam wyślesz.",
            "Doar ce este necesar: contul tău, ce cauți, de unde călătorești și ce ne trimiți tu.",
            "فقط ما هو ضروري: حسابك، وما تبحث عنه، ومن أين تنتقل، وما ترسله لنا بنفسك.");
        Add("Privacy.Sec.waarom.Title",
            "Waarom mogen we dat?",
            "Why are we allowed to?",
            "Dlaczego nam wolno?",
            "De ce avem dreptul?",
            "لماذا يُسمح لنا بذلك؟");
        Add("Privacy.Sec.waarom.Summary",
            "Omdat we Lobsy moeten kunnen leveren, omdat jij toestemming geeft, omdat we er een goed eigen belang bij hebben, of omdat de wet het vraagt.",
            "Because we must be able to provide Lobsy, because you give permission, because we have a good interest of our own, or because the law requires it.",
            "Bo musimy móc świadczyć Lobsy, bo dajesz zgodę, bo mamy własny uzasadniony interes albo bo wymaga tego prawo.",
            "Pentru că trebuie să putem oferi Lobsy, pentru că ne dai acordul, pentru că avem un interes legitim propriu sau pentru că legea o cere.",
            "لأننا يجب أن نقدّم خدمة Lobsy، أو لأنك توافق، أو لأن لدينا مصلحة مشروعة، أو لأن القانون يطلب ذلك.");
        Add("Privacy.Sec.delen.Title",
            "Met wie delen we gegevens?",
            "Who do we share data with?",
            "Z kim udostępniamy dane?",
            "Cu cine partajăm datele?",
            "مع من نشارك البيانات؟");
        Add("Privacy.Sec.delen.Summary",
            "We delen alleen wat nodig is. Werkgevers zien je naam en telefoon pas als jij dat goed vindt. We verkopen niets.",
            "We only share what is needed. Employers see your name and phone number only when you agree. We sell nothing.",
            "Udostępniamy tylko to, co konieczne. Pracodawca zobaczy twoje imię i telefon dopiero, gdy się zgodzisz. Niczego nie sprzedajemy.",
            "Partajăm doar ce este necesar. Angajatorii văd numele și telefonul tău doar când ești de acord. Nu vindem nimic.",
            "نشارك فقط ما هو ضروري. لا يرى صاحب العمل اسمك أو هاتفك إلا بموافقتك. لا نبيع أي شيء.");
        Add("Privacy.Sec.tests.Title",
            "Tests en talentpool",
            "Tests and talent pool",
            "Testy i baza talentów",
            "Teste și rezerva de talente",
            "الاختبارات ومجموعة المواهب");
        Add("Privacy.Sec.tests.Summary",
            "De tests zijn vrijwillig. Je ruwe antwoorden ziet niemand. De talentpool is vanaf 18 jaar en staat standaard uit.",
            "The tests are voluntary. Nobody sees your raw answers. The talent pool starts at 18 and is off by default.",
            "Testy są dobrowolne. Nikt nie widzi twoich surowych odpowiedzi. Baza talentów jest od 18 lat i domyślnie wyłączona.",
            "Testele sunt opționale. Nimeni nu vede răspunsurile tale brute. Rezerva de talente este de la 18 ani și e oprită implicit.",
            "الاختبارات اختيارية. لا أحد يرى إجاباتك الأصلية. مجموعة المواهب من عمر 18 سنة ومعطّلة افتراضياً.");
        Add("Privacy.Sec.bewaren.Title",
            "Hoe lang bewaren we gegevens?",
            "How long do we keep data?",
            "Jak długo przechowujemy dane?",
            "Cât timp păstrăm datele?",
            "كم مدة الاحتفاظ بالبيانات؟");
        Add("Privacy.Sec.bewaren.Summary",
            "We bewaren gegevens niet langer dan nodig. Je account blijft tot je hem verwijdert.",
            "We keep data no longer than needed. Your account stays until you delete it.",
            "Nie przechowujemy danych dłużej niż to potrzebne. Twoje konto zostaje, dopóki go nie usuniesz.",
            "Nu păstrăm datele mai mult decât este nevoie. Contul tău rămâne până îl ștergi.",
            "لا نحتفظ بالبيانات أكثر من اللازم. يبقى حسابك حتى تحذفه.");
        Add("Privacy.Sec.cookies.Title",
            "Cookies en opslag op je apparaat",
            "Cookies and storage on your device",
            "Pliki cookie i pamięć na twoim urządzeniu",
            "Cookie-uri și stocarea pe dispozitivul tău",
            "ملفات تعريف الارتباط والتخزين على جهازك");
        Add("Privacy.Sec.cookies.Summary",
            "Cookies die nodig zijn om in te loggen, zetten we altijd. Statistieken alleen na ‘Accepteer cookies’.",
            "Cookies needed to sign in are always set. Statistics only after ‘Accept cookies’.",
            "Pliki cookie potrzebne do logowania ustawiamy zawsze. Statystyki tylko po „Akceptuj pliki cookie”.",
            "Cookie-urile necesare autentificării le punem mereu. Statistici doar după „Accept cookie-urile”.",
            "نضع دائماً ملفات تعريف الارتباط اللازمة لتسجيل الدخول. الإحصاءات فقط بعد «أقبل ملفات تعريف الارتباط».");

        Add("CookieConsent.Title",
            "Cookies & privacy",
            "Cookies & privacy",
            "Pliki cookie i prywatność",
            "Cookie-uri și confidențialitate",
            "ملفات تعريف الارتباط والخصوصية");
        Add("CookieConsent.TextFull",
            "Noodzakelijke cookies voor inloggen. Optioneel anonieme statistieken.",
            "Cookies needed to sign in. Optional anonymous statistics.",
            "Pliki cookie potrzebne do logowania. Opcjonalnie anonimowe statystyki.",
            "Cookie-uri necesare pentru autentificare. Statistici anonime opționale.",
            "ملفات تعريف الارتباط اللازمة لتسجيل الدخول. إحصاءات مجهولة اختيارية.");
        Add("CookieConsent.TextShort",
            "Cookies voor inloggen. Optioneel statistieken.",
            "Cookies for sign-in. Optional statistics.",
            "Pliki cookie do logowania. Opcjonalne statystyki.",
            "Cookie-uri pentru autentificare. Statistici opționale.",
            "ملفات تعريف الارتباط لتسجيل الدخول. إحصاءات اختيارية.");
        Add("CookieConsent.PrivacyLink",
            "Privacy",
            "Privacy",
            "Prywatność",
            "Confidențialitate",
            "الخصوصية");
        Add("CookieConsent.Necessary",
            "Alleen noodzakelijk",
            "Necessary only",
            "Tylko niezbędne",
            "Doar necesare",
            "الضرورية فقط");
        Add("CookieConsent.Accept",
            "Accepteer cookies",
            "Accept cookies",
            "Akceptuj pliki cookie",
            "Accept cookie-urile",
            "أقبل ملفات تعريف الارتباط");
        Add("Privacy.Sec.ai.Title",
            "AI, matching en reistijd",
            "AI, matching and travel time",
            "AI, dopasowanie i czas podróży",
            "AI, potrivire și timp de călătorie",
            "الذكاء الاصطناعي والمطابقة ووقت التنقل");
        Add("Privacy.Sec.ai.Summary",
            "AI helpt alleen waar jij dat kiest. Een computer beslist nooit alleen over jou; een werkgever kiest zelf.",
            "AI only helps where you choose it. A computer never decides about you on its own; the employer chooses.",
            "AI pomaga tylko tam, gdzie tego chcesz. Komputer nigdy nie decyduje sam o tobie; wybiera pracodawca.",
            "AI ajută doar unde alegi tu. Un computer nu decide niciodată singur despre tine; angajatorul alege.",
            "الذكاء الاصطناعي يساعد فقط حيث تختار. لا يقرر الحاسوب بشأنك وحده؛ صاحب العمل هو من يختار.");
        Add("Privacy.Sec.beveiliging.Title",
            "Hoe beveiligen we je gegevens?",
            "How do we protect your data?",
            "Jak chronimy twoje dane?",
            "Cum îți protejăm datele?",
            "كيف نحمي بياناتك؟");
        Add("Privacy.Sec.beveiliging.Summary",
            "Iedereen ziet alleen wat bij zijn rol hoort. Sleutels en codes staan versleuteld opgeslagen.",
            "Everyone only sees what belongs to their role. Keys and codes are stored encrypted.",
            "Każdy widzi tylko to, co należy do jego roli. Klucze i kody są zaszyfrowane.",
            "Fiecare vede doar ce ține de rolul său. Cheile și codurile sunt stocate criptat.",
            "كل شخص يرى ما يخص دوره فقط. المفاتيح والرموز مخزّنة مشفّرة.");
        Add("Privacy.Sec.rechten.Title",
            "Jouw rechten",
            "Your rights",
            "Twoje prawa",
            "Drepturile tale",
            "حقوقك");
        Add("Privacy.Sec.rechten.Summary",
            "Je kunt je gegevens bekijken, downloaden en verwijderen. Je kunt ook een klacht indienen bij de Autoriteit Persoonsgegevens.",
            "You can view, download and delete your data. You can also complain to the Dutch data protection authority.",
            "Możesz zobaczyć, pobrać i usunąć swoje dane. Możesz też złożyć skargę do niderlandzkiego organu ochrony danych.",
            "Poți vedea, descărca și șterge datele tale. Poți depune și o plângere la autoritatea olandeză de protecție a datelor.",
            "يمكنك رؤية بياناتك وتنزيلها وحذفها. يمكنك أيضًا تقديم شكوى إلى هيئة حماية البيانات الهولندية.");
        Add("Privacy.Sec.jonger.Title",
            "Jonger dan 16?",
            "Under 16?",
            "Masz mniej niż 16 lat?",
            "Ai sub 16 ani?",
            "أقل من 16 سنة؟");
        Add("Privacy.Sec.jonger.Summary",
            "Je mag Lobsy gebruiken vanaf 13 jaar. Ben je jonger dan 16? Dan vragen we eerst je ouder of voogd. De talentpool is vanaf 18 jaar.",
            "You may use Lobsy from age 13. Under 16? Then we ask your parent or guardian first. The talent pool starts at 18.",
            "Możesz korzystać z Lobsy od 13 lat. Masz mniej niż 16? Najpierw pytamy rodzica lub opiekuna. Baza talentów jest od 18 lat.",
            "Poți folosi Lobsy de la 13 ani. Ai sub 16? Atunci întrebăm mai întâi părintele sau tutorele. Rezerva de talente e de la 18 ani.",
            "يمكنك استخدام Lobsy من عمر 13 سنة. أقل من 16؟ نسأل والدك أو وليّك أولاً. مجموعة المواهب من عمر 18 سنة.");
        Add("Privacy.Sec.wijzigingen.Title",
            "Wijzigingen",
            "Changes",
            "Zmiany",
            "Modificări",
            "التغييرات");
        Add("Privacy.Sec.wijzigingen.Summary",
            "Verandert er iets belangrijks? Dan laten we het weten in het platform of per e-mail. Onderaan staat wat er is veranderd.",
            "Is something important changing? Then we let you know in the platform or by e-mail. At the bottom you see what changed.",
            "Zmienia się coś ważnego? Powiemy o tym w platformie lub e-mailem. Na dole widzisz, co się zmieniło.",
            "Se schimbă ceva important? Îți spunem în platformă sau prin e-mail. Jos vezi ce s-a schimbat.",
            "هل تغيّر شيء مهم؟ سنخبرك داخل المنصة أو بالبريد. في الأسفل ترى ما تغيّر.");
    }

    /// <summary>
    /// Terms chrome that is not a section: the audience switch and the one waiver sentence (04.2, 04.7).
    /// </summary>
    private static void MergeTermsChrome(AddString Add)
    {
        Add("Terms.Switch.Label",
            "Kies voor wie je de voorwaarden leest",
            "Choose whose terms you are reading",
            "Wybierz, czyj regulamin czytasz",
            "Alege pentru cine citești condițiile",
            "اختر الشروط التي تقرأها");
        Add("Terms.Switch.Employers",
            "Voor werkgevers",
            "For employers",
            "Dla pracodawców",
            "Pentru angajatori",
            "لأصحاب العمل");
        Add("Terms.Switch.Candidates",
            "Voor kandidaten",
            "For candidates",
            "Dla kandydatów",
            "Pentru candidați",
            "للمرشحين");

        // D7: one sentence, reused word for word by the checkout (public-pages 05 / docs/tests 01).
        Add("Terms.Waiver.Checkbox",
            "Ik wil dat de analyse meteen start. Ik weet dat ik dan geen 14 dagen bedenktijd heb.",
            "I want the analysis to start right away. I know that I then have no 14-day cooling-off period.",
            "Chcę, aby analiza zaczęła się od razu. Wiem, że wtedy nie mam 14 dni na odstąpienie.",
            "Vreau ca analiza să înceapă imediat. Știu că atunci nu am 14 zile de retragere.",
            "أريد أن يبدأ التحليل فوراً. أعلم أنه لن يكون لديّ 14 يوماً للتراجع.");
    }

    /// <summary>
    /// Terms section titles and summaries (04.3 / 04.4). Section ids are stable URLs; the key names
    /// keep their older spelling where both documents share a title, so translations stay in place.
    /// </summary>
    private static void MergeTermsSections(AddString Add)
    {
        // —— 1. Wie is Lobsy? (both documents) ——
        Add("Terms.Sec.wie-is-lobsy.Title",
            "Wie is Lobsy?",
            "Who is Lobsy?",
            "Kim jest Lobsy?",
            "Cine este Lobsy?",
            "من هو Lobsy؟");
        Add("Terms.Sec.wie-is-lobsy.Summary",
            "Dit zijn onze gegevens. Zo weet je met wie je afspraken maakt.",
            "These are our details, so you know who you are making agreements with.",
            "To nasze dane, żebyś wiedział, z kim się umawiasz.",
            "Acestea sunt datele noastre, ca să știi cu cine faci acordul.",
            "هذه بياناتنا، لتعرف مع من تتعامل.");

        // —— Employer document ——
        Add("Terms.Sec.toepasselijkheid.Title",
            "Wanneer gelden deze voorwaarden?",
            "When do these terms apply?",
            "Kiedy obowiązuje ten regulamin?",
            "Când se aplică aceste condiții?",
            "متى تنطبق هذه الشروط؟");
        Add("Terms.Sec.toepasselijkheid.Summary",
            "Zodra je een bedrijfsaccount maakt of gebruikt. Zoek je zelf werk? Dan gelden de gebruiksvoorwaarden.",
            "As soon as you create or use a company account. Looking for work yourself? Then the terms of use apply.",
            "Od chwili, gdy zakładasz lub używasz konta firmowego. Szukasz pracy? Wtedy obowiązują warunki użytkowania.",
            "De îndată ce creezi sau folosești un cont de firmă. Cauți tu de lucru? Atunci se aplică condițiile de utilizare.",
            "بمجرد إنشاء حساب شركة أو استخدامه. تبحث عن عمل بنفسك؟ إذاً تنطبق شروط الاستخدام.");
        Add("Terms.Sec.dienst.Title",
            "Wat Lobsy doet",
            "What Lobsy does",
            "Co robi Lobsy",
            "Ce face Lobsy",
            "ما يقوم به Lobsy");
        Add("Terms.Sec.dienst.Summary",
            "Je plaatst vacatures en bereikt kandidaten in de buurt. Lobsy is geen partij bij het arbeidscontract.",
            "You post vacancies and reach candidates nearby. Lobsy is not a party to the employment contract.",
            "Publikujesz ogłoszenia i docierasz do kandydatów w okolicy. Lobsy nie jest stroną umowy o pracę.",
            "Publici anunțuri și ajungi la candidați din apropiere. Lobsy nu este parte în contractul de muncă.",
            "تنشر الوظائف وتصل إلى مرشحين قريبين. ‏Lobsy ليس طرفاً في عقد العمل.");
        Add("Terms.Sec.account-kvk.Title",
            "Account en KvK-controle",
            "Account and KvK check",
            "Konto i weryfikacja KvK",
            "Cont și verificarea KvK",
            "الحساب والتحقق من السجل التجاري");
        Add("Terms.Sec.account-kvk.Summary",
            "We controleren je KvK-nummer. Zolang dat niet gelukt is, is je bedrijfspagina niet openbaar.",
            "We check your KvK number. Until that succeeds, your company page is not public.",
            "Sprawdzamy twój numer KvK. Dopóki się to nie uda, strona firmy nie jest publiczna.",
            "Verificăm numărul tău KvK. Până reușește, pagina firmei nu este publică.",
            "نتحقق من رقم سجلك التجاري. وحتى ينجح ذلك، لا تكون صفحة شركتك علنية.");
        Add("Terms.Sec.tokens.Title",
            "Tokens en prijzen",
            "Tokens and prices",
            "Tokeny i ceny",
            "Tokenuri și prețuri",
            "الرموز والأسعار");
        Add("Terms.Sec.tokens.Summary",
            "Met tokens neem je betaalde functies af. Prijzen op de tarievenpagina staan exclusief btw; bij het afrekenen zie je ook het bedrag inclusief btw.",
            "You use tokens for paid features. Prices on the rates page exclude VAT; at checkout you also see the amount including VAT.",
            "Tokenami opłacasz funkcje płatne. Ceny na stronie cennika są bez VAT; przy płatności widzisz też kwotę z VAT.",
            "Cu tokenuri plătești funcțiile cu plată. Prețurile din pagina de tarife sunt fără TVA; la plată vezi și suma cu TVA.",
            "تستخدم الرموز للميزات المدفوعة. الأسعار في صفحة التسعير بدون ضريبة القيمة المضافة؛ وعند الدفع ترى المبلغ مع الضريبة أيضاً.");
        Add("Terms.Sec.betalen-btw.Title",
            "Betalen",
            "Paying",
            "Płatności",
            "Plata",
            "الدفع");
        Add("Terms.Sec.betalen-btw.Summary",
            "Je betaalt vooraf via Mollie. Na een gelukte betaling staan je tokens klaar en krijg je een factuur in het platform.",
            "You pay up front through Mollie. After a successful payment your tokens are ready and you get an invoice in the platform.",
            "Płacisz z góry przez Mollie. Po udanej płatności tokeny są gotowe, a fakturę znajdziesz w platformie.",
            "Plătești în avans prin Mollie. După o plată reușită, tokenurile sunt gata și primești o factură în platformă.",
            "تدفع مقدماً عبر Mollie. بعد نجاح الدفع تكون رموزك جاهزة وتصلك فاتورة داخل المنصة.");
        Add("Terms.Sec.vacatures.Title",
            "Vacatures en inhoud",
            "Vacancies and content",
            "Ogłoszenia i treści",
            "Anunțuri și conținut",
            "الوظائف والمحتوى");
        Add("Terms.Sec.vacatures.Summary",
            "Jouw tekst, jouw verantwoordelijkheid. Wij mogen inhoud controleren en weghalen. Een matchpercentage is een hulpmiddel, geen toezegging.",
            "Your text, your responsibility. We may review and remove content. A match percentage is a tool, not a promise.",
            "Twój tekst, twoja odpowiedzialność. Możemy sprawdzać i usuwać treści. Procent dopasowania to narzędzie, nie obietnica.",
            "Textul tău, responsabilitatea ta. Putem verifica și elimina conținut. Procentul de potrivire e un instrument, nu o promisiune.",
            "نصك ومسؤوليتك. يمكننا مراجعة المحتوى وإزالته. نسبة المطابقة أداة مساعدة وليست وعداً.");
        Add("Terms.Sec.kandidaatgegevens.Title",
            "Sollicitaties en gegevens van kandidaten",
            "Applications and candidate data",
            "Zgłoszenia i dane kandydatów",
            "Candidaturi și datele candidaților",
            "الطلبات وبيانات المرشحين");
        Add("Terms.Sec.kandidaatgegevens.Summary",
            "Gebruik sollicitatiegegevens alleen voor die vacature. Contactgegevens komen pas vrij nadat je accepteert of contact opneemt.",
            "Only use application data for that vacancy. Contact details become available after you accept or make contact.",
            "Dane ze zgłoszenia wykorzystuj tylko do tego ogłoszenia. Dane kontaktowe otrzymasz po akceptacji lub kontakcie.",
            "Folosește datele candidaturii doar pentru acel anunț. Datele de contact apar după ce accepți sau iei legătura.",
            "استخدم بيانات الطلب لهذه الوظيفة فقط. تظهر بيانات الاتصال بعد القبول أو بعد التواصل.");
        Add("Terms.Sec.beschikbaarheid.Title",
            "Beschikbaarheid en wijzigingen",
            "Availability and changes",
            "Dostępność i zmiany",
            "Disponibilitate și modificări",
            "التوافر والتغييرات");
        Add("Terms.Sec.beschikbaarheid.Summary",
            "We beloven geen ononderbroken dienst. Verandert er iets belangrijks? Dan laten we dat weten in het platform.",
            "We do not promise an uninterrupted service. Is something important changing? Then we tell you in the platform.",
            "Nie obiecujemy nieprzerwanej usługi. Zmienia się coś ważnego? Powiemy o tym w platformie.",
            "Nu promitem un serviciu neîntrerupt. Se schimbă ceva important? Îți spunem în platformă.",
            "لا نضمن خدمة دون انقطاع. هل تغيّر شيء مهم؟ سنخبرك داخل المنصة.");
        Add("Terms.Sec.beeindiging.Title",
            "Misbruik en stoppen",
            "Misuse and stopping",
            "Nadużycia i zakończenie",
            "Abuz și încetare",
            "سوء الاستخدام والإنهاء");
        Add("Terms.Sec.beeindiging.Summary",
            "Bij misbruik of fraude mogen we je account beperken of stoppen. Wat je nog moet betalen, blijft staan.",
            "In case of misuse or fraud we may limit or end your account. What you still owe remains due.",
            "W razie nadużycia lub oszustwa możemy ograniczyć albo zamknąć twoje konto. Zaległe płatności pozostają.",
            "În caz de abuz sau fraudă putem limita sau închide contul tău. Ce mai datorezi rămâne de plată.",
            "في حالة سوء الاستخدام أو الغش يمكننا تقييد حسابك أو إنهاؤه. ويبقى ما عليك دفعه مستحقاً.");
        Add("Terms.Sec.recht.Title",
            "Welk recht geldt?",
            "Which law applies?",
            "Jakie prawo obowiązuje?",
            "Ce lege se aplică?",
            "أي قانون ينطبق؟");
        Add("Terms.Sec.recht.Summary",
            "Nederlands recht. Een geschil gaat naar de bevoegde rechter in Nederland.",
            "Dutch law. A dispute goes to the competent court in the Netherlands.",
            "Prawo niderlandzkie. Spór rozstrzyga właściwy sąd w Niderlandach.",
            "Legea neerlandeză. Un litigiu merge la instanța competentă din Țările de Jos.",
            "القانون الهولندي. ويُحال أي نزاع إلى المحكمة المختصة في هولندا.");

        // —— Candidate document ——
        Add("Terms.Sec.voor-wie.Title",
            "Voor wie gelden ze?",
            "Who do they apply to?",
            "Dla kogo obowiązują?",
            "Pentru cine se aplică?",
            "على من تنطبق؟");
        Add("Terms.Sec.voor-wie.Summary",
            "Voor iedereen die Lobsy gebruikt als werkzoekende, vanaf 13 jaar. Jonger dan 16? Dan vragen we eerst toestemming aan je ouder.",
            "For everyone who uses Lobsy to look for work, from age 13. Under 16? Then we ask your parent for permission first.",
            "Dla każdego, kto szuka pracy przez Lobsy, od 13 lat. Masz mniej niż 16 lat? Najpierw pytamy rodzica o zgodę.",
            "Pentru oricine caută de lucru pe Lobsy, de la 13 ani. Ai sub 16 ani? Atunci cerem mai întâi acordul părintelui.",
            "لكل من يستخدم Lobsy للبحث عن عمل، من عمر 13 سنة. أقل من 16؟ نطلب موافقة والدك أولاً.");
        Add("Terms.Sec.wat.Title",
            "Wat Lobsy wel en niet is",
            "What Lobsy is and is not",
            "Czym Lobsy jest, a czym nie",
            "Ce este și ce nu este Lobsy",
            "ما هو Lobsy وما ليس هو");
        Add("Terms.Sec.wat.Summary",
            "Lobsy helpt je werk in de buurt te vinden. We zijn geen werkgever en geen uitzendbureau; de werkgever beslist.",
            "Lobsy helps you find work nearby. We are not an employer and not a staffing agency; the employer decides.",
            "Lobsy pomaga ci znaleźć pracę w okolicy. Nie jesteśmy pracodawcą ani agencją pracy; decyduje pracodawca.",
            "Lobsy te ajută să găsești de lucru în apropiere. Nu suntem angajator și nici agenție de muncă; angajatorul decide.",
            "يساعدك Lobsy في العثور على عمل قريب. نحن لسنا صاحب عمل ولا وكالة توظيف؛ صاحب العمل هو من يقرر.");
        Add("Terms.Sec.account.Title",
            "Jouw account",
            "Your account",
            "Twoje konto",
            "Contul tău",
            "حسابك");
        Add("Terms.Sec.account.Summary",
            "Vul gegevens in die kloppen en houd je inloggegevens voor jezelf.",
            "Enter details that are correct and keep your login details to yourself.",
            "Podawaj prawdziwe dane i zachowaj dane logowania dla siebie.",
            "Completează date corecte și păstrează datele de autentificare pentru tine.",
            "أدخل بيانات صحيحة واحتفظ ببيانات الدخول لنفسك.");
        Add("Terms.Sec.solliciteren.Title",
            "Solliciteren",
            "Applying for a job",
            "Składanie zgłoszeń",
            "Aplicarea la un job",
            "التقديم على وظيفة");
        Add("Terms.Sec.solliciteren.Summary",
            "Je deelt je voorkeuren met die werkgever. Een matchpercentage is een schatting, geen garantie op een gesprek.",
            "You share your preferences with that employer. A match percentage is an estimate, not a guarantee of an interview.",
            "Dzielisz się swoimi preferencjami z tym pracodawcą. Procent dopasowania to szacunek, nie gwarancja rozmowy.",
            "Îți împărtășești preferințele cu acel angajator. Procentul de potrivire e o estimare, nu o garanție de interviu.",
            "تشارك تفضيلاتك مع صاحب العمل. نسبة المطابقة تقدير وليست ضماناً لمقابلة.");
        Add("Terms.Sec.bedenktijd.Title",
            "Betaalde extra’s en bedenktijd",
            "Paid extras and your right to withdraw",
            "Płatne dodatki i prawo odstąpienia",
            "Extra plătite și dreptul de retragere",
            "الإضافات المدفوعة وحق التراجع");
        Add("Terms.Sec.bedenktijd.Summary",
            "Lobsy is gratis. Koop je de uitgebreide test? Dan start de analyse meteen en geef je met een vinkje je 14 dagen bedenktijd op.",
            "Lobsy is free. Buying the in-depth test? Then the analysis starts right away and you waive your 14-day cooling-off period with a checkbox.",
            "Lobsy jest darmowe. Kupujesz test pogłębiony? Analiza startuje od razu, a zaznaczając pole, rezygnujesz z 14 dni na odstąpienie.",
            "Lobsy este gratuit. Cumperi testul detaliat? Analiza începe imediat și renunți printr-o bifă la cele 14 zile de retragere.",
            "‏Lobsy مجاني. تشتري الاختبار المتقدم؟ يبدأ التحليل فوراً وتتنازل بعلامة اختيار عن مدة التراجع البالغة 14 يوماً.");
        Add("Terms.Sec.ai.Title",
            "AI en de chatbot",
            "AI and the chatbot",
            "AI i czatbot",
            "AI și chatbotul",
            "الذكاء الاصطناعي وروبوت الدردشة");
        Add("Terms.Sec.ai.Summary",
            "AI helpt, maar kan fouten maken. Het is geen advies op maat en belooft je geen baan.",
            "AI helps, but it can make mistakes. It is not tailored advice and promises you no job.",
            "AI pomaga, ale może się mylić. To nie porada na miarę i nie obiecuje ci pracy.",
            "AI ajută, dar poate greși. Nu este un sfat personalizat și nu îți promite un job.",
            "الذكاء الاصطناعي يساعد لكنه قد يخطئ. ليس نصيحة مخصّصة ولا يعدك بوظيفة.");
        Add("Terms.Sec.gebruik.Title",
            "Wat mag niet",
            "What is not allowed",
            "Czego nie wolno",
            "Ce nu este permis",
            "ما هو غير مسموح");
        Add("Terms.Sec.gebruik.Summary",
            "Geen illegaal, discriminerend of frauduleus gebruik, geen scrapen en de beveiliging niet omzeilen.",
            "No illegal, discriminatory or fraudulent use, no scraping and no bypassing security.",
            "Żadnego nielegalnego, dyskryminującego lub oszukańczego użycia, bez scrapowania i bez obchodzenia zabezpieczeń.",
            "Fără utilizare ilegală, discriminatorie sau fraudulentă, fără scraping și fără ocolirea securității.",
            "لا استخدام غير قانوني أو تمييزي أو احتيالي، ولا سحب للبيانات، ولا تجاوز للحماية.");
        Add("Terms.Sec.beschikbaar.Title",
            "Beschikbaarheid",
            "Availability",
            "Dostępność",
            "Disponibilitate",
            "التوافر");
        Add("Terms.Sec.einde.Title",
            "Stoppen",
            "Stopping",
            "Rezygnacja",
            "Renunțarea",
            "التوقف");
        Add("Terms.Sec.einde.Summary",
            "Je kunt altijd stoppen. Wij mogen je toegang beperken bij misbruik. Verwijderen van gegevens loopt via de privacyverklaring.",
            "You can stop at any time. We may limit your access in case of misuse. Deleting data goes through the privacy statement.",
            "Możesz przestać w każdej chwili. W razie nadużycia możemy ograniczyć dostęp. Usuwanie danych odbywa się zgodnie z polityką prywatności.",
            "Poți renunța oricând. În caz de abuz putem limita accesul. Ștergerea datelor se face prin declarația de confidențialitate.",
            "يمكنك التوقف في أي وقت. ويمكننا تقييد وصولك عند سوء الاستخدام. ويتم حذف البيانات وفق بيان الخصوصية.");
        Add("Terms.Sec.wijzigingen.Title",
            "Wijzigingen en recht",
            "Changes and applicable law",
            "Zmiany i prawo",
            "Modificări și legea aplicabilă",
            "التغييرات والقانون");
        Add("Terms.Sec.wijzigingen.Summary",
            "De actuele versie staat altijd op deze pagina. Onderaan zie je wat er is veranderd. Nederlands recht geldt.",
            "The current version is always on this page. At the bottom you see what changed. Dutch law applies.",
            "Aktualna wersja jest zawsze na tej stronie. Na dole widzisz, co się zmieniło. Obowiązuje prawo niderlandzkie.",
            "Versiunea actuală este mereu pe această pagină. Jos vezi ce s-a schimbat. Se aplică legea neerlandeză.",
            "النسخة الحالية موجودة دائماً على هذه الصفحة. وفي الأسفل ترى ما تغيّر. وينطبق القانون الهولندي.");

        // —— Shared sections with a document-specific summary ——
        Add("Terms.Sec.melden.Title",
            "Iets melden",
            "Reporting something",
            "Zgłaszanie treści",
            "Raportarea unei probleme",
            "الإبلاغ عن شيء");
        Add("Terms.Sec.melden.Summary",
            "Zie je een vacature of bedrijf dat niet klopt? Meld het. We kijken ernaar en laten je weten wat we doen.",
            "See a vacancy or company that is not right? Report it. We look into it and tell you what we do.",
            "Widzisz ogłoszenie albo firmę, które budzą wątpliwości? Zgłoś to. Sprawdzimy i powiemy, co robimy.",
            "Vezi un anunț sau o firmă care nu e în regulă? Raportează. Verificăm și îți spunem ce facem.",
            "ترى وظيفة أو شركة غير سليمة؟ أبلغنا. سننظر في الأمر ونخبرك بما سنفعله.");
        Add("Terms.Sec.aansprakelijkheid.Title",
            "Aansprakelijkheid",
            "Liability",
            "Odpowiedzialność",
            "Răspundere",
            "المسؤولية");
        Add("Terms.Sec.aansprakelijkheid.Employer.Summary",
            "Is Lobsy aansprakelijk? Dan betalen we nooit meer dan wat je in de 12 maanden vóór de gebeurtenis betaalde, met een minimum van € 250.",
            "Is Lobsy liable? Then we never pay more than what you paid in the 12 months before the event, with a minimum of € 250.",
            "Czy Lobsy odpowiada? Wtedy nie zapłacimy więcej niż to, co zapłaciłeś w 12 miesiącach przed zdarzeniem, co najmniej 250 €.",
            "Răspunde Lobsy? Atunci nu plătim mai mult decât ce ai plătit în cele 12 luni înainte de eveniment, cu un minim de 250 €.",
            "هل يتحمل Lobsy المسؤولية؟ إذاً لا ندفع أكثر مما دفعته خلال 12 شهراً قبل الحادث، وبحد أدنى 250 يورو.");
        Add("Terms.Sec.aansprakelijkheid.Candidate.Summary",
            "Lobsy is gratis voor werkzoekenden. We beloven geen baan of match. Je wettelijke rechten als consument blijven altijd gelden.",
            "Lobsy is free for job seekers. We promise no job and no match. Your statutory consumer rights always keep applying.",
            "Lobsy jest darmowe dla szukających pracy. Nie obiecujemy pracy ani dopasowania. Twoje prawa konsumenta zawsze obowiązują.",
            "Lobsy este gratuit pentru cei care caută de lucru. Nu promitem un job sau o potrivire. Drepturile tale de consumator rămân mereu valabile.",
            "‏Lobsy مجاني للباحثين عن عمل. لا نعد بوظيفة أو مطابقة. وتظل حقوقك القانونية كمستهلك سارية دائماً.");

        // —— Mijn gegevens (public-pages 07) ——
        Add("Privacy.Data.Eyebrow",
            "🔒 Privacy",
            "🔒 Privacy",
            "🔒 Prywatność",
            "🔒 Confidențialitate",
            "🔒 الخصوصية");
        Add("Privacy.Data.Title",
            "Mijn gegevens",
            "My data",
            "Moje dane",
            "Datele mele",
            "بياناتي");
        Add("Privacy.Data.Lead",
            "Hier zie en download je wat Lobsy van je bewaart. Je kunt ook je account verwijderen.",
            "Here you see and download what Lobsy keeps about you. You can also delete your account.",
            "Tutaj widzisz i pobierasz to, co Lobsy o tobie przechowuje. Możesz też usunąć swoje konto.",
            "Aici vezi și descarci ce reține Lobsy despre tine. Poți și să îți ștergi contul.",
            "هنا ترى وتحمّل ما يحتفظ به Lobsy عنك. يمكنك أيضاً حذف حسابك.");
        Add("Privacy.Data.Download.Title",
            "Download je gegevens",
            "Download your data",
            "Pobierz swoje dane",
            "Descarcă-ți datele",
            "نزّل بياناتك");
        Add("Privacy.Data.Download.Text",
            "Je krijgt één bestand (JSON) met alles wat we van je bewaren. Bewaar het op een veilige plek.",
            "You get one file (JSON) with everything we keep about you. Keep it somewhere safe.",
            "Otrzymasz jeden plik (JSON) z wszystkim, co o tobie przechowujemy. Zachowaj go w bezpiecznym miejscu.",
            "Primești un singur fișier (JSON) cu tot ce reținem despre tine. Păstrează-l într-un loc sigur.",
            "تحصل على ملف واحد (JSON) يحتوي كل ما نحتفظ به عنك. احفظه في مكان آمن.");
        Add("Privacy.Data.Download.Button",
            "Download mijn gegevens",
            "Download my data",
            "Pobierz moje dane",
            "Descarcă-mi datele",
            "نزّل بياناتي");
        Add("Privacy.Data.ExportFailed",
            "Downloaden lukte niet. Probeer het zo nog eens.",
            "Downloading did not work. Please try again in a moment.",
            "Pobieranie się nie powiodło. Spróbuj ponownie za chwilę.",
            "Descărcarea nu a funcționat. Încearcă din nou în câteva clipe.",
            "لم ينجح التنزيل. حاول مرة أخرى بعد قليل.");
        Add("Privacy.Data.Support.Title",
            "Wie heeft je gegevens bekeken?",
            "Who has viewed your data?",
            "Kto widział twoje dane?",
            "Cine ți-a văzut datele?",
            "من رأى بياناتك؟");
        Add("Privacy.Data.SupportViewed",
            "Support bekeek je gegevens op {0} om {1}",
            "Support viewed your data on {0} at {1}",
            "Wsparcie zobaczyło twoje dane {0} o {1}",
            "Suportul ți-a văzut datele pe {0} la ora {1}",
            "شاهد الدعم بياناتك في {0} عند الساعة {1}");
        Add("Privacy.Data.Support.Empty",
            "Niemand van Lobsy heeft je gegevens bekeken.",
            "No one at Lobsy has viewed your data.",
            "Nikt z Lobsy nie widział twoich danych.",
            "Nimeni de la Lobsy nu ți-a văzut datele.",
            "لم يرَ أحد من Lobsy بياناتك.");
        Add("Privacy.Data.Delete.Title",
            "Account verwijderen",
            "Delete account",
            "Usuń konto",
            "Șterge contul",
            "حذف الحساب");
        Add("Privacy.Data.Delete.Text",
            "We vragen een reden en sturen een code naar je e-mail. Daarna blokkeren we je account en wissen we je gegevens, behalve wat we volgens de wet moeten bewaren.",
            "We ask for a reason and send a code to your e-mail. After that we block your account and erase your data, except what we must keep by law.",
            "Prosimy o powód i wysyłamy kod na twój e-mail. Potem blokujemy twoje konto i usuwamy twoje dane, oprócz tego, co musimy zachować z mocy prawa.",
            "Îți cerem un motiv și trimitem un cod pe e-mail. După aceea blocăm contul tău și ștergem datele tale, cu excepția a ce trebuie să păstrăm conform legii.",
            "نطلب سبباً ونرسل رمزاً إلى بريدك الإلكتروني. وبعد ذلك نحظر حسابك ونمحو بياناتك، باستثناء ما يجب علينا الاحتفاظ به بموجب القانون.");
        Add("Privacy.Data.Delete.Retention",
            "Wat bewaren we?",
            "What do we keep?",
            "Co zachowujemy?",
            "Ce reținem?",
            "ما الذي نحتفظ به؟");
        Add("Privacy.Data.Delete.Button",
            "Account verwijderen",
            "Delete account",
            "Usuń konto",
            "Șterge contul",
            "حذف الحساب");
        Add("Privacy.Data.Back",
            "Terug naar de privacyverklaring",
            "Back to the privacy statement",
            "Powrót do polityki prywatności",
            "Înapoi la declarația de confidențialitate",
            "العودة إلى بيان الخصوصية");
        Add("Common.Error.TryAgain",
            "Er ging iets mis. Probeer het opnieuw.",
            "Something went wrong. Please try again.",
            "Coś poszło nie tak. Spróbuj ponownie.",
            "Ceva nu a mers bine. Încearcă din nou.",
            "حدث خطأ ما. حاول مرة أخرى.");

        Add("Occ.NoScore",
            "Geen score",
            "No score",
            "Brak wyniku",
            "Fără scor",
            "لا توجد درجة");
        Add("Occ.NoScoreWhy",
            "We hebben geen betrouwbare bron om dit beroep met jouw profiel te vergelijken.",
            "We have no reliable source to compare this job with your profile.",
            "Nie mamy pewnego źródła, aby porównać ten zawód z Twoim profilem.",
            "Nu avem o sursă sigură ca să comparăm această meserie cu profilul tău.",
            "ليس لدينا مصدر موثوق لنقارن هذه المهنة بملفك.");
        Add("Occ.ExtraTraining",
            "met (extra) opleiding",
            "with extra training",
            "z dodatkowym szkoleniem",
            "cu pregătire în plus",
            "مع تدريب إضافي");
        Add("Occ.PreviewBanner",
            "Voorbeeld: concept-correcties actief",
            "Preview: draft corrections are on",
            "Podgląd: poprawki robocze są włączone",
            "Previzualizare: corecțiile schiță sunt active",
            "معاينة: تصحيحات المسودة مفعّلة");
        Add("Occ.Footnote",
            "Beroepen: ESCO (Europese Commissie). Interesses per beroep: O*NET (VS). Meer op de pagina Bronnen.",
            "Jobs: ESCO (European Commission). Interests per job: O*NET (US). More on the Sources page.",
            "Zawody: ESCO (Komisja Europejska). Zainteresowania przy zawodzie: O*NET (USA). Więcej na stronie Źródła.",
            "Meserii: ESCO (Comisia Europeană). Interese pe meserie: O*NET (SUA). Mai mult pe pagina Surse.",
            "المهن: ESCO (المفوضية الأوروبية). الاهتمامات لكل مهنة: O*NET (الولايات المتحدة). المزيد في صفحة المصادر.");
        Add("Occ.SourcesTitle",
            "Bronnen",
            "Sources",
            "Źródła",
            "Surse",
            "المصادر");
        Add("Occ.SourcesLead",
            "Waar de beroepen en de interessescores vandaan komen.",
            "Where the jobs and the interest scores come from.",
            "Skąd biorą się zawody i wyniki zainteresowań.",
            "De unde vin meseriile și scorurile de interese.",
            "من أين تأتي المهن ودرجات الاهتمام.");
        Add("Occ.SourcesEscoNl",
            "Lobsy gebruikt ESCO v1.2.1 en heeft de koppeling voor een aantal beroepen aangepast.",
            "Lobsy uses ESCO v1.2.1 and has adjusted the link for some jobs.",
            "Lobsy używa ESCO v1.2.1 i zmieniło powiązanie przy części zawodów.",
            "Lobsy folosește ESCO v1.2.1 și a ajustat legătura pentru unele meserii.",
            "يستخدم Lobsy تصنيف ESCO v1.2.1 وقد عدّل الربط لبعض المهن.");
        Add("Footer.Sources",
            "Bronnen",
            "Sources",
            "Źródła",
            "Surse",
            "المصادر");
        Add("Seo.SourcesTitle",
            "Bronnen",
            "Sources",
            "Źródła",
            "Surse",
            "المصادر");
        Add("Seo.SourcesDescription",
            "Waar Lobsy de beroepen en interessescores vandaan haalt: ESCO, O*NET en CBS.",
            "Where Lobsy gets jobs and interest scores: ESCO, O*NET and CBS.",
            "Skąd Lobsy bierze zawody i wyniki: ESCO, O*NET i CBS.",
            "De unde ia Lobsy meseriile și scorurile: ESCO, O*NET și CBS.",
            "من أين يأخذ Lobsy المهن والدرجات: ESCO وO*NET وCBS.");
    }
}
