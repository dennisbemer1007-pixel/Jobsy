using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Jobsy.Infrastructure.Scholen.Passport;

public sealed class ParentConversationCardPdfService : IParentConversationCardPdfService
{
    private static readonly Color Navy = Color.FromHex("#0a2044");
    private static readonly Color Ink = Color.FromHex("#14213a");
    private static readonly Color Muted = Color.FromHex("#4b596e");
    private static readonly Color GoldLine = Color.FromHex("#e6dac3");

    static ParentConversationCardPdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        PupilPassportFonts.EnsureRegistered();
    }

    public byte[] Render(ParentQuestionnaireComparisonDto comparison, string childDisplayName, string language)
    {
        ArgumentNullException.ThrowIfNull(comparison);
        var culture = PupilVerhaalLocalized.IsEnglish(language)
            ? System.Globalization.CultureInfo.GetCultureInfo("en-GB")
            : System.Globalization.CultureInfo.GetCultureInfo("nl-NL");

        return QuestPdfScholenDocument.GeneratePdf(Document.Create(doc =>
        {
            doc.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.PageColor(Color.FromHex("#fffdf8"));
                page.MarginHorizontal(28);
                page.MarginVertical(22);
                page.DefaultTextStyle(x => x.FontSize(9.5f).FontColor(Ink).FontFamily(PupilPassportFonts.Nunito));

                page.Header().Background(Navy).Padding(12).Column(col =>
                {
                    col.Item().Text("LOBSY").FontFamily(PupilPassportFonts.Fredoka).FontSize(8).FontColor(Colors.White);
                    col.Item().Text(comparison.SummaryHeadline).FontFamily(PupilPassportFonts.Fredoka)
                        .FontSize(14).FontColor(Colors.White).LineHeight(1.2f);
                });

                page.Content().PaddingTop(10).Column(col =>
                {
                    col.Item().Text(comparison.SummaryLead).FontColor(Muted).LineHeight(1.35f);
                    col.Item().PaddingTop(8).Row(r =>
                    {
                        r.RelativeItem().Border(1).BorderColor(GoldLine).Background(Color.FromHex("#eef7f1"))
                            .Padding(8).Text($"{comparison.AgreementCount} van {comparison.Total}\n{comparison.SummaryLead.Split('.')[0]}")
                            .FontSize(10).Bold();
                        r.ConstantItem(8);
                        r.RelativeItem().Border(1).BorderColor(GoldLine).Background(Color.FromHex("#fcf4e4"))
                            .Padding(8).Text($"{comparison.DifferenceCount} van {comparison.Total}")
                            .FontSize(10).Bold();
                    });

                    if (comparison.Differences.Count > 0)
                    {
                        col.Item().PaddingTop(12).Text("Gesprekspunten").FontFamily(PupilPassportFonts.Fredoka)
                            .FontSize(12).FontColor(Navy);
                        foreach (var diff in comparison.Differences.Take(6))
                        {
                            col.Item().PaddingTop(6).Border(1).BorderColor(GoldLine).Padding(8).Column(inner =>
                            {
                                inner.Item().Text(diff.Title).Bold().FontColor(Navy);
                                inner.Item().PaddingTop(4).Text($"{diff.SubjectPick.ChoiceLabel} · {diff.ObserverPick.ChoiceLabel}")
                                    .FontSize(8.5f).FontColor(Muted);
                                inner.Item().Text(diff.Note).FontSize(9f).LineHeight(1.3f);
                            });
                        }
                    }

                    col.Item().PaddingTop(12).Text(comparison.KeepPasportNote).FontSize(8.5f).FontColor(Muted).LineHeight(1.35f);
                });

                page.Footer().AlignCenter().Text(DateTime.UtcNow.ToString("d MMMM yyyy", culture))
                    .FontSize(7f).FontColor(Muted);
            });
        }), "Gesprekskaart Lobsy");
    }
}
