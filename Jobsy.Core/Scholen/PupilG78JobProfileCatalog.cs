using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>
/// What a job has in common with groep 7/8 answers. Only used to pick which of the pupil's own answers
/// explains a job; ranking stays in <see cref="PupilG78CareerScoring"/>.
/// </summary>
/// <param name="Letters">RIASEC letters, most characteristic first.</param>
/// <param name="Pill">Short category label on the photo.</param>
/// <param name="Answers">g78-3 answers that clearly relate to the work, as item id plus chosen side ("9225B").</param>
public sealed record PupilG78JobProfile(
    string JobKey,
    string Letters,
    string Pill,
    IReadOnlyList<string> Answers,
    IReadOnlyList<string> Likes,
    IReadOnlyList<string> Subjects,
    IReadOnlyList<string> Competencies);

public static class PupilG78JobProfileCatalog
{
    private const string Samen = CompetencyTestCatalog.Samenwerken;
    private const string Plannen = CompetencyTestCatalog.Resultaatgerichtheid;
    private const string Doorzetten = CompetencyTestCatalog.Stressbestendigheid;
    private const string Creatief = CompetencyTestCatalog.Innovatie;
    private const string Praten = CompetencyTestCatalog.Extraversie;

    private const string Techniek = "Techniek & maken";
    private const string Dieren = "Dieren & natuur";
    private const string Uitleg = "Uitleggen & regelen";
    private const string Zorg = "Mensen & zorg";
    private const string Onderzoek = "Onderzoek & wetenschap";
    private const string Ontwerp = "Creatief & ontwerpen";
    private const string Podium = "Muziek & podium";
    private const string Taal = "Taal & verhalen";
    private const string Buiten = "Buiten & groen";
    private const string Sport = "Sport & bewegen";
    private const string Regelen = "Regelen & ondernemen";
    private const string Cijfers = "Cijfers & overzicht";
    private const string Digitaal = "Computers & media";
    private const string Veilig = "Veiligheid & hulp";
    private const string Eten = "Koken & bakken";
    private const string Reizen = "Reizen & vliegen";

