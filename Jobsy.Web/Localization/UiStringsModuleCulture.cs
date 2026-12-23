namespace Jobsy.Web.Localization;

/// <summary>
/// Culture module: six work-environment preferences with two poles. Only the environment is asked about,
/// never the person. Rounds 2, 4 and 6 describe the first pole.
/// </summary>
internal static class UiStringsModuleCulture
{
    internal static readonly (string Scale, string[][] Items)[] Bank =
    [
        ("StructureAutonomy",
        [
            ["Een werkplek waar je zelf bepaalt hoe je je werk aanpakt.", "A workplace where you decide how to do your work.", "Miejsce pracy, w którym sam(a) decydujesz, jak pracować.", "Un loc de muncă în care decizi singur(ă) cum lucrezi.", "مكان عمل تقرّر فيه بنفسك كيف تؤدي عملك."],
            ["Een werkplek met duidelijke regels en vaste werkwijzen.", "A workplace with clear rules and fixed procedures.", "Miejsce pracy z jasnymi zasadami i stałymi procedurami.", "Un loc de muncă cu reguli clare și proceduri fixe.", "مكان عمل فيه قواعد واضحة وطرق عمل ثابتة."],
            ["Een leidinggevende die je vrij laat zolang het werk goed gaat.", "A manager who gives you freedom as long as the work goes well.", "Szef, który daje swobodę, dopóki praca idzie dobrze.", "Un șef care îți lasă libertate cât timp treaba merge bine.", "مدير يترك لك الحرية ما دام العمل يسير جيدًا."],
            ["Elke dag precies weten wat er van je wordt verwacht.", "Knowing exactly what is expected of you every day.", "Codziennie dokładnie wiedzieć, czego się od ciebie oczekuje.", "Să știi în fiecare zi exact ce se așteaptă de la tine.", "أن تعرف كل يوم بالضبط ما هو المتوقّع منك."],
            ["Zelf je werktijden en volgorde kunnen kiezen.", "Being able to choose your own hours and order of work.", "Możliwość wyboru godzin i kolejności pracy.", "Să îți poți alege singur(ă) programul și ordinea sarcinilor.", "أن تختار بنفسك أوقات عملك وترتيب مهامك."],
            ["Iemand die regelmatig meekijkt of je het goed doet.", "Someone who regularly checks whether you are doing it right.", "Ktoś, kto regularnie sprawdza, czy robisz to dobrze.", "Cineva care verifică regulat dacă faci bine.", "شخص يتابع بانتظام ما إذا كنت تعمل بشكل صحيح."]
        ]),
        ("IndividualTeam",
        [
            ["De hele dag samenwerken met een vast team.", "Working with a regular team all day.", "Cały dzień pracy w stałym zespole.", "Să lucrezi toată ziua cu o echipă stabilă.", "العمل طوال اليوم مع فريق ثابت."],
            ["Een eigen taak waar je alleen aan kunt werken.", "A task of your own that you can work on alone.", "Własne zadanie, nad którym możesz pracować sam(a).", "O sarcină a ta la care poți lucra singur(ă).", "مهمة خاصة بك يمكنك العمل عليها وحدك."],
            ["Samen verantwoordelijk zijn voor het resultaat.", "Being responsible for the result together.", "Wspólna odpowiedzialność za wynik.", "Să fiți responsabili împreună pentru rezultat.", "أن تتحمّلوا مسؤولية النتيجة معًا."],
            ["Je werk doen zonder dat je steeds hoeft te overleggen.", "Doing your work without having to consult all the time.", "Praca bez ciągłych uzgodnień.", "Să îți faci treaba fără să fie nevoie să te consulți mereu.", "أن تؤدي عملك دون الحاجة إلى التشاور باستمرار."],
            ["Collega's bij wie je de hele dag even kunt binnenlopen.", "Colleagues you can drop in on throughout the day.", "Współpracownicy, do których w każdej chwili można zajrzeć.", "Colegi la care poți trece oricând în timpul zilei.", "زملاء يمكنك المرور عليهم في أي وقت من اليوم."],
            ["Beoordeeld worden op wat je zelf hebt gedaan.", "Being judged on what you did yourself.", "Ocena za to, co zrobiłeś(-aś) samodzielnie.", "Să fii evaluat(ă) pentru ce ai făcut tu.", "أن يتم تقييمك على ما أنجزته بنفسك."]
        ]),
        ("StabilityInnovation",
        [
            ["Een werkplek waar vaak iets nieuws wordt uitgeprobeerd.", "A workplace where new things are often tried out.", "Miejsce pracy, w którym często próbuje się nowych rzeczy.", "Un loc de muncă unde se încearcă des lucruri noi.", "مكان عمل تُجرَّب فيه أشياء جديدة باستمرار."],
            ["Een bedrijf waar het werk al jaren op dezelfde manier gaat.", "A company where the work has been done the same way for years.", "Firma, w której od lat pracuje się tak samo.", "O firmă în care se lucrează la fel de ani de zile.", "شركة يسير فيها العمل بالطريقة نفسها منذ سنوات."],
            ["Nieuwe manieren van werken mogen bedenken.", "Being allowed to think up new ways of working.", "Możliwość wymyślania nowych sposobów pracy.", "Să ai voie să propui moduri noi de lucru.", "أن يُسمح لك بابتكار طرق عمل جديدة."],
            ["Werk dat er volgend jaar nog hetzelfde uitziet.", "Work that will still look the same next year.", "Praca, która za rok będzie wyglądać tak samo.", "O muncă ce va arăta la fel și anul viitor.", "عمل سيبدو كما هو في العام المقبل."],
            ["Een plek waar je fouten mag maken als je iets nieuws probeert.", "A place where you may make mistakes when you try something new.", "Miejsce, gdzie można popełniać błędy, próbując czegoś nowego.", "Un loc unde poți greși când încerci ceva nou.", "مكان يُسمح لك فيه بالخطأ عندما تجرّب شيئًا جديدًا."],
            ["Werken met methodes die zich al bewezen hebben.", "Working with methods that have proven themselves.", "Praca sprawdzonymi metodami.", "Să lucrezi cu metode deja verificate.", "العمل بأساليب أثبتت نجاحها."]
        ]),
        ("ResultRelation",
        [
            ["Een werkplek waar tijd is om te vragen hoe het met je gaat.", "A workplace where there is time to ask how you are doing.", "Miejsce pracy, gdzie jest czas zapytać, co u ciebie słychać.", "Un loc de muncă unde este timp să te întrebe cineva ce mai faci.", "مكان عمل يتّسع فيه الوقت للسؤال عن حالك."],
            ["Een werkplek waar het behalen van doelen vooropstaat.", "A workplace where reaching targets comes first.", "Miejsce pracy, w którym najważniejsze są cele.", "Un loc de muncă unde atingerea obiectivelor este pe primul loc.", "مكان عمل يأتي فيه تحقيق الأهداف أولًا."],
            ["Collega's die elkaar ook na het werk kennen.", "Colleagues who also know each other outside work.", "Współpracownicy, którzy znają się też poza pracą.", "Colegi care se cunosc și în afara serviciului.", "زملاء يعرف بعضهم بعضًا خارج العمل أيضًا."],
            ["Duidelijke cijfers waaraan je ziet hoe goed je presteert.", "Clear figures that show how well you perform.", "Jasne liczby pokazujące, jak dobrze ci idzie.", "Cifre clare care arată cât de bine te descurci.", "أرقام واضحة تُظهر مدى جودة أدائك."],
            ["Een leidinggevende die eerst naar je luistert en dan pas naar de planning kijkt.", "A manager who listens to you first and only then looks at the schedule.", "Szef, który najpierw słucha, a dopiero potem patrzy na plan.", "Un șef care te ascultă întâi și abia apoi se uită la planificare.", "مدير يستمع إليك أولًا ثم ينظر إلى الجدول."],
            ["Een beloning als je meer haalt dan is afgesproken.", "A reward when you achieve more than agreed.", "Nagroda, gdy osiągniesz więcej, niż ustalono.", "O recompensă când realizezi mai mult decât s-a stabilit.", "مكافأة عندما تحقّق أكثر مما تم الاتفاق عليه."]
        ]),
        ("HierarchyEquality",
        [
            ["Een werkplek waar iedereen mag meebeslissen.", "A workplace where everyone has a say in decisions.", "Miejsce pracy, w którym każdy może współdecydować.", "Un loc de muncă unde toți pot lua parte la decizii.", "مكان عمل يشارك فيه الجميع في اتخاذ القرار."],
            ["Een werkplek waar duidelijk is wie de baas is.", "A workplace where it is clear who is in charge.", "Miejsce pracy, w którym wiadomo, kto rządzi.", "Un loc de muncă unde este clar cine conduce.", "مكان عمل يكون واضحًا فيه من هو المسؤول."],
            ["De directeur gewoon bij de voornaam noemen.", "Simply calling the director by their first name.", "Zwracanie się do dyrektora po prostu po imieniu.", "Să îi spui directorului pur și simplu pe numele mic.", "أن تنادي المدير باسمه الأول ببساطة."],
            ["Vaste functies waarin ieder zijn eigen bevoegdheden heeft.", "Fixed positions in which everyone has their own authority.", "Stałe stanowiska z jasno określonymi uprawnieniami.", "Funcții fixe, în care fiecare are propriile competențe de decizie.", "وظائف محدّدة لكل شخص فيها صلاحياته الخاصة."],
            ["Je leidinggevende openlijk kunnen tegenspreken.", "Being able to openly disagree with your manager.", "Możliwość otwartego sprzeciwienia się szefowi.", "Să îți poți contrazice deschis șeful.", "أن تستطيع مخالفة مديرك في الرأي علنًا."],
            ["Belangrijke keuzes worden door de leiding gemaakt.", "Important choices are made by management.", "Ważne decyzje podejmuje kierownictwo.", "Deciziile importante sunt luate de conducere.", "تتّخذ الإدارة القرارات المهمة."]
        ]),
        ("CalmPace",
        [
            ["Een werkplek waar altijd reuring is.", "A workplace that is always buzzing.", "Miejsce pracy, w którym zawsze coś się dzieje.", "Un loc de muncă unde mereu se întâmplă ceva.", "مكان عمل يعجّ بالحركة دائمًا."],
            ["Een rustige werkplek waar je je kunt concentreren.", "A quiet workplace where you can concentrate.", "Spokojne miejsce pracy, w którym można się skupić.", "Un loc de muncă liniștit unde te poți concentra.", "مكان عمل هادئ يمكنك التركيز فيه."],
            ["Veel verschillende dingen op één dag doen.", "Doing many different things in one day.", "Robienie wielu różnych rzeczy jednego dnia.", "Să faci multe lucruri diferite într-o singură zi.", "القيام بأشياء كثيرة ومختلفة في يوم واحد."],
            ["Genoeg tijd om één taak goed af te maken.", "Enough time to finish one task properly.", "Wystarczająco dużo czasu, by dobrze skończyć jedno zadanie.", "Timp suficient pentru a termina bine o sarcină.", "وقت كافٍ لإنهاء مهمة واحدة على نحو جيد."],
            ["Werk waarbij je snel moet schakelen.", "Work in which you have to switch quickly.", "Praca, w której trzeba szybko się przestawiać.", "O muncă în care trebuie să treci repede de la una la alta.", "عمل يتطلّب منك التنقّل بسرعة بين المهام."],
            ["Een vast ritme zonder veel onverwachte dingen.", "A steady rhythm without many surprises.", "Stały rytm bez wielu niespodzianek.", "Un ritm constant, fără multe surprize.", "إيقاع ثابت دون كثير من المفاجآت."]
        ])
    ];
}
