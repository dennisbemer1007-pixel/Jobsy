namespace Jobsy.Core.Scholen;

/// <summary>Writes the g78-4 "Dit ben jij" text and tiles from facts. Every line names the answers behind it.</summary>
internal static class PupilG78V4StoryBuilder
{
    public const int ParagraphCount = 4;

    private const int WhoYouAre = 1;
    private const int WhatMakesYouHappy = 2;
    private const int WhatYouAreGoodAt = 3;
    private const int WhereYouFeelAtHome = 4;
    private const int TileParagraph = 0;

    private const string HomeQuestion = "En waar voel jij je thuis?";

    private static readonly string[] Workplace =
    [
        PupilG78V4Dimensions.EnvSamenVsAlleen,
        PupilG78V4Dimensions.EnvStructuurVsVrijheid,
        PupilG78V4Dimensions.EnvRustVsDynamiek,
    ];

    private sealed record Claim(string Clause, IReadOnlyList<int> Evidence);

    private sealed record Preference(string Dimension, Claim Claim);

    public static IReadOnlyList<PupilG78V4Line> Story(PupilG78V4Profile profile, PupilG78V4Selection selection)
        =>
        [
            .. WhoYouAreLines(profile, selection),
            .. WhatMakesYouHappyLines(profile, selection),
            .. WhatYouAreGoodAtLines(profile, selection),
            .. WhereYouFeelAtHomeLines(profile, selection),
        ];

    public static IReadOnlyList<PupilG78V4Tile> Tiles(
        PupilG78V4Profile profile,
        PupilG78V4Selection selection,
        IReadOnlyList<PupilG78V4Line> story)
    {
        var used = story.SelectMany(l => l.EvidenceItemIds).ToHashSet();
        return new[]
            {
                new PupilG78V4Tile("competence", PersonalityTile(profile, selection, used, story)),
                new PupilG78V4Tile("riasec", InterestTile(profile, selection)),
                new PupilG78V4Tile("values",
                [
                    .. EnvironmentLine(profile, PupilG78V4Dimensions.EnvBetekenisVsResultaat),
                    .. EnvironmentLine(profile, PupilG78V4Dimensions.EnvStructuurVsVrijheid),
                ]),
                new PupilG78V4Tile("culture",
                [
                    .. EnvironmentLine(profile, PupilG78V4Dimensions.EnvSamenVsAlleen),
                    .. EnvironmentLine(profile, PupilG78V4Dimensions.EnvRustVsDynamiek),
                ]),
            }
            .Where(t => t.Lines.Count > 0)
            .ToList();
    }

    public static string InterestLabel(string interest) => PupilG78V4Dimensions.LetterOf(interest) switch
    {
        'R' => "doen en maken",
        'I' => "onderzoeken en uitpluizen",
        'A' => "bedenken en ontwerpen",
        'S' => "helpen en begeleiden",
        'E' => "regelen en ondernemen",
        _ => "ordenen en precies werken",
    };

    private static List<PupilG78V4Line> WhoYouAreLines(PupilG78V4Profile profile, PupilG78V4Selection selection)
    {
        if (profile.Personality.Count == 0)
        {
            return [];
        }

        var claims = PronouncedTraits(profile, selection).Take(3).Select(t => TraitClaim(profile, t)).ToList();
        var lines = new List<PupilG78V4Line>
        {
            claims.Count > 0
                ? Sentence(WhoYouAre, claims[0])
                : new PupilG78V4Line(
                    WhoYouAre,
                    "Je herkent jezelf in verschillende kanten. De ene keer ben je zo, de andere keer net anders.",
                    Answered(profile, profile.Personality.Keys)),
        };
        if (claims.Count > 1)
        {
            lines.Add(Joined(WhoYouAre, "Ook dit past bij jou:", claims.Skip(1)));
        }
        else if (TraitsInTheMiddle(profile).FirstOrDefault() is { } middle)
        {
            lines.Add(new PupilG78V4Line(WhoYouAre, TraitDescription(profile, middle), Answered(profile, [middle])));
        }

        return lines;
    }

