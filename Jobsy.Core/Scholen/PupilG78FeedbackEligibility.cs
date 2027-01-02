using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Core.Scholen;

public static class PupilG78FeedbackEligibility
{
    public static IReadOnlyList<string> CompletedPartKeys(
        PupilQuestionSetDef def,
        PupilCode code,
        IReadOnlyDictionary<string, int> answers)
    {
        var list = new List<string>();
        var journeyDone = code.Result is not null;

        foreach (var world in new[] { "koraalrif", "schatgrot", "vuurtoren", "lagune" })
        {
            if (IsWorldComplete(def, answers, world) || journeyDone)
            {
                list.Add(world);
            }
        }

        if (code.Progress?.ChipsSavedAtUtc is not null || journeyDone)
        {
            list.Add("pauze-eiland");
        }

        if (PupilVakScores.IsComplete(code.Progress?.VakScoresJson) || journeyDone)
        {
            list.Add("vakken");
        }

        var dreamKey = code.Progress?.DreamJobKey ?? code.Result?.DreamJobKey;
        if (!string.IsNullOrWhiteSpace(dreamKey))
        {
            list.Add("droombaan");
        }

        return list;
    }

    public static bool CanAccessFeedbackForm(PupilQuestionSetDef def, PupilCode code, bool feedbackGegeven)
        => def.Set == PupilQuestionSet.Groep78
           && !feedbackGegeven
           && code.Status == PupilCodeStatus.Completed
           && code.Result is not null;

    private static bool IsWorldComplete(
        PupilQuestionSetDef def,
        IReadOnlyDictionary<string, int> answers,
        string worldKey)
    {
        var items = def.Bank.AllItems.Where(i => string.Equals(i.WorldKey, worldKey, StringComparison.OrdinalIgnoreCase)).ToList();
        if (items.Count == 0)
        {
            return false;
        }

        return items.All(i => answers.ContainsKey(i.Id));
    }
}
