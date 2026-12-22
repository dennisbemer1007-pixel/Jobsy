using System.Globalization;
using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;
using Jobsy.Web.Services;

namespace Jobsy.Web.Scholen;

public static class PupilReisSsrHtml
{
    public static string BuildBody(
        PupilProgressStateDto state,
        PupilQuestionSetDef def,
        CultureState culture,
        IPupilQuestionSetRegistry registry,
        string antiforgeryHtml,
        string answerSavePath,
        string? error,
        bool groep78,
        string? themeKey)
    {
        var item = state.CurrentItemId is null ? null : def.Bank.GetById(state.CurrentItemId);
        if (item is null)
        {
            return StateCard(culture["Leerling.Reis.ResultPending"], culture);
        }

        var worldKey = item.WorldKey ?? state.CurrentWorldKey ?? "koraalrif";
        var world = PupilWorldCatalog.Find(worldKey);
        var contrast = groep78
            && item.IsContrast
            && (string.Equals(def.ScoringVersion, PupilG78ScoringVersions.V2, StringComparison.Ordinal)
                || string.Equals(def.ScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal));
        var scale = def.AnswerScaleFor(worldKey);
        var scalePrompt = scale.PromptKey is { } promptKey ? culture[promptKey] : null;
        var preference = scale.Kind == PupilAnswerScaleKind.Preference;
        var imagineInBubble = groep78 && PupilG78SessionCopy.IsV4(def.ScoringVersion);
        var qLabel = culture[item.TextKey];
        var qLabelB = (contrast || preference) && !string.IsNullOrEmpty(item.TextKeyB) ? culture[item.TextKeyB!] : null;
        var speakLabel = preference && qLabelB is not null
            ? $"{scalePrompt} {culture["Leerling.G78V4.Side.Left"]}: {qLabel} {culture["Leerling.G78V4.Side.Right"]}: {qLabelB}"
            : qLabelB is not null ? $"{qLabel} {culture["Leerling.G78.Contrast.Or"]} {qLabelB}" : qLabel;
        var imagine = culture[item.ImagineKey];
        var imagineLead = culture["Leerling.Reis.Imagine"];
        var imagineBody = SpokenText.CapitalizeFirstSentence(SpokenText.WithoutRepeatedLead(imagineLead, imagine));
        var imagineSpeak = SpokenText.Join(imagineLead, imagineBody);
        var sb = new StringBuilder();
        if (groep78)
        {
            var worldTitle = culture[PupilJourneyTheme.WorldTitleKey(themeKey, worldKey)];
            if (string.Equals(worldKey, "lagune", StringComparison.OrdinalIgnoreCase)
                && PupilG78SessionCopy.IsV3(def.ScoringVersion))
            {
                worldTitle = $"{worldTitle} · {culture[PupilG78SessionCopy.LagoonSubtitleKey(def.ScoringVersion)]}";
            }

            var qInWorld = def.IndexInWorld(state.CurrentIndex) + 1;
            var qWorldTotal = def.Worlds.FirstOrDefault(w => string.Equals(w.WorldKey, worldKey, StringComparison.OrdinalIgnoreCase))?.ItemCount ?? 15;
            var partIndex = PupilGroep78SsrParts.WorldPartIndex(def, worldKey);
            var partTotal = def.Worlds.Count;
            var sceneMeta = PupilGroep78SsrParts.SceneJourneyMetaLine(culture, worldTitle, partIndex, partTotal, qInWorld, qWorldTotal);
            var segCount = qWorldTotal;
            var segFilled = Math.Max(0, qInWorld - 1);
            sb.Append(PupilLeerlingSsrParts.Groep78SceneHeader(
                culture, registry, themeKey, worldKey, worldKey, sceneMeta, true, "center 30%", segCount, segFilled, sceneMetaIsHtml: true));
        }

        sb.Append(groep78 ? """<div class="ll-reis ll-reis--g78 wrap ll-g78-overlap ll-g78-overlap--below-journey">""" : """<div class="ll-reis">""");
        if (!groep78)
        {
            sb.Append(Rail(def, state, culture, groep78, themeKey, worldKey));
        }

        sb.Append(groep78 ? """<div class="q-layout">""" : "");
        sb.Append(groep78 ? """<section class="card ll-question">""" : """<section class="ll-card ll-question">""");
        if (!groep78)
        {
            sb.Append(PupilLeerlingSsrParts.CoachCue(culture["Leerling.Coach.Reis"]));
            var pct = state.TotalItems <= 0 ? 0 : 100.0 * state.AnsweredCount / state.TotalItems;
            sb.Append("<div class=\"ll-progress-bar\" role=\"progressbar\"><span class=\"ll-progress-bar__fill\" style=\"width:");
            sb.Append(pct.ToString("0.#", CultureInfo.InvariantCulture)).Append("%\"></span></div>");
        }

        var worldTitleKey = groep78
            ? PupilJourneyTheme.WorldTitleKey(themeKey, worldKey)
            : world?.TitleKey ?? "Leerling.World.Reef.Title";
        if (groep78)
        {
            var qInWorldMeta = def.IndexInWorld(state.CurrentIndex) + 1;
            var qWorldTotalMeta = def.Worlds.FirstOrDefault(w => string.Equals(w.WorldKey, worldKey, StringComparison.OrdinalIgnoreCase))?.ItemCount ?? 15;
            sb.Append("<div class=\"qmeta\"><span class=\"kicker\">").Append(PupilLeerlingSsrParts.E(culture[worldTitleKey]));
            sb.Append("</span><span aria-hidden=\"true\">·</span><span>");
            sb.Append(PupilLeerlingSsrParts.E(string.Format(culture["Leerling.G78.Journey.QuestionMeta"], qInWorldMeta, qWorldTotalMeta)));
            sb.Append("</span></div>");
        }
        else
        {
            sb.Append("<p class=\"ll-question__world\">").Append(PupilLeerlingSsrParts.E(culture[worldTitleKey])).Append("</p>");
        }

        state.Answers.TryGetValue(item.Id, out var selected);
        var hasImagine = PupilLeerlingSsrParts.HasImagineText(imagine);
        var titleClass = groep78 ? "qtitle" : "ll-question__text";
        sb.Append("""<div class="ll-question__head">""");
        if (preference && qLabelB is not null)
        {
            sb.Append(PupilGroep78SsrParts.Groep78PreferenceQuestion(culture, scalePrompt!, qLabel, qLabelB));
        }
        else if (contrast && qLabelB is not null)
        {
            sb.Append("""<div class="ll-g78-contrast" role="group" aria-labelledby="ll-q-title">""");
            sb.Append("<p id=\"ll-q-title\" class=\"ll-g78-contrast__intro\">");
            sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.Contrast.Pick"]));
            sb.Append("</p>");
            sb.Append("<div class=\"ll-g78-contrast__options\">");
            sb.Append("<div class=\"ll-g78-contrast__opt ll-g78-contrast__opt--a\" data-testid=\"ll-g78-contrast-a\"><span class=\"ll-g78-contrast__tag\" aria-hidden=\"true\">A</span><p>");
            sb.Append(PupilLeerlingSsrParts.E(qLabel)).Append("</p></div>");
            sb.Append("<div class=\"ll-g78-contrast__opt ll-g78-contrast__opt--b\" data-testid=\"ll-g78-contrast-b\"><span class=\"ll-g78-contrast__tag\" aria-hidden=\"true\">B</span><p>");
            sb.Append(PupilLeerlingSsrParts.E(qLabelB)).Append("</p></div></div></div>");
        }
        else
        {
            sb.Append("<h1 id=\"ll-q-title\" class=\"").Append(titleClass).Append("\">");
            sb.Append(PupilLeerlingSsrParts.E(qLabel)).Append("</h1>");
        }
        if (hasImagine && !imagineInBubble)
        {
            sb.Append(PupilLeerlingSsrParts.QuestionImagineButton(culture, item.Id));
        }

        sb.Append("</div>");
        if (groep78)
        {
            sb.Append(PupilGroep78SsrParts.Groep78SpeakRow(speakLabel, $"ll-q-{item.Id}", culture, "Leerling.G78.ReadQuestion"));
            if (hasImagine && !imagineInBubble)
            {
                sb.Append(PupilLeerlingSsrParts.QuestionImaginePanelBody(
                    culture,
                    item.Id,
                    imagineBody,
                    PupilGroep78SsrParts.Groep78SpeakButton(imagineSpeak, $"ll-imagine-{item.Id}", culture)));
            }

            if (scalePrompt is not null && !preference)
            {
                sb.Append("<p class=\"ll-g78-scale-prompt\" data-testid=\"ll-g78-scale-prompt\">")
                    .Append(PupilLeerlingSsrParts.E(scalePrompt)).Append("</p>");
            }

            sb.Append(PupilGroep78SsrParts.Groep78AnswerScaleForm(def, culture, antiforgeryHtml, answerSavePath, item.Id, selected, error, preference ? scalePrompt : qLabel, scale));
            var prevAt = state.CurrentIndex > 0 ? state.CurrentIndex - 1 : (int?)null;
            sb.Append(PupilGroep78SsrParts.Groep78PrevFoot(culture, state.CurrentIndex > 0, prevAt));
        }
        else
        {
            sb.Append(PupilLeerlingSsrParts.SpeakButton(qLabel, $"ll-q-{item.Id}", culture));
            if (hasImagine)
            {
                sb.Append(PupilLeerlingSsrParts.QuestionImaginePanelBody(
                    culture,
                    item.Id,
                    imagineBody,
                    PupilLeerlingSsrParts.SpeakButton(imagineSpeak, $"ll-imagine-{item.Id}", culture)));
            }

            sb.Append(PupilLeerlingSsrParts.AnswerScaleForm(def, culture, antiforgeryHtml, answerSavePath, item.Id, selected, error));
            if (state.CurrentIndex > 0)
            {
                sb.Append("""<div class="ll-question__nav qfoot"><a class="btn-secondary" href="/leerling/reis?prev=1">""");
                sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.Prev"])).Append("</a></div>");
            }
        }

        sb.Append("</section>");
        if (groep78)
        {
            sb.Append(imagineInBubble && hasImagine
                ? PupilGroep78SsrParts.Groep78CoachAside(
                    culture,
                    PupilGroep78SsrParts.Groep78CoachImagineBubble(imagineLead, imagineBody),
                    imagineSpeak,
                    $"ll-imagine-{item.Id}",
                    bubbleIsHtml: true)
                : PupilGroep78SsrParts.Groep78CoachAside(
                    culture,
                    culture["Leerling.G78.Coach.Question"],
                    qLabel,
                    $"ll-q-{item.Id}"));
            sb.Append("</div>");
        }

        sb.Append("</div>");
        return sb.ToString();
    }

