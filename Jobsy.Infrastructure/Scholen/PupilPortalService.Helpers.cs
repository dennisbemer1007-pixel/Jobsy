using System.Security.Claims;
using System.Text.Json;
using Jobsy.Core.Authorization;
using Jobsy.Core.Careers;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.MboHbo;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Scholen;

public sealed partial class PupilPortalService
{
    private async Task MaybePauseClassAsync(Guid classId, CancellationToken cancellationToken)
    {
        var count = _protection.RecordClassHourFailure(classId);
        if (count < PupilLoginProtection.ClassHourFailLimit)
        {
            return;
        }

        var schoolClass = await _db.SchoolClasses.FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return;
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        schoolClass.LoginPausedUntilUtc = now.Add(PupilLoginProtection.ClassPauseDuration);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogWarning(
            "Pupil login paused for class {ClassId} ({ClassName}) until {UntilUtc} after {Count} failures/hour.",
            classId, schoolClass.Name, schoolClass.LoginPausedUntilUtc, count);
    }

    private async Task<(PupilCode? Code, SchoolClass? Class, PupilErrorDto? Error, int StatusCode)> ResolveSessionAsync(
        ClaimsPrincipal pupil,
        bool includeResult = true,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(pupil.FindFirst(PupilClaimTypes.PupilCodeId)?.Value, out var codeId)
            || !int.TryParse(pupil.FindFirst(PupilClaimTypes.SessionVersion)?.Value, out var claimVersion))
        {
            return (null, null, new PupilErrorDto(SessionInvalidError, "Sessie ongeldig."), 401);
        }

        IQueryable<PupilCode> query = _db.PupilCodes
            .AsSplitQuery()
            .Include(c => c.Progress)
            .Include(c => c.SchoolClass)!.ThenInclude(sc => sc!.School);
        if (includeResult)
        {
            query = query.Include(c => c.Result);
        }

        var code = await query.FirstOrDefaultAsync(c => c.Id == codeId, cancellationToken);

        if (code?.SchoolClass?.School is null)
        {
            return (null, null, new PupilErrorDto(SessionInvalidError, "Sessie ongeldig."), 401);
        }

        if (!code.SchoolClass.School.IsActive)
        {
            return (null, null, new PupilErrorDto(SchoolInactiveError, "School is niet actief."), 401);
        }

        if (code.SessionVersion != claimVersion)
        {
            return (null, null, new PupilErrorDto(SessionInvalidError, "Sessie beëindigd."), 401);
        }

