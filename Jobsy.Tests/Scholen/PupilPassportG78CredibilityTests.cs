using System.Text;
using System.Text.RegularExpressions;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Infrastructure.Scholen.Passport;
using QuestPDF.Infrastructure;
using UglyToad.PdfPig;

namespace Jobsy.Tests.Scholen;

public sealed class PupilPassportG78CredibilityTests
{
    static PupilPassportG78CredibilityTests()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    [Fact]
    public void G78v3_passport_model_meets_credibility_invariants()
    {
        var (result, progress, cls) = PupilG78V3PassportFixtures.CompletedModerateProfile();
        var builder = new PupilPassportPdfModelBuilder(new PupilStoryRenderer());
        var code = new PupilCode
        {
            Id = result.PupilCodeId,
            Status = PupilCodeStatus.Completed,
            Result = result,
            Progress = progress,
        };

        var model = builder.Build(code, cls, "Demo OBS", "28V-3K", null);
        Assert.False(model.G78MeasuresCulture);
        Assert.Null(model.CultureSliders);

        var overlaps = PupilG78PassportCompetencySections.FindStrengthGrowthLabelOverlaps(
            model.Strengths,
            model.G78GrowthItems ?? []);
        Assert.Empty(overlaps);

        Assert.NotNull(model.OccupationCards);
        Assert.InRange(model.OccupationCards.Count, 1, 5);
        Assert.NotNull(model.TopJobKeys);
        Assert.NotEmpty(model.TopJobKeys);

        Assert.NotNull(model.BeroepssoortRanks);
        Assert.InRange(model.BeroepssoortRanks!.Count, 3, 4);
        Assert.All(model.BeroepssoortRanks, b => Assert.False(string.IsNullOrWhiteSpace(b.Omdat)));

        Assert.DoesNotContain(model.DnaTiles, t =>
            t.Label.Contains("thuis", StringComparison.OrdinalIgnoreCase)
            && t.Value.Contains("Hier weet ik nog niet genoeg", StringComparison.Ordinal));
    }

    [Fact]
    public void G78v3_passport_pdf_has_jobs_sectors_and_no_culture_ghost_copy()
    {
        var (result, progress, cls) = PupilG78V3PassportFixtures.CompletedModerateProfile();
        var builder = new PupilPassportPdfModelBuilder(new PupilStoryRenderer());
        var code = new PupilCode
        {
            Id = result.PupilCodeId,
            Status = PupilCodeStatus.Completed,
            Result = result,
            Progress = progress,
        };
        var model = builder.Build(code, cls, "Demo OBS", "28V-3K", null);
        var pdf = new PupilPassportPdfService().Render(model);
        using var doc = PdfDocument.Open(pdf);
        var text = string.Join('\n', doc.GetPages().Select(p => p.Text));

        Assert.Contains("5 banen die bij jou passen", text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Soorten werk die bij jou passen", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Nog geen werkomgeving-antwoorden", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Hier weet ik nog niet genoeg over", text, StringComparison.Ordinal);
        Assert.DoesNotContain("%", text, StringComparison.Ordinal);
        Assert.False(Regex.IsMatch(text, @"\bje ouders\b", RegexOptions.IgnoreCase));
        Assert.Contains("thuis", text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void G78v3_top_job_matches_fill_when_threshold_filters_all_strong_profiles()
    {
        var (result, progress, _) = PupilG78V3PassportFixtures.CompletedModerateProfile();
        var vak = PupilVakScores.Parse(progress.VakScoresJson);
        var matches = PupilG78CareerScoring.TopJobMatches(result, progress, vak, maxCount: 5);
        Assert.NotEmpty(matches);
        Assert.True(matches.Count >= 4);
    }

    [Theory]
    [MemberData(nameof(LegacyG78Fixtures))]
    public void Legacy_g78_passport_strength_growth_labels_never_overlap((PupilResult Result, PupilProgress Progress) fixture)
    {
        var cls = new SchoolClass
        {
            Name = "8B",
            Level = Core.Enums.SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = Core.Enums.PupilQuestionSet.Groep78,
        };
        var builder = new PupilPassportPdfModelBuilder(new PupilStoryRenderer());
        var code = new PupilCode
        {
            Id = fixture.Result.PupilCodeId,
            Status = PupilCodeStatus.Completed,
            Result = fixture.Result,
            Progress = fixture.Progress,
        };
        var model = builder.Build(code, cls, "Demo OBS", "28A-Z7K", null);
        var overlaps = PupilG78PassportCompetencySections.FindStrengthGrowthLabelOverlaps(
            model.Strengths,
            model.G78GrowthItems ?? []);
        Assert.True(overlaps.Count == 0, string.Join(", ", overlaps));
    }

    public static IEnumerable<object[]> LegacyG78Fixtures() =>
    [
        [PupilG78RealisticFixtures.HelpsOthers()],
        [PupilG78RealisticFixtures.LeadsGroup()],
        [PupilG78RealisticFixtures.Maker()],
    ];
}
