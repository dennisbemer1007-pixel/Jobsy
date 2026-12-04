using Jobsy.Core.Entities;
using Jobsy.Core.Rules;

namespace Jobsy.Tests;

public sealed class SkillConfirmationRulesTests
{
    [Fact]
    public void Partner_filter_hides_non_yes_and_hidden()
    {
        var now = DateTime.UtcNow;
        var yes = new SkillConfirmationAnswer
        {
            Choice = SkillConfirmationChoice.Yes,
            HiddenFromEmployers = false,
            ValidUntilUtc = now.AddDays(30)
        };
        var hidden = new SkillConfirmationAnswer
        {
            Choice = SkillConfirmationChoice.Yes,
            HiddenFromEmployers = true,
            ValidUntilUtc = now.AddDays(30)
        };
        var no = new SkillConfirmationAnswer
        {
            Choice = SkillConfirmationChoice.No,
            HiddenFromEmployers = false,
            ValidUntilUtc = now.AddDays(30)
        };
        Assert.True(SkillConfirmationRules.IsPartnerVisibleYes(yes, now));
        Assert.False(SkillConfirmationRules.IsPartnerVisibleYes(hidden, now));
        Assert.False(SkillConfirmationRules.IsPartnerVisibleYes(no, now));
    }

    [Fact]
    public void Reminder_schedule_indexes()
    {
        var created = DateTime.UtcNow.AddDays(-4);
        var request = new SkillConfirmationRequest
        {
            Status = SkillConfirmationStatus.Pending,
            CreatedAtUtc = created,
            ClosesAtUtc = created.AddDays(60)
        };
        Assert.Equal(1, SkillConfirmationRules.NextReminderIndex(request, DateTime.UtcNow));
        request.Reminder1SentAtUtc = DateTime.UtcNow;
        request.CreatedAtUtc = DateTime.UtcNow.AddDays(-11);
        Assert.Equal(2, SkillConfirmationRules.NextReminderIndex(request, DateTime.UtcNow));
    }

    [Fact]
    public void Wait_timeline_marks_sent_and_close()
    {
        var created = new DateTime(2026, 11, 19, 12, 0, 0, DateTimeKind.Utc);
        var request = new SkillConfirmationRequest
        {
            Status = SkillConfirmationStatus.Pending,
            CreatedAtUtc = created,
            ClosesAtUtc = created.AddDays(60),
            Reminder1SentAtUtc = created.AddDays(3),
            Reminder2SentAtUtc = created.AddDays(10)
        };
        var timeline = SkillConfirmationRules.BuildWaitTimeline(request, created.AddDays(14));
        Assert.Equal("sent", timeline[0].Key);
        Assert.Equal("done", timeline[0].Phase);
        Assert.Equal("close", timeline[^1].Key);
        Assert.Contains(timeline, s => s.Key == "reminder3" && s.Phase == "next");
    }

    [Fact]
    public void Valid_until_is_one_year_after_complete()
    {
        var completed = new DateTime(2026, 5, 12, 10, 0, 0, DateTimeKind.Utc);
        var until = SkillConfirmationRules.ValidUntilUtc(completed);
        Assert.Equal(completed.AddDays(365), until);
    }
}