    public static string WindowClosed(CultureState culture, PupilQuestionSet set)
        => StateCard(culture["Leerling.WindowClosed.Title"], culture, PupilCopy.Key(set, "Leerling.WindowClosed.Body"));

    public static string DoneCard(
        CultureState culture,
        bool groep78 = false,
        string? themeKey = null,
        IPupilQuestionSetRegistry? registry = null)
    {
        if (!groep78 || registry is null)
        {
            var legacy = new StringBuilder("""<section class="ll-card"><h1>""");
            legacy.Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.Done"])).Append("</h1><p>");
            legacy.Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.DoneLead"])).Append("</p>");
            legacy.Append("""<a class="btn-primary" href="/leerling/dit-ben-jij">""");
            legacy.Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.ToResult"])).Append("</a></section>");
            return legacy.ToString();
        }

        var snapshot = new PupilGroep78JourneySnapshot(
            "dit-ben-jij",
            culture["Leerling.G78.ReisDone.JourneyMeta"],
            SceneMetaIsHtml: true,
            ShowStrip: true,
            UseResultSceneBand: true);
        var sb = new StringBuilder();
        sb.Append(PupilGroep78ResultSceneSsrHtml.Render(culture, registry, themeKey, snapshot));
        sb.Append("""<div class="wrap ll-g78-overlap ll-g78-overlap--below-journey ll-reis-done--g78" data-testid="leerling-reis-klaar"><div class="q-layout">""");
        sb.Append("""<section class="card ll-reis-done-card">""");
        sb.Append("<div class=\"qmeta\"><span class=\"kicker\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.ReisDone.Kicker"])).Append("</span></div>");
        sb.Append("<h1 class=\"island-lead qtitle\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.ReisDone.Title"])).Append("</h1>");
        sb.Append(PupilGroep78SsrParts.Groep78SpeakRow(
            culture["Leerling.Reis.DoneLead"],
            "ll-reis-done",
            culture,
            "Leerling.G78.ReadAloud"));
        sb.Append("<p class=\"ll-reis-done-lead\">").Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.DoneLead"])).Append("</p>");
        sb.Append("""<div class="qfoot"><a class="btn btn-main" href="/leerling/dit-ben-jij">""");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.ToResult"]));
        sb.Append(PupilGroep78SsrParts.NextSvg).Append("</a></div></section>");
        sb.Append(PupilGroep78SsrParts.Groep78CoachAside(
            culture,
            culture["Leerling.G78.ReisDone.Coach"],
            culture["Leerling.G78.ReisDone.Coach"],
            "ll-reis-done-coach",
            "kreeft-welkom.png",
            mobileGuideFirst: true));
        sb.Append("</div></div>");
        return sb.ToString();
    }

    public static string G78V3ReviewOfferCard(
        CultureState culture,
        string? themeKey,
        IPupilQuestionSetRegistry registry,
        string antiforgeryHtml)
    {
        var snapshot = new PupilGroep78JourneySnapshot(
            "dit-ben-jij",
            culture["Leerling.G78.ReisDone.JourneyMeta"],
            SceneMetaIsHtml: true,
            ShowStrip: true,
            UseResultSceneBand: true);
        var sb = new StringBuilder();
        sb.Append(PupilGroep78ResultSceneSsrHtml.Render(culture, registry, themeKey, snapshot));
        sb.Append("""<div class="wrap ll-reis ll-reis--g78 ll-g78-overlap ll-g78-overlap--below-journey ll-reis-done--g78 ll-g78v3-offer-wrap" data-testid="leerling-reis-g78v3-offer"><div class="q-layout">""");
        sb.Append("""<section class="card ll-reis-done-card">""");
        sb.Append("<div class=\"qmeta\"><span class=\"kicker\">")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.ReisDone.Kicker"]))
            .Append("</span></div>");
        sb.Append("<h1>")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.G78.ReisDone.Title"]))
            .Append("</h1>");
        sb.Append("<p class=\"ll-reis-done-lead\">")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.DoneLead"]))
            .Append("</p>");
        sb.Append("""<form method="post" action="/leerling/reis/g78v3-review" class="qfoot ll-g78v3-offer-actions">""")
            .Append(antiforgeryHtml);
        sb.Append("""<button type="submit" name="accept" value="1" class="btn btn-main">""")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.G78V3.Review.Yes"]))
            .Append("</button>");
        sb.Append("""<button type="submit" name="accept" value="0" class="btn btn-ghost">""")
            .Append(PupilLeerlingSsrParts.E(culture["Leerling.G78V3.Review.No"]))
            .Append("</button></form></section>");
        sb.Append(PupilGroep78SsrParts.Groep78CoachAside(
            culture,
            culture["Leerling.G78V3.ReisDone.Coach"],
            culture["Leerling.G78V3.ReisDone.Coach"],
            "ll-g78v3-offer-coach",
            "kreeft-welkom.png",
            mobileGuideFirst: false));
        sb.Append("</div></div>");
        return sb.ToString();
    }

    private static string StateCard(string title, CultureState culture, string? bodyKey = null)
    {
        var sb = new StringBuilder("""<section class="ll-card"><h1>""");
        sb.Append(PupilLeerlingSsrParts.E(title)).Append("</h1>");
        if (bodyKey is not null)
        {
            sb.Append("<p>").Append(PupilLeerlingSsrParts.E(culture[bodyKey])).Append("</p>");
        }

        sb.Append("</section>");
        return sb.ToString();
    }

    private static string Rail(
        PupilQuestionSetDef def,
        PupilProgressStateDto state,
        CultureState culture,
        bool groep78,
        string? themeKey,
        string worldKey)
    {
        var sb = new StringBuilder("<aside class=\"ll-rail\" aria-label=\"");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.Journey"]));
        sb.Append("\"><p class=\"ll-rail__title\">");
        sb.Append(PupilLeerlingSsrParts.E(culture["Leerling.Reis.Journey"])).Append("</p><ol class=\"ll-rail__list\">");
        foreach (var railKey in def.RailWorldKeys())
        {
            var w = PupilWorldCatalog.Find(railKey);
            if (w is null)
            {
                continue;
            }

            var done = IsWorldDone(def, state, w.Key);
            var current = string.Equals(w.Key, worldKey, StringComparison.OrdinalIgnoreCase);
            var railTitleKey = groep78
                ? PupilJourneyTheme.WorldTitleKey(themeKey, w.Key)
                : w.TitleKey;
            sb.Append("<li class=\"").Append(done ? "is-done " : "").Append(current ? "is-now" : "").Append("\"><strong>");
            sb.Append(PupilLeerlingSsrParts.E(culture[railTitleKey])).Append("</strong></li>");
        }

        sb.Append("</ol></aside>");
        return sb.ToString();
    }

    private static bool IsWorldDone(PupilQuestionSetDef def, PupilProgressStateDto state, string worldKey)
    {
        if (string.Equals(worldKey, "pauze-eiland", StringComparison.OrdinalIgnoreCase))
        {
            return state.IslandDone;
        }

        var items = def.Bank.AllItems.Where(i => i.WorldKey == worldKey).ToList();
        return items.Count > 0 && items.All(i => state.Answers.ContainsKey(i.Id));
    }
}
