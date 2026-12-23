using System.Globalization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Jobsy.Infrastructure.Scholen.Passport;

/// <summary>
/// Groep 7/8 passport (herontwerp-blauwdruk §2.2 B). Same palette and fonts as the "Dit ben jij" page. Pages and
/// sections without content are left out, so nothing renders as an empty box.
/// </summary>
internal static partial class PupilPassportGroep78PdfRenderer
{
    private static readonly Color Navy = Color.FromHex("#0a2044");
    private static readonly Color Ink = Color.FromHex("#223047");
    private static readonly Color Muted = Color.FromHex("#5a677c");
    private static readonly Color PageCream = Color.FromHex("#faf7f0");
    private static readonly Color Warm = Color.FromHex("#f6efe1");
    private static readonly Color Line = Color.FromHex("#e7decb");
    private static readonly Color LineGold = Color.FromHex("#e4cf9c");
    private static readonly Color Gold = Color.FromHex("#c9922c");
    private static readonly Color GoldText = Color.FromHex("#8a5a0b");
    private static readonly Color GoldSoft = Color.FromHex("#fdf6e4");
    private static readonly Color Coral = Color.FromHex("#d46941");
    private static readonly Color CoralText = Color.FromHex("#a8431f");
    private static readonly Color CoralSoft = Color.FromHex("#fdf1eb");
    private static readonly Color Teal = Color.FromHex("#277875");
    private static readonly Color TealSoft = Color.FromHex("#ecf7f6");
    private static readonly Color Sage = Color.FromHex("#5d8450");
    private static readonly Color SageText = Color.FromHex("#3c6031");
    private static readonly Color SageSoft = Color.FromHex("#f1f7ee");

    private const float Gap = 10f;
    private const float Radius = 9f;

    /// <param name="Kicker">Small line above the title; also the footer label.</param>
    private sealed record PassportPage(string Key, string Title, string Kicker, Action<IContainer> Body);

    internal static byte[] Render(PupilPassportPdfModel m)
    {
        PupilPassportFonts.EnsureRegistered();
        return QuestPdfScholenDocument.GeneratePdf(BuildDocument(m), "Paspoort Lobsy");
    }

    internal static byte[] RenderFirstPagePng(PupilPassportPdfModel m, int dpi)
    {
        PupilPassportFonts.EnsureRegistered();
        return BuildDocument(m).GenerateImages(new ImageGenerationSettings
        {
            RasterDpi = dpi,
            ImageFormat = ImageFormat.Png
        }).First();
    }

    private static Document BuildDocument(PupilPassportPdfModel m)
    {
        var pages = InnerPages(m);
        return Document.Create(doc =>
        {
            doc.Page(p => CoverPage(p, m, pages));
            foreach (var inner in pages)
            {
                // g78-4 texts differ a lot in length per pupil. A full page shrinks a little instead of leaving a lost card on a next page.
                doc.Page(p => InnerPage(p, m, inner, onOnePage: m.G78Portrait is { Personality.Count: > 0 } || inner.Key == "Together"));
            }
        });
    }

    private static List<PassportPage> InnerPages(PupilPassportPdfModel m)
    {
        var pages = new List<PassportPage>();
        // g78-4 has a personality page; subjects and free time move below it, so the passport keeps its length.
        var hasPersonality = m.G78Portrait is { Personality.Count: > 0 };
        Add(hasPersonality, "Personality", c => PersonalityBody(c, m));
        Add(HasEnergy(m), "Energy", c => EnergyBody(c, m));
        Add(!hasPersonality && HasSubjects(m), "Subjects", c => SubjectsBody(c, m));
        Add(HasCompetencies(m), "Competencies", c => CompetenciesBody(c, m));
        Add(m.OccupationCards.Count > 0, "Jobs", c => JobsBody(c, m));
        Add(HasHome(m), "Home", c => HomeBody(c, m));
        if (m.ParentComparison is not null)
        {
            pages.Add(new("Together", P(m, "Ouder.PQ.Result.Title"), P(m, "Ouder.PQ.Pdf.Kicker"), c => TogetherBody(c, m)));
        }

        Add(true, "Usage", c => UsageBody(c, m));
        return pages;

        void Add(bool hasContent, string key, Action<IContainer> body)
        {
            if (hasContent)
            {
                pages.Add(new(key, T(m, $"LeerlingPassport.G78.Page.{key}"), T(m, $"LeerlingPassport.G78.Page.{key}.Kicker"), body));
            }
        }
    }

    // ---- shell ---------------------------------------------------------------------------------------------------

