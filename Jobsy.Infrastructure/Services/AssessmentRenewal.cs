using System.Text.Json;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Services;

/// <summary>
/// Moves a finished result from before the separate modules to the new questionnaire when the candidate asks to
/// do the test again. The old scores stay visible and in use until the new questionnaire is finished.
/// </summary>
public static class AssessmentRenewal
{
    /// <param name="RenewedFromVersion">Version of the older result.</param>
    /// <param name="Answers">Older answers, put back when the candidate stops halfway.</param>
    public sealed record Snapshot(int RenewedFromVersion, string Answers, int HighestAnswered);

    public static Snapshot? Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.ValueKind == JsonValueKind.Object
                   && doc.RootElement.TryGetProperty(nameof(Snapshot.RenewedFromVersion), out _)
                ? doc.RootElement.Deserialize<Snapshot>()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Returns false when there is no older finished result to renew.</summary>
    internal static async Task<bool> BeginAsync(
        JobsyDbContext db,
        CandidateAssessmentAttempt attempt,
        CancellationToken cancellationToken)
    {
        if (await FindRowAsync(db, attempt.UserId, attempt.Kind, cancellationToken) is not { } row
            || !CandidateCompetencyStatuses.IsCompleted(row.Status)
            || AssessmentTestVersions.UsesModules(row.Version))
        {
            return false;
        }

        attempt.PreviousSnapshotJson = JsonSerializer.Serialize(
            new Snapshot(AssessmentTestVersions.Normalize(row.Version), row.Answers, row.HighestAnswered));
        row.Set(AssessmentTestVersions.V4, "{}", 0);
        return true;
    }

    internal static async Task RestoreAsync(
        JobsyDbContext db,
        CandidateAssessmentAttempt attempt,
        CancellationToken cancellationToken)
    {
        if (Read(attempt.PreviousSnapshotJson) is { } snapshot
            && await FindRowAsync(db, attempt.UserId, attempt.Kind, cancellationToken) is { } row)
        {
            row.Set(snapshot.RenewedFromVersion, snapshot.Answers, snapshot.HighestAnswered);
        }
    }

    private sealed record Row(
        string Status,
        int Version,
        string Answers,
        int HighestAnswered,
        Action<int, string, int> Set);

    private static async Task<Row?> FindRowAsync(
        JobsyDbContext db,
        Guid userId,
        AssessmentKind kind,
        CancellationToken cancellationToken)
    {
        switch (kind)
        {
            case AssessmentKind.Competence:
                {
                    var r = await db.CandidateCompetencies.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
                    return r is null ? null : new Row(r.Status, r.QuickScanVersion, r.AnswersJson, r.QuickScanHighestAnswered,
                        (v, a, h) => (r.QuickScanVersion, r.AnswersJson, r.QuickScanHighestAnswered) = (v, a, h));
                }
            case AssessmentKind.Career:
                {
                    var r = await db.CandidateCareerInterests.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
                    return r is null ? null : new Row(r.Status, r.QuickScanVersion, r.AnswersJson, r.QuickScanHighestAnswered,
                        (v, a, h) => (r.QuickScanVersion, r.AnswersJson, r.QuickScanHighestAnswered) = (v, a, h));
                }
            case AssessmentKind.Culture:
                {
                    var r = await db.CandidateCulturePersonalityProfiles.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
                    return r is null ? null : new Row(r.Status, r.QuickScanVersion, r.AnswersJson, r.QuickScanHighestAnswered,
                        (v, a, h) => (r.QuickScanVersion, r.AnswersJson, r.QuickScanHighestAnswered) = (v, a, h));
                }
            case AssessmentKind.Values:
                {
                    var r = await db.CandidateValuesProfiles.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
                    return r is null ? null : new Row(r.Status, r.QuickScanVersion, r.AnswersJson, r.QuickScanHighestAnswered,
                        (v, a, h) => (r.QuickScanVersion, r.AnswersJson, r.QuickScanHighestAnswered) = (v, a, h));
                }
            default:
                return null;
        }
    }
}
