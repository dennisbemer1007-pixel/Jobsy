using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;

namespace Jobsy.Core.Scholen.PupilPassport;

public sealed class PupilPassportPdfModelBuilder(IPupilStoryRenderer story)
{
    private static readonly JsonSerializerOptions JsonCaseInsensitive = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public PupilPassportPdfModel Build(
        PupilCode code,
        SchoolClass schoolClass,
        string schoolName,
        string displayCode,
        string? displayNameOnPdf,
        string language = "nl")
    {
        ArgumentNullException.ThrowIfNull(code.Result);
        var result = code.Result!;
        var progress = code.Progress;
        var ctx = PupilClassContext.From(schoolClass);
        var variant = ctx.Set == PupilQuestionSet.Groep78 ? PupilPassportVariant.Groep78 : PupilPassportVariant.Vo;
        var lang = NormalizeLanguage(language);
        var storyView = story.Render(result, progress, lang);
        var dream = story.RenderDreamRoute(result, progress, ctx, lang);
        var likes = ResolveChipLabels(ParseTagList(progress?.LikesJson), lang);
        var dislikes = ResolveChipLabels(ParseTagList(progress?.DislikesJson), lang);
        if (!string.IsNullOrWhiteSpace(progress?.LikeOtherWord))
        {
            likes = likes.Concat([progress.LikeOtherWord.Trim()]).ToList();
        }

        if (!string.IsNullOrWhiteSpace(progress?.DislikeOtherWord))
        {
            dislikes = dislikes.Concat([progress.DislikeOtherWord.Trim()]).ToList();
        }
        var likeKeys = ParseTagList(progress?.LikesJson);
        var keys = PupilStoryTemplates.TryParse(result.StoryKeysJson)
                   ?? PupilStoryTemplates.SelectKeys(result, likeKeys, ctx.Set);
        var holland = result.HollandCode ?? "";
        var riasecLetter = string.IsNullOrWhiteSpace(holland) ? 'S' : char.ToUpperInvariant(holland[0]);

        var worlds = BuildWorlds(storyView, lang);
        var routeSteps = dream.RouteSteps
            .Select((step, i) =>
            {
                var parts = step.Split('·', 2, StringSplitOptions.TrimEntries);
                var title = parts[0];
                var detail = parts.Length > 1 ? parts[1] : "";
                var isGoal = i == dream.RouteSteps.Count - 1;
                return new PupilPassportRouteStep(title, detail, isGoal);
            })
            .ToList();

        var jobKeys = ctx.Set == PupilQuestionSet.Vo
            ? PupilVoCareerScoring.TopJobKeys(result, progress, take: 3)
            : keys.JobIdeaKeys;
        IReadOnlyList<PupilPassportOccupationCard> cards;
        var strengths = PupilPassportStrengths.For(result, lang);
        var discovery = PupilPassportLocalizedCopy.DiscoveryQuestions(dream.JobKey, holland, lang);
        var tips = PupilPassportLocalizedCopy.HomeClassTips(dream.JobKey, riasecLetter, lang);

        var date = DateOnly.FromDateTime(result.CompletedAtUtc == default
            ? DateTime.UtcNow
            : result.CompletedAtUtc);

        var dnaTiles = storyView.Tiles
            .Select(t => (t.KidLabel, t.Explanation))
            .ToList();

        IReadOnlyList<PupilPassportSideJobType>? sideJobs = null;
        IReadOnlyList<PupilPassportSectorFit>? sectors = null;
        IReadOnlyList<string>? favSubjects = null;
        IReadOnlyList<string>? learningGoals = null;
        string? sideJobLine = null;
        string? sideSub = null;
        string? travelLine = null;
        string? ownWords = null;
        string? profileLine = null;

        if (variant == PupilPassportVariant.Vo)
        {
            favSubjects = ParseTagList(progress?.VoFavoriteSubjectsJson).Select(SubjectLabel).ToList();
            if (favSubjects.Count == 0)
            {
                favSubjects = null;
            }

            profileLine = ProfileLabel(progress?.VoProfileKey);
            (sideJobLine, sideSub) = SideJobAvailabilityParts(progress?.VoSideJobAvailabilityJson);
            travelLine = TravelLabel(progress?.VoTravelModeKey);
            ownWords = string.IsNullOrWhiteSpace(progress?.VoOwnWords) ? null : progress!.VoOwnWords!.Trim();
            learningGoals = ParseTagList(progress?.VoLearningGoalsJson);
            if (learningGoals.Count == 0)
            {
                learningGoals = null;
            }

            var age = VoAssumedAge(ctx.Level);
            sideJobs = PupilVoSideJobCatalog.Pick(holland, likeKeys, age);
            sectors = PupilVoSectorFits.Build(holland, likeKeys);
        }

        string? levelSub = null;
        string? favSub = null;
        string? travelSub = null;
        if (variant == PupilPassportVariant.Vo)
        {
            var examYear = date.Year + Math.Max(1, 6 - ctx.Year);
            levelSub = string.Format(
                System.Globalization.CultureInfo.InvariantCulture,
                PupilPassportCopy.Get("LeerlingPassport.Vo.Info.ExamAfterHbo"),
                examYear);
            if (favSubjects is { Count: > 2 })
            {
                favSub = string.Format(
                    System.Globalization.CultureInfo.InvariantCulture,
                    PupilPassportCopy.Get("LeerlingPassport.Vo.Info.SubjectsAlso"),
                    favSubjects[2]);
            }

            if (!string.IsNullOrWhiteSpace(travelLine))
            {
                travelSub = PupilPassportCopy.Get("LeerlingPassport.Vo.Info.TravelMax");
            }
        }

        string? mirrorBody = null;
        IReadOnlyList<string>? g78SchoolLeuk = null;
        IReadOnlyList<string>? g78HobbyLeuk = null;
        IReadOnlyList<string>? g78BelangrijkItems = null;
        IReadOnlyList<(string Label, string Why)>? g78GrowthItems = null;
        IReadOnlyList<PupilPassportRiasecBar>? riasecBars = null;
        IReadOnlyList<PupilPassportCultureSlider>? cultureSliders = null;
        IReadOnlyList<PupilPassportSubjectGroup>? subjectGroups = null;
        IReadOnlyList<PupilG78BeroepssoortCard>? beroepen = null;
        IReadOnlyList<string>? topJobs = null;
        string? samen = null;
        IReadOnlyList<string>? parentTips = null;
        IReadOnlyList<string>? teacherTips = null;
        IReadOnlyList<PupilPassportValueBar>? valueBars = null;
        var g78RiasecPending = false;
        var g78PdfCultureSliderCount = 3;
        string? g78RiasecSubtitle = null;
        string? g78BeroepTitle = null;

        if (variant == PupilPassportVariant.Groep78)
        {
            cards = [];
        }
        else
        {
            cards = PupilPassportJobCards.Build(jobKeys, likes, ctx.Set, lang);
        }

        if (variant == PupilPassportVariant.Groep78)
        {
            var vak = PupilVakScores.Parse(progress?.VakScoresJson);
            mirrorBody = null;
            var answers = ParseG78Answers(progress?.AnswersJson);
            var growthSet = PupilG78GrowthCompetencies
                .SelectGrowthCategories(answers, maxCount: 4)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var storyStrong = PupilG78ContentAllocation
                .StoryStrongCategories(answers, growthSet)
                .Take(3)
                .ToList();
            strengths = PupilPassportStrengths.ForG78StoryCompetencies(storyStrong);
            var factPkg = PupilG78FactStory.Build(result, progress, lang);
            g78SchoolLeuk = factPkg.Preferences.SchoolLeuk;
            g78HobbyLeuk = factPkg.Preferences.HobbyLeuk;
            g78BelangrijkItems = factPkg.Preferences.BelangrijkItems;
            var growthFoot = PupilPassportCopy.Get("LeerlingPassport.G78.Growth.Footnote");
            g78GrowthItems = factPkg.GrowthCompetencies
                .Take(2)
                .Select(g => (g.Label, growthFoot))
                .ToList();
            var (riasecBuilt, riasecPending) = PupilG78PassportPdfData.BuildRiasecBars(result);
            riasecBars = riasecBuilt;
            g78RiasecPending = riasecPending;
            valueBars = PupilG78PassportPdfData.BuildValueBars(result);
            cultureSliders = BuildCultureSliders(result, lang);
            subjectGroups = PupilG78SubjectGroups.Build(vak, result, lang);
            var beroepRanks = PupilG78CareerScoring.TopBeroepssoorten(result, vak, take: 10);
            var english = PupilVerhaalLocalized.IsEnglish(lang);
            beroepen = beroepRanks
                .Select((r, i) => new PupilG78BeroepssoortCard(
                    i + 1,
                    r.Key,
                    PupilG78BeroepssoortCatalog.Title(r.Key, english),
                    Omdat: null))
                .ToList();
            var jobMatches = PupilG78CareerScoring.TopJobMatches(result, progress, vak, maxCount: 5);
            topJobs = jobMatches.Select(m => m.JobKey).ToList();
            cards = PupilPassportJobCards.BuildGroep78(jobMatches, result, progress, lang)
                .Select((c, i) => c with
                {
                    WhyFit = PupilG78JobMatchExplanation.Build(jobMatches[i].JobKey, result, progress, lang)
                })
                .ToList();
            samen = BuildSamenAssignment(result, lang);
            parentTips =
            [
                PupilPassportLocalizedCopy.Get("LeerlingPassport.G78.Usage.Parent.1", lang),
                PupilPassportLocalizedCopy.Get("LeerlingPassport.G78.Usage.Parent.2", lang),
            ];
            teacherTips =
            [
                PupilPassportLocalizedCopy.Get("LeerlingPassport.G78.Usage.Teacher.1", lang),
                PupilPassportLocalizedCopy.Get("LeerlingPassport.G78.Usage.Teacher.2", lang),
            ];

            if (PupilG78V4Profile.IsV4(result))
            {
                var v4 = PupilG78V4PassportSections.Build(result, progress, lang);
                strengths = v4.Strengths;
                g78GrowthItems = v4.Growth;
                cultureSliders = v4.WorkEnvironment;
                g78PdfCultureSliderCount = v4.WorkEnvironment.Count;
                beroepen = v4.Sectors;
                riasecBars = v4.Interests;
                g78RiasecSubtitle = v4.InterestsSubtitle;
                g78BeroepTitle = v4.SectorsTitle;
            }
        }

        return new PupilPassportPdfModel(
            Variant: variant,
            Language: language,
            SchoolName: schoolName,
            ClassLabel: BuildClassLabel(ctx, schoolClass.Name, lang),
            DisplayCode: displayCode,
            Date: date,
            WorldsCompleted: 4,
            WorldsTotal: 4,
            DisplayNameOnPdf: displayNameOnPdf,
            StoryBody: storyView.Body,
            Worlds: worlds,
            DreamJobTitle: LocalizedDreamTitle(dream, lang),
            DreamJobKey: dream.JobKey,
            DreamHaveCount: dream.HaveCount,
            DreamTotalCount: dream.TotalCount,
            DreamHaveItems: dream.HaveItems,
            DreamLearnItems: dream.LearnItems,
            RouteSteps: routeSteps,
            AltRouteNote: dream.AltRoute,
            Likes: likes,
            Dislikes: dislikes,
            LikeOwnWord: progress?.LikeOtherWord,
            DislikeOwnWord: progress?.DislikeOtherWord,
            Strengths: strengths,
            OccupationCards: cards,
            DiscoveryQuestions: discovery,
            HomeClassTips: tips,
            FooterPrivacy: variant == PupilPassportVariant.Groep78
                ? PupilPassportLocalizedCopy.Get("LeerlingPassport.Footer.G78", lang)
                : PupilPassportLocalizedCopy.Get("LeerlingPassport.Footer.Vo", lang),
            ArchetypeTagline: variant == PupilPassportVariant.Vo
                ? PupilPassportCopy.ArchetypeTagline(holland)
                : null,
            LevelLine: variant == PupilPassportVariant.Vo ? LevelShort(ctx.Level, ctx.Year) : null,
            ProfileLine: profileLine,
            LocationLine: variant == PupilPassportVariant.Vo ? schoolName : null,
            FavoriteSubjects: favSubjects,
            SideJobAvailabilityLine: sideJobLine,
            TravelLine: travelLine,
            SideJobTypes: sideJobs,
            SectorFits: sectors,
            LearningGoals: learningGoals,
            OwnWords: ownWords,
            DnaTiles: dnaTiles,
            LevelInfoSubline: levelSub,
            FavoriteSubjectsSubline: favSub,
            SideJobInfoSubline: sideSub,
            TravelInfoSubline: travelSub,
            MirrorBody: mirrorBody,
            RiasecBars: riasecBars,
            CultureSliders: cultureSliders,
            SubjectGroups: subjectGroups,
            BeroepssoortRanks: beroepen,
            TopJobKeys: topJobs,
            SamenAssignment: samen,
            UsageParentTips: parentTips,
            UsageTeacherTips: teacherTips,
            ValueBars: valueBars,
            G78SchoolLeukItems: g78SchoolLeuk,
            G78HobbyLeukItems: g78HobbyLeuk,
            G78BelangrijkItems: g78BelangrijkItems,
            G78GrowthItems: g78GrowthItems,
            G78RiasecPending: g78RiasecPending,
            G78PdfCultureSliderCount: g78PdfCultureSliderCount,
            G78RiasecSubtitle: g78RiasecSubtitle,
            G78BeroepTitle: g78BeroepTitle);
    }

