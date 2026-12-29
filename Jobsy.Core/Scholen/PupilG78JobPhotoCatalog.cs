using Jobsy.Core.Media;
using Jobsy.Core.Scholen.Matching;

namespace Jobsy.Core.Scholen;

/// <summary>
/// Groep 7/8 job photos: default ESCO webp (<c>/images/beroepen/{id}.webp</c>),
/// with local young-worker overrides under <c>/leerling/werelden/img/jobs/{jobKey}.webp</c>.
/// See docs/scholen/g78-job-photo-licenses.md for override credits.
/// </summary>
public static class PupilG78JobPhotoCatalog
{
    private const string LocalJobsPrefix = "/leerling/werelden/img/jobs/";

    /// <summary>Jobs with a curated Pexels replacement (older or mismatched ESCO photo).</summary>
    public static IReadOnlySet<string> YoungWorkerOverrideKeys { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "installateur",
        "architect",
        "fotograaf",
        "bakker",
        "bioloog",
        "wetenschapper",
        "verpleegkundige",
        "verzorgende-ig",
        "apotheker",
        "makelaar",
        "marketeer",
        "evenementenorganisator",
        "cabinepersoneel",
    };

    public static bool HasYoungWorkerOverride(string? jobKey)
        => !string.IsNullOrWhiteSpace(jobKey)
           && YoungWorkerOverrideKeys.Contains(jobKey.Trim());

    /// <summary>Public URL for web tiles (override file or ESCO).</summary>
    public static bool TryGetWebPhotoPath(string? jobKey, out string path, out bool isEscoUrl)
    {
        path = "";
        isEscoUrl = false;
        if (PupilG78JobProfileCatalog.TryGet(jobKey) is null)
        {
            return false;
        }

        var key = jobKey!.ToLowerInvariant();
        if (HasYoungWorkerOverride(key))
        {
            path = $"{LocalJobsPrefix}{key}.webp";
            isEscoUrl = true;
            return true;
        }

        var escoUrl = ResolveEscoPhotoUrl(key);
        if (escoUrl is null)
        {
            return false;
        }

        path = escoUrl;
        isEscoUrl = true;
        return true;
    }

    /// <summary>Backward-compatible alias used by paint helpers.</summary>
    public static string PhotoImagePath(string jobKey)
    {
        if (TryGetWebPhotoPath(jobKey, out var path, out _))
        {
            return path;
        }

        return "";
    }

    public static string PaintImagePath(string jobKey) => PhotoImagePath(jobKey);

    /// <summary>
    /// Passport / embed filename: <c>{jobKey}.webp</c> for overrides,
    /// <c>{esco-id}.webp</c> for default ESCO (under Assets/Beroepen).
    /// </summary>
    public static string? PassportPhotoFileName(string? jobKey)
    {
        if (PupilG78JobProfileCatalog.TryGet(jobKey) is null)
        {
            return null;
        }

        var key = jobKey!.ToLowerInvariant();
        if (HasYoungWorkerOverride(key))
        {
            return $"{key}.webp";
        }

        var escoId = OccupationPhotoUrls.ParseEscoId(PupilDreamJobEscoCatalog.TryGetUri(key));
        return escoId is null ? null : $"{escoId}{OccupationPhotoUrls.Extension}";
    }

    public static string? PhotoFileName(string? jobKey) => PassportPhotoFileName(jobKey);

    public static string? PaintFileName(string? jobKey) => PhotoFileName(jobKey);

    public static bool UsesBeroepenEmbed(string? jobKey)
        => PupilG78JobProfileCatalog.TryGet(jobKey) is not null && !HasYoungWorkerOverride(jobKey);

    public static string? ResolveEscoPhotoUrl(string jobKey)
    {
        var uri = PupilDreamJobEscoCatalog.TryGetUri(jobKey);
        return OccupationPhotoUrls.ResolveUrl(uri, null);
    }
}
