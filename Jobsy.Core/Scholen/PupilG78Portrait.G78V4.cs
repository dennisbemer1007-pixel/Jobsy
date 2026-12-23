using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Core.Scholen;

public static partial class PupilG78Portrait
{
    private sealed partial class Composer
    {
        /// <summary>
        /// g78-4 scores six competencies of its own, which the older phrase lists do not know. The texts come from
        /// <see cref="PupilG78V4Report"/>, so page, passport and staff views keep telling the same story.
        /// </summary>
        private PupilG78PortraitDto ComposeG78V4()
        {
            var profile = PupilG78V4Profile.From(_result, _progress);
            var report = PupilG78V4Report.Build(profile);
            var clearInterests = report.Selection.Interests.Where(i => i.IsClear).Select(i => i.Code).ToList();
            var leadInterest = clearInterests.Count > 0 ? PupilG78PortraitPhrases.ForInterest(clearInterests[0]) : null;

            var strengths = report.Selection.Strengths.Select(s => V4Strength(profile, s)).ToList();
            var growth = report.Selection.Growth.Select(g => V4Growth(profile, g)).ToList();
            var jobs = PupilG78V4Career.TopJobs(profile, _subjects).Select(V4Job).ToList();

            return new PupilG78PortraitDto(
                HeroLead: leadInterest is null ? "Iemand die nog volop aan het ontdekken is" : $"Iemand {leadInterest.LeadPart}",
                StoryParagraphs: PupilG78FactStory.SplitParagraphs(report.Body),
                CoachLine: leadInterest is null
                    ? "Knap gedaan! Je bent nog volop aan het ontdekken. Kijk maar eens rustig rond."
                    : $"Knap gedaan! Kijk eens wat er allemaal in jou zit, zoals {leadInterest.CoachWord}.",
                Themes: report.Tiles.Select(t => V4Theme(t, clearInterests)).ToList(),
                Strengths: strengths,
                Growth: growth,
                FavoriteSubjects: FavoriteSubjects(),
                Hobbies: Hobbies(),
                Interests: clearInterests.Select(i => V4Interest(profile, i)).ToList(),
                InterestsAreFlat: report.Selection.InterestShape == PupilG78V4InterestShape.Flat,
                Sectors: PupilG78V4Career.TopSectors(profile).Select(V4Sector).ToList(),
                Jobs: jobs,
                // The passport shows the four measured preferences as sliders when there are no place cards.
                Places: [],
                Values: [],
                SchoolTips: SchoolTips(strengths, growth, jobs),
                HomeTips: HomeTips(strengths, growth, jobs),
                Personality: report.Personality,
                WorkPreferences: report.WorkPreferences,
                OtherSkills: D.Competencies
                    .Where(c => profile.Mean(c) is not null)
                    .Where(c => strengths.Concat(growth).All(s => s.Category != c))
                    .Select(c => V4OtherSkill(profile, c))
                    .ToList());
        }

        private static PupilG78CompetencyCardDto V4OtherSkill(PupilG78V4Profile profile, string competency)
        {
            var copy = PupilG78V4CompetencyTexts.For(competency);
            return new(
                competency, copy.Title, copy.WhatIsIt, PupilG78V4Report.OtherSkillText(profile.Mean(competency)!.Value), WeeklyTip: null,
                IsRelative: true, Evidence: [], EvidenceItemIds: PupilG78V4Profile.ItemIds(competency));
        }

        private static PupilG78ThemeCardDto V4Theme(PupilG78V4Tile tile, IReadOnlyList<string> clearInterests) => new(
            tile.ModelKey,
            tile.Text,
            tile.ModelKey == "riasec" ? clearInterests.Select(i => PupilG78PortraitPhrases.ForInterest(i).Tag).ToList() : [],
            tile.Lines.SelectMany(l => l.EvidenceItemIds).Distinct().ToList());

        private static PupilG78CompetencyCardDto V4Strength(PupilG78V4Profile profile, PupilG78V4Strength strength)
        {
            var copy = PupilG78V4CompetencyTexts.For(strength.Code);
            var facts = PupilG78V4Evidence.FactsFor(profile, strength.Code).Take(2).ToList();
            return new(
                strength.Code, copy.Title, copy.WhatIsIt, PupilG78V4Report.StrengthText(strength), WeeklyTip: null,
                IsRelative: !strength.IsClear, V4Quotes(facts), facts.Select(f => f.ItemId).ToList());
        }

        private static PupilG78CompetencyCardDto V4Growth(PupilG78V4Profile profile, PupilG78V4Growth growth)
        {
            var copy = PupilG78V4CompetencyTexts.For(growth.Code);
            return new(
                growth.Code, copy.Title, copy.WhatIsIt, PupilG78V4Report.GrowthText(profile, growth), copy.PracticeTip,
                IsRelative: growth.IsStretch, Evidence: [], EvidenceItemIds: PupilG78V4Profile.ItemIds(growth.Code));
        }

        private static PupilG78InterestDto V4Interest(PupilG78V4Profile profile, string interest)
        {
            var phrase = PupilG78PortraitPhrases.ForInterest(interest);
            var facts = PupilG78V4Evidence.FactsFor(profile, interest).Take(2).ToList();
            return new(phrase.Letter, phrase.Title, phrase.Text, V4Quotes(facts), facts.Select(f => f.ItemId).ToList());
        }

        // Without a high answer the page must not claim a match; the open reasons also switch the section titles.
        private static PupilG78PortraitJobDto V4Job(PupilG78V4CareerMatch match) => new(
            match.Key,
            PupilPassportLocalizedCopy.JobTitle(match.Key, "nl"),
            PupilG78JobProfileCatalog.TryGet(match.Key)?.Pill ?? PupilG78BeroepssoortCatalog.Title(match.SectorKey, english: false),
            match.HasAnswerEvidence ? match.Reason : OpenJobReason,
            match.HasAnswerEvidence ? match.EvidenceItemIds : []);

        private static PupilG78SectorDto V4Sector(PupilG78V4CareerMatch match) => new(
            match.Key,
            PupilG78BeroepssoortCatalog.Title(match.Key, english: false),
            match.HasAnswerEvidence ? match.Reason : OpenSectorReason,
            match.HasAnswerEvidence ? match.EvidenceItemIds : []);

        private static IReadOnlyList<string> V4Quotes(IEnumerable<PupilG78V4Fact> facts)
            => facts.Select(f => UpperFirst(f.Clause) + ".").ToList();
    }
}
