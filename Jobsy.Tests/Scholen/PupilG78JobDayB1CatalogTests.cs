using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78JobDayB1CatalogTests
{
    [Fact]
    public void Every_g78_matchable_job_has_b1_day_copy()
    {
        var required = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var list in PupilRiasecJobIdeas.Groep78LetterPoolForScoring.Values)
        {
            foreach (var key in list)
            {
                required.Add(key);
            }
        }

        foreach (var list in PupilRiasecJobIdeas.LikeJobsForScoring.Values)
        {
            foreach (var key in list)
            {
                required.Add(key);
            }
        }

        foreach (var key in PupilG78JobDayB1Catalog.FallbackJobKeys)
        {
            required.Add(key);
        }

        var missing = required.Where(key => !PupilG78JobDayB1Catalog.TryGet(key, out _)).OrderBy(x => x, StringComparer.Ordinal).ToList();
        Assert.True(missing.Count == 0, "Missing B1 day copy for: " + string.Join(", ", missing));
    }

    [Fact]
    public void Catalog_times_are_ascending_and_hh_mm()
    {
        foreach (var key in PupilG78JobDayB1Catalog.AllJobKeys)
        {
            Assert.True(PupilG78JobDayB1Catalog.TryGet(key, out var entry));
            var previous = -1;
            foreach (var slot in entry.Dag)
            {
                Assert.Matches(@"^\d{2}:\d{2}$", slot.Tijd);
                var parts = slot.Tijd.Split(':');
                var minutes = int.Parse(parts[0]) * 60 + int.Parse(parts[1]);
                Assert.True(minutes > previous, $"{key}: times must be strictly ascending ({slot.Tijd})");
                previous = minutes;
                Assert.False(string.IsNullOrWhiteSpace(slot.Tekst));
            }

            Assert.Equal(3, entry.WatJeVaakDoet.Count);
            Assert.Equal(5, entry.Dag.Count);
        }
    }
}
