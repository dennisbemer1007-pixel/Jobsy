using System.Security.Cryptography;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Privacy;

/// <summary>Turns a finished questionnaire into anonymous answers. Takes no user id on purpose.</summary>
public static class PsychometricAnonymizer
{
    public const string UnknownAge = "unknown";

    public static readonly string[] AgeBands =
        ["under-18", "18-24", "25-34", "35-44", "45-54", "55+", UnknownAge];

    public static IReadOnlyList<PsychometricResponse> Create(
        AssessmentKind module,
        int testVersion,
        IReadOnlyDictionary<int, int> answers,
        DateOnly? dateOfBirth,
        DateTime completedAtUtc)
    {
        var version = module == AssessmentKind.Personality
            ? AssessmentTestVersions.V4
            : AssessmentTestVersions.Normalize(testVersion);
        var isStandard = AssessmentTestVersions.UsesModules(version)
            && AssessmentModuleCatalog.IsStandardComplete(module, answers);
        var lastId = AssessmentTestVersions.UsesModules(version) && !isStandard
            ? AssessmentModuleCatalog.QuickCount(module)
            : int.MaxValue;
        var today = DateOnly.FromDateTime(completedAtUtc);
        var session = Convert.ToHexStringLower(SHA256.HashData(RandomNumberGenerator.GetBytes(32)));
        var ageBand = AgeBandFor(dateOfBirth, today);
        var week = MondayOf(today);

        return answers
            .Where(pair => pair.Key <= lastId)
            .OrderBy(pair => pair.Key)
            .Select(pair => new PsychometricResponse
            {
                Id = Guid.NewGuid(),
                SessionHash = session,
                Module = module,
                TestVersion = version,
                IsStandardLength = isStandard,
                ItemId = pair.Key,
                Response = pair.Value,
                AgeBand = ageBand,
                RecordedWeek = week
            })
            .ToList();
    }

    public static string AgeBandFor(DateOnly? dateOfBirth, DateOnly today)
    {
        if (dateOfBirth is not { } born || born > today)
        {
            return UnknownAge;
        }

        var age = today.Year - born.Year;
        if (born > today.AddYears(-age))
        {
            age--;
        }

        return age switch
        {
            < 18 => "under-18",
            < 25 => "18-24",
            < 35 => "25-34",
            < 45 => "35-44",
            < 55 => "45-54",
            < 120 => "55+",
            _ => UnknownAge
        };
    }

    private static DateOnly MondayOf(DateOnly day) => day.AddDays(-(((int)day.DayOfWeek + 6) % 7));
}
