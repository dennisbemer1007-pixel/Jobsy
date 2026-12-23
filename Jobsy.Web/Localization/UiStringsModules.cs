namespace Jobsy.Web.Localization;

/// <summary>
/// Copy for the separate adult test modules: item banks, scale names, answer scales, bands and result page.
/// Merged after the older test strings, because it corrects a few of them (competence is no longer explained
/// as Big Five, and culture no longer measures personality).
/// </summary>
internal static class UiStringsModules
{
    public static void MergeAll(
        Dictionary<string, string> nl,
        Dictionary<string, string> en,
        Dictionary<string, string> pl,
        Dictionary<string, string> ro,
        Dictionary<string, string> ar)
    {
        void Add(string key, string n, string e, string p, string r, string a)
        {
            nl[key] = n;
            en[key] = e;
            pl[key] = p;
            ro[key] = r;
            ar[key] = a;
        }

        void AddRow(string key, string[] row) => Add(key, row[0], row[1], row[2], row[3], row[4]);

        void AddBank(string prefix, (string Scale, string[][] Items)[] bank)
        {
            foreach (var (scale, items) in bank)
            {
                for (var i = 0; i < items.Length; i++)
                {
                    AddRow($"{prefix}.{scale}.{i + 1}", items[i]);
                }
            }
        }

        AddBank("Module.Personality", UiStringsModulePersonality.Bank);
        AddBank("Module.Competence", UiStringsModuleCompetence.Bank);
        AddBank("Module.Career", UiStringsModuleCareer.Bank);
        AddBank("Module.Culture", UiStringsModuleCulture.Bank);
        AddBank("Module.Values", UiStringsModuleValues.Bank);
        foreach (var (scale, options) in UiStringsModuleCompetence.Situations)
        {
            for (var i = 0; i < options.Length; i++)
            {
                AddRow($"Module.Competence.{scale}.3.{(char)('A' + i)}", options[i]);
            }
        }

        AddScales(Add);
        AddAnswerScales(Add);
        AddResults(Add);
        AddTestCopy(Add);
    }

