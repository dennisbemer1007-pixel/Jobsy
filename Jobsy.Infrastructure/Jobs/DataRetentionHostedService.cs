using Jobsy.Core.Admin;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Privacy;
using Jobsy.Core.Rules;
using Jobsy.Core.Sales;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Jobs;

/// <summary>
/// Purges aged platform logs, cancelled registrations, old engagement events,
/// and unverified application drafts (AVG retention).
/// </summary>
public sealed class DataRetentionHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DataRetentionHostedService> _logger;

    public DataRetentionHostedService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<DataRetentionHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Delay first run so startup/seeding can finish.
        await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunPurgeAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Data retention purge failed.");
            }

            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }

    private async Task RunPurgeAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var now = DateTime.UtcNow;

        var logCutoff = now.AddDays(-PrivacyConstants.PlatformLogRetentionDays);
        var logsRemoved = await db.PlatformLogs
            .Where(l => l.CreatedAt < logCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var accessLogDays = _configuration.GetValue(
            "Privacy:PersonalDataAccessLogRetentionDays",
            PrivacyConstants.PersonalDataAccessLogRetentionDays);
        if (accessLogDays < 30)
        {
            accessLogDays = PrivacyConstants.PersonalDataAccessLogRetentionDays;
        }

        var accessLogCutoff = now.AddDays(-accessLogDays);
        var accessLogsRemoved = await db.PersonalDataAccessLogs
            .Where(l => l.OccurredAt < accessLogCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var auditDays = _configuration.GetValue(
            "Privacy:AdminAuditRetentionDays",
            PrivacyConstants.AdminAuditRetentionDays);
        if (auditDays < 30)
        {
            auditDays = PrivacyConstants.AdminAuditRetentionDays;
        }

        var auditCutoff = now.AddDays(-auditDays);
        var auditRemoved = await db.AdminAuditEvents
            .Where(e => e.OccurredAtUtc < auditCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var regCutoff = now.AddDays(-PrivacyConstants.CancelledRegistrationRetentionDays);
        var regsRemoved = await db.CompanyRegistrations
            .Where(r => r.Status == CompanyRegistrationStatus.Cancelled && r.CreatedAt < regCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var engagementCutoff = now.AddDays(-PrivacyConstants.EngagementEventRetentionDays);
        var clicksRemoved = await db.VacancyClicks
            .Where(c => c.CreatedAt < engagementCutoff)
            .ExecuteDeleteAsync(cancellationToken);
        var sharesRemoved = await db.VacancyShares
            .Where(s => s.CreatedAt < engagementCutoff)
            .ExecuteDeleteAsync(cancellationToken);
        var impressionsRemoved = await db.VacancySearchImpressions
            .Where(i => i.CreatedAt < engagementCutoff)
            .ExecuteDeleteAsync(cancellationToken);
        var visitsRemoved = await db.SiteVisits
            .Where(v => v.CreatedAt < engagementCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var draftCutoff = now.AddHours(-PrivacyConstants.UnverifiedApplicationRetentionHours);
        var unverifiedAppsRemoved = await db.Applications
            .Where(a => a.EmailVerifiedAt == null && a.CreatedAt < draftCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        // AVG: scrub leftover PII on soft-withdrawn applications (legacy rows + defense in depth).
        var withdrawnWithSnapshots = await db.Applications
            .Where(a => a.Status == ApplicationStatus.Withdrawn
                        && (a.SnapshotAboutMe != null
                            || a.Motivation != null
                            || a.CandidateAddress != null
                            || a.SnapshotPhoneNumber != null
                            || a.SnapshotCertificatesJson != null
                            || a.SnapshotAvailabilityJson != null
                            || a.HasUploadedCv
                            || a.CandidateReferenceCount != 0))
            .Take(500)
            .ToListAsync(cancellationToken);
        if (withdrawnWithSnapshots.Count > 0)
        {
            await ApplicationPrivacyCleanup.RemoveUploadedCvSnapshotsAsync(
                db,
                withdrawnWithSnapshots.Select(a => a.Id),
                cancellationToken);
        }

        foreach (var app in withdrawnWithSnapshots)
        {
            ApplicationRules.ScrubPersonalDataOnWithdraw(app);
        }

        if (withdrawnWithSnapshots.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        var notificationCutoff = now.AddDays(-PrivacyConstants.UserNotificationRetentionDays);
        var notificationsRemoved = await db.UserNotifications
            .Where(n => n.CreatedAtUtc < notificationCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        // Scrub legacy ActionUrls that still contain bearer tokens (forward-compatible cleanup).
        var dirtyActionUrls = await db.UserNotifications
            .Where(n => n.ActionUrl != null && n.ActionUrl.Contains("token="))
            .ToListAsync(cancellationToken);
        foreach (var row in dirtyActionUrls)
        {
            row.ActionUrl = UserNotificationService.SanitizeActionUrl(row.ActionUrl);
        }

        if (dirtyActionUrls.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        var tokenCutoff = now.AddDays(-PrivacyConstants.CandidateActionTokenRetentionDays);
        var tokensRemoved = await db.CandidateActionTokens
            .Where(t => t.ExpiresAtUtc < now
                        || (t.UsedAtUtc != null && t.UsedAtUtc < tokenCutoff))
            .ExecuteDeleteAsync(cancellationToken);

        var skillConfirmationPurged = 0;
        try
        {
            var skills = scope.ServiceProvider.GetRequiredService<SkillConfirmationService>();
            skillConfirmationPurged = await skills.PurgeRetentionAsync(now, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Skill confirmation retention purge failed.");
        }

        var oneTimeLinks = scope.ServiceProvider.GetRequiredService<IOneTimeLinkService>();
        var oneTimeLinksRemoved = await oneTimeLinks.PurgeExpiredAsync(cancellationToken);

        var staleScreenshotCount = await PurgeStaleFeedbackScreenshotsAsync(db, now, cancellationToken);

        var clickCutoff = SalesClock.Today().AddMonths(-PrivacyConstants.SalesLinkClickRetentionMonths);
        var salesClicksRemoved = await db.SalesLinkClickDailies
            .Where(c => c.Date < clickCutoff)
            .ExecuteDeleteAsync(cancellationToken);

        var salesAppsCleared = await SalesManagerApplicationService.ApplyRetentionAsync(
            db, now, cancellationToken);

        var (reportsPurged, reportEmailsCleared) = await ContentReportService.ApplyRetentionAsync(
            db, now, cancellationToken);

        if (logsRemoved + accessLogsRemoved + auditRemoved + regsRemoved + clicksRemoved + sharesRemoved + impressionsRemoved + visitsRemoved
            + unverifiedAppsRemoved + notificationsRemoved + tokensRemoved + skillConfirmationPurged + oneTimeLinksRemoved + dirtyActionUrls.Count
            + withdrawnWithSnapshots.Count + staleScreenshotCount + salesClicksRemoved + salesAppsCleared
            + reportsPurged + reportEmailsCleared > 0)
        {
            _logger.LogInformation(
                "Retention purge: logs={Logs}, personalDataAccessLogs={AccessLogs}, adminAudit={Audit}, registrations={Regs}, clicks={Clicks}, shares={Shares}, impressions={Impressions}, visits={Visits}, unverifiedApps={UnverifiedApps}, notifications={Notifications}, actionTokens={Tokens}, skillConfirmation={SkillConfirmation}, oneTimeLinks={OneTimeLinks}, scrubbedActionUrls={Scrubbed}, scrubbedWithdrawnApps={WithdrawnScrubbed}, feedbackScreenshots={Screenshots}, salesLinkClicks={SalesClicks}, salesApplications={SalesApps}, contentReports={Reports}, contentReportEmails={ReportEmails}",
                logsRemoved, accessLogsRemoved, auditRemoved, regsRemoved, clicksRemoved, sharesRemoved, impressionsRemoved, visitsRemoved,
                unverifiedAppsRemoved, notificationsRemoved, tokensRemoved, skillConfirmationPurged, oneTimeLinksRemoved, dirtyActionUrls.Count,
                withdrawnWithSnapshots.Count, staleScreenshotCount, salesClicksRemoved, salesAppsCleared,
                reportsPurged, reportEmailsCleared);
        }

        try
        {
            var audit = scope.ServiceProvider.GetRequiredService<IAdminAuditLog>();
            await audit.WriteAsync(
                new AdminAuditEntry(
                    Action: AdminAuditKeys.PrivacyRetentionRun,
                    TargetType: AdminAuditKeys.TargetTypes.Retention,
                    TargetId: "data-retention",
                    TargetLabel: "Data retention",
                    DetailsJson: System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, int>
                    {
                        ["platformLogs"] = logsRemoved,
                        ["personalDataAccessLogs"] = accessLogsRemoved,
                        ["adminAuditEvents"] = auditRemoved,
                        ["registrations"] = regsRemoved,
                        ["clicks"] = clicksRemoved,
                        ["shares"] = sharesRemoved,
                        ["impressions"] = impressionsRemoved,
                        ["visits"] = visitsRemoved,
                        ["unverifiedApps"] = unverifiedAppsRemoved,
                        ["notifications"] = notificationsRemoved,
                        ["actionTokens"] = tokensRemoved,
                        ["withdrawnScrubbed"] = withdrawnWithSnapshots.Count,
                        ["feedbackScreenshots"] = staleScreenshotCount,
                        ["contentReports"] = reportsPurged,
                        ["contentReportEmails"] = reportEmailsCleared
                    }),
                    Result: AdminAuditKeys.Results.Success,
                    ActorKind: AdminAuditKeys.ActorKinds.System,
                    ActorRole: "system"),
                cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Failed to write privacy.retention.run audit event.");
        }
    }

    internal static async Task<int> PurgeStaleFeedbackScreenshotsAsync(
        JobsyDbContext db,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var screenshotCutoff = utcNow.AddDays(-PrivacyConstants.FeedbackScreenshotRetentionDays);
        var staleScreenshots = await db.PlatformFeedbacks
            .Where(f => f.ScreenshotBytes != null && f.CreatedAtUtc < screenshotCutoff)
            .ToListAsync(cancellationToken);
        foreach (var item in staleScreenshots)
        {
            item.ScreenshotBytes = null;
            item.ScreenshotContentType = null;
        }

        if (staleScreenshots.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        return staleScreenshots.Count;
    }
}
