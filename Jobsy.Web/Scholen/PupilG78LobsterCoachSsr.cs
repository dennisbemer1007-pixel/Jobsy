using System.Text;
using System.Text.Json;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>Moving lobster coach markup for groep 7/8 SSR pages (welcome screen first).</summary>
public static class PupilG78LobsterCoachSsr
{
    public sealed record LobsterCopy(
        string LobsterName,
        string Aria,
        string Hint,
        string Close,
        string Next,
        string ProgressTemplate,
        string Line1Named,
        string Line1Anon,
        string Line2,
        string Line3,
        string Line4,
        string Saved,
        string Cleared);

    public static LobsterCopy CopyFrom(CultureState culture)
        => new(
            culture["Leerling.Lobster.Name"],
            culture["Leerling.Lobster.Aria"],
            culture["Leerling.Lobster.Hint"],
            culture["Leerling.Lobster.Close"],
            culture["Leerling.Lobster.Next"],
            culture["Leerling.Lobster.Progress"],
            culture["Leerling.Welkom.Lobster.1.Named"],
            culture["Leerling.Welkom.Lobster.1.Anon"],
            culture["Leerling.Welkom.Lobster.2"],
            culture["Leerling.Welkom.Lobster.3"],
            culture["Leerling.Welkom.Lobster.4"],
            culture["Leerling.Welkom.Lobster.Saved"],
            culture["Leerling.Welkom.Lobster.Cleared"]);

    public static string Render(CultureState culture)
        => Render(CopyFrom(culture));

