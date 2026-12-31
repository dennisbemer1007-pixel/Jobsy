using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Privacy;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Services;

/// <summary>What the module versions share when a candidate finishes a questionnaire.</summary>
internal static class AssessmentModuleSession
{
    private static readonly SemaphoreSlim[] Turns = [.. Enumerable.Range(0, 64).Select(_ => new SemaphoreSlim(1, 1))];

    /// <summary>
    /// Lets saves by the same person run one after the other. A double click can finish a test twice at once; both
    /// requests would then see an unfinished test and add the anonymous answers twice.
    /// </summary>
    public static async Task<IDisposable> TakeTurnAsync(Guid userId, CancellationToken cancellationToken)
    {
        var turn = Turns[(uint)userId.GetHashCode() % (uint)Turns.Length];
        await turn.WaitAsync(cancellationToken);
        return new Turn(turn);
    }

    /// <summary>Full module scores for storage, or null for versions that only have the older columns.</summary>
    public static string? ScoresJson(AssessmentKind kind, int version, IReadOnlyDictionary<int, int> answers)
        => (kind == AssessmentKind.Personality || AssessmentTestVersions.UsesModules(version))
           && AssessmentModuleScorer.Score(kind, answers) is { } result
            ? AssessmentModuleScorer.Serialize(result)
            : null;

    /// <summary>
    /// The anonymous answers of this finish, for the <see cref="PsychometricResponseBuffer"/> once the result itself
    /// is saved. Only the first finish of each length counts: corrections and retakes by the same person would make
    /// items look more consistent than they are.
    /// </summary>
    public static async Task<IReadOnlyList<PsychometricResponse>> AnonymousAnswersAsync(
        JobsyDbContext db,
        Guid userId,
        AssessmentKind kind,
        int version,
        IReadOnlyDictionary<int, int> answers,
        bool finishedBefore,
        string? previousScoresJson,
        DateTime completedAtUtc,
        CancellationToken cancellationToken)
    {
        if (finishedBefore)
        {
            var reachesStandard = (kind == AssessmentKind.Personality || AssessmentTestVersions.UsesModules(version))
                && AssessmentModuleCatalog.IsStandardComplete(kind, answers)
                && AssessmentModuleScorer.Deserialize(previousScoresJson) is { FromStandard: false };
            if (!reachesStandard)
            {
                return [];
            }
        }

        var person = await db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.DateOfBirth, u.IsTestAccount, u.DemoMunicipalityId })
            .FirstOrDefaultAsync(cancellationToken);
        return person is null || person.IsTestAccount || person.DemoMunicipalityId is not null
            ? []
            : PsychometricAnonymizer.Create(kind, version, answers, person.DateOfBirth, completedAtUtc);
    }

    /// <summary>
    /// The older competence scan held Big Five items. Before its percentages make way for real competencies, the
    /// personality profile they describe moves to its own module, unless the person already has one.
    /// </summary>
    public static async Task KeepLegacyPersonalityAsync(
        JobsyDbContext db,
        CandidateCompetency row,
        CancellationToken cancellationToken)
    {
        var profile = LegacyPersonality(row);
        if (profile is null
            || await db.CandidatePersonalityProfiles.AnyAsync(p => p.UserId == row.UserId, cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        db.CandidatePersonalityProfiles.Add(new CandidatePersonalityProfile
        {
            Id = Guid.NewGuid(),
            UserId = row.UserId,
            Status = CandidateCompetencyStatuses.Completed,
            ModuleScoresJson = AssessmentModuleScorer.Serialize(profile),
            QuickScanVersion = AssessmentTestVersions.V3,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            CompletedAtUtc = row.CompletedAtUtc ?? now
        });
    }

    /// <summary>Big Five profile of a finished scan from before the separate modules, or null.</summary>
    public static AssessmentModuleResult? LegacyPersonality(CandidateCompetency? row)
        => row is null || !string.IsNullOrEmpty(row.ModuleScoresJson)
            ? null
            : AssessmentModuleScorer.PersonalityFromLegacyCompetence(CompetencyTestCatalog.CompletedScoresOrNull(
                row.Status,
                row.SamenwerkenPercent,
                row.ResultaatgerichtheidPercent,
                row.StressbestendigheidPercent,
                row.InnovatiePercent,
                row.ExtraversiePercent));

    private sealed class Turn(SemaphoreSlim turn) : IDisposable
    {
        public void Dispose() => turn.Release();
    }
}
