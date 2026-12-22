using Jobsy.Core.Scholen.Matching;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Core.Scholen;

/// <param name="HasAnswerEvidence">True when <paramref name="Reason"/> quotes at least one high answer of this pupil.</param>
public sealed record PupilG78V4CareerMatch(
    string Key,
    string SectorKey,
    double Score,
    string Reason,
    IReadOnlyList<int> EvidenceItemIds,
    bool HasAnswerEvidence);

/// <summary>
/// Jobs and sectors for g78-4: 0.55 × interests + 0.25 × competencies + 0.20 × work environment.
/// Always returns five jobs and three or four sectors, each with one sentence from the pupil's own answers.
/// </summary>
public static class PupilG78V4Career
{
    public const double InterestWeight = 0.55;
    public const double CompetencyWeight = 0.25;
    public const double EnvironmentWeight = 0.20;
    public const int JobCount = 5;
    public const int MinSectors = 3;
    public const int MaxSectors = 4;

    /// <summary>A fourth sector is only shown when it scores nearly as well as the third.</summary>
    private const double FourthSectorMaxGap = 0.10;

    private const string NoHighAnswerYet = "Je antwoorden wijzen nog niet één kant op. Kijk gerust eens of dit iets voor je is.";

    internal sealed record Lean(string Dimension, bool Right);

    internal sealed record Target(
        string Key,
        string SectorKey,
        string Letters,
        IReadOnlyList<int> InterestItems,
        IReadOnlyList<string> Competencies,
        IReadOnlyList<Lean> Environment);

    private static readonly Lean Team = new(D.EnvSamenVsAlleen, Right: false);
    private static readonly Lean Solo = new(D.EnvSamenVsAlleen, Right: true);
    private static readonly Lean Structure = new(D.EnvStructuurVsVrijheid, Right: false);
    private static readonly Lean Freedom = new(D.EnvStructuurVsVrijheid, Right: true);
    private static readonly Lean Calm = new(D.EnvRustVsDynamiek, Right: false);
    private static readonly Lean Dynamic = new(D.EnvRustVsDynamiek, Right: true);
    private static readonly Lean Meaning = new(D.EnvBetekenisVsResultaat, Right: false);
    private static readonly Lean Results = new(D.EnvBetekenisVsResultaat, Right: true);

    internal static readonly IReadOnlyList<Target> Sectors =
    [
        new("techniek-maken", "techniek-maken", "R", [9421, 9427, 9439], [D.ProblemenOplossen, D.Doorzetten], [Structure]),
        new("exact-wetenschap", "exact-wetenschap", "I", [9422, 9428, 9440], [D.ProblemenOplossen, D.Doorzetten], [Calm]),
        new("creatief-design", "creatief-design", "A", [9423, 9441, 9429], [D.CreatiefDenken], [Freedom]),
        new("taal-verhalen", "taal-verhalen", "A", [9435, 9443, 9440], [D.Communiceren, D.CreatiefDenken], [Solo]),
        new("zorg-mensen", "zorg-mensen", "S", [9430, 9442, 9424], [D.Samenwerken, D.Communiceren], [Team, Meaning]),
        new("natuur-buiten", "natuur-buiten", "R", [9433, 9439], [D.Doorzetten, D.PlannenEnOrganiseren], [Freedom]),
        new("sport-bewegen", "sport-bewegen", "SE", [9436, 9425], [D.Doorzetten, D.Samenwerken], [Dynamic, Results]),
        new("handel-organiseren", "handel-organiseren", "CE", [9432, 9438, 9426, 9431], [D.PlannenEnOrganiseren], [Structure, Results]),
        new("media-digital", "media-digital", "IA", [9434, 9429], [D.CreatiefDenken, D.ProblemenOplossen], [Freedom]),
        new("dieren-leven", "dieren-leven", "RI", [9433, 9422], [D.Doorzetten, D.ProblemenOplossen], [Meaning]),
        new("veiligheid-hulp", "veiligheid-hulp", "SR", [9437, 9430, 9439], [D.ProblemenOplossen, D.Samenwerken], [Team, Dynamic, Meaning]),
        new("ondernemen-leiden", "ondernemen-leiden", "E", [9437, 9425, 9431, 9443], [D.Communiceren, D.PlannenEnOrganiseren], [Dynamic, Results]),
    ];

