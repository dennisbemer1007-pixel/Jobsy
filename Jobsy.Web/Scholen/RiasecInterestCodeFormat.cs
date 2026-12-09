using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>Maps interessecode letters to shared <c>Leraar.Riasec.*</c> labels.</summary>
public static class RiasecInterestCodeFormat
{
    public static string? WordsForLetters(string? letters, CultureState culture)
    {
        if (string.IsNullOrWhiteSpace(letters))
        {
            return null;
        }

        var parts = new List<string>();
        foreach (var ch in letters.Trim().ToUpperInvariant())
        {
            if (ch is < 'A' or > 'Z')
            {
                continue;
            }

            var key = LetterToLabelKey(ch);
            if (key is null)
            {
                continue;
            }

            var word = culture[key];
            if (!parts.Contains(word, StringComparer.Ordinal))
            {
                parts.Add(word);
            }
        }

        return parts.Count == 0 ? null : string.Join(" · ", parts);
    }

    public static string? LetterToLabelKey(char letter) => char.ToUpperInvariant(letter) switch
    {
        'R' => "Leraar.Riasec.R",
        'I' => "Leraar.Riasec.I",
        'A' => "Leraar.Riasec.A",
        'S' => "Leraar.Riasec.S",
        'E' => "Leraar.Riasec.E",
        'C' => "Leraar.Riasec.C",
        _ => null
    };
}
