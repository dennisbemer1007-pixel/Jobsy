using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;

namespace Jobsy.Core.Scholen;

/// <summary>Teacher &quot;Laat opnieuw doen&quot; for groep 7/8: wipe answers, keep code.</summary>
public static class PupilG78V3Groep78Reset
{
    public static void ApplyTeacherRedo(PupilCode code, PupilQuestionSet questionSet, bool contrastEnabledForNewSessions)
    {
        if (questionSet != PupilQuestionSet.Groep78)
        {
            return;
        }

        code.Status = PupilCodeStatus.NotStarted;
        code.Result = null;
        if (code.Progress is null)
        {
            code.Progress = new PupilProgress { PupilCodeId = code.Id };
        }

        var progress = code.Progress;
        var now = DateTime.UtcNow;
        progress.QuestionScoringVersion = PupilG78ScoringVersions.NormalizeOrDefault(null, contrastEnabledForNewSessions);
        progress.AnswersJson = "{}";
        progress.AnswerMetaJson = null;
        progress.G78V3FlowJson = null;
        progress.CurrentIndex = 0;
        progress.StartedAtUtc = now;
        progress.UpdatedAtUtc = now;
        progress.CompletedAtUtc = null;
        progress.ChipsSavedAtUtc = null;
        progress.LikesJson = "[]";
        progress.DislikesJson = "[]";
        progress.LikeOtherWord = null;
        progress.DislikeOtherWord = null;
        progress.PuzzlesJson = "{}";
        progress.VakScoresJson = null;
        progress.DreamJobKey = null;
        progress.DreamJobDisplayTitle = null;
    }
}