    private static void AddScales(Action<string, string, string, string, string, string> add)
    {
        void Scale(string code, string[] name, string[] meaning)
        {
            add($"Module.Scale.{code}", name[0], name[1], name[2], name[3], name[4]);
            add($"Module.Meaning.{code}", meaning[0], meaning[1], meaning[2], meaning[3], meaning[4]);
        }

        void Poles(string code, string[] low, string[] high)
        {
            add($"Module.Pole.{code}.Low", low[0], low[1], low[2], low[3], low[4]);
            add($"Module.Pole.{code}.High", high[0], high[1], high[2], high[3], high[4]);
        }

        Scale("Openness",
            ["Openheid", "Openness", "Otwartość", "Deschidere", "الانفتاح"],
            ["Hoe nieuwsgierig je bent en hoe graag je iets nieuws probeert.", "How curious you are and how much you like trying new things.", "Jak bardzo jesteś ciekawy(-a) świata i lubisz próbować nowych rzeczy.", "Cât de curios(oasă) ești și cât îți place să încerci lucruri noi.", "مدى فضولك ورغبتك في تجربة أشياء جديدة."]);
        Scale("Conscientiousness",
            ["Zorgvuldigheid", "Conscientiousness", "Sumienność", "Conștiinciozitate", "الضمير المهني"],
            ["Hoe gestructureerd en volhardend je van nature bent.", "How organised and persistent you naturally are.", "Jak uporządkowany(-a) i wytrwały(-a) jesteś z natury.", "Cât de organizat(ă) și perseverent(ă) ești din fire.", "مدى تنظيمك ومثابرتك بطبيعتك."]);
        Scale("Extraversion",
            ["Extraversie", "Extraversion", "Ekstrawersja", "Extraversiune", "الانبساط"],
            ["Hoeveel energie je krijgt van contact met anderen.", "How much energy you get from being with others.", "Ile energii daje ci kontakt z innymi.", "Câtă energie îți dă contactul cu ceilalți.", "مقدار الطاقة التي تستمدها من التواصل مع الآخرين."]);
        Scale("Agreeableness",
            ["Vriendelijkheid", "Agreeableness", "Ugodowość", "Agreabilitate", "الوداعة"],
            ["Hoe sterk je meeleeft en rekening houdt met anderen.", "How strongly you empathise and take others into account.", "Jak mocno współczujesz i liczysz się z innymi.", "Cât de mult empatizezi și ții cont de ceilalți.", "مدى تعاطفك ومراعاتك للآخرين."]);
        Scale("EmotionalStability",
            ["Emotionele stabiliteit", "Emotional stability", "Stabilność emocjonalna", "Stabilitate emoțională", "الاستقرار العاطفي"],
            ["Hoe rustig je blijft bij spanning en tegenslag.", "How calm you stay under tension and setbacks.", "Jak spokojny(-a) pozostajesz w napięciu i przy niepowodzeniach.", "Cât de calm(ă) rămâi în situații tensionate și la eșecuri.", "مدى هدوئك عند التوتر والنكسات."]);

        Scale("Samenwerken",
            ["Samenwerken", "Collaborating", "Współpraca", "Colaborare", "التعاون"],
            ["Je stemt af, deelt informatie en helpt anderen verder.", "You coordinate, share information and help others along.", "Uzgadniasz, dzielisz się informacjami i pomagasz innym.", "Te coordonezi, împărtășești informații și îi ajuți pe ceilalți.", "تنسّق مع الآخرين وتشارك المعلومات وتساعدهم."]);
        Scale("PlannenOrganiseren",
            ["Plannen & organiseren", "Planning & organising", "Planowanie i organizacja", "Planificare și organizare", "التخطيط والتنظيم"],
            ["Je brengt orde aan in taken, tijd en spullen.", "You bring order to tasks, time and materials.", "Porządkujesz zadania, czas i materiały.", "Pui ordine în sarcini, timp și materiale.", "ترتّب المهام والوقت والأغراض."]);
        Scale("Communiceren",
            ["Communiceren", "Communicating", "Komunikacja", "Comunicare", "التواصل"],
            ["Je legt duidelijk uit, luistert en vraagt door.", "You explain clearly, listen and ask further questions.", "Jasno tłumaczysz, słuchasz i dopytujesz.", "Explici clar, asculți și pui întrebări.", "تشرح بوضوح وتستمع وتستوضح."]);
        Scale("Resultaatgerichtheid",
            ["Resultaatgerichtheid", "Focus on results", "Nastawienie na wynik", "Orientare spre rezultat", "التركيز على النتائج"],
            ["Je maakt af wat is afgesproken en controleert je werk.", "You finish what was agreed and check your work.", "Kończysz to, co ustalono, i sprawdzasz swoją pracę.", "Termini ce s-a stabilit și îți verifici munca.", "تُنهي ما تم الاتفاق عليه وتراجع عملك."]);
        Scale("ProbleemoplossendVermogen",
            ["Probleemoplossend vermogen", "Problem solving", "Rozwiązywanie problemów", "Rezolvarea problemelor", "حلّ المشكلات"],
            ["Je zoekt de oorzaak en vergelijkt oplossingen.", "You look for the cause and compare solutions.", "Szukasz przyczyny i porównujesz rozwiązania.", "Cauți cauza și compari soluții.", "تبحث عن السبب وتقارن بين الحلول."]);
        Scale("Aanpassingsvermogen",
            ["Aanpassingsvermogen", "Adaptability", "Zdolność adaptacji", "Adaptabilitate", "القدرة على التكيّف"],
            ["Je past je aanpak aan bij drukte of verandering.", "You adjust your approach under pressure or change.", "Dostosowujesz się do presji lub zmian.", "Îți adaptezi abordarea la presiune sau schimbare.", "تعدّل طريقتك عند الضغط أو التغيير."]);
        Scale("Klantgerichtheid",
            ["Klant- & mensgerichtheid", "Customer & people focus", "Nastawienie na klienta i ludzi", "Orientare spre client și oameni", "الاهتمام بالعملاء والناس"],
            ["Je vraagt wat iemand nodig heeft en komt afspraken na.", "You ask what someone needs and keep your promises.", "Pytasz, czego ktoś potrzebuje, i dotrzymujesz obietnic.", "Întrebi de ce are nevoie cineva și îți ții promisiunile.", "تسأل عن احتياجات الآخرين وتفي بوعودك."]);
        Scale("Initiatief",
            ["Initiatief", "Initiative", "Inicjatywa", "Inițiativă", "المبادرة"],
            ["Je begint uit jezelf en doet voorstellen.", "You start things yourself and make suggestions.", "Działasz z własnej woli i składasz propozycje.", "Începi din proprie inițiativă și faci propuneri.", "تبدأ من تلقاء نفسك وتقدّم الاقتراحات."]);

        void Meaning(string code, string n, string e, string p, string r, string a) => add($"Module.Meaning.{code}", n, e, p, r, a);
        Meaning("Realistic", "Werken met je handen, techniek, gereedschap en buiten.", "Working with your hands, technology, tools and outdoors.", "Praca rękami, technika, narzędzia i praca na zewnątrz.", "Lucru cu mâinile, tehnică, unelte și în aer liber.", "العمل باليدين والتقنية والأدوات وفي الهواء الطلق.");
        Meaning("Investigative", "Uitzoeken, onderzoeken en begrijpen hoe iets werkt.", "Finding out, researching and understanding how things work.", "Dociekanie, badanie i rozumienie, jak coś działa.", "Să cercetezi și să înțelegi cum funcționează lucrurile.", "البحث والاستقصاء وفهم كيفية عمل الأشياء.");
        Meaning("Artistic", "Maken, ontwerpen en iets eigens bedenken.", "Making, designing and coming up with your own ideas.", "Tworzenie, projektowanie i wymyślanie czegoś własnego.", "Să creezi, să proiectezi și să vii cu idei proprii.", "الإبداع والتصميم وابتكار شيء خاص بك.");
        Meaning("Social", "Mensen helpen, begeleiden en iets leren.", "Helping, supporting and teaching people.", "Pomaganie ludziom, wspieranie i uczenie.", "Să ajuți, să îndrumi și să înveți oamenii.", "مساعدة الناس ومرافقتهم وتعليمهم.");
        Meaning("Enterprising", "Ondernemen, overtuigen en anderen aansturen.", "Taking initiative, persuading and leading others.", "Przedsiębiorczość, przekonywanie i kierowanie innymi.", "Să inițiezi, să convingi și să conduci.", "المبادرة والإقناع وقيادة الآخرين.");
        Meaning("Conventional", "Ordenen, plannen en nauwkeurig werken met gegevens.", "Organising, planning and working accurately with data.", "Porządkowanie, planowanie i dokładna praca z danymi.", "Să organizezi, să planifici și să lucrezi exact cu date.", "الترتيب والتخطيط والعمل بدقة مع البيانات.");

        Scale("StructureAutonomy",
            ["Structuur of autonomie", "Structure or autonomy", "Struktura czy autonomia", "Structură sau autonomie", "النظام أم الاستقلالية"],
            ["Hoeveel er vastligt en hoeveel je zelf bepaalt.", "How much is fixed and how much you decide yourself.", "Ile jest z góry ustalone, a o ilu sprawach decydujesz sam(a).", "Cât este stabilit dinainte și cât decizi tu.", "ما هو محدّد مسبقًا وما تقرّره بنفسك."]);
        Poles("StructureAutonomy",
            ["Structuur", "Structure", "Struktura", "Structură", "النظام"],
            ["Autonomie", "Autonomy", "Autonomia", "Autonomia", "الاستقلالية"]);
        Scale("IndividualTeam",
            ["Zelfstandig of in een team", "On your own or in a team", "Samodzielnie czy w zespole", "Individual sau în echipă", "بمفردك أم ضمن فريق"],
            ["Of je liever alleen werkt of samen.", "Whether you prefer to work alone or together.", "Czy wolisz pracować sam(a), czy razem.", "Dacă preferi să lucrezi singur(ă) sau împreună.", "هل تفضّل العمل وحدك أم مع الآخرين."]);
        Poles("IndividualTeam",
            ["Individueel", "Individual", "Indywidualnie", "Individual", "فردي"],
            ["In een team", "In a team", "W zespole", "În echipă", "ضمن فريق"]);
        Scale("StabilityInnovation",
            ["Stabiliteit of innovatie", "Stability or innovation", "Stabilność czy innowacje", "Stabilitate sau inovație", "الثبات أم الابتكار"],
            ["Of je een vertrouwde aanpak zoekt of vernieuwing.", "Whether you look for familiar methods or renewal.", "Czy szukasz sprawdzonych metod, czy nowości.", "Dacă îți dorești metode cunoscute sau noutate.", "هل تبحث عن أسلوب مألوف أم عن التجديد."]);
        Poles("StabilityInnovation",
            ["Stabiliteit", "Stability", "Stabilność", "Stabilitate", "الثبات"],
            ["Innovatie", "Innovation", "Innowacje", "Inovație", "الابتكار"]);
        Scale("ResultRelation",
            ["Resultaat of relatie", "Results or relationships", "Wyniki czy relacje", "Rezultate sau relații", "النتائج أم العلاقات"],
            ["Of doelen vooropstaan of de band met elkaar.", "Whether targets come first or the bond with each other.", "Czy najważniejsze są cele, czy relacje.", "Dacă pe primul loc sunt obiectivele sau relațiile.", "هل تأتي الأهداف أولًا أم العلاقة بين الناس."]);
        Poles("ResultRelation",
            ["Resultaat", "Results", "Wyniki", "Rezultate", "النتائج"],
            ["Relatie", "Relationships", "Relacje", "Relații", "العلاقات"]);
        Scale("CalmPace",
            ["Rust of tempo", "Calm or pace", "Spokój czy tempo", "Liniște sau ritm", "الهدوء أم السرعة"],
            ["Hoeveel drukte en afwisseling je prettig vindt.", "How much bustle and variety you enjoy.", "Ile ruchu i zmian lubisz.", "Câtă agitație și varietate îți place.", "مقدار الحركة والتنوّع الذي يناسبك."]);
        Poles("CalmPace",
            ["Rust", "Calm", "Spokój", "Liniște", "الهدوء"],
            ["Hoog tempo", "Fast pace", "Szybkie tempo", "Ritm alert", "وتيرة سريعة"]);
        Scale("HierarchyEquality",
            ["Hiërarchie of gelijkwaardigheid", "Hierarchy or equality", "Hierarchia czy równość", "Ierarhie sau egalitate", "التسلسل الهرمي أم المساواة"],
            ["Of de leiding beslist of iedereen meepraat.", "Whether management decides or everyone has a say.", "Czy decyduje kierownictwo, czy wszyscy mają głos.", "Dacă decide conducerea sau au toți un cuvânt de spus.", "هل تقرّر الإدارة أم يشارك الجميع في الرأي."]);
        Poles("HierarchyEquality",
            ["Hiërarchie", "Hierarchy", "Hierarchia", "Ierarhie", "التسلسل الهرمي"],
            ["Gelijkwaardigheid", "Equality", "Równość", "Egalitate", "المساواة"]);

        Scale("SelfDirection",
            ["Zelfbepaling", "Self-direction", "Samodzielność", "Autodeterminare", "التوجيه الذاتي"],
            ["Zelf kiezen, denken en doen.", "Choosing, thinking and acting for yourself.", "Samodzielne wybory, myślenie i działanie.", "Să alegi, să gândești și să acționezi singur(ă).", "أن تختار وتفكّر وتتصرّف بنفسك."]);
        Scale("Stimulation",
            ["Afwisseling & uitdaging", "Variety & challenge", "Różnorodność i wyzwania", "Varietate și provocare", "التنوّع والتحدي"],
            ["Nieuwe ervaringen en spanning.", "New experiences and excitement.", "Nowe doświadczenia i emocje.", "Experiențe noi și emoții.", "تجارب جديدة وإثارة."]);
        Scale("Hedonism",
            ["Plezier", "Enjoyment", "Przyjemność", "Plăcere", "المتعة"],
            ["Genieten en tijd voor leuke dingen.", "Enjoying life and having time for fun.", "Radość życia i czas na przyjemności.", "Bucuria de a trăi și timp pentru lucruri plăcute.", "الاستمتاع ووقت للأشياء الممتعة."]);
        Scale("SchwartzAchievement",
            ["Presteren", "Achievement", "Osiągnięcia", "Realizare", "الإنجاز"],
            ["Ergens goed in zijn en dat laten zien.", "Being good at something and showing it.", "Bycie w czymś dobrym i pokazywanie tego.", "Să fii bun(ă) la ceva și să o arăți.", "أن تكون ماهرًا في شيء وتُظهر ذلك."]);
        Scale("Power",
            ["Invloed", "Influence", "Wpływ", "Influență", "النفوذ"],
            ["Leiding, zeggenschap en middelen.", "Leadership, say and resources.", "Kierowanie, decydowanie i zasoby.", "Conducere, putere de decizie și resurse.", "القيادة وسلطة القرار والموارد."]);
        Scale("Security",
            ["Zekerheid", "Security", "Bezpieczeństwo", "Siguranță", "الأمان"],
            ["Veiligheid en weten waar je aan toe bent.", "Safety and knowing where you stand.", "Bezpieczeństwo i jasność sytuacji.", "Siguranță și claritate.", "الأمان ومعرفة ما ينتظرك."]);
        Scale("Conformity",
            ["Rekening houden met regels", "Respecting rules", "Przestrzeganie zasad", "Respectarea regulilor", "احترام القواعد"],
            ["Beleefdheid en je houden aan afspraken.", "Politeness and sticking to agreements.", "Uprzejmość i dotrzymywanie ustaleń.", "Politețe și respectarea înțelegerilor.", "التهذيب والالتزام بالاتفاقات."]);
        Scale("Tradition",
            ["Traditie", "Tradition", "Tradycja", "Tradiție", "التقاليد"],
            ["Gewoontes, geloof en bescheidenheid.", "Customs, faith and modesty.", "Zwyczaje, wiara i skromność.", "Obiceiuri, credință și modestie.", "العادات والإيمان والتواضع."]);
        Scale("Benevolence",
            ["Zorg voor naasten", "Caring for those close to you", "Troska o bliskich", "Grija pentru cei apropiați", "رعاية المقرّبين"],
            ["Er zijn voor de mensen om je heen.", "Being there for the people around you.", "Bycie przy ludziach wokół ciebie.", "Să fii alături de cei din jur.", "أن تكون موجودًا من أجل من حولك."]);
        Scale("Universalism",
            ["Zorg voor de wereld", "Caring for the world", "Troska o świat", "Grija pentru lume", "الاهتمام بالعالم"],
            ["Eerlijkheid, natuur en begrip voor iedereen.", "Fairness, nature and understanding for everyone.", "Sprawiedliwość, przyroda i zrozumienie dla każdego.", "Corectitudine, natură și înțelegere pentru toți.", "الإنصاف والطبيعة وتفهّم الجميع."]);
    }

