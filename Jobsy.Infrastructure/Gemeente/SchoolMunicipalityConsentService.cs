using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Gemeente;

/// <summary>Opt-in by the school itself. Every decision is logged with who, when and which text version.</summary>
public sealed class SchoolMunicipalityConsentService(
    JobsyDbContext db,
    ISchoolAggregateSnapshotter snapshotter,
    ILogger<SchoolMunicipalityConsentService> logger,
    TimeProvider? clock = null) : ISchoolMunicipalityConsentService
{
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;

    public async Task<IReadOnlyList<SchoolMunicipalityConsentDto>> GetForSchoolAsync(
        Guid schoolId,
        CancellationToken cancellationToken = default)
    {
        var links = await db.MunicipalitySchoolLinks.AsNoTracking()
            .Where(l => l.SchoolId == schoolId)
            .Join(db.Municipalities.AsNoTracking().Where(m => m.IsActive), l => l.MunicipalityId, m => m.Id, (l, m) => new { Link = l, m.Name, m.ProvinceId })
            .ToListAsync(cancellationToken);
        var provinceIds = links.Select(x => x.ProvinceId).OfType<Guid>().Distinct().ToList();
        var provinces = await db.Provinces.AsNoTracking()
            .Where(p => provinceIds.Contains(p.Id) && p.IsActive)
            .ToDictionaryAsync(p => p.Id, p => p.Name, cancellationToken);
        var deciderIds = links.Select(x => x.Link.ConsentDecidedByUserId).OfType<Guid>().Distinct().ToList();
        var names = await db.Users.AsNoTracking()
            .Where(u => deciderIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        return links
            .OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .Select(x => new SchoolMunicipalityConsentDto(
                x.Link.MunicipalityId,
                x.Name,
                StatusKey(x.Link.ConsentStatus),
                x.Link.ConsentDecidedAtUtc,
                x.Link.ConsentDecidedByUserId is { } id && names.TryGetValue(id, out var n) ? n : null,
                x.Link.ConsentTextVersion,
                MunicipalityConsentText.VersionFor(x.ProvinceId is { } p && provinces.ContainsKey(p)),
                x.ProvinceId is { } pid ? provinces.GetValueOrDefault(pid) : null))
            .ToList();
    }

    public async Task<MunicipalityActionResultDto> DecideAsync(
        Guid schoolId,
        Guid actorUserId,
        SchoolMunicipalityConsentRequest request,
        CancellationToken cancellationToken = default)
    {
        var link = await db.MunicipalitySchoolLinks
            .FirstOrDefaultAsync(l => l.SchoolId == schoolId && l.MunicipalityId == request.MunicipalityId, cancellationToken);
        if (link is null)
        {
            return new MunicipalityActionResultDto(false, "Je school is niet gekoppeld aan deze gemeente.");
        }

        var municipality = await db.Municipalities.AsNoTracking()
            .Where(m => m.Id == request.MunicipalityId)
            .Select(m => new { m.Name, m.ProvinceId })
            .FirstAsync(cancellationToken);
        var name = municipality.Name;
        var inProvince = municipality.ProvinceId is { } provinceId
                         && await db.Provinces.AsNoTracking().AnyAsync(p => p.Id == provinceId && p.IsActive, cancellationToken);
        var textVersion = MunicipalityConsentText.VersionFor(inProvince);

        var now = _clock.GetUtcNow().UtcDateTime;
        var decision = request.Share
            ? MunicipalityConsentStatus.Granted
            : link.ConsentStatus == MunicipalityConsentStatus.Granted
                ? MunicipalityConsentStatus.Withdrawn
                : MunicipalityConsentStatus.Declined;

        link.ConsentStatus = decision;
        link.ShareStatisticsWithMunicipality = decision == MunicipalityConsentStatus.Granted;
        link.ConsentDecidedAtUtc = now;
        link.ConsentDecidedByUserId = actorUserId;
        link.ConsentTextVersion = textVersion;
        db.MunicipalitySchoolConsentEvents.Add(new MunicipalitySchoolConsentEvent
        {
            Id = Guid.NewGuid(),
            MunicipalityId = link.MunicipalityId,
            SchoolId = schoolId,
            Decision = decision,
            DecidedByUserId = actorUserId,
            TextVersion = textVersion,
            AtUtc = now
        });
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "School {SchoolId} set municipality consent for {MunicipalityId} to {Decision}.",
            schoolId,
            link.MunicipalityId,
            decision);

        if (decision == MunicipalityConsentStatus.Granted)
        {
            await snapshotter.SnapshotSchoolYearAsync(
                schoolId,
                SchoolYear.Current(DateOnly.FromDateTime(now)),
                cancellationToken);
            return new MunicipalityActionResultDto(true, $"Je deelt nu totalen met {name}. Je kunt dit altijd weer intrekken.");
        }

        return new MunicipalityActionResultDto(true, decision == MunicipalityConsentStatus.Withdrawn
            ? $"Toestemming ingetrokken. {name} ziet vanaf nu geen cijfers meer van je school."
            : $"Je deelt geen totalen met {name}.");
    }

    public static string StatusKey(MunicipalityConsentStatus status) => status switch
    {
        MunicipalityConsentStatus.Granted => "granted",
        MunicipalityConsentStatus.Declined => "declined",
        MunicipalityConsentStatus.Withdrawn => "withdrawn",
        _ => "pending"
    };
}
