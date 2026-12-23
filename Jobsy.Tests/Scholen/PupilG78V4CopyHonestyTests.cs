using System.Text.RegularExpressions;
using Jobsy.Core.Scholen;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Tests.Scholen;

/// <summary>
/// The fixed texts may only say what the answers support. A strength shows from a mean of 3.75, so one of its four answers
/// can still be a 1; the text therefore speaks about the whole scale and never about one item.
/// </summary>
public sealed class PupilG78V4CopyHonestyTests
{
    /// <summary>Comparisons, absolutes and claims no item measures.</summary>
    private const string Overclaims =
        @"(?i)\b(anderen|iedereen|niemand|altijd|nooit|meteen|beste|beter dan|meer dan een ander|paniek|overzicht|perfect|geweldig|super\w*|talent\w*|slim\w*|vlot\w*|kampioen|precies)\b";

    /// <summary>The answer a growth opening repeats: the item per competency; it is true from "soms" (3) up.</summary>
    private static readonly IReadOnlyDictionary<string, int> OpeningItem = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        [D.Samenwerken] = 9463,
        [D.PlannenEnOrganiseren] = 9407,
        [D.Communiceren] = 9465,
        [D.CreatiefDenken] = 9468,
    };

    /// <summary>Every activity in an interest text, with the item that asks about it and the word both share.</summary>
    public static TheoryData<char, string, int, string> InterestExamples => new()
    {
        { 'R', "repareren", 9421, "weer te maken" },
        { 'R', "bouwen", 9427, "bouwen" },
        { 'R', "natuur", 9433, "natuur|buiten" },
        { 'R', "machines", 9439, "machines" },
        { 'I', "proefjes", 9422, "proefjes" },
        { 'I', "puzzels", 9428, "puzzel|raadsel" },
        { 'I', "app of robot", 9434, "app|robot" },
        { 'I', "informatie opzoeken", 9440, "informatie|opzoek" },
        { 'A', "ontwerpen", 9423, "ontwerp" },
        { 'A', "muziek, toneel of een filmpje", 9429, "muziek|toneel|film" },
        { 'A', "schrijven", 9435, "schrijv" },
        { 'A', "inrichten", 9441, "inricht" },
        { 'S', "uitleggen", 9424, "uitleg" },
        { 'S', "zorgen voor iemand", 9430, "zorg" },
        { 'S', "groep begeleiden", 9436, "begeleid" },
        { 'S', "luisteren", 9442, "luister" },
        { 'E', "een actie opzetten", 9425, "actie" },
        { 'E', "verkopen", 9431, "verko" },
        { 'E', "leiding nemen", 9437, "leid" },
        { 'E', "vertellen waarom jouw plan goed is", 9443, "plan" },
        { 'C', "sorteren", 9426, "sorte" },
        { 'C', "een planning maken", 9432, "planning" },
        { 'C', "bedragen bijhouden", 9438, "bedrag" },
        { 'C', "foutjes opsporen", 9444, "foutjes" },
    };

    [Theory]
    [MemberData(nameof(InterestExamples))]
    public void Every_example_in_an_interest_text_is_an_answered_item(char letter, string example, int itemId, string asked)
    {
        var code = D.InterestFor(letter);
        Assert.Contains(example, PupilG78V4InterestTexts.For(code).Text, StringComparison.Ordinal);
        var question = PupilG78V4Fixtures.Bank.Questions.Single(q => q.Id == itemId);
        Assert.Equal(code, question.Category);
        Assert.True(PupilQuestionBankNlStringsG78V4.TryGet(question.TextKeyA, out var text));
        Assert.Matches($"(?i)({asked})", text);
    }

    [Fact]
    public void Interest_texts_name_no_unmeasured_hobby_and_do_not_compare()
    {
        foreach (var text in PupilG78V4InterestTexts.All)
        {
            var all = $"{text.Text} {text.Lead} {text.Coach} {text.Tag}";
            Assert.DoesNotMatch(@"(?i)dans|sport|voetbal|zingen|tekening|koken|gamen", all);
            // "iets met anderen regelen" says who joins in; it is the only place where other people are named.
            Assert.DoesNotMatch(Overclaims, all.Replace("iets met anderen", "", StringComparison.Ordinal));
            Assert.DoesNotContain("%", all, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Strengths_speak_about_the_scale_and_never_compare_or_promise()
    {
        foreach (var text in PupilG78V4CompetencyTexts.All)
        {
            Assert.DoesNotMatch(Overclaims, text.Strength);
            Assert.Matches(@"\bjij\b.*\bvaak\b|\bJij\b.*\bvaak\b", text.Strength.Split(". ")[0]);
            Assert.DoesNotMatch(@"(?i)\b(jij|je) (raakt|leert van|stelt een vraag|luistert|helpt|verdeelt)\b", text.Strength);
        }
    }

    [Fact]
    public void Growth_texts_and_tips_stay_kind_and_never_compare()
    {
        foreach (var text in PupilG78V4CompetencyTexts.All)
        {
            Assert.DoesNotMatch(@"(?i)\b(anderen|iedereen|nooit|niet goed|slecht|zwak|beste|relaxter|stress)\b", $"{text.WhatIsIt} {text.GrowthOpening} {text.GrowthRest} {text.PracticeTip}");
            Assert.DoesNotMatch(@"(?i)\b(vaak|altijd|meestal)\b", text.GrowthOpening);
        }
    }

    [Fact]
    public void A_growth_opening_about_the_pupil_repeats_an_answer_the_pupil_gave()
    {
        foreach (var text in PupilG78V4CompetencyTexts.All)
        {
            var aboutPupil = Regex.IsMatch(text.GrowthOpening, @"(?i)\bsoms\b");
            Assert.Equal(OpeningItem.ContainsKey(text.Code), aboutPupil);
            if (!aboutPupil)
            {
                continue;
            }

            var item = OpeningItem[text.Code];
            foreach (var raw in Enumerable.Range(1, 5))
            {
                var answers = PupilG78V4Fixtures.Answers(3);
                answers[item] = raw;
                Assert.Equal(raw >= 3, PupilG78V4Coherence.GrowthOpeningFits(PupilG78V4Profile.FromAnswers(answers), text.Code));
            }

            var missing = PupilG78V4Fixtures.Answers(3);
            missing.Remove(item);
            Assert.False(PupilG78V4Coherence.GrowthOpeningFits(PupilG78V4Profile.FromAnswers(missing), text.Code));
        }
    }

    [Fact]
    public void No_pupil_reads_the_sentences_the_review_rejected()
    {
        const string Rejected = "(?i)in paniek|waar anderen stoppen|dansje|vraagt en probeert|kijk je wat je ervan kunt leren|groepje kan bouwen|superhandig|cotan";
        foreach (var answers in PupilG78V4Fixtures.DiversePupils(60))
        {
            var (result, progress) = PupilG78V4Fixtures.Completed(answers);
            var portrait = PupilG78Portrait.Build(result, progress);
            Assert.DoesNotMatch(Rejected, System.Text.Json.JsonSerializer.Serialize(portrait, new System.Text.Json.JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            }));
        }
    }
}
