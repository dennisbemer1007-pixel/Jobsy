using System.Net;
using Jobsy.Core.Scholen.PupilPassport;

namespace Jobsy.Core.Scholen;

/// <summary>G78 passport occupation meta row: mini-meter for everyone; match % only for school staff.</summary>
public static class PupilG78PassportJobMetaHtml
{
    public static string Build(
        int miniMeterParts,
        string? miniMeterLabel,
        int? matchPercent,
        bool showStaffMatchPercent,
        string language)
    {
        var chip = PupilG78MiniMeterChipMarkup.ChipHtml(miniMeterParts, miniMeterLabel);
        if (string.IsNullOrEmpty(chip))
        {
            return chip;
        }

        if (!showStaffMatchPercent || matchPercent is not > 0)
        {
            return chip;
        }

        var template = PupilPassportLocalizedCopy.Get("LeerlingPassport.G78.Jobs.StaffMatchPercent", language);
        var percentText = string.Format(System.Globalization.CultureInfo.InvariantCulture, template, matchPercent.Value);
        return $"""<span class="lp-g78__job-meta-fit">{chip}<span class="lp-g78__job-staff-match" data-testid="g78-staff-match-percent">{WebUtility.HtmlEncode(percentText)}</span></span>""";
    }
}
