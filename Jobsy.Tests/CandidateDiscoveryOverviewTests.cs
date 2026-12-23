using Jobsy.Infrastructure.Services;

namespace Jobsy.Tests;

public class CandidateDiscoveryOverviewTests
{
    [Theory]
    [InlineData("{\"1\":5,\"2\":3}", 2)]
    [InlineData("{\"1\":0,\"2\":6}", 0)]
    [InlineData("{}", 0)]
    public void CountValidAnswers_counts_only_1_to_5(string json, int expected)
        => Assert.Equal(expected, CandidateDiscoveryOverviewService.CountValidAnswers(json));

    [Fact]
    public void CountValidAnswers_accepts_the_sixth_step_only_for_the_new_values_scale()
        => Assert.Equal(2, CandidateDiscoveryOverviewService.CountValidAnswers("{\"1\":6,\"2\":1,\"3\":7}", highestAnswer: 6));

    [Fact]
    public void CountValidAnswers_treats_null_as_zero()
        => Assert.Equal(0, CandidateDiscoveryOverviewService.CountValidAnswers(null));

    [Fact]
    public void BuildRevision_changes_when_any_stamp_changes()
    {
        var a = CandidateDiscoveryOverviewService.BuildRevision(
            DateTime.UtcNow,
            null,
            null,
            null,
            null,
            null);
        var b = CandidateDiscoveryOverviewService.BuildRevision(
            DateTime.UtcNow.AddMinutes(1),
            null,
            null,
            null,
            null,
            null);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Discovery_journey_uses_batch_overview_endpoint()
    {
        var root = FindRepoRoot();
        var journey = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Components/Pages/Candidate/DiscoveryJourney.razor"));
        Assert.Contains("OverviewCache", journey, StringComparison.Ordinal);
        Assert.Contains("discovery-overview", File.ReadAllText(Path.Combine(root, "Jobsy.Web/Services/ApiClient/JobsyApiClient.Me.cs")), StringComparison.Ordinal);
        Assert.Contains("AnsweredCount(kind)", journey, StringComparison.Ordinal);
        Assert.Contains("OverviewCache.GetPanelAsync", journey, StringComparison.Ordinal);
    }

    [Fact]
    public void Journey_overview_route_markup_present()
    {
        var css = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web/wwwroot/css/features/ontdekkingsreis.css"));
        Assert.Contains("journey-route__canvas", css, StringComparison.Ordinal);
        var markup = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web/Components/Candidate/Discovery/JourneyOverview.razor"));
        Assert.Contains("journey-route__stops", markup, StringComparison.Ordinal);
        Assert.Contains("Discovery.Overview.Adjust", markup, StringComparison.Ordinal);
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Jobsy.sln")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException("Jobsy.sln not found.");
    }
}
