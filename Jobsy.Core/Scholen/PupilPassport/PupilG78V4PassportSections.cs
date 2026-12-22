using Jobsy.Core.Entities.Scholen;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Core.Scholen.PupilPassport;

/// <summary>g78-4 content for the existing passport sections (web and PDF); the layout stays the same.</summary>
public sealed record PupilG78V4PassportSections(
    IReadOnlyList<PupilPassportStrength> Strengths,
    IReadOnlyList<(string Label, string Why)> Growth,
    IReadOnlyList<PupilPassportCultureSlider> WorkEnvironment,
    IReadOnlyList<PupilG78BeroepssoortCard> Sectors,
    string SectorsTitle,
    IReadOnlyList<PupilPassportRiasecBar> Interests,
    string InterestsSubtitle)
{
    public static PupilG78V4PassportSections Build(PupilResult result, PupilProgress? progress, string language)
    {
        var profile = PupilG78V4Profile.From(result, progress);
        var report = PupilG78V4Report.Build(profile);
        var english = PupilVerhaalLocalized.IsEnglish(language);
        return new PupilG78V4PassportSections(
            report.StrengthCards.Select(c => new PupilPassportStrength(c.Title, "", IconFor(c.Code))).ToList(),
            report.GrowthCards.Select(c => (c.Title, c.Text)).ToList(),
            D.Environment
                .Where(d => profile.Mean(d) is not null)
                .Select(d => new PupilPassportCultureSlider(
                    SliderLabel(d, english),
                    PupilG78V4Profile.IndexFromMean(profile.Mean(d)!.Value)))
                .ToList(),
            PupilG78V4Career.TopSectors(profile)
                .Select((s, i) => new PupilG78BeroepssoortCard(
                    i + 1,
                    s.Key,
                    PupilG78BeroepssoortCatalog.Title(s.Key, english),
                    s.Reason))
                .ToList(),
            english ? "Kinds of work to discover" : "Soorten werk om te ontdekken",
            Riasec(profile, language),
            english ? "How much you like these things" : "Hoe leuk jij deze dingen vindt");
    }

    /// <summary>Most liked first. The line under a bar is the pupil's own answer, never a general description of the letter.</summary>
    private static List<PupilPassportRiasecBar> Riasec(PupilG78V4Profile profile, string language)
        => D.Interests
            .Where(d => profile.Mean(d) is not null)
            .OrderByDescending(d => profile.Mean(d))
            .Select(d => new PupilPassportRiasecBar(
                D.LetterOf(d).ToString(),
                PupilPassportLocalizedCopy.Get($"LeerlingPassport.G78.Riasec.{D.LetterOf(d)}", language),
                PupilG78V4Profile.IndexFromMean(profile.Mean(d)!.Value),
                PupilG78V4Evidence.InterestSentence(profile, d)))
            .ToList();

    /// <summary>The PDF reads the two ends of the slider from "links of rechts".</summary>
    private static string SliderLabel(string dimension, bool english) => dimension switch
    {
        D.EnvSamenVsAlleen => english ? "Together or independent" : "Samen of zelfstandig",
        D.EnvStructuurVsVrijheid => english ? "Structure or freedom" : "Structuur of vrijheid",
        D.EnvRustVsDynamiek => english ? "Calm or lively" : "Rust of dynamiek",
        _ => english ? "Meaning or results" : "Betekenis of resultaat",
    };

    private static string IconFor(string competency) => competency switch
    {
        D.PlannenEnOrganiseren => "target",
        D.Communiceren => "users",
        D.Doorzetten => "flag",
        D.ProblemenOplossen => "bulb",
        D.CreatiefDenken => "spark",
        _ => "hands",
    };
}
