using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;

namespace Jobsy.Core.Scholen.PupilPassport;

/// <summary>Passport UI/PDF copy by language (mirrors UiStringsLeerlingPaspoort EN map).</summary>
public static class PupilPassportLocalizedCopy
{
    public static string Get(string key, string language)
    {
        if (!PupilVerhaalLocalized.IsEnglish(language))
        {
            var nl = PupilPassportCopy.Get(key);
            if (!string.Equals(nl, key, StringComparison.Ordinal))
            {
                return nl;
            }

            return PupilVerhaalCopy.TryGet(key, out var fromVerhaal) ? fromVerhaal : key;
        }

        return En(key, PupilPassportCopy.Get(key));
    }

    public static string WorldName(int worldNumber, string language)
    {
        if (!PupilVerhaalLocalized.IsEnglish(language))
        {
            return worldNumber switch
            {
                1 => "Koraalrif",
                2 => "Schatgrot",
                3 => "Vuurtoren",
                4 => "Lagune",
                _ => $"Wereld {worldNumber}"
            };
        }

        return worldNumber switch
        {
            1 => "Coral reef",
            2 => "Treasure cave",
            3 => "Lighthouse",
            4 => "Lagoon",
            _ => $"World {worldNumber}"
        };
    }

    private static string En(string key, string nl) => key switch
    {
        "LeerlingPassport.Header.G78" => "MY DNA PASSPORT",
        "LeerlingPassport.Brand.Sub" => "Expedition · DNA passport",
        "LeerlingPassport.Kicker" => "Expedition complete",
        "LeerlingPassport.Badge.Title" => "Expedition complete",
        "LeerlingPassport.Badge.Sub" => "Your route is complete",
        "LeerlingPassport.NameIntro" => "This passport belongs to",
        "LeerlingPassport.NamePrivacy" => "Write your name yourself. Lobsy does not store names.",
        "LeerlingPassport.Section.DitBenIk" => "This is you",
        "LeerlingPassport.Section.DitBenIk.Who" => "What Lobsy learned along the way",
        "LeerlingPassport.Section.Droom" => "This is my dream…",
        "LeerlingPassport.Dream.Bubble" => "{0}? A strong choice. This is your route.",
        "LeerlingPassport.Section.Likes" => "I enjoy this",
        "LeerlingPassport.Section.Dislikes" => "Rather not",
        "LeerlingPassport.OwnWord" => "my own word:",
        "LeerlingPassport.Section.Strengths" => "What I am good at",
        "LeerlingPassport.Strengths.Sub" => "how I see myself",
        "LeerlingPassport.Section.Cards" => "My job cards",
        "LeerlingPassport.Cards.Sub" => "to explore · no vacancies",
        "LeerlingPassport.Cards.Fit" => "Fits with",
        "LeerlingPassport.Section.Discover" => "What I still want to explore",
        "LeerlingPassport.Section.Tip" => "Tip for home and class",
        "LeerlingPassport.Route.Phase.Now" => "Now",
        "LeerlingPassport.Route.Phase.Next" => "Next",
        "LeerlingPassport.Route.Phase.Later" => "Later",
        "LeerlingPassport.Route.Phase.Goal" => "Goal",
        "LeerlingPassport.Page.Title" => "My DNA passport",
        "LeerlingPassport.Page.Back" => "Back to This is you",
        "LeerlingPassport.Page.Pdf" => "Download PDF",
        "LeerlingPassport.Footer.G78" =>
            "No grade and no school advice. This passport is for exploring, for you, your parents and your teacher.\nLobsy does not store names. Your answers are deleted after this school year.",
        "LeerlingPassport.Footer.Vo" =>
            "No grade and no school advice. This passport is for exploring.\nLobsy does not store names. Your answers are deleted after this school year.",
        "LeerlingPassport.Card.Blurb.Generic.G78" =>
            "A job to think about. Not a vacancy, but an idea to explore further.",
        "LeerlingPassport.Card.Blurb.Generic.Vo" =>
            "Fits your interests. To explore further, not a vacancy.",
        "LeerlingPassport.Card.Domain.R" => "Outdoors & tech",
        "LeerlingPassport.Card.Domain.I" => "Research",
        "LeerlingPassport.Card.Domain.A" => "Creative",
        "LeerlingPassport.Card.Domain.S" => "Care & animals",
        "LeerlingPassport.Card.Domain.E" => "Business",
        "LeerlingPassport.Card.Domain.C" => "Precise & tidy",
        "LeerlingPassport.Strength.Samenwerken.Title" => "Working together",
        "LeerlingPassport.Strength.Samenwerken.Sub" => "I listen and think along",
        "LeerlingPassport.Strength.Resultaat.Title" => "Getting things done",
        "LeerlingPassport.Strength.Resultaat.Sub" => "I work towards a goal",
        "LeerlingPassport.Strength.Stress.Title" => "Staying calm",
        "LeerlingPassport.Strength.Stress.Sub" => "I stay calm when it is busy",
        "LeerlingPassport.Strength.Innovatie.Title" => "New ideas",
        "LeerlingPassport.Strength.Innovatie.Sub" => "I like coming up with new things",
        "LeerlingPassport.Strength.Extraversie.Title" => "With people",
        "LeerlingPassport.Strength.Extraversie.Sub" => "I like talking with others",
        "LeerlingPassport.Strength.Zorgvuldig.Title" => "Careful work",
        "LeerlingPassport.Strength.Zorgvuldig.Sub" => "I do things neatly",
        "LeerlingPassport.Strength.Helpen.Title" => "Helping",
        "LeerlingPassport.Strength.Helpen.Sub" => "I notice when someone is stuck",
        "LeerlingPassport.Strength.Onderzoek.Title" => "Exploring",
        "LeerlingPassport.Strength.Onderzoek.Sub" => "I want to know how things work",
        "LeerlingPassport.Strength.Praktisch.Title" => "Hands-on",
        "LeerlingPassport.Strength.Praktisch.Sub" => "I like to get stuck in myself",
        "LeerlingPassport.Strength.Verbinding.Title" => "Connection",
        "LeerlingPassport.Strength.Verbinding.Sub" => "I prefer working together",
        "LeerlingPassport.Strength.Doelen.Title" => "Goals",
        "LeerlingPassport.Strength.Doelen.Sub" => "I like a clear goal",
        "LeerlingPassport.Strength.Impact.Title" => "Making a difference",
        "LeerlingPassport.Strength.Impact.Sub" => "I want to mean something to others",
        "LeerlingPassport.Strength.Betrouwbaar.Title" => "Reliable",
        "LeerlingPassport.Strength.Betrouwbaar.Sub" => "You can count on me to keep promises",
        "LeerlingDroom.HaveTitle" => "What you already have",
        "LeerlingDroom.NeedTitle" => "What do you still need?",
        "LeerlingPassport.Footer.PageLabel" => "page 1/1",
        "LeerlingPassport.Discover.dierenarts.1" => "What does a day as a vet look like?",
        "LeerlingPassport.Discover.dierenarts.2" => "Which subjects fit biology in secondary school?",
        "LeerlingPassport.Discover.dierenarts.3" => "Am I also good at making things with my hands?",
        "LeerlingPassport.Discover.kok.1" => "What does a chef do in a kitchen every day?",
        "LeerlingPassport.Discover.kok.2" => "Which subjects help with cooking and hospitality?",
        "LeerlingPassport.Discover.kok.3" => "Do I like working with my hands and with people?",
        "LeerlingPassport.Discover.Letter.R.1" => "What would you like to work on with your hands?",
        "LeerlingPassport.Discover.Letter.R.2" => "Which technical challenge seems interesting to you?",
        "LeerlingPassport.Discover.Letter.R.3" => "Which job would you rather do outdoors or with tools?",
        "LeerlingPassport.Discover.Letter.I.1" => "Which question would you like to investigate?",
        "LeerlingPassport.Discover.Letter.I.2" => "Which experiment or research task did you enjoy?",
        "LeerlingPassport.Discover.Letter.I.3" => "Which subject gives you the most “knowing how it works”?",
        "LeerlingPassport.Discover.Letter.A.1" => "Which subject do you enjoy most for making or inventing something?",
        "LeerlingPassport.Discover.Letter.A.2" => "Where would you like to create something beautiful or new?",
        "LeerlingPassport.Discover.Letter.A.3" => "Which job fits drawing, performing or creating?",
        "LeerlingPassport.Discover.Letter.S.1" => "In which job do you help others the most?",
        "LeerlingPassport.Discover.Letter.S.2" => "When do you feel most useful?",
        "LeerlingPassport.Discover.Letter.S.3" => "Which outing or internship fits care or animals?",
        "LeerlingPassport.Discover.Letter.E.1" => "What would you like to organise at school or home?",
        "LeerlingPassport.Discover.Letter.E.2" => "In which job can you lead or decide?",
        "LeerlingPassport.Discover.Letter.E.3" => "Which internship shows you how entrepreneurship works?",
        "LeerlingPassport.Discover.Letter.C.1" => "Which tasks do you prefer to do neatly and in order?",
        "LeerlingPassport.Discover.Letter.C.2" => "Which job fits precise work with numbers or rules?",
        "LeerlingPassport.Discover.Letter.C.3" => "Where do you help others by planning well?",
        "LeerlingPassport.G78.Cover.Title" => "This is you",
        "LeerlingPassport.G78.Cover.Kicker" => "MY LOBSY PASSPORT",
        "LeerlingPassport.G78.Cover.Intro" =>
            "This passport shows what you told us yourself. Do you recognise yourself? Talk about it, at school and at home. Texts that quote your answers are in Dutch, the language of the questions.",
        "LeerlingPassport.G78.Cover.About" => "About this passport",
        "LeerlingPassport.G78.Cover.Meta.Code" => "Pupil code",
        "LeerlingPassport.G78.Cover.Meta.Groep" => "Group",
        "LeerlingPassport.G78.Cover.Meta.Datum" => "Date",
        "LeerlingPassport.G78.Cover.Meta.Naam" => "Name",
        "LeerlingPassport.G78.Meta.CodeLabel" => "Pupil code",
        "LeerlingPassport.G78.Toc.Title" => "In this passport",
        "LeerlingPassport.G78.Page.Energy" => "What gives you energy",
        "LeerlingPassport.G78.Page.Energy.Kicker" => "YOUR INTERESTS",
        "LeerlingPassport.G78.Page.Energy.Intro" => "Some things make you happy and keep you going. These interests stand out most in your answers.",
        "LeerlingPassport.G78.Page.Energy.Flat" => "You like many different things about equally. That means you are still exploring widely.",
        "LeerlingPassport.G78.Page.Subjects" => "What I like and find important",
        "LeerlingPassport.G78.Page.Subjects.Kicker" => "SUBJECTS AND FREE TIME",
        "LeerlingPassport.G78.Col.Leuk" => "Fun",
        "LeerlingPassport.G78.Col.Belangrijk" => "Important",
        "LeerlingPassport.G78.Col.Liever" => "Rather not",
        "LeerlingPassport.G78.Col.OpSchool" => "At school",
        "LeerlingPassport.G78.Col.VrijeTijd" => "In your free time",
        "LeerlingPassport.G78.Page.Personality" => "What you are like",
        "LeerlingPassport.G78.Page.Personality.Kicker" => "YOUR CHARACTER",
        "LeerlingPassport.G78.Page.Personality.Intro" =>
            "The dot shows what you chose most often. Neither side is better than the other.",
        "LeerlingPassport.G78.Scale.Answers" => "From your answers:",
        "LeerlingPassport.G78.Skills.Other" => "You also show this",
        "LeerlingPassport.G78.Page.Competencies" => "Your skills",
        "LeerlingPassport.G78.Page.Competencies.Kicker" => "WHAT YOU SHOW",
        "LeerlingPassport.G78.Page.Competencies.Intro" =>
            "A skill is something you do, and something you can learn. Here you read what you often show already and where you can still grow.",
        "LeerlingPassport.G78.Competency.WhatIs" => "What is this?",
        "LeerlingPassport.G78.Competency.YourAnswers" => "You chose this yourself",
        "LeerlingPassport.G78.Strengths.Title" => "Your strengths",
        "LeerlingPassport.G78.Strengths.Relative" => "You show this most often",
        "LeerlingPassport.G78.Growth.Title" => "Where you can still grow",
        "LeerlingPassport.G78.Riasec.Title" => "How you divided your choices",
        "LeerlingPassport.G78.Riasec.Sub" => "The longer the bar, the more often you chose this kind of thing.",
        "LeerlingPassport.G78.Riasec.R" => "Making & building",
        "LeerlingPassport.G78.Riasec.I" => "Finding out",
        "LeerlingPassport.G78.Riasec.A" => "Being creative",
        "LeerlingPassport.G78.Riasec.S" => "Helping",
        "LeerlingPassport.G78.Riasec.E" => "Leading",
        "LeerlingPassport.G78.Riasec.C" => "Organising",
        "LeerlingPassport.G78.Riasec.Pending" => "Not known yet. First finish the questions about what gives you energy.",
        "LeerlingPassport.G78.Beroep.Title" => "Kinds of work that fit you",
        "LeerlingPassport.G78.Beroep.TitleOpen" => "Kinds of work to discover",
        "LeerlingPassport.G78.Beroep.Sub" => "Each with a reason from your own answers.",
        "LeerlingPassport.G78.Page.Jobs" => "Jobs to take a look at",
        "LeerlingPassport.G78.Page.Jobs.Kicker" => "INSPIRATION FOR LATER",
        "LeerlingPassport.G78.Page.Jobs.Intro" => "These are ideas, not fixed choices. See what someone does on a working day and whether it suits you.",
        "LeerlingPassport.G78.Jobs.Title" => "4 jobs that fit you",
        "LeerlingPassport.G78.Jobs.TitleOpen" => "Jobs to discover",
        "LeerlingPassport.G78.Jobs.TitleFew" => "Jobs that fit you",
        "LeerlingPassport.G78.Jobs.WhatYouDo" => "What you often do",
        "LeerlingPassport.G78.Page.Home" => "Where you feel at home",
        "LeerlingPassport.G78.Page.Home.Kicker" => "PLACE AND VALUES",
        "LeerlingPassport.G78.Home.Place" => "Which place suits you",
        "LeerlingPassport.G78.Home.Values" => "What you find important",
        "LeerlingPassport.G78.Dream.Heading" => "My dream job: {0}",
        "LeerlingPassport.G78.Dream.Sub" => "This is one possible route. There are always many paths.",
        "LeerlingPassport.G78.Dream.Question" => "What appeals to you most in this work? Do you know someone who does it?",
        "LeerlingPassport.G78.Talk.Heading" => "To talk about",
        "LeerlingPassport.G78.Talk.School" => "For school",
        "LeerlingPassport.G78.Talk.Home" => "For home, with your parents or carers",
        "LeerlingPassport.G78.Route.Now" => "now",
        "LeerlingPassport.G78.Route.Goal" => "goal",
        "LeerlingPassport.G78.Page.Usage" => "How does your Lobsy Passport work?",
        "LeerlingPassport.G78.Page.Usage.Kicker" => "GOOD TO KNOW",
        "LeerlingPassport.G78.About.Moment.Title" => "This is how it is now",
        "LeerlingPassport.G78.About.Moment" =>
            "This passport shows what you filled in now. You are still growing, and what you like and do well can change. So it may look different a year from now.",
        "LeerlingPassport.G78.About.Talk.Title" => "The start of a conversation",
        "LeerlingPassport.G78.About.Talk" =>
            "This passport helps you talk about what you like, what you already show often and what you still want to learn. It is not a grade and it is not fixed. Is something not right? Just say so.",
        "LeerlingPassport.G78.About.NoTest.Title" => "Not a test and not advice",
        "LeerlingPassport.G78.About.NoTest" =>
            "This is not a test by a psychologist and not school advice. The questions have not been officially approved. Nobody may decide something about you with this passport alone.",
        "LeerlingPassport.G78.About.Own.Title" => "From your own answers",
        "LeerlingPassport.G78.About.Own" =>
            "What it says about you comes from the answers you gave. Lobsy does not make up hobbies or talents. Are your answers close together? Then we say so honestly.",
        "LeerlingPassport.G78.Usage.Parents.Tag" => "FOR PARENTS AND CARERS",
        "LeerlingPassport.G78.Usage.Parents.Heading" => "A good talk at home",
        "LeerlingPassport.G78.Usage.Teachers.Tag" => "FOR THE TEACHER",
        "LeerlingPassport.G78.Usage.Teachers.Heading" => "Using it in class",
        "LeerlingPassport.G78.Write.Student" => "What I want to say myself",
        "LeerlingPassport.G78.Write.Student.Sub" => "For the pupil: this is right, this is not right, or this is what I want to add",
        "LeerlingPassport.G78.Write.Parent" => "This is what I recognise in you",
        "LeerlingPassport.G78.Write.Parent.Sub" => "For the parent or carer",
        "LeerlingPassport.G78.Write.Together" => "Our agreements",
        "LeerlingPassport.G78.Write.Together.Sub" => "What are we going to do or explore? For example an open day or a talk with someone who does this work.",
        "LeerlingPassport.G78.Jobs.StaffMatchPercent" => "About {0}% fits them",
        "LeerlingPassport.G78.Usage.Parent.1" =>
            "Read it together. Let your child say what they recognise and what not.",
        "LeerlingPassport.G78.Usage.Parent.2" =>
            "Pick one thing to explore together, for example a short video about a job.",
        "LeerlingPassport.G78.Usage.Teacher.1" =>
            "Use it to prepare for a talk about secondary school.",
        "LeerlingPassport.G78.Usage.Teacher.2" =>
            "Start with the story on the front page: do you recognise this?",
        "LeerlingPassport.G78.Footer.Page" => "page",
        "LeerlingPassport.G78.Footer.PageOf" => "of",
        _ when key.StartsWith("LeerlingPassport.Tip.", StringComparison.Ordinal) && EnTips.TryGetValue(key, out var tip) => tip,
        _ => nl
    };

