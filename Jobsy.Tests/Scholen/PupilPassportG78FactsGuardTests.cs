using System.Globalization;
using System.Text;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Infrastructure.Scholen.Passport;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;
using QuestPDF.Infrastructure;
using UglyToad.PdfPig;

namespace Jobsy.Tests.Scholen;

public sealed class PupilPassportG78FactsGuardTests
{
    static PupilPassportG78FactsGuardTests()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    [Fact]
    public async Task Write_pr_screenshot_artifacts_when_requested()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("G78_PASSPORT_PR_SHOTS"), "1", StringComparison.Ordinal))
        {
            return;
        }

        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Directory.CreateDirectory("/opt/cursor/artifacts");
        var model = BuildSampleModel();
        var web = PupilPassportWebMapper.ToGroep78Web(model, enabled: true);
        var culture = G78ContrastScreenshotHarness.NlCulture();
        var body = PupilG78PassportSsrHtml.Render(web, culture);
        var pdf = new PupilPassportPdfService().Render(model);
        await File.WriteAllBytesAsync("/opt/cursor/artifacts/g78-passport-facts-sample.pdf", pdf);
        WritePdfPagePng(pdf, pageIndex: 3, "/opt/cursor/artifacts/g78-passport-facts-pdf-1280.png", width: 1280);
        WritePdfPagePng(pdf, pageIndex: 3, "/opt/cursor/artifacts/g78-passport-facts-pdf-390.png", width: 390);

        var repoRoot = "/agent/repos/Jobsy";
        await WriteScreenScreenshotAsync(repoRoot, body, culture, "/opt/cursor/artifacts/g78-passport-facts-screen-1280.png", 1280, 900);
        await WriteScreenScreenshotAsync(repoRoot, body, culture, "/opt/cursor/artifacts/g78-passport-facts-screen-390.png", 390, 844);
    }

    [Fact]
    public void G78_passport_pdf_excludes_invented_school_level_blocks()
    {
        var model = BuildSampleModel();
        var pdf = new PupilPassportPdfService().Render(model);
        using var doc = PdfDocument.Open(pdf);
        var text = string.Join('\n', doc.GetPages().Select(p => p.Text));

        Assert.DoesNotContain("VMBO basis", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("VMBO kader", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Schoolrichtingen om eens te bekijken", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Het schooladvies van je leerkracht blijft leidend", text, StringComparison.Ordinal);
    }

    [Fact]
    public void G78_passport_pdf_beroep_list_shows_top_sectors_with_omdat()
    {
        var model = BuildSampleModel();
        Assert.NotNull(model.BeroepssoortRanks);
        Assert.InRange(model.BeroepssoortRanks!.Count, 1, 4);
        Assert.All(model.BeroepssoortRanks, b => Assert.False(string.IsNullOrWhiteSpace(b.Omdat)));
        var pdf = new PupilPassportPdfService().Render(model);
        using var doc = PdfDocument.Open(pdf);
        var text = string.Join('\n', doc.GetPages().Select(p => p.Text));
        Assert.Contains("Techniek en maken", text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Soorten werk die bij jou passen", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Job_competency_evidence_uses_mapped_answer_item_not_rotated_neighbor()
    {
        var result = BuildArtisticResult();
        var progress = ProgressWithLikes(
            ["tekenen"],
            CareerAnswers("9018", 5, "9021", 5, "9027", 5, "9004", 5),
            CompetenceAnswers(3, 3, 3, 4, 3));
        var content = PupilG78JobMatchExplanation.BuildContent("fotograaf", result, progress, "nl");
        var detail = content.Competencies.First(c => c.JobAsksLabel.Contains("detail", StringComparison.OrdinalIgnoreCase));
        Assert.Contains("spullen en planning netjes", detail.FormattedBullet, StringComparison.Ordinal);
        Assert.DoesNotContain("plan maakt", detail.FormattedBullet, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Job_competency_omits_reflection_when_no_matching_answer_evidence()
    {
        var result = BuildTechResult();
        var progress = ProgressWithLikes(
            ["bouwen"],
            CareerAnswers("9016", 5, "9006", 1, "9001", 1, "9002", 1),
            CompetenceAnswers(1, 1, 1, 1, 1));
        var line = PupilG78JobMatchExplanation.BuildContent("hovenier", result, progress, "nl")
            .Competencies[0]
            .FormattedBullet;
        Assert.Equal("Fysiek buiten werken", line);
        Assert.DoesNotContain("—", line, StringComparison.Ordinal);
    }

    [Fact]
    public void G78_passport_pdf_page_numbers_use_pagina_x_van_y_on_every_page()
    {
        var pdf = new PupilPassportPdfService().Render(BuildSampleModel());
        using var doc = PdfDocument.Open(pdf);
        var total = doc.NumberOfPages;
        Assert.InRange(total, 5, 8);
        for (var i = 1; i <= total; i++)
        {
            var pageText = doc.GetPage(i).Text;
            Assert.Contains($"pagina {i} van {total}", pageText, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void G78_passport_pdf_dream_route_text_is_not_ellipsis_clipped()
    {
        var pdf = new PupilPassportPdfService().Render(BuildSampleModel());
        using var doc = PdfDocument.Open(pdf);
        var text = string.Join('\n', doc.GetPages().Select(p => p.Text));
        Assert.Contains("consumptief of economie", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("consumptief…", text, StringComparison.Ordinal);
        Assert.DoesNotContain("consumptief...", text, StringComparison.Ordinal);
    }

    [Fact]
    public void G78_passport_pdf_job_why_text_is_not_ellipsis_clipped()
    {
        var renderer = new PupilStoryRenderer();
        var builder = new PupilPassportPdfModelBuilder(renderer);
        var code = SampleCode();
        var longSnippet = new string('z', 120);
        var model = builder.Build(code, SampleClass(), "Demo OBS", "28A-Z7K", null);
        var jobKey = model.TopJobKeys![0];
        var whyHtml = PupilG78JobMatchExplanation.BuildHtml(jobKey, code.Result!, code.Progress) + " " + longSnippet;
        var cards = model.OccupationCards
            .Select(c => c with { WhyFit = whyHtml })
            .ToList();
        model = model with { OccupationCards = cards };
        var pdf = new PupilPassportPdfService().Render(model);
        using var doc = PdfDocument.Open(pdf);
        var text = string.Join('\n', doc.GetPages().Select(p => p.Text));
        Assert.Contains(longSnippet, text, StringComparison.Ordinal);
        Assert.DoesNotContain(longSnippet[..40] + "…", text, StringComparison.Ordinal);
    }

    private static PupilPassportPdfModel BuildSampleModel()
    {
        var renderer = new PupilStoryRenderer();
        var builder = new PupilPassportPdfModelBuilder(renderer);
        return builder.Build(SampleCode(), SampleClass(), "Demo OBS", "28A-Z7K", null);
    }

    private static PupilCode SampleCode()
    {
        var answers = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var id = 9001; id <= 9060; id++)
        {
            answers[id.ToString()] = 3;
        }

        answers["9032"] = 5;
        answers["9016"] = 5;
        answers["9028"] = 5;
        answers["9018"] = 5;
        answers["9021"] = 5;

        var result = BuildTechResult();
        result.PupilCodeId = Guid.NewGuid();
        result.DreamJobKey = "kok";
        result.CompletedAtUtc = new DateTime(2026, 10, 14, 0, 0, 0, DateTimeKind.Utc);
        var keys = PupilStoryTemplates.SelectKeys(result, ["sport", "techniek"], PupilQuestionSet.Groep78);
        result.StoryKeysJson = PupilStoryTemplates.Serialize(keys);

        var vakMap = new Dictionary<string, object>();
        foreach (var key in PupilVakScores.AllSubjectKeys)
        {
            vakMap[key] = new { leuk = 3, goed = 3 };
        }

        vakMap["natuur-techniek"] = new { leuk = 5, goed = 5 };
        vakMap["rekenen"] = new { leuk = 5, goed = 5 };

        return new PupilCode
        {
            Id = result.PupilCodeId,
            Status = PupilCodeStatus.Completed,
            Result = result,
            Progress = new PupilProgress
            {
                PupilCodeId = result.PupilCodeId,
                LikesJson = """["sport","techniek"]""",
                DreamJobKey = "kok",
                AnswersJson = System.Text.Json.JsonSerializer.Serialize(answers),
                VakScoresJson = System.Text.Json.JsonSerializer.Serialize(vakMap)
            }
        };
    }

    private static SchoolClass SampleClass() => new()
    {
        Name = "8B",
        Level = SchoolLevel.Groep78,
        Year = 8,
        QuestionSet = PupilQuestionSet.Groep78
    };

    private static PupilResult BuildArtisticResult() => new()
    {
        HollandCode = "AI",
        RiasecScoresJson =
            """{"realistic":40,"investigative":55,"artistic":90,"social":50,"enterprising":35,"conventional":30}""",
        CompetenceScoresJson = "{}",
        ValuesScoresJson = "{}",
        CultureScoresJson = "{}",
    };

    private static PupilResult BuildTechResult() => new()
    {
        HollandCode = "RI",
        RiasecScoresJson =
            """{"realistic":88,"investigative":70,"artistic":30,"social":45,"enterprising":40,"conventional":35}""",
        CompetenceScoresJson = "{}",
        ValuesScoresJson = "{}",
        CultureScoresJson = "{}",
    };

    private static string CareerAnswers(params object[] pairs)
    {
        var dict = new Dictionary<string, int>();
        for (var i = 0; i < pairs.Length; i += 2)
        {
            dict[pairs[i]!.ToString()!] = (int)pairs[i + 1]!;
        }

        return System.Text.Json.JsonSerializer.Serialize(dict);
    }

    private static string CompetenceAnswers(
        int samen = 3,
        int resultaat = 3,
        int stress = 3,
        int innovatie = 3,
        int extraversie = 3,
        params object[] extraPairs)
    {
        var pairs = new List<object>
        {
            "9001", samen, "9006", samen,
            "9002", resultaat, "9007", resultaat,
            "9003", stress, "9008", stress,
            "9004", innovatie, "9009", innovatie,
            "9005", extraversie, "9010", extraversie,
        };
        pairs.AddRange(extraPairs);
        return CareerAnswers(pairs.ToArray());
    }

    private static void WritePdfPagePng(byte[] pdf, int pageIndex, string path, int width)
    {
        var pdfPath = Path.Combine(Path.GetTempPath(), $"g78-pr-{Guid.NewGuid():N}.pdf");
        File.WriteAllBytes(pdfPath, pdf);
        var targetWidth = width.ToString(CultureInfo.InvariantCulture);
        var script = """
import sys
try:
    import pymupdf as fitz
except ImportError:
    import fitz
doc = fitz.open(sys.argv[1])
idx = min(int(sys.argv[2]), len(doc) - 1)
page = doc[idx]
target_w = float(sys.argv[4])
scale = target_w / page.rect.width
pix = page.get_pixmap(matrix=fitz.Matrix(scale, scale))
pix.save(sys.argv[3])
""";
        var scriptPath = Path.Combine(Path.GetTempPath(), "g78-pr-page.py");
        File.WriteAllText(scriptPath, script);
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = "python3",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        psi.ArgumentList.Add(scriptPath);
        psi.ArgumentList.Add(pdfPath);
        psi.ArgumentList.Add(pageIndex.ToString(CultureInfo.InvariantCulture));
        psi.ArgumentList.Add(path);
        psi.ArgumentList.Add(targetWidth);
        using var proc = System.Diagnostics.Process.Start(psi);
        proc!.WaitForExit(120_000);
        if (proc.ExitCode != 0)
        {
            throw new InvalidOperationException(proc.StandardError.ReadToEnd());
        }
    }

    private static async Task WriteScreenScreenshotAsync(
        string repoRoot,
        string body,
        CultureState culture,
        string path,
        int width,
        int height)
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            DeviceScaleFactor = width < 768 ? 2 : 1,
        });
        var page = await context.NewPageAsync();
        await G78ContrastScreenshotHarness.PrepareG78EvidenceScreenshotAsync(
            page,
            repoRoot,
            body,
            "/leerling/paspoort",
            culture,
            PupilJourneyTheme.ZeeExpeditie);
        await page.Locator("[data-testid=leerling-paspoort-g78]").WaitForAsync();
        await page.ScreenshotAsync(new() { Path = path, FullPage = true });
    }

    private static PupilProgress ProgressWithLikes(
        IReadOnlyList<string> likes,
        string careerAnswersJson,
        string? extraAnswersJson = null)
    {
        var merged = new Dictionary<string, int>();
        foreach (var (k, v) in System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, int>>(careerAnswersJson)!)
        {
            merged[k] = v;
        }

        if (!string.IsNullOrWhiteSpace(extraAnswersJson))
        {
            foreach (var (k, v) in System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, int>>(extraAnswersJson)!)
            {
                merged[k] = v;
            }
        }

        return new PupilProgress
        {
            LikesJson = System.Text.Json.JsonSerializer.Serialize(likes),
            AnswersJson = System.Text.Json.JsonSerializer.Serialize(merged)
        };
    }
}
