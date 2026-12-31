using System.Text.Json;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Core.Security;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Gemeente;

public sealed class MunicipalityAdminService(
    JobsyDbContext db,
    IOneTimeLinkService links,
    IGeocodingService geocoding,
    ILogger<MunicipalityAdminService> logger) : IMunicipalityAdminService
{
    public const int MaxOpportunityJobs = 10;

    private static readonly UserRole[] EmployerRoles =
        [UserRole.BranchManager, UserRole.RegionalManager, UserRole.EnterpriseManager];

    public async Task<IReadOnlyList<AdminMunicipalityDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var rows = await db.Municipalities.AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new
            {
                m.Id,
                m.Name,
                m.CompanyId,
                CompanyName = db.Companies.Where(c => c.Id == m.CompanyId).Select(c => c.Name).FirstOrDefault(),
                m.HrContactEmail,
                m.KernMaxDistanceKm,
                Links = db.MunicipalitySchoolLinks.Count(l => l.MunicipalityId == m.Id),
                Users = db.Users.Count(u => u.MunicipalityId == m.Id && u.Role == UserRole.Municipality),
                m.IsActive
            })
            .ToListAsync(cancellationToken);
        return rows
            .Select(r => new AdminMunicipalityDto(r.Id, r.Name, r.CompanyId, r.CompanyName, r.HrContactEmail, r.KernMaxDistanceKm, r.Links, r.Users, r.IsActive))
            .ToList();
    }

    public async Task<AdminMunicipalityDto> CreateAsync(
        AdminCreateMunicipalityRequest request,
        CancellationToken cancellationToken = default)
    {
        var name = (request.Name ?? string.Empty).Trim();
        if (name.Length == 0)
        {
            throw new InvalidOperationException("Vul de naam van de gemeente in.");
        }

        var company = await ResolveHrCompanyAsync(request.HrContactEmail, cancellationToken);
        if (await db.Municipalities.AnyAsync(m => m.CompanyId == company.Id, cancellationToken))
        {
            throw new InvalidOperationException("Dit werkgeversaccount hoort al bij een andere gemeente.");
        }

        var entity = new Municipality
        {
            Id = Guid.NewGuid(),
            Name = name,
            CompanyId = company.Id,
            CenterLocation = company.Location,
            HrContactEmail = NormalizeEmail(request.HrContactEmail),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Municipalities.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new AdminMunicipalityDto(entity.Id, entity.Name, company.Id, company.Name, entity.HrContactEmail, entity.KernMaxDistanceKm, 0, 0, true);
    }

    public async Task<AdminMunicipalityDetailDto?> GetAsync(Guid municipalityId, CancellationToken cancellationToken = default)
    {
        var summary = (await ListAsync(cancellationToken)).FirstOrDefault(m => m.Id == municipalityId);
        if (summary is null)
        {
            return null;
        }

        var municipality = await db.Municipalities.AsNoTracking().FirstAsync(m => m.Id == municipalityId, cancellationToken);
        var regions = await db.MunicipalityRegions.AsNoTracking()
            .Where(r => r.MunicipalityId == municipalityId)
            .Include(r => r.Places)
            .OrderBy(r => r.SortOrder)
            .ToListAsync(cancellationToken);
        var regionNames = regions.ToDictionary(r => r.Id, r => r.Name);
        var schools = await db.MunicipalitySchoolLinks.AsNoTracking()
            .Where(l => l.MunicipalityId == municipalityId)
            .Join(db.Schools.AsNoTracking(), l => l.SchoolId, s => s.Id, (l, s) => new { l, s })
            .ToListAsync(cancellationToken);
        var users = await db.Users.AsNoTracking()
            .Where(u => u.MunicipalityId == municipalityId && u.Role == UserRole.Municipality)
            .OrderBy(u => u.Email)
            .Select(u => new AdminMunicipalityUserDto(u.Id, u.Email, u.FullName))
            .ToListAsync(cancellationToken);

        return new AdminMunicipalityDetailDto(
            summary,
            regions.Select(r => new AdminMunicipalityRegionDto(r.Id, r.Name, r.Places.Select(p => p.PlaceName).Order(StringComparer.OrdinalIgnoreCase).ToList())).ToList(),
            schools
                .OrderBy(x => x.s.Name, StringComparer.OrdinalIgnoreCase)
                .Select(x => new AdminMunicipalitySchoolLinkDto(
                    x.s.Id,
                    x.s.Name,
                    x.s.BrinCode,
                    x.l.RegionId is { } rid && regionNames.TryGetValue(rid, out var rn) ? rn : null,
                    x.l.PlaceName,
                    SchoolMunicipalityConsentService.StatusKey(x.l.ConsentStatus)))
                .ToList(),
            users,
            ParseKeys(municipality.OpportunityDreamJobKeysJson),
            DreamJobCatalog.All.Select(j => new MunicipalityOptionDto(j.Key, j.TitleNl)).OrderBy(o => o.Label, StringComparer.OrdinalIgnoreCase).ToList());
    }

    public async Task UpdateAsync(Guid municipalityId, AdminUpdateMunicipalityRequest request, CancellationToken cancellationToken = default)
    {
        var municipality = await db.Municipalities.FirstOrDefaultAsync(m => m.Id == municipalityId, cancellationToken)
            ?? throw new InvalidOperationException("Gemeente niet gevonden.");
        var name = (request.Name ?? string.Empty).Trim();
        if (name.Length == 0)
        {
            throw new InvalidOperationException("Vul de naam van de gemeente in.");
        }

        if (request.KernMaxDistanceKm is < 1 or > 30)
        {
            throw new InvalidOperationException("Afstand tot een kern moet tussen 1 en 30 km liggen.");
        }

        var keys = (request.OpportunityDreamJobKeys ?? [])
            .Select(k => k.Trim())
            .Where(k => DreamJobCatalog.All.Any(j => j.Key == k))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (keys.Count > MaxOpportunityJobs)
        {
            throw new InvalidOperationException($"Kies maximaal {MaxOpportunityJobs} kansberoepen.");
        }

        var email = NormalizeEmail(request.HrContactEmail);
        if (!string.Equals(email, municipality.HrContactEmail, StringComparison.OrdinalIgnoreCase))
        {
            var company = await ResolveHrCompanyAsync(email, cancellationToken);
            if (company.Id != municipality.CompanyId)
            {
                if (await db.Vacancies.IgnoreQueryFilters().AnyAsync(v => v.CompanyId == municipality.CompanyId, cancellationToken))
                {
                    throw new InvalidOperationException("De gemeente heeft al vacatures bij het huidige HR-account. Kies een HR-gebruiker van hetzelfde werkgeversaccount.");
                }

                if (await db.Municipalities.AnyAsync(m => m.CompanyId == company.Id && m.Id != municipalityId, cancellationToken))
                {
                    throw new InvalidOperationException("Dit werkgeversaccount hoort al bij een andere gemeente.");
                }

                municipality.CompanyId = company.Id;
            }

            municipality.HrContactEmail = email;
        }

        municipality.Name = name;
        municipality.KernMaxDistanceKm = request.KernMaxDistanceKm;
        municipality.OpportunityDreamJobKeysJson = JsonSerializer.Serialize(keys);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SetRegionsAsync(
        Guid municipalityId,
        AdminSetMunicipalityRegionsRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await db.Municipalities.AnyAsync(m => m.Id == municipalityId, cancellationToken))
        {
            throw new InvalidOperationException("Gemeente niet gevonden.");
        }

        var existing = await db.MunicipalityRegions
            .Where(r => r.MunicipalityId == municipalityId)
            .Include(r => r.Places)
            .ToListAsync(cancellationToken);
        var knownCoords = existing
            .SelectMany(r => r.Places)
            .Where(p => p.Latitude is not null && p.Longitude is not null)
            .GroupBy(p => p.PlaceName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => (g.First().Latitude, g.First().Longitude), StringComparer.OrdinalIgnoreCase);

        var keptIds = new HashSet<Guid>();
        var order = 0;
        var notFound = new List<string>();
        foreach (var row in request.Regions.Where(r => !string.IsNullOrWhiteSpace(r.Name)))
        {
            var region = row.Id == Guid.Empty ? null : existing.FirstOrDefault(r => r.Id == row.Id);
            if (region is null)
            {
                region = new MunicipalityRegion { Id = Guid.NewGuid(), MunicipalityId = municipalityId };
                db.MunicipalityRegions.Add(region);
            }
            else
            {
                db.MunicipalityRegionPlaces.RemoveRange(region.Places);
            }

            keptIds.Add(region.Id);
            region.Name = row.Name.Trim();
            region.SortOrder = order++;
            foreach (var place in row.Places.Select(p => p.Trim()).Where(p => p.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                double? lat = null, lon = null;
                if (knownCoords.TryGetValue(place, out var known))
                {
                    (lat, lon) = known;
                }
                else
                {
                    var geo = await geocoding.GeocodeAsync($"{place}, Nederland", cancellationToken);
                    if (geo is null)
                    {
                        notFound.Add(place);
                    }
                    else
                    {
                        (lat, lon) = (geo.Latitude, geo.Longitude);
                    }
                }

                db.MunicipalityRegionPlaces.Add(new MunicipalityRegionPlace
                {
                    RegionId = region.Id,
                    PlaceName = place,
                    Latitude = lat,
                    Longitude = lon
                });
            }
        }

        foreach (var removed in existing.Where(r => !keptIds.Contains(r.Id)))
        {
            db.MunicipalityRegions.Remove(removed);
            var orphaned = await db.MunicipalitySchoolLinks.Where(l => l.RegionId == removed.Id).ToListAsync(cancellationToken);
            foreach (var link in orphaned)
            {
                link.RegionId = null;
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        if (notFound.Count > 0)
        {
            throw new InvalidOperationException($"Opgeslagen, maar deze kernen vonden we niet op de kaart: {string.Join(", ", notFound)}. Ze tellen pas mee als de naam klopt.");
        }
    }

    public async Task<MunicipalityActionResultDto> LinkSchoolAsync(
        Guid municipalityId,
        AdminLinkSchoolRequest request,
        CancellationToken cancellationToken = default)
    {
        var brin = MunicipalitySchoolPortalService.NormalizeBrin(request.BrinCode);
        if (brin is null)
        {
            return new MunicipalityActionResultDto(false, "Vul een geldig BRIN-nummer in (2 cijfers en 2 letters).");
        }

        var schools = await db.Schools.AsNoTracking().Where(s => s.BrinCode != null).ToListAsync(cancellationToken);
        var school = schools.FirstOrDefault(s => MunicipalitySchoolPortalService.NormalizeBrin(s.BrinCode) == brin);
        if (school is null)
        {
            return new MunicipalityActionResultDto(false, "Geen school met dit BRIN-nummer in Lobsy.");
        }

        var link = await db.MunicipalitySchoolLinks.FirstOrDefaultAsync(l => l.SchoolId == school.Id, cancellationToken);
        if (link is not null && link.MunicipalityId != municipalityId)
        {
            return new MunicipalityActionResultDto(false, "Deze school is al gekoppeld aan een andere gemeente.");
        }

        if (request.RegionId is { } rid
            && !await db.MunicipalityRegions.AnyAsync(r => r.Id == rid && r.MunicipalityId == municipalityId, cancellationToken))
        {
            return new MunicipalityActionResultDto(false, "Kies een regio van deze gemeente.");
        }

        if (link is null)
        {
            link = new MunicipalitySchoolLink
            {
                MunicipalityId = municipalityId,
                SchoolId = school.Id,
                ConsentStatus = MunicipalityConsentStatus.Pending,
                ShareStatisticsWithMunicipality = false,
                SchoolKindLabel = "Basisschool",
                LinkedAtUtc = DateTime.UtcNow
            };
            db.MunicipalitySchoolLinks.Add(link);
        }

        link.RegionId = request.RegionId;
        link.PlaceName = string.IsNullOrWhiteSpace(request.PlaceName) ? school.City : request.PlaceName.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return new MunicipalityActionResultDto(true, $"{school.Name} is gekoppeld. De school beslist zelf over het delen van cijfers.");
    }

    public async Task UnlinkSchoolAsync(Guid municipalityId, Guid schoolId, CancellationToken cancellationToken = default)
    {
        var link = await db.MunicipalitySchoolLinks
            .FirstOrDefaultAsync(l => l.MunicipalityId == municipalityId && l.SchoolId == schoolId, cancellationToken);
        if (link is not null)
        {
            db.MunicipalitySchoolLinks.Remove(link);
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<MunicipalityActionResultDto> CreateUserAsync(
        Guid municipalityId,
        AdminCreateMunicipalityUserRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await db.Municipalities.AnyAsync(m => m.Id == municipalityId, cancellationToken))
        {
            return new MunicipalityActionResultDto(false, "Gemeente niet gevonden.");
        }

        var email = NormalizeEmail(request.Email);
        var fullName = (request.FullName ?? string.Empty).Trim();
        if (email is null || !email.Contains('@', StringComparison.Ordinal) || fullName.Length == 0)
        {
            return new MunicipalityActionResultDto(false, "Vul een naam en een geldig e-mailadres in.");
        }

        if (await db.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            return new MunicipalityActionResultDto(false, "Dit e-mailadres is al in gebruik.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FullName = fullName,
            Role = UserRole.Municipality,
            MunicipalityId = municipalityId,
            CompanyId = null,
            IsActive = true
        };
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        await links.CreateAsync(
            OneTimeLinkPurpose.SetPassword,
            user.Id,
            companyId: null,
            email,
            OneTimeLinkRules.SetPasswordLifetime,
            createdByUserId: null,
            cancellationToken);

        logger.LogInformation("Gemeente-gebruiker aangemaakt voor municipality {MunicipalityId}.", municipalityId);
        return new MunicipalityActionResultDto(true, $"{fullName} kan nu een wachtwoord instellen via de link in de mail.");
    }

    private static string? NormalizeEmail(string? email)
        => string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();

    private async Task<Company> ResolveHrCompanyAsync(string? hrEmail, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(hrEmail)
            ?? throw new InvalidOperationException("Vul het e-mailadres in van het werkgeversaccount van HR.");
        var hr = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email && EmployerRoles.Contains(u.Role) && u.CompanyId != null, cancellationToken)
            ?? throw new InvalidOperationException("Geen werkgeversaccount gevonden met dit e-mailadres. Maak eerst een werkgeversaccount voor HR aan.");
        return await db.Companies.AsNoTracking().FirstAsync(c => c.Id == hr.CompanyId, cancellationToken);
    }

    private static List<string> ParseKeys(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
