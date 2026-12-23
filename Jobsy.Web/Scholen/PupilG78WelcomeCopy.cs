using System.Globalization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>Welcome-screen counts and duration from the pinned groep 7/8 question set (not hard-coded).</summary>
internal static class PupilG78WelcomeCopy
{
    /// <summary>Card text of one part; g78-4 measures other things in some parts, so those cards have their own text.</summary>
    public static string PartText(CultureState culture, PupilQuestionSetDef def, int part, string field)
    {
        var key = $"Leerling.Welkom.Part.{part}.{field}";
        var versionKey = $"{key}.G78V4";
        return PupilG78SessionCopy.IsV4(def.ScoringVersion) && PupilG78V4UiStrings.Nl.ContainsKey(versionKey)
            ? culture[versionKey]
            : culture[key];
    }

    public static PupilQuestionSetDef ResolveQuestionSet(IPupilQuestionSetRegistry registry, PupilProgressStateDto progress)
    {
        if (progress.QuestionSet != PupilQuestionSet.Groep78)
        {
            throw new InvalidOperationException("Welcome copy applies only to groep 7/8 sessions.");
        }

        if (!string.IsNullOrEmpty(progress.QuestionScoringVersion))
        {
            return registry.GetGroep78(progress.QuestionScoringVersion);
        }

        if (progress.TotalItems == 80)
        {
            return registry.GetGroep78(PupilG78ScoringVersions.V3);
        }

        if (progress.TotalItems == 60)
        {
            return registry.GetGroep78(PupilG78ScoringVersions.V2);
        }

        return registry.GetGroep78(PupilG78ScoringVersions.NormalizeOrDefault(null, contrastEnabledForNewSessions: false));
    }

    public static PupilQuestionSetDef ResolveQuestionSet(IPupilQuestionSetRegistry registry, string? questionScoringVersion)
        => registry.GetGroep78(string.IsNullOrEmpty(questionScoringVersion)
            ? PupilG78ScoringVersions.V2
            : PupilG78ScoringVersions.NormalizeOrDefault(questionScoringVersion, contrastEnabledForNewSessions: true));

    public static (int TotalQuestions, int QuestionsPerPart, string DurationTimeKey) Metrics(
        IPupilQuestionSetRegistry registry,
        PupilProgressStateDto progress)
    {
        var def = ResolveQuestionSet(registry, progress);
        var perPart = def.Worlds.Count > 0 ? def.Worlds[0].ItemCount : def.PuzzleInterval;
        return (def.Bank.AllItems.Count, perPart, def.StartTimeKey);
    }

    public static (int TotalQuestions, int QuestionsPerPart, string DurationTimeKey) Metrics(
        IPupilQuestionSetRegistry registry,
        string? questionScoringVersion)
    {
        var def = ResolveQuestionSet(registry, questionScoringVersion);
        var perPart = def.Worlds.Count > 0 ? def.Worlds[0].ItemCount : def.PuzzleInterval;
        return (def.Bank.AllItems.Count, perPart, def.StartTimeKey);
    }

    public static string WelcomeDurationPhrase(CultureState culture, string startTimeKey)
    {
        var note = culture[startTimeKey];
        foreach (var prefix in new[] { "Duurt ", "Takes ", "Lasts " })
        {
            if (note.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                note = note[prefix.Length..];
                break;
            }
        }

        if (note.EndsWith('.'))
        {
            note = note[..^1];
        }

        if (string.IsNullOrEmpty(note))
        {
            return note;
        }

        var casing = string.Equals(culture.Language, "en", StringComparison.OrdinalIgnoreCase)
            ? CultureInfo.GetCultureInfo("en-GB")
            : CultureInfo.GetCultureInfo("nl-NL");
        return char.ToUpper(note[0], casing) + note[1..];
    }
}
