using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78IslandChipValidationTests
{
    [Fact]
    public void Groep78_filter_accepts_all_island_keys_for_likes_and_dislikes_and_normalizes_veel_lezen()
    {
        var (likes, dislikes) = PupilInterestChipCatalog.FilterChipSelections(
            ["voor-de-klas", "veel-lezen", "lezen", "onbekend-key"],
            ["lang-stilzitten", "veel-lezen"],
            groep78Island: true);

        Assert.Equal(["voor-de-klas", "lezen"], likes);
        Assert.Equal(["lang-stilzitten"], dislikes);
    }

    [Fact]
    public void Legacy_filter_still_uses_separate_like_and_dislike_catalogs()
    {
        var (likes, dislikes) = PupilInterestChipCatalog.FilterChipSelections(
            ["sport"],
            ["voor-de-klas", "veel-lezen"],
            groep78Island: false);

        Assert.Equal(["sport"], likes);
        Assert.Contains("lezen", dislikes);
        Assert.Contains("voor-de-klas", dislikes);
        Assert.DoesNotContain("veel-lezen", dislikes);
    }

    [Fact]
    public void Overlap_removes_key_from_dislikes_after_normalization()
    {
        var (likes, dislikes) = PupilInterestChipCatalog.FilterChipSelections(
            ["sport"],
            ["sport"],
            groep78Island: true);

        Assert.Equal(["sport"], likes);
        Assert.Empty(dislikes);
    }

    [Fact]
    public void Each_g78_island_chip_can_be_selected_as_like_or_dislike()
    {
        foreach (var chip in PupilInterestChipCatalog.G78IslandChips)
        {
            var (likeOnly, _) = PupilInterestChipCatalog.FilterChipSelections([chip.Key], [], true);
            Assert.Contains(chip.Key, likeOnly);
            var (_, dislikeOnly) = PupilInterestChipCatalog.FilterChipSelections([], [chip.Key], true);
            Assert.Contains(chip.Key, dislikeOnly);
        }
    }
}
