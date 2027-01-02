using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public class PupilInterestChipTests
{
    [Fact]
    public void Like_and_dislike_catalogs_have_expected_sizes_and_unique_keys()
    {
        Assert.True(PupilInterestChipCatalog.LikeChips.Count >= 20);
        Assert.True(PupilInterestChipCatalog.DislikeChips.Count > PupilInterestChipCatalog.LikeChips.Count);
        Assert.Equal(
            PupilInterestChipCatalog.LikeChips.Count,
            PupilInterestChipCatalog.LikeChips.Select(c => c.Key).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(
            PupilInterestChipCatalog.DislikeChips.Count,
            PupilInterestChipCatalog.DislikeChips.Select(c => c.Key).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void G78_island_steps_share_same_chip_keys_in_eight_groups_without_veel_lezen()
    {
        var keys = PupilInterestChipCatalog.G78IslandChips.Select(c => c.Key).ToList();
        Assert.Equal(30, keys.Count);
        Assert.Equal(keys.Count, keys.Distinct(StringComparer.Ordinal).Count());
        Assert.DoesNotContain(PupilInterestChipCatalog.LegacyVeelLezenKey, keys);
        Assert.Equal(8, PupilInterestChipCatalog.G78IslandChipGroups.Count);
        Assert.Equal(keys, PupilInterestChipCatalog.G78IslandChipGroups.SelectMany(g => g.Chips).Select(c => c.Key).ToList());
    }

    [Theory]
    [InlineData("veel-lezen", "lezen")]
    [InlineData("  veel-lezen  ", "lezen")]
    [InlineData("sport", "sport")]
    public void NormalizeChipKey_maps_legacy_veel_lezen_to_lezen(string raw, string expected)
        => Assert.Equal(expected, PupilInterestChipCatalog.NormalizeChipKey(raw));

    [Fact]
    public void NormalizeChipKeys_merges_veel_lezen_and_lezen_preserving_order()
    {
        var normalized = PupilInterestChipCatalog.NormalizeChipKeys(
            ["sport", "veel-lezen", "lezen", "techniek", "veel-lezen"]);
        Assert.Equal(["sport", "lezen", "techniek"], normalized);
    }

    [Fact]
    public void NormalizeChipKeys_is_idempotent()
    {
        var once = PupilInterestChipCatalog.NormalizeChipKeys(["veel-lezen", "dieren"]);
        var twice = PupilInterestChipCatalog.NormalizeChipKeys(once);
        Assert.Equal(once, twice);
    }

    [Fact]
    public void Other_word_regex_accepts_letters_spaces_hyphens_only()
    {
        Assert.Matches(PupilInterestChipCatalog.OtherWordPattern, "paardrijden");
        Assert.Matches(PupilInterestChipCatalog.OtherWordPattern, "bouwen knutselen");
        Assert.Matches(PupilInterestChipCatalog.OtherWordPattern, "ski-springen");
        Assert.DoesNotMatch(PupilInterestChipCatalog.OtherWordPattern, "test@mail");
        Assert.DoesNotMatch(PupilInterestChipCatalog.OtherWordPattern, "code123");
        Assert.DoesNotMatch(PupilInterestChipCatalog.OtherWordPattern, "");
    }

    [Fact]
    public void Name_guard_flags_common_dutch_first_names()
    {
        Assert.True(PupilNameGuard.LooksLikeName("Emma"));
        Assert.True(PupilNameGuard.LooksLikeName("noah"));
        Assert.True(PupilNameGuard.LooksLikeName("Jan"));
        Assert.False(PupilNameGuard.LooksLikeName("paardrijden"));
        Assert.False(PupilNameGuard.LooksLikeName("skateboard"));
        Assert.True(PupilNameGuard.NamesLoadedCount() >= 400);
    }
}
