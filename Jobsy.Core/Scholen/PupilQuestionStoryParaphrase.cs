using System.Text.RegularExpressions;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>Turns a answered G78 Likert stem into a short je/jij clause (no invented facts).</summary>
public static class PupilQuestionStoryParaphrase
{
    private static readonly HashSet<int> NegativeStems =
    [
        9011, 9012, 9013, 9014, 9015, 9057
    ];

    public static int EffectiveScore(int answer, bool reverse)
        => reverse ? 6 - answer : answer;

    /// <summary>g78-2: fact clause for the chosen pole (1–2 = A, 4–5 = B). Returns null at 3 (neutral).</summary>
    public static (string Text, int EffectiveScore, string Category)? ContrastChosenFact(
        PupilQuestion q,
        int raw,
        string language = "nl")
    {
        if (!q.IsContrast || raw is < 1 or > 5 || raw == 3)
        {
            return null;
        }

        if (PupilVerhaalLocalized.IsEnglish(language))
        {
            return null;
        }

        var towardB = raw >= 4;
        var eff = towardB ? PupilG78ContrastLikertScorer.TowardB(raw) : PupilG78ContrastLikertScorer.TowardA(raw);
        if (eff < 4)
        {
            return null;
        }

        if (!TryContrastJeForm(q.Id, towardB, out var je))
        {
            return null;
        }

        var text = PolishJeForm(je);
        var category = PupilG78ContrastPoleSupport.StrengthCategory(q, towardB) ?? string.Empty;
        return (text, eff, category);
    }

    /// <summary>Clause when the pupil strongly agreed with the measured trait (effective ≥ 4).</summary>
    public static string? StrongAgreeClause(int itemId, bool reverse, int answer, string language = "nl")
    {
        if (answer is < 1 or > 5)
        {
            return null;
        }

        if (EffectiveScore(answer, reverse) < 4)
        {
            return null;
        }

        return PupilVerhaalLocalized.IsEnglish(language)
            ? null
            : ClauseNl(itemId, reverse, answer);
    }

    /// <summary>Clause when the pupil clearly disagreed (effective ≤ 2).</summary>
    public static string? StrongDisagreeClause(int itemId, bool reverse, int answer, string language = "nl")
    {
        if (answer is < 1 or > 5)
        {
            return null;
        }

        if (EffectiveScore(answer, reverse) > 2)
        {
            return null;
        }

        return PupilVerhaalLocalized.IsEnglish(language)
            ? null
            : DisagreeClauseNl(itemId, reverse, answer);
    }

    private static bool TryContrastJeForm(int itemId, bool towardB, out string je)
    {
        if (PupilQuestionBankJeFormsG78V3.TryGet(itemId, towardB, out je!))
        {
            return true;
        }

        return PupilQuestionBankJeFormsG78V2.TryGet(itemId, towardB, out je!);
    }

    private static string? ClauseNl(int itemId, bool reverse, int answer)
    {
        var stem = ResolveStem(itemId);
        if (stem.StartsWith("LeerlingQ.", StringComparison.Ordinal))
        {
            return null;
        }

        var agrees = answer >= 4;
        var negative = NegativeStems.Contains(itemId);
        if (reverse)
        {
            negative = !negative;
        }

        if (negative)
        {
            return agrees ? PositiveOpposite(itemId, stem) : AgreeJe(itemId, stem);
        }

        return agrees ? AgreeJe(itemId, stem) : SoftOpposite(itemId, stem);
    }

    private static string? DisagreeClauseNl(int itemId, bool reverse, int answer)
    {
        var stem = ResolveStem(itemId);
        if (stem.StartsWith("LeerlingQ.", StringComparison.Ordinal))
        {
            return null;
        }

        var disagrees = answer <= 2;
        if (!disagrees)
        {
            return null;
        }

        var negative = NegativeStems.Contains(itemId);
        if (reverse)
        {
            negative = !negative;
        }

        return negative ? PositiveOpposite(itemId, stem) : SoftOpposite(itemId, stem);
    }

    private static string AgreeJe(int itemId, string stem)
        => PupilG78QuestionJeForms.ForItem(itemId) ?? ToJeForm(stem);

    public static string ToJeForm(string stem)
    {
        var s = stem.Trim().TrimEnd('.');
        if (s.StartsWith("Ik ", StringComparison.Ordinal))
        {
            s = "Je " + s[3..];
        }

        s = s.Replace(" ik ", " je ", StringComparison.Ordinal);
        s = s.Replace("op mijn gemak", "op je gemak", StringComparison.Ordinal);
        s = s.Replace(" mijn ", " jouw ", StringComparison.Ordinal);
        s = s.Replace(" mij ", " jou ", StringComparison.Ordinal);
        s = s.Replace(" me ", " je ", StringComparison.Ordinal);
        s = s.Replace(" mezelf", " jezelf", StringComparison.Ordinal);
        s = s.Replace(" om me heen", " om je heen", StringComparison.Ordinal);
        s = s.Replace(" voel me ", " voel je ", StringComparison.Ordinal);
        s = s.Replace("Ik ", "Je ", StringComparison.Ordinal);
        s = FixJeVerb(s);
        s = s.Replace(" die ik ken", " die je kent", StringComparison.Ordinal);
        s = s.Replace(" die je ken", " die je kent", StringComparison.Ordinal);
        s = NormalizeHeelBelangrijk(s);
        if (!s.EndsWith('.'))
        {
            s += ".";
        }

        return s;
    }

