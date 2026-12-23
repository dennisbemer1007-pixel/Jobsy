using System.Text.RegularExpressions;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Infrastructure.Scholen.Passport;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Web.Scholen;
using UglyToad.PdfPig;

namespace Jobsy.Tests.Scholen;

/// <summary>Kinds of work are explained by answers that are about that work, and every job is complete on screen and on paper.</summary>
public sealed class PupilG78V4CareerContentTests
{
    private const int Machines = 9439;

    /// <summary>Which activities may explain which kind of work. Read next to the question bank when an item or sector changes.</summary>
    private static readonly Dictionary<string, int[]> FittingActivities = new(StringComparer.Ordinal)
    {
        ["techniek-maken"] = [9421, 9427, Machines],
        ["exact-wetenschap"] = [9422, 9428, 9440],
        ["creatief-design"] = [9423, 9429, 9441],
        ["taal-verhalen"] = [9435, 9440, 9443],
        ["zorg-mensen"] = [9424, 9430, 9442],
        ["natuur-buiten"] = [9433],
        ["sport-bewegen"] = [9436],
        ["handel-organiseren"] = [9425, 9426, 9432, 9438],
        ["media-digital"] = [9429, 9434],
        ["dieren-leven"] = [9433],
        ["veiligheid-hulp"] = [9430, 9437, 9442],
        ["ondernemen-leiden"] = [9425, 9431, 9437, 9443],
    };

    [Fact]
    public void Every_kind_of_work_only_uses_activities_that_fit_it()
    {
        Assert.Equal(FittingActivities.Keys.Order(), PupilG78V4Career.Sectors.Select(s => s.Key).Order());
        Assert.All(PupilG78V4Career.Sectors, s =>
        {
            Assert.NotEmpty(s.InterestItems);
            Assert.Subset(FittingActivities[s.Key].ToHashSet(), s.InterestItems.ToHashSet());
        });
    }

    [Fact]
    public void A_pupil_who_only_likes_machines_never_gets_them_as_a_reason_for_nature()
    {
        var answers = PupilG78V4Fixtures.Raw(2);
        answers[Machines] = 5;
        var profile = PupilG78V4Profile.FromAnswers(answers);

        Assert.Contains(PupilG78V4Career.TopSectors(profile), s => s.Key == "techniek-maken" && s.EvidenceItemIds.Contains(Machines));
        Assert.All(PupilG78V4Career.Jobs.Where(j => j.SectorKey is "natuur-buiten" or "dieren-leven"), j =>
            Assert.DoesNotContain(Machines, PupilG78V4Career.ForJob(profile, j.Key)!.EvidenceItemIds));
    }

