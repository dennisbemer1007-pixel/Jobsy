using System.Net;
using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Infrastructure.Scholen.Passport;
using Jobsy.Web.Scholen;
using UglyToad.PdfPig;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Tests.Scholen;

/// <summary>Personality, all six skills and the four work-environment sliders of g78-4, for the pupil, in the PDF and for the parent.</summary>
public sealed class PupilG78V4ProfileSectionsTests
{
    private static readonly PupilStoryRenderer Renderer = new();

    [Fact]
    public void Every_pupil_gets_five_traits_four_preferences_and_each_skill_exactly_once()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(300))
        {
            var portrait = Portrait(PupilG78V4Fixtures.Completed(answers));

            Assert.Equal(D.Personality, portrait.Personality!.Select(s => s.Key));
            Assert.Equal(D.Environment, portrait.WorkPreferences!.Select(s => s.Key));
            Assert.Equal(
                D.Competencies.Order(StringComparer.Ordinal),
                portrait.Strengths.Concat(portrait.OtherSkills!).Concat(portrait.Growth).Select(s => s.Category).Order(StringComparer.Ordinal));
            Assert.All(portrait.OtherSkills!, s => Assert.False(string.IsNullOrWhiteSpace(s.WhatIs) || string.IsNullOrWhiteSpace(s.Text)));
        }
    }

    [Fact]
    public void Slider_answers_were_really_given_and_belong_to_that_slider()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(300))
        {
            var portrait = Portrait(PupilG78V4Fixtures.Completed(answers));
            foreach (var scale in portrait.Personality!.Concat(portrait.WorkPreferences!))
            {
                Assert.DoesNotContain('%', scale.Text + string.Concat(scale.Evidence));
                Assert.InRange(scale.Evidence.Count, 0, 2);
                Assert.Equal(PupilG78V4Profile.ItemIds(scale.Key), scale.EvidenceItemIds);
                var given = PupilG78V4Profile.ItemIds(scale.Key)
                    .Where(id => D.Environment.Contains(scale.Key) ? answers[id] != 3 : answers[id] >= 4)
                    .Select(id => PupilG78V4Evidence.Clause(id, answers[id]) + ".")
                    .ToList();
                Assert.All(scale.Evidence, e => Assert.Contains(e, given, StringComparer.OrdinalIgnoreCase));
            }
        }
    }

    [Fact]
    public void Slider_text_follows_the_side_and_never_contradicts_a_skill()
    {
        var clashes = 0;
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(300))
        {
            var profile = PupilG78V4Profile.FromAnswers(answers);
            var report = PupilG78V4Report.Build(profile);
            Assert.Empty(PupilG78V4Coherence.Lint(report));
            foreach (var scale in report.Personality)
            {
                var copy = PupilG78V4ScaleTexts.For(scale.Key);
                var mean = profile.Mean(scale.Key)!.Value;
                if (!PupilG78V4Coherence.MayMentionTrait(profile, report.Selection, scale.Key))
                {
                    clashes++;
                    Assert.Empty(scale.Evidence);
                    Assert.Contains("In je andere antwoorden zie je ook iets anders.", scale.Text, StringComparison.Ordinal);
                    continue;
                }

                Assert.Equal(mean >= 3.5 ? copy.Right : mean <= 2.5 ? copy.Left : copy.Middle, scale.Text);
            }
        }

        Assert.True(clashes > 0, "the fixtures never reach the clash rule");
    }

    [Fact]
    public void Solving_problems_has_its_own_block_in_every_role()
    {
        var copy = PupilG78CompetencyCopyCatalog.ForCategory(D.ProblemenOplossen);
        Assert.Equal("Problemen oplossen", copy?.Label);
        Assert.All(D.Competencies, c => Assert.NotNull(PupilG78CompetencyCopyCatalog.ForCategory(c)));

        foreach (var (score, isStrength) in new[] { (5, true), (1, false) })
        {
            var portrait = Portrait(PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Answers(3, (D.ProblemenOplossen, score))));
            var card = (isStrength ? portrait.Strengths : portrait.Growth).Single(s => s.Category == D.ProblemenOplossen);
            var text = PupilG78V4CompetencyTexts.For(D.ProblemenOplossen);
            Assert.Equal((text.Title, text.WhatIsIt), (card.Label, card.WhatIs));
            Assert.DoesNotContain(isStrength ? portrait.Growth : portrait.Strengths, s => s.Category == D.ProblemenOplossen);
            if (!isStrength)
            {
                Assert.Equal(text.PracticeTip, card.WeeklyTip);
            }
        }
    }

    [Theory]
    [InlineData("maker")]
    [InlineData("helper")]
    [InlineData("even")]
    public void Page_shows_the_new_sections_in_reading_order(string who)
    {
        var pupil = Pupil(who);
        var portrait = Portrait(pupil);
        var html = Page(pupil, portrait);
        var text = Text(html);

        Assert.Equal(9, Regex.Count(html, "<article class=\"dbj-scale\""));
        Assert.Equal(6, Regex.Count(html, "data-testid=\"g78-skill\""));
        Assert.All(portrait.Personality!.Concat(portrait.WorkPreferences!), s =>
        {
            Assert.Contains(s.Text, text, StringComparison.Ordinal);
            Assert.Contains(s.LeftEnd, text, StringComparison.Ordinal);
            Assert.Contains(s.RightEnd, text, StringComparison.Ordinal);
        });
        string[] order = ["Hoe jij bent", "Jouw vaardigheden", "Oefentip voor deze week", "Waar en hoe jij graag werkt", "Beroepen om eens te bekijken"];
        Assert.Equal(order.Order(Comparer<string>.Create((a, b) => text.LastIndexOf(a, StringComparison.Ordinal).CompareTo(text.LastIndexOf(b, StringComparison.Ordinal)))), order);
        Assert.DoesNotContain('%', text);
        Assert.DoesNotContain("Leerling.G78", text, StringComparison.Ordinal);
        Assert.DoesNotContain("ll-g78-strengths-more", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("maker")]
    [InlineData("helper")]
    [InlineData("even")]
    public void Parent_sees_the_same_profile_as_the_child(string who)
    {
        var pupil = Pupil(who);
        var portrait = Portrait(pupil);
        var html = OuderSsrHtml.RenderPassport(
            G78ContrastScreenshotHarness.NlCulture(), PupilPassportWebMapper.ToGroep78Web(Passport(pupil), enabled: true), null);
        var text = Text(html);

        Assert.All(portrait.Personality!.Concat(portrait.WorkPreferences!), s =>
        {
            Assert.Contains(s.Title, text, StringComparison.Ordinal);
            Assert.Contains(s.Text, text, StringComparison.Ordinal);
            Assert.All(s.Evidence, e => Assert.Contains(e, text, StringComparison.Ordinal));
        });
        Assert.All(portrait.Strengths.Concat(portrait.OtherSkills!).Concat(portrait.Growth), s =>
        {
            Assert.Equal(1, Regex.Count(html, $"<h4 class=\"lp-g78-skill__title\">{Regex.Escape(WebUtility.HtmlEncode(s.Label))}</h4>"));
            Assert.Contains(s.WhatIs, text, StringComparison.Ordinal);
        });
        Assert.All(portrait.Growth, s => Assert.Contains(s.WeeklyTip!, text, StringComparison.Ordinal));
        Assert.DoesNotContain('%', text);
        Assert.DoesNotContain("LeerlingPassport.", text, StringComparison.Ordinal);
        Assert.DoesNotMatch(@"<(p|li|h3|h4|span)[^>]*></\1>", Regex.Replace(html, "<span class=\"(lp-g78-scale__dot|box)\"[^>]*></span>", ""));
    }

    [Theory]
    [InlineData("nl")]
    [InlineData("en")]
    public void Passport_pdf_prints_personality_skills_and_sliders(string language)
    {
        foreach (var who in new[] { "maker", "helper", "even" })
        {
            var pupil = Pupil(who);
            var portrait = Portrait(pupil);
            using var doc = PdfDocument.Open(new PupilPassportPdfService().Render(Passport(pupil, language)));
            var text = Squeeze(string.Concat(doc.GetPages().Select(p => p.Text)));

            Assert.Equal(7, doc.NumberOfPages);
            Assert.All(portrait.Personality!.Concat(portrait.WorkPreferences!), s =>
            {
                Assert.Contains(Squeeze(s.Text), text, StringComparison.Ordinal);
                Assert.All(s.Evidence, e => Assert.Contains(Squeeze(e), text, StringComparison.Ordinal));
            });
            Assert.All(portrait.Strengths.Concat(portrait.OtherSkills!).Concat(portrait.Growth), s =>
            {
                Assert.Contains(Squeeze(s.Label), text, StringComparison.Ordinal);
                Assert.Contains(Squeeze(s.WhatIs), text, StringComparison.Ordinal);
            });
            Assert.DoesNotContain('%', text);
        }
    }

    [Fact]
    public void Passport_keeps_seven_pages_for_very_different_pupils()
    {
        var answers = PupilG78V4Fixtures.DiversePupils(40).ToList();
        var tooLong = answers.Select((a, i) =>
            {
                var pupil = PupilG78V4Fixtures.Completed(a);
                pupil.Progress.LikesJson = """["techniek","dieren","sport"]""";
                using var doc = PdfDocument.Open(new PupilPassportPdfService().Render(Passport(pupil)));
                // The fixed footer is 7 pt; the smallest card text is 8 pt before scaling.
                var smallest = doc.GetPages().Select(p => p.Letters.Where(l => l.PointSize > 7.01 || l.PointSize < 6.99).Min(l => l.PointSize)).ToList();
                return doc.NumberOfPages == 7 && smallest.Min() >= 7 ? null : $"{i}: {doc.NumberOfPages} {string.Join(" | ", smallest.Select(s => s.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)))}";
            })
            .OfType<string>()
            .ToList();

        Assert.True(tooLong.Count == 0, $"{tooLong.Count} of {answers.Count}\n{string.Join('\n', tooLong)}");
    }

    [Fact]
    public void Parent_page_loads_the_passport_stylesheet()
        => Assert.Contains(
            "/css/features/leerling-paspoort-g78.css",
            OuderSsrHtml.RenderDocument(G78ContrastScreenshotHarness.NlCulture(), "Ouder", ""),
            StringComparison.Ordinal);

    [Fact]
    public void Older_versions_keep_their_own_page_and_passport()
    {
        var pupil = PupilG78V3PortraitFixtures.Mockup();
        var portrait = PupilG78Portrait.Build(pupil.Result, pupil.Progress);
        Assert.Null(portrait.Personality);
        Assert.Null(portrait.WorkPreferences);
        Assert.Null(portrait.OtherSkills);

        var web = PupilPassportWebMapper.ToGroep78Web(Passport((pupil.Result, pupil.Progress)), enabled: true);
        Assert.Null(web.Skills);
        var html = PupilG78PassportSsrHtml.Render(web, G78ContrastScreenshotHarness.NlCulture());
        Assert.DoesNotContain("lp-g78-scale", html, StringComparison.Ordinal);
        Assert.Contains("lp-g78__str", html, StringComparison.Ordinal);
    }

    private static (PupilResult Result, PupilProgress Progress) Pupil(string who) => PupilG78V4Fixtures.Completed(who switch
    {
        "maker" => PupilG78V4Fixtures.Maker(),
        "helper" => PupilG78V4Fixtures.QuietHelper(),
        _ => PupilG78V4Fixtures.Raw(3),
    });

    private static PupilG78PortraitDto Portrait((PupilResult Result, PupilProgress Progress) pupil)
        => PupilG78Portrait.Build(pupil.Result, pupil.Progress);

    private static string Text(string html) => WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", " "));

    private static string Squeeze(string text) => Regex.Replace(text, @"\s+", "");

    private static string Page((PupilResult Result, PupilProgress Progress) pupil, PupilG78PortraitDto portrait)
        => PupilDitBenJijSsrHtml.BuildBody(
            new PupilResultPageDto(
                "8A", "DEMO-CODE", "Demo OBS", Renderer.Render(pupil.Result, pupil.Progress, "nl"), [], [], null, null,
                QuestionSet: PupilQuestionSet.Groep78, G78Portrait: portrait),
            G78ContrastScreenshotHarness.NlCulture(),
            groep78: true,
            "koraalrif",
            new PupilQuestionSetRegistry(),
            passportV2: true,
            "/leerling/pdf");

    private static PupilPassportPdfModel Passport((PupilResult Result, PupilProgress Progress) pupil, string language = "nl")
        => new PupilPassportPdfModelBuilder(Renderer).Build(
            new PupilCode { Id = pupil.Result.PupilCodeId, Status = PupilCodeStatus.Completed, Result = pupil.Result, Progress = pupil.Progress },
            new SchoolClass { Name = "8A", Level = SchoolLevel.Groep78, Year = 8, QuestionSet = PupilQuestionSet.Groep78 },
            "Demo OBS",
            "28A-Z7K",
            null,
            language);
}
