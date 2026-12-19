using Jobsy.Core.Interfaces;
using Jobsy.Infrastructure.Scholen;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Jobsy.Tests.Scholen;

public sealed class ParentQuestionnaireGateTests
{
    [Fact]
    public async Task Gate_defaults_false_without_admin_or_config()
    {
        var gate = new ParentQuestionnaireGate(
            new ConfigurationBuilder().Build(),
            new FixedSnap(Snap(parentQuestionnaire: false)));
        Assert.False(await gate.IsEnabledAsync());
    }

    [Fact]
    public async Task Gate_true_when_admin_flag_on()
    {
        var gate = new ParentQuestionnaireGate(
            new ConfigurationBuilder().Build(),
            new FixedSnap(Snap(parentQuestionnaire: true)));
        Assert.True(await gate.IsEnabledAsync());
    }

    [Fact]
    public async Task Gate_true_when_config_override()
    {
        var gate = new ParentQuestionnaireGate(
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ParentQuestionnaireEnabled"] = "true",
            }).Build(),
            new FixedSnap(Snap(parentQuestionnaire: false)));
        Assert.True(await gate.IsEnabledAsync());
    }

    private static PlatformFeatureSnapshot Snap(bool parentQuestionnaire)
        => new(false, false, "https://lobsy.nl", DateTime.UtcNow, ParentQuestionnaireEnabled: parentQuestionnaire);

    private sealed class FixedSnap(PlatformFeatureSnapshot snap) : IPlatformFeatureService
    {
        public Task<PlatformFeatureSnapshot> GetAsync(CancellationToken cancellationToken = default) => Task.FromResult(snap);
        public Task<PlatformFeatureSnapshot> UpdateAsync(PlatformFeatureUpdate update, CancellationToken cancellationToken = default) => GetAsync(cancellationToken);
    }
}
