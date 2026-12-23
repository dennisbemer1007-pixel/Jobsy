using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilReisReviewTests
{
    [Fact]
    public void WithPreviousQuestion_shows_prior_item_without_mutating_answers()
    {
        var def = new PupilQuestionSetRegistry().Get(PupilQuestionSet.Groep78);
        var first = def.Bank.AllItems[0];
        var second = def.Bank.AllItems[1];
        var progress = new PupilProgressStateDto(
            Guid.NewGuid(),
            "8B",
            "ABC-DEF",
            PupilCodeStatus.InProgress,
            second.GlobalIndex,
            def.Bank.AllItems.Count,
            2,
            0,
            false,
            second.Id,
            second.WorldKey,
            new Dictionary<string, int> { [first.Id] = 3, [second.Id] = 4 },
            true,
            false,
            false,
            false,
            false,
            Array.Empty<string>(),
            Array.Empty<string>(),
            null,
            null,
            PupilQuestionSet.Groep78);

        var review = PupilReisReview.WithPreviousQuestion(progress, def);
        Assert.NotNull(review);
        Assert.Equal(first.Id, review!.CurrentItemId);
        Assert.Equal(first.GlobalIndex, review.CurrentIndex);
        Assert.Equal(second.Id, progress.CurrentItemId);

        var tenth = def.Bank.AllItems[10];
        var seventh = def.Bank.AllItems[7];
        var deeper = progress with
        {
            CurrentIndex = tenth.GlobalIndex,
            AnsweredCount = 10,
            CurrentItemId = tenth.Id,
            CurrentWorldKey = tenth.WorldKey,
        };

        var threeBack = PupilReisReview.WithPrevSteps(deeper, def, 3);
        Assert.NotNull(threeBack);
        Assert.Equal(seventh.Id, threeBack!.CurrentItemId);

        var atReview = PupilReisReview.WithAtGlobalIndex(deeper, def, seventh.GlobalIndex);
        Assert.NotNull(atReview);
        Assert.Equal(seventh.Id, atReview!.CurrentItemId);

        Assert.Null(PupilReisReview.WithAtGlobalIndex(deeper, def, tenth.GlobalIndex + 1));
        Assert.Null(PupilReisReview.WithPrevSteps(deeper, def, 99));
    }

    [Fact]
    public void G78V3_review_at_global_index_works_without_current_item_anchor()
    {
        var def = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V3);
        var flagged = def.Bank.AllItems[5];
        var progress = new PupilProgressStateDto(
            Guid.NewGuid(),
            "7A",
            "ABC-DEF",
            PupilCodeStatus.InProgress,
            def.Bank.AllItems.Count,
            def.Bank.AllItems.Count,
            def.Bank.AllItems.Count,
            0,
            false,
            CurrentItemId: null,
            CurrentWorldKey: "koraalrif",
            Answers: new Dictionary<string, int>(),
            WindowOpen: true,
            Completed: false,
            NeedsIsland: false,
            IslandDone: true,
            VakkenDone: true,
            Likes: [],
            Dislikes: [],
            null,
            null,
            PupilQuestionSet.Groep78,
            G78V3ReviewActive: true,
            G78V3FlaggedGlobalIndices: [flagged.GlobalIndex]);

        var review = PupilReisReview.WithAtGlobalIndex(progress, def, flagged.GlobalIndex);
        Assert.NotNull(review);
        Assert.Equal(flagged.Id, review!.CurrentItemId);
    }
}
