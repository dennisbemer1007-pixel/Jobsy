namespace Jobsy.Web.Localization;

/// <summary>Career module: eight activities per Holland type, each rated on its own.</summary>
internal static class UiStringsModuleCareer
{
    internal static readonly (string Scale, string[][] Items)[] Bank =
    [
        ("Realistic",
        [
            ["Een apparaat of machine repareren", "Repairing a device or machine", "Naprawianie urządzenia lub maszyny", "Repararea unui aparat sau a unei mașini", "إصلاح جهاز أو آلة"],
            ["Iets bouwen of in elkaar zetten", "Building or assembling something", "Budowanie lub składanie czegoś", "Construirea sau asamblarea unui lucru", "بناء شيء أو تركيبه"],
            ["Buiten werken met planten, dieren of grond", "Working outdoors with plants, animals or soil", "Praca na dworze przy roślinach, zwierzętach lub ziemi", "Munca în aer liber cu plante, animale sau pământ", "العمل في الهواء الطلق مع النباتات أو الحيوانات أو التربة"],
            ["Met gereedschap werken", "Working with tools", "Praca z narzędziami", "Lucrul cu unelte", "العمل بالأدوات"],
            ["Een voertuig of vorkheftruck besturen", "Driving a vehicle or forklift", "Prowadzenie pojazdu lub wózka widłowego", "Conducerea unui vehicul sau a unui stivuitor", "قيادة مركبة أو رافعة شوكية"],
            ["Leidingen of kabels aanleggen", "Laying pipes or cables", "Układanie rur lub kabli", "Montarea de țevi sau cabluri", "تمديد الأنابيب أو الكابلات"],
            ["Goederen klaarzetten en laden", "Preparing and loading goods", "Przygotowywanie i ładowanie towarów", "Pregătirea și încărcarea mărfurilor", "تجهيز البضائع وتحميلها"],
            ["Een ruimte opknappen of schilderen", "Doing up or painting a room", "Odnawianie lub malowanie pomieszczenia", "Renovarea sau zugrăvirea unei încăperi", "تجديد غرفة أو طلاؤها"]
        ]),
        ("Investigative",
        [
            ["Uitzoeken waarom iets niet werkt", "Finding out why something does not work", "Sprawdzanie, dlaczego coś nie działa", "Aflarea motivului pentru care ceva nu funcționează", "معرفة سبب عدم عمل شيء ما"],
            ["Cijfers of gegevens vergelijken om een patroon te vinden", "Comparing figures or data to find a pattern", "Porównywanie liczb lub danych, by znaleźć prawidłowość", "Compararea cifrelor sau a datelor pentru a găsi un tipar", "مقارنة الأرقام أو البيانات لاكتشاف نمط"],
            ["Een proef of meting uitvoeren", "Carrying out an experiment or measurement", "Przeprowadzanie doświadczenia lub pomiaru", "Efectuarea unui experiment sau a unei măsurători", "إجراء تجربة أو قياس"],
            ["Me verdiepen in hoe het menselijk lichaam werkt", "Studying how the human body works", "Poznawanie działania ludzkiego ciała", "Studierea felului în care funcționează corpul uman", "التعمّق في كيفية عمل جسم الإنسان"],
            ["Een ingewikkelde puzzel of vraag oplossen", "Solving a complicated puzzle or question", "Rozwiązywanie skomplikowanej zagadki lub zadania", "Rezolvarea unui puzzle sau a unei întrebări complicate", "حلّ لغز أو سؤال معقّد"],
            ["Informatie opzoeken en controleren of die klopt", "Looking up information and checking whether it is correct", "Wyszukiwanie informacji i sprawdzanie, czy są prawdziwe", "Căutarea informațiilor și verificarea corectitudinii lor", "البحث عن المعلومات والتحقق من صحتها"],
            ["Een computerprogramma of formule bedenken", "Working out a computer program or formula", "Tworzenie programu komputerowego lub formuły", "Conceperea unui program de calculator sau a unei formule", "ابتكار برنامج حاسوبي أو معادلة"],
            ["Lezen over nieuwe ontdekkingen", "Reading about new discoveries", "Czytanie o nowych odkryciach", "Cititul despre descoperiri noi", "القراءة عن الاكتشافات الجديدة"]
        ]),
        ("Social",
        [
            ["Iemand iets leren of uitleggen", "Teaching or explaining something to someone", "Uczenie kogoś lub tłumaczenie mu czegoś", "Învățarea sau explicarea unui lucru cuiva", "تعليم شخص ما أو شرح شيء له"],
            ["Voor iemand zorgen die ziek is of hulp nodig heeft", "Caring for someone who is ill or needs help", "Opieka nad kimś, kto jest chory lub potrzebuje pomocy", "Îngrijirea unei persoane bolnave sau care are nevoie de ajutor", "رعاية شخص مريض أو بحاجة إلى مساعدة"],
            ["Luisteren naar iemand die ergens mee zit", "Listening to someone who is worried about something", "Słuchanie kogoś, kto ma zmartwienie", "Ascultarea unei persoane pe care o frământă ceva", "الاستماع إلى شخص يشغله أمر ما"],
            ["Kinderen of jongeren begeleiden", "Supporting children or young people", "Opieka nad dziećmi lub młodzieżą", "Îndrumarea copiilor sau a tinerilor", "مرافقة الأطفال أو الشباب وتوجيههم"],
            ["Mensen helpen om samen te werken", "Helping people to work together", "Pomaganie ludziom we współpracy", "Ajutarea oamenilor să colaboreze", "مساعدة الناس على العمل معًا"],
            ["Iemand op weg helpen in een nieuwe buurt of baan", "Helping someone get started in a new area or job", "Pomaganie komuś w nowej okolicy lub pracy", "Ajutarea cuiva să se descurce într-un cartier sau loc de muncă nou", "مساعدة شخص على الانطلاق في حيّ أو عمل جديد"],
            ["Een activiteit organiseren voor ouderen", "Organising an activity for older people", "Organizowanie zajęć dla osób starszych", "Organizarea unei activități pentru vârstnici", "تنظيم نشاط لكبار السن"],
            ["Bemiddelen als mensen ruzie hebben", "Mediating when people have an argument", "Pośredniczenie, gdy ludzie się kłócą", "Medierea atunci când oamenii se ceartă", "التوسّط بين الناس عند الخلاف"]
        ]),
        ("Enterprising",
        [
            ["Iemand overtuigen van een idee of product", "Convincing someone of an idea or product", "Przekonywanie kogoś do pomysłu lub produktu", "Convingerea cuiva de o idee sau de un produs", "إقناع شخص بفكرة أو منتج"],
            ["Leiding geven aan een groep", "Leading a group", "Kierowanie grupą", "Conducerea unui grup", "قيادة مجموعة"],
            ["Een eigen bedrijf beginnen", "Starting your own business", "Zakładanie własnej firmy", "Începerea unei afaceri proprii", "بدء مشروع خاص"],
            ["Onderhandelen over een prijs of afspraak", "Negotiating a price or agreement", "Negocjowanie ceny lub umowy", "Negocierea unui preț sau a unei înțelegeri", "التفاوض على سعر أو اتفاق"],
            ["Iets presenteren voor een groep", "Presenting something to a group", "Prezentowanie czegoś przed grupą", "Prezentarea unui subiect în fața unui grup", "تقديم عرض أمام مجموعة"],
            ["Een actie bedenken om meer te verkopen", "Thinking up a campaign to sell more", "Wymyślanie akcji, która zwiększy sprzedaż", "Conceperea unei acțiuni pentru a vinde mai mult", "ابتكار حملة لزيادة المبيعات"],
            ["Beslissen waar het geld of de tijd naartoe gaat", "Deciding where the money or time goes", "Decydowanie, na co idą pieniądze lub czas", "Hotărârea modului în care se folosesc banii sau timpul", "تقرير أين يُصرف المال أو الوقت"],
            ["Nieuwe klanten of partners zoeken", "Looking for new customers or partners", "Szukanie nowych klientów lub partnerów", "Căutarea de clienți sau parteneri noi", "البحث عن عملاء أو شركاء جدد"]
        ]),
        ("Conventional",
        [
            ["Gegevens netjes invoeren en controleren", "Entering and checking data accurately", "Staranne wprowadzanie i sprawdzanie danych", "Introducerea și verificarea atentă a datelor", "إدخال البيانات والتحقق منها بدقة"],
            ["Een planning of rooster maken", "Making a schedule or rota", "Układanie planu lub grafiku", "Întocmirea unei planificări sau a unui orar", "إعداد خطة أو جدول"],
            ["De administratie op orde brengen", "Getting the administration in order", "Porządkowanie dokumentacji", "Punerea în ordine a documentelor administrative", "ترتيب الأعمال الإدارية"],
            ["Rekeningen en betalingen bijhouden", "Keeping track of invoices and payments", "Pilnowanie rachunków i płatności", "Ținerea evidenței facturilor și a plăților", "متابعة الفواتير والمدفوعات"],
            ["Voorraad tellen en bijhouden", "Counting and tracking stock", "Liczenie i kontrolowanie zapasów", "Numărarea și evidența stocului", "جرد المخزون ومتابعته"],
            ["Documenten ordenen zodat je alles terugvindt", "Organising documents so everything can be found", "Porządkowanie dokumentów tak, by wszystko dało się znaleźć", "Ordonarea documentelor ca să găsești totul", "تنظيم المستندات بحيث يسهل العثور على كل شيء"],
            ["Controleren of iets volgens de regels is gedaan", "Checking whether something was done according to the rules", "Sprawdzanie, czy coś zrobiono zgodnie z zasadami", "Verificarea respectării regulilor", "التحقق من تنفيذ العمل وفق القواعد"],
            ["Een vaste stap-voor-stap werkwijze volgen", "Following a fixed step-by-step procedure", "Działanie według stałej instrukcji krok po kroku", "Urmarea unei proceduri fixe, pas cu pas", "اتباع طريقة عمل ثابتة خطوة بخطوة"]
        ]),
        ("Artistic",
        [
            ["Iets ontwerpen, tekenen of vormgeven", "Designing, drawing or styling something", "Projektowanie, rysowanie lub nadawanie czemuś formy", "Proiectarea, desenarea sau designul unui obiect", "تصميم شيء أو رسمه أو تشكيله"],
            ["Een verhaal, tekst of blog schrijven", "Writing a story, text or blog", "Pisanie opowiadania, tekstu lub bloga", "Scrierea unei povestiri, a unui text sau a unui blog", "كتابة قصة أو نص أو مدونة"],
            ["Muziek maken of optreden", "Making music or performing", "Tworzenie muzyki lub występowanie", "Să faci muzică sau să urci pe scenă", "عزف الموسيقى أو تقديم العروض"],
            ["Foto's of video's maken en bewerken", "Making and editing photos or videos", "Robienie i obróbka zdjęć lub filmów", "Realizarea și editarea de fotografii sau videoclipuri", "تصوير الصور أو مقاطع الفيديو وتحريرها"],
            ["Een ruimte of etalage inrichten", "Decorating a room or shop window", "Urządzanie wnętrza lub witryny", "Amenajarea unei încăperi sau a unei vitrine", "تنسيق غرفة أو واجهة متجر"],
            ["Een nieuw gerecht of recept bedenken", "Creating a new dish or recipe", "Wymyślanie nowego dania lub przepisu", "Inventarea unui fel de mâncare sau a unei rețete noi", "ابتكار طبق أو وصفة جديدة"],
            ["Meedoen aan toneel, dans of film", "Taking part in theatre, dance or film", "Udział w teatrze, tańcu lub filmie", "Participarea la teatru, dans sau film", "المشاركة في المسرح أو الرقص أو السينما"],
            ["Iets met de hand maken dat er bijzonder uitziet", "Making something by hand that looks special", "Ręczne robienie czegoś o wyjątkowym wyglądzie", "Realizarea manuală a unui obiect cu aspect deosebit", "صنع شيء يدويًا بمظهر مميّز"]
        ])
    ];
}
