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

        UiStringsOuderParentQuestionnaire.MergeAll(nl, en, pl, ro, ar);
    }
}
