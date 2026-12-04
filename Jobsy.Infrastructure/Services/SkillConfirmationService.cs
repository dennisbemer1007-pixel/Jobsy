using System.Security.Cryptography;
using Jobsy.Core.Email;
using Jobsy.Core.Email.Model;
using Jobsy.Core.Entities;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Localization;
using Jobsy.Core.Passport;
using Jobsy.Core.Rules;
using Jobsy.Core.Privacy;
using Jobsy.Core.Security;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Services;

public sealed class SkillConfirmationService(
    JobsyDbContext db,
    ITransactionalMailer mailer,
    IUserNotificationService notifications,
    IPlatformFeatureService platform,
    ICandidateCompetencyService competencies)
{
    public async Task<bool> IsFeatureEnabledAsync(CancellationToken cancellationToken = default)
    {
        var snap = await platform.GetAsync(cancellationToken);
        return snap.SkillConfirmationEnabled;
    }

    public async Task<IReadOnlyList<SkillConfirmationSkillRow>> ListSkillsAsync(
        Guid userId,
        string language,
        CancellationToken cancellationToken = default)
    {
        await EnsureTestSkillsSyncedAsync(userId, language, cancellationToken);
        var now = DateTime.UtcNow;
        var skills = await db.PassportSkills.AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.Label)
            .ToListAsync(cancellationToken);
        var answers = await db.SkillConfirmationAnswers.AsNoTracking()
            .Include(a => a.Request)
            .Where(a => a.Request.UserId == userId)
            .ToListAsync(cancellationToken);
        var pendingSkillIds = await db.SkillConfirmationRequestSkills.AsNoTracking()
            .Include(x => x.Request)
            .Where(x => x.Request.UserId == userId
                        && x.Request.Status == SkillConfirmationStatus.Pending
                        && x.Request.ClosesAtUtc > now)
            .GroupBy(x => x.PassportSkillId)
            .Select(g => new { SkillId = g.Key, RequestId = g.OrderByDescending(x => x.Request.CreatedAtUtc).First().RequestId })
            .ToDictionaryAsync(x => x.SkillId, x => x.RequestId, cancellationToken);

        return skills.Select(skill =>
        {
            var latestYes = answers
                .Where(a => a.PassportSkillId == skill.Id
                            && string.Equals(a.Choice, SkillConfirmationChoice.Yes, StringComparison.Ordinal))
                .OrderByDescending(a => a.ValidUntilUtc)
                .FirstOrDefault();
            var yes = answers
                .Where(a => a.PassportSkillId == skill.Id && SkillConfirmationRules.IsPartnerVisibleYes(a, now))
                .OrderByDescending(a => a.ValidUntilUtc)
                .FirstOrDefault();
            var displayYes = yes
                               ?? (latestYes is not null
                                   && latestYes.ValidUntilUtc is DateTime until
                                   && until > now
                                   ? latestYes
                                   : null);
            var any = answers
                .Where(a => a.PassportSkillId == skill.Id && SkillConfirmationRules.IsCandidateVisibleAnswer(a))
                .OrderByDescending(a => a.Request.CompletedAtUtc)
                .FirstOrDefault();
            var origin = displayYes is not null
                ? SkillConfirmationRules.OriginConfirmed
                : !string.IsNullOrWhiteSpace(skill.TestName)
                    ? SkillConfirmationRules.OriginTest
                    : SkillConfirmationRules.OriginSelf;
            var hidden = skill.HiddenFromEmployers || (displayYes?.HiddenFromEmployers ?? false);
            pendingSkillIds.TryGetValue(skill.Id, out var pendingRequestId);
            var canRenew = latestYes is not null
                           && (latestYes.ValidUntilUtc is null || latestYes.ValidUntilUtc <= now);
            return new SkillConfirmationSkillRow(
                skill.Id,
                skill.Label,
                skill.TestName,
                origin,
                hidden,
                displayYes?.RoleText,
                displayYes?.Request.ReferentName,
                displayYes?.Request.CompletedAtUtc,
                displayYes?.ValidUntilUtc,
                any is not null && any.Choice != SkillConfirmationChoice.Yes
                    ? any.Choice
                    : null,
                yes?.RequestId ?? latestYes?.RequestId,
                pendingRequestId,
                canRenew);
        }).ToList();
    }

    public async Task<SkillConfirmationRequestDetail?> GetRequestAsync(
        Guid userId,
        Guid requestId,
        CancellationToken cancellationToken = default)
    {
        var r = await db.SkillConfirmationRequests.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == requestId && x.UserId == userId, cancellationToken);
        if (r is null)
        {
            return null;
        }

        var now = DateTime.UtcNow;
        var linked = await db.SkillConfirmationRequestSkills.AsNoTracking()
            .Include(x => x.PassportSkill)
            .Where(x => x.RequestId == r.Id)
            .ToListAsync(cancellationToken);
        return new SkillConfirmationRequestDetail(
            r.Id,
            SkillConfirmationRules.DisplayStatus(r, now),
            r.ReferentName,
            r.SuggestedRole,
            r.CreatedAtUtc,
            r.ClosesAtUtc,
            linked.Select(l => l.PassportSkill.Label).ToList(),
            SkillConfirmationRules.BuildWaitTimeline(r, now),
            r.TwoWeekNoticeSentAtUtc is not null);
    }

    public async Task<IReadOnlyList<SkillConfirmationRequestRow>> ListPendingRequestsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var rows = await db.SkillConfirmationRequests.AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.UpdatedAtUtc)
            .ToListAsync(cancellationToken);
        var ids = rows.Select(r => r.Id).ToList();
        var skillLinks = ids.Count == 0
            ? []
            : await db.SkillConfirmationRequestSkills.AsNoTracking()
                .Include(x => x.PassportSkill)
                .Where(x => ids.Contains(x.RequestId))
                .ToListAsync(cancellationToken);
        var skillsByRequest = skillLinks.GroupBy(x => x.RequestId).ToDictionary(g => g.Key, g => g.ToList());

        return rows.Select(r =>
        {
            skillsByRequest.TryGetValue(r.Id, out var linked);
            return new SkillConfirmationRequestRow(
                r.Id,
                SkillConfirmationRules.DisplayStatus(r, now),
                r.ReferentName,
                r.SuggestedRole,
                r.CreatedAtUtc,
                r.ClosesAtUtc,
                linked?.Select(l => l.PassportSkill.Label).ToList() ?? [],
                BuildReminderTimeline(r),
                r.Reminder1SentAtUtc,
                r.Reminder2SentAtUtc,
                r.Reminder3SentAtUtc,
                r.Reminder4SentAtUtc,
                r.TwoWeekNoticeSentAtUtc);
        }).ToList();
    }

    public async Task<(bool Ok, string? Error, Guid? RequestId)> RequestAsync(
        Guid userId,
        IReadOnlyList<Guid> skillIds,
        string? referentName,
        string? email,
        string? suggestedRole,
        bool sendConsent,
        bool profileConsent,
        CancellationToken cancellationToken = default)
    {
        if (!await IsFeatureEnabledAsync(cancellationToken))
        {
            return (false, "disabled", null);
        }

        if (!sendConsent || !profileConsent)
        {
            return (false, "consent", null);
        }

        var name = SkillConfirmationRules.NormalizeName(referentName);
        var role = SkillConfirmationRules.NormalizeSuggestedRole(suggestedRole);
        var mail = (email ?? string.Empty).Trim();
        if (name is null || role is null || !SkillConfirmationRules.IsValidEmail(mail))
        {
            return (false, "referent", null);
        }

        var distinct = skillIds.Distinct().ToList();
        if (distinct.Count is 0 or > SkillConfirmationRules.MaxSkillsPerRequest)
        {
            return (false, "skills", null);
        }

        var owned = await db.PassportSkills
            .Where(s => s.UserId == userId && distinct.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);
        if (owned.Count != distinct.Count)
        {
            return (false, "skills", null);
        }

        var now = DateTime.UtcNow;
        var request = new SkillConfirmationRequest
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ReferentName = name,
            ReferentEmail = mail,
            SuggestedRole = role,
            Status = SkillConfirmationStatus.Pending,
            CandidateSendConsentAtUtc = now,
            CandidateProfileConsentAtUtc = now,
            ConsentVersion = SkillConfirmationRules.ConsentVersion,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            ClosesAtUtc = SkillConfirmationRules.ClosesAtUtc(now)
        };
        db.SkillConfirmationRequests.Add(request);
        foreach (var skillId in distinct)
        {
            db.SkillConfirmationRequestSkills.Add(new SkillConfirmationRequestSkill
            {
                Id = Guid.NewGuid(),
                RequestId = request.Id,
                PassportSkillId = skillId
            });
        }

        var plaintext = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        var token = new SkillConfirmationToken
        {
            Id = Guid.NewGuid(),
            RequestId = request.Id,
            TokenHash = VerificationCodes.Hash(plaintext),
            ExpiresAtUtc = request.ClosesAtUtc,
            CreatedAtUtc = now
        };
        db.SkillConfirmationTokens.Add(token);
        await db.SaveChangesAsync(cancellationToken);

        var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, cancellationToken);
        var snap = await platform.GetAsync(cancellationToken);
        var baseUrl = string.IsNullOrWhiteSpace(snap.PublicWebBaseUrl) ? "https://lobsy.nl" : snap.PublicWebBaseUrl;
        var link = EmailLinks.For(baseUrl).SkillConfirmation(plaintext);
        var labels = await db.PassportSkills.AsNoTracking()
            .Where(s => distinct.Contains(s.Id))
            .OrderBy(s => s.Label)
            .Select(s => s.Label)
            .ToListAsync(cancellationToken);
        var candidateName = NameParts.FirstName(user.FirstName) ?? NameParts.FirstName(user.FullName) ?? "iemand";
        var message = TransactionalEmails.SkillConfirmationRequest(
            baseUrl,
            name,
            candidateName,
            labels,
            link,
            request.ClosesAtUtc);
        var sent = await mailer.SendAsync(
            message,
            mail,
            new EmailSendOptions(IdempotencyKey: "skill-conf:" + token.Id.ToString("N")),
            cancellationToken);
        if (!sent.Sent)
        {
            db.SkillConfirmationTokens.Remove(token);
            db.SkillConfirmationRequestSkills.RemoveRange(
                await db.SkillConfirmationRequestSkills.Where(x => x.RequestId == request.Id).ToListAsync(cancellationToken));
            db.SkillConfirmationRequests.Remove(request);
            await db.SaveChangesAsync(cancellationToken);
            return (false, "mail", null);
        }

        return (true, null, request.Id);
    }

    public async Task<(bool Ok, string? Error)> RevokeAsync(Guid userId, Guid requestId, CancellationToken cancellationToken = default)
    {
        var row = await db.SkillConfirmationRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.UserId == userId, cancellationToken);
        if (row is null)
        {
            return (false, "not_found");
        }

        row.Status = SkillConfirmationStatus.Revoked;
        row.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> SetAnswerHiddenAsync(
        Guid userId,
        Guid requestId,
        Guid skillId,
        bool hidden,
        CancellationToken cancellationToken = default)
    {
        var answer = await db.SkillConfirmationAnswers
            .Include(a => a.Request)
            .FirstOrDefaultAsync(
                a => a.RequestId == requestId && a.Request.UserId == userId && a.PassportSkillId == skillId,
                cancellationToken);
        if (answer is null)
        {
            return (false, "not_found");
        }

        answer.HiddenFromEmployers = hidden;
        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Ok, string? Error, Guid? SkillId)> AddSelfSkillAsync(
        Guid userId,
        string? label,
        CancellationToken cancellationToken = default)
    {
        var normalized = SkillConfirmationRules.NormalizeLabel(label);
        if (normalized is null)
        {
            return (false, "label", null);
        }

        var exists = await db.PassportSkills.AnyAsync(
            s => s.UserId == userId && s.Label == normalized,
            cancellationToken);
        if (exists)
        {
            return (false, "duplicate", null);
        }

        var now = DateTime.UtcNow;
        var skill = new PassportSkill
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Label = normalized,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        db.PassportSkills.Add(skill);
        await db.SaveChangesAsync(cancellationToken);
        return (true, null, skill.Id);
    }

    public async Task<SkillConfirmationPublicView?> OpenAsync(string? token, CancellationToken cancellationToken = default)
    {
        if (!await IsFeatureEnabledAsync(cancellationToken))
        {
            return null;
        }

        var row = await FindTokenAsync(token, cancellationToken);
        if (row is null)
        {
            return null;
        }

        var now = DateTime.UtcNow;
        var state = TokenState(row, now);
        if (state is not ("open" or "used" or "expired"))
        {
            return null;
        }

        var request = row.Request;
        if (request.Status == SkillConfirmationStatus.Revoked)
        {
            return null;
        }

        var skills = await db.SkillConfirmationRequestSkills.AsNoTracking()
            .Include(x => x.PassportSkill)
            .Where(x => x.RequestId == request.Id)
            .OrderBy(x => x.PassportSkill.Label)
            .Select(x => new SkillConfirmationPublicSkill(x.PassportSkillId, x.PassportSkill.Label))
            .ToListAsync(cancellationToken);
        var user = request.User
                   ?? await db.Users.AsNoTracking().FirstAsync(u => u.Id == request.UserId, cancellationToken);
        var candidateName = NameParts.FirstName(user.FirstName) ?? NameParts.FirstName(user.FullName) ?? "deze persoon";
        return new SkillConfirmationPublicView(
            state,
            NameParts.FirstName(request.ReferentName) ?? request.ReferentName.Trim(),
            candidateName,
            request.SuggestedRole,
            skills,
            request.ClosesAtUtc,
            request.Status == SkillConfirmationStatus.Confirmed);
    }

    public async Task<string> SubmitAsync(
        string? token,
        string? roleText,
        bool truthConsent,
        bool processingConsent,
        IReadOnlyList<SkillConfirmationSubmitAnswer>? answers,
        CancellationToken cancellationToken = default)
    {
        if (!await IsFeatureEnabledAsync(cancellationToken))
        {
            return "disabled";
        }

        var row = await FindTokenAsync(token, cancellationToken);
        if (row is null)
        {
            return "invalid";
        }

        var now = DateTime.UtcNow;
        if (TokenState(row, now) != "open")
        {
            return TokenState(row, now);
        }

        var request = row.Request;
        if (request.Status != SkillConfirmationStatus.Pending || request.ClosesAtUtc <= now)
        {
            return "expired";
        }

        var role = SkillConfirmationRules.NormalizeRole(roleText);
        if (role is null || !truthConsent || !processingConsent)
        {
            return "consent";
        }

        if (answers is null or { Count: 0 })
        {
            return "answers";
        }

        var allowed = await db.SkillConfirmationRequestSkills.AsNoTracking()
            .Where(x => x.RequestId == request.Id)
            .Select(x => x.PassportSkillId)
            .ToHashSetAsync(cancellationToken);
        var mapped = new List<SkillConfirmationAnswer>();
        foreach (var item in answers)
        {
            if (!allowed.Contains(item.SkillId))
            {
                continue;
            }

            var choice = item.Choice?.Trim().ToLowerInvariant();
            if (choice is not (SkillConfirmationChoice.Yes or SkillConfirmationChoice.Unknown or SkillConfirmationChoice.No))
            {
                return "answers";
            }

            mapped.Add(new SkillConfirmationAnswer
            {
                Id = Guid.NewGuid(),
                RequestId = request.Id,
                PassportSkillId = item.SkillId,
                Choice = choice,
                Comment = SkillConfirmationRules.NormalizeComment(item.Comment),
                RoleText = role,
                ConfirmerTruthConsentAtUtc = now,
                ConfirmerProcessingConsentAtUtc = now,
                ValidUntilUtc = choice == SkillConfirmationChoice.Yes
                    ? SkillConfirmationRules.ValidUntilUtc(now)
                    : null,
                HiddenFromEmployers = false
            });
        }

        if (mapped.Count == 0)
        {
            return "answers";
        }

        db.SkillConfirmationAnswers.RemoveRange(
            await db.SkillConfirmationAnswers.Where(a => a.RequestId == request.Id).ToListAsync(cancellationToken));
        db.SkillConfirmationAnswers.AddRange(mapped);
        request.Status = mapped.Any(a => a.Choice == SkillConfirmationChoice.Yes)
            ? SkillConfirmationStatus.Confirmed
            : SkillConfirmationStatus.Declined;
        request.CompletedAtUtc = now;
        request.UpdatedAtUtc = now;
        row.UsedAtUtc = now;
        await db.SaveChangesAsync(cancellationToken);
        await NotifyCandidateAsync(request, cancellationToken);
        return "ok";
    }

    public async Task<IReadOnlyList<SkillConfirmationPartnerSkill>> PartnerPassportSkillsAsync(
        Guid userId,
        string language,
        CancellationToken cancellationToken = default)
    {
        var rows = await ListSkillsAsync(userId, language, cancellationToken);
        return rows
            .Where(r => r.Origin switch
            {
                var o when o == SkillConfirmationRules.OriginConfirmed => !r.HiddenFromEmployers,
                var o when o == SkillConfirmationRules.OriginTest => true,
                var o when o == SkillConfirmationRules.OriginSelf => true,
                _ => false
            })
            .Select(r => new SkillConfirmationPartnerSkill(
                r.Label,
                r.Origin,
                r.TestName,
                r.ConfirmerRole,
                r.ConfirmerName,
                r.ConfirmedAtUtc,
                r.ValidUntilUtc))
            .ToList();
    }

    public async Task<int> PurgeRetentionAsync(DateTime utcNow, CancellationToken cancellationToken = default)
    {
        var cutoff = utcNow.AddDays(-PrivacyConstants.SkillConfirmationClosedRetentionDays);
        var ids = await db.SkillConfirmationRequests
            .Where(r => SkillConfirmationRules.IsTerminalStatus(r.Status) && r.UpdatedAtUtc < cutoff)
            .OrderBy(r => r.UpdatedAtUtc)
            .Select(r => r.Id)
            .Take(500)
            .ToListAsync(cancellationToken);
        if (ids.Count == 0)
        {
            return 0;
        }

        db.SkillConfirmationTokens.RemoveRange(
            await db.SkillConfirmationTokens.Where(t => ids.Contains(t.RequestId)).ToListAsync(cancellationToken));
        db.SkillConfirmationAnswers.RemoveRange(
            await db.SkillConfirmationAnswers.Where(a => ids.Contains(a.RequestId)).ToListAsync(cancellationToken));
        db.SkillConfirmationRequestSkills.RemoveRange(
            await db.SkillConfirmationRequestSkills.Where(x => ids.Contains(x.RequestId)).ToListAsync(cancellationToken));
        db.SkillConfirmationRequests.RemoveRange(
            await db.SkillConfirmationRequests.Where(r => ids.Contains(r.Id)).ToListAsync(cancellationToken));
        await db.SaveChangesAsync(cancellationToken);
        return ids.Count;
    }

    public async Task<IReadOnlyList<SkillConfirmationPartnerFact>> PartnerFactsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var answers = await db.SkillConfirmationAnswers.AsNoTracking()
            .Include(a => a.PassportSkill)
            .Include(a => a.Request)
            .Where(a => a.Request.UserId == userId)
            .ToListAsync(cancellationToken);
        return answers
            .Where(a => SkillConfirmationRules.IsPartnerVisibleYes(a, now))
            .Select(a => new SkillConfirmationPartnerFact(
                a.PassportSkill.Label,
                a.RoleText,
                a.Request.ReferentName,
                a.Request.CompletedAtUtc!.Value,
                a.ValidUntilUtc!.Value))
            .ToList();
    }

    public async Task<int> ProcessDueJobsAsync(CancellationToken cancellationToken = default)
    {
        if (!await IsFeatureEnabledAsync(cancellationToken))
        {
            return 0;
        }

        var now = DateTime.UtcNow;
        var pending = await db.SkillConfirmationRequests
            .Include(r => r.User)
            .Where(r => r.Status == SkillConfirmationStatus.Pending && r.ClosesAtUtc > now)
            .Take(100)
            .ToListAsync(cancellationToken);
        var actions = 0;
        foreach (var request in pending)
        {
            var reminder = SkillConfirmationRules.NextReminderIndex(request, now);
            if (reminder is int index)
            {
                if (await SendReminderAsync(request, index, cancellationToken))
                {
                    actions++;
                }
            }

            if (SkillConfirmationRules.ShouldSendCandidateTwoWeekNotice(request, now))
            {
                if (await SendTwoWeekNoticeAsync(request, cancellationToken))
                {
                    actions++;
                }
            }
        }

        var expired = await db.SkillConfirmationRequests
            .Where(r => r.Status == SkillConfirmationStatus.Pending && r.ClosesAtUtc <= now)
            .Take(100)
            .ToListAsync(cancellationToken);
        foreach (var request in expired)
        {
            request.Status = SkillConfirmationStatus.Expired;
            request.UpdatedAtUtc = now;
            actions++;
        }

        if (actions > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        return actions;
    }

    private async Task<bool> SendReminderAsync(SkillConfirmationRequest request, int index, CancellationToken cancellationToken)
    {
        var token = await db.SkillConfirmationTokens
            .Where(t => t.RequestId == request.Id && t.UsedAtUtc == null && t.ExpiresAtUtc > DateTime.UtcNow)
            .OrderByDescending(t => t.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
        if (token is null)
        {
            return false;
        }

        request = await db.SkillConfirmationRequests.FirstAsync(r => r.Id == request.Id, cancellationToken);
        var snap = await platform.GetAsync(cancellationToken);
        var baseUrl = string.IsNullOrWhiteSpace(snap.PublicWebBaseUrl) ? "https://lobsy.nl" : snap.PublicWebBaseUrl;
        var labels = await db.SkillConfirmationRequestSkills.AsNoTracking()
            .Include(x => x.PassportSkill)
            .Where(x => x.RequestId == request.Id)
            .OrderBy(x => x.PassportSkill.Label)
            .Select(x => x.PassportSkill.Label)
            .ToListAsync(cancellationToken);
        var candidateName = NameParts.FirstName(request.User.FirstName)
                            ?? NameParts.FirstName(request.User.FullName)
                            ?? "iemand";
        var dayKey = DateTime.UtcNow.ToString("yyyyMMdd");
        var plaintext = await ReissuePlaintextForReminderAsync(token, cancellationToken);
        if (plaintext is null)
        {
            return false;
        }

        var mail = TransactionalEmails.SkillConfirmationReminder(
            baseUrl,
            request.ReferentName,
            candidateName,
            labels,
            EmailLinks.For(baseUrl).SkillConfirmation(plaintext),
            request.ClosesAtUtc);
        var result = await mailer.SendAsync(
            mail,
            request.ReferentEmail,
            new EmailSendOptions(IdempotencyKey: $"skill-conf-reminder:{request.Id:N}:{index}:{dayKey}"),
            cancellationToken);
        if (!result.Sent)
        {
            return false;
        }

        var now = DateTime.UtcNow;
        switch (index)
        {
            case 1: request.Reminder1SentAtUtc = now; break;
            case 2: request.Reminder2SentAtUtc = now; break;
            case 3: request.Reminder3SentAtUtc = now; break;
            case 4: request.Reminder4SentAtUtc = now; break;
        }

        request.UpdatedAtUtc = now;
        return true;
    }

    private async Task<bool> SendTwoWeekNoticeAsync(SkillConfirmationRequest request, CancellationToken cancellationToken)
    {
        var title = "Nog geen bevestiging";
        var body = $"{request.ReferentName} heeft nog niet geantwoord. Het verzoek sluit over 2 maanden. Je kunt ook iemand anders vragen.";
        await notifications.CreateAsync(
            new NotificationCreateRequest(
                request.UserId,
                title,
                body,
                "SkillConfPending",
                $"/candidate/paspoort/vaardigheid/status/{request.Id:D}",
                title,
                $"/candidate/paspoort/vaardigheid/status/{request.Id:D}",
                nameof(SkillConfirmationRequest),
                request.Id),
            cancellationToken);
        request.TwoWeekNoticeSentAtUtc = DateTime.UtcNow;
        request.UpdatedAtUtc = DateTime.UtcNow;
        return true;
    }

    private async Task<string?> ReissuePlaintextForReminderAsync(
        SkillConfirmationToken token,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        if (token.UsedAtUtc is not null || token.ExpiresAtUtc <= now)
        {
            return null;
        }

        token.UsedAtUtc = now;
        var plaintext = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        db.SkillConfirmationTokens.Add(new SkillConfirmationToken
        {
            Id = Guid.NewGuid(),
            RequestId = token.RequestId,
            TokenHash = VerificationCodes.Hash(plaintext),
            ExpiresAtUtc = token.ExpiresAtUtc,
            CreatedAtUtc = now
        });
        await db.SaveChangesAsync(cancellationToken);
        return plaintext;
    }

    private async Task NotifyCandidateAsync(SkillConfirmationRequest request, CancellationToken cancellationToken)
    {
        var title = "Vaardigheid bevestigd";
        var body = $"{request.ReferentName} heeft gereageerd op je verzoek.";
        await notifications.CreateAsync(
            new NotificationCreateRequest(
                request.UserId,
                title,
                body,
                "SkillConfDone",
                "/candidate/paspoort/vaardigheden",
                title,
                "/candidate/paspoort/vaardigheden",
                nameof(SkillConfirmationRequest),
                request.Id),
            cancellationToken);
    }

    private async Task EnsureTestSkillsSyncedAsync(Guid userId, string language, CancellationToken cancellationToken)
    {
        var scores = await competencies.GetCompletedScoresAsync(userId, cancellationToken);
        var testName = "Competenties";
        var labels = PassportDnaWords.CompetencyItems(scores, language, SkillConfirmationRules.MaxSkillsPerRequest)
            .Select(x => x.Label)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToList();
        if (labels.Count == 0)
        {
            return;
        }
        var existing = await db.PassportSkills
            .Where(s => s.UserId == userId && s.TestName != null)
            .Select(s => s.Label)
            .ToListAsync(cancellationToken);
        var now = DateTime.UtcNow;
        foreach (var label in labels.Where(l => !existing.Contains(l, StringComparer.OrdinalIgnoreCase)))
        {
            db.PassportSkills.Add(new PassportSkill
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Label = label,
                TestName = testName,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            });
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static IReadOnlyList<SkillConfirmationReminderEvent> BuildReminderTimeline(SkillConfirmationRequest r)
    {
        var list = new List<SkillConfirmationReminderEvent>();
        if (r.Reminder1SentAtUtc is DateTime d1)
        {
            list.Add(new SkillConfirmationReminderEvent(1, d1));
        }

        if (r.Reminder2SentAtUtc is DateTime d2)
        {
            list.Add(new SkillConfirmationReminderEvent(2, d2));
        }

        if (r.Reminder3SentAtUtc is DateTime d3)
        {
            list.Add(new SkillConfirmationReminderEvent(3, d3));
        }

        if (r.Reminder4SentAtUtc is DateTime d4)
        {
            list.Add(new SkillConfirmationReminderEvent(4, d4));
        }

        return list;
    }

    private async Task<SkillConfirmationToken?> FindTokenAsync(string? token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length != 64)
        {
            return null;
        }

        var hash = VerificationCodes.Hash(token);
        return await db.SkillConfirmationTokens
            .Include(t => t.Request)
            .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);
    }

    private static string TokenState(SkillConfirmationToken row, DateTime now)
    {
        if (row.UsedAtUtc is not null)
        {
            return "used";
        }

        if (row.ExpiresAtUtc < now)
        {
            return "expired";
        }

        return row.Request.Status == SkillConfirmationStatus.Revoked ? "revoked" : "open";
    }
}

