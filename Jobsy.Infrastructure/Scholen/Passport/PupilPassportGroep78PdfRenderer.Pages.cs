using System.Globalization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Jobsy.Infrastructure.Scholen.Passport;

internal static partial class PupilPassportGroep78PdfRenderer
{
    // ---- energy: interests and kinds of work -----------------------------------------------------------------------

    private static bool HasEnergy(PupilPassportPdfModel m)
        => m.G78RiasecPending
           || m.RiasecBars is { Count: > 0 }
           || m.BeroepssoortRanks is { Count: > 0 }
           || m.G78Portrait is { Interests.Count: > 0 };

    private static void EnergyBody(IContainer c, PupilPassportPdfModel m) => c.Column(col =>
    {
        col.Spacing(Gap);
        var interests = m.G78Portrait?.Interests ?? [];
        if (m.G78RiasecPending)
        {
            col.Item().Text(T(m, "LeerlingPassport.G78.Riasec.Pending")).FontColor(Muted);
        }
        else
        {
            col.Item().Text(T(m, m.G78Portrait is { InterestsAreFlat: true }
                ? "LeerlingPassport.G78.Page.Energy.Flat"
                : "LeerlingPassport.G78.Page.Energy.Intro"));
        }

        foreach (var interest in interests)
        {
            col.Item().ShowEntire().Element(x => InterestCard(x, m, interest));
        }

        if (!m.G78RiasecPending && m.RiasecBars is { Count: > 0 } bars)
        {
            col.Item().ShowEntire().Element(x => Panel(x, Warm, Line, panel =>
            {
                CardTitle(panel, m.G78RiasecTitle ?? T(m, "LeerlingPassport.G78.Riasec.Title"));
                panel.Item().Text(m.G78RiasecSubtitle ?? T(m, "LeerlingPassport.G78.Riasec.Sub")).FontSize(9f).FontColor(Muted);
                foreach (var bar in bars)
                {
                    panel.Item().Element(b => InterestBar(b, m, bar));
                }
            }));
        }

        if (m.BeroepssoortRanks is { Count: > 0 } sectors)
        {
            if (m.G78Portrait is { } p && p.Sectors.All(s => s.Reason == PupilG78Portrait.OpenSectorReason))
            {
                SectionTitle(col, T(m, "LeerlingPassport.G78.Beroep.TitleOpen"));
            }
            else
            {
                SectionTitle(col, T(m, "LeerlingPassport.G78.Beroep.Title"), T(m, "LeerlingPassport.G78.Beroep.Sub"));
            }

            TwoColumns(col, sectors.Select(sector => (Action<IContainer>)(x => Card(x, Teal, card =>
            {
                CardTitle(card, sector.Title);
                if (!string.IsNullOrWhiteSpace(sector.Omdat))
                {
                    card.Item().Text(Plain(m, sector.Omdat)).FontSize(9.5f);
                }
            }))).ToList());
        }
    });

    private static void InterestCard(IContainer c, PupilPassportPdfModel m, PupilG78InterestDto interest)
        => Card(c, Coral, card =>
        {
            card.Item().Row(row =>
            {
                row.ConstantItem(26).AlignMiddle().Width(20).Height(20)
                    .Svg(PupilPassportG78BijlagenVisuals.RiasecGlyph(interest.Letter.ToString())).FitArea();
                row.RelativeItem().AlignMiddle().Text(text => Heading(
                    text,
                    IsEnglish(m) ? T(m, $"LeerlingPassport.G78.Riasec.{interest.Letter}") : interest.Title,
                    13f));
            });
            card.Item().Text(Plain(m, interest.Text)).FontSize(10f);
            Evidence(card, m, interest.Evidence, Coral);
        });

    /// <summary>Length only, no number: the scores compare the pupil's own choices, they are not a grade.</summary>
    private static void InterestBar(IContainer c, PupilPassportPdfModel m, PupilPassportRiasecBar bar)
        => c.Row(row =>
        {
            var share = Math.Clamp(bar.Score, 2, 100) / 100f;
            row.ConstantItem(100).AlignMiddle()
                .Text(IsEnglish(m) ? T(m, $"LeerlingPassport.G78.Riasec.{bar.Letter}") : bar.Label).FontSize(9.5f);
            row.RelativeItem().AlignMiddle().Height(8).CornerRadius(4).Background(Colors.White).Row(track =>
            {
                track.RelativeItem(share).CornerRadius(4).Background(Gold);
                if (share < 1f)
                {
                    track.RelativeItem(1f - share);
                }
            });
        });

