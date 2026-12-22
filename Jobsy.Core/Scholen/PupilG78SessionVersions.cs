using System.Globalization;
using System.Text.Json;
using Jobsy.Core.Entities.Scholen;

namespace Jobsy.Core.Scholen;

public static class PupilG78SessionVersions
{
    public const int Groep78LegacyItemCount = 60;

    public static string? InferScoringVersionFromAnswers(IReadOnlyDictionary<string, int> answers)
    {
        if (answers.Keys.Any(IsV4ItemId))
        {
            return PupilG78ScoringVersions.V4;
        }

        if (answers.Count >= PupilQuestionBankG78V3.Count - 2)
        {
            return PupilG78ScoringVersions.V3;
        }

        if (answers.Count > Groep78LegacyItemCount)
        {
            return PupilG78ScoringVersions.V3;
        }

        foreach (var key in answers.Keys)
        {
            if (int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
                && id >= 9080)
            {
                return PupilG78ScoringVersions.V3;
            }
        }

        return null;
    }

    private static bool IsV4ItemId(string key)
        => int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
           && id is >= PupilQuestionBankG78V4.MinId and <= PupilQuestionBankG78V4.MaxId;

    public static string Resolve(PupilCode code, bool contrastQuestionsEnabled)
    {
        var pinned = code.Progress?.QuestionScoringVersion;
        if (string.IsNullOrEmpty(pinned))
        {
            pinned = code.Result?.ScoringVersion;
        }

        if (string.IsNullOrEmpty(pinned) && code.Progress?.AnswersJson is { } answersJson)
        {
            var answers = ParseAnswersForInfer(answersJson);
            pinned = InferScoringVersionFromAnswers(answers);
            if (pinned is null && answers.Count > 0)
            {
                // Started before g78-4 existed: stay on the items that are already answered.
                pinned = contrastQuestionsEnabled ? PupilG78ScoringVersions.V3 : PupilG78ScoringVersions.V1;
            }
        }

        return PupilG78ScoringVersions.NormalizeOrDefault(pinned, contrastQuestionsEnabled);
    }

    private static Dictionary<string, int> ParseAnswersForInfer(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json)
                   ?? new Dictionary<string, int>(StringComparer.Ordinal);
        }
        catch
        {
            return new Dictionary<string, int>(StringComparer.Ordinal);
        }
    }

    public static void PinIfEmpty(PupilProgress progress, string scoringVersion)
    {
        if (string.IsNullOrEmpty(progress.QuestionScoringVersion)
            && PupilG78ScoringVersions.IsKnown(scoringVersion))
        {
            progress.QuestionScoringVersion = scoringVersion;
        }
    }
}