    internal static readonly IReadOnlyList<Target> Jobs =
    [
        new("dierenarts", "dieren-leven", "IS", [9433, 9422, 9430], [D.ProblemenOplossen, D.Communiceren], [Meaning]),
        new("piloot", "techniek-maken", "RI", [9439, 9432], [D.ProblemenOplossen, D.PlannenEnOrganiseren], [Structure, Results]),
        new("advocaat", "taal-verhalen", "EI", [9443, 9440], [D.Communiceren, D.ProblemenOplossen], [Results]),
        new("leraar", "zorg-mensen", "S", [9424, 9443], [D.Communiceren, D.PlannenEnOrganiseren], [Team, Meaning]),
        new("arts", "zorg-mensen", "IS", [9430, 9440, 9422], [D.ProblemenOplossen, D.Communiceren], [Meaning]),
        new("architect", "creatief-design", "AI", [9441, 9427], [D.CreatiefDenken, D.PlannenEnOrganiseren], [Results]),
        new("kok", "creatief-design", "RA", [9423, 9425], [D.PlannenEnOrganiseren, D.CreatiefDenken], [Team, Dynamic]),
        new("brandweer", "veiligheid-hulp", "RS", [9439, 9430], [D.Samenwerken, D.ProblemenOplossen], [Team, Dynamic, Meaning]),
        new("game-developer", "media-digital", "IA", [9434, 9435], [D.CreatiefDenken, D.ProblemenOplossen], [Freedom]),
        new("astronaut", "exact-wetenschap", "IR", [9422, 9439], [D.Doorzetten, D.Samenwerken], [Structure, Results]),
        new("politie", "veiligheid-hulp", "SE", [9437, 9442], [D.Communiceren, D.ProblemenOplossen], [Team, Dynamic, Meaning]),
        new("verpleegkundige", "zorg-mensen", "S", [9430, 9442], [D.Samenwerken, D.Communiceren], [Team, Meaning]),
        new("ondernemer", "ondernemen-leiden", "E", [9431, 9437, 9425], [D.Doorzetten, D.CreatiefDenken], [Freedom, Dynamic, Results]),
        new("journalist", "taal-verhalen", "AI", [9435, 9440], [D.Communiceren, D.CreatiefDenken], [Freedom, Dynamic]),
        new("fotograaf", "creatief-design", "A", [9423, 9429], [D.CreatiefDenken], [Solo, Freedom]),
        new("kapper", "creatief-design", "AS", [9423, 9442], [D.Communiceren, D.CreatiefDenken], [Team, Dynamic]),
        new("programmeur", "media-digital", "IC", [9434, 9428], [D.ProblemenOplossen, D.Doorzetten], [Solo, Calm]),
        new("bouwkundige", "techniek-maken", "RC", [9427, 9432], [D.PlannenEnOrganiseren, D.ProblemenOplossen], [Structure]),
        new("tandarts", "zorg-mensen", "IS", [9430, 9444], [D.Communiceren, D.ProblemenOplossen], [Calm, Structure]),
        new("psycholoog", "zorg-mensen", "SI", [9442, 9440], [D.Communiceren], [Calm, Meaning]),
        new("fysiotherapeut", "sport-bewegen", "SR", [9430, 9436], [D.Communiceren, D.Doorzetten], [Meaning]),
        new("verloskundige", "zorg-mensen", "S", [9430, 9442], [D.Communiceren, D.ProblemenOplossen], [Dynamic, Meaning]),
        new("apotheker", "exact-wetenschap", "IC", [9422, 9444], [D.PlannenEnOrganiseren, D.Communiceren], [Structure, Calm]),
        new("rechter", "taal-verhalen", "IE", [9440, 9437], [D.Communiceren, D.ProblemenOplossen], [Calm, Structure]),
        new("notaris", "handel-organiseren", "C", [9444, 9440], [D.PlannenEnOrganiseren, D.Communiceren], [Calm, Structure]),
        new("ingenieur", "techniek-maken", "RI", [9421, 9434, 9428], [D.ProblemenOplossen, D.CreatiefDenken], [Results]),
        new("elektricien", "techniek-maken", "R", [9421, 9427], [D.ProblemenOplossen, D.PlannenEnOrganiseren], [Solo, Structure]),
        new("automonteur", "techniek-maken", "R", [9421, 9439], [D.ProblemenOplossen, D.Doorzetten], [Structure]),
        new("timmerman", "techniek-maken", "R", [9427, 9421], [D.Doorzetten, D.PlannenEnOrganiseren], [Results]),
        new("hovenier", "natuur-buiten", "R", [9433, 9427], [D.Doorzetten, D.PlannenEnOrganiseren], [Solo, Freedom]),
        new("bioloog", "natuur-buiten", "I", [9433, 9422, 9440], [D.Doorzetten, D.ProblemenOplossen], [Calm]),
        new("wetenschapper", "exact-wetenschap", "I", [9422, 9440, 9428], [D.ProblemenOplossen, D.Doorzetten], [Solo, Calm]),
        new("grafisch-ontwerper", "creatief-design", "A", [9423, 9441], [D.CreatiefDenken, D.PlannenEnOrganiseren], [Solo, Calm]),
        new("muzikant", "creatief-design", "A", [9429], [D.CreatiefDenken, D.Doorzetten], [Freedom]),
        new("acteur", "creatief-design", "AE", [9429, 9443], [D.CreatiefDenken, D.Communiceren], [Team, Dynamic]),
        new("profsporter", "sport-bewegen", "RE", [9436], [D.Doorzetten, D.PlannenEnOrganiseren], [Structure, Results]),
        new("personal-trainer", "sport-bewegen", "SE", [9436, 9431], [D.Communiceren, D.Doorzetten], [Dynamic, Results]),
        new("contentmaker", "media-digital", "AE", [9429, 9431], [D.CreatiefDenken, D.Communiceren], [Freedom, Dynamic]),
        new("marketeer", "ondernemen-leiden", "EA", [9431, 9423], [D.CreatiefDenken, D.Communiceren], [Team, Results]),
        new("accountant", "handel-organiseren", "C", [9438, 9444], [D.PlannenEnOrganiseren], [Solo, Calm, Structure]),
        new("makelaar", "handel-organiseren", "EC", [9431, 9441], [D.Communiceren, D.PlannenEnOrganiseren], [Dynamic, Results]),
        new("cabinepersoneel", "veiligheid-hulp", "SE", [9430, 9425], [D.Samenwerken, D.Communiceren], [Team, Dynamic]),
        new("militair", "veiligheid-hulp", "RE", [9439, 9437], [D.Samenwerken, D.Doorzetten], [Team, Structure, Dynamic]),
        new("pedagogisch-medewerker", "zorg-mensen", "S", [9424, 9436], [D.Samenwerken, D.CreatiefDenken], [Team, Dynamic, Meaning]),
        new("dierenverzorger", "dieren-leven", "RS", [9433], [D.PlannenEnOrganiseren, D.Doorzetten], [Calm, Meaning]),
        new("evenementenorganisator", "ondernemen-leiden", "EC", [9425, 9432], [D.PlannenEnOrganiseren, D.Samenwerken], [Team, Dynamic]),
        new("data-scientist", "exact-wetenschap", "IC", [9434, 9438, 9428], [D.ProblemenOplossen], [Solo, Calm]),
        new("bakker", "creatief-design", "RC", [9423, 9426], [D.PlannenEnOrganiseren, D.Doorzetten], [Structure, Calm]),
        new("logistiek-medewerker", "handel-organiseren", "CR", [9426, 9432], [D.PlannenEnOrganiseren, D.Samenwerken], [Structure, Team]),
        new("verkoper", "handel-organiseren", "E", [9431, 9438], [D.Communiceren, D.Samenwerken], [Team, Dynamic]),
        new("beveiliger", "veiligheid-hulp", "SR", [9437, 9444], [D.Communiceren, D.ProblemenOplossen], [Structure]),
        new("installateur", "techniek-maken", "R", [9421, 9439], [D.ProblemenOplossen, D.PlannenEnOrganiseren], [Solo]),
        new("verzorgende-ig", "zorg-mensen", "S", [9430, 9442], [D.Samenwerken, D.PlannenEnOrganiseren], [Calm, Meaning]),
        new("schilder", "techniek-maken", "RA", [9427, 9441], [D.Doorzetten, D.PlannenEnOrganiseren], [Solo, Calm]),
        new("loodgieter", "techniek-maken", "R", [9421, 9427], [D.ProblemenOplossen, D.Doorzetten], [Solo, Dynamic]),
        new("doktersassistent", "zorg-mensen", "SC", [9430, 9426], [D.Communiceren, D.PlannenEnOrganiseren], [Structure, Meaning]),
        new("ict-medewerker", "media-digital", "IR", [9434, 9421], [D.ProblemenOplossen, D.Communiceren], [Structure]),
        new("horecamedewerker", "handel-organiseren", "SE", [9425, 9431], [D.Samenwerken, D.Communiceren], [Team, Dynamic]),
    ];