    private static readonly Dictionary<string, PupilG78JobProfile> ByKey = Build()
        .ToDictionary(p => p.JobKey, StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyCollection<PupilG78JobProfile> All => ByKey.Values;

    public static PupilG78JobProfile? TryGet(string? jobKey)
        => !string.IsNullOrWhiteSpace(jobKey) && ByKey.TryGetValue(jobKey, out var p) ? p : null;

    private static IEnumerable<PupilG78JobProfile> Build() =>
    [
        P("automonteur", "RI", Techniek, "9225B 9068A 9019B 9229B", "autos techniek fietsen-repareren", "natuur-techniek", Doorzetten, Plannen),
        P("timmerman", "RA", Techniek, "9219B 9221B 9224A 9220A 9218A 9019B", "bouwen techniek", "handvaardigheid natuur-techniek", Plannen, Doorzetten),
        P("elektricien", "RI", Techniek, "9223B 9225B 9019B 9229B 9068A", "techniek", "natuur-techniek", Plannen, Doorzetten),
        P("installateur", "RI", Techniek, "9223B 9225B 9019B 9229B", "techniek", "natuur-techniek", Plannen, Doorzetten),
        P("loodgieter", "RI", Techniek, "9225B 9220A 9068A 9019B", "techniek", "natuur-techniek", Doorzetten, Plannen),
        P("schilder", "RA", Techniek, "9220B 9019B 9233B", "tekenen", "tekenen handvaardigheid", Plannen, Doorzetten),
        P("bouwkundige", "RI", Techniek, "9221B 9219B 9224A 9019B", "bouwen techniek", "rekenen natuur-techniek", Plannen, Creatief),
        P("ingenieur", "IR", Techniek, "9229B 9228A 9221B 9225B", "techniek bouwen", "natuur-techniek rekenen", Creatief, Doorzetten),
        P("architect", "AR", Ontwerp, "9234A 9233B 9221B 9027B", "bouwen tekenen", "tekenen rekenen", Creatief, Plannen),
        P("grafisch-ontwerper", "AI", Ontwerp, "9234A 9232A 9220B 9226B 9027B", "tekenen computers", "tekenen handvaardigheid", Creatief, Plannen),
        P("fotograaf", "AI", Ontwerp, "9235B 9226B 9233B", "filmpjes tekenen", "tekenen", Creatief, Praten),
        P("contentmaker", "AE", Digitaal, "9235B 9227A 9232A", "filmpjes gamen computers", "taal tekenen", Creatief, Praten),
        P("muzikant", "AE", Podium, "9221A 9067A", "muziek theater", "muziek", Creatief, Doorzetten),
        P("acteur", "AS", Podium, "9067A 9221A 9235B 9227A", "theater dansen filmpjes", "taal muziek", Creatief, Praten),
        P("kok", "AR", Eten, "9027B 9233B", "koken", "handvaardigheid", Creatief, Doorzetten),
        P("bakker", "RA", Eten, "9019B 9065B 9027B", "koken", "handvaardigheid", Plannen, Doorzetten),
        P("kapper", "AS", Ontwerp, "9067A 9233A", "mode", "handvaardigheid tekenen", Praten, Creatief),
        P("dierenverzorger", "SR", Dieren, "9222A 9227B 9219A 9231B", "dieren natuur", "natuur-techniek", Doorzetten, Samen),
        P("dierenarts", "IS", Dieren, "9222A 9227B 9219A 9231B", "dieren natuur", "natuur-techniek", Doorzetten, Plannen),
        P("bioloog", "IR", Dieren, "9227B 9219A 9218B 9065A 9231B", "natuur dieren buiten", "natuur-techniek aardrijkskunde", Creatief, Plannen),
        P("hovenier", "RI", Buiten, "9218A 9218B 9245A 9249B 9065A", "buiten natuur", "natuur-techniek", Doorzetten, Samen),
        P("wetenschapper", "IC", Onderzoek, "9228A 9230A 9226A 9065A 9218B", "natuur puzzels rekenen", "natuur-techniek rekenen", Creatief, Doorzetten),
        P("data-scientist", "IC", Cijfers, "9230B 9241A 9230A 9238B", "rekenen computers puzzels", "rekenen", Creatief, Plannen),
        P("programmeur", "IC", Digitaal, "9229B 9229A 9228A", "programmeren computers gamen techniek", "rekenen natuur-techniek", Creatief, Doorzetten),
        P("ict-medewerker", "IC", Digitaal, "9229B 9223B 9225B 9229A", "computers programmeren", "natuur-techniek rekenen", Doorzetten, Samen),
        P("game-developer", "IA", Digitaal, "9229B 9227A 9234A", "gamen programmeren computers", "rekenen tekenen", Creatief, Doorzetten),
        P("leraar", "SE", Uitleg, "9068B 9238A 9228B 9232B 9237B 9019A 9229A", "kleine-kinderen lezen talen", "taal geschiedenis lezen engels rekenen", Samen, Praten),
        P("pedagogisch-medewerker", "SA", Zorg, "9232B 9239B 9228B 9237B 9236A", "kleine-kinderen", "handvaardigheid muziek", Samen, Praten),
        P("verpleegkundige", "SI", Zorg, "9236A 9239B 9244B 9247B 9006A", "kleine-kinderen", "natuur-techniek", Samen, Doorzetten),
        P("verzorgende-ig", "SR", Zorg, "9247B 9236A 9244B 9006A", "kleine-kinderen", "natuur-techniek", Samen, Doorzetten),
        P("arts", "IS", Zorg, "9228A 9244B 9236A", "", "natuur-techniek rekenen", Doorzetten, Plannen),
        P("doktersassistent", "SC", Zorg, "9244B 9236A 9239B 9230B", "", "natuur-techniek taal", Plannen, Samen),
        P("tandarts", "IS", Zorg, "9244B 9228A 9236A", "", "natuur-techniek", Plannen, Doorzetten),
        P("verloskundige", "SI", Zorg, "9244B 9236A 9239B", "kleine-kinderen", "natuur-techniek", Doorzetten, Samen),
        P("apotheker", "IC", Zorg, "9228A 9244B 9230B", "", "natuur-techniek rekenen", Plannen, Samen),
        P("psycholoog", "SI", Zorg, "9236A 9061A 9011A 9244B", "", "taal", Praten, Samen),
        P("fysiotherapeut", "SI", Zorg, "9236A 9244B 9006A", "sport", "gym natuur-techniek", Samen, Doorzetten),
        P("personal-trainer", "SE", Sport, "9236A 9236B 9245B 9032B", "sport dansen", "gym", Doorzetten, Praten),
        P("profsporter", "ER", Sport, "9245B 9032B 9236B", "sport", "gym", Doorzetten, Samen),
        P("ondernemer", "EC", Regelen, "9065B 9234B 9222B 9066A", "", "rekenen taal", Creatief, Plannen),
        P("verkoper", "ES", Regelen, "9065B 9223A 9241B 9233A", "mode", "rekenen taal", Praten, Samen),
        P("makelaar", "EC", Regelen, "9233A 9065B 9066A", "", "rekenen taal", Praten, Plannen),
        P("marketeer", "EA", Regelen, "9223A 9235B 9066A 9241B", "filmpjes computers", "taal", Creatief, Praten),
        P("evenementenorganisator", "EC", Regelen, "9222B 9067B 9233A 9223A", "muziek theater", "taal", Plannen, Samen),
        P("journalist", "EA", Taal, "9227A 9240A 9240B 9066B 9235B", "lezen talen filmpjes", "taal schrijven geschiedenis lezen", Praten, Creatief),
        P("advocaat", "EC", Taal, "9235A 9237A 9066A", "lezen", "taal geschiedenis lezen", Praten, Plannen),
        P("rechter", "EC", Taal, "9238A 9237A 9061A", "lezen", "taal geschiedenis lezen", Plannen, Praten),
        P("notaris", "CE", Cijfers, "9241A 9240B 9230B", "lezen", "taal rekenen", Plannen, Praten),
        P("accountant", "CI", Cijfers, "9225A 9241A 9238B 9230B", "rekenen puzzels", "rekenen", Plannen, Doorzetten),
        P("logistiek-medewerker", "CR", Cijfers, "9224B 9239A 9225A 9231A", "autos", "rekenen", Plannen, Samen),
        P("politie", "ES", Veilig, "9239B 9236B 9222B 9061A", "sport", "gym", Doorzetten, Praten),
        P("brandweer", "RS", Veilig, "9239B 9225B 9019B 9063A", "sport buiten techniek", "gym natuur-techniek", Doorzetten, Samen),
        P("beveiliger", "CS", Veilig, "9239A 9239B 9225A", "sport", "gym", Doorzetten, Praten),
        P("militair", "RE", Veilig, "9236B 9221B 9245B", "sport buiten", "gym aardrijkskunde", Doorzetten, Samen),
        P("piloot", "RI", Reizen, "9229B 9230A 9226A", "reizen techniek", "aardrijkskunde engels rekenen natuur-techniek", Doorzetten, Plannen),
        P("astronaut", "IR", Reizen, "9226A 9228A 9229B 9226B", "reizen techniek", "natuur-techniek rekenen", Doorzetten, Creatief),
        P("cabinepersoneel", "SE", Reizen, "9233A 9239B 9236A", "reizen talen", "engels aardrijkskunde", Praten, Samen),
        P("horecamedewerker", "SE", Eten, "9233A 9065B 9236A", "koken", "engels", Praten, Samen),
    ];

    private static PupilG78JobProfile P(
        string key,
        string letters,
        string pill,
        string answers,
        string likes,
        string subjects,
        params string[] competencies)
        => new(key, letters, pill, Split(answers), Split(likes), Split(subjects), competencies);

    private static string[] Split(string list)
        => list.Split(' ', StringSplitOptions.RemoveEmptyEntries);
}

/// <summary>Which answers explain a <see cref="PupilG78BeroepssoortCatalog"/> cluster.</summary>
public sealed record PupilG78SectorProfile(
    string Key,
    string Letters,
    IReadOnlyList<string> Answers,
    IReadOnlyList<string> Likes,
    IReadOnlyList<string> Subjects);

public static class PupilG78SectorProfileCatalog
{
    public static readonly IReadOnlyList<PupilG78SectorProfile> All =
    [
        S("techniek-maken", "R", "9225B 9221B 9219B 9068A 9224A 9220A 9223B 9019B 9229B", "techniek bouwen autos fietsen-repareren", "natuur-techniek handvaardigheid"),
        S("exact-wetenschap", "I", "9228A 9229B 9226A 9230A 9065A 9218B", "puzzels rekenen natuur", "natuur-techniek rekenen"),
        S("creatief-design", "A", "9234A 9232A 9220B 9226B 9233B 9067A 9221A 9027B", "tekenen mode muziek dansen koken", "tekenen handvaardigheid muziek"),
        S("taal-verhalen", "A", "9227A 9240A 9232B 9237B 9240B 9235A", "lezen talen theater", "taal lezen schrijven engels geschiedenis"),
        S("zorg-mensen", "S", "9236A 9239B 9247B 9244B 9232B 9228B 9019A 9068B 9237B", "kleine-kinderen", ""),
        S("natuur-buiten", "", "9218A 9065A 9249B 9245A 9218B 9227B 9219A 9250A", "buiten natuur", "aardrijkskunde natuur-techniek"),
        S("sport-bewegen", "", "9245B 9236B 9202B 9236A", "sport dansen", "gym"),
        S("handel-organiseren", "C", "9225A 9241A 9224B 9239A 9027A 9067B 9238B 9222B", "", "rekenen"),
        S("media-digital", "", "9235B 9229B 9229A 9223B 9234A", "computers programmeren gamen filmpjes", ""),
        S("dieren-leven", "", "9222A 9227B 9219A 9231B 9218B", "dieren natuur", "natuur-techniek"),
        S("veiligheid-hulp", "", "9239B 9236A 9006A 9061A 9244B", "sport", "gym"),
        S("ondernemen-leiden", "E", "9234B 9222B 9065B 9066A 9223A 9236B 9237A 9240A 9235A 9241B", "", ""),
    ];

    public static PupilG78SectorProfile? TryGet(string key)
        => All.FirstOrDefault(s => string.Equals(s.Key, key, StringComparison.OrdinalIgnoreCase));

    private static PupilG78SectorProfile S(string key, string letters, string answers, string likes, string subjects)
        => new(
            key,
            letters,
            answers.Split(' ', StringSplitOptions.RemoveEmptyEntries),
            likes.Split(' ', StringSplitOptions.RemoveEmptyEntries),
            subjects.Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
