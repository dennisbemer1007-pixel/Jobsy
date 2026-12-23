namespace Jobsy.Core.Scholen.PupilPassport;

public interface IPupilPassportPdfService
{
    byte[] Render(PupilPassportPdfModel model);

    /// <summary>Everything parent and child see differently, with a question to talk about. Needs a parent comparison.</summary>
    byte[] RenderConversationCard(PupilPassportPdfModel model);

    /// <summary>First page PNG preview (e.g. 150 dpi for review artifacts).</summary>
    byte[] RenderFirstPagePng(PupilPassportPdfModel model, int rasterDpi = 150);
}
