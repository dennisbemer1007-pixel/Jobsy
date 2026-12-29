using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using System.Security.Claims;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78ReisQuestionKickerTests
{
    [Theory]
    [InlineData("9010", "g78-3", "Hoe ben jij?")]
    [InlineData("9066", "g78-3", "Beroepentest")]
    [InlineData("9401", "g78-4", "Hoe ben jij?")]
    public void Reis_question_card_shows_friendly_section_kicker_not_world_name(
        string itemId,
        string scoringVersion,
        string expectedKicker)
    {
        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(scoringVersion);
        var html = PupilReisSsrHtml.BuildBody(
            State(itemId, scoringVersion),
            def,
            culture,
            registry,
            "",
            "/leerling/reis/answer",
            null,
            groep78: true,
            PupilJourneyTheme.ZeeExpeditie);

        Assert.Contains(
            $"<span class=\"kicker\">{System.Net.WebUtility.HtmlEncode(expectedKicker)}</span>",
            html,
            StringComparison.Ordinal);
        Assert.DoesNotContain("<span class=\"kicker\">Koraalrif</span>", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<span class=\"kicker\">Het koraalrif</span>", html, StringComparison.OrdinalIgnoreCase);
    }

    private static PupilProgressStateDto State(string itemId, string scoringVersion)
        => new(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "7A",
            "TEST-1",
            PupilCodeStatus.InProgress,
            CurrentIndex: 0,
            TotalItems: scoringVersion == PupilG78ScoringVersions.V4 ? 100 : 80,
            AnsweredCount: 0,
            PlatesShed: 0,
            NewShell: false,
            CurrentItemId: itemId,
            CurrentWorldKey: itemId switch
            {
                "9066" => "schatgrot",
                _ => "koraalrif",
            },
            Answers: new Dictionary<string, int>(),
            WindowOpen: true,
            Completed: false,
            NeedsIsland: false,
            IslandDone: false,
            VakkenDone: false,
            Likes: [],
            Dislikes: [],
            LikeOtherWord: null,
            DislikeOtherWord: null,
            QuestionSet: PupilQuestionSet.Groep78,
            JourneyThemeKey: PupilJourneyTheme.ZeeExpeditie,
            QuestionScoringVersion: scoringVersion);

    private static CultureState NlCulture()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IJSRuntime, NoJs>();
        services.AddSingleton<AuthenticationStateProvider>(new AnonymousAuth());
        services.AddSingleton(sp => new CultureState(
            sp.GetRequiredService<IJSRuntime>(),
            sp,
            sp.GetRequiredService<AuthenticationStateProvider>()));
        var culture = services.BuildServiceProvider().GetRequiredService<CultureState>();
        culture.SetLanguageAsync("nl").GetAwaiter().GetResult();
        return culture;
    }

    private sealed class NoJs : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => default;

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => default;
    }

    private sealed class AnonymousAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
    }
}
