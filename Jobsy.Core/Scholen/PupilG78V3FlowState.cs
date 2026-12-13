using System.Text.Json;

namespace Jobsy.Core.Scholen;

/// <summary>Pupil offer/review state before and during g78-3 soft-signal handling.</summary>
public static class PupilG78V3FlowState
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public sealed record Model(
        bool PendingOffer,
        bool ReviewOffered,
        bool ReviewActive,
        bool ReviewDone,
        bool ReviewSkipped,
        IReadOnlyList<int> FlaggedGlobalIndices,
        IReadOnlyList<int> ReviewVisitedIndices,
        string? FlagsJson,
        bool ResultBuildFailed = false);

    public static Model Empty { get; } = new(false, false, false, false, false, [], [], null, false);

    public static Model Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Empty;
        }

        try
        {
            var m = JsonSerializer.Deserialize<Model>(json, JsonOptions);
            return m ?? Empty;
        }
        catch
        {
            return Empty;
        }
    }

    public static string Serialize(Model model) => JsonSerializer.Serialize(model, JsonOptions);

    public static bool IsG78V3(string? scoringVersion)
        => string.Equals(scoringVersion, PupilG78ScoringVersions.V3, StringComparison.Ordinal);
}
