namespace Jobsy.Web.Localization;

/// <summary>
/// Competence module: per competency two behaviours, one short work situation, one behaviour and one reversed
/// behaviour. The order of the four reactions belongs to the weights in AssessmentModuleCatalog.
/// </summary>
internal static class UiStringsModuleCompetence
{
    internal static readonly (string Scale, string[][] Items)[] Bank =
    [
        ("Samenwerken",
        [
            ["Ik help een collega of klasgenoot uit mezelf als die het druk heeft.", "I offer to help a colleague or classmate who is busy.", "Z własnej inicjatywy pomagam zapracowanej osobie z pracy lub szkoły.", "Ajut din proprie inițiativă un coleg care este foarte ocupat.", "أبادر بمساعدة زميل عندما يكون مشغولًا."],
            ["Ik stem af wie wat doet voordat we beginnen.", "I agree who does what before we start.", "Ustalam, kto co robi, zanim zaczniemy.", "Stabilesc cine ce face înainte să începem.", "أتفق مع الآخرين على من يفعل ماذا قبل أن نبدأ."],
            ["Een collega loopt achter, waardoor jullie gezamenlijke klus te laat dreigt te komen. Wat doe je?", "A colleague is falling behind, so your shared job may be late. What do you do?", "Kolega ma zaległości i wasze wspólne zadanie może się opóźnić. Co robisz?", "Un coleg a rămas în urmă, iar lucrarea voastră comună riscă să întârzie. Ce faci?", "زميلك متأخر في عمله، وقد يتأخر عملكما المشترك بسبب ذلك. ماذا تفعل؟"],
            ["Ik deel informatie die een ander nodig heeft voor het werk.", "I share information that someone else needs for their work.", "Przekazuję informacje, których ktoś potrzebuje do pracy.", "Împărtășesc informațiile de care altcineva are nevoie la muncă.", "أشارك المعلومات التي يحتاجها غيري في عمله."],
            ["Ik ga mijn eigen gang zonder te overleggen.", "I go my own way without checking with others.", "Robię po swojemu, bez uzgadniania.", "Îmi văd de treaba mea fără să mă consult.", "أعمل على طريقتي دون التشاور مع أحد."]
        ]),
        ("Resultaatgerichtheid",
        [
            ["Ik ga door tot het werk echt af is.", "I keep going until the work is really finished.", "Pracuję, aż zadanie jest naprawdę skończone.", "Continui până când treaba este cu adevărat gata.", "أواصل العمل حتى ينتهي فعلًا."],
            ["Ik controleer mijn werk voordat ik het inlever of overdraag.", "I check my work before I hand it in or pass it on.", "Sprawdzam swoją pracę, zanim ją oddam lub przekażę.", "Îmi verific munca înainte să o predau.", "أراجع عملي قبل تسليمه."],
            ["Je merkt halverwege de dag dat je je taken niet allemaal afkrijgt. Wat doe je?", "Halfway through the day you notice you will not finish all your tasks. What do you do?", "W połowie dnia widzisz, że nie skończysz wszystkich zadań. Co robisz?", "La jumătatea zilei observi că nu vei termina toate sarcinile. Ce faci?", "في منتصف اليوم تلاحظ أنك لن تُنهي كل مهامك. ماذا تفعل؟"],
            ["Ik houd in de gaten of ik haal wat is afgesproken.", "I keep an eye on whether I will achieve what was agreed.", "Pilnuję, czy osiągam to, co ustalono.", "Urmăresc dacă reușesc ce s-a stabilit.", "أتابع ما إذا كنت أحقّق ما تم الاتفاق عليه."],
            ["Ik ben tevreden met half werk als niemand het merkt.", "I settle for half a job when nobody notices.", "Zadowalam się połowiczną pracą, jeśli nikt tego nie zauważa.", "Mă mulțumesc cu o treabă făcută pe jumătate dacă nu observă nimeni.", "أكتفي بعمل غير مكتمل إذا لم يلاحظه أحد."]
        ]),
        ("Aanpassingsvermogen",
        [
            ["Ik pas mijn aanpak aan als de situatie verandert.", "I adjust my approach when the situation changes.", "Zmieniam sposób działania, gdy zmienia się sytuacja.", "Îmi adaptez abordarea când situația se schimbă.", "أعدّل طريقتي عندما يتغيّر الوضع."],
            ["Ik blijf goed werken als het plotseling druk wordt.", "I keep working well when it suddenly gets busy.", "Dalej pracuję dobrze, gdy nagle robi się dużo pracy.", "Lucrez în continuare bine când devine brusc aglomerat.", "أواصل العمل بشكل جيد عندما يزداد الضغط فجأة."],
            ["Vlak voordat je begint, hoor je dat je vandaag een heel andere taak krijgt. Wat doe je?", "Just before you start, you hear that you have a completely different task today. What do you do?", "Tuż przed rozpoczęciem słyszysz, że dziś masz zupełnie inne zadanie. Co robisz?", "Chiar înainte să începi afli că astăzi ai o sarcină complet diferită. Ce faci?", "قبل أن تبدأ مباشرةً تعرف أن لديك اليوم مهمة مختلفة تمامًا. ماذا تفعل؟"],
            ["Ik vind snel mijn draai op een nieuwe plek of met nieuwe mensen.", "I settle in quickly in a new place or with new people.", "Szybko odnajduję się w nowym miejscu lub z nowymi ludźmi.", "Mă acomodez repede într-un loc nou sau cu oameni noi.", "أتأقلم بسرعة في مكان جديد أو مع أشخاص جدد."],
            ["Ik loop vast als een plan op het laatste moment wijzigt.", "I get stuck when a plan changes at the last moment.", "Gubię się, gdy plan zmienia się w ostatniej chwili.", "Mă blochez când un plan se schimbă în ultimul moment.", "أتعثّر عندما تتغيّر الخطة في اللحظة الأخيرة."]
        ]),
        ("ProbleemoplossendVermogen",
        [
            ["Ik zoek eerst uit wat de oorzaak is van een probleem.", "I first find out what is causing a problem.", "Najpierw szukam przyczyny problemu.", "Mai întâi aflu care este cauza unei probleme.", "أبحث أولًا عن سبب المشكلة."],
            ["Ik bedenk meer dan één oplossing voordat ik kies.", "I think of more than one solution before I choose.", "Zanim wybiorę, wymyślam więcej niż jedno rozwiązanie.", "Mă gândesc la mai multe soluții înainte să aleg.", "أفكّر في أكثر من حل قبل أن أختار."],
            ["Een apparaat dat je nodig hebt, doet het niet. Wat doe je?", "A device you need is not working. What do you do?", "Urządzenie, którego potrzebujesz, nie działa. Co robisz?", "Un aparat de care ai nevoie nu funcționează. Ce faci?", "جهاز تحتاج إليه لا يعمل. ماذا تفعل؟"],
            ["Ik ga na of mijn oplossing ook echt heeft gewerkt.", "I check whether my solution really worked.", "Sprawdzam, czy moje rozwiązanie naprawdę zadziałało.", "Verific dacă soluția mea chiar a funcționat.", "أتأكد من أن حلّي قد نجح فعلًا."],
            ["Ik wacht af tot een probleem vanzelf overgaat.", "I wait for a problem to go away by itself.", "Czekam, aż problem sam zniknie.", "Aștept ca o problemă să dispară de la sine.", "أنتظر حتى تختفي المشكلة من تلقاء نفسها."]
        ]),
        ("Communiceren",
        [
            ["Ik leg iets zo uit dat een ander het meteen begrijpt.", "I explain things so that others understand straight away.", "Tłumaczę tak, że inni od razu rozumieją.", "Explic lucrurile astfel încât ceilalți să înțeleagă imediat.", "أشرح الأمور بحيث يفهمها الآخرون فورًا."],
            ["Ik vraag door als ik iets niet goed begrijp.", "I ask further questions when I do not fully understand something.", "Dopytuję, gdy czegoś dobrze nie rozumiem.", "Pun întrebări suplimentare când nu înțeleg bine ceva.", "أطرح مزيدًا من الأسئلة عندما لا أفهم شيئًا جيدًا."],
            ["Een collega reageert kortaf op jouw vraag. Wat doe je?", "A colleague gives a curt answer to your question. What do you do?", "Kolega odpowiada ci oschle na pytanie. Co robisz?", "Un coleg îți răspunde scurt și rece la o întrebare. Ce faci?", "يردّ زميلك على سؤالك باقتضاب. ماذا تفعل؟"],
            ["Ik vat samen wat er is afgesproken, zodat het voor iedereen duidelijk is.", "I sum up what was agreed so that it is clear to everyone.", "Podsumowuję ustalenia, żeby były jasne dla wszystkich.", "Rezum ce s-a stabilit, ca să fie clar pentru toți.", "ألخّص ما تم الاتفاق عليه ليكون واضحًا للجميع."],
            ["Ik val anderen in de rede.", "I interrupt others.", "Przerywam innym.", "Îi întrerup pe ceilalți.", "أقاطع الآخرين أثناء حديثهم."]
        ]),
        ("PlannenOrganiseren",
        [
            ["Ik bedenk vooraf in welke volgorde ik mijn taken doe.", "I decide in advance in what order I do my tasks.", "Z góry planuję kolejność zadań.", "Stabilesc dinainte ordinea în care îmi fac sarcinile.", "أحدّد مسبقًا ترتيب تنفيذ مهامي."],
            ["Ik zorg dat ik op tijd heb wat ik nodig heb.", "I make sure I have what I need on time.", "Dbam o to, by na czas mieć to, czego potrzebuję.", "Mă asigur că am la timp ce îmi trebuie.", "أحرص على توفير ما أحتاجه في الوقت المناسب."],
            ["Je krijgt drie klussen tegelijk en ze lijken allemaal haast te hebben. Wat doe je?", "You are given three jobs at once and they all seem urgent. What do you do?", "Dostajesz trzy zadania naraz i wszystkie wydają się pilne. Co robisz?", "Primești trei sarcini deodată și toate par urgente. Ce faci?", "تتلقّى ثلاث مهام في وقت واحد وكلها تبدو عاجلة. ماذا تفعل؟"],
            ["Ik houd bij wat ik al gedaan heb en wat nog moet.", "I keep track of what I have done and what is left.", "Zapisuję, co już zrobiłem(-am), a co zostało.", "Țin evidența a ce am făcut și a ce a rămas.", "أتابع ما أنجزته وما تبقّى عليّ."],
            ["Ik kom in tijdnood omdat ik te laat begin.", "I run out of time because I start too late.", "Brakuje mi czasu, bo zaczynam za późno.", "Intru în criză de timp pentru că încep prea târziu.", "يضيق بي الوقت لأنني أبدأ متأخرًا."]
        ]),
        ("Klantgerichtheid",
        [
            ["Ik vraag wat iemand precies nodig heeft voordat ik help.", "I ask what someone needs exactly before I help.", "Zanim pomogę, pytam, czego ktoś dokładnie potrzebuje.", "Întreb de ce anume are nevoie cineva înainte să ajut.", "أسأل الشخص عمّا يحتاجه بالضبط قبل أن أساعده."],
            ["Ik blijf vriendelijk, ook als iemand ongeduldig is.", "I stay friendly, even when someone is impatient.", "Pozostaję uprzejmy(-a), nawet gdy ktoś jest niecierpliwy.", "Rămân amabil(ă) chiar și când cineva este nerăbdător.", "أبقى لطيفًا حتى عندما يكون الشخص غير صبور."],
            ["Een klant of bezoeker klaagt over iets waar jij niets aan kunt doen. Wat doe je?", "A customer or visitor complains about something you cannot help. What do you do?", "Klient lub gość skarży się na coś, na co nie masz wpływu. Co robisz?", "Un client sau vizitator se plânge de ceva ce nu depinde de tine. Ce faci?", "يشتكي عميل أو زائر من أمر لا يد لك فيه. ماذا تفعل؟"],
            ["Ik kom terug op wat ik iemand heb beloofd.", "I follow up on what I promised someone.", "Wracam do tego, co komuś obiecałem(-am).", "Revin la ce i-am promis cuiva.", "أتابع ما وعدت به شخصًا ما."],
            ["Ik laat merken dat ik geen tijd heb voor vragen.", "I let people notice that I have no time for questions.", "Daję odczuć, że nie mam czasu na pytania.", "Las să se vadă că nu am timp de întrebări.", "أُظهر للناس أنه ليس لديّ وقت لأسئلتهم."]
        ]),
        ("Initiatief",
        [
            ["Ik pak iets op zonder dat iemand het hoeft te vragen.", "I take something on without anyone having to ask.", "Zabieram się do pracy bez proszenia.", "Mă apuc de o treabă fără să fie nevoie să mi se ceară.", "أتولّى أمرًا ما دون أن يطلب مني أحد ذلك."],
            ["Ik doe een voorstel als iets beter kan.", "I make a suggestion when something can be done better.", "Proponuję zmianę, gdy coś można zrobić lepiej.", "Fac o propunere când ceva se poate face mai bine.", "أقدّم اقتراحًا عندما يمكن تحسين شيء ما."],
            ["Je bent klaar met je werk en je ziet dat er nog iets moet gebeuren. Wat doe je?", "You have finished your work and you see that something else still needs doing. What do you do?", "Skończyłeś(-aś) pracę i widzisz, że coś jeszcze trzeba zrobić. Co robisz?", "Ai terminat treaba și vezi că mai este ceva de făcut. Ce faci?", "انتهيت من عملك ورأيت أن هناك شيئًا آخر يجب القيام به. ماذا تفعل؟"],
            ["Ik begin zelf met uitzoeken als ik iets niet weet.", "I start finding out for myself when I do not know something.", "Gdy czegoś nie wiem, sam(a) zaczynam szukać.", "Când nu știu ceva, încep singur(ă) să caut.", "أبدأ بالبحث بنفسي عندما لا أعرف شيئًا."],
            ["Ik wacht tot iemand zegt wat ik moet doen.", "I wait until someone tells me what to do.", "Czekam, aż ktoś powie mi, co mam robić.", "Aștept să-mi spună cineva ce să fac.", "أنتظر حتى يخبرني أحد بما يجب أن أفعله."]
        ])
    ];

