namespace Jobsy.Core.Scholen.ParentQuestionnaire;

/// <summary>Five-point labels for parent questionnaire (same as g78-3 pupil).</summary>
public static class ParentQuestionnaireScaleLabels
{
    public static readonly IReadOnlyList<(int Value, string Key)> ScaleKeys =
    [
        (1, "Leerling.G78.Contrast.Answer.1"),
        (2, "Leerling.G78.Contrast.Answer.2"),
        (3, "Leerling.G78.Contrast.Answer.3"),
        (4, "Leerling.G78.Contrast.Answer.4"),
        (5, "Leerling.G78.Contrast.Answer.5"),
    ];

    public static string LabelNl(int value) => value switch
    {
        1 => "Veel meer A",
        2 => "Een beetje meer A",
        3 => "Allebei even",
        4 => "Een beetje meer B",
        5 => "Veel meer B",
        _ => "",
    };
}
