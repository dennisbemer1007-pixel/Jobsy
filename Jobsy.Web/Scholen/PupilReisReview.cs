using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Web.Scholen;

/// <summary>Read-only review for /leerling/reis?prev=N or ?at=&lt;globalIndex&gt; (saved progress unchanged).</summary>
internal static class PupilReisReview
{
    public static PupilProgressStateDto? WithPreviousQuestion(
        PupilProgressStateDto progress,
        PupilQuestionSetDef def)
        => WithPrevSteps(progress, def, 1);

    public static PupilProgressStateDto? WithPrevSteps(
        PupilProgressStateDto progress,
        PupilQuestionSetDef def,
        int steps)
    {
        if (steps <= 0)
        {
            return null;
        }

        var anchor = ResolveAnchorItem(progress, def);
        if (anchor is null)
        {
            return null;
        }

        return WithAtGlobalIndex(progress, def, anchor.GlobalIndex - steps);
    }

    public static PupilProgressStateDto? WithAtGlobalIndex(
        PupilProgressStateDto progress,
        PupilQuestionSetDef def,
        int atGlobalIndex)
    {
        var anchor = ResolveAnchorItem(progress, def);
        if (anchor is null)
        {
            return null;
        }

        if (progress.G78V3ReviewActive)
        {
            if (progress.G78V3FlaggedGlobalIndices is null
                || !progress.G78V3FlaggedGlobalIndices.Contains(atGlobalIndex))
            {
                return null;
            }
        }
        else if (atGlobalIndex < 0 || atGlobalIndex > anchor.GlobalIndex)
        {
            return null;
        }

        var item = def.Bank.GetByGlobalIndex(atGlobalIndex);
        if (item is null)
        {
            return null;
        }

        return progress with
        {
            CurrentItemId = item.Id,
            CurrentIndex = item.GlobalIndex,
            CurrentWorldKey = item.WorldKey ?? progress.CurrentWorldKey,
        };
    }

    private static PupilQuestionItem? ResolveAnchorItem(PupilProgressStateDto progress, PupilQuestionSetDef def)
    {
        if (string.IsNullOrWhiteSpace(progress.CurrentItemId))
        {
            return null;
        }

        return def.Bank.GetById(progress.CurrentItemId);
    }
}
