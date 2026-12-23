using System.Text.Json.Serialization;
using Jobsy.Core.Reports.Career;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Reports.Culture;

public sealed class CultureDeepReport
{
    public int ReportVersion { get; set; } = CultureDeepReportJson.CurrentReportVersion;
    public DateTime GeneratedAtUtc { get; set; }
    public bool FromOpenAi { get; set; }

    public LocalizedReportText Summary { get; set; } = new();

    /// <summary>6 workplace dimensions. A report from the first culture bank also holds 5 personality facets.</summary>
    public List<DeepDomainScore> Domains { get; set; } = [];

    /// <summary>True for a report from the first culture bank; its texts keep mentioning personality.</summary>
    [JsonIgnore]
    public bool HasPersonalityFacets => Domains.Any(d =>
        CulturePersonalityCatalog.PersonalityFacetCodes.Contains(d.Domain, StringComparer.OrdinalIgnoreCase));

    public List<DeepEmployerFit> Employers { get; set; } = [];
    public List<DeepActionStep> ActionPlan { get; set; } = [];
    public List<string> StrengthKeys { get; set; } = [];
    public List<string> PitfallKeys { get; set; } = [];
    public bool ComparisonAvailable { get; set; }
}

public sealed class DeepEmployerFit
{
    public string OrgTypeKey { get; set; } = "";
    public int MatchPercent { get; set; }
}
