using System.Text.Json;
using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Media;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.Matching;
using Jobsy.Infrastructure.Scholen.Passport;
using SkiaSharp;

namespace Jobsy.Tests.Scholen;

/// <summary>One portrait feeds "Dit ben jij", the passport, the teacher and the parent view: these rules hold for all of them.</summary>
public sealed partial class PupilG78PortraitTests
{
    [Fact]
    public void Competency_copy_is_the_approved_blueprint_text_word_for_word()
    {
        var blueprint = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "g78-competentie-bouwstenen.md"));
        var sections = Regex.Split(blueprint, @"^#### \d\. ", RegexOptions.Multiline).Skip(1).ToList();

        Assert.Equal(sections.Count, PupilG78CompetencyCopyCatalog.All.Count);
        foreach (var (section, copy) in sections.Zip(PupilG78CompetencyCopyCatalog.All))
        {
            var lines = section.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            Assert.Equal(lines[0], copy.Label);
            Assert.Equal(AfterLabel(lines[1]), copy.WhatIs);
            Assert.Equal(AfterLabel(lines[2]), copy.Strength);
            var growth = lines[3].Split($"**{PupilG78CompetencyCopyCatalog.WeeklyTipLabel}:**");
            Assert.Equal(2, growth.Length);
            Assert.Equal(AfterLabel(growth[0]), copy.Growth);
            Assert.Equal(Unmarked(growth[1]), copy.WeeklyTip);
        }

        static string AfterLabel(string line) => Unmarked(line[(line.IndexOf(":**", StringComparison.Ordinal) is var i and >= 0
            ? i + 3
            : line.IndexOf("?**", StringComparison.Ordinal) + 3)..]);

        static string Unmarked(string text) => text.Replace("*", "", StringComparison.Ordinal).Trim();
    }

    [Fact]
    public void Every_competency_measured_by_g78_3_has_approved_copy()
    {
        var measured = new PupilQuestionBankG78V3().Questions
            .Where(q => q.Model == AssessmentKind.Competence && q.Role == PupilItemRole.Scored)
            .Select(q => q.Category)
            .Distinct();

        Assert.All(measured, category => Assert.NotNull(PupilG78CompetencyCopyCatalog.ForCategory(category)));
    }

    [Fact]
    public void Every_dream_job_has_a_profile_and_the_same_photo_on_the_web_and_in_the_passport()
    {
        var root = RepoRoot();
        foreach (var job in PupilG78JobProfileCatalog.All.Select(p => p.JobKey).Distinct())
        {
            var profile = PupilG78JobProfileCatalog.TryGet(job);
            Assert.True(profile is not null, $"{job} has no profile.");
            Assert.False(string.IsNullOrWhiteSpace(profile.Pill), job);

            Assert.True(PupilG78JobPhotoCatalog.TryGetWebPhotoPath(job, out var webPath, out _), job);
            var photoFile = PupilG78JobPhotoCatalog.PhotoFileName(job);
            Assert.True(photoFile is not null, $"{job} has no job photo file.");
            Assert.EndsWith(".webp", photoFile, StringComparison.OrdinalIgnoreCase);

            string webDisk;
            string embedDisk;
            if (PupilG78JobPhotoCatalog.HasYoungWorkerOverride(job))
            {
                webDisk = Path.Combine(root, "Jobsy.Web", "wwwroot", "leerling", "werelden", "img", "jobs", photoFile);
                embedDisk = Path.Combine(root, "Jobsy.Infrastructure", "Assets", "JobPhoto", photoFile);
            }
            else
            {
                webDisk = Path.Combine(root, "Jobsy.Web", "wwwroot", "images", "beroepen", photoFile);
                embedDisk = Path.Combine(root, "Jobsy.Infrastructure", "Assets", "Beroepen", photoFile);
            }

            Assert.True(File.Exists(webDisk), $"{job}: missing web photo {webDisk}");
            Assert.True(webPath!.EndsWith(photoFile, StringComparison.OrdinalIgnoreCase)
                        || webPath.Contains(photoFile, StringComparison.OrdinalIgnoreCase), job);
            var web = File.ReadAllBytes(webDisk);
            var embedded = File.ReadAllBytes(embedDisk);
            Assert.True(web.AsSpan().SequenceEqual(embedded), $"{job}: the passport photo differs from the web photo.");

            using var photo = SKBitmap.Decode(PupilPassportJobPhotos.TryGet(job));
            var ratio = (double)photo.Width / photo.Height;
            Assert.InRange(ratio, 1.32, 1.35);
        }

        Assert.Null(PupilPassportJobPhotos.TryGet("bestaat-niet"));
        Assert.Null(PupilPassportJobPhotos.TryGet(null));
    }

    [Fact]
    public void Profile_catalogs_only_name_answers_that_exist_in_g78_3_and_can_be_quoted()
    {
        var questions = new PupilQuestionBankG78V3().Questions.Where(q => q.Role == PupilItemRole.Scored).ToList();
        var quotable = new[] { 1, 5 }
            .SelectMany(side => PupilG78EvidenceReader.Read(PupilG78ScoringVersions.V3, questions.ToDictionary(q => q.Id, _ => side)))
            .Where(e => e.Dat is not null)
            .Select(e => e.Token)
            .ToHashSet();

        var used = PupilG78JobProfileCatalog.All.SelectMany(p => p.Answers.Select(a => (p.JobKey, a)))
            .Concat(PupilG78SectorProfileCatalog.All.SelectMany(s => s.Answers.Select(a => (s.Key, a))));
        Assert.All(used, x => Assert.True(quotable.Contains(x.a), $"{x.Item1}: {x.a}"));
    }

    [Fact]
    public void Portraits_never_contradict_themselves_and_only_quote_the_pupils_own_answers()
    {
        var random = new Random(78);
        for (var n = 0; n < 400; n++)
        {
            var (result, progress) = RandomPupil(random);
            AssertHonest(PupilG78Portrait.Build(result, progress), result, progress, $"pupil {n}");
        }
    }

    [Fact]
    public void Fixture_portraits_never_contradict_themselves()
    {
        foreach (var (name, (result, progress)) in PupilG78V3PortraitFixtures.All())
        {
            AssertHonest(PupilG78Portrait.Build(result, progress), result, progress, name);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Without_clear_answers_the_portrait_claims_nothing(bool hasAnswers)
    {
        var (result, progress) = hasAnswers
            ? PupilG78V3PortraitFixtures.EverythingEven()
            : (new PupilResult { ScoringVersion = PupilG78ScoringVersions.V3 }, new PupilProgress());

        var portrait = PupilG78Portrait.Build(result, progress);

        Assert.Empty(portrait.Strengths);
        Assert.Empty(portrait.Growth);
        Assert.Empty(portrait.Interests);
        Assert.Empty(portrait.Hobbies);
        Assert.Empty(portrait.FavoriteSubjects);
        Assert.Equal(5, portrait.Jobs.Count);
        Assert.All(portrait.Jobs, j => Assert.Equal(PupilG78Portrait.OpenJobReason, j.Reason));
        Assert.DoesNotContain("Past bij jou", AllText(portrait), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Strength_and_growth_cards_carry_the_literal_blocks_and_the_weekly_tip()
    {
        var (result, progress) = PupilG78V3PortraitFixtures.Mockup();
        var portrait = PupilG78Portrait.Build(result, progress);

        Assert.Equal(["Samenwerken", "Plannen en organiseren"], portrait.Strengths.Select(s => s.Label));
        Assert.NotEmpty(portrait.Growth);
        foreach (var card in portrait.Strengths.Concat(portrait.Growth))
        {
            var copy = PupilG78CompetencyCopyCatalog.ForCategory(card.Category)!;
            Assert.Equal(copy.WhatIs, card.WhatIs);
            Assert.NotEmpty(card.Evidence);
        }

        Assert.All(portrait.Strengths, s => Assert.Equal(PupilG78CompetencyCopyCatalog.ForCategory(s.Category)!.Strength, s.Text));
        Assert.All(portrait.Growth, g =>
        {
            var copy = PupilG78CompetencyCopyCatalog.ForCategory(g.Category)!;
            Assert.Equal(copy.Growth, g.Text);
            Assert.Equal(copy.WeeklyTip, g.WeeklyTip);
        });
    }

    private static void AssertHonest(PupilG78PortraitDto portrait, PupilResult result, PupilProgress progress, string who)
    {
        var strengths = portrait.Strengths.Select(s => s.Label).ToList();
        var growth = portrait.Growth.Select(g => g.Label).ToList();
        Assert.True(!strengths.Intersect(growth).Any(), $"{who}: {string.Join(", ", strengths)} / {string.Join(", ", growth)}");
        Assert.InRange(strengths.Count, 0, 3);
        Assert.InRange(growth.Count, 0, 2);

        var clear = PupilG78EvidenceReader.Read(result.ScoringVersion, PupilG78EvidenceReader.Answers(progress))
            .ToDictionary(e => e.ItemId);
        var quoted = portrait.Themes.SelectMany(t => t.EvidenceItemIds)
            .Concat(portrait.Strengths.SelectMany(s => s.EvidenceItemIds))
            .Concat(portrait.Growth.SelectMany(g => g.EvidenceItemIds))
            .Concat(portrait.Interests.SelectMany(i => i.EvidenceItemIds))
            .Concat(portrait.Sectors.SelectMany(s => s.EvidenceItemIds))
            .Concat(portrait.Jobs.SelectMany(j => j.EvidenceItemIds))
            .Concat(portrait.Places.SelectMany(p => p.EvidenceItemIds))
            .Concat(portrait.Values.SelectMany(v => v.EvidenceItemIds));
        Assert.All(quoted, id => Assert.True(clear.ContainsKey(id), $"{who} never clearly answered {id}."));

        Assert.All(portrait.Strengths, s => Assert.All(s.EvidenceItemIds, id => Assert.True(clear[id].IsHigh, $"{who}: {s.Label} {id}")));
        Assert.All(portrait.Growth, g => Assert.All(g.EvidenceItemIds, id => Assert.False(clear[id].IsHigh, $"{who}: {g.Label} {id}")));

        var likes = JsonSerializer.Deserialize<List<string>>(progress.LikesJson ?? "[]")!;
        Assert.All(portrait.Hobbies, h => Assert.Contains(h.Key, likes));

        Assert.InRange(portrait.Jobs.Count, 4, 5);
        Assert.Equal(portrait.Jobs.Count, portrait.Jobs.Select(j => j.JobKey).Distinct().Count());
        Assert.All(portrait.Jobs, j =>
        {
            Assert.False(string.IsNullOrWhiteSpace(j.Title));
            Assert.False(string.IsNullOrWhiteSpace(j.CategoryPill));
            Assert.InRange(j.Reason.Split(' ').Length, 5, 40);
        });
        Assert.InRange(portrait.Sectors.Count, 3, 4);

        var text = AllText(portrait);
        Assert.DoesNotContain("%", text, StringComparison.Ordinal);
        Assert.DoesNotMatch(@"(?i)\bje ouders\b", text);
        Assert.DoesNotMatch(DoubledPunctuation(), text);
    }

    private static string AllText(PupilG78PortraitDto p) => string.Join('\n',
    [
        p.HeroLead, p.CoachLine, .. p.StoryParagraphs, .. p.Themes.Select(t => t.Body), .. p.Themes.SelectMany(t => t.Tags),
        .. p.Strengths.Concat(p.Growth).SelectMany(c => new[] { c.Label, c.WhatIs, c.Text, c.WeeklyTip ?? "" }.Concat(c.Evidence)),
        .. p.Interests.SelectMany(i => i.Evidence.Append(i.Text)), .. p.Sectors.Select(s => s.Reason), .. p.Jobs.Select(j => j.Reason),
        .. p.Places.Concat(p.Values).Select(x => $"{x.Title}. {x.Text}"), .. p.SchoolTips, .. p.HomeTips,
    ]);

    private static (PupilResult Result, PupilProgress Progress) RandomPupil(Random random)
    {
        var answers = new PupilQuestionBankG78V3().AllItems.ToDictionary(i => i.NumericId, _ => random.Next(1, 6));
        var likes = PupilG78JobProfileCatalog.All.SelectMany(p => p.Likes).Distinct().OrderBy(_ => random.Next()).Take(random.Next(0, 5)).ToList();
        return PupilG78V3PortraitFixtures.FromAnswers(
            answers,
            likes,
            [.. PupilVakScores.AllSubjectKeys.Select(k => (k, random.Next(1, 6), random.Next(1, 6)))]);
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Jobsy.sln")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new DirectoryNotFoundException("Repo root not found.");
    }

    [GeneratedRegex(@"\.\.|,\.|  |\{\d\}")]
    private static partial Regex DoubledPunctuation();
}