    private static void Evidence(ColumnDescriptor col, PupilPassportPdfModel m, IReadOnlyList<string> answers, Color dot)
    {
        if (answers.Count == 0)
        {
            return;
        }

        col.Item().PaddingTop(1).Text(T(m, "LeerlingPassport.G78.Competency.YourAnswers")).FontSize(8.5f).Bold().FontColor(Muted);
        foreach (var answer in answers)
        {
            Bullet(col, m, answer, dot);
        }
    }

    // ---- personality (g78-4) ---------------------------------------------------------------------------------------

    private static void PersonalityBody(IContainer c, PupilPassportPdfModel m) => c.Column(col =>
    {
        col.Spacing(Gap);
        col.Item().Text(T(m, "LeerlingPassport.G78.Page.Personality.Intro"));
        TwoColumns(col, m.G78Portrait!.Personality!.Select(s => (Action<IContainer>)(x => ScaleCard(x, m, s.Title, s, Gold))).ToList());
        LikesCard(col, m);
    });

    /// <summary>A dot between two equally good ends, one sentence and the pupil's own answers. No number.</summary>
    private static void ScaleCard(IContainer c, PupilPassportPdfModel m, string title, PupilG78ScaleDto scale, Color accent)
        => Card(c, accent, card =>
        {
            CardTitle(card, title);
            card.Item().Text(Plain(m, scale.Explains)).FontSize(8.5f).FontColor(Muted);
            card.Item().PaddingTop(2).Element(x => ScaleTrack(x, scale.Position, accent));
            card.Item().Row(row =>
            {
                row.RelativeItem().Text(scale.LeftEnd).FontSize(8.5f).FontColor(Muted);
                row.RelativeItem().AlignRight().Text(scale.RightEnd).FontSize(8.5f).FontColor(Muted);
            });
            card.Item().Text(Plain(m, scale.Text)).FontSize(9.5f);
            if (scale.Evidence.Count > 0)
            {
                card.Item().Text(T(m, "LeerlingPassport.G78.Scale.Answers")).FontSize(8f).Bold().FontColor(Muted);
                foreach (var answer in scale.Evidence)
                {
                    Bullet(card, m, answer, accent, 8.5f);
                }
            }
        });

    private static void ScaleTrack(IContainer c, int value, Color accent)
    {
        var position = Math.Clamp(value, 4, 96) / 100f;
        c.PaddingVertical(2).Height(10).Row(track =>
        {
            track.RelativeItem(position).AlignMiddle().Height(4).Background(Line);
            track.ConstantItem(10).CornerRadius(5).Background(accent);
            track.RelativeItem(1f - position).AlignMiddle().Height(4).Background(Line);
        });
    }

    // ---- subjects and free time ------------------------------------------------------------------------------------

    private static bool HasSubjects(PupilPassportPdfModel m)
        => m.SubjectGroups is { Count: > 0 }
           || m.G78SchoolLeukItems is { Count: > 0 }
           || (m.G78HobbyLeukItems ?? m.Likes) is { Count: > 0 }
           || m.G78BelangrijkItems is { Count: > 0 }
           || m.Dislikes.Count > 0;

    private static void SubjectsBody(IContainer c, PupilPassportPdfModel m) => c.Column(col =>
    {
        col.Spacing(Gap);
        SubjectsContent(col, m);
    });

    private static void SubjectsContent(ColumnDescriptor col, PupilPassportPdfModel m)
    {
        var cards = new List<Action<IContainer>>();
        AddList("LeerlingPassport.G78.Col.OpSchool", m.G78SchoolLeukItems, Gold);
        AddList("LeerlingPassport.G78.Col.VrijeTijd", m.G78HobbyLeukItems ?? m.Likes, Coral);
        AddList("LeerlingPassport.G78.Col.Belangrijk", m.G78BelangrijkItems, Teal);
        AddList("LeerlingPassport.G78.Col.Liever", m.Dislikes, Muted);
        if (cards.Count > 0)
        {
            SectionTitle(col, T(m, "LeerlingPassport.G78.Col.Leuk"));
            TwoColumns(col, cards);
        }

        var groups = m.SubjectGroups ?? [];
        TwoColumns(col, groups.Select(g => (Action<IContainer>)(x => SubjectGroupCard(x, m, g))).ToList());

        TalkPanel(col, m);

        void AddList(string titleKey, IReadOnlyList<string>? items, Color accent)
        {
            if (items is { Count: > 0 })
            {
                cards.Add(x => Card(x, accent, card =>
                {
                    CardTitle(card, T(m, titleKey));
                    foreach (var item in items.Take(8))
                    {
                        Bullet(card, m, item, accent, 10f);
                    }
                }));
            }
        }
    }

