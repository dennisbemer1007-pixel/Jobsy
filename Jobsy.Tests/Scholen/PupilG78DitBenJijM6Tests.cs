using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78DitBenJijM6Tests
{
    [Fact]
    public void All_allebei_even_v2_shows_no_fact_on_every_tile_and_coach_line()
    {
        var (result, progress) = PupilG78ContrastV2Fixtures.AllAllebeiEven();
        var pkg = PupilG78FactStory.Build(result, progress, "nl");
        var noFact = PupilVerhaalLocalized.Get("LeerlingStory.Tile.NoFact", "nl");
        Assert.Equal(4, pkg.Tiles.Count);
        Assert.All(pkg.Tiles, t => Assert.Equal(noFact, t.Explanation));

        var coach = PupilG78FactStory.CoachAsideForTiles(result, progress, pkg.Tiles, "nl");
        Assert.Contains("Allebei even", coach ?? "", StringComparison.Ordinal);
        Assert.DoesNotContain("Je vindt het belangrijk om zelf te kunnen kiezen.", pkg.Body, StringComparison.Ordinal);
    }
}