public sealed record SkillConfirmationSkillRow(
    Guid Id,
    string Label,
    string? TestName,
    string Origin,
    bool HiddenFromEmployers,
    string? ConfirmerRole,
    string? ConfirmerName,
    DateTime? ConfirmedAtUtc,
    DateTime? ValidUntilUtc,
    string? CandidateOnlyChoice,
    Guid? ConfirmedRequestId,
    Guid? PendingRequestId,
    bool CanRenew);

public sealed record SkillConfirmationRequestRow(
    Guid Id,
    string DisplayStatus,
    string ReferentName,
    string SuggestedRole,
    DateTime CreatedAtUtc,
    DateTime ClosesAtUtc,
    IReadOnlyList<string> SkillLabels,
    IReadOnlyList<SkillConfirmationReminderEvent> Reminders,
    DateTime? Reminder1SentAtUtc,
    DateTime? Reminder2SentAtUtc,
    DateTime? Reminder3SentAtUtc,
    DateTime? Reminder4SentAtUtc,
    DateTime? TwoWeekNoticeSentAtUtc);

public sealed record SkillConfirmationReminderEvent(int Index, DateTime SentAtUtc);

public sealed record SkillConfirmationPublicView(
    string State,
    string ReferentName,
    string CandidateName,
    string SuggestedRole,
    IReadOnlyList<SkillConfirmationPublicSkill> Skills,
    DateTime ClosesAtUtc,
    bool AlreadyAnswered);

public sealed record SkillConfirmationPublicSkill(Guid SkillId, string Label);

public sealed record SkillConfirmationSubmitAnswer(Guid SkillId, string? Choice, string? Comment);

public sealed record SkillConfirmationRequestDetail(
    Guid Id,
    string DisplayStatus,
    string ReferentName,
    string SuggestedRole,
    DateTime CreatedAtUtc,
    DateTime ClosesAtUtc,
    IReadOnlyList<string> SkillLabels,
    IReadOnlyList<SkillConfirmationRules.SkillConfirmationTimelineStep> Timeline,
    bool TwoWeekNoticeSent);

public sealed record SkillConfirmationPartnerSkill(
    string Label,
    string Origin,
    string? TestName,
    string? ConfirmerRole,
    string? ConfirmerName,
    DateTime? ConfirmedAtUtc,
    DateTime? ValidUntilUtc);

public sealed record SkillConfirmationPartnerFact(
    string Label,
    string Role,
    string ConfirmerName,
    DateTime ConfirmedAtUtc,
    DateTime ValidUntilUtc);
