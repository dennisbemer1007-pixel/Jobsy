using Jobsy.Core.Entities;
using Jobsy.Core.Rules;
using Jobsy.Core.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Data;

public static class SkillConfirmationDemoIds
{
    public static readonly Guid SkillKlantenId = Guid.Parse("77777777-1111-1111-1111-111111111111");
    public static readonly Guid SkillWachtId = Guid.Parse("77777777-2222-2222-2222-222222222222");
    public static readonly Guid PendingRequestId = Guid.Parse("77777777-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid ConfirmedRequestId = Guid.Parse("77777777-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly string OpenReferentToken = new('d', 64);
}

internal static class SkillConfirmationDemoSeeder
{
    public static async Task EnsureForReferenceDemoUserAsync(JobsyDbContext db, Guid userId, ILogger logger)
    {
        try
        {
            await EnsureSkillsAndRequestsAsync(db, userId);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Skill confirmation demo seed failed; continuing.");
        }
    }

    private static async Task EnsureSkillsAndRequestsAsync(JobsyDbContext db, Guid userId)
    {
        var now = DateTime.UtcNow;
        await EnsureSkillAsync(db, SkillConfirmationDemoIds.SkillKlantenId, userId, "Klanten helpen", null, now);
        await EnsureSkillAsync(db, SkillConfirmationDemoIds.SkillWachtId, userId, "Werken met een kassa", "Competenties", now);

        var confirmed = await db.SkillConfirmationRequests.FirstOrDefaultAsync(r => r.Id == SkillConfirmationDemoIds.ConfirmedRequestId);
        if (confirmed is null)
        {
            confirmed = new SkillConfirmationRequest
            {
                Id = SkillConfirmationDemoIds.ConfirmedRequestId,
                UserId = userId,
                ReferentName = "Nina de Wit",
                ReferentEmail = "nina@school.nl",
                SuggestedRole = "docent",
                Status = SkillConfirmationStatus.Confirmed,
                CandidateSendConsentAtUtc = now.AddMonths(-3),
                CandidateProfileConsentAtUtc = now.AddMonths(-3),
                ConsentVersion = SkillConfirmationRules.ConsentVersion,
                CreatedAtUtc = now.AddMonths(-3),
                UpdatedAtUtc = now.AddMonths(-3),
                CompletedAtUtc = now.AddMonths(-3),
                ClosesAtUtc = now.AddMonths(-3).AddDays(60)
            };
            db.SkillConfirmationRequests.Add(confirmed);
            db.SkillConfirmationRequestSkills.Add(new SkillConfirmationRequestSkill
            {
                Id = Guid.NewGuid(),
                RequestId = confirmed.Id,
                PassportSkillId = SkillConfirmationDemoIds.SkillKlantenId
            });
            var completed = now.AddMonths(-3);
            db.SkillConfirmationAnswers.Add(new SkillConfirmationAnswer
            {
                Id = Guid.NewGuid(),
                RequestId = confirmed.Id,
                PassportSkillId = SkillConfirmationDemoIds.SkillKlantenId,
                Choice = SkillConfirmationChoice.Yes,
                RoleText = "Docent",
                ConfirmerTruthConsentAtUtc = completed,
                ConfirmerProcessingConsentAtUtc = completed,
                ValidUntilUtc = SkillConfirmationRules.ValidUntilUtc(completed),
                HiddenFromEmployers = false
            });
        }

        var pending = await db.SkillConfirmationRequests.FirstOrDefaultAsync(r => r.Id == SkillConfirmationDemoIds.PendingRequestId);
        if (pending is null)
        {
            var created = now.AddDays(-14);
            pending = new SkillConfirmationRequest
            {
                Id = SkillConfirmationDemoIds.PendingRequestId,
                UserId = userId,
                ReferentName = "Ahmed Hassan",
                ReferentEmail = "ahmed.demo@school.nl",
                SuggestedRole = "stagebegeleider",
                Status = SkillConfirmationStatus.Pending,
                CandidateSendConsentAtUtc = created,
                CandidateProfileConsentAtUtc = created,
                ConsentVersion = SkillConfirmationRules.ConsentVersion,
                CreatedAtUtc = created,
                UpdatedAtUtc = created,
                ClosesAtUtc = SkillConfirmationRules.ClosesAtUtc(created),
                Reminder1SentAtUtc = created.AddDays(3),
                Reminder2SentAtUtc = created.AddDays(10)
            };
            db.SkillConfirmationRequests.Add(pending);
            db.SkillConfirmationRequestSkills.Add(new SkillConfirmationRequestSkill
            {
                Id = Guid.NewGuid(),
                RequestId = pending.Id,
                PassportSkillId = SkillConfirmationDemoIds.SkillWachtId
            });
            db.SkillConfirmationTokens.Add(new SkillConfirmationToken
            {
                Id = Guid.NewGuid(),
                RequestId = pending.Id,
                TokenHash = VerificationCodes.Hash(SkillConfirmationDemoIds.OpenReferentToken),
                ExpiresAtUtc = pending.ClosesAtUtc,
                CreatedAtUtc = created
            });
        }

        await db.SaveChangesAsync();
    }

    private static async Task EnsureSkillAsync(
        JobsyDbContext db,
        Guid id,
        Guid userId,
        string label,
        string? testName,
        DateTime now)
    {
        var skill = await db.PassportSkills.FirstOrDefaultAsync(s => s.Id == id);
        if (skill is not null)
        {
            return;
        }

        db.PassportSkills.Add(new PassportSkill
        {
            Id = id,
            UserId = userId,
            Label = label,
            TestName = testName,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        });
    }
}
