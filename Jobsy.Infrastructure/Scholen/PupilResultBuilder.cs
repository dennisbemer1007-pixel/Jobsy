using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Scholen;

/// <summary>Scores pupil answers with the adult catalog math for the class's own test and writes <see cref="PupilResult"/>.</summary>
public sealed class PupilResultBuilder : IPupilResultBuilder
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly JobsyDbContext _db;
    private readonly IPupilQuestionSetRegistry _registry;
    private readonly IG78ContrastQuestionsGate _g78Contrast;
    private readonly TimeProvider _clock;

    public PupilResultBuilder(
        JobsyDbContext db,
        IPupilQuestionSetRegistry registry,
        IG78ContrastQuestionsGate g78Contrast,
        TimeProvider? clock = null)
    {
        _db = db;
        _registry = registry;
        _g78Contrast = g78Contrast;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task BuildAsync(Guid pupilCodeId, CancellationToken cancellationToken = default)
    {
        var code = await _db.PupilCodes
            .Include(c => c.Progress)
            .Include(c => c.Result)
            .Include(c => c.SchoolClass)
            .FirstOrDefaultAsync(c => c.Id == pupilCodeId, cancellationToken);
        if (code?.Progress is null || code.SchoolClass is null)
        {
            return;
        }

        var progress = code.Progress;
        var contrastOn = await _g78Contrast.IsEnabledAsync(cancellationToken);
        var g78Version = code.SchoolClass.QuestionSet == PupilQuestionSet.Groep78
            ? PupilG78SessionVersions.Resolve(code, contrastOn)
            : null;
        var def = _registry.ForClass(code.SchoolClass, g78Version);
        if (code.SchoolClass.QuestionSet == PupilQuestionSet.Groep78)
        {
            PupilG78SessionVersions.PinIfEmpty(progress, def.ScoringVersion);
        }
        if (def.Set == PupilQuestionSet.MboHbo)
        {
            return;
        }

        if (def.Set == PupilQuestionSet.Groep78
            && !PupilVakScores.IsComplete(progress.VakScoresJson))
        {
            return;
        }

        if (def.Bank is not PupilQuestionBankBase bank)
        {
            throw new InvalidOperationException(
                $"Question set '{def.Key}' bank type is not supported by the result builder.");
        }

        var answersByString = ParseAnswers(progress.AnswersJson);
        // Only this code's answers of this test — no lookup of earlier answers, other codes or the other test.
        var answers = new Dictionary<int, int>();
        foreach (var item in bank.AllItems)
        {
            if (answersByString.TryGetValue(item.Id, out var value)
                && LikertAnswerJson.IsValidAnswer(value))
            {
                answers[item.NumericId] = value;
            }
        }

        var v4 = def.Bank is PupilQuestionBankG78V4 ? PupilG78V4Profile.FromAnswers(answers) : null;
        CompetencyScores? competence;
        RiasecScores? riasec;
        SchwartzValuesScores? values;
        CulturePersonalityScores? culture;
        if (v4 is not null)
        {
            (competence, riasec, values, culture) = (null, null, null, null);
        }
        else if (string.Equals(def.ScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal)
            && bank is PupilQuestionBankG78V3 g78V3)
        {
            var items = g78V3.Questions;
            competence = PupilG78BipolarScorer.ScoreCompetence(answers, items);
            riasec = PupilG78BipolarScorer.ScoreCareer(answers, items);
            values = PupilG78BipolarScorer.ScoreValues(answers, items);
            culture = null;
        }
        else if (string.Equals(def.ScoringVersion, PupilG78ScoringVersions.V2, StringComparison.Ordinal)
            && bank is PupilQuestionBankG78V2 g78V2)
        {
            var items = g78V2.Questions;
            competence = PupilG78ContrastLikertScorer.ScoreCompetence(answers, items);
            riasec = PupilG78ContrastLikertScorer.ScoreCareer(answers, items);
            values = PupilG78ContrastLikertScorer.ScoreValues(answers, items);
            culture = PupilG78ContrastLikertScorer.ScoreCulture(answers, items);
        }
        else
        {
            competence = CompetencyTestCatalog.Score(answers, bank.AsCompetencyItems());
            riasec = CareerTestCatalog.Score(answers, bank.AsCareerItems());
            values = SchwartzValuesCatalog.Score(answers, bank.AsValuesItems());
            culture = CulturePersonalityCatalog.Score(answers, bank.AsCultureItems());
        }

        var holland = CareerTestCatalog.HollandCode(riasec);
        var topValue = TopByCatalogOrder(values, SchwartzValuesCatalog.CategoryCodes, v => v switch
        {
            SchwartzValuesCatalog.Autonomy => values?.Autonomy,
            SchwartzValuesCatalog.Connection => values?.Connection,
            SchwartzValuesCatalog.Achievement => values?.Achievement,
            SchwartzValuesCatalog.Stability => values?.Stability,
            SchwartzValuesCatalog.Impact => values?.Impact,
            _ => null
        });
        var topCulture = TopByCatalogOrder(culture, CulturePersonalityCatalog.CultureDimensionCodes, c => c switch
        {
            CulturePersonalityCatalog.Autonomy => culture?.Autonomy,
            CulturePersonalityCatalog.Informal => culture?.Informal,
            CulturePersonalityCatalog.Collaboration => culture?.Collaboration,
            CulturePersonalityCatalog.Flexibility => culture?.Flexibility,
            CulturePersonalityCatalog.Innovation => culture?.Innovation,
            CulturePersonalityCatalog.PeopleFirst => culture?.PeopleFirst,
            _ => null
        });

        var now = _clock.GetUtcNow().UtcDateTime;
        var result = code.Result
                     ?? await _db.PupilResults.FirstOrDefaultAsync(r => r.PupilCodeId == code.Id, cancellationToken);
        if (result is null)
        {
            result = new PupilResult { PupilCodeId = code.Id };
            _db.PupilResults.Add(result);
        }

        code.Result = result;

        result.SchoolClassId = code.SchoolClassId;
        result.CompletedAtUtc = progress.CompletedAtUtc ?? now;
        result.CompetenceScoresJson = SerializeScores(competence);
        result.RiasecScoresJson = SerializeScores(riasec);
        result.HollandCode = string.IsNullOrEmpty(holland) ? null : holland;
        result.ValuesScoresJson = SerializeScores(values);
        result.TopValue = topValue;
        result.PersonalityScoresJson = null;
        if (PupilG78V3FlowState.TracksSession(def.ScoringVersion))
        {
            result.CultureScoresJson = null;
            result.TopCulture = null;
            var flow = PupilG78V3FlowState.Parse(progress.G78V3FlowJson);
            var flags = PupilG78V3SessionFlow.ComputeFlags(def, answersByString, progress.AnswerMetaJson, flow);
            if (flow.ReviewDone)
            {
                flags = flags with { ReviewDone = true };
            }

            result.ConsistencyFlagsJson = PupilG78V3ConsistencyDetector.Serialize(flags);
        }
        else
        {
            result.CultureScoresJson = SerializeScores(culture);
            result.TopCulture = topCulture;
            result.ConsistencyFlagsJson = null;
        }

        if (v4 is not null)
        {
            PupilG78V4ResultScores.Apply(result, v4);
        }

        // Per-test scoring version (G78 → "g78-1"; VO → "vo-1").
        result.ScoringVersion = def.ScoringVersion;
        result.DreamJobKey = progress.DreamJobKey;

        var likeKeys = ParseChipKeys(progress.LikesJson);
        var storyKeys = PupilStoryTemplates.SelectKeys(result, likeKeys, def.Set, progress);
        result.StoryTemplateVersion = PupilStoryTemplates.Version.ToString(System.Globalization.CultureInfo.InvariantCulture);
        result.StoryKeysJson = PupilStoryTemplates.Serialize(storyKeys);

        var fit = PupilDreamJobFit.Evaluate(result, progress, progress.DreamJobKey);
        result.FitSnapshotJson = fit is null ? null : PupilDreamJobFit.SerializeSnapshot(fit.Snapshot);

        code.Status = PupilCodeStatus.Completed;
        if (progress.CompletedAtUtc is null)
        {
            progress.CompletedAtUtc = now;
        }

        if (PupilG78V3FlowState.TracksSession(def.ScoringVersion))
        {
            var flow = PupilG78V3FlowState.Parse(progress.G78V3FlowJson);
            if (flow.ResultBuildFailed)
            {
                flow = flow with { ResultBuildFailed = false };
                progress.G78V3FlowJson = PupilG78V3FlowState.Serialize(flow);
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private static string SerializeScores<T>(T? value) where T : class
        => value is null ? "{}" : JsonSerializer.Serialize(value, Json);

    private static string? TopByCatalogOrder<T>(
        T? scores,
        IReadOnlyList<string> order,
        Func<string, int?> getter)
    {
        if (scores is null)
        {
            return null;
        }

        string? best = null;
        var bestVal = int.MinValue;
        foreach (var code in order)
        {
            var v = getter(code);
            if (v is null)
            {
                continue;
            }

            if (v.Value > bestVal)
            {
                bestVal = v.Value;
                best = code;
            }
        }

        return best;
    }

    private static Dictionary<string, int> ParseAnswers(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>(StringComparer.Ordinal);
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json)
                   ?? new Dictionary<string, int>(StringComparer.Ordinal);
        }
        catch
        {
            return new Dictionary<string, int>(StringComparer.Ordinal);
        }
    }

    private static List<string> ParseChipKeys(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return PupilInterestChipCatalog.NormalizeChipKeys(JsonSerializer.Deserialize<List<string>>(json));
        }
        catch
        {
            return [];
        }
    }
}
