using System.Text.Json;
using Jobsy.Core.Enums;
using Jobsy.Core.Privacy;

namespace Jobsy.Core.Rules;

public static class GratisDnaStorageValidator
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static GratisDnaStoragePayload? TryParseAndValidate(string? json, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            var raw = JsonSerializer.Deserialize<GratisDnaStoragePayload>(json, JsonOptions);
            return raw is null ? null : Validate(raw, utcNow);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static GratisDnaStoragePayload? Validate(GratisDnaStoragePayload raw, DateTime utcNow)
    {
        if (raw.V != GratisDnaStoragePayload.SchemaVersion)
        {
            return null;
        }

        if (raw.ExpiresAtUtc <= utcNow)
        {
            return null;
        }

        if (!string.Equals(raw.AgeBand, GratisDnaStoragePayload.AgeBand16Plus, StringComparison.Ordinal))
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(raw.Consent.Version))
        {
            return null;
        }

        var version = AssessmentTestVersions.Normalize(raw.TestVersion);
        var competency = FilterAnswers(raw.Answers.Competency, AssessmentKind.Competence, version);
        var career = FilterAnswers(raw.Answers.Career, AssessmentKind.Career, version);
        var culture = FilterAnswers(raw.Answers.Culture, AssessmentKind.Culture, version);
        var values = FilterAnswers(raw.Answers.Values, AssessmentKind.Values, version);

        return new GratisDnaStoragePayload
        {
            V = raw.V,
            CreatedAtUtc = raw.CreatedAtUtc,
            ExpiresAtUtc = raw.ExpiresAtUtc,
            Consent = raw.Consent,
            AgeBand = raw.AgeBand,
            TestVersion = version,
            Answers = new GratisDnaStoredAnswers
            {
                Competency = competency,
                Career = career,
                Culture = culture,
                Values = values
            }
        };
    }

    /// <summary>True when stored consent matches the current profiling consent version.</summary>
    public static bool StoredConsentMatchesCurrent(GratisDnaStoragePayload stored)
        => string.Equals(
            stored.Consent.Version,
            PrivacyConstants.CandidateProfilingConsentVersion,
            StringComparison.Ordinal);

    private static Dictionary<int, int> FilterAnswers(
        IReadOnlyDictionary<int, int>? answers,
        AssessmentKind kind,
        int version)
    {
        if (answers is null || answers.Count == 0)
        {
            return new Dictionary<int, int>();
        }

        var allowed = TestDepthRules.MiniIds(kind, version).ToHashSet();
        var result = new Dictionary<int, int>();
        foreach (var (id, value) in answers)
        {
            if (!allowed.Contains(id))
            {
                continue;
            }

            if (!TestDepthRules.IsValidAnswer(kind, version, id, value))
            {
                continue;
            }

            result[id] = value;
        }

        return result;
    }
}
