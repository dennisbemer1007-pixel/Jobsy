using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Reports.Competence;
using Jobsy.Core.Rules;

namespace Jobsy.Tests;

public class CompetenceDeepReportTests
{
    [Fact]
    public void Facet_map_covers_every_item_exactly_once_with_five_per_facet()
    {
        Assert.Equal(150, DeepAnalysisCompetenceFacets.ByIndex.Length);
        Assert.All(DeepAnalysisCompetenceFacets.ByIndex, code => Assert.False(string.IsNullOrWhiteSpace(code)));

        var groups = DeepAnalysisCompetenceFacets.ByIndex
            .GroupBy(code => code, StringComparer.OrdinalIgnoreCase)
            .ToList();

        // 5 traits × 6 facets, and every one of the 150 items is assigned to exactly one facet.
        Assert.Equal(30, groups.Count);
        Assert.Equal(150, groups.Sum(g => g.Count()));
        Assert.All(groups, g => Assert.Equal(5, g.Count()));
    }

    [Fact]
    public void Facet_codes_align_with_their_trait_item_block()
    {
        for (var i = 0; i < 30; i++)
        {
            Assert.StartsWith("O", DeepAnalysisCompetenceFacets.CodeForIndex(i), StringComparison.Ordinal);
        }

        for (var i = 30; i < 60; i++)
        {
            Assert.StartsWith("C", DeepAnalysisCompetenceFacets.CodeForIndex(i), StringComparison.Ordinal);
        }

        for (var i = 60; i < 90; i++)
        {
            Assert.StartsWith("E", DeepAnalysisCompetenceFacets.CodeForIndex(i), StringComparison.Ordinal);
        }

        for (var i = 90; i < 120; i++)
        {
            Assert.StartsWith("A", DeepAnalysisCompetenceFacets.CodeForIndex(i), StringComparison.Ordinal);
        }

        for (var i = 120; i < 150; i++)
        {
            Assert.StartsWith("N", DeepAnalysisCompetenceFacets.CodeForIndex(i), StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Reverse_keyed_item_flips_its_facet_score()
    {
        var reverseQuestion = DeepAnalysisCatalog.Questions.First(
            q => q.Reverse && !string.IsNullOrEmpty(q.Facet));
        var facetCode = reverseQuestion.Facet;
        var facetQuestionIds = DeepAnalysisCatalog.Questions
            .Where(q => string.Equals(q.Facet, facetCode, StringComparison.OrdinalIgnoreCase))
            .Select(q => q.Id)
            .ToList();
        Assert.Equal(5, facetQuestionIds.Count);

        var lowRawAnswers = facetQuestionIds.ToDictionary(id => id, _ => 3);
        lowRawAnswers[reverseQuestion.Id] = 1;
        var scoreWithLowRaw = DeepAnalysisCatalog.ScoreFacets(lowRawAnswers)
            .First(f => string.Equals(f.Facet, facetCode, StringComparison.OrdinalIgnoreCase)).Percent;

        var highRawAnswers = new Dictionary<int, int>(lowRawAnswers) { [reverseQuestion.Id] = 5 };
        var scoreWithHighRaw = DeepAnalysisCatalog.ScoreFacets(highRawAnswers)
            .First(f => string.Equals(f.Facet, facetCode, StringComparison.OrdinalIgnoreCase)).Percent;

        // Raising the raw Likert answer on a reverse-keyed item must lower the corrected facet
        // score (its contribution is inverted), proving reverse-keying is actually applied.
        Assert.True(
            scoreWithHighRaw < scoreWithLowRaw,
            $"Expected reverse item {reverseQuestion.Id} ({facetCode}) to lower the facet score " +
            $"when its raw answer increases, but got {scoreWithLowRaw} -> {scoreWithHighRaw}.");
    }

    [Fact]
    public void Level_thresholds_are_Laag_below_40_Gemiddeld_below_70_else_Hoog()
    {
        Assert.Equal(CompetenceDeepReportLevels.Laag, CompetenceDeepReportLevels.LevelFor(0));
        Assert.Equal(CompetenceDeepReportLevels.Laag, CompetenceDeepReportLevels.LevelFor(39));
        Assert.Equal(CompetenceDeepReportLevels.Gemiddeld, CompetenceDeepReportLevels.LevelFor(40));
        Assert.Equal(CompetenceDeepReportLevels.Gemiddeld, CompetenceDeepReportLevels.LevelFor(69));
        Assert.Equal(CompetenceDeepReportLevels.Hoog, CompetenceDeepReportLevels.LevelFor(70));
        Assert.Equal(CompetenceDeepReportLevels.Hoog, CompetenceDeepReportLevels.LevelFor(100));
    }

    [Fact]
    public void No_borrowed_norm_group_is_shipped_or_reported()
    {
        var core = typeof(CompetenceDeepReportBuilder).Assembly;
        Assert.DoesNotContain(core.GetManifestResourceNames(), name => name.Contains("big-five-norms", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(core.GetTypes(), type => type.Name.Contains("Johnson", StringComparison.OrdinalIgnoreCase));

        foreach (var type in new[] { typeof(CompetenceDeepReport), typeof(CompetenceDeepTraitReport), typeof(CompetenceDeepFacetReport) })
        {
            Assert.DoesNotContain(type.GetProperties(), property => property.Name.StartsWith("Norm", StringComparison.Ordinal));
        }

        var json = CompetenceDeepReportJson.Serialize(BuildReport());
        Assert.DoesNotContain("\"norm", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("percentiel", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("de meeste mensen", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Report_builder_places_all_traits_and_facets_on_the_answer_scale()
    {
        var report = BuildReport();

        Assert.Equal(5, report.Traits.Count);
        Assert.All(report.Traits, trait =>
        {
            Assert.Equal(CompetenceDeepReportLevels.LevelFor(trait.Score), trait.Level);
            Assert.Equal(6, trait.Facets.Count);
        });
    }

    [Fact]
    public void Interpretation_line_is_honest_about_norms_and_COTAN()
    {
        var line = CompetenceDeepReportTexts.InterpretationLine;

        Assert.Contains("eigen", line, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("niet", line, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("COTAN", line, StringComparison.Ordinal);
        Assert.DoesNotContain("Johnson", line, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Stored_report_with_old_norm_fields_still_opens_without_them()
    {
        var node = System.Text.Json.Nodes.JsonNode.Parse(CompetenceDeepReportJson.Serialize(BuildReport()))!.AsObject();
        var traitsKey = node.First(p => string.Equals(p.Key, "traits", StringComparison.OrdinalIgnoreCase)).Key;
        node["normSourceLine"] = "Normgroep: Johnson (2014), N = 2707.";
        foreach (var trait in node[traitsKey]!.AsArray())
        {
            trait!["normMean"] = 61.5;
            trait["normBand"] = "Lager dan de meeste mensen";
        }

        var report = CompetenceDeepReportJson.Deserialize(node.ToJsonString());

        Assert.NotNull(report);
        Assert.Equal(5, report!.Traits.Count);
        Assert.DoesNotContain("meeste mensen", CompetenceDeepReportJson.Serialize(report), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Builder_falls_back_to_template_copy_when_no_ai_summary_is_supplied()
    {
        var report = CompetenceDeepReportBuilder.Build(
            FullCompetenceAnswers(),
            jobTitle: null,
            occupations: null,
            aiSummary: null,
            aiPlan: null,
            fromOpenAi: true,
            generatedAtUtc: DateTime.UtcNow);

        // fromOpenAi is only true when an actual AI summary was supplied.
        Assert.False(report.FromOpenAi);
        Assert.False(string.IsNullOrWhiteSpace(report.Summary));
        Assert.NotEmpty(report.ActionPlan);

        Assert.False(string.IsNullOrWhiteSpace(CompetenceDeepReportTexts.TemplateSummary(report.Traits)));
        Assert.NotEmpty(CompetenceDeepReportTexts.TemplateActionPlan(report.Traits));

        var wordsOnly = CompetenceDeepReportTexts.TemplateSummaryWordsOnly(report.Traits);
        Assert.DoesNotContain('%', wordsOnly);
        Assert.False(System.Text.RegularExpressions.Regex.IsMatch(
            wordsOnly, @"\bscore\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase));
        foreach (var occ in report.Occupations)
        {
            Assert.DoesNotContain('%', occ.Reason);
        }
    }

    [Fact]
    public void Builder_marks_from_open_ai_true_only_when_summary_is_present()
    {
        var report = CompetenceDeepReportBuilder.Build(
            FullCompetenceAnswers(),
            jobTitle: null,
            occupations: null,
            aiSummary: "Een persoonlijke samenvatting van OpenAI.",
            aiPlan: [("Stap 1", "Doe dit eerst.")],
            fromOpenAi: true,
            generatedAtUtc: DateTime.UtcNow);

        Assert.True(report.FromOpenAi);
        Assert.Equal("Een persoonlijke samenvatting van OpenAI.", report.Summary);
        Assert.Single(report.ActionPlan);
    }

    [Fact]
    public void LabelNl_uses_the_plain_Dutch_DomainLabel_wording()
    {
        Assert.Equal("Afmaken & netjes werken", CompetenceDeepReportTexts.LabelNl("Consciëntieusheid"));
        Assert.Equal("Nieuwe dingen proberen", CompetenceDeepReportTexts.LabelNl("Openheid"));
        Assert.Equal("Energie van mensen", CompetenceDeepReportTexts.LabelNl("Extraversie"));
        Assert.Equal("Samen & aardig", CompetenceDeepReportTexts.LabelNl("Vriendelijkheid"));
        Assert.Equal("Kalm blijven", CompetenceDeepReportTexts.LabelNl("EmotioneleStabiliteit"));

        foreach (var domain in DeepAnalysisCatalog.BigFiveDomains)
        {
            Assert.Equal(DeepAnalysisQuestionHelp.DomainLabel(domain), CompetenceDeepReportTexts.LabelNl(domain));
        }
    }

    private static CompetenceDeepReport BuildReport()
        => CompetenceDeepReportBuilder.Build(
            FullCompetenceAnswers(),
            jobTitle: null,
            occupations: null,
            aiSummary: null,
            aiPlan: null,
            fromOpenAi: false,
            generatedAtUtc: DateTime.UtcNow);

    private static Dictionary<int, int> FullCompetenceAnswers(int value = 4)
        => DeepAnalysisCatalog.Questions.ToDictionary(q => q.Id, _ => value);
}