    /// <summary>The same lists as the subjects page, one line each, so they fit below the personality cards.</summary>
    private static void LikesCard(ColumnDescriptor col, PupilPassportPdfModel m)
    {
        if (!HasSubjects(m))
        {
            return;
        }

        col.Item().ShowEntire().Element(x => Card(x, Coral, card =>
        {
            CardTitle(card, T(m, "LeerlingPassport.G78.Col.Leuk"));
            Line(T(m, "LeerlingPassport.G78.Col.OpSchool"), m.G78SchoolLeukItems);
            Line(T(m, "LeerlingPassport.G78.Col.VrijeTijd"), m.G78HobbyLeukItems ?? m.Likes);
            Line(T(m, "LeerlingPassport.G78.Col.Belangrijk"), m.G78BelangrijkItems);
            Line(T(m, "LeerlingPassport.G78.Col.Liever"), m.Dislikes);
            foreach (var group in m.SubjectGroups ?? [])
            {
                Line(group.Title, group.Subjects.Select(s => s.Label).ToList());
            }

            void Line(string title, IReadOnlyList<string>? items)
            {
                if (items is { Count: > 0 })
                {
                    card.Item().Row(row =>
                    {
                        row.ConstantItem(105).Text(title).FontSize(9.5f).Bold();
                        row.RelativeItem().Text(Plain(m, string.Join(", ", items.Take(8)))).FontSize(9.5f);
                    });
                }
            }
        }));
    }

    private static IReadOnlyList<string> TalkQuestions(PupilPassportPdfModel m)
        => m.SubjectGroups is { Count: > 0 } groups ? groups[0].ConversationQuestions.Take(3).ToList() : [];

    private static void TalkPanel(ColumnDescriptor col, PupilPassportPdfModel m)
    {
        var talk = TalkQuestions(m);
        if (talk.Count == 0)
        {
            return;
        }

        col.Item().ShowEntire().Element(x => Panel(x, GoldSoft, LineGold, panel =>
        {
            CardTitle(panel, T(m, "LeerlingPassport.G78.Talk.Heading"));
            foreach (var question in talk)
            {
                Bullet(panel, m, question, Gold);
            }
        }));
    }

    private static void SubjectGroupCard(IContainer c, PupilPassportPdfModel m, PupilPassportSubjectGroup group)
        => Card(c, Sage, card =>
        {
            CardTitle(card, group.Title);
            if (!string.IsNullOrWhiteSpace(group.Intro))
            {
                card.Item().Text(group.Intro).FontSize(9f).FontColor(Muted);
            }

            foreach (var subject in group.Subjects.Take(6))
            {
                Bullet(card, m, subject.Label, Sage, 10f);
            }
        });

    // ---- competencies: the approved explanation per competency --------------------------------------------------------

    private static bool HasCompetencies(PupilPassportPdfModel m)
        => m.G78Portrait is { } p && p.Strengths.Count + p.Growth.Count + (p.OtherSkills?.Count ?? 0) > 0;

    private static void CompetenciesBody(IContainer c, PupilPassportPdfModel m) => c.Column(col =>
    {
        col.Spacing(8);
        var portrait = m.G78Portrait!;
        col.Item().Text(T(m, "LeerlingPassport.G78.Page.Competencies.Intro"));
        if (portrait.Strengths.Count > 0)
        {
            SectionTitle(col, T(m, portrait.Strengths.All(s => s.IsRelative)
                ? "LeerlingPassport.G78.Strengths.Relative"
                : "LeerlingPassport.G78.Strengths.Title"));
            if (portrait.OtherSkills is not null)
            {
                TwoColumns(col, portrait.Strengths.Select(card => (Action<IContainer>)(x => CompetencyCard(x, m, card, Gold))).ToList());
            }
            else
            {
                foreach (var card in portrait.Strengths)
                {
                    col.Item().ShowEntire().Element(x => CompetencyCard(x, m, card, Gold));
                }
            }
        }

        if (portrait.OtherSkills is { Count: > 0 } others)
        {
            SectionTitle(col, T(m, "LeerlingPassport.G78.Skills.Other"));
            TwoColumns(col, others.Select(card => (Action<IContainer>)(x => CompetencyCard(x, m, card, LineGold))).ToList());
        }

        if (portrait.Growth.Count > 0)
        {
            col.Item().ShowEntire().Column(block =>
            {
                block.Spacing(6);
                SectionTitle(block, T(m, "LeerlingPassport.G78.Growth.Title"));
                TwoColumns(block, portrait.Growth.Select(card => (Action<IContainer>)(x => CompetencyCard(x, m, card, Sage))).ToList());
            });
        }
    });

