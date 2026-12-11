using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78SessionCopyTests
{
    [Theory]
    [InlineData(PupilG78ScoringVersions.V2, 60)]
    [InlineData(PupilG78ScoringVersions.V3, 80)]
    public void FormatResultJourneyMeta_uses_bank_total(string scoringVersion, int expected)
    {
        var registry = new PupilQuestionSetRegistry();
        var def = registry.GetGroep78(scoringVersion);
        Assert.Equal(expected, def.Bank.AllItems.Count);
        var culture = NlCulture();
        var meta = PupilG78SessionCopy.FormatResultJourneyMeta(
            culture[PupilG78SessionCopy.ResultJourneyMetaKey(scoringVersion)],
            scoringVersion);
        Assert.Contains($"alle {expected} vragen", meta, StringComparison.Ordinal);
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
        var culture = services.BuildServiceProvider().GetRequiredService<CultureState>();
        culture.SetLanguageAsync("nl").GetAwaiter().GetResult();
        return culture;
    }

    private sealed class AnonymousAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new System.Security.Claims.ClaimsPrincipal()));
    }

    private sealed class NoJsRuntime : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => default!;
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) => default!;
    }
}