    private static readonly Dictionary<string, string> EnTips = new(StringComparer.Ordinal)
    {
        ["LeerlingPassport.Tip.Letter.R.1"] =
            "Look together at something you made or fixed with your hands. What did you enjoy most?",
        ["LeerlingPassport.Tip.Letter.I.1"] =
            "Pick a topic you are curious about and look up one fact together. No test, just exploring.",
        ["LeerlingPassport.Tip.Letter.A.1"] =
            "Draw or make something small at home and say why you chose it. It does not have to be perfect.",
        ["LeerlingPassport.Tip.Letter.S.1"] =
            "Talk at home about times you helped someone. What did you do exactly?",
        ["LeerlingPassport.Tip.Letter.E.1"] =
            "Think of a mini plan together: what would you organise at school or home? Who helps?",
        ["LeerlingPassport.Tip.Letter.C.1"] =
            "Sort something messy (books, stuff) and say what you like about working neatly.",
        ["LeerlingPassport.Tip.dierenarts.1"] =
            "Visit a petting zoo or animal shelter together and ask what the carers do.",
        ["LeerlingPassport.Tip.dierenarts.2"] =
            "Ask what they liked most. There is no right or wrong answer.",
        ["LeerlingPassport.Tip.Generic.2"] = "There is no right or wrong answer; it is about exploring.",
    };

