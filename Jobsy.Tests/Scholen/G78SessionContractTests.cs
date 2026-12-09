using Bunit;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.Playwright;
using System.Security.Claims;

namespace Jobsy.Tests.Scholen;

public sealed class G78SessionContractTests : BunitContext
{
    private static readonly PupilQuestionSetRegistry Registry = new();

    public G78SessionContractTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddSingleton<AuthenticationStateProvider>(new AnonymousAuth());
        Services.AddSingleton(sp => new CultureState(
            sp.GetRequiredService<IJSRuntime>(),
            sp,
            sp.GetRequiredService<AuthenticationStateProvider>()));
    }

    [Fact]
    public void Mixed_g78v2_session_uses_v2_everywhere_with_staff_percent()
    {
        var (result, progress) = PupilG78ContrastV2Fixtures.MixedToward();
        Assert.Equal(PupilG78ScoringVersions.V2, progress.QuestionScoringVersion);
        Assert.Equal(PupilG78ScoringVersions.V2, result.ScoringVersion);

        var def = Registry.GetGroep78(PupilG78ScoringVersions.V2);
        var answersPdf = ParentPassportAnswersPdfModelBuilder.Build(
            def,
            progress.AnswersJson,
            "nl",
            "7a",
            "Demoschool",
            "G78-TST",
            result.CompletedAtUtc);
        Assert.True(answersPdf.Enabled);
        Assert.Contains("ANTWOORDEN VAN UW KIND", answersPdf.HeaderTitle, StringComparison.Ordinal);
        Assert.DoesNotContain("Nee", answersPdf.Intro, StringComparison.Ordinal);
        Assert.All(
            answersPdf.Sections.SelectMany(s => s.Items).SelectMany(i => new[] { i.Answer, i.Question, i.ContrastLineA, i.ContrastLineB }.Where(x => x is not null)),
            text => Assert.False(ParentPassportAnswersPdfModelBuilder.LooksLikeRawKey(text!)));

        var code = BuildCode(result, progress);
        var schoolClass = code.SchoolClass!;
        var passportModel = new PupilPassportPdfModelBuilder(new PupilStoryRenderer()).Build(
            code, schoolClass, "Demoschool", "G78-TST", null, "nl");
        Assert.DoesNotContain("%", passportModel.StoryBody, StringComparison.Ordinal);

        var webPassport = PupilPassportWebMapper.ToGroep78Web(passportModel, enabled: true);
        Assert.NotNull(webPassport.OccupationCards);
        Assert.Contains(webPassport.OccupationCards, c => c.MatchPercent is > 0);

        var suggestions = PupilG78JobSuggestions.Build(result, progress);
        Assert.NotEmpty(suggestions);
        Assert.Contains(suggestions, s => s.MatchPercent >= 70);
        var vak = PupilVakScores.Parse(progress.VakScoresJson);
        var topMatch = PupilG78CareerScoring.TopJobMatches(result, progress, vak).First(m => m.MatchScore >= 0.70);
        var whyHtml = PupilG78JobMatchExplanation.BuildHtml(topMatch.JobKey, result, progress, "nl");
        Assert.Contains("je gaf aan dat", whyHtml, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("dit kwam in je antwoorden niet naar voren", whyHtml, StringComparison.OrdinalIgnoreCase);

        var story = new PupilStoryRenderer().Render(result, progress, "nl");
        Assert.DoesNotContain("beroepentest", story.Body, StringComparison.OrdinalIgnoreCase);

        var interestCode = PupilG78StaffResultsDisplay.InterestHollandCode(result, progress, PupilQuestionSet.Groep78);
        var interest = PupilG78StaffResultsDisplay.InterestDisplay(result, progress, PupilQuestionSet.Groep78);
        if (string.IsNullOrWhiteSpace(interestCode))
        {
            Assert.Equal(PupilG78Signal.NoClearPictureNl, interest);
        }
        else
        {
            Assert.Equal(interestCode, interest);
        }
    }

    [Fact]
    public async Task Droombaan_pick_and_check_do_not_overflow_at_390px()
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var repoRoot = G78ContrastScreenshotHarness.RepoRoot();
        var (result, progress) = PupilG78ContrastV2Fixtures.MixedToward();
        var dto = G78ContrastScreenshotHarness.BuildResultDto((result, progress));
        var suggestions = PupilG78JobSuggestions.Build(result, progress);
        var pageDto = dto with { JobSuggestions = suggestions };
        var model = new PupilDroombaanPageModel(pageDto, null, "", null);
        var culture = Services.GetRequiredService<CultureState>();
        culture.InitializeFromLanguage("nl");
        var pickBody = PupilDroombaanSsrHtml.BuildBody(
            model,
            culture,
            "",
            useGroep78Shell: true,
            journeyThemeKey: progress.JourneyThemeKey,
            registry: Registry,
            forceJobPick: true);
        var checkBody = PupilDroombaanSsrHtml.BuildBody(
            model,
            culture,
            "",
            useGroep78Shell: true,
            journeyThemeKey: progress.JourneyThemeKey,
            registry: Registry,
            forceJobPick: false);

        await AssertNoHorizontalOverflowAsync(repoRoot, pickBody, 390);
        await AssertNoHorizontalOverflowAsync(repoRoot, checkBody, 390);
    }

    private static async Task AssertNoHorizontalOverflowAsync(string repoRoot, string body, int viewportWidth)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = viewportWidth, Height = 844 },
            DeviceScaleFactor = 2,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.LoadDroombaanLayoutAsync(page, repoRoot, body);
        var scrollWidth = await page.EvaluateAsync<double>("document.documentElement.scrollWidth");
        Assert.True(scrollWidth <= viewportWidth + 1, $"scrollWidth={scrollWidth} at {viewportWidth}px");
    }

    private static PupilCode BuildCode(PupilResult result, PupilProgress progress)
    {
        var schoolClass = new SchoolClass
        {
            Id = Guid.NewGuid(),
            Name = "7a",
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolId = Guid.NewGuid(),
        };
        var code = new PupilCode
        {
            Id = result.PupilCodeId,
            SchoolClassId = schoolClass.Id,
            SchoolClass = schoolClass,
            Status = PupilCodeStatus.Completed,
            Result = result,
            Progress = progress,
        };
        return code;
    }

    private sealed class AnonymousAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
    }
}
