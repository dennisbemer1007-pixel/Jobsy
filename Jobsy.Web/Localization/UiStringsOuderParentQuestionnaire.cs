using Jobsy.Core.Scholen.ParentQuestionnaire;

namespace Jobsy.Web.Localization;

/// <summary>
/// Screen words around the parent questions. Dutch and English come from Core, because the PDFs use the same words.
/// The questions and the comparison itself come from the API in Dutch or English, like the g78 passport.
/// </summary>
public static class UiStringsOuderParentQuestionnaire
{
    private static readonly (string Key, string Pl, string Ro, string Ar)[] Translations =
    [
        ("Ouder.PQ.Invite.Kicker", "Dla rodziców", "Pentru părinți", "للوالدين"),
        ("Ouder.PQ.Invite.Title", "Jak widzisz swoje dziecko?", "Cum îți vezi copilul?", "كيف ترى طفلك؟"),
        ("Ouder.PQ.Invite.Lead",
            "Twoje dziecko odpowiedziało na pytania o sobie. Czy chcesz też odpowiedzieć na kilka pytań o swoim dziecku? Potem zobaczysz, co widzicie tak samo, a co inaczej. Miło o tym razem porozmawiać.",
            "Copilul tău a răspuns la întrebări despre el însuși. Vrei să răspunzi și tu la câteva întrebări despre copilul tău? Apoi vezi ce vedeți la fel și ce vedeți diferit. E frumos să vorbiți despre asta împreună.",
            "أجاب طفلك عن أسئلة عن نفسه. هل تريد أن تجيب أنت أيضًا عن بعض الأسئلة عن طفلك؟ بعدها ترى ما تتفقان عليه وما تختلفان فيه. من الجميل أن تتحدثا عن ذلك معًا."),
        ("Ouder.PQ.Invite.Pill.Count", "{0} krótkich pytań", "{0} de întrebări scurte", "عدد الأسئلة القصيرة: {0}"),
        ("Ouder.PQ.Invite.Pill.NoWrong", "Nie ma dobrych ani złych odpowiedzi", "Nu există răspuns corect sau greșit", "لا توجد إجابة صحيحة أو خاطئة"),
        ("Ouder.PQ.Invite.Pill.Passport", "Paszport się nie zmienia", "Pașaportul rămâne așa cum este", "يبقى الجواز كما هو"),
        ("Ouder.PQ.Invite.Cta", "Zacznij odpowiadać", "Începe întrebările", "ابدأ الأسئلة"),
        ("Ouder.PQ.Continue.Title", "Dobrze ci idzie", "Ești pe drumul cel bun", "أنت تتقدم جيدًا"),
        ("Ouder.PQ.Continue.Lead",
            "Liczba odpowiedzi: {0} z {1}. Twoje odpowiedzi są zapisane.",
            "Răspunsuri date: {0} din {1}. Răspunsurile tale sunt salvate.",
            "عدد الإجابات: {0} من {1}. تم حفظ إجاباتك."),
        ("Ouder.PQ.Continue.Cta", "Dalej", "Continuă", "تابع"),
        ("Ouder.PQ.Done.Cta", "Zobacz, co widzicie", "Vezi ce vedeți amândoi", "شاهد ما تريانه معًا"),

        ("Ouder.PQ.Page.Title", "Pytania o twoim dziecku", "Întrebări despre copilul tău", "أسئلة عن طفلك"),
        ("Ouder.PQ.Progress", "Pytanie {0} z {1}", "Întrebarea {0} din {1}", "السؤال {0} من {1}"),
        ("Ouder.PQ.Reassurance",
            "Nie masz pewności? Wybierz to, co widzisz najczęściej. Twoje odpowiedzi nie zmieniają paszportu dziecka.",
            "Nu ești sigur? Alege ce vezi cel mai des. Răspunsurile tale nu schimbă pașaportul copilului.",
            "لست متأكدًا؟ اختر ما تراه في أغلب الأحيان. إجاباتك لا تغيّر جواز طفلك."),
        ("Ouder.PQ.Nav.Next", "Następne", "Următoarea", "التالي"),
        ("Ouder.PQ.Nav.Finish", "Gotowe", "Gata", "تم"),
        ("Ouder.PQ.Nav.Previous", "Poprzednie", "Înapoi", "السابق"),
        ("Ouder.PQ.Nav.Passport", "Wróć do paszportu", "Înapoi la pașaport", "العودة إلى الجواز"),

        ("Ouder.PQ.Result.Title", "Tak widzicie to razem", "Așa vedeți voi doi", "هكذا تريان الأمر معًا"),
        ("Ouder.PQ.Result.Far", "Tu widzicie to zupełnie inaczej", "Aici vedeți foarte diferit", "هنا تختلف نظرتكما كثيرًا"),
        ("Ouder.PQ.Result.Near", "Tu jest mała różnica", "Aici este o mică diferență", "هنا فرق صغير"),
        ("Ouder.PQ.Result.Same", "To widzicie tak samo", "Asta vedeți la fel", "هذا تتفقان عليه"),
        ("Ouder.PQ.Result.Child", "Twoje dziecko", "Copilul tău", "طفلك"),
        ("Ouder.PQ.Result.Parent", "Ty", "Tu", "أنت"),
        ("Ouder.PQ.Result.Both", "Oboje", "Amândoi", "كلاكما"),
        ("Ouder.PQ.Talk.Label", "Pytanie do rozmowy", "Întrebare de discutat", "سؤال للحديث"),
        ("Ouder.PQ.Talk.Title", "Do wspólnej rozmowy", "De discutat împreună", "للحديث معًا"),
        ("Ouder.PQ.Talk.Lead",
            "Wybierz jedno lub dwa pytania. Najpierw posłuchaj, a potem powiedz, co ty widzisz.",
            "Alege una sau două întrebări. Ascultă mai întâi, apoi spune ce vezi tu.",
            "اختر سؤالًا أو سؤالين. استمع أولًا، ثم قل ما تراه أنت."),
        ("Ouder.PQ.Result.Private",
            "To porównanie widać tylko z kodami twojego dziecka. Nie ma go w paszporcie, który pobiera dziecko i nauczyciel.",
            "Vezi această comparație doar cu codurile copilului tău. Nu apare în pașaportul pe care îl descarcă copilul și profesorul.",
            "ترى هذه المقارنة فقط برموز طفلك. وهي ليست في الجواز الذي ينزّله طفلك أو المعلّم."),
        ("Ouder.PQ.Result.Card", "Karta do rozmowy (PDF)", "Fișă de discuție (PDF)", "بطاقة الحديث (PDF)"),
        ("Ouder.PQ.Result.Edit", "Zmień odpowiedzi", "Schimbă răspunsurile", "تعديل إجاباتي"),
        ("Ouder.PQ.Erase.Open", "Usuń moje odpowiedzi", "Șterge răspunsurile mele", "حذف إجاباتي"),
        ("Ouder.PQ.Erase.Lead",
            "To porównanie też zniknie. Paszport twojego dziecka zostaje.",
            "Dispare și această comparație. Pașaportul copilului tău rămâne.",
            "ستختفي هذه المقارنة أيضًا. ويبقى جواز طفلك."),
        ("Ouder.PQ.Erase.Confirm", "Tak, usuń moje odpowiedzi", "Da, șterge răspunsurile mele", "نعم، احذف إجاباتي"),
    ];

    public static void MergeAll(
        IDictionary<string, string> nl,
        IDictionary<string, string> en,
        IDictionary<string, string> pl,
        IDictionary<string, string> ro,
        IDictionary<string, string> ar)
    {
        foreach (var (key, plText, roText, arText) in Translations)
        {
            nl[key] = ParentQuestionnaireUi.Nl[key];
            en[key] = ParentQuestionnaireUi.En[key];
            pl[key] = plText;
            ro[key] = roText;
            ar[key] = arText;
        }
    }
}
