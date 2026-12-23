using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>G78 dream-job pick: 0–3 “parts” for the subtiel mini-meter chip (no pupil-facing numbers).</summary>
public static class PupilG78MiniMeter
{
    public const string LabelEenBeetje = "Past een beetje";
    public const string LabelGoed = "Past goed bij jou";
    public const string LabelEcht = "Past echt bij jou";

    public sealed record Result(int MatchParts, string? Label);

    public static Result Evaluate(string? jobKey, PupilResult result, PupilProgress? progress)
    {
        if (string.IsNullOrWhiteSpace(jobKey))
        {
            return new Result(0, null);
        }

        var route = PupilDreamJobRoutes.TryGet(jobKey);
        if (route is null)
        {
            return new Result(0, null);
        }

        if (PupilG78V4Profile.IsV4(result))
        {
            var v4Parts = PupilG78V4Career.MatchParts(PupilG78V4Profile.From(result, progress), jobKey);
            return new Result(v4Parts, LabelFor(v4Parts));
        }

        var scoring = PupilDreamJobFit.LoadScoring(result, progress);

        var parts = 0;
        if (PartLeuk(route, scoring))
        {
            parts++;
        }

        if (PartGoed(route, scoring))
        {
            parts++;
        }

        if (PartBelangrijk(route, scoring))
        {
            parts++;
        }

        return new Result(parts, LabelFor(parts));
    }

    private static string? LabelFor(int parts) => parts switch
    {
        1 => LabelEenBeetje,
        2 => LabelGoed,
        3 => LabelEcht,
        _ => null
    };

    public static string? CoachLinePlain(
        string jobKey,
        PupilResult result,
        PupilProgress? progress,
        string language = "nl")
    {
        var text = PupilG78JobMatchExplanation.Build(jobKey, result, progress, language);
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var trimmed = text.Trim();
        var dot = trimmed.IndexOf(". ", StringComparison.Ordinal);
        if (dot >= 0)
        {
            return trimmed[..(dot + 1)];
        }

        if (trimmed.EndsWith('.'))
        {
            return trimmed;
        }

        return trimmed + ".";
    }

    private static bool PartLeuk(PupilDreamJobRoute route, PupilDreamJobFit.DreamJobScoringState scoring)
        => route.Needs.Any(n =>
            n.Signal is not PupilNeedSignal.AlwaysCurious
            && IsLeukSignal(n.Signal)
            && IsNeedMetForLeuk(n, scoring));

    private static bool PartGoed(PupilDreamJobRoute route, PupilDreamJobFit.DreamJobScoringState scoring)
    {
        if (route.Needs.Any(n =>
                n.Signal is not PupilNeedSignal.AlwaysCurious
                && IsCompetenceSignal(n.Signal)
                && PupilDreamJobFit.IsNeedMet(n, scoring)))
        {
            return true;
        }

        return route.Needs.Any(n =>
            n.Signal is not PupilNeedSignal.AlwaysCurious
            && IsSubjectSignal(n.Signal)
            && SubjectGoedMet(n, scoring.VakScores));
    }

    private static bool PartBelangrijk(PupilDreamJobRoute route, PupilDreamJobFit.DreamJobScoringState scoring)
        => route.Needs.Any(n =>
            n.Signal is not PupilNeedSignal.AlwaysCurious
            && IsValueSignal(n.Signal)
            && PupilDreamJobFit.IsNeedMet(n, scoring));

    private static bool IsNeedMetForLeuk(PupilDreamJobNeed need, PupilDreamJobFit.DreamJobScoringState scoring)
    {
        if (IsSubjectSignal(need.Signal))
        {
            return SubjectLeukMet(need, scoring.VakScores);
        }

        return PupilDreamJobFit.IsNeedMet(need, scoring);
    }

    private static bool SubjectLeukMet(PupilDreamJobNeed need, IReadOnlyList<PupilVakScoreEntry> vakScores)
    {
        var subjectKey = SubjectKeyForSignal(need.Signal);
        if (subjectKey is null)
        {
            return false;
        }

        var entry = vakScores.FirstOrDefault(v =>
            string.Equals(v.SubjectKey, subjectKey, StringComparison.OrdinalIgnoreCase));
        return entry is not null && SubjectDimensionMet(entry.Leuk);
    }

    private static bool SubjectGoedMet(PupilDreamJobNeed need, IReadOnlyList<PupilVakScoreEntry> vakScores)
    {
        var subjectKey = SubjectKeyForSignal(need.Signal);
        if (subjectKey is null)
        {
            return false;
        }

        var entry = vakScores.FirstOrDefault(v =>
            string.Equals(v.SubjectKey, subjectKey, StringComparison.OrdinalIgnoreCase));
        return entry is not null && SubjectDimensionMet(entry.Goed);
    }

    private static bool SubjectDimensionMet(int score)
        => score is >= 1 and <= 5 && (score - 1) / 4.0 >= 0.5;

    private static string? SubjectKeyForSignal(PupilNeedSignal signal)
        => signal switch
        {
            PupilNeedSignal.SubjectRekenen => "rekenen",
            PupilNeedSignal.SubjectLezen => "lezen",
            PupilNeedSignal.SubjectNatuurTechniek => "natuur-techniek",
            PupilNeedSignal.SubjectTekenen => "tekenen",
            PupilNeedSignal.SubjectEngels => "engels",
            PupilNeedSignal.SubjectGym => "gym",
            PupilNeedSignal.SubjectMuziek => "muziek",
            _ => null
        };

    private static bool IsLeukSignal(PupilNeedSignal signal)
        => signal is PupilNeedSignal.RiasecR
            or PupilNeedSignal.RiasecI
            or PupilNeedSignal.RiasecA
            or PupilNeedSignal.RiasecS
            or PupilNeedSignal.RiasecE
            or PupilNeedSignal.RiasecC
            || IsChipSignal(signal)
            || IsSubjectSignal(signal);

    private static bool IsChipSignal(PupilNeedSignal signal)
        => signal is PupilNeedSignal.ChipDieren
            or PupilNeedSignal.ChipTechniek
            or PupilNeedSignal.ChipKoken
            or PupilNeedSignal.ChipSport
            or PupilNeedSignal.ChipMuziek
            or PupilNeedSignal.ChipTekenen
            or PupilNeedSignal.ChipComputers
            or PupilNeedSignal.ChipBouwen
            or PupilNeedSignal.ChipKleineKinderen
            or PupilNeedSignal.ChipNatuur
            or PupilNeedSignal.ChipProgrammeren
            or PupilNeedSignal.ChipRekenen
            or PupilNeedSignal.ChipGamen;

    private static bool IsCompetenceSignal(PupilNeedSignal signal)
        => signal is PupilNeedSignal.CompetenceSamenwerken
            or PupilNeedSignal.CompetenceResultaat
            or PupilNeedSignal.CompetenceStress
            or PupilNeedSignal.CompetenceInnovatie
            or PupilNeedSignal.CompetenceExtraversie;

    private static bool IsValueSignal(PupilNeedSignal signal)
        => signal is PupilNeedSignal.ValueAutonomy
            or PupilNeedSignal.ValueConnection
            or PupilNeedSignal.ValueAchievement
            or PupilNeedSignal.ValueStability
            or PupilNeedSignal.ValueImpact;

    private static bool IsSubjectSignal(PupilNeedSignal signal)
        => SubjectKeyForSignal(signal) is not null;
}
