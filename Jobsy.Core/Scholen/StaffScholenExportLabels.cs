using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen.PupilPassport;

namespace Jobsy.Core.Scholen;

/// <summary>Plain Dutch labels for teacher/school CSV exports (no English enum names).</summary>
public static class StaffScholenExportLabels
{
    public const string DreamNotChosenNl = "Nog niet gekozen";

    public static string StatusNl(PupilCodeStatus status) => status switch
    {
        PupilCodeStatus.Completed => "Afgerond",
        PupilCodeStatus.InProgress => "Bezig",
        _ => "Nog niet gestart",
    };

    public static string ValueNl(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        var normalized = NormalizeValueKey(key);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return string.Empty;
        }

        var stored = DimensionLabels.MapStored(normalized);
        if (!string.Equals(stored, normalized, StringComparison.Ordinal))
        {
            return stored;
        }

        return normalized switch
        {
            SchwartzValuesCatalog.Autonomy => "Zelf kiezen",
            SchwartzValuesCatalog.Connection => "Samen met anderen",
            SchwartzValuesCatalog.Achievement => "Iets goed afmaken",
            SchwartzValuesCatalog.Stability => "Rust en duidelijkheid",
            SchwartzValuesCatalog.Impact => "Verschil maken",
            _ => DimensionLabels.For(normalized) is { } label
                 && !string.Equals(label, normalized, StringComparison.Ordinal)
                ? label
                : normalized,
        };
    }

    private static string NormalizeValueKey(string key)
    {
        var k = key.Trim();
        return string.Equals(k, "Growth", StringComparison.OrdinalIgnoreCase)
            ? SchwartzValuesCatalog.Achievement
            : k;
    }

    public static string InterestsCsv(PupilResult? result, PupilProgress? progress, PupilQuestionSet questionSet)
    {
        if (questionSet == PupilQuestionSet.Groep78)
        {
            var code = PupilG78StaffResultsDisplay.InterestHollandCode(result, progress, questionSet);
            if (string.IsNullOrWhiteSpace(code))
            {
                return PupilG78Signal.NoClearPictureNl;
            }

            return RiasecKidLabels.NlWordsFromHollandCode(code);
        }

        var holland = result?.HollandCode;
        if (string.IsNullOrWhiteSpace(holland))
        {
            return questionSet == PupilQuestionSet.Groep78
                ? PupilG78Signal.NoClearPictureNl
                : string.Empty;
        }

        return RiasecKidLabels.NlWordsFromHollandCode(holland);
    }

    public static string TopValueCsv(PupilResult? result, PupilProgress? progress, PupilQuestionSet questionSet)
    {
        var key = PupilG78StaffResultsDisplay.TopValueKey(result, progress, questionSet);
        if (!string.IsNullOrWhiteSpace(key))
        {
            return ValueNl(key);
        }

        if (questionSet == PupilQuestionSet.Groep78 && result is not null)
        {
            return PupilG78Signal.NoClearPictureNl;
        }

        return ValueNl(result?.TopValue);
    }

    public static string DreamJobCsv(PupilResult? result)
    {
        var key = result?.DreamJobKey;
        if (string.IsNullOrWhiteSpace(key))
        {
            return DreamNotChosenNl;
        }

        var title = PupilPassportLocalizedCopy.JobTitle(key, "nl");
        return string.IsNullOrWhiteSpace(title) || string.Equals(title, key, StringComparison.OrdinalIgnoreCase)
            ? DreamNotChosenNl
            : title;
    }
}
