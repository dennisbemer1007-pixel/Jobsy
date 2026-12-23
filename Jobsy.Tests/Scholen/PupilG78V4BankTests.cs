using System.Text.RegularExpressions;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Tests.Scholen;

/// <summary>The bank against docs/g78-4/blauwdruk-g78-4.md: same ids, texts, sides, reverse flags, worlds and answer words.</summary>
public sealed partial class PupilG78V4BankTests
{
    private static readonly PupilQuestionBankG78V4 Bank = new();
    private static readonly string[] Blueprint = File.ReadAllLines(
        Path.Combine(G78ContrastScreenshotHarness.RepoRoot(), "docs/g78-4/blauwdruk-g78-4.md"));

    [Fact]
    public void Bank_has_the_80_unique_ids_9401_to_9480_in_order()
        => Assert.Equal(Enumerable.Range(9401, 80), Bank.Questions.Select(q => q.Id));

    [Fact]
    public void Worlds_have_20_24_24_and_12_items()
    {
        var def = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V4);
        Assert.Equal(
            [("koraalrif", 20), ("schatgrot", 24), ("vuurtoren", 24), ("lagune", 12)],
            def.Worlds.Select(w => (w.WorldKey, w.ItemCount)));
        foreach (var world in def.Worlds)
        {
            Assert.Equal(world.ItemCount, def.Bank.AllItems.Count(i => i.WorldKey == world.WorldKey));
        }
    }

    [Fact]
    public void Breaks_fall_between_worlds()
    {
        var def = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V4);
        Assert.Equal(44, def.IslandAfter);
        Assert.Equal([20, 44, 68], def.PuzzleSlots.Select(p => p.AfterItem));
    }

    [Fact]
    public void Every_item_has_a_stel_je_voor_text()
    {
        foreach (var item in Bank.AllItems)
        {
            Assert.StartsWith("Stel je voor", Text(item.ImagineKey), StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Every_text_reverse_flag_and_world_is_literally_the_blueprint()
    {
        var checkedItems = 0;
        var world = "";
        var category = "";
        for (var i = 0; i < Blueprint.Length; i++)
        {
            if (WorldHeading().Match(Blueprint[i]) is { Success: true } w)
            {
                world = w.Groups[1].Value;
            }
            else if (CategoryHeading().Match(Blueprint[i]) is { Success: true } c)
            {
                category = c.Groups[1].Value;
            }

            if (ItemLine().Match(Blueprint[i]) is not { Success: true } m)
            {
                continue;
            }

            var question = Bank.Questions.Single(q => q.Id == int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture));
            Assert.Equal(world, question.World.ToString());
            Assert.Equal(category, question.Category);
            Assert.Equal(m.Groups[2].Value == "-", question.Reverse);
            if (question.TextKeyB is null)
            {
                Assert.Equal(Quoted(Blueprint[i]), Text(question.TextKeyA));
                Assert.Equal(Quoted(Blueprint[i + 1]), Text(question.ExampleKey));
            }
            else
            {
                Assert.Equal(Quoted(Blueprint[i + 1]), Text(question.TextKeyA));
                Assert.Equal(Quoted(Blueprint[i + 2]), Text(question.TextKeyB));
                Assert.Equal(Quoted(Blueprint[i + 3]), Text(question.ExampleKey));
            }

            checkedItems++;
        }

        Assert.Equal(80, checkedItems);
    }

    [Fact]
    public void Reverse_items_are_two_per_big_five_trait_and_one_per_competency()
    {
        foreach (var trait in PupilG78V4Dimensions.Personality)
        {
            var items = Bank.Questions.Where(q => q.Category == trait).ToList();
            Assert.Equal(4, items.Count);
            Assert.Equal(2, items.Count(q => q.Reverse));
        }

        Assert.All(PupilG78V4Dimensions.Competencies, d => Assert.Single(Bank.Questions, q => q.Category == d && q.Reverse));
        Assert.DoesNotContain(Bank.Questions, q => q.World is PupilWorld.Schatgrot or PupilWorld.Lagune && q.Reverse);
    }

    [Fact]
    public void Every_dimension_has_its_own_items()
    {
        Assert.All(PupilG78V4Dimensions.Interests, d => Assert.Equal(4, Bank.Questions.Count(q => q.Category == d)));
        Assert.All(PupilG78V4Dimensions.Competencies, d => Assert.Equal(4, Bank.Questions.Count(q => q.Category == d)));
        Assert.All(PupilG78V4Dimensions.Environment, d => Assert.Equal(3, Bank.Questions.Count(q => q.Category == d)));
    }

    [Theory]
    [InlineData("koraalrif", PupilAnswerScaleKind.Agreement, "Deel 1")]
    [InlineData("schatgrot", PupilAnswerScaleKind.Interest, "Deel 2")]
    [InlineData("vuurtoren", PupilAnswerScaleKind.Frequency, "Deel 3")]
    [InlineData("lagune", PupilAnswerScaleKind.Preference, "Deel 4")]
    public void Answer_words_are_literally_the_blueprint(string world, PupilAnswerScaleKind kind, string heading)
    {
        var scale = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V4).AnswerScaleFor(world);
        Assert.Equal(kind, scale.Kind);

        var start = Array.FindIndex(Blueprint, l => l.StartsWith($"### {heading}", StringComparison.Ordinal));
        var line = Blueprint.Skip(start).First(l => l.StartsWith("`1` = ", StringComparison.Ordinal));
        var expected = line.Split(" · ").Select(part => part[(part.IndexOf('=', StringComparison.Ordinal) + 2)..].Trim());
        Assert.Equal(expected, scale.Labels.OrderBy(l => l.Value).Select(l => PupilG78V4UiStrings.Nl[l.Key]));
    }

    [Fact]
    public void Competency_texts_are_literally_the_blueprint()
    {
        var blueprint = string.Join('\n', Blueprint).Replace("*\"", "\"", StringComparison.Ordinal).Replace("\"*", "\"", StringComparison.Ordinal);
        Assert.Equal(PupilG78V4Dimensions.Competencies, PupilG78V4CompetencyTexts.All.Select(t => t.Code));
        foreach (var text in PupilG78V4CompetencyTexts.All)
        {
            Assert.Contains(text.Title, blueprint, StringComparison.Ordinal);
            Assert.Contains($"**Wat is deze competentie?** {text.WhatIsIt}", blueprint, StringComparison.Ordinal);
            Assert.Contains($"**Als dit een kracht van jou is:** {text.Strength}", blueprint, StringComparison.Ordinal);
            Assert.Contains($"**Als je hier nog in kunt groeien:** {text.GrowthOpening} {text.GrowthRest}", blueprint, StringComparison.Ordinal);
            Assert.Contains($"**Oefentip voor deze week:** {text.PracticeTip}", blueprint, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Interest_texts_are_literally_the_blueprint()
    {
        Assert.Equal(PupilG78V4Dimensions.Interests.Order(StringComparer.Ordinal), PupilG78V4InterestTexts.All.Select(t => t.Code).Order(StringComparer.Ordinal));
        foreach (var text in PupilG78V4InterestTexts.All)
        {
            var title = PupilG78PortraitPhrases.ForInterest(text.Code).Title;
            var start = Array.IndexOf(Blueprint, $"#### {title} (`{text.Code}`)");
            Assert.True(start > 0, title);
            Assert.Equal(
                [$"- **Tekst:** {text.Text}", $"- **Kop:** {text.Lead}", $"- **Kreeft:** {text.Coach}", $"- **Label:** {text.Tag}"],
                Blueprint.Skip(start + 1).Take(4));
        }
    }

    [Fact]
    public void Slider_texts_are_literally_the_blueprint()
    {
        Assert.Equal([.. PupilG78V4Dimensions.Personality, .. PupilG78V4Dimensions.Environment], PupilG78V4ScaleTexts.All.Select(t => t.Code));
        foreach (var text in PupilG78V4ScaleTexts.All)
        {
            var start = Array.IndexOf(Blueprint, $"#### {text.Title} (`{text.Code}`)");
            Assert.True(start > 0, text.Title);
            Assert.Equal(
                [
                    $"- **Uitleg:** {text.Explains}",
                    $"- **Kanten:** {text.LeftEnd} ↔ {text.RightEnd}",
                    $"- **Links:** {text.Left}",
                    $"- **Midden:** {text.Middle}",
                    $"- **Rechts:** {text.Right}",
                ],
                Blueprint.Skip(start + 1).Take(5));
        }
    }

    /// <summary>The expert review: each sharpened item measures only its own construct, in plain words.</summary>
    [Theory]
    [InlineData(9409, "Vriendelijkheid", true, "eerlijk|gevoelens kwetst|zeg")]
    [InlineData(9419, "Vriendelijkheid", true, "win|beste|wedstrijd")]
    [InlineData(9468, "CreatiefDenken", true, "liever|leuk|fijn")]
    [InlineData(9480, "EnvBetekenisVsResultaat", false, "sfeer|gezellig|samen|team")]
    [InlineData(9443, "Enterprising", false, "debat|overtuig")]
    [InlineData(9415, "Stabiliteit", false, "te boven")]
    [InlineData(9437, "Enterprising", false, "knopen|doorhak")]
    [InlineData(9432, "Conventional", false, "rolletjes")]
    public void Sharpened_items_keep_their_construct_and_lose_the_other_one(int id, string construct, bool reverse, string banned)
    {
        var question = Bank.Questions.Single(q => q.Id == id);
        Assert.EndsWith(construct, question.Category, StringComparison.Ordinal);
        Assert.Equal(reverse, question.Reverse);
        var text = Text(question.TextKeyA) + (question.TextKeyB is null ? "" : " " + Text(question.TextKeyB));
        Assert.DoesNotMatch($"(?i)({banned})", text);
    }

    [Fact]
    public void New_sessions_get_g78_4_and_older_sessions_keep_their_own_version()
    {
        Assert.Equal(PupilG78ScoringVersions.V4, PupilG78ScoringVersions.NormalizeOrDefault(null, contrastEnabledForNewSessions: true));
        Assert.Equal(PupilG78ScoringVersions.V1, PupilG78ScoringVersions.NormalizeOrDefault(null, contrastEnabledForNewSessions: false));
        foreach (var version in new[] { PupilG78ScoringVersions.V1, PupilG78ScoringVersions.V2, PupilG78ScoringVersions.V3 })
        {
            Assert.Equal(version, PupilG78ScoringVersions.NormalizeOrDefault(version, contrastEnabledForNewSessions: true));
            Assert.Equal(version, new PupilQuestionSetRegistry().GetGroep78(version).ScoringVersion);
        }
    }

    [Fact]
    public void Unpinned_answers_are_recognised_by_their_item_ids()
    {
        Assert.Equal(
            PupilG78ScoringVersions.V4,
            PupilG78SessionVersions.InferScoringVersionFromAnswers(Bank.AllItems.ToDictionary(i => i.Id, _ => 4)));
        Assert.Equal(
            PupilG78ScoringVersions.V3,
            PupilG78SessionVersions.InferScoringVersionFromAnswers(new PupilQuestionBankG78V3().AllItems.ToDictionary(i => i.Id, _ => 4)));
    }

    [Fact]
    public void Item_ids_are_not_used_by_an_older_bank()
    {
        var older = new PupilQuestionBankG78V3().AllItems
            .Concat(new PupilQuestionBankG78V2().AllItems)
            .Concat(new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V1).Bank.AllItems)
            .Select(i => i.Id);
        Assert.Empty(Bank.AllItems.Select(i => i.Id).Intersect(older));
    }

    private static string Text(string? key)
    {
        Assert.NotNull(key);
        Assert.True(PupilQuestionBankNlStringsG78V4.TryGet(key, out var text), key);
        return text;
    }

    private static string Quoted(string line) => QuotedText().Match(line).Groups[1].Value;

    [GeneratedRegex(@"^### Deel \d — `PupilWorld\.(\w+)`")]
    private static partial Regex WorldHeading();

    [GeneratedRegex(@"^#### \d\w\..*`(\w+)`")]
    private static partial Regex CategoryHeading();

    [GeneratedRegex(@"^- \*\*(94\d\d)\*\*(?: \(`([+-])`)?")]
    private static partial Regex ItemLine();

    [GeneratedRegex("\\*\"(.+)\"\\*\\s*$")]
    private static partial Regex QuotedText();
}
