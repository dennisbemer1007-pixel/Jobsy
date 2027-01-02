namespace Jobsy.Core.Contracts.Scholen;

public sealed record PupilG78FeedbackPartDto(string PartKey, string TitleKey, string? SubtitleKey, string IconUrl);

public sealed record PupilG78FeedbackFormDto(
    bool ShowForm,
    bool FeedbackGegeven,
    IReadOnlyList<PupilG78FeedbackPartDto> Parts,
    string JourneyThemeKey);

public sealed record PupilG78FeedbackPartSubmitDto(string PartKey, string? Fun, bool Difficult);

public sealed record PupilG78FeedbackSubmitRequest(
    int? OverallFun,
    string? Length,
    string? Recognition,
  IReadOnlyList<PupilG78FeedbackPartSubmitDto>? Parts,
    string? Tip);

public sealed record PupilG78FeedbackSubmitResponse(bool RedirectPassport, bool SavedFeedback);

public sealed record AdminPupilFeedbackPartAggregateDto(
    string PartKey,
    string Title,
    string? Subtitle,
    double? AverageFun,
    int CountLeuk,
    int CountOke,
    int CountNietLeuk,
    int CountDifficult,
    int ResponseCount,
    bool HighlightDifficult);

public sealed record AdminPupilFeedbackAggregateDto(
    int SubmissionCount,
    bool ShowNumbers,
    string EmptyMessage,
    IReadOnlyList<AdminPupilFeedbackPartAggregateDto> Parts,
    IReadOnlyDictionary<string, int> OverallFunCounts,
    IReadOnlyDictionary<string, int> LengthCounts,
    IReadOnlyDictionary<string, int> RecognitionCounts,
    IReadOnlyList<string> Tips,
    int TipsPage,
    int TipsTotalPages,
    int TipsTotal,
    string? DifficultFocusNote);

public sealed record AdminPupilFeedbackQuery(
    string Period = "4w",
    Guid? SchoolId = null,
    string? TestVersion = null,
    int TipsPage = 1);
