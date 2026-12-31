using System.Text.Json;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Security;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Gemeente;

/// <summary>Lobsy admin: provinces and which gemeenten belong to them. A gemeente belongs to at most one province.</summary>
public sealed class ProvinceAdminService(
    JobsyDbContext db,
    IOneTimeLinkService links,
    ILogger<ProvinceAdminService> logger) : IProvinceAdminService
{
    public async Task<IReadOnlyList<AdminProvinceDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var provinces = await db.Provinces.AsNoTracking().OrderBy(p => p.Name).ToListAsync(cancellationToken);
        var linked = await db.Municipalities.AsNoTracking()
            .Where(m => m.ProvinceId != null)
            .GroupBy(m => m.ProvinceId!.Value)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);
        return provinces.Select(p => Map(p, linked.GetValueOrDefault(p.Id))).ToList();
    }

    public async Task<AdminProvinceDto> CreateAsync(AdminCreateProvinceRequest request, CancellationToken cancellationToken = default)
    {
        var name = (request.Name ?? string.Empty).Trim();
        if (name.Length == 0)
        {
            throw new InvalidOperationException("Vul de naam van de provincie in.");
        }

        if (await db.Provinces.AnyAsync(p => p.Name == name, cancellationToken))
        {
            throw new InvalidOperationException("Er bestaat al een provincie met deze naam.");
        }

        var names = (request.MunicipalityNames ?? [])
            .Select(n => n.Trim())
            .Where(n => n.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var province = new Province
        {
            Id = Guid.NewGuid(),
            Name = name,
            MunicipalityNamesJson = JsonSerializer.Serialize(names),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
        };
        db.Provinces.Add(province);
        await db.SaveChangesAsync(cancellationToken);
        return Map(province, 0);
    }

    public async Task<AdminProvinceDetailDto?> GetAsync(Guid provinceId, CancellationToken cancellationToken = default)
    {
        var province = await db.Provinces.AsNoTracking().FirstOrDefaultAsync(p => p.Id == provinceId, cancellationToken);
        if (province is null)
        {
            return null;
        }

        var municipalities = await db.Municipalities.AsNoTracking()
            .Where(m => m.ProvinceId == provinceId || m.ProvinceId == null)
            .OrderBy(m => m.Name)
            .Select(m => new { m.Id, m.Name, m.ProvinceId })
            .ToListAsync(cancellationToken);
        var users = await db.Users.AsNoTracking()
            .Where(u => u.ProvinceId == provinceId && u.Role == UserRole.Province)
            .OrderBy(u => u.Email)
            .Select(u => new AdminMunicipalityUserDto(u.Id, u.Email, u.FullName))
            .ToListAsync(cancellationToken);
        return new AdminProvinceDetailDto(
            province.Id,
            province.Name,
            province.IsActive,
            MunicipalityJsonCounts.ParseKeys(province.MunicipalityNamesJson),
            municipalities.Where(m => m.ProvinceId == provinceId).Select(m => new AdminProvinceGemeenteDto(m.Id, m.Name, true)).ToList(),
            municipalities.Where(m => m.ProvinceId == null).Select(m => new AdminProvinceGemeenteDto(m.Id, m.Name, false)).ToList(),
            users);
    }

    public async Task<MunicipalityActionResultDto> LinkAsync(Guid provinceId, Guid municipalityId, CancellationToken cancellationToken = default)
    {
        var province = await db.Provinces.FirstOrDefaultAsync(p => p.Id == provinceId, cancellationToken);
        var municipality = await db.Municipalities.FirstOrDefaultAsync(m => m.Id == municipalityId, cancellationToken);
        if (province is null || municipality is null)
        {
            return new MunicipalityActionResultDto(false, "Provincie of gemeente niet gevonden.");
        }

        if (municipality.ProvinceId is { } current && current != provinceId)
        {
            return new MunicipalityActionResultDto(false, "Deze gemeente hoort al bij een andere provincie. Ontkoppel haar daar eerst.");
        }

        municipality.ProvinceId = provinceId;
        var names = MunicipalityJsonCounts.ParseKeys(province.MunicipalityNamesJson);
        if (!names.Contains(municipality.Name, StringComparer.OrdinalIgnoreCase))
        {
            names.Add(municipality.Name);
            province.MunicipalityNamesJson = JsonSerializer.Serialize(names);
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Gemeente {MunicipalityId} gekoppeld aan provincie {ProvinceId}.", municipalityId, provinceId);
        return new MunicipalityActionResultDto(true, $"{municipality.Name} is gekoppeld aan {province.Name}.");
    }

    public async Task<MunicipalityActionResultDto> UnlinkAsync(Guid provinceId, Guid municipalityId, CancellationToken cancellationToken = default)
    {
        var municipality = await db.Municipalities.FirstOrDefaultAsync(m => m.Id == municipalityId && m.ProvinceId == provinceId, cancellationToken);
        if (municipality is null)
        {
            return new MunicipalityActionResultDto(false, "Deze gemeente hoort niet bij deze provincie.");
        }

        municipality.ProvinceId = null;
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Gemeente {MunicipalityId} ontkoppeld van provincie {ProvinceId}.", municipalityId, provinceId);
        return new MunicipalityActionResultDto(true, $"{municipality.Name} is ontkoppeld. De provincie ziet deze gemeente nu als ‘nog niet aangesloten’.");
    }

    public async Task<MunicipalityActionResultDto> CreateUserAsync(Guid provinceId, AdminCreateMunicipalityUserRequest request, CancellationToken cancellationToken = default)
    {
        if (!await db.Provinces.AnyAsync(p => p.Id == provinceId, cancellationToken))
        {
            return new MunicipalityActionResultDto(false, "Provincie niet gevonden.");
        }

        var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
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
            Role = UserRole.Province,
            ProvinceId = provinceId,
            IsActive = true,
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
        logger.LogInformation("Provincie-gebruiker aangemaakt voor province {ProvinceId}.", provinceId);
        return new MunicipalityActionResultDto(true, $"{fullName} kan nu een wachtwoord instellen via de link in de mail.");
    }

    private static AdminProvinceDto Map(Province p, int linked)
    {
        var names = MunicipalityJsonCounts.ParseKeys(p.MunicipalityNamesJson);
        return new AdminProvinceDto(p.Id, p.Name, p.IsActive, linked, Math.Max(names.Count, linked));
    }
}
