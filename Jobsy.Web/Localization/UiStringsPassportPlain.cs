namespace Jobsy.Web.Localization;

/// <summary>Plain candidate paspoort home, its sub-pages and the shared test list (no world metaphors).</summary>
public static class UiStringsPassportPlain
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

        Add("Pp.Welcome.New",
            "Welkom, {0}", "Welcome, {0}", "Witaj, {0}", "Bine ai venit, {0}", "مرحباً، {0}");
        Add("Pp.Welcome.NewNoName",
            "Welkom", "Welcome", "Witaj", "Bine ai venit", "مرحباً");
        Add("Pp.Welcome.NewLead",
            "Fijn dat je er bent. We beginnen rustig, stap voor stap.",
            "Good to have you here. We start calmly, step by step.",
            "Dobrze, że jesteś. Zaczynamy spokojnie, krok po kroku.",
            "Ne bucurăm că ești aici. Începem încet, pas cu pas.",
            "سعداء بوجودك. نبدأ بهدوء، خطوة بخطوة.");
        Add("Pp.Welcome.Back",
            "Welkom terug, {0}", "Welcome back, {0}", "Witaj ponownie, {0}", "Bine ai revenit, {0}", "مرحباً بعودتك، {0}");
        Add("Pp.Welcome.BackNoName",
            "Welkom terug", "Welcome back", "Witaj ponownie", "Bine ai revenit", "مرحباً بعودتك");
        Add("Pp.Welcome.BackLead",
            "Je bent goed bezig. Nog {0} stappen, dan is je paspoort klaar.",
            "You are doing well. {0} more steps and your passport is ready.",
            "Dobrze ci idzie. Jeszcze {0} kroki i twój paszport jest gotowy.",
            "Te descurci bine. Încă {0} pași și pașaportul tău e gata.",
            "أنت تقوم بعمل جيد. بقيت {0} خطوات ويصبح جوازك جاهزاً.");
        Add("Pp.Welcome.BackLeadOne",
            "Je bent goed bezig. Nog 1 stap, dan is je paspoort klaar.",
            "You are doing well. 1 more step and your passport is ready.",
            "Dobrze ci idzie. Jeszcze 1 krok i twój paszport jest gotowy.",
            "Te descurci bine. Încă 1 pas și pașaportul tău e gata.",
            "أنت تقوم بعمل جيد. بقيت خطوة واحدة ويصبح جوازك جاهزاً.");
        Add("Pp.Welcome.DoneLead",
            "Goed gedaan. Je paspoort is klaar.",
            "Well done. Your passport is ready.",
            "Dobra robota. Twój paszport jest gotowy.",
            "Bravo. Pașaportul tău e gata.",
            "أحسنت. جوازك جاهز.");

        Add("Pp.Progress",
            "{0} van {1} stappen klaar", "{0} of {1} steps done", "{0} z {1} kroków gotowe", "{0} din {1} pași gata", "{0} من {1} خطوات مكتملة");
        Add("Pp.Progress.Start",
            "Goed begonnen", "Good start", "Dobry początek", "Început bun", "بداية جيدة");
        Add("Pp.Progress.Half",
            "Je bent halverwege", "You are halfway", "Jesteś w połowie", "Ești la jumătate", "أنت في منتصف الطريق");
        Add("Pp.Progress.Almost",
            "Bijna klaar", "Almost done", "Prawie gotowe", "Aproape gata", "اقتربت من النهاية");
        Add("Pp.Progress.Done",
            "Alles klaar", "All done", "Wszystko gotowe", "Totul gata", "كل شيء جاهز");

        Add("Pp.StepOf",
            "Stap {0} van {1}", "Step {0} of {1}", "Krok {0} z {1}", "Pasul {0} din {1}", "الخطوة {0} من {1}");
        Add("Pp.Cta.First",
            "Stap {0}: {1}", "Step {0}: {1}", "Krok {0}: {1}", "Pasul {0}: {1}", "الخطوة {0}: {1}");
        Add("Pp.Cta.Continue",
            "Ga verder met stap {0}", "Continue with step {0}", "Przejdź do kroku {0}", "Continuă cu pasul {0}", "تابع الخطوة {0}");
        Add("Pp.Checks.NoRightWrong",
            "Geen goed of fout", "No right or wrong", "Nie ma złych odpowiedzi", "Nu există bine sau greșit", "لا توجد إجابة خاطئة");
        Add("Pp.Checks.StopAnytime",
            "Stoppen mag altijd", "You can stop at any time", "Możesz przerwać w każdej chwili", "Te poți opri oricând", "يمكنك التوقف في أي وقت");
        Add("Pp.Checks.Free",
            "Gratis", "Free", "Za darmo", "Gratuit", "مجاناً");

        Add("Pp.Steps.NewTitle",
            "Zo gaat het verder", "What happens next", "Co dalej", "Ce urmează", "ما الذي يأتي بعد ذلك");
        Add("Pp.Steps.NewSub.4",
            "Vier korte stappen. Je ziet steeds wat de volgende stap is.",
            "Four short steps. You always see what the next step is.",
            "Cztery krótkie kroki. Zawsze widzisz, jaki jest następny krok.",
            "Patru pași scurți. Vezi mereu care este pasul următor.",
            "أربع خطوات قصيرة. ترى دائماً ما هي الخطوة التالية.");
        Add("Pp.Steps.NewSub.2",
            "Twee korte stappen. Je ziet steeds wat de volgende stap is.",
            "Two short steps. You always see what the next step is.",
            "Dwa krótkie kroki. Zawsze widzisz, jaki jest następny krok.",
            "Doi pași scurți. Vezi mereu care este pasul următor.",
            "خطوتان قصيرتان. ترى دائماً ما هي الخطوة التالية.");
        Add("Pp.Steps.Title",
            "Jouw stappen", "Your steps", "Twoje kroki", "Pașii tăi", "خطواتك");
        Add("Pp.Steps.Sub",
            "Je kunt elke stap later nog aanpassen.",
            "You can change every step later.",
            "Każdy krok możesz później zmienić.",
            "Poți modifica orice pas mai târziu.",
            "يمكنك تعديل كل خطوة لاحقاً.");
        Add("Pp.Tag.Done",
            "Klaar", "Done", "Gotowe", "Gata", "تم");
        Add("Pp.Tag.Now",
            "Nu", "Now", "Teraz", "Acum", "الآن");
        Add("Pp.Tag.Later",
            "Daarna", "Next", "Potem", "După", "لاحقاً");

        Add("Pp.Step.Test.Title",
            "Doe de korte test", "Take the short test", "Zrób krótki test", "Fă testul scurt", "قم بالاختبار القصير");
        Add("Pp.Step.Test.DoneTitle",
            "Korte test", "Short test", "Krótki test", "Test scurt", "الاختبار القصير");
        Add("Pp.Step.Test.Text",
            "Ontdek hoe jij werkt en wat je leuk vindt.",
            "Find out how you work and what you enjoy.",
            "Odkryj, jak pracujesz i co lubisz.",
            "Află cum lucrezi și ce îți place.",
            "اكتشف كيف تعمل وما الذي تحبه.");
        Add("Pp.Step.Test.Done",
            "Je korte test is klaar.", "Your short test is done.", "Twój krótki test jest gotowy.", "Testul tău scurt este gata.", "اختبارك القصير مكتمل.");
        Add("Pp.Step.Test.Lead",
            "Beantwoord {0} korte vragen over hoe jij werkt en wat je leuk vindt. Daarna zie je hier wat bij je past.",
            "Answer {0} short questions about how you work and what you enjoy. Then you will see here what suits you.",
            "Odpowiedz na {0} krótkich pytań o to, jak pracujesz i co lubisz. Potem zobaczysz tutaj, co do ciebie pasuje.",
            "Răspunde la {0} de întrebări scurte despre cum lucrezi și ce îți place. Apoi vezi aici ce ți se potrivește.",
            "أجب عن {0} سؤالاً قصيراً حول طريقة عملك وما تحبه. بعدها سترى هنا ما يناسبك.");
        Add("Pp.Step.Test.Note",
            "Ongeveer 3 minuten", "About 3 minutes", "Około 3 minut", "Aproximativ 3 minute", "حوالي 3 دقائق");

        Add("Pp.Step.Data.Title",
            "Vul je gegevens aan", "Complete your details", "Uzupełnij swoje dane", "Completează-ți datele", "أكمل بياناتك");
        Add("Pp.Step.Data.Text",
            "Waar je woont, hoeveel uur je wilt werken en hoe je reist.",
            "Where you live, how many hours you want to work and how you travel.",
            "Gdzie mieszkasz, ile godzin chcesz pracować i jak dojeżdżasz.",
            "Unde locuiești, câte ore vrei să lucrezi și cum te deplasezi.",
            "أين تسكن، وكم ساعة تريد أن تعمل، وكيف تتنقل.");
        Add("Pp.Step.Data.DoneText",
            "Waar je woont, je uren en hoe je reist.",
            "Where you live, your hours and how you travel.",
            "Gdzie mieszkasz, twoje godziny i dojazd.",
            "Unde locuiești, orele tale și cum te deplasezi.",
            "مكان سكنك وساعاتك وطريقة تنقلك.");
        Add("Pp.Step.Data.Lead",
            "Vertel waar je woont, hoeveel uur je wilt werken en hoe je reist. Dan zoeken we werk dat bij je past.",
            "Tell us where you live, how many hours you want to work and how you travel. Then we look for work that suits you.",
            "Powiedz, gdzie mieszkasz, ile godzin chcesz pracować i jak dojeżdżasz. Wtedy szukamy pracy, która do ciebie pasuje.",
            "Spune-ne unde locuiești, câte ore vrei să lucrezi și cum te deplasezi. Apoi căutăm muncă potrivită pentru tine.",
            "أخبرنا أين تسكن وكم ساعة تريد أن تعمل وكيف تتنقل. ثم نبحث عن عمل يناسبك.");

        Add("Pp.Step.Match.Title",
            "Bekijk welk werk bij je past", "See which work suits you", "Zobacz, jaka praca do ciebie pasuje", "Vezi ce muncă ți se potrivește", "شاهد العمل الذي يناسبك");
        Add("Pp.Step.Match.Text",
            "Banen die passen bij jouw antwoorden.",
            "Jobs that match your answers.",
            "Oferty pasujące do twoich odpowiedzi.",
            "Joburi potrivite cu răspunsurile tale.",
            "وظائف تناسب إجاباتك.");
        Add("Pp.Step.Match.Lead",
            "Zie welke banen passen bij hoe jij werkt en wat je leuk vindt.",
            "See which jobs suit how you work and what you enjoy.",
            "Zobacz, które oferty pasują do tego, jak pracujesz i co lubisz.",
            "Vezi ce joburi se potrivesc cu felul în care lucrezi și cu ce îți place.",
            "شاهد الوظائف التي تناسب طريقة عملك وما تحبه.");
        Add("Pp.Step.Match.Note",
            "Jouw uitslag staat al klaar", "Your result is ready", "Twój wynik jest gotowy", "Rezultatul tău este gata", "نتيجتك جاهزة");

        Add("Pp.Step.Apply.Title",
            "Zoek een baan en solliciteer", "Find a job and apply", "Znajdź pracę i aplikuj", "Găsește un job și aplică", "ابحث عن وظيفة وقدّم طلبك");
        Add("Pp.Step.Apply.Text",
            "Op de banenkaart, dicht bij jou in de buurt.",
            "On the job map, close to where you live.",
            "Na mapie ofert, blisko ciebie.",
            "Pe harta joburilor, aproape de tine.",
            "على خريطة الوظائف، بالقرب منك.");
        Add("Pp.Step.Apply.Lead",
            "Kijk op de banenkaart welke banen er dicht bij jou zijn en solliciteer.",
            "Look at the job map to see which jobs are close to you, and apply.",
            "Sprawdź na mapie ofert, jakie oferty są blisko ciebie, i aplikuj.",
            "Uită-te pe harta joburilor ce joburi sunt aproape de tine și aplică.",
            "انظر في خريطة الوظائف إلى الوظائف القريبة منك وقدّم طلبك.");

        Add("Pp.Done.Kicker",
            "Alle stappen klaar", "All steps done", "Wszystkie kroki gotowe", "Toți pașii sunt gata", "كل الخطوات مكتملة");
        Add("Pp.Done.Title",
            "Je paspoort is klaar", "Your passport is ready", "Twój paszport jest gotowy", "Pașaportul tău e gata", "جوازك جاهز");
        Add("Pp.Done.Lead",
            "Goed gedaan! Bekijk je sollicitaties of zoek nog meer banen.",
            "Well done! See your applications or look for more jobs.",
            "Dobra robota! Zobacz swoje aplikacje lub szukaj kolejnych ofert.",
            "Bravo! Vezi candidaturile tale sau caută mai multe joburi.",
            "أحسنت! شاهد طلباتك أو ابحث عن وظائف أخرى.");
        Add("Pp.Done.Cta",
            "Bekijk je sollicitaties", "See your applications", "Zobacz swoje aplikacje", "Vezi candidaturile tale", "شاهد طلباتك");

        Add("Pp.Results.Title",
            "Dit kwam uit je korte test", "What your short test showed", "Wynik twojego krótkiego testu", "Ce a arătat testul tău scurt", "ما أظهره اختبارك القصير");
        Add("Pp.Results.Sub",
            "Uit je korte test. Alleen jij ziet dit.",
            "From your short test. Only you can see this.",
            "Z twojego krótkiego testu. Tylko ty to widzisz.",
            "Din testul tău scurt. Doar tu vezi asta.",
            "من اختبارك القصير. أنت فقط ترى هذا.");
        Add("Pp.Results.Work",
            "Hoe je werkt", "How you work", "Jak pracujesz", "Cum lucrezi", "كيف تعمل");
        Add("Pp.Results.Likes",
            "Wat je leuk vindt", "What you enjoy", "Co lubisz", "Ce îți place", "ما تحبه");
        Add("Pp.Results.Home",
            "Hier voel je je thuis", "Where you feel at home", "Tu czujesz się dobrze", "Aici te simți ca acasă", "هنا تشعر بالراحة");
        Add("Pp.Results.Values",
            "Wat je belangrijk vindt", "What matters to you", "Co jest dla ciebie ważne", "Ce este important pentru tine", "ما يهمك");
        Add("Pp.Results.AllTests",
            "Bekijk al je tests", "See all your tests", "Zobacz wszystkie testy", "Vezi toate testele", "شاهد كل اختباراتك");

        Add("Pp.Card.NotFilled",
            "Nog niet ingevuld", "Not filled in yet", "Jeszcze nie wypełniono", "Necompletat încă", "لم يُملأ بعد");
        Add("Pp.Card.Fill",
            "Gegevens invullen", "Fill in details", "Uzupełnij dane", "Completează datele", "أدخل البيانات");
        Add("Pp.Card.Edit",
            "Gegevens aanpassen", "Edit details", "Zmień dane", "Modifică datele", "عدّل البيانات");
        Add("Pp.Card.Pdf",
            "Paspoort (PDF)", "Passport (PDF)", "Paszport (PDF)", "Pașaport (PDF)", "الجواز (PDF)");
        Add("Pp.Privacy.Strong",
            "Alleen jij ziet je paspoort.", "Only you can see your passport.", "Tylko ty widzisz swój paszport.", "Doar tu îți vezi pașaportul.", "أنت فقط ترى جوازك.");
        Add("Pp.Privacy.Rest",
            "Jij kiest wat je deelt met een werkgever.",
            "You choose what you share with an employer.",
            "Ty decydujesz, co udostępniasz pracodawcy.",
            "Tu alegi ce împărtășești cu un angajator.",
            "أنت تختار ما تشاركه مع صاحب العمل.");

        Add("Pp.Links.Aria",
            "Meer in je paspoort", "More in your passport", "Więcej w paszporcie", "Mai mult în pașaport", "المزيد في جوازك");
        Add("Pp.Links.Tests",
            "Mijn tests", "My tests", "Moje testy", "Testele mele", "اختباراتي");
        Add("Pp.Links.Proof",
            "Bewijzen en cv", "Proof and CV", "Dowody i CV", "Dovezi și CV", "الإثباتات والسيرة الذاتية");
        Add("Pp.Links.Fit",
            "Past deze baan bij mij?", "Does this job suit me?", "Czy ta praca do mnie pasuje?", "Mi se potrivește acest job?", "هل تناسبني هذه الوظيفة؟");

        Add("Pp.Back",
            "Terug naar je paspoort", "Back to your passport", "Wróć do paszportu", "Înapoi la pașaport", "العودة إلى جوازك");
        Add("Pp.Title.Dna",
            "Wie ik ben", "Who I am", "Kim jestem", "Cine sunt", "من أنا");
        Add("Pp.Title.Data",
            "Mijn gegevens", "My details", "Moje dane", "Datele mele", "بياناتي");

        Add("Tl.Status.Done",
            "Klaar", "Done", "Gotowe", "Gata", "تم");
        Add("Tl.Status.Busy",
            "{0} van {1} vragen", "{0} of {1} questions", "{0} z {1} pytań", "{0} din {1} întrebări", "{0} من {1} أسئلة");
        Add("Tl.Status.Todo",
            "Nog niet gedaan", "Not done yet", "Jeszcze nie zrobione", "Încă nefăcut", "لم يُنجز بعد");
        Add("Tl.Action.Start",
            "Start", "Start", "Start", "Start", "ابدأ");
        Add("Tl.Action.Continue",
            "Ga verder", "Continue", "Kontynuuj", "Continuă", "تابع");
        Add("Tl.Action.Result",
            "Bekijk uitslag", "See result", "Zobacz wynik", "Vezi rezultatul", "شاهد النتيجة");
        Add("Tl.Action.More",
            "Meer vragen", "More questions", "Więcej pytań", "Mai multe întrebări", "مزيد من الأسئلة");
        Add("Tl.Page.Title",
            "Jouw tests", "Your tests", "Twoje testy", "Testele tale", "اختباراتك");
        Add("Tl.Page.Lead",
            "Hier zie je al je tests. Je kunt altijd verder waar je was.",
            "Here you see all your tests. You can always continue where you left off.",
            "Tutaj widzisz wszystkie swoje testy. Zawsze możesz wrócić tam, gdzie skończyłeś.",
            "Aici vezi toate testele tale. Poți continua oricând de unde ai rămas.",
            "هنا ترى كل اختباراتك. يمكنك دائماً المتابعة من حيث توقفت.");
        Add("Tl.Shed.Title",
            "Goed gedaan", "Well done", "Dobra robota", "Bravo", "أحسنت");
        Add("Tl.Shed.ToTests",
            "Naar je tests", "Go to your tests", "Przejdź do testów", "Mergi la teste", "اذهب إلى اختباراتك");
        Add("Tl.Page.Passport",
            "Naar je paspoort", "Go to your passport", "Przejdź do paszportu", "Mergi la pașaport", "اذهب إلى جوازك");
    }
}