    internal static readonly (string Scale, string[][] Options)[] Situations =
    [
        ("Samenwerken",
        [
            ["Ik doe eerst mijn eigen deel goed en meld dat dat klaar is.", "I first do my own part well and report that it is finished.", "Najpierw dobrze robię swoją część i zgłaszam, że jest gotowa.", "Îmi fac întâi bine partea mea și anunț că este gata.", "أُنجز نصيبي جيدًا أولًا وأُبلغ بأنه جاهز."],
            ["Ik vraag wat er speelt en we verdelen samen wat er nog ligt.", "I ask what is going on and together we divide the remaining work.", "Pytam, co się dzieje, i wspólnie dzielimy pozostałą pracę.", "Întreb ce se întâmplă și împărțim împreună ce a rămas.", "أسأله عن السبب ونوزّع معًا ما تبقّى من العمل."],
            ["Ik zeg er niets van; het is niet mijn deel.", "I say nothing; it is not my part.", "Nic nie mówię; to nie moja część.", "Nu spun nimic; nu este partea mea.", "لا أقول شيئًا، فهذا ليس نصيبي من العمل."],
            ["Ik neem een deel over, zonder het er verder over te hebben.", "I take over part of it without discussing it further.", "Przejmuję część zadania, nie rozmawiając o tym więcej.", "Preiau o parte, fără să mai discutăm despre asta.", "أتولّى جزءًا من عمله دون مناقشة الأمر."]
        ]),
        ("Resultaatgerichtheid",
        [
            ["Ik werk sneller door en hoop dat het toch lukt.", "I work faster and hope I will still manage.", "Pracuję szybciej i mam nadzieję, że się uda.", "Lucrez mai repede și sper să reușesc totuși.", "أعمل بسرعة أكبر وآمل أن أنجح رغم ذلك."],
            ["Ik laat liggen wat niet lukt; morgen is er weer een dag.", "I leave what I cannot finish; tomorrow is another day.", "Zostawiam to, czego nie zdążę; jutro też jest dzień.", "Las ce nu reușesc; mâine este o altă zi.", "أترك ما لا أستطيع إنجازه، فغدًا يوم آخر."],
            ["Ik kies wat vandaag echt af moet en bespreek meteen wat er blijft liggen.", "I choose what really has to be done today and discuss straight away what will be left.", "Wybieram to, co naprawdę musi być dziś gotowe, i od razu omawiam resztę.", "Aleg ce trebuie neapărat terminat azi și discut imediat ce rămâne.", "أختار ما يجب إنجازه اليوم فعلًا وأناقش فورًا ما سيتبقّى."],
            ["Ik begin met de makkelijkste taken, dan is er tenminste iets af.", "I start with the easiest tasks, so at least something is finished.", "Zaczynam od najłatwiejszych zadań, żeby choć coś było gotowe.", "Încep cu sarcinile cele mai ușoare, ca măcar ceva să fie gata.", "أبدأ بالمهام الأسهل حتى يكتمل شيء على الأقل."]
        ]),
        ("Aanpassingsvermogen",
        [
            ["Ik zeg dat dit zo niet kan en doe wat ik van plan was.", "I say this will not do and do what I had planned.", "Mówię, że tak się nie da, i robię to, co planowałem(-am).", "Spun că nu se poate așa și fac ce aveam în plan.", "أقول إن هذا غير مقبول وأفعل ما كنت أخطّط له."],
            ["Ik begin eraan en zie onderweg wel hoe het moet.", "I get started and see along the way how it should be done.", "Zaczynam i po drodze zobaczę, jak to zrobić.", "Mă apuc și văd pe parcurs cum trebuie făcut.", "أبدأ بها وأرى أثناء العمل كيف تُنجَز."],
            ["Ik doe het, maar heb er de hele dag last van dat het anders liep.", "I do it, but it bothers me all day that things went differently.", "Robię to, ale cały dzień przeszkadza mi, że wyszło inaczej.", "O fac, dar mă deranjează toată ziua că a ieșit altfel.", "أنفّذها، لكن يزعجني طوال اليوم أن الأمور سارت بشكل مختلف."],
            ["Ik vraag kort wat het belangrijkst is en stel mijn dag daarop in.", "I briefly ask what matters most and arrange my day around that.", "Krótko pytam, co jest najważniejsze, i dostosowuję do tego dzień.", "Întreb pe scurt ce este cel mai important și îmi organizez ziua în funcție de asta.", "أسأل باختصار عن الأهم وأرتّب يومي على هذا الأساس."]
        ]),
        ("ProbleemoplossendVermogen",
        [
            ["Ik kijk rustig wat er mis is, probeer één ding tegelijk en vraag hulp als het niet lukt.", "I calmly check what is wrong, try one thing at a time and ask for help if that does not work.", "Spokojnie sprawdzam, co nie działa, próbuję po kolei i proszę o pomoc, jeśli się nie uda.", "Verific calm ce nu merge, încerc pe rând câte un lucru și cer ajutor dacă nu reușesc.", "أفحص بهدوء ما الخلل، وأجرّب شيئًا واحدًا في كل مرة، وأطلب المساعدة إذا لم أنجح."],
            ["Ik zet het een paar keer uit en aan.", "I switch it off and on a few times.", "Kilka razy je wyłączam i włączam.", "Îl opresc și îl pornesc de câteva ori.", "أُطفئه وأُشغّله عدة مرات."],
            ["Ik vraag meteen iemand anders om het op te lossen.", "I ask someone else to fix it right away.", "Od razu proszę kogoś innego, żeby to naprawił.", "Rog imediat pe altcineva să rezolve problema.", "أطلب فورًا من شخص آخر أن يحلّ المشكلة."],
            ["Ik ga iets anders doen en laat het zo.", "I do something else and leave it as it is.", "Zajmuję się czymś innym i tak to zostawiam.", "Fac altceva și îl las așa.", "أنشغل بشيء آخر وأتركه كما هو."]
        ]),
        ("Communiceren",
        [
            ["Ik laat het erbij en zoek het zelf uit.", "I leave it at that and work it out myself.", "Zostawiam to i sam(a) szukam odpowiedzi.", "O las așa și mă descurc singur(ă).", "أكتفي بذلك وأبحث عن الجواب بنفسي."],
            ["Ik reageer net zo kortaf terug.", "I answer just as curtly.", "Odpowiadam równie oschle.", "Răspund la fel de scurt.", "أردّ عليه بالاقتضاب نفسه."],
            ["Ik vraag rustig of het uitkomt en leg uit waarom ik het wil weten.", "I calmly ask whether this is a good time and explain why I want to know.", "Spokojnie pytam, czy to dobry moment, i wyjaśniam, dlaczego pytam.", "Întreb calm dacă este un moment potrivit și explic de ce vreau să știu.", "أسأله بهدوء إن كان الوقت مناسبًا وأوضح سبب سؤالي."],
            ["Ik wacht even en stel mijn vraag later nog een keer.", "I wait a while and ask my question again later.", "Czekam chwilę i pytam ponownie później.", "Aștept puțin și întreb din nou mai târziu.", "أنتظر قليلًا ثم أعيد سؤالي لاحقًا."]
        ]),
        ("PlannenOrganiseren",
        [
            ["Ik wacht tot iemand zegt wat eerst moet.", "I wait until someone says what comes first.", "Czekam, aż ktoś powie, co jest pierwsze.", "Aștept să spună cineva ce este primul.", "أنتظر حتى يخبرني أحد بما يجب أن أبدأ به."],
            ["Ik vraag wanneer alles klaar moet zijn en maak een volgorde.", "I ask when everything has to be ready and put the jobs in order.", "Pytam o terminy i ustalam kolejność.", "Întreb până când trebuie să fie gata totul și stabilesc o ordine.", "أسأل عن موعد تسليم كل مهمة وأضع ترتيبًا لها."],
            ["Ik begin met de klus die het meeste tijd kost.", "I start with the job that takes the most time.", "Zaczynam od zadania, które zajmie najwięcej czasu.", "Încep cu sarcina care durează cel mai mult.", "أبدأ بالمهمة التي تستغرق وقتًا أطول."],
            ["Ik werk aan alle drie een beetje tegelijk.", "I work on all three a bit at the same time.", "Pracuję po trochu nad wszystkimi trzema naraz.", "Lucrez câte puțin la toate trei în același timp.", "أعمل على المهام الثلاث قليلًا في الوقت نفسه."]
        ]),
        ("Klantgerichtheid",
        [
            ["Ik bied mijn excuses aan en ga verder met mijn werk.", "I apologise and carry on with my work.", "Przepraszam i wracam do pracy.", "Îmi cer scuze și îmi continui treaba.", "أعتذر وأواصل عملي."],
            ["Ik leg uit dat ik er niet over ga.", "I explain that it is not up to me.", "Wyjaśniam, że to nie zależy ode mnie.", "Explic că nu ține de mine.", "أوضح أن الأمر ليس من اختصاصي."],
            ["Ik zeg dat diegene niet bij mij moet zijn en loop door.", "I say they should not come to me and walk on.", "Mówię, że to nie do mnie, i idę dalej.", "Spun că nu la mine trebuie să vină și merg mai departe.", "أقول إن عليه ألا يراجعني أنا وأتابع طريقي."],
            ["Ik luister, laat merken dat ik het begrijp en zoek uit wie wel kan helpen.", "I listen, show that I understand and find out who can help.", "Słucham, okazuję zrozumienie i ustalam, kto może pomóc.", "Ascult, arăt că înțeleg și aflu cine poate ajuta.", "أستمع إليه وأُظهر تفهّمي وأبحث عمّن يستطيع مساعدته."]
        ]),
        ("Initiatief",
        [
            ["Ik pak het op en laat weten dat ik ermee bezig ben.", "I take it on and let others know I am working on it.", "Zabieram się za to i informuję, że się tym zajmuję.", "Mă apuc de el și anunț că mă ocup de asta.", "أتولّى الأمر وأُعلم الآخرين بأنني أعمل عليه."],
            ["Ik wacht tot iemand mij iets vraagt.", "I wait until someone asks me to do something.", "Czekam, aż ktoś mnie o coś poprosi.", "Aștept să mi se ceară ceva.", "أنتظر حتى يطلب مني أحد شيئًا."],
            ["Ik vraag of iemand wil dat ik het doe.", "I ask whether someone wants me to do it.", "Pytam, czy ktoś chce, żebym to zrobił(a).", "Întreb dacă cineva vrea să fac eu asta.", "أسأل إن كان أحد يريدني أن أقوم به."],
            ["Ik zeg tegen iemand anders dat het nog moet gebeuren.", "I tell someone else that it still needs doing.", "Mówię komuś innemu, że trzeba to jeszcze zrobić.", "Îi spun altcuiva că mai trebuie făcut.", "أخبر شخصًا آخر بأن الأمر لا يزال بحاجة إلى إنجاز."]
        ])
    ];
}
