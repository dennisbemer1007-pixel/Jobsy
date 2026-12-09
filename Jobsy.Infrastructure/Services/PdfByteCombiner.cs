using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace Jobsy.Infrastructure.Services;

/// <summary>Merges generated PDF byte arrays (e.g. per-pupil passports) into one download.</summary>
public static class PdfByteCombiner
{
    public static byte[] Combine(IReadOnlyList<byte[]> parts)
    {
        if (parts.Count == 0)
        {
            throw new ArgumentException("At least one PDF part is required.", nameof(parts));
        }

        if (parts.Count == 1)
        {
            return parts[0];
        }

        using var outputDocument = new PdfDocument();
        foreach (var part in parts)
        {
            using var inputStream = new MemoryStream(part);
            using var inputDocument = PdfReader.Open(inputStream, PdfDocumentOpenMode.Import);
            for (var pageIndex = 0; pageIndex < inputDocument.PageCount; pageIndex++)
            {
                outputDocument.AddPage(inputDocument.Pages[pageIndex]);
            }
        }

        using var outStream = new MemoryStream();
        outputDocument.Save(outStream, false);
        return outStream.ToArray();
    }
}
