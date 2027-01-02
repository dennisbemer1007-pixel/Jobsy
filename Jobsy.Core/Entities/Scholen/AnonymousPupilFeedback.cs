namespace Jobsy.Core.Entities.Scholen;

/// <summary>Anonymous groep 7/8 feedback after the test. No pupil identifiers.</summary>
public class AnonymousPupilFeedback
{
    public Guid Id { get; set; }

    public string TestVersion { get; set; } = string.Empty;

    public Guid SchoolId { get; set; }

    public int IsoYear { get; set; }

    public int IsoWeek { get; set; }

    /// <summary>1–5: Helemaal niet leuk … Superleuk.</summary>
    public int? OverallFun { get; set; }

    /// <summary>te-kort, precies-goed, te-lang.</summary>
    public string? Length { get; set; }

    /// <summary>ja, gedeeltelijk, nee, weet-ik-niet.</summary>
    public string? Recognition { get; set; }

    public ICollection<AnonymousPupilFeedbackPart> Parts { get; set; } = new List<AnonymousPupilFeedbackPart>();
}
