namespace Jobsy.Core.Contracts.Scholen;

/// <summary>
/// Everything "Dit ben jij" and the groep 7/8 passport say about one pupil. Both read this one profile, so they
/// cannot contradict each other. Texts are Dutch B1; <c>**word**</c> marks emphasis in <see cref="StoryParagraphs"/>.
/// </summary>
public sealed record PupilG78PortraitDto(
    string HeroLead,
    IReadOnlyList<string> StoryParagraphs,
    string CoachLine,
    IReadOnlyList<PupilG78ThemeCardDto> Themes,
    IReadOnlyList<PupilG78CompetencyCardDto> Strengths,
    IReadOnlyList<PupilG78CompetencyCardDto> Growth,
    IReadOnlyList<PupilG78KeyLabelDto> FavoriteSubjects,
    IReadOnlyList<PupilG78KeyLabelDto> Hobbies,
    IReadOnlyList<PupilG78InterestDto> Interests,
    bool InterestsAreFlat,
    IReadOnlyList<PupilG78SectorDto> Sectors,
    IReadOnlyList<PupilG78PortraitJobDto> Jobs,
    IReadOnlyList<PupilG78PlaceDto> Places,
    IReadOnlyList<PupilG78PlaceDto> Values,
    IReadOnlyList<string> SchoolTips,
    IReadOnlyList<string> HomeTips);

/// <param name="ModelKey">competence, riasec, values or culture.</param>
/// <param name="EvidenceItemIds">Answered items the text is based on; empty for "meerdere kanten op" texts.</param>
public sealed record PupilG78ThemeCardDto(
    string ModelKey,
    string Body,
    IReadOnlyList<string> Tags,
    IReadOnlyList<int> EvidenceItemIds);

/// <param name="IsRelative">
/// True when the score itself is not clearly high (strength) or low (growth) and the competency only stands out
/// compared with the pupil's other answers.
/// </param>
/// <param name="Evidence">The pupil's own answers as full sentences.</param>
public sealed record PupilG78CompetencyCardDto(
    string Category,
    string Label,
    string WhatIs,
    string Text,
    string? WeeklyTip,
    bool IsRelative,
    IReadOnlyList<string> Evidence,
    IReadOnlyList<int> EvidenceItemIds);

public sealed record PupilG78KeyLabelDto(string Key, string Label);

public sealed record PupilG78InterestDto(
    char Letter,
    string Title,
    string Text,
    IReadOnlyList<string> Evidence,
    IReadOnlyList<int> EvidenceItemIds);

public sealed record PupilG78SectorDto(string Key, string Title, string Reason, IReadOnlyList<int> EvidenceItemIds);

public sealed record PupilG78PortraitJobDto(
    string JobKey,
    string Title,
    string CategoryPill,
    string Reason,
    IReadOnlyList<int> EvidenceItemIds);

public sealed record PupilG78PlaceDto(string Title, string Text, IReadOnlyList<int> EvidenceItemIds);
