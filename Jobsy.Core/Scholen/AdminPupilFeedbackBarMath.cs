namespace Jobsy.Core.Scholen;

public static class AdminPupilFeedbackBarMath
{
    public static int TotalAnswers(IReadOnlyDictionary<string, int> counts)
        => counts.Values.Sum();

    public static double WidthPercent(int count, int totalAnswers)
        => totalAnswers <= 0 ? 0 : Math.Round(count * 100.0 / totalAnswers, 2, MidpointRounding.AwayFromZero);
}