using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>Fits a <see cref="PupilG78V4Report"/> into the story package that the result page and the PDF already use.</summary>
internal static partial class PupilG78V4StoryPackage
{
    public static PupilG78StoryPackage Build(PupilResult result, PupilProgress? progress, string language)
    {
        var profile = PupilG78V4Profile.From(result, progress);
        var report = PupilG78V4Report.Build(profile);
        var storyIds = report.Story.SelectMany(l => l.EvidenceItemIds).Distinct().ToList();
        var usedIds = storyIds.Concat(report.Tiles.SelectMany(t => t.Lines).SelectMany(l => l.EvidenceItemIds)).Distinct().ToList();
        var schoolAndHobby = PupilG78FactStory.SchoolAndHobbyPreferences(progress, language);
        var preferences = schoolAndHobby with { BelangrijkItems = ImportantItems(profile) };
        return new PupilG78StoryPackage(
            report.Body,
            usedIds,
            storyIds,
            report.Tiles.Select(t => new PupilStoryTileDto(t.ModelKey, TileLabel(t.ModelKey, language), t.Text)).ToList(),
            preferences,
            CandidateFactSheet.Personal([], [], [], confirmedItems:
            [
                .. report.AllTexts(),
                .. preferences.SchoolLeuk,
                .. preferences.HobbyLeuk,
                .. preferences.BelangrijkItems,
            ]),
            report.GrowthCards.Select(c => new PupilG78GrowthCompetencyDto(c.Code, c.Title, c.Text, $"ll-grow-{Slug(c.Code)}")).ToList(),
            report.Selection.Strengths
                .Select(s => PupilG78V4Evidence.StrongestFor(profile, s.Code))
                .OfType<PupilG78V4Fact>()
                .Select(f => new PupilG78CompetencyExampleAnchor(f.Dimension, f.ItemId))
                .ToList());
    }

    /// <summary>Short labels of the sides the pupil really picked; never both sides of the same dimension.</summary>
    internal static IReadOnlyList<string> ImportantItems(PupilG78V4Profile profile)
        => PupilG78V4Dimensions.Environment
            .Select(d => PupilG78V4Evidence.FactsFor(profile, d)
                .Where(f => PupilG78V4Coherence.MayMentionSide(profile, f))
                .OrderByDescending(f => f.Strength)
                .FirstOrDefault())
            .OfType<PupilG78V4Fact>()
            .OrderByDescending(f => f.Strength)
            .Select(f => PupilG78V4Evidence.ShortEnvironmentLabel(f.ItemId, profile.Raw(f.ItemId)!.Value))
            .OfType<string>()
            .DefaultIfEmpty("Van alles wat")
            .ToList();

    private static string TileLabel(string modelKey, string language) => PupilVerhaalLocalized.Get(
        modelKey switch
        {
            "competence" => "LeerlingStory.Tile.ZoBenJij",
            "riasec" => "LeerlingStory.Tile.DitDoeJe",
            "values" => "LeerlingStory.Tile.Belangrijk",
            _ => "LeerlingStory.Tile.Thuis",
        },
        language);

    private static string Slug(string code) => WordStart().Replace(code, "-$1").ToLowerInvariant();

    [GeneratedRegex("(?<!^)([A-Z])")]
    private static partial Regex WordStart();
}
