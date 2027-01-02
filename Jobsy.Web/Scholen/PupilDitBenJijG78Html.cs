using System.Text;
using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Web.Localization;
using Jobsy.Web.Passport;

namespace Jobsy.Web.Scholen;

/// <summary>
/// Groep 7/8 "Dit ben jij", built literally from the approved mockup. Every sentence comes from
/// <see cref="PupilG78PortraitDto"/>; this file only decides where it goes.
/// </summary>
internal static partial class PupilDitBenJijG78Html
{
    private const string SpeakerLoud =
        """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M11 5 6 9H3v6h3l5 4V5z"/><path d="M15.5 8.5a5 5 0 0 1 0 7"/><path d="M18.8 5.5a9 9 0 0 1 0 13"/></svg>""";

    private const string SpeakerSoft =
        """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M11 5 6 9H3v6h3l5 4V5z"/><path d="M15.5 8.5a5 5 0 0 1 0 7"/></svg>""";

    private const string Star =
        """<svg viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><path d="M12 2l2.6 6.3L21 9l-5 4.2 1.6 6.6L12 16.3 6.4 19.8 8 13.2 3 9l6.4-.7L12 2z"/></svg>""";

    private const string Sprout =
        """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 22v-9"/><path d="M12 13C12 8.5 8 5 3 5c0 5 3.5 8 9 8Z"/><path d="M12 13c0-4.5 4-8 9-8 0 5-3.5 8-9 8Z"/></svg>""";

    private sealed record ThemeLook(string Modifier, string TitleKey, string SubKey, string IconPaths);

    private static readonly Dictionary<string, ThemeLook> Looks = new(StringComparer.Ordinal)
    {
        ["competence"] = new(
            "gold", "Leerling.G78.Result.Theme.Competence", "Leerling.G78.Result.Theme.Competence.Sub",
            """<circle cx="12" cy="12" r="9"/><path d="m15.5 8.5-2.3 5.2-5.2 2.3 2.3-5.2 5.2-2.3Z"/>"""),
        ["riasec"] = new(
            "coral", "Leerling.G78.Result.Theme.Riasec", "Leerling.G78.Result.Theme.Riasec.Sub",
            """<path d="M14.7 6.3a1 1 0 0 0 0 1.4l1.6 1.6a1 1 0 0 0 1.4 0l3.77-3.77a6 6 0 0 1-7.94 7.94l-6.91 6.91a2.12 2.12 0 0 1-3-3l6.91-6.91a6 6 0 0 1 7.94-7.94l-3.76 3.76z"/>"""),
        ["values"] = new(
            "teal", "Leerling.G78.Result.Theme.Values", "Leerling.G78.Result.Theme.Values.Sub",
            """<path d="M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z"/>"""),
        ["culture"] = new(
            "sage", "Leerling.G78.Result.Theme.Culture", "Leerling.G78.Result.Theme.Culture.Sub",
            """<path d="M3 10.5 12 3l9 7.5"/><path d="M5 9.5V20a1 1 0 0 0 1 1h12a1 1 0 0 0 1-1V9.5"/><path d="M9 21v-6h6v6"/>"""),
    };

