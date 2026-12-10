using System.Text;

namespace Jobsy.Core.Scholen;

/// <summary>8-character parent codes (XXXX-XXXX), same alphabet as pupil codes.</summary>
public static class ParentCodeFormat
{
    public const string Alphabet = PupilCodeFormat.Alphabet;

    public const int Length = 8;

    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException("Code is verplicht.", nameof(input));
        }

        var sb = new StringBuilder(Length);
        foreach (var ch in input)
        {
            if (ch is ' ' or '-' or '\t')
            {
                continue;
            }

            var upper = char.ToUpperInvariant(ch);
            if (Alphabet.IndexOf(upper) < 0)
            {
                throw new ArgumentException("Code bevat ongeldige tekens.", nameof(input));
            }

            sb.Append(upper);
        }

        if (sb.Length != Length)
        {
            throw new ArgumentException($"Code moet {Length} tekens zijn.", nameof(input));
        }

        return sb.ToString();
    }

    public static bool TryNormalize(string? input, out string normalized)
    {
        normalized = string.Empty;
        try
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            normalized = Normalize(input);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    public static string Display(string code)
    {
        var n = Normalize(code);
        return $"{n[..4]}-{n[4..]}";
    }
}