    private static void CompetencyCard(IContainer c, PupilPassportPdfModel m, PupilG78CompetencyCardDto card, Color accent)
        => Card(c, accent, col =>
        {
            col.Item().Text(text => Heading(text, card.Label, 13f));
            col.Item().Text(text =>
            {
                text.DefaultTextStyle(x => x.FontSize(9f).FontColor(Muted));
                text.Span(T(m, "LeerlingPassport.G78.Competency.WhatIs") + " ").Bold();
                text.Span(Plain(m, card.WhatIs));
            });
            col.Item().Text(Plain(m, card.Text)).FontSize(9.5f);
            Evidence(col, m, card.Evidence, accent);
            if (!string.IsNullOrWhiteSpace(card.WeeklyTip))
            {
                col.Item().PaddingTop(2).CornerRadius(6).Background(SageSoft).PaddingHorizontal(9).PaddingVertical(6).Text(text =>
                {
                    text.DefaultTextStyle(x => x.FontSize(9.5f));
                    text.Span(PupilG78CompetencyCopyCatalog.WeeklyTipLabel + ": ").Bold().FontColor(SageText);
                    text.Span(Plain(m, card.WeeklyTip));
                });
            }
        });

    // ---- jobs ------------------------------------------------------------------------------------------------------

    private static void JobsBody(IContainer c, PupilPassportPdfModel m) => c.Column(col =>
    {
        col.Spacing(8);
        var cards = m.OccupationCards.Take(PupilG78Portrait.ShownJobCount).ToList();
        col.Item().Text(T(m, "LeerlingPassport.G78.Page.Jobs.Intro"));
        var isOpen = cards.All(c => string.IsNullOrWhiteSpace(c.WhyFit) || c.WhyFit == PupilG78Portrait.OpenJobReason);
        SectionTitle(col, T(m, isOpen ? "LeerlingPassport.G78.Jobs.TitleOpen"
            : cards.Count == PupilG78Portrait.ShownJobCount ? "LeerlingPassport.G78.Jobs.Title" : "LeerlingPassport.G78.Jobs.TitleFew"));
        for (var i = 0; i < cards.Count; i++)
        {
            var card = cards[i];
            var jobKey = m.TopJobKeys?.ElementAtOrDefault(i);
            col.Item().ShowEntire().Element(x => JobCard(x, m, card, jobKey));
        }
    });

    private static void JobCard(IContainer c, PupilPassportPdfModel m, PupilPassportOccupationCard card, string? jobKey)
        => c.CornerRadius(Radius).Border(0.75f).BorderColor(Line).Background(Colors.White).Padding(7).Row(row =>
        {
            row.Spacing(11);
            row.ConstantItem(Mm(44)).Height(Mm(33)).CornerRadius(6).Element(frame =>
            {
                var photo = PupilPassportJobPhotos.TryGet(jobKey);
                if (photo is null)
                {
                    frame.Background(CoralSoft).AlignCenter().AlignMiddle().Width(Mm(14)).Height(Mm(14))
                        .Svg(PupilPassportG78BijlagenVisuals.JobEmojiGlyph(jobKey ?? "")).FitArea();
                    return;
                }

                frame.Image(photo).FitArea();
            });
            row.RelativeItem().AlignMiddle().Column(col =>
            {
                col.Spacing(3);
                var pill = IsEnglish(m)
                    ? card.DomainLabel
                    : m.G78Portrait?.Jobs.FirstOrDefault(j => string.Equals(j.JobKey, jobKey, StringComparison.OrdinalIgnoreCase))?.CategoryPill;
                pill = string.IsNullOrWhiteSpace(pill) ? card.DomainLabel : pill;
                col.Item().Row(title =>
                {
                    title.RelativeItem().AlignMiddle().Text(text => Heading(text, card.Title, 13f));
                    if (!string.IsNullOrWhiteSpace(pill))
                    {
                        title.AutoItem().AlignMiddle().Element(x => Tag(x, pill, TealSoft, Teal));
                    }
                });
                var tasks = !IsEnglish(m) && PupilG78JobDayB1Catalog.TryGet(jobKey, out var day) ? day.WatJeVaakDoet : [];
                if (tasks.Count > 0)
                {
                    col.Item().Text(text =>
                    {
                        text.DefaultTextStyle(x => x.FontSize(9f).FontColor(Muted));
                        text.Span(T(m, "LeerlingPassport.G78.Jobs.WhatYouDo") + ": ").Bold();
                        text.Span(string.Join(' ', tasks.Take(3)));
                    });
                }

                if (!string.IsNullOrWhiteSpace(card.WhyFit))
                {
                    col.Item().Text(Plain(m, card.WhyFit)).FontSize(9.5f);
                }
            });
        });

