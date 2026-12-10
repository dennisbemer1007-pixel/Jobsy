using System.Text.RegularExpressions;
using Jobsy.Core.Careers;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilOccupationDayGroep78SsrTests
{
    private const string BioloogEscoId = "eee68e13-8248-43bb-a9fb-959832a6c217";
    private static readonly PupilQuestionSetRegistry Registry = new();

    [Fact]
    public void Bioloog_page_uses_b1_copy_without_english_jargon()
    {
        var culture = CreateCulture();
        var html = PupilOccupationDaySsrHtml.BuildGroep78(
            culture,
            jobKey: "bioloog",
            jobTitleNl: "Bioloog",
            journeyThemeKey: "zee",
            registry: Registry);

        Assert.Contains("Je telt hoeveel vogels er in het bos zijn.", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Gathering", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("specimen", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("organisme", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("<time", html, StringComparison.Ordinal);
        Assert.Contains("datetime=\"09:30\"", html, StringComparison.Ordinal);
        Assert.Contains("datetime=\"11:00\"", html, StringComparison.Ordinal);
        Assert.Contains("datetime=\"15:30\"", html, StringComparison.Ordinal);
        Assert.Contains("href=\"/leerling/droombaan\"", html, StringComparison.Ordinal);
        Assert.Contains(PupilG78JobDayB1Catalog.PageTexts.Kreeft, html, StringComparison.Ordinal);
    }

    [Fact]
    public void Unknown_job_shows_geen_verhaal_text()
    {
        var culture = CreateCulture();
        var html = PupilOccupationDaySsrHtml.BuildGroep78(
            culture,
            jobKey: null,
            jobTitleNl: "Onbekend beroep",
            journeyThemeKey: "sterrenkust",
            registry: Registry);

        Assert.Contains(PupilG78JobDayB1Catalog.PageTexts.GeenVerhaal, html, StringComparison.Ordinal);
        Assert.DoesNotContain("Gathering", html, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Esco_id_resolves_to_catalog_job_key_for_bioloog()
    {
        Assert.Equal("bioloog", OccupationDayEscoResolve.JobKeyFromEscoId(BioloogEscoId));
    }

    [Fact]
    public void Coach_markup_appears_once_per_channel_and_back_uses_qfoot_button()
    {
        var culture = CreateCulture();
        var html = PupilOccupationDaySsrHtml.BuildGroep78(
            culture,
            jobKey: "kok",
            jobTitleNl: "Kok",
            journeyThemeKey: "zee",
            registry: Registry);

        Assert.Single(Regex.Matches(html, "data-testid=\"ll-g78-coach\"", RegexOptions.None).Cast<Match>());
        Assert.Single(Regex.Matches(html, "data-testid=\"ll-g78-coach-mobile\"", RegexOptions.None).Cast<Match>());
        Assert.Contains("class=\"qfoot\"", html, StringComparison.Ordinal);
        Assert.Contains("ll-g78-dream-band", html, StringComparison.Ordinal);
        Assert.Contains("data-testid=\"leerling-g78-journey\"", html, StringComparison.Ordinal);
        Assert.Contains("is-cur", html, StringComparison.Ordinal);
        var journeyPos = html.IndexOf("data-testid=\"leerling-g78-journey\"", StringComparison.Ordinal);
        var tasksTitlePos = html.IndexOf("id=\"day-tasks-title\"", StringComparison.Ordinal);
        Assert.True(journeyPos >= 0 && journeyPos < tasksTitlePos);
        Assert.DoesNotContain("ll-g78-world-band", html, StringComparison.Ordinal);
        Assert.DoesNotContain("ll-g78-day-scene", html, StringComparison.Ordinal);
        Assert.DoesNotContain("ll-g78-day-card", html, StringComparison.Ordinal);
        Assert.Contains("class=\"card ll-dream-ssr card-deco\"", html, StringComparison.Ordinal);
        Assert.Contains("btn btn-ghost", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Bioloog_page_includes_droombaan_tile_job_photo_with_alt()
    {
        var culture = CreateCulture();
        var html = PupilOccupationDaySsrHtml.BuildGroep78(
            culture,
            jobKey: "bioloog",
            jobTitleNl: "Bioloog",
            journeyThemeKey: "zee",
            registry: Registry);

        Assert.Contains("class=\"ll-g78-day-hero\"", html, StringComparison.Ordinal);
        Assert.Contains("data-testid=\"leerling-occupation-day-photo\"", html, StringComparison.Ordinal);
        Assert.Contains("class=\"jpick-paint", html, StringComparison.Ordinal);
        Assert.Contains("aria-label=\"Bioloog\"", html, StringComparison.Ordinal);
        Assert.Contains(PupilGroep78MockHtml.JobPickPaintImgOnError, html, StringComparison.Ordinal);
        Assert.DoesNotContain("alt=\"Bioloog\"", html, StringComparison.Ordinal);
        Assert.Contains("class=\"jpick-explore-title\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("ll-g78-day-sub", html, StringComparison.Ordinal);
        var introPos = html.IndexOf("Zo kan een dag eruitzien", StringComparison.Ordinal);
        var photoPos = html.IndexOf("leerling-occupation-day-photo", StringComparison.Ordinal);
        var titlePos = html.IndexOf("id=\"day-title\"", StringComparison.Ordinal);
        Assert.True(titlePos < photoPos && photoPos < introPos, "photo must sit between title and intro");
    }

    [Fact]
    public void Geen_verhaal_page_has_no_job_photo_frame()
    {
        var culture = CreateCulture();
        var html = PupilOccupationDaySsrHtml.BuildGroep78(
            culture,
            jobKey: null,
            jobTitleNl: "Onbekend beroep",
            journeyThemeKey: "zee",
            registry: Registry);

        Assert.DoesNotContain("leerling-occupation-day-photo", html, StringComparison.Ordinal);
        Assert.DoesNotContain("jpick-paint", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Occupation_day_dream_band_has_no_world_illustration_background()
    {
        var culture = CreateCulture();
        var html = PupilOccupationDaySsrHtml.BuildGroep78(
            culture,
            jobKey: "brandweer",
            jobTitleNl: "Brandweerman/-vrouw",
            journeyThemeKey: "sterrenkust",
            registry: Registry);

        Assert.Contains("""class="ll-g78-day-title-keep">Brandweerman/-vrouw</span>""", html, StringComparison.Ordinal);
        Assert.Contains("ll-g78-dream-band--occupation-day", html, StringComparison.Ordinal);
        var bandOpen = html.IndexOf("ll-g78-dream-band--occupation-day", StringComparison.Ordinal);
        Assert.True(bandOpen >= 0);
        var bandClose = html.IndexOf('>', bandOpen);
        var bandTag = html.Substring(bandOpen, bandClose - bandOpen);
        Assert.DoesNotContain("style=", bandTag, StringComparison.Ordinal);
        Assert.DoesNotContain("/leerling/werelden/", bandTag, StringComparison.Ordinal);
        Assert.Contains("data-testid=\"leerling-g78-journey\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Droombaan_pick_still_has_world_background_in_dream_band()
    {
        var culture = CreateCulture();
        var story = new PupilStoryViewDto("T", "B", [], [], []);
        var model = new PupilDroombaanPageModel(
            new PupilResultPageDto(
                "8B",
                "X",
                "School",
                story,
                [],
                [],
                null,
                null,
                QuestionSet: PupilQuestionSet.Groep78,
                JobSuggestions: null),
            null,
            "",
            null);

        var html = PupilDroombaanSsrHtml.BuildBody(
            model,
            culture,
            "",
            useGroep78Shell: true,
            journeyThemeKey: "sterrenkust",
            registry: Registry,
            forceJobPick: true);

        Assert.DoesNotContain("ll-g78-dream-band--occupation-day", html, StringComparison.Ordinal);
        Assert.Contains("ll-g78-dream-band", html, StringComparison.Ordinal);
        Assert.Contains("background-image:", html, StringComparison.Ordinal);
    }

    [Fact]
    public void Pupil_ssr_stylesheets_include_g78_theme_css_for_occupation_day()
    {
        var sheets = PageAssetCatalog.StylesheetsForPupilSsr("/leerling/beroep/eee68e13-8248-43bb-a9fb-959832a6c217/dag");
        Assert.Contains(
            sheets,
            s => s.Contains("leerling-werelden-kies.css", StringComparison.Ordinal));
        Assert.DoesNotContain(
            sheets,
            s => s.Contains("occupation-day.css", StringComparison.Ordinal));
    }

    [Fact]
    public void Job_title_without_slash_hyphen_stays_plain_text()
    {
        var html = PupilOccupationDaySsrHtml.JobTitleLineBreakHtml("Bioloog");
        Assert.Equal("Bioloog", html);
        Assert.DoesNotContain("ll-g78-day-title-keep", html, StringComparison.Ordinal);
    }

    private static CultureState CreateCulture() => PassportDayLinkScreenshotHarness.CreateCulture();
}
