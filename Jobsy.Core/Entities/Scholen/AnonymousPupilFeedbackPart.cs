namespace Jobsy.Core.Entities.Scholen;

public class AnonymousPupilFeedbackPart
{
    public Guid FeedbackId { get; set; }

    public AnonymousPupilFeedback? Feedback { get; set; }

    public string PartKey { get; set; } = string.Empty;

    /// <summary>leuk, oke, niet-leuk.</summary>
    public string? Fun { get; set; }

    public bool Difficult { get; set; }
}
