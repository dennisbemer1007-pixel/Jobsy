using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen.PupilPassport;

namespace Jobsy.Core.Scholen;

/// <summary>G78 occupation suggestions with match % (≥70%, max 2 per beroepsgroep, max 5).</summary>
public static class PupilG78JobSuggestions
{
    public static IReadOnlyList<PupilG78JobSuggestionDto> Build(
        PupilResult result,
        PupilProgress? progress,
        string language = "nl")
    {
        var vak = PupilVakScores.Parse(progress?.VakScoresJson);
        var matches = PupilG78CareerScoring.TopJobMatches(result, progress, vak);
        if (matches.Count == 0)
        {
            return [];
        }

        var english = PupilVerhaalLocalized.IsEnglish(language);
        var v4 = PupilG78V4Profile.IsV4(result) ? PupilG78V4Profile.From(result, progress) : null;
        var list = new List<PupilG78JobSuggestionDto>(matches.Count);
        foreach (var match in matches)
        {
            var key = match.JobKey;
            var beroepKey = PupilG78CareerScoring.BeroepssoortKeyFor(key, result);
            var domain = beroepKey is null
                ? ""
                : PupilG78BeroepssoortCatalog.Title(beroepKey, english);
            var meter = PupilG78MiniMeter.Evaluate(key, result, progress);
            list.Add(new PupilG78JobSuggestionDto(
                PupilPassportLocalizedCopy.JobTitle(key, language),
                domain,
                PupilG78CareerScoring.MatchPercentInt(match.MatchScore),
                PupilPassportLocalizedCopy.JobBlurb(key, PupilQuestionSet.Groep78, language),
                PupilG78JobMatchExplanation.BuildHtml(key, result, progress, language),
                meter.MatchParts,
                meter.Label,
                v4 is not null && PupilG78V4Career.ForJob(v4, key)?.HasAnswerEvidence == true));
        }

        return list;
    }
}
