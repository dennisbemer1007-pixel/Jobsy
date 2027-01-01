using System.Text;
using Jobsy.Core.Rules;
using Jobsy.Web.Components.Candidate;
using Jobsy.Web.Discovery;
using Jobsy.Web.Localization;
using Jobsy.Web.Models;
using Jobsy.Web.Passport;

namespace Jobsy.Tests;

public sealed class PassportPlainHomeTests
{
    private static readonly string[] Metaphors =
        ["Strand", "Kust", "Rotsen", "Diepte", "schelp", "Schelp", "kompas", "Kompas", "lagen schild", "Moment 0", "schaal"];

    private static CultureState Nl()
    {
        var culture = new CultureState(null!, null!, null!);
        culture.InitializeFromLanguage("nl");
        return culture;
    }

    private static PassportSsrDisplay.CardModel Card(string? city = null, string? hours = null, string? travel = null)
        => new("Sanne de Vries", "SV", "LB-12345", true, city, travel, hours, null, null, [], null, []);

    private static PassportHomeModel.Model Build(
        CandidateKompasState? kompas,
        PassportSsrDisplay.CardModel? card = null,
        bool consent = true,
        bool likes = false,
        bool applications = false,
        bool employers = true)
        => PassportHomeModel.Build(
            new PassportHomeModel.Inputs(kompas, card ?? Card(), consent, likes, applications, employers),
            Nl());

    [Fact]
    public void New_candidate_has_four_steps_and_step_one_is_now()
    {
        var model = Build(kompas: null);

        Assert.True(model.IsNew);
        Assert.Equal(4, model.Total);
        Assert.Equal(PassportHomeModel.StepKind.ShortTest, model.Next!.Kind);
        Assert.Equal(PassportHomeModel.StepState.Now, model.Steps[0].State);
        Assert.All(model.Steps.Skip(1), s => Assert.Equal(PassportHomeModel.StepState.Later, s.State));
        Assert.Empty(model.Results);
    }

    [Fact]
    public void Short_test_without_consent_starts_at_consent_page()
    {
        var model = Build(kompas: null, consent: false);
        Assert.Equal("/candidate/start?step=7", model.Next!.Href);
    }

    [Fact]
    public void Short_test_with_consent_resumes_first_unfinished_part()
    {
        var kompas = PassportDeepOnboardingScreenshotTests.BuildKompas(completed: false);
        kompas.Culture = new CandidateCultureState { Status = "Draft" };

        var model = Build(kompas);

        Assert.False(model.ShortTestDone);
        Assert.Equal(DiscoverySsrUrls.Step(9), model.Next!.Href);
    }

    [Fact]
    public void Halfway_candidate_has_two_steps_done_and_real_results()
    {
        var kompas = PassportDeepOnboardingScreenshotTests.BuildKompas(completed: true);

        var model = Build(kompas, Card(city: "Middelburg", hours: "24 uur", travel: "30 min fiets"));

        Assert.Equal(2, model.DoneCount);
        Assert.Equal(PassportHomeModel.StepKind.Match, model.Next!.Kind);
        Assert.Equal(PassportHomeModel.MatchHref, model.Next.Href);
        Assert.NotEmpty(model.Results);
        Assert.All(model.Results, r => Assert.True(
            !string.IsNullOrWhiteSpace(r.Title) || r.Chips.Count > 0,
            "Every result tile must come from a real test result."));
    }

    [Fact]
    public void Results_are_hidden_when_no_test_has_a_result()
    {
        var model = Build(new CandidateKompasState());
        Assert.Empty(model.Results);
    }

    [Fact]
    public void Details_step_needs_city_hours_and_travel()
    {
        var partial = Build(kompas: null, Card(city: "Goes", hours: "32 uur"));
        Assert.Equal(PassportHomeModel.StepState.Now, partial.Steps[0].State);
        Assert.NotEqual(PassportHomeModel.StepState.Done, partial.Steps[1].State);

        var full = Build(kompas: null, Card(city: "Goes", hours: "32 uur", travel: "Auto"));
        Assert.Equal(PassportHomeModel.StepState.Done, full.Steps[1].State);
    }

    [Fact]
    public void Match_and_apply_follow_likes_and_applications()
    {
        var liked = Build(kompas: null, likes: true);
        Assert.Equal(PassportHomeModel.StepState.Done, liked.Steps[2].State);
        Assert.NotEqual(PassportHomeModel.StepState.Done, liked.Steps[3].State);

        var applied = Build(kompas: null, likes: true, applications: true);
        Assert.Equal(PassportHomeModel.StepState.Done, applied.Steps[3].State);
    }

    [Fact]
    public void Without_employers_only_test_and_details_steps_are_shown()
    {
        var model = Build(kompas: null, employers: false);
        Assert.Equal(2, model.Total);
        Assert.DoesNotContain(model.Steps, s => s.Kind is PassportHomeModel.StepKind.Match or PassportHomeModel.StepKind.Apply);
    }

    [Fact]
    public void Plain_test_list_shows_status_per_test_without_metaphors()
    {
        var culture = Nl();
        var kompas = PassportDeepOnboardingScreenshotTests.BuildKompas(completed: false);
        kompas.Culture = new CandidateCultureState { Status = "Draft" };
        var rows = PlainTestListHtml.FromOverview(TestsOverviewBuilder.FromKompas(kompas));

        var sb = new StringBuilder();
        PlainTestListHtml.Append(sb, culture, rows, "tests-under-test");
        var html = sb.ToString();

        Assert.Equal(AssessmentTestCatalog.All.Length, rows.Count);
        Assert.Contains("data-testid=\"tests-under-test\"", html, StringComparison.Ordinal);
        Assert.Contains(culture["Tl.Status.Todo"], html, StringComparison.Ordinal);
        Assert.Contains(rows, r => r.Status == PlainTestListHtml.Status.Todo);
        Assert.All(rows, r => Assert.NotEmpty(r.Links));
        foreach (var word in Metaphors)
        {
            Assert.DoesNotContain(word, html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Plain_strings_are_b1_without_metaphors()
    {
        var culture = Nl();
        string[] keys =
        [
            "Pp.Welcome.New", "Pp.Welcome.NewLead", "Pp.Steps.Title", "Pp.Results.Title",
            "Pp.Step.Test.Title", "Pp.Step.Data.Title", "Pp.Step.Match.Title", "Pp.Step.Apply.Title",
            "Pp.Privacy.Strong", "Pp.Privacy.Rest", "Tl.Page.Title", "Tl.Page.Lead", "Nav.Discovery",
        ];

        foreach (var key in keys)
        {
            var text = culture[key];
            Assert.False(string.IsNullOrWhiteSpace(text) || text == key, $"Missing text for {key}");
            foreach (var word in Metaphors)
            {
                Assert.DoesNotContain(word, text, StringComparison.Ordinal);
            }
        }

        Assert.Equal("Tests", culture["Nav.Discovery"]);
    }

    [Theory]
    [InlineData("Sanne", "de Vries", "SV")]
    [InlineData("Jan", "van der Berg", "JB")]
    [InlineData("Ali", "Yilmaz", "AY")]
    public void Card_initials_skip_surname_prefixes(string first, string last, string expected)
    {
        var profile = new MeProfile { FirstName = first, LastName = last };
        Assert.Equal(expected, PassportSsrDisplay.InitialsFrom(profile));
    }
}
