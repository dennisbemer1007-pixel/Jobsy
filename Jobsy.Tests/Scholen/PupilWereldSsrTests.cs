using AngleSharp.Html.Parser;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Jobsy.Tests.Scholen;

public class PupilWereldSsrTests
{
    private static readonly IPupilQuestionSetRegistry Registry = new PupilQuestionSetRegistry();

    [Theory]
    [InlineData(PupilG78ScoringVersions.V3, "80 vragen", "20 vragen", "Ongeveer 45 tot 60 minuten")]
    [InlineData(PupilG78ScoringVersions.V2, "60 vragen", "15 vragen", "Ongeveer 30 minuten")]
    [InlineData(null, "60 vragen", "15 vragen", "Ongeveer 30 minuten")]
    public void BuildBody_uses_session_copy_counts_not_hardcoded(
        string? scoringVersion,
        string totalPhrase,
        string perPartPhrase,
        string durationPhrase)
    {
        var culture = NlCulture();
        var html = PupilWereldSsrHtml.BuildBody(
            culture,
            antiforgeryHtml: "",
            savedTheme: null,
            savePath: "/leerling/wereld/save",
            Registry,
            scoringVersion);

        Assert.Contains(totalPhrase, html, StringComparison.Ordinal);
        Assert.Equal(4, CountOccurrences(html, perPartPhrase));
        Assert.Contains(durationPhrase, html, StringComparison.Ordinal);
        Assert.DoesNotContain("read-aloud", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("kz-lob", html, StringComparison.Ordinal);
        Assert.DoesNotContain("class=\"guide\"", html, StringComparison.Ordinal);
        Assert.Contains("data-testid=\"ll-wereld-zee\"", html, StringComparison.Ordinal);
        Assert.Contains("data-testid=\"ll-wereld-tuin\"", html, StringComparison.Ordinal);
        Assert.Contains("data-testid=\"ll-wereld-ster\"", html, StringComparison.Ordinal);
        Assert.Contains("data-lob-coach", html, StringComparison.Ordinal);
        Assert.Contains(culture["Leerling.Welkom.Lobster.2"], html, StringComparison.Ordinal);
        Assert.Contains("<h3 class=\"serif\">", html, StringComparison.Ordinal);
        Assert.Contains("name=\"ThemeKey\"", html, StringComparison.Ordinal);

        var doc = new HtmlParser().ParseDocument(html);
        var nickInput = doc.QuerySelector("#wkNickInput");
        Assert.NotNull(nickInput);
        Assert.Null(nickInput!.Closest("form"));
        Assert.Equal(3, doc.QuerySelectorAll("form").Length);
        foreach (var form in doc.QuerySelectorAll("form"))
        {
            Assert.Equal(1, form.QuerySelectorAll("input[name='ThemeKey']").Length);
        }
    }

    private static int CountOccurrences(string haystack, string needle)
    {
        var count = 0;
        var index = 0;
        while ((index = haystack.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += needle.Length;
        }

        return count;
    }
    [Fact]
    public void BuildBody_without_saved_theme_never_marks_a_card_selected()
    {
        var culture = NlCulture();
        var html = PupilWereldSsrHtml.BuildBody(
            culture,
            antiforgeryHtml: "",
            savedTheme: null,
            savePath: "/leerling/wereld/save",
            Registry,
            PupilG78ScoringVersions.V3);

        Assert.DoesNotContain("class=\"wcard sel", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Gekozen", html, StringComparison.Ordinal);
        Assert.Contains(PupilGroep78SsrParts.CheckSvg, html, StringComparison.Ordinal);
        Assert.Contains("class=\"same\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void BuildBody_with_saved_theme_marks_matching_card_and_info_check()
    {
        var culture = NlCulture();
        var html = PupilWereldSsrHtml.BuildBody(
            culture,
            antiforgeryHtml: "",
            savedTheme: PupilJourneyTheme.Eilandtuin,
            savePath: "/leerling/wereld/save",
            Registry,
            PupilG78ScoringVersions.V3);

        Assert.Contains("data-testid=\"ll-wereld-tuin\"", html, StringComparison.Ordinal);
        Assert.Contains("class=\"wcard sel", html, StringComparison.Ordinal);
        Assert.Contains("Gekozen", html, StringComparison.Ordinal);
        Assert.Contains(
            """<span class="pick">Gekozen</span></div><div class="wbody">""",
            html,
            StringComparison.Ordinal);
        Assert.DoesNotContain("data-testid=\"ll-wereld-zee\" class=\"wcard sel", html, StringComparison.Ordinal);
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

        public ValueTask<TValue> InvokeAsync<TValue>(
            string identifier,
            CancellationToken cancellationToken,
            object?[]? args)
            => default;
    }
}
