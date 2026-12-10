using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Jobsy.Infrastructure.Scholen;

/// <summary>Shared PDF metadata for scholen exports (QuestPDF 2025.12.x).</summary>
public static class QuestPdfScholenDocument
{
    public static byte[] GeneratePdf(Document document, string title)
    {
        var prepared = document.WithMetadata(new DocumentMetadata
        {
            Title = title,
            Author = "Lobsy",
            Creator = "Lobsy",
            Producer = "Lobsy",
            Language = "nl-NL",
        });
        return prepared.GeneratePdf();
    }
}
