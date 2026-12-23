namespace Jobsy.Web.Localization;

/// <summary>Personality module: ten statements per Big Five factor, in round order (see AssessmentModuleCatalog).</summary>
internal static class UiStringsModulePersonality
{
    /// <summary>Rounds 3, 5, 6, 8 and 10 describe the other end of the factor.</summary>
    internal static readonly (string Scale, string[][] Items)[] Bank =
    [
        ("Openness",
        [
            ["Ik ben nieuwsgierig naar dingen die ik nog niet ken.", "I am curious about things I do not know yet.", "Ciekawią mnie rzeczy, których jeszcze nie znam.", "Sunt curios(oasă) în privința lucrurilor pe care nu le cunosc încă.", "لديّ فضول تجاه الأشياء التي لا أعرفها بعد."],
            ["Ik bedenk vaak nieuwe ideeën.", "I often come up with new ideas.", "Często wpadam na nowe pomysły.", "Îmi vin des idei noi.", "كثيرًا ما تخطر لي أفكار جديدة."],
            ["Ik doe dingen het liefst zoals ik ze altijd doe.", "I prefer doing things the way I always do them.", "Najchętniej robię rzeczy tak jak zawsze.", "Prefer să fac lucrurile așa cum le fac mereu.", "أفضّل أن أفعل الأشياء كما أفعلها دائمًا."],
            ["Ik denk graag na over lastige vragen.", "I enjoy thinking about difficult questions.", "Lubię zastanawiać się nad trudnymi pytaniami.", "Îmi place să mă gândesc la întrebări dificile.", "أحب التفكير في الأسئلة الصعبة."],
            ["Ik heb weinig met kunst, muziek of verhalen.", "Art, music or stories do not do much for me.", "Sztuka, muzyka i opowieści niewiele dla mnie znaczą.", "Arta, muzica sau poveștile nu îmi spun mare lucru.", "لا يعنيني الفن أو الموسيقى أو القصص كثيرًا."],
            ["Ik vind het vermoeiend om over ingewikkelde ideeën te praten.", "I find it tiring to talk about complicated ideas.", "Męczą mnie rozmowy o skomplikowanych ideach.", "Mă obosește să vorbesc despre idei complicate.", "يُتعبني الحديث عن الأفكار المعقّدة."],
            ["Ik kijk graag op een andere manier naar iets bekends.", "I like looking at something familiar in a different way.", "Lubię patrzeć na znane rzeczy z innej strony.", "Îmi place să privesc altfel un lucru cunoscut.", "أحب أن أنظر إلى الأشياء المألوفة بطريقة مختلفة."],
            ["Ik heb weinig fantasie.", "I do not have much imagination.", "Mam niewiele wyobraźni.", "Nu am prea multă imaginație.", "خيالي محدود."],
            ["Ik word blij van iets nieuws leren, ook als het niet hoeft.", "Learning something new makes me happy, even when I do not have to.", "Cieszy mnie uczenie się czegoś nowego, nawet gdy nie muszę.", "Mă bucură să învăț ceva nou, chiar și când nu trebuie.", "يسعدني تعلّم شيء جديد حتى عندما لا يكون ذلك مطلوبًا."],
            ["Ik ga onbekende dingen liever uit de weg.", "I would rather avoid things I do not know.", "Wolę omijać to, czego nie znam.", "Prefer să evit lucrurile necunoscute.", "أفضّل تجنّب الأشياء غير المألوفة."]
        ]),
        ("Conscientiousness",
        [
            ["Ik maak af waar ik aan begin.", "I finish what I start.", "Kończę to, co zaczynam.", "Duc la capăt ce încep.", "أُنهي ما أبدأ به."],
            ["Ik houd mijn spullen graag op orde.", "I like to keep my things in order.", "Lubię mieć porządek w swoich rzeczach.", "Îmi place să-mi țin lucrurile în ordine.", "أحب أن أُبقي أغراضي مرتّبة."],
            ["Ik stel vervelende klusjes vaak uit.", "I often put off boring chores.", "Często odkładam nudne zadania na później.", "Amân des treburile plictisitoare.", "كثيرًا ما أؤجّل المهام المملّة."],
            ["Ik werk graag volgens een plan.", "I like to work with a plan.", "Lubię działać według planu.", "Îmi place să lucrez după un plan.", "أحب العمل وفق خطة."],
            ["Ik vergeet geregeld wat ik nog moest doen.", "I regularly forget what I still had to do.", "Zdarza mi się regularnie zapominać, co jeszcze trzeba zrobić.", "Uit adesea ce mai aveam de făcut.", "أنسى بانتظام ما كان عليّ فعله."],
            ["Ik laat mijn spullen vaak slingeren.", "I often leave my things lying around.", "Często zostawiam swoje rzeczy byle gdzie.", "Îmi las des lucrurile împrăștiate.", "كثيرًا ما أترك أغراضي مبعثرة."],
            ["Ik let goed op details.", "I pay close attention to details.", "Zwracam dużą uwagę na szczegóły.", "Sunt atent(ă) la detalii.", "أنتبه جيدًا إلى التفاصيل."],
            ["Ik begin vaak zonder na te denken over de volgorde.", "I often start without thinking about the order of things.", "Często zaczynam bez zastanowienia się nad kolejnością.", "Încep des fără să mă gândesc la ordinea lucrurilor.", "كثيرًا ما أبدأ دون التفكير في ترتيب الخطوات."],
            ["Mensen kunnen erop rekenen dat ik doe wat ik zeg.", "People can count on me to do what I say.", "Ludzie mogą liczyć na to, że robię to, co mówię.", "Oamenii se pot baza că fac ce spun.", "يمكن للناس الاعتماد على أنني أفعل ما أقول."],
            ["Ik laat werk soms liggen als ik er geen zin in heb.", "I sometimes leave work undone when I do not feel like it.", "Czasem zostawiam pracę, gdy nie mam na nią ochoty.", "Uneori las treaba nefăcută când nu am chef.", "أترك العمل أحيانًا عندما لا أرغب في القيام به."]
        ]),
        ("Extraversion",
        [
            ["Ik krijg energie van mensen om me heen.", "Having people around me gives me energy.", "Ludzie wokół dodają mi energii.", "Oamenii din jurul meu îmi dau energie.", "وجود الناس من حولي يمنحني طاقة."],
            ["Ik begin makkelijk een gesprek met iemand die ik niet ken.", "I easily start a conversation with someone I do not know.", "Łatwo zaczynam rozmowę z kimś nieznajomym.", "Încep ușor o discuție cu cineva pe care nu îl cunosc.", "أبدأ الحديث بسهولة مع شخص لا أعرفه."],
            ["Ik houd me in een groep liever op de achtergrond.", "In a group I prefer to stay in the background.", "W grupie wolę trzymać się z tyłu.", "Într-un grup prefer să rămân în fundal.", "أفضّل البقاء في الخلفية عندما أكون ضمن مجموعة."],
            ["Ik zeg in een groep makkelijk wat ik denk.", "I find it easy to say what I think in a group.", "W grupie łatwo mówię, co myślę.", "Îmi este ușor să spun ce gândesc într-un grup.", "أقول ما أفكّر فيه بسهولة أمام المجموعة."],
            ["Na een dag vol mensen ben ik leeg.", "After a day full of people I am drained.", "Po dniu pełnym ludzi czuję się bez sił.", "După o zi plină de oameni mă simt epuizat(ă).", "أشعر بالاستنزاف بعد يوم مليء بالناس."],
            ["Ik ben liever alleen dan in een groep.", "I would rather be alone than in a group.", "Wolę być samemu niż w grupie.", "Prefer să fiu singur(ă) decât într-un grup.", "أفضّل أن أكون وحدي بدلًا من أن أكون في مجموعة."],
            ["Ik breng graag leven in de groep.", "I like to liven up the group.", "Lubię ożywiać towarzystwo.", "Îmi place să animez grupul.", "أحب أن أضفي الحيوية على المجموعة."],
            ["Ik praat weinig als er veel mensen bij zijn.", "I do not say much when there are many people around.", "Mało mówię, gdy jest dużo ludzi.", "Vorbesc puțin când sunt mulți oameni.", "أتكلّم قليلًا عندما يكون هناك كثير من الناس."],
            ["Ik neem in gezelschap graag het woord.", "I like to speak up in company.", "W towarzystwie chętnie zabieram głos.", "În compania altora îmi place să iau cuvântul.", "أحب أن آخذ زمام الحديث بين الآخرين."],
            ["Ik wacht liever tot anderen naar mij toe komen.", "I would rather wait until others come to me.", "Wolę poczekać, aż inni podejdą do mnie.", "Prefer să aștept până vin alții la mine.", "أفضّل أن أنتظر حتى يأتي الآخرون إليّ."]
        ]),
        ("Agreeableness",
        [
            ["Ik leef mee met wat anderen meemaken.", "I feel for what others are going through.", "Przejmuję się tym, co przeżywają inni.", "Îmi pasă de ceea ce trăiesc ceilalți.", "أتعاطف مع ما يمرّ به الآخرون."],
            ["Ik ga er meestal van uit dat mensen het goed bedoelen.", "I usually assume that people mean well.", "Zwykle zakładam, że ludzie mają dobre intencje.", "De obicei presupun că oamenii au intenții bune.", "أفترض عادةً أن نوايا الناس حسنة."],
            ["Ik zeg wat ik vind, ook als het iemand kwetst.", "I say what I think, even if it hurts someone.", "Mówię, co myślę, nawet jeśli to kogoś rani.", "Spun ce cred, chiar dacă rănește pe cineva.", "أقول رأيي حتى لو جرح ذلك أحدًا."],
            ["Ik maak graag tijd voor een ander.", "I gladly make time for someone else.", "Chętnie znajduję czas dla innych.", "Îmi fac cu plăcere timp pentru altcineva.", "يسرّني أن أخصّص وقتًا للآخرين."],
            ["Problemen van anderen laten mij vrij koud.", "Other people's problems leave me rather cold.", "Problemy innych mało mnie obchodzą.", "Problemele altora mă lasă destul de rece.", "لا تؤثر فيّ مشكلات الآخرين كثيرًا."],
            ["Ik wil in een discussie vooral mijn gelijk halen.", "In a discussion I mainly want to be right.", "W dyskusji zależy mi głównie na tym, by mieć rację.", "Într-o discuție vreau mai ales să am dreptate.", "في النقاش، أهمّ شيء عندي أن أُثبت أنني على حق."],
            ["Ik houd rekening met hoe iets op een ander overkomt.", "I consider how something comes across to someone else.", "Biorę pod uwagę, jak coś odbierze druga osoba.", "Țin cont de felul în care un lucru este perceput de altcineva.", "أراعي كيف يبدو الأمر للشخص الآخر."],
            ["Ik ben snel achterdochtig.", "I am quick to be suspicious.", "Szybko robię się podejrzliwy(-a).", "Devin repede suspicios(oasă).", "أصبح شكّاكًا بسرعة."],
            ["Ik vind het fijn als iedereen zich prettig voelt.", "I like it when everyone feels comfortable.", "Lubię, gdy wszyscy czują się dobrze.", "Îmi place când toată lumea se simte bine.", "يسعدني أن يشعر الجميع بالراحة."],
            ["Ik denk eerst aan mezelf en dan pas aan een ander.", "I think of myself first and only then of others.", "Najpierw myślę o sobie, a dopiero potem o innych.", "Mă gândesc întâi la mine și abia apoi la alții.", "أفكّر في نفسي أولًا ثم في الآخرين."]
        ]),
        ("EmotionalStability",
        [
            ["Ik blijf rustig als er iets misgaat.", "I stay calm when something goes wrong.", "Zachowuję spokój, gdy coś idzie nie tak.", "Rămân calm(ă) când ceva merge prost.", "أبقى هادئًا عندما يحدث خطأ ما."],
            ["Ik kan tegenslag snel achter me laten.", "I can quickly put a setback behind me.", "Szybko zostawiam niepowodzenia za sobą.", "Pot trece repede peste un eșec.", "أستطيع تجاوز النكسات بسرعة."],
            ["Ik maak me snel zorgen.", "I worry easily.", "Łatwo się martwię.", "Îmi fac ușor griji.", "أقلق بسهولة."],
            ["Ik voel me meestal ontspannen.", "I feel relaxed most of the time.", "Zwykle czuję się odprężony(-a).", "De obicei mă simt relaxat(ă).", "أشعر بالاسترخاء في معظم الأوقات."],
            ["Mijn stemming wisselt vaak.", "My mood changes often.", "Mój nastrój często się zmienia.", "Dispoziția mea se schimbă des.", "يتقلّب مزاجي كثيرًا."],
            ["Kleine dingen kunnen mij erg van slag maken.", "Small things can really upset me.", "Drobiazgi potrafią mocno wytrącić mnie z równowagi.", "Lucrurile mărunte mă pot tulbura mult.", "يمكن لأشياء صغيرة أن تزعجني كثيرًا."],
            ["Ik houd het hoofd koel als het spannend wordt.", "I keep a cool head when things get tense.", "Zachowuję zimną krew, gdy robi się nerwowo.", "Îmi păstrez sângele rece când situația devine tensionată.", "أحافظ على هدوئي عندما تتوتّر الأمور."],
            ["Ik lig wakker van dingen die fout kunnen gaan.", "I lie awake over things that could go wrong.", "Nie śpię, myśląc o tym, co może pójść źle.", "Nu dorm gândindu-mă la ce ar putea merge prost.", "أبقى مستيقظًا أفكّر في أمور قد تسوء."],
            ["Ik kan goed omgaan met onzekerheid.", "I cope well with uncertainty.", "Dobrze radzę sobie z niepewnością.", "Fac față bine incertitudinii.", "أتعامل جيدًا مع عدم اليقين."],
            ["Ik raak snel geïrriteerd.", "I get irritated quickly.", "Szybko się irytuję.", "Mă enervez repede.", "أنزعج بسرعة."]
        ])
    ];
}
