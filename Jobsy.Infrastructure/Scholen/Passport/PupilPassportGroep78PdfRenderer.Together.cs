using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Core.Scholen.PupilPassport;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Jobsy.Infrastructure.Scholen.Passport;

/// <summary>What parent and child each see: one page in the parent's passport, and the separate conversation card.</summary>
internal static partial class PupilPassportGroep78PdfRenderer
{
    private const int TalkQuestionsInPassport = 3;

    internal static byte[] RenderConversationCard(PupilPassportPdfModel m)
    {
        PupilPassportFonts.EnsureRegistered();
        var card = new PassportPage("Card", P(m, "Ouder.PQ.Pdf.Card.Title"), P(m, "Ouder.PQ.Pdf.Kicker"), c => ConversationCardBody(c, m));
        return QuestPdfScholenDocument.GeneratePdf(
            Document.Create(doc => doc.Page(p => InnerPage(p, m, card, onOnePage: false))),
            "Gesprekskaart Lobsy");
    }

    /// <summary>The whole comparison as one table, so it stays one page in the passport.</summary>
    private static void TogetherBody(IContainer c, PupilPassportPdfModel m) => c.Column(col =>
    {
        var comparison = m.ParentComparison!;
        col.Spacing(8);
        ComparisonSummary(col, m, comparison);
        col.Item().Element(x => Card(x, Gold, card =>
        {
            card.Spacing(0);
            card.Item().PaddingBottom(2).Row(row =>
            {
                row.RelativeItem(4);
                row.RelativeItem(4).Element(h => Who(h, P(m, "Ouder.PQ.Result.Child"), Teal));
                row.RelativeItem(4).Element(h => Who(h, P(m, "Ouder.PQ.Result.Parent"), Gold));
                row.ConstantItem(82);
            });
            foreach (var theme in comparison.Items.GroupBy(i => i.Theme))
            {
                card.Item().PaddingTop(6).PaddingBottom(2).Text(text => Heading(text, theme.Key, 11f, GoldText));
                foreach (var item in theme)
                {
                    card.Item().BorderTop(0.5f).BorderColor(Line)
                        .Background(item.Kind == ParentComparisonKind.Same ? Colors.White : GoldSoft)
                        .PaddingVertical(3.5f).PaddingHorizontal(4).Row(row =>
                        {
                            row.Spacing(6);
                            row.RelativeItem(4).AlignMiddle().Text(item.Title).FontSize(9f).Bold().FontColor(Navy).LineHeight(1.15f);
                            row.RelativeItem(4).AlignMiddle().Text(item.Child).FontSize(8.5f).LineHeight(1.15f);
                            row.RelativeItem(4).AlignMiddle().Text(item.Parent).FontSize(8.5f).LineHeight(1.15f);
                            row.ConstantItem(72).AlignMiddle().Element(x => TwoDots(x, item));
                        });
                }
            }
        }));

        var talk = Different(comparison).Take(TalkQuestionsInPassport).Select(i => i.TalkQuestion).DefaultIfEmpty(comparison.ClosingQuestion);
        col.Item().ShowEntire().Element(x => Panel(x, SageSoft, Line, panel =>
        {
            CardTitle(panel, P(m, "Ouder.PQ.Talk.Title"));
            foreach (var question in talk)
            {
                Bullet(panel, m, question, Sage);
            }
        }));
        col.Item().Text(P(m, "Ouder.PQ.Result.Private")).FontSize(8f).FontColor(Muted);
    });

