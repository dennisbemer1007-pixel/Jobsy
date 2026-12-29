using System.Net;
using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Hosting;
using Jobsy.Web.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilDitBenJijG78SsrTests
{
    [Fact]
    public void Page_follows_the_approved_mockup_from_top_to_bottom()
    {
        var html = Render(PupilG78V3PortraitFixtures.Mockup());
        string[] order =
        [
            "dbj-hero__badge", "dbj-hero__title", "dbj-hero__lead", "dbj-hero__story", "dbj-coach-bubble", "dbj-hero__lobster",
            "dbj-themes-grid", "dbj-growth-card", "dbj-happy-card", "dbj-jobs-grid", "dbj-closing-bar",
        ];

        var at = -1;
        foreach (var part in order)
        {
            var next = html.IndexOf(part, at + 1, StringComparison.Ordinal);
            Assert.True(next > at, $"{part} is missing or out of order.");
            at = next;
        }

        Assert.Equal(4, Regex.Count(html, "<article class=\"dbj-theme-card "));
        Assert.Equal(4, Regex.Count(html, "data-testid=\"ll-g78-result-job\""));
        Assert.Contains("Thuis", WebUtility.HtmlDecode(html[at..]), StringComparison.Ordinal);
    }

    [Fact]
    public void Every_fixture_renders_without_percentages_or_text_that_leaves_out_a_home()
    {
        foreach (var (name, pupil) in PupilG78V3PortraitFixtures.All())
        {
            var text = Text(Render(pupil));
            Assert.False(text.Contains('%', StringComparison.Ordinal), name);
            Assert.DoesNotMatch(@"(?i)\bje ouders\b", text);
            Assert.DoesNotContain("**", text, StringComparison.Ordinal);
            Assert.DoesNotContain("Leerling.G78", text, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Growth_and_strength_explanations_are_the_literal_blocks()
    {
        var pupil = PupilG78V3PortraitFixtures.Mockup();
        var portrait = PupilG78Portrait.Build(pupil.Result, pupil.Progress);
        var text = Text(Render(pupil));

        Assert.All(portrait.Growth, g =>
        {
            Assert.Contains(g.WhatIs, text, StringComparison.Ordinal);
            Assert.Contains(g.Text, text, StringComparison.Ordinal);
            Assert.Contains(g.WeeklyTip!, text, StringComparison.Ordinal);
        });
        Assert.All(portrait.Strengths, s =>
        {
            Assert.Contains(s.WhatIs, text, StringComparison.Ordinal);
            Assert.Contains(s.Text, text, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void Jobs_use_the_existing_photos_and_fall_back_when_there_is_none()
    {
        var pupil = PupilG78V3PortraitFixtures.Mockup();
        var portrait = PupilG78Portrait.Build(pupil.Result, pupil.Progress);
        var withPhotos = Render(pupil, portrait);
        Assert.Equal(4, Regex.Count(
            withPhotos,
            "<img class=\"dbj-job-card__img\" src=\"(?:/leerling/werelden/img/jobs/|/images/beroepen/)[^\"]+\\.webp\""));

        var unknown = RenderJob("bestaat-niet");
        Assert.Contains("dbj-job-card__media--plain", unknown, StringComparison.Ordinal);
        Assert.Contains("kreeft-kaart.png", unknown, StringComparison.Ordinal);
        Assert.DoesNotContain("dbj-job-card__img", unknown, StringComparison.Ordinal);
        Assert.DoesNotContain("/images/beroepen/", unknown, StringComparison.Ordinal);

        var plain = RenderJob("");
        Assert.Contains("dbj-job-card__media--plain", plain, StringComparison.Ordinal);
        Assert.DoesNotContain("dbj-job-card__img", plain, StringComparison.Ordinal);

        string RenderJob(string key)
        {
            var html = Render(pupil, portrait with
            {
                Jobs = [new PupilG78PortraitJobDto(key, "Zeemeermin", "", PupilG78Portrait.OpenJobReason, [])],
            });
            Assert.Contains("Zeemeermin", html, StringComparison.Ordinal);
            Assert.DoesNotContain("dbj-job-card__tag", html, StringComparison.Ordinal);
            Assert.DoesNotContain("src=\"\"", html, StringComparison.Ordinal);
            return html;
        }
    }

    [Fact]
    public void Even_answers_give_no_growth_or_happy_card()
    {
        var html = Render(PupilG78V3PortraitFixtures.EverythingEven());

        Assert.DoesNotContain("dbj-growth-card", html, StringComparison.Ordinal);
        Assert.DoesNotContain("dbj-happy-card", html, StringComparison.Ordinal);
        Assert.DoesNotContain("ll-g78-strengths-more", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Past bij jou", Text(html), StringComparison.Ordinal);
        Assert.Equal(4, Regex.Count(html, "data-testid=\"ll-g78-result-job\""));
    }

    [Fact]
    public void Text_from_the_portrait_can_never_become_markup()
    {
        var pupil = PupilG78V3PortraitFixtures.Mockup();
        var portrait = PupilG78Portrait.Build(pupil.Result, pupil.Progress) with
        {
            StoryParagraphs = ["Jij zei: **<img src=x onerror=alert(1)>**"],
            Hobbies = [new PupilG78KeyLabelDto("anders", "<script>alert(1)</script>")],
        };

        var html = Render(pupil, portrait);

        Assert.DoesNotContain("<img src=x", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<script>alert", html, StringComparison.Ordinal);
        Assert.Contains("<strong>&lt;img src=x", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Page_still_renders_when_an_older_api_sends_no_portrait()
    {
        var html = Render(PupilG78RealisticFixtures.HelpsOthers(), portrait: null, usePortrait: false);

        Assert.Contains("data-testid=\"leerling-dit-ben-jij\"", html, StringComparison.Ordinal);
        Assert.Contains("ll-g78-result-story", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Only_the_result_page_loads_its_stylesheet()
    {
        Assert.Contains(PageAssetCatalog.StylesheetsForPupilSsr("/leerling/dit-ben-jij"), s => s.Contains("leerling-dit-ben-jij.css", StringComparison.Ordinal));
        Assert.DoesNotContain(PageAssetCatalog.StylesheetsForPupilSsr("/leerling/paspoort"), s => s.Contains("leerling-dit-ben-jij.css", StringComparison.Ordinal));
    }

    private static string Render(
        (PupilResult Result, PupilProgress Progress) pupil,
        PupilG78PortraitDto? portrait = null,
        bool usePortrait = true)
        => PupilDitBenJijSsrHtml.BuildBody(
            new PupilResultPageDto(
                "8B",
                "DEMO-CODE",
                "Demo OBS",
                new PupilStoryRenderer().Render(pupil.Result, pupil.Progress, "nl"),
                [],
                [],
                null,
                null,
                QuestionSet: PupilQuestionSet.Groep78,
                G78Portrait: usePortrait ? portrait ?? PupilG78Portrait.Build(pupil.Result, pupil.Progress) : null),
            G78ContrastScreenshotHarness.NlCulture(),
            groep78: true,
            "koraalrif",
            new PupilQuestionSetRegistry(),
            passportV2: true,
            "/leerling/pdf");

    private static string Text(string html) => WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", " "));
}
