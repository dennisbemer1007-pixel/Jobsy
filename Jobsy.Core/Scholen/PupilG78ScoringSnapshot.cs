using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;

namespace Jobsy.Core.Scholen;

public static class PupilG78ScoringSnapshot
{
    public static PupilG78ScoringSnapshotDto? From(PupilResult? result, PupilProgress? progress)
    {
        if (result is null)
        {
            return null;
        }

        return new PupilG78ScoringSnapshotDto(
            result.CompetenceScoresJson,
            result.RiasecScoresJson,
            result.ValuesScoresJson,
            progress?.LikesJson,
            progress?.VakScoresJson,
            result.ScoringVersion,
            result.CultureScoresJson,
            result.PersonalityScoresJson,
            PupilG78V4Profile.IsV4(result) ? progress?.AnswersJson : null);
    }

    public static (PupilResult Result, PupilProgress? Progress) ToEntities(PupilG78ScoringSnapshotDto snapshot)
    {
        var result = new PupilResult
        {
            CompetenceScoresJson = snapshot.CompetenceScoresJson,
            RiasecScoresJson = snapshot.RiasecScoresJson,
            ValuesScoresJson = snapshot.ValuesScoresJson,
            ScoringVersion = snapshot.ScoringVersion ?? "",
            CultureScoresJson = snapshot.CultureScoresJson,
            PersonalityScoresJson = snapshot.PersonalityScoresJson
        };
        PupilProgress? progress = null;
        if (snapshot.LikesJson is not null || snapshot.VakScoresJson is not null || snapshot.AnswersJson is not null)
        {
            progress = new PupilProgress
            {
                LikesJson = snapshot.LikesJson ?? "[]",
                VakScoresJson = snapshot.VakScoresJson,
                AnswersJson = snapshot.AnswersJson ?? "{}"
            };
        }

        return (result, progress);
    }
}
