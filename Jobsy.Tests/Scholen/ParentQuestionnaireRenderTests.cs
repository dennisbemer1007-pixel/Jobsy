using System.Net;
using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Scholen.Passport;
using Jobsy.Web.Scholen;
using UglyToad.PdfPig;
using F = Jobsy.Tests.Scholen.ParentQuestionnaireFixtures;

namespace Jobsy.Tests.Scholen;

/// <summary>The parent-child comparison as the parent reads it: on <c>/ouder</c>, in the passport and on the conversation card.</summary>
public sealed class ParentQuestionnaireRenderTests
{
    public static TheoryData<string, int> Pupils => new()
    {
        { "maker", 0 }, { "maker", 7 }, { "maker", 21 },
        { "helper", 4 }, { "helper", 21 },
        { "even", 0 }, { "even", 21 },
        { "g78-3", 0 }, { "g78-3", 6 }, { "g78-3", 20 },
    };

    [Theory]
    [MemberData(nameof(Pupils))]
    public void Parent_page_shows_every_dimension_once(string who, int different)
    {
        var code = Pupil(who);
        var comparison = F.Compare(code, F.ParentSees(code, i => i < different));
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var html = OuderSsrHtml.RenderPassport(
            culture,
            PupilPassportWebMapper.ToGroep78Web(Passport(code), enabled: true),
            null,
            OuderParentQuestionnaireSsrHtml.RenderCard(culture, new(true, comparison.Items.Count, comparison.Items.Count, null), comparison),
            OuderParentQuestionnaireSsrHtml.RenderComparison(culture, comparison, "<input name=\"af\" />"));
        var text = Text(html);

        Assert.All(comparison.Items, i => Assert.Single(Regex.Matches(html, $"data-dimension=\"{Regex.Escape(i.Id)}\"")));
        Assert.All(comparison.Items, i => Assert.Equal(i.Kind != ParentComparisonKind.Same, text.Contains(i.TalkQuestion, StringComparison.Ordinal)));
        Assert.Contains(comparison.Headline, text, StringComparison.Ordinal);
        Assert.DoesNotContain('%', text);
        Assert.DoesNotContain("Ouder.PQ", text, StringComparison.Ordinal);
        var section = html[html.IndexOf("id=\"samen\"", StringComparison.Ordinal)..];
        Assert.DoesNotMatch(@"<(p|li|h2|h3|h4|dt|dd|b|span)[^>]*></\1>", section);
        Assert.DoesNotMatch(@"<(ul|dl|div)[^>]*>\s*</\1>", section);
    }

    [Fact]
    public void Parent_page_without_questionnaire_stays_as_it_was()
    {
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var web = PupilPassportWebMapper.ToGroep78Web(Passport(Pupil("maker")), enabled: true);
        var plain = OuderSsrHtml.RenderPassport(culture, web, null);

        Assert.Equal(plain, OuderSsrHtml.RenderPassport(
            culture, web, null, OuderParentQuestionnaireSsrHtml.RenderCard(culture, status: null, comparison: null)));
        Assert.Equal("", OuderParentQuestionnaireSsrHtml.RenderCard(culture, new(false, 0, 0, null), null));
        Assert.DoesNotContain("ouder-pq", plain, StringComparison.Ordinal);
    }

    [Fact]
    public void Card_invites_then_continues()
    {
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var invite = Text(OuderParentQuestionnaireSsrHtml.RenderCard(culture, new(true, 21, 0, 1), null));
        Assert.Contains("Hoe zie jij jouw kind?", invite, StringComparison.Ordinal);
        Assert.Contains("21 korte vragen", invite, StringComparison.Ordinal);
        Assert.Contains("8 van de 21 vragen", Text(OuderParentQuestionnaireSsrHtml.RenderCard(culture, new(true, 21, 8, 9), null)), StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Pupils))]
    public void Parent_passport_gets_one_extra_page_with_the_comparison(string who, int different)
    {
        var code = Pupil(who);
        foreach (var language in new[] { "nl", "en" })
        {
            var comparison = F.Compare(code, F.ParentSees(code, i => i < different), language);
            var plain = Passport(code, language);
            var pdf = new PupilPassportPdfService();
            using var without = PdfDocument.Open(pdf.Render(plain));
            using var with = PdfDocument.Open(pdf.Render(plain with { ParentComparison = comparison }));

            Assert.Equal(without.NumberOfPages + 1, with.NumberOfPages);
            var page = Squeeze(with.GetPage(with.NumberOfPages - 1).Text);
            Assert.All(comparison.Items, i =>
            {
                Assert.Contains(Squeeze(i.Title), page, StringComparison.Ordinal);
                Assert.Contains(Squeeze(i.Child), page, StringComparison.Ordinal);
                Assert.Contains(Squeeze(i.Parent), page, StringComparison.Ordinal);
            });
            Assert.DoesNotContain('%', page);
            Assert.DoesNotContain(Squeeze(comparison.Headline), Squeeze(string.Concat(without.GetPages().Select(p => p.Text))), StringComparison.Ordinal);
            // The fixed footer is 7 pt; everything else stays readable after scaling.
            Assert.True(with.GetPage(with.NumberOfPages - 1).Letters.Min(l => l.PointSize) >= 6.9);
        }
    }

    [Theory]
    [MemberData(nameof(Pupils))]
    public void Conversation_card_has_a_question_for_every_difference(string who, int different)
    {
        var code = Pupil(who);
        var comparison = F.Compare(code, F.ParentSees(code, i => i < different));
        using var doc = PdfDocument.Open(new PupilPassportPdfService().RenderConversationCard(Passport(code) with { ParentComparison = comparison }));
        var text = Squeeze(string.Concat(doc.GetPages().Select(p => p.Text)));

        Assert.All(comparison.Items, i => Assert.Contains(Squeeze(i.Title), text, StringComparison.Ordinal));
        Assert.All(comparison.Items.Where(i => i.Kind != ParentComparisonKind.Same), i => Assert.Contains(Squeeze(i.TalkQuestion), text, StringComparison.Ordinal));
        Assert.Contains(Squeeze(comparison.ClosingQuestion), text, StringComparison.Ordinal);
        Assert.DoesNotContain('%', text);
        Assert.InRange(doc.NumberOfPages, 1, 4);
    }

    private static PupilCode Pupil(string who) => who switch
    {
        "maker" => F.V4(PupilG78V4Fixtures.Maker()),
        "helper" => F.V4(PupilG78V4Fixtures.QuietHelper()),
        "even" => F.V4(PupilG78V4Fixtures.Raw(3)),
        _ => F.V3(answer: 5),
    };

    private static PupilPassportPdfModel Passport(PupilCode code, string language = "nl")
        => new PupilPassportPdfModelBuilder(new PupilStoryRenderer()).Build(code, code.SchoolClass!, "Demo OBS", "K7Q-M2P", null, language);

    private static string Text(string html) => WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", " "));

    private static string Squeeze(string text) => Regex.Replace(text, @"\s+", "");
}
