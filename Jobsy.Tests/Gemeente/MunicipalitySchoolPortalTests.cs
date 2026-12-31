using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Gemeente;
using Jobsy.Infrastructure.Scholen;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Jobsy.Tests.Gemeente;

public sealed class MunicipalitySchoolPortalTests
{
    private static readonly Guid MunicipalityId = Guid.NewGuid();
    private static readonly Guid ActorId = Guid.NewGuid();

    [Fact]
    public async Task Cannot_change_the_director_of_an_existing_school()
    {
        await using var db = CreateDb();
        var invites = new RecordingInvites();
        var schoolId = await AddLinkedSchoolAsync(db, "12AB", createdByMunicipality: false);

        var result = await Service(db, invites).ChangeDirectorAsync(
            MunicipalityId, ActorId, schoolId, new MunicipalityDirectorRequest("Nieuwe Directeur", "nieuw@school.jobsy.local"));

        Assert.False(result.Ok);
        Assert.Equal(MunicipalitySchoolPortalService.DirectorManagedByLobsyMessage, result.Message);
        Assert.Empty(invites.Sent);
        var page = await Service(db, invites).GetSchoolsPageAsync(MunicipalityId);
        Assert.False(Assert.Single(page.Schools).CanManageDirector);
    }

    [Fact]
    public async Task Cannot_resend_an_invite_when_the_school_has_an_active_director()
    {
        await using var db = CreateDb();
        var invites = new RecordingInvites();
        var schoolId = await AddLinkedSchoolAsync(db, "12AC", createdByMunicipality: true);
        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = "directeur@school.jobsy.local",
            FullName = "Actieve Directeur",
            Role = UserRole.SchoolAdmin,
            SchoolId = schoolId,
            IsActive = true,
            LastLoginAtUtc = DateTime.UtcNow.AddDays(-2),
        });
        await db.SaveChangesAsync();

        var resend = await Service(db, invites).ResendInviteAsync(MunicipalityId, ActorId, schoolId);
        var change = await Service(db, invites).ChangeDirectorAsync(
            MunicipalityId, ActorId, schoolId, new MunicipalityDirectorRequest("Ander", "ander@school.jobsy.local"));

        Assert.False(resend.Ok);
        Assert.Equal(MunicipalitySchoolPortalService.DirectorManagedByLobsyMessage, resend.Message);
        Assert.False(change.Ok);
        Assert.Empty(invites.Sent);
        var page = await Service(db, invites).GetSchoolsPageAsync(MunicipalityId);
        Assert.False(Assert.Single(page.Schools).CanManageDirector);
    }

    [Fact]
    public async Task Accepted_director_invite_also_blocks_the_municipality()
    {
        await using var db = CreateDb();
        var invites = new RecordingInvites();
        var schoolId = await AddLinkedSchoolAsync(db, "12AD", createdByMunicipality: true);
        db.SchoolStaffInvites.Add(new SchoolStaffInvite
        {
            Id = Guid.NewGuid(),
            SchoolId = schoolId,
            Email = "directeur@school.jobsy.local",
            FullName = "Directeur",
            Role = JobsyRoles.SchoolAdmin,
            TokenHash = "x",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-5),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(2),
            AcceptedAtUtc = DateTime.UtcNow.AddDays(-4),
        });
        await db.SaveChangesAsync();

        var resend = await Service(db, invites).ResendInviteAsync(MunicipalityId, ActorId, schoolId);

        Assert.False(resend.Ok);
        Assert.Empty(invites.Sent);
    }

    [Fact]
    public async Task Linking_an_existing_school_by_brin_sends_no_invite()
    {
        await using var db = CreateDb();
        var invites = new RecordingInvites();
        var existing = new School { Id = Guid.NewGuid(), Name = "Bestaande School", City = "Goes", BrinCode = "34CD", CreatedAtUtc = DateTime.UtcNow };
        db.Schools.Add(existing);
        await db.SaveChangesAsync();

        var result = await Service(db, invites).AddOrLinkSchoolAsync(
            MunicipalityId, ActorId, new MunicipalitySchoolRequest("34cd", string.Empty, null, "Goes", "Iemand", "iemand@school.jobsy.local"));

        Assert.True(result.Ok, result.Message);
        Assert.Empty(invites.Sent);
        var link = await db.MunicipalitySchoolLinks.SingleAsync(l => l.SchoolId == existing.Id);
        Assert.Equal(MunicipalityConsentStatus.Pending, link.ConsentStatus);
        Assert.False(link.CreatedByMunicipality);
        Assert.Null(link.InvitedAtUtc);
        Assert.Null(link.DirectorEmail);
        Assert.Empty(await db.SchoolStaffInvites.ToListAsync());
    }

    [Fact]
    public async Task Own_new_school_still_gets_an_invite_and_can_change_director_until_someone_accepts()
    {
        await using var db = CreateDb();
        var invites = new RecordingInvites();

        var added = await Service(db, invites).AddOrLinkSchoolAsync(
            MunicipalityId, ActorId, new MunicipalitySchoolRequest("56EF", "Nieuwe Basisschool", null, "Goes", "Eerste Directeur", "eerste@school.jobsy.local"));
        Assert.True(added.Ok, added.Message);
        var schoolId = (await db.Schools.SingleAsync(s => s.BrinCode == "56EF")).Id;
        Assert.True((await db.MunicipalitySchoolLinks.SingleAsync(l => l.SchoolId == schoolId)).CreatedByMunicipality);

        var resend = await Service(db, invites).ResendInviteAsync(MunicipalityId, ActorId, schoolId);
        var change = await Service(db, invites).ChangeDirectorAsync(
            MunicipalityId, ActorId, schoolId, new MunicipalityDirectorRequest("Tweede Directeur", "tweede@school.jobsy.local"));

        Assert.True(resend.Ok, resend.Message);
        Assert.True(change.Ok, change.Message);
        Assert.Equal(["eerste@school.jobsy.local", "eerste@school.jobsy.local", "tweede@school.jobsy.local"], invites.Sent);
        var page = await Service(db, invites).GetSchoolsPageAsync(MunicipalityId);
        Assert.True(Assert.Single(page.Schools).CanManageDirector);
    }

    private static async Task<Guid> AddLinkedSchoolAsync(JobsyDbContext db, string brin, bool createdByMunicipality)
    {
        var school = new School { Id = Guid.NewGuid(), Name = "School " + brin, City = "Goes", BrinCode = brin, CreatedAtUtc = DateTime.UtcNow };
        db.Schools.Add(school);
        db.MunicipalitySchoolLinks.Add(new MunicipalitySchoolLink
        {
            MunicipalityId = MunicipalityId,
            SchoolId = school.Id,
            ConsentStatus = MunicipalityConsentStatus.Pending,
            DirectorName = "Oude Directeur",
            DirectorEmail = "oud@school.jobsy.local",
            InvitedAtUtc = DateTime.UtcNow.AddDays(-10),
            LinkedAtUtc = DateTime.UtcNow.AddDays(-10),
            CreatedByMunicipality = createdByMunicipality,
        });
        await db.SaveChangesAsync();
        return school.Id;
    }

    private static JobsyDbContext CreateDb()
    {
        var db = new JobsyDbContext(new DbContextOptionsBuilder<JobsyDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        db.Municipalities.Add(new Municipality { Id = MunicipalityId, Name = "Testgemeente", CompanyId = Guid.NewGuid() });
        db.SaveChanges();
        return db;
    }

    private static MunicipalitySchoolPortalService Service(JobsyDbContext db, RecordingInvites invites)
        => new(db, invites, NullLogger<MunicipalitySchoolPortalService>.Instance);

    private sealed class RecordingInvites : ISchoolStaffInviteService
    {
        public List<string> Sent { get; } = [];

        public Task<SchoolStaffInviteResult> InviteSchoolAdminAsync(Guid schoolId, string fullName, string email, Guid invitedByUserId, CancellationToken cancellationToken = default)
        {
            Sent.Add(email);
            return Task.FromResult(new SchoolStaffInviteResult(Guid.NewGuid(), Guid.NewGuid(), email, fullName, JobsyRoles.SchoolAdmin, DateTime.UtcNow.AddDays(7), true));
        }

        public Task<SchoolStaffInviteResult> InviteTeacherAsync(Guid schoolId, string fullName, string email, IReadOnlyList<Guid> classIds, Guid invitedByUserId, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task RevokeAsync(Guid inviteId, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<SchoolStaffInvite?> FindValidByTokenAsync(string rawToken, CancellationToken cancellationToken = default)
            => Task.FromResult<SchoolStaffInvite?>(null);
    }
}
