using System.Collections.Concurrent;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Media;
using SkiaSharp;

namespace Jobsy.Infrastructure.Scholen.Passport;

/// <summary>
/// Job images for the passport: local photorealistic webp (same files as groep 7/8 web cards).
/// Embedded, because the API image does not contain Jobsy.Web's wwwroot;
/// a test keeps them equal to <c>wwwroot/leerling/werelden/img/jobs</c>.
/// </summary>
internal static class PupilPassportJobPhotos
{
    internal const string ResourcePrefix = "Jobsy.Infrastructure.Assets.JobPhoto.";

    /// <summary>Same framing as the web cards: 4:3, <c>object-position: center 12%</c> for illustrations.</summary>
    private const double AspectRatio = 4.0 / 3.0;
    private const double VerticalFocus = 0.12;

    private static readonly ConcurrentDictionary<string, byte[]> Cropped = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The cropped job image, or null when this job has none.</summary>
    internal static byte[]? TryGet(string? jobKey)
    {
        var file = PupilG78JobPhotoCatalog.PhotoFileName(jobKey);
        if (file is null)
        {
            return null;
        }

        var image = Cropped.GetOrAdd(file, Load);
        return image.Length == 0 ? null : image;
    }

    private static byte[] Load(string fileName)
    {
        using var stream = typeof(PupilPassportJobPhotos).Assembly
            .GetManifestResourceStream($"{ResourcePrefix}{fileName}");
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
