using System.Text;
using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen.PupilPassport;

namespace Jobsy.Core.Scholen;

/// <summary>
/// Builds the one groep 7/8 profile behind "Dit ben jij" and the passport. Deterministic: fixed B1 phrases plus
/// the pupil's own answers, never generated text and never a score or percentage.
/// </summary>
public static partial class PupilG78Portrait
{
    public const double StrengthMin = 3.75;
    public const double GrowthMax = 3.25;
    public const double InterestMin = 3.5;
    public const double LeftMax = 2.33;
    public const double RightMin = 3.67;

    /// <summary>Shown when no answer explains the job: honest, and never "past bij jou".</summary>
    public const string OpenJobReason =
        "Misschien verrast dit beroep je. Kijk eens wat iemand op een werkdag doet: lijkt dat je leuk?";

    /// <summary>Shown when no answer explains the kind of work.</summary>
    public const string OpenSectorReason =
        "Hier weet je misschien nog weinig van. Kijk eens rond of het iets voor jou is.";

    /// <summary>The same first four on "Dit ben jij", in the PDF and on the page for home, so child and parent talk about the same jobs.</summary>
    public const int ShownJobCount = 4;

    private const int MaxJobReasonWords = 26;

    public static PupilG78PortraitDto Build(PupilResult result, PupilProgress? progress)
    {
        ArgumentNullException.ThrowIfNull(result);
        return new Composer(result, progress).Compose();
    }

    public static string WithoutEmphasis(string text) => text.Replace("**", "", StringComparison.Ordinal);

    private sealed partial class Composer
    {
        private readonly PupilResult _result;
        private readonly PupilProgress? _progress;
        private readonly bool _isV3;
        private readonly IReadOnlyDictionary<int, int> _answers;
        private readonly IReadOnlyList<PupilG78Evidence> _evidence;
        private readonly IReadOnlyDictionary<string, double> _competencyAverages;
        private readonly IReadOnlyDictionary<string, double> _careerAverages;
        private readonly IReadOnlyDictionary<string, double> _valueAverages;
        private readonly IReadOnlyList<PupilVakScoreEntry> _subjects;
        private readonly IReadOnlyList<string> _likes;
        private readonly HashSet<int> _quoted = [];

        public Composer(PupilResult result, PupilProgress? progress)
        {
            _result = result;
            _progress = progress;
            _isV3 = string.Equals(result.ScoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal);
            _answers = PupilG78EvidenceReader.Answers(progress);
            _evidence = PupilG78EvidenceReader.Read(result.ScoringVersion, _answers);
            _competencyAverages = PupilG78EvidenceReader.CompetencyAverages(result, _answers);
            _careerAverages = PupilG78EvidenceReader.CareerAverages(result);
            _valueAverages = PupilG78EvidenceReader.ValueAverages(result);
            _subjects = PupilVakScores.Parse(progress?.VakScoresJson);
            _likes = ParseLikes(progress?.LikesJson);
        }

        public PupilG78PortraitDto Compose()
        {
            if (PupilG78V4Profile.IsV4(_result))
            {
                return ComposeG78V4();
            }

            // The legacy banks keep the story teachers and parents already know; only g78-3 gets the new one.
            var legacy = _isV3 ? null : PupilG78FactStory.Build(_result, _progress);
            var (strengthPicks, growthPicks) = legacy is null ? PickCompetencies() : LegacyCompetencies(legacy);
            var (interests, interestsAreFlat) = PickInterests();
            var values = PickValues();
            var places = _isV3 ? PlaceDimensions(strengthPicks, values) : [];

            var story = legacy is null
                ? Story(strengthPicks, interests, interestsAreFlat, values)
                : PupilG78FactStory.SplitParagraphs(legacy.Body);
            var themes = legacy is null
                ? Themes(strengthPicks, interests, interestsAreFlat, values, places)
                : LegacyThemes(legacy, strengthPicks, interests, values);

            var strengths = strengthPicks.Select(StrengthCard).ToList();
            var growth = growthPicks.Select(GrowthCard).ToList();
            var hobbies = Hobbies();
            var subjects = FavoriteSubjects();
            var jobs = Jobs(strengthPicks);

            return new PupilG78PortraitDto(
                HeroLead(strengthPicks, interests, interestsAreFlat),
                story,
                CoachLine(strengthPicks, interests),
                themes,
                strengths,
                growth,
                subjects,
                hobbies,
                interests.Select(InterestCard).ToList(),
                interestsAreFlat,
                Sectors(),
                jobs,
                places.Select(p => new PupilG78PlaceDto(p.Title, p.Text, Ids(p.Evidence))).ToList(),
                values.Select(ValueCard).ToList(),
                SchoolTips(strengths, growth, jobs),
                HomeTips(strengths, growth, jobs));
        }

        private sealed record Pick(string Category, double Average, bool IsRelative);

