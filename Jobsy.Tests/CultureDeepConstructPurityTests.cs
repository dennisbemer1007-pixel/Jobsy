using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Reports;
using Jobsy.Core.Reports.Culture;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Jobsy.Tests.Uat;
using Jobsy.Web.Localization;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Tests;

/// <summary>The paid culture test describes workplaces only, and results from the first question bank keep working.</summary>
public sealed partial class CultureDeepConstructPurityTests
{
    private static readonly string[] Langs = ["en", "pl", "ro", "ar"];

    private static IReadOnlyList<DeepAnalysisQuestion> Bank => DeepAnalysisCatalog.QuestionsFor(AssessmentKind.Culture);

    [Fact]
    public void Bank_measures_the_six_workplace_dimensions_equally_and_nothing_else()
    {
        Assert.Equal(150, Bank.Count);
        Assert.Equal(Enumerable.Range(151, 150), Bank.Select(q => q.Id));
        Assert.Equal(
            CulturePersonalityCatalog.CultureDimensionCodes.Order(StringComparer.Ordinal),
            Bank.Select(q => q.Domain).Distinct().Order(StringComparer.Ordinal));
        Assert.DoesNotContain(Bank, q => CulturePersonalityCatalog.PersonalityFacetCodes.Contains(q.Domain));
        Assert.All(Bank.GroupBy(q => q.Domain), group =>
        {
            Assert.Equal(25, group.Count());
            Assert.Equal(10, group.Count(q => q.Reverse));
        });
    }

    [Fact]
    public void Items_describe_the_workplace_and_never_the_candidate()
    {
        foreach (var question in Bank)
        {
            Assert.False(DutchSelfOrTrait().IsMatch(question.PromptNl), $"{question.Id}: {question.PromptNl}");
            var english = question.Prompt("en");
            Assert.False(EnglishSelf().IsMatch(english), $"{question.Id}: {english}");
            Assert.False(EnglishTrait().IsMatch(english), $"{question.Id}: {english}");
        }
    }

    [Fact]
    public void Leak_guard_recognises_the_personality_items_that_were_removed()
    {
        var facets = DeepAnalysisCatalog.LegacyCultureQuestions
            .Where(q => CulturePersonalityCatalog.PersonalityFacetCodes.Contains(q.Domain))
            .ToList();
        Assert.Equal(60, facets.Count);
        Assert.All(facets, q => Assert.True(DutchSelfOrTrait().IsMatch(q.PromptNl), q.PromptNl));
    }

    [Fact]
    public void Items_are_not_borrowed_from_another_test()
    {
        var other = DeepAnalysisCatalog.LegacyCultureQuestions
            .Concat(DeepAnalysisCatalog.QuestionsFor(AssessmentKind.Competence))
            .Concat(DeepAnalysisCatalog.QuestionsFor(AssessmentKind.Values))
            .Select(q => q.PromptNl)
            .Concat(AssessmentModuleCatalog.Items(AssessmentKind.Personality).Select(i => UiStrings.Get(i.TextKey, "nl")))
            .Concat(AssessmentModuleCatalog.Items(AssessmentKind.Culture).Select(i => UiStrings.Get(i.TextKey, "nl")))
            .ToList();

        foreach (var question in Bank)
        {
            var same = other.FirstOrDefault(text => AssessmentStemQuality.IsNearDuplicate(text, question.PromptNl));
            Assert.True(same is null, $"{question.Id}: {question.PromptNl} / {same}");
        }
    }

    [Fact]
    public void Every_item_has_its_own_example_in_every_language()
    {
        foreach (var question in Bank)
        {
            Assert.StartsWith("Voorbeeld", question.Example("nl"), StringComparison.Ordinal);
            var examples = Langs.Select(lang => question.Example(lang)).ToList();
            Assert.Equal(Langs.Length, examples.Distinct(StringComparer.Ordinal).Count());
            Assert.All(examples, e => Assert.InRange(e.Length, 1, AssessmentItemExamples.MaxLength));
            Assert.Matches("[\u0600-\u06FF]", question.Example("ar"));
        }

        foreach (var lang in Langs)
        {
            using var json = JsonDocument.Parse(File.ReadAllText(
                Path.Combine(RepoRoot.Find(), $"Jobsy.Core/Data/DeepItems/culture-{lang}.json")));
            Assert.All(Bank, q =>
            {
                var item = json.RootElement.GetProperty(q.Id.ToString(CultureInfo.InvariantCulture));
                Assert.Equal(q.Reverse, item.GetProperty("reverse").GetBoolean());
                Assert.Equal(q.Domain, item.GetProperty("domain").GetString());
            });
        }
    }