    private static void ApplyPageShell(PageDescriptor page, PupilPassportPdfModel m)
    {
        page.Size(PageSizes.A4);
        page.PageColor(PageCream);
        page.MarginHorizontal(Mm(15));
        page.MarginTop(Mm(12));
        page.MarginBottom(Mm(10));
        page.DefaultTextStyle(x => x.FontFamily(PupilPassportFonts.NunitoSans, PupilPassportFonts.Fallback).FontSize(10f).FontColor(Ink).LineHeight(1.35f));
        if (m.G78BijlagenMockChrome)
        {
            page.Background().AlignTop().AlignRight().PaddingTop(Mm(3)).PaddingRight(Mm(4))
                .Text(T(m, "LeerlingPassport.G78.MockChrome"))
                .FontSize(7.5f).Bold().FontColor(CoralText).LetterSpacing(0.05f);
        }
    }

    private static void InnerPage(PageDescriptor page, PupilPassportPdfModel m, PassportPage inner, bool onOnePage)
    {
        ApplyPageShell(page, m);
        page.Header().PaddingBottom(Gap).BorderBottom(0.75f).BorderColor(LineGold).PaddingBottom(6).Row(row =>
        {
            row.RelativeItem().Column(left =>
            {
                left.Item().Text(inner.Kicker).FontSize(8.5f).Bold().FontColor(GoldText).LetterSpacing(0.05f);
                left.Item().Text(text => Heading(text, inner.Title, 21f));
            });
            row.ConstantItem(Mm(46)).AlignBottom().Element(c => CodeLines(c, m));
        });
        var content = page.Content().Section(inner.Key);
        (onOnePage ? content.ScaleToFit() : content).Element(inner.Body);
        page.Footer().Element(c => PageFooter(c, m, inner.Kicker));
    }

    private static void CodeLines(IContainer c, PupilPassportPdfModel m)
        => c.Column(right =>
        {
            right.Item().AlignRight().Text(text =>
            {
                text.Span(T(m, "LeerlingPassport.G78.Meta.CodeLabel") + " ").FontSize(8f).FontColor(Muted);
                text.Span(m.DisplayCode).FontSize(8.5f).Bold().FontColor(Navy);
            });
            right.Item().AlignRight().Text($"{m.ClassLabel} · {DateLine(m)}").FontSize(8f).FontColor(Muted);
        });

    private static void PageFooter(IContainer c, PupilPassportPdfModel m, string label)
        => c.PaddingTop(8).BorderTop(0.75f).BorderColor(Line).PaddingTop(4).Row(row =>
        {
            row.RelativeItem().Text(m.FooterPrivacy).FontSize(7f).FontColor(Muted).LineHeight(1.2f);
            row.ConstantItem(130).AlignRight().Column(col =>
            {
                col.Item().AlignRight().Text(label).FontSize(7f).FontColor(Muted);
                col.Item().AlignRight().Text(text =>
                {
                    text.DefaultTextStyle(x => x.FontSize(7f).FontColor(Muted));
                    text.Span($"{T(m, "LeerlingPassport.G78.Footer.Page")} ");
                    text.CurrentPageNumber();
                    text.Span($" {T(m, "LeerlingPassport.G78.Footer.PageOf")} ");
                    text.TotalPages();
                });
            });
        });

    // ---- cover: the story ----------------------------------------------------------------------------------------

    private static void CoverPage(PageDescriptor page, PupilPassportPdfModel m, IReadOnlyList<PassportPage> pages)
    {
        ApplyPageShell(page, m);
        page.Header().PaddingBottom(Gap).Row(row =>
        {
            var logo = PupilPassportAssets.LogoHorizontalSvg();
            if (!string.IsNullOrWhiteSpace(logo))
            {
                row.ConstantItem(Mm(38)).Height(Mm(13)).Svg(logo).FitArea();
            }

            row.RelativeItem().AlignMiddle().Element(c => CodeLines(c, m));
        });
        page.Footer().Element(c => PageFooter(c, m, T(m, "LeerlingPassport.G78.Cover.Kicker")));
        // Four paragraphs fit for every g78-4 pupil; the longest ones shrink a little instead of moving a card to page 2.
        var onOnePage = m.G78Portrait is { Personality.Count: > 0 };
        (onOnePage ? page.Content().ScaleToFit() : page.Content()).Column(col =>
        {
            col.Spacing(onOnePage ? Gap : Gap + 4);
            col.Item().Element(c => StoryHero(c, m, compact: onOnePage));
            col.Item().Row(row =>
            {
                row.Spacing(Gap);
                row.RelativeItem().Element(c => AboutCard(c, m));
                row.RelativeItem().Element(c => ContentsCard(c, m, pages));
            });
            if (m.G78Portrait is { Personality.Count: > 0 })
            {
                TalkPanel(col, m);
            }
        });
    }

