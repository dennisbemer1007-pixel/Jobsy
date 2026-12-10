namespace Jobsy.Tests.Scholen;

public sealed class PupilG78WelcomeJsGuardTests
{
    private static readonly string[] ForbiddenTokens =
    [
        "fetch(", "XMLHttpRequest", "sendBeacon", "WebSocket", "document.cookie", ".submit(", "innerHTML", "eval",
    ];

    [Theory]
    [InlineData("Jobsy.Web/wwwroot/js/leerling-g78-nickname.js")]
    [InlineData("Jobsy.Web/wwwroot/js/leerling-g78-welkom.js")]
    [InlineData("Jobsy.Web/wwwroot/js/leerling-g78-lobster.js")]
    public void Welcome_g78_scripts_avoid_forbidden_tokens(string relativePath)
    {
        var root = RepoRoot();
        var text = File.ReadAllText(Path.Combine(root, relativePath));
        foreach (var token in ForbiddenTokens)
        {
            Assert.DoesNotContain(token, text, StringComparison.Ordinal);
        }
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Jobsy.sln")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException("Jobsy.sln not found.");
    }
}
