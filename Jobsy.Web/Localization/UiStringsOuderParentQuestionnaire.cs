using Jobsy.Core.Scholen.ParentQuestionnaire;

namespace Jobsy.Web.Localization;

/// <summary>
/// Puts the parent question copy from Core (shared with the PDFs) in the web catalog. Other languages read the Dutch
/// text, like the g78 passport.
/// </summary>
public static class UiStringsOuderParentQuestionnaire
{
    public static void MergeAll(IDictionary<string, string> nl, IDictionary<string, string> en)
    {
        foreach (var (key, text) in ParentQuestionnaireUi.Nl)
        {
            nl[key] = text;
        }

        foreach (var (key, text) in ParentQuestionnaireUi.En)
        {
            en[key] = text;
        }
    }
}