    public static string Render(LobsterCopy copy)
    {
        var linesJson = JsonSerializer.Serialize(new[] { copy.Line1Anon, copy.Line2, copy.Line3, copy.Line4 });
        var arm = WwwrootAssetCatalog.UrlLeadingSlash("images/kreeft/beweegt/arm.webp");
        var body = WwwrootAssetCatalog.UrlLeadingSlash("images/kreeft/beweegt/body.webp");
        var eyes = WwwrootAssetCatalog.UrlLeadingSlash("images/kreeft/beweegt/eyes-closed.webp");

        var sb = new StringBuilder();
        sb.Append("<aside class=\"lob-coach\" data-lob-coach aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.LobsterName));
        sb.Append("\" data-lob-lines=\"");
        sb.Append(PupilLeerlingSsrParts.E(linesJson));
        sb.Append("\" data-lob-line1-named=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Line1Named));
        sb.Append("\" data-lob-line1-anon=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Line1Anon));
        sb.Append("\" data-lob-saved=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Saved));
        sb.Append("\" data-lob-cleared=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Cleared));
        sb.Append("\" data-lob-progress-tpl=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.ProgressTemplate));
        sb.Append("\">");
        sb.Append("<div class=\"lob-talk\" id=\"lobTalk\" data-lob-talk role=\"group\" aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.LobsterName));
        sb.Append("\">");
        sb.Append("<button type=\"button\" class=\"lob-x\" data-lob-close aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Close));
        sb.Append("\"><svg viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" aria-hidden=\"true\"><path d=\"M6 6l12 12M18 6 6 18\"/></svg></button>");
        sb.Append("<span class=\"lob-who\">");
        sb.Append(PupilLeerlingSsrParts.E(copy.LobsterName));
        sb.Append("</span><p class=\"lob-text\" data-lob-text aria-live=\"polite\"></p>");
        sb.Append("<span class=\"wk-sr\" data-lob-progress></span>");
        sb.Append("""<div class="lob-foot"><span class="lob-dots" data-lob-dots aria-hidden="true"><i></i><i></i><i></i><i></i></span><button type="button" class="lob-next" data-lob-next>""");
        sb.Append(PupilLeerlingSsrParts.E(copy.Next));
        sb.Append("</button></div></div>");
        sb.Append("<button type=\"button\" class=\"lob-btn\" data-lob-btn aria-expanded=\"false\" aria-controls=\"lobTalk\" aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Aria));
        sb.Append("\"><span class=\"lob-hint\" aria-hidden=\"true\">");
        sb.Append(PupilLeerlingSsrParts.E(copy.Hint));
        sb.Append("</span><span class=\"lob-shadow\" aria-hidden=\"true\"></span><span class=\"lob-stage\" aria-hidden=\"true\">");
        sb.Append("<img class=\"lob-arm\" src=\"");
        sb.Append(PupilLeerlingSsrParts.E(arm));
        sb.Append("\" alt=\"\" loading=\"eager\" decoding=\"async\" width=\"360\" height=\"360\" />");
        sb.Append("<img class=\"lob-body\" src=\"");
        sb.Append(PupilLeerlingSsrParts.E(body));
        sb.Append("\" alt=\"\" loading=\"eager\" decoding=\"async\" width=\"360\" height=\"360\" />");
        sb.Append("<img class=\"lob-eyes\" src=\"");
        sb.Append(PupilLeerlingSsrParts.E(eyes));
        sb.Append("\" alt=\"\" loading=\"eager\" decoding=\"async\" width=\"360\" height=\"360\" />");
        sb.Append("</span></button></aside>");
        return sb.ToString();
    }

    /// <summary>Single-line coach copy on journey pages (vakken, resultaat, route, wereld).</summary>
    public static string RenderJourney(CultureState culture, string line)
        => RenderJourney(CopyFrom(culture), line);

    public static string RenderJourney(LobsterCopy copy, string line)
    {
        var linesJson = JsonSerializer.Serialize(new[] { line });
        var arm = WwwrootAssetCatalog.UrlLeadingSlash("images/kreeft/beweegt/arm.webp");
        var body = WwwrootAssetCatalog.UrlLeadingSlash("images/kreeft/beweegt/body.webp");
        var eyes = WwwrootAssetCatalog.UrlLeadingSlash("images/kreeft/beweegt/eyes-closed.webp");

        var sb = new StringBuilder();
        sb.Append("<aside class=\"lob-coach\" data-lob-coach data-lob-mode=\"journey\" aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.LobsterName));
        sb.Append("\" data-lob-lines=\"");
        sb.Append(PupilLeerlingSsrParts.E(linesJson));
        sb.Append("\" data-lob-close-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Close));
        sb.Append("\" data-lob-hint=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Hint));
        sb.Append("\">");
        sb.Append("<div class=\"lob-talk\" id=\"lobTalk\" data-lob-talk role=\"group\" aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.LobsterName));
        sb.Append("\">");
        sb.Append("<button type=\"button\" class=\"lob-x\" data-lob-close aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Close));
        sb.Append("\"><svg viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.6\" stroke-linecap=\"round\" aria-hidden=\"true\"><path d=\"M6 6l12 12M18 6 6 18\"/></svg></button>");
        sb.Append("<span class=\"lob-who\">");
        sb.Append(PupilLeerlingSsrParts.E(copy.LobsterName));
        sb.Append("</span><p class=\"lob-text\" data-lob-text aria-live=\"polite\">");
        sb.Append(PupilLeerlingSsrParts.E(line));
        sb.Append("</p>");
        sb.Append("""<div class="lob-foot" hidden aria-hidden="true"></div></div>""");
        sb.Append("<button type=\"button\" class=\"lob-btn\" data-lob-btn aria-expanded=\"false\" aria-controls=\"lobTalk\" aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(copy.Aria));
        sb.Append("\"><span class=\"lob-hint\" aria-hidden=\"true\">");
        sb.Append(PupilLeerlingSsrParts.E(copy.Hint));
        sb.Append("</span><span class=\"lob-shadow\" aria-hidden=\"true\"></span><span class=\"lob-stage\" aria-hidden=\"true\">");
        sb.Append("<img class=\"lob-arm\" src=\"");
        sb.Append(PupilLeerlingSsrParts.E(arm));
        sb.Append("\" alt=\"\" loading=\"eager\" decoding=\"async\" width=\"360\" height=\"360\" />");
        sb.Append("<img class=\"lob-body\" src=\"");
        sb.Append(PupilLeerlingSsrParts.E(body));
        sb.Append("\" alt=\"\" loading=\"eager\" decoding=\"async\" width=\"360\" height=\"360\" />");
        sb.Append("<img class=\"lob-eyes\" src=\"");
        sb.Append(PupilLeerlingSsrParts.E(eyes));
        sb.Append("\" alt=\"\" loading=\"eager\" decoding=\"async\" width=\"360\" height=\"360\" />");
        sb.Append("</span></button></aside>");
        return sb.ToString();
    }
}
