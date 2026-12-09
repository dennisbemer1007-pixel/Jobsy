using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78DitBenJijFactTileTests
{
    [Fact]
    public void All_allebei_even_session_uses_empty_block_text_on_every_tile()
    {
        var (result, progress) = PupilG78ContrastV2Fixtures.AllAllebeiEven();
        var story = new PupilStoryRenderer().Render(result, progress, "nl");
        Assert.NotEmpty(story.Tiles);
        Assert.All(story.Tiles, t =>
            Assert.Equal(PupilG78FactStory.EmptyBlockText, t.Explanation));
    }

    [Fact]
    public void All_allebei_even_coach_uses_allebei_even_lobster_line()
    {
        var (result, progress) = PupilG78ContrastV2Fixtures.AllAllebeiEven();
        var page = G78ContrastScreenshotHarness.BuildResultDto((result, progress));
        var answers = string.IsNullOrWhiteSpace(progress.AnswersJson)
            ? new Dictionary<string, int>()
            : JsonSerializer.Deserialize<Dictionary<string, int>>(progress.AnswersJson!) ?? [];
        var progressDto = new PupilProgressStateDto(
            result.PupilCodeId,
            "7a",
            "G78-TST",
            PupilCodeStatus.Completed,
            60,
            60,
            60,
            0,
            false,
            null,
            null,
            answers,
            true,
            true,
            false,
            true,
            true,
            [],
            [],
            null,
            null,
            PupilQuestionSet.Groep78,
            QuestionScoringVersion: progress.QuestionScoringVersion);
        var key = PupilG78DitBenJijCoach.CoachCultureKey(page, progressDto);
        Assert.Equal(PupilG78FactStory.CoachAllebeiEvenKey, key);
    }

    [Fact]
    public void Staff_interest_for_all_allebei_even_is_no_clear_picture()
    {
        var (result, progress) = PupilG78ContrastV2Fixtures.AllAllebeiEven();
        var label = PupilG78StaffResultsDisplay.InterestDisplay(result, progress, PupilQuestionSet.Groep78);
        Assert.Equal(PupilG78Signal.NoClearPictureNl, label);
    }
}
