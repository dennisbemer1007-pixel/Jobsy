using System.Text;

namespace Jobsy.Core.Scholen;

/// <summary>Responsive static photos under <c>/leerling/werelden/img/</c> (WebP + 390w/780w JPEG fallbacks).</summary>
public static class PupilWereldPhotoCatalog
{
    private static readonly HashSet<string> ResponsiveStems = new(StringComparer.OrdinalIgnoreCase)
    {
        "rif",
        "grot",
        "vuurtoren",
        "lagune",
        "dot-tuin-1",
        "dot-tuin-2",
        "dot-tuin-4",
        "dot-tuin-6",
        "dot-ster-1",
        "dot-ster-2",
        "dot-ster-4",
        "dot-ster-5",
    };

    public static string FileStem(string logicalStem)
        => logicalStem switch
        {
            "koraalrif" => "rif",
            "schatgrot" => "grot",
            _ => logicalStem,
        };

    public static bool HasResponsivePack(string logicalStem)
        => ResponsiveStems.Contains(FileStem(logicalStem));

    public static string CssBackgroundImageSet(string logicalStem)
    {
        var stem = FileStem(logicalStem);
        var path = $"/leerling/werelden/img/{stem}";
        if (!HasResponsivePack(logicalStem))
        {
            return $"url('{path}.jpg')";
        }

        return "image-set("
               + $"url('{path}.webp') type('image/webp'), "
               + $"url('{path}-390w.jpg') 1x, "
               + $"url('{path}-780w.jpg') 2x)";
    }

    public static void AppendCssBackground(StringBuilder sb, string logicalStem, string backgroundPosition)
    {
        sb.Append("background-image:");
        sb.Append(CssBackgroundImageSet(logicalStem));
        sb.Append(";background-position:");
        sb.Append(backgroundPosition);
    }

    public static void AppendPictureImg(
        StringBuilder sb,
        string logicalStem,
        int width,
        int height,
        bool lazy,
        string encodedAlt = "")
    {
        var stem = FileStem(logicalStem);
        var path = $"/leerling/werelden/img/{stem}";
        var lazyAttr = lazy
            ? " loading=\"lazy\" decoding=\"async\""
            : " decoding=\"async\" fetchpriority=\"high\"";

        sb.Append("<picture>");
        if (HasResponsivePack(logicalStem))
        {
            sb.Append("<source type=\"image/webp\" srcset=\"");
            sb.Append(path);
            sb.Append(".webp\" /><img src=\"");
            sb.Append(path);
            sb.Append("-390w.jpg\" srcset=\"");
            sb.Append(path);
            sb.Append("-390w.jpg 390w, ");
            sb.Append(path);
            sb.Append("-780w.jpg 780w\" sizes=\"(max-width: 780px) 390px, 780px\" width=\"");
        }
        else
        {
            sb.Append("<img src=\"");
            sb.Append(path);
            sb.Append(".jpg\" width=\"");
        }

        sb.Append(width.ToString(System.Globalization.CultureInfo.InvariantCulture));
        sb.Append("\" height=\"");
        sb.Append(height.ToString(System.Globalization.CultureInfo.InvariantCulture));
        sb.Append("\" alt=\"");
        sb.Append(encodedAlt);
        sb.Append('"');
        sb.Append(lazyAttr);
        sb.Append(" /></picture>");
    }
}
