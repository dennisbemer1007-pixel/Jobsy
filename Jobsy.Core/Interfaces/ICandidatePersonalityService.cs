using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Interfaces;

public interface ICandidatePersonalityService
{
    Task<CandidatePersonalityStateDto> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<CandidatePersonalityStateDto> SaveAsync(
        Guid userId,
        IReadOnlyDictionary<int, int> answers,
        bool complete,
        CancellationToken cancellationToken = default);
}

/// <param name="FromEarlierScan">
/// The result comes from the older combined scan, which asked Big Five questions but called them competencies.
/// </param>
public sealed record CandidatePersonalityStateDto(
    string Status,
    IReadOnlyDictionary<int, int> Answers,
    AssessmentModuleResult? ModuleResult,
    DateTime? CompletedAtUtc,
    bool FromEarlierScan,
    int QuickScanVersion = AssessmentTestVersions.V4,
    int QuickScanFullCount = 0);
