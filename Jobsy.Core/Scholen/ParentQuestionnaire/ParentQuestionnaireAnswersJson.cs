using System.Text.Json;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen.ParentQuestionnaire;

public static class ParentQuestionnaireAnswersJson
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static Dictionary<string, int> Parse(string? json)
    {
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(json))
        {
            return result;
        }

        try
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, int>>(json, JsonOptions)
                       ?? new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var (key, value) in dict)
            {
                if (ParentQuestionnaireCatalog.IsCatalogItem(key) && LikertAnswerJson.IsValidAnswer(value))
                {
                    result[key] = value;
                }
            }
        }
        catch (JsonException)
        {
            // ignored
        }

        return result;
    }

    public static string Serialize(IReadOnlyDictionary<string, int> answers)
    {
        var ordered = answers
            .Where(kv => ParentQuestionnaireCatalog.IsCatalogItem(kv.Key) && LikertAnswerJson.IsValidAnswer(kv.Value))
            .OrderBy(kv => ParentQuestionnaireCatalog.IndexOf(kv.Key))
            .ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.Ordinal);
        return JsonSerializer.Serialize(ordered, JsonOptions);
    }

    public static bool HasAllRequired(IReadOnlyDictionary<string, int> answers)
    {
        foreach (var id in ParentQuestionnaireCatalog.ItemIdsInOrder)
        {
            if (!answers.ContainsKey(id))
            {
                return false;
            }
        }

        return true;
    }
}
