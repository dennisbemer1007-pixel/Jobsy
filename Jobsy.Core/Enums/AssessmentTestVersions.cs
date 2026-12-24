namespace Jobsy.Core.Enums;

/// <summary>
/// Quick-Scan question-set version stored on candidate rows and research exports.
/// Results keep the items and scoring of the version they were made with, forever.
/// New rows start on <see cref="V4"/> while <c>TestsV2Enabled</c> is on.
/// </summary>
public static class AssessmentTestVersions
{
    public const int V1 = 1;

    /// <summary>Legacy extended v2 banks (40/48/48/40).</summary>
    public const int V2 = 2;

    /// <summary>Owner-tier free Quick-Scan: 25 v2 items per instrument (see QuickScanFreeTierV3).</summary>
    public const int V3 = 3;

    /// <summary>Five separate modules (see AssessmentModuleCatalog): personality is no longer scored as competence.</summary>
    public const int V4 = 4;

    public static int Normalize(int? version) => version switch
    {
        V4 => V4,
        V3 => V3,
        V2 => V2,
        _ => V1
    };

    /// <summary>Uses v2 item keys/translations (v2 full bank or v3 subset).</summary>
    public static bool UsesV2ItemBank(int version) => Normalize(version) is V2 or V3;

    /// <summary>Scored with the separate modules instead of the older combined scans.</summary>
    public static bool UsesModules(int version) => Normalize(version) == V4;

    /// <summary>
    /// Whether a finished free test is from before the separate modules. The paid test marks the free row completed
    /// even when the free test was never done; such a row has no answers and the default version.
    /// </summary>
    public static bool HasOlderResult(int version, int answeredCount)
        => answeredCount > 0 && !UsesModules(version);

    /// <summary>Version for a row that does not exist yet.</summary>
    public static int ForNew(bool testsV2Enabled) => testsV2Enabled ? V4 : V1;

    /// <summary>The stored version when there is one, otherwise the version a new row will get.</summary>
    public static int Resolve(int? stored, bool testsV2Enabled)
        => stored is > 0 ? Normalize(stored.Value) : ForNew(testsV2Enabled);

    public static bool IsFreeTier25(int version) => Normalize(version) == V3;

    /// <summary>Extended v2 bank (pre-tier pilot rows).</summary>
    public static bool IsLegacyExtendedV2(int version) => Normalize(version) == V2;

    public static string Label(int version) => Normalize(version) switch
    {
        V4 => "v4",
        V3 => "v3",
        V2 => "v2",
        _ => "v1"
    };
}
