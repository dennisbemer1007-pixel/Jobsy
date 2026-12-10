namespace Jobsy.Core.Scholen.Matching;

/// <summary>Option A weights (Dennis 2026-11-01): RIASEC + vakken + overige tests.</summary>
public static class PupilCareerMatchWeights
{
    public const double Riasec = 0.45;
    public const double Vakken = 0.25;
    public const double Overige = 0.30;

    /// <summary>G78 pupil matching (scholen review 2026-12): 55/25/20.</summary>
    public const double G78Riasec = 0.55;
    public const double G78Vakken = 0.25;
    public const double G78Overige = 0.20;

    public const double G78ChipNeutral = 0.40;
    public const double G78ChipOneMatch = 0.75;
    public const double G78ChipTwoOrMore = 1.00;

    public const double MboBeroepentest = 0.15;
    public const double MboCompetentie = 0.10;
    public const double MboWerkwaarden = 0.05;

    public const double DefaultMinMatch = 0.70;
    public const int MaxSuggestions = 5;
    public const int MaxPerGroup = 2;

    public const double NeutralSubjectFit = 0.5;
}
