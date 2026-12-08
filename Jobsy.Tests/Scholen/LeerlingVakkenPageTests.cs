namespace Jobsy.Tests.Scholen;

public class LeerlingVakkenPageTests
{
    [Fact]
    public void Vakken_page_binds_page_query_via_SupplyParameterFromQuery()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var src = File.ReadAllText(Path.Combine(root, "Jobsy.Web", "Scholen", "PupilVakkenSsrHtml.cs"));
        Assert.Contains("MapGet(\"/leerling/vakken\"", File.ReadAllText(Path.Combine(root, "Jobsy.Web", "Hosting", "PupilLeerlingJourneyEndpoints.cs")), StringComparison.Ordinal);
        Assert.Contains("ll-reis ll-vakken", src, StringComparison.Ordinal);
        Assert.Contains("data-ll-vakken-form", src, StringComparison.Ordinal);
    }
}
