namespace Jobsy.Core.Scholen.ParentQuestionnaire;

/// <summary>
/// Screen and PDF words around the parent questions. Dutch and English, like the g78 passport itself; other languages
/// read the Dutch text here. The web catalog adds its own Polish, Romanian and Arabic screen words.
/// </summary>
public static class ParentQuestionnaireUi
{
    private static readonly (string Key, string Nl, string En)[] Copy =
    [
        ("Ouder.PQ.Invite.Kicker", "Voor ouders", "For parents"),
        ("Ouder.PQ.Invite.Title", "Hoe zie jij jouw kind?", "How do you see your child?"),
        ("Ouder.PQ.Invite.Lead",
            "Jouw kind heeft vragen over zichzelf beantwoord. Wil jij er ook een aantal over je kind beantwoorden? Daarna zie je wat jullie hetzelfde zien, en waar jullie anders kijken. Leuk om samen over te praten.",
            "Your child answered questions about itself. Will you answer a few about your child too? Then you see what you both see the same way, and where you see things differently. Nice to talk about together."),
        ("Ouder.PQ.Invite.Pill.Count", "{0} korte vragen", "{0} short questions"),
        ("Ouder.PQ.Invite.Pill.NoWrong", "Geen goed of fout", "No right or wrong"),
        ("Ouder.PQ.Invite.Pill.Passport", "Het paspoort blijft zoals het is", "The passport stays as it is"),
        ("Ouder.PQ.Invite.Cta", "Begin met de vragen", "Start the questions"),
        ("Ouder.PQ.Continue.Title", "Je bent al goed op weg", "You are well on your way"),
        ("Ouder.PQ.Continue.Lead", "Je hebt {0} van de {1} vragen beantwoord. Je antwoorden zijn bewaard.", "You answered {0} of the {1} questions. Your answers are saved."),
        ("Ouder.PQ.Continue.Cta", "Ga verder", "Continue"),
        ("Ouder.PQ.Done.Cta", "Bekijk wat jullie zien", "See what you both see"),

        ("Ouder.PQ.Theme.Personality", "Zo is jouw kind", "What your child is like"),
        ("Ouder.PQ.Theme.Interests", "Wat jouw kind leuk vindt", "What your child enjoys"),
        ("Ouder.PQ.Theme.Skills", "Wat jouw kind vaak doet", "What your child often does"),
        ("Ouder.PQ.Theme.Work", "Hoe jouw kind graag werkt", "How your child likes to work"),

        ("Ouder.PQ.Page.Title", "Vragen over jouw kind", "Questions about your child"),
        ("Ouder.PQ.Progress", "Vraag {0} van {1}", "Question {0} of {1}"),
        ("Ouder.PQ.Lead.Sides", "Kies wat het best past.", "Choose what fits best."),
        ("Ouder.PQ.Lead.Fun", "Hoe leuk vindt jouw kind dit, denk je?", "How much fun does your child find this, do you think?"),
        ("Ouder.PQ.Lead.Often", "Hoe vaak zie jij dit bij jouw kind?", "How often do you see this in your child?"),
        ("Ouder.PQ.Answer.Sides.1", "Helemaal A", "Completely A"),
        ("Ouder.PQ.Answer.Sides.2", "Meer A dan B", "More A than B"),
        ("Ouder.PQ.Answer.Sides.3", "Allebei evenveel", "Both the same"),
        ("Ouder.PQ.Answer.Sides.4", "Meer B dan A", "More B than A"),
        ("Ouder.PQ.Answer.Sides.5", "Helemaal B", "Completely B"),
        ("Ouder.PQ.Answer.Fun.1", "Helemaal niet leuk", "No fun at all"),
        ("Ouder.PQ.Answer.Fun.2", "Niet zo leuk", "Not much fun"),
        ("Ouder.PQ.Answer.Fun.3", "Wel oké", "Okay"),
        ("Ouder.PQ.Answer.Fun.4", "Leuk", "Fun"),
        ("Ouder.PQ.Answer.Fun.5", "Superleuk", "Super fun"),
        ("Ouder.PQ.Answer.Often.1", "Bijna nooit", "Almost never"),
        ("Ouder.PQ.Answer.Often.2", "Af en toe", "Now and then"),
        ("Ouder.PQ.Answer.Often.3", "Soms", "Sometimes"),
        ("Ouder.PQ.Answer.Often.4", "Vaak", "Often"),
        ("Ouder.PQ.Answer.Often.5", "Bijna altijd", "Almost always"),
        ("Ouder.PQ.Reassurance",
            "Twijfel je? Kies wat je het vaakst ziet. Het paspoort van jouw kind verandert niet door jouw antwoorden.",
            "Not sure? Choose what you see most often. Your answers do not change your child's passport."),
        ("Ouder.PQ.Nav.Next", "Volgende", "Next"),
        ("Ouder.PQ.Nav.Finish", "Klaar", "Done"),
        ("Ouder.PQ.Nav.Previous", "Vorige", "Previous"),
        ("Ouder.PQ.Nav.Passport", "Terug naar het paspoort", "Back to the passport"),

        ("Ouder.PQ.Result.Title", "Zo zien jullie het samen", "How you both see it"),
        ("Ouder.PQ.Result.Headline.All", "Jullie zien alle {1} dingen hetzelfde", "You see all {1} things the same way"),
        ("Ouder.PQ.Result.Headline.Some", "Jullie zien {0} van de {1} dingen hetzelfde", "You see {0} of the {1} things the same way"),
        ("Ouder.PQ.Result.Headline.One", "Jullie zien 1 van de {1} dingen hetzelfde", "You see 1 of the {1} things the same way"),
        ("Ouder.PQ.Result.Headline.None", "Jullie kijken allebei met je eigen ogen", "You each look with your own eyes"),
        ("Ouder.PQ.Result.Lead",
            "Geen van jullie heeft het fout. Jij ziet wat je kind doet, en je kind weet hoe het voelt. Kijken jullie ergens anders naar? Dan staat er een vraag bij om samen over te praten.",
            "Neither of you is wrong. You see what your child does, and your child knows how it feels. Do you see something differently? Then there is a question to talk about together."),
        ("Ouder.PQ.Result.Lead.All",
            "Wat jij ziet, is ook wat je kind zelf zegt. Mooi om dat eens tegen elkaar te zeggen.",
            "What you see is also what your child says. Nice to tell each other that."),
        ("Ouder.PQ.Result.Far", "Hier kijken jullie echt anders", "Here you see things very differently"),
        ("Ouder.PQ.Result.Near", "Hier zit een klein verschil", "Here is a small difference"),
        ("Ouder.PQ.Result.Same", "Dit zien jullie hetzelfde", "This you see the same way"),
        ("Ouder.PQ.Result.Child", "Je kind", "Your child"),
        ("Ouder.PQ.Result.Parent", "Jij", "You"),
        ("Ouder.PQ.Result.Both", "Jullie allebei", "Both of you"),
        ("Ouder.PQ.Talk.Label", "Vraag voor aan tafel", "Question for the table"),
        ("Ouder.PQ.Talk.Title", "Om samen over te praten", "To talk about together"),
        ("Ouder.PQ.Talk.Lead", "Kies er één of twee uit. Luister eerst, en vertel daarna wat jij ziet.", "Pick one or two. Listen first, and then tell what you see."),
        ("Ouder.PQ.Talk.Closing", "Welk verschil had jij niet verwacht?", "Which difference did you not expect?"),
        ("Ouder.PQ.Talk.Closing.All", "Wat wil jij mij nog vertellen dat niet in je paspoort staat?", "What else would you like to tell me that is not in your passport?"),
        ("Ouder.PQ.Result.Private",
            "Deze vergelijking zie je alleen met de codes van jouw kind. In het paspoort dat je kind en de leraar downloaden, staat hij niet.",
            "You only see this comparison with your child's codes. It is not in the passport that your child and the teacher download."),
        ("Ouder.PQ.Result.Card", "Gesprekskaart (pdf)", "Conversation card (PDF)"),
        ("Ouder.PQ.Result.Edit", "Antwoorden aanpassen", "Change my answers"),
        ("Ouder.PQ.Erase.Open", "Mijn antwoorden wissen", "Delete my answers"),
        ("Ouder.PQ.Erase.Lead", "Dan is ook deze vergelijking weg. Het paspoort van jouw kind blijft.", "This comparison will be gone too. Your child's passport stays."),
        ("Ouder.PQ.Erase.Confirm", "Ja, wis mijn antwoorden", "Yes, delete my answers"),

        ("Ouder.PQ.Pdf.Kicker", "OUDER EN KIND", "PARENT AND CHILD"),
        ("Ouder.PQ.Pdf.Card.Title", "Gesprekskaart", "Conversation card"),
    ];

    public static readonly IReadOnlyDictionary<string, string> Nl = Copy.ToDictionary(c => c.Key, c => c.Nl, StringComparer.Ordinal);
    public static readonly IReadOnlyDictionary<string, string> En = Copy.ToDictionary(c => c.Key, c => c.En, StringComparer.Ordinal);

    public static string Get(string key, string? language)
        => (PupilVerhaalLocalized.IsEnglish(language) ? En : Nl)[key];
}
