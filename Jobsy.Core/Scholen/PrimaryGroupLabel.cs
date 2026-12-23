using System.Globalization;
using System.Text.RegularExpressions;

namespace Jobsy.Core.Scholen;

/// <summary>
/// One label for a groep 7/8 class. The school types the class name ("Groep 8A") and picks the group separately, and the
/// form starts at groep 7, so the two can differ. The name is what everyone at school uses, so the name wins.
/// </summary>
public static partial class PrimaryGroupLabel
{
    /// <summary>7 or 8 from the class name; <paramref name="year"/> when the name has no group or both ("7/8").</summary>
    public static int GroupOf(string? className, int year)
        => NameStartsWithGroup().Match(className ?? "") is { Success: true } match && match.Groups["group"].Length == 1
            ? int.Parse(match.Groups["group"].ValueSpan, CultureInfo.InvariantCulture)
            : year;

    /// <summary>"Groep 8A" for a class called 8A or Groep 8A, "Groep 8 · De Dolfijnen" for a name without a group.</summary>
    public static string For(string? className, int year, bool english)
    {
        var word = english ? "Group" : "Groep";
        var name = (className ?? "").Trim();
        if (NameStartsWithGroup().Match(name) is { Success: true } match)
        {
            return $"{word} {match.Groups["group"].Value}{match.Groups["rest"].Value}";
        }

        return name.Length == 0 ? $"{word} {year}" : $"{word} {year} · {name}";
    }

    [GeneratedRegex(@"^\s*(?:(?:groep|group|gr\.?)\s*)?(?<group>[78](?:\s*(?:/|-|&|\+|en)\s*[78])?)(?!\d)(?<rest>.*)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex NameStartsWithGroup();
}
