namespace Jobsy.Core.Scholen;

/// <summary>Which scale a pole supports on g78-3 items (contrast vs single-scale bipolar).</summary>
public static class PupilG78ScaleForSide
{
    public static string? ForSide(PupilQuestion q, bool towardB)
    {
        if (q.Role != PupilItemRole.Scored)
        {
            return null;
        }

        if (!string.IsNullOrEmpty(q.CategoryB))
        {
            return towardB ? q.CategoryB : q.Category;
        }

        if (q.HighPole == PupilPole.B)
        {
            return towardB ? q.Category : null;
        }

        return towardB ? null : q.Category;
    }
}
