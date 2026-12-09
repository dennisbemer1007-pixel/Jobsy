using System.Net;

namespace Jobsy.Core.Scholen;

/// <summary>HTML for the groep 7/8 subtiel mini-meter chip (no pupil-facing numbers).</summary>
public static class PupilG78MiniMeterChipMarkup
{
    private const string GaugeZones =
        """<path d="M 4.0 48.8 A 46 46 0 0 1 26.0 10.8 L 35.9 27.0 A 27 27 0 0 0 23.0 49.3 Z" fill="#fbf1da" stroke="#e3d2aa" stroke-width="1.2"/><path d="M 28.1 9.6 A 46 46 0 0 1 71.9 9.6 L 62.9 26.3 A 27 27 0 0 0 37.1 26.3 Z" fill="#f3d68c" stroke="#cfae57" stroke-width="1.2"/><path d="M 74.0 10.8 A 46 46 0 0 1 96.0 48.8 L 77.0 49.3 A 27 27 0 0 0 64.1 27.0 Z" fill="#e0ad45" stroke="#b98d2c" stroke-width="1.2"/>""";

    private const string NeedleLeft =
        """<path d="M 48.4 52.8 L 16.2 30.5 L 51.6 47.2 Z" fill="#0a2044"/>""";

    private const string NeedleMiddle =
        """<path d="M 46.8 50.0 L 50.0 11.0 L 53.2 50.0 Z" fill="#0a2044"/>""";

    private const string NeedleRight =
        """<path d="M 48.4 47.2 L 83.8 30.5 L 51.6 52.8 Z" fill="#0a2044"/>""";

    private const string Hub =
        """<circle cx="50" cy="50" r="6" fill="#0a2044"/><circle cx="50" cy="50" r="2.4" fill="#f6e3b0"/>""";

    public static string ChipHtml(int matchParts, string? label)
    {
        if (matchParts is < 1 or > 3 || string.IsNullOrWhiteSpace(label))
        {
            return "";
        }

        var needle = matchParts switch
        {
            1 => NeedleLeft,
            2 => NeedleMiddle,
            _ => NeedleRight
        };

        var svg =
            $"""<svg class="g78-mini-meter__gauge" viewBox="0 0 100 56" width="46" height="26" aria-hidden="true">{GaugeZones}{needle}{Hub}</svg>""";

        return $"""<span class="g78-mini-meter chip-meter" data-testid="g78-mini-meter-chip">{svg}<span>{WebUtility.HtmlEncode(label)}</span></span>""";
    }
}
