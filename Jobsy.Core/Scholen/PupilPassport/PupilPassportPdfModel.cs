using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;

namespace Jobsy.Core.Scholen.PupilPassport;

public enum PupilPassportVariant
{
    Groep78,
    Vo
}

public sealed record PupilPassportWorldStamp(
    string Title,
    string Subtitle,
    string Value,
    int WorldNumber,
    string ToneKey);

public sealed record PupilPassportStrength(string Title, string Subtitle, string IconKey);

public sealed record PupilPassportOccupationCard(
    int Rank,
    string DomainLabel,
    string Title,
    string Blurb,
    IReadOnlyList<string> FitTags,
    string IconKey,
    int MiniMeterParts = 0,
    string? MiniMeterLabel = null,
    int? MatchPercent = null,
    string? WhyFit = null);

public sealed record PupilPassportRouteStep(string Title, string Detail, bool IsGoal);

public sealed record PupilPassportSideJobType(
    string Title,
    string Subtitle,
    IReadOnlyList<string> MetaPills,
    string Why);

public sealed record PupilPassportSectorFit(
    int Rank,
    string Title,
    string Subtitle,
    IReadOnlyList<string> Bullets,
    IReadOnlyList<string> ExampleRoles);

public sealed record PupilPassportRiasecBar(string Letter, string Label, int Score, string? Description = null);

public sealed record PupilPassportCultureSlider(string Label, int Position);

public sealed record PupilG78BeroepssoortCard(int Rank, string Key, string Title, string? Omdat = null);

public sealed record PupilPassportPdfModel(
    PupilPassportVariant Variant,
    string Language,
    string SchoolName,
    string ClassLabel,
    string DisplayCode,
    DateOnly Date,
    int WorldsCompleted,
    int WorldsTotal,
    /// <summary>Write-in only; never persisted (D3).</summary>
    string? DisplayNameOnPdf,
    string StoryBody,
    IReadOnlyList<PupilPassportWorldStamp> Worlds,
    string? DreamJobTitle,
    string? DreamJobKey,
    int DreamHaveCount,
    int DreamTotalCount,
    IReadOnlyList<string> DreamHaveItems,
    IReadOnlyList<string> DreamLearnItems,
    IReadOnlyList<PupilPassportRouteStep> RouteSteps,
    string? AltRouteNote,
    IReadOnlyList<string> Likes,
    IReadOnlyList<string> Dislikes,
    string? LikeOwnWord,
    string? DislikeOwnWord,
    IReadOnlyList<PupilPassportStrength> Strengths,
    IReadOnlyList<PupilPassportOccupationCard> OccupationCards,
    IReadOnlyList<string> DiscoveryQuestions,
    IReadOnlyList<string> HomeClassTips,
    string FooterPrivacy,
    // VO-only (optional blocks hidden when empty)
    string? ArchetypeTagline,
    string? LevelLine,
    string? ProfileLine,
    string? LocationLine,
    IReadOnlyList<string>? FavoriteSubjects,
    string? SideJobAvailabilityLine,
    string? TravelLine,
    IReadOnlyList<PupilPassportSideJobType>? SideJobTypes,
    IReadOnlyList<PupilPassportSectorFit>? SectorFits,
    IReadOnlyList<string>? LearningGoals,
    string? OwnWords,
    IReadOnlyList<(string Label, string Value)> DnaTiles,
    string? LevelInfoSubline = null,
    string? FavoriteSubjectsSubline = null,
    string? SideJobInfoSubline = null,
    string? TravelInfoSubline = null,
    // G78 bijlagen (optional)
    string? MirrorBody = null,
    IReadOnlyList<PupilPassportRiasecBar>? RiasecBars = null,
    IReadOnlyList<PupilPassportCultureSlider>? CultureSliders = null,
    IReadOnlyList<PupilPassportSubjectGroup>? SubjectGroups = null,
    IReadOnlyList<PupilG78BeroepssoortCard>? BeroepssoortRanks = null,
    IReadOnlyList<string>? TopJobKeys = null,
    IReadOnlyList<string>? UsageParentTips = null,
    IReadOnlyList<string>? UsageTeacherTips = null,
    IReadOnlyList<PupilPassportValueBar>? ValueBars = null,
    IReadOnlyList<string>? G78SchoolLeukItems = null,
    IReadOnlyList<string>? G78HobbyLeukItems = null,
    IReadOnlyList<string>? G78BelangrijkItems = null,
    IReadOnlyList<(string Label, string Why)>? G78GrowthItems = null,
    bool G78RiasecPending = false,
    bool G78MeasuresCulture = true,
    PupilG78PortraitDto? G78Portrait = null,
    string? G78RiasecTitle = null,
    string? G78RiasecSubtitle = null,
    /// <summary>Red-orange VOORBEELDDATA chrome (export/mock only).</summary>
    bool G78BijlagenMockChrome = false,
    /// <summary>Only set for the parent's own download, never for the pupil or the teacher.</summary>
    ParentQuestionnaireComparisonDto? ParentComparison = null);
