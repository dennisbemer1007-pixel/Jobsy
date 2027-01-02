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
    public void Schelpenrij_pattern_is_longer_than_legacy_and_deterministic()
    {
        var (rowA, ansA) = PupilG78PuzzlePlay.SchelpenrijPattern(42);
        var (rowB, ansB) = PupilG78PuzzlePlay.SchelpenrijPattern(42);
        Assert.Equal(rowA, rowB);
        Assert.Equal(ansA, ansB);
        Assert.InRange(rowA.Count, 5, 8);
        Assert.InRange(ansA, 1, PupilG78PuzzlePlay.ShellTypeCount);
        Assert.All(rowA, x => Assert.InRange(x, 1, PupilG78PuzzlePlay.ShellTypeCount));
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