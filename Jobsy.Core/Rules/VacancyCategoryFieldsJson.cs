using System.Text.Json;

namespace Jobsy.Core.Rules;

/// <summary>Parses vacancy <c>CategoryFieldsJson</c> stored on <see cref="Entities.Vacancy"/>.</summary>
public static class VacancyCategoryFieldsJson
{
    public static IReadOnlyDictionary<string, string>? Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        }
        catch
        {
            return null;
        }
    }
}
