namespace Jobsy.Core.PerspectiveComparison;

/// <summary>Which side of a 5-point A/B contrast scale a value leans toward.</summary>
public enum PerspectiveLikertSide
{
    A = -1,
    Neutral = 0,
    B = 1
}

public static class PerspectiveLikertSideRules
{
    public static PerspectiveLikertSide FromValue(int value) => value switch
    {
        <= 2 => PerspectiveLikertSide.A,
        >= 4 => PerspectiveLikertSide.B,
        _ => PerspectiveLikertSide.Neutral
    };

    public static bool SameSide(int subjectValue, int observerValue)
        => FromValue(subjectValue) == FromValue(observerValue);

    /// <summary>Preferred pole for quotes: A/B; neutral picks neither pole.</summary>
    public static char? DominantPole(int value) => value switch
    {
        <= 2 => 'A',
        >= 4 => 'B',
        _ => null
    };
}