    private static string BuildSamenAssignment(PupilResult result, string language)
    {
        var holland = (result.HollandCode ?? "S").Trim().ToUpperInvariant();
        var letters = holland.Where(c => "RIASEC".Contains(c)).Take(2).ToList();
        if (letters.Count == 0)
        {
            letters = ['S'];
        }

        var prompts = PupilStoryTemplates.ClassDiscussionPromptKeys(
            letters[0].ToString(),
            letters.Count > 1 ? letters[1].ToString() : letters[0].ToString());
        return string.Join("\n\n", prompts.Select(k => PupilPassportLocalizedCopy.Get(k, language)));
    }

    private static IReadOnlyList<PupilPassportCultureSlider> BuildCultureSliders(PupilResult result, string language)
    {
        CulturePersonalityScores? culture = null;
        if (!string.IsNullOrWhiteSpace(result.CultureScoresJson))
        {
            try
            {
                culture = JsonSerializer.Deserialize<CulturePersonalityScores>(
                    result.CultureScoresJson,
                    JsonCaseInsensitive);
            }
            catch (JsonException)
            {
                // ignore
            }
        }

        if (culture is null)
        {
            return [];
        }

        return CulturePersonalityCatalog.CultureDimensionCodes
            .Take(4)
            .Select(code => (Code: code, Score: culture.Get(code)))
            .Select(x => new PupilPassportCultureSlider(
                PassportCultureSliderLabel(x.Code, language),
                x.Score))
            .ToList();
    }