    private static void ConversationCardBody(IContainer c, PupilPassportPdfModel m) => c.Column(col =>
    {
        var comparison = m.ParentComparison!;
        col.Spacing(Gap);
        ComparisonSummary(col, m, comparison);
        AddCards(ParentComparisonKind.Far, "Ouder.PQ.Result.Far", Coral);
        AddCards(ParentComparisonKind.Near, "Ouder.PQ.Result.Near", Gold);

        col.Item().ShowEntire().Element(x => Panel(x, GoldSoft, LineGold, panel =>
        {
            CardTitle(panel, P(m, "Ouder.PQ.Talk.Title"));
            panel.Item().Text(P(m, "Ouder.PQ.Talk.Lead")).FontSize(9.5f);
            Bullet(panel, m, comparison.ClosingQuestion, Gold);
        }));

        var same = comparison.Items.Where(i => i.Kind == ParentComparisonKind.Same).ToList();
        if (same.Count > 0)
        {
            col.Item().ShowEntire().Element(x => Card(x, Sage, card =>
            {
                CardTitle(card, P(m, "Ouder.PQ.Result.Same"));
                foreach (var pair in same.Chunk(2))
                {
                    card.Item().Row(row =>
                    {
                        row.Spacing(Gap);
                        foreach (var item in pair)
                        {
                            row.RelativeItem().Text(text =>
                            {
                                text.DefaultTextStyle(s => s.FontSize(9f));
                                text.Span($"{item.Title}: ").Bold().FontColor(Navy);
                                text.Span(item.Child);
                            });
                        }

                        if (pair.Length == 1)
                        {
                            row.RelativeItem();
                        }
                    });
                }
            }));
        }

        col.Item().Text(P(m, "Ouder.PQ.Result.Private")).FontSize(8f).FontColor(Muted);

        void AddCards(ParentComparisonKind kind, string titleKey, Color accent)
        {
            var items = comparison.Items.Where(i => i.Kind == kind).ToList();
            if (items.Count == 0)
            {
                return;
            }

            SectionTitle(col, P(m, titleKey));
            TwoColumns(col, items.Select(i => (Action<IContainer>)(x => DifferenceCard(x, m, i, accent))).ToList());
        }
    });

    private static void DifferenceCard(IContainer c, PupilPassportPdfModel m, ParentQuestionnaireComparisonItemDto item, Color accent)
        => Card(c, accent, card =>
        {
            CardTitle(card, item.Title);
            Says(P(m, "Ouder.PQ.Result.Child"), item.Child, Teal);
            Says(P(m, "Ouder.PQ.Result.Parent"), item.Parent, Gold);
            card.Item().PaddingVertical(1).Element(x => TwoDots(x, item));
            card.Item().Text(P(m, "Ouder.PQ.Talk.Label")).FontSize(8f).Bold().FontColor(GoldText);
            card.Item().Text(Plain(m, item.TalkQuestion)).FontSize(10f);

            void Says(string who, string what, Color color) => card.Item().Row(row =>
            {
                row.ConstantItem(62).Element(x => Who(x, who, color));
                row.RelativeItem().Text(what).FontSize(9.5f);
            });
        });

    private static void ComparisonSummary(ColumnDescriptor col, PupilPassportPdfModel m, ParentQuestionnaireComparisonDto comparison)
        => col.Item().Element(x => Panel(x, GoldSoft, LineGold, panel =>
        {
            CardTitle(panel, comparison.Headline);
            panel.Item().Text(Plain(m, comparison.Lead)).FontSize(9.5f);
        }));

    private static IEnumerable<ParentQuestionnaireComparisonItemDto> Different(ParentQuestionnaireComparisonDto comparison)
        => comparison.Items.Where(i => i.Kind != ParentComparisonKind.Same).OrderByDescending(i => i.Kind);

    private static void Who(IContainer c, string who, Color color) => c.Row(row =>
    {
        row.ConstantItem(10).AlignMiddle().Width(6).Height(6).CornerRadius(3).Background(color);
        row.RelativeItem().Text(who).FontSize(8.5f).Bold().FontColor(Navy);
    });

    /// <summary>The child's dot above the parent's dot, so both stay visible on the same place.</summary>
    private static void TwoDots(IContainer c, ParentQuestionnaireComparisonItemDto item) => c.Column(col =>
    {
        Dot(item.ChildPosition, Teal);
        Dot(item.ParentPosition, Gold);

        void Dot(int value, Color color)
        {
            var position = Math.Clamp(value, 4, 96) / 100f;
            col.Item().Height(8).Row(track =>
            {
                track.RelativeItem(position).AlignMiddle().Height(1.5f).Background(Line);
                track.ConstantItem(6).AlignMiddle().Height(6).CornerRadius(3).Background(color);
                track.RelativeItem(1f - position).AlignMiddle().Height(1.5f).Background(Line);
            });
        }
    });

    private static string P(PupilPassportPdfModel m, string key) => ParentQuestionnaireUi.Get(key, m.Language);
}
