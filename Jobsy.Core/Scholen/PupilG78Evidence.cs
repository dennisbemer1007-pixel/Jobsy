using System.Globalization;
using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>One answer that leans clearly to one side, ready to quote back to the pupil.</summary>
/// <param name="IsHigh">For competencies: the chosen side is the side that shows the competency.</param>
/// <param name="Je">Main clause, "Je maakt eerst een plan, dan begin je."</param>
/// <param name="Dat">Subordinate clause without "je", "eerst een plan maakt en dan pas begint"; null when no reviewed form exists.</param>
internal sealed record PupilG78Evidence(
    int ItemId,
    bool TowardB,
    AssessmentKind Model,
    string Category,
    bool IsHigh,
    bool IsStrong,
    string Je,
    string? Dat)
{
    public string Token => ItemId.ToString(CultureInfo.InvariantCulture) + (TowardB ? "B" : "A");
}

/// <summary>
/// Reads answers with the bank and scale of the session's own scoring version. Item ids are reused between versions
/// with different sides and wording, so an id alone never says what a pupil meant.
/// </summary>
internal static class PupilG78EvidenceReader
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public static IReadOnlyDictionary<int, int> Answers(PupilProgress? progress)
    {
        if (string.IsNullOrWhiteSpace(progress?.AnswersJson))
        {
            return new Dictionary<int, int>();
        }

        try
        {
            var raw = JsonSerializer.Deserialize<Dictionary<string, int>>(progress.AnswersJson) ?? [];
            var map = new Dictionary<int, int>(raw.Count);
            foreach (var (key, value) in raw)
            {
                if (int.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out var id)
                    && LikertAnswerJson.IsValidAnswer(value))
                {
                    map[id] = value;
                }
            }

            return map;
        }
        catch (JsonException)
        {
            return new Dictionary<int, int>();
        }
    }

    public static IReadOnlyList<PupilG78Evidence> Read(string? scoringVersion, IReadOnlyDictionary<int, int> answers)
    {
        var list = new List<PupilG78Evidence>();
        foreach (var item in PupilG78QuestionBanks.ForVersion(scoringVersion).Questions)
        {
            if (item.Role != PupilItemRole.Scored || !answers.TryGetValue(item.Id, out var raw))
            {
                continue;
            }

            if (item.IsContrast ? raw == 3 : raw < 4)
            {
                continue;
            }

            var towardB = item.IsContrast && raw > 3;
            if (!TryForms(scoringVersion, item.Id, towardB, out var je, out var dat))
            {
                continue;
            }

            var hasTwoScales = !string.IsNullOrEmpty(item.CategoryB);
            list.Add(new PupilG78Evidence(
                item.Id,
                towardB,
                item.Model,
                towardB && hasTwoScales ? item.CategoryB! : item.Category,
                IsHigh: hasTwoScales || (item.IsContrast ? towardB == (item.HighPole == PupilPole.B) : !item.Reverse),
                IsStrong: raw is 1 or 5,
                je,
                dat));
        }

        return list;
    }

    /// <summary>Competency averages on the 1–5 scale; categories without answers are left out.</summary>
    public static IReadOnlyDictionary<string, double> CompetencyAverages(
        PupilResult result,
        IReadOnlyDictionary<int, int> answers)
    {
        var points = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in PupilG78QuestionBanks.ForVersion(result.ScoringVersion).Questions)
        {
            if (item.Model != AssessmentKind.Competence
                || item.Role != PupilItemRole.Scored
                || !answers.TryGetValue(item.Id, out var raw))
            {
                continue;
            }

            var mirrored = item.IsContrast ? item.HighPole == PupilPole.A : item.Reverse;
            if (!points.TryGetValue(item.Category, out var list))
            {
                points[item.Category] = list = [];
            }

            list.Add(mirrored ? 6 - raw : raw);
        }

        if (points.Count > 0)
        {
            return points.ToDictionary(p => p.Key, p => p.Value.Average(), StringComparer.OrdinalIgnoreCase);
        }

        return Averages<CompetencyScores>(
            result.CompetenceScoresJson,
            CompetencyTestCatalog.QuickScanCategories,
            (scores, category) => category switch
            {
                CompetencyTestCatalog.Samenwerken => scores.Samenwerken,
                CompetencyTestCatalog.Resultaatgerichtheid => scores.Resultaatgerichtheid,
                CompetencyTestCatalog.Stressbestendigheid => scores.Stressbestendigheid,
                CompetencyTestCatalog.Innovatie => scores.Innovatie,
                CompetencyTestCatalog.Extraversie => scores.Extraversie,
                _ => null,
            });
    }

    public static IReadOnlyDictionary<string, double> CareerAverages(PupilResult result)
        => Averages<RiasecScores>(
            result.RiasecScoresJson,
            [
                CareerTestCatalog.Realistic, CareerTestCatalog.Investigative, CareerTestCatalog.Artistic,
                CareerTestCatalog.Social, CareerTestCatalog.Enterprising, CareerTestCatalog.Conventional,
            ],
            (scores, category) => category switch
            {
                CareerTestCatalog.Realistic => scores.Realistic,
                CareerTestCatalog.Investigative => scores.Investigative,
                CareerTestCatalog.Artistic => scores.Artistic,
                CareerTestCatalog.Social => scores.Social,
                CareerTestCatalog.Enterprising => scores.Enterprising,
                CareerTestCatalog.Conventional => scores.Conventional,
                _ => null,
            });

    public static IReadOnlyDictionary<string, double> ValueAverages(PupilResult result)
        => Averages<SchwartzValuesScores>(
            result.ValuesScoresJson,
            [
                SchwartzValuesCatalog.Autonomy, SchwartzValuesCatalog.Connection, SchwartzValuesCatalog.Achievement,
                SchwartzValuesCatalog.Stability, SchwartzValuesCatalog.Impact,
            ],
            (scores, category) => category switch
            {
                SchwartzValuesCatalog.Autonomy => scores.Autonomy,
                SchwartzValuesCatalog.Connection => scores.Connection,
                SchwartzValuesCatalog.Achievement => scores.Achievement,
                SchwartzValuesCatalog.Stability => scores.Stability,
                SchwartzValuesCatalog.Impact => scores.Impact,
                _ => null,
            });

    private static Dictionary<string, double> Averages<T>(
        string? json,
        IEnumerable<string> categories,
        Func<T, string, int?> percent)
        where T : class
    {
        var map = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(json))
        {
            return map;
        }

        T? scores;
        try
        {
            scores = JsonSerializer.Deserialize<T>(json, JsonOpts);
        }
        catch (JsonException)
        {
            return map;
        }

        if (scores is null)
        {
            return map;
        }

        foreach (var category in categories)
        {
            if (percent(scores, category) is { } p)
            {
                map[category] = 1 + (Math.Clamp(p, 0, 100) / 25.0);
            }
        }

        return map;
    }

    private static bool TryForms(string? version, int id, bool towardB, out string je, out string? dat)
    {
        dat = null;
        if (string.Equals(version, PupilG78ScoringVersions.V3, StringComparison.Ordinal))
        {
            if (PupilQuestionBankDatFormsG78V3.TryGet(id, towardB, out var v3Dat))
            {
                dat = WithoutSubject(v3Dat);
            }

            return PupilQuestionBankJeFormsG78V3.TryGet(id, towardB, out je)
                   || PupilQuestionBankJeFormsG78V2.TryGet(id, towardB, out je);
        }

        if (string.Equals(version, PupilG78ScoringVersions.V2, StringComparison.Ordinal))
        {
            return PupilQuestionBankJeFormsG78V2.TryGet(id, towardB, out je);
        }

        je = PupilG78QuestionJeForms.ForItem(id) ?? "";
        if (PupilG78QuestionJeForms.DatForItem(id) is { } v1Dat)
        {
            dat = WithoutSubject(v1Dat);
        }

        return je.Length > 0;
    }

    private static string WithoutSubject(string dat)
        => dat.StartsWith("je ", StringComparison.Ordinal) ? dat[3..] : dat;
}
