using System.Globalization;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Core.Scholen;

/// <summary>g78-3 offer, review and consistency flag helpers shared by portal and result builder.</summary>
public static class PupilG78V3SessionFlow
{
    public const string NextStepOffer = "g78v3-offer";
    public const string NextStepReview = "g78v3-review";

    public static Dictionary<int, int> ToIntAnswers(IReadOnlyDictionary<string, int> answers)
    {
        var map = new Dictionary<int, int>();
        foreach (var (key, value) in answers)
        {
            if (int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            {
                map[id] = value;
            }
        }

        return map;
    }

    public static PupilG78V3ConsistencyDetector.Flags ComputeFlags(
        PupilQuestionSetDef def,
        IReadOnlyDictionary<string, int> answers,
        string? answerMetaJson,
        PupilG78V3FlowState.Model flow)
    {
        var questions = def.Bank switch
        {
            PupilQuestionBankG78V3 v3 => v3.Questions,
            PupilQuestionBankG78V4 v4 => v4.Questions,
            _ => null,
        };
        if (questions is null)
        {
            return new PupilG78V3ConsistencyDetector.Flags([], false, false, false, false, false, false);
        }

        var intAnswers = ToIntAnswers(answers);
        var flags = PupilG78V3ConsistencyDetector.Compute(questions, intAnswers, answerMetaJson);
        var reviewOffered = flow.ReviewOffered || flow.PendingOffer || flow.ReviewSkipped;
        return flags with { ReviewOffered = reviewOffered, ReviewDone = flow.ReviewDone };
    }

    public static bool ShouldOfferReview(
        PupilG78V3ConsistencyDetector.Flags flags,
        PupilG78V3FlowState.Model flow)
        => flags.Clear
           && !flow.ReviewOffered
           && !flow.ReviewSkipped
           && !flow.ReviewDone
           && !flow.ReviewActive
           && !flow.PendingOffer;

    public static PupilG78V3FlowState.Model StartPendingOffer(
        PupilG78V3FlowState.Model flow,
        PupilQuestionBankG78V3 bank,
        PupilG78V3ConsistencyDetector.Flags flags,
        IReadOnlyDictionary<string, int> answers,
        string? answerMetaJson)
    {
        var intAnswers = ToIntAnswers(answers);
        var meta = PupilG78V3AnswerMeta.Parse(answerMetaJson);
        var flagged = PupilG78V3ReviewTargets.FlaggedGlobalIndices(bank, intAnswers, flags, meta);
        return flow with
        {
            PendingOffer = true,
            FlaggedGlobalIndices = flagged,
            FlagsJson = PupilG78V3ConsistencyDetector.Serialize(flags),
        };
    }

    public static PupilG78V3FlowState.Model AcceptReview(PupilG78V3FlowState.Model flow)
        => flow with
        {
            PendingOffer = false,
            ReviewOffered = true,
            ReviewActive = true,
            ReviewVisitedIndices = [],
        };

    public static PupilG78V3FlowState.Model DeclineReview(PupilG78V3FlowState.Model flow)
        => flow with
        {
            PendingOffer = false,
            ReviewSkipped = true,
            ReviewOffered = true,
        };

    public static PupilG78V3FlowState.Model MarkReviewVisit(PupilG78V3FlowState.Model flow, int globalIndex)
    {
        if (!flow.FlaggedGlobalIndices.Contains(globalIndex))
        {
            return flow;
        }

        var visited = flow.ReviewVisitedIndices.ToList();
        if (!visited.Contains(globalIndex))
        {
            visited.Add(globalIndex);
        }

        return flow with { ReviewVisitedIndices = visited };
    }

    public static bool ReviewPassComplete(PupilG78V3FlowState.Model flow)
        => flow.ReviewActive
           && flow.FlaggedGlobalIndices.Count > 0
           && flow.FlaggedGlobalIndices.All(i => flow.ReviewVisitedIndices.Contains(i));

    public static int? FirstUnvisitedFlaggedIndex(PupilG78V3FlowState.Model flow)
    {
        foreach (var i in flow.FlaggedGlobalIndices)
        {
            if (!flow.ReviewVisitedIndices.Contains(i))
            {
                return i;
            }
        }

        return flow.FlaggedGlobalIndices.Count > 0 ? flow.FlaggedGlobalIndices[0] : null;
    }
}
