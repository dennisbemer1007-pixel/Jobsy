using Jobsy.Core.Entities;

namespace Jobsy.Core.Rules;

public static class SkillConfirmationRules
{
    public const int MaxSkillsPerRequest = 5;
    public const int RequestCloseDays = 60;
    public const int ConfirmationValidDays = 365;
    public const string ConsentVersion = "2026-12-04";

    public const int Reminder1Day = 3;
    public const int Reminder2Day = 10;
    public const int Reminder3Day = 17;
    public const int Reminder4Day = 24;
    public const int CandidateNoticeDay = 14;

    public const int LabelMax = 80;
    public const int NameMax = 80;
    public const int RoleMax = 80;
    public const int EmailMax = 254;
    public const int CommentMax = 400;
    public const int SuggestedRoleMax = 80;

    public static string? NormalizeLabel(string? value) => Clean(value, LabelMax, 2);
    public static string? NormalizeName(string? value) => Clean(value, NameMax, 2);
    public static string? NormalizeRole(string? value) => Clean(value, RoleMax, 2);
    public static string? NormalizeSuggestedRole(string? value) => Clean(value, SuggestedRoleMax, 2);
    public static string? NormalizeComment(string? value) => Clean(value, CommentMax, 0);

    public static bool IsValidEmail(string? email)
        => !string.IsNullOrWhiteSpace(email)
           && email.Length <= EmailMax
           && email.Contains('@', StringComparison.Ordinal)
           && !email.Contains(' ', StringComparison.Ordinal);

    public static DateTime ClosesAtUtc(DateTime createdAtUtc)
        => createdAtUtc.AddDays(RequestCloseDays);

    public static DateTime ValidUntilUtc(DateTime completedAtUtc)
        => completedAtUtc.AddDays(ConfirmationValidDays);

    public static string DisplayStatus(SkillConfirmationRequest row, DateTime utcNow)
    {
        if (row.Status == SkillConfirmationStatus.Revoked)
        {
            return "revoked";
        }

        if (row.Status == SkillConfirmationStatus.Expired
            || (row.Status == SkillConfirmationStatus.Pending && row.ClosesAtUtc <= utcNow))
        {
            return "expired";
        }

        if (row.Status == SkillConfirmationStatus.Confirmed)
        {
            return "confirmed";
        }

        if (row.Status == SkillConfirmationStatus.Declined)
        {
            return "declined";
        }

        return "pending";
    }

    public static bool IsPartnerVisibleYes(SkillConfirmationAnswer answer, DateTime utcNow)
        => string.Equals(answer.Choice, SkillConfirmationChoice.Yes, StringComparison.Ordinal)
           && !answer.HiddenFromEmployers
           && answer.ValidUntilUtc is DateTime until
           && until > utcNow;

    public static bool IsCandidateVisibleAnswer(SkillConfirmationAnswer answer)
        => !string.IsNullOrWhiteSpace(answer.Choice);

    public static string OriginSelf => "self";
    public static string OriginTest => "test";
    public static string OriginConfirmed => "confirmed";

    public static int? NextReminderIndex(SkillConfirmationRequest request, DateTime utcNow)
    {
        if (request.Status != SkillConfirmationStatus.Pending || request.ClosesAtUtc <= utcNow)
        {
            return null;
        }

        var day = (int)Math.Floor((utcNow - request.CreatedAtUtc).TotalDays);
        if (day < Reminder1Day)
        {
            return null;
        }

        if (request.Reminder1SentAtUtc is null && day >= Reminder1Day)
        {
            return 1;
        }

        if (request.Reminder2SentAtUtc is null && day >= Reminder2Day)
        {
            return 2;
        }

        if (request.Reminder3SentAtUtc is null && day >= Reminder3Day)
        {
            return 3;
        }

        if (request.Reminder4SentAtUtc is null && day >= Reminder4Day)
        {
            return 4;
        }

        return null;
    }

    public static bool IsTerminalStatus(string status)
        => status is SkillConfirmationStatus.Confirmed
            or SkillConfirmationStatus.Declined
            or SkillConfirmationStatus.Revoked
            or SkillConfirmationStatus.Expired;

    public static IReadOnlyList<SkillConfirmationTimelineStep> BuildWaitTimeline(
        SkillConfirmationRequest request,
        DateTime utcNow)
    {
        var steps = new List<SkillConfirmationTimelineStep>
        {
            new("sent", request.CreatedAtUtc, request.CreatedAtUtc, "done")
        };

        var reminders = new (int Index, int Day, DateTime? Sent)[]
        {
            (1, Reminder1Day, request.Reminder1SentAtUtc),
            (2, Reminder2Day, request.Reminder2SentAtUtc),
            (3, Reminder3Day, request.Reminder3SentAtUtc),
            (4, Reminder4Day, request.Reminder4SentAtUtc)
        };

        var assignedNext = false;
        foreach (var (index, day, sent) in reminders)
        {
            var scheduled = request.CreatedAtUtc.AddDays(day);
            string phase;
            if (sent is not null)
            {
                phase = "done";
            }
            else if (!assignedNext && request.Status == SkillConfirmationStatus.Pending && request.ClosesAtUtc > utcNow)
            {
                phase = "next";
                assignedNext = true;
            }
            else
            {
                phase = "upcoming";
            }

            steps.Add(new SkillConfirmationTimelineStep($"reminder{index}", scheduled, sent, phase));
        }

        var closePhase = request.ClosesAtUtc <= utcNow ? "done" : "end";
        steps.Add(new SkillConfirmationTimelineStep("close", request.ClosesAtUtc, null, closePhase));
        return steps;
    }

    public static bool ShouldSendCandidateTwoWeekNotice(SkillConfirmationRequest request, DateTime utcNow)
    {
        if (request.Status != SkillConfirmationStatus.Pending || request.ClosesAtUtc <= utcNow)
        {
            return false;
        }

        if (request.TwoWeekNoticeSentAtUtc is not null)
        {
            return false;
        }

        var day = (int)Math.Floor((utcNow - request.CreatedAtUtc).TotalDays);
        return day >= CandidateNoticeDay;
    }

    public sealed record SkillConfirmationTimelineStep(
        string Key,
        DateTime ScheduledAtUtc,
        DateTime? CompletedAtUtc,
        string Phase);

    private static string? Clean(string? value, int max, int min)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > max)
        {
            trimmed = trimmed[..max];
        }

        return trimmed.Length >= min ? trimmed : null;
    }
}