    private static string PassportCultureSliderLabel(string code, string language)
    {
        var english = PupilVerhaalLocalized.IsEnglish(language);
        return code switch
        {
            CulturePersonalityCatalog.Autonomy => english ? "Choose yourself or clear rules" : "Zelf kiezen of duidelijke regels",
            CulturePersonalityCatalog.Collaboration => english ? "Together or alone" : "Samen of alleen",
            CulturePersonalityCatalog.PeopleFirst => english ? "Indoors or outdoors" : "Binnen of buiten",
            CulturePersonalityCatalog.Informal => english ? "Calm or busy" : "Rustig of druk",
            CulturePersonalityCatalog.Flexibility => english ? "Fixed or varied" : "Vast of afwisselend",
            CulturePersonalityCatalog.Innovation => english ? "Familiar or new ideas" : "Bekend of vernieuwend",
            _ => PupilPassportLocalizedCopy.Get($"LeerlingStory.Tile.Cult.{code}", language)
        };
    }

    private static IReadOnlyList<PupilPassportWorldStamp> BuildWorlds(PupilStoryViewDto story, string language)
    {
        var tones = new[] { "w1", "w2", "w3", "w4" };
        var stamps = new List<PupilPassportWorldStamp>();
        var n = 0;
        foreach (var tile in story.Tiles)
        {
            var worldNo = n + 1;
            stamps.Add(new PupilPassportWorldStamp(
                PupilPassportLocalizedCopy.WorldName(worldNo, language),
                tile.KidLabel,
                tile.Explanation,
                worldNo,
                tones[n % tones.Length]));
            n++;
        }

        return stamps;
    }

