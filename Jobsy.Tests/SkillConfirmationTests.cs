using System.Text.RegularExpressions;
using Jobsy.Core.Contracts;
using Jobsy.Core.Email;
using Jobsy.Core.Email.Model;
using Jobsy.Core.Rules;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Tests;

public sealed class SkillConfirmationTests
{
    [Fact]
    public async Task Request_open_submit_yes_shows_on_partner_facts()
    {
        await using var db = CreateDb();
        var userId = Guid.NewGuid();
        db.Users.Add(new User
        {
            Id = userId,
            Email = "sara@example.com",
            FullName = "Sara Veldhuis",
            FirstName = "Sara",
            Role = UserRole.Candidate,
            IsActive = true
        });
        var skillId = Guid.NewGuid();
        db.PassportSkills.Add(new PassportSkill
        {
            Id = skillId,
            UserId = userId,
            Label = "Klanten helpen",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var mail = new CapturingMailer();
        var sut = CreateSut(db, mail);
        var (ok, _, _) = await sut.RequestAsync(
            userId,
            [skillId],
            "Ahmed Hassan",
            "ahmed@school.nl",
            "docent",
            true,
            true);
        Assert.True(ok);
        var token = TokenFrom(mail);

        var open = await sut.OpenAsync(token);
        Assert.NotNull(open);
        Assert.Equal("open", open!.State);

        var submit = await sut.SubmitAsync(
            token,
            "Docent",
            true,
            true,
            [new SkillConfirmationSubmitAnswer(skillId, SkillConfirmationChoice.Yes, null)]);
        Assert.Equal("ok", submit);

        var facts = await sut.PartnerFactsAsync(userId);
        Assert.Single(facts);
        Assert.Equal("Klanten helpen", facts[0].Label);
        Assert.Equal("Docent", facts[0].Role);
    }

    private static string TokenFrom(CapturingMailer mail)
    {
        var token = Regex.Match(mail.Sent[^1].Mail.Text, @"/vaardigheid-bevestiging/([a-f0-9]{64})").Groups[1].Value;
        Assert.False(string.IsNullOrWhiteSpace(token));
        return token;
    }

    [Fact]
    public async Task Purge_removes_old_closed_requests()
    {
        await using var db = CreateDb();
        var userId = Guid.NewGuid();
        db.Users.Add(new User
        {
            Id = userId,
            Email = "purge@example.com",
            Role = UserRole.Candidate,
            IsActive = true
        });
        var old = DateTime.UtcNow.AddDays(-90);
        var request = new SkillConfirmationRequest
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ReferentName = "X",
            ReferentEmail = "x@y.nl",
            SuggestedRole = "collega",
            Status = SkillConfirmationStatus.Expired,
            CandidateSendConsentAtUtc = old,
            CandidateProfileConsentAtUtc = old,
            ConsentVersion = SkillConfirmationRules.ConsentVersion,
            CreatedAtUtc = old,
            UpdatedAtUtc = old,
            ClosesAtUtc = old.AddDays(60)
        };
        db.SkillConfirmationRequests.Add(request);
        await db.SaveChangesAsync();

        var sut = CreateSut(db, new CapturingMailer());
        var removed = await sut.PurgeRetentionAsync(DateTime.UtcNow);
        Assert.Equal(1, removed);
        Assert.Empty(await db.SkillConfirmationRequests.ToListAsync());
    }

    private static SkillConfirmationService CreateSut(JobsyDbContext db, CapturingMailer mail)
        => new(db, mail, new UserNotificationService(db), new AlwaysOnSkillFeatures(), new FakeCompetencies());

    private static JobsyDbContext CreateDb()
        => new(new DbContextOptionsBuilder<JobsyDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private sealed class CapturingMailer : ITransactionalMailer
    {
        public List<(ComposedEmail Mail, string To)> Sent { get; } = [];

        public Task<EmailSendOutcome> SendAsync(
            ComposedEmail mail,
            string to,
            EmailSendOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            Sent.Add((mail, to));
            return Task.FromResult(new EmailSendOutcome(true, false, null, EmailDeliveryKind.Provider));
        }
    }

    private sealed class AlwaysOnSkillFeatures : IPlatformFeatureService
    {
        public Task<PlatformFeatureSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new PlatformFeatureSnapshot(
                true, false, "http://localhost:5201", null,
                SkillConfirmationEnabled: true));

        public Task<PlatformFeatureSnapshot> UpdateAsync(PlatformFeatureUpdate update, CancellationToken cancellationToken = default)
            => GetAsync(cancellationToken);
    }

    private sealed class FakeCompetencies : ICandidateCompetencyService
    {
        public Task<CandidateCompetencyStateDto> GetAsync(Guid userId, CancellationToken cancellationToken = default)
            => Task.FromResult(new CandidateCompetencyStateDto(
                CandidateCompetencyStatuses.Completed, new Dictionary<int, int>(), 0, 0, null, null, null, null, [], [], "", 1, 0, false));

        public Task<CandidateCompetencyStateDto> SaveAsync(
            Guid userId,
            IReadOnlyDictionary<int, int> answers,
            bool complete,
            CancellationToken cancellationToken = default)
            => GetAsync(userId, cancellationToken);

        public Task<CompetencyScores?> GetCompletedScoresAsync(Guid userId, CancellationToken cancellationToken = default)
            => Task.FromResult<CompetencyScores?>(null);

        public Task<IReadOnlyList<CandidateMatchedVacancyDto>> GetTopMatchesAsync(Guid userId, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<CandidateMatchedVacancyDto>>([]);
    }
}
