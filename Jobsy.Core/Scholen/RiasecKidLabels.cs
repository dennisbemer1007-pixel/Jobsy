namespace Jobsy.Core.Scholen;

/// <summary>Kid-friendly RIASEC labels used in teacher group views (nl keys in UiStringsScholen).</summary>
public static class RiasecKidLabels
{
    public static readonly (string Letter, string LabelKey)[] Order =
    [
        ("R", "Leraar.Riasec.R"),
        ("I", "Leraar.Riasec.I"),
        ("A", "Leraar.Riasec.A"),
        ("S", "Leraar.Riasec.S"),
        ("E", "Leraar.Riasec.E"),
        ("C", "Leraar.Riasec.C"),
    ];

    public static string LabelKey(string letter)
    {
        var upper = (letter ?? "").Trim().ToUpperInvariant();
        foreach (var (l, key) in Order)
        {
            if (l == upper)
            {
                return key;
            }
        }

        return "Leraar.Riasec.Unknown";
    }

    /// <summary>Plain Dutch words for CSV/exports (matches UiStringsScholen Leraar.Riasec.*).</summary>
    public static string NlWord(string letter) => (letter ?? "").Trim().ToUpperInvariant() switch
    {
        "R" => "Maken",
        "I" => "Onderzoeken",
        "A" => "Creatief",
        "S" => "Helpen",
        "E" => "Leiden",
        "C" => "Ordenen",
        _ => "Overig",
    };

    public static string NlWordsFromHollandCode(string? hollandCode)
    {
        if (string.IsNullOrWhiteSpace(hollandCode))
        {
            return string.Empty;
        }

        var parts = hollandCode.Trim().ToUpperInvariant()
            .Where(c => c is >= 'A' and <= 'Z')
            .Select(c => NlWord(c.ToString()))
            .ToList();
        return parts.Count == 0 ? string.Empty : string.Join(", ", parts);
    }
}