    // ---- place, values, dream job and conversation tips ---------------------------------------------------------------

    private static bool HasHome(PupilPassportPdfModel m)
        => m.G78Portrait is { } p && p.Places.Count + p.Values.Count + p.SchoolTips.Count + p.HomeTips.Count > 0
           || CultureSliders(m).Count > 0
           || !string.IsNullOrWhiteSpace(m.DreamJobTitle);

    private static void HomeBody(IContainer c, PupilPassportPdfModel m) => c.Column(col =>
    {
        col.Spacing(Gap);
        var places = m.G78Portrait?.Places ?? [];
        if (places.Count > 0)
        {
            SectionTitle(col, T(m, "LeerlingPassport.G78.Home.Place"));
            TwoColumns(col, places.Select(p => PlaceCard(p, Sage)).ToList());
        }
        else if (m.G78Portrait is { WorkPreferences: { Count: > 0 } preferences })
        {
            SectionTitle(col, T(m, "LeerlingPassport.G78.Home.Place"), T(m, "LeerlingPassport.G78.Page.Personality.Intro"));
            TwoColumns(col, preferences.Select((p, i) => (Action<IContainer>)(x => ScaleCard(
                x, m, IsEnglish(m) ? CultureSliders(m).ElementAtOrDefault(i)?.Label ?? p.Title : p.Title, p, Sage))).ToList());
        }
        else if (CultureSliders(m) is { Count: > 0 } sliders)
        {
            SectionTitle(col, T(m, "LeerlingPassport.G78.Home.Place"));
            TwoColumns(col, sliders.Select(s => (Action<IContainer>)(x => CultureSliderCard(x, s))).ToList());
        }

        if (m.G78Portrait is { Values.Count: > 0 } portrait)
        {
            SectionTitle(col, T(m, "LeerlingPassport.G78.Home.Values"));
            TwoColumns(col, portrait.Values.Select(v => PlaceCard(v, Teal)).ToList());
        }

        if (!string.IsNullOrWhiteSpace(m.DreamJobTitle))
        {
            col.Item().ShowEntire().Element(x => DreamCard(x, m, m.DreamJobTitle.Trim()));
        }

        var tips = new List<Action<IContainer>>();
        AddTips("LeerlingPassport.G78.Talk.School", m.G78Portrait?.SchoolTips);
        AddTips("LeerlingPassport.G78.Talk.Home", m.G78Portrait?.HomeTips);
        if (tips.Count > 0)
        {
            SectionTitle(col, T(m, "LeerlingPassport.G78.Talk.Heading"));
            TwoColumns(col, tips);
        }

        Action<IContainer> PlaceCard(PupilG78PlaceDto place, Color accent) => x => Card(x, accent, card =>
        {
            CardTitle(card, place.Title);
            card.Item().Text(Plain(m, place.Text)).FontSize(9.5f);
        });

        void AddTips(string titleKey, IReadOnlyList<string>? items)
        {
            if (items is { Count: > 0 })
            {
                tips.Add(x => Panel(x, GoldSoft, LineGold, panel =>
                {
                    CardTitle(panel, T(m, titleKey));
                    foreach (var item in items)
                    {
                        Bullet(panel, m, item, Gold);
                    }
                }));
            }
        }
    });

    private static IReadOnlyList<PupilPassportCultureSlider> CultureSliders(PupilPassportPdfModel m)
        => m.G78MeasuresCulture ? m.CultureSliders ?? [] : [];