    private static readonly Dictionary<string, Target> JobsByKey = Jobs.ToDictionary(j => j.Key, StringComparer.OrdinalIgnoreCase);

    public static string? SectorOf(string jobKey) => JobsByKey.GetValueOrDefault(jobKey)?.SectorKey;

    public static IReadOnlyList<string> CompetenciesOf(string jobKey) => JobsByKey.GetValueOrDefault(jobKey)?.Competencies ?? [];

    /// <summary>Exactly <paramref name="count"/> jobs. School subjects only break ties; they are not part of the g78-4 score.</summary>
    public static IReadOnlyList<PupilG78V4CareerMatch> TopJobs(
        PupilG78V4Profile profile,
        IReadOnlyList<PupilVakScoreEntry>? subjects = null,
        int count = JobCount)
    {
        var ranked = Jobs
            .Select(j => (Target: j, Score: Score(profile, j)))
            .OrderByDescending(j => Math.Round(j.Score, 4))
            .ThenByDescending(j => subjects is { Count: > 0 } ? PupilSubjectOccupationFit.FitForDreamJob(j.Target.Key, subjects) : 0)
            .ThenBy(j => j.Target.Key, StringComparer.Ordinal)
            .ToList();
        var varied = PupilCareerMatchSelection.SelectTop(
            ranked,
            j => j.Score,
            j => j.Target.SectorKey,
            minMatch: 0,
            count,
            PupilCareerMatchWeights.MaxPerGroup);
        return varied.Select(j => Match(profile, j.Target, j.Score)).ToList();
    }

