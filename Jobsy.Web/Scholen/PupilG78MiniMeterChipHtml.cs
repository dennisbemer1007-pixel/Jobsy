using Jobsy.Core.Scholen;

namespace Jobsy.Web.Scholen;

internal static class PupilG78MiniMeterChipHtml
{
    internal static string Chip(int matchParts, string? label)
        => PupilG78MiniMeterChipMarkup.ChipHtml(matchParts, label);

    internal static string CoachLine(string? plain)
    {
        if (string.IsNullOrWhiteSpace(plain))
        {
            return "";
        }

        return $"""
            <div class="jpick-lob" data-testid="g78-job-pick-coach">
            <img src="/leerling/werelden/img/kreeft-portret.png" width="32" height="32" alt="" loading="lazy" decoding="async" />
            <p>{System.Net.WebUtility.HtmlEncode(plain)}</p>
            </div>
            """;
    }
}
