using Jobsy.Core.Scholen;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Jobsy.Infrastructure.Scholen;

public sealed class ParentOuderstrookjesPdfService : IParentOuderstrookjesPdfService
{
    private static readonly Color Brand = Color.FromHex("#0f2d5c");
    private static readonly Color Muted = Color.FromHex("#5a6a7a");
    private static readonly Color Line = Color.FromHex("#c5cdd6");

    static ParentOuderstrookjesPdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Render(IReadOnlyList<ParentOuderstrookjeRow> strips)
    {
        ArgumentNullException.ThrowIfNull(strips);
        var ordered = strips.ToList();
        if (ordered.Count == 0)
        {
            ordered = [new ParentOuderstrookjeRow("—", "—", "—")];
        }

        return QuestPdfScholenDocument.GeneratePdf(Document.Create(container =>
        {
            const int perPage = 8;
            for (var pageStart = 0; pageStart < ordered.Count; pageStart += perPage)
            {
                var slice = ordered.Skip(pageStart).Take(perPage).ToList();
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(28);
                    page.DefaultTextStyle(x => x.FontSize(9).FontColor(Brand));
                    page.Content().Column(col =>
                    {
                        foreach (var strip in slice)
                        {
                            col.Item().PaddingBottom(6).Element(c => Strip(c, strip));
                        }
                    });
                });
            }
        }), "Ouderstrookjes Lobsy");
    }

    private static void Strip(IContainer container, ParentOuderstrookjeRow row)
    {
        container.Border(0.5f).BorderColor(Line).Padding(10).Column(col =>
        {
            col.Item().Text("Ouderstrookje Lobsy").SemiBold().FontSize(11);
            col.Item().PaddingTop(4).Text("Naam van het kind (schrijft de leraar erop): ______________________")
                .FontSize(9);
            col.Item().PaddingTop(6).Text(
                "Met deze twee codes kunt u thuis het Lobsy-paspoort van uw kind bekijken.")
                .FontSize(9);
            col.Item().PaddingTop(6).Text($"Leerlingcode: {row.PupilDisplayCode}")
                .FontFamily(Fonts.CourierNew).SemiBold();
            col.Item().PaddingTop(2).Text($"Oudercode: {row.ParentDisplayCode}")
                .FontFamily(Fonts.CourierNew).SemiBold();
            col.Item().PaddingTop(6).Text("Ga naar lobsy.nl/ouder en vul allebei de codes in.")
                .FontSize(9);
            col.Item().PaddingTop(4).Text(
                    $"Deel de oudercode niet met anderen. De codes werken tot {row.AccessEndsLabel}. Daarna worden de gegevens verwijderd.")
                .FontSize(8).FontColor(Muted);
        });
    }
}
