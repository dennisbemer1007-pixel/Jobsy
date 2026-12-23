namespace Jobsy.Core.Scholen;

public enum PupilG78V4Band
{
    Left,
    Mix,
    Right,
}

public enum PupilG78V4InterestShape
{
    /// <summary>At least one interest stands out (mean ≥ 3.50).</summary>
    Clear,

    /// <summary>All interests are about equally fun.</summary>
    Flat,

    /// <summary>Interests differ, but none reaches 3.50.</summary>
    Cautious,
}

/// <param name="IsClear">False when the pupil has no (second) competency at 3.75: then the text says "laat je het vaakst zien".</param>
public sealed record PupilG78V4Strength(string Code, bool IsClear);

/// <param name="IsStretch">True when every competency is above 3.25: then the text says "nóg sterker in worden".</param>
public sealed record PupilG78V4Growth(string Code, bool IsStretch);

public sealed record PupilG78V4Interest(string Code, bool IsClear);

/// <summary>Which dimensions the report may talk about. Strengths and growth come from one ranking and can never overlap.</summary>
public sealed record PupilG78V4Selection(
    IReadOnlyList<PupilG78V4Strength> Strengths,
    IReadOnlyList<PupilG78V4Growth> Growth,
    IReadOnlyList<PupilG78V4Interest> Interests,
    PupilG78V4InterestShape InterestShape)
{
    public const double StrengthMin = 3.75;
    public const double GrowthMax = 3.25;
    public const double InterestMin = 3.50;
    public const double FlatInterestSpread = 1.0;
    public const double LeftMax = 2.33;
    public const double RightMin = 3.67;

    /// <summary>A trait counts as high or low from half a point off the middle.</summary>
    public const double TraitHighMin = 3.50;
    public const double TraitLowMax = 2.50;

    public static PupilG78V4Selection From(PupilG78V4Profile profile)
    {
        var strengths = SelectStrengths(profile);
        var (interests, shape) = SelectInterests(profile);
        return new PupilG78V4Selection(strengths, SelectGrowth(profile, strengths), interests, shape);
    }

    /// <summary>Means are compared at two decimals, so 7/3 is 2.33 (left) and 11/3 is 3.67 (right).</summary>
    public static PupilG78V4Band Band(double mean) => Math.Round(mean, 2) switch
    {
        <= LeftMax => PupilG78V4Band.Left,
        >= RightMin => PupilG78V4Band.Right,
        _ => PupilG78V4Band.Mix,
    };

    /// <summary>How often the pupil says to do this: right is often, the middle sometimes, left now and then.</summary>
    public static PupilG78V4Band SkillBand(double mean) => Math.Round(mean, 2) switch
    {
        >= 3.50 => PupilG78V4Band.Right,
        >= 2.50 => PupilG78V4Band.Mix,
        _ => PupilG78V4Band.Left,
    };

    /// <summary>How much fun the pupil finds this kind of work: right is fun, left is not so much.</summary>
    public static PupilG78V4Band InterestBand(double mean) => Math.Round(mean, 2) switch
    {
        >= InterestMin => PupilG78V4Band.Right,
        <= TraitLowMax => PupilG78V4Band.Left,
        _ => PupilG78V4Band.Mix,
    };

    private static List<PupilG78V4Strength> SelectStrengths(PupilG78V4Profile profile)
    {
        var ranked = Ranked(profile, PupilG78V4Dimensions.Competencies);
        var clear = ranked.Count(c => c.Mean >= StrengthMin);
        return ranked
            .Take(Math.Clamp(clear, 2, 3))
            .Select(c => new PupilG78V4Strength(c.Code, c.Mean >= StrengthMin))
            .ToList();
    }

    private static List<PupilG78V4Growth> SelectGrowth(PupilG78V4Profile profile, IReadOnlyList<PupilG78V4Strength> strengths)
    {
        var strong = strengths.Select(s => s.Code).ToHashSet(StringComparer.Ordinal);
        var candidates = Ranked(profile, PupilG78V4Dimensions.Competencies)
            .Where(c => !strong.Contains(c.Code))
            .OrderBy(c => c.Mean)
            .ToList();
        var low = candidates.Where(c => c.Mean <= GrowthMax).Take(2).ToList();
        if (low.Count > 0)
        {
            return low.Select(c => new PupilG78V4Growth(c.Code, IsStretch: false)).ToList();
        }

        return candidates
            .Where(c => c.Mean <= candidates[0].Mean)
            .Take(2)
            .Select(c => new PupilG78V4Growth(c.Code, IsStretch: true))
            .ToList();
    }

    private static (List<PupilG78V4Interest> Interests, PupilG78V4InterestShape Shape) SelectInterests(PupilG78V4Profile profile)
    {
        var ranked = Ranked(profile, PupilG78V4Dimensions.Interests);
        if (ranked.Count == 0)
        {
            return ([], PupilG78V4InterestShape.Cautious);
        }

        var spread = ranked[0].Mean - ranked[^1].Mean;
        var clear = ranked.Count(c => c.Mean >= InterestMin);
        var flat = spread < FlatInterestSpread && (clear == 0 || clear == ranked.Count);
        var shape = flat
            ? PupilG78V4InterestShape.Flat
            : clear > 0 ? PupilG78V4InterestShape.Clear : PupilG78V4InterestShape.Cautious;
        var take = shape == PupilG78V4InterestShape.Clear ? Math.Clamp(clear, 2, 3) : 2;
        return (
            ranked
                .Take(take)
                .Select(c => new PupilG78V4Interest(c.Code, shape == PupilG78V4InterestShape.Clear && c.Mean >= InterestMin))
                .ToList(),
            shape);
    }

    private static List<(string Code, double Mean)> Ranked(PupilG78V4Profile profile, IReadOnlyList<string> dimensions)
        => dimensions
            .Where(d => profile.Mean(d) is not null)
            .Select(d => (Code: d, Mean: profile.Mean(d)!.Value))
            .OrderByDescending(d => d.Mean)
            .ToList();
}