    private static List<PupilG78V4Line> WhatMakesYouHappyLines(PupilG78V4Profile profile, PupilG78V4Selection selection)
    {
        if (selection.Interests.Count == 0)
        {
            return [];
        }

        var lines = new List<PupilG78V4Line>();
        switch (selection.InterestShape)
        {
            case PupilG78V4InterestShape.Flat:
                lines.Add(new PupilG78V4Line(
                    WhatMakesYouHappy,
                    PupilG78V4Report.FlatInterests + ".",
                    Answered(profile, profile.Interests.Keys)));
                break;
            case PupilG78V4InterestShape.Cautious:
                lines.Add(new PupilG78V4Line(
                    WhatMakesYouHappy,
                    $"Er springt nog niet één soort werk uit. Van alles vond je {InterestLabel(selection.Interests[0].Code)} het leukst.",
                    Answered(profile, profile.Interests.Keys)));
                break;
            default:
                var clear = selection.Interests.Where(i => i.IsClear).Select(i => i.Code).ToList();
                lines.Add(new PupilG78V4Line(
                    WhatMakesYouHappy,
                    $"Je krijgt energie van {InterestLabel(clear[0])}.",
                    Answered(profile, [clear[0]])));
                if (clear.Count > 1)
                {
                    var third = clear.Count > 2 ? $", net als {InterestLabel(clear[2])}" : "";
                    lines.Add(new PupilG78V4Line(
                        WhatMakesYouHappy,
                        $"Ook {InterestLabel(clear[1])} vind je leuk{third}.",
                        Answered(profile, clear.Skip(1))));
                }

                break;
        }

        // Only activities from the interests named above, so the examples really show those.
        var named = selection.InterestShape switch
        {
            PupilG78V4InterestShape.Flat => selection.Interests,
            PupilG78V4InterestShape.Cautious => selection.Interests.Take(1),
            _ => selection.Interests.Where(i => i.IsClear),
        };
        var perInterest = named.Take(2).Select(i => PupilG78V4Evidence.FactsFor(profile, i.Code)).ToList();
        var liked = perInterest.Count == 1
            ? perInterest[0].Take(2).ToList()
            : perInterest.SelectMany(f => f.Take(1)).ToList();
        if (liked.Count > 0)
        {
            lines.Add(LikedActivitiesLine(profile, liked));
        }

        return lines;
    }

    private static PupilG78V4Line LikedActivitiesLine(PupilG78V4Profile profile, IReadOnlyList<PupilG78V4Fact> liked)
    {
        var text = $"Dat zie je terug in je antwoorden: {liked[0].Clause}";
        if (liked.Count > 1)
        {
            var second = PupilG78V4Evidence.Activity(liked[1].ItemId);
            text += profile.Raw(liked[0].ItemId) == profile.Raw(liked[1].ItemId)
                ? $", en {second} ook"
                : $", en {second} {PupilG78V4Evidence.LikingWord(profile.Raw(liked[1].ItemId)!.Value)}";
        }

        return new PupilG78V4Line(WhatMakesYouHappy, text + ".", liked.Select(f => f.ItemId).ToList());
    }

    private static List<PupilG78V4Line> WhatYouAreGoodAtLines(PupilG78V4Profile profile, PupilG78V4Selection selection)
    {
        var lines = new List<PupilG78V4Line>();
        if (selection.Strengths.Count > 0)
        {
            lines.Add(StrengthLine(profile, selection.Strengths));
            var examples = selection.Strengths
                .SelectMany(s => PupilG78V4Evidence.FactsFor(profile, s.Code).Where(IsExampleOfTheSkill).Take(1))
                .Take(2)
                .Select(ToClaim)
                .ToList();
            if (examples.Count > 0)
            {
                lines.Add(Joined(WhatYouAreGoodAt, "Dat merk je bijvoorbeeld zo:", examples));
            }
        }

        if (PupilG78V4Coherence.IsQuietTeamPlayer(profile, selection))
        {
            lines.Add(new PupilG78V4Line(
                WhatYouAreGoodAt,
                PupilG78V4Report.QuietTeamPlayer,
                Answered(profile, [PupilG78V4Dimensions.Extraversie, PupilG78V4Dimensions.Samenwerken])));
        }

        if (selection.Growth.Count > 0)
        {
            var growth = selection.Growth[0];
            var title = PupilG78V4CompetencyTexts.For(growth.Code).Title.ToLowerInvariant();
            lines.Add(new PupilG78V4Line(
                WhatYouAreGoodAt,
                growth.IsStretch
                    ? $"En ook in {title} kun je nóg sterker worden, stap voor stap."
                    : $"In {title} kun je nog groeien. Met kleine stapjes kom je al een heel eind.",
                Answered(profile, [growth.Code])));
        }

        return lines;
    }

