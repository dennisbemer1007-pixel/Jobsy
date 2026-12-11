using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jobsy.Core.Admin;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Scholen;

/// <summary>Static Dutch ouderbrief templates — one letter per test type.</summary>
public static class OuderbriefTemplate
{
    public const string Groep78Intro =
        """
        Beste ouder(s)/verzorger(s),

        Op school gaan we werken met Lobsy. Dat is een online ontdekkingsreis. Uw kind ontdekt wat het leuk vindt, wat het belangrijk vindt en welke beroepen daarbij kunnen passen. {regel}

        Belangrijk:
        • Lobsy bewaart geen namen. Iedere leerling krijgt een code van school. Alleen de school weet welke code bij welke naam hoort.
        • Er is geen kunstmatige intelligentie op de gegevens van uw kind. Er zijn geen vacatures, geen reclame en geen contact met werkgevers.
        • De school is verantwoordelijk voor de gegevens (verwerkingsverantwoordelijke). Lobsy verwerkt de gegevens in opdracht van de school (verwerker).
        • Wie ziet wat?
          – Uw kind ziet zijn eigen uitkomst. Daarin staan geen cijfers of percentages.
          – U ziet thuis het paspoort en de antwoorden van uw eigen kind. Daarvoor heeft u de leerlingcode én de oudercode nodig. Die staan op het ouderstrookje dat u van school krijgt.
          – De leraar van de klas ziet per code de voortgang en de uitkomst. Daarbij ziet de leraar ook hoe goed een beroep past, in procenten.
          – De schoolbeheerder ziet per code alleen of de test klaar is. Uitkomsten ziet de schoolbeheerder alleen als totaal per klas, vanaf 5 afgeronde tests.
        • De gegevens van uw kind worden na het schooljaar automatisch verwijderd (standaard op 31 juli). Anonieme totalen vanaf 5 leerlingen kunnen voor rapportage bewaard blijven.

        Bezwaar: wilt u niet dat uw kind meedoet, of wilt u de gegevens laten verwijderen? Neem dan contact op met school. De school kan de code van uw kind direct laten verwijderen.

        Met vriendelijke groet,
        Schoolleiding
        """;

    public const string VoIntro =
        """
        Beste ouder(s)/verzorger(s),

        Op school gaan we met Lobsy werken: een digitale ontdekkingstocht waarmee leerlingen hun interesses, drijfveren en een mogelijke droombaan verkennen. De vragenlijst bestaat uit 100 korte vragen en wordt in twee lesdelen gemaakt.

        Belangrijk:
        • Lobsy bewaart geen namen. Iedere leerling krijgt een code van school. Alleen de school weet welke code bij welke naam hoort.
        • Er is geen kunstmatige intelligentie op de gegevens van uw kind. Er zijn geen vacatures, geen reclame en geen contact met werkgevers.
        • De school is verantwoordelijk voor de gegevens (verwerkingsverantwoordelijke). Lobsy verwerkt de gegevens in opdracht van de school (verwerker).
        • Wie ziet wat?
          – Uw kind ziet zijn eigen uitkomst. Daarin staan geen cijfers of percentages.
          – U ziet thuis het paspoort en de antwoorden van uw eigen kind. Daarvoor heeft u de leerlingcode én de oudercode nodig. Die staan op het ouderstrookje dat u van school krijgt.
          – De leraar van de klas ziet per code de voortgang en de uitkomst. Daarbij ziet de leraar ook hoe goed een beroep past, in procenten.
          – De schoolbeheerder ziet per code alleen of de test klaar is. Uitkomsten ziet de schoolbeheerder alleen als totaal per klas, vanaf 5 afgeronde tests.
        • De gegevens van uw kind worden na het schooljaar automatisch verwijderd (standaard op 31 juli). Anonieme totalen vanaf 5 leerlingen kunnen voor rapportage bewaard blijven.

        Bezwaar: wilt u niet dat uw kind meedoet, of wilt u de gegevens laten verwijderen? Neem dan contact op met school. De school kan de code van uw kind direct laten verwijderen.

        Met vriendelijke groet,
        Schoolleiding
        """;

    public static string BuildGroep78CountLine(int itemCount)
        => itemCount <= 60
            ? $"Uw kind beantwoordt 60 korte vragen. Dat duurt {PupilSessionDuration.Groep78}."
            : "Uw kind beantwoordt 80 korte vragen. Dat duurt ongeveer 45 tot 60 minuten.";

    /// <summary>Count line for default g78-2 item count (tests).</summary>
    public static string Groep78CountLine => BuildGroep78CountLine(60);

    public const string VoCountLine =
        "De vragenlijst bestaat uit 100 korte vragen en wordt in " + PupilSessionDuration.VoLetter + " gemaakt.";

    public static string For(PupilQuestionSet set, int groep78ItemCount = 60)
        => set == PupilQuestionSet.Groep78
            ? Groep78Intro.Replace("{regel}", BuildGroep78CountLine(groep78ItemCount), StringComparison.Ordinal)
            : VoIntro;

    /// <summary>Legacy alias — VO letter. Prefer <see cref="For"/>.</summary>
    public static string DutchText => For(PupilQuestionSet.Vo);
}