        private sealed record Place(string Key, string Title, string Text, string? Tag, IReadOnlyList<PupilG78Evidence> Evidence)
        {
            public bool IsClear => Tag is not null;
        }

        // ---- choosing ------------------------------------------------------------------------------------------

        private (IReadOnlyList<Pick> Strengths, IReadOnlyList<Pick> Growth) PickCompetencies()
        {
            var ranked = _competencyAverages
                .Select(kv => (Category: kv.Key, Average: kv.Value, Shown: Supporting(AssessmentKind.Competence, kv.Key).Count))
                .OrderByDescending(x => x.Average)
                .ThenByDescending(x => x.Shown)
                .ThenBy(x => Array.IndexOf(CompetencyTestCatalog.QuickScanCategories, x.Category))
                .ToList();

            var strengths = ranked
                .Where(x => x.Average >= StrengthMin && x.Shown > 0)
                .Take(3)
                .Select(x => new Pick(x.Category, x.Average, IsRelative: false))
                .ToList();
            foreach (var next in ranked)
            {
                if (strengths.Count >= 2)
                {
                    break;
                }

                // Without an answer that shows it, "je laat het vaak zien" would be made up.
                if (next.Shown > 0
                    && next.Average >= 3.0
                    && strengths.All(s => s.Category != next.Category))
                {
                    strengths.Add(new Pick(next.Category, next.Average, IsRelative: true));
                }
            }

            var others = ranked.Where(x => strengths.All(s => s.Category != x.Category)).Reverse().ToList();
            var growth = others
                .Where(x => x.Average <= GrowthMax && Opposing(x.Category).Count > 0)
                .Take(2)
                .Select(x => new Pick(x.Category, x.Average, IsRelative: false))
                .ToList();
            if (growth.Count == 0 && strengths.Count > 0 && others.Count > 0)
            {
                growth.Add(new Pick(others[0].Category, others[0].Average, IsRelative: true));
            }

            return (strengths, growth);
        }