    private static void AddAnswerScales(Action<string, string, string, string, string, string> add)
    {
        void Format(string format, string[] question, string[] low, string[] high)
        {
            add($"Module.Format.{format}.Question", question[0], question[1], question[2], question[3], question[4]);
            add($"Module.Format.{format}.Low", low[0], low[1], low[2], low[3], low[4]);
            add($"Module.Format.{format}.High", high[0], high[1], high[2], high[3], high[4]);
        }

        Format("Agreement",
            ["Hoe goed past dit bij jou?", "How well does this fit you?", "Jak dobrze to do ciebie pasuje?", "Cât de bine ți se potrivește?", "ما مدى انطباق هذا عليك؟"],
            ["Past niet", "Does not fit", "Nie pasuje", "Nu se potrivește", "لا ينطبق"],
            ["Past heel goed", "Fits very well", "Pasuje bardzo dobrze", "Se potrivește foarte bine", "ينطبق جدًا"]);
        Format("Frequency",
            ["Hoe vaak doe je dit?", "How often do you do this?", "Jak często to robisz?", "Cât de des faci asta?", "كم مرة تفعل هذا؟"],
            ["Bijna nooit", "Almost never", "Prawie nigdy", "Aproape niciodată", "نادرًا جدًا"],
            ["Bijna altijd", "Almost always", "Prawie zawsze", "Aproape întotdeauna", "دائمًا تقريبًا"]);
        Format("Situation",
            ["Kies wat het meest lijkt op wat jij zou doen.", "Choose what is closest to what you would do.", "Wybierz to, co najbardziej przypomina twoje zachowanie.", "Alege ce seamănă cel mai mult cu ce ai face tu.", "اختر ما هو أقرب إلى ما كنت ستفعله."],
            ["Kies één reactie", "Choose one response", "Wybierz jedną reakcję", "Alege o singură reacție", "اختر استجابة واحدة"],
            ["Er is geen foute keuze", "There is no wrong choice", "Nie ma złego wyboru", "Nu există o alegere greșită", "لا يوجد اختيار خاطئ"]);
        Format("Interest",
            ["Hoe interessant lijkt dit je?", "How interesting does this seem to you?", "Jak bardzo cię to interesuje?", "Cât de interesant ți se pare?", "ما مدى اهتمامك بهذا؟"],
            ["Helemaal niet interessant", "Not interesting at all", "Wcale mnie nie interesuje", "Deloc interesant", "غير مثير للاهتمام إطلاقًا"],
            ["Zeer interessant", "Very interesting", "Bardzo interesujące", "Foarte interesant", "مثير جدًا للاهتمام"]);
        Format("Preference",
            ["Hoe graag wil jij dit in je werk?", "How much would you like this in your work?", "Jak bardzo chcesz tego w pracy?", "Cât de mult ți-ai dori asta la muncă?", "كم ترغب في هذا في عملك؟"],
            ["Helemaal niet", "Not at all", "Wcale", "Deloc", "لا أرغب إطلاقًا"],
            ["Heel graag", "Very much", "Bardzo", "Foarte mult", "أرغب كثيرًا"]);
        Format("Likeness",
            ["Hoeveel lijkt dit op jou?", "How much is this like you?", "Jak bardzo jest to podobne do ciebie?", "Cât de mult seamănă cu tine?", "إلى أي مدى يشبهك هذا؟"],
            ["Lijkt helemaal niet op mij", "Not like me at all", "Zupełnie do mnie niepodobne", "Nu seamănă deloc cu mine", "لا يشبهني إطلاقًا"],
            ["Lijkt heel veel op mij", "Very much like me", "Bardzo do mnie podobne", "Seamănă foarte mult cu mine", "يشبهني كثيرًا"]);

        add("Module.Answer.Aria", "{0} van {1}", "{0} of {1}", "{0} z {1}", "{0} din {1}", "{0} من {1}");
        add("Module.Answer.AriaEdge", "{0} van {1}, {2}", "{0} of {1}, {2}", "{0} z {1}, {2}", "{0} din {1}, {2}", "{0} من {1}، {2}");
        add("TestErr.invalid_answer", "Kies een van de antwoorden op het scherm.", "Choose one of the answers on the screen.", "Wybierz jedną z odpowiedzi na ekranie.", "Alege unul dintre răspunsurile de pe ecran.", "اختر إحدى الإجابات المعروضة على الشاشة.");
    }

