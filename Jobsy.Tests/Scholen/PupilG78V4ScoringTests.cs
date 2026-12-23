using System.Text.Json;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Web.Scholen;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78V4ScoringTests
{
    [Fact]
    public void Reverse_items_count_as_six_minus_the_answer()
    {
        // Openheid: 9401 and 9411 plain, 9406 and 9416 reverse.
        var profile = PupilG78V4Profile.FromAnswers(new Dictionary<int, int> { [9401] = 5, [9411] = 4, [9406] = 1, [9416] = 2 });
        Assert.Equal(4.5, profile.Mean(D.Openheid));

        var same = PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Raw(5));
        Assert.All(D.Personality, d => Assert.Equal(3.0, same.Mean(d)));
    }

    [Fact]
    public void Interests_are_normative_so_a_pupil_can_have_real_peaks()
    {
        var answers = PupilG78V4Fixtures.Answers(3);
        SetInterest('R', 5, 5, 5, 4);
        SetInterest('C', 2, 2, 2, 1);
        var profile = PupilG78V4Profile.FromAnswers(answers);
        Assert.Equal(4.75, profile.Mean(CareerTestCatalog.Realistic));
        Assert.Equal(1.75, profile.Mean(CareerTestCatalog.Conventional));
        Assert.All(
            new[] { CareerTestCatalog.Investigative, CareerTestCatalog.Artistic, CareerTestCatalog.Social, CareerTestCatalog.Enterprising },
            d => Assert.Equal(3.0, profile.Mean(d)));

        void SetInterest(char letter, params int[] values)
        {
            foreach (var (id, value) in PupilG78V4Profile.ItemIds(D.InterestFor(letter)).Zip(values))
            {
                answers[id] = value;
            }
        }
    }

    [Fact]
    public void Each_construct_depends_only_on_its_own_answers()
    {
        var before = PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Answers(3));
        foreach (var changed in PupilG78V4Fixtures.AllDimensions)
        {
            var after = PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Answers(3, (changed, 5)));
            Assert.Equal(5.0, after.Mean(changed));
            Assert.All(
                PupilG78V4Fixtures.AllDimensions.Where(d => d != changed),
                d => Assert.Equal(before.Mean(d), after.Mean(d)));
        }
    }

    [Fact]
    public void Competencies_are_measured_and_not_relabelled_big_five()
    {
        var (result, _) = PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Answers(
            1, D.Competencies.Select(c => (c, 5)).ToArray()));
        Assert.All(Scores(result.PersonalityScoresJson), s => Assert.Equal(0, s.Value));
        Assert.All(Scores(result.CompetenceScoresJson), s => Assert.Equal(100, s.Value));
        Assert.Equal(D.Competencies, Scores(result.CompetenceScoresJson).Keys);
    }

    [Fact]
    public void Work_environment_is_never_null()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(200))
        {
            var (result, _) = PupilG78V4Fixtures.Completed(answers);
            Assert.Equal(D.Environment, Scores(result.CultureScoresJson).Keys);
            Assert.False(string.IsNullOrWhiteSpace(result.TopCulture));
        }
    }

    [Theory]
    [InlineData(1, "EnvSamen")]
    [InlineData(5, "EnvZelfstandig")]
    [InlineData(3, "EnvMix")]
    public void Top_workplace_is_the_side_the_pupil_chose(int score, string expected)
        => Assert.Equal(expected, PupilG78V4ResultScores.TopWorkplace(
            PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Answers(3, (D.EnvSamenVsAlleen, score)))));

    [Theory]
    [InlineData(7 / 3.0, PupilG78V4Band.Left)]
    [InlineData(8 / 3.0, PupilG78V4Band.Mix)]
    [InlineData(10 / 3.0, PupilG78V4Band.Mix)]
    [InlineData(11 / 3.0, PupilG78V4Band.Right)]
    public void Work_environment_bands_follow_the_blueprint(double mean, PupilG78V4Band expected)
        => Assert.Equal(expected, PupilG78V4Selection.Band(mean));

    [Fact]
    public void Stored_scores_give_back_exactly_the_same_means()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(200))
        {
            var (result, progress) = PupilG78V4Fixtures.Completed(answers);
            var live = PupilG78V4Profile.From(result, progress);
            var stored = PupilG78V4Profile.From(result, progress: null);
            Assert.All(PupilG78V4Fixtures.AllDimensions, d => Assert.Equal(live.Mean(d)!.Value, stored.Mean(d)!.Value, precision: 10));
        }
    }

    [Fact]
    public void Strengths_and_growth_never_share_a_competency()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(5000))
        {
            var selection = PupilG78V4Selection.From(PupilG78V4Profile.FromAnswers(answers));
            Assert.Empty(selection.Strengths.Select(s => s.Code).Intersect(selection.Growth.Select(g => g.Code)));
            Assert.InRange(selection.Strengths.Count, 2, 3);
            Assert.InRange(selection.Growth.Count, 1, 2);
        }
    }

    [Fact]
    public void Strengths_are_clear_from_375_and_growth_stops_at_325()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(1000))
        {
            var profile = PupilG78V4Profile.FromAnswers(answers);
            var selection = PupilG78V4Selection.From(profile);
            Assert.All(selection.Strengths, s => Assert.Equal(profile.Mean(s.Code) >= 3.75, s.IsClear));
            Assert.All(selection.Growth, g => Assert.Equal(profile.Mean(g.Code) > 3.25, g.IsStretch));
        }
    }

    [Fact]
    public void Every_report_is_grounded_and_free_of_contradictions()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(3000))
        {
            Assert.Empty(PupilG78V4Coherence.Lint(PupilG78V4Report.Build(PupilG78V4Profile.FromAnswers(answers))));
        }
    }

    [Fact]
    public void Lint_reports_a_line_without_evidence()
    {
        var report = PupilG78V4Report.Build(PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Maker()));
        var broken = report with { Story = [.. report.Story, new PupilG78V4Line(1, "Je bent kampioen dammen.", [])] };
        Assert.Contains(PupilG78V4Coherence.Lint(broken), i => i.Contains("no evidence", StringComparison.Ordinal));
    }

    [Fact]
    public void Same_answers_give_the_same_story()
        => Assert.Equal(
            PupilG78V4Report.Build(PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Maker())).AllTexts(),
            PupilG78V4Report.Build(PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Maker())).AllTexts());

    [Fact]
    public void Quiet_team_player_gets_the_positive_sentence_and_is_never_a_groepsprater()
    {
        var text = AllText(PupilG78V4Fixtures.QuietHelper());
        Assert.Contains(PupilG78V4Report.QuietTeamPlayer, text, StringComparison.Ordinal);
        Assert.DoesNotContain("groepsprater", text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Quiet_pupil_who_works_alone_is_called_rustig_and_zelfstandig()
    {
        var text = AllText(PupilG78V4Fixtures.Maker());
        Assert.Contains("rustig", text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("zelfstandig", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("groepsprater", text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Flat_interests_get_the_literal_blueprint_sentence()
        => Assert.Contains(PupilG78V4Report.FlatInterests, AllText(PupilG78V4Fixtures.Answers(3)), StringComparison.Ordinal);

    [Fact]
    public void Career_weights_are_55_25_20()
    {
        Assert.Equal(0.55, PupilG78V4Career.InterestWeight);
        Assert.Equal(0.25, PupilG78V4Career.CompetencyWeight);
        Assert.Equal(0.20, PupilG78V4Career.EnvironmentWeight);

        // bouwkundige: R + C, plannen + problemen oplossen, structuur. Everything perfect = 1; without the interests 0.45 is left.
        Assert.Equal(1.0, Score(5, 5, 1), precision: 10);
        Assert.Equal(0.45, Score(1, 5, 1), precision: 10);
        Assert.Equal(0.75, Score(5, 1, 1), precision: 10);
        Assert.Equal(0.80, Score(5, 5, 5), precision: 10);

        static double Score(int interest, int competency, int structure) => PupilG78V4Career.ForJob(
            PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Answers(
                interest,
                (D.PlannenEnOrganiseren, competency),
                (D.ProblemenOplossen, competency),
                (D.EnvStructuurVsVrijheid, structure))),
            "bouwkundige")!.Score;
    }

    [Fact]
    public void Jobs_and_sectors_are_always_filled_with_a_reason_from_real_answers()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(1500))
        {
            var profile = PupilG78V4Profile.FromAnswers(answers);
            var jobs = PupilG78V4Career.TopJobs(profile);
            var sectors = PupilG78V4Career.TopSectors(profile);
            Assert.Equal(5, jobs.Select(j => j.Key).Distinct(StringComparer.Ordinal).Count());
            Assert.InRange(sectors.Select(s => s.Key).Distinct(StringComparer.Ordinal).Count(), 3, 4);
            foreach (var match in jobs.Concat(sectors))
            {
                Assert.EndsWith(".", match.Reason, StringComparison.Ordinal);
                Assert.DoesNotContain('%', match.Reason);
                Assert.NotEmpty(match.EvidenceItemIds);
                Assert.All(match.EvidenceItemIds, id => Assert.True(IsPositiveAnswer(profile, id) == match.HasAnswerEvidence, $"{match.Key}: {id}"));
            }
        }
    }

    /// <summary>A high answer, or for the two-sided questions a clear choice for either side.</summary>
    private static bool IsPositiveAnswer(PupilG78V4Profile profile, int itemId)
    {
        var question = PupilG78V4Profile.Question(itemId);
        var raw = profile.Raw(itemId)!.Value;
        return question.TextKeyB is null ? PupilG78V4Profile.ItemScore(question, raw) >= 4 : raw != 3;
    }

    [Fact]
    public void Clear_maker_gets_technical_jobs_and_clear_helper_gets_care_jobs()
    {
        Assert.Equal("techniek-maken", PupilG78V4Career.TopSectors(PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.Maker()))[0].Key);
        Assert.Equal("zorg-mensen", PupilG78V4Career.TopSectors(PupilG78V4Profile.FromAnswers(PupilG78V4Fixtures.QuietHelper()))[0].Key);
    }

    [Fact]
    public void Every_catalog_job_has_a_g78_4_target_and_a_real_photo()
    {
        var wwwroot = Path.Combine(G78ContrastScreenshotHarness.RepoRoot(), "Jobsy.Web", "wwwroot");
        foreach (var job in DreamJobCatalog.All)
        {
            Assert.NotNull(PupilG78V4Career.SectorOf(job.Key));
            Assert.InRange(PupilG78V4Career.CompetenciesOf(job.Key).Count, 1, 2);
            Assert.True(PupilGroep78JobPaint.TryGetJobTileImage(job.Key, out var path, out _), job.Key);
            Assert.True(File.Exists(Path.Combine(wwwroot, path.Split('?')[0].TrimStart('/'))), $"{job.Key}: {path}");
        }
    }

    private static string AllText(IReadOnlyDictionary<int, int> answers)
        => string.Join('\n', PupilG78V4Report.Build(PupilG78V4Profile.FromAnswers(answers)).AllTexts());

    private static Dictionary<string, int> Scores(string? json)
    {
        Assert.False(string.IsNullOrWhiteSpace(json));
        return JsonSerializer.Deserialize<Dictionary<string, int>>(json)!;
    }
}
