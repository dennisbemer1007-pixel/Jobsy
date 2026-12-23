using System.Collections.Concurrent;
using Jobsy.Core.Media;
using Jobsy.Core.Scholen.Matching;
using Jobsy.Infrastructure.Media;
using SkiaSharp;

namespace Jobsy.Infrastructure.Scholen.Passport;

/// <summary>
/// Occupation photos for the passport. Embedded, because the API image does not contain Jobsy.Web's wwwroot;
/// a test keeps them equal to <c>wwwroot/images/beroepen</c>.
/// </summary>
internal static class PupilPassportJobPhotos
{
    internal const string ResourcePrefix = "Jobsy.Infrastructure.Assets.Beroepen.";

    /// <summary>Same framing as the web cards: 4:3, <c>object-position: center 12%</c>, so faces stay in view.</summary>
    private const double AspectRatio = 4.0 / 3.0;
    private const double VerticalFocus = 0.12;

    private static readonly ConcurrentDictionary<string, byte[]> Cropped = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The cropped job photo, or null when this job has none.</summary>
    internal static byte[]? TryGet(string? jobKey)
    {
        var escoId = OccupationPhotoUrls.ParseEscoId(PupilDreamJobEscoCatalog.TryGetUri(jobKey));
        if (escoId is null)
        {
            return null;
        }

        var image = Cropped.GetOrAdd(escoId, Load);
        return image.Length == 0 ? null : image;
    }

    private static byte[] Load(string escoId)
    {
        using var stream = typeof(PupilPassportJobPhotos).Assembly
            .GetManifestResourceStream($"{ResourcePrefix}{escoId}{OccupationPhotoUrls.Extension}");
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
