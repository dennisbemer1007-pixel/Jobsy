using System.Reflection;
using Jobsy.Core.Contracts;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Web.Components.Candidate.Onboarding;
using Jobsy.Web.Components.Candidate.Discovery;
using Jobsy.Web.Localization;

namespace Jobsy.Tests;

/// <summary>Item banks, texts and scoring of the five separate adult tests.</summary>
public sealed class AdultTestModuleCatalogTests
{
    public static TheoryData<AssessmentKind, int, int, int> Sizes => new()
    {
        { AssessmentKind.Personality, 25, 50, 5 },
        { AssessmentKind.Competence, 24, 40, 8 },
        { AssessmentKind.Career, 30, 48, 6 },
        { AssessmentKind.Culture, 24, 36, 6 },
        { AssessmentKind.Values, 20, 40, 10 }
    };

    public static TheoryData<AssessmentKind> Kinds => new(AssessmentModuleCatalog.Kinds);

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Each_module_measures_every_scale_equally_often(AssessmentKind kind, int quick, int standard, int scales)
    {
        Assert.Equal(quick, AssessmentModuleCatalog.QuickCount(kind));
        Assert.Equal(standard, AssessmentModuleCatalog.StandardCount(kind));
        Assert.Equal(scales, AssessmentModuleCatalog.Scales(kind).Count);

        foreach (var length in new[] { quick, standard })
        {
            var perScale = AssessmentModuleCatalog.Items(kind).Take(length).GroupBy(i => i.Scale).ToList();
            Assert.Equal(scales, perScale.Count);
            Assert.All(perScale, group => Assert.Equal(length / scales, group.Count()));
        }

        Assert.Equal(Enumerable.Range(1, standard), AssessmentModuleCatalog.Items(kind).Select(i => i.Id));
    }

