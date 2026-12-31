namespace Jobsy.Web.Localization;

/// <summary>Admin shell / nav / shared UI strings (nl final; en + natural pl/ro/ar).</summary>
public static class UiStringsAdmin
{
    public static void MergeAll(
        Dictionary<string, string> nl, Dictionary<string, string> en,
        Dictionary<string, string> pl, Dictionary<string, string> ro,
        Dictionary<string, string> ar)
    {
        void Add(string key, string nlText, string enText, string? plText = null, string? roText = null, string? arText = null)
        {
            nl[key] = nlText;
            en[key] = enText;
            pl[key] = plText ?? enText;
            ro[key] = roText ?? enText;
            ar[key] = arText ?? enText;
        }

        // Groups
        Add("AdminNav.Group.Overview", "Overzicht", "Overview", "Przegląd", "Prezentare", "نظرة عامة");
        Add("AdminNav.Group.Users", "Gebruikers & rollen", "Users & roles", "Użytkownicy i role", "Utilizatori și roluri", "المستخدمون والأدوار");
        Add("AdminNav.Group.Organisations", "Organisaties", "Organisations", "Organizacje", "Organizații", "المنظمات");
        Add("AdminNav.Group.Candidates", "Kandidaten & tests", "Candidates & tests", "Kandydaci i testy", "Candidați și teste", "المرشحون والاختبارات");
        Add("AdminNav.Group.Vacancies", "Vacatures & matching", "Vacancies & matching", "Oferty i matching", "Joburi și matching", "الوظائف والمطابقة");
        Add("AdminNav.Group.Finance", "Financiën", "Finance", "Finanse", "Finanțe", "المالية");
        Add("AdminNav.Group.Content", "Content & opleidingen", "Content & training", "Treść i szkolenia", "Conținut și training", "المحتوى والتدريب");
        Add("AdminNav.Group.Settings", "Platforminstellingen", "Platform settings", "Ustawienia platformy", "Setări platformă", "إعدادات المنصة");
        Add("AdminNav.Group.Security", "Beveiliging & audit", "Security & audit", "Bezpieczeństwo i audyt", "Securitate și audit", "الأمن والتدقيق");

        // Items (= h1 = crumb)
        Add("AdminNav.Dashboard", "Dashboard", "Dashboard", "Panel", "Tablou", "لوحة التحكم");
        Add("AdminNav.Todo", "Te doen", "To do", "Do zrobienia", "De făcut", "للقيام");
        Add("AdminNav.BeheerTaken", "To-do lijst", "To-do list", "Lista zadań", "Listă to-do", "قائمة المهام");
        Add("AdminBeheerTaken.Lead", "Beheer je eigen taken: teksten, deadlines en voortgang. Alleen zichtbaar voor beheerders.", "Manage your own tasks: copy, deadlines and progress. Admins only.", "Zarządzaj własnymi zadaniami. Tylko admin.", "Gestionează taskurile tale. Doar admin.", "إدارة مهامك. للمسؤولين فقط.");
        Add("AdminBeheerTaken.New", "Nieuwe to-do", "New to-do", "Nowe zadanie", "To-do nou", "مهمة جديدة");
        Add("AdminBeheerTaken.Empty", "Geen to-do's. Voeg er een toe of pas het filter aan.", "No to-dos. Add one or change the filter.", "Brak zadań.", "Fără to-do-uri.", "لا مهام.");
        Add("AdminBeheerTaken.FilterStatus", "Status", "Status", "Status", "Status", "الحالة");
        Add("AdminBeheerTaken.Col.Title", "Titel", "Title", "Tytuł", "Titlu", "العنوان");
        Add("AdminBeheerTaken.Col.Category", "Categorie", "Category", "Kategoria", "Categorie", "الفئة");
        Add("AdminBeheerTaken.Col.Priority", "Prioriteit", "Priority", "Priorytet", "Prioritate", "الأولوية");
        Add("AdminBeheerTaken.Col.Status", "Status", "Status", "Status", "Status", "الحالة");
        Add("AdminBeheerTaken.Col.Due", "Deadline", "Due date", "Termin", "Termen", "الموعد");
        Add("AdminBeheerTaken.Col.Meta", "Bijgewerkt", "Updated", "Zaktualizowano", "Actualizat", "محدّث");
        Add("AdminBeheerTaken.Label.Title", "Titel", "Title", "Tytuł", "Titlu", "العنوان");
        Add("AdminBeheerTaken.Label.Body", "Tekst / inhoud", "Body text", "Treść", "Conținut", "النص");
        Add("AdminBeheerTaken.Label.Due", "Deadline (optioneel)", "Due date (optional)", "Termin (opcjonalnie)", "Termen (opțional)", "الموعد (اختياري)");
        Add("AdminBeheerTaken.Label.Priority", "Prioriteit", "Priority", "Priorytet", "Prioritate", "الأولوية");
        Add("AdminBeheerTaken.Label.Status", "Status", "Status", "Status", "Status", "الحالة");
        Add("AdminBeheerTaken.Label.Category", "Categorie", "Category", "Kategoria", "Categorie", "الفئة");
        Add("AdminBeheerTaken.CopyBody", "Kopieer tekst", "Copy text", "Kopiuj tekst", "Copiază textul", "نسخ النص");
        Add("AdminBeheerTaken.Copied", "Gekopieerd", "Copied", "Skopiowano", "Copiat", "تم النسخ");
        Add("AdminBeheerTaken.MarkDone", "Markeer klaar", "Mark done", "Oznacz jako gotowe", "Marchează gata", "تمييز كمنجز");
        Add("AdminBeheerTaken.DeleteTitle", "To-do verwijderen?", "Delete to-do?", "Usunąć to-do?", "Ștergi to-do?", "حذف المهمة؟");
        Add("AdminBeheerTaken.DeleteLead", "Dit kan niet ongedaan. De actie komt in het auditlog.", "This cannot be undone. The action is audited.", "Nie można cofnąć.", "Nu poate fi anulat.", "لا يمكن التراجع.");
        Add("AdminBeheerTaken.Priority.Laag", "Laag", "Low", "Niski", "Scăzut", "منخفض");
        Add("AdminBeheerTaken.Priority.Normaal", "Normaal", "Normal", "Normalny", "Normal", "عادي");
        Add("AdminBeheerTaken.Priority.Hoog", "Hoog", "High", "Wysoki", "Ridicat", "مرتفع");
        Add("AdminBeheerTaken.Status.Open", "Open", "Open", "Otwarte", "Deschis", "مفتوح");
        Add("AdminBeheerTaken.Status.Bezig", "Bezig", "In progress", "W toku", "În lucru", "قيد التنفيذ");
        Add("AdminBeheerTaken.Status.Klaar", "Klaar", "Done", "Gotowe", "Gata", "منجز");
        Add("AdminBeheerTaken.StatusFilter.All", "Alle statussen", "All statuses", "Wszystkie statusy", "Toate statusurile", "كل الحالات");
        Add("AdminBeheerTaken.CreatedBy", "Aangemaakt", "Created", "Utworzono", "Creat", "أُنشئ");
        Add("AdminBeheerTaken.UpdatedBy", "Bijgewerkt door", "Updated by", "Zaktualizował", "Actualizat de", "حدّثه");
        Add("AdminNav.Feedback", "Feedback", "Feedback", "Opinie", "Feedback", "ملاحظات");
        Add("AdminNav.AllUsers", "Alle gebruikers", "All users", "Wszyscy użytkownicy", "Toți utilizatorii", "كل المستخدمين");
        Add("AdminNav.Roles", "Rollen & rechten", "Roles & permissions", "Role i uprawnienia", "Roluri și drepturi", "الأدوار والصلاحيات");
        Add("AdminNav.SalesAmbassadors", "Sales & ambassadeurs", "Sales & ambassadors", "Sprzedaż i ambasadorzy", "Sales și ambasadori", "المبيعات والسفراء");
        Add("AdminNav.Companies", "Bedrijven & vestigingen", "Companies & branches", "Firmy i oddziały", "Companii și filiale", "الشركات والفروع");
        Add("AdminNav.PassportPartners", "Paspoortpartners", "Passport partners", "Partnerzy paszportu", "Parteneri de pașaport", "شركاء الجواز");
        Add("AdminNav.Regions", "Regio's & domeinen", "Regions & domains", "Regiony i domeny", "Regiuni și domenii", "المناطق والنطاقات");
        Add("AdminNav.Requests", "Aanvragen", "Requests", "Wnioski", "Cereri", "الطلبات");
        Add("AdminNav.Candidates", "Kandidaten", "Candidates", "Kandydaci", "Candidați", "المرشحون");
        Add("AdminNav.Research", "Testonderzoek", "Test research", "Badania testów", "Cercetare teste", "بحث الاختبارات");
        Add("AdminNav.Vacancies", "Vacatures", "Vacancies", "Oferty", "Joburi", "الوظائف");
        Add("AdminNav.Ats", "ATS-import", "ATS import", "Import ATS", "Import ATS", "استيراد ATS");
        Add("AdminNav.Moderation", "Moderatie", "Moderation", "Moderacja", "Moderare", "الإشراف");
        Add("AdminNav.CategoriesWages", "Categorieën & salaris", "Categories & wages", "Kategorie i wynagrodzenia", "Categorii și salarii", "الفئات والرواتب");
        Add("AdminNav.Revenue", "Omzet & transacties", "Revenue & transactions", "Przychody i transakcje", "Venituri și tranzacții", "الإيرادات والمعاملات");
        Add("AdminNav.Pricing", "Prijzen & pakketten", "Prices & packages", "Ceny i pakiety", "Prețuri și pachete", "الأسعار والباقات");
        Add("AdminNav.Goodwill", "Goodwill & tokens", "Goodwill & tokens", "Goodwill i tokeny", "Goodwill și tokenuri", "حسن النية والرموز");
        Add("AdminNav.Payouts", "Uitbetalingen & btw", "Payouts & VAT", "Wypłaty i VAT", "Plăți și TVA", "المدفوعات وضريبة القيمة المضافة");
        Add("AdminNav.Flyer", "Werkgeversflyer", "Employer flyer", "Ulotka dla pracodawców", "Flyer pentru angajatori", "نشرة أصحاب العمل");
        Add("AdminNav.Training", "Opleidingen", "Training", "Szkolenia", "Traininguri", "التدريب");
        Add("AdminNav.DayInLife", "Dag in het leven", "Day in the life", "Dzień z życia", "Zi din viață", "يوم في الحياة");
        Add("AdminNav.Masterdata", "Stamgegevens", "Master data", "Dane podstawowe", "Date de bază", "البيانات الأساسية");
        Add("AdminNav.Emails", "E-mails & meldingen", "E-mails & notifications", "E-maile i powiadomienia", "E-mailuri și notificări", "البريد والإشعارات");
        Add("AdminNav.Features", "Functies", "Features", "Funkcje", "Funcții", "الميزات");
        Add("AdminNav.General", "Algemeen", "General", "Ogólne", "General", "عام");
        Add("AdminNav.Integrations", "Integraties & API", "Integrations & API", "Integracje i API", "Integrări și API", "التكاملات وAPI");
        Add("AdminNav.AuditLog", "Auditlog", "Audit log", "Dziennik audytu", "Jurnal de audit", "سجل التدقيق");
        Add("AdminNav.DataAccess", "Gegevensinzage", "Data access", "Dostęp do danych", "Acces la date", "الاطلاع على البيانات");
        Add("AdminNav.MfaSessions", "2FA & sessies", "2FA & sessions", "2FA i sesje", "2FA și sesiuni", "2FA والجلسات");
        Add("AdminNav.Privacy", "Privacy & AVG", "Privacy & GDPR", "Prywatność i RODO", "Confidențialitate și GDPR", "الخصوصية وAVG");
        Add("AdminNav.SystemLogs", "Systeemlogs", "System logs", "Logi systemowe", "Jurnale de sistem", "سجلات النظام");
        Add("AdminNav.ReferenceMisuse", "Meldingen referent", "Referee reports", "Zgłoszenia referenta", "Rapoarte referent", "بلاغات المرجع");

        // Shell
        Add("AdminShell.Beheer", "Beheer", "Admin", "Administracja", "Administrare", "الإدارة");
        Add("AdminShell.Breadcrumb", "Kruimelpad", "Breadcrumb", "Ścieżka", "Breadcrumb", "مسار التنقل");
        Add("AdminShell.ToLobsy", "Naar Lobsy", "To Lobsy", "Do Lobsy", "Către Lobsy", "إلى Lobsy");
        Add("AdminShell.ToAdmin", "Beheer", "Admin", "Administracja", "Administrare", "الإدارة");
        Add("AdminShell.OpenMenu", "Menu openen", "Open menu", "Otwórz menu", "Deschide meniul", "فتح القائمة");
        Add("AdminShell.CloseMenu", "Menu sluiten", "Close menu", "Zamknij menu", "Închide meniul", "إغلاق القائمة");
        Add("AdminShell.SearchPlaceholder", "Zoek gebruiker, bedrijf, vacature of factuur…", "Search user, company, vacancy or invoice…", "Szukaj użytkownika, firmy, oferty lub faktury…", "Caută utilizator, firmă, job sau factură…", "ابحث عن مستخدم أو شركة أو وظيفة أو فاتورة…");
        Add("AdminShell.SearchShortcut", "Ctrl K", "Ctrl K");
        Add("AdminShell.SearchOpen", "Zoeken", "Search", "Szukaj", "Căutare", "بحث");
        Add("AdminShell.SearchNoResults", "Geen resultaten", "No results", "Brak wyników", "Niciun rezultat", "لا نتائج");
        Add("AdminShell.SearchUsers", "Gebruikers", "Users", "Użytkownicy", "Utilizatori", "المستخدمون");
        Add("AdminShell.SearchOrgs", "Organisaties", "Organisations", "Organizacje", "Organizații", "المنظمات");
        Add("AdminShell.SearchVacancies", "Vacatures", "Vacancies", "Oferty", "Joburi", "الوظائف");
        Add("AdminShell.SearchInvoices", "Facturen", "Invoices", "Faktury", "Facturi", "الفواتير");
        Add("AdminShell.RoleAdmin", "Beheerder", "Administrator", "Administrator", "Administrator", "مسؤول");
        Add("AdminShell.MfaActive", "2FA actief", "2FA active", "2FA aktywne", "2FA activ", "2FA نشط");
        Add("AdminShell.EnvAcceptatieTitle", "Je werkt in Acceptatie", "You are in Acceptatie", "Pracujesz w Acceptatie", "Lucrezi în Acceptatie", "أنت في Acceptatie");
        Add("AdminShell.EnvProductieTitle", "Let op: dit is Productie", "Warning: this is Production", "Uwaga: to jest produkcja", "Atenție: aceasta este producția", "تحذير: هذه بيئة الإنتاج");
        Add("AdminShell.EnvLokaalTitle", "Je werkt lokaal", "You are on a local environment", "Pracujesz lokalnie", "Lucrezi local", "أنت في بيئة محلية");
        Add("AdminShell.CompanyLead", "Gegevens van Lobsy zelf, voor facturen en e-mails.", "Lobsy's own company details, for invoices and e-mails.", "Dane samej Lobsy, do faktur i e-maili.", "Datele Lobsy pentru facturi și e-mailuri.", "بيانات Lobsy نفسها للفواتير والبريد.");

        // Pillar shell (admin-pijlers)
        Add("AdminPillar.Algemeen", "Algemeen", "General", "Ogólne", "General", "عام");
        Add("AdminPillar.Scholen", "Scholen", "Schools", "Szkoły", "Școli", "المدارس");
        Add("AdminPillar.Onboarding", "Onboarding", "Onboarding", "Onboarding", "Onboarding", "الانضمام");
        Add("AdminPillar.Vacatures", "Vacatures", "Vacancies", "Oferty", "Joburi", "الوظائف");
        Add("AdminPillar.MainNav", "Hoofdnavigatie beheer", "Admin main navigation", "Główna nawigacja admina", "Navigare principală admin", "التنقل الرئيسي");
        Add("AdminPillar.SubNav", "Subnavigatie", "Sub navigation", "Podnawigacja", "Sub-navigare", "التنقل الفرعي");
        Add("AdminPillar.BeherenNav", "Beheerpagina's", "Manage pages", "Strony zarządzania", "Pagini de gestionare", "صفحات الإدارة");
        Add("AdminPillar.Sub.Overzicht", "Overzicht", "Overview", "Przegląd", "Prezentare", "نظرة عامة");
        Add("AdminPillar.Sub.Dashboard", "Dashboard", "Dashboard", "Panel", "Tablou", "لوحة");
        Add("AdminPillar.Sub.Beheren", "Beheren", "Manage", "Zarządzaj", "Gestionează", "إدارة");
        Add("AdminPillar.Sub.Accounts", "Accounts", "Accounts", "Konta", "Conturi", "الحسابات");
        Add("AdminPillar.Sub.Instellingen", "Instellingen", "Settings", "Ustawienia", "Setări", "الإعدادات");
        Add("AdminPillar.Sub.Gebruikers", "Gebruikers & rollen", "Users & roles", "Użytkownicy i role", "Utilizatori și roluri", "المستخدمون والأدوار");
        Add("AdminPillar.Sub.Financien", "Financiën", "Finance", "Finanse", "Finanțe", "المالية");
        Add("AdminPillar.Sub.Content", "Content", "Content", "Treść", "Conținut", "المحتوى");
        Add("AdminPillar.Sub.Beveiliging", "Beveiliging & systeem", "Security & system", "Bezpieczeństwo i system", "Securitate și sistem", "الأمن والنظام");
        Add("AdminPillar.Action.School", "+ School aanmaken", "+ Create school", "+ Dodaj szkołę", "+ Creează școală", "+ إنشاء مدرسة");
        Add("AdminPillar.Action.Candidate", "+ Kandidaat aanmaken", "+ Create candidate", "+ Dodaj kandydata", "+ Creează candidat", "+ إنشاء مرشح");
        Add("AdminPillar.Action.Vacancy", "+ Vacature aanmaken", "+ Create vacancy", "+ Dodaj ofertę", "+ Creează job", "+ إنشاء وظيفة");
        Add("AdminPillar.ToPillar", "Naar {0} →", "Go to {0} →", "Idź do {0} →", "Mergi la {0} →", "انتقل إلى {0} →");
        Add("AdminPillar.Overview.Lead", "Platformbreed overzicht met de drie pijlers, taken en snelle links.", "Platform overview with three pillars, tasks and quick links.", "Przegląd platformy z trzema filarami.", "Prezentare platformă cu trei piloni.", "نظرة عامة على المنصة.");
        Add("AdminPillar.Overview.PillarLead.Scholen", "Scholen, klassen en tests op platformniveau.", "Schools, classes and tests at platform level.", "Szkoły, klasy i testy.", "Școli, clase și teste.", "المدارس والصفوف والاختبارات.");
        Add("AdminPillar.Overview.PillarLead.Onboarding", "Kandidaten en onboarding op het platform.", "Candidates and onboarding on the platform.", "Kandydaci i onboarding.", "Candidați și onboarding.", "المرشحون والانضمام.");
        Add("AdminPillar.Overview.PillarLead.Vacatures", "Vacatures, werkgevers en matching.", "Vacancies, employers and matching.", "Oferty, pracodawcy i matching.", "Joburi, angajatori și matching.", "الوظائف وأصحاب العمل.");
        Add("AdminPillar.Overview.BeheerTitle", "Algemeen beheer", "General admin", "Ogólna administracja", "Administrare generală", "إدارة عامة");
        Add("AdminPillar.Dash.Attention", "Aandacht nodig", "Needs attention", "Wymaga uwagi", "Necesită atenție", "يحتاج انتباهًا");
        Add("AdminPillar.Dash.Quick", "Snel naar", "Quick links", "Szybkie linki", "Linkuri rapide", "روابط سريعة");
        Add("AdminPillar.Dash.NotAvailable", "Nog niet beschikbaar", "Not available yet", "Jeszcze niedostępne", "Încă indisponibil", "غير متاح بعد");
        Add("AdminPillar.Settings.For", "Instellingen voor {0}", "Settings for {0}", "Ustawienia dla {0}", "Setări pentru {0}", "إعدادات {0}");
        Add("AdminPillar.Settings.Mirror", "Ook onder {0} ↗", "Also under {0} ↗", "Także pod {0} ↗", "Și sub {0} ↗", "أيضًا تحت {0} ↗");
        Add("AdminPillar.Settings.NoneGroup", "Alleen hier (hoort bij geen pijler)", "Only here (no pillar)", "Tylko tutaj (bez filaru)", "Doar aici (fără pilon)", "هنا فقط (بدون ركيزة)");
        Add("AdminPillar.Confirm.Title", "Weet je het zeker?", "Are you sure?", "Na pewno?", "Ești sigur?", "هل أنت متأكد؟");
        Add("AdminPillar.Confirm.ImpactOff", "Wat gebeurt er als je dit uitzet?", "What happens if you turn this off?", "Co się stanie po wyłączeniu?", "Ce se întâmplă dacă oprești?", "ماذا يحدث عند الإيقاف؟");
        Add("AdminPillar.Confirm.ImpactOn", "Wat gebeurt er als je dit aanzet?", "What happens if you turn this on?", "Co się stanie po włączeniu?", "Ce se întâmplă dacă pornești?", "ماذا يحدث عند التشغيل؟");
        Add("AdminPillar.Confirm.Who", "Wie merkt het?", "Who is affected?", "Kogo to dotyczy?", "Cine este afectat?", "من يتأثر؟");
        Add("AdminPillar.Confirm.YesOff", "Ja, zet uit", "Yes, turn off", "Tak, wyłącz", "Da, oprește", "نعم، أوقف");
        Add("AdminPillar.Confirm.YesOn", "Ja, zet aan", "Yes, turn on", "Tak, włącz", "Da, pornește", "نعم، شغّل");
        Add("AdminPillar.Switch.On", "Aan", "On", "Wł.", "Pornit", "تشغيل");
        Add("AdminPillar.Switch.Off", "Uit", "Off", "Wył.", "Oprit", "إيقاف");
        Add("AdminPillar.Confirm.WhoDefault", "Beheerders en gebruikers van het betrokken onderdeel.", "Admins and users of the affected area.", "Administratorzy i użytkownicy obszaru.", "Administratorii și utilizatorii zonei.", "المسؤولون ومستخدمو الجزء المعني.");
        Add("AdminPillar.Confirm.Neutral", "De instelling wijzigt direct na bevestigen.", "The setting changes right after you confirm.", "Ustawienie zmieni się po potwierdzeniu.", "Setarea se schimbă după confirmare.", "يتغيّر الإعداد بعد التأكيد.");
        Add("AdminPillar.Settings.Group.ScholenOnOff", "Scholen aan of uit", "Schools on or off", "Szkoły wł./wył.", "Școli pornit/oprit", "المدارس تشغيل/إيقاف");
        Add("AdminPillar.Settings.Group.Paspoorten", "Paspoorten", "Passports", "Paszporty", "Pașapoarte", "الجوازات");
        Add("AdminPillar.Settings.Group.VragenResultaten", "Vragen en resultaten", "Questions and results", "Pytania i wyniki", "Întrebări și rezultate", "الأسئلة والنتائج");
        Add("AdminPillar.Settings.Group.Bewaartermijn", "Bewaartermijn", "Retention", "Retencja", "Reținere", "فترة الاحتفاظ");
        Add("AdminPillar.Settings.Group.StartLobsy", "Starten met Lobsy", "Getting started with Lobsy", "Start z Lobsy", "Pornire cu Lobsy", "البدء مع Lobsy");
        Add("AdminPillar.Settings.Group.TestsRapporten", "Tests en rapporten", "Tests and reports", "Testy i raporty", "Teste și rapoarte", "الاختبارات والتقارير");
        Add("AdminPillar.Settings.Group.VertrouwenPrivacy", "Vertrouwen en privacy", "Trust and privacy", "Zaufanie i prywatność", "Încredere și confidențialitate", "الثقة والخصوصية");
        Add("AdminPillar.Settings.Group.ContactHerinneringen", "Contact en herinneringen", "Contact and reminders", "Kontakt i przypomnienia", "Contact și memento-uri", "التواصل والتذكيرات");
        Add("AdminPillar.Settings.Group.AdviesCoach", "Advies en coach", "Advice and coach", "Porady i coach", "Sfaturi și coach", "النصائح والمدرب");
        Add("AdminPillar.Settings.Group.OnderzoekPartners", "Onderzoek en partners", "Research and partners", "Badania i partnerzy", "Cercetare și parteneri", "البحث والشركاء");
        Add("AdminPillar.Settings.Group.VacaturesOnOff", "Vacatures aan of uit", "Vacancies on or off", "Oferty wł./wył.", "Joburi pornit/oprit", "الوظائف تشغيل/إيقاف");
        Add("AdminPillar.Settings.Group.PlaatsenControleren", "Plaatsen en controleren", "Publishing and review", "Publikacja i kontrola", "Publicare și control", "النشر والمراجعة");
        Add("AdminPillar.Settings.Group.MatchingNaMatch", "Matching en na de match", "Matching and after match", "Matching i po matchu", "Matching și după match", "المطابقة وبعدها");
        Add("AdminPillar.Settings.Group.WerkgeversBedrijven", "Werkgevers en bedrijven", "Employers and companies", "Pracodawcy i firmy", "Angajatori și companii", "أصحاب العمل والشركات");
        Add("AdminPillar.Settings.Group.LoopbaanApk", "Loopbaan-APK", "Career APK", "APK kariery", "APK carieră", "فحص المسار المهني");
        Add("AdminPillar.Settings.Group.GrenzenMisbruik", "Grenzen tegen misbruik", "Limits against abuse", "Limity nadużyć", "Limite împotriva abuzului", "حدود ضد الإساءة");
        Add("AdminPillar.Settings.Group.Sales", "Sales", "Sales", "Sprzedaż", "Sales", "المبيعات");
        Add("AdminPillar.Settings.Group.Beveiliging", "Beveiliging", "Security", "Bezpieczeństwo", "Securitate", "الأمن");
        Add("AdminPillar.Settings.Group.DemoTest", "Demo & test", "Demo & test", "Demo i test", "Demo și test", "تجريبي واختبار");
        Add("AdminPillar.Settings.Group.AlgemeenPlatform", "Algemeen", "General", "Ogólne", "General", "عام");

        // Tabs
        Add("AdminTabs.Categories", "Categorieën", "Categories", "Kategorie", "Categorii", "الفئات");
        Add("AdminTabs.Wages", "Salaris & WML", "Wages & WML", "Wynagrodzenia i WML", "Salarii și WML", "الرواتب وWML");
        Add("AdminTabs.Flyer", "Werkgeversflyer", "Employer flyer", "Ulotka pracodawcy", "Flyer angajator", "نشرة أصحاب العمل");
        Add("AdminTabs.Masterdata", "Stamgegevens", "Master data", "Dane podstawowe", "Date de bază", "البيانات الأساسية");
        Add("AdminTabs.Exclusivity", "Exclusiviteit stages", "Exclusivity stages", "Etapy wyłączności", "Etape exclusivitate", "مراحل الحصرية");
        Add("AdminTabs.Integrations", "Integraties", "Integrations", "Integracje", "Integrări", "التكاملات");
        Add("AdminTabs.ApiKeys", "API-sleutels", "API keys", "Klucze API", "Chei API", "مفاتيح API");
        Add("AdminTabs.SalesManagers", "Salesmanagers", "Sales managers", "Menedżerowie sprzedaży", "Manageri de vânzări", "مديرو المبيعات");
        Add("AdminTabs.Ambassadors", "Ambassadeurs", "Ambassadors", "Ambasadorzy", "Ambasadori", "السفراء");

        // Shared UI primitives
        Add("AdminUi.Empty", "Nog niets hier.", "Nothing here yet.", "Na razie nic tu nie ma.", "Încă nu e nimic aici.", "لا يوجد شيء هنا بعد.");
        Add("AdminUi.Loading", "Laden…", "Loading…", "Ładowanie…", "Se încarcă…", "جارٍ التحميل…");
        Add("AdminUi.Selected", "{0} geselecteerd", "{0} selected", "{0} zaznaczonych", "{0} selectate", "{0} محدد");
        Add("AdminUi.ClearSelection", "Selectie wissen", "Clear selection", "Wyczyść wybór", "Șterge selecția", "مسح التحديد");
        Add("AdminUi.PrevPage", "Vorige", "Previous", "Poprzednia", "Anterior", "السابق");
        Add("AdminUi.NextPage", "Volgende", "Next", "Następna", "Următor", "التالي");
        Add("AdminUi.PageOf", "Pagina {0} van {1}", "Page {0} of {1}", "Strona {0} z {1}", "Pagina {0} din {1}", "صفحة {0} من {1}");
        Add("AdminUi.CloseDrawer", "Sluiten", "Close", "Zamknij", "Închide", "إغلاق");
        Add("AdminUi.FilterSearch", "Zoeken…", "Search…", "Szukaj…", "Căutare…", "بحث…");
        Add("AdminUi.All", "Alles", "All", "Wszystko", "Tot", "الكل");

        // Dashboard (02)
        Add("AdminDash.Lead", "alles wat vandaag aandacht vraagt op één plek.", "everything that needs attention today in one place.", "wszystko, co dziś wymaga uwagi, w jednym miejscu.", "tot ce cere atenție azi într-un singur loc.", "كل ما يحتاج انتباهًا اليوم في مكان واحد.");
        Add("AdminDash.Greeting.Morning", "Goedemorgen", "Good morning", "Dzień dobry", "Bună dimineața", "صباح الخير");
        Add("AdminDash.Greeting.Afternoon", "Goedemiddag", "Good afternoon", "Dzień dobry", "Bună ziua", "مساء الخير");
        Add("AdminDash.Greeting.Evening", "Goedenavond", "Good evening", "Dobry wieczór", "Bună seara", "مساء الخير");
        Add("AdminDash.Period", "Periode", "Period", "Okres", "Perioadă", "الفترة");
        Add("AdminDash.Period.Today", "Vandaag", "Today", "Dziś", "Azi", "اليوم");
        Add("AdminDash.Period.Week", "7 dagen", "7 days", "7 dni", "7 zile", "7 أيام");
        Add("AdminDash.Period.Month", "30 dagen", "30 days", "30 dni", "30 zile", "30 يومًا");
        Add("AdminDash.Period.Quarter", "Kwartaal", "Quarter", "Kwartał", "Trimestru", "ربع سنة");
        Add("AdminDash.Period.TodayShort", "vandaag", "today", "dziś", "azi", "اليوم");
        Add("AdminDash.Period.WeekShort", "7 d", "7 days", "7 dni", "7 zile", "٧ أيام");
        Add("AdminDash.Period.MonthShort", "30 d", "30 days", "30 dni", "30 zile", "٣٠ يومًا");
        Add("AdminDash.Period.QuarterShort", "kwartaal", "quarter", "kwartał", "trimestru", "ربع");
        Add("AdminDash.Kpi.Candidates", "Actieve kandidaten", "Active candidates", "Aktywni kandydaci", "Candidați activi", "مرشحون نشطون");
        Add("AdminDash.Kpi.Employers", "Actieve werkgevers", "Active employers", "Aktywni pracodawcy", "Angajatori activi", "أصحاب عمل نشطون");
        Add("AdminDash.Kpi.Vacancies", "Vacatures live", "Live vacancies", "Oferty live", "Joburi live", "وظائف مباشرة");
        Add("AdminDash.Kpi.Applications", "Sollicitaties", "Applications", "Aplikacje", "Aplicări", "طلبات");
        Add("AdminDash.Kpi.Revenue", "Omzet", "Revenue", "Przychód", "Venit", "الإيرادات");
        Add("AdminDash.Todo.ViewAll", "Alles bekijken →", "View all →", "Zobacz wszystko →", "Vezi tot →", "عرض الكل →");
        Add("AdminDash.Todo.Empty", "Niets te doen. Mooi zo.", "Nothing to do. Nice.", "Nic do zrobienia. Super.", "Nimic de făcut. Super.", "لا مهام. رائع.");
        Add("AdminDash.Todo.EmptyHint", "We laten het hier zien zodra er iets is.", "We'll show items here as soon as there are any.", "Pokażemy je tutaj, gdy coś się pojawi.", "Le arătăm aici când apar.", "نظهرها هنا فورًا عند وجود شيء.");
        Add("AdminDash.Todo.PageLead", "Alles wat nu aandacht vraagt, op één plek.", "Everything that needs attention now, in one place.", "Wszystko, co wymaga uwagi, w jednym miejscu.", "Tot ce cere atenție acum, într-un loc.", "كل ما يحتاج انتباهًا الآن في مكان واحد.");
        Add("AdminDash.SystemStatus", "Systeemstatus", "System status", "Status systemu", "Stare sistem", "حالة النظام");
        Add("AdminDash.SystemLogsLink", "Systeemlogs →", "System logs →", "Logi systemowe →", "Jurnale →", "سجلات النظام →");
        Add("AdminDash.PlatformMode", "Platform-modus", "Platform mode", "Tryb platformy", "Mod platformă", "وضع المنصة");
        Add("AdminDash.FeaturesLink", "Functies →", "Features →", "Funkcje →", "Funcții →", "الميزات →");
        Add("AdminDash.AllKpis", "Alle KPI's en drilldown", "All KPIs and drilldown", "Wszystkie KPI i drilldown", "Toate KPI și drilldown", "كل مؤشرات الأداء والتفصيل");
        Add("AdminDash.Mode.AiModeration", "AI-vacaturemoderatie", "AI vacancy moderation", "Moderacja AI ofert", "Moderare AI joburi", "إشراف AI على الوظائف");
        Add("AdminDash.Mode.Mfa", "Tweestapsverificatie", "Two-factor authentication", "Uwierzytelnianie dwuskładnikowe", "Autentificare în doi pași", "التحقق بخطوتين");
        Add("AdminDash.Mode.On", "Aan", "On", "Włączone", "Pornit", "تشغيل");
        Add("AdminDash.Mode.Off", "Uit", "Off", "Wyłączone", "Oprit", "إيقاف");
        Add("AdminDash.Mode.Required", "Verplicht", "Required", "Wymagane", "Obligatoriu", "إلزامي");
        Add("AdminDash.Moderation.Lead", "Vacatures die de AI-moderatie heeft tegengehouden. Pas de tekst aan of keur handmatig goed.", "Vacancies blocked by AI moderation. Edit the text or approve manually.", "Oferty zablokowane przez moderację AI. Edytuj tekst lub zatwierdź ręcznie.", "Joburi blocate de moderarea AI. Editează textul sau aprobă manual.", "وظائف أوقفها إشراف AI. عدّل النص أو وافق يدويًا.");

        Add("AdminTodo.KvkFailed.Title", "KvK-controle mislukt", "Chamber of Commerce check failed", "Kontrola KVK nieudana", "Verificare KvK eșuată", "فشل فحص غرفة التجارة");
        Add("AdminTodo.KvkFailed.Action", "Controleren", "Review", "Sprawdź", "Verifică", "مراجعة");
        Add("AdminTodo.Takeover.Title", "Overnameverzoek vestiging", "Branch takeover request", "Wniosek o przejęcie oddziału", "Cerere preluare filială", "طلب استحواذ على فرع");
        Add("AdminTodo.Takeover.Action", "Beoordelen", "Review", "Oceń", "Evaluează", "تقييم");
        Add("AdminTodo.Moderation.Title", "{0} vacatures gemarkeerd door moderatie", "{0} vacancies flagged by moderation", "{0} ofert oznaczonych przez moderację", "{0} joburi marcate de moderare", "{0} وظائف مميزة بالإشراف");
        Add("AdminTodo.Moderation.Action", "Bekijken", "View", "Zobacz", "Vezi", "عرض");
        Add("AdminTodo.SalesApp.Title", "Aanmelding salesmanager", "Sales manager application", "Wniosek salesmanagera", "Aplicare sales manager", "طلب مدير مبيعات");
        Add("AdminTodo.SalesApp.Action", "Beoordelen", "Assess", "Oceń", "Evaluează", "تقييم");
        Add("AdminTodo.OpenPayouts.Title", "Facturen salesmanagers open", "Open sales manager invoices", "Otwarte faktury salesmanagerów", "Facturi sales manager deschise", "فواتير مديري المبيعات المفتوحة");
        Add("AdminTodo.OpenPayouts.Action", "Bekijken", "View", "Zobacz", "Vezi", "عرض");
        Add("AdminTodo.Feedback.Title", "{0} nieuwe feedbackmeldingen", "{0} new feedback items", "{0} nowych zgłoszeń feedbacku", "{0} feedback-uri noi", "{0} ملاحظات جديدة");
        Add("AdminTodo.Feedback.Action", "Openen", "Open", "Otwórz", "Deschide", "فتح");
        Add("AdminTodo.Col.Title", "Titel", "Title", "Tytuł", "Titlu", "العنوان");
        Add("AdminTodo.Col.Area", "Onderdeel", "Area", "Obszar", "Zonă", "القسم");
        Add("AdminTodo.Col.Since", "Sinds", "Since", "Od", "De la", "منذ");
        Add("AdminTodo.Col.Severity", "Ernst", "Severity", "Ważność", "Severitate", "الخطورة");
        Add("AdminTodo.Severity.All", "Alle ernst", "All severities", "Wszystkie poziomy", "Toate nivelurile", "كل المستويات");
        Add("AdminTodo.Severity.Danger", "Kritiek", "Critical", "Krytyczne", "Critic", "حرج");
        Add("AdminTodo.Severity.Warn", "Let op", "Warning", "Ostrzeżenie", "Avertisment", "تحذير");
        Add("AdminTodo.Severity.Info", "Info", "Information", "Informacja", "Informație", "معلومة");

        // Users redesign (03)
        Add("AdminUsers.Lead",
            "Persoonsgegevens zijn standaard gemaskeerd (AVG). Inzien kan alleen via support-toegang.",
            "Personal data is masked by default (GDPR). Viewing requires support access.",
            "Dane osobowe są domyślnie zamaskowane (RODO). Podgląd wymaga dostępu support.",
            "Datele personale sunt mascate implicit (GDPR). Vizualizarea necesită acces support.",
            "البيانات الشخصية مقنّعة افتراضياً. الاطلاع يتطلب صلاحية دعم.");
        Add("AdminUsers.CandidatesLead",
            "Kandidaten op het platform. Gegevens zijn standaard gemaskeerd.",
            "Candidates on the platform. Data is masked by default.",
            "Kandydaci na platformie. Dane są domyślnie zamaskowane.",
            "Candidați pe platformă. Datele sunt mascate implicit.",
            "المرشحون على المنصة. البيانات مقنّعة افتراضياً.");
        Add("AdminUsers.RolesLead",
            "Overzicht van rollen, aantallen en of 2FA verplicht is. Geen nieuw rechtenmodel.",
            "Overview of roles, counts and whether 2FA is required. No new permissions model.",
            "Przegląd ról, liczb i obowiązku 2FA. Bez nowego modelu uprawnień.",
            "Prezentare roluri, numărări și dacă 2FA e obligatoriu. Fără model nou de drepturi.",
            "نظرة على الأدوار والأعداد وهل 2FA إلزامي. بلا نموذج صلاحيات جديد.");
        Add("AdminUsers.SalesLead",
            "Salesmanagers en ambassadeurs. Uitbetalingen staan bij Financiën.",
            "Sales managers and ambassadors. Payouts live under Finance.",
            "Menedżerowie sprzedaży i ambasadorzy. Wypłaty są w Finansach.",
            "Manageri de vânzări și ambasadori. Plățile sunt la Finanțe.",
            "مديرو المبيعات والسفراء. المدفوعات في المالية.");
        Add("AdminUsers.SalesPayoutsLink",
            "Uitbetalingen staan bij Financiën › Uitbetalingen & btw",
            "Payouts are under Finance › Payouts & VAT",
            "Wypłaty są w Finanse › Wypłaty i VAT",
            "Plățile sunt la Finanțe › Plăți și TVA",
            "المدفوعات في المالية › المدفوعات وضريبة القيمة المضافة");
        Add("AdminUsers.SearchPlaceholder", "Zoek op naam, e-mail of ID…", "Search by name, e-mail or ID…", "Szukaj po nazwisku, e-mailu lub ID…", "Caută după nume, e-mail sau ID…", "ابحث بالاسم أو البريد أو المعرّف…");
        Add("AdminUsers.FilterRole", "Rol", "Role", "Rola", "Rolul", "الدور");
        Add("AdminUsers.FilterMfa", "2FA", "2FA", "2FA", "2FA", "2FA");
        Add("AdminUsers.FilterStatus", "Status", "Status", "Status", "Status", "الحالة");
        Add("AdminUsers.FilterOrg", "Organisatie", "Organisation", "Organizacja", "Organizație", "المنظمة");
        Add("AdminUsers.Empty", "Geen gebruikers gevonden.", "No users found.", "Brak użytkowników.", "Niciun utilizator.", "لا مستخدمين.");
        Add("AdminUsers.ColUser", "Gebruiker", "User", "Użytkownik", "Utilizator", "المستخدم");
        Add("AdminUsers.ColRole", "Rol", "Role", "Rola", "Rolul", "الدور");
        Add("AdminUsers.Col.Name", "Naam", "Name", "Nazwa", "Nume", "الاسم");
        Add("AdminUsers.Col.Email", "E-mail", "Email", "Adres e-mail", "Adresă de e-mail", "البريد");
        Add("AdminUsers.Col.Role", "Rol", "Role", "Rola", "Rolul", "الدور");
        Add("AdminUsers.ColOrg", "Organisatie", "Organisation", "Organizacja", "Organizație", "المنظمة");
        Add("AdminUsers.ColMfa", "2FA", "2FA", "2FA", "2FA", "2FA");
        Add("AdminUsers.ColLastActive", "Laatst actief", "Last active", "Ostatnio aktywny", "Ultima activitate", "آخر نشاط");
        Add("AdminUsers.ColStatus", "Status", "Status", "Status", "Status", "الحالة");
        Add("AdminUsers.TabAll", "Alle", "All", "Wszyscy", "Toți", "الكل");
        Add("AdminUsers.TabCandidates", "Kandidaten", "Candidates", "Kandydaci", "Candidați", "المرشحون");
        Add("AdminUsers.TabEmployers", "Werkgevers", "Employers", "Pracodawcy", "Angajatori", "أصحاب العمل");
        Add("AdminUsers.TabSales", "Sales & partners", "Sales and partners", "Sprzedaż i partnerzy", "Sales și parteneri", "المبيعات والشركاء");
        Add("AdminUsers.TabAdmins", "Beheerders", "Admins", "Administratorzy", "Administratori", "المسؤولون");
        Add("AdminUsers.TabOverview", "Overzicht", "Overview", "Przegląd", "Prezentare", "نظرة عامة");
        Add("AdminUsers.TabRoles", "Rollen", "Roles", "Role", "Roluri", "الأدوار");
        Add("AdminUsers.TabSecurity", "Beveiliging", "Security", "Bezpieczeństwo", "Securitate", "الأمن");
        Add("AdminUsers.MfaOn", "Aan", "On", "Włączone", "Pornit", "تشغيل");
        Add("AdminUsers.MfaOff", "Niet ingesteld", "Not set up", "Nie ustawione", "Nesetat", "غير مضبوط");
        Add("AdminUsers.MfaExternal", "Via Microsoft/Google", "Through Microsoft/Google", "Przez Microsoft/Google", "Prin Microsoft/Google", "عبر Microsoft/Google");
        Add("AdminUsers.MfaExternalShort", "Via IdP", "Through IdP", "Przez IdP", "Prin IdP", "عبر IdP");
        Add("AdminUsers.StatusActive", "Actief", "Active", "Aktywny", "Activ", "نشط");
        Add("AdminUsers.StatusBlocked", "Geblokkeerd", "Blocked", "Zablokowany", "Blocat", "محظور");
        Add("AdminUsers.ActiveNow", "Nu actief", "Active now", "Aktywny teraz", "Activ acum", "نشط الآن");
        Add("AdminUsers.BulkEndSessions", "Sessies beëindigen", "End sessions", "Zakończ sesje", "Încheie sesiuni", "إنهاء الجلسات");
        Add("AdminUsers.BulkBlock", "Blokkeren", "Block", "Zablokuj", "Blochează", "حظر");
        Add("AdminUsers.BulkLead", "Geef een reden (verplicht). De actie geldt voor elke geselecteerde gebruiker.", "Provide a required reason. The action runs for each selected user.", "Podaj obowiązkowy powód.", "Oferă un motiv obligatoriu.", "قدّم سبباً إلزامياً.");
        Add("AdminUsers.BulkResult", "{0} gelukt · {1} overgeslagen", "{0} succeeded · {1} skipped", "{0} OK · {1} pominięto", "{0} reușite · {1} omise", "{0} نجحت · {1} تم تخطيها");
        Add("AdminUsers.FieldEmail", "E-mail", "E-mail", "E-mail", "E-mail", "البريد");
        Add("AdminUsers.FieldPhone", "Telefoon", "Phone", "Telefon", "Telefon", "الهاتف");
        Add("AdminUsers.FieldCreated", "Aangemaakt", "Created", "Utworzono", "Creat", "تاريخ الإنشاء");
        Add("AdminUsers.FieldEarly", "Early adopter", "Early adopter", "Wczesny użytkownik", "Adoptator timpuriu", "متبنٍ مبكر");
        Add("AdminUsers.OpenOrg", "Organisatie openen", "Open organisation", "Otwórz organizację", "Deschide organizația", "فتح المنظمة");
        Add("AdminUsers.NoMemberships", "Geen extra lidmaatschappen.", "No extra memberships.", "Brak dodatkowych członkostw.", "Fără apartenențe extra.", "لا عضويات إضافية.");
        Add("AdminUsers.RoleChangeHint", "Rol wijzigen kan voor werkgeversrollen via de organisatiepagina (PUT company-users).", "Role changes for employer roles go via the organisation page.", "Zmiana roli pracodawcy przez stronę organizacji.", "Schimbarea rolului angajator via pagina organizației.", "تغيير دور صاحب العمل عبر صفحة المنظمة.");
        Add("AdminUsers.MfaBoxTitle", "Tweestapsverificatie", "Two-factor authentication", "Uwierzytelnianie dwuskładnikowe", "Autentificare în doi pași", "التحقق بخطوتين");
        Add("AdminUsers.MfaDetailOn", "Aan · authenticator-app · ingesteld op {0}", "On · authenticator app · set up on {0}", "Włączone · aplikacja · od {0}", "Pornit · aplicație · din {0}", "تشغيل · تطبيق · منذ {0}");
        Add("AdminUsers.MfaDetailOff", "Niet ingesteld", "Not set up", "Nie ustawione", "Nesetat", "غير مضبوط");
        Add("AdminUsers.MfaDetailExternal", "Via Microsoft/Google (2FA bij je IdP)", "Via Microsoft/Google (2FA at your IdP)", "Przez Microsoft/Google (2FA w IdP)", "Via Microsoft/Google (2FA la IdP)", "عبر Microsoft/Google (2FA عند IdP)");
        Add("AdminUsers.MfaResetHelp", "Na een reset stelt de gebruiker bij de volgende login opnieuw 2FA in. Je geeft een reden op en bevestigt met je eigen 2FA-code. De actie komt in het auditlog en de gebruiker krijgt een e-mail.", "After a reset the user sets up 2FA again on next login. You provide a reason and confirm with your own 2FA code. The action is audited and the user gets an e-mail.", "Po resecie użytkownik ustawi 2FA ponownie przy logowaniu.", "După reset utilizatorul setează din nou 2FA la login.", "بعد إعادة التعيين يضبط المستخدم 2FA مجدداً عند الدخول.");
        Add("AdminUsers.MfaResetTitle", "2FA resetten voor {0}?", "Reset 2FA for {0}?", "Zresetować 2FA dla {0}?", "Resetezi 2FA pentru {0}?", "إعادة تعيين 2FA لـ {0}؟");
        Add("AdminUsers.MfaResetLead", "De authenticator wordt ontkoppeld en alle {0} sessies worden beëindigd. Bij de volgende login stelt de gebruiker 2FA opnieuw in.", "The authenticator is unlinked and all {0} sessions end. On next login the user sets up 2FA again.", "Authenticator zostanie odłączony i {0} sesji zakończonych.", "Authenticatorul e deconectat și {0} sesiuni se închid.", "يُفصل المصادّق وتُنهى {0} جلسات.");
        Add("AdminUsers.MfaResetReason", "Reden (verplicht)", "Reason (required)", "Powód (wymagany)", "Motiv (obligatoriu)", "السبب (إلزامي)");
        Add("AdminUsers.MfaResetYourCode", "Jouw 2FA-code", "Your 2FA code", "Twój kod 2FA", "Codul tău 2FA", "رمز 2FA الخاص بك");
        Add("AdminUsers.MfaResetExternalConfirm", "Bevestigd via je Microsoft/Google-sessie", "Confirmed via your Microsoft/Google session", "Potwierdzone sesją Microsoft/Google", "Confirmat via sesiunea Microsoft/Google", "مؤكّد عبر جلسة Microsoft/Google");
        Add("AdminUsers.MfaResetAuditNote", "Komt in het auditlog met jouw naam en reden. {0} krijgt hierover een e-mail.", "Goes into the audit log with your name and reason. {0} gets an e-mail.", "Trafi do dziennika audytu. {0} dostanie e-mail.", "Intră în jurnalul de audit. {0} primește e-mail.", "يُسجَّل في سجل التدقيق. {0} يتلقى بريداً.");
        Add("AdminUsers.SessionsTitle", "Actieve sessies", "Active sessions", "Aktywne sesje", "Sesiuni active", "الجلسات النشطة");
        Add("AdminUsers.EndAllSessions", "Alle sessies beëindigen", "End all sessions", "Zakończ wszystkie sesje", "Încheie toate sesiunile", "إنهاء كل الجلسات");
        Add("AdminUsers.EndSession", "Beëindigen", "End", "Zakończ", "Încheie", "إنهاء");
        Add("AdminUsers.NoSessions", "Geen actieve sessies.", "No active sessions.", "Brak aktywnych sesji.", "Nicio sesiune activă.", "لا جلسات نشطة.");
        Add("AdminUsers.SessionCurrent", "Nu actief", "Active now", "Aktywna teraz", "Activă acum", "نشطة الآن");
        Add("AdminUsers.PiiTitle", "Persoonsgegevens", "Personal data", "Dane osobowe", "Date personale", "البيانات الشخصية");
        Add("AdminUsers.PiiMaskedNote", "Gemaskeerd volgens AVG. Volledige gegevens nodig voor support? Vraag tijdelijke toegang aan (15 min, met reden). Dit wordt gelogd en de gebruiker krijgt bericht.", "Masked under GDPR. Need full data for support? Request temporary access (15 min, with reason). This is logged and the user is notified.", "Zamaskowane (RODO). Potrzebujesz pełnych danych? Poproś o tymczasowy dostęp (15 min).", "Mascate (GDPR). Ai nevoie de date complete? Cere acces temporar (15 min).", "مقنّعة وفق AVG. تحتاج بيانات كاملة؟ اطلب وصولاً مؤقتاً (15 د).");
        Add("AdminUsers.RequestSupport", "Support-toegang aanvragen", "Request support access", "Poproś o dostęp support", "Cere acces support", "طلب صلاحية دعم");
        Add("AdminUsers.GrantRemaining", "Nog {0} min · Nu intrekken", "{0} min left · Revoke now", "Jeszcze {0} min · Cofnij", "Încă {0} min · Revocă", "متبقي {0} د · إلغاء الآن");
        Add("AdminUsers.Block", "Account blokkeren", "Block account", "Zablokuj konto", "Blochează contul", "حظر الحساب");
        Add("AdminUsers.Unblock", "Deblokkeren", "Unblock", "Odblokuj", "Deblochează", "إلغاء الحظر");
        Add("AdminUsers.BlockedToast", "Account geblokkeerd.", "Account blocked.", "Konto zablokowane.", "Cont blocat.", "تم حظر الحساب.");
        Add("AdminUsers.UnblockedToast", "Account gedeblokkeerd.", "Account unblocked.", "Konto odblokowane.", "Cont deblocat.", "تم إلغاء الحظر.");
        Add("AdminUsers.RolesCount", "Aantal", "Count", "Liczba", "Număr", "العدد");
        Add("AdminUsers.RolesMfaRequired", "2FA verplicht", "2FA required", "2FA wymagane", "2FA obligatoriu", "2FA إلزامي");
        Add("AdminUsers.RolesDescription", "Beschrijving", "Description", "Opis", "Descriere", "الوصف");
        Add("AdminUsers.RolesWhat", "Wat mag deze rol?", "What can this role do?", "Co może ta rola?", "Ce poate acest rol?", "ماذا يستطيع هذا الدور؟");
        Add("AdminUsers.RolesMatrixLink", "Bekijk matrix", "View matrix", "Zobacz macierz", "Vezi matricea", "عرض المصفوفة");
        Add("AdminUsers.RolesMatrixTitle", "Rollenmatrix (samenvatting)", "Roles matrix (summary)", "Macierz ról (skrót)", "Matricea rolurilor (rezumat)", "مصفوفة الأدوار (ملخص)");
        Add("AdminUsers.RolesMatrixLead", "Samenvatting uit docs/security/roles-matrix.md. Geen nieuw rechtenmodel.", "Summary from docs/security/roles-matrix.md. No new permissions model.", "Skrót z docs/security/roles-matrix.md.", "Rezumat din docs/security/roles-matrix.md.", "ملخص من docs/security/roles-matrix.md.");
        Add("AdminUsers.RolesCapability", "Capaciteit", "Capability", "Zdolność", "Capacitate", "القدرة");
        Add("AdminUsers.Cap.OwnProfile", "Eigen profiel", "Own profile", "Własny profil", "Profil propriu", "الملف الشخصي");
        Add("AdminUsers.Cap.Vacancies", "Vacatures", "Vacancies", "Oferty", "Joburi", "الوظائف");
        Add("AdminUsers.Cap.Applications", "Sollicitaties", "Applications", "Aplikacje", "Aplicări", "الطلبات");
        Add("AdminUsers.Cap.AdminScreens", "Beheerschermen", "Admin screens", "Ekrany admina", "Ecrane admin", "شاشات الإدارة");
        Add("AdminUsers.Role.Candidate", "Kandidaat", "Candidate", "Kandydat", "Candidat", "مرشح");
        Add("AdminUsers.Role.BranchManager", "Vestigingsmanager", "Branch manager", "Kierownik oddziału", "Manager filială", "مدير فرع");
        Add("AdminUsers.Role.RegionalManager", "Regiomanager", "Regional manager", "Kierownik regionu", "Manager regional", "مدير إقليمي");
        Add("AdminUsers.Role.EnterpriseManager", "Bedrijfsmanager", "Enterprise manager", "Kierownik firmy", "Manager enterprise", "مدير الشركة");
        Add("AdminUsers.Role.Intermediary", "Intermediair", "Intermediary", "Pośrednik", "Intermediar", "وسيط");
        Add("AdminUsers.Role.Admin", "Beheerder", "Admin", "Administrator", "Administrator", "مسؤول");
        Add("AdminUsers.Role.SalesManager", "Salesmanager", "Sales manager", "Menedżer sprzedaży", "Manager vânzări", "مدير مبيعات");
        Add("AdminUsers.Role.Ambassadeur", "Ambassadeur", "Ambassador", "Ambasador", "Ambasador", "سفير");
        Add("AdminUsers.Role.SchoolAdmin", "Schoolbeheerder", "School admin", "Administrator szkoły", "Administrator școală", "مدير المدرسة");
        Add("AdminUsers.Role.Teacher", "Leraar", "Teacher", "Nauczyciel", "Profesor", "معلم");
        Add("AdminUsers.Role.Municipality", "Gemeente", "Municipality", "Gmina", "Municipalitate", "البلدية");
        Add("AdminUsers.Role.Province", "Provincie", "Province", "Prowincja", "Provincie", "المحافظة");
        Add("AdminUsers.RoleDesc.Candidate", "Solliciteert en beheert eigen profiel en tests.", "Applies and manages own profile and tests.", "Aplikuje i zarządza własnym profilem.", "Aplică și gestionează profilul propriu.", "يتقدم ويدير ملفه واختباراته.");
        Add("AdminUsers.RoleDesc.BranchManager", "Beheert één vestiging: vacatures en sollicitaties.", "Manages one branch: vacancies and applications.", "Zarządza jednym oddziałem.", "Gestionează o filială.", "يدير فرعاً واحداً.");
        Add("AdminUsers.RoleDesc.RegionalManager", "Beheert meerdere vestigingen in een regio.", "Manages multiple branches in a region.", "Zarządza oddziałami w regionie.", "Gestionează filiale în regiune.", "يدير فروعاً في منطقة.");
        Add("AdminUsers.RoleDesc.EnterpriseManager", "Beheert de gehele organisatie.", "Manages the whole organisation.", "Zarządza całą organizacją.", "Gestionează întreaga organizație.", "يدير المنظمة بالكامل.");
        Add("AdminUsers.RoleDesc.Intermediary", "Werkt namens klantorganisaties.", "Works on behalf of client organisations.", "Działa w imieniu klientów.", "Lucrează pentru organizații client.", "يعمل نيابة عن عملاء.");
        Add("AdminUsers.RoleDesc.Admin", "Volledige platformtoegang.", "Full platform access.", "Pełny dostęp do platformy.", "Acces complet la platformă.", "وصول كامل للمنصة.");
        Add("AdminUsers.RoleDesc.SalesManager", "Werft werkgevers en beheert goodwill.", "Acquires employers and manages goodwill.", "Pozyskuje pracodawców.", "Atrage angajatori.", "يستقطب أصحاب العمل.");
        Add("AdminUsers.RoleDesc.Ambassadeur", "Werft kandidaten via trackingcodes en flyers.", "Acquires candidates via tracking codes and flyers.", "Pozyskuje kandydatów.", "Atrage candidați.", "يستقطب المرشحين.");
        Add("AdminUsers.RoleDesc.SchoolAdmin", "Beheert de school: klassen, leraren en groepsbeelden.", "Manages the school: classes, teachers and group pictures.", "Zarządza szkołą: klasy, nauczyciele i obrazy grupy.", "Gestionează școala: clase, profesori și imagini de grup.", "يدير المدرسة: الصفوف والمعلمون وصور المجموعة.");
        Add("AdminUsers.RoleDesc.Teacher", "Ziet alleen de toegewezen klassen en groepsbeelden.", "Sees only assigned classes and group pictures.", "Widzi tylko przypisane klasy i obrazy grupy.", "Vede doar clasele atribuite și imaginile de grup.", "يرى فقط الصفوف المعيّنة وصور المجموعة.");
        Add("AdminUi.RangeOf", "{0}–{1} van {2}", "{0}–{1} of {2}", "{0}–{1} z {2}", "{0}–{1} din {2}", "{0}–{1} من {2}");
        Add("AdminUi.PageSize", "Per pagina", "Per page", "Na stronę", "Pe pagină", "لكل صفحة");

        // Organisations redesign (04)
        Add("AdminOrgs.Lead",
            "Klanten en intermediairs met hun vestigingen. Lobsy's eigen gegevens staan onder Platforminstellingen.",
            "Customers and intermediaries with their branches. Lobsy's own details are under Platform settings.",
            "Klienci i pośrednicy z oddziałami. Dane Lobsy są w ustawieniach platformy.",
            "Clienți și intermediari cu filialele lor. Datele Lobsy sunt la setări platformă.",
            "العملاء والوسطاء مع فروعهم. بيانات Lobsy تحت إعدادات المنصة.");
        Add("AdminOrgs.RegionsLead",
            "Domeinen bepalen branding en kaartfocus (bijv. westland.lobsy.nl). Regio's zijn groepen vestigingen binnen één organisatie.",
            "Domains drive branding and map focus (e.g. westland.lobsy.nl). Regions group branches within one organisation.",
            "Domeny sterują brandingiem i mapą. Regiony grupują oddziały w organizacji.",
            "Domeniile definesc brandingul și harta. Regiunile grupează filialele într-o organizație.",
            "النطاقات تحدد العلامة التجارية وتركيز الخريطة. المناطق تجمع الفروع داخل منظمة.");
        Add("AdminOrgs.RequestsLead",
            "KvK-controles en overnameverzoeken op één plek.",
            "Chamber of Commerce checks and takeover requests in one place.",
            "Kontrole KVK i wnioski o przejęcie w jednym miejscu.",
            "Verificări KvK și cereri de preluare într-un singur loc.",
            "فحوصات غرفة التجارة وطلبات الاستحواذ في مكان واحد.");
        Add("AdminOrgs.AddOrganisation", "Organisatie toevoegen", "Add organisation", "Dodaj organizację", "Adaugă organizație", "إضافة منظمة");
        Add("AdminOrgs.SearchPlaceholder", "Zoek op naam of KvK", "Search by name or KvK", "Szukaj po nazwie lub KvK", "Caută după nume sau KvK", "ابحث بالاسم أو KvK");
        Add("AdminOrgs.ViewMode", "Weergave", "View", "Widok", "Vizualizare", "العرض");
        Add("AdminOrgs.ViewTree", "Boom", "Tree", "Drzewo", "Arbore", "شجرة");
        Add("AdminOrgs.ViewFlat", "Plat", "Flat", "Płaski", "Listă", "مسطح");
        Add("AdminOrgs.OpenRequestsNote", "{0} registraties wachten op KvK-controle of overname.", "{0} registrations await KvK check or takeover.", "{0} rejestracji czeka na kontrolę KvK lub przejęcie.", "{0} înregistrări așteaptă verificare KvK sau preluare.", "{0} تسجيلات بانتظار فحص KvK أو استحواذ.");
        Add("AdminOrgs.OpenRequestsLink", "Aanvragen bekijken", "View requests", "Zobacz wnioski", "Vezi cererile", "عرض الطلبات");
        Add("AdminOrgs.Empty", "Geen organisaties gevonden.", "No organisations found.", "Brak organizacji.", "Nicio organizație.", "لا منظمات.");
        Add("AdminOrgs.ColOrganisation", "Organisatie", "Organisation", "Organizacja", "Organizație", "المنظمة");
        Add("AdminOrgs.ColKvk", "KvK", "CoC", "nr KVK", "nr. KvK", "رقم KvK");
        Add("AdminOrgs.ColRegion", "Regio", "Region", "Region", "Regiune", "المنطقة");
        Add("AdminOrgs.ColUsers", "Gebr.", "Users", "Użytk.", "Util.", "مستخدمون");
        Add("AdminOrgs.ColVacancies", "Vac.", "Jobs", "Oferty", "Joburi", "وظائف");
        Add("AdminOrgs.ColTokens", "Tokens", "Tok.", "Tokeny", "Tokenuri", "رموز");
        Add("AdminOrgs.ColStatus", "Status", "Status", "Status", "Status", "الحالة");
        Add("AdminOrgs.ColType", "Type", "Kind", "Typ", "Tip", "النوع");
        Add("AdminOrgs.ColDomain", "Domein", "Domain", "Domena", "Domeniu", "النطاق");
        Add("AdminOrgs.ColEnterpriseManager", "Enterprisemanager", "Enterprise manager", "Kierownik firmy", "Manager enterprise", "مدير المؤسسة");
        Add("AdminOrgs.ColPackage", "Pakket", "Package", "Pakiet", "Pachet", "الباقة");
        Add("AdminOrgs.ColBranches", "# Vestigingen", "# Branches", "# Oddziały", "# Filiale", "# فروع");
        Add("AdminOrgs.ColDisplayName", "Weergavenaam", "Display name", "Nazwa wyświetlana", "Nume afișat", "اسم العرض");
        Add("AdminOrgs.ColAddress", "Adres", "Address", "Adres firmy", "Adresă", "العنوان");
        Add("AdminOrgs.ColRequester", "Aanvrager", "Requester", "Wnioskodawca", "Solicitant", "مقدّم الطلب");
        Add("AdminOrgs.ColTarget", "Doelvestiging", "Target branch", "Docelowy oddział", "Filiala țintă", "الفرع المستهدف");
        Add("AdminOrgs.ColSince", "Sinds", "Since", "Od", "De la", "منذ");
        Add("AdminOrgs.ColAttempts", "Pogingen", "Attempts", "Próby", "Încercări", "محاولات");
        Add("AdminOrgs.ColLastAttempt", "Laatste poging", "Last attempt", "Ostatnia próba", "Ultima încercare", "آخر محاولة");
        Add("AdminOrgs.TypeEmployer", "Werkgever", "Employer", "Pracodawca", "Angajator", "صاحب عمل");
        Add("AdminOrgs.TypeIntermediary", "Intermediair", "Intermediary", "Pośrednik", "Intermediar", "وسيط");
        Add("AdminOrgs.StatusActive", "Actief", "Active", "Aktywny", "Activ", "نشط");
        Add("AdminOrgs.StatusKvkFailed", "KvK mislukt", "KvK failed", "KvK nieudane", "KvK eșuat", "فشل KvK");
        Add("AdminOrgs.StatusInactive", "Inactief", "Inactive", "Nieaktywny", "Inactiv", "غير نشط");
        Add("AdminOrgs.StatusInactiveDays", "Inactief {0} d", "Inactive {0} d", "Nieaktywny {0} d", "Inactiv {0} z", "غير نشط {0} ي");
        Add("AdminOrgs.StatusTakeover", "Overname", "Takeover", "Przejęcie", "Preluare", "استحواذ");
        Add("AdminOrgs.StatusNotLive", "Niet live", "Not live", "Nieaktywny", "Nu e live", "غير مباشر");
        Add("AdminOrgs.StatusOff", "Uit", "Off", "Wył.", "Oprit", "إيقاف");
        Add("AdminOrgs.BranchCount", "{0} vest.", "{0} br.", "{0} oddz.", "{0} fil.", "{0} فرع");
        Add("AdminOrgs.ToggleBranches", "Vestigingen tonen of verbergen", "Show or hide branches", "Pokaż lub ukryj oddziały", "Arată sau ascunde filialele", "إظهار أو إخفاء الفروع");
        Add("AdminOrgs.DetailPanel", "Organisatiedetail", "Organisation detail", "Szczegóły organizacji", "Detaliu organizație", "تفاصيل المنظمة");
        Add("AdminOrgs.CustomerSince", "klant sinds", "customer since", "klient od", "client din", "عميل منذ");
        Add("AdminOrgs.KvkVerified", "Geverifieerd", "Verified", "Zweryfikowano", "Verificat", "موثّق");
        Add("AdminOrgs.KvkFailedPill", "Mislukt", "Failed", "Nieudane", "Eșuat", "فشل");
        Add("AdminOrgs.Goodwill", "goodwill", "goodwill part", "część goodwill", "parte goodwill", "حسن نية");
        Add("AdminOrgs.TakeoverNoteTitle", "Overname aangevraagd", "Takeover requested", "Wniosek o przejęcie", "Preluare solicitată", "طُلب استحواذ");
        Add("AdminOrgs.TakeoverNoteBody", "{0} wil deze vestiging overnemen ({1}).", "{0} wants to take over this branch ({1}).", "{0} chce przejąć ten oddział ({1}).", "{0} vrea să preia această filială ({1}).", "{0} يريد الاستحواذ على هذا الفرع ({1}).");
        Add("AdminOrgs.ReviewTakeover", "Overname beoordelen", "Review takeover", "Oceń przejęcie", "Evaluează preluarea", "تقييم الاستحواذ");
        Add("AdminOrgs.GrantTokens", "Tokens geven", "Grant tokens", "Przyznaj tokeny", "Acordă tokenuri", "منح رموز");
        Add("AdminOrgs.UsersLink", "{0} gebruikers", "{0} users", "{0} użytkowników", "{0} utilizatori", "{0} مستخدمون");
        Add("AdminOrgs.KvkNumber", "KVK-nummer", "Chamber of Commerce number", "Numer KVK", "Număr KvK", "رقم غرفة التجارة");
        Add("AdminOrgs.KvkDemoHint", "Zonder live KVK-key werken demo-nummers: 12345678, 11223344, 55667788, 33445566, 44556677, 66778899, 77889900, 88990011, 99001122", "Without a live KVK key, demo numbers work: 12345678, 11223344, 55667788, …", "Bez klucza KVK działają numery demo.", "Fără cheie KvK funcționează numere demo.", "بدون مفتاح KvK تعمل أرقام تجريبية.");
        Add("AdminOrgs.LookupEstablishments", "Zoek vestigingen", "Look up branches", "Szukaj oddziałów", "Caută filiale", "ابحث عن فروع");
        Add("AdminOrgs.AlreadyRegistered", "Al geregistreerd", "Already registered", "Już zarejestrowany", "Deja înregistrat", "مسجّل مسبقاً");
        Add("AdminOrgs.AddEstablishment", "Toevoegen", "Add", "Dodaj", "Adaugă", "إضافة");
        Add("AdminOrgs.NoEstablishments", "Geen vestigingen gevonden in KVK.", "No branches found in the Chamber of Commerce registry.", "Brak oddziałów w KVK.", "Nicio filială în KvK.", "لا فروع في السجل.");
        Add("AdminOrgs.AddedAs", "'{0}' toegevoegd als {1}.", "'{0}' added as {1}.", "'{0}' dodano jako {1}.", "'{0}' adăugat ca {1}.", "أُضيف '{0}' كـ {1}.");
        Add("AdminOrgs.TabDomains", "Domeinen", "Domains", "Domeny", "Domenii", "النطاقات");
        Add("AdminOrgs.TabRegions", "Regio's", "Regions", "Regiony", "Regiuni", "المناطق");
        Add("AdminOrgs.TabKvk", "KvK-controle", "KvK check", "Kontrola KvK", "Verificare KvK", "فحص KvK");
        Add("AdminOrgs.TabTakeovers", "Overnames", "Takeovers", "Przejęcia", "Preluări", "استحواذات");
        Add("AdminOrgs.DomainsTabTitle", "CNAME / regio-hosts", "CNAME / region hosts", "CNAME / hosty regionów", "CNAME / hosturi regiune", "CNAME / مضيفو المناطق");
        Add("AdminOrgs.CnameHelpTitle", "Hoe richt ik een nieuw CNAME-subdomein in?", "How do I set up a new CNAME subdomain?", "Jak skonfigurować nową subdomenę CNAME?", "Cum configurez un subdomeniu CNAME?", "كيف أضبط نطاق فرعي CNAME؟");
        Add("AdminOrgs.CnameHelpAria", "Hulp: CNAME-subdomein inrichten", "Help: set up CNAME subdomain", "Pomoc: subdomena CNAME", "Ajutor: subdomeniu CNAME", "مساعدة: نطاق فرعي CNAME");
        Add("AdminOrgs.DomainsHint", "Koppel subdomeinen zoals westland.lobsy.nl aan regionale branding, kaartfocus en campagne-KPI's.", "Map subdomains such as westland.lobsy.nl to regional branding, map focus and campaign KPIs.", "Powiąż subdomeny z brandingiem regionalnym.", "Leagă subdomenii de branding regional.", "اربط النطاقات الفرعية بالعلامة الإقليمية.");
        Add("AdminOrgs.DomainsEmpty", "Nog geen CNAME-hosts.", "No CNAME hosts yet.", "Brak hostów CNAME.", "Niciun host CNAME.", "لا مضيفين CNAME بعد.");
        Add("AdminOrgs.NewDomain", "Nieuwe regio-host", "New region host", "Nowy host regionu", "Host regiune nou", "مضيف منطقة جديد");
        Add("AdminOrgs.EditDomain", "Regio-host bewerken", "Edit region host", "Edytuj host regionu", "Editează host regiune", "تعديل مضيف المنطقة");
        Add("AdminOrgs.DomainUpdated", "Regio-host bijgewerkt.", "Region host updated.", "Host regionu zaktualizowany.", "Host regiune actualizat.", "تم تحديث مضيف المنطقة.");
        Add("AdminOrgs.DomainAdded", "Regio-host toegevoegd.", "Region host added.", "Dodano host regionu.", "Host regiune adăugat.", "أُضيف مضيف المنطقة.");
        Add("AdminOrgs.DomainDeleted", "‘{0}’ verwijderd.", "‘{0}’ deleted.", "Usunięto ‘{0}’.", "‘{0}’ șters.", "حُذف ‘{0}’.");
        Add("AdminOrgs.Refresh", "Vernieuwen", "Refresh", "Odśwież", "Reîmprospătează", "تحديث");
        Add("AdminOrgs.RegionsManagedNote", "Beheerd door de organisatie", "Managed by the organisation", "Zarządzane przez organizację", "Gestionate de organizație", "تُدار من المنظمة");
        Add("AdminOrgs.RegionsEmpty", "Nog geen regio's.", "No regions yet.", "Brak regionów.", "Nicio regiune.", "لا مناطق بعد.");
        Add("AdminOrgs.TakeoversEmpty", "Geen openstaande overnames.", "No pending takeovers.", "Brak oczekujących przejęć.", "Nicio preluare în așteptare.", "لا استحواذات معلّقة.");
        Add("AdminOrgs.KvkEmpty", "Geen openstaande KvK-controles.", "No pending KvK checks.", "Brak kontroli KvK.", "Nicio verificare KvK.", "لا فحوصات KvK معلّقة.");
        Add("AdminOrgs.RetryKvk", "Opnieuw controleren", "Retry check", "Sprawdź ponownie", "Reîncearcă", "إعادة الفحص");
        Add("AdminOrgs.RetryDone", "KvK-controle opnieuw gestart.", "KvK check restarted.", "Ponowiono kontrolę KvK.", "Verificarea KvK a fost relansată.", "أُعيد تشغيل فحص KvK.");
        Add("AdminOrgs.Approve", "Goedkeuren", "Approve", "Zatwierdź", "Aprobă", "موافقة");
        Add("AdminOrgs.Reject", "Afwijzen", "Reject", "Odrzuć", "Respinge", "رفض");
        Add("AdminOrgs.ApproveDone", "Overname goedgekeurd.", "Takeover approved.", "Przejęcie zatwierdzone.", "Preluare aprobată.", "تمت الموافقة على الاستحواذ.");
        Add("AdminOrgs.RejectDone", "Overname afgewezen.", "Takeover rejected.", "Przejęcie odrzucone.", "Preluare respinsă.", "رُفض الاستحواذ.");
        Add("AdminOrgs.RejectTitle", "Overname afwijzen", "Reject takeover", "Odrzuć przejęcie", "Respinge preluarea", "رفض الاستحواذ");
        Add("AdminOrgs.RejectLead", "Geef een korte reden. De aanvrager wordt geïnformeerd.", "Provide a short reason. The requester will be informed.", "Podaj krótki powód.", "Oferă un motiv scurt.", "قدّم سبباً موجزاً.");
        Add("AdminOrgs.RejectReason", "Reden", "Reason", "Powód", "Motiv", "السبب");

        // Platform settings (05)
        Add("AdminSettings.FeaturesLead", "Zet onderdelen van het platform aan of uit.", "Turn platform parts on or off.", "Włącz lub wyłącz części platformy.", "Pornește sau oprește părți ale platformei.", "شغّل أو أوقف أجزاء المنصة.");
        Add("AdminSettings.PricingLead", "Prijzen, pakketten en commissies op één plek.", "Prices, packages and commissions in one place.", "Ceny, pakiety i prowizje w jednym miejscu.", "Prețuri, pachete și comisioane într-un loc.", "الأسعار والباقات والعمولات في مكان واحد.");
        Add("AdminSettings.Group.PlatformMode", "Platform-modus", "Platform mode", "Tryb platformy", "Mod platformă", "وضع المنصة");
        Add("AdminSettings.Group.PlatformMode.Desc", "Grote schakelaars die bepalen wie het platform kan gebruiken.", "Major switches that decide who can use the platform.", "Główne przełączniki kto może używać platformy.", "Comutatoare majore care decid cine poate folosi platforma.", "مفاتيح أساسية تحدد من يستخدم المنصة.");
        Add("AdminSettings.Employers.Enabled.Title", "Werkgevers actief", "Employers active", "Pracodawcy aktywni", "Angajatori activi", "أصحاب العمل نشطون");
        Add("AdminSettings.Employers.Enabled.Desc", "Kandidaten zien banen, de banenkaart en sollicitaties. Werkgevers kunnen vacatures plaatsen.", "Candidates see jobs, the job map and applications. Employers can post vacancies.", "Kandydaci widzą oferty, mapę i aplikacje. Pracodawcy mogą publikować oferty.", "Candidații văd joburi, harta și candidaturile. Angajatorii pot publica joburi.", "يرى المرشحون الوظائف وخريطة الوظائف والطلبات. يمكن لأصحاب العمل نشر الوظائف.");
        Add("AdminSettings.Employers.Enabled.ImpactOff", "Uit: kandidaten zien geen banen meer. Werkgevers kunnen niet plaatsen.", "Off: candidates no longer see jobs. Employers cannot post.", "Wył: kandydaci nie widzą ofert. Pracodawcy nie publikują.", "Oprit: candidații nu mai văd joburi. Angajatorii nu pot publica.", "إيقاف: لم يعد المرشحون يرون وظائف. لا يمكن لأصحاب العمل النشر.");
        Add("AdminSettings.EmployerPhase2.Enabled.Title", "Werkgevers fase 2 (Maqqie)", "Employer phase 2 (Maqqie)", "Pracodawcy faza 2 (Maqqie)", "Angajatori faza 2 (Maqqie)", "المرحلة 2 لأصحاب العمل (Maqqie)");
        Add("AdminSettings.EmployerPhase2.Enabled.Desc", "Accept voor tokens, Maqqie-keuze, uren doorgeven en uitzend-radius op de kaart. Vereist werkgevers aan.", "Token accept, Maqqie choice, hours entry and agency map radius. Requires employers on.", "Akcept za tokeny, wybór Maqqie, godziny i promień agencji na mapie. Wymaga włączonych pracodawców.", "Accept cu tokeni, alegere Maqqie, ore și rază agenție pe hartă. Necesită angajatori porniți.", "قبول بالتوكنات وMaqqie وساعات ونطاق الوكالة على الخريطة. يتطلب تفعيل أصحاب العمل.");
        Add("AdminSettings.EmployerPhase2.Enabled.ImpactOff", "Uit: legacy accepteren zonder token; geen Maqqie-uren.", "Off: legacy accept without token; no Maqqie hours.", "Wył: akceptacja legacy bez tokena; bez godzin Maqqie.", "Oprit: accept legacy fără token; fără ore Maqqie.", "إيقاف: قبول قديم بدون توكن؛ بدون ساعات Maqqie.");
        Add("AdminSettings.EmployerFitQuestionnaires.Enabled.Title", "Team- en vacaturefit", "Team and vacancy fit", "Dopasowanie zespołu i oferty", "Potrivire echipă și job", "ملاءمة الفريق والوظيفة");
        Add("AdminSettings.EmployerFitQuestionnaires.Enabled.Desc", "Optionele vragenlijsten voor werkcontext en teamfit bij vacatures.", "Optional questionnaires for work context and team fit on vacancies.", "Opcjonalne ankiety kontekstu pracy i dopasowania zespołu przy ofertach.", "Chestionare opționale pentru context de lucru și potrivire echipă la joburi.", "استبيانات اختيارية لسياق العمل وملاءمة الفريق في الوظائف.");
        Add("AdminSettings.AfterMatch.Enabled.Title", "Na de match", "After the match", "Po dopasowaniu", "După potrivire", "بعد المطابقة");
        Add("AdminSettings.AfterMatch.Enabled.Desc", "Gesprek plannen, berichten en uitkomst na een match tussen kandidaat en werkgever.", "Schedule interviews, messaging and outcome after a candidate–employer match.", "Planowanie rozmów, wiadomości i wynik po dopasowaniu kandydata i pracodawcy.", "Programare interviu, mesaje și rezultat după potrivire candidat–angajator.", "جدولة المقابلات والرسائل والنتيجة بعد مطابقة المرشح وصاحب العمل.");
        Add("AdminSettings.Employers.EnableConfirm",
            "Aan: kandidaten zien banen, de banenkaart en sollicitaties, en werkgevers kunnen vacatures plaatsen. Werkgevers zien geen matchpercentage en geen score. Weet je het zeker?",
            "On: candidates see jobs, the job map and applications, and employers can post vacancies. Employers do not see a match percentage or a score. Are you sure?",
            "Wł: kandydaci widzą oferty, mapę i aplikacje, a pracodawcy mogą publikować oferty. Pracodawcy nie widzą procentu dopasowania ani wyniku. Na pewno?",
            "Pornit: candidații văd joburi, harta și candidaturile, iar angajatorii pot publica joburi. Angajatorii nu văd procent de potrivire și nici scor. Ești sigur?",
            "تشغيل: يرى المرشحون الوظائف والخريطة والطلبات، ويمكن لأصحاب العمل نشر الوظائف. لا يرى أصحاب العمل نسبة تطابق ولا درجة. هل أنت متأكد؟");
        Add("AdminSettings.Passport.Enabled.Title", "Mijn Paspoort en Ontdekkingsreis", "My Passport and Discovery journey", "Mój Paszport i Podróż odkryć", "Pașaportul meu și Călătoria de descoperire", "جواز سفري ورحلة الاكتشاف");
        Add("AdminSettings.Passport.Enabled.Desc", "Nieuwe navigatie voor kandidaten: Ontdekkingsreis, Mijn Paspoort, Zoeken, Sollicitaties, Carrière. Bewaard wordt een tab onder Sollicitaties. Staat standaard aan.", "New candidate navigation: Discovery, My Passport, Search, Applications, Career. Saved becomes a tab under Applications. On by default.", "Nowa nawigacja kandydata: Odkrywanie, Mój Paszport, Szukaj, Aplikacje, Kariera. Zapisane to zakładka pod Aplikacjami. Domyślnie włączone.", "Navigație nouă pentru candidați: Descoperire, Pașaportul meu, Căutare, Candidaturi, Carieră. Salvate e tab sub Candidaturi. Pornit implicit.", "تنقل جديد للمرشحين: الاكتشاف وجواز سفري والبحث والطلبات والمسار المهني. المحفوظات تبويب تحت الطلبات. مفعّل افتراضياً.");
        Add("AdminSettings.Group.Vacancies", "Vacatures", "Vacancies", "Oferty", "Joburi", "الوظائف");
        Add("AdminSettings.Group.Vacancies.Desc", "Controle en prijsacties rond vacatures.", "Controls and price actions around vacancies.", "Kontrola i akcje cenowe wokół ofert.", "Controale și acțiuni de preț pentru joburi.", "التحكم وعروض الأسعار حول الوظائف.");
        Add("AdminSettings.Group.Scholen", "Scholen", "Schools", "Szkoły", "Școli", "المدارس");
        Add("AdminSettings.Group.Scholen.Desc", "Lobsy voor scholen: portalen, resultaten per code en bewaartermijn.", "Lobsy for schools: portals, per-code results and retention.", "Lobsy dla szkół: portale, wyniki per kod i retencja.", "Lobsy pentru școli: portaluri, rezultate pe cod și retenție.", "Lobsy للمدارس: البوابات والنتائج لكل رمز والاحتفاظ.");
        Add("AdminSettings.Group.Sales", "Sales", "Sales", "Sprzedaż", "Sales", "المبيعات");
        Add("AdminSettings.Group.Sales.Desc", "Partnerprogramma’s: ambassadeurs en gerelateerde schakelaars.", "Partner programmes: ambassadors and related switches.", "Programy partnerskie: ambasadorzy i powiązane przełączniki.", "Programe partener: ambasadori și comutatoare aferente.", "برامج الشركاء: السفراء والمفاتيح ذات الصلة.");
        Add("AdminSettings.Group.Security", "Beveiliging", "Security", "Bezpieczeństwo", "Securitate", "الأمن");
        Add("AdminSettings.Group.Security.Desc", "Inloggen, sessies en toegang tot persoonsgegevens.", "Sign-in, sessions and access to personal data.", "Logowanie, sesje i dostęp do danych osobowych.", "Autentificare, sesiuni și acces la date personale.", "تسجيل الدخول والجلسات والوصول إلى البيانات الشخصية.");
        Add("AdminSettings.Group.Demo", "Demo & test", "Demo and test", "Demo i test", "Demo și test", "تجريبي واختبار");
        Add("AdminSettings.Group.Demo.Desc", "Hulpmiddelen die nooit in Productie aan mogen staan.", "Tools that must never be on in Production.", "Narzędzia, które nigdy nie mogą być włączone na produkcji.", "Instrumente care nu trebuie pornite niciodată în producție.", "أدوات يجب ألا تُفعَّل أبداً في الإنتاج.");
        Add("AdminSettings.Group.General", "Algemeen", "General", "Ogólne", "General", "عام");
        Add("AdminSettings.Group.General.Desc", "Publieke URL en herinneringen voor werkgevers.", "Public URL and employer reminders.", "Publiczny URL i przypomnienia dla pracodawców.", "URL public și memento-uri pentru angajatori.", "الرابط العام وتذكيرات أصحاب العمل.");
        Add("AdminSettings.NoPlatformSwitches", "Nog geen platformschakelaars. Ze verschijnen hier zodra ze live staan.", "No platform switches yet. They appear here once live.", "Brak przełączników platformy. Pojawią się, gdy będą na żywo.", "Niciun comutator de platformă încă. Apar aici când sunt live.", "لا مفاتيح منصة بعد. تظهر هنا عند الإطلاق.");
        Add("Admin.AiProvider.Title", "Actieve AI-provider", "Active AI provider", "Aktywny dostawca AI", "Furnizor AI activ", "مزود الذكاء الاصطناعي النشط");
        Add("Admin.AiProvider.ReadOnly", "Alleen-lezen. Je wisselt met de omgevingsvariabele Ai__Provider, niet in dit scherm.", "Read-only. Switch with the Ai__Provider environment variable, not on this screen.", "Tylko do odczytu. Zmieniasz zmienną środowiskową Ai__Provider, nie na tym ekranie.", "Doar citire. Schimbi cu variabila de mediu Ai__Provider, nu pe acest ecran.", "للقراءة فقط. تبدّل بمتغير البيئة Ai__Provider، وليس من هذه الشاشة.");
        Add("Admin.AiProvider.OpenAI", "OpenAI (Verenigde Staten)", "OpenAI (United States)", "OpenAI (Stany Zjednoczone)", "OpenAI (Statele Unite)", "OpenAI (الولايات المتحدة)");
        Add("Admin.AiProvider.Mistral.Eu", "Mistral AI (Parijs, verwerking in de EU)", "Mistral AI (Paris, processing in the EU)", "Mistral AI (Paryż, przetwarzanie w UE)", "Mistral AI (Paris, prelucrare în UE)", "Mistral AI (باريس، المعالجة في الاتحاد الأوروبي)");
        Add("Admin.AiProvider.Mistral.Global", "Mistral AI (Parijs, geen beloofde plek voor de verwerking)", "Mistral AI (Paris, no promised place for processing)", "Mistral AI (Paryż, brak obiecanego miejsca przetwarzania)", "Mistral AI (Paris, fără un loc promis pentru prelucrare)", "Mistral AI (باريس، لا مكان موعود للمعالجة)");
        Add("Admin.AiProvider.Fallback", "Mistral staat aan, maar er is geen API-sleutel. De AI blijft uit. OpenAI wordt niet gebruikt.", "Mistral is selected, but there is no API key. AI stays off. OpenAI is not used.", "Mistral jest włączony, ale nie ma klucza API. AI zostaje wyłączone. OpenAI nie jest używane.", "Mistral este pornit, dar nu există o cheie API. AI rămâne oprit. OpenAI nu este folosit.", "Mistral مفعّل، لكن لا يوجد مفتاح API. يبقى الذكاء الاصطناعي متوقفاً. لا يُستخدم OpenAI.");
        Add("Admin.AiProvider.Unavailable", "AI: niet ingesteld. Dit werkt nu even niet.", "AI: not set up. This does not work right now.", "AI: nie ustawione. To teraz nie działa.", "AI: neconfigurat. Asta nu merge acum.", "الذكاء الاصطناعي: غير مُعد. هذا لا يعمل الآن.");
        Add("Admin.AiProvider.ActiveLine", "{0}. Model: {1}. Regio: {2}. Adres: {3}.", "{0}. Model: {1}. Region: {2}. Address: {3}.", "{0}. Model: {1}. Region: {2}. Adres: {3}.", "{0}. Model: {1}. Regiune: {2}. Adresă: {3}.", "{0}. النموذج: {1}. المنطقة: {2}. العنوان: {3}.");
        Add("Admin.AiProvider.Feature.Story", "Jouw verhaal", "Your story", "Twoja historia", "Povestea ta", "قصتك");
        Add("Admin.AiProvider.Feature.CareerReport", "Loopbaanrapport", "Career report", "Raport kariery", "Raport de carieră", "تقرير المسار المهني");
        Add("Admin.AiProvider.Feature.Compass", "Beroepenkompas", "Career compass", "Kompas zawodów", "Busola meseriilor", "بوصلة المهن");
        Add("Admin.AiProvider.Feature.Chat", "Coach", "Coach", "Trener", "Antrenor", "المدرب");
        Add("Admin.AiProvider.Feature.CareerPath", "Loopbaanplan", "Career plan", "Plan kariery", "Plan de carieră", "خطة المسار");
        Add("Admin.AiProvider.Feature.CompetenceReport", "Competentierapport", "Competence report", "Raport kompetencji", "Raport de competențe", "تقرير الكفاءات");
        Add("Admin.AiProvider.Feature.CultureFit", "Cultuurfit", "Culture fit", "Dopasowanie kultury", "Potrivire culturală", "ملاءمة الثقافة");
        Add("Admin.AiProvider.Feature.RoleFit", "Functiefit", "Role fit", "Dopasowanie roli", "Potrivire rol", "ملاءمة الوظيفة");
        Add("Admin.AiProvider.Feature.MockInterview", "Oefengesprek", "Practice interview", "Rozmowa próbna", "Interviu de exercițiu", "مقابلة تدريبية");
        Add("Admin.AiProvider.Feature.VacancyModeration", "Vacaturecontrole", "Vacancy check", "Kontrola oferty", "Verificare anunț", "فحص الوظيفة");
        Add("Admin.AiProvider.Feature.CvExtraction", "CV uitlezen", "Read CV", "Odczyt CV", "Citire CV", "قراءة السيرة");
        Add("Admin.AiProvider.Feature.Translation", "Vertaling", "Translation", "Tłumaczenie", "Traducere", "الترجمة");
        Add(
            "Admin.AiProvider.ModelsHint",
            "Een leeg onderdeel gebruikt het model hierboven. Zet een ander model met Mistral__Models__Story, Mistral__Models__CareerReport, Mistral__Models__Compass, Mistral__Models__Chat, Mistral__Models__CareerPath, Mistral__Models__CompetenceReport, Mistral__Models__CultureFit of Mistral__Models__RoleFit. Het kompas schrijft ook het loopbaanrapport. Staat het kompasmodel ingevuld, dan wint dat. Anders het rapportmodel. Vertaling, CV uitlezen en vacaturecontrole gebruiken Mistral__SmallModel als dat is ingevuld. Anders het model hierboven. Ai__SmallModel en OpenAI__SmallModel gelden alleen als Mistral__SmallModel leeg is.",
            "An empty part uses the model above. Set another model with Mistral__Models__Story, Mistral__Models__CareerReport, Mistral__Models__Compass, Mistral__Models__Chat, Mistral__Models__CareerPath, Mistral__Models__CompetenceReport, Mistral__Models__CultureFit or Mistral__Models__RoleFit. The compass also writes the career report. If the compass model is set, that one wins. Otherwise the report model. Translation, CV reading and vacancy checks use Mistral__SmallModel when that is set. Otherwise the model above. Ai__SmallModel and OpenAI__SmallModel apply only when Mistral__SmallModel is empty.",
            "Pusta część używa modelu powyżej. Inny model ustawiasz przez Mistral__Models__Story, Mistral__Models__CareerReport, Mistral__Models__Compass lub Mistral__Models__Chat. Kompas pisze też raport kariery. Jeśli model kompasu jest ustawiony, wygrywa on. W przeciwnym razie model raportu. Tłumaczenie, odczyt CV i kontrola oferty używają Mistral__SmallModel, gdy jest ustawiony. Inaczej modelu powyżej.",
            "O parte goală folosește modelul de mai sus. Alt model se setează cu Mistral__Models__Story, Mistral__Models__CareerReport, Mistral__Models__Compass sau Mistral__Models__Chat. Busola scrie și raportul de carieră. Dacă modelul busolei este setat, acela câștigă. Altfel modelul raportului. Traducerea, citirea CV-ului și verificarea anunțului folosesc Mistral__SmallModel când este setat. Altfel modelul de mai sus.",
            "الجزء الفارغ يستخدم النموذج أعلاه. تضبط نموذجاً آخر عبر Mistral__Models__Story أو Mistral__Models__CareerReport أو Mistral__Models__Compass أو Mistral__Models__Chat. البوصلة تكتب أيضاً تقرير المسار. إذا كان نموذج البوصلة مضبوطاً، فهو الذي يُستخدم. وإلا نموذج التقرير. الترجمة وقراءة السيرة وفحص الوظيفة تستخدم Mistral__SmallModel عند ضبطه. وإلا النموذج أعلاه.");
        Add("Admin.AiProvider.Region.Eu", "EU", "European Union", "UE", "UE", "الاتحاد الأوروبي");
        Add("Admin.AiProvider.Region.Us", "Verenigde Staten", "United States", "Stany Zjednoczone", "Statele Unite", "الولايات المتحدة");
        Add("Admin.AiProvider.Region.Global", "geen vaste regio", "no fixed region", "brak stałego regionu", "fără regiune fixă", "لا منطقة ثابتة");
        Add("Admin.AiProvider.Region.Off", "uit", "off", "wyłączone", "oprit", "متوقف");
        Add("Admin.MailProvider.Missing", "Mail: niet ingesteld", "Mail: not set up", "Poczta: nie ustawiona", "E-mail: neconfigurat", "البريد: غير مُعد");
        Add("Admin.MailProvider.ActiveLine", "Mail: {0}. Regio: {1}. Adres: {2}.", "Mail: {0}. Region: {1}. Address: {2}.", "Poczta: {0}. Region: {1}. Adres: {2}.", "E-mail: {0}. Regiune: {1}. Adresă: {2}.", "البريد: {0}. المنطقة: {1}. العنوان: {2}.");
        Add("Admin.MailProvider.Region.Nl", "Nederland (EU)", "Netherlands (EU)", "Holandia (UE)", "Olanda (UE)", "هولندا (الاتحاد الأوروبي)");
        Add("Admin.MailProvider.Region.Us", "Verenigde Staten", "United States", "Stany Zjednoczone", "Statele Unite", "الولايات المتحدة");
        Add("AdminSettings.AiModeration.Title", "AI-vacaturemoderatie", "AI vacancy moderation", "Moderacja AI ofert", "Moderare AI joburi", "إشراف AI على الوظائف");
        Add("AdminSettings.AiModeration.Desc", "Nieuwe en gewijzigde vacatureteksten worden automatisch gecontroleerd op discriminatie en misleiding.", "New and changed vacancy texts are checked automatically for discrimination and misleading content.", "Nowe i zmienione teksty ofert są sprawdzane pod kątem dyskryminacji i wprowadzania w błąd.", "Textele joburilor noi și modificate sunt verificate automat pentru discriminare și inducere în eroare.", "تُفحص نصوص الوظائف الجديدة والمعدّلة تلقائياً للتمييز والتضليل.");
        Add("AdminSettings.AiModeration.ImpactOff", "Vacatures worden zonder controle gepubliceerd.", "Vacancies are published without checks.", "Oferty publikowane bez kontroli.", "Joburile se publică fără verificare.", "تُنشر الوظائف دون فحص.");
        Add("AdminSettings.FreePublish.Title", "Gratis publiceren", "Free publishing", "Bezpłatna publikacja", "Publicare gratuită", "نشر مجاني");
        Add("AdminSettings.FreePublish.Desc", "Werkgevers publiceren zonder tokens tot en met de gekozen datum. Uitlichten en PushBom blijven betaald.", "Employers publish without tokens until the chosen date. Highlights and PushBom stay paid.", "Pracodawcy publikują bez tokenów do wybranej daty. Wyróżnienia i PushBom pozostają płatne.", "Angajatorii publică fără tokenuri până la data aleasă. Evidențierile și PushBom rămân plătite.", "ينشر أصحاب العمل دون رموز حتى التاريخ المختار. التمييز وPushBom يبقيان مدفوعين.");
        Add("AdminSettings.ExternalVacancies.Enabled.Title", "Externe vacatures (kandidaat)", "External vacancies (candidate)", "Oferty zewnętrzne (kandydat)", "Joburi externe (candidat)", "وظائف خارجية (مرشح)");
        Add("AdminSettings.ExternalVacancies.Enabled.Desc", "Kandidaten kunnen vacatures van andere sites delen, bewaren en solliciteren via Lobsy.", "Candidates can share, save and apply to vacancies from other sites via Lobsy.", "Kandydaci mogą udostępniać, zapisywać i aplikować na oferty z innych stron przez Lobsy.", "Candidații pot partaja, salva și aplica la joburi de pe alte site-uri prin Lobsy.", "يمكن للمرشحين مشاركة وحفظ والتقديم على وظائف من مواقع أخرى عبر لوبسي.");
        Add("AdminSettings.ExternalVacancies.MetricsTitle", "Externe sollicitaties", "External applications", "Aplikacje zewnętrzne", "Candidaturi externe", "طلبات خارجية");
        Add("AdminSettings.ExternalVacancies.Sent", "Verstuurd", "Sent", "Wysłane", "Trimise", "مُرسل");
        Add("AdminSettings.ExternalVacancies.Clicked", "Bekijk sollicitatie geklikt", "View application clicked", "Kliknięto „Zobacz aplikację”", "Clic pe „Vezi candidatura”", "نقرة على «عرض الطلب»");
        Add("AdminSettings.ExternalVacancies.EmployerAccountCreated", "Werkgever-account", "Employer account created", "Konto pracodawcy", "Cont angajator creat", "حساب صاحب عمل");
        Add("AdminSettings.ExternalVacancies.Accepted", "Geaccepteerd", "Accepted", "Zaakceptowane", "Acceptate", "مقبولة");
        Add("AdminSettings.CandidateInsights.Enabled.Title", "Kandidaatinzichten beschikbaar", "Candidate insights available", "Dostępne wglądy w kandydatów", "Perspective candidați disponibile", "رؤى المرشحين متاحة");
        Add("AdminSettings.CandidateInsights.Enabled.Desc", "Werkgevers kunnen kandidaatinzichten ontgrendelen met tokens. De prijs staat bij Financiën, bij de kosten voor inzichten.", "Employers can unlock candidate insights with tokens. The price is under Finance, with the insight costs.", "Pracodawcy mogą odblokować wglądy tokenami. Cena jest w Finansach, przy kosztach wglądu.", "Angajatorii pot debloca perspectivele cu tokenuri. Prețul este la Finanțe, la costul perspectivelor.", "يمكن لأصحاب العمل فتح رؤى المرشحين بالرموز. السعر في المالية، ضمن تكلفة الرؤى.");
        Add("AdminSettings.CandidateInsights.Enabled.ImpactOff", "Werkgevers zien geen kandidaatinzichten meer.", "Employers no longer see candidate insights.", "Pracodawcy nie widzą już wglądów.", "Angajatorii nu mai văd perspectivele.", "لم يعد أصحاب العمل يرون رؤى المرشحين.");
        Add("AdminSettings.CandidateInsights.UnlockDays.Title", "Looptijd ontgrendeling", "Unlock duration", "Czas odblokowania", "Durata deblocării", "مدة فتح القفل");
        Add("AdminSettings.CandidateInsights.UnlockDays.Desc", "Hoe lang een betaalde ontgrendeling geldig blijft. Geldt alleen voor nieuwe ontgrendelingen.", "How long a paid unlock remains valid. Applies only to new unlocks.", "Jak długo ważne jest płatne odblokowanie. Tylko dla nowych.", "Cât timp rămâne valabilă o deblocare plătită. Doar pentru deblocări noi.", "مدة صلاحية الفتح المدفوع. ينطبق فقط على الفتحات الجديدة.");
        Add("AdminSettings.CandidateInsights.PerBranch.Title", "Ontgrendelen per vestiging", "Unlock per branch", "Odblokuj per oddział", "Deblochează pe filială", "فتح لكل فرع");
        Add("AdminSettings.CandidateInsights.PerBranch.Desc", "Per vestiging: vestigingsmanagers betalen uit toegewezen saldo. Organisatie-breed: alleen de bedrijfsmanager ontgrendelt.", "Per branch: branch managers pay from allocated balance. Company-wide: only the enterprise manager unlocks.", "Per oddział: menedżerowie płacą z przydzielonego salda. Cała firma: tylko menedżer przedsiębiorstwa.", "Pe filială: managerii plătesc din soldul alocat. La nivel de firmă: doar managerul enterprise.", "لكل فرع: يدفع مديرو الفروع من الرصيد المخصص. على مستوى الشركة: المدير المؤسسي فقط.");
        Add("AdminSettings.MunicipalitiesEnabled.Title", "Gemeente-portaal actief", "Municipality portal enabled", "Portal gmin włączony", "Portal municipalitate activ", "بوابة البلدية مفعّلة");
        Add("AdminSettings.MunicipalitiesEnabled.Desc", "Dashboard en vacatures voor gemeenten. Standaard uit in productie.", "Municipality dashboard and vacancies. Off by default in production.", "Panel i oferty dla gmin. Domyślnie wył. na produkcji.", "Tablou și posturi pentru municipalități. Oprit implicit în producție.", "لوحة الوظائف للبلديات. متوقف افتراضيًا في الإنتاج.");
        Add("AdminSettings.Schools.Enabled.Title", "Scholen-portalen actief", "School portals enabled", "Portale szkół włączone", "Portaluri școli activate", "بوابات المدارس مفعّلة");
        Add("AdminSettings.Schools.Enabled.Desc", "School-, leraar- en leerlingportalen. Bewaartermijn draait altijd, ook als dit uit staat.", "School, teacher and pupil portals. Retention always runs, even when this is off.", "Portale szkoły, nauczyciela i ucznia. Retencja działa zawsze.", "Portaluri școală, profesor și elev. Retenția rulează mereu.", "بوابات المدرسة والمعلم والتلميذ. الاحتفاظ يعمل دائمًا.");
        Add("AdminSettings.Schools.Enabled.ImpactOff", "School- en leerlingportalen zijn niet bereikbaar.", "School and pupil portals are unreachable.", "Portale szkoły i ucznia niedostępne.", "Portalurile școală/elev sunt inaccesibile.", "بوابات المدرسة والتلميذ غير متاحة.");
        Add("AdminSettings.Schools.Enabled.EnableConfirm",
            "Aan: scholen, leraren en leerlingen kunnen inloggen. Weet je het zeker?",
            "On: schools, teachers and pupils can sign in. Are you sure?",
            "Włączone: szkoły, nauczyciele i uczniowie mogą się logować. Na pewno?",
            "Pornit: școlile, profesorii și elevii se pot conecta. Ești sigur?",
            "تشغيل: يمكن للمدارس والمعلمين والتلاميذ تسجيل الدخول. هل أنت متأكد؟");
        Add("AdminSettings.Schools.PerCode.Title", "Resultaten per code voor schoolbeheer", "Per-code results for school admins", "Wyniki per kod dla adminów szkoły", "Rezultate pe cod pentru admini școală", "نتائج لكل رمز لمسؤولي المدرسة");
        Add("AdminSettings.Schools.PerCode.Desc", "Als aan: schoolbeheerders zien korte uitkomsten per code. Uit: alleen groepsresultaten (k≥5).", "When on: school admins see short per-code outcomes. Off: group results only (k≥5).", "Wł: krótkie wyniki per kod. Wył: tylko grupy (k≥5).", "Pornit: rezultate scurte pe cod. Oprit: doar grupuri (k≥5).", "عند التشغيل: نتائج قصيرة لكل رمز. عند الإيقاف: نتائج جماعية فقط.");
        Add("AdminSettings.Schools.RetentionMonth.Title", "Bewaartermijn-maand", "Retention cutoff month", "Miesiąc retencji", "Luna retenției", "شهر قطع الاحتفاظ");
        Add("AdminSettings.Schools.RetentionMonth.Desc", "Maand (1–12) van de jaarlijkse cut-off. Standaard juli (7).", "Month (1–12) of the yearly cut-off. Default July (7).", "Miesiąc (1–12) cut-off. Domyślnie lipiec (7).", "Luna (1–12) cut-off. Implicit iulie (7).", "شهر (1–12) للقطع السنوي. الافتراضي يوليو (7).");
        Add("AdminSettings.Schools.RetentionDay.Title", "Bewaartermijn-dag", "Retention cutoff day", "Dzień retencji", "Ziua retenției", "يوم قطع الاحتفاظ");
        Add("AdminSettings.Schools.RetentionDay.Desc", "Dag van de maand voor de cut-off. Standaard 31.", "Day of month for the cut-off. Default 31.", "Dzień miesiąca cut-off. Domyślnie 31.", "Ziua din lună pentru cut-off. Implicit 31.", "يوم الشهر للقطع. الافتراضي 31.");
        Add("AdminSettings.Ambassadors.Enabled.Title", "Ambassadeursprogramma", "Ambassadors programme", "Program ambasadorów", "Programul de ambasadori", "برنامج السفراء");
        Add("AdminSettings.Ambassadors.Enabled.Desc", "Wanneer uit (standaard): geen Ambassadeur-pagina’s, links of nieuwe commissie. Bestaande data blijft bewaard.", "When off (default): no Ambassadeur pages, links or new commission. Existing data is kept.", "Wył (domyślnie): brak stron/linków/nowych prowizji Ambassadeur. Dane zachowane.", "Oprit (implicit): fără pagini/linkuri/comisioane Ambassadeur noi. Datele rămân.", "عند الإيقاف (الافتراضي): لا صفحات/روابط/عمولات Ambassadeur جديدة. تبقى البيانات.");
        Add("AdminSettings.Ambassadors.Enabled.ImpactOff", "Ambassadeur-portalen en nieuwe commissie stoppen; bestaande data blijft.", "Ambassadeur portals and new commission stop; existing data remains.", "Portale Ambassadeur i nowe prowizje stop; dane zostają.", "Portalurile Ambassadeur și comisioanele noi se opresc; datele rămân.", "تتوقف بوابات Ambassadeur والعمولات الجديدة؛ تبقى البيانات.");
        Add("AdminSettings.StopAction", "Actie stoppen", "Stop action", "Zatrzymaj akcję", "Oprește acțiunea", "إيقاف الإجراء");
        Add("AdminSettings.Mfa.Title", "Tweestapsverificatie", "Two-factor authentication", "Uwierzytelnianie dwuskładnikowe", "Autentificare în doi pași", "التحقق بخطوتين");
        Add("AdminSettings.Mfa.Desc", "Verplicht voor beheerders, vestigings-, regio- en enterprisemanagers en intermediairs bij inloggen met wachtwoord. Inloggen via Microsoft of Google gebruikt de 2FA van die dienst.", "Required for admins, branch, region and enterprise managers and intermediaries on password login. Microsoft or Google sign-in uses that service's 2FA.", "Wymagane dla adminów, menedżerów oddziałów/regionów/enterprise i pośredników przy logowaniu hasłem.", "Obligatoriu pentru admini, manageri de filială/regiune/enterprise și intermediari la login cu parolă.", "إلزامي للمشرفين ومديري الفروع والمناطق والمؤسسات والوسطاء عند تسجيل الدخول بكلمة مرور.");
        Add("AdminSettings.Mfa.Meta", "Vastgelegd in beleid (ADR 0005), niet uit te zetten.", "Fixed in policy (ADR 0005), cannot be turned off.", "Ustalony w polityce (ADR 0005), nie można wyłączyć.", "Stabilită în politică (ADR 0005), nu se poate dezactiva.", "مثبّت في السياسة (ADR 0005)، لا يمكن إيقافه.");
        Add("AdminSettings.SessionTimeout.Title", "Sessie-timeout bij inactiviteit", "Session timeout on inactivity", "Limit czasu sesji przy bezczynności", "Timeout sesiune la inactivitate", "مهلة الجلسة عند الخمول");
        Add("AdminSettings.SessionTimeout.Desc", "Gebruikers worden na deze periode zonder activiteit uitgelogd.", "Users are signed out after this period without activity.", "Użytkownicy są wylogowywani po tym okresie bez aktywności.", "Utilizatorii sunt deconectați după această perioadă fără activitate.", "يُسجَّل خروج المستخدمين بعد هذه الفترة دون نشاط.");
        Add("AdminSettings.SupportNotifyAdmins.Title", "Beheerders melden bij support-toegang", "Notify admins on support access", "Powiadom adminów przy dostępie support", "Notifică adminii la acces support", "إبلاغ المشرفين عند وصول الدعم");
        Add("AdminSettings.SupportNotifyAdmins.Desc", "Alle beheerders krijgen een e-mail zodra iemand tijdelijke toegang tot persoonsgegevens krijgt.", "All admins get an e-mail when someone gets temporary access to personal data.", "Wszyscy admini dostają e-mail, gdy ktoś otrzyma tymczasowy dostęp do danych osobowych.", "Toți adminii primesc e-mail când cineva primește acces temporar la date personale.", "يحصل كل المشرفين على بريد عند منح وصول مؤقت للبيانات الشخصية.");
        Add("AdminSettings.SupportNotifySubject.Title", "Gebruiker informeren bij support-toegang", "Inform user on support access", "Poinformuj użytkownika o dostępie support", "Informează utilizatorul la acces support", "إبلاغ المستخدم عند وصول الدعم");
        Add("AdminSettings.SupportNotifySubject.Desc", "De gebruiker ziet op zijn privacypagina dat support zijn gegevens heeft ingezien.", "The user sees on their privacy page that support viewed their data.", "Użytkownik widzi na stronie prywatności, że support wglądał w jego dane.", "Utilizatorul vede pe pagina de confidențialitate că support a consultat datele.", "يرى المستخدم في صفحة الخصوصية أن الدعم اطّلع على بياناته.");
        Add("AdminSettings.ActivationLinks.Title", "Activatielinks tonen bij registratie", "Show activation links on registration", "Pokaż linki aktywacji przy rejestracji", "Arată linkuri de activare la înregistrare", "إظهار روابط التفعيل عند التسجيل");
        Add("AdminSettings.ActivationLinks.Desc", "Voor demo's: toont de activatielink direct in plaats van via e-mail.", "For demos: shows the activation link directly instead of by e-mail.", "Do demo: pokazuje link aktywacyjny od razu zamiast e-mailem.", "Pentru demo: arată linkul de activare direct în loc de e-mail.", "للعروض: يُظهر رابط التفعيل مباشرة بدل البريد.");
        Add("AdminSettings.AuthenticatorStub.Title", "Authenticator bij sollicitatie (stub)", "Authenticator on application (stub)", "Authenticator przy aplikacji (stub)", "Authenticator la aplicare (stub)", "المصادقة عند التقديم (تجريبي)");
        Add("AdminSettings.AuthenticatorStub.Desc", "Laat kandidaten bij solliciteren de authenticator-stub gebruiken. Staat los van de 2FA bij inloggen.", "Lets candidates use the authenticator stub when applying. Separate from login 2FA.", "Pozwala kandydatom użyć stubu authenticatora przy aplikacji. Osobno od 2FA logowania.", "Permite candidaților stub-ul de authenticator la aplicare. Separat de 2FA la login.", "يتيح للمرشحين استخدام مصادقة تجريبية عند التقديم. منفصلة عن 2FA عند الدخول.");
        Add("AdminSettings.Badge.AcceptatieOnly", "Alleen in Acceptatie", "Acceptatie only", "Tylko Acceptatie", "Doar Acceptatie", "فقط في Acceptatie");
        Add("AdminSettings.FlagSource.Default", "Bron: standaard (config)", "Source: default (config)", "Źródło: domyślne (config)", "Sursă: implicit (config)", "المصدر: افتراضي (config)");
        Add("AdminSettings.FlagSource.AdminOverride", "Bron: overschreven door admin", "Source: overridden by admin", "Źródło: nadpisane przez admina", "Sursă: suprascris de admin", "المصدر: تجاوز من المشرف");
        Add("AdminSettings.FlagBadge.Default", "Standaard", "Default", "Domyślne", "Implicit", "افتراضي");
        Add("AdminSettings.FlagBadge.Custom", "Aangepast", "Custom", "Nadpisane", "Personalizat", "مخصص");
        Add("AdminSettings.SettingsSearch", "Zoek instelling…", "Search settings…", "Szukaj ustawień…", "Caută setări…", "ابحث في الإعدادات…");
        Add("AdminSettings.DescMore", "Meer", "More", "Więcej", "Mai mult", "المزيد");
        Add("AdminSettings.DescLess", "Minder", "Less", "Mniej", "Mai puțin", "أقل");
        Add("AdminSettings.NavGroups", "Groepen", "Groups", "Grupy", "Grupuri", "المجموعات");
        Add("AdminSettings.EmployerFitQuestionnaires.Enabled.Title", "Werkgever-fit vragenlijsten", "Employer fit questionnaires", "Kwestionariusze dopasowania pracodawcy", "Chestionare fit angajator", "استبيانات ملاءمة صاحب العمل");
        Add("AdminSettings.EmployerFitQuestionnaires.Enabled.Desc", "Optionele team- en vacature-fit vragen en werkcontext-matching bij vacatures.", "Optional team and vacancy fit questions and work-context matching on vacancies.", "Opcjonalne pytania dopasowania zespołu/oferty i dopasowanie kontekstu pracy.", "Întrebări opționale de potrivire echipă/job și matching context de lucru.", "أسئلة اختيارية لملاءمة الفريق/الوظيفة ومطابقة سياق العمل.");
        Add("AdminSettings.EmployerLoopbaanApk.Enabled.Title", "Loopbaan-APK aan", "Employer career APK", "Loopbaan-APK aan", "Loopbaan-APK aan", "Loopbaan-APK aan");
        Add("AdminSettings.EmployerLoopbaanApk.Enabled.Desc", "Loopbaan-APK voor werkgevers: teamcodes en medewerkerflow.", "Career development APK for employers.", "Loopbaan-APK voor werkgevers.", "Loopbaan-APK voor werkgevers.", "Loopbaan-APK voor werkgevers.");
        Add("AdminSettings.Company.LoopbaanApk.Title", "Loopbaan-APK", "Career APK", "Loopbaan-APK", "Loopbaan-APK", "Loopbaan-APK");
        Add("AdminSettings.LoopbaanApk.BasisPrice.Title", "Loopbaan-APK — prijs Basis", "Career APK — Basis price", "Loopbaan-APK — cena pakietu Basis", "Loopbaan-APK — preț pachet Basis", "Loopbaan-APK — سعر الحزمة الأساسية");
        Add("AdminSettings.LoopbaanApk.BasisPrice.Desc", "Leeg = Prijs op aanvraag. Geen vaste bedragen in code.", "Empty = price on request. No fixed amounts in code.", "Puste = cena na zapytanie. Brak stałych kwot w kodzie.", "Gol = preț la cerere. Fără sume fixe în cod.", "فارغ = السعر عند الطلب. لا مبالغ ثابتة في الكود.");
        Add("AdminSettings.LoopbaanApk.UitgebreidPrice.Title", "Loopbaan-APK — prijs Uitgebreid", "Career APK — Extended price", "Loopbaan-APK — cena pakietu Rozszerzony", "Loopbaan-APK — preț pachet Extins", "Loopbaan-APK — سعر الحزمة الموسّعة");
        Add("AdminSettings.LoopbaanApk.UitgebreidPrice.Desc", "Meestal hoger dan Basis. Leeg = Prijs op aanvraag.", "Usually higher than Basis. Empty = on request.", "Zwykle wyższa niż Basis. Puste = cena na zapytanie.", "De obicei mai mare decât Basis. Gol = preț la cerere.", "عادة أعلى من الأساسية. فارغ = السعر عند الطلب.");
        Add("AdminSettings.LoopbaanApk.PriceUnit.Title", "Loopbaan-APK — prijseenheid", "Career APK — price unit", "Loopbaan-APK — jednostka ceny", "Loopbaan-APK — unitate preț", "Loopbaan-APK — وحدة السعر");
        Add("AdminSettings.LoopbaanApk.PriceUnit.Desc", "Vrije tekst, bijv. per medewerker.", "Free text, e.g. per employee.", "Dowolny tekst, np. za pracownika.", "Text liber, ex. per angajat.", "نص حر، مثلًا لكل موظف.");
        Add("AdminSettings.ResearchConsentEnabled.Title", "Testonderzoek (toestemming)", "Test research (consent)", "Badania testów (zgoda)", "Cercetare teste (consimțământ)", "بحث الاختبارات (موافقة)");
        Add("AdminSettings.ResearchConsentEnabled.Desc", "Kandidaten kunnen anoniem meedoen aan COTAN-validatie. Vereist ook het onderzoeksscherm.", "Candidates can opt in to anonymized COTAN validation. Also uses the research admin screen.", "Kandydaci mogą dołączyć do anonimowej walidacji COTAN.", "Candidații pot opta pentru validarea COTAN anonimizată.", "يمكن للمرشحين المشاركة في التحقق COTAN مجهول الهوية.");
        Add("AdminSettings.TestEditModeEnabled.Title", "Antwoorden wijzigen (tests)", "Edit answers (tests)", "Edycja odpowiedzi (testy)", "Editare răspunsuri (teste)", "تعديل الإجابات (اختبارات)");
        Add("AdminSettings.TestEditModeEnabled.Desc", "Toont “Antwoorden wijzigen” op afgeronde tests.", "Shows “Edit answers” on completed tests.", "Pokazuje „Edytuj odpowiedzi” na ukończonych testach.", "Arată „Editează răspunsurile” pe teste finalizate.", "يعرض «تعديل الإجابات» على الاختبارات المكتملة.");
        Add("AdminSettings.SamplePdfEnabled.Title", "Voorbeeld-PDF (tests)", "Sample PDF (tests)", "Przykładowy PDF (testy)", "PDF exemplu (teste)", "PDF نموذج (اختبارات)");
        Add("AdminSettings.SamplePdfEnabled.Desc", "Toont “Bekijk voorbeeld-PDF” op testresultaten.", "Shows “View sample PDF” on test results.", "Pokazuje „Zobacz przykładowy PDF” na wynikach testu.", "Arată „Vezi PDF exemplu” pe rezultatele testului.", "يعرض «عرض PDF نموذج» على نتائج الاختبار.");
        Add("AdminSettings.TestDepthValueMockupEnabled.Title", "Testdiepte meerwaarde (mockup)", "Test depth value (mockup)", "Wartość głębokości testu (mockup)", "Valoare adâncime test (mockup)", "قيمة عمق الاختبار (mockup)");
        Add("AdminSettings.TestDepthValueMockupEnabled.Desc", "Mini-spiegel op 5/10, unlock-kaarten en rapport zonder cijfers. Alleen voor demo.", "Mini mirror at 5/10, unlock cards and report without numbers. Demo only.", "Mini-lustro przy 5/10, karty odblokowania i raport bez liczb. Tylko demo.", "Mini-oglindă la 5/10, carduri unlock și raport fără cifre. Doar demo.", "مرآة مصغرة عند 5/10 وبطاقات فتح وتقرير بدون أرقام. للعرض فقط.");
        Add("AdminSettings.ResetToDefault", "Terug naar standaard", "Reset to default", "Przywróć domyślne", "Revino la implicit", "إعادة للافتراضي");
        Add("AdminSettings.ReferenceVerification.Enabled.Title", "Geverifieerde referenties", "Verified references", "Zweryfikowane referencje", "Referințe verificate", "مراجع موثّقة");
        Add("AdminSettings.ReferenceVerification.Enabled.Desc", "Referentiekaart in onboarding-finale en paspoort.", "Reference card in onboarding finale and passport.", "Karta referencji w finale onboarding i paszporcie.", "Card referințe în final onboarding și pașaport.", "بطاقة مراجع في ختام الانضمام والجواز.");
        Add("AdminSettings.TestJourneyIllustration.Enabled.Title", "Illustratie testreis (stap 7)", "Test journey illustration (step 7)", "Ilustracja ścieżki testu (krok 7)", "Ilustrație parcurs test (pas 7)", "رسم رحلة الاختبار (الخطوة 7)");
        Add("AdminSettings.TestJourneyIllustration.Enabled.Desc", "Toont de visuele intro vóór toestemming in onboarding.", "Shows the visual intro before consent in onboarding.", "Pokazuje wizualne intro przed zgodą w onboarding.", "Arată intro vizual înainte de consimțământ.", "يعرض مقدمة بصرية قبل الموافقة.");
        Add("AdminSettings.OnboardingFinaleV2.Enabled.Title", "Onboarding-finale v2", "Onboarding finale v2", "Finale onboarding v2", "Final onboarding v2", "ختام الانضمام v2");
        Add("AdminSettings.OnboardingFinaleV2.Enabled.Desc", "Nieuwe afsluitkaarten na de onboarding-wizard.", "New closing cards after the onboarding wizard.", "Nowe karty zakończenia po kreatorze onboarding.", "Carduri noi de închidere după wizard.", "بطاقات إغلاق جديدة بعد معالج الانضمام.");
        Add("AdminSettings.OccupationDayInLife.Enabled.Title", "Dag in het leven", "Day in the life", "Dzień z życia", "O zi din viață", "يوم في الحياة");
        Add("AdminSettings.OccupationDayInLife.Enabled.Desc", "Links naar beroepsverhalen op functiedetail.", "Links to occupation day stories on job detail.", "Linki do historii zawodu na stronie funkcji.", "Linkuri către povești zilnice pe detaliu job.", "روابط لقصص يوم المهنة في تفاصيل الوظيفة.");
        Add("AdminSettings.PupilPassportV2.Enabled.Title", "Leerling-paspoort v2", "Pupil passport v2", "Paszport ucznia v2", "Pașaport elev v2", "جواز التلميذ v2");
        Add("AdminSettings.PupilPassportV2.Enabled.Desc", "DNA-paspoort PDF voor groep 7/8 en VO.", "DNA passport PDF for grades 7/8 and secondary.", "PDF DNA paszportu dla kl. 7/8 i LO.", "PDF pașaport DNA pentru cls. 7/8 și gimnaziu.", "PDF جواز DNA للصفوف 7/8 والثانوي.");
        Add("AdminSettings.G78ContrastQuestionsEnabled.Title", "G78 contrastvragen (A/B)", "G78 contrast questions (A/B)", "G78 pytania kontrastowe (A/B)", "Întrebări contrast G78 (A/B)", "أسئلة التباين G78 (أ/ب)");
        Add("AdminSettings.G78ContrastQuestionsEnabled.Desc", "Nieuwe groep 7/8-vragenbank g78-2 met contrastschalen. Uit = oude Likert g78-1 voor nieuwe sessies.", "New grades 7/8 question bank g78-2 with contrast scales. Off = classic Likert g78-1 for new sessions.", "Nowa banka pytań 7/8 g78-2 ze skalami kontrastu. Wył. = stary Likert g78-1 dla nowych sesji.", "Bancă întrebări 7/8 g78-2 cu scale contrast. Oprit = Likert clasic g78-1 pentru sesiuni noi.", "بنك أسئلة 7/8 جديد g78-2 مع مقاييس التباين. إيقاف = ليكرت g78-1 للجلسات الجديدة.");
        Add("AdminSettings.ParentQuestionnaireEnabled.Title", "Oudervragenlijst", "Parent questionnaire", "Kwestionariusz rodzica", "Chestionar părinți", "استبيان الوالدين");
        Add("AdminSettings.ParentQuestionnaireEnabled.Desc", "Ouders beantwoorden op /ouder vragen over hun kind (g78-3 en g78-4) en zien wat ze hetzelfde of anders zien. Uit = alleen het paspoort.", "Parents answer questions about their child on /ouder (g78-3 and g78-4) and see what they see the same way or differently. Off = passport only.", "Rodzice na /ouder odpowiadają na pytania o dziecko (g78-3 i g78-4) i widzą podobieństwa i różnice. Wył. = tylko paszport.", "Părinții răspund pe /ouder la întrebări despre copil (g78-3 și g78-4) și văd asemănările și diferențele. Oprit = doar pașaportul.", "يجيب الوالدان على /ouder عن أسئلة حول طفلهما (g78-3 و g78-4) ويرون أوجه التشابه والاختلاف. إيقاف = الجواز فقط.");
        Add("AdminSettings.StudentPassport.Enabled.Title", "Student-paspoort", "Student passport", "Paszport studenta", "Pașaport student", "جواز الطالب");
        Add("AdminSettings.StudentPassport.Enabled.Desc", "DNA-paspoort voor studenten/stagiairs met stages.", "DNA passport for students/interns with placements.", "Paszport DNA dla studentów/stażystów.", "Pașaport DNA pentru studenți/stagiari.", "جواز DNA للطلاب/المتدربين.");
        Add("AdminSettings.PublicUrl.Title", "Publieke URL", "Public URL", "Publiczny URL", "URL public", "الرابط العام");
        Add("AdminSettings.PublicUrl.Desc", "Basis-URL van de publieke webapp (links in e-mails).", "Base URL of the public web app (links in e-mails).", "Bazowy URL publicznej aplikacji (linki w e-mailach).", "URL de bază al aplicației publice (linkuri în e-mail).", "عنوان أساس تطبيق الويب العام (روابط البريد).");
        Add("AdminSettings.InactiveDays.Title", "Werkgevers opnieuw benaderen", "Re-engage employers", "Ponowne podejście do pracodawców", "Reangajare angajatori", "إعادة التواصل مع أصحاب العمل");
        Add("AdminSettings.InactiveDays.Desc", "Na hoeveel dagen zonder activiteit krijgt een werkgever één herinneringsmail?", "After how many days without activity does an employer get one reminder e-mail?", "Po ilu dniach bez aktywności pracodawca dostaje jeden e-mail przypominający?", "După câte zile fără activitate primește un angajator un e-mail de reamintire?", "بعد كم يوماً دون نشاط يحصل صاحب العمل على تذكير واحد؟");
        Add("AdminSettings.ApplyRate.PerHour.Title", "Sollicitaties per uur", "Applications per hour", "Aplikacje na godzinę", "Aplicări pe oră", "طلبات في الساعة");
        Add("AdminSettings.ApplyRate.PerHour.Desc", "Maximum per ingelogde kandidaat (niet per IP). Boven de limiet krijgt de kandidaat een vriendelijke melding en HTTP 429; het account blijft actief.", "Maximum per signed-in candidate (not per IP). Above the limit the candidate sees a friendly message and HTTP 429; the account stays active.", "Maksimum na zalogowanego kandydata (nie na IP). Powyżej limitu kandydat widzi komunikat i HTTP 429; konto pozostaje aktywne.", "Maximum per candidat autentificat (nu per IP). Peste limită candidatul vede un mesaj prietenos și HTTP 429; contul rămâne activ.", "الحد الأقصى لكل مرشح مسجل (وليس لكل IP). فوق الحد يرى رسالة ودية و429؛ الحساب يبقى نشطاً.");
        Add("AdminSettings.ApplyRate.PerDay.Title", "Sollicitaties per dag", "Applications per day", "Aplikacje na dzień", "Aplicări pe zi", "طلبات في اليوم");
        Add("AdminSettings.ApplyRate.PerDay.Desc", "Daglimiet per kandidaat. Handig tegen misbruik over langere tijd. Geen accountblokkade.", "Daily cap per candidate. Helps against longer-term abuse. No account lock.", "Dzienny limit na kandydata. Chroni przed nadużyciami. Bez blokady konta.", "Limită zilnică per candidat. Protejează împotriva abuzului. Fără blocare cont.", "حد يومي لكل مرشح. يحد من إساءة الاستخدام. دون قفل الحساب.");
        Add("AdminSettings.ApplyRate.PerMinute.Title", "Anti-bot: sollicitaties per minuut", "Anti-bot: applications per minute", "Anty-bot: aplikacje na minutę", "Anti-bot: aplicări pe minut", "مضاد للروبوت: طلبات في الدقيقة");
        Add("AdminSettings.ApplyRate.PerMinute.Desc", "Korte burst-limiet tegen rapid-fire scripts. Normale kandidaten merken dit zelden.", "Short burst limit against rapid-fire scripts. Normal candidates rarely hit this.", "Krótki limit przeciw skryptom. Normalni kandydaci rzadko to trafiają.", "Limită scurtă împotriva scripturilor rapide. Candidații normali rareori o ating.", "حد قصير ضد السكربتات السريعة. المرشحون العاديون نادراً ما يصلون إليه.");
        Add("AdminSettings.Unit.PerHour", "per uur", "per hour", "na godzinę", "pe oră", "في الساعة");
        Add("AdminSettings.Unit.PerDay", "per dag", "per day", "na dzień", "pe zi", "في اليوم");
        Add("AdminSettings.Unit.PerMinute", "per minuut", "per minute", "na minutę", "pe minut", "في الدقيقة");
        Add("AdminSettings.Unit.Min", "min", "mins", "minut", "minute", "د");
        Add("AdminSettings.Unit.Days", "dagen", "days", "dni", "zile", "أيام");
        Add("AdminSettings.DirtyMeta", "Gewijzigd, nog niet opgeslagen · was: {0}", "Changed, not saved yet · was: {0}", "Zmieniono, jeszcze nie zapisano · było: {0}", "Modificat, încă nesalvat · era: {0}", "تم التغيير ولم يُحفظ بعد · كان: {0}");
        Add("AdminSettings.SaveSummary", "{0} wijziging(en): {1}", "{0} change(s): {1}", "{0} zmian(y): {1}", "{0} modificare(ări): {1}", "{0} تغيير(ات): {1}");
        Add("AdminSettings.LastSaved", "Laatst opgeslagen {0}", "Last saved {0}", "Ostatnio zapisano {0}", "Salvat ultima dată {0}", "آخر حفظ {0}");
        Add("AdminSettings.Saved", "Instellingen opgeslagen.", "Settings saved.", "Ustawienia zapisane.", "Setări salvate.", "تم حفظ الإعدادات.");
        Add("AdminSettings.SaveFailed",
            "Opslaan mislukt: {0}",
            "Save failed: {0}",
            "Zapis nieudany: {0}",
            "Salvare eșuată: {0}",
            "فشل الحفظ: {0}");
        Add("AdminSettings.SaveFailedEmpty",
            "De API gaf geen gegevens terug na opslaan. Controleer of de API-database up-to-date is (migraties) en of web en API dezelfde versie draaien.",
            "The API returned no data after save. Check that the API database is up to date (migrations) and that web and API run the same version.",
            "API nie zwróciło danych po zapisie. Sprawdź migracje i wersję web/API.",
            "API-ul nu a returnat date după salvare. Verifică migrările și versiunea web/API.",
            "لم تُرجع واجهة API بيانات بعد الحفظ. تحقق من الهجرات ونسخة الويب/API.");
        Add("AdminSettings.ReasonRequired", "Vul een reden in (minimaal 5 tekens) om deze wijzigingen op te slaan.", "Enter a reason (at least 5 characters) to save these changes.", "Podaj powód (co najmniej 5 znaków), aby zapisać te zmiany.", "Introdu un motiv (minim 5 caractere) pentru a salva aceste modificări.", "أدخل سببًا (5 أحرف على الأقل) لحفظ هذه التغييرات.");
        Add("AdminSettings.LobsyCompany.Title", "Bedrijfsgegevens", "Company details", "Dane firmy", "Datele firmei", "بيانات الشركة");
        Add("AdminSettings.LobsyCompany.Hint", "Deze gegevens staan op de privacypagina, de voorwaarden, de footer en de PDF’s. Een leeg veld verdwijnt helemaal. Het Knab BTW-IBAN is alleen voor de BTW-buffer.", "These details appear on the privacy page, the terms, the footer and the PDFs. An empty field disappears completely. The Knab VAT IBAN is only for the VAT buffer.", "Te dane są na stronie prywatności, w regulaminie, w stopce i na PDF-ach. Puste pole znika. IBAN Knab jest tylko do bufora VAT.", "Aceste date apar pe pagina de confidențialitate, în termeni, în subsol și pe PDF-uri. Un câmp gol dispare. IBAN-ul Knab este doar pentru tamponul de TVA.", "تظهر هذه البيانات في صفحة الخصوصية والشروط والتذييل وملفات PDF. الحقل الفارغ يختفي. حساب Knab للضريبة فقط.");
        Add("AdminSettings.LobsyCompany.LegalName", "Wettelijke naam", "Legal name", "Nazwa prawna", "Nume legal", "الاسم القانوني");
        Add("AdminSettings.LobsyCompany.TradeName", "Handelsnaam", "Trade name", "Nazwa handlowa", "Nume comercial", "الاسم التجاري");
        Add("AdminSettings.LobsyCompany.Name", "Wettelijke naam", "Legal name", "Nazwa prawna", "Nume legal", "الاسم القانوني");
        Add("AdminSettings.LobsyCompany.Visiting", "Bezoekadres", "Visiting address", "Adres siedziby", "Adresă de vizitare", "عنوان الزيارة");
        Add("AdminSettings.LobsyCompany.Postal", "Postadres", "Postal address", "Adres do korespondencji", "Adresă poștală", "عنوان البريد");
        Add("AdminSettings.LobsyCompany.PostalHint", "Laat dit leeg als het postadres hetzelfde is als het bezoekadres.", "Leave this empty when the postal address is the same as the visiting address.", "Zostaw puste, jeśli adres do korespondencji jest taki sam.", "Lasă gol dacă adresa poștală este aceeași cu adresa de vizitare.", "اتركه فارغاً إذا كان عنوان البريد هو نفسه عنوان الزيارة.");
        Add("AdminSettings.LobsyCompany.SupportEmail", "E-mail voor hulp", "Support e-mail", "E-mail pomocy", "E-mail de ajutor", "بريد المساعدة");
        Add("AdminSettings.LobsyCompany.PrivacyEmail", "E-mail voor privacy", "Privacy e-mail", "E-mail prywatności", "E-mail de confidențialitate", "بريد الخصوصية");
        Add("AdminSettings.LobsyCompany.Slogan", "Slogan", "Tagline", "Hasło reklamowe", "Motto", "الشعار");
        Add("AdminSettings.LobsyCompany.SloganHint", "Zichtbaar in de header onder het Lobsy-logo. Leeg laten herstelt de standaardslogan.", "Visible in the header under the Lobsy logo. Leave empty to restore the default slogan.", "Widoczny w nagłówku pod logo Lobsy.", "Vizibil în antet sub logo-ul Lobsy.", "ظاهر في الترويسة تحت شعار Lobsy.");
        Add("AdminSettings.LobsyCompany.Address", "Adres", "Address", "Adres firmy", "Adresă", "العنوان");
        Add("AdminSettings.LobsyCompany.PostalCode", "Postcode", "Postal code", "Kod pocztowy", "Cod poștal", "الرمز البريدي");
        Add("AdminSettings.LobsyCompany.City", "Plaats", "City", "Miasto", "Oraș", "المدينة");
        Add("AdminSettings.LobsyCompany.Country", "Land", "Country", "Kraj", "Țară", "البلد");
        Add("AdminSettings.LobsyCompany.Kvk", "KvK-nummer", "Chamber of Commerce number", "Numer KRS/KVK", "Număr KvK", "رقم الغرفة التجارية");
        Add("AdminSettings.LobsyCompany.Vat", "BTW-nummer", "VAT number", "Numer VAT", "Număr TVA", "رقم ضريبة القيمة المضافة");
        Add("AdminSettings.LobsyCompany.Iban", "Knab BTW-rekening (IBAN)", "Knab VAT account (IBAN)", "Konto VAT Knab (IBAN)", "Cont TVA Knab (IBAN)", "حساب ضريبة Knab (IBAN)");
        Add("AdminSettings.LobsyCompany.IbanHint", "We tonen alleen een gemaskeerd IBAN. Laat het veld ongewijzigd om de huidige rekening te behouden; vul een volledig IBAN in om te wijzigen.", "We only show a masked IBAN. Leave unchanged to keep the current account; enter a full IBAN to change it.", "Pokazujemy tylko zamaskowany IBAN. Zostaw pole bez zmian, aby zachować konto.", "Afișăm doar un IBAN mascat. Lasă câmpul neschimbat ca să păstrezi contul.", "نعرض رقم IBAN مقنّعاً فقط. اترك الحقل كما هو للإبقاء على الحساب.");
        Add("AdminSettings.LobsyCompany.IbanVatHint", "Na elke succesvolle Mollie token-aankoop wordt het BTW-bedrag (21%) als overboeking-opdracht gelogd naar dit IBAN, met het unieke factuurnummer als omschrijving/kenmerk.", "After each successful Mollie token purchase, the VAT amount (21%) is logged as a transfer to this IBAN, with the unique invoice number as reference.", "Po każdym udanym zakupie tokenów Mollie kwota VAT (21%) jest logowana jako przelew na ten IBAN.", "După fiecare achiziție reușită de tokenuri Mollie, TVA (21%) este înregistrat ca transfer pe acest IBAN.", "بعد كل شراء رموز Mollie ناجح يُسجَّل مبلغ الضريبة (21٪) كتحويل إلى هذا IBAN.");
        Add("AdminSettings.LobsyCompany.Phone", "Telefoon", "Phone", "Telefon", "Telefon", "الهاتف");
        Add("AdminSettings.LobsyCompany.Email", "E-mail voor hulp", "Support e-mail", "E-mail pomocy", "E-mail de ajutor", "بريد المساعدة");
        Add("AdminSettings.LobsyCompany.Saved", "Bedrijfsgegevens opgeslagen.", "Company details saved.", "Dane firmy zapisane.", "Datele firmei salvate.", "تم حفظ بيانات الشركة.");
        Add("AdminTabs.TokenPrices", "Tokenprijzen", "Token prices", "Ceny tokenów", "Prețuri token", "أسعار الرموز");
        Add("AdminTabs.PushBom", "PushBom", "PushBom pricing", "Ceny PushBom", "Prețuri PushBom", "تسعير PushBom");
        Add("AdminTabs.FlexTalent", "Flex & talent", "Flex and talent", "Flex i talent", "Flex și talent", "مرن ومواهب");
        Add("AdminTabs.EarlyAdapters", "Early adopters", "Early-adopter rules", "Reguły early adopter", "Reguli early adopter", "المبادرون الأوائل");
        Add("AdminTabs.SalesCommission", "Sales & commissie", "Sales & commission", "Sprzedaż i prowizja", "Sales și comision", "المبيعات والعمولة");

        // 06 · Financiën
        Add("AdminFinance.Lead", "Omzet, uitbetalingen en btw. Alles wat met geld te maken heeft.", "Revenue, payouts and VAT. Everything about money.", "Przychody, wypłaty i VAT. Wszystko o pieniądzach.", "Venituri, plăți și TVA. Tot ce ține de bani.", "الإيرادات والمدفوعات والضريبة. كل ما يخص المال.");
        Add("AdminFinance.RevenueLead", "Betalingen via Mollie, facturen en tokenaankopen. Prijzen staan bij Prijzen & pakketten.", "Payments via Mollie, invoices and token purchases. Prices live under Prices & packages.", "Płatności Mollie, faktury i zakupy tokenów. Ceny są w Ceny i pakiety.", "Plăți via Mollie, facturi și achiziții de tokenuri. Prețurile sunt la Prețuri și pachete.", "مدفوعات Mollie والفواتير وشراء الرموز. الأسعار في الأسعار والباقات.");
        Add("AdminFinance.GoodwillLead", "Tokens toekennen en goodwillhistorie op één plek.", "Grant tokens and goodwill history in one place.", "Przyznawanie tokenów i historia goodwill w jednym miejscu.", "Acordă tokenuri și istoricul goodwill într-un singur loc.", "منح الرموز وسجل حسن النية في مكان واحد.");
        Add("AdminFinance.PayoutsLead", "Self-billing uitbetalingen, inkoop en btw-aangifte.", "Self-billing payouts, purchase costs and VAT filing.", "Wypłaty self-billing, koszty zakupu i deklaracja VAT.", "Plăți self-billing, costuri de achiziție și declarație TVA.", "مدفوعات الفوترة الذاتية وتكاليف الشراء وإقرار الضريبة.");
        Add("AdminFinance.Period", "Periode", "Period", "Okres", "Perioadă", "الفترة");
        Add("AdminFinance.ExportAccounting", "Export voor boekhouding", "Export for accounting", "Eksport do księgowości", "Export pentru contabilitate", "تصدير للمحاسبة");
        Add("AdminFinance.ExportCsv", "Export CSV", "Download CSV", "Pobierz CSV", "Descarcă CSV", "تصدير CSV");
        Add("AdminFinance.Refresh", "Vernieuwen", "Refresh", "Odśwież", "Reîmprospătează", "تحديث");
        Add("AdminFinance.Year", "Jaar", "Year", "Rok", "An", "السنة");
        Add("AdminFinance.Quarter", "Kwartaal", "Quarter", "Kwartał", "Trimestru", "الربع");
        Add("AdminFinance.WholeYear", "Heel jaar", "Whole year", "Cały rok", "Tot anul", "السنة كاملة");
        Add("AdminFinance.OrgFilter", "Organisatie", "Organisation", "Organizacja", "Organizație", "المنظمة");
        Add("AdminFinance.Rows", "regels", "rows", "wierszy", "rânduri", "صفوف");
        Add("AdminFinance.Tab.Transactions", "Transacties", "Transactions", "Transakcje", "Tranzacții", "المعاملات");
        Add("AdminFinance.Tab.Tokenlog", "Tokenlog", "Token log", "Dziennik tokenów", "Jurnal tokenuri", "سجل الرموز");
        Add("AdminFinance.Tab.Kpis", "KPI’s", "KPIs", "KPI", "KPI", "مؤشرات");
        Add("AdminFinance.Tab.Payouts", "Uitbetalingen", "Payouts", "Wypłaty", "Plăți", "المدفوعات");
        Add("AdminFinance.Tab.SmCosts", "Inkoop / salesmanagers", "Purchase / sales managers", "Zakup / sales managerowie", "Achiziții / sales manageri", "مشتريات / مديرو المبيعات");
        Add("AdminFinance.Tab.VatBuffer", "Btw-buffer", "VAT buffer", "Bufor VAT", "Buffer TVA", "احتياطي الضريبة");
        Add("AdminFinance.Tab.VatFiling", "Btw-aangifte & facturen", "VAT filing & invoices", "Deklaracja VAT i faktury", "Declarație TVA și facturi", "إقرار الضريبة والفواتير");
        Add("AdminFinance.Kpi.Revenue", "Omzet (periode, incl. btw)", "Revenue (period, incl. VAT)", "Przychód (okres, z VAT)", "Venit (perioadă, cu TVA)", "الإيراد (الفترة، شامل الضريبة)");
        Add("AdminFinance.Kpi.TokensSold", "Tokens verkocht", "Tokens sold", "Sprzedane tokeny", "Tokenuri vândute", "الرموز المباعة");
        Add("AdminFinance.Kpi.OpenMollie", "Open bij Mollie", "Open at Mollie", "Otwarte w Mollie", "Deschise la Mollie", "مفتوح لدى Mollie");
        Add("AdminFinance.Kpi.VatBuffer", "Btw-buffer", "VAT buffer", "Bufor VAT", "Buffer TVA", "احتياطي الضريبة");
        Add("AdminFinance.Kpi.OpenPayouts", "Open facturen salesmanagers", "Open sales-manager invoices", "Otwarte faktury sales managerów", "Facturi deschise sales manager", "فواتير مديري المبيعات المفتوحة");
        Add("AdminFinance.OldestDays", "oudste {0} dagen", "oldest {0} days", "najstarsze {0} dni", "cele mai vechi {0} zile", "أقدم {0} أيام");
        Add("AdminFinance.VatDueShort", "Q{0} aangifte {1}", "Q{0} filing {1}", "Q{0} deklaracja {1}", "Q{0} declarație {1}", "إقرار Q{0} {1}");
        Add("AdminFinance.OpenCount", "{0} open", "{0} outstanding", "{0} otwarte", "{0} deschise", "{0} مفتوح");
        Add("AdminFinance.OpenPayoutsCard", "Open facturen salesmanagers", "Open sales-manager invoices", "Otwarte faktury sales managerów", "Facturi deschise sales manager", "فواتير مديري المبيعات المفتوحة");
        Add("AdminFinance.ViewPayouts", "Bekijken", "View", "Zobacz", "Vezi", "عرض");
        Add("AdminFinance.Total", "Totaal", "Total", "Suma", "Total", "الإجمالي");
        Add("AdminFinance.VatCardTitle", "Btw Q{0} {1}", "VAT Q{0} {1}", "VAT Q{0} {1}", "TVA Q{0} {1}", "الضريبة Q{0} {1}");
        Add("AdminFinance.VatFiling", "Aangifte", "Filing", "Deklaracja", "Declarație", "الإقرار");
        Add("AdminFinance.VatOmzetEx", "Omzet excl. btw", "Revenue excl. VAT", "Przychód bez VAT", "Venit fără TVA", "إيراد بدون ضريبة");
        Add("AdminFinance.VatDue", "Af te dragen btw (21%)", "VAT due (21%)", "VAT do zapłaty (21%)", "TVA de plată (21%)", "الضريبة المستحقة (21٪)");
        Add("AdminFinance.VatBuffer", "Gereserveerd in buffer", "Reserved in buffer", "Zarezerwowane w buforze", "Rezervat în buffer", "محجوز في الاحتياطي");
        Add("AdminFinance.NoTransactions", "Geen transacties in deze periode.", "No transactions in this period.", "Brak transakcji w tym okresie.", "Nicio tranzacție în această perioadă.", "لا معاملات في هذه الفترة.");
        Add("AdminFinance.NoTokenlog", "Geen tokenlog-regels.", "No token-log rows.", "Brak wierszy dziennika tokenów.", "Niciun rând în jurnalul de tokenuri.", "لا صفوف في سجل الرموز.");
        Add("AdminFinance.NoOpenPayouts", "Geen openstaande facturen.", "No open invoices.", "Brak otwartych faktur.", "Nicio factură deschisă.", "لا فواتير مفتوحة.");
        Add("AdminFinance.NoGoodwill", "Geen goodwill-tokens in deze periode.", "No goodwill tokens in this period.", "Brak tokenów goodwill w tym okresie.", "Niciun token goodwill în această perioadă.", "لا رموز حسن نية في هذه الفترة.");
        Add("AdminFinance.NoCompanies", "Geen bedrijven gevonden.", "No companies found.", "Nie znaleziono firm.", "Nicio firmă găsită.", "لم يتم العثور على شركات.");
        Add("AdminFinance.NoSmCosts", "Geen salesmanager-uitbetalingen in deze periode.", "No sales-manager payouts in this period.", "Brak wypłat sales managerów w tym okresie.", "Nicio plată sales manager în această perioadă.", "لا مدفوعات مدير مبيعات في هذه الفترة.");
        Add("AdminFinance.NoVatTransfers", "Geen BTW-buffer overboekingen in deze periode.", "No VAT-buffer transfers in this period.", "Brak przelewów bufora VAT w tym okresie.", "Niciun transfer buffer TVA în această perioadă.", "لا تحويلات لاحتياطي الضريبة في هذه الفترة.");
        Add("AdminFinance.NoDeclarations", "Nog geen gegenereerde BTW-aangiftes.", "No VAT filings generated yet.", "Brak wygenerowanych deklaracji VAT.", "Nicio declarație TVA generată încă.", "لم يُنشأ أي إقرار ضريبة بعد.");
        Add("AdminFinance.Col.Date", "Datum", "Date", "Data", "Dată", "التاريخ");
        Add("AdminFinance.Col.Invoice", "Factuur", "Invoice", "Faktura", "Factură", "الفاتورة");
        Add("AdminFinance.Col.Org", "Organisatie", "Organisation", "Organizacja", "Organizație", "المنظمة");
        Add("AdminFinance.Col.Product", "Product", "Product line", "Produkt", "Produs", "المنتج");
        Add("AdminFinance.Col.InclVat", "Incl. btw", "Incl. VAT", "Z VAT", "Cu TVA", "شامل الضريبة");
        Add("AdminFinance.Col.Tokens", "Tokens", "Token amount", "Tokeny", "Tokenuri", "الرموز");
        Add("AdminFinance.Col.Value", "Waarde", "Value", "Wartość", "Valoare", "القيمة");
        Add("AdminFinance.Col.Reason", "Reden", "Reason", "Powód", "Motiv", "السبب");
        Add("AdminFinance.Col.IssuedBy", "Uitgegeven door", "Issued by", "Wystawione przez", "Emis de", "صادر عن");
        Add("AdminFinance.Col.Kind", "Soort", "Kind", "Rodzaj", "Tip", "النوع");
        Add("AdminFinance.Col.Payee", "Begunstigde", "Payee", "Odbiorca", "Beneficiar", "المستفيد");
        Add("AdminFinance.Col.Role", "Rol", "Role", "Rola", "Rolul", "الدور");
        Add("AdminFinance.Col.Amount", "Bedrag", "Amount", "Kwota", "Sumă", "المبلغ");
        Add("AdminFinance.Col.Status", "Status", "Payment status", "Status płatności", "Status plată", "الحالة");
        Add("AdminFinance.Col.Paid", "Betaald", "Paid", "Opłacono", "Plătit", "مدفوع");
        Add("AdminFinance.InvoicePdf", "Factuur (pdf)", "Invoice (pdf)", "Faktura (pdf)", "Factură (pdf)", "فاتورة (pdf)");
        Add("AdminFinance.GrantTitle", "Tokens toekennen", "Grant tokens", "Przyznaj tokeny", "Acordă tokenuri", "منح الرموز");
        Add("AdminFinance.GrantLead", "Zoek een organisatie en ken goodwill-tokens toe. Waarde € 0,00 — geen btw of omzet.", "Find an organisation and grant goodwill tokens. Value € 0.00 — no VAT or revenue.", "Znajdź organizację i przyznaj tokeny goodwill. Wartość 0,00 € — bez VAT i przychodu.", "Găsește o organizație și acordă tokenuri goodwill. Valoare 0,00 € — fără TVA sau venit.", "ابحث عن منظمة وامنح رموز حسن النية. القيمة 0,00 € — بلا ضريبة أو إيراد.");
        Add("AdminFinance.GrantAction", "Tokens toekennen", "Grant tokens", "Przyznaj tokeny", "Acordă tokenuri", "منح الرموز");
        Add("AdminFinance.GrantSuccess", "Tokens toegekend. Zie tokenlog voor de reden.", "Tokens granted. See the token log for the reason.", "Tokeny przyznane. Powód w dzienniku tokenów.", "Tokenuri acordate. Vezi jurnalul pentru motiv.", "تم منح الرموز. انظر سجل الرموز للسبب.");
        Add("AdminFinance.HistoryTitle", "Goodwillhistorie", "Goodwill history", "Historia goodwill", "Istoric goodwill", "سجل حسن النية");
        Add("AdminFinance.HistoryLead", "Administratieve waarde € 0,00 — geen BTW-verplichting of omzet. Token-saldo van de ondernemer loopt wel op.", "Administrative value € 0.00 — no VAT obligation or revenue. The employer token balance still increases.", "Wartość administracyjna 0,00 € — bez VAT i przychodu. Saldo tokenów przedsiębiorcy rośnie.", "Valoare administrativă 0,00 € — fără obligație TVA sau venit. Soldul de tokenuri crește totuși.", "قيمة إدارية 0,00 € — بلا التزام ضريبي أو إيراد. رصيد رموز صاحب العمل يرتفع.");
        Add("AdminFinance.SalesCrossLink", "Salesmanagers en ambassadeurs beheer je bij", "Manage sales managers and ambassadors under", "Sales managerów i ambasadorów zarządzasz w", "Sales managerii și ambasadorii se gestionează la", "تُدار مدراء المبيعات والسفراء في");
        Add("AdminFinance.MarkPaid", "Markeer als betaald", "Mark as paid", "Oznacz jako opłacone", "Marchează ca plătit", "علّم كمدفوع");
        Add("AdminFinance.StatusIssued", "Uitgegeven", "Issued", "Wystawiona", "Emisă", "صادرة");
        Add("AdminFinance.BulkMarkPaid", "Markeer {0} als betaald", "Mark {0} as paid", "Oznacz {0} jako opłacone", "Marchează {0} ca plătite", "علّم {0} كمدفوعة");
        Add("AdminFinance.BulkMarkPaidTitle", "Bulk markeren als betaald", "Bulk mark as paid", "Masowe oznaczenie jako opłacone", "Marcare în masă ca plătite", "تعليم جماعي كمدفوع");
        Add("AdminFinance.BulkMarkPaidLead", "Je markeert {0} openstaande self-billing facturen als betaald. Dit gebruikt het bestaande mark-paid endpoint per factuur.", "You will mark {0} open self-billing invoices as paid. This calls the existing mark-paid endpoint per invoice.", "Oznaczysz {0} otwarte faktury self-billing jako opłacone.", "Vei marca {0} facturi self-billing deschise ca plătite.", "ستعلّم {0} فواتير مفتوحة كمدفوعة.");
        Add("AdminFinance.BulkMarkPaidOk", "{0} facturen gemarkeerd als betaald.", "{0} invoices marked as paid.", "{0} faktur oznaczonych jako opłacone.", "{0} facturi marcate ca plătite.", "عُلّمت {0} فواتير كمدفوعة.");
        Add("AdminFinance.BulkMarkPaidPartial", "{0} gelukt, {1} mislukt.", "{0} succeeded, {1} failed.", "{0} OK, {1} nieudane.", "{0} reușite, {1} eșuate.", "{0} نجحت، {1} فشلت.");
        Add("AdminFinance.PayoutCheckouts", "Payout-checkouts", "Payout checkouts", "Checkouty wypłat", "Checkout-uri de plată", "عمليات صرف الدفع");
        Add("AdminFinance.PayoutCheckoutsLead", "Self-service Mollie-payouts van salesmanagers/ambassadeurs (Pending → Paid → Completed).", "Self-service Mollie payouts from sales managers/ambassadors (Pending → Paid → Completed).", "Wypłaty Mollie self-service sales managerów/ambasadorów.", "Plăți Mollie self-service ale sales managerilor/ambasadorilor.", "مدفوعات Mollie ذاتية الخدمة لمديري المبيعات/السفراء.");
        Add("AdminFinance.SmCostsTitle", "Inkoop / kostenposten — salesmanager-uitbetalingen", "Purchase costs — sales-manager payouts", "Koszty zakupu — wypłaty sales managerów", "Costuri de achiziție — plăți sales manager", "تكاليف الشراء — مدفوعات مدير المبيعات");
        Add("AdminFinance.SmCostsLead", "Alleen betaalde self-billing facturen (PaidAt), gelijk aan Rubriek 5. Ex-BTW + BTW (standaard 21% inkoop-btw).", "Paid self-billing invoices only (PaidAt), same as box 5. Ex-VAT + VAT (default 21% purchase VAT).", "Tylko opłacone faktury self-billing (PaidAt), jak Rubryka 5.", "Doar facturi self-billing plătite (PaidAt), ca Rubrica 5.", "فواتير الفوترة الذاتية المدفوعة فقط (PaidAt)، مثل البند 5.");
        Add("AdminFinance.VatWizard", "BTW aangifte versturen / genereren", "Send / generate VAT filing", "Wyślij / wygeneruj deklarację VAT", "Trimite / generează declarația TVA", "إرسال / إنشاء إقرار الضريبة");
        Add("AdminFinance.VatWizardLead", "Selecteer een openstaand kwartaal. Na bevestiging worden omzet- en inkoopregels verwerkt en een PDF opgeslagen.", "Select an open quarter. After confirm, revenue and purchase rows are processed and a PDF is stored.", "Wybierz otwarty kwartał. Po potwierdzeniu przetwarzane są przychody i zakupy oraz zapisywany jest PDF.", "Selectează un trimestru deschis. După confirmare se procesează veniturile și achizițiile și se salvează un PDF.", "اختر ربعًا مفتوحًا. بعد التأكيد تُعالَج بنود الإيراد والمشتريات ويُحفظ PDF.");
        Add("AdminFinance.WhatDrivesTitle", "Wat bepaalt welke prijs?", "What drives which price?", "Co determinuje którą cenę?", "Ce determină care preț?", "ما الذي يحدد أي سعر؟");
        Add("AdminFinance.WhatDrivesLead", "Elke prijsentiteit stuurt iets anders aan. Waar twee entiteiten overlappen, zie de waarschuwingen hieronder — geen datamerge in deze release.", "Each pricing entity drives something different. Where two overlap, see the notes below — no data merge in this release.", "Każda jednostka cenowa steruje czym innym. Przy nakładaniu się — uwagi poniżej.", "Fiecare entitate de preț conduce altceva. Unde se suprapun — notele de mai jos.", "كل كيان تسعير يقود شيئًا مختلفًا. عند التداخل انظر التنبيهات أدناه.");
        Add("AdminFinance.WhatDrives.Entity", "Entiteit", "Entity", "Jednostka", "Entitate", "الكيان");
        Add("AdminFinance.WhatDrives.Drives", "Bepaalt", "Drives", "Determinuje", "Determină", "يحدد");
        Add("AdminFinance.WhatDrives.TokenPacks", "Tokenpakketten", "Token packs", "Pakiety tokenów", "Pachete de tokenuri", "باقات الرموز");
        Add("AdminFinance.WhatDrives.TokenPacksDesc", "Wat werkgevers betalen voor tokens (euro per pack op de Tokens-pagina).", "What employers pay for tokens (euro per pack on the Tokens page).", "Ile pracodawcy płacą za tokeny (euro za pakiet).", "Cât plătesc angajatorii pentru tokenuri (euro pe pachet).", "ما يدفعه أصحاب العمل مقابل الرموز (يورو لكل باقة).");
        Add("AdminFinance.WhatDrives.TokenSpendCost", "Kosten per actie", "Cost per action", "Koszt akcji", "Cost pe acțiune", "التكلفة لكل إجراء");
        Add("AdminFinance.WhatDrives.TokenSpendCostDesc", "Tokens per publicatie, uitlichten, PushBom en contact ontgrendelen, als reserve wanneer geen specifiekere prijs geldt.", "Tokens per publish, highlight, PushBom and unlocking a contact, as a fallback when no more specific price applies.", "Tokeny za publikację, wyróżnienie, PushBom i odblokowanie kontaktu, gdy nie ma dokładniejszej ceny.", "Tokenuri pentru publicare, evidențiere, PushBom și deblocarea contactului, când nu există un preț mai precis.", "رموز للنشر والإبراز وPushBom وفتح جهة الاتصال، عندما لا يوجد سعر أدق.");
        Add("AdminFinance.WhatDrives.VacancyType", "Token-kosten per vacaturetype", "Token cost per vacancy type", "Koszt tokenów według typu oferty", "Cost token pe tip de job", "تكلفة الرمز حسب نوع الوظيفة");
        Add("AdminFinance.WhatDrives.VacancyTypeDesc", "Catalogustarieven per soort vacature (regulier, stage, …). Regulier volgt de tokenprijs voor publiceren.", "Catalog rates per vacancy kind (regular, internship, …). Regular follows the publish token price.", "Stawki katalogowe per rodzaj oferty. Oferta zwykła podąża za ceną tokenów publikacji.", "Tarife catalog pe tipul jobului. Regular urmează prețul în tokenuri pentru publicare.", "أسعار الكتالوج حسب نوع الوظيفة. العادي يتبع سعر الرمز للنشر.");
        Add("AdminFinance.WhatDrives.VacancyCategory", "Vacaturecategorie", "Vacancy category", "Kategoria oferty", "Categorie job", "فئة الوظيفة");
        Add("AdminFinance.WhatDrives.VacancyCategoryDesc", "Wat het prijsmodel voor vacatures echt aftrekt bij publiceren en uitlichten. Die prijs wint bij het echte plaatsen.", "What the vacancy price model actually deducts on publish and highlight. That price wins on a live publish.", "To, co model cen ofert realnie potrąca przy publikacji i wyróżnieniu. Ta cena wygrywa na żywo.", "Ce scade modelul de preț al joburilor la publicare și evidențiere. Prețul acela câștigă la publicarea reală.", "ما يخصمه نموذج سعر الوظائف فعليًا عند النشر والإبراز. ذلك السعر يفوز عند النشر الفعلي.");
        Add("AdminFinance.WhatDrives.SalesPackage", "Salespakketten", "Sales packages", "Pakiety sprzedażowe", "Pachete de vânzare", "باقات المبيعات");
        Add("AdminFinance.WhatDrives.SalesPackageDesc", "Campagne-/partnerpakketten voor sales (niet de werkgever-tokenpacks).", "Campaign/partner packages for sales (not employer token packs).", "Pakiety kampanii/partnerów dla sales (nie pakiety tokenów pracodawcy).", "Pachete campanie/partener pentru sales (nu pachetele de tokenuri angajator).", "باقات حملات/شركاء للمبيعات (ليست باقات رموز أصحاب العمل).");
        Add("AdminFinance.WhatDrives.PushBom", "PushBom-bereiktiers", "PushBom reach tiers", "Progi zasięgu PushBom", "Niveluri de acoperire PushBom", "طبقات نطاق PushBom");
        Add("AdminFinance.WhatDrives.PushBomDesc", "Tokenprijs naar aantal kandidaten in bereik. De vaste PushBom-prijs geldt alleen zonder passende staffel.", "Token price by candidate count in reach. The flat PushBom price applies only without a matching tier.", "Cena tokenów wg liczby kandydatów. Stała cena PushBom tylko bez progu.", "Preț token după numărul de candidați. Prețul fix PushBom doar fără nivel potrivit.", "سعر الرمز بعدد المرشحين. السعر الثابت لـ PushBom فقط بلا طبقة مطابقة.");
        Add("AdminFinance.WhatDrives.SalesCommission", "Commissies voor sales", "Sales commissions", "Prowizje sprzedaży", "Comisioane de vânzare", "عمولات المبيعات");
        Add("AdminFinance.WhatDrives.SalesCommissionDesc", "Basis €/token, highlight-toeslagen en commissiepercentages voor salesmanagers.", "Base €/token, highlight surcharges and commission percentages for sales managers.", "Bazowe €/token, dopłaty highlight i % prowizji sales managerów.", "Bază €/token, suplimente highlight și procente comision sales manager.", "أساس €/رمز ورسوم الإبراز ونسب عمولة مديري المبيعات.");
        Add("AdminFinance.Overlap.Publish", "Let op: de plaatskosten per categorie, de catalogusprijs voor een reguliere vacature en de tokenprijs voor publiceren raken allemaal de publicatiekosten. De categorieprijs wint bij het echte plaatsen; de andere twee blijven als catalogus en reserve.", "Note: the category publish price, the regular-vacancy catalog price and the publish token price all touch publish cost. The category price wins on a live publish; the other two stay as catalog and fallback.", "Uwaga: cena kategorii, cena katalogowa oferty zwykłej i cena tokenów publikacji. Wygrywa cena kategorii.", "Atenție: prețul pe categorie, prețul de catalog și prețul în tokenuri. Câștigă prețul pe categorie.", "تنبيه: سعر الفئة وسعر الكتالوج وسعر رمز النشر. يفوز سعر الفئة.");
        Add("AdminFinance.Overlap.Highlight", "Let op: de highlightprijs van de categorie, de partner-carrousel en de tokenprijs voor uitlichten overlappen. Bij echt plaatsen wint de categorieprijs; de carrouselprijs blijft voor de partnercatalogus.", "Note: the category highlight price, the partner carousel and the highlight token price overlap. A live publish uses the category price; the carousel price stays for the partner catalog.", "Uwaga: cena wyróżnienia kategorii i cena karuzeli partnera. Na żywo wygrywa kategoria.", "Atenție: prețul de evidențiere al categoriei și prețul caruselului. Live câștigă categoria.", "تنبيه: سعر إبراز الفئة وسعر دوّار الشريك. المسار الحي يستخدم الفئة.");
        Add("AdminFinance.Overlap.PushBom", "Let op: de PushBom-staffels en de vaste PushBom-prijs bepalen allebei de kosten. De passende staffel wint; de vaste prijs geldt alleen zonder staffel.", "Note: the PushBom reach tiers and the flat PushBom price both set the cost. The matching tier wins; the flat price applies only without a tier.", "Uwaga: progi PushBom i stała cena. Wygrywa dopasowany próg.", "Atenție: nivelurile PushBom și prețul fix. Câștigă nivelul potrivit.", "تنبيه: طبقات PushBom والسعر الثابت. تفوز الطبقة المطابقة.");

        // 07 · Beveiliging & audit
        Add("AdminShell.SearchCorrelations", "Correlatie", "Correlation", "Korelacja", "Corelație", "الارتباط");
        Add("AdminAudit.Lead", "Wie deed wat, wanneer en waarom. Het auditlog kan niet worden aangepast en wordt 7 jaar bewaard.", "Who did what, when and why. The audit log cannot be changed and is kept for 7 years.", "Kto, co, kiedy i dlaczego. Dziennik audytu jest niezmienny i przechowywany 7 lat.", "Cine a făcut ce, când și de ce. Jurnalul de audit nu poate fi modificat și este păstrat 7 ani.", "من فعل ماذا ومتى ولماذا. سجل التدقيق غير قابل للتعديل ويُحفظ 7 سنوات.");
        Add("AdminAudit.ExportCsv", "Exporteren (CSV)", "Export (CSV)", "Eksport (CSV)", "Export (CSV)", "تصدير (CSV)");
        Add("AdminContent.DeleteCategory",
            "Categorie verwijderen",
            "Delete category",
            "Usuń kategorię",
            "Șterge categoria",
            "حذف الفئة");
        Add("AdminContent.DeleteCategoryBody",
            "Categorie ‘{0}’ verwijderen? Als die in gebruik is, wordt hij gedeactiveerd.",
            "Delete category ‘{0}’? If it is in use, it will be deactivated.",
            "Usunąć kategorię ‘{0}’? Jeśli jest używana, zostanie wyłączona.",
            "Ștergi categoria ‘{0}’? Dacă este folosită, va fi dezactivată.",
            "حذف الفئة ‘{0}’؟ إذا كانت مستخدمة فستُعطَّل.");
        Add("AdminContent.DeleteItem",
            "Item verwijderen",
            "Delete item",
            "Usuń pozycję",
            "Șterge elementul",
            "حذف العنصر");
        Add("AdminContent.DeleteItemBody",
            "‘{0}’ verwijderen? Dit haalt het item uit de keuzelijsten.",
            "Delete ‘{0}’? This removes the item from the pick lists.",
            "Usunąć ‘{0}’? Zniknie z list wyboru.",
            "Ștergi ‘{0}’? Dispare din liste.",
            "حذف ‘{0}’؟ سيختفي من القوائم.");
        Add("AdminContent.ResetFlyerBody",
            "De tekst op het formulier wordt teruggezet naar de standaard. Niets wordt opgeslagen tot je op Opslaan klikt.",
            "The form text is reset to the default. Nothing is saved until you click Save.",
            "Tekst formularza wraca do domyślnego. Nic nie jest zapisywane, dopóki nie klikniesz Zapisz.",
            "Textul formularului revine la implicit. Nimic nu se salvează până apeși Salvează.",
            "يعود نص النموذج إلى الافتراضي. لا يُحفظ شيء حتى تضغط حفظ.");
        Add("AdminAudit.Action.Category",
            "Vacaturecategorie",
            "Vacancy category",
            "Kategoria oferty",
            "Categorie job",
            "فئة الوظيفة");
        Add("AdminAudit.Action.Masterdata",
            "Stamgegeven",
            "Master data",
            "Dane podstawowe",
            "Date de bază",
            "بيانات أساسية");
        Add("AdminAudit.Action.Retention",
            "Bewaartermijn uitgevoerd",
            "Retention run",
            "Retencja uruchomiona",
            "Rulare retenție",
            "تشغيل الاحتفاظ");
        Add("AdminDataAccess.FullId",
            "Vul een volledig gebruikers-id in, of een kort id van minstens 4 tekens (0-9, a-f).",
            "Enter a full user id, or a short id of at least 4 characters (0-9, a-f).",
            "Podaj pełne id użytkownika albo krótki prefiks (min. 4 znaki).",
            "Introdu un id complet sau un prefix de cel puțin 4 caractere.",
            "أدخل معرّف مستخدم كاملاً أو بادئة من 4 أحرف على الأقل.");
        Add("AdminDataAccess.PrefixNote",
            "Kort id filtert de geladen rijen. Plak het volledige id om op de server te zoeken.",
            "A short id filters the loaded rows. Paste the full id to search on the server.",
            "Krótki id filtruje załadowane wiersze.",
            "Un id scurt filtrează rândurile încărcate.",
            "المعرّف القصير يصفّي الصفوف المحمّلة.");
        Add("AdminLogs.Level.Info", "Info", "Info", "Informacja", "Informație", "معلومات");
        Add("AdminLogs.Level.Warning", "Waarschuwing", "Warning", "Ostrzeżenie", "Avertisment", "تحذير");
        Add("AdminLogs.Level.Error", "Fout", "Error", "Błąd", "Eroare", "خطأ");
        Add("AdminFinance.RowOne", "1 regel", "1 row", "1 wiersz", "1 rând", "صف واحد");
        Add("AdminFinance.RowMany", "{0} regels", "{0} rows", "{0} wierszy", "{0} rânduri", "{0} صفوف");
        Add("AdminOrgs.KvkDigits",
            "KvK-nummer moet 8 cijfers zijn.",
            "The Chamber of Commerce number must be 8 digits.",
            "Numer KVK musi mieć 8 cyfr.",
            "Numărul KvK trebuie să aibă 8 cifre.",
            "يجب أن يتكوّن رقم غرفة التجارة من 8 أرقام.");
        Add("AdminOrgs.TypeEmployer", "Werkgever", "Employer", "Pracodawca", "Angajator", "صاحب عمل");
        Add("AdminOrgs.TypeIntermediary", "Intermediair", "Intermediary", "Pośrednik", "Intermediar", "وسيط");
        Add("AdminAudit.ExportFailed",
            "Het bestand kon niet worden opgeslagen. Probeer het opnieuw.",
            "The file could not be saved. Please try again.",
            "Nie udało się zapisać pliku. Spróbuj ponownie.",
            "Fișierul nu a putut fi salvat. Încearcă din nou.",
            "تعذر حفظ الملف. حاول مرة أخرى.");
        Add("AdminAudit.SearchPlaceholder", "Zoek object of correlatie-id", "Search object or correlation id", "Szukaj obiektu lub id korelacji", "Caută obiect sau id corelație", "ابحث عن كائن أو معرّف ارتباط");
        Add("AdminAudit.Filter.ActionAll", "Alle acties", "All actions", "Wszystkie akcje", "Toate acțiunile", "كل الإجراءات");
        Add("AdminAudit.Filter.ResultAll", "Alle", "All", "Wszystkie", "Toate", "الكل");
        Add("AdminAudit.Period.7d", "7 dagen", "7 days", "7 dni", "7 zile", "7 أيام");
        Add("AdminAudit.Period.30d", "30 dagen", "30 days", "30 dni", "30 zile", "30 يومًا");
        Add("AdminAudit.Period.90d", "90 dagen", "90 days", "90 dni", "90 zile", "90 يومًا");
        Add("AdminAudit.Period.All", "Alles", "All time", "Całość", "Tot", "الكل");
        Add("AdminAudit.Empty", "Geen gebeurtenissen gevonden.", "No events found.", "Brak zdarzeń.", "Niciun eveniment.", "لا أحداث.");
        Add("AdminAudit.Col.Time", "Tijd", "Time", "Czas", "Oră", "الوقت");
        Add("AdminAudit.Col.When", "Wanneer", "When", "Kiedy", "Când", "متى");
        Add("AdminAudit.Col.Actor", "Door", "By", "Przez", "De", "بواسطة");
        Add("AdminAudit.Col.Action", "Actie", "Action", "Akcja", "Acțiune", "الإجراء");
        Add("AdminAudit.Col.Object", "Object · reden", "Object · reason", "Obiekt · powód", "Obiect · motiv", "الكائن · السبب");
        Add("AdminAudit.Col.Result", "Resultaat", "Result", "Wynik", "Rezultat", "النتيجة");
        Add("AdminAudit.Col.Correlation", "Correlatie", "Correlation ID", "Korelacja", "Corelație", "الارتباط");
        Add("AdminAudit.CopyCorrelation", "Kopieer correlatie-id", "Copy correlation id", "Kopiuj id korelacji", "Copiază id corelație", "نسخ معرّف الارتباط");
        Add("AdminAudit.Result.Success", "Gelukt", "Succeeded", "Udane", "Reușit", "نجح");
        Add("AdminAudit.Result.Denied", "Geblokkeerd", "Denied", "Odrzucone", "Refuzat", "مرفوض");
        Add("AdminAudit.Result.Failed", "Mislukt", "Failed", "Nieudane", "Eșuat", "فشل");
        Add("AdminAudit.Action.MfaReset", "2FA gereset", "2FA reset", "Reset 2FA", "Reset 2FA", "إعادة تعيين 2FA");
        Add("AdminAudit.Action.Support", "Support-toegang", "Support access", "Dostęp support", "Acces support", "وصول الدعم");
        Add("AdminAudit.Action.Setting", "Instelling gewijzigd", "Setting changed", "Zmiana ustawienia", "Setare modificată", "تغيير إعداد");
        Add("AdminAudit.Action.Export", "Export gemaakt", "Export created", "Eksport utworzony", "Export creat", "تم التصدير");
        Add("AdminAudit.Action.Block", "Gebruiker geblokkeerd", "User blocked", "Użytkownik zablokowany", "Utilizator blocat", "مستخدم محظور");
        Add("AdminAudit.Action.Tokens", "Tokens verleend", "Tokens granted", "Przyznano tokeny", "Tokenuri acordate", "رموز ممنوحة");
        Add("AdminAudit.Action.Deleted", "Account verwijderd", "Account deleted", "Konto usunięte", "Cont șters", "حساب محذوف");
        Add("AdminAudit.Action.CandidateProfileReset", "Kandidaatprofiel gereset", "Candidate profile reset", "Profil kandydata zresetowany", "Profil candidat resetat", "إعادة ضبط ملف المرشح");
        Add("AdminAudit.Action.LoginFailed", "Login mislukt", "Login failed", "Nieudane logowanie", "Autentificare eșuată", "فشل تسجيل الدخول");
        Add("AdminAudit.Action.SystemAdminLogin", "Break-glass beheerder ingelogd", "Break-glass administrator signed in", "Logowanie break-glass admin", "Autentificare administrator break-glass", "تسجيل دخول مشرف break-glass");
        Add("AdminAudit.ActiveSupport", "Actieve support-toegang", "Active support access", "Aktywny dostęp support", "Acces support activ", "وصول دعم نشط");
        Add("AdminAudit.ActiveSupportEmpty", "Geen actieve support-toegang.", "No active support access.", "Brak aktywnego dostępu support.", "Niciun acces support activ.", "لا وصول دعم نشط.");
        Add("AdminAudit.MaskingOn", "Gegevens standaard gemaskeerd", "Data masked by default", "Dane domyślnie maskowane", "Date mascate implicit", "البيانات مقنّعة افتراضيًا");
        Add("AdminAudit.On", "Aan", "On", "Wł.", "Pornit", "تشغيل");
        Add("AdminAudit.Off", "Uit", "Off", "Wył.", "Oprit", "إيقاف");
        Add("AdminAudit.RetentionJob", "Bewaartermijn-taak", "Retention job", "Zadanie retencji", "Job retenție", "مهمة الاحتفاظ");
        Add("AdminAudit.RetentionSchedule", "Nacht 03:00", "Night 03:00", "Noc 03:00", "Noapte 03:00", "ليلًا 03:00");
        Add("AdminAudit.LastRetention", "Laatste run", "Last run", "Ostatni przebieg", "Ultima rulare", "آخر تشغيل");
        Add("AdminAudit.Admins", "Beheerders", "Administrators", "Administratorzy", "Administratori", "المسؤولون");
        Add("AdminAudit.WithMfa", "Met 2FA", "With 2FA", "Z 2FA", "Cu 2FA", "مع 2FA");
        Add("AdminAudit.DrawerTitle", "Gebeurtenis", "Event", "Zdarzenie", "Eveniment", "حدث");
        Add("AdminAudit.Reason", "Reden", "Reason", "Powód", "Motiv", "السبب");
        Add("AdminAudit.Changes", "Wijzigingen", "Changes", "Zmiany", "Modificări", "التغييرات");
        Add("AdminDash.RecentAudit", "Recente beheeracties", "Recent admin actions", "Ostatnie działania admina", "Acțiuni admin recente", "إجراءات الإدارة الأخيرة");
        Add("AdminDash.AuditLink", "Auditlog →", "Audit log →", "Dziennik audytu →", "Jurnal audit →", "سجل التدقيق →");
        Add("AdminDash.RecentAuditEmpty", "Nog geen beheeracties gelogd.", "No admin actions logged yet.", "Brak działań admina.", "Nicio acțiune admin încă.", "لا إجراءات إدارة بعد.");
        Add("AdminMfa.Lead", "Overzicht van 2FA-inschrijving per rol en recente resets.", "Overview of 2FA enrollment per role and recent resets.", "Przegląd 2FA per rola i ostatnie resetowania.", "Prezentare 2FA pe rol și resetări recente.", "نظرة عامة على 2FA لكل دور وإعادات التعيين الأخيرة.");
        Add("AdminMfa.ByRole", "Per rol", "By role", "Według roli", "Pe rol", "حسب الدور");
        Add("AdminMfa.Col.Role", "Rol", "Role", "Rola", "Rol", "الدور");
        Add("AdminMfa.Col.Enrolled", "Ingeschreven", "Enrolled", "Zarejestrowani", "Înregistrați", "مسجّلون");
        Add("AdminMfa.Col.NotEnrolled", "Niet ingeschreven", "Not enrolled", "Niezarejestrowani", "Neînregistrați", "غير مسجّلين");
        Add("AdminMfa.Col.ViaIdp", "Via IdP", "Through IdP", "Przez IdP", "Prin IdP", "عبر IdP");
        Add("AdminMfa.Col.Total", "Totaal", "Total", "Razem", "Total", "الإجمالي");
        Add("AdminMfa.Without", "Beheerders zonder 2FA", "Admins without 2FA", "Administratorzy bez 2FA", "Administratori fără 2FA", "مسؤولون بدون 2FA");
        Add("AdminMfa.WithoutEmpty", "Iedereen heeft 2FA.", "Everyone has 2FA.", "Wszyscy mają 2FA.", "Toți au 2FA.", "الجميع لديهم 2FA.");
        Add("AdminMfa.LastActive", "Laatst actief", "Last active", "Ostatnia aktywność", "Ultima activitate", "آخر نشاط");
        Add("AdminMfa.Recent", "Recente 2FA- en support-acties", "Recent 2FA and support actions", "Ostatnie akcje 2FA i support", "Acțiuni 2FA și support recente", "إجراءات 2FA والدعم الأخيرة");
        Add("AdminPrivacy.Lead", "Feiten over maskering, bewaartermijnen en uitgevoerde verwijderingen. Geen verzoekenwachtrij.", "Facts about masking, retention and completed deletions. No request queue.", "Fakty o maskowaniu, retencji i usunięciach. Bez kolejki wniosków.", "Fapte despre mascare, retenție și ștergeri. Fără coadă de cereri.", "حقائق عن التقنيع والاحتفاظ والحذف. بدون طابور طلبات.");
        Add("AdminPrivacy.MaskingDefault", "Persoonsgegevens standaard gemaskeerd", "Personal data masked by default", "Dane osobowe domyślnie maskowane", "Date personale mascate implicit", "البيانات الشخصية مقنّعة افتراضيًا");
        Add("AdminPrivacy.Retention", "Bewaartermijnen", "Retention periods", "Okresy przechowywania", "Perioade de retenție", "فترات الاحتفاظ");
        Add("AdminPrivacy.Col.Dataset", "Dataset", "Data set", "Zbiór", "Set de date", "مجموعة البيانات");
        Add("AdminPrivacy.Col.Days", "Dagen", "Days", "Dni", "Zile", "أيام");
        Add("AdminPrivacy.AdminAudit", "Admin-auditlog", "Admin audit log", "Dziennik audytu admina", "Jurnal audit admin", "سجل تدقيق الإدارة");
        Add("AdminPrivacy.AccessLog", "Gegevensinzage-log", "Data access log", "Dziennik dostępu", "Jurnal acces date", "سجل الاطلاع");
        Add("AdminPrivacy.PlatformLogs", "Systeemlogs", "System logs", "Logi systemowe", "Jurnale sistem", "سجلات النظام");
        Add("AdminPrivacy.LastRun", "Laatste bewaartermijn-run", "Last retention run", "Ostatni przebieg retencji", "Ultima rulare retenție", "آخر تشغيل احتفاظ");
        Add("AdminPrivacy.NoRunYet", "Nog geen run gelogd.", "No run logged yet.", "Brak przebiegu.", "Nicio rulare încă.", "لا تشغيل بعد.");
        Add("AdminPrivacy.RecentDeleted", "Recente accountverwijderingen", "Recent account deletions", "Ostatnie usunięcia kont", "Ștergeri recente de cont", "حذف حسابات حديث");
        Add("AdminPrivacy.NoDeleted", "Geen recente verwijderingen.", "No recent deletions.", "Brak usunięć.", "Nicio ștergere recentă.", "لا حذف حديث.");
        Add("AdminUsers.TabActivity", "Activiteit", "Activity", "Aktywność", "Activitate", "النشاط");
        Add("AdminUsers.ActivityEmpty", "Nog geen activiteit voor deze gebruiker.", "No activity for this user yet.", "Brak aktywności.", "Nicio activitate încă.", "لا نشاط بعد.");
        Add("AdminUsers.ActivityViewed", "Ingezien: {0}", "Viewed: {0}", "Podgląd: {0}", "Vizualizat: {0}", "اطّلع: {0}");
        Add("AdminSettings.FeaturesLeadAudit", "Zet onderdelen van het platform aan of uit. Elke wijziging wordt met reden gelogd in het auditlog.", "Turn platform parts on or off. Every change is logged with a reason in the audit log.", "Włącz lub wyłącz części platformy. Każda zmiana jest logowana z powodem.", "Pornește sau oprește părți ale platformei. Fiecare modificare este jurnalizată cu motiv.", "شغّل أو أوقف أجزاء المنصة. يُسجَّل كل تغيير مع سبب في سجل التدقيق.");
        Add("AdminSettings.Reason", "Reden", "Reason", "Powód", "Motiv", "السبب");
        Add("AdminSettings.ReasonPlaceholder", "Optioneel, verplicht bij riskante wijzigingen", "Optional; required for risky changes", "Opcjonalnie; wymagane przy ryzykownych zmianach", "Opțional; obligatoriu la schimbări riscante", "اختياري؛ مطلوب للتغييرات الخطرة");
        Add("AdminSettings.SaveAndLog", "Opslaan en loggen", "Save and log", "Zapisz i zaloguj", "Salvează și jurnalizează", "حفظ وتسجيل");
        Add("AdminSettings.ChangesPanel", "Wijzigingen", "Changes", "Zmiany", "Modificări", "التغييرات");
        Add("AdminSettings.ChangesEmpty", "Nog geen instellingswijzigingen.", "No setting changes yet.", "Brak zmian ustawień.", "Nicio modificare de setări.", "لا تغييرات إعدادات بعد.");
        Add("AdminSettings.LastChangedBy", "Laatst gewijzigd door {0} · {1}", "Last changed by {0} · {1}", "Ostatnio zmienione przez {0} · {1}", "Ultima modificare de {0} · {1}", "آخر تعديل بواسطة {0} · {1}");
        Add("AdminDataAccess.Actor", "Wie (naam of e-mail)", "Who (name or email)", "Kto (imię lub e-mail)", "Cine (nume sau e-mail)", "من (الاسم أو البريد)");
        Add("AdminDataAccess.Subject", "Over wie (naam of e-mail)", "About whom (name or email)", "O kim (imię lub e-mail)", "Despre cine (nume sau e-mail)", "عن من (الاسم أو البريد)");
        Add("AdminDataAccess.Col.Actor", "Wie", "Who", "Kto", "Cine", "من");
        Add("AdminDataAccess.Col.Subject", "Over wie", "About whom", "O kim", "Despre cine", "عن من");
        Add("AdminDataAccess.NoUser", "Geen gebruiker met die naam of dat e-mailadres.", "No user with that name or email.", "Brak użytkownika o tej nazwie lub e-mailu.", "Niciun utilizator cu acest nume sau e-mail.", "لا مستخدم بهذا الاسم أو البريد.");
        Add("AdminDataAccess.NoMatch", "Geen gebruiker gevonden", "No user found", "Nie znaleziono użytkownika", "Niciun utilizator găsit", "لم يُعثر على مستخدم");
        Add("AdminDataAccess.Unknown", "Onbekend", "Unknown person", "Nieznana osoba", "Persoană necunoscută", "شخص غير معروف");
        Add("AdminDataAccess.PickUser", "Kies een gebruiker uit de lijst.", "Choose a user from the list.", "Wybierz użytkownika z listy.", "Alege un utilizator din listă.", "اختر مستخدمًا من القائمة.");
        Add("AdminDataAccess.Action.Viewed", "Gegevensinzage bekeken", "Data access viewed", "Wyświetlono wgląd w dane", "Acces la date vizualizat", "تم عرض الاطلاع على البيانات");
        Add("AdminDataAccess.Action.View", "Bekeken", "Viewed", "Wyświetlono", "Văzut", "تم العرض");
        Add("AdminDataAccess.Action.Pdf", "PDF gemaakt", "PDF created", "Utworzono PDF", "PDF creat", "تم إنشاء PDF");
        Add("AdminDataAccess.Action.Download", "Gedownload", "Downloaded", "Pobrano", "Descărcat", "تم التنزيل");
        Add("AdminDataAccess.Action.List", "Lijst bekeken", "List viewed", "Wyświetlono listę", "Listă vizualizată", "تم عرض القائمة");
        Add("AdminDataAccess.Reason.Page", "Pagina {0}", "Page {0}", "Strona {0}", "Pagina numărul {0}", "الصفحة {0}");
        Add("AdminDataAccess.Reason.Actor", "wie {0}", "who {0}", "kto {0}", "cine {0}", "من {0}");
        Add("AdminDataAccess.Reason.Subject", "over wie {0}", "about {0}", "o kim {0}", "despre cine {0}", "عن {0}");
        Add("AdminAudit.Target.Retention", "Bewaartermijn", "Retention period", "Okres przechowywania", "Perioadă de păstrare", "مدة الاحتفاظ");
        Add("AdminAudit.Target.AuditCsv", "Auditlog (CSV)", "Audit log (CSV)", "Dziennik audytu (CSV)", "Jurnal de audit (CSV)", "سجل التدقيق (CSV)");
        Add("AdminToken.Kind.Purchase", "Aankoop", "Purchase", "Zakup", "Achiziție", "شراء");
        Add("AdminToken.Kind.Spend", "Uitgave", "Spend", "Wydatek", "Cheltuială", "إنفاق");
        Add("AdminToken.Kind.Grant", "Toegekend", "Granted", "Przyznano", "Acordat", "ممنوح");
        Add("AdminToken.Kind.Allocation", "Toewijzing", "Allocation", "Przydział", "Alocare", "تخصيص");
        Add("AdminToken.Kind.Goodwill", "Coulance", "Goodwill", "Uznaniowo", "Bunăvoință", "حسن النية");
        Add("AdminToken.Reason.PushBom", "Naar boven duwen", "Push to top", "Wypchnij na górę", "Împinge sus", "دفع للأعلى");
        Add("AdminToken.Reason.Extend", "Verlengen", "Extend", "Przedłużenie", "Prelungire", "تمديد");
        Add("AdminToken.Reason.ContactUnlock", "Contact ontgrendeld", "Contact unlocked", "Kontakt odblokowany", "Contact deblocat", "تم فتح جهة الاتصال");
        Add("AdminToken.Reason.InsightsUnlock", "Inzichten ontgrendeld", "Insights unlocked", "Analizy odblokowane", "Analize deblocate", "تم فتح الرؤى");
        Add("Admin.MailTestTechnicalName", "Technische naam: {0}", "Technical name: {0}", "Nazwa techniczna: {0}", "Nume tehnic: {0}", "الاسم التقني: {0}");
        Add("AdminDataAccess.Resource", "Gegeven", "Data item", "Dane", "Dată", "البيان");
        Add("AdminDataAccess.Empty", "Geen inzage-logs gevonden.", "No access logs found.", "Brak logów dostępu.", "Niciun jurnal de acces.", "لا سجلات اطلاع.");
        Add("AdminLogs.Col.Date", "Datum", "Date", "Data", "Dată", "التاريخ");
        Add("AdminLogs.Col.Level", "Niveau", "Log level", "Poziom", "Nivel", "المستوى");
        Add("AdminLogs.Col.Category", "Categorie", "Category", "Kategoria", "Categorie jurnal", "الفئة");
        Add("Logs.Category.Scholen.Audit", "Scholen", "Schools", "Szkoły", "Școli", "المدارس");
        Add("Logs.Category.AtsScrape", "ATS-import", "ATS import", "Import ATS", "Import ATS", "استيراد ATS");
        Add("Logs.Category.EmployerReaction", "Reactie werkgever", "Employer reaction", "Reakcja pracodawcy", "Reacția angajatorului", "رد صاحب العمل");
        Add("Logs.Category.EmployerNewApplication", "Nieuwe sollicitatie", "New application", "Nowa aplikacja", "Candidatură nouă", "طلب جديد");
        Add("Logs.Category.ApplicationConfirmation", "Sollicitatie bevestigd", "Application confirmed", "Aplikacja potwierdzona", "Candidatură confirmată", "تم تأكيد الطلب");
        Add("Logs.Category.Unsubscribe", "Uitschrijving", "Unsubscribe", "Wypisanie", "Dezabonare", "إلغاء الاشتراك");
        Add("TokenSpendCost.Publish", "Publiceren", "Publish", "Publikacja", "Publicare", "النشر");
        Add("TokenSpendCost.PushBom", "PushBom", "PushBom", "PushBom", "PushBom", "PushBom");
        Add("TokenSpendCost.Highlight", "Uitlichten", "Highlight", "Wyróżnienie", "Evidențiere", "إبراز");
        Add("TokenSpendCost.Extend", "Verlengen", "Extend", "Przedłuż", "Prelungește", "تمديد");
        Add("TokenSpendCost.ContactUnlock", "Contact ontgrendelen", "Unlock contact", "Odblokuj kontakt", "Deblochează contactul", "فتح جهة الاتصال");
        Add("TokenSpendCost.InsightsUnlock", "Kandidaatinzichten ontgrendelen", "Unlock candidate insights", "Odblokuj wgląd w kandydata", "Deblochează informațiile despre candidat", "فتح رؤى المرشح");
        Add("AdminFinance.CostIntro", "De PushBom-prijs volgt uit de bereik-tiers hieronder. De vaste PushBom-kost geldt alleen als er geen passende tier is.", "The PushBom price comes from the reach tiers below. The fixed PushBom cost is only a fallback when no tier matches.", "Cena PushBom wynika z progów zasięgu poniżej. Stały koszt PushBom działa tylko, gdy żaden próg nie pasuje.", "Prețul PushBom vine din treptele de acoperire de mai jos. Costul fix PushBom se folosește doar când nicio treaptă nu se potrivește.", "سعر PushBom يأتي من مستويات الوصول أدناه. التكلفة الثابتة تُستخدم فقط إذا لم يطابق أي مستوى.");
        Add("Vacaturecategorie.PublishCostTokens", "Plaatskosten per categorie", "Publish cost per category", "Koszt publikacji kategorii", "Cost publicare pe categorie", "تكلفة النشر لكل فئة");
        Add("AdminLogs.Col.Message", "Bericht", "Message", "Wiadomość", "Mesaj", "الرسالة");
        Add("AdminLogs.Detail", "Foutdetails", "Error detail", "Szczegóły błędu", "Detalii eroare", "تفاصيل الخطأ");
        Add("AdminLogs.NoDetail", "Geen extra details.", "No extra detail.", "Brak dodatkowych szczegółów.", "Fără detalii suplimentare.", "لا تفاصيل إضافية.");
        Add("AdminLogs.OpenRow", "Toon de foutdetails", "Show the error detail", "Pokaż szczegóły błędu", "Arată detaliile erorii", "عرض تفاصيل الخطأ");
        Add("AdminLogs.Empty", "Geen logs gevonden.", "No logs found.", "Brak logów.", "Niciun jurnal.", "لا سجلات.");
        Add("AdminLogs.CategoryPlaceholder", "Categorie", "Category", "Kategoria", "Filtrează categoria", "الفئة");
        Add("Admin.Ambassador.SetOverride", "Afspraak vastleggen", "Set override", "Ustaw wyjątek", "Setează excepția", "تعيين استثناء");
        Add("Admin.Ambassador.ClearOverride", "Wissen", "Clear", "Wyczyść", "Șterge", "مسح");

        // Onderhoudsmodus (errors 05). Admin UI stays nl + en.
        Add("Admin.Maintenance.Title", "Onderhoudsmodus", "Maintenance mode");
        Add("Admin.Maintenance.Desc", "Zet het platform in onderhoud voor een risicovolle deploy of migratie.", "Put the platform into maintenance for a risky deploy or migration.");
        Add("Admin.Maintenance.Impact", "Iedereen behalve admins ziet de onderhoudspagina.", "Everyone except admins sees the maintenance page.");
        Add("Admin.Maintenance.Banner", "Onderhoudsmodus staat AAN. Bezoekers zien de onderhoudspagina.", "Maintenance mode is ON. Visitors see the maintenance page.");
        Add("Admin.Maintenance.BannerLink", "Naar de schakelaar", "To the switch");
        Add("Admin.Maintenance.ExpectedEnd", "Verwacht klaar om", "Expected to be done at");
        Add("Admin.Maintenance.ExpectedEndHint", "Amsterdamse tijd. Leeg laten mag.", "Amsterdam time. May be left empty.");
        Add("Admin.Maintenance.Note", "Interne notitie", "Internal note");
        Add("Admin.Maintenance.NoteHint", "Alleen voor admins. Bezoekers zien dit nooit.", "Admins only. Visitors never see this.");
        Add("Admin.Maintenance.Propagation", "Binnen 15 seconden overal actief.", "Active everywhere within 15 seconds.");
        Add("Admin.Maintenance.ActiveSince", "Actief sinds {0} door {1}", "Active since {0} by {1}");
        Add("Admin.Maintenance.ConfirmTitle", "Onderhoudsmodus aanzetten", "Turn on maintenance mode");
        Add("Admin.Maintenance.ConfirmLead", "Bezoekers zien vanaf nu de onderhoudspagina. Jij blijft erin.", "Visitors will see the maintenance page from now on. You stay in.");
        Add("Admin.Maintenance.Saved", "Opgeslagen.", "Saved.");
        Add("Admin.Maintenance.UnknownAdmin", "een beheerder", "an admin");

        Add("AdminUsers.OpenMissing", "Deze gebruiker is niet gevonden.", "This user was not found.", "Nie znaleziono tego użytkownika.", "Acest utilizator nu a fost găsit.", "لم يُعثر على هذا المستخدم.");
        Add("AdminUsers.ColCreated", "Aangemaakt", "Created", "Utworzono", "Creat", "أُنشئ");
        Add("AdminUsers.ColSelect", "Selectie", "Selection", "Wybór", "Selecție", "تحديد");
        Add("AdminOrgs.KvkHint", "Vul 8 cijfers in.", "Enter 8 digits.", "Wpisz 8 cyfr.", "Introdu 8 cifre.", "أدخل 8 أرقام.");
        Add("AdminLogs.Col.Code", "Supportcode", "Support code", "Kod wsparcia", "Cod suport", "رمز الدعم");
        Add("AdminLogs.SearchPlaceholder", "Zoek op LB-code of bericht", "Search by LB code or message", "Szukaj kodu LB lub treści", "Caută cod LB sau mesaj", "ابحث برمز LB أو الرسالة");
        Add("AdminAudit.Action.Flyer", "Flyer bijgewerkt", "Flyer updated", "Ulotka zaktualizowana", "Flyer actualizat", "تم تحديث النشرة");
        Add("AdminAudit.Action.CategoryCreated", "Vacaturecategorie aangemaakt", "Vacancy category created", "Utworzono kategorię oferty", "Categorie job creată", "أُنشئت فئة وظيفة");
        Add("AdminAudit.Action.CategoryUpdated", "Vacaturecategorie gewijzigd", "Vacancy category updated", "Zmieniono kategorię oferty", "Categorie job modificată", "عُدّلت فئة وظيفة");
        Add("AdminAudit.Action.CategoryDeleted", "Vacaturecategorie verwijderd", "Vacancy category deleted", "Usunięto kategorię oferty", "Categorie job ștearsă", "حُذفت فئة وظيفة");
        Add("AdminAudit.Action.MasterdataCreated", "Stamgegeven aangemaakt", "Master data created", "Utworzono dane podstawowe", "Dată de bază creată", "أُنشئ بيان أساسي");
        Add("AdminAudit.Action.MasterdataUpdated", "Stamgegeven gewijzigd", "Master data updated", "Zmieniono dane podstawowe", "Dată de bază modificată", "عُدّل بيان أساسي");
        Add("AdminAudit.Action.MasterdataDeleted", "Stamgegeven verwijderd", "Master data deleted", "Usunięto dane podstawowe", "Dată de bază ștearsă", "حُذف بيان أساسي");
        Add("AdminAudit.Action.BeheerTodoCreated", "To-do aangemaakt", "To-do created", "Utworzono to-do", "To-do creat", "أُنشئ to-do");
        Add("AdminAudit.Action.BeheerTodoUpdated", "To-do bijgewerkt", "To-do updated", "Zaktualizowano to-do", "To-do actualizat", "حُدّث to-do");
        Add("AdminAudit.Action.BeheerTodoMarkDone", "To-do afgerond", "To-do marked done", "To-do ukończone", "To-do marcat gata", "to-do منجز");
        Add("AdminAudit.Action.BeheerTodoDeleted", "To-do verwijderd", "To-do deleted", "Usunięto to-do", "To-do șters", "حُذf to-do");
        Add("AdminAudit.Action.Sessions", "Sessies", "Sessions", "Sesje", "Sesiuni", "الجلسات");
        Add("AdminAudit.Action.TestUnlockReset", "Tests van testaccount gereset", "Test account tests reset", "Zresetowano testy konta testowego", "Testele contului de test au fost resetate", "أُعيد ضبط اختبارات حساب الاختبار");
        Add("AdminAudit.Action.WhoAmIRegenerate", "Verhaal opnieuw gemaakt", "Story generated again", "Historia wygenerowana ponownie", "Povestea a fost generată din nou", "أُعيد إنشاء القصة");
        Add("AdminAudit.Action.MisuseHandled", "Melding referent afgehandeld", "Referee report handled", "Zgłoszenie referenta załatwione", "Raportul referentului a fost rezolvat", "تمت معالجة بلاغ المرجع");
        Add("AdminAudit.Action.Unblock", "Blokkade opgeheven", "Block lifted", "Blokada zdjęta", "Blocarea a fost ridicată", "رُفع الإيقاف");
        Add("AdminAudit.Action.PricingUpdated", "Prijzen gewijzigd", "Prices changed", "Ceny zmienione", "Prețuri modificate", "تم تغيير الأسعار");
        Add("AdminAudit.Action.PricingDeleted", "Prijs verwijderd", "Price removed", "Cena usunięta", "Preț șters", "تم حذف السعر");
        Add("AdminAudit.Action.CompanyUpdated", "Bedrijfsgegevens gewijzigd", "Company details changed", "Dane firmy zmienione", "Date firmă modificate", "تم تغيير بيانات الشركة");
        Add("AdminAudit.Action.AboutUpdated", "Over ons bijgewerkt", "About us updated", "O nas zaktualizowane", "Despre noi actualizat", "تم تحديث من نحن");
        Add("AdminAudit.Action.IntegrationUpdated", "Koppeling gewijzigd", "Connection changed", "Połączenie zmienione", "Conexiune modificată", "تم تغيير الربط");
        Add("AdminAudit.Action.RoleChanged", "Rol gewijzigd", "Role changed", "Rola zmieniona", "Rol schimbat", "تم تغيير الدور");
        Add("AdminAudit.Action.TakeoverApproved", "Overname goedgekeurd", "Takeover approved", "Przejęcie zatwierdzone", "Preluare aprobată", "تمت الموافقة على الاستلام");
        Add("AdminAudit.Action.TakeoverRejected", "Overname afgewezen", "Takeover rejected", "Przejęcie odrzucone", "Preluare respinsă", "رُفض الاستلام");
        Add("AdminAudit.Action.InvoicePaid", "Factuur op betaald gezet", "Invoice marked paid", "Faktura oznaczona jako opłacona", "Factură marcată ca plătită", "وُضعت الفاتورة على مدفوعة");
        Add("AdminAudit.Action.VacancyExtended", "Vacature verlengd", "Vacancy extended", "Oferta przedłużona", "Job prelungit", "تم تمديد الوظيفة");
        Add("AdminAudit.Action.VacancyInactive", "Vacature offline gehaald", "Vacancy taken offline", "Oferta wyłączona", "Job scos offline", "أُوقفت الوظيفة");
        Add("AdminAudit.Action.VacancyPurged", "Vacature definitief verwijderd", "Vacancy permanently deleted", "Oferta trwale usunięta", "Job șters definitiv", "حُذفت الوظيفة نهائياً");
        Add("AdminAudit.Action.ApiKeyOff", "API-sleutel uitgezet", "API key turned off", "Klucz API wyłączony", "Cheie API oprită", "أُوقف مفتاح API");
        Add("AdminAudit.Action.ReportDecided", "Melding beoordeeld", "Report reviewed", "Zgłoszenie rozpatrzone", "Raport evaluat", "تم تقييم البلاغ");
        Add("AdminAudit.Action.EmailTest", "Testmail verstuurd", "Test email sent", "Wiadomość testowa wysłana", "E-mail de test trimis", "أُرسل بريد تجريبي");
        Add("AdminAudit.Action.OccupationDayGenerate", "Dag gegenereerd", "Day generated", "Wygenerowano dzień", "Zi generată", "تم توليد اليوم");
        Add("AdminAudit.Action.OccupationDayStart", "Dagen genereren gestart", "Day generation started", "Uruchomiono generowanie dni", "Generarea zilelor a pornit", "بدأ توليد الأيام");
        Add("AdminAudit.Action.OccupationDayStop", "Dagen genereren gestopt", "Day generation stopped", "Zatrzymano generowanie dni", "Generarea zilelor s-a oprit", "توقف توليد الأيام");
        Add("AdminAudit.Action.OccupationDayImport", "Dagen geïmporteerd", "Days imported", "Zaimportowano dni", "Zile importate", "تم استيراد الأيام");
        Add("AdminAudit.Action.OccupationDayDagtekstenImport", "Dagteksten geïmporteerd", "Day texts imported", "Zaimportowano teksty dnia", "Texte zilnice importate", "تم استيراد نصوص اليوم");
        Add("AdminAudit.Action.OccupationDayExport", "Dagen geëxporteerd", "Days exported", "Wyeksportowano dni", "Zile exportate", "تم تصدير الأيام");
        Add("AdminAudit.Action.OccupationDayProbe", "Eén beroep getest", "One occupation tested", "Sprawdzono jeden zawód", "O meserie testată", "تم اختبار مهنة واحدة");
        Add("AdminAction.Resource.Users", "Gebruikerslijst", "User list", "Lista użytkowników", "Lista utilizatorilor", "قائمة المستخدمين");
        Add("AdminAction.Resource.UserSessions", "Gebruikerssessies", "User sessions", "Sesje użytkownika", "Sesiuni utilizator", "جلسات المستخدم");
        Add("AdminAction.Resource.PlatformLogs", "Platformlogs", "Platform logs", "Logi platformy", "Jurnale platformă", "سجلات المنصة");
        Add("AdminAction.Resource.Audit", "Auditlog", "Audit log", "Dziennik audytu", "Jurnal de audit", "سجل التدقيق");
        Add("AdminAction.Resource.AccessLog", "Gegevensinzage", "Data access", "Wgląd w dane", "Acces la date", "الاطلاع على البيانات");
        Add("AdminAction.Resource.AdminSearch", "Beheer-zoekopdracht", "Admin search", "Wyszukiwanie w panelu", "Căutare în administrare", "بحث الإدارة");
        Add("AdminAction.Resource.PupilCode", "Leerlingcode", "Pupil code", "Kod ucznia", "Cod elev", "رمز التلميذ");
        Add("AdminAction.Resource.ApplicationCv", "CV van sollicitatie", "Application CV", "CV aplikacji", "CV-ul candidaturii", "سيرة الطلب");
        Add("AdminLogs.Message.SchoolRetention", "Bewaartermijn scholen uitgevoerd", "School retention run finished", "Retencja szkół wykonana", "Păstrarea datelor școlilor a rulat", "تم تنفيذ مدة حفظ المدارس");
        Add("AdminLogs.Message.SourceFailed", "Bron niet bereikbaar: {0}", "Source unreachable: {0}", "Źródło niedostępne: {0}", "Sursa nu răspunde: {0}", "المصدر غير متاح: {0}");
        Add("AdminLogs.Message.SourceFailedHttp", "Bron niet bereikbaar: {0} ({1})", "Source unreachable: {0} ({1})", "Źródło niedostępne: {0} ({1})", "Sursa nu răspunde: {0} ({1})", "المصدر غير متاح: {0} ({1})");
        Add("AdminLogs.Message.SourceFailedDns", "Bron niet bereikbaar: {0} (DNS-fout)", "Source unreachable: {0} (DNS error)", "Źródło niedostępne: {0} (błąd DNS)", "Sursa nu răspunde: {0} (eroare DNS)", "المصدر غير متاح: {0} (خطأ DNS)");
        Add("AdminTodo.Misuse.Title", "Melding misbruik referent", "Referee misuse report", "Zgłoszenie nadużycia referencji", "Raport abuz referent", "بلاغ إساءة استخدام مرجع");
        Add("AdminTodo.Misuse.Action", "Bekijken", "View", "Zobacz", "Vezi", "عرض");
        Add("AdminMisuse.Title", "Meldingen misbruik referent", "Referee misuse reports", "Zgłoszenia nadużycia referencji", "Rapoarte abuz referent", "بلاغات إساءة استخدام مرجع");
        Add("AdminMisuse.Lead", "Een referent zegt dat het verzoek niet klopt. Je ziet de kandidaat gemaskeerd, zonder e-mail of telefoon van de referent.", "A referee says the request is wrong. You see the candidate masked, without the referee's e-mail or phone.", "Referent mówi, że prośba jest błędna. Widzisz kandydata zamaskowanego, bez e-maila i telefonu referenta.", "Un referent spune că cererea nu e corectă. Vezi candidatul mascat, fără e-mailul sau telefonul referentului.", "يقول المرجع إن الطلب غير صحيح. ترى المرشح مقنّعاً، دون بريد المرجع أو هاتفه.");
        Add("AdminMisuse.Empty", "Geen meldingen.", "No reports.", "Brak zgłoszeń.", "Niciun raport.", "لا بلاغات.");
        Add("AdminMisuse.Col.Date", "Datum", "Date", "Data", "Data", "التاريخ");
        Add("AdminMisuse.Col.Candidate", "Kandidaat", "Candidate", "Kandydat", "Candidat", "المرشح");
        Add("AdminMisuse.Col.Message", "Bericht", "Message", "Wiadomość", "Mesaj", "الرسالة");
        Add("AdminMisuse.Col.Status", "Status", "Status", "Status", "Stare", "الحالة");
        Add("AdminMisuse.Status.Open", "Open", "Open", "Otwarte", "Deschis", "مفتوح");
        Add("AdminMisuse.Status.Handled", "Afgehandeld", "Handled", "Załatwione", "Rezolvat", "تمت المعالجة");
        Add("AdminMisuse.MarkHandled", "Afgehandeld", "Mark handled", "Oznacz jako załatwione", "Marchează rezolvat", "تعليم كمعالج");
        Add("AdminDash.Comeback.Title", "Kom terug", "Come back", "Wróć", "Revino", "عد");
        Add("AdminDash.Comeback.Sent", "Verstuurd", "Sent", "Wysłane", "Trimise", "أُرسل");
        Add("AdminDash.Comeback.Back7", "Terug binnen 7 dagen", "Back within 7 days", "Powrót w 7 dni", "Înapoi în 7 zile", "عاد خلال 7 أيام");
        Add("AdminDash.Comeback.Back30", "Terug binnen 30 dagen", "Back within 30 days", "Powrót w 30 dni", "Înapoi în 30 de zile", "عاد خلال 30 يوماً");
        Add("AdminDash.Comeback.Unavailable", "Cijfers nu niet beschikbaar.", "Figures are not available right now.", "Liczby są teraz niedostępne.", "Cifrele nu sunt disponibile acum.", "الأرقام غير متاحة الآن.");
        Add("AdminVacancy.OpenInAdmin", "Geopend in beheer. De publieke vacaturepagina blijft dicht zolang werkgevers uit staan.", "Opened in admin. The public vacancy page stays closed while employers are off.", "Otwarte w panelu. Publiczna strona oferty zostaje zamknięta, gdy pracodawcy są wyłączeni.", "Deschis în administrare. Pagina publică a jobului rămâne închisă cât angajatorii sunt opriți.", "مفتوح في الإدارة. تبقى صفحة الوظيفة العامة مغلقة عندما يكون أصحاب العمل متوقفين.");
        Add("AdminAts.FetchNow", "Nu ophalen", "Fetch now", "Pobierz teraz", "Preia acum", "اجلب الآن");
        Add("AdminAts.CheckSources", "Bronnen controleren", "Check sources", "Sprawdź źródła", "Verifică sursele", "تحقق من المصادر");
        Add("AdminAts.CheckSourcesDone", "Bronnen gecontroleerd: {0} wijziging(en).", "Sources checked: {0} change(s).", "Źródła sprawdzone: {0} zmian(y).", "Surse verificate: {0} modificare(i).", "تم فحص المصادر: {0} تغيير(ات).");
        Add("AdminAts.Select", "Selecteer", "Select", "Zaznacz", "Selectează", "تحديد");
        Add("AdminAts.SelectPage", "Alles op deze pagina selecteren", "Select everything on this page", "Zaznacz wszystko na tej stronie", "Selectează tot de pe această pagină", "تحديد كل ما في هذه الصفحة");
        Add("AdminAts.BulkReject", "Geselecteerde afkeuren ({0})", "Reject selected ({0})", "Odrzuć zaznaczone ({0})", "Respinge selecția ({0})", "رفض المحدد ({0})");
        Add("AdminAts.BulkRejectTitle", "Vacatures afkeuren", "Reject vacancies", "Odrzuć oferty", "Respinge joburile", "رفض الوظائف");
        Add("AdminAts.BulkRejectConfirm", "{0} vacatures afkeuren?", "Reject {0} vacancies?", "Odrzucić {0} ofert?", "Respingi {0} joburi?", "رفض {0} وظائف؟");
        Add("AdminAts.BulkRejectNone", "Selecteer eerst rijen die wachten op controle.", "Select pending rows first.", "Najpierw zaznacz wiersze oczekujące.", "Selectează mai întâi rândurile în așteptare.", "حدد أولاً الصفوف بانتظار المراجعة.");
        Add("AdminAts.BulkRejectDone", "{0} rijen afgekeurd.", "{0} rows rejected.", "Odrzucono {0} wierszy.", "{0} rânduri respinse.", "تم رفض {0} صفوف.");
        Add("Admin.SupportAccess.Scope.Contact", "Contactgegevens", "Contact details", "Dane kontaktowe", "Date de contact", "بيانات الاتصال");
        Add("Admin.SupportAccess.Scope.Cv", "CV", "Curriculum vitae", "Życiorys", "CV-ul", "السيرة");
        Add("Admin.SupportAccess.Scope.Iban", "IBAN", "Bank account (IBAN)", "Numer IBAN", "Cont IBAN", "رقم الآيبان");
        Add("Admin.SupportAccess.Scope.Applications", "Sollicitaties", "Applications", "Aplikacje", "Candidaturi", "الطلبات");
        Add("Admin.SupportAccess.Scope.Feedback", "Feedback", "Comments", "Opinie", "Păreri", "الملاحظات");
        Add("AdminFinance.Col.Old", "Oud saldo", "Old balance", "Stare saldo", "Sold vechi", "الرصيد السابق");
        Add("AdminFinance.Col.New", "Nieuw saldo", "New balance", "Nowe saldo", "Sold nou", "الرصيد الجديد");
        Add("AdminFinance.Col.Note", "Notitie", "Note", "Notatka", "Notă", "ملاحظة");
        Add("AdminFinance.SkippedNoIban", "Overgeslagen: geen IBAN", "Skipped: no IBAN", "Pominięto: brak IBAN", "Omis: fără IBAN", "تم التخطي: لا يوجد IBAN");
        Add("AdminVacancy.Col.Shown", "Getoond", "Shown", "Wyświetlenia", "Afișări", "مرات العرض");
        Add("AdminVacancy.Col.Clicks", "Klikken", "Clicks", "Kliknięcia", "Clicuri", "النقرات");
        Add("AdminVacancy.Col.Closes", "Sluitdatum", "Closing date", "Data zakończenia", "Data închiderii", "تاريخ الإغلاق");
        Add("AdminUsers.ResetTestsReasonInvalid",
            "Geef een reden van 5 tot 500 tekens.",
            "Give a reason of 5 to 500 characters.",
            "Podaj powód od 5 do 500 znaków.",
            "Dă un motiv de 5 până la 500 de caractere.",
            "اكتب سبباً من 5 إلى 500 حرفاً.");
        Add("AdminUsers.ResetTestsNotTest",
            "Alleen een testaccount kan zo worden gereset.",
            "Only a test account can be reset this way.",
            "Tylko konto testowe można tak zresetować.",
            "Doar un cont de test poate fi resetat așa.",
            "يمكن إعادة الضبط بهذه الطريقة لحساب اختبار فقط.");
        Add("AdminVacancy.Col.Shared", "Gedeeld", "Shared", "Udostępnienia", "Distribuiri", "المشاركات");
        Add("AdminVacancy.Col.Applied", "Gesolliciteerd", "Applied", "Aplikacje", "Candidaturi", "الطلبات");
        Add("AdminVacancy.Col.Extended", "Verlengd", "Extended", "Przedłużenia", "Prelungiri", "التمديدات");
        Add("AdminVacancy.Col.Liked", "Bewaard", "Saved", "Zapisane", "Salvate", "المحفوظات");
        Add("AdminVacancy.Col.Source", "Bron", "Source", "Źródło", "Sursă", "المصدر");
        Add("AdminVacancy.Status.Active", "Actief", "Active", "Aktywne", "Activ", "نشط");
        Add("AdminVacancy.Status.Draft", "Concept", "Draft", "Szkic", "Ciornă", "مسودة");
        Add("AdminVacancy.Status.Archived", "Inactief", "Inactive", "Nieaktywna", "Inactivă", "غير نشط");
        Add("AdminVacancy.Confirm.Purge", "Vacature en {0} definitief verwijderen? Dit kun je niet ongedaan maken.", "Delete this vacancy and {0} for good? You cannot undo this.", "Usunąć ofertę i {0} na stałe? Tego nie cofniesz.", "Ștergi postul și {0} definitiv? Nu poți anula.", "حذف الوظيفة و{0} نهائياً؟ لا يمكن التراجع.");
        Add("AdminVacancy.DeleteOffline", "Haal de vacature eerst offline.", "Take the vacancy offline first.", "Najpierw wyłącz ofertę.", "Scoate mai întâi jobul offline.", "أوقف الوظيفة أولاً.");
        Add("AdminVacancy.Confirm.Offline", "Vacature offline halen? Kandidaten zien hem dan niet meer.", "Take this vacancy offline? Candidates will no longer see it.", "Zdjąć tę ofertę? Kandydaci jej wtedy nie zobaczą.", "Scoți anunțul de pe site? Candidații nu îl mai văd.", "إيقاف الوظيفة؟ لن يراها المرشحون بعد ذلك.");
        Add("AdminVacancy.Confirm.OfflineAction", "Offline halen", "Take offline", "Wyłącz publikację", "Oprește publicarea", "إيقاف النشر");
        Add("AdminVacancy.Status.Pending", "In afwachting", "Pending", "Oczekujące", "În așteptare", "قيد الانتظار");
        Add("AdminVacancy.Status.Inactive", "Inactief", "Inactive", "Nieaktywne", "Inactiv", "غير نشط");
        Add("AdminVacancy.Drilldown", "Uitsplitsing: {0}", "Breakdown: {0}", "Rozbicie: {0}", "Detaliere: {0}", "التفصيل: {0}");
        Add("AdminVacancy.DrilldownEmpty", "Geen items.", "No items.", "Brak pozycji.", "Niciun element.", "لا عناصر.");
        Add("AdminMfa.Role.Privileged", "Bevoorrecht", "Privileged", "Uprzywilejowany", "Privilegiat", "مميّز");
        Add("AdminTraining.RegionalPartner", "Regionale partner", "Regional partner", "Partner regionalny", "Partener regional", "شريك إقليمي");
        Add("AdminTraining.NationalAffiliate", "Landelijk aangesloten", "National affiliate", "Partner krajowy", "Afiliat național", "شريك وطني");
        Add("AdminTraining.CandidateHash", "Kandidaat-hash", "Candidate hash", "Hash kandydata", "Hash candidat", "تجزئة المرشح");
        Add("AdminTraining.Unit", "Eenheid", "Unit", "Jednostka", "Unitate", "الوحدة");
        Add("AdminTraining.Hours", "uren", "hours", "godziny", "ore", "ساعات");
        Add("AdminTraining.Days", "dagen", "days", "dni", "zile", "أيام");
        Add("AdminTraining.Weeks", "weken", "weeks", "tygodnie", "săptămâni", "أسابيع");
        Add("AdminTraining.Months", "maanden", "months", "miesiące", "luni", "أشهر");
        Add("AdminTraining.Years", "jaren", "years", "lata", "ani", "سنوات");
        Add("AdminTraining.Deeplink", "Deeplink", "Deep link", "Link bezpośredni", "Link direct", "رابط مباشر");
        Add("AdminTraining.Active", "Actief", "Active", "Aktywne", "Activ", "نشط");
        Add("AdminTraining.OnSite", "Op locatie", "On site", "Na miejscu", "La fața locului", "في الموقع");
    }
}
