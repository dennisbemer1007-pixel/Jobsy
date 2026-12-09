using Jobsy.Tests.Uat;
using Jobsy.Web.Navigation;

namespace Jobsy.Tests;

public class AdminPillarNavTests
{
    [Theory]
    [InlineData("/admin", AdminMainPillar.Algemeen)]
    [InlineData("/admin/instellingen", AdminMainPillar.Algemeen)]
    [InlineData("/admin/gebruikers", AdminMainPillar.Algemeen)]
    [InlineData("/admin/scholen/dashboard", AdminMainPillar.Scholen)]
    [InlineData("/admin/scholen", AdminMainPillar.Scholen)]
    [InlineData("/admin/kandidaten", AdminMainPillar.Onboarding)]
    [InlineData("/admin/onboarding", AdminMainPillar.Onboarding)]
    [InlineData("/admin/vacatures/dashboard", AdminMainPillar.Vacatures)]
    [InlineData("/admin/vacatures", AdminMainPillar.Vacatures)]
    [InlineData("/admin/organisaties", AdminMainPillar.Vacatures)]
    public void ResolvePillar_maps_known_routes(string path, AdminMainPillar expected)
        => Assert.Equal(expected, AdminPillarNav.ResolvePillar(path));

    [Fact]
    public void Every_available_admin_href_still_resolves_in_AdminNav()
    {
        var routes = RazorRouteIndex.Load();
        foreach (var item in AdminNav.AvailableItems())
        {
            var page = routes.Find(item.Href);
            Assert.NotNull(page);
            Assert.Contains("Admin", page!.Roles, StringComparer.OrdinalIgnoreCase);
            Assert.NotNull(AdminNav.Resolve(item.Href));
        }
    }

    [Fact]
    public void Main_tabs_cover_all_pillars()
    {
        var pillars = AdminPillarNav.MainTabs.Select(t => t.Pillar).ToArray();
        Assert.Equal(
            [AdminMainPillar.Algemeen, AdminMainPillar.Scholen, AdminMainPillar.Onboarding, AdminMainPillar.Vacatures],
            pillars);
    }
}
