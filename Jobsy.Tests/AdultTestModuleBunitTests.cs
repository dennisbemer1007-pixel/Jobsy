using System.Security.Claims;
using Bunit;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Web.Components.Candidate;
using Jobsy.Web.Components.Candidate.TestResult;
using Jobsy.Web.Components.Shared.Questionnaire;
using Jobsy.Web.Localization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Jobsy.Tests;

/// <summary>What people see: the right answer scale per question and an honest result without a norm group.</summary>
public sealed class AdultTestModuleBunitTests : BunitContext
{
    private readonly CultureState _culture;

    public AdultTestModuleBunitTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddSingleton<AuthenticationStateProvider>(new Anonymous());
        Services.AddSingleton(sp =>
        {
            var culture = new CultureState(sp.GetRequiredService<IJSRuntime>(), sp, sp.GetRequiredService<AuthenticationStateProvider>());
            culture.InitializeFromLanguage("nl");
            return culture;
        });
        _culture = Services.GetRequiredService<CultureState>();
    }

    [Theory]
    [InlineData(AssessmentKind.Personality, 5)]
    [InlineData(AssessmentKind.Career, 5)]
    [InlineData(AssessmentKind.Culture, 5)]
    [InlineData(AssessmentKind.Values, 6)]
    public void Question_shows_the_scale_that_belongs_to_the_test(AssessmentKind kind, int options)
    {
        var item = AssessmentModuleCatalog.Items(kind)[0];
        var cut = Flow(kind, startAt: 1);

        Assert.Equal(options, cut.FindAll("[role=radiogroup] input[type=radio]").Count);
        Assert.Equal(_culture[$"Module.Format.{item.Format}.Question"], cut.Find("[data-testid=test-question-ask]").TextContent);
        Assert.Contains(_culture[$"Module.Format.{item.Format}.Low"], cut.Markup);
    }

    [Fact]
    public void Situation_question_shows_four_written_reactions()
    {
        var item = AssessmentModuleCatalog.Items(AssessmentKind.Competence).First(i => i.Format == AssessmentItemFormat.Situation);
        var cut = Flow(AssessmentKind.Competence, startAt: item.Id);

        Assert.Equal(4, cut.FindAll("[role=radiogroup] input[type=radio]").Count);
        var text = cut.Find("[role=radiogroup]").TextContent;
        Assert.All(item.OptionTextKeys, key => Assert.Contains(_culture[key], text));
    }

    [Theory]
    [InlineData(AssessmentKind.Personality)]
    [InlineData(AssessmentKind.Competence)]
    [InlineData(AssessmentKind.Career)]
    [InlineData(AssessmentKind.Culture)]
    [InlineData(AssessmentKind.Values)]
    public void Result_explains_itself_and_never_compares_with_other_people(AssessmentKind kind)
    {
        var answers = AssessmentModuleCatalog.Items(kind)
            .Take(AssessmentModuleCatalog.QuickCount(kind))
            .ToDictionary(i => i.Id, i => i.Scale == AssessmentModuleCatalog.Scales(kind)[1] ? i.MaxAnswer : i.Id % 3 + 1);
        var result = AssessmentModuleScorer.Score(kind, answers)!;

        var cut = Render<ModuleResultPanel>(p => p
            .Add(x => x.Kind, kind)
            .Add(x => x.Result, result)
            .Add(x => x.TestHref, "/test")
            .Add(x => x.AnsweredCount, answers.Count));

        var text = cut.Find("[data-testid=module-result]").TextContent;
        Assert.DoesNotContain("%", text);
        Assert.DoesNotContain("de meeste mensen", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Module.", text, StringComparison.Ordinal);
        Assert.Contains("geen COTAN-gevalideerde", cut.Find("[data-testid=module-result-how]").TextContent);
        Assert.Equal("/methodiek", cut.Find("[data-testid=module-result-how] a").GetAttribute("href"));
        Assert.Equal("/test?stap=extra", cut.Find("[data-testid=module-result-depth] a").GetAttribute("href"));
        Assert.Equal(AssessmentModuleCatalog.Scales(kind).Count, cut.FindAll(".module-scale").Count);
    }

    [Fact]
    public void Personality_and_competence_are_separate_tests_in_the_overview()
    {
        Assert.Equal(
            [AssessmentKind.Personality, AssessmentKind.Competence, AssessmentKind.Career, AssessmentKind.Culture, AssessmentKind.Values],
            AssessmentTestCatalog.All.Select(d => d.Kind).OrderBy(k => Array.IndexOf(Order, k)));
        Assert.Equal("Persoonlijkheid", _culture["Test.Personality.Title"]);

        var empty = TestsOverviewBuilder.Paint(null, null, null, null, null, null, null, null);
        Assert.Equal(5, empty.Tiles.Count);
        Assert.False(empty.Tiles.Single(t => t.Kind == AssessmentKind.Competence).DeepOffered);
    }

    private static readonly AssessmentKind[] Order =
        [AssessmentKind.Personality, AssessmentKind.Competence, AssessmentKind.Career, AssessmentKind.Culture, AssessmentKind.Values];

    private IRenderedComponent<TestQuestionFlow> Flow(AssessmentKind kind, int startAt)
        => Render<TestQuestionFlow>(p => p
            .Add(x => x.Kind, kind)
            .Add(x => x.QuickScanVersion, AssessmentTestVersions.V4)
            .Add(x => x.Questions, AssessmentFlowQuestions.Build(kind, AssessmentTestVersions.V4, _culture, showExamples: false))
            .Add(x => x.Answers, Enumerable.Range(1, startAt - 1).ToDictionary(id => id, _ => 2))
            .Add(x => x.StartAt, startAt)
            .Add(x => x.Target, TestDepthLevel.Full));

    private sealed class Anonymous : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
    }
}
