using System.Text.Json.Serialization;
using Jobsy.Core.Contracts;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Interfaces;

public interface ICandidateCareerInterestService
{
    Task<CandidateCareerInterestStateDto> GetAsync(
        Guid userId,
        bool includeMatches = true,
        CancellationToken cancellationToken = default);

    Task<CandidateCareerInterestStateDto> SaveAsync(
        Guid userId,
        IReadOnlyDictionary<int, int> answers,
        bool complete,
        CancellationToken cancellationToken = default);

    Task<RiasecScores?> GetCompletedScoresAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetCompletedTagsAsync(Guid userId, CancellationToken cancellationToken = default);
}

public sealed record CandidateCareerInterestStateDto(
    string Status,
    IReadOnlyDictionary<int, int> Answers,
    int AnsweredCount,
    int QuestionCount,
    RiasecScores? Scores,
    RiasecScores? PreviewScores,
    string HollandCode,
    DateTime? CompletedAtUtc,
    DateTime? UpdatedAtUtc,
    IReadOnlyList<CareerQuestionDto> Questions,
    IReadOnlyList<string> RiasecTags,
    IReadOnlyList<string> MatchTags,
    string DeepAnalysisUpsellCopy,
    IReadOnlyList<CandidateMatchedVacancyDto> TopVacancies,
    CareerCompassSnapshot Compass,
    string InsightsStatus = InsightsStatuses.Ready,
    int QuickScanVersion = AssessmentTestVersions.V1,
    int QuickScanFullCount = 0,
    bool IsIndicativeDepth = false,
    AssessmentModuleResult? ModuleResult = null);

public sealed record CareerQuestionDto(
    int Id,
    string Category,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Always)] bool Reverse,
    string TextKey);
