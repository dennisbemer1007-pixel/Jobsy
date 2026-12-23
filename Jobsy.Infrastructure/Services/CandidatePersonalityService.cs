using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Services;

/// <summary>
/// Big Five scan. Unlike the other scans it feeds neither vacancy matching nor match snapshots: personality is
/// shown to the candidate only.
/// </summary>
public sealed class CandidatePersonalityService : ICandidatePersonalityService
{
    private const AssessmentKind Kind = AssessmentKind.Personality;

    private readonly JobsyDbContext _db;
    private readonly IAssessmentResearchService _research;
    private readonly AssessmentSaveGuard _saveGuard;
    private readonly PsychometricResponseBuffer _anonymousAnswers;

    public CandidatePersonalityService(
        JobsyDbContext db,
        IAssessmentResearchService research,
        AssessmentSaveGuard saveGuard,
        PsychometricResponseBuffer anonymousAnswers)
    {
        _anonymousAnswers = anonymousAnswers;
        _db = db;
        _research = research;
        _saveGuard = saveGuard;
    }

    public async Task<CandidatePersonalityStateDto> GetAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var row = await _db.CandidatePersonalityProfiles.AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        var state = ToDto(row);
        if (state.ModuleResult is not null)
        {
            return state;
        }

        var competence = await _db.CandidateCompetencies.AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        return AssessmentModuleSession.LegacyPersonality(competence) is { } legacy
            ? state with
            {
                Status = CandidateCompetencyStatuses.Completed,
                ModuleResult = legacy,
                CompletedAtUtc = competence!.CompletedAtUtc,
                FromEarlierScan = true
            }
            : state;
    }

    public async Task<CandidatePersonalityStateDto> SaveAsync(
        Guid userId,
        IReadOnlyDictionary<int, int> answers,
        bool complete,
        CancellationToken cancellationToken = default)
    {
        using var turn = await AssessmentModuleSession.TakeTurnAsync(userId, cancellationToken);
        IReadOnlyList<PsychometricResponse> anonymous = [];
        var row = await _db.CandidatePersonalityProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        if (answers.Count == 0 && row is not null && CandidateCompetencyStatuses.IsCompleted(row.Status))
        {
            return ToDto(row);
        }

        if (QuickScanAssessmentBridge.ValidateAnswers(Kind, answers, complete, AssessmentTestVersions.V4) is { } error)
        {
            throw new InvalidOperationException(error);
        }

        if (answers.Count == 0)
        {
            if (row is not null)
            {
                throw new InvalidOperationException(
                    "Lege antwoorden overschrijven je bestaande test niet. Stuur de huidige antwoorden mee.");
            }

            return ToDto(null);
        }

        var now = DateTime.UtcNow;
        if (row is null)
        {
            row = new CandidatePersonalityProfile { Id = Guid.NewGuid(), UserId = userId, CreatedAtUtc = now };
            _db.CandidatePersonalityProfiles.Add(row);
        }

        var stored = QuickScanAssessmentBridge.ParseAnswers(Kind, row.AnswersJson, AssessmentTestVersions.V4);
        var wasCompleted = CandidateCompetencyStatuses.IsCompleted(row.Status)
            && QuickScanAssessmentBridge.IsComplete(Kind, stored, AssessmentTestVersions.V4);
        var baselineJson = row.AnswersJson;
        var answersJson = QuickScanAssessmentBridge.SerializeAnswers(Kind, answers, AssessmentTestVersions.V4);
        var scoresJson = AssessmentModuleSession.ScoresJson(Kind, AssessmentTestVersions.V4, answers);

        if (wasCompleted && !complete)
        {
            await _saveGuard.SaveDraftAsync(
                userId, Kind, AssessmentVariant.Quick, answersJson, baselineJson, cancellationToken);
        }
        else if (wasCompleted)
        {
            var noOp = await _saveGuard.CommitCompleteAsync(
                userId, Kind, AssessmentVariant.Quick, answersJson, scoresJson, baselineJson, baselineJson, cancellationToken: cancellationToken,
                extendsScan: QuickScanAssessmentBridge.IsPureExtension(Kind, stored, answers, AssessmentTestVersions.V4));
            if (noOp && row.ModuleScoresJson == scoresJson)
            {
                return ToDto(row);
            }
        }

        row.AnswersJson = answersJson;
        row.UpdatedAtUtc = now;
        if (complete)
        {
            anonymous = await AssessmentModuleSession.AnonymousAnswersAsync(
                _db, userId, Kind, AssessmentTestVersions.V4, answers, wasCompleted, row.ModuleScoresJson, now, cancellationToken);
            row.Status = CandidateCompetencyStatuses.Completed;
            row.ModuleScoresJson = scoresJson;
            row.QuickScanVersion = AssessmentTestVersions.V4;
            row.CompletedAtUtc = now;
        }

        await _db.SaveChangesAsync(cancellationToken);
        _anonymousAnswers.Add(anonymous);
        if (complete)
        {
            await ResearchQuickScanSync.AfterCompleteAsync(
                _research,
                userId,
                Kind,
                AssessmentTestVersions.V4,
                answers,
                itemDurationMs: null,
                totalDurationMs: null,
                cancellationToken);
        }

        return ToDto(row);
    }

    private static CandidatePersonalityStateDto ToDto(CandidatePersonalityProfile? row)
        => new(
            row?.Status ?? CandidateCompetencyStatuses.Draft,
            QuickScanAssessmentBridge.ParseAnswers(Kind, row?.AnswersJson, AssessmentTestVersions.V4),
            CandidateCompetencyStatuses.IsCompleted(row?.Status)
                ? AssessmentModuleScorer.Deserialize(row!.ModuleScoresJson)
                : null,
            row?.CompletedAtUtc,
            FromEarlierScan: row is not null && !AssessmentTestVersions.UsesModules(row.QuickScanVersion),
            AssessmentTestVersions.V4,
            AssessmentModuleCatalog.QuickCount(Kind));
}