    [Fact]
    public void Parts_are_five_times_thirty_with_every_question_once()
    {
        var parts = TestDepthRules.Parts(AssessmentKind.Culture);
        Assert.Equal([30, 30, 30, 30, 30], parts.Select(p => p.Size));
        Assert.Equal(Bank.Select(q => q.Id), parts.SelectMany(p => p.QuestionIds).Order());

        var legacy = TestDepthRules.Parts(AssessmentKind.Culture, [12]);
        Assert.Equal(5, legacy.Count);
        Assert.Equal(Enumerable.Range(1, 150), legacy.SelectMany(p => p.QuestionIds).Order());
    }

    [Fact]
    public void New_result_leaves_personality_empty_and_is_complete()
    {
        var scores = DeepAnalysisCatalog.ToCulturePersonalityScores(
            DeepAnalysisCatalog.ScoreDomains(NewAnswers(), AssessmentKind.Culture));

        Assert.True(scores.IsComplete);
        Assert.Equal(6, new[] { scores.Autonomy, scores.Informal, scores.Collaboration, scores.Flexibility, scores.Innovation, scores.PeopleFirst }.Count(s => s is not null));
        Assert.All(
            new[] { scores.Openness, scores.Conscientiousness, scores.Extraversion, scores.Agreeableness, scores.EmotionalStability },
            Assert.Null);
        Assert.False((scores with { Openness = 40 }).IsComplete);
    }

