using System.Security.Claims;
using System.Text.Json;
using Jobsy.Core.Contracts;
using Jobsy.Core.Email;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Privacy;
using Jobsy.Core.Rules;
using Jobsy.Core.Security;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Services;

public sealed class PrivacyDataService : IPrivacyDataService
{
    private const int UnsubscribeCodeTtlMinutes = 10;
    private const int UnsubscribeReasonOtherMaxLength = 1000;

    private readonly JobsyDbContext _db;
    private readonly IUserLookupService _users;
    private readonly ITransactionalMailer _mailer;
    private readonly IPlatformFeatureService _features;

    public PrivacyDataService(
        JobsyDbContext db,
        IUserLookupService users,
        ITransactionalMailer mailer,
        IPlatformFeatureService features)
    {
        _db = db;
        _users = users;
        _mailer = mailer;
        _features = features;
    }

    public async Task<object> ExportAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByPrincipalAsync(principal, cancellationToken)
            ?? throw new UnauthorizedAccessException("Gebruiker niet gevonden.");

        var applications = await _db.Applications.AsNoTracking()
            .Where(a => a.CandidateUserId == user.Id || a.CandidateEmail == user.Email)
            .Select(a => new
            {
                a.Id,
                a.VacancyId,
                a.PreferredTransport,
                a.EstimatedTravelMinutes,
                a.DistanceKm,
                a.Status,
                a.CreatedAt,
                a.RespondedAt,
                a.ConsentAcceptedAt,
                a.ConsentVersion,
                a.CandidateName,
                a.CandidateEmail,
                a.WorkPermitConfirmed,
                a.CandidateAgeYears,
                a.SnapshotDateOfBirth,
                a.SnapshotPhoneNumber,
                a.SnapshotWhatsAppAllowed,
                a.SnapshotAvailabilityJson,
                a.SnapshotDrivingLicenses,
                a.SnapshotEducations,
                a.SnapshotAboutMe,
                a.SnapshotWhoAmIJson,
                a.SnapshotCertificatesJson,
                a.SnapshotDiplomaEvaluationsJson,
                a.SnapshotShowAddressOnCv,
                a.CandidateCity,
                a.CandidateAddress,
                a.Motivation,
                a.MatchPercent,
                a.MatchBreakdownJson,
                a.StudentNumber,
                a.SchoolEmail,
                a.StudyProgram,
                a.StudyYear,
                a.ExclusivityValidationStatus,
                a.CandidateEmployerCount,
                a.CandidateReferenceCount,
                a.HasUploadedCv,
                EmailVerified = a.EmailVerifiedAt != null
            })
            .ToListAsync(cancellationToken);

        var likes = await _db.VacancyLikes.AsNoTracking()
            .Where(l => l.UserId == user.Id)
            .Select(l => new { l.VacancyId, l.CreatedAt })
            .ToListAsync(cancellationToken);

