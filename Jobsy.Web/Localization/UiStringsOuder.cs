namespace Jobsy.Web.Localization;

public static class UiStringsOuder
{
    public static void MergeAll(
        IDictionary<string, string> nl,
        IDictionary<string, string> en,
        IDictionary<string, string> pl,
        IDictionary<string, string> ro,
        IDictionary<string, string> ar)
    {
        void Add(string key, string nlText, string enText, string plText, string roText, string arText)
        {
            nl[key] = nlText;
            en[key] = enText;
            pl[key] = plText;
            ro[key] = roText;
            ar[key] = arText;
        }

        Add("Ouder.Seo.Title",
            "Leerlingpaspoort voor ouders",
            "Pupil passport for parents",
            "Paszport ucznia dla rodziców",
            "Pașaport elev pentru părinți",
            "جواز التلميذ للوالدين");

        Add("Ouder.Page.Title",
            "Leerlingpaspoort bekijken",
            "View the pupil passport",
            "Zobacz paszport ucznia",
            "Vezi pașaportul elevului",
            "عرض جواز التلميذ");

        Add("Ouder.Page.Lead",
            "Vul de leerlingcode en de oudercode in die u van school kreeg. U ziet daarna het paspoort alleen om te lezen.",
            "Enter the pupil code and parent code you received from school. You can then read the passport.",
            "Wpisz kod ucznia i kod rodzica od szkoły. Potem możesz tylko przeczytać paszport.",
            "Introdu codul de elev și codul pentru părinți de la școală. Apoi poți doar citi pașaportul.",
            "أدخل رمز التلميذ ورمز الوالدين من المدرسة. بعدها يمكنك قراءة الجواز فقط.");

        Add("Ouder.Form.PupilCode",
            "Leerlingcode",
            "Pupil code",
            "Kod ucznia",
            "Cod elev",
            "رمز التلميذ");

        Add("Ouder.Form.PupilCode.Hint",
            "Deze code gebruikt uw kind in de klas.",
            "Your child uses this code in class.",
            "To kod, którego dziecko używa w klasie.",
            "Copilul folosește acest cod la clasă.",
            "يستخدم طفلك هذا الرمز في الصف.");

        Add("Ouder.Form.ParentCode",
            "Oudercode",
            "Parent code",
            "Kod rodzica",
            "Cod pentru părinți",
            "رمز الوالدين");

        Add("Ouder.Form.ParentCode.Hint",
            "Deze code staat op het ouderstrookje dat u van school kreeg.",
            "This code is on the parent slip you received from school.",
            "Ten kod jest na pasku dla rodziców od szkoły.",
            "Acest cod este pe foaia pentru părinți de la școală.",
            "هذا الرمز على ورقة الوالدين من المدرسة.");

        Add("Ouder.Form.Submit",
            "Bekijk het paspoort",
            "View the passport",
            "Zobacz paszport",
            "Vezi pașaportul",
            "عرض الجواز");

        Add("Ouder.Error.Invalid",
            "Deze codes kloppen niet of horen niet bij elkaar. Kijk ze nog eens goed na. Lukt het niet? Vraag de leraar van uw kind om hulp.",
            "These codes do not match or do not belong together. Check them again. Still stuck? Ask your child's teacher for help.",
            "Te kody nie pasują lub nie należą do siebie. Sprawdź je ponownie. Nie idzie? Poproś nauczyciela dziecka o pomoc.",
            "Codurile nu se potrivesc sau nu aparțin aceluiași copil. Verifică-le din nou. Nu merge? Cere ajutor profesorului.",
            "الرموز غير صحيحة أو لا تنتمي لنفس الطفل. راجعها. إن لم ينجح، اطلب مساعدة المعلّم.");

        Add("Ouder.Error.Cooldown",
            "Even wachten en opnieuw proberen.",
            "Please wait a moment and try again.",
            "Poczekaj chwilę i spróbuj ponownie.",
            "Așteaptă puțin și încearcă din nou.",
            "انتظر لحظة وحاول مرة أخرى.");

        Add("Ouder.Error.Retry", "Probeer het opnieuw.", "Please try again.", "Spróbuj ponownie.", "Încearcă din nou.", "حاول مرة أخرى.");

        Add("Ouder.Error.Staff",
            "Log eerst uit als medewerker of kandidaat.",
            "Sign out as staff or candidate first.",
            "Wyloguj się najpierw jako pracownik lub kandydat.",
            "Deconectează-te mai întâi ca personal sau candidat.",
            "سجّل الخروج أولاً كموظف أو مرشح.");

        Add("Ouder.Error.Expired",
            "Je sessie is verlopen. Vul de code opnieuw in.",
            "Your session has expired. Enter the code again.",
            "Sesja wygasła. Wpisz kod ponownie.",
            "Sesiunea a expirat. Introdu codul din nou.",
            "انتهت الجلسة. أدخل الرمز مرة أخرى.");

        Add("Ouder.Passport.Pdf", "Paspoort (pdf)", "Passport (PDF)", "Paszport (PDF)", "Pașaport (PDF)", "الجواز (PDF)");
        Add("Ouder.Answers.Pdf", "Antwoorden (pdf)", "Answers (PDF)", "Odpowiedzi (PDF)", "Răspunsuri (PDF)", "الإجابات (PDF)");
        Add("Ouder.Downloads.Aria", "Downloads", "Downloads", "Pobrania", "Descărcări", "التنزيلات");
        Add("Ouder.Passport.OtherCode", "Andere code", "Different code", "Inny kod", "Alt cod", "رمز آخر");

        Add("Ouder.FeatureDisabled",
            "Deze pagina is nu niet beschikbaar.",
            "This page is not available right now.",
            "Ta strona nie jest teraz dostępna.",
            "Această pagină nu este disponibilă acum.",
            "هذه الصفحة غير متاحة الآن.");

        Add("Ouder.Questionnaire.ChildFallback", "je kind", "your child", "twoje dziecko", "copilul tău", "طفلك");
        Add("Ouder.Questionnaire.Invite.Kicker", "Nieuw · voor ouders", "New · for parents", "Nowe · dla rodziców", "Nou · pentru părinți", "جديد · للوالدين");
        Add("Ouder.Questionnaire.Invite.Title", "Hoe goed ken je {name}? Vul zelf 20 vragen in", "How well do you know {name}? Answer 20 questions", "Jak dobrze znasz {name}? Odpowiedz na 20 pytań", "Cât de bine o cunoști pe {name}? Răspunde la 20 de întrebări", "ما مدى معرفتك بـ{name}؟ أجب على 20 سؤالاً");
        Add("Ouder.Questionnaire.Invite.Lead", "Beantwoord 20 echte vragen die {name} ook heeft gekregen. Daarna zie je in gewone taal waar jullie hetzelfde denken, waar jullie anders kijken, en krijg je mooie vragen voor een gesprek aan tafel.", "Answer the same 20 real questions your child got. Then see, in plain language, where you agree, where you see things differently, and get conversation starters for the table.", "Odpowiedz na te same 20 pytań co dziecko. Zobacz gdzie się zgadzacie i gdzie patrzycie inaczej.", "Răspunde la aceleași 20 de întrebări ca copilul. Vezi unde sunteți de acord și unde priviți diferit.", "أجب على نفس 20 سؤالاً. ثم ترى أين تتفقون وأين تختلفون.");
        Add("Ouder.Questionnaire.Invite.Pill.Questions", "20 vragen · ± 5 minuten", "20 questions · ± 5 minutes", "20 pytań · ± 5 minut", "20 întrebări · ± 5 minute", "20 سؤالاً · ± 5 دقائق");
        Add("Ouder.Questionnaire.Invite.Pill.Passport", "Paspoort van je kind blijft hetzelfde", "Your child's passport stays the same", "Paszport dziecka się nie zmienia", "Pașaportul copilului rămâne la fel", "جواز الطفل يبقى كما هو");
        Add("Ouder.Questionnaire.Invite.Pill.NoWrong", "Geen goed of fout", "No right or wrong", "Bez dobrego ani złego", "Fără bine sau rău", "لا صواب ولا خطأ");
        Add("Ouder.Questionnaire.Invite.Start", "Start de 20 vragen", "Start the 20 questions", "Zacznij 20 pytań", "Începe cele 20 de întrebări", "ابدأ الـ20 سؤالاً");
        Add("Ouder.Questionnaire.Invite.ViewResult", "Bekijk jullie uitkomst", "View your outcome", "Zobacz wynik", "Vezi rezultatul", "اعرض النتيجة");
        Add("Ouder.Questionnaire.BackToPassport", "Terug naar paspoort", "Back to passport", "Wróć do paszportu", "Înapoi la pașaport", "العودة إلى الجواز");
        Add("Ouder.Questionnaire.Flow.Title", "Oudervragenlijst voor {name}", "Parent questionnaire for {name}", "Kwestionariusz dla {name}", "Chestionar pentru {name}", "استبيان لـ{name}");
        Add("Ouder.Questionnaire.Result.Title", "Uitkomst oudervragenlijst · {name}", "Parent questionnaire result · {name}", "Wynik kwestionariusza · {name}", "Rezultat chestionar · {name}", "نتيجة الاستبيان · {name}");
        Add("Ouder.Questionnaire.Progress", "Vraag {current} van {total}", "Question {current} of {total}", "Pytanie {current} z {total}", "Întrebarea {current} din {total}", "سؤال {current} من {total}");
        Add("Ouder.Questionnaire.SituationPrefix", "Stel je voor:", "Imagine:", "Wyobraź sobie:", "Imaginează-ți:", "تخيّل:");
        Add("Ouder.Questionnaire.Scale.Lead", "Kies wat het dichtst bij jouw beeld van je kind ligt:", "Choose what is closest to how you see your child:", "Wybierz, co najlepiej pasuje do Twojego obrazu dziecka:", "Alege ce se potrivește cel mai bine cu imaginea ta despre copil:", "اختر الأقرب لصورتك عن طفلك:");
        Add("Ouder.Questionnaire.Reassure", "Goed om te weten: je kind kreeg precies deze vraag ook. Jouw antwoorden veranderen niets aan het eigen paspoort van je kind.", "Your child got exactly this question too. Your answers do not change your child's passport.", "Dziecko dostało to samo pytanie. Twoje odpowiedzi nie zmieniają paszportu dziecka.", "Copilul a primit aceeași întrebare. Răspunsurile tale nu schimbă pașaportul copilului.", "طفلك حصل على نفس السؤال. إجاباتك لا تغيّر جوازه.");
        Add("Ouder.Questionnaire.Prev", "Vorige vraag", "Previous question", "Poprzednie pytanie", "Întrebarea anterioară", "السؤال السابق");
        Add("Ouder.Questionnaire.Next", "Volgende vraag", "Next question", "Następne pytanie", "Următoarea întrebare", "السؤال التالي");
        Add("Ouder.Questionnaire.Finish", "Naar de uitkomst", "See the outcome", "Do wyniku", "La rezultat", "إلى النتيجة");
        Add("Ouder.Questionnaire.Restart", "Opnieuw invullen", "Fill in again", "Wypełnij ponownie", "Completează din nou", "املأ من جديد");
        Add("Ouder.Questionnaire.Result.Kicker", "Jullie uitkomst · Samen in gesprek", "Your outcome · Talk together", "Wasz wynik · Rozmowa", "Rezultatul vostru · Discuție", "نتيجتكم · حوار");
        Add("Ouder.Questionnaire.Result.Of", "van", "of", "z", "din", "من");
        Add("Ouder.Questionnaire.Result.Same", "Hier dachten jullie hetzelfde", "Here you thought the same", "Tu myśleliście tak samo", "Aici ați gândit la fel", "هنا فكرتم بنفس الطريقة");
        Add("Ouder.Questionnaire.Result.Different", "Hier kijken jullie anders naar", "Here you see things differently", "Tu patrzycie inaczej", "Aici priviți diferit", "هنا تنظرون بشكل مختلف");
        Add("Ouder.Questionnaire.Result.Agreements.Badge", "Overeenkomsten", "Agreements", "Zgodności", "Acorduri", "اتفاقات");
        Add("Ouder.Questionnaire.Result.Agreements.Title", "Hier ken je je kind heel goed", "Here you know your child very well", "Tu dobrze znasz dziecko", "Aici îți cunoști foarte bine copilul", "هنا تعرف طفلك جيداً");
        Add("Ouder.Questionnaire.Result.Agreements.Lead", "Op deze vragen kozen jij en je kind dezelfde kant.", "On these questions you and your child chose the same side.", "Przy tych pytaniach wybraliście tę samą stronę.", "La aceste întrebări ați ales aceeași parte.", "في هذه الأسئلة اخترتم الجهة نفسها.");
        Add("Ouder.Questionnaire.Result.Differences.Badge", "Verschil in beleving", "Difference in perception", "Różnica w odczuciu", "Diferență de percepție", "اختلاف في الإحساس");
        Add("Ouder.Questionnaire.Result.Differences.Title", "Hier kijken jullie anders naar", "Here you see things differently", "Tu patrzycie inaczej", "Aici priviți diferit", "هنا تنظرون بشكل مختلف");
        Add("Ouder.Questionnaire.Result.Differences.Lead", "Geen goed of fout - soms merk je thuis iets anders dan hoe je kind het zelf voelt.", "No right or wrong - sometimes you notice something different at home than your child feels.", "Bez dobrego ani złego - czasem w domu widzisz coś innego.", "Fără bine sau rău - uneori acasă observi altceva decât simte copilul.", "لا صواب ولا خطأ - أحياناً تلاحظ في البيت شيئاً مختلفاً.");
        Add("Ouder.Questionnaire.Result.ChildChoice", "Wat je kind koos", "What your child chose", "Wybór dziecka", "Ce a ales copilul", "ما اختاره طفلك");
        Add("Ouder.Questionnaire.Result.ParentChoice", "Wat jij koos", "What you chose", "Twój wybór", "Ce ai ales tu", "ما اخترته أنت");
        Add("Ouder.Questionnaire.Result.Talk.Badge", "Samen praten", "Talk together", "Rozmowa", "Discuție", "حوار");
        Add("Ouder.Questionnaire.Result.Talk.Title", "Mooie vragen voor aan tafel", "Nice questions for the table", "Pytania przy stole", "Întrebări la masă", "أسئلة على المائدة");
        Add("Ouder.Questionnaire.Result.Talk.Lead", "Kies er één of twee uit die vandaag goed voelen - gewoon om nieuwsgierig te zijn.", "Pick one or two that feel right today - just to be curious.", "Wybierz jedno lub dwa pytania na dziś.", "Alege una sau două pentru azi.", "اختر سؤالاً أو سؤالين لليوم.");
        Add("Ouder.Questionnaire.Result.KeepBold", "Het paspoort van je kind blijft precies hetzelfde.", "Your child's passport stays exactly the same.", "Paszport dziecka pozostaje taki sam.", "Pașaportul copilului rămâne neschimbat.", "جواز طفلك يبقى كما هو.");
        Add("Ouder.Questionnaire.Result.Keep", "Deze vergelijking is alleen voor jullie samen om over te praten. Je kind blijft altijd zelf eigenaar van het eigen profiel.", "This comparison is only for you to talk about together. Your child always owns their own profile.", "To porównanie jest tylko do rozmowy. Dziecko jest właścicielem profilu.", "Comparația e doar pentru dialog. Copilul își păstrează profilul.", "هذه المقارنة للحوار فقط. طفلك يملك ملفه.");
        Add("Ouder.Questionnaire.Result.Pdf", "Gesprekskaart (pdf)", "Conversation card (PDF)", "Karta rozmowy (PDF)", "Card conversație (PDF)", "بطاقة حوار (PDF)");
    }
}