    public static IReadOnlyList<string> HomeClassTips(string? dreamJobKey, char riasecLetter, string language)
    {
        if (!PupilVerhaalLocalized.IsEnglish(language))
        {
            return PupilPassportCopy.HomeClassTips(dreamJobKey, riasecLetter);
        }

        if (!string.IsNullOrWhiteSpace(dreamJobKey)
            && EnTips.TryGetValue($"LeerlingPassport.Tip.{dreamJobKey}.1", out var t1))
        {
            var tips = new List<string> { t1 };
            if (EnTips.TryGetValue($"LeerlingPassport.Tip.{dreamJobKey}.2", out var t2))
            {
                tips.Add(t2);
            }

            return tips;
        }

        var letterKey = $"LeerlingPassport.Tip.Letter.{riasecLetter}.1";
        return EnTips.TryGetValue(letterKey, out var letterTip)
            ? [letterTip, EnTips["LeerlingPassport.Tip.Generic.2"]]
            : PupilPassportCopy.HomeClassTips(dreamJobKey, riasecLetter);
    }

    public static IReadOnlyList<string> DiscoveryQuestions(string? dreamJobKey, string? hollandCode, string language)
    {
        if (!PupilVerhaalLocalized.IsEnglish(language))
        {
            return PupilPassportCopy.DiscoveryQuestions(dreamJobKey, hollandCode);
        }

        if (!string.IsNullOrWhiteSpace(dreamJobKey)
            && !string.Equals(dreamJobKey, PupilDreamJobFit.UndecidedKey, StringComparison.OrdinalIgnoreCase))
        {
            var list = new List<string>();
            for (var i = 1; i <= 3; i++)
            {
                var key = $"LeerlingPassport.Discover.{dreamJobKey}.{i}";
                var q = Get(key, language);
                if (!string.Equals(q, PupilPassportCopy.Get(key), StringComparison.Ordinal) || i == 1)
                {
                    list.Add(q);
                }
            }

            if (list.Count >= 2)
            {
                return list;
            }
        }

        var letter = string.IsNullOrWhiteSpace(hollandCode) ? 'S' : char.ToUpperInvariant(hollandCode[0]);
        return
        [
            Get($"LeerlingPassport.Discover.Letter.{letter}.1", language),
            Get($"LeerlingPassport.Discover.Letter.{letter}.2", language),
            Get($"LeerlingPassport.Discover.Letter.{letter}.3", language)
        ];
    }