    private static void AddResults(Action<string, string, string, string, string, string> add)
    {
        add("Module.Band.Low", "Laag", "Low", "Nisko", "Scăzut", "منخفض");
        add("Module.Band.Middle", "Gemiddeld", "Medium", "Średnio", "Mediu", "متوسط");
        add("Module.Band.Pronounced", "Uitgesproken", "Pronounced", "Wyraźnie", "Pronunțat", "بارز");
        add("Module.Band.Values.Low", "Minder belangrijk voor jou", "Less important to you", "Mniej ważne dla ciebie", "Mai puțin important pentru tine", "أقل أهمية بالنسبة لك");
        add("Module.Band.Values.Middle", "Rond jouw gemiddelde", "Around your own average", "Blisko twojej średniej", "În jurul mediei tale", "حول متوسطك الشخصي");
        add("Module.Band.Values.Pronounced", "Extra belangrijk voor jou", "Extra important to you", "Szczególnie ważne dla ciebie", "Deosebit de important pentru tine", "مهم جدًا بالنسبة لك");
        add("Module.Band.Culture.None", "Geen duidelijke voorkeur", "No clear preference", "Brak wyraźnej preferencji", "Nicio preferință clară", "لا تفضيل واضح");
        add("Module.Band.Culture.Leaning", "Lichte voorkeur: {0}", "Slight preference: {0}", "Lekka preferencja: {0}", "Ușoară preferință: {0}", "تفضيل بسيط: {0}");
        add("Module.Band.Culture.Strong", "Uitgesproken voorkeur: {0}", "Pronounced preference: {0}", "Wyraźna preferencja: {0}", "Preferință pronunțată: {0}", "تفضيل بارز: {0}");

        add("Module.Result.Title", "Jouw profiel", "Your profile", "Twój profil", "Profilul tău", "ملفك الشخصي");
        add("Module.Result.Top", "Jouw top 3", "Your top 3", "Twoje top 3", "Topul tău 3", "أهم ثلاثة لديك");
        add("Module.Result.TopFlat", "Je antwoorden liggen dicht bij elkaar. Daarom maken we geen top 3: de verschillen zijn te klein om iets over te zeggen.", "Your answers are close together. That is why we do not make a top 3: the differences are too small to say anything about.", "Twoje odpowiedzi są do siebie zbliżone. Dlatego nie tworzymy top 3: różnice są zbyt małe, by coś z nich wnioskować.", "Răspunsurile tale sunt apropiate. De aceea nu facem un top 3: diferențele sunt prea mici pentru a spune ceva.", "إجاباتك متقاربة، لذلك لا نضع قائمة بأهم ثلاثة: الفروق أصغر من أن تدل على شيء.");
        add("Module.Result.TopClose", "Nummer 3 en 4 liggen dicht bij elkaar. Zie de volgorde dus niet te strak.", "Numbers 3 and 4 are close together, so do not read too much into the order.", "Miejsca 3 i 4 są bardzo blisko siebie, więc nie traktuj kolejności zbyt dosłownie.", "Locurile 3 și 4 sunt foarte apropiate, așa că nu lua ordinea prea strict.", "المرتبتان الثالثة والرابعة متقاربتان، فلا تأخذ الترتيب بشكل صارم.");
        add("Module.Result.Code", "Jouw drielettercode: {0}", "Your three-letter code: {0}", "Twój trzyliterowy kod: {0}", "Codul tău din trei litere: {0}", "رمزك المكوّن من ثلاثة أحرف: {0}");
        add("Module.Result.HowTitle", "Zo lees je dit profiel", "How to read this profile", "Jak czytać ten profil", "Cum citești acest profil", "كيف تقرأ هذا الملف");
        add("Module.Result.How", "Laag, gemiddeld en uitgesproken laten zien waar jouw antwoorden op de antwoordschaal liggen. We vergelijken je niet met anderen: Lobsy heeft nog geen eigen Nederlandse vergelijkingsgroep en gebruikt geen buitenlandse normtabellen. Deze vragenlijst is geen COTAN-gevalideerde selectietest.", "Low, medium and pronounced show where your answers fall on the answer scale. We do not compare you with others: Lobsy has no Dutch norm group of its own yet and does not use foreign norm tables. This questionnaire is not a COTAN-validated selection test.", "Nisko, średnio i wyraźnie pokazują, gdzie na skali leżą twoje odpowiedzi. Nie porównujemy cię z innymi: Lobsy nie ma jeszcze własnej holenderskiej grupy normatywnej i nie korzysta z zagranicznych tabel norm. Ten kwestionariusz nie jest testem selekcyjnym zatwierdzonym przez COTAN.", "Scăzut, mediu și pronunțat arată unde se află răspunsurile tale pe scală. Nu te comparăm cu alții: Lobsy nu are încă un grup normativ olandez propriu și nu folosește tabele normative străine. Acest chestionar nu este un test de selecție validat de COTAN.", "تُظهر الدرجات منخفض ومتوسط وبارز موقع إجاباتك على مقياس الإجابة. نحن لا نقارنك بالآخرين: ليس لدى Lobsy بعد مجموعة معيارية هولندية خاصة بها ولا تستخدم جداول معيارية أجنبية. هذا الاستبيان ليس اختبار اختيار معتمدًا من COTAN.");
        add("Module.Result.HowValues", "Bij waarden kijken we naar jouw eigen antwoorden als geheel. Een waarde is extra belangrijk als je die hoger geeft dan je eigen gemiddelde.", "For values we look at your own answers as a whole. A value is extra important when you rate it higher than your own average.", "W przypadku wartości patrzymy na całość twoich odpowiedzi. Wartość jest szczególnie ważna, gdy oceniasz ją wyżej niż twoja własna średnia.", "La valori ne uităm la răspunsurile tale în ansamblu. O valoare este deosebit de importantă dacă o notezi peste propria medie.", "بالنسبة للقيم ننظر إلى إجاباتك ككل. تكون القيمة مهمة جدًا إذا قيّمتها أعلى من متوسطك الشخصي.");
        add("Module.Result.HowCulture", "Elke lijn heeft twee kanten. Geen van beide is beter; het gaat om waar jij je prettig voelt.", "Each line has two sides. Neither is better; it is about where you feel comfortable.", "Każda linia ma dwie strony. Żadna nie jest lepsza; chodzi o to, gdzie dobrze się czujesz.", "Fiecare linie are două capete. Niciunul nu este mai bun; contează unde te simți bine.", "لكل خط طرفان، ولا أحدهما أفضل من الآخر؛ المهم أين تشعر بالراحة.");
        add("Module.Result.MethodLink", "Lees hoe Lobsy werkt", "Read how Lobsy works", "Przeczytaj, jak działa Lobsy", "Citește cum funcționează Lobsy", "اقرأ كيف يعمل Lobsy");
        add("Module.Result.QuickNote", "Dit is een eerste beeld uit {0} vragen. Met {1} extra vragen wordt het steviger.", "This is a first picture from {0} questions. {1} extra questions make it more solid.", "To pierwszy obraz na podstawie {0} pytań. {1} dodatkowych pytań uczyni go pewniejszym.", "Aceasta este o primă imagine din {0} întrebări. Încă {1} întrebări o fac mai solidă.", "هذه صورة أولى من {0} سؤالًا. ستصبح أكثر دقة مع {1} سؤالًا إضافيًا.");
        add("Module.Result.StandardNote", "Dit profiel komt uit alle {0} vragen van deze test.", "This profile comes from all {0} questions of this test.", "Ten profil powstał na podstawie wszystkich {0} pytań testu.", "Acest profil provine din toate cele {0} întrebări ale testului.", "هذا الملف مبني على جميع أسئلة الاختبار وعددها {0}.");
        add("Module.Result.Extend", "Beantwoord de extra vragen", "Answer the extra questions", "Odpowiedz na dodatkowe pytania", "Răspunde la întrebările suplimentare", "أجب عن الأسئلة الإضافية");
        add("Module.Result.ExtendContinue", "Ga verder met de extra vragen", "Continue with the extra questions", "Kontynuuj dodatkowe pytania", "Continuă cu întrebările suplimentare", "تابع الأسئلة الإضافية");
        add("Module.Result.EarlierScan", "Dit beeld komt uit je eerdere test. Die vragen gingen over je persoonlijkheid, daarom staat het nu hier.", "This picture comes from your earlier test. Those questions were about your personality, which is why it is shown here now.", "Ten obraz pochodzi z twojego wcześniejszego testu. Tamte pytania dotyczyły osobowości, dlatego jest teraz tutaj.", "Această imagine provine din testul tău anterior. Întrebările acelea erau despre personalitate, de aceea apare acum aici.", "هذه الصورة من اختبارك السابق. كانت تلك الأسئلة عن شخصيتك، ولذلك تظهر الآن هنا.");
        add("Module.Result.OldVersion", "Je deed een eerdere versie van deze test. Je resultaat blijft bewaard en geldig. Er is nu een nieuwe versie, die deze kant van jou apart meet.", "You took an earlier version of this test. Your result stays saved and valid. There is now a new version that measures this side of you separately.", "Zrobiłeś(-aś) wcześniejszą wersję tego testu. Twój wynik pozostaje zapisany i ważny. Jest teraz nowa wersja, która mierzy tę stronę osobno.", "Ai făcut o versiune anterioară a acestui test. Rezultatul tău rămâne salvat și valabil. Acum există o versiune nouă, care măsoară separat această latură.", "لقد أجريت نسخة سابقة من هذا الاختبار. تبقى نتيجتك محفوظة وصالحة. توجد الآن نسخة جديدة تقيس هذا الجانب منك على حدة.");
        add("Module.Result.TakeNew", "Doe de nieuwe versie", "Take the new version", "Zrób nową wersję", "Fă versiunea nouă", "أجرِ النسخة الجديدة");
        add("Module.Result.Continue", "Ga verder", "Continue", "Kontynuuj", "Continuă", "متابعة");
        add("Module.Result.Renewing", "Je bent bezig met de nieuwe versie. Tot je klaar bent, blijft je eerdere resultaat staan.", "You are working on the new version. Your earlier result stays until you finish.", "Robisz nową wersję. Do jej ukończenia zostaje twój wcześniejszy wynik.", "Lucrezi la versiunea nouă. Rezultatul anterior rămâne până termini.", "أنت تعمل على النسخة الجديدة. تبقى نتيجتك السابقة حتى تنتهي.");
        add("Module.Result.PersonalityElsewhere", "Je persoonlijkheid meten we apart. Dat resultaat vind je bij de test Persoonlijkheid.", "We measure your personality separately. You will find that result under the Personality test.", "Osobowość mierzymy osobno. Ten wynik znajdziesz przy teście Osobowość.", "Personalitatea o măsurăm separat. Găsești rezultatul la testul Personalitate.", "نقيس شخصيتك على حدة. ستجد تلك النتيجة في اختبار الشخصية.");
        add("Module.Result.ToPersonality", "Naar Persoonlijkheid", "Go to Personality", "Przejdź do Osobowości", "Către Personalitate", "إلى الشخصية");
    }

