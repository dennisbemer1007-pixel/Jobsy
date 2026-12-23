using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Core.Scholen.PupilPassport;

public static class PupilPassportWebMapper
{
    private static readonly string[] RoutePhaseKeys =
    [
        "LeerlingPassport.Route.Phase.Now",
        "LeerlingPassport.Route.Phase.Next",
        "LeerlingPassport.Route.Phase.Later",
        "LeerlingPassport.Route.Phase.Goal"
    ];

    /// <summary>Removes match % from cards for pupil/parent clients (staff views keep it).</summary>
    public static PupilG78PassportWebDto WithoutStaffMatchPercents(PupilG78PassportWebDto dto)
    {
        if (dto.OccupationCards is not { Count: > 0 })
        {
            return dto;
        }

        return dto with
        {
            OccupationCards = dto.OccupationCards.Select(c => c with { MatchPercent = null }).ToList()
        };
    }

    public static PupilG78PassportWebDto ToGroep78Web(PupilPassportPdfModel m, bool enabled)
    {
        if (m.Variant != PupilPassportVariant.Groep78)
        {
            return new PupilG78PassportWebDto(Enabled: false);
        }

        var dateCulture = PupilVerhaalLocalized.IsEnglish(m.Language)
            ? System.Globalization.CultureInfo.GetCultureInfo("en-GB")
            : System.Globalization.CultureInfo.GetCultureInfo("nl-NL");
        var worlds = m.Worlds.Select(w => new PupilG78PassportWorldDto(
            PlaceName: w.Title,
            SectionLabel: w.Subtitle,
            Headline: w.Value,
            ImageFile: WorldImageFile(w.WorldNumber))).ToList();

        var steps = m.RouteSteps.Select((step, i) =>
        {
            var phaseKey = step.IsGoal || i >= RoutePhaseKeys.Length - 1
                ? RoutePhaseKeys[^1]
                : RoutePhaseKeys[Math.Min(i, RoutePhaseKeys.Length - 2)];
            var title = PupilPassportLocalizedCopy.RouteStepTitle(SplitTitle(step.Title), m.Language);
            return new PupilG78PassportRouteStepDto(
                PupilPassportLocalizedCopy.Get(phaseKey, m.Language),
                title,
                step.Detail,
                step.IsGoal);
        }).ToList();

        var cards = m.OccupationCards.Select(c => new PupilG78PassportCardDto(
            c.DomainLabel,
            c.Title,
            c.Blurb,
            c.FitTags,
            c.MiniMeterParts,
            c.MiniMeterLabel,
            c.MatchPercent,
            c.WhyFit,
            DayEscoId: null)).ToList();

        var strengths = m.Strengths.Select(s => new PupilG78PassportStrengthDto(
            s.Title,
            s.Subtitle,
            s.IconKey)).ToList();

        var subjectGroups = (m.SubjectGroups ?? [])
            .Select(g => new PupilG78PassportSubjectGroupDto(
                g.Title,
                g.Intro,
                g.Subjects.Select(s => s.Label).ToList(),
                g.TraitLines,
                g.ConversationQuestions))
            .ToList();

        return new PupilG78PassportWebDto(
            Enabled: enabled,
            SchoolName: m.SchoolName,
            ClassLabel: m.ClassLabel,
            DisplayCode: m.DisplayCode,
            DateLabel: m.Date.ToString("d MMM yyyy", dateCulture),
            DisplayName: m.DisplayNameOnPdf,
            StoryBody: m.StoryBody,
            Worlds: worlds,
            Likes: m.Likes,
            Dislikes: m.Dislikes,
            LikeOwnWord: m.LikeOwnWord,
            DislikeOwnWord: m.DislikeOwnWord,
            Strengths: strengths,
            DreamJobTitle: string.IsNullOrWhiteSpace(m.DreamJobTitle) ? null : m.DreamJobTitle,
            DreamEncouragement: DreamEncouragement(m),
            RouteSteps: steps,
            DreamHaveItems: m.DreamHaveItems,
            DreamLearnItems: m.DreamLearnItems,
            AltRouteNote: m.AltRouteNote,
            OccupationCards: cards,
            DiscoveryQuestions: m.DiscoveryQuestions,
            HomeClassTips: m.HomeClassTips,
            FooterPrivacy: m.FooterPrivacy,
            MirrorBody: m.MirrorBody,
            SubjectGroups: subjectGroups.Count == 0 ? null : subjectGroups,
            SchoolLeukItems: m.G78SchoolLeukItems,
            HobbyLeukItems: m.G78HobbyLeukItems,
            BelangrijkItems: m.G78BelangrijkItems,
            Personality: m.G78Portrait?.Personality,
            WorkPreferences: m.G78Portrait?.WorkPreferences,
            Skills: Skills(m.G78Portrait));
    }

