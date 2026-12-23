using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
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

namespace Jobsy.Tests.Scholen;

/// <summary>g78-4 on the shared "Dit ben jij" page and passport, which were designed around the g78-3 competencies.</summary>
public sealed class PupilG78V4PortraitTests
{
    private static readonly PupilStoryRenderer Renderer = new();
    private static readonly JsonSerializerOptions Readable = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    [Fact]
    public void Portrait_is_complete_and_never_contradicts_itself()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(200))
        {
            var pupil = PupilG78V4Fixtures.Completed(answers);
            var portrait = PupilG78Portrait.Build(pupil.Result, pupil.Progress);

            Assert.DoesNotContain('%', JsonSerializer.Serialize(portrait, Readable));
            Assert.NotEmpty(portrait.StoryParagraphs);
            Assert.Equal(4, portrait.Themes.Count);
            Assert.InRange(portrait.Strengths.Count, 2, 3);
            Assert.InRange(portrait.Growth.Count, 1, 2);
            Assert.Empty(portrait.Strengths.Select(s => s.Category).Intersect(portrait.Growth.Select(g => g.Category)));
            Assert.All(portrait.Strengths.Concat(portrait.Growth), c =>
            {
                Assert.Contains(c.Category, PupilG78V4Dimensions.Competencies);
                Assert.False(string.IsNullOrWhiteSpace(c.WhatIs));
                Assert.False(string.IsNullOrWhiteSpace(c.Text));
                Assert.DoesNotContain(c.WhatIs, c.Text, StringComparison.Ordinal);
            });
            Assert.All(portrait.Growth, g => Assert.False(string.IsNullOrWhiteSpace(g.WeeklyTip)));
            Assert.Equal(5, portrait.Jobs.Count);
            Assert.All(portrait.Jobs, j => Assert.False(string.IsNullOrWhiteSpace(j.Reason) || string.IsNullOrWhiteSpace(j.CategoryPill)));
            Assert.InRange(portrait.Sectors.Count, 3, 4);
        }
    }

    [Fact]
    public void Portrait_only_calls_an_interest_clear_when_the_answers_say_so()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(200))
        {
            var pupil = PupilG78V4Fixtures.Completed(answers);
            var portrait = PupilG78Portrait.Build(pupil.Result, pupil.Progress);
            Assert.All(portrait.Interests, i => Assert.True(
                PupilG78V4Profile.ItemIds(PupilG78V4Dimensions.InterestFor(i.Letter)).Average(id => answers[id]) >= PupilG78V4Selection.InterestMin));
        }
    }

    [Fact]
    public void Page_and_passport_name_the_same_jobs_in_the_same_order()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(60))
        {
            var pupil = PupilG78V4Fixtures.Completed(answers);
            var portrait = PupilG78Portrait.Build(pupil.Result, pupil.Progress);
            var model = Passport(pupil);

            Assert.Equal(portrait.Jobs.Select(j => j.JobKey), PupilG78CareerScoring.TopJobMatches(pupil.Result, pupil.Progress, PupilVakScores.Parse(pupil.Progress.VakScoresJson)).Select(m => m.JobKey));
            Assert.Equal(portrait.Jobs.Select(j => (j.Title, j.Reason)), model.OccupationCards!.Select(c => (c.Title, c.WhyFit!)));
            Assert.Equal(portrait.Sectors.Select(s => s.Title), model.BeroepssoortRanks!.Select(b => b.Title));
        }
    }

    [Fact]
    public void Page_renders_every_kind_of_pupil_without_percentages_or_raw_keys()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(60))
        {
            var html = Page(PupilG78V4Fixtures.Completed(answers));
            var text = WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", " "));
            Assert.DoesNotContain('%', text);
            Assert.DoesNotContain("**", text, StringComparison.Ordinal);
            Assert.DoesNotContain("Leerling.G78", text, StringComparison.Ordinal);
            Assert.Equal(4, Regex.Count(html, "<article class=\"dbj-theme-card "));
            Assert.Equal(4, Regex.Count(html, "data-testid=\"ll-g78-result-job\""));
            Assert.Contains("dbj-growth-card", html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Passport_keeps_seven_pages_with_competencies_and_four_workplace_sliders()
    {
        var model = Passport(PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Maker()));
        using var doc = PdfDocument.Open(new PupilPassportPdfService().Render(model));
        var pages = doc.GetPages().Select(p => Squeeze(p.Text)).ToList();
        var text = string.Concat(pages);

        Assert.Contains(pages, p => p.Contains(Squeeze("Jouw vaardigheden"), StringComparison.Ordinal));
        Assert.All(model.G78Portrait!.Strengths.Concat(model.G78Portrait.Growth), c =>
        {
            Assert.Contains(Squeeze(c.WhatIs), text, StringComparison.Ordinal);
            Assert.Contains(Squeeze(c.Text), text, StringComparison.Ordinal);
        });
        Assert.All(model.CultureSliders!, s => Assert.Contains(Squeeze(s.Label), text, StringComparison.Ordinal));
        Assert.DoesNotContain('%', text);
        Assert.Equal(7, pages.Count);
    }

    [Fact]
    public void Passport_pdf_renders_for_flat_and_extreme_pupils()
    {
        foreach (var value in new[] { 1, 3, 5 })
        {
            var pdf = new PupilPassportPdfService().Render(Passport(PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Raw(value))));
            using var doc = PdfDocument.Open(pdf);
            Assert.DoesNotContain('%', string.Concat(doc.GetPages().Select(p => p.Text)));
        }
    }

    private static string Squeeze(string text) => Regex.Replace(text, @"\s+", "");

    private static string Page((PupilResult Result, PupilProgress Progress) pupil)
        => PupilDitBenJijSsrHtml.BuildBody(
            new PupilResultPageDto(
                "8A",
                "DEMO-CODE",
                "Demo OBS",
                Renderer.Render(pupil.Result, pupil.Progress, "nl"),
                [],
                [],
                null,
                null,
                QuestionSet: PupilQuestionSet.Groep78,
                G78Portrait: PupilG78Portrait.Build(pupil.Result, pupil.Progress)),
            G78ContrastScreenshotHarness.NlCulture(),
            groep78: true,
            "koraalrif",
            new PupilQuestionSetRegistry(),
            passportV2: true,
            "/leerling/pdf");

    private static PupilPassportPdfModel Passport((PupilResult Result, PupilProgress Progress) pupil)
        => new PupilPassportPdfModelBuilder(Renderer).Build(
            new PupilCode { Id = pupil.Result.PupilCodeId, Status = PupilCodeStatus.Completed, Result = pupil.Result, Progress = pupil.Progress },
            new SchoolClass { Name = "8A", Level = SchoolLevel.Groep78, Year = 8, QuestionSet = PupilQuestionSet.Groep78 },
            "Demo OBS",
            "28A-Z7K",
            null);
}
