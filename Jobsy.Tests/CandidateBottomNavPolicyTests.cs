namespace Jobsy.Tests;

public sealed class CandidateBottomNavPolicyTests
{
    private static string RepoRoot =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

    private static string Read(string relativePath) =>
        File.ReadAllText(Path.Combine(RepoRoot, relativePath));

    [Fact]
    public void Candidate_desktop_keeps_bottom_nav_for_blazor_and_noblazor_ssr()
    {
        var bottomNav = Read("Jobsy.Web/Components/Layout/BottomNav.razor");
        Assert.Contains("jobsyViewport.isKompasWide", bottomNav, StringComparison.Ordinal);
        Assert.Contains("_isCandidate", bottomNav, StringComparison.Ordinal);
        Assert.Contains("_hideForDesktopViewport = _isCandidate", bottomNav, StringComparison.Ordinal);

        var noBlazor = Read("Jobsy.Web/wwwroot/css/features/candidate-no-blazor-chrome.css");
        Assert.Contains(".bottom-nav[data-testid=\"candidate-bottom-nav-ssr\"]", noBlazor, StringComparison.Ordinal);
        Assert.DoesNotContain(
            "bottom-nav-ssr\"]\n    {\n        display: none !important;",
            noBlazor.Replace("\r\n", "\n", StringComparison.Ordinal),
            StringComparison.Ordinal);
        Assert.Contains("padding-bottom: calc(var(--bottom-nav-clearance)", noBlazor, StringComparison.Ordinal);
    }

    [Fact]
    public void App_header_renders_candidate_primary_nav_for_no_blazor_or_guest_ouder_only()
    {
        var header = Read("Jobsy.Web/Components/Layout/AppShellHeader.razor");
        Assert.DoesNotContain("CandidateHeaderNav", header, StringComparison.Ordinal);
        Assert.Contains("NoBlazorCandidateNav", header, StringComparison.Ordinal);
        Assert.Contains("candidate-header-nav-slot", header, StringComparison.Ordinal);
    }
}
