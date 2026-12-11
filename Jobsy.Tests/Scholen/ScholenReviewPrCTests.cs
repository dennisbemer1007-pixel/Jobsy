using System.Text;
using Jobsy.Core.Authorization;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
namespace Jobsy.Tests.Scholen;

public class ScholenReviewPrCTests
{
    [Theory]
    [InlineData(0, "0 klassen")]
    [InlineData(1, "1 klas")]
    [InlineData(2, "2 klassen")]
    public void DutchCount_formats_plural_rules(int n, string expected)
        => Assert.Equal(expected, DutchCount.Format(n, "klas", "klassen"));

    [Theory]
    [InlineData(0, 3, "0 van 3 collega's hebben 2FA aan")]
    [InlineData(1, 1, "1 van 1 collega heeft 2FA aan")]
    [InlineData(1, 3, "1 van 3 collega's heeft 2FA aan")]
    [InlineData(2, 3, "2 van 3 collega's hebben 2FA aan")]
    public void Mfa_collega_banner_uses_singular_and_plural_correctly(int mfaOn, int total, string expected)
        => Assert.Equal(expected, DutchCount.MfaCollegaBanner(mfaOn, total));

    [Theory]
    [InlineData("Connection", "Samen met anderen")]
    [InlineData("Growth", "Iets goed afmaken")]
    [InlineData("Autonomy", "Zelf kiezen")]
    public void Class_overview_csv_top_value_uses_dutch_b1_not_english_keys(string storedKey, string expectedNl)
    {
        var schoolClass = new SchoolClass { QuestionSet = PupilQuestionSet.Vo };
        var code = new PupilCode
        {
            Status = PupilCodeStatus.Completed,
            Result = new PupilResult { HollandCode = "RIS", TopValue = storedKey, DreamJobKey = "dierenarts" },
            Progress = new PupilProgress { CompletedAtUtc = new DateTime(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc) },
        };
        var row = TeacherClassOverviewCsv.BuildRow(code, schoolClass, "ABC-1234");
        Assert.Equal(expectedNl, row.TopValue);
    }

    [Fact]
    public void Class_overview_csv_rejects_english_schwartz_codes_in_drijfveer_column()
    {
        string[] englishCodes =
        [
            SchwartzValuesCatalog.Autonomy,
            SchwartzValuesCatalog.Connection,
            SchwartzValuesCatalog.Achievement,
            SchwartzValuesCatalog.Stability,
            SchwartzValuesCatalog.Impact,
            "Growth",
        ];
        var schoolClass = new SchoolClass { QuestionSet = PupilQuestionSet.Vo };
        foreach (var code in englishCodes)
        {
            var pupil = new PupilCode
            {
                Status = PupilCodeStatus.Completed,
                Result = new PupilResult { HollandCode = "RIS", TopValue = code },
            };
            var row = TeacherClassOverviewCsv.BuildRow(pupil, schoolClass, "X1Y-Z2W");
            Assert.DoesNotContain(code, row.TopValue, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void Class_overview_csv_preview_matches_first_rows_of_file()
    {
        var schoolClass = new SchoolClass { QuestionSet = PupilQuestionSet.Vo };
        var code = new PupilCode
        {
            Status = PupilCodeStatus.Completed,
            Result = new PupilResult { HollandCode = "RIS", TopValue = "Connection", DreamJobKey = "dierenarts" },
            Progress = new PupilProgress { CompletedAtUtc = new DateTime(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc) },
        };
        var row = TeacherClassOverviewCsv.BuildRow(code, schoolClass, "ABC-1234");
        var bytes = TeacherClassOverviewCsv.BuildFileContent([row]);
        var text = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
        var fileLines = text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var preview = TeacherClassOverviewCsv.PreviewLines([row]);
        Assert.Equal(TeacherClassOverviewCsv.Header, fileLines[0]);
        Assert.Equal(preview[1], fileLines[1]);
        Assert.Contains("Afgerond", row.Status, StringComparison.Ordinal);
        Assert.DoesNotContain("Connection", row.TopValue, StringComparison.Ordinal);
        Assert.DoesNotContain("RIS", row.Interests, StringComparison.Ordinal);
    }

    [Fact]
    public void School_export_log_keys_have_dutch_labels()
    {
        string[] keys =
        [
            "school.export.klasoverzicht-csv",
            "school.export.groepsbeeld-pdf",
            "school.export.alle-paspoorten-pdf",
            "school.export.per-code-csv",
            "school.export.klassentotalen-csv",
            "school.export.ouderstrookjes-pdf",
            "school.export.ouderstrookje-pdf",
            SchoolHandleidingFiles.LeraarLogResource,
            SchoolHandleidingFiles.BeheerderLogResource,
        ];
        foreach (var key in keys)
        {
            Assert.NotEqual(SchoolDownloadLogLabels.DefaultDownloadNl, SchoolDownloadLogLabels.Describe(key, "download"));
        }

        Assert.Equal(
            SchoolDownloadLogLabels.SinglePassportNl,
            SchoolDownloadLogLabels.Describe("school.pupil-code", "pdf"));
        Assert.NotEqual(
            SchoolDownloadLogLabels.DefaultDownloadNl,
            SchoolDownloadLogLabels.Describe("school.codelist", "pdf"));
    }

}
