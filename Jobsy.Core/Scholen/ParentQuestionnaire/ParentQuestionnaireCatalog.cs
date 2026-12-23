namespace Jobsy.Core.Scholen.ParentQuestionnaire;

/// <summary>Fixed 20-item parent questionnaire (subset of g78-3). Order matches parent flow.</summary>
public static class ParentQuestionnaireCatalog
{
    public const int QuestionCount = 20;

    public static readonly string[] ItemIdsInOrder =
    [
        "9010", "9007", "9061", "9063", "9004", "9013", "9214", "9210",
        "9019", "9236", "9227", "9220", "9065", "9067", "9027", "9243",
        "9244", "9031", "9251", "9248"
    ];

    public static bool IsCatalogItem(string itemId)
    {
        foreach (var id in ItemIdsInOrder)
        {
            if (string.Equals(id, itemId, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    public static int IndexOf(string itemId)
    {
        for (var i = 0; i < ItemIdsInOrder.Length; i++)
        {
            if (string.Equals(ItemIdsInOrder[i], itemId, StringComparison.Ordinal))
            {
                return i + 1;
            }
        }

        return -1;
    }

    public static string SituationKey(string itemId) => $"Ouder.PQ.{itemId}.Situation";

    public static string ParentSideKey(string itemId, char side)
        => side == 'A' ? $"Ouder.PQ.{itemId}.ParentA" : $"Ouder.PQ.{itemId}.ParentB";

    public static string ChildSideKey(string itemId, char side)
        => side == 'A' ? $"LeerlingQ.{itemId}.A" : $"LeerlingQ.{itemId}.B";

    public static string AgreementTitleKey(string itemId) => $"Ouder.PQ.{itemId}.AgreementTitle";

    public static string AgreementBodyKey(string itemId) => $"Ouder.PQ.{itemId}.AgreementBody";

    public static string DifferenceTitleKey(string itemId) => $"Ouder.PQ.{itemId}.DiffTitle";

    public static string DifferenceNoteKey(string itemId) => $"Ouder.PQ.{itemId}.DiffNote";

    public static string ConversationTopicKey(string itemId) => $"Ouder.PQ.{itemId}.TalkTopic";

    public static string ConversationQuestionKey(string itemId) => $"Ouder.PQ.{itemId}.TalkQuestion";

    /// <summary>Theme label for question card (world part).</summary>
    public static string ThemeKey(string itemId) => itemId switch
    {
        "9010" or "9007" or "9061" or "9063" or "9004" or "9013" or "9214" or "9210" => "Ouder.PQ.Theme.HoeBenJij",
        "9019" or "9236" or "9227" or "9220" or "9065" or "9067" or "9027" => "Ouder.PQ.Theme.WatDoeJeGraag",
        _ => "Ouder.PQ.Theme.WatVindJeBelangrijk"
    };

    public static string WorldLabelKey(string itemId) => itemId switch
    {
        "9010" or "9007" or "9061" or "9063" or "9004" or "9013" or "9214" => "Ouder.PQ.World.Koraalrif",
        "9019" or "9236" or "9227" or "9220" or "9065" => "Ouder.PQ.World.Schatgrot",
        "9243" or "9244" or "9031" or "9251" => "Ouder.PQ.World.Vuurtoren",
        _ => "Ouder.PQ.World.Lagune"
    };

    public static string ContrastAnswerLabelKey(int value) => value switch
    {
        1 => "Leerling.G78.Contrast.Answer.1",
        2 => "Leerling.G78.Contrast.Answer.2",
        3 => "Leerling.G78.Contrast.Answer.3",
        4 => "Leerling.G78.Contrast.Answer.4",
        5 => "Leerling.G78.Contrast.Answer.5",
        _ => "Leerling.G78.Contrast.Answer.3"
    };
}