    private static void StoryHero(IContainer c, PupilPassportPdfModel m, bool compact)
        => c.CornerRadius(16).Border(0.75f).BorderColor(LineGold)
            .BackgroundLinearGradient(135, [Color.FromHex("#fffdf8"), Color.FromHex("#fbf0d8")])
            .Padding(Mm(compact ? 6 : 8)).Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().AlignMiddle().Column(title =>
                    {
                        title.Item().AlignLeft().CornerRadius(9).Border(0.75f).BorderColor(LineGold).Background(Colors.White)
                            .PaddingHorizontal(9).PaddingVertical(3)
                            .Text(T(m, "LeerlingPassport.G78.Cover.Kicker"))
                            .FontSize(8f).Bold().FontColor(GoldText).LetterSpacing(0.05f);
                        title.Item().PaddingTop(8).Text(text => Heading(text, T(m, "LeerlingPassport.G78.Cover.Title"), compact ? 30f : 34f));
                        var lead = m.G78Portrait?.HeroLead;
                        if (!string.IsNullOrWhiteSpace(lead))
                        {
                            title.Item().PaddingTop(2).Text(text => Heading(text, Plain(m, lead), 14f, GoldText));
                        }

                        title.Item().PaddingTop(8).Text(T(m, "LeerlingPassport.G78.Cover.Intro")).FontSize(10f).FontColor(Muted);
                    });
                    var lobster = PupilPassportAssets.Groep78ArtPng(PupilPassportG78Art.KreeftKijker);
                    if (lobster.Length > 0)
                    {
                        row.ConstantItem(Mm(compact ? 36 : 44)).PaddingLeft(Mm(4)).AlignMiddle().Image(lobster).FitWidth();
                    }
                });

                var paragraphs = StoryParagraphs(m);
                if (paragraphs.Count == 0)
                {
                    return;
                }

                col.Item().PaddingTop(Mm(compact ? 4 : 6)).CornerRadius(12).Border(0.75f).BorderColor(LineGold).Background(Colors.White)
                    .Padding(Mm(5)).Column(story =>
                    {
                        story.Spacing(7);
                        foreach (var paragraph in paragraphs)
                        {
                            story.Item().Text(text =>
                            {
                                text.DefaultTextStyle(x => x.FontSize(compact ? 10.5f : 11f).LineHeight(compact ? 1.4f : 1.5f));
                                Emphasized(text, m, paragraph);
                            });
                        }
                    });
            });

    private static IReadOnlyList<string> StoryParagraphs(PupilPassportPdfModel m)
    {
        if (!string.IsNullOrWhiteSpace(m.MirrorBody))
        {
            return PupilG78FactStory.SplitParagraphs(m.MirrorBody);
        }

        return !IsEnglish(m) && m.G78Portrait is { StoryParagraphs.Count: > 0 } portrait
            ? portrait.StoryParagraphs
            : PupilG78FactStory.SplitParagraphs(m.StoryBody);
    }

    private static void AboutCard(IContainer c, PupilPassportPdfModel m)
        => Card(c, Gold, col =>
        {
            CardTitle(col, T(m, "LeerlingPassport.G78.Cover.About"));
            Meta(T(m, "LeerlingPassport.G78.Cover.Meta.Code"), m.DisplayCode);
            Meta(T(m, "LeerlingPassport.G78.Cover.Meta.Groep"), GroepShort(m));
            Meta(T(m, "LeerlingPassport.G78.Cover.Meta.Datum"), DateLine(m));
            col.Item().Row(row =>
            {
                row.ConstantItem(70).AlignBottom().Text(T(m, "LeerlingPassport.G78.Cover.Meta.Naam")).FontSize(9.5f).FontColor(Muted);
                row.RelativeItem().BorderBottom(0.75f).BorderColor(Muted).Height(17);
            });
            col.Item().Text(T(m, "LeerlingPassport.NamePrivacy")).FontSize(8f).FontColor(Muted);

            void Meta(string label, string value) => col.Item().Row(row =>
            {
                row.ConstantItem(70).Text(label).FontSize(9.5f).FontColor(Muted);
                row.RelativeItem().Text(value).FontSize(9.5f).Bold().FontColor(Navy);
            });
        });

    private static void ContentsCard(IContainer c, PupilPassportPdfModel m, IReadOnlyList<PassportPage> pages)
        => Card(c, Coral, col =>
        {
            CardTitle(col, T(m, "LeerlingPassport.G78.Toc.Title"));
            foreach (var inner in pages)
            {
                col.Item().SectionLink(inner.Key).Row(row =>
                {
                    row.RelativeItem().Text(inner.Title).FontSize(9.5f);
                    row.ConstantItem(18).AlignRight().Text(text =>
                        text.BeginPageNumberOfSection(inner.Key).FontSize(9.5f).Bold().FontColor(CoralText));
                });
            }
        });

    // ---- small building blocks -------------------------------------------------------------------------------------

    /// <summary>White rounded card with the thin coloured top edge of the web theme cards.</summary>
    private static void Card(IContainer c, Color accent, Action<ColumnDescriptor> body)
        => c.CornerRadius(Radius).Border(0.75f).BorderColor(Line).Background(Colors.White).Column(outer =>
        {
            outer.Item().Height(2.5f).Background(accent);
            outer.Item().PaddingHorizontal(12).PaddingTop(8).PaddingBottom(10).Column(col =>
            {
                col.Spacing(4);
                body(col);
            });
        });

    private static void Panel(IContainer c, Color fill, Color border, Action<ColumnDescriptor> body)
        => c.CornerRadius(Radius).Border(0.75f).BorderColor(border).Background(fill)
            .PaddingHorizontal(12).PaddingVertical(9).Column(col =>
            {
                col.Spacing(4);
                body(col);
            });

    private static void CardTitle(ColumnDescriptor col, string title)
        => col.Item().PaddingBottom(1).Text(text => Heading(text, title, 12.5f));

    private static void SectionTitle(ColumnDescriptor col, string title, string? sub = null)
        => col.Item().EnsureSpace(60).Column(head =>
        {
            head.Item().Text(text => Heading(text, title, 14f));
            if (!string.IsNullOrWhiteSpace(sub))
            {
                head.Item().Text(sub).FontSize(9f).FontColor(Muted);
            }
        });

    private static void Heading(TextDescriptor text, string value, float size, Color? color = null)
        => text.Span(value).Style(TextStyle.Default
            .FontFamily(PupilPassportFonts.Fraunces, PupilPassportFonts.Fallback)
            .Bold().FontSize(size).LineHeight(1.15f).FontColor(color ?? Navy));

    private static void Emphasized(TextDescriptor text, PupilPassportPdfModel m, string value)
    {
        var parts = Dashes(m, value).Split("**");
        for (var i = 0; i < parts.Length; i++)
        {
            var span = text.Span(parts[i]);
            if (i % 2 == 1)
            {
                span.Bold().FontColor(Navy);
            }
        }
    }

    private static void Bullet(ColumnDescriptor col, PupilPassportPdfModel m, string value, Color dot, float size = 9.5f)
        => col.Item().Row(row =>
        {
            row.ConstantItem(9).Text("•").FontSize(size).FontColor(dot);
            row.RelativeItem().Text(Plain(m, value)).FontSize(size);
        });

    private static void Tag(IContainer c, string label, Color fill, Color color)
        => c.CornerRadius(7).Background(fill).PaddingHorizontal(7).PaddingVertical(2)
            .Text(label).FontSize(8f).Bold().FontColor(color);

    /// <summary>Two equal columns; an odd last card takes the full width.</summary>
    private static void TwoColumns(ColumnDescriptor col, IReadOnlyList<Action<IContainer>> cards)
    {
        for (var i = 0; i < cards.Count; i += 2)
        {
            var left = cards[i];
            var right = i + 1 < cards.Count ? cards[i + 1] : null;
            col.Item().ShowEntire().Row(row =>
            {
                row.Spacing(Gap);
                row.RelativeItem().Element(left);
                if (right is not null)
                {
                    row.RelativeItem().Element(right);
                }
            });
        }
    }

    private static string T(PupilPassportPdfModel m, string key) => PupilPassportLocalizedCopy.Get(key, m.Language);

    private static bool IsEnglish(PupilPassportPdfModel m) => PupilVerhaalLocalized.IsEnglish(m.Language);

    private static float Mm(float mm) => mm * 72f / 25.4f;

    private static string DateLine(PupilPassportPdfModel m)
        => m.Date.ToString("MMMM yyyy", CultureInfo.GetCultureInfo(IsEnglish(m) ? "en-GB" : "nl-NL"));

    private static string GroepShort(PupilPassportPdfModel m)
    {
        var idx = m.ClassLabel.IndexOf('·', StringComparison.Ordinal);
        return idx > 0 ? m.ClassLabel[..idx].Trim() : m.ClassLabel;
    }

    private static string Plain(PupilPassportPdfModel m, string text) => Dashes(m, PupilG78Portrait.WithoutEmphasis(text));

    /// <summary>English passports avoid long dashes; the approved Dutch copy keeps them.</summary>
    private static string Dashes(PupilPassportPdfModel m, string text)
        => IsEnglish(m)
            ? text.Replace('\u2013', '-').Replace('\u2014', '-').Replace('\u2212', '-')
            : text;
}
