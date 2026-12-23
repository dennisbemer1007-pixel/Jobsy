using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using F = Jobsy.Tests.Scholen.ParentQuestionnaireFixtures;

namespace Jobsy.Tests.Scholen;

/// <summary>The parent questions and the comparison, checked against what the child's own passport says.</summary>
public sealed class ParentQuestionnaireFormTests
{
    private static readonly ParentQuestionnaireForm[] Forms = [ParentQuestionnaireForm.G78V4, ParentQuestionnaireForm.G78V3];

    [Fact]
    public void G78_4_has_one_parent_question_for_everything_in_the_passport()
    {
        Assert.Equal(PupilG78V4Fixtures.AllDimensions, ParentQuestionnaireForm.G78V4.Questions.Select(q => q.Id));
        Assert.Contains(PupilG78V4Dimensions.ProblemenOplossen, ParentQuestionnaireForm.G78V4.Questions.Select(q => q.Id));
        Assert.Equal(20, ParentQuestionnaireForm.G78V3.Questions.Select(q => q.Id).Distinct().Count());
    }

    [Fact]
    public void G78_4_uses_the_titles_of_the_passport()
    {
        var pupil = PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Maker());
        var portrait = PupilG78Portrait.Build(pupil.Result, pupil.Progress);
        var passport = portrait.Personality!.Concat(portrait.WorkPreferences!).Select(s => (s.Key, s.Title))
            .Concat(portrait.Strengths.Concat(portrait.OtherSkills!).Concat(portrait.Growth).Select(s => (Key: s.Category, Title: s.Label)))
            .ToDictionary(s => s.Key, s => s.Title);

