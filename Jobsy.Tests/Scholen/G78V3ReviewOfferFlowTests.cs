using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Tests.Scholen;

public sealed class G78V3ReviewOfferFlowTests
{
    [Fact]
    public void Accept_review_with_no_flagged_questions_is_treated_as_skip()
    {
        var flow = PupilG78V3FlowState.Parse(null) with
        {
            PendingOffer = true,
            FlaggedGlobalIndices = [],
        };

        var accepted = PupilG78V3SessionFlow.AcceptReview(flow);
        Assert.True(accepted.ReviewActive);
        Assert.Empty(accepted.FlaggedGlobalIndices);

        var skipped = PupilG78V3SessionFlow.DeclineReview(flow);
        Assert.True(skipped.ReviewSkipped);
        Assert.False(skipped.ReviewActive);
    }

}