    public static string JobTitle(string jobKey, string language)
    {
        var catalog = DreamJobCatalog.All.FirstOrDefault(j =>
            string.Equals(j.Key, jobKey, StringComparison.OrdinalIgnoreCase));
        if (catalog is null)
        {
            return PupilRiasecJobIdeas.TitleFor(jobKey);
        }

        if (!PupilVerhaalLocalized.IsEnglish(language))
        {
            return catalog.TitleNl;
        }

        return EnJobTitles.TryGetValue(jobKey, out var en) ? en : catalog.TitleNl;
    }

    public static string JobDomain(string jobKey, string language)
    {
        var letter = PupilPassportCopy.JobRiasecLetter(jobKey);
        return Get($"LeerlingPassport.Card.Domain.{letter}", language);
    }

    /// <summary>Route step headline for web/PDF (e.g. groep 8 → Group 8 in EN).</summary>
    public static string RouteStepTitle(string title, string language)
    {
        if (!PupilVerhaalLocalized.IsEnglish(language))
        {
            return title;
        }

        if (title.Contains("groep 8", StringComparison.OrdinalIgnoreCase))
        {
            return "Group 8";
        }

        if (title.Contains("groep 7", StringComparison.OrdinalIgnoreCase))
        {
            return "Group 7";
        }

        if (title.Contains("Diergeneeskunde", StringComparison.Ordinal))
        {
            return "Study";
        }

        if (title.Contains("havo", StringComparison.OrdinalIgnoreCase)
            || title.Contains("vwo", StringComparison.OrdinalIgnoreCase))
        {
            return "Havo/vwo";
        }

        return title;
    }

    public static string JobBlurb(string jobKey, PupilQuestionSet set, string language)
    {
        if (!PupilVerhaalLocalized.IsEnglish(language))
        {
            return PupilPassportCopy.JobBlurb(jobKey, set);
        }

        return Get(set == PupilQuestionSet.Groep78
            ? "LeerlingPassport.Card.Blurb.Generic.G78"
            : "LeerlingPassport.Card.Blurb.Generic.Vo", language);
    }

    private static readonly Dictionary<string, string> EnJobTitles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["elektricien"] = "Electrician",
        ["programmeur"] = "Programmer",
        ["ingenieur"] = "Engineer",
        ["kok"] = "Chef",
        ["dierenarts"] = "Vet",
        ["leraar"] = "Teacher",
        ["politie"] = "Police officer",
        ["brandweer"] = "Firefighter",
        ["verpleegkundige"] = "Nurse",
    };
}
