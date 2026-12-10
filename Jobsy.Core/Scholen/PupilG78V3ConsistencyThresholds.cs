namespace Jobsy.Core.Scholen;

/// <summary>Named g78-3 control-signal thresholds (see docs/g78-3/PROMPT.md step 5).</summary>
public static class PupilG78V3ConsistencyThresholds
{
    public const int InconsistentPairGap = 3;

    public const int StraightlineMinRun = 12;

    public const double StraightlineMajorityFraction = 0.80;

    public const double TooFastMedianSeconds = 1.5;

    public const double TooFastShortAnswerFraction = 0.30;

    public const double TooFastShortAnswerSeconds = 1.0;

    public const int AttentionExpectedAnswer = 3;

    public const int Pair1IdA = 9081;

    public const int Pair1IdB = 9084;

    public const int Pair2IdA = 9082;

    public const int Pair2IdB = 9085;

    public const int AttentionItemId = 9083;
}