    [Fact]
    public void No_scale_or_question_is_shared_between_modules()
    {
        var scales = AssessmentModuleCatalog.Kinds.SelectMany(AssessmentModuleCatalog.Scales).ToList();
        Assert.Equal(scales.Count, scales.Distinct(StringComparer.Ordinal).Count());

        var nl = Catalog["nl"];
        var texts = AssessmentModuleCatalog.Kinds
            .SelectMany(kind => AssessmentModuleCatalog.Items(kind))
            .Where(item => item.Format != AssessmentItemFormat.Situation)
            .Select(item => nl[item.TextKey])
            .ToList();
        Assert.Equal(texts.Count, texts.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Every_text_of_a_module_exists_in_five_languages(AssessmentKind kind)
    {
        var keys = new List<string>();
        foreach (var item in AssessmentModuleCatalog.Items(kind))
        {
            keys.Add(item.TextKey);
            keys.AddRange(item.OptionTextKeys);
            keys.Add($"Module.Format.{item.Format}.Question");
            if (item.Format != AssessmentItemFormat.Situation)
            {
                keys.Add($"Module.Format.{item.Format}.Low");
                keys.Add($"Module.Format.{item.Format}.High");
            }
        }

        foreach (var scale in AssessmentModuleCatalog.Scales(kind))
        {
            keys.Add(AssessmentModuleCatalog.ScaleTextKey(kind, scale));
            keys.Add($"Module.Meaning.{scale}");
            if (kind == AssessmentKind.Culture)
            {
                keys.Add($"Module.Pole.{scale}.Low");
                keys.Add($"Module.Pole.{scale}.High");
            }
        }

        foreach (var lang in new[] { "nl", "en", "pl", "ro", "ar" })
        {
            Assert.All(keys.Distinct(), key => Assert.False(
                string.IsNullOrWhiteSpace(Catalog[lang].GetValueOrDefault(key)), $"{lang}: {key}"));
        }
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Agreeing_with_everything_does_not_produce_a_flattering_profile(AssessmentKind kind)
    {
        // Only modules with reverse items or centring can correct a "yes to everything" style.
        if (kind is not (AssessmentKind.Personality or AssessmentKind.Values))
        {
            return;
        }

        var answers = AssessmentModuleCatalog.Items(kind).ToDictionary(i => i.Id, i => i.MaxAnswer);
        var result = AssessmentModuleScorer.Score(kind, answers)!;
        Assert.True(result.FromStandard);
        Assert.All(result.Scales, scale => Assert.True(scale.Percent < AssessmentModuleScorer.PronouncedFrom, scale.Scale));
    }

    [Fact]
    public void Situation_answers_are_weighted_per_reaction()
    {
        var item = AssessmentModuleCatalog.Items(AssessmentKind.Competence).First(i => i.Format == AssessmentItemFormat.Situation);
        Assert.Equal(4, item.OptionTextKeys.Count);
        Assert.Equal(4, item.OptionWeights!.Count);
        Assert.True(item.IsValidAnswer(4));
        Assert.False(item.IsValidAnswer(5));
        Assert.Equal(item.OptionWeights[2], AssessmentModuleScorer.KeyedValue(item, 3));
    }

    [Fact]
    public void Personality_scores_the_pattern_of_the_answers_with_reverse_items()
    {
        var target = AssessmentModuleCatalog.PersonalityScales.Openness;
        var answers = AssessmentModuleCatalog.Items(AssessmentKind.Personality)
            .Where(i => i.Id <= AssessmentModuleCatalog.QuickCount(AssessmentKind.Personality))
            .ToDictionary(i => i.Id, i => i.Scale == target ? (i.Reverse ? 1 : 5) : 3);

        var result = AssessmentModuleScorer.Score(AssessmentKind.Personality, answers)!;

        Assert.Equal(100, result.Percent(target));
        Assert.Equal(ProfileBand.Pronounced, result.Scales.Single(s => s.Scale == target).Band);
        Assert.Equal(target, result.Top[0]);
        Assert.All(result.Scales.Where(s => s.Scale != target), s => Assert.Equal(50, s.Percent));
        Assert.False(result.FromStandard);
    }

    [Fact]
    public void Values_are_read_against_the_persons_own_average()
    {
        var items = AssessmentModuleCatalog.Items(AssessmentKind.Values)
            .Take(AssessmentModuleCatalog.QuickCount(AssessmentKind.Values)).ToList();
        var first = items[0].Scale;
        Dictionary<int, int> Answers(int preferred, int other)
            => items.ToDictionary(i => i.Id, i => i.Scale == first ? preferred : other);

        var critical = AssessmentModuleScorer.Score(AssessmentKind.Values, Answers(4, 2))!;
        var generous = AssessmentModuleScorer.Score(AssessmentKind.Values, Answers(6, 4))!;

        Assert.Equal(critical.Scales, generous.Scales);
        Assert.Equal(first, critical.Top[0]);

        var flat = AssessmentModuleScorer.Score(AssessmentKind.Values, Answers(5, 5))!;
        Assert.Empty(flat.Top);
        Assert.True(flat.CloseTogether);
    }

    [Fact]
    public void Half_finished_extension_keeps_the_quick_scan_result()
    {
        var quick = AssessmentModuleCatalog.QuickCount(AssessmentKind.Career);
        var answers = Enumerable.Range(1, quick).ToDictionary(id => id, id => id % 5 + 1);
        var before = AssessmentModuleScorer.Score(AssessmentKind.Career, answers)!;

        answers[quick + 1] = 5;
        var after = AssessmentModuleScorer.Score(AssessmentKind.Career, answers)!;

        Assert.False(after.FromStandard);
        Assert.Equal(before.Scales, after.Scales);
    }

    [Fact]
    public void Stored_result_reads_back_unchanged()
    {
        var answers = AssessmentModuleCatalog.Items(AssessmentKind.Culture).ToDictionary(i => i.Id, i => i.Id % 5 + 1);
        var result = AssessmentModuleScorer.Score(AssessmentKind.Culture, answers)!;
        var json = AssessmentModuleScorer.Serialize(result);
        var back = AssessmentModuleScorer.Deserialize(json)!;

        Assert.Equal(result.Scales, back.Scales);
        Assert.Equal(result.Top, back.Top);
        Assert.True(json.Length <= 2000, "ModuleScoresJson column holds 2000 characters.");
        Assert.Null(AssessmentModuleScorer.Deserialize("not json"));
        Assert.Null(AssessmentModuleScorer.Deserialize(null));
    }

    [Fact]
    public void Competence_axes_for_matching_never_include_a_personality_trait()
    {
        var answers = AssessmentModuleCatalog.Items(AssessmentKind.Competence).ToDictionary(i => i.Id, _ => 3);
        var scores = AssessmentModuleScorer.ToCompetencyScores(AssessmentModuleScorer.Score(AssessmentKind.Competence, answers))!;
        Assert.Null(scores.Extraversie);
        Assert.NotNull(scores.Samenwerken);
    }

    [Theory]
    [InlineData(24)]
    [InlineData(30)]
    [InlineData(20)]
    [InlineData(25)]
    public void Discovery_accepts_the_full_length_of_every_version(int count)
        => Assert.True(JourneyTestFlow.TryParseDepth(count.ToString(), out _));

    [Fact]
    public void Free_test_length_follows_the_version()
    {
        Assert.Equal(24, TestDepthRules.FullCount(AssessmentKind.Competence, AssessmentTestVersions.V4));
        Assert.Equal(25, TestDepthRules.FullCount(AssessmentKind.Competence, AssessmentTestVersions.V3));
        Assert.True(TestDepthRules.IsValidAnswer(AssessmentKind.Values, AssessmentTestVersions.V4, 1, 6));
        Assert.False(TestDepthRules.IsValidAnswer(AssessmentKind.Values, AssessmentTestVersions.V3, 1, 6));
        Assert.Equal([1, 2, 3, 4, 5], OnboardingMiniBlockCompletion.MiniQuestionIds(7, AssessmentTestVersions.V4));
    }

    private static Dictionary<string, Dictionary<string, string>> Catalog { get; } =
        (Dictionary<string, Dictionary<string, string>>)typeof(UiStrings)
            .GetField("Catalog", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
}
