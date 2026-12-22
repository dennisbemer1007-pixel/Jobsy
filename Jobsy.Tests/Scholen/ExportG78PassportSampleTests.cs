using System.Text;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Infrastructure.Scholen.Passport;
using QuestPDF.Infrastructure;
using UglyToad.PdfPig;

namespace Jobsy.Tests.Scholen;

public class ExportG78PassportSampleTests
{
    static ExportG78PassportSampleTests()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    [Fact]
    public void Export_g78_passport_sample_pdf_artifact()
    {
        var renderer = new PupilStoryRenderer();
        var builder = new PupilPassportPdfModelBuilder(renderer);
        var answers = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var id = 9001; id <= 9060; id++)
        {
            answers[id.ToString()] = 3;
        }

        answers["9032"] = 5;
        answers["9037"] = 5;
        answers["9042"] = 5;
        answers["9016"] = 5;
        answers["9028"] = 5;

        var result = new PupilResult
        {
            PupilCodeId = Guid.NewGuid(),
            ScoringVersion = "g78-1",
            CompletedAtUtc = new DateTime(2026, 10, 14, 0, 0, 0, DateTimeKind.Utc),
            HollandCode = "RI",
            DreamJobKey = "kok",
            RiasecScoresJson =
                """{"realistic":86,"investigative":74,"artistic":48,"social":61,"enterprising":35,"conventional":30}""",
            CultureScoresJson =
                """{"collaboration":35,"peopleFirst":75,"informal":30,"flexibility":65}""",
            ValuesScoresJson =
                """{"autonomy":62,"connection":84,"achievement":71,"stability":48,"impact":66}""",
            CompetenceScoresJson = "{}",
            TopValue = "Connection"
        };
        var keys = PupilStoryTemplates.SelectKeys(result, ["sport", "natuur", "techniek"], PupilQuestionSet.Groep78);
        result.StoryKeysJson = PupilStoryTemplates.Serialize(keys);

        var vakMap = new Dictionary<string, object>();
        foreach (var key in PupilVakScores.AllSubjectKeys)
        {
            vakMap[key] = new { leuk = 2, goed = 2 };
        }

        // Mockup density: three strong, three growth, one good-but-not-favorite.
        vakMap["natuur-techniek"] = new { leuk = 5, goed = 5 };
        vakMap["rekenen"] = new { leuk = 5, goed = 5 };
        vakMap["gym"] = new { leuk = 5, goed = 5 };
        vakMap["geschiedenis"] = new { leuk = 5, goed = 3 };
        vakMap["tekenen"] = new { leuk = 5, goed = 3 };
        vakMap["muziek"] = new { leuk = 5, goed = 3 };
        vakMap["spelling"] = new { leuk = 2, goed = 5 };

        var progress = new PupilProgress
        {
            PupilCodeId = result.PupilCodeId,
            LikesJson = """["sport","natuur","techniek"]""",
            DislikesJson = """["lang-stilzitten"]""",
            DreamJobKey = "kok",
            AnswersJson = System.Text.Json.JsonSerializer.Serialize(answers),
            VakScoresJson = System.Text.Json.JsonSerializer.Serialize(vakMap)
        };

        var code = new PupilCode
        {
            Id = result.PupilCodeId,
            Status = PupilCodeStatus.Completed,
            Result = result,
            Progress = progress
        };
        var cls = new SchoolClass
        {
            Name = "8B",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78
        };

        var model = builder.Build(code, cls, "Demo OBS", "28A-Z7K", null);
        model = model with
        {
            MirrorBody = PupilG78MirrorTemplate.Render(result, progress, PupilVakScores.Parse(progress.VakScoresJson), "nl"),
            G78BijlagenMockChrome = true
        };

        var pdf = new PupilPassportPdfService().Render(model);
        Assert.True(pdf.Length > 4000);
        Assert.StartsWith("%PDF", Encoding.ASCII.GetString(pdf.AsSpan(0, 4)));

        using var doc = PdfDocument.Open(pdf);
        Assert.InRange(doc.NumberOfPages, 6, 8);

        WriteArtifactBytes("/opt/cursor/artifacts/g78-paspoort-bijlagen-sample.pdf", pdf);

