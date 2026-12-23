using System.Text.RegularExpressions;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Scholen.Passport;
using UglyToad.PdfPig;

namespace Jobsy.Tests.Scholen;

public sealed class PrimaryGroupLabelTests
{
    [Theory]
    [InlineData("Groep 8A", 7, "Groep 8A", 8)]
    [InlineData("Groep 8A", 8, "Groep 8A", 8)]
    [InlineData("8A", 7, "Groep 8A", 8)]
    [InlineData("8", 8, "Groep 8", 8)]
    [InlineData("groep 7", 8, "Groep 7", 7)]
    [InlineData("Gr. 7B", 8, "Groep 7B", 7)]
    [InlineData(" Groep  8 blauw ", 7, "Groep 8 blauw", 8)]
    [InlineData("Groep 7/8", 7, "Groep 7/8", 7)]
    [InlineData("7-8", 8, "Groep 7-8", 8)]
    [InlineData("Dolfijnen", 8, "Groep 8 · Dolfijnen", 8)]
    [InlineData("2028", 7, "Groep 7 · 2028", 7)]
    [InlineData("80 kids", 7, "Groep 7 · 80 kids", 7)]
    [InlineData("", 7, "Groep 7", 7)]
    [InlineData(null, 8, "Groep 8", 8)]
    public void Class_gets_one_label_without_contradiction(string? name, int year, string label, int group)
    {
        Assert.Equal(label, PrimaryGroupLabel.For(name, year, english: false));
        Assert.Equal(label.Replace("Groep", "Group", StringComparison.Ordinal), PrimaryGroupLabel.For(name, year, english: true));
        Assert.Equal(group, PrimaryGroupLabel.GroupOf(name, year));
    }

    [Theory]
    [InlineData("Groep 8A", 7, "Groep 8A", "Groep 7")]
    [InlineData("8A", 8, "Groep 8A", "Groep 7")]
    [InlineData("Groep 7", 7, "Groep 7", "Groep 8")]
    public void Passport_pdf_shows_the_same_group_everywhere(string name, int year, string label, string other)
    {
        var model = Passport(name, year, SchoolLevel.Groep78, PupilQuestionSet.Groep78);
        Assert.Equal(label, model.ClassLabel);

        using var doc = PdfDocument.Open(new PupilPassportPdfService().Render(model));
        var pages = doc.GetPages().Select(p => Regex.Replace(p.Text, @"\s+", "")).ToList();
        var header = label.Replace(" ", "", StringComparison.Ordinal);
        Assert.Contains($"Groep{header}", pages[0], StringComparison.Ordinal);
        Assert.Contains($"{header}·december2026", pages[0], StringComparison.Ordinal);
        Assert.All(pages, p =>
        {
            Assert.DoesNotContain(other.Replace(" ", "", StringComparison.Ordinal), p, StringComparison.Ordinal);
            Assert.DoesNotMatch(@"Groep\d\w?·Groep", p);
        });
    }

    [Fact]
    public void Dream_route_starts_in_the_group_of_the_class_name()
        => Assert.Equal(
            PupilDreamJobRoutes.NowLabel(new PupilClassContext(SchoolLevel.Groep78, 8, PupilQuestionSet.Groep78)),
            PupilDreamJobRoutes.NowLabel(PupilClassContext.From(Class("Groep 8A", 7, SchoolLevel.Groep78, PupilQuestionSet.Groep78))));

    [Fact]
    public void Secondary_school_keeps_the_chosen_year()
        => Assert.Equal(2, PupilClassContext.From(Class("7H", 2, SchoolLevel.Havo, PupilQuestionSet.Vo)).Year);

    private static SchoolClass Class(string name, int year, SchoolLevel level, PupilQuestionSet set)
        => new() { Name = name, Level = level, Year = year, QuestionSet = set };

    private static PupilPassportPdfModel Passport(string name, int year, SchoolLevel level, PupilQuestionSet set)
    {
        var (result, progress) = PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Maker());
        return new PupilPassportPdfModelBuilder(new PupilStoryRenderer()).Build(
            new PupilCode { Id = result.PupilCodeId, Status = PupilCodeStatus.Completed, Result = result, Progress = progress },
            Class(name, year, level, set),
            "Demo OBS",
            "28A-Z7K",
            null);
    }
}
