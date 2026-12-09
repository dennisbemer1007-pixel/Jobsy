namespace Jobsy.Tests.Scholen;

public sealed class G78DreamIntroGuardTests
{
    [Fact]
    public void Repo_has_no_retired_dream_intro_sentence()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var forbidden = string.Concat(
            "Dit zijn 5 beroepen die goed bij jou passen",
            ". Dat zien we aan jouw antwoorden!");
        var skipDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".git",
            "bin",
            "obj",
            "node_modules",
            "Jobsy.Tests",
        };
        foreach (var file in Directory.EnumerateFiles(root, "*.*", SearchOption.AllDirectories))
        {
            if (skipDirs.Any(s => file.Contains($"{Path.DirectorySeparatorChar}{s}{Path.DirectorySeparatorChar}", StringComparison.Ordinal)))
            {
                continue;
            }

            if (file.EndsWith(".md", StringComparison.OrdinalIgnoreCase)
                || file.Contains($"{Path.DirectorySeparatorChar}docs{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            {
                continue;
            }

            var text = File.ReadAllText(file);
            Assert.DoesNotContain(forbidden, text, StringComparison.Ordinal);
        }
    }
}