    private static string? LocalizedDreamTitle(DreamJobRouteStubDto dream, string language)
    {
        if (string.IsNullOrWhiteSpace(dream.JobKey)
            || string.Equals(dream.JobKey, PupilDreamJobFit.UndecidedKey, StringComparison.OrdinalIgnoreCase))
        {
            return dream.JobTitle;
        }

        if (!string.IsNullOrWhiteSpace(dream.JobTitle))
        {
            var nlCat = PupilPassportLocalizedCopy.JobTitle(dream.JobKey, "nl");
            var langCat = PupilPassportLocalizedCopy.JobTitle(dream.JobKey, language);
            if (!string.Equals(dream.JobTitle.Trim(), nlCat, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(dream.JobTitle.Trim(), langCat, StringComparison.OrdinalIgnoreCase))
            {
                return dream.JobTitle.Trim();
            }
        }

        return PupilPassportLocalizedCopy.JobTitle(dream.JobKey, language);
    }

    private static string BuildClassLabel(PupilClassContext ctx, string className, string language)
        => ctx.Set == PupilQuestionSet.Groep78
            ? PupilVerhaalLocalized.IsEnglish(language)
                ? $"Group {ctx.Year} · {className}"
                : $"Groep {ctx.Year} · {className}"
            : $"{LevelShort(ctx.Level, ctx.Year)} · {className}";

    private static string LevelShort(SchoolLevel level, int year) => level switch
    {
        SchoolLevel.Havo => $"Havo {year}",
        SchoolLevel.Vwo => $"Vwo {year}",
        SchoolLevel.Mavo => $"Mavo {year}",
        SchoolLevel.VmboB => $"Vmbo basis {year}",
        SchoolLevel.VmboK => $"Vmbo kader {year}",
        SchoolLevel.VmboGt => $"Vmbo gl/t {year}",
        SchoolLevel.Groep78 => $"Groep {year}",
        _ => $"Klas {year}"
    };

    private static int VoAssumedAge(SchoolLevel level) => level switch
    {
        SchoolLevel.Groep78 => 13,
        SchoolLevel.VmboB or SchoolLevel.VmboK or SchoolLevel.VmboGt or SchoolLevel.Mavo => 16,
        SchoolLevel.Havo => 17,
        SchoolLevel.Vwo => 17,
        _ => 16
    };

    private static List<string> ParseTagList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json, JsonCaseInsensitive) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static List<string> ResolveChipLabels(IReadOnlyList<string> keys, string language)
        => keys.Select(k => PupilPortalChipLabels.Label(k, language)).ToList();