    public static PupilG78V4CareerMatch? ForJob(PupilG78V4Profile profile, string jobKey)
        => JobsByKey.TryGetValue(jobKey, out var target) ? Match(profile, target, Score(profile, target)) : null;

    /// <summary>0–3: how many of interests, competencies and work environment clearly fit this job.</summary>
    public static int MatchParts(PupilG78V4Profile profile, string jobKey)
    {
        const double clearFit = 0.6;
        return JobsByKey.TryGetValue(jobKey, out var job)
            ? new[] { InterestFit(profile, job), job.Competencies.Average(profile.Fit01), EnvironmentFit(profile, job) }.Count(f => f >= clearFit)
            : 0;
    }

    /// <summary>Three or four sectors, never all of them. Two sectors do not quote the same answer when there is a choice.</summary>
    public static IReadOnlyList<PupilG78V4CareerMatch> TopSectors(PupilG78V4Profile profile)
    {
        var ranked = Sectors
            .Select((s, order) => (Target: s, Score: Score(profile, s), Order: order))
            .OrderByDescending(s => Math.Round(s.Score, 4))
            .ThenBy(s => s.Order)
            .ToList();
        var quoted = new HashSet<int>();
        var picked = new List<PupilG78V4CareerMatch>();
        foreach (var (target, score, _) in ranked)
        {
            if (picked.Count == MaxSectors
                || (picked.Count >= MinSectors && picked[^1].Score - score > FourthSectorMaxGap))
            {
                break;
            }

            var fact = BestInterestFact(profile, target.InterestItems.Except(quoted));
            if (fact is null)
            {
                continue;
            }

            quoted.Add(fact.ItemId);
            picked.Add(new PupilG78V4CareerMatch(target.Key, target.Key, score, Sentence(fact.Clause), [fact.ItemId], true));
        }

        foreach (var (target, score, _) in ranked.Where(r => picked.All(p => p.Key != r.Target.Key)))
        {
            if (picked.Count >= MinSectors)
            {
                break;
            }

            picked.Add(WithoutHighAnswer(profile, target, score));
        }

        return picked.OrderByDescending(p => p.Score).ToList();
    }

