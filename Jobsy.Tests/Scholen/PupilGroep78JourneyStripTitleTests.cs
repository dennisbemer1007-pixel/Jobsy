using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilGroep78JourneyStripTitleTests
{
    [Theory]
    [InlineData(PupilJourneyTheme.ZeeExpeditie, "schatgrot", "Schatgrot")]
    [InlineData(PupilJourneyTheme.Eilandtuin, "schatgrot", "Kruidentuin")]
    [InlineData(PupilJourneyTheme.Sterrenkust, "schatgrot", "Maangrot")]
    [InlineData(PupilJourneyTheme.Eilandtuin, "koraalrif", "Bloemenbaai")]
    [InlineData(PupilJourneyTheme.Sterrenkust, "lagune", "Sterrenbaai")]
    public void Journey_strip_uses_theme_world_short_names(string themeKey, string worldKey, string expectedTitle)
    {
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var html = PupilLeerlingSsrParts.Groep78JourneyStrip(
            culture,
            registry,
            themeKey,
            worldKey,
            metaLine: null,
            segmentCount: 15,
            segmentsFilled: 2);

        Assert.Contains(expectedTitle, html, StringComparison.Ordinal);
        if (themeKey != PupilJourneyTheme.ZeeExpeditie && worldKey == "schatgrot")
        {
            Assert.DoesNotContain("Schatgrot", html, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData(PupilJourneyTheme.ZeeExpeditie, "schatgrot", "Leerling.G78.Strip.schatgrot")]
    [InlineData(PupilJourneyTheme.Eilandtuin, "schatgrot", "Leerling.G78.Strip.Tuin.schatgrot")]
    [InlineData(PupilJourneyTheme.Sterrenkust, "vuurtoren", "Leerling.G78.Strip.Ster.vuurtoren")]
    public void Strip_title_key_is_theme_scoped(string themeKey, string worldKey, string expectedKey)
    {
        var node = new PupilGroep78JourneyNode(worldKey, PupilGroep78JourneyNodeKind.World);
        Assert.Equal(expectedKey, PupilJourneyTheme.StripTitleKey(themeKey, node));
    }
}
