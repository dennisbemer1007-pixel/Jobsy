using System.Collections.Concurrent;
using Jobsy.Core.Media;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.Matching;
using Jobsy.Infrastructure.Media;
using SkiaSharp;

namespace Jobsy.Infrastructure.Scholen.Passport;

/// <summary>
/// Job images for the passport: ESCO embed (<c>Assets/Beroepen</c>) or young-worker override (<c>Assets/JobPhoto</c>).
/// A test keeps embeds equal to wwwroot (<c>images/beroepen</c> or <c>leerling/werelden/img/jobs</c>).
/// </summary>
internal static class PupilPassportJobPhotos
{
    internal const string BeroepenPrefix = "Jobsy.Infrastructure.Assets.Beroepen.";
    internal const string JobPhotoPrefix = "Jobsy.Infrastructure.Assets.JobPhoto.";

    /// <summary>Same framing as the web cards: 4:3, <c>object-position: center 12%</c> for illustrations.</summary>
    private const double AspectRatio = 4.0 / 3.0;
    private const double VerticalFocus = 0.12;

    private static readonly ConcurrentDictionary<string, byte[]> Cropped = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The cropped job image, or null when this job has none.</summary>
    internal static byte[]? TryGet(string? jobKey)
    {
        var file = PupilG78JobPhotoCatalog.PassportPhotoFileName(jobKey);
        if (file is null)
        {
            return null;
        }

        var cacheKey = (PupilG78JobPhotoCatalog.HasYoungWorkerOverride(jobKey) ? "job:" : "esco:") + file;
        var image = Cropped.GetOrAdd(cacheKey, _ => Load(jobKey, file));
        return image.Length == 0 ? null : image;
    }

    private static byte[] Load(string? jobKey, string fileName)
    {
        var prefix = PupilG78JobPhotoCatalog.HasYoungWorkerOverride(jobKey)
            ? JobPhotoPrefix
            : BeroepenPrefix;
        using var stream = typeof(PupilPassportJobPhotos).Assembly
            .GetManifestResourceStream($"{prefix}{fileName}");
        if (stream is null)
        {
            return [];
        }

        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        using var source = SkiaImageCodec.Decode(buffer.ToArray());
        var height = Math.Min(source.Height, (int)Math.Round(source.Width / AspectRatio));
        var top = (int)Math.Round((source.Height - height) * VerticalFocus);
        using var crop = new SKBitmap();
        return source.ExtractSubset(crop, SKRectI.Create(0, top, source.Width, height))
            ? SkiaImageCodec.EncodeWebp(crop, 90)
            : [];
    }
}