    [Fact]
    public void Reasons_never_quote_an_activity_from_other_work()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(1500))
        {
            var profile = PupilG78V4Profile.FromAnswers(answers);
            Assert.All(PupilG78V4Career.TopSectors(profile), s => AssertFits(s, FittingActivities[s.Key]));
            Assert.All(PupilG78V4Career.TopJobs(profile), j => AssertFits(j, PupilG78V4Career.Jobs.Single(t => t.Key == j.Key).InterestItems));
        }

        static void AssertFits(PupilG78V4CareerMatch match, IReadOnlyList<int> allowed)
        {
            var activities = match.EvidenceItemIds.Where(id => PupilG78V4Dimensions.Interests.Contains(PupilG78V4Profile.Question(id).Category));
            Assert.All(activities, id => Assert.True(allowed.Contains(id), $"{match.Key} is explained by {id}"));
            if (match.SectorKey is "natuur-buiten" or "dieren-leven")
            {
                Assert.DoesNotMatch("machine|voertuig|techniek", match.Reason);
            }
        }
    }

    [Fact]
    public void Every_job_has_everything_a_job_card_shows()
    {
        var profile = PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Raw(4));
        Assert.Equal(PupilG78JobProfileCatalog.All.Select(j => j.JobKey).Order(), PupilG78V4Career.Jobs.Select(j => j.Key).Order());
        Assert.All(PupilG78V4Career.Jobs, job =>
        {
            var title = PupilPassportLocalizedCopy.JobTitle(job.Key, "nl");
            Assert.False(string.IsNullOrWhiteSpace(title) || title == job.Key, job.Key);
            Assert.False(string.IsNullOrWhiteSpace(PupilG78JobProfileCatalog.TryGet(job.Key)!.Pill), job.Key);
            Assert.Contains(PupilG78V4Career.Sectors, s => s.Key == job.SectorKey);
            Assert.NotEmpty(job.InterestItems);
            Assert.NotEmpty(job.Competencies);
            Assert.NotEmpty(job.Environment);
            Assert.False(string.IsNullOrWhiteSpace(PupilG78V4Career.ForJob(profile, job.Key)!.Reason), job.Key);
            Assert.NotNull(PupilPassportJobPhotos.TryGet(job.Key));

            Assert.True(PupilG78JobDayB1Catalog.TryGet(job.Key, out var day), $"{job.Key} has no \"Wat je vaak doet\"");
            Assert.Equal(3, day.WatJeVaakDoet.Count);
            Assert.Equal(5, day.Dag.Count);
            Assert.All(day.WatJeVaakDoet, t => Assert.Matches(@"^[A-Z][^%!]+\.$", t));
            Assert.All(day.WatJeVaakDoet.Concat(day.Dag.Select(d => d.Tekst)), t =>
                Assert.All(Regex.Split(t, @"(?<=[.!?:])\s"), s => Assert.InRange(s.Split(' ').Length, 1, 15)));
        });
    }

    [Fact]
    public void Page_pdf_and_page_for_home_show_the_same_four_jobs()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(6).Append(PupilG78V4Fixtures.Maker()).Append(PupilG78V4Fixtures.QuietHelper()).TakeLast(8))
        {
            var (result, progress) = PupilG78V4Fixtures.Completed(answers);
            var portrait = PupilG78Portrait.Build(result, progress);
            var shown = portrait.Jobs.Take(4).ToList();
            var hidden = portrait.Jobs[4];

            var html = Page(result, progress, portrait);
            Assert.Equal(shown.Select(j => j.JobKey), Regex.Matches(html, "data-testid=\"ll-g78-result-job\" data-job=\"([^\"]+)\"").Select(m => m.Groups[1].Value));

            var model = Passport(result, progress);
            Assert.Equal(shown.Select(j => j.Title), PupilPassportWebMapper.ToGroep78Web(model, enabled: true).OccupationCards!.Select(c => c.Title));

            using var doc = PdfDocument.Open(new PupilPassportPdfService().Render(model));
            var page = doc.GetPages().Single(p => Squeeze(p.Text).Contains(Squeeze("Beroepen om eens te bekijken"), StringComparison.Ordinal) && p.Number > 1);
            var text = Squeeze(page.Text);
            Assert.Equal(4, page.GetImages().Count());
            Assert.Equal(4, Regex.Count(text, Squeeze("Wat je vaak doet:")));
            var positions = shown.Select(j => text.IndexOf(Squeeze(j.Title), StringComparison.Ordinal)).ToList();
            Assert.All(positions, p => Assert.True(p >= 0));
            Assert.Equal(positions.Order(), positions);
            Assert.All(shown, j => Assert.Contains(Squeeze(j.Reason), text, StringComparison.Ordinal));
            Assert.True(PupilG78JobDayB1Catalog.TryGet(hidden.JobKey, out var day));
            Assert.DoesNotContain(Squeeze(string.Join(' ', day.WatJeVaakDoet)), text, StringComparison.Ordinal);
        }
    }

    private static string Squeeze(string text) => Regex.Replace(text, @"\s+", "");

    private static string Page(PupilResult result, PupilProgress progress, PupilG78PortraitDto portrait)
        => PupilDitBenJijSsrHtml.BuildBody(
            new PupilResultPageDto(
                "8A", "DEMO-CODE", "Demo OBS", new PupilStoryRenderer().Render(result, progress, "nl"), [], [], null, null,
                QuestionSet: PupilQuestionSet.Groep78, G78Portrait: portrait),
            G78ContrastScreenshotHarness.NlCulture(),
            groep78: true,
            "koraalrif",
            new PupilQuestionSetRegistry(),
            passportV2: true,
            "/leerling/pdf");

    private static PupilPassportPdfModel Passport(PupilResult result, PupilProgress progress)
        => new PupilPassportPdfModelBuilder(new PupilStoryRenderer()).Build(
            new PupilCode { Id = result.PupilCodeId, Status = PupilCodeStatus.Completed, Result = result, Progress = progress },
            new SchoolClass { Name = "8A", Level = SchoolLevel.Groep78, Year = 8, QuestionSet = PupilQuestionSet.Groep78 },
            "Demo OBS",
            "28A-Z7K",
            null);
}
