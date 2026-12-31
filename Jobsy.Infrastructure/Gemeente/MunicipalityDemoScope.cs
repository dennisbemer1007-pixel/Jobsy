using Jobsy.Core.Entities;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Gemeente;

/// <summary>
/// Demo records are stamped with the id of the province when the demo gemeente belongs to one, so one
/// province demo serves all its gemeenten. Geography still decides which gemeente a record counts in.
/// </summary>
internal static class MunicipalityDemoScope
{
    public static Guid Of(Municipality municipality) => municipality.ProvinceId ?? municipality.Id;

    public static async Task ApplyAsync(JobsyDbContext db, Guid municipalityId, CancellationToken ct)
    {
        var provinceId = await db.Municipalities.AsNoTracking()
            .Where(m => m.Id == municipalityId)
            .Select(m => m.ProvinceId)
            .FirstOrDefaultAsync(ct);
        db.DemoMunicipalityScopeId = provinceId ?? municipalityId;
    }
}