    /// <summary>Reverse items describe the opposite ("je doet het liefst je eigen stuk alleen"), so they never illustrate a strength.</summary>
    private static bool IsExampleOfTheSkill(PupilG78V4Fact fact) => !PupilG78V4Profile.Question(fact.ItemId).Reverse;

    private static List<PupilG78V4Line> WhereYouFeelAtHomeLines(PupilG78V4Profile profile, PupilG78V4Selection selection)
    {
        var preferences = Preferences(profile);
        var told = preferences.Select(p => p.Dimension).ToHashSet(StringComparer.Ordinal);
        var lines = new List<PupilG78V4Line>();
        if (preferences.Count == 0 && profile.Mean(PupilG78V4Dimensions.EnvSamenVsAlleen) is not null)
        {
            told.Add(PupilG78V4Dimensions.EnvSamenVsAlleen);
            lines.AddRange(EnvironmentLine(profile, PupilG78V4Dimensions.EnvSamenVsAlleen, WhereYouFeelAtHome)
                .Select(l => l with { Text = $"{HomeQuestion} {l.Text}" }));
        }
        else if (preferences.Count > 0 && WorksAloneButCollaboratesWell(profile, selection, preferences[0]))
        {
            var first = preferences[0].Claim;
            lines.Add(new PupilG78V4Line(
                WhereYouFeelAtHome,
                $"{HomeQuestion} Je kunt met anderen samenwerken, en toch: {first.Clause}.",
                [.. first.Evidence, .. Answered(profile, [PupilG78V4Dimensions.Samenwerken])]));
            lines.AddRange(preferences.Skip(1).Select(p => Sentence(WhereYouFeelAtHome, p.Claim)));
        }
        else if (preferences.Count > 0)
        {
            var home = Joined(WhereYouFeelAtHome, "", preferences.Select(p => p.Claim));
            lines.Add(home with { Text = $"{HomeQuestion} {Capitalize(home.Text)}" });
        }

        lines.AddRange(TakeAlongLine(profile, told));
        return lines;
    }

    private static bool WorksAloneButCollaboratesWell(PupilG78V4Profile profile, PupilG78V4Selection selection, Preference first)
        => first.Dimension == PupilG78V4Dimensions.EnvSamenVsAlleen
           && !PupilG78V4Coherence.IsQuietTeamPlayer(profile, selection)
           && PupilG78V4Coherence.IsStrong(selection, PupilG78V4Dimensions.Samenwerken)
           && PupilG78V4Coherence.HasBand(profile, PupilG78V4Dimensions.EnvSamenVsAlleen, PupilG78V4Band.Right);

    /// <summary>The closing sentence tells the preferences that are not in the text yet, so nothing is said twice.</summary>
    private static IEnumerable<PupilG78V4Line> TakeAlongLine(PupilG78V4Profile profile, IReadOnlySet<string> told)
    {
        var dimensions = Workplace
            .Where(d => !told.Contains(d) && profile.Mean(d) is not null)
            .Take(1)
            .ToList();
        if (profile.Mean(PupilG78V4Dimensions.EnvBetekenisVsResultaat) is not null)
        {
            dimensions.Add(PupilG78V4Dimensions.EnvBetekenisVsResultaat);
        }

        if (dimensions.Count > 0)
        {
            yield return new PupilG78V4Line(
                WhereYouFeelAtHome,
                $"Neem dit mee: op een plek {string.Join(", en ", dimensions.Select(d => PlaceClause(profile, d)))}, kun jij lekker bezig zijn.",
                Answered(profile, dimensions));
        }
    }

