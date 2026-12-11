using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;

namespace Jobsy.Tests.Scholen;

public sealed class PupilScholenEnCopyTests
{
    private static Dictionary<string, string> EnCatalog()
    {
        var en = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        UiStringsScholen.MergeEn(en);
        return en;
    }

    [Fact]
    public void En_start_times_match_pinned_g78_banks()
    {
        var en = EnCatalog();
        var registry = new PupilQuestionSetRegistry();
        var v2 = PupilG78SessionCopy.TotalQuestions(registry, PupilG78ScoringVersions.V2);
        var v3 = PupilG78SessionCopy.TotalQuestions(registry, PupilG78ScoringVersions.V3);

        Assert.Contains(PupilSessionDuration.Groep78En, en["Leerling.Start.NoteTime"], StringComparison.Ordinal);
        Assert.Contains(PupilSessionDuration.Groep78V3En, en["Leerling.Start.NoteTime.G78V3"], StringComparison.Ordinal);
        Assert.Contains(PupilSessionDuration.MboHboEn, en["Leerling.MboHbo.Start.NoteTime"], StringComparison.Ordinal);
        Assert.DoesNotContain("ongeveer", en["Leerling.Start.NoteTime"], StringComparison.OrdinalIgnoreCase);

        Assert.Contains($"{v3} questions", en["School.Class.SetNote.G78.Body"], StringComparison.Ordinal);
        Assert.Contains($"{v2} questions", en["School.Class.SetNote.G78.Body.V2"], StringComparison.Ordinal);
        Assert.Contains("45 to 60", en["School.Class.SetNote.G78.Body"], StringComparison.Ordinal);
        Assert.Contains("30 minutes", en["School.Class.SetNote.G78.Body.V2"], StringComparison.Ordinal);
    }

    [Fact]
    public void En_login_cooldown_mentions_quarter_hour()
    {
        var en = EnCatalog();
        Assert.Contains("quarter of an hour", en["Leerling.Login.Error.Cooldown"], StringComparison.OrdinalIgnoreCase);
        Assert.Contains("quarter of an hour", en["Leerling.Login.Error.Cooldown.Vo"], StringComparison.OrdinalIgnoreCase);
    }
}
