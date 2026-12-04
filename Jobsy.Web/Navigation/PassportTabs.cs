namespace Jobsy.Web.Navigation;

/// <summary>
/// Tab ids for Mijn Paspoort (<c>/candidate/paspoort?tab=</c>).
/// Legacy Kompas / bookmark values map via <see cref="Normalize"/>.
/// </summary>
public static class PassportTabs
{
    public const string Dna = "dna";
    public const string Tests = "tests";
    public const string Fit = "fit";
    public const string Career = "career";
    public const string Proof = "proof";
    public const string References = "references";
    public const string Skills = "skills";
    public const string Data = "data";

    public static readonly string[] All = [Dna, Tests, Fit, Career, Proof, Skills, References, Data];

    public static string Normalize(string? raw)
    {
        var value = (raw ?? "").Trim().TrimStart('#').ToLowerInvariant();
        var slash = value.LastIndexOf('/');
        if (slash >= 0 && slash < value.Length - 1)
        {
            value = value[(slash + 1)..];
        }

        return value switch
        {
            Dna or "wie-ben-ik" or "wie ben ik" or "whoami" or "who-am-i" or "who am i"
                or "mijn-dna" or "mijn dna"
                => Dna,
            Tests or "competenties" or "competences" or "mijn-tests" or "mijn tests"
                => Tests,
            Fit or "functiefit" or "role-fit" or "past-dit" or "past dit bij mij" or "match"
                => Fit,
            Career or "carriere" or "carrière" or "loopbaan"
                => Career,
            Proof or "bewijzen" or "bewijs"
                => Proof,
            References or "referenties" or "referentie"
                => References,
            Skills or "vaardigheden" or "vaardigheid"
                => Skills,
            Data or "gegevens" or "profile" or "profiel" or "mijn-gegevens" or "mijn gegevens"
                => Data,
            _ => Dna
        };
    }

    /// <summary>Tabs the candidate can open. Job-fit stays hidden while employers are off, unless future jobs are on.</summary>
    public static IReadOnlyList<string> Visible(bool employersEnabled)
        => Visible(employersEnabled, futureJobsEnabled: false);

    /// <summary>
    /// Job-fit is hidden while employers are off. The future-jobs flag opens that tab anyway,
    /// so the self-check and the new block stay reachable without turning employers on.
    /// </summary>
    public static IReadOnlyList<string> Visible(bool employersEnabled, bool futureJobsEnabled)
        => Visible(employersEnabled, futureJobsEnabled, referenceVerificationEnabled: false, skillConfirmationEnabled: false);

    public static IReadOnlyList<string> Visible(
        bool employersEnabled,
        bool futureJobsEnabled,
        bool referenceVerificationEnabled)
        => Visible(employersEnabled, futureJobsEnabled, referenceVerificationEnabled, skillConfirmationEnabled: false);

    public static IReadOnlyList<string> Visible(
        bool employersEnabled,
        bool futureJobsEnabled,
        bool referenceVerificationEnabled,
        bool skillConfirmationEnabled)
    {
        var tabs = (employersEnabled || futureJobsEnabled ? All : All.Where(t => t != Fit).ToArray()).ToList();
        if (!referenceVerificationEnabled)
        {
            tabs.Remove(References);
        }

        if (!skillConfirmationEnabled)
        {
            tabs.Remove(Skills);
        }

        return tabs;
    }

    public static string Neighbor(string current, int delta)
        => Neighbor(current, delta, employersEnabled: true);

    public static string Neighbor(string current, int delta, bool employersEnabled)
        => Neighbor(current, delta, employersEnabled, futureJobsEnabled: false);

    public static string Neighbor(string current, int delta, bool employersEnabled, bool futureJobsEnabled)
        => Neighbor(current, delta, employersEnabled, futureJobsEnabled, referenceVerificationEnabled: false, skillConfirmationEnabled: false);

    public static string Neighbor(
        string current,
        int delta,
        bool employersEnabled,
        bool futureJobsEnabled,
        bool referenceVerificationEnabled)
        => Neighbor(current, delta, employersEnabled, futureJobsEnabled, referenceVerificationEnabled, skillConfirmationEnabled: false);

    public static string Neighbor(
        string current,
        int delta,
        bool employersEnabled,
        bool futureJobsEnabled,
        bool referenceVerificationEnabled,
        bool skillConfirmationEnabled)
    {
        var tabs = Visible(employersEnabled, futureJobsEnabled, referenceVerificationEnabled, skillConfirmationEnabled);
        var index = tabs.ToList().IndexOf(Normalize(current));
        if (index < 0)
        {
            index = 0;
        }

        var next = (index + delta) % tabs.Count;
        if (next < 0)
        {
            next += tabs.Count;
        }

        return tabs[next];
    }

    /// <summary>Maps a passport tab to the classic Kompas tab id.</summary>
    public static string ToKompasTab(string passportTab)
        => Normalize(passportTab) switch
        {
            Data => CandidateKompasTabs.Profile,
            Tests => CandidateKompasTabs.Tests,
            Fit => CandidateKompasTabs.Fit,
            _ => CandidateKompasTabs.Dna
        };

    /// <summary>Maps a classic Kompas tab id to a passport tab.</summary>
    public static string FromKompasTab(string? kompasTab)
    {
        var k = CandidateKompasTabs.Normalize(kompasTab);
        return k switch
        {
            CandidateKompasTabs.Profile => Data,
            CandidateKompasTabs.Tests => Tests,
            CandidateKompasTabs.Fit => Fit,
            _ => Dna
        };
    }
}
