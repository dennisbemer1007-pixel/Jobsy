using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;

namespace Jobsy.Core.Rules;

/// <summary>g78-3 scoring: every scored item always counts; points 6−a on A scale, a on B scale.</summary>
public static class PupilG78BipolarScorer
{
    public static int? ScoreCategory(
        IEnumerable<PupilQuestion> items,
        IReadOnlyDictionary<int, int> answers,
        string category)
    {
        var scored = new List<int>();
        foreach (var item in items)
        {
            if (item.Role != PupilItemRole.Scored)
            {
                continue;
            }

            if (!answers.TryGetValue(item.Id, out var raw) || !LikertAnswerJson.IsValidAnswer(raw))
            {
                continue;
            }

            if (!string.IsNullOrEmpty(item.CategoryB))
            {
                if (string.Equals(item.Category, category, StringComparison.Ordinal))
                {
                    scored.Add(PupilG78ContrastLikertScorer.TowardA(raw));
                }

                if (string.Equals(item.CategoryB, category, StringComparison.Ordinal))
                {
                    scored.Add(PupilG78ContrastLikertScorer.TowardB(raw));
                }

                continue;
            }

            var scaleOnA = PupilG78ScaleForSide.ForSide(item, towardB: false);
            var scaleOnB = PupilG78ScaleForSide.ForSide(item, towardB: true);
            if (string.Equals(scaleOnA, category, StringComparison.Ordinal))
            {
                scored.Add(PupilG78ContrastLikertScorer.TowardA(raw));
            }

            if (string.Equals(scaleOnB, category, StringComparison.Ordinal))
            {
                scored.Add(PupilG78ContrastLikertScorer.TowardB(raw));
            }
        }

        return scored.Count == 0 ? null : LikertAnswerJson.ToPercent(scored);
    }

    public static CompetencyScores? ScoreCompetence(
        IReadOnlyDictionary<int, int> answers,
        IReadOnlyList<PupilQuestion> items)
    {
        var competence = items.Where(q => q.Model == AssessmentKind.Competence && q.Role == PupilItemRole.Scored).ToList();
        var samenwerken = ScoreCategory(competence, answers, CompetencyTestCatalog.Samenwerken);
        var resultaat = ScoreCategory(competence, answers, CompetencyTestCatalog.Resultaatgerichtheid);
        var stress = ScoreCategory(competence, answers, CompetencyTestCatalog.Stressbestendigheid);
        var innovatie = ScoreCategory(competence, answers, CompetencyTestCatalog.Innovatie);
        var extraversie = ScoreCategory(competence, answers, CompetencyTestCatalog.Extraversie);
        if (samenwerken is null && resultaat is null && stress is null && innovatie is null && extraversie is null)
        {
            return null;
        }

        return new CompetencyScores(samenwerken, resultaat, stress, innovatie, extraversie);
    }

    public static RiasecScores? ScoreCareer(
        IReadOnlyDictionary<int, int> answers,
        IReadOnlyList<PupilQuestion> items)
    {
        var career = items.Where(q => q.Model == AssessmentKind.Career && q.Role == PupilItemRole.Scored).ToList();
        int? Realistic() => ScoreCategory(career, answers, CareerTestCatalog.Realistic);
        int? Investigative() => ScoreCategory(career, answers, CareerTestCatalog.Investigative);
        int? Artistic() => ScoreCategory(career, answers, CareerTestCatalog.Artistic);
        int? Social() => ScoreCategory(career, answers, CareerTestCatalog.Social);
        int? Enterprising() => ScoreCategory(career, answers, CareerTestCatalog.Enterprising);
        int? Conventional() => ScoreCategory(career, answers, CareerTestCatalog.Conventional);
        var scores = new RiasecScores(Realistic(), Investigative(), Artistic(), Social(), Enterprising(), Conventional());
        return scores.Realistic is null && scores.Investigative is null && scores.Artistic is null
               && scores.Social is null && scores.Enterprising is null && scores.Conventional is null
            ? null
            : scores;
    }

    public static SchwartzValuesScores? ScoreValues(
        IReadOnlyDictionary<int, int> answers,
        IReadOnlyList<PupilQuestion> items)
    {
        var values = items.Where(q => q.Model == AssessmentKind.Values && q.Role == PupilItemRole.Scored).ToList();
        var autonomy = ScoreCategory(values, answers, SchwartzValuesCatalog.Autonomy);
        var connection = ScoreCategory(values, answers, SchwartzValuesCatalog.Connection);
        var achievement = ScoreCategory(values, answers, SchwartzValuesCatalog.Achievement);
        var stability = ScoreCategory(values, answers, SchwartzValuesCatalog.Stability);
        var impact = ScoreCategory(values, answers, SchwartzValuesCatalog.Impact);
        if (autonomy is null && connection is null && achievement is null && stability is null && impact is null)
        {
            return null;
        }

        return new SchwartzValuesScores(autonomy, connection, achievement, stability, impact);
    }
}
