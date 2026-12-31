using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78PortraitThemeTagTests
{
    [Theory]
    [MemberData(nameof(Fixtures))]
    public void Competence_theme_tags_never_contradict_sentences_on_the_tile(
        (Jobsy.Core.Entities.Scholen.PupilResult Result, Jobsy.Core.Entities.Scholen.PupilProgress Progress) fixture)
    {
        var dto = PupilG78Portrait.Build(fixture.Result, fixture.Progress);

        foreach (var theme in dto.Themes.Where(t => t.ModelKey == "competence"))
        {
            var itemIds = PupilG78PageCoherence.ExtractJeFormItemIds(theme.Body);
            foreach (var id in itemIds)
            {
                var category = PupilG78ItemThemes.CompetenceCategory(id);
                if (category is null)
                {
                    continue;
                }

                var tag = PupilG78PortraitPhrases.ForCompetency(category).Tag;
                Assert.DoesNotContain(
                    theme.Tags,
                    t => t.Contains(tag, StringComparison.OrdinalIgnoreCase));
            }
        }
    }

    public static IEnumerable<object[]> Fixtures() =>
    [
        [PupilG78RealisticFixtures.HelpsOthers()],
        [PupilG78RealisticFixtures.LeadsGroup()],
        [PupilG78RealisticFixtures.Maker()],
        [PupilG78RealisticFixtures.ProcrastinatingPlanner()],
    ];
}