        WriteMockupComparisonPngs(pdf);
        WriteSubjectsPagePng(pdf, "/opt/cursor/artifacts/g78-subjects-page-after.png");
    }

    [Fact]
    public void Export_g78_realistic_helpt_anderen_subjects_page_artifact()
    {
        var (fixtureResult, fixtureProgress) = PupilG78RealisticFixtures.HelpsOthers();
        var renderer = new PupilStoryRenderer();
        var builder = new PupilPassportPdfModelBuilder(renderer);
        var pupilCodeId = Guid.NewGuid();
        var result = new PupilResult
        {
            PupilCodeId = pupilCodeId,
            ScoringVersion = fixtureResult.ScoringVersion,
            HollandCode = fixtureResult.HollandCode,
            TopValue = fixtureResult.TopValue,
            TopCulture = fixtureResult.TopCulture,
            CompetenceScoresJson = fixtureResult.CompetenceScoresJson,
            RiasecScoresJson = fixtureResult.RiasecScoresJson,
            ValuesScoresJson = fixtureResult.ValuesScoresJson,
            CultureScoresJson = fixtureResult.CultureScoresJson,
            CompletedAtUtc = new DateTime(2026, 11, 12, 0, 0, 0, DateTimeKind.Utc),
        };
        var progress = new PupilProgress
        {
            PupilCodeId = pupilCodeId,
            AnswersJson = fixtureProgress.AnswersJson,
            LikesJson = fixtureProgress.LikesJson,
            VakScoresJson = fixtureProgress.VakScoresJson,
        };
        var code = new PupilCode
        {
            Id = result.PupilCodeId,
            Status = PupilCodeStatus.Completed,
            Result = result,
            Progress = progress,
        };
        var cls = new SchoolClass
        {
            Name = "8B",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78,
        };

        var model = builder.Build(code, cls, "Demo OBS", "28A-Z7K", null);
        var pdf = new PupilPassportPdfService().Render(model with { G78BijlagenMockChrome = false });
        using (var docCheck = PdfDocument.Open(pdf))
        {
            Assert.Equal(8, docCheck.NumberOfPages);
            var allText = string.Join('\n', docCheck.GetPages().Select(p => p.Text));
            Assert.Contains("Maken & bouwen", allText, StringComparison.Ordinal);
            Assert.Contains("Waar jij energie van krijgt", allText, StringComparison.Ordinal);
            Assert.Contains("Creatief denken", allText, StringComparison.Ordinal);
            Assert.DoesNotContain("Dit zie je ook terug", allText, StringComparison.Ordinal);
            var competencies = string.Join('\n', docCheck.GetPages()
                .Skip(1)
                .Select(p => p.Text)
                .Where(t => t.Contains("Jouw competenties", StringComparison.Ordinal)));
            Assert.Contains("Hier ben je sterk in", competencies, StringComparison.Ordinal);
            Assert.Contains("Hier kun je nog in groeien", competencies, StringComparison.Ordinal);
            Assert.Contains("Oefentip voor deze week", competencies, StringComparison.Ordinal);
        }

        WriteArtifactBytes("/opt/cursor/artifacts/g78-paspoort-helpt-anderen.pdf", pdf);
        WriteSubjectsPagePng(pdf, "/opt/cursor/artifacts/g78-dit-ben-jij-pdf-page.png");
        WritePassportSectionPagePngs(pdf);
    }

    private static void WritePassportSectionPagePngs(byte[] pdf)
    {
        EnsurePythonCompareDeps();
        var pdfPath = Path.Combine(Path.GetTempPath(), $"g78-sections-{Guid.NewGuid():N}.pdf");
        File.WriteAllBytes(pdfPath, pdf);
        var script = """
import sys
try:
    import pymupdf as fitz
except ImportError:
    import fitz
doc = fitz.open(sys.argv[1])
out_dir = sys.argv[2]
for i, page in enumerate(doc):
    t = page.get_text()
    if i > 0 and ("Waar jij energie van krijgt" in t or "Jouw competenties" in t):
        pix = page.get_pixmap(matrix=fitz.Matrix(120/72, 120/72))
        pix.save(f"{out_dir}/g78-pdf-section-page-{i}.png")
print("ok", doc.page_count)
""";
        var scriptPath = "/tmp/g78-section-pages.py";
        File.WriteAllText(scriptPath, script);
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = "python3",
            ArgumentList = { scriptPath, pdfPath, "/opt/cursor/artifacts" },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        using var proc = System.Diagnostics.Process.Start(psi);
        proc!.WaitForExit(60_000);
        Assert.Equal(0, proc.ExitCode);
        try
        {
            File.Delete(pdfPath);
        }
        catch
        {
            // best-effort
        }
    }

    private static void WriteSubjectsPagePng(byte[] pdf, string path)
    {
        EnsurePythonCompareDeps();
        var pdfPath = Path.Combine(Path.GetTempPath(), $"g78-subjects-{Guid.NewGuid():N}.pdf");
        File.WriteAllBytes(pdfPath, pdf);
        var script = """
import sys
try:
    import pymupdf as fitz
except ImportError:
    import fitz
doc = fitz.open(sys.argv[1])
idx = min(3, len(doc) - 1)
for i, page in enumerate(doc):
    t = page.get_text()
    if i > 0 and "Wat ik leuk vind" in t:
        idx = i
        break
page = doc[idx]
pix = page.get_pixmap(matrix=fitz.Matrix(120/72, 120/72))
pix.save(sys.argv[2])
print("ok")
""";
        var scriptPath = "/tmp/g78-page3.py";
        File.WriteAllText(scriptPath, script);
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = "python3",
            ArgumentList = { scriptPath, pdfPath, path },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        using var proc = System.Diagnostics.Process.Start(psi);
        proc!.WaitForExit(60_000);
        Assert.Equal(0, proc.ExitCode);
        Assert.True(File.Exists(path), path);
        try
        {
            File.Delete(pdfPath);
        }
        catch
        {
            // best-effort temp cleanup
        }
    }

    private static void WriteMockupComparisonPngs(byte[] samplePdf)
    {
        var mockPath = "/home/ubuntu/.cursor/projects/workspace/uploads/paspoort-bijlagen-mockup_5759.pdf";
        if (!File.Exists(mockPath))
        {
            return;
        }

        EnsurePythonCompareDeps();
        ExecutePythonComparison(samplePdf, mockPath);
        for (var p = 1; p <= 5; p++)
        {
            var path = $"/opt/cursor/artifacts/g78-bijlagen-compare-p{p}-100dpi.png";
            Assert.True(File.Exists(path), $"Missing comparison artifact: {path}");
        }
    }

    private static void EnsurePythonCompareDeps()
    {
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = "python3",
            ArgumentList = { "-m", "pip", "install", "--quiet", "pymupdf", "pillow" },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        using var proc = System.Diagnostics.Process.Start(psi);
        proc!.WaitForExit(180_000);
        Assert.Equal(0, proc.ExitCode);
    }

    private static object ExecutePythonComparison(byte[] samplePdf, string mockPath)
    {
        var samplePath = "/opt/cursor/artifacts/g78-paspoort-bijlagen-sample.pdf";
        File.WriteAllBytes(samplePath, samplePdf);
        var script = """
import sys
try:
    import pymupdf as fitz
except ImportError:
    import fitz
scale = 100 / 72
mat = fitz.Matrix(scale, scale)
mock = fitz.open(sys.argv[1])
sample = fitz.open(sys.argv[2])
from PIL import Image
import io
for i in range(min(5, mock.page_count, sample.page_count)):
    mp = mock[i].get_pixmap(matrix=mat)
    sp = sample[i].get_pixmap(matrix=mat)
    im_m = Image.open(io.BytesIO(mp.tobytes("png")))
    im_s = Image.open(io.BytesIO(sp.tobytes("png")))
    w = im_m.width + im_s.width
    h = max(im_m.height, im_s.height)
    combo = Image.new("RGB", (w, h), (255, 252, 250))
    combo.paste(im_m, (0, 0))
    combo.paste(im_s, (im_m.width, 0))
    out = f"/opt/cursor/artifacts/g78-bijlagen-compare-p{i+1}-100dpi.png"
    combo.save(out)
print("ok")
""";
        var scriptPath = "/tmp/g78-compare.py";
        File.WriteAllText(scriptPath, script);
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = "python3",
            ArgumentList = { scriptPath, mockPath, samplePath },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        using var proc = System.Diagnostics.Process.Start(psi);
        proc!.WaitForExit(120_000);
        if (proc.ExitCode != 0)
        {
            throw new InvalidOperationException(proc.StandardError.ReadToEnd());
        }

        return proc.StandardOutput.ReadToEnd();
    }

    private static void WriteArtifactBytes(string path, byte[] data)
    {
        Directory.CreateDirectory("/opt/cursor/artifacts");
        var tmp = Path.Combine(Path.GetTempPath(), $"artifact-{Guid.NewGuid():N}.bin");
        File.WriteAllBytes(tmp, data);
        for (var attempt = 0; attempt < 4; attempt++)
        {
            try
            {
                File.Copy(tmp, path, overwrite: true);
                File.Delete(tmp);
                return;
            }
            catch (IOException) when (attempt < 3)
            {
                Thread.Sleep(500 << attempt);
            }
        }

        File.Copy(tmp, path, overwrite: true);
        try
        {
            File.Delete(tmp);
        }
        catch
        {
            // best-effort
        }
    }
}
