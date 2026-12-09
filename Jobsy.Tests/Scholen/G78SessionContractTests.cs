using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Tests.Scholen;

/// <summary>One g78-2 fixture must resolve the same session version on every surface (L8).</summary>
public sealed class G78SessionContractTests
{
    [Fact]
    public void G78v2_mixed_session_same_version_on_passport_answers_jobs_and_staff_views()
    {
        var (result, progress) = PupilG78ContrastV2Fixtures.MixedToward();
        var code = SessionCode(result, progress);
        var registry = new PupilQuestionSetRegistry();
        var def = PupilSessionQuestionSet.Resolve(registry, code, contrastQuestionsEnabled: true);

        Assert.Equal(PupilG78ScoringVersions.V2, def.ScoringVersion);
        Assert.Equal(PupilG78ScoringVersions.V2, progress.QuestionScoringVersion);

        var pdf = ParentPassportAnswersPdfModelBuilder.Build(
            def,
            progress.AnswersJson,
            "nl",
            "1A",
            "School",
            "ABCD-1234",
            result.CompletedAtUtc);
        Assert.True(pdf.Enabled);
        Assert.Contains("ANTWOORDEN VAN UW KIND", pdf.HeaderTitle, StringComparison.Ordinal);
        Assert.DoesNotContain("Nee", FlattenPdf(pdf), StringComparison.Ordinal);
        Assert.DoesNotContain("%", FlattenPdf(pdf), StringComparison.Ordinal);
        Assert.All(
            pdf.Sections.SelectMany(s => s.Items),
            i => Assert.False(ParentPassportAnswersPdfModelBuilder.LooksLikeRawKey(i.Answer)));

        var whyHtml = PupilG78JobMatchExplanation.BuildHtml("bioloog", result, progress, "nl");
        Assert.Contains("je gaf aan dat", whyHtml, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("dit kwam in je antwoorden niet naar voren", whyHtml, StringComparison.OrdinalIgnoreCase);

        var vak = PupilVakScores.Parse(progress.VakScoresJson);
        var matches = PupilG78CareerScoring.TopJobMatches(result, progress, vak, minMatch: 0.70, maxCount: 5);
        foreach (var match in matches)
        {
            var percent = PupilG78CareerScoring.MatchPercentInt(match.MatchScore);
            Assert.True(percent >= 70);
        }

        if (PupilG78Signal.HasRiasecFact(result, progress))
        {
            Assert.False(string.IsNullOrEmpty(PupilG78Signal.DisplayHollandCode(result, progress)));
        }
    }

    [Fact]
    public void G78v2_allebei_even_session_has_no_factual_value_or_riasec_story_line()
    {
        var (result, progress) = PupilG78ContrastV2Fixtures.AllAllebeiEven();
        Assert.False(PupilG78Signal.HasValueFact(result, progress));
        Assert.False(PupilG78Signal.HasRiasecFact(result, progress));
        Assert.Empty(PupilG78StorySummaries.FactualTopValueSummary(result, progress));
        Assert.Empty(PupilG78StorySummaries.RiasecTopTwoSentence(result, progress: progress));
    }

    private static PupilCode SessionCode(PupilResult result, PupilProgress progress)
    {
        var schoolClass = new SchoolClass
        {
            Id = Guid.NewGuid(),
            QuestionSet = PupilQuestionSet.Groep78,
            Name = "1A",
        };
        return new PupilCode
        {
            Id = progress.PupilCodeId,
            SchoolClassId = schoolClass.Id,
            SchoolClass = schoolClass,
            Status = PupilCodeStatus.Completed,
            Result = result,
            Progress = progress,
        };
    }

    private static string FlattenPdf(ParentPassportAnswersPdfModel model)
    {
        var parts = new List<string> { model.Intro, model.Footer, model.AnswerLabel };
        foreach (var s in model.Sections)
        {
            foreach (var i in s.Items)
            {
                parts.Add(i.Question);
                parts.Add(i.Answer);
                if (i.ContrastLineA is not null)
                {
                    parts.Add(i.ContrastLineA);
                }

                if (i.ContrastLineB is not null)
                {
                    parts.Add(i.ContrastLineB);
                }
            }
        }

        return string.Join('\n', parts);
    }
}
