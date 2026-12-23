using System.Text.RegularExpressions;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Scholen.Passport;
using QuestPDF.Infrastructure;
using UglyToad.PdfPig;

namespace Jobsy.Tests.Scholen;

/// <summary>Content and page order of the groep 7/8 passport PDF (herontwerp-blauwdruk §2.2 B).</summary>
public sealed class PupilPassportG78BlueprintTests
{
    static PupilPassportG78BlueprintTests() => QuestPDF.Settings.License = LicenseType.Community;

    [Fact]
    public void Passport_follows_the_blueprint_page_order()
    {
        var pages = Pages(Model(PupilG78V3PortraitFixtures.Mockup()));

        Assert.Equal(7, pages.Count);
        string[] titles =
        [
            "Dit ben jij", "Waar jij energie van krijgt", "Wat ik leuk vind en belangrijk vind", "Jouw vaardigheden",
            "Beroepen om eens te bekijken", "Hier voel je je thuis", "Hoe werkt jouw Lobsy Paspoort?",
        ];
        for (var i = 0; i < titles.Length; i++)
        {
            Assert.Contains(Squeeze(titles[i]), pages[i], StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Passport_prints_the_full_explanation_per_competency()
    {
        var model = Model(PupilG78V3PortraitFixtures.Mockup());
        var text = string.Concat(Pages(model));
        var portrait = model.G78Portrait!;

        Assert.NotEmpty(portrait.Strengths);
        Assert.NotEmpty(portrait.Growth);
        foreach (var card in portrait.Strengths.Concat(portrait.Growth))
        {
            Assert.Contains(Squeeze(card.WhatIs), text, StringComparison.Ordinal);
            Assert.Contains(Squeeze(card.Text), text, StringComparison.Ordinal);
            Assert.All(card.Evidence, e => Assert.Contains(Squeeze(e), text, StringComparison.Ordinal));
        }

        Assert.All(portrait.Growth, g => Assert.Contains(Squeeze($"Oefentip voor deze week: {g.WeeklyTip}"), text, StringComparison.Ordinal));
    }

    [Fact]
    public void Passport_shows_the_four_jobs_of_the_page_with_photo_and_reason()
    {
        var model = Model(PupilG78V3PortraitFixtures.Mockup());
        using var doc = PdfDocument.Open(new PupilPassportPdfService().Render(model));
        var page = doc.GetPages().Single(p => Squeeze(p.Text).Contains(Squeeze("4 banen die bij jou passen"), StringComparison.Ordinal));

        Assert.Equal(4, page.GetImages().Count());
        Assert.All(model.G78Portrait!.Jobs.Take(4), job =>
        {
            Assert.Contains(Squeeze(job.Title), Squeeze(page.Text), StringComparison.Ordinal);
            Assert.Contains(Squeeze(job.Reason), Squeeze(page.Text), StringComparison.Ordinal);
        });
    }

    [Fact]
    public void Passport_says_honestly_what_it_is()
    {
        var text = string.Concat(Pages(Model(PupilG78V3PortraitFixtures.Mockup())));

        Assert.Contains(Squeeze("Dit is geen test van een psycholoog en ook geen schooladvies."), text, StringComparison.Ordinal);
        Assert.Contains(Squeeze("De vragen zijn niet officieel gekeurd."), text, StringComparison.Ordinal);
        Assert.Contains(Squeeze("Niemand mag alleen met dit paspoort iets over jou beslissen."), text, StringComparison.Ordinal);
        Assert.Contains(Squeeze("Een start voor een gesprek"), text, StringComparison.Ordinal);
        Assert.Contains(Squeeze("Het is geen cijfer en het ligt niet vast."), text, StringComparison.Ordinal);
        Assert.DoesNotMatch("(?i)cotan|gevalideerd|psychologische|selectietest|instrument|reflectie|momentopname", text);
        Assert.Contains(Squeeze("ouders of verzorgers"), text, StringComparison.Ordinal);
        Assert.DoesNotContain("jeouders", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("%", text, StringComparison.Ordinal);
        Assert.DoesNotMatch(@"\d/(10|5|100)\b", text);
    }

    [Fact]
    public void Passport_leaves_out_sections_without_answers()
    {
        var pages = Pages(Model(PupilG78V3PortraitFixtures.EverythingEven()));
        var text = string.Concat(pages);

        Assert.Equal(5, pages.Count);
        Assert.DoesNotContain(Squeeze("Jouw vaardigheden"), text, StringComparison.Ordinal);
        Assert.DoesNotContain(Squeeze("Hier ben je sterk in"), text, StringComparison.Ordinal);
        Assert.DoesNotContain(Squeeze("Hier kun je nog in groeien"), text, StringComparison.Ordinal);
        Assert.DoesNotContain(Squeeze("die bij jou passen"), text, StringComparison.Ordinal);
        Assert.Contains(Squeeze("Banen om te ontdekken"), text, StringComparison.Ordinal);
    }

    [Fact]
    public void Dream_card_only_announces_a_route_when_there_is_one()
    {
        var pupil = PupilG78V3PortraitFixtures.Mockup();
        pupil.Result.DreamJobKey = "kok";
        var model = Model(pupil);
        var route = Squeeze(PupilPassportCopy.Get("LeerlingPassport.G78.Dream.Sub"));

        Assert.NotEmpty(model.RouteSteps);
        Assert.Contains(route, string.Concat(Pages(model)), StringComparison.Ordinal);
        var without = string.Concat(Pages(model with { RouteSteps = [] }));
        Assert.Contains(Squeeze("Mijn droombaan"), without, StringComparison.Ordinal);
        Assert.DoesNotContain(route, without, StringComparison.Ordinal);
    }

    /// <summary>Copied, searched and read-aloud text must be the printed words, also in the display font.</summary>
    [Fact]
    public void Passport_uses_the_page_fonts_and_keeps_text_readable()
    {
        using var doc = PdfDocument.Open(new PupilPassportPdfService().Render(Model(PupilG78V3PortraitFixtures.Mockup())));
        var letters = doc.GetPages().SelectMany(p => p.Letters).ToList();

        Assert.DoesNotContain(letters, l => string.IsNullOrEmpty(l.Value) || l.Value == "\0");
        Assert.All(
            letters.Select(l => l.FontName ?? "").Distinct(),
            f => Assert.Matches("NunitoSans|Fraunces", f));
    }

    private static PupilPassportPdfModel Model((PupilResult Result, PupilProgress Progress) pupil)
        => new PupilPassportPdfModelBuilder(new PupilStoryRenderer()).Build(
            new PupilCode { Id = pupil.Result.PupilCodeId, Status = PupilCodeStatus.Completed, Result = pupil.Result, Progress = pupil.Progress },
            new SchoolClass { Name = "8B", Level = SchoolLevel.Groep78, Year = 8, QuestionSet = PupilQuestionSet.Groep78 },
            "Demo OBS",
            "28A-Z7K",
            null);

    private static List<string> Pages(PupilPassportPdfModel model)
    {
        using var doc = PdfDocument.Open(new PupilPassportPdfService().Render(model));
        return [.. doc.GetPages().Select(p => Squeeze(p.Text))];
    }

    /// <summary>Line breaks in a PDF carry no space, so texts are compared without white space.</summary>
    private static string Squeeze(string text) => Regex.Replace(text, @"\s+", "");
}
