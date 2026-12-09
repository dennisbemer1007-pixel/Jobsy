namespace Jobsy.Core.Scholen;

/// <summary>Shared competence reflection lines (passport, why-panel, dream job).</summary>
public enum PupilG78CompetenceVerdictKind
{
    StrongMatch,
    AllebeiEven,
    WeakerSide,
    Unknown,
}

public static class PupilG78CompetenceVerdict
{
    public static string ReflectionPhrase(PupilG78CompetenceVerdictKind kind, string? clause = null) => kind switch
    {
        PupilG78CompetenceVerdictKind.StrongMatch when !string.IsNullOrWhiteSpace(clause)
            => $"je gaf aan dat {clause}",
        PupilG78CompetenceVerdictKind.AllebeiEven
            => "hierover koos je 'Allebei even'.",
        PupilG78CompetenceVerdictKind.WeakerSide
            => "dit kwam minder naar voren in je antwoorden.",
        _ => "hierover weet ik nog niet genoeg.",
    };

    public static PupilG78CompetenceVerdictKind ClassifyEvidence(
        IReadOnlyList<(int Id, int Adjusted)> answered,
        IReadOnlyList<(int Id, int Adjusted)> strong,
        bool contrastV2)
    {
        if (answered.Count == 0)
        {
            return PupilG78CompetenceVerdictKind.Unknown;
        }

        if (strong.Count > 0)
        {
            return PupilG78CompetenceVerdictKind.StrongMatch;
        }

        if (contrastV2)
        {
            return answered.All(x => x.Adjusted == 0)
                ? PupilG78CompetenceVerdictKind.AllebeiEven
                : PupilG78CompetenceVerdictKind.WeakerSide;
        }

        if (answered.All(x => x.Adjusted == 3))
        {
            return PupilG78CompetenceVerdictKind.AllebeiEven;
        }

        return PupilG78CompetenceVerdictKind.WeakerSide;
    }
}
