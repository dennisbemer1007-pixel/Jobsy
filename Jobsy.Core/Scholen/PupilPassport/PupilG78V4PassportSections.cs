using Jobsy.Core.Entities.Scholen;
using D = Jobsy.Core.Scholen.PupilG78V4Dimensions;

namespace Jobsy.Core.Scholen.PupilPassport;

/// <summary>g78-4 content for the existing passport sections (web and PDF); the layout stays the same.</summary>
public sealed record PupilG78V4PassportSections(
    IReadOnlyList<PupilPassportStrength> Strengths,
    IReadOnlyList<(string Label, string Why)> Growth,
    IReadOnlyList<PupilPassportCultureSlider> WorkEnvironment,
    IReadOnlyList<PupilPassportRiasecBar> Interests,
    string InterestsTitle,
    string InterestsSubtitle)
{
    public static PupilG78V4PassportSections Build(PupilResult result, PupilProgress? progress, string language)
    {
        var profile = PupilG78V4Profile.From(result, progress);
        var report = PupilG78V4Report.Build(profile);
        var english = PupilVerhaalLocalized.IsEnglish(language);
        return new PupilG78V4PassportSections(
            report.StrengthCards.Select(c => new PupilPassportStrength(c.Title, PupilG78V4CompetencyTexts.For(c.Code).WhatIsIt, IconFor(c.Code))).ToList(),
            report.GrowthCards.Select(c => (c.Title, c.Text)).ToList(),
            D.Environment
                .Where(d => profile.Mean(d) is not null)
                .Select(d => new PupilPassportCultureSlider(
                    SliderLabel(d, english),
                    PupilG78V4Profile.IndexFromMean(profile.Mean(d)!.Value)))
                .ToList(),
            Riasec(profile, language),
            english ? "How much you like these things" : "Hoe leuk jij deze dingen vindt",
            english ? "The longer the bar, the more you like it." : "Hoe langer de balk, hoe leuker je het vindt.");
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
        _ when !english => PupilG78V4ScaleTexts.For(dimension).Title,
        D.EnvSamenVsAlleen => "Together or independent",
        D.EnvStructuurVsVrijheid => "Clear rules or freedom",
        D.EnvRustVsDynamiek => "Calm or lively",
        _ => "Meaning or results",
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
