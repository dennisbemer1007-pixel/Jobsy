using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen.Matching;

namespace Jobsy.Core.Scholen;

public sealed record PupilG78BeroepssoortRank(string Key, double Score);

public sealed record PupilG78JobMatch(string JobKey, double MatchScore);

public sealed record PupilG78JobScoreFactors(
    double RiasecFit,
    double SubjectFit,
    double ChipFit,
    char PrimaryRiasecLetter);

/// <summary>Deterministic G78 job and beroepssoort ranking (no AI).</summary>
public static class PupilG78CareerScoring
{
    private const double DefaultMinJobMatch = PupilCareerMatchWeights.DefaultMinMatch;
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public static IReadOnlyList<PupilG78JobMatch> TopJobMatches(
        PupilResult result,
        PupilProgress? progress,
        IReadOnlyList<PupilVakScoreEntry> vakScores,
        double minMatch = DefaultMinJobMatch,
        int maxCount = 5)
    {
        if (PupilG78V4Profile.IsV4(result))
        {
            return PupilG78V4Career.TopJobs(PupilG78V4Profile.From(result, progress), vakScores, maxCount)
                .Select(m => new PupilG78JobMatch(m.Key, m.Score))
                .ToList();
        }

        var riasec = Deserialize<RiasecScores>(result.RiasecScoresJson);
        var likes = ParseChips(progress?.LikesJson);
        var threshold = Math.Clamp(minMatch, 0, 1);
        var ownAnswers = OwnV3Answers(result, progress);
        var allRanked = CandidateJobKeys(likes)
            .Select(key => (Key: key, Score: ScoreJob(key, riasec, likes, vakScores)))
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => PupilG78JobProfileCatalog.TryGet(x.Key)?.Answers.Count(ownAnswers.Contains) ?? 0)
            .ThenBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
            .Select(x => new PupilG78JobMatch(x.Key, x.Score))
            .ToList();

        var selected = PupilCareerMatchSelection.SelectTop(
            allRanked,
            m => m.MatchScore,
            m => PrimaryBeroepssoortKey(m.JobKey) ?? "",
            threshold,
            maxCount,
            PupilCareerMatchWeights.MaxPerGroup);

        if (selected.Count >= Math.Min(maxCount, 4) || allRanked.Count == 0)
        {
            return selected;
        }

