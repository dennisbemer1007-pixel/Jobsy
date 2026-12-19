using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Jobsy.Infrastructure.Scholen.Passport;

public interface IParentPassportConversationPdfService
{
    byte[] Render(
        ParentQuestionnaireComparisonPortalDto comparison,
        PupilCode code,
        string? displayName,
        string? language);
}

public sealed class ParentPassportConversationPdfService : IParentPassportConversationPdfService
{
    private static readonly Color Navy = Color.FromHex("#0a2044");
    private static readonly Color Ink = Color.FromHex("#14213a");
    private static readonly Color Muted = Color.FromHex("#4b596e");
    private static readonly Color Gold = Color.FromHex("#dec68e");
    private static readonly Color Cream = Color.FromHex("#fffdf8");

    static ParentPassportConversationPdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        PupilPassportFonts.EnsureRegistered();
    }

    public byte[] Render(
        ParentQuestionnaireComparisonPortalDto comparison,
        PupilCode code,
        string? displayName,
        string? language)
    {
        var lang = language ?? "nl";
        var en = PupilVerhaalLocalized.IsEnglish(lang);
        var dateCulture = en
            ? System.Globalization.CultureInfo.GetCultureInfo("en-GB")
            : System.Globalization.CultureInfo.GetCultureInfo("nl-NL");
        var name = string.IsNullOrWhiteSpace(displayName)
            ? (en ? "your child" : "je kind")
            : displayName.Trim();
        var model = new ParentPassportConversationPdfModel(
            true,
            lang,
            code.SchoolClass?.Name ?? "",
            code.SchoolClass?.School?.Name ?? "",
            name,
            DateTime.UtcNow.ToString("d MMMM yyyy", dateCulture),
            comparison);

        var ofWord = en ? "of" : "van";

        return QuestPdfScholenDocument.GeneratePdf(Document.Create(doc =>
        {
            doc.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.PageColor(Cream);
                page.MarginHorizontal(28);
                page.MarginVertical(22);
                page.DefaultTextStyle(x => x.FontSize(9.5f).FontColor(Ink).FontFamily(PupilPassportFonts.Nunito));

                page.Header().Background(Navy).Padding(12).Column(col =>
                {
                    col.Item().Text("LOBSY").FontFamily(PupilPassportFonts.Fredoka).FontSize(8).FontColor(Colors.White);
                    col.Item().Text(en ? "Conversation card" : "Gesprekskaart").FontFamily(PupilPassportFonts.Fredoka)
                        .FontSize(16).FontColor(Colors.White);
                    col.Item().Text($"{model.ClassLabel} · {model.SchoolName}").FontSize(8).FontColor(Colors.White);
                });

                page.Content().PaddingTop(12).Column(col =>
                {
                    col.Item().Text(model.Comparison.SummaryHeadline).FontFamily(PupilPassportFonts.Fredoka)
                        .FontSize(13).FontColor(Navy);
                    col.Item().PaddingTop(4).Text(model.Comparison.SummaryLead).FontColor(Muted).LineHeight(1.35f);
                    col.Item().PaddingTop(8).Row(r =>
                    {
                        r.RelativeItem().Border(1).BorderColor(Gold).Background(Colors.White).Padding(8)
                            .Text($"{model.Comparison.AgreementCount} {ofWord} {model.Comparison.TotalQuestions}")
                            .FontSize(10).Bold().FontColor(Navy);
                        r.ConstantItem(8);
                        r.RelativeItem().Border(1).BorderColor(Gold).Background(Colors.White).Padding(8)
                            .Text($"{model.Comparison.DifferenceCount} {ofWord} {model.Comparison.TotalQuestions}")
                            .FontSize(10).Bold().FontColor(Navy);
                    });

                    if (model.Comparison.Differences.Count > 0)
                    {
                        col.Item().PaddingTop(12).Text(en ? "Differences to talk about" : "Verschil in beleving")
                            .FontFamily(PupilPassportFonts.Fredoka).FontSize(12).FontColor(Navy);
                        foreach (var d in model.Comparison.Differences.Take(6))
                        {
                            col.Item().PaddingTop(6).Border(1).BorderColor(Gold).Padding(8).Column(inner =>
                            {
                                inner.Item().Text(d.Title).Bold().FontColor(Navy);
                                inner.Item().PaddingTop(4).Text($"{d.ChildQuote} / {d.ParentQuote}").FontSize(8.5f);
                                inner.Item().PaddingTop(2).Text(d.Note).FontColor(Muted).FontSize(8.5f);
                            });
                        }
                    }

                    if (model.Comparison.ConversationStarters.Count > 0)
                    {
                        col.Item().PaddingTop(12).Text(en ? "Questions for the table" : "Mooie vragen voor aan tafel")
                            .FontFamily(PupilPassportFonts.Fredoka).FontSize(12).FontColor(Navy);
                        foreach (var t in model.Comparison.ConversationStarters.Take(6))
                        {
                            col.Item().PaddingTop(4).Text($"• {t.Question}").LineHeight(1.3f);
                        }
                    }

                    col.Item().PaddingTop(14).Text(en
                            ? "Your child's own passport does not change."
                            : "Het paspoort van je kind blijft precies hetzelfde.")
                        .FontSize(8.5f).FontColor(Muted);
                });
            });
        }), "Gesprekskaart Lobsy");
    }
}
