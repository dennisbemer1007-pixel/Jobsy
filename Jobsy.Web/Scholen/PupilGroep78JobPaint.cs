using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.Matching;
using Jobsy.Core.Scholen.PupilPassport;

namespace Jobsy.Web.Scholen;

internal static class PupilGroep78JobPaint
{
    /// <summary>Beroepsgroep label for G78 job cards (can differ from scoring when a job fits multiple clusters).</summary>
    internal static string? DisplayBeroepssoortKey(string jobKey)
    {
        var key = jobKey.ToLowerInvariant();
        return key switch
        {
            "fysiotherapeut" => "zorg-mensen",
            "personal-trainer" or "profsporter" => "sport-bewegen",
            "bioloog" => "exact-wetenschap",
            _ => PupilG78CareerScoring.PrimaryBeroepssoortKey(jobKey)
        };
    }

    internal static (string Domain, string Blurb) PickCardCopy(string jobKey, string language)
    {
        var beroep = DisplayBeroepssoortKey(jobKey);
        var domain = beroep is null
            ? ""
            : PupilG78BeroepssoortCatalog.Title(beroep, english: false);
        var blurb = PupilPassportLocalizedCopy.JobBlurb(jobKey, PupilQuestionSet.Groep78, language);
        return (domain, blurb);
    }
    internal static string PickCardImagePath(string jobKey, out bool escoPhoto)
    {
        if (TryGetJobTileImage(jobKey, out var imagePath, out escoPhoto))
        {
            return imagePath;
        }

        escoPhoto = false;
        return PaintImagePath(jobKey);
    }

    /// <summary>Local photorealistic job photo (same path for web tiles and passport).</summary>
    internal static bool TryGetJobTileImage(string? jobKey, out string imagePath, out bool escoPhoto)
    {
        imagePath = "";
        escoPhoto = false;
        if (string.IsNullOrWhiteSpace(jobKey) || PupilG78JobProfileCatalog.TryGet(jobKey) is null)
        {
            return false;
        }

        imagePath = PaintImagePath(jobKey);
        escoPhoto = true;
        return !string.IsNullOrWhiteSpace(imagePath);
    }

    internal static string PaintImagePath(string jobKey) => PupilG78JobPhotoCatalog.PhotoImagePath(jobKey);

    internal static string PaintThemeClass(string? journeyThemeKey)
    {
        var theme = PupilJourneyTheme.NormalizeOrDefault(journeyThemeKey);
        return theme switch
        {
            PupilJourneyTheme.Eilandtuin => "jpick-paint-w-tuin",
            PupilJourneyTheme.Sterrenkust => "jpick-paint-w-ster",
            _ => "jpick-paint-w-zee"
        };
    }
}
