using System.Text.Json;
using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Infrastructure.Scholen.Passport;
using Jobsy.Web.Scholen;
using UglyToad.PdfPig;

namespace Jobsy.Tests.Scholen;

/// <summary>What pupil, parent and teacher really get to see of g78-4.</summary>
public sealed partial class PupilG78V4OutputTests
{
    private static readonly PupilStoryRenderer Renderer = new();
    private static readonly PupilQuestionSetDef Def = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V4);

    [Fact]
    public void Story_jobs_and_explanations_have_no_percent_sign_and_five_filled_jobs()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(150))
        {
            var (result, progress) = PupilG78V4Fixtures.Completed(answers);
            var story = Renderer.Render(result, progress, "nl");
            Assert.False(string.IsNullOrWhiteSpace(story.Body));
            Assert.Equal(4, story.Tiles.Count);
            Assert.DoesNotContain('%', JsonSerializer.Serialize(story));

            var jobs = PupilG78JobSuggestions.Build(result, progress, "nl");
            Assert.Equal(5, jobs.Count);
            Assert.All(jobs, j => Assert.False(string.IsNullOrWhiteSpace(j.WhyFit)));
            Assert.All(jobs, j => Assert.DoesNotContain('%', j.WhyFit!));
        }
    }

    [Fact]
    public void Passport_shows_measured_competencies_four_workplace_sliders_and_few_sectors()
    {
        var model = Passport(PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Maker()));
        Assert.Contains(model.Strengths!, s => s.Title == "Problemen oplossen");
        Assert.Contains(model.G78GrowthItems!, g => g.Label == "Communiceren");
        Assert.Empty(model.Strengths!.Select(s => s.Title).Intersect(model.G78GrowthItems!.Select(g => g.Label)));
        Assert.Equal(4, model.CultureSliders!.Count);
        Assert.Equal(100, model.CultureSliders[0].Position);
        Assert.InRange(model.BeroepssoortRanks!.Count, 3, 4);
        Assert.All(model.BeroepssoortRanks, b => Assert.False(string.IsNullOrWhiteSpace(b.Omdat)));
        Assert.All(model.OccupationCards!, c => Assert.Null(c.MatchPercent));
    }

    [Fact]
    public void Passport_interest_lines_never_claim_a_liking_the_pupil_did_not_give()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(200))
        {
            var bars = Passport(PupilG78V4Fixtures.Completed(answers)).RiasecBars!;
            Assert.Equal(bars.OrderByDescending(b => b.Score), bars);
            foreach (var bar in bars)
            {
                var highest = PupilG78V4Profile.ItemIds(PupilG78V4Dimensions.InterestFor(bar.Letter[0])).Max(id => answers[id]);
                var expected = new[] { "helemaal niet leuk", "niet zo leuk", "wel oké", "leuk", "superleuk" }[highest - 1];
                Assert.EndsWith($" {expected}.", bar.Description, StringComparison.Ordinal);
            }
        }
    }

    [Fact]
    public void Passport_pdf_prints_the_g78_4_outcomes_without_percent_sign()
    {
        var pdf = new PupilPassportPdfService().Render(Passport(PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Maker())));
        using var doc = PdfDocument.Open(pdf);
        var text = string.Join('\n', doc.GetPages().Select(p => p.Text));
        Assert.Contains("Problemen oplossen", text, StringComparison.Ordinal);
        Assert.Contains("Hoe leuk jij deze dingen vindt", text, StringComparison.Ordinal);
        Assert.DoesNotContain("van de 10 keer", text, StringComparison.Ordinal);
        Assert.DoesNotContain("/10", text, StringComparison.Ordinal);
        Assert.DoesNotContain("10 soorten werk", text, StringComparison.Ordinal);
        Assert.DoesNotContain('%', text);
    }

    [Fact]
    public void Passport_has_no_percent_sign_for_diverse_pupils()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(60))
        {
            Assert.DoesNotContain('%', JsonSerializer.Serialize(
                Passport(PupilG78V4Fixtures.Completed(answers)),
                new JsonSerializerOptions { IncludeFields = true }));
        }
    }

    [Fact]
    public void Parent_answers_use_the_words_of_each_world_and_both_sides_of_a_preference()
    {
        var answers = JsonSerializer.Serialize(PupilG78V4Fixtures.Bank.AllItems.ToDictionary(i => i.Id, _ => 5));
        var model = ParentPassportAnswersPdfModelBuilder.Build(Def, answers, "nl", "8A", "School", "ABCD-1234", DateTime.UtcNow);
        var text = JsonSerializer.Serialize(model, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        foreach (var expected in new[] { "Helemaal wel", "Superleuk", "Bijna altijd", "Duidelijk rechts", "Links: ", "Rechts: " })
        {
            Assert.Contains(expected, text, StringComparison.Ordinal);
        }

        Assert.DoesNotContain('%', text);
        Assert.DoesNotContain("LeerlingQ.", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Reis_never_shows_internal_construct_or_scale_codes()
    {
        var banned = new[]
        {
            PupilG78V4Dimensions.Openheid,
            PupilG78V4Dimensions.PlannenEnOrganiseren,
            PupilG78V4Dimensions.EnvBetekenisVsResultaat,
            CareerTestCatalog.Realistic,
            CareerTestCatalog.Enterprising,
            "BigFive",
            "EnvSamen",
        };
        foreach (var item in Def.Bank.AllItems)
        {
            var html = Reis(item.Id);
            var visible = Tags().Replace(html, " ");
            foreach (var code in banned)
            {
                Assert.DoesNotContain(code, visible, StringComparison.Ordinal);
            }

            Assert.DoesNotContain("ll-g78-scale-prompt", html, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("9401", "Hoe ben jij?", "Past dit bij jou?", "Helemaal wel")]
    [InlineData("9421", "Beroepentest", "Hoe leuk vind jij dit?", "Superleuk")]
    [InlineData("9445", "Wat doe je vaak?", "Hoe vaak doe jij dit?", "Bijna altijd")]
    [InlineData("9469", "Waar voel je je thuis?", null, "Duidelijk rechts")]
    public void Reis_shows_the_scale_of_the_world_and_stel_je_voor_in_the_bubble(
        string itemId,
        string sectionKicker,
        string? prompt,
        string lastAnswer)
    {
        var html = Reis(itemId);
        var visible = Tags().Replace(html, " ");
        Assert.DoesNotContain('%', visible);
        Assert.Contains($"<span class=\"kicker\">{System.Net.WebUtility.HtmlEncode(sectionKicker)}</span>", html, StringComparison.Ordinal);
        Assert.Contains($"</span>{lastAnswer}</button>", html, StringComparison.Ordinal);
        Assert.Equal(5, Regex.Count(html, "data-ll-answer-value="));
        Assert.DoesNotContain("ll-info-btn", html, StringComparison.Ordinal);

        var imagine = PupilQuestionBankNlStringsG78V4.TryGet($"LeerlingQ.{itemId}.Voorbeeld", out var text) ? text : "";
        var bubble = html[html.IndexOf("class=\"bubble", StringComparison.Ordinal)..];
        Assert.Contains("Stel je voor", bubble, StringComparison.Ordinal);
        Assert.Contains(System.Net.WebUtility.HtmlEncode(imagine[^30..]), bubble, StringComparison.Ordinal);

        Assert.DoesNotContain("ll-g78-scale-prompt", html, StringComparison.Ordinal);
        if (prompt is null)
        {
            Assert.Contains("data-testid=\"ll-g78-side-left\"", html, StringComparison.Ordinal);
            Assert.Contains("data-testid=\"ll-g78-side-right\"", html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Older_version_keeps_its_own_question_screen()
    {
        var def = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V3);
        var html = Reis(def.Bank.AllItems[0].Id, PupilG78ScoringVersions.V3);
        Assert.DoesNotContain("answers--words", html, StringComparison.Ordinal);
        Assert.DoesNotContain("ll-g78-scale-prompt", html, StringComparison.Ordinal);
        Assert.DoesNotContain("ll-info-btn", html, StringComparison.Ordinal);
    }

    private static string Reis(string itemId, string version = PupilG78ScoringVersions.V4)
        => PupilReisSsrHtml.BuildBody(
            G78ContrastScreenshotHarness.ReisStateForItem(int.Parse(itemId, System.Globalization.CultureInfo.InvariantCulture), version),
            new PupilQuestionSetRegistry().GetGroep78(version),
            G78ContrastScreenshotHarness.NlCulture(),
            new PupilQuestionSetRegistry(),
            antiforgeryHtml: "",
            answerSavePath: "/leerling/reis/antwoord",
            error: null,
            groep78: true,
            themeKey: PupilJourneyTheme.ZeeExpeditie);

    private static PupilPassportPdfModel Passport((PupilResult Result, PupilProgress Progress) pupil)
        => new PupilPassportPdfModelBuilder(Renderer).Build(
            new PupilCode
            {
                Id = pupil.Result.PupilCodeId,
                Status = PupilCodeStatus.Completed,
                Result = pupil.Result,
                Progress = pupil.Progress,
            },
            new SchoolClass { Name = "8A", Level = SchoolLevel.Groep78, Year = 8, QuestionSet = PupilQuestionSet.Groep78 },
            "OBS De Kompasroos (fictief)",
            "K7Q-M2P",
            null);

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tags();
}
