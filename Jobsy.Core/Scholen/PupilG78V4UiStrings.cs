namespace Jobsy.Core.Scholen;

/// <summary>
/// Screen words of g78-4: answer scales, world subtitles and counts. One source for the pupil screens (web),
/// the parent answers PDF and the class form. The question texts live in <see cref="PupilQuestionBankNlStringsG78V4"/>.
/// </summary>
public static class PupilG78V4UiStrings
{
    public static readonly IReadOnlyDictionary<string, string> Nl = Build(
        [
            ("Agreement", "Past dit bij jou?", ["Helemaal niet", "Een beetje niet", "Soms wel, soms niet", "Best wel", "Helemaal wel"]),
            ("Interest", "Hoe leuk vind jij dit?", ["Helemaal niet leuk", "Niet zo leuk", "Wel oké", "Leuk", "Superleuk"]),
            ("Frequency", "Hoe vaak doe jij dit?", ["Bijna nooit", "Af en toe", "Soms", "Vaak", "Bijna altijd"]),
            ("Preference", "Wat past het best bij jou?", ["Duidelijk links", "Liever links", "Allebei even fijn", "Liever rechts", "Duidelijk rechts"]),
        ],
        new()
        {
            ["Leerling.G78V4.Side.Left"] = "Links",
            ["Leerling.G78V4.Side.Right"] = "Rechts",
            ["Leerling.G78V4.ReisSection.koraalrif"] = "Hoe ben jij?",
            ["Leerling.G78V4.ReisSection.schatgrot"] = "Beroepentest",
            ["Leerling.G78V4.ReisSection.vuurtoren"] = "Wat doe je vaak?",
            ["Leerling.G78V4.ReisSection.lagune"] = "Waar voel je je thuis?",
            ["Leerling.World.Lighthouse.Sub.G78V4"] = "Wat doe je vaak?",
            ["Leerling.Welkom.Part.1.Body.G78V4"] = "Hoe je bent: rustig of druk, precies of snel, en wat je doet als iets spannend is.",
            ["Leerling.Welkom.Part.3.Title.G78V4"] = "Wat doe je vaak?",
            ["Leerling.Welkom.Part.3.Body.G78V4"] = "Hoe jij samenwerkt, plant, iets uitlegt, doorzet en problemen oplost.",
            ["Leerling.Welkom.Part.4.Body.G78V4"] = "Op wat voor plek je graag werkt en wat je belangrijk vindt: samen of alleen, rustig of druk.",
            ["Leerling.G78.Island.MetaProgress.G78V4"] = "44 van 80 klaar",
            ["Leerling.G78.Island.JourneyMeta.G78V4"] = "<b>Pauze-eiland</b> · 44 van 80 klaar · even rust · stap {0} van 2",
            ["School.Class.SetNote.G78.Body.G78V4"] = "80 vragen in 4 delen · 1 pauze-eiland · " + PupilSessionDuration.Groep78V3 + ".",
        });

    public static readonly IReadOnlyDictionary<string, string> En = Build(
        [
            ("Agreement", "Does this fit you?", ["Not at all", "Not really", "Sometimes yes, sometimes no", "Quite well", "Completely"]),
            ("Interest", "How much fun does this seem to you?", ["No fun at all", "Not much fun", "Okay", "Fun", "Super fun"]),
            ("Frequency", "How often do you do this?", ["Almost never", "Now and then", "Sometimes", "Often", "Almost always"]),
            ("Preference", "What fits you best?", ["Clearly left", "Rather left", "Both equally", "Rather right", "Clearly right"]),
        ],
        new()
        {
            ["Leerling.G78V4.Side.Left"] = "Left",
            ["Leerling.G78V4.Side.Right"] = "Right",
            ["Leerling.G78V4.ReisSection.koraalrif"] = "What you are like",
            ["Leerling.G78V4.ReisSection.schatgrot"] = "What kind of work you like",
            ["Leerling.G78V4.ReisSection.vuurtoren"] = "What you often do",
            ["Leerling.G78V4.ReisSection.lagune"] = "Where you feel at home",
            ["Leerling.World.Lighthouse.Sub.G78V4"] = "What do you often do?",
            ["Leerling.Welkom.Part.1.Body.G78V4"] = "What you are like: calm or lively, precise or quick, and what you do when something is exciting.",
            ["Leerling.Welkom.Part.3.Title.G78V4"] = "What do you often do?",
            ["Leerling.Welkom.Part.3.Body.G78V4"] = "How you work together, plan, explain, keep going and solve problems.",
            ["Leerling.Welkom.Part.4.Body.G78V4"] = "What kind of place you like to work in and what matters to you: together or alone, calm or busy.",
            ["Leerling.G78.Island.MetaProgress.G78V4"] = "44 of 80 done",
            ["Leerling.G78.Island.JourneyMeta.G78V4"] = "<b>Pause island</b> · 44 of 80 done · short rest · step {0} of 2",
            ["School.Class.SetNote.G78.Body.G78V4"] = "80 questions in 4 parts · 1 pause island · " + PupilSessionDuration.Groep78V3En + ".",
        });

    public static void MergeInto(Dictionary<string, string> target, IReadOnlyDictionary<string, string> strings)
    {
        foreach (var (key, value) in strings)
        {
            target[key] = value;
        }
    }

    private static Dictionary<string, string> Build(
        (string Kind, string Prompt, string[] Answers)[] scales,
        Dictionary<string, string> strings)
    {
        foreach (var (kind, prompt, answers) in scales)
        {
            strings[$"Leerling.G78V4.Scale.{kind}.Prompt"] = prompt;
            for (var i = 0; i < answers.Length; i++)
            {
                strings[$"Leerling.G78V4.Scale.{kind}.{i + 1}"] = answers[i];
            }
        }

        return strings;
    }
}
