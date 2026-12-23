using System.Text;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>The sections only g78-4 can fill: personality, all six skills and the work-environment preferences.</summary>
internal static partial class PupilDitBenJijG78Html
{
    /// <summary>g78-4 shows every skill with its explanation, so the "Meer uitleg" panels would only repeat it.</summary>
    private static bool ShowsAllSkills(PupilG78PortraitDto portrait) => portrait.OtherSkills is not null;

    private static void AppendPersonality(StringBuilder sb, PupilG78PortraitDto portrait, CultureState culture)
        => AppendScales(sb, portrait.Personality, culture, "Personality", "gold");

    private static void AppendWorkPreferences(StringBuilder sb, PupilG78PortraitDto portrait, CultureState culture)
        => AppendScales(sb, portrait.WorkPreferences, culture, "Work", "sage");

    private static void AppendScales(StringBuilder sb, IReadOnlyList<PupilG78ScaleDto>? scales, CultureState culture, string name, string look)
    {
        if (scales is not { Count: > 0 })
        {
            return;
        }

        var id = name.ToLowerInvariant();
        AppendSectionHead(
            sb, culture, id, $"Leerling.G78.Result.{name}", "Leerling.G78.Result.ScaleSub",
            string.Join(' ', scales.Select(s => $"{s.Title}. {s.Explains} {s.Text}")));
        sb.Append("<div class=\"dbj-scales dbj-scales--").Append(look).Append("\">");
        foreach (var scale in scales)
        {
            PupilG78ProfileHtml.AppendScale(sb, "dbj", "h3", scale, culture["Leerling.G78.Result.FromAnswers"]);
        }

        sb.Append("</div></section>");
    }

    private static void AppendSkills(StringBuilder sb, PupilG78PortraitDto portrait, CultureState culture)
    {
        if (portrait.OtherSkills is not { } others || portrait.Strengths.Count + others.Count + portrait.Growth.Count == 0)
        {
            return;
        }

        AppendSectionHead(
            sb, culture, "skills", "Leerling.G78.Result.Skills", "Leerling.G78.Result.SkillsSub",
            string.Join(' ', portrait.Strengths.Concat(others).Select(s => $"{s.Label}. {s.WhatIs} {s.Text}")
                .Concat(portrait.Growth.Select(s => $"{s.Label}. {s.WhatIs}"))));
        sb.Append("<div class=\"dbj-skills\">");
        foreach (var skill in portrait.Strengths)
        {
            Append(PupilG78ProfileHtml.SkillKind.Strength, skill.IsRelative ? "Relative" : "Strength", skill, skill.Text);
        }

        foreach (var skill in others)
        {
            Append(PupilG78ProfileHtml.SkillKind.Other, "Other", skill, skill.Text);
        }

        foreach (var skill in portrait.Growth)
        {
            Append(PupilG78ProfileHtml.SkillKind.Growth, "Growth", skill, culture["Leerling.G78.Result.Skill.TipBelow"]);
        }

        sb.Append("</div></section>");

        void Append(PupilG78ProfileHtml.SkillKind kind, string pill, PupilG78CompetencyCardDto skill, string text)
            => PupilG78ProfileHtml.AppendSkill(sb, "dbj", "h3", kind, culture[$"Leerling.G78.Result.Skill.{pill}"], skill.Label, skill.WhatIs, text);
    }

    private static void AppendSectionHead(StringBuilder sb, CultureState culture, string id, string key, string subKey, string spoken)
    {
        var title = culture[key + "Title"];
        sb.Append("<section aria-labelledby=\"dbj-").Append(id).Append("-title\" data-testid=\"ll-g78-result-").Append(id)
            .Append("\"><div class=\"dbj-section-head\"><div><span class=\"dbj-section-head__kicker\">").Append(E(culture[key + "Kicker"]))
            .Append("</span><h2 class=\"dbj-section-head__title\" id=\"dbj-").Append(id).Append("-title\">").Append(E(title))
            .Append("</h2><p class=\"dbj-section-head__sub\">").Append(E(culture[subKey])).Append("</p></div>");
        AppendSpeak(sb, culture, $"{title}. {spoken}", $"ll-{id}", culture["Leerling.G78.Result.ReadCard"], title);
        sb.Append("</div>");
    }
}
