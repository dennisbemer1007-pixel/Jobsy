using System.Security.Claims;
using AngleSharp.Html.Parser;
using Jobsy.Web.Localization;
using Jobsy.Web.Onboarding;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Jobsy.Tests;

public sealed class OnboardingStartWelcomeSsrShellTests
{
    [Fact]
    public void Later_is_a_button_that_leaves_without_script_and_without_the_token()
    {
        var document = new HtmlParser().ParseDocument(
            OnboardingStartWelcomeSsrShell.Build(DutchCulture(), "Sam", "secret-token", errorMessage: null));

        var later = document.QuerySelector("button.ob-v3-welcome__later");
        Assert.NotNull(later);
        Assert.Equal("Later verder", later.TextContent);
        Assert.Equal("submit", later.GetAttribute("type"));
        Assert.DoesNotContain(document.All, e => e.Attributes.Any(a => a.Name.StartsWith("on", StringComparison.Ordinal)));

        var form = document.GetElementById(later.GetAttribute("form")!);
        Assert.NotNull(form);
        Assert.Equal("get", form.GetAttribute("method"));
        Assert.Equal("/home", form.GetAttribute("action"));
        Assert.Empty(form.Children);
    }

    private static CultureState DutchCulture()
    {
        var services = new ServiceCollection().BuildServiceProvider();
        var culture = new CultureState(new NoJs(), services, new Anonymous());
        culture.InitializeFromLanguage("nl");
        return culture;
    }

    private sealed class NoJs : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => default;

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => default;
    }

    private sealed class Anonymous : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
    }
}
