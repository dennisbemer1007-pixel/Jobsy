using Jobsy.Core.Enums;

namespace Jobsy.Core.Entities;

/// <summary>
/// One anonymous answer to one test item, for reliability analysis and future Dutch norms.
/// Deliberately without user id, foreign key, name, email, pupil code, language, gender, region, exact time or
/// a reference to the test result. Do not add columns that describe a person.
/// </summary>
public class PsychometricResponse
{
    public Guid Id { get; set; }

    /// <summary>
    /// Groups the answers of one finished scale, not of the whole questionnaire: a full set of answers would be a
    /// fingerprint that can be looked up in the named results. Hash of random bytes that are thrown away, so it
    /// cannot be recalculated from an account and the scales of one person do not share it.
    /// </summary>
    public string SessionHash { get; set; } = "";

    public AssessmentKind Module { get; set; }
    public int TestVersion { get; set; }

    /// <summary>True when the standard length was finished, false for the quick scan.</summary>
    public bool IsStandardLength { get; set; }

    public int ItemId { get; set; }

    /// <summary>Answer as given, before reverse keying or weighting.</summary>
    public int Response { get; set; }

    /// <summary>Broad age group, or "unknown".</summary>
    public string AgeBand { get; set; } = "unknown";

    /// <summary>Monday of the week in which the questionnaire was finished.</summary>
    public DateOnly RecordedWeek { get; set; }
}
