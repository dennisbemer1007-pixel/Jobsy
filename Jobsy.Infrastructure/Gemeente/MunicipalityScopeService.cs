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

        db.DemoMunicipalityScopeId = municipalityId.Value;
        return municipalityId.Value;
    }
}
