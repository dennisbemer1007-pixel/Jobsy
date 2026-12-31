using System.Text.Json;
using System.Text.RegularExpressions;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Gemeente;

public sealed partial class MunicipalitySchoolPortalService(
    JobsyDbContext db,
    ISchoolStaffInviteService invites,
    ILogger<MunicipalitySchoolPortalService> logger) : IMunicipalitySchoolPortalService
{
    [GeneratedRegex(@"^[0-9]{2}[A-Z]{2}$", RegexOptions.CultureInvariant)]
    private static partial Regex BrinRegex();

    [GeneratedRegex(@"^[^@\s]+@([a-z0-9]([a-z0-9\-]*[a-z0-9])?(\.[a-z0-9]([a-z0-9\-]*[a-z0-9])?)+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();

    public async Task<MunicipalitySchoolsPageDto> GetSchoolsPageAsync(
        Guid municipalityId,
        CancellationToken cancellationToken = default)
    {
        var municipality = await db.Municipalities.AsNoTracking()
            .FirstAsync(m => m.Id == municipalityId, cancellationToken);
        var regions = await db.MunicipalityRegions.AsNoTracking()
            .Where(r => r.MunicipalityId == municipalityId)
            .OrderBy(r => r.SortOrder).ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);
        var regionNames = regions.ToDictionary(r => r.Id, r => r.Name);

        var links = await db.MunicipalitySchoolLinks.AsNoTracking()
            .Where(l => l.MunicipalityId == municipalityId)
            .Join(db.Schools.AsNoTracking(), l => l.SchoolId, s => s.Id, (l, s) => new { Link = l, School = s })
            .ToListAsync(cancellationToken);
        var schoolIds = links.Select(x => x.School.Id).ToList();
        var openInvites = await OpenInviteSchoolIdsAsync(schoolIds, cancellationToken);
        var withDirector = await SchoolIdsWithActiveDirectorAsync(schoolIds, cancellationToken);

        var rows = new List<MunicipalityManagedSchoolDto>();
        int sharing = 0, noChoice = 0, invitesOpen = 0;
        foreach (var x in links.OrderBy(x => x.School.Name, StringComparer.OrdinalIgnoreCase))
        {
            var inviteOpen = openInvites.Contains(x.School.Id);
            var (label, tone) = StatusOf(x.Link.ConsentStatus, inviteOpen);
            switch (tone)
            {
                case "ok":
                    sharing++;
                    break;
                case "warn":
                    noChoice++;
                    break;
                case "muted":
                    invitesOpen++;
                    break;
            }

            var region = x.Link.RegionId is { } rid && regionNames.TryGetValue(rid, out var rn) ? rn : null;
            var place = string.IsNullOrWhiteSpace(x.Link.PlaceName) ? x.School.City : x.Link.PlaceName;
            var regionKern = string.Join(" · ", new[] { region, place }.Where(s => !string.IsNullOrWhiteSpace(s)));
            rows.Add(new MunicipalityManagedSchoolDto(
                x.School.Id,
                x.School.Name,
                x.School.BrinCode,
                string.IsNullOrEmpty(regionKern) ? "Onbekend" : regionKern,
                x.Link.DirectorName,
                x.Link.DirectorEmail,
                label,
                tone,
                inviteOpen,
                x.Link.CreatedByMunicipality && !withDirector.Contains(x.School.Id)));
        }

        return new MunicipalitySchoolsPageDto(
            municipality.Name,
            regions.Select(r => new MunicipalityOptionDto(r.Id.ToString(), r.Name)).ToList(),
            rows,
            sharing,
            noChoice,
            invitesOpen);
    }

    public static (string Label, string Tone) StatusOf(MunicipalityConsentStatus status, bool inviteOpen)
    {
        if (status == MunicipalityConsentStatus.Granted)
        {
            return ("Toestemming gegeven", "ok");
        }

        if (inviteOpen)
        {
            return ("Uitnodiging verstuurd", "muted");
        }

        return status == MunicipalityConsentStatus.Withdrawn
            ? ("Toestemming ingetrokken", "alert")
            : ("Nog geen toestemming", "warn");
    }

    public static string? NormalizeBrin(string? brin)
    {
        var value = (brin ?? string.Empty).Trim().Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        return BrinRegex().IsMatch(value) ? value : null;
    }

    public async Task<MunicipalityBrinCheckDto> CheckBrinAsync(
        Guid municipalityId,
        string? brinCode,
        CancellationToken cancellationToken = default)
    {
        var brin = NormalizeBrin(brinCode);
        if (brin is null)
        {
            return new MunicipalityBrinCheckDto(false, false, false, false, null, BrinFormatMessage);
        }

        var school = await FindByBrinAsync(brin, cancellationToken);
        if (school is null)
        {
            return new MunicipalityBrinCheckDto(true, false, false, false, null, "Deze school staat nog niet in Lobsy. Vul de gegevens in en verstuur de uitnodiging.");
        }

        var link = await db.MunicipalitySchoolLinks.AsNoTracking()
            .FirstOrDefaultAsync(l => l.SchoolId == school.Id, cancellationToken);
        if (link is null)
        {
            return new MunicipalityBrinCheckDto(true, true, false, false, school.Name, $"{school.Name} staat al in Lobsy. Je vraagt een koppeling aan; we sturen geen uitnodiging en de school beslist zelf over het delen van cijfers. Directeur en e-mailadres zijn niet nodig.");
        }

        return link.MunicipalityId == municipalityId
            ? new MunicipalityBrinCheckDto(true, true, true, false, school.Name, $"{school.Name} is al gekoppeld aan jouw gemeente.")
            : new MunicipalityBrinCheckDto(true, true, false, true, null, "Deze school is al gekoppeld aan een andere gemeente.");
    }

    private const string BrinFormatMessage = "Vul een BRIN-nummer in van 4 tekens: 2 cijfers en 2 letters, bijvoorbeeld 01AB.";

    public async Task<MunicipalityActionResultDto> AddOrLinkSchoolAsync(
        Guid municipalityId,
        Guid actorUserId,
        MunicipalitySchoolRequest request,
        CancellationToken cancellationToken = default)
    {
        var brin = NormalizeBrin(request.BrinCode);
        if (brin is null)
        {
            return Fail(BrinFormatMessage);
        }

        var (placeOk, regionId, place, placeError) = await ResolvePlaceAsync(municipalityId, request.RegionId, request.Place, cancellationToken);
        if (!placeOk)
        {
            return Fail(placeError);
        }

        var existing = await FindByBrinAsync(brin, cancellationToken);
        if (existing is not null)
        {
            var link = await db.MunicipalitySchoolLinks.AsNoTracking()
                .FirstOrDefaultAsync(l => l.SchoolId == existing.Id, cancellationToken);
            if (link is not null)
            {
                return Fail(link.MunicipalityId == municipalityId
                    ? $"{existing.Name} is al gekoppeld aan jouw gemeente."
                    : "Deze school is al gekoppeld aan een andere gemeente.");
            }

            var pending = NewLink(municipalityId, existing.Id, regionId, place, null, null);
            pending.InvitedAtUtc = null;
            db.MunicipalitySchoolLinks.Add(pending);
            await db.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Gemeente {MunicipalityId} linked existing school {SchoolId}.", municipalityId, existing.Id);
            return new MunicipalityActionResultDto(true, $"Koppeling aangevraagd voor {existing.Name}. De school ziet de vraag in het eigen schoolportaal en beslist zelf over het delen van cijfers.");
        }

        var directorName = (request.DirectorName ?? string.Empty).Trim();
        var directorEmail = (request.DirectorEmail ?? string.Empty).Trim().ToLowerInvariant();
        var emailMatch = EmailRegex().Match(directorEmail);
        if (directorName.Length == 0 || !emailMatch.Success)
        {
            return Fail("Vul de naam en een geldig e-mailadres van de directeur in.");
        }

        var name = (request.Name ?? string.Empty).Trim();
        if (name.Length == 0)
        {
            return Fail("Vul de naam van de school in.");
        }

        var domain = emailMatch.Groups[1].Value.ToLowerInvariant();
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = name,
            City = place ?? string.Empty,
            BrinCode = brin,
            AllowedEmailDomains = JsonSerializer.Serialize(new[] { domain }),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = actorUserId
        };
        db.Schools.Add(school);
        var ownLink = NewLink(municipalityId, school.Id, regionId, place, directorName, directorEmail);
        ownLink.CreatedByMunicipality = true;
        db.MunicipalitySchoolLinks.Add(ownLink);
        await db.SaveChangesAsync(cancellationToken);

        var error = await TryInviteAsync(school.Id, directorName, directorEmail, actorUserId, cancellationToken);
        if (error is not null)
        {
            return Fail($"{name} is toegevoegd, maar de uitnodiging lukte niet: {error}");
        }

        logger.LogInformation("Gemeente {MunicipalityId} created school {SchoolId} and invited its director.", municipalityId, school.Id);
        return new MunicipalityActionResultDto(true, $"Uitnodiging verstuurd naar {name} ({directorEmail}).");
    }

    public async Task<MunicipalityActionResultDto> ResendInviteAsync(
        Guid municipalityId,
        Guid actorUserId,
        Guid schoolId,
        CancellationToken cancellationToken = default)
    {
        var link = await FindLinkAsync(municipalityId, schoolId, cancellationToken);
        if (link is null)
        {
            return Fail(NotLinkedMessage);
        }

        if (!await CanManageDirectorAsync(link, cancellationToken))
        {
            return Fail(DirectorManagedByLobsyMessage);
        }

        if (string.IsNullOrWhiteSpace(link.DirectorEmail) || string.IsNullOrWhiteSpace(link.DirectorName))
        {
            return Fail("Er is nog geen directeur bekend. Kies eerst Directeur wijzigen.");
        }

        var schoolName = await SchoolNameAsync(schoolId, cancellationToken);
        await RevokeOpenInvitesAsync(schoolId, cancellationToken);
        var error = await TryInviteAsync(schoolId, link.DirectorName, link.DirectorEmail, actorUserId, cancellationToken);
        if (error is not null)
        {
            return Fail(error);
        }

        link.InvitedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return new MunicipalityActionResultDto(true, $"Uitnodiging opnieuw verstuurd naar {schoolName} ({link.DirectorEmail}).");
    }

    public async Task<MunicipalityActionResultDto> ChangeDirectorAsync(
        Guid municipalityId,
        Guid actorUserId,
        Guid schoolId,
        MunicipalityDirectorRequest request,
        CancellationToken cancellationToken = default)
    {
        var link = await FindLinkAsync(municipalityId, schoolId, cancellationToken);
        if (link is null)
        {
            return Fail(NotLinkedMessage);
        }

        if (!await CanManageDirectorAsync(link, cancellationToken))
        {
            return Fail(DirectorManagedByLobsyMessage);
        }

        var name = (request.DirectorName ?? string.Empty).Trim();
        var email = (request.DirectorEmail ?? string.Empty).Trim().ToLowerInvariant();
        if (name.Length == 0 || !EmailRegex().IsMatch(email))
        {
            return Fail("Vul de naam en een geldig e-mailadres van de directeur in.");
        }

        await RevokeOpenInvitesAsync(schoolId, cancellationToken);
        var error = await TryInviteAsync(schoolId, name, email, actorUserId, cancellationToken);
        if (error is not null)
        {
            return Fail(error);
        }

        link.DirectorName = name;
        link.DirectorEmail = email;
        link.InvitedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        var schoolName = await SchoolNameAsync(schoolId, cancellationToken);
        return new MunicipalityActionResultDto(true, $"Directeur van {schoolName} gewijzigd. De uitnodiging is verstuurd naar {email}.");
    }

    public async Task<MunicipalityActionResultDto> UnlinkAsync(
        Guid municipalityId,
        Guid schoolId,
        CancellationToken cancellationToken = default)
    {
        var link = await FindLinkAsync(municipalityId, schoolId, cancellationToken);
        if (link is null)
        {
            return Fail(NotLinkedMessage);
        }

        var schoolName = await SchoolNameAsync(schoolId, cancellationToken);
        db.MunicipalitySchoolLinks.Remove(link);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Gemeente {MunicipalityId} unlinked school {SchoolId}.", municipalityId, schoolId);
        return new MunicipalityActionResultDto(true, $"{schoolName} is ontkoppeld. De gemeente ziet geen cijfers meer van deze school.");
    }

    private const string NotLinkedMessage = "Deze school is niet gekoppeld aan jouw gemeente.";

    public const string DirectorManagedByLobsyMessage = "Deze school heeft al een directeur. Een wijziging regelt de Lobsy-beheerder.";

    /// <summary>
    /// A gemeente may only manage the director of a school it added itself, and only until a director
    /// has accepted an invite or logged in. Existing schools manage their own staff.
    /// </summary>
    private async Task<bool> CanManageDirectorAsync(MunicipalitySchoolLink link, CancellationToken cancellationToken)
        => link.CreatedByMunicipality
           && !(await SchoolIdsWithActiveDirectorAsync([link.SchoolId], cancellationToken)).Contains(link.SchoolId);

    private async Task<HashSet<Guid>> SchoolIdsWithActiveDirectorAsync(List<Guid> schoolIds, CancellationToken cancellationToken)
    {
        var loggedIn = await db.Users.AsNoTracking()
            .Where(u => u.SchoolId != null
                        && schoolIds.Contains(u.SchoolId.Value)
                        && u.Role == UserRole.SchoolAdmin
                        && u.IsActive
                        && u.LastLoginAtUtc != null)
            .Select(u => u.SchoolId!.Value)
            .ToListAsync(cancellationToken);
        var accepted = await db.SchoolStaffInvites.AsNoTracking()
            .Where(i => schoolIds.Contains(i.SchoolId) && i.Role == JobsyRoles.SchoolAdmin && i.AcceptedAtUtc != null)
            .Select(i => i.SchoolId)
            .ToListAsync(cancellationToken);
        return loggedIn.Concat(accepted).ToHashSet();
    }

    private static MunicipalityActionResultDto Fail(string message) => new(false, message);

    private static MunicipalitySchoolLink NewLink(Guid municipalityId, Guid schoolId, Guid? regionId, string? place, string? directorName, string? directorEmail)
        => new()
        {
            MunicipalityId = municipalityId,
            SchoolId = schoolId,
            ConsentStatus = MunicipalityConsentStatus.Pending,
            ShareStatisticsWithMunicipality = false,
            SchoolKindLabel = "Basisschool",
            RegionId = regionId,
            PlaceName = place,
            DirectorName = directorName,
            DirectorEmail = directorEmail,
            InvitedAtUtc = DateTime.UtcNow,
            LinkedAtUtc = DateTime.UtcNow
        };

    private Task<MunicipalitySchoolLink?> FindLinkAsync(Guid municipalityId, Guid schoolId, CancellationToken cancellationToken)
        => db.MunicipalitySchoolLinks.FirstOrDefaultAsync(
            l => l.MunicipalityId == municipalityId && l.SchoolId == schoolId,
            cancellationToken);

    private async Task<string> SchoolNameAsync(Guid schoolId, CancellationToken cancellationToken)
        => await db.Schools.AsNoTracking().Where(s => s.Id == schoolId).Select(s => s.Name).FirstOrDefaultAsync(cancellationToken)
           ?? "De school";

    private async Task<School?> FindByBrinAsync(string brin, CancellationToken cancellationToken)
    {
        var candidates = await db.Schools.AsNoTracking()
            .Where(s => s.BrinCode != null)
            .ToListAsync(cancellationToken);
        return candidates.FirstOrDefault(s => string.Equals(NormalizeBrin(s.BrinCode), brin, StringComparison.Ordinal));
    }

    private async Task<(bool Ok, Guid? RegionId, string? Place, string Error)> ResolvePlaceAsync(
        Guid municipalityId,
        Guid? regionId,
        string? place,
        CancellationToken cancellationToken)
    {
        var regions = await db.MunicipalityRegions.AsNoTracking()
            .Where(r => r.MunicipalityId == municipalityId)
            .Include(r => r.Places)
            .ToListAsync(cancellationToken);
        var trimmed = string.IsNullOrWhiteSpace(place) ? null : place.Trim();
        if (regions.Count == 0)
        {
            return (true, null, trimmed, string.Empty);
        }

        var region = regionId is { } rid ? regions.FirstOrDefault(r => r.Id == rid) : null;
        if (region is null)
        {
            return (false, null, null, "Kies een regio van jouw gemeente.");
        }

        if (trimmed is null)
        {
            return (false, null, null, "Vul de kern of plaats van de school in.");
        }

        if (region.Places.Count > 0)
        {
            var match = region.Places.FirstOrDefault(p => string.Equals(p.PlaceName, trimmed, StringComparison.OrdinalIgnoreCase));
            if (match is null)
            {
                var options = string.Join(", ", region.Places.Select(p => p.PlaceName).Order(StringComparer.OrdinalIgnoreCase));
                return (false, null, null, $"{trimmed} hoort niet bij {region.Name}. Kies een van: {options}.");
            }

            trimmed = match.PlaceName;
        }

        return (true, region.Id, trimmed, string.Empty);
    }

    private async Task<HashSet<Guid>> OpenInviteSchoolIdsAsync(List<Guid> schoolIds, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var open = await db.SchoolStaffInvites.AsNoTracking()
            .Where(i => schoolIds.Contains(i.SchoolId)
                        && i.Role == JobsyRoles.SchoolAdmin
                        && i.RevokedAtUtc == null
                        && i.AcceptedAtUtc == null
                        && i.ExpiresAtUtc > now)
            .Select(i => i.SchoolId)
            .ToListAsync(cancellationToken);
        return open.ToHashSet();
    }

    private async Task RevokeOpenInvitesAsync(Guid schoolId, CancellationToken cancellationToken)
    {
        var open = await db.SchoolStaffInvites
            .Where(i => i.SchoolId == schoolId
                        && i.Role == JobsyRoles.SchoolAdmin
                        && i.RevokedAtUtc == null
                        && i.AcceptedAtUtc == null)
            .ToListAsync(cancellationToken);
        foreach (var invite in open)
        {
            invite.RevokedAtUtc = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<string?> TryInviteAsync(Guid schoolId, string name, string email, Guid actorUserId, CancellationToken cancellationToken)
    {
        try
        {
            await invites.InviteSchoolAdminAsync(schoolId, name, email, actorUserId, cancellationToken);
            return null;
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            return ex.Message;
        }
    }
}
