namespace Jobsy.Core.Gemeente;

public enum ProvinceCellState
{
    Shown,
    Small,
    TooFewSchools,
    Secondary,
}

/// <summary>
/// Small-number rules for figures that sit next to each other while their total is also shown (a comparison
/// of gemeenten, or a breakdown with a total). Hiding only the small cells is not enough: the total minus the
/// visible cells would give the hidden group. So the smallest visible cells are hidden as well ("verborgen")
/// until the hidden cells together are at least <see cref="MunicipalityPrivacy.MinCount"/> and cover at least
/// two units (two cells, or for school figures two sharing schools).
/// </summary>
public static class ProvinceDisclosure
{
    public const string SecondaryText = "verborgen";
    public const string TooFewSchoolsText = "te weinig scholen";

    /// <param name="values">Raw counts of the cells.</param>
    /// <param name="initial">Cells already hidden for another reason (for example "te weinig scholen").</param>
    /// <param name="units">Units per cell (sharing schools for school figures); 1 per cell when null.</param>
    public static IReadOnlyList<ProvinceCellState> Protect(
        IReadOnlyList<int> values,
        IReadOnlyList<ProvinceCellState>? initial = null,
        IReadOnlyList<int>? units = null)
    {
        var states = new ProvinceCellState[values.Count];
        for (var i = 0; i < values.Count; i++)
        {
            states[i] = initial is not null && initial[i] != ProvinceCellState.Shown
                ? initial[i]
                : values[i] < MunicipalityPrivacy.MinCount ? ProvinceCellState.Small : ProvinceCellState.Shown;
        }

        while (true)
        {
            var hidden = Enumerable.Range(0, values.Count).Where(i => states[i] != ProvinceCellState.Shown).ToList();
            if (hidden.Count == 0)
            {
                break;
            }

            var sum = hidden.Sum(i => values[i]);
            var unitCount = hidden.Sum(i => units?[i] ?? 1);
            if (sum == 0 || (unitCount >= 2 && sum >= MunicipalityPrivacy.MinCount))
            {
                break;
            }

            var next = Enumerable.Range(0, values.Count)
                .Where(i => states[i] == ProvinceCellState.Shown)
                .OrderBy(i => values[i])
                .ThenBy(i => i)
                .Select(i => (int?)i)
                .FirstOrDefault();
            if (next is null)
            {
                break;
            }

            states[next.Value] = ProvinceCellState.Secondary;
        }

        return states;
    }

    public static string Text(ProvinceCellState state, int value) => state switch
    {
        ProvinceCellState.Shown => value.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("nl-NL")),
        ProvinceCellState.TooFewSchools => TooFewSchoolsText,
        ProvinceCellState.Secondary => SecondaryText,
        _ => MunicipalityPrivacy.SuppressedText,
    };

    public static bool IsHiddenText(string? text)
        => text is MunicipalityPrivacy.SuppressedText or SecondaryText or TooFewSchoolsText;
}