        Assert.Equal(15, passport.Count);
        Assert.All(passport, p => Assert.Equal(p.Value, ParentQuestionnaireForm.G78V4.Questions.Single(q => q.Id == p.Key).Nl.Title));
    }

    [Fact]
    public void The_child_side_never_contradicts_the_passport()
    {
        var sideOfText = new Dictionary<(string Dimension, string Text), ParentQuestionSide>();
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(300))
        {
            var code = F.V4(answers);
            var child = ParentQuestionnaireChildAnswers.Read(ParentQuestionnaireForm.G78V4, code)!;
            var portrait = PupilG78Portrait.Build(code.Result!, code.Progress);

            foreach (var scale in portrait.Personality!.Concat(portrait.WorkPreferences!))
            {
                var (side, position) = child[scale.Key];
                Assert.Equal(scale.Position, position);
                Assert.True(side != ParentQuestionSide.High || position > 50, $"{scale.Key} {position}");
                Assert.True(side != ParentQuestionSide.Low || position < 50, $"{scale.Key} {position}");
            }

            // The same words in the passport always mean the same side here.
            foreach (var (key, text) in portrait.WorkPreferences!.Select(s => (s.Key, s.Text)).Concat(portrait.OtherSkills!.Select(s => (s.Category, s.Text))))
            {
                Assert.True(sideOfText.TryAdd((key, text), child[key].Side) || sideOfText[(key, text)] == child[key].Side, $"{key}: {text}");
            }

            Assert.All(portrait.Strengths.Where(s => !s.IsRelative), s => Assert.NotEqual(ParentQuestionSide.Low, child[s.Category].Side));
        }
    }

    [Fact]
    public void Every_answer_gives_a_complete_comparison()
    {
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(40))
        {
            foreach (var parentAnswer in Enumerable.Range(1, 5))
            {
                var comparison = F.Compare(F.V4(answers), ParentQuestionnaireForm.G78V4.Questions.ToDictionary(q => q.Id, _ => parentAnswer));

                Assert.Equal(21, comparison.Items.Count);
                Assert.All(comparison.Items, i =>
                {
                    Assert.Equal(i.Kind == ParentComparisonKind.Same, i.Child == i.Parent);
                    Assert.All(new[] { i.Child, i.Parent, i.Title, i.Theme, i.TalkQuestion }, t => Assert.False(string.IsNullOrWhiteSpace(t)));
                });
            }
        }
    }

    [Theory]
    [InlineData("nl")]
    [InlineData("en")]
    public void A_question_that_only_one_of_the_two_answered_is_left_out(string language)
    {
        foreach (var form in Forms)
        {
            var ids = form.Questions.Select(q => q.Id).ToList();
            var child = ids.Skip(2).ToDictionary(id => id, _ => new ParentQuestionnaireChildAnswer(ParentQuestionSide.High, 75));
            var parent = ids.SkipLast(3).ToDictionary(id => id, _ => 4);

            var some = ParentQuestionnaireComparisonBuilder.Build(form, child, parent, language);
            Assert.Equal(ids.Count - 5, some.Items.Count);
            Assert.Contains((ids.Count - 5).ToString(), some.Headline, StringComparison.Ordinal);

            var none = ParentQuestionnaireComparisonBuilder.Build(form, child, new Dictionary<string, int>(), language);
            Assert.Empty(none.Items);
            Assert.DoesNotContain("0", none.Headline, StringComparison.Ordinal);
            Assert.NotEqual(some.Headline, none.Headline);
        }
    }

    [Theory]
    [InlineData(0, "Jullie zien alle 21 dingen hetzelfde")]
    [InlineData(5, "Jullie zien 16 van de 21 dingen hetzelfde")]
    [InlineData(20, "Jullie zien 1 van de 21 dingen hetzelfde")]
    [InlineData(21, "Jullie kijken allebei met je eigen ogen")]
    public void Headline_counts_what_both_see(int different, string headline)
    {
        var code = F.V4(PupilG78V4Fixtures.Maker());
        Assert.Equal(headline, F.Compare(code, F.ParentSees(code, i => i < different)).Headline);
    }

    [Fact]
    public void Copy_is_plain_and_complete_in_both_languages()
    {
        foreach (var question in Forms.SelectMany(f => f.Questions))
        {
            foreach (var text in new[] { question.Nl, question.En })
            {
                string[] always = [text.Title, text.Question, text.Low, text.Middle, text.High, text.TalkQuestion];
                Assert.All(always, t => Assert.False(string.IsNullOrWhiteSpace(t), question.Id));
                Assert.Equal(question.Scale == ParentAnswerScale.Sides, text.StatementA.Length > 0 && text.StatementB.Length > 0);
                Assert.Equal(3, new[] { text.Low, text.Middle, text.High }.Distinct().Count());
                Assert.EndsWith("?", text.TalkQuestion, StringComparison.Ordinal);
                Assert.All(always.Concat([text.StatementA, text.StatementB]), t => Assert.DoesNotMatch(@"[%!—]|\bSanne\b|\bRoland\b|\{|competent|assessment|RIASEC|extravers", t));
            }

            Assert.NotEqual(question.Nl.Question, question.En.Question);
            Assert.DoesNotMatch(@"\b(je|jij|jouw|het|een|niet)\b", string.Join(' ', question.En.Question, question.En.StatementA, question.En.StatementB, question.En.Low, question.En.High, question.En.TalkQuestion));
        }

        Assert.Equal(ParentQuestionnaireUi.Nl.Keys, ParentQuestionnaireUi.En.Keys);
        Assert.All(ParentQuestionnaireUi.Nl.Values.Concat(ParentQuestionnaireUi.En.Values), t => Assert.False(string.IsNullOrWhiteSpace(t)));
        Assert.All(ParentQuestionnaireUi.Nl, t => Assert.Equal(Regex.Count(t.Value, @"\{\d\}"), Regex.Count(ParentQuestionnaireUi.En[t.Key], @"\{\d\}")));
    }

    [Fact]
    public void Broken_or_foreign_answers_are_ignored()
    {
        var form = ParentQuestionnaireForm.G78V4;
        Assert.Empty(form.ParseAnswers("{broken"));
        Assert.Empty(form.ParseAnswers("""{"9010":3,"Extraversie":3}"""));
        Assert.Empty(form.ParseAnswers($$"""{"{{form.Questions[0].Id}}":9}"""));

        var code = F.V4(PupilG78V4Fixtures.Maker());
        code.Result = new() { ScoringVersion = PupilG78ScoringVersions.V4 };
        code.Progress!.AnswersJson = "{}";
        Assert.Null(ParentQuestionnaireChildAnswers.Read(form, code));
        code.Result.ScoringVersion = PupilG78ScoringVersions.V2;
        Assert.Null(ParentQuestionnaireForm.For(code));
    }
}
