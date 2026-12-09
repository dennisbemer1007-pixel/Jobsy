using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78MiniMeterTests
{
    [Fact]
    public void Evaluate_can_reach_zero_one_and_three_parts()
    {
        var result = SampleResult();
        Assert.Equal(0, PupilG78MiniMeter.Evaluate("niet-bestaand", result, progress: null).MatchParts);

        Assert.Equal(1, OnePart(result).MatchParts);
        Assert.Equal(2, TwoParts(result).MatchParts);
        Assert.Equal(3, ThreeParts(result).MatchParts);
    }

    [Theory]
    [InlineData("dierenverzorger", """["dieren","natuur"]""")]
    public void Evaluate_with_likes_yields_meter_label(string jobKey, string likesJson)
    {
        var result = SampleResult();
        var progress = SampleProgress(likesJson);
        var meter = PupilG78MiniMeter.Evaluate(jobKey, result, progress);
        Assert.InRange(meter.MatchParts, 1, 3);
        Assert.False(string.IsNullOrWhiteSpace(meter.Label));
    }

    [Fact]
    public void Evaluate_returns_labels_for_one_two_three_parts()
    {
        var result = SampleResult();
        Assert.Equal(PupilG78MiniMeter.LabelEenBeetje, OnePart(result).Label);
        Assert.Equal(PupilG78MiniMeter.LabelGoed, TwoParts(result).Label);
        Assert.Equal(PupilG78MiniMeter.LabelEcht, ThreeParts(result).Label);
    }

    private static PupilG78MiniMeter.Result OnePart(PupilResult result)
    {
        var progress = SampleProgress("""["dieren"]""");
        return PupilG78MiniMeter.Evaluate("dierenverzorger", result, progress);
    }

    private static PupilG78MiniMeter.Result TwoParts(PupilResult result)
    {
        var progress = SampleProgress("""["dieren","natuur","sport"]""");
        progress.VakScoresJson = VakJson(("gym", 5, 5));
        result.ValuesScoresJson = """{"Autonomy":50,"Connection":85,"Achievement":55,"Stability":45,"Impact":50}""";
        return PupilG78MiniMeter.Evaluate("dierenverzorger", result, progress);
    }

    private static PupilG78MiniMeter.Result ThreeParts(PupilResult result)
    {
        var progress = SampleProgress("""["dieren","natuur","bouwen"]""");
        progress.VakScoresJson = VakJson(("natuur-techniek", 5, 5), ("gym", 5, 4));
        result.ValuesScoresJson = """{"Autonomy":50,"Connection":85,"Achievement":70,"Stability":45,"Impact":50}""";
        result.CompetenceScoresJson =
            """{"Samenwerken":80,"Resultaatgerichtheid":75,"Stressbestendigheid":70,"Innovatie":50,"Extraversie":55}""";
        return PupilG78MiniMeter.Evaluate("dierenverzorger", result, progress);
    }

    private static PupilResult SampleResult() => new()
    {
        PupilCodeId = Guid.NewGuid(),
        RiasecScoresJson =
            """{"realistic":70,"investigative":55,"artistic":40,"social":80,"enterprising":35,"conventional":40}""",
        CompetenceScoresJson = """{"Samenwerken":50,"Resultaatgerichtheid":55,"Stressbestendigheid":50,"Innovatie":50,"Extraversie":50}""",
        ValuesScoresJson = """{"Autonomy":50,"Connection":40,"Achievement":55,"Stability":45,"Impact":50}""",
    };

    private static PupilProgress SampleProgress(string likesJson) => new()
    {
        PupilCodeId = Guid.NewGuid(),
        LikesJson = likesJson,
        VakScoresJson = VakJson(("natuur-techniek", 4, 3)),
    };

    private static string VakJson(params (string Key, int Leuk, int Goed)[] entries)
    {
        var map = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, leuk, goed) in entries)
        {
            map[key] = new { leuk, goed };
        }

        return System.Text.Json.JsonSerializer.Serialize(map);
    }
}