        var shares = await _db.VacancyShares.AsNoTracking()
            .Where(s => s.UserId == user.Id)
            .Select(s => new
            {
                s.Id,
                s.VacancyId,
                Channel = s.Channel.ToString(),
                s.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var clicks = await _db.VacancyClicks.AsNoTracking()
            .Where(c => c.UserId == user.Id)
            .Select(c => new
            {
                c.Id,
                c.VacancyId,
                c.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var impressions = await _db.VacancySearchImpressions.AsNoTracking()
            .Where(i => i.UserId == user.Id)
            .Select(i => new { i.Id, i.VacancyId, i.CreatedAt })
            .ToListAsync(cancellationToken);

        var siteVisits = await _db.SiteVisits.AsNoTracking()
            .Where(v => v.UserId == user.Id)
            .Select(v => new { v.Id, v.Path, v.CreatedAt })
            .ToListAsync(cancellationToken);

        var memberships = await _db.UserCompanies.AsNoTracking()
            .Where(m => m.UserId == user.Id)
            .Select(m => m.CompanyId)
            .ToListAsync(cancellationToken);

        var registrations = await _db.CompanyRegistrations.AsNoTracking()
            .Where(r => r.CreatedUserId == user.Id || r.ContactEmail == user.Email)
            .Select(r => new
            {
                r.Id,
                r.KvkNumber,
                r.EstablishmentName,
                Scope = r.Scope.ToString(),
                r.ContactName,
                r.ContactEmail,
                r.ContactPhone,
                Status = r.Status.ToString(),
                r.ConsentAcceptedAt,
                r.ConsentVersion,
                r.SalesManagerTrackingCode,
                r.PartnerTrackingCode,
                r.CreatedAt,
                r.ActivatedAt
            })
            .ToListAsync(cancellationToken);

        var salesProfile = await _db.SalesManagerProfiles.AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .Select(p => new
            {
                p.CompanyName,
                p.KvkNumber,
                p.VatNumber,
                p.Address,
                p.PostalCode,
                p.City,
                p.Country,
                p.Iban,
                p.TrackingCode,
                p.AgreementSignedAt,
                p.AgreementVersion,
                p.OnboardingCompletedAt,
                p.CreatedAt,
                p.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        var partnerProfile = await _db.PartnerAffiliateProfiles.AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .Select(p => new
            {
                p.CompanyName,
                p.KvkNumber,
                p.VatNumber,
                p.Address,
                p.PostalCode,
                p.City,
                p.Country,
                p.Iban,
                p.TrackingCode,
                p.AgreementSignedAt,
                p.AgreementVersion,
                p.CreatedAtUtc,
                p.UpdatedAtUtc
            })
            .FirstOrDefaultAsync(cancellationToken);

        var commissionEntries = await _db.CommissionLedgerEntries.AsNoTracking()
            .Where(e => e.SalesManagerUserId == user.Id)
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new
            {
                e.Id,
                Kind = e.Kind.ToString(),
                e.AmountExVat,
                e.VatAmount,
                e.VatRate,
                e.Note,
                e.CompanyId,
                e.SourcePaymentId,
                e.SourceTokenCheckoutId,
                e.SelfBillingInvoiceId,
                e.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var invoices = await _db.SelfBillingInvoices.AsNoTracking()
            .Where(i => i.SalesManagerUserId == user.Id)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new
            {
                i.Id,
                i.InvoiceNumber,
                i.SalesManagerCompanyName,
                i.SalesManagerKvkNumber,
                i.SalesManagerVatNumber,
                i.SalesManagerAddress,
                i.SubtotalExVat,
                i.VatAmount,
                i.TotalInclVat,
                Status = i.Status.ToString(),
                i.CreatedAt,
                i.IssuedAt,
                i.PaidAt,
                Lines = i.Lines.Select(l => new
                {
                    l.Id,
                    l.Description,
                    l.AmountExVat,
                    l.SourceLedgerEntryId
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        var payouts = await _db.SalesManagerPayoutCheckouts.AsNoTracking()
            .Where(p => p.SalesManagerUserId == user.Id)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.Id,
                p.PaymentId,
                p.AmountEuro,
                p.AmountExVat,
                p.VatAmount,
                p.MaskedIban,
                Status = p.Status.ToString(),
                p.CreatedAt,
                p.CompletedAt
            })
            .ToListAsync(cancellationToken);

        // Portability: include in-app notifications (ActionUrl without bearer tokens).
        var notifications = await _db.UserNotifications.AsNoTracking()
            .Where(n => n.UserId == user.Id)
            .OrderByDescending(n => n.CreatedAtUtc)
            .Select(n => new
            {
                n.Id,
                n.Title,
                n.Body,
                n.Category,
                n.DeepLink,
                n.ActionLabel,
                n.ActionUrl,
                n.IsRead,
                n.CreatedAtUtc,
                n.ReadAtUtc,
                n.RelatedEntityType,
                n.RelatedEntityId
            })
            .ToListAsync(cancellationToken);

        var personalityProfiles = await _db.CandidatePersonalityProfiles.AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .Select(p => new
            {
                p.Status,
                p.AnswersJson,
                p.ModuleScoresJson,
                p.QuickScanVersion,
                p.CompletedAtUtc,
                p.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        var valuesProfiles = await _db.CandidateValuesProfiles.AsNoTracking()
            .Where(v => v.UserId == user.Id)
            .Select(v => new
            {
                v.Status,
                v.AnswersJson,
                v.AutonomyPercent,
                v.ConnectionPercent,
                v.AchievementPercent,
                v.StabilityPercent,
                v.ImpactPercent,
                v.MatchTagsJson,
                v.ModuleScoresJson,
                v.CompletedAtUtc,
                v.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        var careerPlans = await _db.CandidateCareerPlans.AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .Select(p => new
            {
                p.Id,
                p.DreamTitle,
                p.DreamKey,
                p.PlanJson,
                p.MatchPercent,
                p.MatchSummary,
                p.Status,
                p.ArchivedAtUtc,
                p.CreatedAtUtc,
                p.UpdatedAtUtc,
                StepProgress = p.StepProgress.Select(s => new
                {
                    s.StepKey,
                    s.StepOrder,
                    s.CompletedAtUtc,
                    s.Source,
                    s.UpdatedAtUtc
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        var cultureFits = await _db.CandidateVacancyCultureFits.AsNoTracking()
            .Where(f => f.UserId == user.Id)
            .Select(f => new
            {
                f.VacancyId,
                f.ResultJson,
                f.InputFingerprint,
                f.FromOpenAi,
                f.ComputedAtUtc
            })
            .ToListAsync(cancellationToken);

        var matchSnapshots = await _db.CandidateMatchSnapshots.AsNoTracking()
            .Where(s => s.UserId == user.Id)
            .Select(s => new
            {
                s.MatchesJson,
                s.InputFingerprint,
                s.ComputedAtUtc,
                s.Status
            })
            .ToListAsync(cancellationToken);

        // Device and push records are portable metadata only. Tokens, hashes and endpoints
        // are credentials or bearer-like identifiers and must never leave the service.
        var deviceSessions = await _db.UserDeviceSessions.AsNoTracking()
            .Where(s => s.UserId == user.Id)
            .Select(s => new
            {
                s.Id,
                s.FamilyId,
                s.CreatedAtUtc,
                s.LastUsedAtUtc,
                s.ExpiresAtUtc,
                s.RevokedAtUtc,
                s.RevokedReason,
                s.UserAgent,
                s.DeviceName
            })
            .ToListAsync(cancellationToken);

        var pushSubscriptions = await _db.WebPushSubscriptions.AsNoTracking()
            .Where(s => s.UserId == user.Id)
            .Select(s => new
            {
                s.Id,
                s.DeviceSessionId,
                s.UserAgent,
                s.CreatedAtUtc,
                s.UpdatedAtUtc,
                s.LastUsedAtUtc
            })
            .ToListAsync(cancellationToken);

        var externalLogins = await _db.UserExternalLogins.AsNoTracking()
            .Where(l => l.UserId == user.Id)
            .Select(l => new { l.Provider })
            .ToListAsync(cancellationToken);

        var trustedDevices = await _db.MfaTrustedDevices.AsNoTracking()
            .Where(d => d.UserId == user.Id)
            .Select(d => new
            {
                d.Id,
                d.CreatedAtUtc,
                d.ExpiresAtUtc,
                d.LastUsedAtUtc,
                d.UserAgentSummary,
                d.RevokedAtUtc
            })
            .ToListAsync(cancellationToken);

        string[] optedOutNames = [];
        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            var emailHash = EmailAddressHasher.Hash(user.Email);
            var optedCategories = await _db.EmailOptOuts.AsNoTracking()
                .Where(o => o.EmailHash == emailHash)
                .Select(o => o.Category)
                .ToListAsync(cancellationToken);
            optedOutNames = optedCategories
                .Select(c =>
                {
                    var hit = EmailPreferenceService.Catalog
                        .FirstOrDefault(x => string.Equals(x.Key, c, StringComparison.OrdinalIgnoreCase));
                    return string.IsNullOrWhiteSpace(hit.Key) ? c : hit.LabelNl;
                })
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .ToArray();
        }

        _db.PlatformLogs.Add(new PlatformLog
        {
            Id = Guid.NewGuid(),
            Level = PlatformLogLevel.Info,
            Category = "privacy.export",
            Message = $"Gegevensexport opgehaald voor gebruiker {user.Id}",
            DetailsJson = JsonSerializer.Serialize(new { UserId = user.Id }),
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);

        var passportPartnerLinks = await _db.PassportPartnerCandidateLinks.AsNoTracking()
            .Where(l => l.CandidateUserId == user.Id)
            .Select(l => new
            {
                PartnerName = l.PassportPartner!.DisplayName,
                Type = l.PassportPartner.Company == null
                    ? null
                    : l.PassportPartner.Company.Type == CompanyType.Intermediary ? "Uitzendbureau" : "Werkgever",
                l.StartedAtUtc,
                l.ConsentGivenAtUtc,
                l.ContactConsentAtUtc,
                l.ReconfirmDueAtUtc,
                l.SuspendedAtUtc,
                l.RevokedAtUtc,
                l.RevokedReason
            })
            .ToListAsync(cancellationToken);
        var passportPartnerLinkExport = passportPartnerLinks.Select(l => new
        {
            l.PartnerName,
            l.Type,
            l.StartedAtUtc,
            l.ConsentGivenAtUtc,
            l.ContactConsentAtUtc,
            l.ReconfirmDueAtUtc,
            l.SuspendedAtUtc,
            l.RevokedAtUtc,
            l.RevokedReason,
            Status = l.RevokedAtUtc is not null
                ? "revoked"
                : l.SuspendedAtUtc is not null
                    ? "suspended"
                    : l.ConsentGivenAtUtc is not null
                        ? "active"
                        : "pending"
        }).ToList();

        var accessRows = await _db.PassportAccessLogs.AsNoTracking()
            .Where(l => l.CandidateUserId == user.Id)
            .OrderBy(l => l.OccurredAtUtc)
            .Select(l => new { l.PassportPartnerId, l.Kind, l.OccurredAtUtc })
            .ToListAsync(cancellationToken);
        var accessPartnerIds = accessRows
            .Where(l => l.PassportPartnerId != null)
            .Select(l => l.PassportPartnerId!.Value)
            .Distinct()
            .ToList();
        var accessPartnerNames = await _db.PassportPartners.AsNoTracking()
            .Where(p => accessPartnerIds.Contains(p.Id))
            .Select(p => new { p.Id, p.DisplayName })
            .ToListAsync(cancellationToken);
        var passportAccessLog = accessRows.Select(l => new
        {
            PartnerName = accessPartnerNames.FirstOrDefault(p => p.Id == l.PassportPartnerId)?.DisplayName,
            Kind = l.Kind.ToString(),
            l.OccurredAtUtc
        }).ToList();

        var reminderPreferenceExport = await _db.CandidateReminderPreferences.AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .Select(p => new { p.EmailOptedInAtUtc, p.WhatsAppOptedInAtUtc, p.WhatsAppPhone })
            .FirstOrDefaultAsync(cancellationToken);
        var reminderSends = await _db.ComebackReminderLogs.AsNoTracking()
            .Where(l => l.UserId == user.Id)
            .OrderBy(l => l.SentAtUtc)
            .Select(l => new { l.Kind, l.SentAtUtc, l.Channels })
            .ToListAsync(cancellationToken);

        var applicationIds = applications.Select(a => a.Id).ToList();
        var statusHistoryRows = applicationIds.Count == 0
            ? []
            : await _db.ApplicationStatusHistories.AsNoTracking()
                .Where(h => applicationIds.Contains(h.ApplicationId))
                .OrderBy(h => h.OccurredAtUtc)
                .ToListAsync(cancellationToken);
        var statusHistory = statusHistoryRows.Select(h => new
        {
            h.ApplicationId,
            Kind = h.Kind.ToString(),
            FromStatus = h.FromStatus?.ToString(),
            ToStatus = h.ToStatus?.ToString(),
            h.OccurredAtUtc,
            ActorKind = h.ActorKind.ToString()
        }).ToList();

        var uploadedCvRow = await _db.CandidateUploadedCvs.AsNoTracking()
            .Where(c => c.UserId == user.Id)
            .Select(c => new
            {
                c.FileName,
                c.ContentType,
                c.SizeBytes,
                c.UploadedAtUtc,
                c.ExtractedAtUtc,
                c.FilledFieldsJson,
                c.Content
            })
            .FirstOrDefaultAsync(cancellationToken);

        var applicationCvRows = applicationIds.Count == 0
            ? []
            : await _db.ApplicationUploadedCvs.AsNoTracking()
                .Where(c => applicationIds.Contains(c.ApplicationId))
                .Select(c => new
                {
                    c.ApplicationId,
                    c.FileName,
                    c.ContentType,
                    c.SizeBytes,
                    c.Content
                })
                .ToListAsync(cancellationToken);

        var onboarding = await _db.CandidateOnboardings.AsNoTracking()
            .Where(o => o.UserId == user.Id)
            .Select(o => new
            {
                o.CurrentStep,
                o.WizardVersion,
                o.FinishReached,
                o.StartedAtUtc,
                o.CompletedAtUtc,
                o.Source,
                o.StepsJson,
                o.UpdatedAtUtc
            })
            .FirstOrDefaultAsync(cancellationToken);

        var accessLog = await _db.PersonalDataAccessLogs.AsNoTracking()
            .Where(l => l.SubjectUserId == user.Id)
            .OrderBy(l => l.OccurredAt)
            .Select(l => new
            {
                l.OccurredAt,
                l.ActorRole,
                l.Resource,
                l.Action,
                l.Reason
            })
            .ToListAsync(cancellationToken);

        var ambassadeur = await _db.AmbassadeurProfiles.AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .Select(p => new
            {
                p.CompanyName,
                p.KvkNumber,
                p.VatNumber,
                p.Address,
                p.PostalCode,
                p.City,
                p.Country,
                p.Iban,
                p.TrackingCode,
                p.AgreementSignedAt,
                p.AgreementVersion,
                p.CreatedAt,
                p.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        return new
        {
            Toelichting = "Dit bestand is voor jou. Het bevat de gegevens die Lobsy van je bewaart: je account, je tests, je sollicitaties en je bestanden. Bewaar het op een veilige plek. Wachtwoorden en beveiligingscodes staan er niet in.",
            ExportedAtUtc = DateTime.UtcNow,
            ConsentVersion = PrivacyConstants.CurrentConsentVersion,
            ComebackReminders = new
            {
                reminderPreferenceExport?.EmailOptedInAtUtc,
                reminderPreferenceExport?.WhatsAppOptedInAtUtc,
                reminderPreferenceExport?.WhatsAppPhone,
                Sends = reminderSends
            },
            User = new
            {
                user.Id,
                user.Email,
                user.FullName,
                user.FirstName,
                user.LastName,
                user.PhoneNumber,
                user.EmailVerifiedAtUtc,
                user.PhoneVerifiedAtUtc,
                user.WhatsAppContactAllowed,
                Role = user.Role.ToString(),
                user.CompanyId,
                user.SchoolId,
                user.DateOfBirth,
                user.OpenForWork,
                user.AvailableFromDate,
                user.CandidateHowToCompletedAt,
                user.LastLoginAtUtc,
                user.IsEarlyAdapter,
                HomeLocation = user.HomeLocation is null
                    ? null
                    : new { user.HomeLocation.Latitude, user.HomeLocation.Longitude },
                user.PreferencesJson,
                user.TermsAcceptedAt,
                user.ConsentVersion,
                user.TalentPoolConsentAt,
                user.TalentPoolConsentVersion,
                user.TestAiConsentAt,
                user.TestAiConsentVersion,
                user.ParentalConsentAt,
                user.ParentalConsentEmail,
                user.ReminderEmailsEnabled,
                user.IsActive
            },
            DiplomaEvaluations = await ExportDiplomaEvaluationsAsync(user.Id, cancellationToken),
            UploadedCv = uploadedCvRow is null
                ? null
                : new
                {
                    uploadedCvRow.FileName,
                    uploadedCvRow.ContentType,
                    uploadedCvRow.SizeBytes,
                    uploadedCvRow.UploadedAtUtc,
                    uploadedCvRow.ExtractedAtUtc,
                    uploadedCvRow.FilledFieldsJson,
                    BestandBase64 = uploadedCvRow.Content.Length == 0
                        ? null
                        : Convert.ToBase64String(uploadedCvRow.Content)
                },
            References = await _db.CandidateReferences.AsNoTracking()
                .Where(r => r.UserId == user.Id)
                .OrderBy(r => r.SortOrder)
                .Select(r => new { r.EmployerName, r.ContactName, r.Email, r.Phone, r.CreatedAtUtc })
                .ToListAsync(cancellationToken),
            ReferenceConfirmations = await _db.ReferenceConfirmations.AsNoTracking()
                .Where(c => c.UserId == user.Id)
                .Select(c => new
                {
                    c.RoleTitle,
                    c.Status,
                    c.CandidateConsentAtUtc,
                    c.ConsentVersion,
                    c.WorkedHere,
                    c.PeriodText,
                    c.DidWell,
                    c.WorkAgain,
                    c.ExtraText,
                    c.ConfirmedAtUtc,
                    c.DeclinedAtUtc,
                    c.ShowOnPartnerPassport,
                    c.ShareWorkedHere,
                    c.SharePeriod,
                    c.ShareDidWell,
                    c.ShareWorkAgain,
                    c.ShareExtra
                })
                .ToListAsync(cancellationToken),
            ReferenceMisuseReports = await _db.ReferenceMisuseReports.AsNoTracking()
                .Where(r => r.UserId == user.Id)
                .Select(r => new { r.Message, r.CreatedAtUtc })
                .ToListAsync(cancellationToken),
            Competencies = await _db.CandidateCompetencies.AsNoTracking()
                .Where(c => c.UserId == user.Id)
                .Select(c => new
                {
                    c.Status,
                    c.AnswersJson,
                    c.SamenwerkenPercent,
                    c.ResultaatgerichtheidPercent,
                    c.StressbestendigheidPercent,
                    c.InnovatiePercent,
                    c.ExtraversiePercent,
                    c.RiasecTagsJson,
                    c.MatchTagsJson,
                    c.ModuleScoresJson,
                    c.CompletedAtUtc,
                    c.UpdatedAtUtc
                })
                .FirstOrDefaultAsync(cancellationToken),
            DiscProfiles = await _db.CandidateCulturePersonalityProfiles.AsNoTracking()
                .Where(c => c.UserId == user.Id)
                .Select(c => new
                {
                    c.Status,
                    c.AnswersJson,
                    c.AutonomyPercent,
                    c.InformalPercent,
                    c.CollaborationPercent,
                    c.FlexibilityPercent,
                    c.InnovationPercent,
                    c.PeopleFirstPercent,
                    c.OpennessPercent,
                    c.ConscientiousnessPercent,
                    c.ExtraversionPercent,
                    c.AgreeablenessPercent,
                    c.EmotionalStabilityPercent,
                    c.MatchTagsJson,
                    c.ModuleScoresJson,
                    c.CompletedAtUtc,
                    c.UpdatedAtUtc
                })
                .FirstOrDefaultAsync(cancellationToken),
            WhoAmI = await _db.CandidateWhoAmIProfiles.AsNoTracking()
                .Where(c => c.UserId == user.Id)
                .Select(c => new
                {
                    c.IncludeOnCv,
                    c.StoryText,
                    c.KeywordsJson,
                    c.FromOpenAi,
                    c.StoryGeneratedAtUtc,
                    c.UpdatedAtUtc
                })
                .FirstOrDefaultAsync(cancellationToken),
            PrivatePreferences = await _db.CandidatePrivatePreferences.AsNoTracking()
                .Where(p => p.UserId == user.Id)
                .Select(p => new
                {
                    p.DislikesJson,
                    p.CustomDislikesJson,
                    p.UpdatedAtUtc
                })
                .FirstOrDefaultAsync(cancellationToken),
            CareerInterests = await _db.CandidateCareerInterests.AsNoTracking()
                .Where(c => c.UserId == user.Id)
                .Select(c => new
                {
                    c.Status,
                    c.AnswersJson,
                    c.RealisticPercent,
                    c.InvestigativePercent,
                    c.ArtisticPercent,
                    c.SocialPercent,
                    c.EnterprisingPercent,
                    c.ConventionalPercent,
                    c.HollandCode,
                    c.RiasecTagsJson,
                    c.MatchTagsJson,
                    c.ModuleScoresJson,
                    c.CompassJson,
                    c.CompletedAtUtc,
                    c.UpdatedAtUtc
                })
                .FirstOrDefaultAsync(cancellationToken),
            RoleFitChecks = await _db.CandidateRoleFitChecks.AsNoTracking()
                .Where(r => r.UserId == user.Id)
                .Select(r => new
                {
                    r.JobTitle,
                    r.MatchPercent,
                    r.ResultJson,
                    r.FromDeepAnalysis,
                    r.FromOpenAi,
                    r.UpdatedAtUtc
                })
                .FirstOrDefaultAsync(cancellationToken),
            TrainingClicks = await _db.TrainingClicks.AsNoTracking()
                .Include(c => c.Offer).ThenInclude(o => o.Provider)
                .Where(c => c.UserId == user.Id)
                .OrderByDescending(c => c.ClickedAtUtc)
                .Select(c => new
                {
                    c.CandidateHash,
                    c.Campaign,
                    c.ClickedAtUtc,
                    OfferTitle = c.Offer.Title,
                    ProviderName = c.Offer.Provider.Name
                })
                .ToListAsync(cancellationToken),
            DeepAnalysis = await _db.CandidateDeepAnalyses.AsNoTracking()
                .Where(d => d.UserId == user.Id)
                .Select(d => new
                {
                    Kind = d.Kind.ToString(),
                    d.Status,
                    d.AnswersJson,
                    d.TagsJson,
                    d.ReportJson,
                    d.ReportVersion,
                    d.UnlockedAtUtc,
                    d.CompletedAtUtc,
                    d.ReportGeneratedAtUtc,
                    d.UpdatedAtUtc
                })
                .ToListAsync(cancellationToken),
            AssessmentAdjustments = await _db.CandidateAssessmentAdjustments.AsNoTracking()
                .Where(a => a.UserId == user.Id)
                .OrderByDescending(a => a.AtUtc)
                .Select(a => new
                {
                    Kind = a.Kind.ToString(),
                    Variant = a.Variant.ToString(),
                    Type = a.Type.ToString(),
                    a.AtUtc,
                    a.AttemptId
                })
                .ToListAsync(cancellationToken),
            AssessmentAttempts = await _db.CandidateAssessmentAttempts.AsNoTracking()
                .Where(a => a.UserId == user.Id)
                .OrderByDescending(a => a.StartedAtUtc)
                .Select(a => new
                {
                    a.Id,
                    Kind = a.Kind.ToString(),
                    Variant = a.Variant.ToString(),
                    a.Status,
                    a.AnswersJson,
                    a.ScoresJson,
                    a.ReportJson,
                    a.ReportVersion,
                    a.PreviousSnapshotJson,
                    a.StartedAtUtc,
                    a.CompletedAtUtc
                })
                .ToListAsync(cancellationToken),
            DeepAnalysisCheckouts = await _db.DeepAnalysisCheckouts.AsNoTracking()
                .Where(c => c.UserId == user.Id)
                .OrderByDescending(c => c.CreatedAtUtc)
                .Select(c => new
                {
                    c.Id,
                    Kind = c.Kind.ToString(),
                    c.AmountEuro,
                    c.TotalAmountCents,
                    Status = c.Status.ToString(),
                    c.CreatedAtUtc,
                    c.PaidAtUtc
                })
                .ToListAsync(cancellationToken),
            ConsumerPurchaseInvoices = await _db.ConsumerPurchaseInvoices.AsNoTracking()
                .Where(i => i.UserId == user.Id)
                .OrderByDescending(i => i.IssuedAt)
                .Select(i => new
                {
                    i.Id,
                    i.InvoiceNumber,
                    i.TotalAmountCents,
                    i.IssuedAt,
                    Kind = i.Kind.ToString()
                })
                .ToListAsync(cancellationToken),
            TalentContactRequests = await _db.TalentContactRequests.AsNoTracking()
                .Where(r => r.CandidateUserId == user.Id || r.EmployerUserId == user.Id)
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => new
                {
                    r.Id,
                    r.CompanyId,
                    r.CandidateUserId,
                    r.EmployerUserId,
                    Status = r.Status.ToString(),
                    r.Message,
                    r.CreatedAtUtc,
                    r.RespondByUtc,
                    r.RespondedAtUtc,
                    r.ContactSharedAtUtc
                })
                .ToListAsync(cancellationToken),
            CompanyMemberships = memberships,
            Applications = applications,
            SollicitatieVerloop = statusHistory,
            SollicitatieCvBestanden = applicationCvRows.Select(c => new
            {
                c.ApplicationId,
                c.FileName,
                c.ContentType,
                c.SizeBytes,
                BestandBase64 = c.Content.Length == 0 ? null : Convert.ToBase64String(c.Content)
            }),
            StartHulp = onboarding,
            InzageLog = accessLog,
            AmbassadeurProfiel = ambassadeur,
            Likes = likes,
            VacancyShares = shares,
            VacancyClicks = clicks,
            VacancySearchImpressions = impressions,
            SiteVisits = siteVisits,
            Feedback = await _db.PlatformFeedbacks.AsNoTracking()
                .Where(f => f.UserId == user.Id)
                .OrderByDescending(f => f.CreatedAtUtc)
                .Select(f => new
                {
                    f.Id,
                    f.CreatedAtUtc,
                    Type = f.Type.ToString(),
                    Status = f.Status.ToString(),
                    f.Description,
                    f.PageUrl,
                    f.UserRole,
                    HasScreenshot = f.ScreenshotBytes != null
                })
                .ToListAsync(cancellationToken),
            Notifications = notifications.Select(n => new
            {
                n.Id,
                n.Title,
                n.Body,
                n.Category,
                n.DeepLink,
                n.ActionLabel,
                ActionUrl = UserNotificationService.SanitizeActionUrl(n.ActionUrl),
                n.IsRead,
                n.CreatedAtUtc,
                n.ReadAtUtc,
                n.RelatedEntityType,
                n.RelatedEntityId
            }),
            CompanyRegistrations = registrations,
            SalesManagerProfile = salesProfile,
            PartnerAffiliateProfile = partnerProfile,
            CommissionLedger = commissionEntries,
            SelfBillingInvoices = invoices,
            SalesManagerPayouts = payouts,
            Waardenprofielen = valuesProfiles,
            Persoonlijkheidsprofielen = personalityProfiles,
            Loopbaanplannen = careerPlans,
            Cultuurfits = cultureFits,
            Matchmomentopnamen = matchSnapshots,
            Apparaatsessies = deviceSessions,
            Pushabonnementen = pushSubscriptions,
            ExterneAanmeldingen = externalLogins,
            VertrouwdeApparaten = trustedDevices,
            AfgemeldeMails = optedOutNames.Length == 0
                ? null
                : string.Join(", ", optedOutNames),
            WieBenIkMomentopnamen = new
            {
                Profiel = await _db.CandidateWhoAmIProfiles.AsNoTracking()
                    .Where(p => p.UserId == user.Id)
                    .Select(p => new
                    {
                        p.IncludeOnCv,
                        p.StoryText,
                        p.KeywordsJson,
                        p.FromOpenAi,
                        p.StoryGeneratedAtUtc,
                        p.UpdatedAtUtc
                    })
                    .FirstOrDefaultAsync(cancellationToken),
                Sollicitaties = applications
                    .Where(a => !string.IsNullOrWhiteSpace(a.SnapshotWhoAmIJson))
                    .Select(a => new { a.Id, a.VacancyId, a.SnapshotWhoAmIJson })
            },
            PassportPartnerLinks = passportPartnerLinkExport,
            PassportAccessLog = passportAccessLog
        };
    }

    public async Task<RequestUnsubscribeResponse> RequestUnsubscribeAsync(
        ClaimsPrincipal principal,
        string reasonCode,
        string? reasonOther,
        CancellationToken cancellationToken = default)
    {
        var user = await ResolveActiveUserAsync(principal, cancellationToken);

        var code = reasonCode?.Trim() ?? string.Empty;
        if (!AccountUnsubscribeReasons.IsKnown(code))
        {
            throw new ArgumentException("Kies een geldige reden voor uitschrijving.");
        }

        var other = string.IsNullOrWhiteSpace(reasonOther) ? null : reasonOther.Trim();
        if (AccountUnsubscribeReasons.RequiresOtherText(code))
        {
            if (string.IsNullOrWhiteSpace(other))
            {
                throw new ArgumentException("Vul een toelichting in bij ‘Anders’.");
            }
        }
        else
        {
            other = null;
        }

        if (other is { Length: > UnsubscribeReasonOtherMaxLength })
        {
            throw new ArgumentException($"Toelichting mag maximaal {UnsubscribeReasonOtherMaxLength} tekens zijn.");
        }

        var verificationCode = VerificationCodes.CreateNumericCode();
        var expiresAt = DateTime.UtcNow.AddMinutes(UnsubscribeCodeTtlMinutes);

        user.UnsubscribeReasonCode = code;
        user.UnsubscribeReasonOther = other;
        user.UnsubscribeVerificationCode = VerificationCodes.Hash(verificationCode);
        user.UnsubscribeVerificationExpiresAt = expiresAt;
        user.UnsubscribeVerificationFailedAttempts = 0;

        _db.PlatformLogs.Add(new PlatformLog
        {
            Id = Guid.NewGuid(),
            Level = PlatformLogLevel.Info,
            Category = "Unsubscribe",
            Message = FormatUnsubscribeLogMessage("Uitschrijving aangevraagd", code, other, user.Id),
            DetailsJson = JsonSerializer.Serialize(new
            {
                UserId = user.Id,
                Email = EmailServiceStub.RedactEmail(user.Email),
                ReasonCode = code,
                ReasonLabel = AccountUnsubscribeReasons.GetLabel(code),
                // Free-text ReasonOther is not logged (AVG minimization).
                HasReasonOther = !string.IsNullOrWhiteSpace(other),
                Step = "request"
            }),
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(cancellationToken);

        var features = await _features.GetAsync(cancellationToken);
        var unsub = TransactionalEmails.AccountUnsubscribeVerification(
            features.PublicWebBaseUrl,
            user.FullName,
            verificationCode,
            UnsubscribeCodeTtlMinutes);
        await _mailer.SendAsync(unsub, user.Email, cancellationToken: cancellationToken);

        return new RequestUnsubscribeResponse(
            "Er is een verificatiecode naar je e-mail gestuurd.",
            expiresAt);
    }

    public async Task ConfirmUnsubscribeAsync(
        ClaimsPrincipal principal,
        string verificationCode,
        CancellationToken cancellationToken = default)
    {
        var user = await ResolveActiveUserAsync(principal, cancellationToken);

        var code = verificationCode?.Trim() ?? string.Empty;
        if (code.Length != 6 || !code.All(char.IsDigit))
        {
            throw new ArgumentException("Vul de 6-cijferige verificatiecode in.");
        }

        if (string.IsNullOrWhiteSpace(user.UnsubscribeVerificationCode)
            || user.UnsubscribeVerificationExpiresAt is null
            || string.IsNullOrWhiteSpace(user.UnsubscribeReasonCode))
        {
            throw new InvalidOperationException("Vraag eerst een nieuwe verificatiecode aan.");
        }

        if (user.UnsubscribeVerificationExpiresAt < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Verificatiecode verlopen. Vraag een nieuwe code aan.");
        }

        if (user.UnsubscribeVerificationFailedAttempts >= VerificationCodes.MaxFailedAttempts)
        {
            user.UnsubscribeVerificationCode = null;
            user.UnsubscribeVerificationExpiresAt = null;
            await _db.SaveChangesAsync(cancellationToken);
            throw new InvalidOperationException("Te veel onjuiste pogingen. Vraag een nieuwe verificatiecode aan.");
        }

        if (!VerificationCodes.MatchesHash(user.UnsubscribeVerificationCode, code))
        {
            var attempts = user.UnsubscribeVerificationFailedAttempts;
            var lockedOut = VerificationCodes.RegisterFailedAttempt(ref attempts);
            user.UnsubscribeVerificationFailedAttempts = attempts;
            if (lockedOut)
            {
                user.UnsubscribeVerificationCode = null;
                user.UnsubscribeVerificationExpiresAt = null;
            }

            await _db.SaveChangesAsync(cancellationToken);
            throw new ArgumentException(lockedOut
                ? "Te veel onjuiste pogingen. Vraag een nieuwe verificatiecode aan."
                : "Onjuiste verificatiecode.");
        }

        var reasonCode = user.UnsubscribeReasonCode;
        var reasonOther = user.UnsubscribeReasonOther;
        await AnonymizeUserAsync(user, reasonCode, reasonOther, cancellationToken);
    }

    public async Task DeleteOrAnonymizeAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
    {
        var user = await ResolveActiveUserAsync(principal, cancellationToken);
        await AnonymizeUserAsync(user, reasonCode: null, reasonOther: null, cancellationToken);
    }

    private async Task AnonymizeUserAsync(
        User user,
        string? reasonCode,
        string? reasonOther,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var deviceSessions = await _db.UserDeviceSessions
            .Where(s => s.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (deviceSessions.Count > 0)
        {
            _db.UserDeviceSessions.RemoveRange(deviceSessions);
        }

        var trustedDevices = await _db.MfaTrustedDevices
            .Where(d => d.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (trustedDevices.Count > 0)
        {
            _db.MfaTrustedDevices.RemoveRange(trustedDevices);
        }

        var loginHandoffs = await _db.DeviceLoginHandoffs
            .Where(h => h.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (loginHandoffs.Count > 0)
        {
            _db.DeviceLoginHandoffs.RemoveRange(loginHandoffs);
        }

        var pushRows = await _db.WebPushSubscriptions
            .Where(s => s.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (pushRows.Count > 0)
        {
            _db.WebPushSubscriptions.RemoveRange(pushRows);
        }

        user.SessionVersion++;

        // Ensure memberships are loaded for removal.
        if (!_db.Entry(user).Collection(u => u.CompanyMemberships).IsLoaded)
        {
            await _db.Entry(user).Collection(u => u.CompanyMemberships).LoadAsync(cancellationToken);
        }

        var originalEmail = user.Email;
        var anonymizedEmail = $"deleted-{user.Id:N}@anonymized.jobsy.local";
        var applications = await _db.Applications
            .Where(a => a.CandidateUserId == user.Id || a.CandidateEmail == originalEmail)
            .ToListAsync(cancellationToken);

        foreach (var app in applications)
        {
            app.CandidateName = "Verwijderde gebruiker";
            app.CandidateEmail = anonymizedEmail;
            app.CandidateCity = null;
            app.CandidateAddress = null;
            app.PreferencesSummary = null;
            app.CandidateUserId = null;
            app.DistanceKm = null;
            app.SnapshotAvailabilityJson = null;
            app.SnapshotDrivingLicenses = null;
            app.SnapshotEducations = null;
            app.SnapshotAboutMe = null;
            app.SnapshotWhoAmIJson = null;
            app.SnapshotPhoneNumber = null;
            app.SnapshotWhatsAppAllowed = false;
            app.SnapshotHomeLatitude = null;
            app.SnapshotHomeLongitude = null;
            app.SnapshotCertificatesJson = null;
            app.SnapshotDiplomaEvaluationsJson = null;
            app.SnapshotShowAddressOnCv = false;
            app.SnapshotDateOfBirth = null;
            app.Motivation = null;
            app.StudentNumber = null;
            app.SchoolEmail = null;
            app.StudyProgram = null;
            app.StudyYear = null;
            app.ExclusivityValidationStatus = null;
            app.CandidateEmployerCount = 0;
            app.CandidateReferenceCount = 0;
            app.HasUploadedCv = false;
            app.CandidateAgeYears = null;
            app.WorkPermitConfirmed = false;
            app.MatchPercent = null;
            app.MatchBreakdownJson = null;
            app.EmailVerificationCode = null;
            app.EmailVerificationExpiresAt = null;
            app.EmailVerificationFailedAttempts = 0;
        }

        var likes = await _db.VacancyLikes
            .Where(l => l.UserId == user.Id)
            .ToListAsync(cancellationToken);
        _db.VacancyLikes.RemoveRange(likes);

        var shares = await _db.VacancyShares
            .Where(s => s.UserId == user.Id)
            .ToListAsync(cancellationToken);
        _db.VacancyShares.RemoveRange(shares);

        var clicks = await _db.VacancyClicks
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        _db.VacancyClicks.RemoveRange(clicks);

        var impressions = await _db.VacancySearchImpressions
            .Where(i => i.UserId == user.Id)
            .ToListAsync(cancellationToken);
        _db.VacancySearchImpressions.RemoveRange(impressions);

        var siteVisits = await _db.SiteVisits
            .Where(v => v.UserId == user.Id)
            .ToListAsync(cancellationToken);
        _db.SiteVisits.RemoveRange(siteVisits);

        var credentials = await _db.LocalAuthCredentials
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        _db.LocalAuthCredentials.RemoveRange(credentials);

        _db.UserCompanies.RemoveRange(user.CompanyMemberships);

        var registrations = await _db.CompanyRegistrations
            .Where(r => r.CreatedUserId == user.Id || r.ContactEmail == originalEmail)
            .ToListAsync(cancellationToken);
        foreach (var registration in registrations)
        {
            registration.ContactName = "Verwijderde gebruiker";
            registration.ContactEmail = anonymizedEmail;
            registration.ContactPhone = null;
            registration.ActivationToken = string.Empty;
            registration.PasswordHash = null;
            registration.SalesManagerTrackingCode = null;
            registration.PartnerTrackingCode = null;
        }

        // AVG: anonymize salesmanager business PII; keep financial rows for fiscal retention
        // but strip personal identifiers from profile and invoice snapshots.
        var salesProfile = await _db.SalesManagerProfiles
            .FirstOrDefaultAsync(p => p.UserId == user.Id, cancellationToken);
        if (salesProfile is not null)
        {
            salesProfile.CompanyName = "Verwijderde salesmanager";
            salesProfile.KvkNumber = null;
            salesProfile.VatNumber = null;
            salesProfile.Address = null;
            salesProfile.PostalCode = null;
            salesProfile.City = null;
            salesProfile.Country = null;
            salesProfile.Iban = null;
            salesProfile.TrackingCode = null;
            salesProfile.AgreementSignedAt = null;
            salesProfile.AgreementVersion = null;
            salesProfile.OnboardingCompletedAt = null;
            salesProfile.UpdatedAt = DateTime.UtcNow;
        }

        var selfBillingConsents = await _db.SalesSelfBillingConsents
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (selfBillingConsents.Count > 0)
        {
            _db.SalesSelfBillingConsents.RemoveRange(selfBillingConsents);
        }

        var ibanPendings = await _db.SalesIbanChangePendings
            .Where(p => p.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (ibanPendings.Count > 0)
        {
            _db.SalesIbanChangePendings.RemoveRange(ibanPendings);
        }

        var partnerProfile = await _db.PartnerAffiliateProfiles
            .FirstOrDefaultAsync(p => p.UserId == user.Id, cancellationToken);
        if (partnerProfile is not null)
        {
            partnerProfile.CompanyName = "Verwijderde partner";
            partnerProfile.KvkNumber = null;
            partnerProfile.VatNumber = null;
            partnerProfile.Address = null;
            partnerProfile.PostalCode = null;
            partnerProfile.City = null;
            partnerProfile.Country = null;
            partnerProfile.Iban = null;
            partnerProfile.AgreementSignedAt = null;
            partnerProfile.AgreementVersion = null;
            partnerProfile.TrackingCode = $"DEL-{partnerProfile.Id:N}"[..32];
            partnerProfile.UpdatedAtUtc = DateTime.UtcNow;
        }

        var payouts = await _db.SalesManagerPayoutCheckouts
            .Where(p => p.SalesManagerUserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var payout in payouts)
        {
            payout.MaskedIban = "ANON";
        }

        var invoices = await _db.SelfBillingInvoices
            .Where(i => i.SalesManagerUserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var invoice in invoices)
        {
            invoice.SalesManagerCompanyName = "Verwijderde salesmanager";
            invoice.SalesManagerKvkNumber = "ANON";
            invoice.SalesManagerVatNumber = "ANON";
            invoice.SalesManagerAddress = "Geanonimiseerd";
        }

        var ledgerNotes = await _db.CommissionLedgerEntries
            .Where(e => e.SalesManagerUserId == user.Id && e.Note != null)
            .ToListAsync(cancellationToken);
        foreach (var entry in ledgerNotes)
        {
            entry.Note = entry.Kind switch
            {
                CommissionEntryKind.FounderBonus => "Founder-bonus (geanonimiseerd)",
                CommissionEntryKind.TokenCommission => "Tokencommissie (geanonimiseerd)",
                CommissionEntryKind.IndirectTokenCommission => "Indirecte commissie (geanonimiseerd)",
                CommissionEntryKind.Payout => "Self-billing uitbetaling",
                _ => "Aanpassing (geanonimiseerd)"
            };
        }

        // Detach referred companies from deleted salesmanager identity.
        var referred = await _db.Companies
            .Where(c => c.ReferredBySalesManagerUserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var company in referred)
        {
            company.ReferredBySalesManagerUserId = null;
        }

        var partnerReferred = await _db.Companies
            .Where(c => c.ReferredByPartnerUserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var company in partnerReferred)
        {
            company.ReferredByPartnerUserId = null;
            company.PartnerReferralStatus = PartnerReferralStatus.None;
            company.PartnerReferredAtUtc = null;
            company.PartnerReferralRewardedAtUtc = null;
        }

        var ambassadeurReferredCompanies = await _db.Companies
            .Where(c => c.ReferredByAmbassadeurUserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var company in ambassadeurReferredCompanies)
        {
            company.ReferredByAmbassadeurUserId = null;
            company.CommissionAmbassadeurRateSnapshot = null;
        }

        // Detach SM→SM hierarchy links and scrub pending/closed applications.
        var referredProfiles = await _db.SalesManagerProfiles
            .Where(p => p.ReferredBySalesManagerUserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var child in referredProfiles)
        {
            child.ReferredBySalesManagerUserId = null;
            child.CanRecruitSalesManagers = false;
            child.UpdatedAt = DateTime.UtcNow;
        }

        if (salesProfile is not null)
        {
            salesProfile.ReferredBySalesManagerUserId = null;
            salesProfile.CanRecruitSalesManagers = false;
        }

        var ambassadeurProfile = await _db.AmbassadeurProfiles
            .FirstOrDefaultAsync(p => p.UserId == user.Id, cancellationToken);
        if (ambassadeurProfile is not null)
        {
            ambassadeurProfile.CompanyName = "Verwijderde ambassadeur";
            ambassadeurProfile.KvkNumber = null;
            ambassadeurProfile.VatNumber = null;
            ambassadeurProfile.Address = null;
            ambassadeurProfile.PostalCode = null;
            ambassadeurProfile.City = null;
            ambassadeurProfile.Country = null;
            ambassadeurProfile.Iban = null;
            ambassadeurProfile.TrackingCode = null;
            ambassadeurProfile.AgreementSignedAt = null;
            ambassadeurProfile.AgreementVersion = null;
            ambassadeurProfile.OnboardingCompletedAt = null;
            ambassadeurProfile.CommissionPercentageOverride = null;
            ambassadeurProfile.UpdatedAt = now;
        }

        var smApplications = await _db.SalesManagerApplications
            .Where(a => a.ReferrerSalesManagerUserId == user.Id
                        || a.ProvisionedUserId == user.Id
                        || a.ReviewedByAdminUserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var smApp in smApplications)
        {
            smApp.CandidateFullName = "Verwijderde kandidaat";
            smApp.CandidateEmail = $"deleted-{smApp.Id:N}@anonymized.local";
            smApp.Motivation = "Geanonimiseerd";
            smApp.RejectionReason = null;
            if (smApp.ReviewedByAdminUserId == user.Id)
            {
                smApp.ReviewedByAdminUserId = null;
            }
        }

        // Drop external IdP bindings so OID/sub cannot re-attach to an anonymized account.
        var externalLogins = await _db.UserExternalLogins
            .Where(l => l.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (externalLogins.Count > 0)
        {
            _db.UserExternalLogins.RemoveRange(externalLogins);
        }

        // AVG: purge in-app notifications and single-use action tokens for this user.
        var notifications = await _db.UserNotifications
            .Where(n => n.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (notifications.Count > 0)
        {
            _db.UserNotifications.RemoveRange(notifications);
        }

        var actionTokens = await _db.CandidateActionTokens
            .Where(t => t.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (actionTokens.Count > 0)
        {
            _db.CandidateActionTokens.RemoveRange(actionTokens);
        }

        var oneTimeLinks = await _db.OneTimeLinks
            .Where(l => l.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (oneTimeLinks.Count > 0)
        {
            _db.OneTimeLinks.RemoveRange(oneTimeLinks);
        }

        var phoneChallenges = await _db.PhoneVerificationChallenges
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (phoneChallenges.Count > 0)
        {
            _db.PhoneVerificationChallenges.RemoveRange(phoneChallenges);
        }

        var partnerLinks = await _db.PassportPartnerCandidateLinks
            .Where(l => l.CandidateUserId == user.Id)
            .ToListAsync(cancellationToken);
        if (partnerLinks.Count > 0)
        {
            _db.PassportPartnerCandidateLinks.RemoveRange(partnerLinks);
        }

        var partnerLogs = await _db.PassportAccessLogs
            .Where(l => l.CandidateUserId == user.Id)
            .ToListAsync(cancellationToken);
        if (partnerLogs.Count > 0)
        {
            _db.PassportAccessLogs.RemoveRange(partnerLogs);
        }

        var viewedLogs = await _db.PassportAccessLogs
            .Where(l => l.ViewerUserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var row in viewedLogs)
        {
            row.ViewerUserId = null;
        }

        var termsAccepted = await _db.PassportPartners
            .Where(p => p.TermsAcceptedByUserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var partner in termsAccepted)
        {
            partner.TermsAcceptedByUserId = null;
        }

        var feedbackRows = await _db.PlatformFeedbacks
            .Where(f => f.UserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var item in feedbackRows)
        {
            item.UserId = null;
            item.UserDisplayName = "Verwijderde gebruiker";
            item.UserRole = null;
            item.Description = PrivacyConstants.ForgottenFeedbackDescription;
            item.GeneratedPrompt = null;
            item.PageUrl = FeedbackPromptFormatter.NormalizePageUrl(item.PageUrl);
            item.ScreenshotBytes = null;
            item.ScreenshotContentType = null;
            item.BrowserInfo = null;
            item.DeviceInfo = null;
        }

        user.Email = anonymizedEmail;
        user.FullName = "Verwijderde gebruiker";
        user.FirstName = null;
        user.LastName = null;
        user.PhoneNumber = null;
        user.PhoneVerifiedAtUtc = null;
        user.PhoneVerifiedE164 = null;
        user.EmailVerifiedAtUtc = null;
        user.WhatsAppContactAllowed = false;
        var reminderPreference = await _db.CandidateReminderPreferences
            .FirstOrDefaultAsync(p => p.UserId == user.Id, cancellationToken);
        if (reminderPreference is not null)
        {
            _db.CandidateReminderPreferences.Remove(reminderPreference);
        }

        var activityAgreement = await _db.ActivityAgreements
            .FirstOrDefaultAsync(p => p.CandidateUserId == user.Id, cancellationToken);
        if (activityAgreement is not null)
        {
            _db.ActivityAgreements.Remove(activityAgreement);
        }

        _db.JobSearchActivityAttachments.RemoveRange(
            await _db.JobSearchActivityAttachments.Where(a => a.CandidateUserId == user.Id).ToListAsync(cancellationToken));
        _db.JobSearchActivities.RemoveRange(
            await _db.JobSearchActivities.Where(a => a.CandidateUserId == user.Id).ToListAsync(cancellationToken));

        var afterMatchReminder = await _db.AfterMatchReminderPreferences
            .FirstOrDefaultAsync(p => p.UserId == user.Id, cancellationToken);
        if (afterMatchReminder is not null)
        {
            _db.AfterMatchReminderPreferences.Remove(afterMatchReminder);
        }

        _db.InterviewReminders.RemoveRange(
            await _db.InterviewReminders.Where(r => r.UserId == user.Id).ToListAsync(cancellationToken));

        _db.NotificationPreferences.RemoveRange(
            await _db.NotificationPreferences.Where(p => p.UserId == user.Id).ToListAsync(cancellationToken));

        var reminderLogs = await _db.ComebackReminderLogs
            .Where(l => l.UserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var reminderLog in reminderLogs)
        {
            reminderLog.UserId = null;
        }
        user.DateOfBirth = null;
        user.HomeLocation = null;
        user.PreferencesJson = null;
        user.OpenForWork = false;
        user.CompanyId = null;
        user.IsActive = false;
        user.TermsAcceptedAt = null;
        user.ConsentVersion = null;
        user.TalentPoolConsentAt = null;
        user.TalentPoolConsentVersion = null;
        user.TestAiConsentAt = null;
        user.TestAiConsentVersion = null;
        user.ResearchConsentAt = null;
        user.ResearchConsentVersion = null;
        user.ResearchAgeBand = null;
        user.ResearchGender = null;
        user.ResearchEducationLevel = null;
        user.ResearchNativeLanguage = null;
        user.ResearchTestLanguage = null;
        user.ParentalConsentAt = null;
        user.ParentalConsentEmail = null;
        user.ParentalConsentTokenHash = null;
        user.ParentalConsentTokenExpiresAt = null;
        user.CandidateHowToCompletedAt = null;
        user.LastLoginAtUtc = null;
        user.UnsubscribeVerificationCode = null;
        user.UnsubscribeVerificationExpiresAt = null;
        user.UnsubscribeVerificationFailedAttempts = 0;
        user.UnsubscribeReasonCode = null;
        user.UnsubscribeReasonOther = null;
        user.ReferredByAmbassadeurUserId = null;
        user.ReferredByAmbassadeurTrackingCode = null;

        var uploadedCvs = await _db.CandidateUploadedCvs
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (uploadedCvs.Count > 0)
        {
            _db.CandidateUploadedCvs.RemoveRange(uploadedCvs);
        }

        var diplomaEvaluations = await _db.CandidateDiplomaEvaluations
            .Where(e => e.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (diplomaEvaluations.Count > 0)
        {
            _db.CandidateDiplomaEvaluations.RemoveRange(diplomaEvaluations);
        }

        var externalVacancies = await _db.CandidateExternalVacancies
            .Where(v => v.CandidateUserId == user.Id)
            .ToListAsync(cancellationToken);
        if (externalVacancies.Count > 0)
        {
            var externalIds = externalVacancies.Select(v => v.Id).ToList();
            var outbounds = await _db.CandidateExternalVacancyOutbounds
                .Where(o => externalIds.Contains(o.ExternalVacancyId))
                .ToListAsync(cancellationToken);
            if (outbounds.Count > 0)
            {
                _db.CandidateExternalVacancyOutbounds.RemoveRange(outbounds);
            }

            _db.CandidateExternalVacancies.RemoveRange(externalVacancies);
        }

        var misuse = await _db.ReferenceMisuseReports
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (misuse.Count > 0)
        {
            _db.ReferenceMisuseReports.RemoveRange(misuse);
        }

        var consentLogs = await _db.ReferenceConfirmationConsentLogs
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (consentLogs.Count > 0)
        {
            _db.ReferenceConfirmationConsentLogs.RemoveRange(consentLogs);
        }

        var confirmations = await _db.ReferenceConfirmations
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (confirmations.Count > 0)
        {
            var confirmationIds = confirmations.Select(c => c.Id).ToList();
            var tokens = await _db.ReferenceConfirmationTokens
                .Where(t => confirmationIds.Contains(t.ReferenceConfirmationId))
                .ToListAsync(cancellationToken);
            if (tokens.Count > 0)
            {
                _db.ReferenceConfirmationTokens.RemoveRange(tokens);
            }

            _db.ReferenceConfirmations.RemoveRange(confirmations);
        }

        var references = await _db.CandidateReferences
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (references.Count > 0)
        {
            _db.CandidateReferences.RemoveRange(references);
        }

        var workExpRefs = await _db.WorkExperienceReferenceRequests
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (workExpRefs.Count > 0)
        {
            var workExpRefIds = workExpRefs.Select(r => r.Id).ToList();
            var workExpRefTokens = await _db.WorkExperienceReferenceTokens
                .Where(t => workExpRefIds.Contains(t.RequestId))
                .ToListAsync(cancellationToken);
            if (workExpRefTokens.Count > 0)
            {
                _db.WorkExperienceReferenceTokens.RemoveRange(workExpRefTokens);
            }

            _db.WorkExperienceReferenceRequests.RemoveRange(workExpRefs);
        }

        var competencies = await _db.CandidateCompetencies
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (competencies.Count > 0)
        {
            _db.CandidateCompetencies.RemoveRange(competencies);
        }

        var researchAttempts = await _db.AssessmentResearchAttempts
            .Where(a => a.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (researchAttempts.Count > 0)
        {
            _db.AssessmentResearchAttempts.RemoveRange(researchAttempts);
        }

        var discs = await _db.CandidateCulturePersonalityProfiles
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (discs.Count > 0)
        {
            _db.CandidateCulturePersonalityProfiles.RemoveRange(discs);
        }

        var valuesProfiles = await _db.CandidateValuesProfiles
            .Where(v => v.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (valuesProfiles.Count > 0)
        {
            _db.CandidateValuesProfiles.RemoveRange(valuesProfiles);
        }

        var personalityProfiles = await _db.CandidatePersonalityProfiles
            .Where(p => p.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (personalityProfiles.Count > 0)
        {
            _db.CandidatePersonalityProfiles.RemoveRange(personalityProfiles);
        }

        var whoAmI = await _db.CandidateWhoAmIProfiles
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (whoAmI.Count > 0)
        {
            _db.CandidateWhoAmIProfiles.RemoveRange(whoAmI);
        }

        var testReflections = await _db.CandidateTestReflections
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (testReflections.Count > 0)
        {
            _db.CandidateTestReflections.RemoveRange(testReflections);
        }

        var uwvToolkit = await _db.CandidateUwvToolkitStates
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (uwvToolkit.Count > 0)
        {
            _db.CandidateUwvToolkitStates.RemoveRange(uwvToolkit);
        }

        var uwvShares = await _db.CandidateUwvAdviseurShares
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (uwvShares.Count > 0)
        {
            _db.CandidateUwvAdviseurShares.RemoveRange(uwvShares);
        }

        var privatePrefs = await _db.CandidatePrivatePreferences
            .Where(p => p.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (privatePrefs.Count > 0)
        {
            _db.CandidatePrivatePreferences.RemoveRange(privatePrefs);
        }

        var careers = await _db.CandidateCareerInterests
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (careers.Count > 0)
        {
            _db.CandidateCareerInterests.RemoveRange(careers);
        }

        var careerStepProgress = await _db.CandidateCareerStepProgress
            .Where(p => p.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (careerStepProgress.Count > 0)
        {
            _db.CandidateCareerStepProgress.RemoveRange(careerStepProgress);
        }

        var careerGenerations = await _db.CandidateCareerGenerations
            .Where(g => g.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (careerGenerations.Count > 0)
        {
            _db.CandidateCareerGenerations.RemoveRange(careerGenerations);
        }

        var careerPlans = await _db.CandidateCareerPlans
            .Where(p => p.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (careerPlans.Count > 0)
        {
            _db.CandidateCareerPlans.RemoveRange(careerPlans);
        }

        var onboardings = await _db.CandidateOnboardings
            .Where(o => o.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (onboardings.Count > 0)
        {
            _db.CandidateOnboardings.RemoveRange(onboardings);
        }

        var proactiveSettings = await _db.CandidateProactiveMatchingSettings
            .Where(s => s.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (proactiveSettings.Count > 0)
        {
            _db.CandidateProactiveMatchingSettings.RemoveRange(proactiveSettings);
        }

        var kkSettings = await _db.CandidateKandidatenkaartSettings
            .Where(s => s.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (kkSettings.Count > 0)
        {
            _db.CandidateKandidatenkaartSettings.RemoveRange(kkSettings);
        }

        var kkDeliveries = await _db.KandidatenkaartInviteDeliveries
            .Where(d => d.CandidateUserId == user.Id)
            .ToListAsync(cancellationToken);
        if (kkDeliveries.Count > 0)
        {
            _db.KandidatenkaartInviteDeliveries.RemoveRange(kkDeliveries);
        }

        var proactiveSuggestions = await _db.ProactiveMatchSuggestions
            .Where(s => s.CandidateUserId == user.Id)
            .ToListAsync(cancellationToken);
        if (proactiveSuggestions.Count > 0)
        {
            _db.ProactiveMatchSuggestions.RemoveRange(proactiveSuggestions);
        }

        var roleFits = await _db.CandidateRoleFitChecks
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (roleFits.Count > 0)
        {
            _db.CandidateRoleFitChecks.RemoveRange(roleFits);
        }

        var cultureFits = await _db.CandidateVacancyCultureFits
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (cultureFits.Count > 0)
        {
            _db.CandidateVacancyCultureFits.RemoveRange(cultureFits);
        }

        var matchSnapshots = await _db.CandidateMatchSnapshots
            .Where(r => r.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (matchSnapshots.Count > 0)
        {
            _db.CandidateMatchSnapshots.RemoveRange(matchSnapshots);
        }

        var trainingClicks = await _db.TrainingClicks
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var click in trainingClicks)
        {
            click.UserId = null;
        }

        var trainingEnrollments = await _db.TrainingEnrollments
            .Where(e => e.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (trainingEnrollments.Count > 0)
        {
            _db.TrainingEnrollments.RemoveRange(trainingEnrollments);
        }

        var initiativeIds = await _db.WorkInitiatives
            .Where(i => i.CandidateUserId == user.Id)
            .Select(i => i.Id)
            .ToListAsync(cancellationToken);
        if (initiativeIds.Count > 0)
        {
            var acceptances = await _db.WorkInitiativeAcceptances
                .Where(a => initiativeIds.Contains(a.InitiativeId))
                .ToListAsync(cancellationToken);
            if (acceptances.Count > 0)
            {
                _db.WorkInitiativeAcceptances.RemoveRange(acceptances);
            }

            var initiatives = await _db.WorkInitiatives
                .Where(i => i.CandidateUserId == user.Id)
                .ToListAsync(cancellationToken);
            _db.WorkInitiatives.RemoveRange(initiatives);
        }

        var initiativeDrafts = await _db.WorkInitiativeDrafts
            .Where(d => d.CandidateUserId == user.Id)
            .ToListAsync(cancellationToken);
        if (initiativeDrafts.Count > 0)
        {
            _db.WorkInitiativeDrafts.RemoveRange(initiativeDrafts);
        }

        var deepAnalyses = await _db.CandidateDeepAnalyses
            .Where(d => d.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (deepAnalyses.Count > 0)
        {
            _db.CandidateDeepAnalyses.RemoveRange(deepAnalyses);
        }

        var adjustments = await _db.CandidateAssessmentAdjustments
            .Where(a => a.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (adjustments.Count > 0)
        {
            _db.CandidateAssessmentAdjustments.RemoveRange(adjustments);
        }

        var attempts = await _db.CandidateAssessmentAttempts
            .Where(a => a.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (attempts.Count > 0)
        {
            _db.CandidateAssessmentAttempts.RemoveRange(attempts);
        }

        var deepCheckouts = await _db.DeepAnalysisCheckouts
            .Where(c => c.UserId == user.Id)
            .ToListAsync(cancellationToken);
        if (deepCheckouts.Count > 0)
        {
            _db.DeepAnalysisCheckouts.RemoveRange(deepCheckouts);
        }

        var consumerInvoices = await _db.ConsumerPurchaseInvoices
            .Where(i => i.UserId == user.Id)
            .ToListAsync(cancellationToken);
        foreach (var invoice in consumerInvoices)
        {
            // Fiscal retention: keep invoice, anonymise candidate link.
            invoice.UserId = null;
        }

        var talentAsCandidate = await _db.TalentContactRequests
            .Where(r => r.CandidateUserId == user.Id || r.EmployerUserId == user.Id)
            .ToListAsync(cancellationToken);
        if (talentAsCandidate.Count > 0)
        {
            _db.TalentContactRequests.RemoveRange(talentAsCandidate);
        }

        var applicationIds = applications.Select(a => a.Id).ToList();
        var applicationCvs = await _db.ApplicationUploadedCvs
            .Where(c => applicationIds.Contains(c.ApplicationId))
            .ToListAsync(cancellationToken);
        if (applicationCvs.Count > 0)
        {
            _db.ApplicationUploadedCvs.RemoveRange(applicationCvs);
        }

        if (!string.IsNullOrWhiteSpace(reasonCode))
        {
            var reasonLabel = AccountUnsubscribeReasons.GetLabel(reasonCode);
            _db.PlatformLogs.Add(new PlatformLog
            {
                Id = Guid.NewGuid(),
                Level = PlatformLogLevel.Info,
                Category = "Unsubscribe",
                Message = FormatUnsubscribeLogMessage("Uitschrijving bevestigd", reasonCode, reasonOther, user.Id),
                DetailsJson = JsonSerializer.Serialize(new
                {
                    UserId = user.Id,
                    Email = EmailServiceStub.RedactEmail(originalEmail),
                    ReasonCode = reasonCode,
                    ReasonLabel = reasonLabel,
                    // Free-text ReasonOther is not logged (AVG minimization).
                    HasReasonOther = !string.IsNullOrWhiteSpace(reasonOther),
                    Step = "confirmed"
                }),
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            _db.PlatformLogs.Add(new PlatformLog
            {
                Id = Guid.NewGuid(),
                Level = PlatformLogLevel.Info,
                Category = "Privacy",
                Message = $"Account anonymized: {user.Id}",
                CreatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<User> ResolveActiveUserAsync(ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        var email = principal.FindFirst(ClaimTypes.Email)?.Value
                    ?? principal.FindFirst("preferred_username")?.Value
                    ?? principal.Identity?.Name;
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new UnauthorizedAccessException("Gebruiker niet gevonden.");
        }

        return await _db.Users
                   .Include(u => u.CompanyMemberships)
                   .FirstOrDefaultAsync(u => u.Email == email && u.IsActive, cancellationToken)
               ?? throw new UnauthorizedAccessException("Gebruiker niet gevonden.");
    }

    private async Task<List<object>> ExportDiplomaEvaluationsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var rows = await _db.CandidateDiplomaEvaluations.AsNoTracking()
            .Where(e => e.UserId == userId)
            .OrderBy(e => e.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        return rows.Select(e => (object)new
        {
            e.Id,
            e.DiplomaTitle,
            e.IssuingBody,
            e.IssuingBodyOther,
            e.EquivalentLevelText,
            e.EquivalentLevelCode,
            e.EvaluationDate,
            e.ReferenceNumber,
            e.DocumentFileName,
            e.DocumentContentType,
            e.DocumentSizeBytes,
            DocumentBase64 = e.DocumentContent is { Length: > 0 } bytes
                ? Convert.ToBase64String(bytes)
                : null,
            e.CreatedAtUtc,
            e.UpdatedAtUtc
        }).ToList();
    }

    private static string FormatUnsubscribeLogMessage(
        string prefix,
        string reasonCode,
        string? reasonOther,
        Guid userId)
    {
        var label = AccountUnsubscribeReasons.GetLabel(reasonCode);
        // Do not append free-text ReasonOther to the message (AVG minimization).
        var hasOther = !string.IsNullOrWhiteSpace(reasonOther);
        return hasOther
            ? $"{prefix}: {label} (toelichting aanwezig; user {userId})"
            : $"{prefix}: {label} (user {userId})";
    }

}
