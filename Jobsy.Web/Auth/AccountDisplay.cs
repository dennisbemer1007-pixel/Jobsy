using System.Security.Claims;

namespace Jobsy.Web.Auth;

public static class AccountDisplay
{
    public static string Initials(ClaimsPrincipal user)
    {
        var given = user.FindFirst(ClaimTypes.GivenName)?.Value
                    ?? user.FindFirst("given_name")?.Value;
        var family = user.FindFirst(ClaimTypes.Surname)?.Value
                     ?? user.FindFirst("family_name")?.Value;
        var display = user.FindFirst(ClaimTypes.Name)?.Value?.Trim()
                      ?? user.Identity?.Name?.Trim()
                      ?? "";

        if (!string.IsNullOrWhiteSpace(given) && !string.IsNullOrWhiteSpace(family))
        {
            var lastInitial = LastNameInitial(family);
            return $"{char.ToUpperInvariant(given.Trim()[0])}{lastInitial}";
        }

        if (!string.IsNullOrWhiteSpace(display))
        {
            return InitialsFromDisplayName(display);
        }

        return "?";
    }

    internal static string LastNameInitial(string family)
    {
        var parts = family.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
        {
            return "?";
        }

        var last = parts[^1];
        return last.Length > 0 ? char.ToUpperInvariant(last[0]).ToString() : "?";
    }

    internal static string InitialsFromDisplayName(string display)
    {
        var parts = display.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return parts.Length switch
        {
            >= 2 => $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}",
            1 when parts[0].Length > 0 => char.ToUpperInvariant(parts[0][0]).ToString(),
            _ => "?",
        };
    }
}