    private static string PlaceClause(PupilG78V4Profile profile, string dimension)
        => (dimension, PupilG78V4Selection.Band(profile.Mean(dimension)!.Value)) switch
        {
            (PupilG78V4Dimensions.EnvSamenVsAlleen, PupilG78V4Band.Left) => "waar je samen met anderen werkt",
            (PupilG78V4Dimensions.EnvSamenVsAlleen, PupilG78V4Band.Mix) => "waar je soms samen en soms zelfstandig werkt",
            (PupilG78V4Dimensions.EnvSamenVsAlleen, _) => "waar je zelfstandig aan de slag mag",
            (PupilG78V4Dimensions.EnvStructuurVsVrijheid, PupilG78V4Band.Left) => "waar duidelijk is wat de bedoeling is",
            (PupilG78V4Dimensions.EnvStructuurVsVrijheid, PupilG78V4Band.Mix) => "waar de regels duidelijk zijn en je ook zelf mag kiezen",
            (PupilG78V4Dimensions.EnvStructuurVsVrijheid, _) => "waar je zelf mag kiezen hoe je iets doet",
            (PupilG78V4Dimensions.EnvRustVsDynamiek, PupilG78V4Band.Left) => "waar het lekker rustig is",
            (PupilG78V4Dimensions.EnvRustVsDynamiek, PupilG78V4Band.Mix) => "waar het soms rustig is en soms druk",
            (PupilG78V4Dimensions.EnvRustVsDynamiek, _) => "waar veel gebeurt",
            (_, PupilG78V4Band.Left) => "waar je iets goeds doet voor een ander",
            (_, PupilG78V4Band.Mix) => "waar iets doen voor een ander en een mooi resultaat allebei meetellen",
            _ => "waar je ziet dat je werk iets moois oplevert",
        };

    /// <summary>At most two clear work-environment preferences, the strongest first.</summary>
    private static List<Preference> Preferences(PupilG78V4Profile profile)
    {
        var preferences = new List<Preference>();
        // "rustig" next to "een levendige plek" would contradict; then the pupil's own answers tell it.
        var quiet = PupilG78V4Coherence.IsQuietAndIndependent(profile)
                    && !PupilG78V4Coherence.HasBand(profile, PupilG78V4Dimensions.EnvRustVsDynamiek, PupilG78V4Band.Right);
        if (quiet)
        {
            preferences.Add(new Preference(PupilG78V4Dimensions.EnvSamenVsAlleen, new Claim(
                "je kunt heel fijn rustig en zelfstandig werken",
                Answered(profile, [PupilG78V4Dimensions.Extraversie, PupilG78V4Dimensions.EnvSamenVsAlleen]))));
        }

        var clear = Workplace
            .Where(d => profile.Mean(d) is not null && !PupilG78V4Coherence.HasBand(profile, d, PupilG78V4Band.Mix))
            .Where(d => !quiet || d != PupilG78V4Dimensions.EnvSamenVsAlleen)
            .OrderByDescending(d => Math.Abs(profile.Mean(d)!.Value - 3));
        foreach (var dimension in clear)
        {
            var fact = PupilG78V4Evidence.FactsFor(profile, dimension)
                .FirstOrDefault(f => PupilG78V4Coherence.MayMentionSide(profile, f));
            preferences.Add(new Preference(dimension, fact is not null
                ? ToClaim(fact)
                : new Claim(EnvironmentClause(profile, dimension), Answered(profile, [dimension]))));
        }

        // Working together or alone is the one that has to match the strengths above it, so it comes first.
        return preferences
            .Take(2)
            .OrderByDescending(p => p.Dimension == PupilG78V4Dimensions.EnvSamenVsAlleen)
            .ToList();
    }

    private static PupilG78V4Line StrengthLine(PupilG78V4Profile profile, IReadOnlyList<PupilG78V4Strength> strengths)
    {
        var clear = strengths.Where(s => s.IsClear).Select(Title).ToList();
        var other = strengths.Where(s => !s.IsClear).Select(Title).ToList();
        var text = (clear.Count, other.Count) switch
        {
            (0, _) => $"{PupilG78V4Report.StrengthNuance}: {string.Join(", en ook ", other)}.",
            (1, > 0) => $"Je sterkste kant is {clear[0]}. Daarna laat je {other[0]} het vaakst zien.",
            (1, _) => $"Je sterkste kant is {clear[0]}.",
            (2, _) => $"Je sterkste kanten zijn {clear[0]}, en ook {clear[1]}.",
            _ => $"Je sterkste kanten zijn {clear[0]}, {clear[1]}, en ook {clear[2]}.",
        };
        return new PupilG78V4Line(WhatYouAreGoodAt, text, Answered(profile, strengths.Select(s => s.Code)));

        static string Title(PupilG78V4Strength s) => PupilG78V4CompetencyTexts.For(s.Code).Title.ToLowerInvariant();
    }

