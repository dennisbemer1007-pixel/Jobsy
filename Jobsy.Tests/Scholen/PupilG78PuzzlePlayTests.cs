using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78PuzzlePlayTests
{
    private static readonly Guid PupilA = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
    private static readonly Guid PupilB = Guid.Parse("bbbbbbbb-cccc-dddd-eeee-ffffffffffff");

    private const int SchelpenrijSeedSweep = 500;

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
        Assert.Equal(a.Kind, b.Kind);
    }

    [Fact]
    public void Schelpenrij_invariants_hold_for_many_seeds()
    {
        var repeatKinds = 0;
        for (var seed = 0; seed < SchelpenrijSeedSweep; seed++)
        {
            var puzzle = PupilG78PuzzlePlay.SchelpenrijPattern(seed);
            Assert.Equal(PupilG78PuzzlePlay.SchelpenrijChoiceCount, puzzle.Choices.Count);
            Assert.Equal(PupilG78PuzzlePlay.SchelpenrijChoiceCount, puzzle.Choices.Distinct().Count());
            Assert.All(puzzle.Choices, c => Assert.InRange(c, 1, PupilG78PuzzlePlay.ShellTypeCount));
            Assert.Contains(puzzle.Answer, puzzle.Choices);
            Assert.Equal(1, puzzle.Choices.Count(c => c == puzzle.Answer));
            Assert.Equal(1, PupilG78PuzzlePlay.CountValidShellAnswers(puzzle));
            Assert.True(PupilG78PuzzlePlay.SchelpenrijAnswerIsDeducible(puzzle));
            Assert.Equal(puzzle.Answer, puzzle.FullSequence[puzzle.MissingIndex]);

            var visible = PupilG78PuzzlePlay.VisibleShells(puzzle);
            Assert.InRange(puzzle.MissingIndex, 1, puzzle.FullSequence.Count - 2);
            Assert.InRange(puzzle.FullSequence.Count, 6, 8);
            Assert.InRange(visible.Distinct().Count(), 3, PupilG78PuzzlePlay.ShellTypeCount);
            Assert.False(visible.All(x => x == visible[0]));
            Assert.InRange(puzzle.Answer, 1, PupilG78PuzzlePlay.ShellTypeCount);

            if (puzzle.Kind == PupilG78PuzzlePlay.SchelpenrijPatternKind.RepeatPeriod)
            {
                repeatKinds++;
                Assert.InRange(puzzle.Period, 2, 4);
            }
        }

        Assert.True(repeatKinds > 0, "Expected at least one repeat-period pattern in seed sweep.");
    }

    [Theory]
    [InlineData(424_242)]
    [InlineData(90_210)]
    public void Schelpenrij_repeat_gaps_are_deducible_from_parallel_tile(int seed)
    {
        var puzzle = PupilG78PuzzlePlay.SchelpenrijPattern(seed);
        Assert.True(PupilG78PuzzlePlay.SchelpenrijAnswerIsDeducible(puzzle));
        if (puzzle.Kind == PupilG78PuzzlePlay.SchelpenrijPatternKind.RepeatPeriod)
        {
            var minLen = puzzle.Period + (puzzle.MissingIndex % puzzle.Period) + 1;
            Assert.InRange(puzzle.FullSequence.Count, minLen, 8);
        }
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
