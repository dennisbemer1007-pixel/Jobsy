using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Jobsy.Tests.Scholen;

public class PupilVakkenSsrHtmlTests
{
    [Fact]
    public void Groep78_body_includes_mockup_shell_markers_and_g78_foot_controls()
    {
        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var html = PupilVakkenSsrHtml.BuildBody(
            null!,
            culture,
            page: 1,
            scores: new Dictionary<string, (int, int)>(StringComparer.OrdinalIgnoreCase),
            antiforgery: "",
            savePath: "/leerling/vakken/save",
            error: null,
            groep78: true,
            themeKey: PupilJourneyTheme.Sterrenkust,
            registry: registry);

        Assert.Contains("data-testid=\"leerling-g78-scene\"", html, StringComparison.Ordinal);
        Assert.Contains("data-testid=\"leerling-g78-journey\"", html, StringComparison.Ordinal);
        Assert.Contains("ll-vt-foot", html, StringComparison.Ordinal);
        Assert.Contains("ll-vt-next", html, StringComparison.Ordinal);
        Assert.Contains("ll-vt-scale-btns", html, StringComparison.Ordinal);
        Assert.Contains("Sterrenkust", html, StringComparison.Ordinal);
        Assert.Contains("disabled", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Groep78_page2_shows_localized_subject_labels_not_raw_keys()
    {
        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var keys = PupilVakScores.KeysForPage(2);
        var scores = keys.ToDictionary(k => k, _ => (4, 4), StringComparer.OrdinalIgnoreCase);
        var html = PupilVakkenSsrHtml.BuildBody(
            null!,
            culture,
            page: 2,
            scores: scores,
            antiforgery: "",
            savePath: "/leerling/vakken/save",
            error: null,
            groep78: true,
            themeKey: PupilJourneyTheme.ZeeExpeditie,
            registry: registry);

        Assert.Contains("Handvaardigheid", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Leerling.Vakken.Subject.", html, StringComparison.Ordinal);
        Assert.Contains("ll-vakken-g78-grid--page2", html, StringComparison.Ordinal);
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
