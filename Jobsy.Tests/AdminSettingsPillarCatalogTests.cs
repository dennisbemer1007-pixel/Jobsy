using Jobsy.Web.Admin;

namespace Jobsy.Tests;

public class AdminSettingsPillarCatalogTests
{
    [Fact]
    public void Every_catalog_entry_has_exactly_one_pillar_mapping()
    {
        foreach (var entry in PlatformSettingsCatalog.Entries)
        {
            Assert.True(AdminSettingsPillarCatalog.ByKey.ContainsKey(entry.Key), $"Missing pillar mapping for {entry.Key}");
            var pillar = AdminSettingsPillarCatalog.PillarFor(entry.Key);
            Assert.True(Enum.IsDefined(pillar));
        }
    }
}
