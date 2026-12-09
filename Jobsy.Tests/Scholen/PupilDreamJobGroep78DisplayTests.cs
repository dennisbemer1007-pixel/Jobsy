using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilDreamJobGroep78DisplayTests
{
    private static readonly PupilClassContext Groep8 = new(SchoolLevel.Groep78, 8, PupilQuestionSet.Groep78);

    [Fact]
    public void Groep78_route_drops_school_advice_steps()
    {
        var raw = new DreamJobRouteStubDto(
            "kok",
            "Kok",
            2,
            5,
            ["Je houdt van koken"],
            ["Kies straks biologie of groen"],
            ["Nu: groep 8 · nu", "Vmbo · Praktijkroute", "Later werken als kok"],
            "Blijf oefenen",
            "Of via mbo niveau 2");

        var sanitized = PupilDreamJobGroep78Display.Sanitize(raw, Groep8);
        Assert.Single(sanitized.RouteSteps);
        Assert.StartsWith("Nu: groep 8", sanitized.RouteSteps[0], StringComparison.Ordinal);
        Assert.DoesNotContain("vmbo", string.Join(' ', sanitized.RouteSteps), StringComparison.OrdinalIgnoreCase);
        Assert.Empty(sanitized.LearnItems);
        Assert.Null(sanitized.AltRoute);
    }
}