    private static string NormalizeHeelBelangrijk(string s)
    {
        var m = Regex.Match(s, @"^Je vindt (.+) heel belangrijk\.?$");
        if (!m.Success)
        {
            return s;
        }

        var topic = m.Groups[1].Value.Trim();
        if (topic.StartsWith("vrijheid om ", StringComparison.Ordinal))
        {
            topic = topic["vrijheid om ".Length..];
        }

        return $"Je vindt het heel belangrijk om {topic}.";
    }

    private static string SoftOpposite(int itemId, string stem)
    {
        var je = AgreeJe(itemId, stem).Trim().TrimEnd('.');
        if (je.StartsWith("Je ", StringComparison.Ordinal))
        {
            je = "je " + je[3..];
        }

        return $"Dit zei je minder vaak over jezelf: {je}.";
    }

    private static string? PositiveOpposite(int itemId, string stem)
        => ItemPositiveOpposite.TryGetValue(itemId, out var t) ? t : DefaultOpposite(stem);

    private static string DefaultOpposite(string stem)
    {
        var je = ToJeForm(stem).TrimEnd('.');
        return $"Juist hier zie je het anders: {je.ToLowerInvariant()}.";
    }

    private static string FixJeVerb(string s)
    {
        return s
            .Replace("Je help ", "Je helpt ", StringComparison.Ordinal)
            .Replace("Je maak ", "Je maakt ", StringComparison.Ordinal)
            .Replace("Je vind ", "Je vindt ", StringComparison.Ordinal)
            .Replace("Je houd ", "Je houdt ", StringComparison.Ordinal)
            .Replace("Je werk ", "Je werkt ", StringComparison.Ordinal)
            .Replace("Je zoek ", "Je zoekt ", StringComparison.Ordinal)
            .Replace("Je neem ", "Je neemt ", StringComparison.Ordinal)
            .Replace("Je deel ", "Je deelt ", StringComparison.Ordinal)
            .Replace("Je let ", "Je let ", StringComparison.Ordinal)
            .Replace("Je pas ", "Je past ", StringComparison.Ordinal)
            .Replace("Je leer ", "Je leert ", StringComparison.Ordinal)
            .Replace("Je wil ", "Je wilt ", StringComparison.Ordinal)
            .Replace("Je speel ", "Je speelt ", StringComparison.Ordinal)
            .Replace("Je bedenk ", "Je bedenkt ", StringComparison.Ordinal)
            .Replace("Je overtuig ", "Je overtuigt ", StringComparison.Ordinal)
            .Replace("Je blijf ", "Je blijft ", StringComparison.Ordinal)
            .Replace("Je raak ", "Je raakt ", StringComparison.Ordinal)
            .Replace("Je doe ", "Je doet ", StringComparison.Ordinal)
            .Replace("Je voel ", "Je voelt ", StringComparison.Ordinal)
            .Replace(" je doe.", " je doet.", StringComparison.Ordinal)
            .Replace(" je heb ", " je hebt ", StringComparison.Ordinal)
            .Replace("Je doe ", "Je doet ", StringComparison.Ordinal);
    }

    private static readonly Dictionary<int, string> ItemPositiveOpposite = new()
    {
        [9011] = "Je houdt goed rekening met anderen.",
        [9012] = "Je maakt taken liever op tijd af.",
        [9013] = "Je blijft redelijk rustig als iets tegenzit.",
        [9014] = "Je probeert graag nieuwe manieren uit.",
        [9015] = "Je durft ook in een groep mee te doen en je te laten horen.",
        [9055] = "Je voelt je op je gemak in een informele sfeer.",
        [9057] = "Je vindt het juist fijn om af en toe iets nieuws te doen.",
    };

    private static string ResolveStem(int itemId)
    {
        var contrastKey = $"LeerlingQ.{itemId}.A";
        return PupilQuestionBankNlStringsG78V2.TryGet(contrastKey, out var contrast)
            ? contrast
            : PupilQuestionBankNlStrings.Get($"LeerlingQ.{itemId}");
    }

    public static string PolishJeForm(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return text;
        }

        var s = text;
        s = s.Replace("Ook je ", "Je ", StringComparison.Ordinal);
        s = s.Replace("Ook vind je ", "Je vindt ook ", StringComparison.Ordinal);
        s = Regex.Replace(s, @"\bdat\s+(wilt|vindt|helpt|neemt|houdt)\b", "dat je $1", RegexOptions.CultureInvariant);
        s = Regex.Replace(s, @"\bTegelijk je\s+(vindt|helpt|neemt|wilt)\b", "Tegelijk $1 je", RegexOptions.CultureInvariant);
        s = s.Replace("op jouw gemak", "op je gemak", StringComparison.Ordinal);
        s = s.Replace("jouw spullen", "je spullen", StringComparison.Ordinal);
        s = s.Replace(" voel me ", " voel je ", StringComparison.Ordinal);
        s = s.Replace(" op mijn ", " op jouw ", StringComparison.Ordinal);
        s = s.Replace(" me op ", " je op ", StringComparison.Ordinal);
        return FixJeVerb(s);
    }
}