    private static IReadOnlyDictionary<string, int> ParseG78Answers(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>(StringComparer.Ordinal);
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json, JsonCaseInsensitive)
                   ?? new Dictionary<string, int>(StringComparer.Ordinal);
        }
        catch (JsonException)
        {
            return new Dictionary<string, int>(StringComparer.Ordinal);
        }
    }

    private static string NormalizeLanguage(string language)
        => string.IsNullOrWhiteSpace(language) ? "nl" : language.Trim();

    private static string? ProfileLabel(string? key) => key switch
    {
        "natuur-gezondheid" => "Profiel Natuur & Gezondheid",
        "economie" => "Profiel Economie",
        "cultuur-maatschappij" => "Profiel Cultuur & Maatschappij",
        "nt" => "Profiel Natuur & Techniek",
        _ => string.IsNullOrWhiteSpace(key) ? null : key
    };

    private static string? TravelLabel(string? key) => key switch
    {
        "fiets" => "Fiets",
        "ov" => "OV",
        "fiets-ov" => "Fiets + OV",
        _ => string.IsNullOrWhiteSpace(key) ? null : key
    };

    private static (string? main, string? sub) SideJobAvailabilityParts(string? json)
    {
        var keys = ParseTagList(json);
        if (keys.Count == 0)
        {
            return (null, null);
        }

        static string DayLabel(string k) => k switch
        {
            "za" => "Za",
            "zo" => "Zo",
            "wo-middag" => "wo-middag",
            _ => k
        };

        var days = keys.Where(k => !string.Equals(k, "max-8", StringComparison.Ordinal)).Select(DayLabel).ToList();
        var main = days.Count == 0 ? null : string.Join(" + ", days);
        var sub = keys.Any(k => string.Equals(k, "max-8", StringComparison.Ordinal))
            ? PupilPassportCopy.Get("LeerlingPassport.Vo.Info.SideJobHours")
            : null;
        return (main, sub);
    }

    private static string SubjectLabel(string key) => key switch
    {
        "biologie" => "Biologie",
        "tekenen" => "Tekenen",
        "engels" => "Engels",
        "natuurkunde" => "Natuurkunde",
        "economie" => "Economie",
        _ => key
    };
}

