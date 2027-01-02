namespace Jobsy.Core.Entities.Scholen;

/// <summary>Optional anonymous tip; not linked to <see cref="AnonymousPupilFeedback"/>.</summary>
public class AnonymousPupilFeedbackTip
{
    public Guid Id { get; set; }

    public string TestVersion { get; set; } = string.Empty;

    public Guid SchoolId { get; set; }

    public int IsoYear { get; set; }

    public int IsoWeek { get; set; }

    public string Text { get; set; } = string.Empty;
}