    /// <summary>Icons from the mockup; everything else falls back to the chip icons of the likes screen.</summary>
    private static readonly Dictionary<string, string> MockupIcons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["engels"] = """<circle cx="12" cy="12" r="10"/><path d="M2 12h20"/><path d="M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z"/>""",
        ["mode"] = """<path d="M20.38 3.46 16 2a4 4 0 0 1-8 0L3.62 3.46a2 2 0 0 0-1.34 2.23l.58 3.47a1 1 0 0 0 .99.84H6v10c0 1.1.9 2 2 2h8a2 2 0 0 0 2-2V10h2.15a1 1 0 0 0 .99-.84l.58-3.47a2 2 0 0 0-1.34-2.23z"/>""",
        ["autos"] = """<path d="M19 17h2c.6 0 1-.4 1-1v-3c0-.9-.7-1.7-1.5-1.9L18 10l-2-4H8L6 10l-2.5 1.1C2.7 11.3 2 12.1 2 13v3c0 .6.4 1 1 1h2"/><circle cx="7" cy="17" r="2"/><circle cx="17" cy="17" r="2"/>""",
        ["koken"] = """<path d="M6 13.87A4 4 0 0 1 7.41 6a5.11 5.11 0 0 1 1.05-1.54 5 5 0 0 1 7.08 0A5.11 5.11 0 0 1 16.59 6 4 4 0 0 1 18 13.87V21H6Z"/><line x1="6" y1="17" x2="18" y2="17"/>""",
    };

    private static readonly Dictionary<string, string> SubjectChipIcon = new(StringComparer.OrdinalIgnoreCase)
    {
        ["rekenen"] = "rekenen",
        ["lezen"] = "lezen",
        ["taal"] = "lezen",
        ["spelling"] = "lezen",
        ["schrijven"] = "tekenen",
        ["aardrijkskunde"] = "talen",
        ["geschiedenis"] = "lezen",
        ["natuur-techniek"] = "techniek",
        ["tekenen"] = "tekenen",
        ["muziek"] = "muziek",
        ["gym"] = "sport",
    };

    public static string Build(
        PupilResultPageDto result,
        CultureState culture,
        string? themeKey,
        string scoringVersion,
        bool passportV2,
        string pdfHref,
        PupilProgressStateDto? progress)
    {
        var portrait = result.G78Portrait ?? FromStory(result);
        var sb = new StringBuilder(24_000);
        sb.Append("""<main class="dbj" data-testid="leerling-dit-ben-jij" data-ll-theme=""").Append('"').Append(E(themeKey ?? "")).Append("\">");
        AppendHero(sb, result, portrait, culture, themeKey, scoringVersion, progress);
        AppendThemes(sb, portrait, culture);
        AppendPersonality(sb, portrait, culture);
        AppendSkills(sb, portrait, culture);
        AppendGrowth(sb, portrait, culture);
        AppendWorkPreferences(sb, portrait, culture);
        AppendHappy(sb, portrait, culture);
        AppendJobs(sb, result, portrait, culture);
        AppendNext(sb, culture, passportV2, pdfHref, progress?.FeedbackGegeven == true);
        AppendClosing(sb, culture);
        return sb.Append("</main>").ToString();
    }

    private static void AppendHero(
        StringBuilder sb,
        PupilResultPageDto result,
        PupilG78PortraitDto portrait,
        CultureState culture,
        string? themeKey,
        string scoringVersion,
        PupilProgressStateDto? progress)
    {
        // The last g78-3 paragraph is about values, which the theme card right below already tells.
        var paragraphs = string.Equals(scoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal)
            ? portrait.StoryParagraphs.Take(2).ToList()
            : portrait.StoryParagraphs;
        var title = culture["Leerling.G78.Result.HeroTitle"];

        sb.Append("<section class=\"dbj-hero\" aria-label=\"").Append(E(culture["LeerlingStory.Title"])).Append("\"><div class=\"dbj-hero__content\">");
        sb.Append("<span class=\"dbj-hero__badge\">").Append(Star)
            .Append(E(culture.Format("Leerling.G78.Result.Badge", PupilLeerlingSsrFrame.JourneyThemeName(themeKey)))).Append("</span>");
        sb.Append("<h1 class=\"dbj-hero__title\">").Append(E(title)).Append("</h1>");
        if (portrait.HeroLead.Length > 0)
        {
            sb.Append("<p class=\"dbj-hero__lead\">").Append(E(portrait.HeroLead)).Append("</p>");
        }

        if (paragraphs.Count > 0)
        {
            sb.Append("<div class=\"dbj-hero__story\" data-testid=\"ll-g78-result-story\">");
            foreach (var paragraph in paragraphs)
            {
                sb.Append("<p>").Append(Emphasized(paragraph)).Append("</p>");
            }

            sb.Append("</div><div class=\"dbj-hero__actions\">");
            var spoken = string.Join(' ', paragraphs.Prepend(portrait.HeroLead.Length > 0 ? portrait.HeroLead + "." : "").Prepend(title));
            AppendSpeak(sb, culture, spoken, "ll-story", culture["Leerling.G78.Result.ReadStory"], about: null, primary: true);
            sb.Append("</div>");
        }

        var coachLabel = PupilG78DitBenJijCoach.CoachCultureKey(result, progress);
        var coach = coachLabel == PupilG78DitBenJijCoach.DefaultCoachLabel && portrait.CoachLine.Length > 0
            ? portrait.CoachLine
            : culture[coachLabel];
        sb.Append("</div><aside class=\"dbj-hero__coach\" aria-label=\"Lobsy\" data-testid=\"ll-g78-coach\"><div class=\"dbj-coach-bubble\"><div class=\"dbj-coach-bubble__who\">")
            .Append(E(culture["Leerling.G78.Result.CoachWho"])).Append("</div><div>").Append(E(coach)).Append("</div></div>");
        sb.Append("<img class=\"dbj-hero__lobster\" src=\"/leerling/werelden/img/kreeft-welkom.png\" width=\"270\" height=\"270\" alt=\"")
            .Append(E(culture["Leerling.G78.Result.LobsterAlt"])).Append("\" /></aside></section>");
    }

    private static void AppendThemes(StringBuilder sb, PupilG78PortraitDto portrait, CultureState culture)
    {
        var cards = portrait.Themes.Where(t => Looks.ContainsKey(t.ModelKey) && t.Body.Length > 0).ToList();
        if (cards.Count == 0)
        {
            return;
        }

        sb.Append("<section aria-labelledby=\"dbj-themes-title\"><div class=\"dbj-section-head\"><div><span class=\"dbj-section-head__kicker\">")
            .Append(E(culture["Leerling.G78.Result.ThemesKicker"])).Append("</span><h2 class=\"dbj-section-head__title\" id=\"dbj-themes-title\">")
            .Append(E(culture["Leerling.G78.Result.ThemesTitle"])).Append("</h2>");
        if (cards.Count == 4)
        {
            sb.Append("<p class=\"dbj-section-head__sub\">").Append(E(culture["Leerling.G78.Result.ThemesSub"])).Append("</p>");
        }

        sb.Append("</div></div><div class=\"dbj-themes-grid\" data-testid=\"ll-g78-result-tiles\">");
        foreach (var card in cards)
        {
            var look = Looks[card.ModelKey];
            var title = culture[look.TitleKey];
            sb.Append("<article class=\"dbj-theme-card dbj-theme-card--").Append(look.Modifier).Append("\" data-model=\"").Append(E(card.ModelKey))
                .Append("\"><div class=\"dbj-theme-card__top\"><div class=\"dbj-theme-icon\" aria-hidden=\"true\">").Append(Svg(look.IconPaths))
                .Append("</div><div><h3 class=\"dbj-theme-card__title\">").Append(E(title)).Append("</h3><p class=\"dbj-theme-card__sub\">")
                .Append(E(culture[look.SubKey])).Append("</p></div></div><p class=\"dbj-theme-card__body\">").Append(E(card.Body)).Append("</p>");
            if (card.Tags.Count > 0)
            {
                sb.Append("<div class=\"dbj-theme-tags\">");
                foreach (var tag in card.Tags)
                {
                    sb.Append("<span class=\"dbj-theme-tag\">").Append(E(tag)).Append("</span>");
                }

                sb.Append("</div>");
            }

            sb.Append("<div class=\"dbj-theme-card__foot\">");
            AppendSpeak(sb, culture, $"{title}. {card.Body}", $"ll-theme-{card.ModelKey}", culture["Leerling.G78.Result.ReadCard"], title);
            var explains = card.ModelKey == "competence" && portrait.Strengths.Count > 0 && !ShowsAllSkills(portrait);
            if (explains)
            {
                AppendMoreButton(sb, culture, "ll-g78-strengths-more", title);
            }

            sb.Append("</div>");
            if (explains)
            {
                AppendStrengthPanel(sb, portrait.Strengths, culture);
            }

            sb.Append("</article>");
        }

        sb.Append("</div></section>");
    }

    private static void AppendStrengthPanel(StringBuilder sb, IReadOnlyList<PupilG78CompetencyCardDto> strengths, CultureState culture)
    {
        sb.Append("<div class=\"dbj-more-panel ll-g78-grow-panel\" id=\"ll-g78-strengths-more\" role=\"region\" aria-label=\"")
            .Append(E(culture["Leerling.G78.Result.StrengthsMoreTitle"])).Append("\" data-testid=\"ll-g78-strengths-more\" hidden>");
        foreach (var strength in strengths)
        {
            sb.Append("<div><h4>").Append(E(strength.Label)).Append("</h4><p>").Append(E(strength.WhatIs)).Append("</p><p>")
                .Append(E(strength.Text)).Append("</p></div>");
        }

        sb.Append("</div>");
    }

    private static void AppendGrowth(StringBuilder sb, PupilG78PortraitDto portrait, CultureState culture)
    {
        if (portrait.Growth.Count == 0)
        {
            return;
        }

        var title = culture["Leerling.G78.Result.GrowthTitle"];
        sb.Append("<section class=\"dbj-growth-card\" aria-labelledby=\"dbj-growth-title\" data-testid=\"ll-g78-growth-competencies\"><div class=\"dbj-growth-card__icon\" aria-hidden=\"true\">")
            .Append(Sprout).Append("</div><div class=\"dbj-growth-card__content\"><h2 class=\"dbj-growth-card__title\" id=\"dbj-growth-title\">").Append(E(title)).Append("</h2>");
        var spoken = new StringBuilder(title).Append(". ");
        foreach (var item in portrait.Growth)
        {
            sb.Append("<div class=\"dbj-growth-card__item\"><h3 class=\"dbj-growth-card__name\">").Append(E(item.Label)).Append("</h3><p class=\"dbj-growth-card__text\">")
                .Append(E(item.Text)).Append("</p>");
            spoken.Append(item.Label).Append(". ").Append(item.Text).Append(' ');
            if (!string.IsNullOrWhiteSpace(item.WeeklyTip))
            {
                sb.Append("<p class=\"dbj-growth-card__tip\"><strong>").Append(E(PupilG78CompetencyCopyCatalog.WeeklyTipLabel)).Append(":</strong> ")
                    .Append(E(item.WeeklyTip)).Append("</p>");
                spoken.Append(PupilG78CompetencyCopyCatalog.WeeklyTipLabel).Append(": ").Append(item.WeeklyTip).Append(' ');
            }

            sb.Append("</div>");
        }

        var explained = ShowsAllSkills(portrait) ? [] : portrait.Growth.Where(g => g.WhatIs.Length > 0).ToList();
        sb.Append("<div class=\"dbj-growth-card__foot\">");
        AppendSpeak(sb, culture, spoken.ToString().Trim(), "ll-growth", culture["Leerling.G78.Result.ReadCard"], title);
        if (explained.Count > 0)
        {
            AppendMoreButton(sb, culture, "ll-g78-growth-more", title);
        }

        sb.Append("</div>");
        if (explained.Count > 0)
        {
            sb.Append("<div class=\"dbj-more-panel ll-g78-grow-panel\" id=\"ll-g78-growth-more\" role=\"region\" aria-label=\"")
                .Append(E(culture["Leerling.G78.Result.GrowthMoreTitle"])).Append("\" hidden>");
            foreach (var item in explained)
            {
                sb.Append("<div><h3>").Append(E(item.Label)).Append("</h3><p>").Append(E(item.WhatIs)).Append("</p>");
                if (item.Evidence.Count > 0)
                {
                    sb.Append("<p>").Append(E(culture["Leerling.G78.Result.OwnAnswers"])).Append(' ').Append(E(string.Join(' ', item.Evidence))).Append("</p>");
                }

                sb.Append("</div>");
            }

            sb.Append("</div>");
        }

        sb.Append("</div></section>");
    }

    private static void AppendHappy(StringBuilder sb, PupilG78PortraitDto portrait, CultureState culture)
    {
        if (portrait.FavoriteSubjects.Count == 0 && portrait.Hobbies.Count == 0)
        {
            return;
        }

        var both = portrait.FavoriteSubjects.Count > 0 && portrait.Hobbies.Count > 0;
        sb.Append("<section class=\"dbj-happy-card\" aria-labelledby=\"dbj-happy-title\" data-testid=\"ll-g78-result-happy\"><h2 class=\"dbj-happy-card__title\" id=\"dbj-happy-title\">")
            .Append(E(culture["Leerling.G78.Result.HappyTitle"])).Append("</h2><div class=\"dbj-happy-cols").Append(both ? "" : " dbj-happy-cols--one").Append("\">");
        AppendChips(
            sb,
            culture[portrait.FavoriteSubjects.Count == 1 ? "Leerling.G78.Result.Subject" : "Leerling.G78.Result.Subjects"],
            portrait.FavoriteSubjects,
            "featured",
            key => MockupIcons.TryGetValue(key, out var icon) ? Svg(icon) : PupilGroep78ChipIcons.Svg(SubjectChipIcon.GetValueOrDefault(key, "lezen")));
        AppendChips(
            sb,
            culture["Leerling.G78.Result.FreeTime"],
            portrait.Hobbies,
            "hobby",
            key => MockupIcons.TryGetValue(key, out var icon) ? Svg(icon) : PupilGroep78ChipIcons.Svg(key));
        sb.Append("</div></section>");
    }

    private static void AppendChips(
        StringBuilder sb,
        string label,
        IReadOnlyList<PupilG78KeyLabelDto> chips,
        string modifier,
        Func<string, string> icon)
    {
        if (chips.Count == 0)
        {
            return;
        }

        sb.Append("<div><h3 class=\"dbj-happy-group__label\">").Append(E(label)).Append("</h3><div class=\"dbj-chip-row\">");
        foreach (var chip in chips)
        {
            sb.Append("<span class=\"dbj-happy-chip dbj-happy-chip--").Append(modifier).Append("\">").Append(icon(chip.Key)).Append(E(chip.Label)).Append("</span>");
        }

        sb.Append("</div></div>");
    }

    private static void AppendJobs(StringBuilder sb, PupilResultPageDto result, PupilG78PortraitDto portrait, CultureState culture)
    {
        var jobs = portrait.Jobs.Take(PupilG78Portrait.ShownJobCount).ToList();
        if (jobs.Count == 0)
        {
            return;
        }

        var title = culture["Leerling.G78.Result.JobsTitle"];
        sb.Append("<section class=\"dbj-jobs-section\" aria-labelledby=\"dbj-jobs-title\"><div class=\"dbj-section-head\"><div><span class=\"dbj-section-head__kicker\">")
            .Append(E(culture["Leerling.G78.Result.JobsKicker"])).Append("</span><h2 class=\"dbj-section-head__title\" id=\"dbj-jobs-title\">").Append(E(title))
            .Append("</h2><p class=\"dbj-section-head__sub\">")
            .Append(E(culture[jobs.All(j => j.Reason is "" or PupilG78Portrait.OpenJobReason) ? "Leerling.G78.Result.JobsSub.Open" : "Leerling.G78.Result.JobsSub"]))
            .Append("</p></div>");
        AppendSpeak(
            sb,
            culture,
            title + ". " + string.Join(' ', jobs.Select(j => $"{j.Title}. {j.Reason}".Trim())),
            "ll-jobs",
            culture["Leerling.G78.Result.ReadJobs"],
            about: null,
            primary: true);
        sb.Append("</div><div class=\"dbj-jobs-grid\" data-testid=\"ll-g78-result-jobs\">");
        foreach (var job in jobs)
        {
            AppendJobCard(sb, job, DayEscoId(result, job.Title), culture);
        }

        sb.Append("</div></section>");
    }

    private static void AppendJobCard(StringBuilder sb, PupilG78PortraitJobDto job, string? dayEscoId, CultureState culture)
    {
        var hasImage = PupilGroep78JobPaint.TryGetJobTileImage(job.JobKey, out var image, out var isPhoto);
        sb.Append("<article class=\"dbj-job-card\" data-testid=\"ll-g78-result-job\" data-job=\"").Append(E(job.JobKey)).Append("\"><div class=\"dbj-job-card__media")
            .Append(hasImage ? "" : " dbj-job-card__media--plain").Append("\">");
        sb.Append("<img").Append(hasImage ? " class=\"dbj-job-card__img\"" : "").Append(" src=\"").Append(E(hasImage ? image : "/leerling/werelden/img/kreeft-kaart.png"))
            .Append("\" alt=\"").Append(isPhoto ? E(culture.Format("Leerling.G78.Result.JobPhotoAlt", job.Title)) : "")
            .Append("\" width=\"800\" height=\"600\" loading=\"lazy\" decoding=\"async\" />");
        if (job.CategoryPill.Length > 0)
        {
            sb.Append("<span class=\"dbj-job-card__tag\">").Append(E(job.CategoryPill)).Append("</span>");
        }

        sb.Append("</div><div class=\"dbj-job-card__body\"><h3 class=\"dbj-job-card__title\">").Append(E(job.Title)).Append("</h3>");
        if (job.Reason.Length > 0)
        {
            sb.Append("<p class=\"dbj-job-card__why\">").Append(E(job.Reason)).Append("</p>");
        }

        if (dayEscoId is not null)
        {
            OccupationDayPassportSsr.AppendLeerlingButton(sb, culture, dayEscoId, job.Title);
        }

        sb.Append("</div></article>");
    }

    private static string? DayEscoId(PupilResultPageDto result, string title)
        => result.JobExploreChips?.FirstOrDefault(c => string.Equals(c.Label, title, StringComparison.OrdinalIgnoreCase))?.DayEscoId is { Length: > 0 } id
            ? id
            : null;

    private static void AppendNext(StringBuilder sb, CultureState culture, bool passportV2, string pdfHref, bool feedbackGegeven)
    {
        sb.Append("<nav class=\"dbj-next\" aria-label=\"").Append(E(culture["Leerling.G78.Result.NextAria"])).Append("\" data-testid=\"ll-g78-result-next\">");
        if (passportV2)
        {
            var passportHref = feedbackGegeven ? "/leerling/paspoort" : "/leerling/feedback?from=dbj";
            sb.Append("<a href=\"").Append(E(passportHref)).Append("\">").Append(E(culture["Leerling.G78.Result.Passport"])).Append("</a>");
        }

        sb.Append("<a href=\"").Append(E(pdfHref)).Append("\" data-enhance-nav=\"false\">").Append(E(culture["LeerlingStory.Pdf"])).Append("</a>");
        sb.Append("<a class=\"dbj-next__main\" href=\"/leerling/droombaan\">").Append(E(culture["LeerlingStory.CheckDream"])).Append("</a></nav>");
    }

    private static void AppendClosing(StringBuilder sb, CultureState culture)
        => sb.Append("<section class=\"dbj-closing-bar\" aria-label=\"").Append(E(culture["Leerling.G78.Result.WhoSeesAria"]))
            .Append("\"><img class=\"dbj-closing-bar__lobster\" src=\"/leerling/werelden/img/kreeft-kaart.png\" width=\"62\" height=\"62\" alt=\"\" loading=\"lazy\" /><p class=\"dbj-closing-bar__text note-teacher\"><strong>")
            .Append(E(culture["Leerling.G78.Result.TeacherNote"])).Append("</strong> ").Append(E(culture["Leerling.G78.Result.HomeNote"])).Append("</p></section>");

    private static void AppendSpeak(
        StringBuilder sb,
        CultureState culture,
        string text,
        string key,
        string label,
        string? about,
        bool primary = false)
    {
        // Starts with the visible label, so voice control users can say what they read.
        var aria = about is null ? label : $"{label}: {about}";
        sb.Append("<button type=\"button\" class=\"dbj-speak-btn dbj-speak-btn--").Append(primary ? "primary" : "compact")
            .Append("\" data-read-aloud-text=\"").Append(E(PupilG78FactStory.ForSpeakAloud(PupilG78Portrait.WithoutEmphasis(text))))
            .Append("\" data-speech-key=\"").Append(E(key)).Append("\" aria-pressed=\"false\" aria-label=\"").Append(E(aria))
            .Append("\" data-read-aloud-play-aria=\"").Append(E(aria)).Append("\" data-read-aloud-stop-aria=\"").Append(E(culture["ReadAloud.StopAria"]))
            .Append("\" data-read-aloud-unsupported=\"").Append(E(culture["ReadAloud.Unsupported"])).Append("\">")
            .Append(primary ? SpeakerLoud : SpeakerSoft).Append("<span>").Append(E(label)).Append("</span></button>");
    }

    private static void AppendMoreButton(StringBuilder sb, CultureState culture, string panelId, string about)
    {
        var label = culture["Leerling.G78.Result.GrowthInfoAria"];
        sb.Append("<button type=\"button\" class=\"dbj-more ll-g78-grow-info\" data-ll-grow-info=\"1\" aria-expanded=\"false\" aria-controls=\"").Append(E(panelId))
            .Append("\" aria-label=\"").Append(E($"{label}: {about}")).Append("\">").Append(E(label)).Append("</button>");
    }

    /// <summary>
    /// Keeps the page readable when the API answers without a portrait (older API during a rolling deploy):
    /// the same page, filled with the story the API did send.
    /// </summary>
    private static PupilG78PortraitDto FromStory(PupilResultPageDto result)
    {
        var titles = (result.JobExploreChips ?? []).Select(c => c.Label)
            .Concat(result.Story.JobIdeas)
            .Concat((result.JobSuggestions ?? []).Select(s => s.Title))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(PupilG78Portrait.ShownJobCount);
        return new PupilG78PortraitDto(
            HeroLead: "",
            StoryParagraphs: PupilG78FactStory.SplitParagraphs(result.Story.Body),
            CoachLine: "",
            Themes: result.Story.Tiles.Select(t => new PupilG78ThemeCardDto(t.ModelKey, t.Explanation, [], [])).ToList(),
            Strengths: [],
            Growth: (result.Story.GrowthCompetencies ?? [])
                .Select(g => new PupilG78CompetencyCardDto(g.Category, g.Label, "", g.WhyExplanation, null, true, [], []))
                .ToList(),
            FavoriteSubjects: [],
            Hobbies: result.Likes.Select(l => new PupilG78KeyLabelDto(
                PupilInterestChipCatalog.LikeChips.FirstOrDefault(c => string.Equals(c.Key, l, StringComparison.OrdinalIgnoreCase) || string.Equals(PupilPortalChipLabels.Dutch(c.Key), l, StringComparison.OrdinalIgnoreCase))?.Key
                    ?? PupilInterestChipCatalog.OtherChipKey,
                PupilInterestChipCatalog.LikeChips.Any(c => string.Equals(c.Key, l, StringComparison.OrdinalIgnoreCase)) ? PupilPortalChipLabels.Dutch(l) : l)).ToList(),
            Interests: [],
            InterestsAreFlat: false,
            Sectors: [],
            Jobs: titles.Select(t =>
            {
                var key = DreamJobCatalog.All.FirstOrDefault(j => string.Equals(PupilPassportLocalizedCopy.JobTitle(j.Key, "nl"), t, StringComparison.OrdinalIgnoreCase))?.Key ?? "";
                return new PupilG78PortraitJobDto(key, t, PupilG78JobProfileCatalog.TryGet(key)?.Pill ?? "", "", []);
            }).ToList(),
            Places: [],
            Values: [],
            SchoolTips: [],
            HomeTips: []);
    }

    private static string Svg(string paths)
        => $"""<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">{paths}</svg>""";

    /// <summary>Encodes first, so a pupil's own word can never become markup.</summary>
    private static string Emphasized(string text) => Bold().Replace(E(text), "<strong>$1</strong>");

    [GeneratedRegex(@"\*\*(.+?)\*\*")]
    private static partial Regex Bold();

    private static string E(string text) => PupilLeerlingSsrParts.E(text);
}
