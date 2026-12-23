using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Scholen;

namespace Jobsy.Core.Scholen.PupilPassport;

/// <summary>Shared strength/growth picks for G78 web + passport (one FactStory pipeline).</summary>
public static class PupilG78PassportCompetencySections
{
    public const int BeroepssoortDisplayCount = 4;

    public static (IReadOnlyList<PupilPassportStrength> Strengths, IReadOnlyList<(string Label, string Why)> Growth)
        FromFactStory(PupilG78StoryPackage pkg, PupilResult result, PupilProgress? progress)
    {
        var growth = pkg.GrowthCompetencies;
        var growthCategories = growth.Select(g => g.Category).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var growthLabels = growth.Select(g => g.Label.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var strengthCategories = new List<string>();
        foreach (var anchor in pkg.CompetencyExamples)
        {
            if (growthCategories.Contains(anchor.Category)
                || strengthCategories.Contains(anchor.Category, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            var label = PupilG78CompetencyNarrative.KidLabelTitle(anchor.Category);
            if (growthLabels.Contains(label))
            {
                continue;
            }

            strengthCategories.Add(anchor.Category);
            if (strengthCategories.Count >= 3)
            {
                break;
            }
        }

        if (strengthCategories.Count < 3 && progress is not null)
        {
            var answers = ParseAnswers(progress.AnswersJson);
            var contrast = PupilG78ScoringCapabilities.UsesContrastStoryPipeline(result);
            foreach (var cat in PupilG78ContentAllocation.StoryStrongCategories(
                         answers,
                         growthCategories,
                         contrastV2: contrast,
                         result: result))
            {
                if (strengthCategories.Count >= 3)
                {
                    break;
                }

                if (growthCategories.Contains(cat)
                    || growthLabels.Contains(PupilG78CompetencyNarrative.KidLabelTitle(cat)))
                {
                    continue;
                }

                if (!strengthCategories.Contains(cat, StringComparer.OrdinalIgnoreCase))
                {
                    strengthCategories.Add(cat);
                }
            }
        }

        strengthCategories = strengthCategories
            .Where(cat => !growthCategories.Contains(cat))
            .Where(cat => !growthLabels.Contains(PupilG78CompetencyNarrative.KidLabelTitle(cat)))
            .Take(3)
            .ToList();

        var growthItems = growth
            .Take(4)
            .Select(g => (g.Label.Trim(), g.WhyExplanation.Trim()))
            .Where(x => !string.IsNullOrWhiteSpace(x.Item1) && !string.IsNullOrWhiteSpace(x.Item2))
            .ToList();

        var strengths = PupilPassportStrengths.ForG78StoryCompetencies(strengthCategories)
            .Where(s => !growthLabels.Contains(s.Title.Trim()))
            .ToList();
        return (strengths, growthItems);
    }

    public static IReadOnlyList<string> FindStrengthGrowthLabelOverlaps(
        IReadOnlyList<PupilPassportStrength> strengths,
        IReadOnlyList<(string Label, string Why)> growth)
    {
        var growthLabels = growth.Select(g => g.Label.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return strengths
            .Where(s => growthLabels.Contains(s.Title.Trim()))
            .Select(s => s.Title)
            .ToList();
    }

    private static IReadOnlyDictionary<string, int> ParseAnswers(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>(StringComparer.Ordinal);
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json)
                   ?? new Dictionary<string, int>(StringComparer.Ordinal);
        }
        catch (JsonException)
        {
            return new Dictionary<string, int>(StringComparer.Ordinal);
        }
    }

}
