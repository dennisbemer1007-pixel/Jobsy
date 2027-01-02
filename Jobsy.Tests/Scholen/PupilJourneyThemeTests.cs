using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;

namespace Jobsy.Tests.Scholen;

public sealed class PupilJourneyThemeTests
{
    [Fact]
    public void Chip_label_maps_vies_worden()
    {
        Assert.Equal("Vies worden", PupilPortalChipLabels.Dutch("vies-worden"));
    }

    [Theory]
    [InlineData(PupilJourneyTheme.ZeeExpeditie, "koraalrif", "/leerling/werelden/img/rif.jpg")]
    [InlineData(PupilJourneyTheme.Eilandtuin, "koraalrif", "/leerling/werelden/img/tuin-koraal.jpg")]
    [InlineData(PupilJourneyTheme.Sterrenkust, "vuurtoren", "/leerling/werelden/img/sterren-strand.jpg")]
    [InlineData(PupilJourneyTheme.Sterrenkust, "lagune", "/leerling/werelden/img/sterren-strand.jpg")]
    [InlineData(PupilJourneyTheme.Sterrenkust, "schatgrot", "/leerling/werelden/img/sterren-strand.jpg")]
    [InlineData(PupilJourneyTheme.Sterrenkust, "schelpenrij", "/leerling/werelden/img/sterren-strand.jpg")]
    public void World_band_image_uses_theme(string theme, string world, string expected)
    {
        Assert.Equal(expected, PupilJourneyTheme.WorldBandImagePath(theme, world));
    }

    [Fact]
    public void Puzzle_sort_asset_uses_png_for_zee()
    {
        Assert.Contains("sort-1.png", PupilJourneyTheme.PuzzleSortAsset(PupilJourneyTheme.ZeeExpeditie, 1));
    }

    [Fact]
    public void Schelpenrij_pattern_matches_mockup_row()
    {
        Assert.Equal([1, 2, 2, 3, 1], PupilJourneyTheme.SchelpenrijPatternSequence());
        Assert.Equal(2, PupilJourneyTheme.SchelpenrijPatternAnswer());
        Assert.Equal([1, 2, 3, 4], PupilJourneyTheme.SchelpenrijPatternChoicePool());
        var shuffled = PupilJourneyTheme.SchelpenrijPatternChoicesShuffled(42);
        Assert.Equal(4, shuffled.Count);
        Assert.Equal(4, shuffled.Distinct().Count());
    }

    [Theory]
    [InlineData(PupilJourneyTheme.ZeeExpeditie, "Leerling.G78.Puzzle.IntroSub.Zee")]
    [InlineData(PupilJourneyTheme.Eilandtuin, "Leerling.G78.Puzzle.IntroSub.Tuin")]
    [InlineData(PupilJourneyTheme.Sterrenkust, "Leerling.G78.Puzzle.IntroSub.Ster")]
    public void Schelpenrij_intro_sub_key_per_theme(string theme, string expectedKey)
    {
        Assert.Equal(expectedKey, PupilJourneyTheme.SchelpenrijIntroSubKey(theme));
    }

    [Theory]
    [InlineData("schelpenrij", 15)]
    [InlineData("schatkaart", 30)]
    [InlineData("vuurtorenlampen", 45)]
    public void Puzzle_gate_question_matches_journey_slots(string key, int expected)
    {
        Assert.Equal(expected, PupilJourneyTheme.PuzzleGateQuestion(key));
    }

    [Theory]
    [InlineData("schelpenrij", 20)]
    [InlineData("schatkaart", 40)]
    [InlineData("vuurtorenlampen", 60)]
    public void V3_puzzle_gate_question_matches_journey_slots(string key, int expected)
    {
        Assert.Equal(expected, PupilJourneyTheme.PuzzleGateQuestion(key, PupilG78ScoringVersions.V3));
    }

    [Theory]
    [InlineData(PupilJourneyTheme.ZeeExpeditie, "Leerling.Puzzle.Zee.Schatkaart.Lead")]
    [InlineData(PupilJourneyTheme.Eilandtuin, "Leerling.Puzzle.Tuin.Schatkaart.Lead")]
    public void Schatkaart_intro_sub_uses_theme_lead(string theme, string expectedKey)
    {
        Assert.Equal(expectedKey, PupilJourneyTheme.PuzzleIntroSubKey(theme, "schatkaart"));
    }

    [Fact]
    public void Schatkaart_memory_has_sixteen_cards_and_eight_unique_faces()
    {
        var cards = PupilJourneyTheme.PuzzleMatchPairIds(PupilJourneyTheme.ZeeExpeditie);
        Assert.Equal(16, cards.Count);
        Assert.Equal(8, cards.Distinct(StringComparer.Ordinal).Count());
        Assert.All(cards, id => Assert.True(int.Parse(id, System.Globalization.CultureInfo.InvariantCulture) is >= 1 and <= 8));

        foreach (var id in PupilJourneyTheme.PuzzleMatchUniqueFaceIds())
        {
            Assert.Contains("/puzzles/zee/", PupilJourneyTheme.PuzzleMatchAsset(PupilJourneyTheme.ZeeExpeditie, id), StringComparison.Ordinal);
        }
    }

}
