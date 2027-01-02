using Jobsy.Core.Scholen;
using Jobsy.Web.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class G78PuzzleIntroMarkupTests
{
    [Fact]
    public void Schatkaart_preview_shows_all_eight_match_symbols()
    {
        var html = PupilGroep78MockHtml.PuzzleMatchPreviewRow(PupilJourneyTheme.ZeeExpeditie);
        Assert.Contains("match-1.jpg", html, StringComparison.Ordinal);
        Assert.Contains("match-2.jpg", html, StringComparison.Ordinal);
        Assert.Contains("match-3.jpg", html, StringComparison.Ordinal);
        Assert.Contains("sort-1.png", html, StringComparison.Ordinal);
        Assert.Contains("sort-2.png", html, StringComparison.Ordinal);
        Assert.Contains("lamp-1.jpg", html, StringComparison.Ordinal);
        Assert.Contains("lamp-3.jpg", html, StringComparison.Ordinal);
        Assert.DoesNotContain("card-back.jpg", html, StringComparison.Ordinal);
        Assert.Equal(8, html.Split("slot--card-face", StringSplitOptions.None).Length - 1);
    }

    [Fact]
    public void Vuurtoren_preview_uses_beacon_slots()
    {
        var html = PupilGroep78MockHtml.PuzzleLampPreviewRow(PupilJourneyTheme.ZeeExpeditie);
        Assert.Contains("slot--beacon", html, StringComparison.Ordinal);
        Assert.Contains("data-ll-lamp-tone=\"3\"", html, StringComparison.Ordinal);
        Assert.Contains("data-ll-lamp-tone=\"4\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("lamp-1.jpg", html, StringComparison.Ordinal);
        Assert.Equal(4, html.Split("slot--beacon", StringSplitOptions.None).Length - 1);
    }
}
