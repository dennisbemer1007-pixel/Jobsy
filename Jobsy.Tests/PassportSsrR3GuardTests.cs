namespace Jobsy.Tests;

public sealed class PassportSsrR3GuardTests
{
    [Fact]
    public void Passport_ssr_shell_matches_plain_markers()
    {
        var root = FindRepoRoot();
        var shells = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrShells.cs"));
        var plain = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportPlainHtml.cs"));
        Assert.Contains("pp-plain", shells, StringComparison.Ordinal);
        Assert.Contains("PassportPlainHtml.AppendHome", shells, StringComparison.Ordinal);
        Assert.Contains("data-passport-panel", shells, StringComparison.Ordinal);
        Assert.Contains("passport-next-step", plain, StringComparison.Ordinal);
        Assert.Contains("passport-steps", plain, StringComparison.Ordinal);
        Assert.Contains("passport-side-links", plain, StringComparison.Ordinal);
        Assert.Contains("pp-dl", plain, StringComparison.Ordinal);
        Assert.DoesNotContain("data-passport-tab-order", shells, StringComparison.Ordinal);
        Assert.DoesNotContain("passport-ssr-tabs.js", shells, StringComparison.Ordinal);
        Assert.DoesNotContain("KreeftReiskaartHtml", shells, StringComparison.Ordinal);
        Assert.False(File.Exists(Path.Combine(root, "Jobsy.Web/wwwroot/js/passport-ssr-tabs.js")));
    }

    [Fact]
    public void Passport_tests_tab_uses_overview_builder_ssr()
    {
        var root = FindRepoRoot();
        var shells = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrShells.cs"));
        var list = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PlainTestListHtml.cs"));
        Assert.Contains("PlainTestListHtml.FromOverview(TestsOverviewBuilder.FromKompas", shells, StringComparison.Ordinal);
        Assert.Contains("pp-tests", list, StringComparison.Ordinal);
    }

    [Fact]
    public void Passport_fit_tab_uses_ssr_html_builder()
    {
        var root = FindRepoRoot();
        var shells = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrShells.cs"));
        var fit = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrFitHtml.cs"));
        Assert.Contains("PassportSsrFitHtml.Append", shells, StringComparison.Ordinal);
        Assert.Contains("passport-fit__layout", fit, StringComparison.Ordinal);
        Assert.Contains("passport-ssr-fit.js", fit, StringComparison.Ordinal);
        Assert.DoesNotContain("MatchPercent%", fit, StringComparison.Ordinal);
    }

    [Fact]
    public void Passport_proof_tab_uses_ssr_html_and_sheets()
    {
        var root = FindRepoRoot();
        var shells = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrShells.cs"));
        var proof = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrProofHtml.cs"));
        Assert.Contains("PassportSsrProofHtml.Append", shells, StringComparison.Ordinal);
        Assert.Contains("passport-proof__sheet", proof, StringComparison.Ordinal);
        Assert.Contains("passport-ssr-proof.js", proof, StringComparison.Ordinal);
        Assert.Contains("save-proof", proof, StringComparison.Ordinal);
    }

    [Fact]
    public void Passport_career_tab_uses_plan_view_builder_ssr()
    {
        var root = FindRepoRoot();
        var shells = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrShells.cs"));
        var career = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrCareerHtml.cs"));
        Assert.Contains("PassportSsrCareerHtml.Append", shells, StringComparison.Ordinal);
        Assert.Contains("passport-career__shell-list", career, StringComparison.Ordinal);
        Assert.Contains("CareerPlanViewBuilder.BuildPassport", career, StringComparison.Ordinal);
    }

    [Fact]
    public void Passport_dna_panel_has_poles_and_no_shells()
    {
        var root = FindRepoRoot();
        var panels = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrPanelsHtml.cs"));
        var shells = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Passport/PassportSsrShells.cs"));
        Assert.DoesNotContain("passport-shells__row", panels, StringComparison.Ordinal);
        Assert.Contains("pole-sliders", panels, StringComparison.Ordinal);
        Assert.Contains("data-read-aloud-text", panels, StringComparison.Ordinal);
        Assert.Contains("passport-ssr-extras.js", shells, StringComparison.Ordinal);
    }

    [Fact]
    public void Passport_plain_assets_are_registered()
    {
        var root = FindRepoRoot();
        var versions = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Hosting/wwwroot-asset-versions.json"));
        Assert.Contains("css/features/mijn-paspoort.css", versions, StringComparison.Ordinal);
        var css = File.ReadAllText(Path.Combine(root, "Jobsy.Web/wwwroot/css/features/mijn-paspoort.css"));
        Assert.Contains(".pp-plain", css, StringComparison.Ordinal);
        Assert.Contains(".pp-steps", css, StringComparison.Ordinal);
        Assert.Contains("js/passport-ssr-extras.js", versions, StringComparison.Ordinal);
        Assert.DoesNotContain("js/passport-ssr-tabs.js", versions, StringComparison.Ordinal);
    }

    private static string FindRepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(dir))
        {
            if (File.Exists(Path.Combine(dir, "Jobsy.sln")))
            {
                return dir;
            }

            dir = Directory.GetParent(dir)?.FullName ?? "";
        }

        throw new InvalidOperationException("Repo root not found.");
    }
}