    internal static double Score(PupilG78V4Profile profile, Target target)
        => InterestWeight * InterestFit(profile, target)
           + CompetencyWeight * target.Competencies.Average(profile.Fit01)
           + EnvironmentWeight * EnvironmentFit(profile, target);

    /// <summary>Half the RIASEC letters, half the activities that look most like this work.</summary>
    private static double InterestFit(PupilG78V4Profile profile, Target target)
    {
        var letters = target.Letters.Average(l => profile.Fit01(D.InterestFor(l)));
        var answered = target.InterestItems.Select(profile.Raw).OfType<int>().Select(raw => (raw - 1) / 4.0).ToList();
        return answered.Count == 0 ? letters : (letters + answered.Average()) / 2;
    }

    private static double EnvironmentFit(PupilG78V4Profile profile, Target target)
        => target.Environment.Average(e => e.Right ? profile.Fit01(e.Dimension) : 1 - profile.Fit01(e.Dimension));

    private static PupilG78V4CareerMatch Match(PupilG78V4Profile profile, Target target, double score)
    {
        var interest = BestInterestFact(
            profile,
            target.InterestItems,
            target.Letters.SelectMany(l => PupilG78V4Profile.ItemIds(D.InterestFor(l))));
        var behaviour = target.Competencies
            .Where(c => profile.Mean(c) > 3)
            .SelectMany(c => PupilG78V4Evidence.FactsFor(profile, c))
            .OrderByDescending(f => f.Strength)
            .FirstOrDefault();
        var setting = target.Environment
            .Where(e => profile.Mean(e.Dimension) is { } mean && (e.Right ? mean > 3 : mean < 3))
            .SelectMany(e => PupilG78V4Evidence.FactsFor(profile, e.Dimension))
            .OrderByDescending(f => f.Strength)
            .FirstOrDefault();
        var facts = new[] { interest, behaviour, setting }.OfType<PupilG78V4Fact>().Take(2).ToList();
        return facts.Count == 0
            ? WithoutHighAnswer(profile, target, score)
            : new PupilG78V4CareerMatch(
                target.Key,
                target.SectorKey,
                score,
                Sentence(string.Join(", en ", facts.Select(f => f.Clause))),
                facts.Select(f => f.ItemId).ToList(),
                HasAnswerEvidence: true);
    }

    private static PupilG78V4Fact? BestInterestFact(PupilG78V4Profile profile, params IEnumerable<int>[] itemSets)
        => itemSets
            .Select(items => items
                .Where(id => profile.Raw(id) >= 4)
                .OrderByDescending(id => profile.Raw(id))
                .Select(id => new PupilG78V4Fact(
                    id,
                    PupilG78V4Profile.Question(id).Category,
                    PupilG78V4Evidence.Clause(id, profile.Raw(id)!.Value),
                    profile.Raw(id)!.Value - 3))
                .FirstOrDefault())
            .FirstOrDefault(f => f is not null);

    /// <summary>No 4 or 5 to quote: say so, or name the activity the pupil rated "wel oké".</summary>
    private static PupilG78V4CareerMatch WithoutHighAnswer(PupilG78V4Profile profile, Target target, double score)
    {
        var okay = target.InterestItems.FirstOrDefault(id => profile.Raw(id) == 3);
        var reason = okay == 0
            ? NoHighAnswerYet
            : $"Je vindt {PupilG78V4Evidence.Activity(okay)} wel oké. Kijk gerust eens of dit iets voor je is.";
        var evidence = okay == 0 ? target.InterestItems : [okay];
        return new PupilG78V4CareerMatch(target.Key, target.SectorKey, score, reason, evidence, HasAnswerEvidence: false);
    }

    private static string Sentence(string clause) => char.ToUpperInvariant(clause[0]) + clause[1..] + ".";
}