    [Fact]
    public void First_bank_is_unchanged_and_still_scores_the_same()
    {
        var stems = string.Join('\n', DeepAnalysisCatalog.LegacyCultureQuestions.Select(q => q.PromptNl));
        Assert.Equal(
            "92110d8452968cda2e5fba731db8070670088e6df1c20ad6840cf0fba680a4fe",
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(stems))));

        var scores = DeepAnalysisCatalog.ScoreDomains(LegacyAnswers(), AssessmentKind.Culture)
            .ToDictionary(s => s.Domain, s => s.Percent);
        Assert.Equal(
            [55, 67, 50, 58, 35, 37, 50, 54, 48, 60, 42],
            CulturePersonalityCatalog.CategoryCodes.Select(code => scores[code]));
        Assert.True(DeepAnalysisCatalog.IsComplete(LegacyAnswers(), AssessmentKind.Culture));

        foreach (var lang in Langs)
        {
            Assert.Equal(150, DeepItemLocalizations.Load(AssessmentKind.Culture, lang, legacyCulture: true).Count);
            Assert.All(
                DeepAnalysisCatalog.LegacyCultureQuestions,
                q => Assert.NotEqual(q.PromptNl, q.Prompt(lang)));
        }
    }

    [Fact]
    public void Answers_from_two_banks_cannot_be_combined()
    {
        var mixed = LegacyAnswers();
        mixed[151] = 4;

        Assert.NotNull(DeepAnalysisCatalog.ValidateAnswers(mixed, requireComplete: false, AssessmentKind.Culture));
        Assert.Null(DeepAnalysisCatalog.ValidateAnswers(LegacyAnswers(), requireComplete: true, AssessmentKind.Culture));
        Assert.Null(DeepAnalysisCatalog.ValidateAnswers(NewAnswers(), requireComplete: true, AssessmentKind.Culture));
        Assert.NotNull(DeepAnalysisCatalog.ValidateAnswers(
            new Dictionary<int, int> { [301] = 3 }, requireComplete: false, AssessmentKind.Culture));
        Assert.Equal(
            NewAnswers(),
            DeepAnalysisCatalog.ParseAnswersJson(
                DeepAnalysisCatalog.SerializeAnswers(NewAnswers(), AssessmentKind.Culture), AssessmentKind.Culture));
    }

    [Theory]
    [InlineData("nl")]
    [InlineData("en")]
    public void New_report_speaks_about_the_workplace_only(string lang)
    {
        var report = CultureDeepReportBuilder.Build(
            DeepAnalysisCatalog.ScoreDomains(NewAnswers(), AssessmentKind.Culture), null, DateTime.UtcNow);

        Assert.False(report.HasPersonalityFacets);
        Assert.Equal(CulturePersonalityCatalog.CultureDimensionCodes, report.Domains.Select(d => d.Domain));
        Assert.Equal(6, report.Employers.Count);
        Assert.True(report.ActionPlan.Count >= 3);

        var texts = new List<string> { DeepReportCatalog.CultureTitle(report, lang) };
        texts.AddRange(report.Employers.Select(e => DeepReportCatalog.CultureOrgReason(report, e.OrgTypeKey, lang)));
        texts.AddRange(report.Domains.SelectMany(d => new[] { 10, 50, 90 }
            .Select(score => DeepReportCatalog.WorkplaceMeaning(d.Domain, score, lang))));
        Assert.All(texts, text =>
        {
            Assert.False(string.IsNullOrWhiteSpace(text));
            Assert.DoesNotContain("persoonlijk", text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("personality", text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("conscientious", text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("workplace.", text, StringComparison.Ordinal);
            Assert.DoesNotContain("org.", text, StringComparison.Ordinal);
        });

        var pdf = AssessmentReportPdfService.RenderCultureDeep("Lobsy", [], "Test", "1 jan 2027", report, lang);
        Assert.Equal(DeepReportCapabilities.For(AssessmentKind.Culture).PdfPageCount, PdfPageCounter.Count(pdf));
        Assert.True(AssessmentReportPdfService.RenderCultureDeep(
            "Lobsy", [], "Test", "1 jan 2027", report, lang, compact: true, uiLang: lang).Length > 1000);
    }

    [Fact]
    public void Workplace_fit_reads_a_low_score_as_a_wish_for_structure()
    {
        var structured = CulturePersonalityCatalog.CultureDimensionCodes
            .Select(code => new DeepAnalysisDomainScore(code, 10, 25)).ToList();
        var report = CultureDeepReportBuilder.Build(structured, null, DateTime.UtcNow);
        Assert.Equal("corporate", report.Employers[0].OrgTypeKey);
        Assert.Equal(90, report.Employers[0].MatchPercent);
    }

    [Fact]
    public void Report_from_the_first_bank_keeps_its_domains_and_its_texts()
    {
        var report = CultureDeepReportBuilder.Build(
            DeepAnalysisCatalog.ScoreDomains(LegacyAnswers(), AssessmentKind.Culture), null, DateTime.UtcNow);
        var stored = CultureDeepReportJson.Deserialize(CultureDeepReportJson.Serialize(report))!;

        Assert.True(stored.HasPersonalityFacets);
        Assert.Equal(CulturePersonalityCatalog.CategoryCodes, stored.Domains.Select(d => d.Domain));
        Assert.Contains("persoonlijkheid", DeepReportCatalog.CultureTitle(stored, "nl"), StringComparison.Ordinal);
        Assert.Equal(
            DeepReportCatalog.Get("org.care.why", "nl"),
            DeepReportCatalog.CultureOrgReason(stored, "care", "nl"));

        var scores = StoredDeepScores.Culture(
            CandidateDeepAnalysisStatuses.Completed, "{}", CultureDeepReportJson.Serialize(report))!;
        Assert.True(scores.IsComplete);
        Assert.Equal(60, scores.Agreeableness);
    }

    [Fact]
    public async Task Norms_and_comparison_never_mix_the_two_banks()
    {
        await using var db = new JobsyDbContext(new DbContextOptionsBuilder<JobsyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        var legacyUser = AddCompleted(db, LegacyAnswers());
        for (var i = 0; i < IAssessmentNormService.MinSampleSize - 1; i++)
        {
            AddCompleted(db, NewAnswers());
        }

        await db.SaveChangesAsync();
        var norms = new AssessmentNormService(db);
        await norms.RecomputeAsync();

        Assert.Equal(IAssessmentNormService.MinSampleSize - 1, await norms.GetSampleSizeAsync(AssessmentKind.Culture));
        Assert.Null(await norms.GetMeansIfReadyAsync(AssessmentKind.Culture));

        var newUser = AddCompleted(db, NewAnswers());
        await db.SaveChangesAsync();
        await norms.RecomputeAsync();
        var means = await norms.GetMeansIfReadyAsync(AssessmentKind.Culture);
        Assert.Equal(6, means!.Count);

        var reports = new KindDeepReportService(db, norms, null!);
        await reports.BuildAndStoreAsync(legacyUser, AssessmentKind.Culture);
        await reports.BuildAndStoreAsync(newUser, AssessmentKind.Culture);
        Assert.False((await reports.GetCultureAsync(legacyUser))!.ComparisonAvailable);
        Assert.True((await reports.GetCultureAsync(newUser))!.ComparisonAvailable);
    }

    [Fact]
    public async Task Norms_from_the_first_bank_are_not_shown_next_to_a_new_result()
    {
        await using var db = new JobsyDbContext(new DbContextOptionsBuilder<JobsyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        db.AssessmentNormSnapshots.AddRange(CulturePersonalityCatalog.CategoryCodes.Select(code => new AssessmentNormSnapshot
        {
            Id = Guid.NewGuid(),
            Kind = AssessmentKind.Culture,
            Domain = code,
            N = 400,
            Mean = 60,
            ComputedAtUtc = DateTime.UtcNow
        }));
        await db.SaveChangesAsync();

        Assert.Null(await new AssessmentNormService(db).GetMeansIfReadyAsync(AssessmentKind.Culture));
    }

    private static Guid AddCompleted(JobsyDbContext db, Dictionary<int, int> answers)
    {
        var id = Guid.NewGuid();
        db.Users.Add(new User { Id = id, Email = $"{id:N}@example.nl" });
        db.CandidateDeepAnalyses.Add(new CandidateDeepAnalysis
        {
            Id = Guid.NewGuid(),
            UserId = id,
            Kind = AssessmentKind.Culture,
            Status = CandidateDeepAnalysisStatuses.Completed,
            AnswersJson = DeepAnalysisCatalog.SerializeAnswers(answers, AssessmentKind.Culture)
        });
        return id;
    }

    private static Dictionary<int, int> LegacyAnswers()
        => Enumerable.Range(1, 150).ToDictionary(id => id, id => id * id % 11 % 5 + 1);

    private static Dictionary<int, int> NewAnswers()
        => Bank.ToDictionary(q => q.Id, q => q.Id * q.Id % 11 % 5 + 1);

    [GeneratedRegex(
        @"\b(ik|me|mij|mijn|mezelf|persoonlijkheid|karakter|nieuwsgierig\w*|fantasie\w*|zorgvuldig\w*|nauwkeurig\w*|ordelijk\w*|spontaan|spontane|verlegen|introvert\w*|extravert\w*|spraakzaam|vriendelijk\w*|behulpzaam|behulpzame|zorgzaam|zorgzame|kalm\w*|gespannen|onzeker\w*|stress\w*|zenuwachtig\w*|pieker\w*|emotione\w*|angstig\w*|humeur\w*|geduldig\w*|ongeduldig\w*|slordig\w*)\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex DutchSelfOrTrait();

    [GeneratedRegex(@"\b(I|me|my|myself)\b")]
    private static partial Regex EnglishSelf();

    [GeneratedRegex(
        @"\b(personality|curious|imaginative|conscientious\w*|careful|organi[sz]ed person|shy|outgoing|introvert\w*|extrovert\w*|talkative|agreeable|calm|anxious|nervous|worrier|moody|patient|stress\w*|emotional\w*)\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex EnglishTrait();
}
