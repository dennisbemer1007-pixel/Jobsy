using System.Text.Json;
using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Gemeente;

public sealed class MunicipalitySchoolPortalService(
    JobsyDbContext db,
    ISchoolStaffInviteService invites,
    ILogger<MunicipalitySchoolPortalService> logger) : IMunicipalitySchoolPortalService
{
    private static readonly Regex DomainRegex = new(
        @"^[a-z0-9]([a-z0-9\-]*[a-z0-9])?(\.[a-z0-9]([a-z0-9\-]*[a-z0-9])?)+$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public async Task<MunicipalitySchoolsPageDto> GetSchoolsPageAsync(
        Guid municipalityId,
        CancellationToken cancellationToken = default)
    {
        var municipality = await db.Municipalities.AsNoTracking()
            .FirstAsync(m => m.Id == municipalityId, cancellationToken);

        var schoolYear = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow));
        var links = await db.MunicipalitySchoolLinks.AsNoTracking()
            .Where(l => l.MunicipalityId == municipalityId)
            .Join(db.Schools.AsNoTracking(), l => l.SchoolId, s => s.Id, (l, s) => new { l, s })
            .OrderBy(x => x.s.Name)
            .ToListAsync(cancellationToken);

        var schoolIds = links.Select(x => x.s.Id).ToList();
        var aggregates = await db.SchoolClassAggregates.AsNoTracking()
            .Where(a => a.SchoolId != null && schoolIds.Contains(a.SchoolId.Value) && a.SchoolYearStart == schoolYear)
            .ToListAsync(cancellationToken);

        var admins = await db.Users.AsNoTracking()
            .Where(u => u.SchoolId != null && schoolIds.Contains(u.SchoolId.Value) && u.Role == UserRole.SchoolAdmin && u.IsActive)
            .Select(u => u.SchoolId!.Value)
            .ToListAsync(cancellationToken);

        var openInvites = await db.SchoolStaffInvites.AsNoTracking()
            .Where(i => schoolIds.Contains(i.SchoolId)
                        && i.Role == Jobsy.Core.Authorization.JobsyRoles.SchoolAdmin
                        && i.RevokedAtUtc == null
                        && i.AcceptedAtUtc == null
                        && i.ExpiresAtUtc > DateTime.UtcNow)
            .Select(i => i.SchoolId)
            .ToListAsync(cancellationToken);

        var rows = new List<MunicipalitySchoolListRowDto>();
        foreach (var x in links)
        {
            var aggs = aggregates.Where(a => a.SchoolId == x.s.Id).ToList();
            var completed = aggs.Sum(a => a.CompletedCount);
            var total = aggs.Sum(a => a.PupilCount);
            var hasAdmin = admins.Contains(x.s.Id);
            var inviteOpen = !hasAdmin && openInvites.Contains(x.s.Id);

            int? completedOut = null;
            int? totalOut = null;
            string shareStatus;
            if (!x.l.ShareStatisticsWithMunicipality)
            {
                shareStatus = completed > 0 ? "Nog geen toestemming" : "Nog niet gestart";
            }
            else if (completed < SchoolAnonymity.MinGroupSize)
            {
                shareStatus = "Te weinig leerlingen";
            }
            else
            {
                shareStatus = "Toestemming gegeven";
                completedOut = completed;
                totalOut = total;
            }

            var participation = completed > 0
                ? "Doet mee"
                : inviteOpen ? "Uitnodiging verstuurd" : "Nog niet gestart";

            var director = hasAdmin ? "Gekoppeld" : inviteOpen ? "Uitnodiging open" : "Nog niet uitgenodigd";

            rows.Add(new MunicipalitySchoolListRowDto(
                x.s.Id,
                x.s.Name,
                x.s.City,
                string.IsNullOrWhiteSpace(x.l.SchoolKindLabel) ? "Basisschool" : x.l.SchoolKindLabel!,
                participation,
                completedOut,
                totalOut,
                shareStatus,
                director));
        }

        var participating = rows.Count(r => r.ParticipationStatus == "Doet mee");
        var sharing = links.Count(x => x.l.ShareStatisticsWithMunicipality);
        var openDirector = rows.Count(r => r.DirectorStatus == "Uitnodiging open");

        return new MunicipalitySchoolsPageDto(
            municipality.Name,
            SchoolYear.Label(schoolYear),
            new MunicipalitySchoolsSummaryDto(links.Count, participating, sharing, openDirector),
            rows);
    }

    public async Task<Guid> CreateSchoolAndInviteDirectorAsync(
        Guid municipalityId,
        Guid actorUserId,
        MunicipalityCreateSchoolRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.City))
        {
            throw new InvalidOperationException("Naam en plaats zijn verplicht.");
        }

        if (string.IsNullOrWhiteSpace(request.DirectorName) || string.IsNullOrWhiteSpace(request.DirectorEmail))
        {
            throw new InvalidOperationException("Directeur naam en e-mail zijn verplicht.");
        }

        var email = request.DirectorEmail.Trim().ToLowerInvariant();
        var domain = email.Split('@').LastOrDefault();
        if (string.IsNullOrWhiteSpace(domain) || !DomainRegex.IsMatch(domain))
        {
            throw new InvalidOperationException("E-mailadres van de directeur is ongeldig.");
        }

        await EnsurePlaceAllowedAsync(municipalityId, request.City.Trim(), cancellationToken);

        if (await db.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            var existingUser = await db.Users.AsNoTracking().FirstAsync(u => u.Email == email, cancellationToken);
            if (existingUser.SchoolId is not null
                && await db.MunicipalitySchoolLinks.AnyAsync(
                    l => l.SchoolId == existingUser.SchoolId && l.MunicipalityId != municipalityId,
                    cancellationToken))
            {
                throw new InvalidOperationException("Dit account hoort bij een andere organisatie.");
            }

            throw new InvalidOperationException("E-mailadres is al in gebruik.");
        }

        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            City = request.City.Trim(),
            BrinCode = string.IsNullOrWhiteSpace(request.BrinCode) ? null : request.BrinCode.Trim(),
            AllowedEmailDomains = JsonSerializer.Serialize(new[] { domain }),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = actorUserId
        };
        db.Schools.Add(school);
        db.MunicipalitySchoolLinks.Add(new MunicipalitySchoolLink
        {
            MunicipalityId = municipalityId,
            SchoolId = school.Id,
            ShareStatisticsWithMunicipality = false,
            SchoolKindLabel = string.IsNullOrWhiteSpace(request.SchoolKind) ? "Basisschool" : request.SchoolKind.Trim(),
            LinkedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);

        await invites.InviteSchoolAdminAsync(
            school.Id,
            request.DirectorName.Trim(),
            email,
            actorUserId,
            cancellationToken);

        logger.LogInformation(
            "Gemeente {MunicipalityId} created school {SchoolId} and invited director (no credentials returned to gemeente).",
            municipalityId,
            school.Id);

        return school.Id;
    }

    private async Task EnsurePlaceAllowedAsync(Guid municipalityId, string city, CancellationToken cancellationToken)
    {
        var regions = await db.MunicipalityRegions.AsNoTracking()
            .Where(r => r.MunicipalityId == municipalityId)
            .Include(r => r.Places)
            .ToListAsync(cancellationToken);

        if (regions.Count == 0)
        {
            return;
        }

        var allowed = regions
            .SelectMany(r => r.Places)
            .Any(p => string.Equals(p.PlaceName, city, StringComparison.OrdinalIgnoreCase));

        if (!allowed)
        {
            throw new InvalidOperationException("Deze plaats hoort niet bij uw regio's.");
        }
    }
}
