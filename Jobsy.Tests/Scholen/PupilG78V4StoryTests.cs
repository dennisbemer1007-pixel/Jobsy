using System.Text.RegularExpressions;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Scholen.Passport;
using UglyToad.PdfPig;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Tests.Scholen;

/// <summary>"Dit ben jij" in four paragraphs: who you are, what gives energy, what you are good at, where you feel at home.</summary>
public sealed class PupilG78V4StoryTests
{
    private static readonly string[][] AllowedDimensions =
    [
        [.. D.Personality],
        [.. D.Interests],
        [.. D.Competencies, D.Extraversie],
        [.. D.Environment, D.Extraversie, D.Samenwerken],
    ];

    [Fact]
    public void Every_paragraph_tells_its_own_part_from_the_pupils_own_answers()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(1500))
        {
            var profile = PupilG78V4Profile.FromAnswers(answers);
            var story = PupilG78V4StoryBuilder.Story(profile, PupilG78V4Selection.From(profile));

            Assert.Equal([1, 2, 3, 4], story.Select(l => l.Paragraph).Distinct());
            Assert.All(story, l =>
            {
                Assert.NotEmpty(l.EvidenceItemIds);
                Assert.All(l.EvidenceItemIds, id =>
                {
                    Assert.True(answers.ContainsKey(id));
                    Assert.Contains(PupilG78V4Profile.Question(id).Category, AllowedDimensions[l.Paragraph - 1]);
                });
                Assert.DoesNotMatch(@"%|\d|\b(score|profiel|competentie|dimensie|RIASEC|extravert|introvert|neurotisch)", l.Text);
                Assert.DoesNotMatch(@"\.\.|, \.|  |: \.|undefined", l.Text);
            });
            Assert.Equal(story.Count, story.Select(l => l.Text).Distinct().Count());
        }
    }

    [Fact]
    public void Last_paragraph_is_about_the_place_and_ends_with_something_to_take_along()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(300))
        {
            var paragraph = Paragraphs(answers)[3];
            Assert.StartsWith("En waar voel jij je thuis? ", paragraph, StringComparison.Ordinal);
            Assert.Matches(@"Neem dit mee: op een plek waar [^.]+, kun jij lekker bezig zijn\.$", paragraph);
        }
    }

    [Fact]
    public void Quiet_place_and_lively_place_never_stand_together()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(3000))
        {
            var paragraph = Paragraphs(answers)[3];
            var quiet = Regex.IsMatch(paragraph, "rustige plek|lekker rustig is|heel fijn rustig");
            var lively = Regex.IsMatch(paragraph, "levendige plek|waar veel gebeurt");
            Assert.False(quiet && lively, paragraph);
        }
    }

    [Fact]
    public void A_strength_is_never_shown_with_an_answer_that_says_the_opposite()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(1500))
        {
            var profile = PupilG78V4Profile.FromAnswers(answers);
            var examples = PupilG78V4StoryBuilder.Story(profile, PupilG78V4Selection.From(profile))
                .Where(l => l.Text.StartsWith("Dat merk je bijvoorbeeld zo:", StringComparison.Ordinal));
            Assert.All(examples.SelectMany(l => l.EvidenceItemIds), id =>
            {
                Assert.False(PupilG78V4Profile.Question(id).Reverse);
                Assert.True(answers[id] >= 4);
            });
        }
    }

    [Fact]
    public void Maker_reads_a_warm_story_in_four_paragraphs()
        => Assert.Equal(
        [
            "Je vindt het na een drukke schooldag fijn om even rustig alleen te zijn. Soms probeer je iets nieuws, soms kies je voor wat je al kent.",
            "Je krijgt energie van doen en maken. Ook onderzoeken en uitpluizen vind je leuk. Dat zie je terug in je antwoorden: je vindt iets kapots uit elkaar halen en weer maken superleuk, en proefjes doen leuk.",
            "Je sterkste kanten zijn problemen oplossen, en ook doorzetten. Dat merk je bijvoorbeeld zo: je zoekt bijna altijd rustig uit waar een probleem precies zit, en je blijft vaak op verschillende manieren proberen tot het lukt. In communiceren kun je nog groeien. Met kleine stapjes kom je al een heel eind.",
            "En waar voel jij je thuis? Je kunt heel fijn rustig en zelfstandig werken, en je voelt je het best op een rustige plek. Neem dit mee: op een plek waar de regels duidelijk zijn en je ook zelf mag kiezen, en waar iets doen voor een ander en een mooi resultaat allebei meetellen, kun jij lekker bezig zijn.",
        ],
        Paragraphs(PupilG78V4Fixtures.Maker()));

    /// <summary>The longest stories of 3000 pupils, plus every extreme pupil.</summary>
    [Fact]
    public void Four_paragraphs_fit_on_page_one_for_the_longest_stories()
    {
        var longest = Enumerable.Range(1, 3000)
            .Select(PupilG78V4Fixtures.Random)
            .OrderByDescending(a => Paragraphs(a).Sum(p => p.Length))
            .Take(12);
        foreach (var answers in longest.Concat(PupilG78V4Fixtures.DiversePupils(0).Take(10)))
        {
            var model = Passport(answers);
            using var doc = PdfDocument.Open(new PupilPassportPdfService().Render(model));
            var cover = doc.GetPage(1);
            var text = Squeeze(cover.Text);
            var paragraphs = model.G78Portrait!.StoryParagraphs;

            Assert.Equal(4, paragraphs.Count);
            Assert.All(paragraphs, p => Assert.Contains(Squeeze(PupilG78Portrait.WithoutEmphasis(p)), text, StringComparison.Ordinal));
            Assert.Contains(Squeeze("Over dit paspoort"), text, StringComparison.Ordinal);
            Assert.Contains(Squeeze("Om over te praten"), text, StringComparison.Ordinal);
            Assert.Contains(Squeeze("Hoe jij bent"), Squeeze(doc.GetPage(2).Text), StringComparison.Ordinal);
            Assert.Equal(7, doc.NumberOfPages);

            var storySize = cover.Letters.GroupBy(l => Math.Round(l.PointSize, 1)).MaxBy(g => g.Count())!.Key;
            Assert.True(storySize >= 10, $"story is {storySize} pt");
            Assert.All(cover.Letters, l =>
            {
                Assert.InRange(l.BoundingBox.Left, 0, cover.Width);
                Assert.InRange(l.BoundingBox.Right, 0, cover.Width);
                Assert.InRange(l.BoundingBox.Bottom, 0, cover.Height);
            });
        }
    }

    private static IReadOnlyList<string> Paragraphs(IReadOnlyDictionary<int, int> answers)
    {
        var (result, progress) = PupilG78V4Fixtures.Completed(answers);
        return PupilG78Portrait.Build(result, progress).StoryParagraphs;
    }

    private static string Squeeze(string text) => Regex.Replace(text, @"\s+", "");

    private static PupilPassportPdfModel Passport(IReadOnlyDictionary<int, int> answers)
    {
        var (result, progress) = PupilG78V4Fixtures.Completed(answers);
        return new PupilPassportPdfModelBuilder(new PupilStoryRenderer()).Build(
            new PupilCode { Id = result.PupilCodeId, Status = PupilCodeStatus.Completed, Result = result, Progress = progress },
            new SchoolClass { Name = "8A", Level = SchoolLevel.Groep78, Year = 8, QuestionSet = PupilQuestionSet.Groep78 },
            "Demo OBS",
            "28A-Z7K",
            null);
    }
}
