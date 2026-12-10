using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Core.Scholen.PupilPassport;

public static class ParentPassportAnswersPdfCopy
{
    public static bool IsContrastCopy(PupilQuestionSetDef def)
        => string.Equals(def.ScoringVersion, PupilG78ScoringVersions.V2, StringComparison.Ordinal);

    public static string Get(string key, string? language, PupilQuestionSetDef? def = null)
    {
        if (def is not null && IsContrastCopy(def))
        {
            return PupilVerhaalLocalized.IsEnglish(language) ? ContrastEn(key) : ContrastNl(key);
        }

        return GetLegacy(key, language);
    }

    public static string GetLegacy(string key, string? language)
    {
        if (PupilVerhaalLocalized.IsEnglish(language))
        {
            return key switch
            {
                "Ouder.AnswersPdf.Header" => "TEST ANSWERS",
                "Ouder.AnswersPdf.Intro" =>
                    "These are the answers your child chose during the test. There are no scores or percentages.",
                "Ouder.AnswersPdf.AnswerLabel" => "Chosen answer",
                "Ouder.AnswersPdf.Footer" =>
                    "No grade and no school advice. Lobsy does not store names. Answers are deleted after this school year.",
                _ => Nl(key)
            };
        }

        return Nl(key);
    }

    private static string ContrastNl(string key) => key switch
    {
        "Ouder.AnswersPdf.Header" => "ANTWOORDEN VAN UW KIND",
        "Ouder.AnswersPdf.Intro" =>
            "Bij elke vraag zag uw kind twee zinnen: A en B. Uw kind koos welke zin het beste past. Hieronder ziet u per vraag beide zinnen en wat uw kind koos. Er staan geen scores of percentages bij.",
        "Ouder.AnswersPdf.Scale" =>
            "De keuzes waren: Veel meer A · Een beetje meer A · Allebei even · Een beetje meer B · Veel meer B.",
        "Ouder.AnswersPdf.AnswerLabel" => "Gekozen",
        "Ouder.AnswersPdf.Footer" =>
            "Dit is geen cijfer en geen schooladvies. Lobsy bewaart geen namen. De antwoorden worden na dit schooljaar verwijderd.",
        _ => Nl(key)
    };

    private static string ContrastEn(string key) => key switch
    {
        "Ouder.AnswersPdf.Header" => "YOUR CHILD'S ANSWERS",
        "Ouder.AnswersPdf.Intro" =>
            "Each question showed two sentences: A and B. Your child chose which fit best. Below you see both sentences and what your child chose. There are no scores or percentages.",
        "Ouder.AnswersPdf.Scale" =>
            "Choices were: Much more A · A little more A · Both equally · A little more B · Much more B.",
        "Ouder.AnswersPdf.AnswerLabel" => "Chosen",
        "Ouder.AnswersPdf.Footer" =>
            "This is not a grade or school advice. Lobsy does not store names. Answers are removed after this school year.",
        _ => GetLegacy(key, "en")
    };

    private static string Nl(string key) => key switch
    {
        "Ouder.AnswersPdf.Header" => "TESTANTWOORDEN",
        "Ouder.AnswersPdf.Intro" =>
            "Dit zijn de antwoorden die je kind tijdens de test heeft gekozen. Er staan geen scores of percentages bij.",
        "Ouder.AnswersPdf.AnswerLabel" => "Gekozen antwoord",
        "Ouder.AnswersPdf.Footer" =>
            "Geen cijfer en geen schooladvies. Lobsy bewaart geen namen. Antwoorden worden na dit schooljaar verwijderd.",
        _ => key
    };
}