/// <summary>Shared chip labels (keeps builder free of Infrastructure).</summary>
public static class PupilPortalChipLabels
{
    public static string Label(string key, string language)
        => PupilVerhaalLocalized.IsEnglish(language) ? English(key) : Dutch(key);

    public static string Dutch(string key) => key switch
    {
        "sport" => "Sport",
        "buiten" => "Buiten zijn",
        "dieren" => "Dieren",
        "gamen" => "Gamen",
        "tekenen" => "Tekenen",
        "muziek" => "Muziek",
        "koken" => "Koken of bakken",
        "fietsen-repareren" => "Fietsen repareren",
        "bouwen" => "Bouwen & knutselen",
        "techniek" => "Techniek",
        "lezen" => "Lezen",
        "dansen" => "Dansen",
        "theater" => "Theater",
        "filmpjes" => "Filmpjes maken",
        "mode" => "Mode",
        "kleine-kinderen" => "Kleine kinderen",
        "natuur" => "Natuur",
        "autos" => "Auto's & motoren",
        "computers" => "Computers",
        "puzzels" => "Puzzels",
        "rekenen" => "Rekenen",
        "talen" => "Talen",
        "reizen" => "Reizen",
        "programmeren" => "Programmeren",
        "voor-de-klas" => "Voor de klas praten",
        "lang-stilzitten" => "Lang stilzitten",
        "hard-werken-kou" => "Hard werken in de kou",
        "veel-lezen" => "Veel lezen",
        "alleen-werken" => "Alleen werken",
        "druk-lawaai" => "Druk en lawaai",
        "vies-worden" => "Vies worden",
        _ => key
    };

    public static string English(string key) => key switch
    {
        "sport" => "Sport",
        "buiten" => "Being outdoors",
        "dieren" => "Animals",
        "gamen" => "Gaming",
        "tekenen" => "Drawing",
        "muziek" => "Music",
        "koken" => "Cooking",
        "techniek" => "Technology",
        "lezen" => "Reading",
        "natuur" => "Nature",
        "puzzels" => "Puzzles",
        "lang-stilzitten" => "Sitting still for long",
        "druk-lawaai" => "Noise and bustle",
        "voor-de-klas" => "Speaking in front of class",
        _ => Dutch(key)
    };
}
