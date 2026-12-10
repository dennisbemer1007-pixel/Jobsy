using System.Globalization;
using System.Text;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Time;

namespace Jobsy.Core.Scholen;

public static class TeacherClassOverviewCsv
{
    public const string Header = "code;status;afgerond_op;interesses;belangrijkste_drijfveer;droombaan";

    public sealed record Row(
        string Code,
        string Status,
        string CompletedOn,
        string Interests,
        string TopValue,
        string DreamJob);

    public static Row BuildRow(
        PupilCode code,
        SchoolClass schoolClass,
        string displayCode)
    {
        var result = code.Result;
        var progress = code.Progress;
        var questionSet = schoolClass.QuestionSet;
        var completedOn = "";
        if (code.Status == PupilCodeStatus.Completed)
        {
            var doneUtc = progress?.CompletedAtUtc ?? result?.CompletedAtUtc;
            if (doneUtc is DateTime utc)
            {
                completedOn = AmsterdamTime.ToLocal(utc).ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
            }
        }

        return new Row(
            displayCode,
            StaffScholenExportLabels.StatusNl(code.Status),
            completedOn,
            StaffScholenExportLabels.InterestsCsv(result, progress, questionSet),
            StaffScholenExportLabels.TopValueCsv(result, progress, questionSet),
            StaffScholenExportLabels.DreamJobCsv(result));
    }

    public static string FormatLine(Row row)
        => string.Join(';',
        [
            EscapeCsv(row.Code),
            EscapeCsv(row.Status),
            EscapeCsv(row.CompletedOn),
            EscapeCsv(row.Interests),
            EscapeCsv(row.TopValue),
            EscapeCsv(row.DreamJob),
        ]);

    public static byte[] BuildFileContent(IEnumerable<Row> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Header);
        foreach (var row in rows)
        {
            sb.AppendLine(FormatLine(row));
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    public static IReadOnlyList<string> PreviewLines(IEnumerable<Row> rows, int dataRowCount = 3)
    {
        var lines = new List<string> { Header };
        foreach (var row in rows.Take(dataRowCount))
        {
            lines.Add(FormatLine(row));
        }

        return lines;
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
        }

        return value;
    }
}