    private static List<PupilG78V4Line> PersonalityTile(
        PupilG78V4Profile profile,
        PupilG78V4Selection selection,
        IReadOnlySet<int> used,
        IReadOnlyList<PupilG78V4Line> story)
    {
        var told = story.Select(l => l.Text).ToHashSet(StringComparer.Ordinal);
        var pronounced = PronouncedTraits(profile, selection);
        var fresh = pronounced.Where(t => !PupilG78V4Profile.ItemIds(t).Any(used.Contains));
        var lines = fresh
            .Concat(TraitsInTheMiddle(profile))
            .Concat(pronounced)
            .Distinct()
            .OrderBy(t => told.Contains(TraitDescription(profile, t)))
            .Take(2)
            .Select(t => new PupilG78V4Line(TileParagraph, TraitDescription(profile, t), Answered(profile, [t])))
            .ToList();
        return lines.Count > 0 || profile.Personality.Count == 0
            ? lines
            : [new PupilG78V4Line(TileParagraph, "Je laat steeds een andere kant van jezelf zien. Dat hoort ook bij jou.", Answered(profile, profile.Personality.Keys))];
    }

    private static List<PupilG78V4Line> InterestTile(PupilG78V4Profile profile, PupilG78V4Selection selection)
    {
        if (selection.Interests.Count == 0)
        {
            return [];
        }

        var storyFacts = selection.Interests
            .Take(2)
            .Select(i => PupilG78V4Evidence.StrongestFor(profile, i.Code)?.ItemId)
            .ToHashSet();
        var order = selection.Interests.Select(i => i.Code).Concat(PupilG78V4Dimensions.Interests).Distinct();
        var facts = order
            .SelectMany(code => PupilG78V4Evidence.FactsFor(profile, code))
            .Where(f => !storyFacts.Contains(f.ItemId))
            .Take(2)
            .Select(f => Sentence(TileParagraph, ToClaim(f)))
            .ToList();
        if (facts.Count > 0)
        {
            return facts;
        }

        var text = selection.InterestShape == PupilG78V4InterestShape.Flat
            ? "Je bent nog breed aan het ontdekken wat je leuk vindt."
            : $"Van alles vind je {InterestLabel(selection.Interests[0].Code)} het leukst.";
        return [new PupilG78V4Line(TileParagraph, text, Answered(profile, profile.Interests.Keys))];
    }

    private static List<string> PronouncedTraits(PupilG78V4Profile profile, PupilG78V4Selection selection)
        => profile.Personality
            .Where(t => PupilG78V4Coherence.TraitIsHigh(profile, t.Key) is not null)
            .Where(t => PupilG78V4Coherence.MayMentionTrait(profile, selection, t.Key))
            .OrderByDescending(t => Math.Abs(t.Value - 3))
            .Select(t => t.Key)
            .ToList();

    private static IEnumerable<string> TraitsInTheMiddle(PupilG78V4Profile profile)
        => profile.Personality.Keys.Where(t => PupilG78V4Coherence.TraitIsHigh(profile, t) is null);

    private static Claim TraitClaim(PupilG78V4Profile profile, string trait)
    {
        var fact = PupilG78V4Evidence.StrongestFor(profile, trait);
        return fact is not null
            ? ToClaim(fact)
            : new Claim(Decapitalize(TraitDescription(profile, trait).TrimEnd('.')), Answered(profile, [trait]));
    }

    private static string TraitDescription(PupilG78V4Profile profile, string trait)
        => (trait, PupilG78V4Coherence.TraitIsHigh(profile, trait)) switch
        {
            (PupilG78V4Dimensions.Openheid, true) => "Je bent nieuwsgierig en probeert graag iets nieuws.",
            (PupilG78V4Dimensions.Openheid, false) => "Je kiest graag voor iets wat je al goed kent.",
            (PupilG78V4Dimensions.Openheid, null) => "Soms probeer je iets nieuws, soms kies je voor wat je al kent.",
            (PupilG78V4Dimensions.Zorgvuldigheid, true) => "Je werkt graag netjes en komt je afspraken na.",
            (PupilG78V4Dimensions.Zorgvuldigheid, false) => "Je gaat graag meteen aan de slag.",
            (PupilG78V4Dimensions.Zorgvuldigheid, null) => "Soms werk je heel netjes, soms begin je gewoon.",
            (PupilG78V4Dimensions.Extraversie, true) => "Je krijgt energie van andere kinderen en praat makkelijk mee.",
            (PupilG78V4Dimensions.Extraversie, false) => "Je bent graag rustig en luistert eerst.",
            (PupilG78V4Dimensions.Extraversie, null) => "Soms zoek je anderen op, soms ben je liever even alleen.",
            (PupilG78V4Dimensions.Vriendelijkheid, true) => "Je let goed op hoe anderen zich voelen.",
            (PupilG78V4Dimensions.Vriendelijkheid, false) => "Je bent vaak eerst met je eigen dingen bezig en denkt daarna aan een ander.",
            (PupilG78V4Dimensions.Vriendelijkheid, null) => "Vaak let je op anderen, en soms doe je eerst je eigen ding.",
            (PupilG78V4Dimensions.Stabiliteit, true) => "Je blijft meestal rustig, ook als iets tegenzit.",
            (PupilG78V4Dimensions.Stabiliteit, false) => "Je voelt spanning snel en denkt er soms nog even over na.",
            _ => "Soms blijf je rustig, soms voel je spanning.",
        };

