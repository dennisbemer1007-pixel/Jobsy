using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Ops;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Jobsy.Tests.Gemeente;

/// <summary>
/// The Zeeland demo lives in the shared acceptatie database; its vacancies and job seekers must only
/// show up on the gemeente dashboard, never on the banenkaart, in the talent pool or for other employers.
/// </summary>
public sealed class MunicipalityDemoSpilloverTests
{
    [Fact]
    public async Task Demo_vacancies_are_hidden_unless_the_context_is_scoped_to_the_municipality()
    {
        var name = await SeedAsync();
        await using var plain = Open(name);
        await using var scoped = Open(name);
        scoped.DemoMunicipalityScopeId = AcceptatieGemeenteZeelandDemoEnsurer.MunicipalityId;
        await using var otherEmployer = Open(name);
        otherEmployer.EnforceCompanyScopeIds = [Guid.NewGuid()];
        await using var otherMunicipality = Open(name);
        otherMunicipality.DemoMunicipalityScopeId = Guid.NewGuid();

        var demoTotal = await plain.Vacancies.IgnoreQueryFilters().CountAsync(v => v.DemoMunicipalityId != null);
        Assert.True(demoTotal > 50);
        Assert.Equal(demoTotal, await scoped.Vacancies.CountAsync(v => v.DemoMunicipalityId != null));
        Assert.Equal(0, await plain.Vacancies.CountAsync(v => v.DemoMunicipalityId != null));
        Assert.Equal(0, await otherEmployer.Vacancies.CountAsync());
        Assert.Equal(0, await otherMunicipality.Vacancies.CountAsync(v => v.DemoMunicipalityId != null));
    }

    [Fact]
    public async Task Gemeente_hr_account_still_sees_its_own_demo_vacancies()
    {
        var name = await SeedAsync();
        await using var hr = Open(name);
        hr.EnforceCompanyScopeIds = [AcceptatieGemeenteZeelandDemoEnsurer.HrCompanyId];

        Assert.True(await hr.Vacancies.AnyAsync(v => v.CompanyId == AcceptatieGemeenteZeelandDemoEnsurer.HrCompanyId));
    }

    [Fact]
    public async Task Banenkaart_index_excludes_demo_vacancies_even_for_test_viewers()
    {
        var name = await SeedAsync();
        var services = new ServiceCollection()
            .AddDbContext<JobsyDbContext>(o => o.UseInMemoryDatabase(name))
            .BuildServiceProvider();
        using var index = new VacancyDiscoveryIndex(services.GetRequiredService<IServiceScopeFactory>(), NullLogger<VacancyDiscoveryIndex>.Instance);

        await using var raw = Open(name);
        var demoIds = (await raw.Vacancies.IgnoreQueryFilters().Where(v => v.DemoMunicipalityId != null).Select(v => v.Id).ToListAsync()).ToHashSet();
        Assert.NotEmpty(demoIds);

        Assert.DoesNotContain(await index.GetActiveAsync(), r => demoIds.Contains(r.Id));
        Assert.DoesNotContain(await index.GetActiveIncludingTestAsync(), r => demoIds.Contains(r.Id));
    }

    [Fact]
    public async Task Demo_job_seekers_never_reach_the_talent_pool_or_open_for_work_lists()
    {
        var name = await SeedAsync();
        await using var db = Open(name);
        Assert.Equal(0, await db.Users.CountAsync(u => u.DemoMunicipalityId != null));
        var seekers = await db.Users.IgnoreQueryFilters().Where(u => u.DemoMunicipalityId == AcceptatieGemeenteZeelandDemoEnsurer.MunicipalityId).ToListAsync();
        Assert.True(seekers.Count > 100);
        Assert.All(seekers, u =>
        {
            Assert.Equal(UserRole.Candidate, u.Role);
            Assert.False(u.OpenForWork);
            Assert.True(u.IsTestAccount);
        });

        foreach (var u in seekers)
        {
            u.TalentPoolConsentAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        var hits = await new TalentPoolService(db, null!, null!, null!, null!)
            .SearchAsync(AcceptatieGemeenteZeelandDemoEnsurer.HrCompanyId, new TalentPoolSearchQuery(Take: 100));
        var ids = seekers.Select(s => s.Id).ToHashSet();
        Assert.DoesNotContain(hits, h => ids.Contains(h.CandidateUserId));
    }

    private static async Task<string> SeedAsync()
    {
        var name = Guid.NewGuid().ToString("N");
        await using var db = Open(name);
        Assert.True(await AcceptatieGemeenteZeelandDemoEnsurer.TryEnsureAsync(
            db, MunicipalityDashboardTests.AcceptatieConfig(), NullLogger.Instance, MunicipalityDashboardTests.Now));
        return name;
    }

    private static JobsyDbContext Open(string name)
        => new(new DbContextOptionsBuilder<JobsyDbContext>().UseInMemoryDatabase(name).Options);
}
