using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Gemeente;

public sealed class MunicipalityScopeService(JobsyDbContext db) : IMunicipalityScopeService
{
    public async Task<Guid> RequireMunicipalityIdForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var municipalityId = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId && u.IsActive && u.Role == UserRole.Municipality)
            .Select(u => u.MunicipalityId)
            .FirstOrDefaultAsync(cancellationToken);

        if (municipalityId is null || municipalityId == Guid.Empty)
        {
            throw new UnauthorizedAccessException("Geen gemeente gekoppeld aan dit account.");
        }

        await MunicipalityDemoScope.ApplyAsync(db, municipalityId.Value, cancellationToken);
        return municipalityId.Value;
    }
}

/// <summary>Resolves the province of a province user; a gemeente is visible only while it is linked and active.</summary>
public sealed class ProvinceScopeService(JobsyDbContext db) : IProvinceScopeService
{
    public async Task<Guid> RequireProvinceIdForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var provinceId = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId && u.IsActive && u.Role == UserRole.Province)
            .Select(u => u.ProvinceId)
            .FirstOrDefaultAsync(cancellationToken);

        if (provinceId is null || provinceId == Guid.Empty
            || !await db.Provinces.AsNoTracking().AnyAsync(p => p.Id == provinceId && p.IsActive, cancellationToken))
        {
            throw new UnauthorizedAccessException("Geen provincie gekoppeld aan dit account.");
        }

        db.DemoMunicipalityScopeId = provinceId.Value;
        return provinceId.Value;
    }

    public Task<bool> IsLinkedAsync(Guid provinceId, Guid municipalityId, CancellationToken cancellationToken = default)
        => db.Municipalities.AsNoTracking()
            .AnyAsync(m => m.Id == municipalityId && m.ProvinceId == provinceId && m.IsActive, cancellationToken);
}
