using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78FeedbackSsrHtmlTests
{
    private static readonly Regex DottedResourceKey = new(
        @"\b[A-Z][A-Za-z]+\.[A-Za-z0-9.]+\b",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    [Fact]
    public void Rendered_feedback_body_has_no_raw_resource_keys_or_missing_read_aloud_label()
    {
        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var theme = PupilJourneyTheme.ZeeExpeditie;
        var parts = PupilG78FeedbackConstants.PartKeysInOrder
            .Select(k => PupilG78FeedbackConstants.BuildFeedbackPartDto(k, theme))
            .ToList();
        var form = new PupilG78FeedbackFormDto(true, false, parts, theme);
        var html = PupilG78FeedbackSsrHtml.BuildPage(culture, form, "", registry, saveError: null);

        Assert.Contains("Laat dit voorlezen", html, StringComparison.Ordinal);
        Assert.Contains("Welk beroep past bij jou?", html, StringComparison.Ordinal);
        Assert.DoesNotContain("ReadAloudLabel", html, StringComparison.Ordinal);
        Assert.DoesNotContain("ReadAloud.Label", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Leerling.G78.Dream.Kicker", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Leerling.G78.Dream.Question", html, StringComparison.Ordinal);

        var visible = Regex.Replace(html, "<[^>]+>", " ");
        Assert.False(DottedResourceKey.IsMatch(visible), $"Visible text still looks like a resource key: {visible}");
    }

    [Fact]
    public void Feedback_part_icons_use_existing_assets_for_island_and_dream()
    {
        var theme = PupilJourneyTheme.ZeeExpeditie;
        Assert.Equal(
            "/leerling/werelden/img/eiland.jpg",
            PupilG78FeedbackConstants.FeedbackPartIconUrl("pauze-eiland", theme));
        Assert.Equal(
            "/leerling/werelden/img/zeekaart.jpg",
            PupilG78FeedbackConstants.FeedbackPartIconUrl("droombaan", theme));
        Assert.DoesNotContain(
            "-390w",
            PupilG78FeedbackConstants.FeedbackPartIconUrl("pauze-eiland", theme),
            StringComparison.Ordinal);
    }

    private static CultureState NlCulture()
    {
        var services = new ServiceCollection();
        services.AddSingleton<AuthenticationStateProvider>(new AnonymousAuth());
        services.AddSingleton<IJSRuntime, NoJsRuntime>();
        services.AddSingleton(sp => new CultureState(
            sp.GetRequiredService<IJSRuntime>(),
            sp,
            sp.GetRequiredService<AuthenticationStateProvider>()));
        return services.BuildServiceProvider().GetRequiredService<CultureState>();
    }

    private sealed class AnonymousAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new System.Security.Claims.ClaimsPrincipal()));
    }

    private sealed class NoJsRuntime : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => default;

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => default;
    }
}