        return (code, code.SchoolClass, null, 200);
    }

    /// <summary>
    /// Self-heal: when every item of this class's test is answered (or status is already Completed) but
    /// <see cref="PupilResult"/> is missing, retry <see cref="IPupilResultBuilder.BuildAsync"/> once.
    /// </summary>
    private async Task<bool> EnsureResultAsync(
        PupilCode code,
        PupilQuestionSetDef def,
        CancellationToken cancellationToken)
    {
        if (def.Set == PupilQuestionSet.MboHbo)
        {
            return code.Result is not null;
        }

        if (code.Result is not null)
        {
            return true;
        }

        var answers = ParseAnswers(code.Progress?.AnswersJson);
        var total = def.Bank.AllItems.Count;
        var allAnswered = answers.Count >= total
                          && def.Bank.AllItems.All(i => answers.ContainsKey(i.Id));
        if (!allAnswered && code.Status != PupilCodeStatus.Completed)
        {
            return false;
        }

        if (def.Set == PupilQuestionSet.Groep78 && !VakkenComplete(def, code.Progress))
        {
            return false;
        }

        try
        {
            await _results.BuildAsync(code.Id, cancellationToken);
            await _db.Entry(code).ReloadAsync(cancellationToken);
            if (code.Progress is not null)
            {
                await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
            }

            await _db.Entry(code).Reference(c => c.Result).LoadAsync(cancellationToken);
            return code.Result is not null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Pupil result builder failed for {CodeId} session {SessionVersion}",
                code.Id,
                code.SessionVersion);
            if (PupilG78V3FlowState.TracksSession(def.ScoringVersion))
            {
                await MarkG78V3ResultBuildFailedAsync(code, cancellationToken);
            }

            try
            {
                await _db.Entry(code).ReloadAsync(cancellationToken);
                if (code.Progress is not null)
                {
                    await _db.Entry(code.Progress).ReloadAsync(cancellationToken);
                }
            }
            catch
            {
                // Best-effort restore; the warning above already captured the builder failure.
            }

            return false;
        }
    }

    private static (PupilLoginResponse? Ok, PupilErrorDto? Error, int StatusCode) GenericFail(
        PupilQuestionSet set)
        => (null, LoginErr(GenericCodeError, set, PupilCopy.LoginInvalid(set)), 400);

    private static PupilErrorDto? Groep78ThemeRequired(PupilQuestionSet set, PupilProgress? progress)
        => PupilGroep78EntryPaths.RequiresThemeChoice(set, progress)
            ? new PupilErrorDto("theme_required", "Kies eerst jouw wereld.")
            : null;

    private static PupilErrorDto LoginErr(string code, PupilQuestionSet set, string message)
        => new(code, message, QuestionSet: set);

    private async Task<PupilQuestionSet> ResolveQuestionSetAsync(
        Guid classId,
        CancellationToken cancellationToken)
    {
        var set = await _db.SchoolClasses.AsNoTracking()
            .Where(c => c.Id == classId)
            .Select(c => (PupilQuestionSet?)c.QuestionSet)
            .FirstOrDefaultAsync(cancellationToken);
        return set ?? PupilQuestionSet.Groep78;
    }

    private static Dictionary<string, PupilPuzzleStatus> ParsePuzzles(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, PupilPuzzleStatus>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            var raw = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
            if (raw is null)
            {
                return new Dictionary<string, PupilPuzzleStatus>(StringComparer.OrdinalIgnoreCase);
            }

            var map = new Dictionary<string, PupilPuzzleStatus>(StringComparer.OrdinalIgnoreCase);
            foreach (var (key, value) in raw)
            {
                if (Enum.IsDefined(typeof(PupilPuzzleStatus), value))
                {
                    map[key] = (PupilPuzzleStatus)value;
                }
            }

            return map;
        }
        catch (JsonException)
        {
            return new Dictionary<string, PupilPuzzleStatus>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static Dictionary<string, int> ParseAnswers(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json)
                   ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static IReadOnlyList<string> ParseTagList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static int FirstUnansweredIndex(PupilQuestionSetDef def, string answersJson)
        => PupilFlow.FirstUnansweredIndex(def, ParseAnswers(answersJson));

    private static bool VakkenComplete(PupilQuestionSetDef def, PupilProgress? progress)
        => def.Set != PupilQuestionSet.Groep78
           || PupilVakScores.IsComplete(progress?.VakScoresJson);

    private static Dictionary<string, (int Leuk, int Goed)> ParseVakScoreMap(string? json)
    {
        var map = new Dictionary<string, (int Leuk, int Goed)>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in PupilVakScores.Parse(json))
        {
            map[entry.SubjectKey] = (entry.Leuk, entry.Goed);
        }

        return map;
    }

    private async Task<PupilQuestionSetDef> ResolveDefAsync(
        SchoolClass schoolClass,
        PupilCode code,
        CancellationToken cancellationToken)
    {
        if (schoolClass.QuestionSet != PupilQuestionSet.Groep78)
        {
            return _registry.ForClass(schoolClass);
        }

        var enabled = await _g78Contrast.IsEnabledAsync(cancellationToken);
        var version = PupilG78SessionVersions.Resolve(code, enabled);
        if (code.Progress is not null)
        {
            PupilG78SessionVersions.PinIfEmpty(code.Progress, version);
        }

        return _registry.ForClass(schoolClass, version);
    }

    private static string FormatLevel(SchoolLevel level) => level switch
    {
        SchoolLevel.VmboB => "vmbo-b",
        SchoolLevel.VmboK => "vmbo-k",
        SchoolLevel.VmboGt => "vmbo-gt",
        SchoolLevel.Mavo => "mavo",
        SchoolLevel.Havo => "havo",
        SchoolLevel.Vwo => "vwo",
        SchoolLevel.Mix => "mix",
        SchoolLevel.Groep78 => "groep",
        _ => "anders"
    };
}
