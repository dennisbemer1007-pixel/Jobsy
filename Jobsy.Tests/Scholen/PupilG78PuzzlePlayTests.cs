using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78PuzzlePlayTests
{
    private static readonly Guid PupilA = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
    private static readonly Guid PupilB = Guid.Parse("bbbbbbbb-cccc-dddd-eeee-ffffffffffff");

    [Fact]
    public void Seed_differs_by_pupil_and_puzzle_key()
    {
        var s1 = PupilG78PuzzlePlay.Seed(PupilA, "schelpenrij", 0);
        var s2 = PupilG78PuzzlePlay.Seed(PupilB, "schelpenrij", 0);
        var s3 = PupilG78PuzzlePlay.Seed(PupilA, "schatkaart", 0);
        Assert.NotEqual(s1, s2);
        Assert.NotEqual(s1, s3);
    }

    [Fact]
    public void Seed_differs_by_attempt()
    {
        var s0 = PupilG78PuzzlePlay.Seed(PupilA, "schelpenrij", 0);
        var s1 = PupilG78PuzzlePlay.Seed(PupilA, "schelpenrij", 1);
        Assert.NotEqual(s0, s1);
    }

    [Fact]
    public void Schelpenrij_is_deterministic_per_seed()
    {
        var a = PupilG78PuzzlePlay.SchelpenrijPattern(42);
        var b = PupilG78PuzzlePlay.SchelpenrijPattern(42);
        Assert.Equal(a.FullSequence, b.FullSequence);
        Assert.Equal(a.MissingIndex, b.MissingIndex);
        Assert.Equal(a.Answer, b.Answer);
        Assert.Equal(a.Choices, b.Choices);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(42)]
    [InlineData(90210)]
    [InlineData(123456)]
    public void Schelpenrij_visible_row_has_three_distinct_shells_and_is_never_constant(int seed)
    {
        var puzzle = PupilG78PuzzlePlay.SchelpenrijPattern(seed);
        var visible = PupilG78PuzzlePlay.VisibleShells(puzzle);
        Assert.InRange(puzzle.MissingIndex, 1, puzzle.FullSequence.Count - 2);
        Assert.Equal(PupilG78PuzzlePlay.SchelpenrijChoiceCount, puzzle.Choices.Count);
        Assert.Equal(3, visible.Distinct().Count());
        Assert.False(visible.All(x => x == visible[0]));
        Assert.InRange(puzzle.Answer, 1, PupilG78PuzzlePlay.ShellTypeCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(19)]
    [InlineData(90210)]
    public void Schelpenrij_answer_is_unique_among_four_choices(int seed)
    {
        var puzzle = PupilG78PuzzlePlay.SchelpenrijPattern(seed);
        Assert.Equal(1, puzzle.Choices.Count(c => c == puzzle.Answer));
        Assert.Equal(PupilG78PuzzlePlay.SchelpenrijChoiceCount, puzzle.Choices.Count);
    }

    [Fact]
    public void Schelpenrij_differs_between_seeds()
    {
        var a = PupilG78PuzzlePlay.SchelpenrijPattern(100);
        var b = PupilG78PuzzlePlay.SchelpenrijPattern(101);
        Assert.NotEqual(a.FullSequence, b.FullSequence);
    }

    [Fact]
    public void Schatkaart_deck_has_each_face_exactly_twice_and_shuffles_per_seed()
    {
        const string theme = PupilJourneyTheme.ZeeExpeditie;
        var deckA = PupilG78PuzzlePlay.SchatkaartDeckFaceIds(theme, 100).ToList();
        var deckB = PupilG78PuzzlePlay.SchatkaartDeckFaceIds(theme, 100).ToList();
        var deckOther = PupilG78PuzzlePlay.SchatkaartDeckFaceIds(theme, 101).ToList();

        Assert.Equal(16, deckA.Count);
        Assert.Equal(deckA, deckB);
        Assert.NotEqual(deckA, deckOther);

        foreach (var face in PupilJourneyTheme.PuzzleMatchUniqueFaceIds())
        {
            Assert.Equal(2, deckA.Count(f => f == face));
        }
    }

    [Theory]
    [InlineData(PupilJourneyTheme.ZeeExpeditie)]
    [InlineData(PupilJourneyTheme.Eilandtuin)]
    [InlineData(PupilJourneyTheme.Sterrenkust)]
    public void Schatkaart_match_assets_are_unique_per_theme(string theme)
    {
        var paths = PupilJourneyTheme.PuzzleMatchUniqueFaceIds()
            .Select(id => PupilJourneyTheme.PuzzleMatchAsset(theme, id))
            .ToList();
        Assert.Equal(PupilJourneyTheme.PuzzleMatchUniquePairs, paths.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Vuurtoren_pattern_is_eight_steps_with_four_colours_twice_each()
    {
        var pattern = PupilG78PuzzlePlay.VuurtorenLampPattern(77).ToList();
        Assert.Equal(PupilG78PuzzlePlay.VuurtorenPatternLength, pattern.Count);
        for (var colour = 0; colour < PupilG78PuzzlePlay.VuurtorenLampCount; colour++)
        {
            Assert.Equal(2, pattern.Count(x => x == colour));
        }
    }

    [Fact]
    public void Vuurtoren_pattern_varies_by_seed()
    {
        var a = PupilG78PuzzlePlay.VuurtorenLampPattern(1).ToList();
        var b = PupilG78PuzzlePlay.VuurtorenLampPattern(2).ToList();
        Assert.NotEqual(a, b);
    }
}
