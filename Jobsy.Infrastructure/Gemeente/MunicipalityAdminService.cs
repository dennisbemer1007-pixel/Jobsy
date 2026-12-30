using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Security;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Gemeente;

public sealed class MunicipalityAdminService(
    JobsyDbContext db,
    IOneTimeLinkService links,
    ILogger<MunicipalityAdminService> logger) : IMunicipalityAdminService
{
    public async Task<IReadOnlyList<AdminMunicipalityDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await (
                from m in db.Municipalities.AsNoTracking()
                join c in db.Companies.AsNoTracking() on m.CompanyId equals c.Id
                let linkCount = db.MunicipalitySchoolLinks.Count(l => l.MunicipalityId == m.Id)
                orderby m.Name
                select new AdminMunicipalityDto(m.Id, m.Name, m.CompanyId, c.Name, linkCount, m.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<AdminMunicipalityDto> CreateAsync(
        AdminCreateMunicipalityRequest request,
        CancellationToken cancellationToken = default)
    {
        var company = await db.Companies.FirstOrDefaultAsync(c => c.Id == request.CompanyId, cancellationToken)
            ?? throw new InvalidOperationException("Bedrijf niet gevonden.");

        var entity = new Municipality
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            CompanyId = company.Id,
            CenterLocation = company.Location,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Municipalities.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new AdminMunicipalityDto(entity.Id, entity.Name, company.Id, company.Name, 0, true);
    }

    public async Task<IReadOnlyList<AdminMunicipalitySchoolLinkDto>> GetSchoolLinksAsync(
        Guid municipalityId,
        CancellationToken cancellationToken = default)
    {
        var links = await db.MunicipalitySchoolLinks.AsNoTracking()
            .Where(l => l.MunicipalityId == municipalityId)
            .Join(db.Schools.AsNoTracking(), l => l.SchoolId, s => s.Id, (l, s) => new { l, s })
            .ToListAsync(cancellationToken);

        return links
            .Select(x => new AdminMunicipalitySchoolLinkDto(
                x.s.Id,
                x.s.Name,
                x.s.City,
                x.l.ShareStatisticsWithMunicipality))
            .OrderBy(x => x.SchoolName)
            .ToList();
    }

    public async Task SetSchoolLinksAsync(
        Guid municipalityId,
        AdminSetMunicipalitySchoolLinksRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await db.MunicipalitySchoolLinks
            .Where(l => l.MunicipalityId == municipalityId)
            .ToListAsync(cancellationToken);
        db.MunicipalitySchoolLinks.RemoveRange(existing);

        foreach (var row in request.Schools)
        {
            db.MunicipalitySchoolLinks.Add(new MunicipalitySchoolLink
            {
                MunicipalityId = municipalityId,
                SchoolId = row.SchoolId,
                ShareStatisticsWithMunicipality = row.ShareStatisticsWithMunicipality,
                LinkedAtUtc = DateTime.UtcNow
            });
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Guid> CreateUserAsync(
        Guid municipalityId,
        AdminCreateMunicipalityUserRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await db.Municipalities.AnyAsync(m => m.Id == municipalityId, cancellationToken))
        {
            throw new InvalidOperationException("Gemeente niet gevonden.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw new InvalidOperationException("E-mailadres is al in gebruik.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FullName = request.FullName.Trim(),
            Role = UserRole.Municipality,
            MunicipalityId = municipalityId,
            CompanyId = await db.Municipalities.Where(m => m.Id == municipalityId).Select(m => (Guid?)m.CompanyId).FirstAsync(cancellationToken),
            IsActive = true
        };
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        await links.CreateAsync(
            OneTimeLinkPurpose.SetPassword,
            user.Id,
            companyId: user.CompanyId,
            email,
            OneTimeLinkRules.SetPasswordLifetime,
            createdByUserId: null,
            cancellationToken);

        logger.LogInformation("Gemeente-gebruiker aangemaakt voor municipality {MunicipalityId}", municipalityId);
        return user.Id;
    }

    public async Task<IReadOnlyList<AdminMunicipalityRegionDto>> GetRegionsAsync(
        Guid municipalityId,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.MunicipalityRegions.AsNoTracking()
            .Where(r => r.MunicipalityId == municipalityId)
            .Include(r => r.Places)
            .OrderBy(r => r.SortOrder)
            .ToListAsync(cancellationToken);

        return rows.Select(r => new AdminMunicipalityRegionDto(
            r.Id,
            r.Name,
            r.Places.Select(p => p.PlaceName).ToList())).ToList();
    }

    public async Task SetRegionsAsync(
        Guid municipalityId,
        AdminSetMunicipalityRegionsRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await db.MunicipalityRegions
            .Where(r => r.MunicipalityId == municipalityId)
            .Include(r => r.Places)
            .ToListAsync(cancellationToken);
        db.MunicipalityRegions.RemoveRange(existing);

        var order = 0;
        foreach (var region in request.Regions)
        {
            var entity = new MunicipalityRegion
            {
                Id = region.Id == Guid.Empty ? Guid.NewGuid() : region.Id,
                MunicipalityId = municipalityId,
                Name = region.Name.Trim(),
                SortOrder = order++
            };
            db.MunicipalityRegions.Add(entity);
            foreach (var place in region.Places.Where(p => !string.IsNullOrWhiteSpace(p)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                db.MunicipalityRegionPlaces.Add(new MunicipalityRegionPlace
                {
                    RegionId = entity.Id,
                    PlaceName = place.Trim()
                });
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