        private (IReadOnlyList<Pick> Strengths, IReadOnlyList<Pick> Growth) LegacyCompetencies(PupilG78StoryPackage package)
        {
            var strong = PupilG78PassportCompetencySections.StrengthCategories(package, _result, _progress);
            var growth = package.GrowthCompetencies
                .Select(g => g.Category)
                .Where(c => PupilG78CompetencyCopyCatalog.ForCategory(c) is not null && !strong.Contains(c, StringComparer.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => _competencyAverages.GetValueOrDefault(c, 3))
                .Take(2);
            return (
                strong.Select(c => ToPick(c, avg => avg < StrengthMin)).ToList(),
                growth.Select(c => ToPick(c, avg => avg > GrowthMax)).ToList());

            Pick ToPick(string category, Func<double, bool> isRelative)
            {
                var average = _competencyAverages.GetValueOrDefault(category, 3);
                return new Pick(category, average, isRelative(average));
            }
        }

        private (IReadOnlyList<Pick> Interests, bool AreFlat) PickInterests()
        {
            var ranked = Ranked(_careerAverages, AssessmentKind.Career);
            var clear = ranked.Where(p => p.Average >= InterestMin).Take(3).ToList();
            return clear.Count > 0 ? (clear, false) : (ranked.Take(2).ToList(), _careerAverages.Count > 0);
        }

        private IReadOnlyList<Pick> PickValues()
        {
            var ranked = Ranked(_valueAverages, AssessmentKind.Values).Where(p => p.Average >= 3.0).ToList();
            if (ranked.Count == 0)
            {
                return [];
            }

            var picks = new List<Pick> { ranked[0] };
            var second = ranked.Skip(1).FirstOrDefault(p => !AreOpposites(p.Category, ranked[0].Category));
            if (second is not null)
            {
                picks.Add(second);
            }

            return picks;
        }

        private List<Pick> Ranked(IReadOnlyDictionary<string, double> averages, AssessmentKind model)
            => averages
                .Select(kv => (Pick: new Pick(kv.Key, kv.Value, false), Count: Supporting(model, kv.Key).Count))
                .Where(x => x.Count > 0)
                .OrderByDescending(x => x.Pick.Average)
                .ThenByDescending(x => x.Count)
                .ThenBy(x => x.Pick.Category, StringComparer.Ordinal)
                .Select(x => x.Pick)
                .ToList();

        /// <summary>"Zelf kiezen" next to "precies weten wat er gebeurt" reads as a contradiction, even when both score well.</summary>
        private static bool AreOpposites(string a, string b)
            => (a, b) is (SchwartzValuesCatalog.Autonomy, SchwartzValuesCatalog.Stability)
                or (SchwartzValuesCatalog.Stability, SchwartzValuesCatalog.Autonomy);

        private List<PupilG78Evidence> Supporting(AssessmentKind model, string category)
            => _evidence
                .Where(e => e.Model == model && e.IsHigh && string.Equals(e.Category, category, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(e => e.IsStrong)
                .ToList();

        private List<PupilG78Evidence> Opposing(string category)
            => _evidence
                .Where(e => e.Model == AssessmentKind.Competence
                            && !e.IsHigh
                            && string.Equals(e.Category, category, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(e => e.IsStrong)
                .ToList();

        /// <summary>Prefers answers the page has not quoted yet, so story and cards add something to each other.</summary>
        private List<PupilG78Evidence> Quote(IReadOnlyList<PupilG78Evidence> from, int count)
        {
            var picked = from
                .OrderBy(e => _quoted.Contains(e.ItemId))
                .ThenByDescending(e => e.IsStrong)
                .Take(count)
                .ToList();
            foreach (var e in picked)
            {
                _quoted.Add(e.ItemId);
            }

            return picked;
        }

        // ---- hero and story --------------------------------------------------------------------------------------

        private static string HeroLead(IReadOnlyList<Pick> strengths, IReadOnlyList<Pick> interests, bool flat)
        {
            var interest = interests.Count > 0 && !flat
                ? PupilG78PortraitPhrases.ForInterest(interests[0].Category).LeadPart
                : null;
            if (strengths.Count == 0)
            {
                return interest is null ? "Iemand die nog volop aan het ontdekken is" : $"Iemand {interest}";
            }

            var noun = PupilG78PortraitPhrases.ForCompetency(strengths[0].Category).LeadNoun;
            return $"{noun} {interest ?? "met een brede blik"}";
        }

        private static string CoachLine(IReadOnlyList<Pick> strengths, IReadOnlyList<Pick> interests)
        {
            var words = strengths.Take(1).Select(s => PupilG78PortraitPhrases.ForCompetency(s.Category).CoachWord)
                .Concat(interests.Take(1).Select(i => PupilG78PortraitPhrases.ForInterest(i.Category).CoachWord))
                .ToList();
            return words.Count switch
            {
                2 => $"Knap gedaan! Kijk eens wat er allemaal in jou zit — van {words[0]} tot {words[1]}.",
                1 => $"Knap gedaan! Kijk eens wat er allemaal in jou zit, zoals {words[0]}.",
                _ => "Knap gedaan! Je bent nog volop aan het ontdekken. Kijk maar eens rustig rond.",
            };
        }

        private IReadOnlyList<string> Story(
            IReadOnlyList<Pick> strengths,
            IReadOnlyList<Pick> interests,
            bool flat,
            IReadOnlyList<Pick> values)
        {
            var paragraphs = new List<string> { WhoYouAre(strengths) };
            var happy = WhatMakesYouHappy(interests, flat);
            if (happy.Length > 0)
            {
                paragraphs.Add(happy);
            }

            if (values.Count > 0)
            {
                var clauses = values.Select(v => PupilG78PortraitPhrases.ForValue(v.Category).Clause).ToList();
                var quotes = Quote(Supporting(AssessmentKind.Values, values[0].Category), 1);
                paragraphs.Add(Sentences(
                    $"Voor jou telt vooral {Join(clauses)}.",
                    FlowingQuotes(quotes)));
            }

            return paragraphs;
        }

        private string WhoYouAre(IReadOnlyList<Pick> strengths)
        {
            if (strengths.Count == 0)
            {
                return PupilG78PortraitPhrases.ManyStrengths;
            }

            var first = strengths[0];
            var phrase = PupilG78PortraitPhrases.ForCompetency(first.Category);
            var parts = new List<string>
            {
                first.IsRelative
                    ? $"Van alles wat je koos, laat je **{phrase.Lower}** het vaakst zien."
                    : phrase.Opening,
                FlowingQuotes(Quote(Supporting(AssessmentKind.Competence, first.Category), 2)),
            };

            if (IsQuietTeamPlayer(strengths))
            {
                parts.Add(PupilG78PortraitPhrases.QuietTeamPlayer);
            }

            if (strengths.Count > 1)
            {
                var second = strengths[1];
                var quote = Quote(Supporting(AssessmentKind.Competence, second.Category), 1);
                var lower = PupilG78PortraitPhrases.ForCompetency(second.Category).Lower;
                parts.Add(second.IsRelative
                    ? $"Ook **{lower}** zie je bij jou terug: {LowerFirst(quote[0].Je)}"
                    : $"Ook in **{lower}** ben je sterk: {LowerFirst(quote[0].Je)}");
            }

            return Sentences([.. parts]);
        }

        private bool IsQuietTeamPlayer(IReadOnlyList<Pick> strengths)
            => _competencyAverages.TryGetValue(CompetencyTestCatalog.Extraversie, out var talk)
               && talk <= 2.5
               && strengths.Any(s => s.Category == CompetencyTestCatalog.Samenwerken && !s.IsRelative);

        private string WhatMakesYouHappy(IReadOnlyList<Pick> interests, bool flat)
        {
            var parts = new List<string>();
            if (flat)
            {
                parts.Add(PupilG78PortraitPhrases.ManyInterests);
            }
            else if (interests.Count > 0)
            {
                var verbs = interests.Take(2).Select(i => "**" + PupilG78PortraitPhrases.ForInterest(i.Category).Verb + "**").ToList();
                parts.Add($"Jij wordt blij van {Join(verbs)}.");
            }

            var quotes = interests.Take(2).SelectMany(i => Quote(Supporting(AssessmentKind.Career, i.Category), 1)).ToList();
            parts.Add(FlowingQuotes(quotes));

            var subjects = FavoriteSubjectKeys().Take(2).Select(PupilVakSubjectLabels.NlStoryList).ToList();
            var hobbies = _likes.Where(k => PupilG78PortraitPhrases.HobbyClause.ContainsKey(k)).Take(3).Select(HobbyInSentence).ToList();
            parts.Add((subjects.Count, hobbies.Count) switch
            {
                ( > 0, > 0) => $"Op school vind je {Join(subjects)} leuk, en in je vrije tijd houd je van {Join(hobbies)}.",
                ( > 0, 0) => $"Op school vind je {Join(subjects)} leuk.",
                (0, > 0) => $"In je vrije tijd houd je van {Join(hobbies)}.",
                _ => "",
            });
            return Sentences([.. parts]);
        }

        // ---- theme cards -----------------------------------------------------------------------------------------

        private IReadOnlyList<PupilG78ThemeCardDto> Themes(
            IReadOnlyList<Pick> strengths,
            IReadOnlyList<Pick> interests,
            bool flat,
            IReadOnlyList<Pick> values,
            IReadOnlyList<Place> places)
        {
            var cards = new List<PupilG78ThemeCardDto>();
            if (_competencyAverages.Count > 0)
            {
                var names = strengths.Select(s => PupilG78PortraitPhrases.ForCompetency(s.Category).Lower).ToList();
                var quotes = strengths.SelectMany(s => Quote(Supporting(AssessmentKind.Competence, s.Category), strengths.Count > 2 ? 1 : 2)).Take(3).ToList();
                cards.Add(strengths.Count == 0
                    ? new("competence", PupilG78PortraitPhrases.ManyStrengths, PupilG78PortraitPhrases.TagsOpen, [])
                    : Card(
                        "competence",
                        strengths.Any(s => s.IsRelative)
                            ? $"Dit laat je het vaakst zien: {Join(names)}."
                            : $"{UpperFirst(Join(names))} {(names.Count == 1 ? "past" : "passen")} goed bij jou.",
                        quotes,
                        strengths.Select(s => PupilG78PortraitPhrases.ForCompetency(s.Category).Tag)));
            }

            if (_careerAverages.Count > 0)
            {
                var quotes = interests.SelectMany(i => Quote(Supporting(AssessmentKind.Career, i.Category), interests.Count > 2 ? 1 : 2)).Take(3).ToList();
                var verbs = interests.Take(2).Select(i => PupilG78PortraitPhrases.ForInterest(i.Category).Verb).ToList();
                cards.Add(quotes.Count == 0
                    ? new("riasec", PupilG78PortraitPhrases.ManyInterests, PupilG78PortraitPhrases.TagsOpen, [])
                    : Card(
                        "riasec",
                        flat ? PupilG78PortraitPhrases.ManyInterests : $"Jij houdt van {Join(verbs, "én")}!",
                        quotes,
                        interests.Select(i => PupilG78PortraitPhrases.ForInterest(i.Category).Tag)));
            }

            if (_valueAverages.Count > 0)
            {
                var quotes = values.SelectMany(v => Quote(Supporting(AssessmentKind.Values, v.Category), 2)).Take(3).ToList();
                cards.Add(quotes.Count == 0
                    ? new("values", PupilG78PortraitPhrases.ManyValues, PupilG78PortraitPhrases.TagsOpen, [])
                    : Card(
                        "values",
                        $"Jij vindt het belangrijk {Join(values.Select(v => PupilG78PortraitPhrases.ForValue(v.Category).Clause).ToList())}.",
                        quotes,
                        values.Select(v => PupilG78PortraitPhrases.ForValue(v.Category).Tag),
                        answerTags: false));
            }

            var clear = places.Where(p => p.IsClear).ToList();
            if (clear.Count > 0)
            {
                cards.Add(new(
                    "culture",
                    Sentences([.. clear.Select(p => p.Text), .. places.Where(p => !p.IsClear).Take(1).Select(p => p.Text)]),
                    clear.Select(p => p.Tag!).ToList(),
                    Ids(clear.SelectMany(p => p.Evidence))));
            }
            else if (places.Count > 0)
            {
                cards.Add(OpenPlaceCard());
            }

            return cards;
        }

        private static PupilG78ThemeCardDto OpenPlaceCard()
            => new("culture", PupilG78PortraitPhrases.ManyDirections, PupilG78PortraitPhrases.PlaceTagsOpen, []);

        private static PupilG78ThemeCardDto Card(
            string modelKey,
            string lead,
            IReadOnlyList<PupilG78Evidence> quotes,
            IEnumerable<string> generalTags,
            bool answerTags = true)
        {
            var specific = answerTags
                ? quotes.Select(q => PupilG78PortraitPhrases.TagByAnswer.GetValueOrDefault(q.Token)).OfType<string>()
                : [];
            var tags = generalTags.Take(2).Concat(specific).Concat(generalTags.Skip(2))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(3)
                .ToList();
            return new(modelKey, Sentences(lead, FlowingQuotes(quotes)), tags, Ids(quotes));
        }

        private IReadOnlyList<PupilG78ThemeCardDto> LegacyThemes(
            PupilG78StoryPackage package,
            IReadOnlyList<Pick> strengths,
            IReadOnlyList<Pick> interests,
            IReadOnlyList<Pick> values)
        {
            var cards = new List<PupilG78ThemeCardDto>();
            foreach (var tile in package.Tiles)
            {
                var hasFact = PupilG78FactTileComposer.TileHasFact(tile.Explanation, "nl")
                              && !tile.Explanation.Contains(PupilG78FactStory.EmptyBlockText, StringComparison.Ordinal);
                if (!hasFact)
                {
                    if (tile.ModelKey == "culture" && !string.IsNullOrWhiteSpace(_result.CultureScoresJson))
                    {
                        cards.Add(OpenPlaceCard());
                    }

                    continue;
                }

                IEnumerable<string> tags = tile.ModelKey switch
                {
                    "competence" => CompetenceThemeTags(strengths, tile.Explanation),
                    "riasec" => interests.Select(i => PupilG78PortraitPhrases.ForInterest(i.Category).Tag),
                    "values" => values.Select(v => PupilG78PortraitPhrases.ForValue(v.Category).Tag),
                    _ => [],
                };
                cards.Add(new(tile.ModelKey, tile.Explanation, tags.Take(3).ToList(), []));
            }

            return cards;
        }

        private static IEnumerable<string> CompetenceThemeTags(IReadOnlyList<Pick> strengths, string tileExplanation)
        {
            var mentioned = PupilG78PageCoherence.ExtractJeFormItemIds(tileExplanation).ToHashSet();
            foreach (var s in strengths)
            {
                if (mentioned.Any(id => CompetenceItemConflictsWithStrength(id, s.Category)))
                {
                    continue;
                }

                yield return PupilG78PortraitPhrases.ForCompetency(s.Category).Tag;
            }
        }

        private static bool CompetenceItemConflictsWithStrength(int itemId, string strengthCategory)
        {
            var itemCategory = PupilG78ItemThemes.CompetenceCategory(itemId);
            return itemCategory is not null
                   && string.Equals(itemCategory, strengthCategory, StringComparison.OrdinalIgnoreCase);
        }

        // ---- place ("hier voel je je thuis") ---------------------------------------------------------------------

        private IReadOnlyList<Place> PlaceDimensions(IReadOnlyList<Pick> strengths, IReadOnlyList<Pick> values)
        {
            var places = new List<Place>();
            var isTeamPlayer = strengths.Any(s => s.Category == CompetencyTestCatalog.Samenwerken);
            var isTalker = strengths.Any(s => s.Category == CompetencyTestCatalog.Extraversie);
            var topValues = values.Select(v => v.Category).ToHashSet(StringComparer.OrdinalIgnoreCase);

            Add(
                "tempo", "Druk of rustig", [(9010, false), (9217, true), (9005, false)],
                "Een plek waar veel gebeurt past bij jou.", "Levendige plek",
                "Een rustige plek past bij jou.", "Rustige plek",
                "Drukte en rust vind je allebei fijn.");
            Add(
                "samen", "Samen of alleen", [(9201, true), (9248, true), (9006, false)],
                "Je werkt graag samen met anderen.", "Samen",
                isTeamPlayer
                    ? "Samenwerken gaat je goed af, maar je doet ook graag rustig je eigen werk."
                    : "Je werkt graag op je eigen manier.", "Eigen tempo",
                "Je vindt het allebei fijn: samen werken en af en toe rustig alleen.");
            Add(
                "vast", "Vast plan of vrij", [(9034, false), (9031, true)],
                "Een duidelijk plan geeft je houvast.", "Duidelijk plan",
                "Je kiest graag zelf hoe en wanneer je iets doet.", "Zelf kiezen",
                "Soms is een vast plan fijn, en soms kies je liever zelf.");
            return places.Where(p => !Contradicts(p)).ToList();

            bool Contradicts(Place p) => p.Tag switch
            {
                "Rustige plek" => isTalker,
                "Duidelijk plan" => topValues.Contains(SchwartzValuesCatalog.Autonomy),
                "Zelf kiezen" => topValues.Contains(SchwartzValuesCatalog.Stability),
                _ => false,
            };

            // Items are read from left (1) to right (5); mirrored items have the right-hand side as option A.
            void Add(
                string key, string title, (int Id, bool Mirrored)[] items,
                string left, string leftTag, string right, string rightTag, string both)
            {
                var points = items
                    .Where(i => _answers.ContainsKey(i.Id))
                    .Select(i => (i.Id, Score: i.Mirrored ? 6 - _answers[i.Id] : _answers[i.Id]))
                    .ToList();
                if (points.Count == 0)
                {
                    return;
                }

                var average = points.Average(p => p.Score);
                var side = average <= LeftMax ? -1 : average >= RightMin ? 1 : 0;
                if (side == 0)
                {
                    places.Add(new Place(key, title, both, null, []));
                    return;
                }

                var ids = points.Where(p => side < 0 ? p.Score < 3 : p.Score > 3).Select(p => p.Id).ToHashSet();
                var quotes = Quote(_evidence.Where(e => ids.Contains(e.ItemId)).ToList(), 1);
                places.Add(new Place(
                    key,
                    title,
                    Sentences(side < 0 ? left : right, FlowingQuotes(quotes)),
                    side < 0 ? leftTag : rightTag,
                    quotes));
            }
        }

        // ---- competency, interest and value cards ------------------------------------------------------------------

        private PupilG78CompetencyCardDto StrengthCard(Pick pick)
        {
            var copy = PupilG78CompetencyCopyCatalog.ForCategory(pick.Category)!;
            var evidence = Supporting(AssessmentKind.Competence, pick.Category).Take(2).ToList();
            return new(pick.Category, copy.Label, copy.WhatIs, copy.Strength, null, pick.IsRelative, Quotes(evidence), Ids(evidence));
        }

        private PupilG78CompetencyCardDto GrowthCard(Pick pick)
        {
            var copy = PupilG78CompetencyCopyCatalog.ForCategory(pick.Category)!;
            var evidence = pick.IsRelative ? [] : Opposing(pick.Category).Take(2).ToList();
            return new(
                pick.Category,
                copy.Label,
                copy.WhatIs,
                pick.IsRelative ? PupilG78PortraitPhrases.AlmostThere : copy.Growth,
                copy.WeeklyTip,
                pick.IsRelative,
                Quotes(evidence),
                Ids(evidence));
        }

        private PupilG78InterestDto InterestCard(Pick pick)
        {
            var phrase = PupilG78PortraitPhrases.ForInterest(pick.Category);
            var evidence = Supporting(AssessmentKind.Career, pick.Category).Take(2).ToList();
            return new(phrase.Letter, phrase.Title, phrase.Text, Quotes(evidence), Ids(evidence));
        }

        private PupilG78PlaceDto ValueCard(Pick pick)
        {
            var evidence = Supporting(AssessmentKind.Values, pick.Category).Take(2).ToList();
            var phrase = PupilG78PortraitPhrases.ForValue(pick.Category);
            return new(phrase.Title, Sentences($"Je vindt het belangrijk {phrase.Clause}.", FlowingQuotes(evidence)), Ids(evidence));
        }

        // ---- subjects and hobbies ----------------------------------------------------------------------------------

        private IReadOnlyList<string> FavoriteSubjectKeys()
        {
            var liked = _subjects
                .Where(s => s.Leuk >= 4)
                .OrderByDescending(s => s.Leuk)
                .ThenByDescending(s => s.Goed)
                .Select(s => s.SubjectKey)
                .ToList();
            if (liked.Contains("tekenen", StringComparer.OrdinalIgnoreCase))
            {
                // The wizard asks "tekenen en handvaardigheid" as one subject and stores it under both keys.
                liked.RemoveAll(k => string.Equals(k, "handvaardigheid", StringComparison.OrdinalIgnoreCase));
            }

            return liked.Take(3).ToList();
        }

        private IReadOnlyList<PupilG78KeyLabelDto> FavoriteSubjects()
            => FavoriteSubjectKeys().Select(k => new PupilG78KeyLabelDto(k, PupilVakSubjectLabels.Nl(k))).ToList();

        private IReadOnlyList<PupilG78KeyLabelDto> Hobbies()
        {
            var hobbies = _likes.Select(k => new PupilG78KeyLabelDto(k, PupilPortalChipLabels.Dutch(k))).ToList();
            if (!string.IsNullOrWhiteSpace(_progress?.LikeOtherWord))
            {
                hobbies.Add(new(PupilInterestChipCatalog.OtherChipKey, UpperFirst(_progress.LikeOtherWord.Trim())));
            }

            return hobbies;
        }

        private static string HobbyInSentence(string key)
            => LowerFirst(PupilPortalChipLabels.Dutch(key)).Replace(" & ", " en ", StringComparison.Ordinal);

        // ---- jobs and sectors --------------------------------------------------------------------------------------

        private IReadOnlyList<PupilG78PortraitJobDto> Jobs(IReadOnlyList<Pick> strengths)
        {
            var used = new HashSet<int>();
            return PupilG78CareerScoring.TopJobMatches(_result, _progress, _subjects, maxCount: 5)
                .Select(m => Job(m.JobKey, strengths, used))
                .ToList();
        }

        private PupilG78PortraitJobDto Job(string jobKey, IReadOnlyList<Pick> strengths, HashSet<int> used)
        {
            var title = PupilPassportLocalizedCopy.JobTitle(jobKey, "nl");
            var profile = PupilG78JobProfileCatalog.TryGet(jobKey);
            if (profile is null)
            {
                return new(jobKey, title, "", OpenJobReason, []);
            }

            var clauses = new List<string>();
            var ids = new List<int>();
            var hobby = FirstHobby(profile.Likes);
            if (hobby is not null)
            {
                clauses.Add(hobby);
            }

            var answers = RelatedAnswers(profile.Answers, profile.Letters)
                .Where(e => e.Dat is not null)
                .OrderBy(e => _isV3 && !profile.Answers.Contains(e.Token))
                .ThenBy(e => used.Contains(e.ItemId))
                .ToList();
            foreach (var answer in answers.Take(2))
            {
                if (clauses.Count > 0 && Words(clauses) + Words([answer.Dat!]) > MaxJobReasonWords)
                {
                    continue;
                }

                clauses.Add(answer.Dat!);
                ids.Add(answer.ItemId);
                used.Add(answer.ItemId);
            }

            var trait = strengths.FirstOrDefault(s =>
                !s.IsRelative && profile.Competencies.Contains(s.Category, StringComparer.OrdinalIgnoreCase));
            if (clauses.Count < 3 && trait is not null)
            {
                AddShort(PupilG78PortraitPhrases.ForCompetency(trait.Category).JobTrait);
            }

            if (clauses.Count < 3 && FirstSubject(profile.Subjects) is { } subject)
            {
                AddShort(subject);
            }

            return new(
                jobKey,
                title,
                profile.Pill,
                clauses.Count > 0 ? $"Past bij jou omdat je {Join(clauses)}." : OpenJobReason,
                ids);

            void AddShort(string clause)
            {
                if (clauses.Count == 0 || Words(clauses) + Words([clause]) <= MaxJobReasonWords)
                {
                    clauses.Add(clause);
                }
            }
        }

        private IReadOnlyList<PupilG78SectorDto> Sectors()
        {
            var ranked = PupilG78CareerScoring.TopBeroepssoorten(_result, _subjects, PupilG78BeroepssoortCatalog.All.Count)
                .Select(r => (r.Key, Reason: SectorReason(r.Key)))
                .ToList();
            var explained = ranked.Where(x => x.Reason is not null).Take(PupilG78PassportCompetencySections.BeroepssoortDisplayCount).ToList();
            var chosen = explained.Count >= 3
                ? explained
                : explained.Concat(ranked.Where(x => x.Reason is null)).Take(3).ToList();
            return chosen
                .Select(x => new PupilG78SectorDto(
                    x.Key,
                    PupilG78BeroepssoortCatalog.Title(x.Key, english: false),
                    x.Reason?.Text ?? OpenSectorReason,
                    x.Reason is { ItemId: { } id } ? [id] : []))
                .ToList();
        }

        private (string Text, int? ItemId)? SectorReason(string sectorKey)
        {
            var profile = PupilG78SectorProfileCatalog.TryGet(sectorKey);
            if (profile is null)
            {
                return null;
            }

            var answer = RelatedAnswers(profile.Answers, profile.Letters).FirstOrDefault();
            if (answer is not null)
            {
                return (answer.Dat is null ? answer.Je : $"Omdat je {answer.Dat}.", answer.ItemId);
            }

            var other = FirstHobby(profile.Likes) ?? FirstSubject(profile.Subjects);
            return other is null ? null : ($"Omdat je {other}.", null);
        }

        /// <summary>Answers about the work itself first, then other answers with the same main interest.</summary>
        private List<PupilG78Evidence> RelatedAnswers(IReadOnlyList<string> tokens, string letters)
        {
            var direct = _isV3
                ? tokens.SelectMany(t => _evidence.Where(e => e.IsHigh && e.Token == t)).ToList()
                : [];
            var main = letters.Length > 0 ? letters[0] : '\0';
            var related = _evidence
                .Where(e => e.Model == AssessmentKind.Career
                            && PupilG78PortraitPhrases.ForInterest(e.Category).Letter == main
                            && direct.All(d => d.ItemId != e.ItemId))
                .OrderByDescending(e => e.IsStrong);
            return [.. direct, .. related];
        }

        private string? FirstHobby(IReadOnlyList<string> likes)
            => likes.Where(l => _likes.Contains(l, StringComparer.OrdinalIgnoreCase))
                .Select(l => PupilG78PortraitPhrases.HobbyClause.GetValueOrDefault(l))
                .FirstOrDefault(c => c is not null);

        private string? FirstSubject(IReadOnlyList<string> subjects)
        {
            var liked = _subjects
                .Where(s => s.Leuk >= 4 && subjects.Contains(s.SubjectKey, StringComparer.OrdinalIgnoreCase))
                .OrderByDescending(s => s.Leuk)
                .FirstOrDefault();
            return liked is null ? null : $"{PupilVakSubjectLabels.NlStoryList(liked.SubjectKey)} een leuk vak vindt";
        }

        // ---- conversation tips -------------------------------------------------------------------------------------

        private static IReadOnlyList<string> SchoolTips(
            IReadOnlyList<PupilG78CompetencyCardDto> strengths,
            IReadOnlyList<PupilG78CompetencyCardDto> growth,
            IReadOnlyList<PupilG78PortraitJobDto> jobs)
        {
            var tips = new List<string>();
            if (strengths.Count > 0)
            {
                tips.Add($"Vraag: wanneer ging {LowerFirst(strengths[0].Label)} deze maand goed? Wat deed je toen?");
            }

            if (growth.Count > 0)
            {
                tips.Add($"Kies samen één moment om te oefenen met {LowerFirst(growth[0].Label)}. Gebruik de oefentip.");
            }

            if (jobs.Count > 0)
            {
                tips.Add($"Bekijk samen het beroep {LowerFirst(jobs[0].Title)}. Wat lijkt leuk, en wat juist niet?");
            }

            return tips;
        }

        private static IReadOnlyList<string> HomeTips(
            IReadOnlyList<PupilG78CompetencyCardDto> strengths,
            IReadOnlyList<PupilG78CompetencyCardDto> growth,
            IReadOnlyList<PupilG78PortraitJobDto> jobs)
        {
            var tips = new List<string> { "Lees het verhaal samen. Vraag: wat klopt, en wat zou jij anders zeggen?" };
            if (strengths.Count > 0)
            {
                tips.Add($"Vertel elkaar een voorbeeld van {LowerFirst(strengths[0].Label)} dat je thuis hebt gezien.");
            }

            if (growth.Count > 0)
            {
                tips.Add($"Probeer deze week samen de oefentip bij {LowerFirst(growth[0].Label)}. Klein beginnen is prima.");
            }
            else if (jobs.Count > 0)
            {
                tips.Add($"Ken je iemand die werkt als {LowerFirst(jobs[0].Title)}? Stel samen een vraag over het werk.");
            }

            return tips;
        }

        // ---- text helpers ------------------------------------------------------------------------------------------

        /// <summary>"Je … En als … Ook …" instead of three sentences that all start with "Je".</summary>
        private static string FlowingQuotes(IReadOnlyList<PupilG78Evidence> quotes)
        {
            var sb = new StringBuilder();
            for (var i = 0; i < quotes.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(' ');
                }

                sb.Append(i == 1 ? "En " + LowerFirst(quotes[i].Je) : quotes[i].Je);
            }

            return sb.ToString();
        }

        private static string Sentences(params string[] parts)
            => string.Join(' ', parts.Where(p => p.Length > 0));

        private static string Join(IReadOnlyList<string> items, string and = "en") => items.Count switch
        {
            0 => "",
            1 => items[0],
            _ => string.Join(", ", items.Take(items.Count - 1)) + $" {and} " + items[^1],
        };

        private static int Words(IEnumerable<string> clauses)
            => clauses.Sum(c => c.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length);

        private static IReadOnlyList<string> Quotes(IEnumerable<PupilG78Evidence> evidence) => evidence.Select(e => e.Je).ToList();

        private static IReadOnlyList<int> Ids(IEnumerable<PupilG78Evidence> evidence) => evidence.Select(e => e.ItemId).Distinct().ToList();

        private static string LowerFirst(string text)
            => text.Length > 1 && !char.IsUpper(text[1]) ? char.ToLowerInvariant(text[0]) + text[1..] : text;

        private static string UpperFirst(string text)
            => text.Length > 0 ? char.ToUpperInvariant(text[0]) + text[1..] : text;

        private static IReadOnlyList<string> ParseLikes(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return [];
            }

            try
            {
                return JsonSerializer.Deserialize<List<string>>(json)?
                    .Where(k => PupilInterestChipCatalog.LikeChips.Any(c => string.Equals(c.Key, k, StringComparison.OrdinalIgnoreCase)))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList() ?? [];
            }
            catch (JsonException)
            {
                return [];
            }
        }
    }
}
