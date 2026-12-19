using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Core.Scholen.PupilPassport;

public interface IParentConversationCardPdfService
{
    byte[] Render(ParentQuestionnaireComparisonDto comparison, string childDisplayName, string language);
}