    private static void CultureSliderCard(IContainer c, PupilPassportCultureSlider slider)
        => Card(c, Sage, card =>
        {
            CardTitle(card, slider.Label);
            card.Item().Element(x => ScaleTrack(x, slider.Position, Sage));
            var ends = slider.Label.Split([" of ", " or "], 2, StringSplitOptions.TrimEntries);
            if (ends.Length == 2)
            {
                card.Item().Row(row =>
                {
                    row.RelativeItem().Text(ends[0].ToLowerInvariant()).FontSize(8.5f).FontColor(Muted);
                    row.RelativeItem().AlignRight().Text(ends[1].ToLowerInvariant()).FontSize(8.5f).FontColor(Muted);
                });
            }
        });

    private static void DreamCard(IContainer c, PupilPassportPdfModel m, string title)
        => Card(c, Coral, card =>
        {
            CardTitle(card, string.Format(CultureInfo.InvariantCulture, T(m, "LeerlingPassport.G78.Dream.Heading"), title));
            var steps = m.RouteSteps.Take(5).ToList();
            if (steps.Count > 0)
            {
                card.Item().Text(T(m, "LeerlingPassport.G78.Dream.Sub")).FontSize(9f).FontColor(Muted);
                card.Item().PaddingVertical(3).Row(row =>
                {
                    row.Spacing(6);
                    for (var i = 0; i < steps.Count; i++)
                    {
                        var step = steps[i];
                        var badge = i == 0
                            ? T(m, "LeerlingPassport.G78.Route.Now")
                            : step.IsGoal
                                ? T(m, "LeerlingPassport.G78.Route.Goal")
                                : i.ToString(CultureInfo.InvariantCulture);
                        row.RelativeItem().Column(cell =>
                        {
                            if (steps.Count > 1)
                            {
                                cell.Item().AlignLeft().Element(x => Tag(
                                    x,
                                    badge,
                                    step.IsGoal ? CoralSoft : GoldSoft,
                                    step.IsGoal ? CoralText : GoldText));
                            }

                            cell.Item().PaddingTop(2).Text(Plain(m, step.Title)).FontSize(9f).Bold().FontColor(Navy).LineHeight(1.2f);
                            if (!string.IsNullOrWhiteSpace(step.Detail))
                            {
                                cell.Item().Text(Plain(m, step.Detail)).FontSize(8.5f).FontColor(Muted).LineHeight(1.2f);
                            }
                        });
                    }
                });
            }

            card.Item().Text(T(m, "LeerlingPassport.G78.Dream.Question")).FontSize(9.5f);
        });

    // ---- closing page -------------------------------------------------------------------------------------------------

    private static void UsageBody(IContainer c, PupilPassportPdfModel m) => c.Column(col =>
    {
        col.Spacing(Gap);
        TwoColumns(col, new[] { ("Moment", Gold), ("Talk", Coral), ("NoTest", Teal), ("Own", Sage) }
            .Select(x => (Action<IContainer>)(box => Card(box, x.Item2, card =>
            {
                CardTitle(card, T(m, $"LeerlingPassport.G78.About.{x.Item1}.Title"));
                card.Item().Text(T(m, $"LeerlingPassport.G78.About.{x.Item1}")).FontSize(9.5f);
            })))
            .ToList());

        TwoColumns(col, [
            x => Audience(x, "Parents", m.UsageParentTips ?? []),
            x => Audience(x, "Teachers", m.UsageTeacherTips ?? [])
        ]);

        WriteBlock("Student", 3);
        WriteBlock("Parent", 2);
        WriteBlock("Together", 2);

        void Audience(IContainer box, string who, IReadOnlyList<string> tips) => Panel(box, GoldSoft, LineGold, panel =>
        {
            panel.Item().Text(T(m, $"LeerlingPassport.G78.Usage.{who}.Tag")).FontSize(7.5f).Bold().FontColor(GoldText).LetterSpacing(0.05f);
            CardTitle(panel, T(m, $"LeerlingPassport.G78.Usage.{who}.Heading"));
            foreach (var tip in tips)
            {
                Bullet(panel, m, tip, Gold);
            }
        });

        void WriteBlock(string who, int lines) => col.Item().ShowEntire().Column(block =>
        {
            block.Item().Text(text => Heading(text, T(m, $"LeerlingPassport.G78.Write.{who}"), 12f));
            block.Item().Text(T(m, $"LeerlingPassport.G78.Write.{who}.Sub")).FontSize(8.5f).FontColor(Muted);
            for (var i = 0; i < lines; i++)
            {
                block.Item().Height(Mm(8)).BorderBottom(0.75f).BorderColor(LineGold);
            }
        });
    });
}