    /// <summary>Every measured skill once: strengths first, then the rest, then what the pupil can grow in.</summary>
    private static List<PupilG78PassportSkillDto>? Skills(PupilG78PortraitDto? portrait)
        => portrait?.OtherSkills is not { } others
            ? null
            :
            [
                .. portrait.Strengths.Select(s => Skill(s, s.IsRelative ? PupilG78SkillGroup.Relative : PupilG78SkillGroup.Strength)),
                .. others.Select(s => Skill(s, PupilG78SkillGroup.Other)),
                .. portrait.Growth.Select(s => Skill(s, PupilG78SkillGroup.Growth)),
            ];

    private static PupilG78PassportSkillDto Skill(PupilG78CompetencyCardDto card, PupilG78SkillGroup group)
        => new(card.Label, card.WhatIs, card.Text, group, card.WeeklyTip);

    private static string? DreamEncouragement(PupilPassportPdfModel m)
    {
        if (string.IsNullOrWhiteSpace(m.DreamJobTitle))
        {
            return null;
        }

        var title = m.DreamJobTitle.TrimEnd('!', '.');
        return string.Format(
            PupilVerhaalLocalized.IsEnglish(m.Language)
                ? System.Globalization.CultureInfo.GetCultureInfo("en-GB")
                : System.Globalization.CultureInfo.GetCultureInfo("nl-NL"),
            PupilPassportLocalizedCopy.Get("LeerlingPassport.Dream.Bubble", m.Language),
            title);
    }

    private static string SplitTitle(string title)
    {
        var part = title.Split('·', 2, StringSplitOptions.TrimEntries)[0];
        var colon = part.IndexOf(':');
        if (colon >= 0 && colon < part.Length - 1)
        {
            part = part[(colon + 1)..].Trim();
        }

        return part.TrimEnd('!', '.');
    }

    private static string WorldImageFile(int worldNumber) => worldNumber switch
    {
        1 => "g78-rif.jpg",
        2 => "g78-grot.jpg",
        3 => "g78-vuurtoren.jpg",
        4 => "g78-lagune.jpg",
        _ => "g78-rif.jpg"
    };
}

public sealed record PupilG78PassportWorldDto(
    string PlaceName,
    string SectionLabel,
    string Headline,
    string ImageFile);

public sealed record PupilG78PassportRouteStepDto(
    string PhaseLabel,
    string Title,
    string Detail,
    bool IsGoal);

public sealed record PupilG78PassportCardDto(
    string DomainLabel,
    string Title,
    string Blurb,
    IReadOnlyList<string> FitTags,
    int MiniMeterParts = 0,
    string? MiniMeterLabel = null,
    int? MatchPercent = null,
    string? WhyFit = null,
    string? DayEscoId = null);

public sealed record PupilG78PassportStrengthDto(string Title, string Subtitle, string IconKey);

public enum PupilG78SkillGroup
{
    Strength,

    /// <summary>Not a clear strength, but the skill this pupil shows most often.</summary>
    Relative,
    Other,
    Growth,
}

public sealed record PupilG78PassportSkillDto(string Title, string WhatIs, string Text, PupilG78SkillGroup Group, string? Tip = null);

/// <param name="Personality">Only filled for g78-4, just like <paramref name="WorkPreferences"/> and <paramref name="Skills"/>.</param>
public sealed record PupilG78PassportWebDto(
    bool Enabled = false,
    string SchoolName = "",
    string ClassLabel = "",
    string DisplayCode = "",
    string DateLabel = "",
    string? DisplayName = null,
    string StoryBody = "",
    IReadOnlyList<PupilG78PassportWorldDto>? Worlds = null,
    IReadOnlyList<string>? Likes = null,
    IReadOnlyList<string>? Dislikes = null,
    string? LikeOwnWord = null,
    string? DislikeOwnWord = null,
    IReadOnlyList<PupilG78PassportStrengthDto>? Strengths = null,
    string? DreamJobTitle = null,
    string? DreamEncouragement = null,
    IReadOnlyList<PupilG78PassportRouteStepDto>? RouteSteps = null,
    IReadOnlyList<string>? DreamHaveItems = null,
    IReadOnlyList<string>? DreamLearnItems = null,
    string? AltRouteNote = null,
    IReadOnlyList<PupilG78PassportCardDto>? OccupationCards = null,
    IReadOnlyList<string>? DiscoveryQuestions = null,
    IReadOnlyList<string>? HomeClassTips = null,
    string FooterPrivacy = "",
    string? MirrorBody = null,
    IReadOnlyList<PupilG78PassportSubjectGroupDto>? SubjectGroups = null,
    IReadOnlyList<string>? SchoolLeukItems = null,
    IReadOnlyList<string>? HobbyLeukItems = null,
    IReadOnlyList<string>? BelangrijkItems = null,
    IReadOnlyList<PupilG78ScaleDto>? Personality = null,
    IReadOnlyList<PupilG78ScaleDto>? WorkPreferences = null,
    IReadOnlyList<PupilG78PassportSkillDto>? Skills = null,
    ParentQuestionnairePortalDto? ParentQuestionnaire = null);

public sealed record PupilG78PassportSubjectGroupDto(
    string Title,
    string Intro,
    IReadOnlyList<string> SubjectLabels,
    IReadOnlyList<string> TraitLines,
    IReadOnlyList<string> ConversationQuestions);
