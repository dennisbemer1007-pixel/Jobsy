namespace Jobsy.Core.Scholen;

/// <summary>g78-3 item role; control items are excluded from scoring and paraphrases.</summary>
public enum PupilItemRole
{
    Scored = 0,
    ConsistencyPair1 = 1,
    ConsistencyPair2 = 2,
    Attention = 3,
}