        var fallbackMin = string.Equals(result.ScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal)
            ? 0
            : Math.Max(0, threshold - 0.15);
        return PupilCareerMatchSelection.SelectTop(
            allRanked,
            m => m.MatchScore,
            m => PrimaryBeroepssoortKey(m.JobKey) ?? "",
            fallbackMin,
            maxCount,
            PupilCareerMatchWeights.MaxPerGroup);
    }

    /// <summary>Rounded 0–100 display percent from the same 0–1 score used for ranking and threshold.</summary>
    public static int MatchPercentInt(double matchScore)
        => Math.Clamp((int)Math.Round(Math.Clamp(matchScore, 0, 1) * 100, MidpointRounding.AwayFromZero), 0, 100);

    public static PupilG78JobScoreFactors ScoreFactors(
        string jobKey,
        PupilResult result,
        PupilProgress? progress,
        IReadOnlyList<PupilVakScoreEntry> vakScores)
    {
        var riasec = Deserialize<RiasecScores>(result.RiasecScoresJson);
        var likes = ParseChips(progress?.LikesJson);
        var letters = JobPrimaryLetters(jobKey);
        var primary = letters.Count > 0 ? letters[0] : 'S';
        return new PupilG78JobScoreFactors(
            JobRiasecFit(jobKey, riasec),
            JobSubjectFit(jobKey, vakScores),
            JobChipFit(jobKey, likes),
            primary);
    }

    public static IReadOnlyList<string> TopJobKeys(
        PupilResult result,
        PupilProgress? progress,
        IReadOnlyList<PupilVakScoreEntry> vakScores,
        int take = 5)
        => TopJobMatches(result, progress, vakScores, DefaultMinJobMatch, take)
            .Select(m => m.JobKey)
            .ToList();

    /// <summary>Primary beroepsgroep cluster for a job key (for PDF labels).</summary>
    public static string? PrimaryBeroepssoortKey(string jobKey)
    {
        if (string.IsNullOrWhiteSpace(jobKey))
        {
            return null;
        }

        string? match = null;
        foreach (var entry in PupilG78BeroepssoortCatalog.All)
        {
            if (BeroepJobHints(entry.Key).Any(h =>
                    string.Equals(jobKey, h, StringComparison.OrdinalIgnoreCase)))
            {
                match = entry.Key;
            }
        }

        return match;
    }

    /// <summary>Beroepsgroep of a job in the catalog that belongs to this result's question set.</summary>
    public static string? BeroepssoortKeyFor(string jobKey, PupilResult result)
        => PupilG78V4Profile.IsV4(result) ? PupilG78V4Career.SectorOf(jobKey) : PrimaryBeroepssoortKey(jobKey);

    public static IReadOnlyList<PupilG78BeroepssoortRank> TopBeroepssoorten(
        PupilResult result,
        IReadOnlyList<PupilVakScoreEntry> vakScores,
        int take = 10,
        PupilProgress? progress = null)
    {
        if (PupilG78V4Profile.IsV4(result))
        {
            return PupilG78V4Career.TopSectors(PupilG78V4Profile.From(result, progress))
                .Take(take)
                .Select(s => new PupilG78BeroepssoortRank(s.Key, s.Score))
                .ToList();
        }

        var riasec = Deserialize<RiasecScores>(result.RiasecScoresJson);
        var scores = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in PupilG78BeroepssoortCatalog.All)
        {
            scores[entry.Key] = 0;
        }

        foreach (var vak in vakScores)
        {
            var weight = PupilVakScores.SubjectWeight(vak);
            if (weight <= 0)
            {
                continue;
            }

            var map = PupilSubjectMap.TryGet(vak.SubjectKey);
            if (map is null)
            {
                continue;
            }

            foreach (var bKey in map.BeroepssoortKeys)
            {
                scores[bKey] = scores.GetValueOrDefault(bKey) + weight * RiasecAffinity(bKey, riasec);
            }
        }

        foreach (var entry in PupilG78BeroepssoortCatalog.All)
        {
            scores[entry.Key] += 0.15 * RiasecAffinity(entry.Key, riasec);
        }

        return scores
            .OrderByDescending(x => x.Value)
            .ThenBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
            .Take(take)
            .Select(x => new PupilG78BeroepssoortRank(x.Key, x.Value))
            .ToList();
    }

    /// <summary>Breaks ties: many jobs share one interest letter, so the pupil's own answers about the work decide.</summary>
    private static HashSet<string> OwnV3Answers(PupilResult result, PupilProgress? progress)
        => string.Equals(result.ScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal)
            ? PupilG78EvidenceReader.Read(result.ScoringVersion, PupilG78EvidenceReader.Answers(progress))
                .Where(e => e.IsHigh)
                .Select(e => e.Token)
                .ToHashSet(StringComparer.Ordinal)
            : [];

    private static double ScoreJob(
        string jobKey,
        RiasecScores? riasec,
        IReadOnlySet<string> likes,
        IReadOnlyList<PupilVakScoreEntry> vakScores)
    {
        var riasecFit = JobRiasecFit(jobKey, riasec);
        var subjectFit = JobSubjectFit(jobKey, vakScores);
        var chipFit = JobChipFit(jobKey, likes);
        return PupilCareerMatchWeights.G78Riasec * riasecFit
               + PupilCareerMatchWeights.G78Vakken * subjectFit
               + PupilCareerMatchWeights.G78Overige * chipFit;
    }

    private static double JobRiasecFit(string jobKey, RiasecScores? riasec)
    {
        if (riasec is null)
        {
            return 0.35;
        }

        var letters = JobPrimaryLetters(jobKey);
        if (letters.Count == 0)
        {
            return 0.35;
        }

        var sum = 0.0;
        foreach (var letter in letters)
        {
            var code = letter switch
            {
                'R' => CareerTestCatalog.Realistic,
                'I' => CareerTestCatalog.Investigative,
                'A' => CareerTestCatalog.Artistic,
                'S' => CareerTestCatalog.Social,
                'E' => CareerTestCatalog.Enterprising,
                'C' => CareerTestCatalog.Conventional,
                _ => CareerTestCatalog.Social
            };
            sum += riasec.Get(code) / 100.0;
        }

        return Math.Clamp(sum / letters.Count, 0, 1);
    }

    private static double JobSubjectFit(string jobKey, IReadOnlyList<PupilVakScoreEntry> vakScores)
    {
        if (vakScores.Count == 0)
        {
            return PupilCareerMatchWeights.NeutralSubjectFit;
        }

        return PupilSubjectOccupationFit.FitForDreamJob(jobKey, vakScores);
    }

    private static IEnumerable<string> BeroepJobHints(string beroepKey) => beroepKey switch
    {
        "techniek-maken" => ["timmerman", "elektricien", "automonteur", "ingenieur", "bouwkundige", "schilder"],
        "exact-wetenschap" => ["bioloog", "wetenschapper", "doktersassistent", "ingenieur"],
        "creatief-design" => ["grafisch-ontwerper", "fotograaf", "muzikant", "acteur", "contentmaker", "kok"],
        "taal-verhalen" => ["journalist", "leraar", "advocaat"],
        "zorg-mensen" => ["leraar", "verpleegkundige", "pedagogisch", "dierenverzorger", "fysiotherapeut"],
        "natuur-buiten" => ["hovenier", "bioloog", "brandweer"],
        "sport-bewegen" => ["personal-trainer", "profsporter", "fysiotherapeut"],
        "handel-organiseren" => ["verkoper", "logistiek", "accountant", "kapper"],
        "media-digital" => ["programmeur", "contentmaker", "game-developer", "ict-medewerker"],
        "dieren-leven" => ["dierenarts", "dierenverzorger", "bioloog"],
        "veiligheid-hulp" => ["politie", "brandweer", "verpleegkundige"],
        "ondernemen-leiden" => ["ondernemer", "verkoper", "evenementenorganisator"],
        _ => []
    };

    private static double JobChipFit(string jobKey, IReadOnlySet<string> likes)
    {
        if (likes.Count == 0)
        {
            return PupilCareerMatchWeights.G78ChipNeutral;
        }

        var matchCount = 0;
        foreach (var like in likes)
        {
            if (!PupilRiasecJobIdeas.LikeJobsForScoring.TryGetValue(like, out var jobs))
            {
                continue;
            }

            if (jobs.Any(j => string.Equals(j, jobKey, StringComparison.OrdinalIgnoreCase)))
            {
                matchCount++;
            }
        }

        return matchCount switch
        {
            0 => PupilCareerMatchWeights.G78ChipNeutral,
            1 => PupilCareerMatchWeights.G78ChipOneMatch,
            _ => PupilCareerMatchWeights.G78ChipTwoOrMore,
        };
    }

    private static double RiasecAffinity(string beroepKey, RiasecScores? riasec)
    {
        if (riasec is null)
        {
            return 0.3;
        }

        var letters = beroepKey switch
        {
            "techniek-maken" or "exact-wetenschap" => "RI",
            "creatief-design" or "taal-verhalen" or "media-digital" => "AS",
            "zorg-mensen" or "sport-bewegen" or "veiligheid-hulp" => "S",
            "natuur-buiten" or "dieren-leven" => "IR",
            "handel-organiseren" or "ondernemen-leiden" => "EC",
            _ => "S"
        };

        var sum = 0.0;
        foreach (var c in letters)
        {
            var code = c switch
            {
                'R' => CareerTestCatalog.Realistic,
                'I' => CareerTestCatalog.Investigative,
                'A' => CareerTestCatalog.Artistic,
                'S' => CareerTestCatalog.Social,
                'E' => CareerTestCatalog.Enterprising,
                'C' => CareerTestCatalog.Conventional,
                _ => CareerTestCatalog.Social
            };
            sum += riasec.Get(code) / 100.0;
        }

        return Math.Clamp(sum / letters.Length, 0, 1);
    }

    private static HashSet<string> CandidateJobKeys(IReadOnlySet<string> likes)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var list in PupilRiasecJobIdeas.Groep78LetterPoolForScoring.Values)
        {
            foreach (var key in list)
            {
                set.Add(key);
            }
        }

        foreach (var like in likes)
        {
            if (PupilRiasecJobIdeas.LikeJobsForScoring.TryGetValue(like, out var jobs))
            {
                foreach (var key in jobs)
                {
                    set.Add(key);
                }
            }
        }

        foreach (var key in DreamJobCatalog.All.Select(j => j.Key))
        {
            set.Add(key);
        }

        return set;
    }

    private static IReadOnlyList<char> JobPrimaryLetters(string jobKey)
    {
        foreach (var (letter, jobs) in PupilRiasecJobIdeas.Groep78LetterPoolForScoring)
        {
            if (jobs.Any(j => string.Equals(j, jobKey, StringComparison.OrdinalIgnoreCase)))
            {
                return [letter];
            }
        }

        // Not in a letter pool: without this every such job counted as "helpen", so a helper was shown "accountant".
        return PupilG78JobProfileCatalog.TryGet(jobKey) is { Letters.Length: > 0 } profile ? [profile.Letters[0]] : ['S'];
    }

    private static HashSet<string> ParseChips(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            var list = JsonSerializer.Deserialize<List<string>>(json) ?? [];
            return new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static T? Deserialize<T>(string? json) where T : class
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOpts);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