    private static List<PupilG78V4Line> EnvironmentLine(
        PupilG78V4Profile profile,
        string dimension,
        int paragraph = TileParagraph)
        => profile.Mean(dimension) is null
            ? []
            : [new PupilG78V4Line(paragraph, Capitalize(EnvironmentClause(profile, dimension)) + ".", Answered(profile, [dimension]))];

    private static string EnvironmentClause(PupilG78V4Profile profile, string dimension)
        => (dimension, PupilG78V4Selection.Band(profile.Mean(dimension)!.Value)) switch
        {
            (PupilG78V4Dimensions.EnvSamenVsAlleen, PupilG78V4Band.Left) => "je werkt graag samen in een team",
            (PupilG78V4Dimensions.EnvSamenVsAlleen, PupilG78V4Band.Mix) => "je vindt samen werken fijn, en zelfstandig werken ook",
            (PupilG78V4Dimensions.EnvSamenVsAlleen, _) => PupilG78V4Coherence.HasBand(
                profile, PupilG78V4Dimensions.EnvRustVsDynamiek, PupilG78V4Band.Right)
                ? "je werkt graag zelfstandig"
                : "je werkt graag rustig zelfstandig",
            (PupilG78V4Dimensions.EnvStructuurVsVrijheid, PupilG78V4Band.Left) => "je houdt van een duidelijk plan en heldere regels",
            (PupilG78V4Dimensions.EnvStructuurVsVrijheid, PupilG78V4Band.Mix) => "je vindt duidelijke regels fijn, en zelf kiezen ook",
            (PupilG78V4Dimensions.EnvStructuurVsVrijheid, _) => "je kiest graag je eigen aanpak",
            (PupilG78V4Dimensions.EnvRustVsDynamiek, PupilG78V4Band.Left) => "je houdt van rust en overzicht om je heen",
            (PupilG78V4Dimensions.EnvRustVsDynamiek, PupilG78V4Band.Mix) => "je vindt rust fijn, en afwisseling ook",
            (PupilG78V4Dimensions.EnvRustVsDynamiek, _) => "je houdt van afwisseling en veel om je heen",
            (_, PupilG78V4Band.Left) => "je vindt het belangrijk om iets goeds te doen voor anderen",
            (_, PupilG78V4Band.Mix) => "je vindt iets doen voor een ander fijn, en een mooi resultaat ook",
            _ => "je vindt het belangrijk om goed te worden in wat je doet",
        };

    private static PupilG78V4Line Sentence(int paragraph, Claim claim)
        => new(paragraph, Capitalize(claim.Clause) + ".", claim.Evidence);

    private static PupilG78V4Line Joined(int paragraph, string lead, IEnumerable<Claim> claims)
    {
        var list = claims.ToList();
        return new PupilG78V4Line(
            paragraph,
            $"{lead} {string.Join(", en ", list.Select(c => c.Clause))}.".TrimStart(),
            list.SelectMany(c => c.Evidence).ToList());
    }

    private static Claim ToClaim(PupilG78V4Fact fact) => new(fact.Clause, [fact.ItemId]);

    /// <summary>All items of the dimensions; with stored scores only (no answers) that is still the item set they came from.</summary>
    private static List<int> Answered(PupilG78V4Profile profile, IEnumerable<string> dimensions)
        => dimensions
            .SelectMany(PupilG78V4Profile.ItemIds)
            .Where(id => profile.Answers.Count == 0 || profile.Raw(id) is not null)
            .ToList();

    private static string Capitalize(string text) => char.ToUpperInvariant(text[0]) + text[1..];

    private static string Decapitalize(string text) => char.ToLowerInvariant(text[0]) + text[1..];
}
