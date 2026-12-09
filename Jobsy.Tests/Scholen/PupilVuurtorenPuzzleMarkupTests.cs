using System.Text.RegularExpressions;

namespace Jobsy.Tests.Scholen;

public sealed class PupilVuurtorenPuzzleMarkupTests
{
    private static string PuzzleSsrSource()
    {
        var path = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "Jobsy.Web",
            "Scholen",
            "PupilPuzzelSsrHtml.cs"));
        Assert.True(File.Exists(path), $"Missing {path}");
        return File.ReadAllText(path) + File.ReadAllText(Path.Combine(Path.GetDirectoryName(path)!, "PupilGroep78MockHtml.cs"));
    }

    [Fact]
    public void Vuurtoren_lamps_use_play_mode_only_disabled_binding()
    {
        var src = PuzzleSsrSource();
        Assert.Contains("ll-puzzle__lamps", src, StringComparison.Ordinal);
        Assert.Contains("vuurtoren", src, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("False ||", src, StringComparison.OrdinalIgnoreCase);
    }
}
