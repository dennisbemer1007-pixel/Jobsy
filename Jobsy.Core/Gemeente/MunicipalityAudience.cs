namespace Jobsy.Core.Gemeente;

public enum MunicipalityAudience
{
    Pupils = 0,
    JobSeekers = 1,
    Together = 2
}

public enum MunicipalitySchoolParticipationStatus
{
    /// <summary>Consent given and group size allows disclosure.</summary>
    Visible,

    /// <summary>School linked but has not consented to share aggregates.</summary>
    NoConsent,

    /// <summary>Consent given but completed count &lt; k-anonymity threshold.</summary>
    TooSmall
}
