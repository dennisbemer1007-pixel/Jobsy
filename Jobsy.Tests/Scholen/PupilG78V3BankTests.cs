using System.Text.Json;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Localization;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78V3BankTests
{
    private static readonly string JsonPath = Path.Combine(
        FindRepoRoot(),
        "docs/g78-3/items-g78-3.json");

    [Fact]
    public void Bank_has_80_items_matching_json_order_and_ids()
    {
        var doc = JsonDocument.Parse(File.ReadAllText(JsonPath));
        var expected = doc.RootElement.GetProperty("items")
            .EnumerateArray()
            .OrderBy(e => e.GetProperty("position").GetInt32())
            .Select(e => e.GetProperty("id").GetInt32())
            .ToList();

        var bank = new PupilQuestionBankG78V3();
        Assert.Equal(80, bank.Questions.Count);
        Assert.Equal(expected, bank.Questions.Select(q => q.Id).ToList());
    }

    [Fact]
    public void Registry_v3_worlds_puzzles_and_island()
    {
        var def = new PupilQuestionSetRegistry().GetGroep78(PupilG78ScoringVersions.V3);
        Assert.Equal(20, def.Worlds[0].ItemCount); // PupilWorldPlan.ItemCount
        Assert.Equal(40, def.IslandAfter);
        Assert.Equal([20, 40, 60], def.PuzzleSlots.Select(p => p.AfterItem).ToList());
        Assert.Equal("Leerling.Start.NoteTime.G78V3", def.StartTimeKey);
    }

    [Fact]
    public void New_session_default_version_is_v3_when_contrast_on()
    {
        Assert.Equal(PupilG78ScoringVersions.V3, PupilG78ScoringVersions.NormalizeOrDefault(null, contrastEnabledForNewSessions: true));
    }

    [Fact]
    public void Infer_scoring_version_detects_g78v3_from_eighty_answers()
    {
        var bank = new PupilQuestionBankG78V3();
        var answers = bank.AllItems.ToDictionary(i => i.Id, _ => 4);
        Assert.Equal(PupilG78ScoringVersions.V3, PupilG78SessionVersions.InferScoringVersionFromAnswers(answers));
    }

    [Fact]
    public void All_threes_scores_fifty_on_every_scale()
    {
        var bank = new PupilQuestionBankG78V3();
        var answers = bank.Questions.ToDictionary(q => q.Id, _ => 3);
        var competence = PupilG78BipolarScorer.ScoreCompetence(answers, bank.Questions)!;
        Assert.Equal(50, competence.Samenwerken);
        Assert.Equal(50, competence.Extraversie);
        var career = PupilG78BipolarScorer.ScoreCareer(answers, bank.Questions)!;
        Assert.Equal(50, career.Realistic);
        Assert.Equal(50, career.Social);
    }

    [Fact]
    public void Control_items_do_not_change_extraversie_score()
    {
        var bank = new PupilQuestionBankG78V3();
        var answers = bank.Questions.Where(q => q.Role == PupilItemRole.Scored).ToDictionary(q => q.Id, _ => 3);
        foreach (var c in bank.Questions.Where(q => q.Role != PupilItemRole.Scored))
        {
            answers[c.Id] = 1;
        }

        var before = PupilG78BipolarScorer.ScoreCompetence(answers, bank.Questions)!.Extraversie;
        foreach (var c in bank.Questions.Where(q => q.Role != PupilItemRole.Scored))
        {
            answers[c.Id] = 5;
        }

        var after = PupilG78BipolarScorer.ScoreCompetence(answers, bank.Questions)!.Extraversie;
        Assert.Equal(before, after);
    }

    [Fact]
    public void V3_lagoon_subtitle_key()
        => Assert.Equal("Leerling.World.Lagoon.Sub.G78V3", PupilG78SessionCopy.LagoonSubtitleKey(PupilG78ScoringVersions.V3));

    [Fact]
    public void V3_start_note_uses_45_tot_60_minuten_literal()
    {
        var nl = new Dictionary<string, string>(StringComparer.Ordinal);
        UiStringsScholen.MergeNl(nl);
        Assert.Contains("ongeveer 45 tot 60 minuten", nl["Leerling.Start.NoteTime.G78V3"], StringComparison.Ordinal);
        Assert.Contains("ongeveer 30 minuten", nl["Leerling.Start.NoteTime"], StringComparison.Ordinal);
    }

    private static string FindRepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir, "Jobsy.sln")))
            {
                return dir;
            }

            dir = Directory.GetParent(dir)?.FullName;
        }

        throw new InvalidOperationException("Repo root not found");
    }
}