    private static void AddTestCopy(Action<string, string, string, string, string, string> add)
    {
        add("Passport.Tests.Q.Personality", "Hoe ben jij van nature?", "What are you like by nature?", "Jaki(-a) jesteś z natury?", "Cum ești din fire?", "كيف أنت بطبيعتك؟");
        add("Discovery.Shed.DeepestSubModule", "{0} vragen · + 5 min", "{0} questions · + 5 min", "{0} pytań · + 5 min", "{0} întrebări · + 5 min", "{0} سؤالاً · + 5 دقائق");
        add("Discovery.Test.HintModule",
            "Na 5 vragen kun je kiezen: klaar, of dieper met meer vragen.",
            "After 5 questions you can choose: done, or go deeper with more questions.",
            "Po 5 pytaniach możesz wybrać: gotowe albo głębiej z kolejnymi pytaniami.",
            "După 5 întrebări poți alege: gata sau mai profund, cu mai multe întrebări.",
            "بعد 5 أسئلة يمكنك الاختيار: انتهيت، أو أعمق مع المزيد من الأسئلة.");
        add("Deep.Offer.TileFreeKeepLead",
            "De vragen die je al deed, blijven altijd van jou.",
            "The questions you already did stay yours forever.",
            "Pytania, na które już odpowiedziano, zawsze pozostają Twoje.",
            "Întrebările la care ai răspuns deja rămân mereu ale tale.",
            "الأسئلة التي أجبت عنها تبقى لك دائمًا.");
        add("Deep.Rail.FreeDone",
            "Korte test · gedaan",
            "Short test · done",
            "Krótki test · gotowe",
            "Test scurt · gata",
            "الاختبار القصير · تم");
        add("Test.Personality.Title", "Persoonlijkheid", "Personality", "Osobowość", "Personalitate", "الشخصية");
        add("PersonalityScan.Title", "Test: wie je bent", "Test: who you are", "Test: kim jesteś", "Test: cine ești", "اختبار: من أنت");
        add("PersonalityScan.PrivacyNote", "Werkgevers zien je persoonlijkheidsprofiel niet. Je antwoorden blijven in jouw account. Exporteren en wissen kan via Mijn gegevens. Meer in de", "Employers do not see your personality profile. Your answers stay in your account. You can export and delete them via My data. More in the", "Pracodawcy nie widzą twojego profilu osobowości. Odpowiedzi pozostają na twoim koncie. Możesz je wyeksportować i usunąć w sekcji Moje dane. Więcej w", "Angajatorii nu îți văd profilul de personalitate. Răspunsurile rămân în contul tău. Le poți exporta și șterge din Datele mele. Mai multe în", "لا يرى أصحاب العمل ملف شخصيتك. تبقى إجاباتك في حسابك، ويمكنك تصديرها وحذفها عبر بياناتي. المزيد في");
        add("Test.Culture.Title", "Werkomgeving & cultuur", "Work environment & culture", "Środowisko i kultura pracy", "Mediu și cultură de lucru", "بيئة العمل وثقافته");

        add("Module.Lead.Personality", "Hoe reageer je van nature op nieuwe dingen, structuur, drukte, anderen en spanning? Je krijgt een profiel op vijf eigenschappen.", "How do you naturally respond to new things, structure, bustle, other people and tension? You get a profile on five traits.", "Jak z natury reagujesz na nowości, strukturę, zgiełk, innych ludzi i napięcie? Otrzymasz profil pięciu cech.", "Cum reacționezi din fire la noutate, structură, agitație, oameni și tensiune? Primești un profil cu cinci trăsături.", "كيف تتفاعل بطبيعتك مع الأشياء الجديدة والنظام والازدحام والآخرين والتوتر؟ تحصل على ملف من خمس سمات.");
        add("Module.Lead.Competence", "Wat doe je concreet op je werk of thuis? Je beantwoordt vragen over wat je doet en over korte werksituaties. Zo zie je acht werkvaardigheden.", "What do you actually do at work or at home? You answer questions about behaviour and short work situations, for eight competencies.", "Co konkretnie robisz w pracy lub w domu? Odpowiadasz na pytania o zachowanie i krótkie sytuacje w pracy, dla ośmiu kompetencji.", "Ce faci concret la muncă sau acasă? Răspunzi la întrebări despre comportament și situații scurte de lucru, pentru opt competențe.", "ماذا تفعل فعلًا في العمل أو في المنزل؟ تجيب عن أسئلة حول السلوك ومواقف عمل قصيرة، لثماني كفاءات.");
        add("Module.Lead.Career", "Van welke activiteiten krijg je energie? Je geeft elke activiteit los een cijfer, zodat duidelijke voorkeuren zichtbaar worden.", "Which activities give you energy? You rate each activity separately, so clear preferences become visible.", "Które zajęcia dodają ci energii? Oceniasz każde osobno, dzięki czemu widać wyraźne preferencje.", "Ce activități îți dau energie? Notezi fiecare activitate separat, astfel încât preferințele să devină clare.", "ما الأنشطة التي تمنحك الطاقة؟ تقيّم كل نشاط على حدة فتظهر تفضيلاتك بوضوح.");
        add("Module.Lead.Culture", "In wat voor werkomgeving voel je je thuis? Deze test gaat alleen over de omgeving, niet over je persoonlijkheid.", "In what kind of work environment do you feel at home? This test is only about the environment, not about your personality.", "W jakim środowisku pracy czujesz się dobrze? Ten test dotyczy tylko otoczenia, nie osobowości.", "În ce mediu de lucru te simți acasă? Testul este doar despre mediu, nu despre personalitate.", "في أي بيئة عمل تشعر بالراحة؟ هذا الاختبار عن البيئة فقط وليس عن شخصيتك.");
        add("Module.Lead.Values", "Wat vind jij belangrijk, in je werk en daarbuiten? Je ziet welke van tien waarden voor jou het zwaarst wegen.", "What matters to you, at work and beyond? You see which of ten values weigh most for you.", "Co jest dla ciebie ważne, w pracy i poza nią? Zobaczysz, które z dziesięciu wartości liczą się najbardziej.", "Ce contează pentru tine, la muncă și în afara ei? Vezi care dintre cele zece valori cântăresc cel mai mult.", "ما المهم بالنسبة لك في العمل وخارجه؟ سترى أي القيم العشر أكثر وزنًا لديك.");

        add("Module.Science.Personality", "Geïnspireerd op de Big Five, met eigen Nederlandse stellingen naar het voorbeeld van de vrij beschikbare IPIP-vragen. Persoonlijkheid is iets anders dan wat je kunt: dat meten we apart, in de test over hoe je werkt. Geen diagnose.", "Inspired by the Big Five, with our own Dutch statements modelled on the freely available IPIP items. Personality is different from what you can do: we measure that separately under Competencies. Not a diagnosis.", "Inspirowane Wielką Piątką, z własnymi stwierdzeniami wzorowanymi na ogólnodostępnych pozycjach IPIP. Osobowość to coś innego niż umiejętności: te mierzymy osobno w Kompetencjach. To nie jest diagnoza.", "Inspirat de Big Five, cu afirmații proprii după modelul itemilor IPIP disponibili public. Personalitatea este diferită de ceea ce știi să faci: asta măsurăm separat la Competențe. Nu este un diagnostic.", "مستوحى من نموذج العوامل الخمسة الكبرى، بعبارات خاصة بنا على غرار أسئلة IPIP المتاحة مجانًا. الشخصية تختلف عمّا تستطيع فعله، وهذا نقيسه على حدة ضمن الكفاءات. ليس تشخيصًا.");
        add("Module.Science.Competence", "Eigen vragen over gedrag en werksituaties, voor acht werkvaardigheden. Die kun je leren. Daarom meten we ze los van je persoonlijkheid. De uitkomst is wat je zelf aangeeft, geen beoordeling door anderen.", "Our own behaviour and situation questions about eight work competencies. Competencies are behaviour you can learn, so we measure them separately from personality. The outcome is what you report yourself, not an assessment by others.", "Własne pytania o zachowania i sytuacje dotyczące ośmiu kompetencji zawodowych. Kompetencji można się nauczyć, dlatego mierzymy je oddzielnie od osobowości. Wynik to twoja własna ocena, a nie ocena innych.", "Întrebări proprii despre comportament și situații, pentru opt competențe de muncă. Competențele se pot învăța, de aceea le măsurăm separat de personalitate. Rezultatul este ce declari tu, nu o evaluare făcută de alții.", "أسئلة خاصة بنا عن السلوك والمواقف حول ثماني كفاءات عمل. الكفاءات سلوك يمكن تعلّمه، ولذلك نقيسها بمعزل عن الشخصية. النتيجة هي ما تذكره أنت وليست تقييمًا من الآخرين.");
        add("Module.Science.Career", "Geïnspireerd op de zes beroepstypen van Holland en het vrij beschikbare O*NET Interest Profiler. Je waardeert elk type los op een schaal van 1 tot 5. De drie hoogste vormen je drielettercode.", "Inspired by Holland's RIASEC and the freely available O*NET Interest Profiler. You rate each type separately on a scale from 1 to 5. The three highest form your three-letter code.", "Inspirowane modelem RIASEC Hollanda i ogólnodostępnym O*NET Interest Profiler. Każdy typ oceniasz osobno w skali od 1 do 5. Trzy najwyższe tworzą twój trzyliterowy kod.", "Inspirat de modelul RIASEC al lui Holland și de O*NET Interest Profiler, disponibil public. Notezi fiecare tip separat, de la 1 la 5. Cele mai mari trei formează codul tău din trei litere.", "مستوحى من نموذج RIASEC لهولاند ومن أداة O*NET Interest Profiler المتاحة مجانًا. تقيّم كل نوع على حدة من 1 إلى 5. وتشكّل الأنواع الثلاثة الأعلى رمزك.");
        add("Module.Science.Culture", "Geïnspireerd op het Organizational Culture Profile en OCAI. Zes voorkeuren met elk twee kanten. Persoonlijkheid zit hier niet meer in. Geen kant is beter dan de andere.", "Inspired by the Organizational Culture Profile and OCAI. Six preferences, each with two sides. Personality is no longer part of this test. Neither side is better.", "Inspirowane Organizational Culture Profile i OCAI. Sześć preferencji, każda z dwiema stronami. Osobowość nie jest już częścią testu. Żadna strona nie jest lepsza.", "Inspirat de Organizational Culture Profile și OCAI. Șase preferințe, fiecare cu două capete. Personalitatea nu mai face parte din test. Niciun capăt nu este mai bun.", "مستوحى من Organizational Culture Profile وOCAI. ستة تفضيلات لكل منها طرفان. لم تعد الشخصية جزءًا من هذا الاختبار، ولا طرف أفضل من الآخر.");
        add("Module.Science.Values", "Geïnspireerd op de tien basiswaarden van Schwartz. We vergelijken elke waarde met jouw eigen gemiddelde, zoals Schwartz voorschrijft. Zo zie je wat voor jou het zwaarst weegt.", "Inspired by Schwartz's ten basic values. We compare each value with your own average, as Schwartz prescribes. This shows what weighs most for you.", "Inspirowane dziesięcioma podstawowymi wartościami Schwartza. Każdą wartość porównujemy z twoją własną średnią, jak zaleca Schwartz. Widać wtedy, co liczy się dla ciebie najbardziej.", "Inspirat de cele zece valori de bază ale lui Schwartz. Comparăm fiecare valoare cu propria ta medie, așa cum recomandă Schwartz. Astfel vezi ce cântărește cel mai mult pentru tine.", "مستوحى من القيم الأساسية العشر لشوارتز. نقارن كل قيمة بمتوسطك الشخصي كما يوصي شوارتز، فترى ما هو الأثقل وزنًا لديك.");

        add("TestFlow.Lead.Personality", "{0} korte zinnen over hoe je van nature bent. Er is geen goed of fout profiel.", "{0} short sentences about how you naturally are. There is no right or wrong profile.", "{0} krótkich zdań o tym, jaki(-a) jesteś z natury. Nie ma dobrego ani złego profilu.", "{0} propoziții scurte despre cum ești din fire. Nu există profil bun sau greșit.", "{0} جملة قصيرة عن طبيعتك. لا يوجد ملف صحيح أو خاطئ.");
        add("TestFlow.Lead.Module.Competence", "{0} vragen over wat je doet, waaronder 8 korte werksituaties.", "{0} questions about what you do, including 8 short work situations.", "{0} pytań o to, co robisz, w tym 8 krótkich sytuacji w pracy.", "{0} întrebări despre ce faci, inclusiv 8 situații scurte de lucru.", "{0} سؤالًا عمّا تفعله، منها 8 مواقف عمل قصيرة.");
        add("TestFlow.Lead.Module.Career", "{0} activiteiten. Je geeft aan hoe interessant je elke activiteit vindt.", "{0} activities. You say how interesting you find each one.", "{0} zajęć. Zaznaczasz, jak bardzo interesuje cię każde z nich.", "{0} activități. Spui cât de interesantă ți se pare fiecare.", "{0} نشاطًا. تحدّد مدى اهتمامك بكل نشاط.");
        add("TestFlow.Lead.Module.Culture", "{0} korte beschrijvingen van werkplekken. Je geeft aan hoe graag je daar zou werken.", "{0} short descriptions of workplaces. You say how much you would like to work there.", "{0} krótkich opisów miejsc pracy. Zaznaczasz, jak chętnie byś tam pracował(a).", "{0} descrieri scurte de locuri de muncă. Spui cât de mult ți-ar plăcea să lucrezi acolo.", "{0} وصفًا قصيرًا لأماكن عمل. تحدّد مدى رغبتك في العمل فيها.");
        add("TestFlow.Lead.Module.Values", "{0} korte zinnen over wat je belangrijk vindt. Je geeft aan hoeveel elke zin op jou lijkt.", "{0} short sentences about what matters to you. You say how much each one is like you.", "{0} krótkich zdań o tym, co jest dla ciebie ważne. Zaznaczasz, jak bardzo każde jest do ciebie podobne.", "{0} propoziții scurte despre ce contează pentru tine. Spui cât de mult seamănă fiecare cu tine.", "{0} جملة قصيرة عمّا يهمك. تحدّد مدى شبه كل جملة بك.");

        add("TestFlow.Measures.Personality", "Deze test meet vijf eigenschappen: openheid, zorgvuldigheid, extraversie, vriendelijkheid en emotionele stabiliteit. Het zegt hoe je van nature reageert, niet wat je kunt.", "This test measures five traits: openness, conscientiousness, extraversion, agreeableness and emotional stability. It shows how you naturally respond, not what you can do.", "Ten test mierzy pięć cech: otwartość, sumienność, ekstrawersję, ugodowość i stabilność emocjonalną. Pokazuje, jak reagujesz z natury, a nie co potrafisz.", "Acest test măsoară cinci trăsături: deschidere, conștiinciozitate, extraversiune, agreabilitate și stabilitate emoțională. Arată cum reacționezi din fire, nu ce știi să faci.", "يقيس هذا الاختبار خمس سمات: الانفتاح والضمير المهني والانبساط والوداعة والاستقرار العاطفي. يوضح كيف تتفاعل بطبيعتك، لا ما تستطيع فعله.");
        add("TestFlow.Measures.Module.Competence", "Deze test meet wat je in de praktijk doet, bijvoorbeeld samenwerken, plannen en problemen oplossen. Dat gedrag kun je leren. Je persoonlijkheid meten we apart.", "This test measures what you do in practice, such as collaborating, planning and solving problems. That behaviour can be learned. We measure your personality separately.", "Ten test mierzy to, co robisz w praktyce, na przykład współpracę, planowanie i rozwiązywanie problemów. Tych zachowań można się nauczyć. Osobowość mierzymy osobno.", "Acest test măsoară ce faci în practică, de exemplu colaborarea, planificarea și rezolvarea problemelor. Acest comportament se poate învăța. Personalitatea o măsurăm separat.", "يقيس هذا الاختبار ما تفعله عمليًا، مثل التعاون والتخطيط وحلّ المشكلات. هذا سلوك يمكن تعلّمه، أما شخصيتك فنقيسها على حدة.");
        add("TestFlow.Measures.Module.Culture", "Deze test meet in wat voor werkomgeving je je thuis voelt: hoeveel structuur, samenwerking, vernieuwing en tempo je prettig vindt. Het gaat over de werkplek, niet over je persoonlijkheid.", "This test measures the kind of work environment you feel at home in: how much structure, teamwork, renewal and pace you like. It is about the workplace, not your personality.", "Ten test mierzy, w jakim środowisku pracy czujesz się dobrze: ile struktury, współpracy, nowości i tempa lubisz. Dotyczy miejsca pracy, a nie osobowości.", "Acest test măsoară în ce mediu de lucru te simți acasă: câtă structură, colaborare, noutate și ce ritm îți plac. Este despre locul de muncă, nu despre personalitate.", "يقيس هذا الاختبار بيئة العمل التي تشعر فيها بالراحة: مقدار النظام والتعاون والتجديد والسرعة. إنه عن مكان العمل وليس عن شخصيتك.");
        // The paid 150-item questionnaire is a Big Five test. It is read against the answer scale, not against a norm group.
        add("Deep.CompetenceTitle", "Uitgebreide persoonlijkheidstest", "Extended personality test", "Rozszerzony test osobowości", "Test de personalitate extins", "اختبار الشخصية الموسّع");
        add("Deep.Competence.CompareTitle", "Jouw scores op de antwoordschaal", "Your scores on the answer scale", "Twoje wyniki na skali odpowiedzi", "Scorurile tale pe scala de răspuns", "نتائجك على مقياس الإجابة");
        add("Deep.CompetenceTeaser.LockedCompareTitle", "Jouw vijf eigenschappen", "Your five traits", "Twoje pięć cech", "Cele cinci trăsături ale tale", "سماتك الخمس");
        add("Deep.CompetenceTeaser.List1", "Vijf eigenschappen, uitgelegd met je eigen antwoorden", "Five traits, explained with your own answers", "Pięć cech wyjaśnionych na podstawie twoich odpowiedzi", "Cinci trăsături, explicate pe baza răspunsurilor tale", "خمس سمات مشروحة من إجاباتك أنت");
        add("TestResult.Card.Radar.Sub.Competence", "Uit je eigen antwoorden", "From your own answers", "Z twoich własnych odpowiedzi", "Din propriile tale răspunsuri", "من إجاباتك أنت");
        add("TestResult.Card.Facets.Sub", "Zes facetten per eigenschap", "Six facets per trait", "Sześć aspektów każdej cechy", "Șase fațete pentru fiecare trăsătură", "ستة جوانب لكل سمة");

        // The paid culture test describes workplaces, so it asks about the place and not about the sentence.
        add("Deep.CultureQuestionLead", "Hoe graag wil jij dit in je werk? Er zijn geen foute antwoorden.", "How much would you like this in your work? There are no wrong answers.", "Jak bardzo chcesz tego w pracy? Nie ma złych odpowiedzi.", "Cât de mult ți-ai dori asta la muncă? Nu există răspunsuri greșite.", "كم ترغب في هذا في عملك؟ لا توجد إجابات خاطئة.");
        add("TestResult.Card.Workplace", "Jouw werkplek per onderdeel", "Your workplace, part by part", "Twoje miejsce pracy w szczegółach", "Locul tău de muncă, pe rând", "مكان عملك بالتفصيل");
        add("TestResult.Card.Workplace.Sub", "Zes scores over de werkplek die bij je past", "Six scores about the workplace that suits you", "Sześć wyników o miejscu pracy, które do ciebie pasuje", "Șase scoruri despre locul de muncă potrivit pentru tine", "ست درجات عن مكان العمل المناسب لك");

        add("TestFlow.QuestionLead.Module", "Er zijn geen foute antwoorden.", "There are no wrong answers.", "Nie ma złych odpowiedzi.", "Nu există răspunsuri greșite.", "لا توجد إجابات خاطئة.");
        add("Module.Result.FlatShort", "Je bent veelzijdig", "You are versatile", "Masz wszechstronny profil", "Ești versatil", "أنت متعدد الجوانب");
        add("TestDone.Bubble.Personality", "Voel je dat? Weer een laag eraf. Nu zie ik nog beter wie je bent.", "Feel that? Another layer off. Now I see even better who you are.", "Czujesz? Kolejna warstwa spadła. Teraz jeszcze lepiej widzę, kim jesteś.", "Simți? Încă un strat a căzut. Acum văd și mai bine cine ești.", "هل تشعر بذلك؟ سقطت طبقة أخرى. الآن أرى بشكل أفضل من أنت.");
        add("TestDone.Gain.Personality1", "Je ziet hoe je van nature reageert", "You see how you naturally respond", "Widzisz, jak reagujesz z natury", "Vezi cum reacționezi din fire", "ترى كيف تتفاعل بطبيعتك");
        add("TestDone.Gain.Personality2", "Je hebt woorden om jezelf te beschrijven", "You have words to describe yourself", "Masz słowa, by opisać siebie", "Ai cuvinte pentru a te descrie", "لديك كلمات تصف بها نفسك");
        add("TestDone.Gain.Personality3", "En wat je liever anders doet dan anderen", "And what you prefer to do differently from others", "Oraz co wolisz robić inaczej niż inni", "Și ce preferi să faci altfel decât alții", "وما تفضّل فعله بشكل مختلف عن الآخرين");
        add("TestFlow.ProgressInsight.Prefix.Personality", "Wie je bent", "Who you are", "Kim jesteś", "Cine ești", "من أنت");
        add("Competency.RadarLabel", "Verdeling van hoe je werkt", "Overview of how you work", "Przegląd tego, jak pracujesz", "Prezentare a felului în care lucrezi", "نظرة عامة على طريقة عملك");
    }
}
