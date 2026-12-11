namespace Jobsy.Tests.Scholen;

/// <summary>Reads journey endpoint sources after PROMPT-F split into partial files.</summary>
public static class PupilLeerlingJourneyEndpointsTestSource
{
    public static string ReadAll(string repoRoot)
    {
        var dir = Path.Combine(repoRoot, "Jobsy.Web", "Hosting");
        var main = Path.Combine(dir, "PupilLeerlingJourneyEndpoints.cs");
        var parts = Directory.GetFiles(dir, "PupilLeerlingJourneyEndpoints.*.cs").Order(StringComparer.Ordinal);
        return File.ReadAllText(main) + string.Concat(parts.Select(File.ReadAllText));
    }

    public static string ReadAllFromTestProject()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        return ReadAll(root);
    }
}
